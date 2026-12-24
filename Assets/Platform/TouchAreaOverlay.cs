using Manager;
using UnityEngine;
using UnityEngine.UI;

// This graphic only reads projected geometry. Never instantiate another touch panel.
public sealed class TouchAreaOverlay : MaskableGraphic
{
    MobileTouchPanelBridge source;
    readonly MouseTouchPanel[] panels=new MouseTouchPanel[2];
    readonly MeshButton[][] areas=new MeshButton[2][];
    readonly int[][][] indices=new int[2][][];
    bool drawn;
    Vector2 origin;
    Rect bounds;
    public static TouchAreaOverlay Create(Transform owner,MobileTouchPanelBridge bridge){
        var host=new GameObject("Read-only touch overlay",typeof(RectTransform),typeof(Canvas));
        host.transform.SetParent(owner,false);
        Canvas canvas=host.GetComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=32000;
        var go=new GameObject("Touch regions",typeof(RectTransform),typeof(CanvasRenderer));
        go.transform.SetParent(host.transform,false);
        var g=go.AddComponent<TouchAreaOverlay>();g.source=bridge;g.raycastTarget=false;
        var rect=g.rectTransform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;
        rect.offsetMin=rect.offsetMax=Vector2.zero;
        return g;
    }
    public void Refresh(){
        var c=source.Profile;
        bool show=source.Replaying||source.Areas||(c.Visible&&c.Ring)||(c.Contact&&source.Fingers.Count>0);
        if(show||drawn)SetVerticesDirty();
        drawn=show;
    }
    void Vertex(VertexHelper v,Vector2 p,Color color) {
        p.x=Mathf.Clamp(p.x,bounds.xMin,bounds.xMax);p.y=Mathf.Clamp(p.y,bounds.yMin,bounds.yMax);
        v.AddVert(p+origin,color,Vector2.zero);
    }
    void Arc(VertexHelper v,Vector2 center,float inner,float outer,float first,float last,Color color,int pieces){
        for(int i=0;i<=pieces;i++){
            float angle=Mathf.Lerp(first,last,(float)i/pieces)*Mathf.Deg2Rad;
            var d=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
            int n=v.currentVertCount;
            Vertex(v,center+inner*d,color);Vertex(v,center+outer*d,color);
            if(i>0){v.AddTriangle(n-2,n,n-1);v.AddTriangle(n-1,n,n+1);}
        }
    }
    protected override void OnPopulateMesh(VertexHelper v){
        v.Clear();
        var cam=Camera.main;
        if(!drawn||!source||!cam)return;
        origin=rectTransform.rect.min;
        Rect view=cam.pixelRect;
        var c=source.Profile;
        for(int i=0;i<2;i++){
            var panel=InputManager.MouseTouchPanel[i];if(!panel)continue;
            bounds=new Rect(view.x+i*view.width*.5f,view.y,view.width*.5f,view.height);
            if(source.Replaying||source.Areas){
                if(panel!=panels[i]){
                    panels[i]=panel;areas[i]=panel.GetComponentsInChildren<MeshButton>(true);
                    indices[i]=new int[areas[i].Length][];
                }
                for(int j=0;j<areas[i].Length;j++){
                    var b=areas[i][j];if(!b||!(b.targetGraphic is CustomGraphic g)||g.vertex.Count<3)continue;
                    if(indices[i][j]==null)indices[i][j]=new Triangulator(g.vertex.ToArray(),Vector3.back).Triangulate();
                    bool on=(source.Display[i]&(1UL<<(int)b.GetTouchPanelArea))!=0;
                    Color color=on?new Color(1,.27f,.17f,.58f):new Color(.3f,.85f,1,.08f);
                    int start=v.currentVertCount;
                    foreach(var p in g.vertex)Vertex(v,cam.WorldToScreenPoint(g.transform.TransformPoint(p)),color);
                    var a=indices[i][j];for(int k=0;k+2<a.Length;k+=3)v.AddTriangle(start+a[k],start+a[k+1],start+a[k+2]);
                }
            }
            if(c.Ring && c.Visible){
                var center=CabinetTouchProfile.Center(view,i);
                float inner=view.width*.25f,outer=inner+c.Expansion,half=c.HalfSector(outer);
                for(int k=0;k<8;k++){
                    float angle=67.5f-45*k;
                    var tint=(source.Display[i]&(1UL<<k))!=0?new Color(1,.45f,.12f,.72f):new Color(.12f,.88f,1,.26f);
                    Arc(v,center,inner,outer,angle-half,angle+half,tint,18);
                }
            }
        }
        bounds=view;
        if(c.Contact&&!source.Replaying)foreach(var f in source.Fingers.Values)
            {
                float reach=Mathf.Max(1,f.Radius)*TouchGlowReachInRadii;
                int start=v.currentVertCount;
                for(int j=0;j<4;j++){
                    Vector2 u=new Vector2(j%2,j/2);
                    Vector2 pos=f.Position+(u*2-Vector2.one)*reach;
                    pos.x=Mathf.Clamp(pos.x,view.xMin,view.xMax);
                    pos.y=Mathf.Clamp(pos.y,view.yMin,view.yMax);
                    u=(pos-f.Position)/(2*reach)+Vector2.one*.5f;
                    v.AddVert(pos+origin,Color.white,u*.988f+Vector2.one*.006f);
                }
                v.AddTriangle(start,start+2,start+1);v.AddTriangle(start+1,start+2,start+3);
            }
    }
    public override Texture mainTexture=>GetTouchGlowTexture(true);
	private static readonly Texture2D[] touchGlowTextures = new Texture2D[2];
	private const int TouchGlowTextureSize = 256;
	private const float TouchGlowBandRatio = 0.33f;
	private const float TouchGlowOnsetRatio = 0.18f;
	private const float TouchGlowFalloffRatio = 0.68f;
	private const float TouchGlowFalloffPower = 1.9f;
	private const float TouchGlowRimAlpha = 0.78f;
	private const float TouchGlowRimWiden = 1.35f;
	private const float TouchGlowTailInBand = 1.64f;
	internal static float TouchGlowReachInRadii
	{
		get
		{
			return 1f + TouchGlowTailInBand * TouchGlowBandRatio;
		}
	}

	/// <summary>
	/// The touch indicator: hollow to the hit circle, then a soft outward halo.
	/// The shape is normalised by the contact radius, so one texture is correct
	/// for every TouchRadius and dynamic-size multiplier, and stays sharp because
	/// it is generated at the size it is drawn at.
	/// </summary>
	/// <param name="rim">
	/// Bakes a dark halo under the white glow. White alone disappears on a bright
	/// chart; black over a dark screen is imperceptible, so this is safe to leave on.
	/// </param>
	internal static Texture2D GetTouchGlowTexture(bool rim)
	{
		int cacheIndex = rim ? 1 : 0;
		if (touchGlowTextures[cacheIndex] != null)
		{
			return touchGlowTextures[cacheIndex];
		}

		const int textureSize = TouchGlowTextureSize;
		float half = (textureSize - 1) * 0.5f;
		Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.ARGB32, false);
		texture.name = rim ? "TouchGlowRim" : "TouchGlow";
		texture.wrapMode = TextureWrapMode.Clamp;
		texture.filterMode = FilterMode.Bilinear;
		Color32[] pixels = new Color32[textureSize * textureSize];
		for (int y = 0; y < textureSize; y++)
		{
			float dy = y - half;
			for (int x = 0; x < textureSize; x++)
			{
				float dx = x - half;
				float radiusInRadii = Mathf.Sqrt(dx * dx + dy * dy) / half * TouchGlowReachInRadii;
				float band = Mathf.Max(0f, radiusInRadii - 1f) / TouchGlowBandRatio;
				float glow = EvaluateTouchGlowProfile(band);
				float alpha = glow;
				// Stored as white at alpha `glow` over black at alpha `rimAlpha`,
				// collapsed into one layer: the grey channel is the white fraction
				// and the leftover alpha lets the screen show through.
				float white = 1f;
				if (rim)
				{
					float rimAlpha = TouchGlowRimAlpha * EvaluateTouchGlowProfile(band / TouchGlowRimWiden);
					float total = glow + rimAlpha * (1f - glow);
					white = total > 0.0001f ? glow / total : 1f;
					alpha = total;
				}
				byte grey = (byte)Mathf.Clamp(Mathf.RoundToInt(white * 255f), 0, 255);
				pixels[y * textureSize + x] = new Color32(
					grey,
					grey,
					grey,
					(byte)Mathf.Clamp(Mathf.RoundToInt(alpha * 255f), 0, 255));
			}
		}
		pixels[0]=Color.white; // solid region UV
        texture.SetPixels32(pixels);
		texture.Apply(false, false);
		touchGlowTextures[cacheIndex] = texture;
		return texture;
	}

	/// <summary>
	/// The radial profile of the glow, as a function of distance past the hit
	/// circle in units of the glow band. Squared onset means alpha and its slope
	/// are both zero at the hit circle, so the inner edge is crisp without
	/// aliasing and nothing about the outer falloff can band.
	/// </summary>
	private static float EvaluateTouchGlowProfile(float band)
	{
		if (band <= 0f)
		{
			return 0f;
		}
		float onset = band / TouchGlowOnsetRatio;
		return (1f - Mathf.Exp(-onset * onset))
			* Mathf.Exp(-Mathf.Pow(band / TouchGlowFalloffRatio, TouchGlowFalloffPower));
	}
}

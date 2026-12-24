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
                float radius=Mathf.Max(6,f.Radius);
                Arc(v,f.Position,radius-3f,radius+1f,0,360,new Color(.05f,.10f,.17f,.65f),40);
                Arc(v,f.Position,radius-2f,radius,0,360,new Color(.36f,.94f,1f,.95f),40);
                Arc(v,f.Position,0,3f,0,360,Color.white,16);
            }
    }
}

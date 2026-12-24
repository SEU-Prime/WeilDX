#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using Manager;
using Timeline;
using Monitor.MusicSelect.ChainList;
using U=UnityEngine.Object;
using F=MobileTouchPanelBridge.Frame;

public static class WeilRegression {
    static void Check(bool ok,string name){
        if(!ok)throw new Exception("[CHECK FAILED] "+name);
        UnityEngine.Debug.Log("[WEIL] "+name);
    }
    static GameObject Clone(string path,Transform parent){
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/process/"+path+".prefab");
        return U.Instantiate(asset,parent,false);
    }
    static void TestRegions(GameObject root,MobileTouchPanelBridge m){
        var cameraObject=new GameObject("Test camera",typeof(Camera));
        var camera=cameraObject.GetComponent<Camera>();
        var rt=new RenderTexture(2160,1920,24);
        var prev=RenderTexture.active;
        var old=(MouseTouchPanel[])InputManager.MouseTouchPanel.Clone();
        try{
            cameraObject.tag="MainCamera";
            camera.orthographic=true;camera.orthographicSize=960;camera.aspect=2160f/1920;
            camera.transform.position=new Vector3(0,0,-20);camera.targetTexture=rt;
            camera.backgroundColor=new Color(.05f,.08f,.14f,1);camera.clearFlags=CameraClearFlags.SolidColor;
            int ok=0;
            for(int i=0;i<2;i++){
                var go=Clone("TouchPanelMai2",root.transform);
                go.transform.position=new Vector3(i==0?-540:540,0,0);
                var panel=go.GetComponentInChildren<MouseTouchPanel>(true);
                InputManager.MouseTouchPanel[i]=panel;
                foreach(var b in panel.GetComponentsInChildren<MeshButton>(true)){
                    typeof(MeshButton).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(b,null);
                    var g=(CustomGraphic)b.targetGraphic;Vector2 center=Vector2.zero;
                    foreach(var v in g.vertex)center+=v;
                    if(b.IsPointInPolygon(camera.WorldToScreenPoint(g.transform.TransformPoint(center/g.vertex.Count))))ok++;
                }
            }
            Check(ok==68,"projected panel centers "+ok+"/68");
            var graphic=TouchAreaOverlay.Create(root.transform,m);
            graphic.rectTransform.sizeDelta=new Vector2(2160,1920);
            var menu=Resources.Load<UnityEngine.UIElements.VisualTreeAsset>("WeilTouchMenu");
            var template=Resources.Load<UnityEngine.UIElements.PanelSettings>("AndroidSettingsMenuPanelSettings");
            Check(menu && template && template.themeStyleSheet,"local menu, theme and panel");
            var tree=menu.CloneTree();
            Check(UnityEngine.UIElements.UQueryExtensions.Q<UnityEngine.UIElements.Toggle>(tree,"TouchEffectEnabled")!=null &&
                UnityEngine.UIElements.UQueryExtensions.Q<UnityEngine.UIElements.Slider>(tree,"DynamicTouchSizeTurningMultiplier")!=null,"touch toggle + turning slider");
            int Vertices(){
                graphic.Refresh();
                using(var h=new UnityEngine.UI.VertexHelper()){
                    typeof(TouchAreaOverlay).GetMethod("OnPopulateMesh",BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{typeof(UnityEngine.UI.VertexHelper)},null).Invoke(graphic,new object[]{h});
                    return h.currentVertCount;
                }
            }
            m.Areas=false;m.Profile.Visible=false;m.Profile.Contact=true;
            m.Fingers[0]=new CabinetTouchProfile.Finger{Position=new Vector2(540,540),Radius=32};
            int points=Vertices();
            m.Fingers[1]=new CabinetTouchProfile.Finger{Position=new Vector2(1620,540),Radius=0};
            Check(points>0 && Vertices()==points*2,"independent left/right contact circles, regions hidden");
            m.Profile.Contact=false;Check(Vertices()==0,"contact display off");
            m.Profile.Contact=true;m.Fingers.Clear();Check(Vertices()==0,"released contacts clear");
            m.Areas=true;m.Profile.Visible=true;m.Profile.Ring=true;
            m.Display[0]=1UL|(1UL<<17);m.Display[1]=8UL|(1UL<<11);
            graphic.Refresh();
            var mesh=new Mesh();
            using(var helper=new UnityEngine.UI.VertexHelper()){
                typeof(TouchAreaOverlay).GetMethod("OnPopulateMesh",BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{typeof(UnityEngine.UI.VertexHelper)},null).Invoke(graphic,new object[]{helper});
                helper.FillMesh(mesh);
            }
            Check(mesh.vertexCount>608 && !graphic.raycastTarget,"two touch rings + regions vertices="+mesh.vertexCount+" raycast=false");
            string folder=Environment.GetEnvironmentVariable("WEIL_CAPTURE_DIR");
            if(!string.IsNullOrEmpty(folder)){
                var view=new GameObject("Preview",typeof(MeshRenderer),typeof(MeshFilter));view.layer=28;
                view.transform.position=(Vector3)(-graphic.rectTransform.rect.min-new Vector2(1080,960));
                view.GetComponent<MeshFilter>().sharedMesh=mesh;
                view.GetComponent<MeshRenderer>().sharedMaterial=new Material(Shader.Find("UI/Default"));
                camera.cullingMask=1<<28;camera.Render();RenderTexture.active=rt;
                var t=new Texture2D(2160,1920,TextureFormat.RGB24,false);
                t.ReadPixels(new Rect(0,0,2160,1920),0,0);t.Apply();
                File.WriteAllBytes(Path.Combine(folder,"TouchLayers.png"),t.EncodeToPNG());
                U.DestroyImmediate(view);U.DestroyImmediate(t);
            }
        }finally{Array.Copy(old,InputManager.MouseTouchPanel,2);RenderTexture.active=prev;camera.targetTexture=null;rt.Release();U.DestroyImmediate(cameraObject);}
    }
    static void TestInputs(GameObject root){
        Check(!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("WEIL_REPLAY_FIXTURE")), "fixture available");
        var config=CabinetTouchProfile.Parse(new[]{"[Input]","DynamicTouchSize=1","TouchRadius=32","TouchRingVisible=1","TouchInputDelayFrames=2"});
        string file=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".ini");
        try{
            File.WriteAllText(file,"[Other]\nTouchRadius=70\n[Input]\nTouchRadius=6\n[Display]\nMode=2\n");
            config.Save(file);
            config=CabinetTouchProfile.Parse(File.ReadAllLines(file));
            Check(config.Radius==32 && config.Dynamic && config.Visible && config.Delay==2 && File.ReadAllText(file).Contains("Mode=2"),"maiconf round trip + other sections");
        }finally{if(File.Exists(file))File.Delete(file);}
        var a=new CabinetTouchProfile.Finger();var b=new CabinetTouchProfile.Finger();
        float initial=a.Step(config,Vector2.zero,0,0,1080);
        float hold=a.Step(config,Vector2.zero,.1f,0,1080);
        float fast=a.Step(config,new Vector2(160,0),.12f,0,1080);
        float turn=a.Step(config,Vector2.zero,.14f,0,1080);
        float independent=b.Step(config,new Vector2(800,400),.14f,390,1080);
        Check(initial==10&&hold==32&&fast>hold&&turn>fast&&independent==10,"finger growth, velocity, turn, second finger: "+initial+","+hold+","+fast+","+turn+","+independent);
        Rect view=new Rect(100,0,2160,1920);
        var p=CabinetTouchProfile.Center(view,0);
        var hit=p+new Vector2(Mathf.Cos(67.5f*Mathf.Deg2Rad),Mathf.Sin(67.5f*Mathf.Deg2Rad))*555;
        Check(config.RingMask(view,0,hit,10)==1 && config.RingMask(view,1,hit,10)==0 &&
            config.RingMask(view,0,p+Vector2.up*550,10)==0 && config.RingMask(view,0,new Vector2(0,2),20)==0,"ring A1 / player isolation / safety / letterbox");
        var m=root.AddComponent<MobileTouchPanelBridge>();
        var title=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/process/plinformation/PlInformationProcess.prefab").GetComponentsInChildren<UnityEngine.UI.Image>(true).First(z=>z.name=="AttentionText");
        var uv=UnityEngine.Sprites.DataUtility.GetOuterUV(title.sprite);
        Check(title.sprite.rect.width==598 && title.sprite.rect.height==94 && uv.x<.001f && uv.z>.999f,"AttentionText "+title.sprite.rect+" UV="+uv);
        m.Profile.TwoFinger=true;
        m.AddContact(0,3);m.AddContact(1,2);
        m.ReadTwoFinger(0,out int held,out int down);m.ReadTwoFinger(0,out held,out down);
        Check(held==0 && down==0,"one finger per player no external press");
        m.AddContact(0,2);m.ReadTwoFinger(0,out held,out down);
        Check(held==0,"two-finger deferred");
        m.ReadTwoFinger(0,out held,out down);Check(held==2&&down==2,"two-finger same area edge");
        m.ReadTwoFinger(0,out held,out down);Check(held==2&&down==0,"held no retrigger");
        m.Profile.TwoFinger=false;m.ReadTwoFinger(0,out held,out down);Check(held==0&&down==0,"mapping off clears");
        Check(m.Delayed(new F(0,1,2),2).Left==0 && m.Delayed(new F(1,0,0),2).Right==0 &&
              m.Delayed(default,2).Right==2 && m.Delayed(default,2).Left==0 && m.Delayed(new F(2,4,0),0).Left==4,"two-frame FIFO, release and delay reset");
        string replay=Environment.GetEnvironmentVariable("WEIL_REPLAY_FIXTURE");
        if(!string.IsNullOrEmpty(replay)){
            var before=(ulong[])InputManager.TpNow.Clone();
            Check(m.LoadReplay(replay),"read LuoMi 1.7 replay fixture");
            float epoch=(float)typeof(MobileTouchPanelBridge).GetField("epoch",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(m);
            m.Present(default,epoch+.01f);Check(m.Display[0]==2&&m.Display[1]==8,"frame 0: down and held");
            m.Present(default,epoch+.6f);Check(m.Display[0]==16&&m.Display[1]==32,"frame 1: both players");
            m.Present(new F(0,64,128),epoch+2f);
            Check(!m.Replaying&&m.Display[0]==64&&m.Display[1]==128&&before.SequenceEqual(InputManager.TpNow),"automatic live return, no replay input injection");
        }
        TestRegions(root,m);
    }
    static void TestUI(Transform parent){
        var card=Clone("musicselect/prefabs/chaincardobject/MusicChainCard",parent);
        var cards=card.GetComponentsInChildren<MusicChainCardObejct>(true);
        Check(cards.Length>=2,"song card main and mini");
        foreach(int kind in new[]{1,3,2,0,1}){
            cards[0].SetScoreKind(kind==1,(kind&1)!=0,(kind&2)!=0,false);
            foreach(var t in card.GetComponentsInChildren<Transform>(true)){
                if(t.name=="MBase_Tab_02"&&t.gameObject.activeSelf!=(kind==3))throw new Exception("back tab "+kind);
                if(t.name=="MBase_Tab_01"&&t.gameObject.activeSelf!=(kind!=0))throw new Exception("front tab "+kind);
            }
        }
        Check(true,"pooled DX -> dual -> standard -> none -> DX");
        var wait=Clone("pleasewait/PleaseWaitProcess",parent);
        Check(wait.GetComponentsInChildren<UnityEngine.UI.Image>(true).Count(i=>i.enabled&&i.sprite&&i.sprite.name=="UI_FRD_Base_Wait")==2,"both wait backplates bound");
        var common=Clone("common/CommonProcess",parent);
        var counters=common.GetComponentsInChildren<AchievementCounterObject>(true);
        Check(counters.Length==2,"two upper counters");
        foreach(string part in new[]{"Integer","Decimal12","Decimal34"})
            typeof(AchievementCounterObject).GetField("_rate"+part+"Counter",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(counters[0],null);
        UnityEngine.Debug.Log("[WEIL] test one unbound upper prefab + one serialized");
        var score=new GameScoreList(0){IsEnable=true};
        foreach(decimal loss in new decimal[]{0m,.125m,1.2345m,101m}){
            typeof(GameScoreList).GetProperty("TheoryIgnoreBreakAchivement").SetValue(score,loss);
            uint value=(uint)GameManager.ConvAchiveDecimalToInt(score.GetDecTheoryAchivement());
            string expected=(value/10000).ToString().PadLeft(3)+"."+(value%10000).ToString("D4");
            foreach(var counter in counters){
                counter.SetAchievement(0,value);counter.OnClipTailEnd();
                for(int layer=0;layer<3;layer++){
                    string text="";
                    foreach(string part in new[]{"Integer","Decimal12","Decimal34"}){
                        var array=(SpriteCounter[])typeof(AchievementCounterObject).GetField("_rate"+part+"Counter",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(counter);
                        text+=string.Concat(array[layer].FrameList.Select(v=>v.Text));
                    }
                    if(text!=expected)throw new Exception("upper: "+text+" vs "+expected);
                }
            }
            Check(true,"upper 2 panels x 3 layers loss="+loss+" display="+expected+"%");
        }
    }
    public static void Run(){
        var root=new GameObject("Isolated check");root.SetActive(false);
        try{TestInputs(root);TestUI(root.transform);UnityEngine.Debug.Log("[WEIL] PASS");}
        finally{U.DestroyImmediate(root);}
    }
}
#endif


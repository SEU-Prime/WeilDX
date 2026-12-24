using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.IO;
using System.Security.Cryptography;
public sealed class WeilLauncher:MonoBehaviour{
 public static bool Active {get;private set;}
 VisualElement root;
 PanelSettings settings;
 CabinetTouchProfile cfg;
 Label status,info;

 UnityWebRequest request;
 string partialPath;
 bool loading;
 int width,height;
 void Awake(){Active=true;}
 void OnDestroy(){Active=false;Clean();if(settings)Destroy(settings);}
 void Clean(){
    if(request!=null){request.Abort();request.Dispose();request=null;}
    if(partialPath!=null){try{File.Delete(partialPath);}catch(IOException){}partialPath=null;}
 }
 void Start(){
    settings=Instantiate(Resources.Load<PanelSettings>("AndroidSettingsMenuPanelSettings"));
    var doc=gameObject.AddComponent<UIDocument>();doc.panelSettings=settings;
    root=doc.rootVisualElement;
    Resources.Load<VisualTreeAsset>("WeilLauncher/Launcher").CloneTree(root);
    status=root.Q<Label>("StatusLine");
    cfg=MobileTouchPanelBridge.Instance.Profile;
    var font=Resources.Load<Font>("Fonts/NotoSansSC-Bold");
    void Chinese(VisualElement v){v.style.unityFontDefinition=FontDefinition.FromFont(font);}
    root.Query<Label>().ForEach(l=>{if(System.Text.RegularExpressions.Regex.IsMatch(l.text??"","[一-龥]"))Chinese(l);});
    root.Q<Label>("GraphicsApiValue").text=SystemInfo.graphicsDeviceType.ToString();

    var theme=root.Q<Button>("ThemeToggleButton");
    void Theme(bool dark){root.EnableInClassList("launcher-theme-dark",dark);PlayerPrefs.SetInt("Launcher.DarkTheme",dark?1:0);}
    theme.Q<Image>("ThemeToggleIcon").vectorImage=Resources.Load<VectorImage>("WeilLauncher/brightness_medium");
    Theme(PlayerPrefs.GetInt("Launcher.DarkTheme")==1);
    theme.clicked+=()=>Theme(!root.ClassListContains("launcher-theme-dark"));
    string[] names={"Basic","Display","Extra","Advanced"};
    foreach(string name in names){
        var tab=root.Q<Button>(name+"Tab");Chinese(tab);
        tab.clicked+=()=>{foreach(string n in names){
            root.Q(n+"Tab").EnableInClassList("tab-button--active",n==name);
            root.Q(n+"Panel").EnableInClassList("settings-panel--active",n==name);
        }};
    }
    void ToggleSetting(string key,bool value,Action<bool> apply){
        var t=root.Q<Toggle>(key);t.SetValueWithoutNotify(value);t.RegisterValueChangedCallback(e=>apply(e.newValue));
    }
    ToggleSetting("TouchEffectEnabled",cfg.Contact,v=>cfg.Contact=v);
    ToggleSetting("TouchRingVisible",cfg.Visible,v=>cfg.Visible=v);
    ToggleSetting("TouchRingEnabled",cfg.Ring,v=>cfg.Ring=v);
    ToggleSetting("TwoFingerButtonMapping",cfg.TwoFinger,v=>cfg.TwoFinger=v);
    ToggleSetting("DynamicTouchSize",cfg.Dynamic,v=>cfg.Dynamic=v);
    ToggleSetting("Lock60Fps",PlayerPrefs.GetInt("Weil.Lock60")==1,v=>PlayerPrefs.SetInt("Weil.Lock60",v?1:0));
    var radius=root.Q<Slider>("TouchRadius");radius.lowValue=0;radius.highValue=256;
    radius.SetValueWithoutNotify(cfg.Radius);
    root.Q<Label>("TouchRadiusValue").text=cfg.Radius+" PX";
    radius.RegisterValueChangedCallback(e=>{cfg.Radius=Mathf.Round(e.newValue);root.Q<Label>("TouchRadiusValue").text=cfg.Radius+" PX";});
    var delay=root.Q<SliderInt>("TouchInputDelayFrames");delay.SetValueWithoutNotify(cfg.Delay);
    root.Q<Label>("TouchInputDelayFramesValue").text=cfg.Delay+" F";
    delay.RegisterValueChangedCallback(e=>{cfg.Delay=e.newValue;root.Q<Label>("TouchInputDelayFramesValue").text=cfg.Delay+" F";});
    PrepareSections(root);
    info=root.Q<Label>("ResourceManagerStatus");
    void Open(string name){
        foreach(var panelName in new[]{"Tabs","TabPanels","SlaveModePanel","ResourceManagerPanel","ReplayLibraryPanel"}){
            bool visible=name==null?(panelName=="Tabs"||panelName=="TabPanels"):name==panelName;
            root.Q(panelName).style.display=visible?DisplayStyle.Flex:DisplayStyle.None;
        }
        root.Q("CustomChartPanel").style.display=DisplayStyle.None;
    }
    void Bind(string key,Action click){root.Q<Button>(key).clicked+=click;}
    Bind("EnterSlaveModeButton",()=>Open("SlaveModePanel"));
    Bind("ExitSlaveModeButton",()=>Open(null));
    Bind("OpenReplayLibraryButton",()=>Open("ReplayLibraryPanel"));
    Bind("ReplayBackButton",()=>Open(null));
    Bind("ManageResourcesButton",()=>{Open("ResourceManagerPanel");Inspect();});
    Bind("RefreshResourceListButton",Inspect);
    Bind("ExitResourceManagerButton",()=>Open(null));
    Bind("ManageCustomChartsButton",()=>root.Q("CustomChartPanel").style.display=DisplayStyle.Flex);
    Bind("CustomChartBackButton",()=>root.Q("CustomChartPanel").style.display=DisplayStyle.None);
    Bind("ResetLayoutButton",()=>{for(int i=3;i<5;i++){PlayerPrefs.DeleteKey("KeyX"+i);PlayerPrefs.DeleteKey("KeyY"+i);}PlayerPrefs.Save();});
    ToggleSetting("TouchGrowEnabled",cfg.Grow,v=>cfg.Grow=v);
    ToggleSetting("DynamicTouchMotionEnabled",cfg.Motion,v=>cfg.Motion=v);
    void Range(string key,float value,Action<float> apply,string unit){
        var slider=root.Q<Slider>(key);var label=root.Q<Label>(key+"Value");
        slider.SetValueWithoutNotify(value);label.text=value.ToString("0.##")+unit;
        slider.RegisterValueChangedCallback(e=>{apply(e.newValue);label.text=e.newValue.ToString("0.##")+unit;});
    }
    Range("TouchGrowMilliseconds",cfg.GrowMs,v=>cfg.GrowMs=v," MS");
    Range("TouchRingExpansion",cfg.Expansion,v=>cfg.Expansion=v," PX");
    Range("TouchRingSafety",cfg.Safety,v=>cfg.Safety=v," PX");
    Range("DynamicTouchSizeSpeedMultiplier",cfg.SpeedMultiplier,v=>cfg.SpeedMultiplier=v," X");
    Range("DynamicTouchSizeTurningMultiplier",cfg.TurnMultiplier,v=>cfg.TurnMultiplier=v," X");
    Range("DynamicTouchSizeFullSpeedCmPerSecond",cfg.FullCm,v=>cfg.FullCm=v," CM/S");
    Range("DynamicTouchSizeFullSpeedScreenFraction",cfg.FullHeight,v=>cfg.FullHeight=v," H/S");
    Range("DynamicTouchSizeMinSampleDistancePixels",cfg.MinSegment,v=>cfg.MinSegment=v," PX");
    Range("DynamicTouchSizeTurningWindowSeconds",cfg.Window,v=>cfg.Window=v," S");
    Range("DynamicTouchSizeTurningThresholdDegrees",cfg.Threshold,v=>cfg.Threshold=v," °");
    Range("DynamicTouchSizeSpeedRiseSharpness",cfg.Rise,v=>cfg.Rise=v," ");
    Range("DynamicTouchSizeSpeedFallSharpness",cfg.Fall,v=>cfg.Fall=v," ");
    root.Q<Button>("StartButton").RegisterCallback<GeometryChangedEvent>(evt=>{
        float w=evt.newRect.width;
        if(w<=0||Mathf.Approximately(evt.oldRect.width,w))return;
        float size=Mathf.Clamp(w/6.4f,16,56),h=w/3.65f;
        root.Q("StartButton").style.height=h;
        var stack=root.Q("StartWordStack");stack.style.left=stack.style.right=size*.55f;
        stack.style.height=h;stack.style.width=StyleKeyword.Auto;
        var word=root.Q("StartWord");word.style.fontSize=size;word.style.height=h;word.style.letterSpacing=size*.08f;
        foreach(var n in new[]{"StartLeftBracket","StartRightBracket"}){
            var bracket=root.Q(n);bracket.style.fontSize=size*1.04f;bracket.style.width=size*.55f;bracket.style.height=h;
        }
    });
    root.Q<Button>("StartButton").clicked+=Launch;
    Inspect();Update();
 }
 void Update(){
    if(!settings||width==Screen.width&&height==Screen.height)return;
    width=Screen.width;height=Screen.height;bool compact=width<height;
    settings.referenceResolution=compact?new Vector2Int(720,1280):new Vector2Int(1440,900);
    settings.match=compact?0:1;root.Q("Root").EnableInClassList("launcher-root--compact",compact);
 }
 public static void PrepareSections(VisualElement host){
    var arrow=Resources.Load<Sprite>("AndroidSimulationControls/chevron_right");
    host.Query<Button>().ForEach(b=>{
        if(string.IsNullOrEmpty(b.name)||!b.name.EndsWith("Expand"))return;
        var sub=host.Q(b.name.Substring(0,b.name.Length-6)+"Subsettings");
        if(sub==null){b.SetEnabled(false);return;}
        var icon=b.Q(className:"setting-expand-icon");
        if(icon!=null)icon.style.backgroundImage=new StyleBackground(arrow);
        b.clicked+=()=>{
            bool on=!sub.ClassListContains("setting-subsettings--open");
            sub.EnableInClassList("setting-subsettings--open",on);
            b.EnableInClassList("setting-expand-button--open",on);
            if(on)sub.style.height=StyleKeyword.Auto;else sub.style.height=0;
            if(icon!=null)icon.style.rotate=new Rotate(new Angle(on?90:0));
        };
    });
 }
 void Inspect(){
    var path=PlatformPaths.StreamingAssets;
    bool ok=PlatformPaths.IsComplete(path);status.text=ok?"READY":"DATA INCOMPLETE";
 }
 bool Save(){
    try{
        if(cfg!=MobileTouchPanelBridge.Instance.Profile){status.text="CONFIG CHANGED - REOPEN";return false;}
        cfg.Save(CabinetTouchProfile.ConfigPath);PlayerPrefs.Save();status.text="SAVED";return true;
    }catch(Exception e){info.text=e.Message;status.text="SAVE FAILED";return false;}
 }
 void Launch(){
    if(loading||request!=null)return;
    if(!PlatformPaths.IsComplete(PlatformPaths.StreamingAssets)){Inspect();return;}
    if(!Save())return;
    loading=true;status.text="LOADING";
    if(PlayerPrefs.GetInt("Weil.Lock60")==1){QualitySettings.vSyncCount=0;Application.targetFrameRate=60;}
    SceneManager.LoadSceneAsync("Startup");
 }
 public static bool Valid(string source,string digest){
    return Uri.TryCreate(source,UriKind.Absolute,out var u)&&u.Scheme=="https"&&u.UserInfo.Length==0&&System.Text.RegularExpressions.Regex.IsMatch(digest,"^[A-Fa-f0-9]{64}$");
 }
 public static bool Verify(string file,string expected){
    using(var stream=File.OpenRead(file))using(var sha=SHA256.Create())
      return string.Equals(BitConverter.ToString(sha.ComputeHash(stream)).Replace("-",""),expected,StringComparison.OrdinalIgnoreCase);
 }
 public static bool ChartMatches(string file,int id){
    var length=new FileInfo(file).Length;
    if(length==0||length>8*1024*1024)return false;
    var text=File.ReadAllText(file,new System.Text.UTF8Encoding(false,true));
    var fields=System.Text.RegularExpressions.Regex.Matches(text,@"(?im)^\s*&shortid[ 	]*=[ 	]*(\d+)[ 	]*
?$");
    return id>0&&fields.Count==1&&int.TryParse(fields[0].Groups[1].Value,out var parsed)&&parsed==id
      &&System.Text.RegularExpressions.Regex.IsMatch(text,@"(?im)^\s*&inote_[1-9]\d*[ 	]*=\s*[^&\s]");
 }
 public void CacheChart(int id){if(id>0&&request==null)StartCoroutine(Fetch("","",id));}
 public void CachePackage(string url,string digest){if(request==null)StartCoroutine(Fetch(url.Trim(),digest.Trim().ToLowerInvariant(),0));}
 IEnumerator Fetch(string from,string expected,int chart){
    if(chart>0)from="https://adxdls.saop.cc/adxcs/"+chart+"/maidata.txt";
    else if(!Valid(from,expected)){info.text="需要 HTTPS 地址和 64 位 SHA-256";yield break;}
    string folder=Path.Combine(Application.persistentDataPath,"Downloads");
    string target=Path.Combine(folder,expected+".pkg");
    if(chart>0){
        folder=Path.Combine(Path.GetDirectoryName(CabinetTouchProfile.ConfigPath),"ExternalChart","Essential",chart.ToString());
        target=Path.Combine(folder,"maidata.txt");
    }
    UnityWebRequestAsyncOperation op=null;
    try{
        Directory.CreateDirectory(folder);
        if(File.Exists(target)){info.text="文件已存在，未覆盖："+target;}
        else{
          partialPath=target+"."+Guid.NewGuid().ToString("N")+".part";
          request=new UnityWebRequest(from,"GET");request.redirectLimit=0;request.timeout=600;
          request.downloadHandler=new DownloadHandlerFile(partialPath){removeFileOnAbort=true};
          op=request.SendWebRequest();
        }
    }catch(Exception e){info.text=e.Message;Clean();}
    if(op==null)yield break;
    while(!op.isDone){if(chart>0&&request.downloadedBytes>8388608UL)request.Abort();info.text="下载中 "+request.downloadedBytes/1048576+" MiB";yield return null;}
    if(request.result!=UnityWebRequest.Result.Success){info.text="未完成："+request.error;Clean();yield break;}
    request.downloadHandler.Dispose();request.disposeDownloadHandlerOnDispose=false;info.text="正在校验…";
    string file=partialPath;
    var task=System.Threading.Tasks.Task.Run(()=>chart>0?ChartMatches(file,chart):Verify(file,expected));
    while(!task.IsCompleted)yield return null;
    try{
        if(task.IsFaulted||!task.Result)info.text="校验失败，未安装";
        else{File.Move(file,target);partialPath=null;info.text="已校验："+target;}
    }catch(Exception e){info.text=e.Message;}
    finally{request=null;Clean();}
 }
}


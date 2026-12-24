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
    InitResources();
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
    ListPacks();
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
    if(installing||loading||request!=null)return;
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
 const string Choice="Weil.ResourcePack";
 string Packs=>Path.Combine(Application.persistentDataPath,"ResourcePacks");
 TextField zipPath;
 bool installing;
 volatile int completed,total;
 static readonly System.Collections.Generic.Queue<string> history=new System.Collections.Generic.Queue<string>();
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
 static void StartJournal(){
    history.Clear();
    Application.logMessageReceived-=Record;
    Application.logMessageReceived+=Record;
 }
 static void Record(string message,string stack,LogType kind){
    if(kind==LogType.Log)return;
    // Only record code identifiers. Never export user messages, arguments, paths or network bodies.
    string frame="";
    if(!string.IsNullOrEmpty(stack)){
        var match=System.Text.RegularExpressions.Regex.Match(stack,@"^[A-Za-z_][A-Za-z_.0-9:+]{1,120}(?= *\()");
        if(match.Success)frame=match.Value;
    }
    if(history.Count>=2000)history.Dequeue();
    history.Enqueue(DateTime.UtcNow.ToString("O")+" "+kind+" "+frame);
 }
 public static string WriteJournal(string dir,bool ready){
    Directory.CreateDirectory(dir);
    string file=Path.Combine(dir,"WeilDX-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff")+".log");
    using(var writer=new StreamWriter(new FileStream(file,FileMode.CreateNew,FileAccess.Write))){
        writer.WriteLine("WeilDX Unity "+Application.unityVersion+" "+Application.platform+" resources="+ready);
        foreach(var row in history)writer.WriteLine(row);
    }
    return file;
 }
 void ExportJournal(){
    try{
        var file=WriteJournal(Path.Combine(Application.persistentDataPath,"Logs"),PlatformPaths.IsComplete(PlatformPaths.StreamingAssets));
        status.text="诊断日志："+file;
#if UNITY_EDITOR
        UnityEditor.EditorUtility.RevealInFinder(file);
#elif UNITY_STANDALONE_WIN
        Application.OpenURL(new Uri(Path.GetDirectoryName(file)).AbsoluteUri);
#endif
    }catch(Exception e){status.text="导出失败："+e.GetType().Name;}
 }
 void InitResources(){
    zipPath=new TextField("ZIP");
    zipPath.style.minHeight=34;
    var list=root.Q<ScrollView>("ResourcePackageList");
    list.parent.Insert(list.parent.IndexOf(list),zipPath);
    root.Q<Label>("ResourceManagerHint").text="输入本地 ZIP 路径或选择 Downloads 中的包，再点安装。仅导入 StreamingAssets。";
    var heading=root.Q(className:"resource-manager-list-heading");
    heading.Q<Label>(className:"resource-manager-list-title").text="本地资源版本";
    heading.Q<Label>(className:"resource-manager-list-caption").text="安装后可切换版本，不覆盖原目录。";
    root.Q<Button>("ExportLogButton").clicked+=ExportJournal;
    root.Q<Button>("InstallResourceZipButton").clicked+=()=>{
        if(installing||loading)return;
        string path=zipPath.value?.Trim().Trim('"');
#if UNITY_EDITOR
        if(string.IsNullOrEmpty(path))path=UnityEditor.EditorUtility.OpenFilePanel("选择资源包","","zip");
#endif
        if(string.IsNullOrEmpty(path)||!File.Exists(path)){info.text="请选择可读取的本地 ZIP";return;}
        StartCoroutine(InstallPack(path));
    };
 }
 void ListPacks(){
    if(installing)return;
    var list=root.Q<ScrollView>("ResourcePackageList");
    list.Clear();
    void Row(string text,Action click){
        var button=new Button(click){text=text};
        button.style.minHeight=42;
        button.style.unityFontDefinition=info.style.unityFontDefinition;
        list.Add(button);
    }
    void Version(string id){
        string title=id==""?"原始资源":id;
        Row((PlatformPaths.SelectedPack==id?"● ":"○ ")+title,()=>{
            if(installing||loading)return;
            PlayerPrefs.SetString(Choice,id);PlayerPrefs.Save();
            PlatformPaths.SelectPack();
            Inspect();
        });
    }
    try{
        Version("");
        Directory.CreateDirectory(Packs);
        foreach(var folder in Directory.GetDirectories(Packs,"pack-*"))
            if(PlatformPaths.IsComplete(folder))Version(Path.GetFileName(folder));
        var dir=Path.Combine(Application.persistentDataPath,"Downloads");
        Directory.CreateDirectory(dir);
        foreach(var file in Directory.GetFiles(dir,"*.zip"))
            Row("ZIP  "+Path.GetFileName(file),()=>zipPath.value=file);
        info.text=PlatformPaths.StreamingAssets;
    }catch(Exception e){info.text="读取失败："+e.GetType().Name;}
 }
 void Progress(){
    root.Q<Label>("ResourceProgressCompleted").text=completed.ToString();
    root.Q<Label>("ResourceProgressTotal").text=total.ToString();
    root.Q<Label>("ResourceProgressPercent").text=(total==0?0:100*completed/total)+"%";
 }
 IEnumerator InstallPack(string path){
    installing=true;completed=total=0;
    string dir=Packs;
    info.text="正在检查压缩包…";
    root.Q("ResourceProgressBar").style.display=DisplayStyle.Flex;
    var job=System.Threading.Tasks.Task.Run(()=>ExtractPack(path,dir,(n,t)=>{total=t;completed=n;}));
    while(!job.IsCompleted){Progress();yield return null;}
    Progress();installing=false;
    if(job.IsFaulted){info.text="安装失败："+job.Exception.GetBaseException().Message;yield break;}
    PlayerPrefs.SetString(Choice,job.Result);PlayerPrefs.Save();
    PlatformPaths.SelectPack();
    Inspect();
    info.text="已安装并启用："+job.Result;
 }
 public static string ExtractPack(string path,string dir,Action<int,int> progress){
    string id=Guid.NewGuid().ToString("N");
    string stage=Path.Combine(dir,".tmp-"+id);
    string name="pack-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+"-"+id.Substring(0,8);
    Directory.CreateDirectory(stage);
    try{
        using(var file=File.OpenRead(path))
        using(var archive=new System.IO.Compression.ZipArchive(file,System.IO.Compression.ZipArchiveMode.Read)){
            if(archive.Entries.Count>250000)throw new InvalidDataException("文件数过多");
            long remaining=32L<<30;
            var files=new System.Collections.Generic.Dictionary<string,System.IO.Compression.ZipArchiveEntry>(StringComparer.OrdinalIgnoreCase);
            foreach(var e in archive.Entries){
                string rel=e.FullName.Replace('\\','/');
                if(rel.StartsWith("StreamingAssets/",StringComparison.Ordinal))rel=rel.Substring("StreamingAssets/".Length);
                else if(rel.StartsWith("Assets/",StringComparison.Ordinal))continue;
                if(rel.Length==0)continue;
                foreach(var part in rel.TrimEnd('/').Split('/'))
                    if(part.Length==0||part=="."||part==".."||part.EndsWith(".")||part.EndsWith(" ")||part.Contains(":")||part.IndexOfAny(Path.GetInvalidFileNameChars())>=0||
                       System.Text.RegularExpressions.Regex.IsMatch(part,@"(?i)^(con|prn|aux|nul|com\d|lpt\d)(\.|$)"))throw new InvalidDataException("非法路径");
                if(rel.EndsWith("/"))continue;
                if(!(rel.StartsWith("A000/",StringComparison.Ordinal)||rel.StartsWith("Table/",StringComparison.Ordinal)||rel=="RomConfig.xml"||rel=="SupportConfig.xml"))continue;
                if((remaining-=e.Length)<0||files.ContainsKey(rel))throw new InvalidDataException("包过大或路径重复");
                files.Add(rel,e);
            }
            if(!files.ContainsKey("RomConfig.xml")||files["RomConfig.xml"].Length==0)throw new InvalidDataException("缺少 RomConfig.xml");
            int count=0;
            var buf=new byte[131072];
            foreach(var pair in files){
                string target=Path.Combine(stage,pair.Key);
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                using(var input=pair.Value.Open())
                using(var output=new FileStream(target,FileMode.CreateNew,FileAccess.Write)){
                    long left=pair.Value.Length;
                    int n;
                    while((n=input.Read(buf,0,buf.Length))>0){
                        if((left-=n)<0)throw new InvalidDataException("解压超出声明大小");
                        output.Write(buf,0,n);
                    }
                    if(left!=0)throw new InvalidDataException("文件截断");
                }
                progress(++count,files.Count);
            }
        }
        if(!PlatformPaths.IsComplete(stage))throw new InvalidDataException("缺少 A000 或 Table");
        Directory.Move(stage,Path.Combine(dir,name));
        return name;
    }finally{if(Directory.Exists(stage))Directory.Delete(stage,true);}
 }
}

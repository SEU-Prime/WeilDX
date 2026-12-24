using System.Collections;
using MAI2.Util;
using Manager;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Image=UnityEngine.UI.Image;
using Input=UnityEngine.Input;

public class SDGBSimulationControls : MonoBehaviour
{
    static readonly SgwmInput loginField = new SgwmInput();
    private static bool _showSettings;
    private static float Scale => Mathf.Min(1f, Screen.width/460f, Screen.height/560f);
    public static bool BlocksTouch(Vector2 p) {
        if(loginField.Visible || WeilLauncher.Active || modal || Time.frameCount<=closeFrame+1)return true;
        if(Hit(p)>=0)return true;
        p/=Scale;
        return (_showSettings && p.x<=440 && p.y<=548);
    }
    private float _volume = 1f;
    private float _nextSanitize;
    private static int _lastNullCount = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        GameObject go = new GameObject("SDGBSimulationControls");
        Object.DontDestroyOnLoad(go);
        go.AddComponent<SDGBSimulationControls>();
    }

    private void Start()
    {
        BuildHud();
        _volume = PlayerPrefs.GetFloat("SDGB.VOLUME",AudioListener.volume);
        AudioListener.volume = _volume;
    }

    private void Update()
    {
        if(WeilLauncher.Active){
            if(keys[0].parent.gameObject.activeSelf)keys[0].parent.gameObject.SetActive(false);
            return;
        }
        if(!keys[0].parent.gameObject.activeSelf)keys[0].parent.gameObject.SetActive(true);
        if(loginField.Visible){ReleaseKeys();return;}
        UpdateHud();
        if(modal && (Screen.width!=lastWidth||Screen.height!=lastHeight))ResizePanel();
        var bridge=MobileTouchPanelBridge.Instance;
        if(bridge && Input.GetKeyDown(KeyCode.F8)){
            bridge.Profile.Contact=!bridge.Profile.Contact;
            if(modal)menu.rootVisualElement.Q<UnityEngine.UIElements.Toggle>("TouchEffectEnabled").SetValueWithoutNotify(bridge.Profile.Contact);
        }
        if (Input.GetKeyDown(KeyCode.F9) || Input.GetKeyDown(KeyCode.Keypad3))
        {
            InsertCoin();
        }
        if (Input.GetKeyDown(KeyCode.F10))
        {
            ShowPanel(!_showSettings);
        }

    }

    public static void SanitizeAll()
    {
        int n = 0;
        foreach (Image img in Object.FindObjectsOfType<Image>(true))
        {
            if (img != null && img.enabled && img.sprite == null)
            {
                img.enabled = false;
                n++;
            }
        }
        foreach (RawImage raw in Object.FindObjectsOfType<RawImage>(true))
        {
            if (raw != null && raw.enabled && raw.texture == null)
            {
                raw.enabled = false;
                n++;
            }
        }
        if (n != _lastNullCount)
        {
            _lastNullCount = n;
            Debug.Log("[SDGBCLEAN] null graphics disabled=" + n);
        }
    }

    private void SanitizeNullGraphics() { SanitizeAll(); }

    private void InsertCoin()
    {
        try
        {
            SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.SimulateCoinInsert();
            Debug.Log("[SDGBSIM] coin inserted");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("[SDGBSIM] coin failed: " + e.Message);
        }
    }

        private UnityEngine.UIElements.UIDocument menu;
    private UnityEngine.UIElements.PanelSettings panel;
    private int lastWidth,lastHeight;
    private static bool modal;
    private static int closeFrame=-5;
    private void ShowPanel(bool open)
    {
        _showSettings=open;
        if(!open){
            if(modal && MobileTouchPanelBridge.Instance)MobileTouchPanelBridge.Instance.Save();
            if(menu)menu.rootVisualElement.style.display=UnityEngine.UIElements.DisplayStyle.None;
            modal=false;closeFrame=Time.frameCount;
            return;
        }
        var bridge=MobileTouchPanelBridge.Instance;
        if(!bridge)return;
        var tree=Resources.Load<UnityEngine.UIElements.VisualTreeAsset>("WeilTouchMenu");
        var template=Resources.Load<UnityEngine.UIElements.PanelSettings>("AndroidSettingsMenuPanelSettings");
        if(!tree||!template)return; // Source-only installs retain the original debug menu.
        if(!menu){
            var host=new GameObject("Touch settings");
            host.transform.SetParent(transform,false);
            panel=Instantiate(template);
            menu=host.AddComponent<UnityEngine.UIElements.UIDocument>();
            menu.panelSettings=panel;
        }
        modal=true;
        var root=menu.rootVisualElement;
        root.style.display=UnityEngine.UIElements.DisplayStyle.Flex;
        root.Clear();tree.CloneTree(root);
        var overlay=root.Q("SettingsOverlay");
        overlay.AddToClassList("settings-overlay--open");
        overlay.EnableInClassList("settings-overlay--dark",PlayerPrefs.GetInt("Launcher.DarkTheme",0)!=0);
        ResizePanel();
        var profile=bridge.Profile;
        void Switch(string id,bool initial,System.Action<bool> set){
            var toggle=root.Q<UnityEngine.UIElements.Toggle>(id);
            toggle.SetValueWithoutNotify(initial);
            toggle.RegisterValueChangedCallback(e=>set(e.newValue));
        }
        void Range(string id,float initial,System.Action<float> set,string unit,bool integral=true){
            var slider=root.Q<UnityEngine.UIElements.Slider>(id);
            var label=root.Q<UnityEngine.UIElements.Label>(id+"Value");
            slider.lowValue=Mathf.Min(slider.lowValue,initial);
            slider.highValue=Mathf.Max(slider.highValue,initial);
            void Display(float x){if(label!=null)label.text=x.ToString(integral?"0":"0.00")+unit;}
            slider.SetValueWithoutNotify(initial);Display(initial);
            slider.RegisterValueChangedCallback(e=>{
                float x=integral?Mathf.Round(e.newValue):e.newValue;
                slider.SetValueWithoutNotify(x);set(x);Display(x);
            });
        }
        Switch("TwoFingerButtonMapping",profile.TwoFinger,v=>profile.TwoFinger=v);
        Switch("TouchEffectEnabled",profile.Contact,v=>profile.Contact=v);
        Switch("FpsOverlay",fpsOn,v=>{fpsOn=v;PlayerPrefs.SetInt("Weil.FPS",v?1:0);});
        Switch("TouchRingVisible",profile.Visible,v=>profile.Visible=v);
        Switch("TouchRingEnabled",profile.Ring,v=>profile.Ring=v);
        Switch("DynamicTouchSize",profile.Dynamic,v=>profile.Dynamic=v);
        Switch("DynamicTouchMotionEnabled",profile.Motion,v=>profile.Motion=v);
        Switch("TouchGrowEnabled",profile.Grow,v=>profile.Grow=v);
        Range("TouchRadius",profile.Radius,v=>profile.Radius=v," PX");
        Range("TouchInputDelayFrames",profile.Delay,v=>profile.Delay=(int)v," F");
        Range("TouchRingExpansion",profile.Expansion,v=>profile.Expansion=v," PX");
        Range("TouchRingSafety",profile.Safety,v=>profile.Safety=v," PX");
        Range("TouchGrowMilliseconds",profile.GrowMs,v=>profile.GrowMs=v," MS");
        Range("DynamicTouchSizeSpeedMultiplier",profile.SpeedMultiplier,v=>profile.SpeedMultiplier=v," X",false);
        Range("DynamicTouchSizeTurningMultiplier",profile.TurnMultiplier,v=>profile.TurnMultiplier=v," X",false);
        void Bind(string key,System.Action action){root.Q<UnityEngine.UIElements.Button>(key).clicked+=action;}
        void Page(bool more){
            root.Q("MainPage").EnableInClassList("settings-page--active",!more);
            root.Q("MainPage").EnableInClassList("settings-page--hidden",more);
            root.Q("MoreSettingsPage").EnableInClassList("settings-page--hidden",!more);
        }
        Bind("MainMore",()=>Page(true));Bind("BackButton",()=>Page(false));
        Bind("Backdrop",()=>ShowPanel(false));
        Bind("MainLayout",()=>{ShowPanel(false);editing=true;});
        Bind("MainTest",()=>{ShowPanel(false);InputManager.PulseVirtualSystem(InputManager.SystemButtonSetting.ButtonTest);});
        Bind("MainService",()=>{ShowPanel(false);InputManager.PulseVirtualSystem(InputManager.SystemButtonSetting.ButtonService);});
        foreach(string id in new[]{"MainRestart","MainSkip"}){
            root.Q(id).SetEnabled(GameManager.IsInGame);
            Bind(id,()=>{
                if(!GameManager.IsInGame)return;
                var gp=Singleton<GamePlayManager>.Instance;
                for(int i=0;i<2;i++){
                    if(!Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry||gp.GetGameScore(i)==null)continue;
                    if(id=="MainRestart"){gp.SetQuickRetryFrag(true);break;}
                    gp.SetTrackSkipFlag(i);
                }
                ShowPanel(false);
            });
        }
        WeilLauncher.PrepareSections(root);
        Range("DynamicTouchSizeFullSpeedCmPerSecond",profile.FullCm,v=>profile.FullCm=v," CM/S",false);
        Range("DynamicTouchSizeFullSpeedScreenFraction",profile.FullHeight,v=>profile.FullHeight=v," X",false);
        Range("DynamicTouchSizeMinSampleDistancePixels",profile.MinSegment,v=>profile.MinSegment=v," PX",false);
        Range("DynamicTouchSizeTurningWindowSeconds",profile.Window,v=>profile.Window=v," S",false);
        Range("DynamicTouchSizeTurningThresholdDegrees",profile.Threshold,v=>profile.Threshold=v," °",false);
        Range("DynamicTouchSizeSpeedRiseSharpness",profile.Rise,v=>profile.Rise=v," ",false);
        Range("DynamicTouchSizeSpeedFallSharpness",profile.Fall,v=>profile.Fall=v," ",false);
        root.Q("RestartIcon").style.backgroundImage=new StyleBackground(Icon("refresh"));
        root.Q("SkipIcon").style.backgroundImage=new StyleBackground(Icon("fast_forward"));
        root.Q("TestIcon").style.backgroundImage=new StyleBackground(Icon("experiment"));
        root.Q("ServiceIcon").style.backgroundImage=new StyleBackground(Icon("experiment"));
        root.Q("LayoutIcon").style.backgroundImage=new StyleBackground(Icon("dashboard_2_edit"));
        root.Q("MoreIcon").style.backgroundImage=new StyleBackground(Icon("settings"));
        root.Q("BackIcon").style.backgroundImage=new StyleBackground(Icon("arrow_back"));
    }
    private void ResizePanel(){
        lastWidth=Screen.width;lastHeight=Screen.height;
        bool portrait=lastWidth<lastHeight;menu.rootVisualElement.Q("SettingsOverlay").EnableInClassList("settings-overlay--portrait",portrait);
        panel.referenceResolution=portrait?new Vector2Int(600,1000):new Vector2Int(1200,800);
        panel.match=portrait?0:1;
        menu.rootVisualElement.Q("SettingsPanel").style.width=UnityEngine.UIElements.Length.Percent(portrait?100:Mathf.Clamp(560f*lastHeight/Mathf.Max(1,lastWidth)/8f,42,100));
    }
    private void OnDestroy(){modal=false;_showSettings=false;if(panel)Destroy(panel);}

    private void OnGUI()
    {
        if(loginField.Visible){loginField.Draw();return;}
        if(modal)return;
        if(fpsOn)GUI.Label(new Rect(Screen.width-110,8,105,28),Mathf.RoundToInt(1f/Mathf.Max(Time.smoothDeltaTime,.001f))+" FPS");
        if(editing && GUI.Button(new Rect(Screen.width/2-90,Screen.height-64,180,54),"SAVE LAYOUT")){editing=false;PlayerPrefs.Save();}
        var matrix=GUI.matrix;
        float scale=Scale;
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        try { DrawControls(Screen.height/scale); }
        finally { GUI.matrix=matrix; }
    }
    private void DrawControls(float h)
    {
        if(!_showSettings||modal)return;
        float y=h-542;
        GUI.Box(new Rect(16,y,420,464),"INPUT  /  maiconf.ini");
        GUI.Label(new Rect(32,y+35,120,28),"Volume");
        AudioListener.volume=_volume=GUI.HorizontalSlider(new Rect(157,y+40,250,30),_volume,0,1);
        var bridge=MobileTouchPanelBridge.Instance;if(!bridge)return;
        var p=bridge.Profile;
        bool Toggle(float x,float top,string label,bool on) {
            if(GUI.Button(new Rect(x,y+top,186,34),label+(on?"  ON":"  OFF")))return !on;
            return on;
        }
        p.Dynamic=Toggle(32,72,"Dynamic size",p.Dynamic);
        p.Motion=Toggle(232,72,"Speed / turns",p.Motion);
        p.Grow=Toggle(32,113,"Press growth",p.Grow);
        p.Contact=Toggle(232,113,"Contact circles",p.Contact);
        p.Ring=Toggle(32,154,"Touch ring",p.Ring);
        p.Visible=Toggle(232,154,"Show ring",p.Visible);
        GUI.Label(new Rect(32,y+200,149,24),"Radius "+p.Radius.ToString("0")+" px");
        p.Radius=GUI.HorizontalSlider(new Rect(157,y+206,250,26),p.Radius,0,256);
        GUI.Label(new Rect(32,y+234,149,24),"Delay "+p.Delay+" frames");
        p.Delay=Mathf.RoundToInt(GUI.HorizontalSlider(new Rect(157,y+240,250,26),p.Delay,0,10));
        bridge.Areas=Toggle(32,270,"Live areas",bridge.Areas);
        GUI.Label(new Rect(32,y+354,388,38),bridge.Status);
        if(GUI.Button(new Rect(32,y+402,186,40),"RELOAD"))bridge.Reload(true);
        if(GUI.Button(new Rect(232,y+402,186,40),"SAVE")){
            PlayerPrefs.SetFloat("SDGB.VOLUME",_volume);PlayerPrefs.Save();bridge.Save();
        }
    }
    static readonly Rect[] hits=new Rect[5];
    readonly RectTransform[] keys=new RectTransform[5];
    readonly Vector2[] offsets=new Vector2[5];
    static bool editing;
    bool fpsOn;
    static Sprite Icon(string name){
        return Resources.Load<Sprite>("AndroidSimulationControls/"+name+((name=="paid"||name=="contactless")?"":"_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24"));
    }
    void BuildHud(){
        fpsOn=PlayerPrefs.GetInt("Weil.FPS")==1;
        var canvas=new GameObject("Cabinet controls",typeof(Canvas)).GetComponent<Canvas>();
        canvas.transform.SetParent(transform,false);
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=32100;
        for(int i=0;i<5;i++){
            string caption=new[]{"","COIN","CARD","1P","2P"}[i];
            var key=keys[i]=new GameObject(i==0?"Menu":caption,typeof(RectTransform)).GetComponent<RectTransform>();
            key.SetParent(canvas.transform,false);key.anchorMin=key.anchorMax=Vector2.zero;
            key.sizeDelta=Vector2.one*(i==0?64:112);
            var icon=new GameObject("Icon",typeof(Image)).GetComponent<Image>();
            icon.transform.SetParent(key,false);
            icon.sprite=Icon(new[]{"more_vert","paid","contactless","play_arrow","play_arrow"}[i]);
            icon.raycastTarget=false;icon.enabled=icon.sprite!=null;icon.preserveAspect=true;
            icon.rectTransform.sizeDelta=Vector2.one*(i==0?36:58);
            icon.rectTransform.anchoredPosition=Vector2.up*(i==0?0:12);
            if(i==3)icon.transform.localRotation=Quaternion.Euler(0,0,180);
            icon.color=i==3?new Color32(33,150,243,255):i==4?new Color32(244,67,54,255):new Color32(227,227,227,255);
            offsets[i]=new Vector2(PlayerPrefs.GetFloat("KeyX"+i),PlayerPrefs.GetFloat("KeyY"+i));
            if(i==0)continue;
            var label=new GameObject("Label",typeof(UnityEngine.UI.Text)).GetComponent<UnityEngine.UI.Text>();
            label.transform.SetParent(key,false);
            label.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize=22;label.alignment=TextAnchor.MiddleCenter;label.text=caption;
            label.color=icon.color;label.raycastTarget=false;
            label.rectTransform.sizeDelta=new Vector2(110,34);label.rectTransform.anchoredPosition=Vector2.down*40;
        }
    }
    static int Hit(Vector2 point){
        for(int i=0;i<5;i++)if(hits[i].Contains(point))return i;
        return -1;
    }
    readonly System.Collections.Generic.Dictionary<int,int> owners=new System.Collections.Generic.Dictionary<int,int>();
    void PollKey(int finger,Vector2 pos,bool began,bool ended,bool cancelled){
        if(began){
            int index=Hit(pos);if(index<0)return;
            owners[finger]=index;
        }
        if(!owners.TryGetValue(finger,out int i))return;
        if(editing && i>=3 && !cancelled){
            var delta=pos-hits[i].center;
            offsets[i]+=new Vector2(delta.x/Screen.width,delta.y/Screen.height);
            PlayerPrefs.SetFloat("KeyX"+i,offsets[i].x);PlayerPrefs.SetFloat("KeyY"+i,offsets[i].y);
        }
        if(!ended)return;
        owners.Remove(finger);
        if(!cancelled&&!editing&&hits[i].Contains(pos)){
            if(i==0)ShowPanel(!_showSettings);
            if(i==1)InsertCoin();
            if(i==1||i==2)loginField.Open();
        }
    }
    void ReleaseKeys(){
        owners.Clear();
        for(int k=0;k<2;k++)InputManager.SetVirtualSelect(k,false);
    }
    void OnDisable(){loginField.Clear();ReleaseKeys();editing=false;}
    void OnApplicationFocus(bool active){if(!active)ReleaseKeys();}
    void UpdateHud(){
        float w=Screen.width,h=Screen.height,s=Mathf.Sqrt(w*h/(1920f*1080));
        for(int i=0;i<5;i++){
            var key=keys[i];
            bool show=!modal&&(i!=1&&i!=2||(!GameManager.IsInGame&&GameManager.IsCoinAcceptable));
            key.gameObject.SetActive(show);
            if(!show){hits[i]=default;continue;}
            var center=i<3?new Vector2(92*s,h-(68+132*i+24*Mathf.Min(i,1))*s):
                h>w?new Vector2(i==3?56*s:w-56*s,h*.65f):new Vector2(w*.5f+(i==3?-76:76),h-96);
            center+=Vector2.Scale(offsets[i],new Vector2(w,h));
            Vector2 size=key.sizeDelta*s;
            center.x=Mathf.Clamp(center.x,size.x/2,w-size.x/2);
            center.y=Mathf.Clamp(center.y,size.y/2,h-size.y/2);
            key.anchoredPosition=center;key.localScale=Vector3.one*s;
            hits[i]=new Rect(center-size*.5f,size);
        }
        if(modal){ReleaseKeys();return;}
        if(Input.touchCount>0){
            owners.Remove(-1);
            for(int j=0;j<Input.touchCount;j++){
                var t=Input.GetTouch(j);bool cancel=t.phase==UnityEngine.TouchPhase.Canceled;
                PollKey(t.fingerId,t.position,t.phase==UnityEngine.TouchPhase.Began,cancel||t.phase==UnityEngine.TouchPhase.Ended,cancel);
            }
        }else{
            if(!Input.GetMouseButton(0)&&!Input.GetMouseButtonUp(0))owners.Clear();
            PollKey(-1,Input.mousePosition,Input.GetMouseButtonDown(0),Input.GetMouseButtonUp(0),false);
        }
        for(int k=0;k<2;k++)InputManager.SetVirtualSelect(k,!editing&&!modal&&owners.ContainsValue(3+k));
    }

}


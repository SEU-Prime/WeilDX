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
    private static bool _showSettings;
    private static float Scale => Mathf.Min(1f, Screen.width/460f, Screen.height/560f);
    public static bool BlocksTouch(Vector2 p) {
        if(modal || Time.frameCount<=closeFrame+1)return true;
        p/=Scale;
        return (p.x<=252 && p.y<=74) || (_showSettings && p.x<=440 && p.y<=548);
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
        Debug.Log("[SDGBSIM] controls start");
        _volume = PlayerPrefs.GetFloat("SDGB.VOLUME",AudioListener.volume);
        AudioListener.volume = _volume;
    }

    private void Update()
    {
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
        Switch("TouchEffectEnabled",profile.Contact,v=>profile.Contact=v);
        Switch("Areas",bridge.Areas,v=>bridge.Areas=v);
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
        Range("Volume",_volume,v=>AudioListener.volume=_volume=v,"",false);
        var status=root.Q<UnityEngine.UIElements.Label>("Status");
        status.text="F8  CONTACTS    /    F10  CLOSE";
        void Bind(string key,System.Action action){root.Q<UnityEngine.UIElements.Button>(key).clicked+=action;}
        Bind("Close",()=>ShowPanel(false));Bind("Backdrop",()=>ShowPanel(false));
        Bind("Save",()=>{
            PlayerPrefs.SetFloat("SDGB.VOLUME",_volume);PlayerPrefs.Save();bridge.Save();
            if(bridge.Status.StartsWith("Save:"))status.text=bridge.Status;else ShowPanel(false);
        });
        Bind("Reload",()=>{bridge.Reload(true);ShowPanel(true);});
        Bind("Recent",()=>{bridge.Recent();if(bridge.Replaying)ShowPanel(false);else status.text=bridge.Status;});
        Bind("Latest",()=>{bridge.Latest();if(bridge.Replaying)ShowPanel(false);else status.text=bridge.Status;});
        Bind("Stop",()=>{bridge.StopReplay();status.text=bridge.Status;});
    }
    private void ResizePanel(){
        lastWidth=Screen.width;lastHeight=Screen.height;
        bool portrait=lastWidth<lastHeight;
        panel.referenceResolution=portrait?new Vector2Int(600,1000):new Vector2Int(1200,800);
        panel.match=portrait?0:1;
        menu.rootVisualElement.Q("SettingsPanel").style.width=UnityEngine.UIElements.Length.Percent(portrait?100:Mathf.Clamp(560f*lastHeight/Mathf.Max(1,lastWidth)/8f,42,100));
    }
    private void OnDestroy(){modal=false;_showSettings=false;if(panel)Destroy(panel);}

    private void OnGUI()
    {
        if(modal)return;
        var matrix=GUI.matrix;
        float scale=Scale;
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        try { DrawControls(Screen.height/scale); }
        finally { GUI.matrix=matrix; }
    }
    private void DrawControls(float h)
    {
        if(GUI.Button(new Rect(16,h-68,110,52),"COIN"))InsertCoin();
        if(GUI.Button(new Rect(132,h-68,110,52),"SETTINGS"))ShowPanel(!_showSettings);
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
        if(GUI.Button(new Rect(232,y+270,186,34),"Replay last 10 s"))bridge.Recent();
        if(GUI.Button(new Rect(32,y+311,186,34),"Latest .luomireplay"))bridge.Latest();
        if(GUI.Button(new Rect(232,y+311,186,34),"Stop replay"))bridge.StopReplay();
        GUI.Label(new Rect(32,y+354,388,38),bridge.Status);
        if(GUI.Button(new Rect(32,y+402,186,40),"RELOAD"))bridge.Reload(true);
        if(GUI.Button(new Rect(232,y+402,186,40),"SAVE")){
            PlayerPrefs.SetFloat("SDGB.VOLUME",_volume);PlayerPrefs.Save();bridge.Save();
        }
    }
}

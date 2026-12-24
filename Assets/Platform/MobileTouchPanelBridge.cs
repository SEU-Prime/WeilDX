using System;
using System.Collections.Generic;
using System.IO;
using Manager;
using Manager.Replay;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
public sealed class MobileTouchPanelBridge : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureInstance(){
        if(!FindFirstObjectByType<MobileTouchPanelBridge>()){
            var go=new GameObject("MobileTouchPanelBridge");
            DontDestroyOnLoad(go);go.AddComponent<MobileTouchPanelBridge>();
        }
    }

    public static MobileTouchPanelBridge Instance { get; private set; }
    public CabinetTouchProfile Profile { get; private set; } = new CabinetTouchProfile();
    public readonly Dictionary<int,CabinetTouchProfile.Finger> Fingers=new Dictionary<int,CabinetTouchProfile.Finger>();
    public string Status {get;private set;}="";
    public readonly ulong[] Display=new ulong[2];
    readonly ulong[] masks=new ulong[2];
    readonly List<int> stale=new List<int>();
    readonly Queue<Frame> delay=new Queue<Frame>(12);
    readonly Queue<Frame> history=new Queue<Frame>(1600);
    readonly Queue<Frame> playback=new Queue<Frame>();
    float nextCheck,epoch,end;
    long stamp=-1;
    uint counter;
    int lastDelay;
    TouchAreaOverlay overlay;

    public struct Frame {
        public float Time;
        public ulong Left,Right;
        public Frame(float time,ulong p1,ulong p2){Time=time;Left=p1;Right=p2;}
    }
    public bool Replaying { get; private set; }
    public bool Areas;
    public Frame Delayed(Frame current,int frames){
        if(lastDelay!=frames){delay.Clear();lastDelay=frames;}
        delay.Enqueue(current);
        return delay.Count>frames?delay.Dequeue():default;
    }
    void Awake(){
        Instance=this; Reload(true);
        overlay=TouchAreaOverlay.Create(transform,this);
    }
    void OnDestroy(){if(Instance==this)Instance=null;}
    public void Reload(bool force){
        string path=CabinetTouchProfile.ConfigPath;
        try{
            long changed=File.Exists(path)?File.GetLastWriteTimeUtc(path).Ticks:0;
            if(!force && changed==stamp)return;
            var next=CabinetTouchProfile.Parse(changed==0?Array.Empty<string>():File.ReadAllLines(path));
            ClearMapping();Profile=next;stamp=changed;delay.Clear();Fingers.Clear();
            Status=changed==0?"Defaults (no maiconf.ini)":"Input profile loaded";
            UnityEngine.Debug.Log("[SDGBTOUCH] radius="+next.Radius+" dynamic="+next.Dynamic+" ring="+next.Ring+" visible="+next.Visible+" delay="+next.Delay);
        }catch(Exception e){Status="Config: "+e.Message;}
    }
    public void Save(){
        try{Profile.Save(CabinetTouchProfile.ConfigPath);Reload(true);}
        catch(Exception e){Status="Save: "+e.Message;}
    }
    void OnApplicationFocus(bool focus){
        if(focus){nextCheck=0;return;}
        ResetContacts();
    }
    void OnDisable(){ResetContacts();}
    void ResetContacts(){
        ClearMapping();Fingers.Clear();delay.Clear();counter++;
        for(uint i=0;i<2;i++)InputManager.SetNewTouchPanel(i,0,counter);
    }

    // Count the end position of each distinct contact, not intermediate samples of its swept disc.
    readonly int[] firstMask=new int[2], doubleMask=new int[2], pendingMask=new int[2], heldMask=new int[2];
    public void AddContact(int player,int areas){
        doubleMask[player]|=firstMask[player]&areas&255;
        firstMask[player]|=areas&255;
    }
    public void ReadTwoFinger(int player,out int held,out int down){
        held=Profile.TwoFinger?pendingMask[player]:0;
        down=held&~heldMask[player];
        heldMask[player]=held;
        pendingMask[player]=Profile.TwoFinger?doubleMask[player]:0;
    }
    void ClearMapping(){
        for(int i=0;i<2;i++)firstMask[i]=doubleMask[i]=pendingMask[i]=heldMask[i]=0;
    }
    void Sample(int id,Vector2 position,bool begin,bool finish,Rect view){
        if(begin||finish)Fingers.Remove(id);
        if(finish||!view.Contains(position)||SDGBSimulationControls.BlocksTouch(position))return;
        bool fresh=!Fingers.TryGetValue(id,out var finger);
        if(fresh)Fingers[id]=finger=new CabinetTouchProfile.Finger();
        var old=fresh?position:finger.Position;
        float oldRadius=finger.Radius;
        float radius=finger.Step(Profile,position,Time.unscaledTime,Screen.dpi,view.height);
        finger.Seen=Time.frameCount;
        int player=position.x<view.center.x?0:1;
        if((old.x<view.center.x)!=(position.x<view.center.x))old=position;
        MouseTouchPanel panel=InputManager.MouseTouchPanel[player];
        if(!panel)return;
        int steps=Mathf.Clamp(Mathf.CeilToInt(Vector2.Distance(old,position)/Mathf.Max(8f,radius)),1,24);
        int finalAreas=0;
        for(int j=1;j<=steps;j++){
            float t=(float)j/steps;
            Vector2 p=Vector2.Lerp(old,position,t);
            float r=Mathf.Lerp(oldRadius,radius,t);
            masks[player]|=Profile.RingMask(view,player,p,r);
            if(Profile.Ring && Vector2.Distance(p,CabinetTouchProfile.Center(view,player))>view.width*.25f)continue;
            for(int k=0;k<(r>0?9:1);k++){
                var q=p;
                if(k>0){float a=(k-1)*Mathf.PI*.25f;q+=r*new Vector2(Mathf.Cos(a),Mathf.Sin(a));}
                if(panel.IsInside(q,out var area)&&(int)area>=0&&(int)area<34){
                    masks[player]|=1UL<<(int)area;
                    if(j==steps && (int)area<8)finalAreas|=1<<(int)area;
                }
            }
        }
        if(Profile.TwoFinger)AddContact(player,finalAreas);
    }

    void Update(){
        float now=Time.unscaledTime;
        if(now>=nextCheck){nextCheck=now+1;Reload(false);}
        masks[0]=masks[1]=0;
        for(int i=0;i<2;i++)firstMask[i]=doubleMask[i]=0;
        var camera=Camera.main;
        if(camera){
            Rect view=camera.pixelRect;
            if(Input.touchCount>0){
                for(int i=0;i<Input.touchCount;i++){
                    var t=Input.GetTouch(i);
                    Sample(t.fingerId,t.position,t.phase==TouchPhase.Began,t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled,view);
                }
            }else if(Input.GetMouseButton(0))Sample(-1,Input.mousePosition,Input.GetMouseButtonDown(0),false,view);
        }
        stale.Clear();
        foreach(var pair in Fingers)if(pair.Value.Seen!=Time.frameCount)stale.Add(pair.Key);
        foreach(int id in stale)Fingers.Remove(id);
        var live=Delayed(new Frame(now,masks[0],masks[1]),Profile.Delay);
        counter++;
        InputManager.SetNewTouchPanel(0,live.Left,counter);
        InputManager.SetNewTouchPanel(1,live.Right,counter);
        live.Time=now;history.Enqueue(live);
        while(history.Count>2048||history.Peek().Time<now-10)history.Dequeue();
        Present(live,now);
        if(overlay)overlay.Refresh();
    }

    public void Present(Frame live,float now){
        if(Replaying && now>end)StopReplay();
        if(!Replaying){Display[0]=live.Left;Display[1]=live.Right;return;}
        ulong left=0,right=0;
        // Preserve down-only samples even when playback is slower than the recording.
        while(playback.Count>0 && playback.Peek().Time<=now-epoch){
            var f=playback.Dequeue();left|=f.Left;right|=f.Right;
            last=f;
        }
        Display[0]=left|last.Left; Display[1]=right|last.Right;
    }
    Frame last;
    public void StopReplay(){playback.Clear();last=default;Replaying=false;Status="Live";}
    void Begin(float duration){
        epoch=Time.unscaledTime;end=epoch+duration+.15f;Replaying=playback.Count>0;
        Status=Replaying?"Touch replay (visual only)":"No frames";
    }
    public void Recent(){
        StopReplay();if(history.Count==0)return;
        float first=history.Peek().Time;
        foreach(var f in history)playback.Enqueue(new Frame(f.Time-first,f.Left,f.Right));
        Begin(Time.unscaledTime-first);
    }
    public void Latest(){
        try{
            var dir=new DirectoryInfo(Path.Combine(Application.persistentDataPath,"Replays"));
            FileInfo newest=null;
            if(dir.Exists)foreach(var f in dir.EnumerateFiles("*.luomireplay"))
                if(newest==null||f.LastWriteTimeUtc>newest.LastWriteTimeUtc)newest=f;
            if(newest==null){Status="No .luomireplay in Replays";return;}
            LoadReplay(newest.FullName);
        }catch(Exception e){Status=e.Message;}
    }
    public bool LoadReplay(string file){
        StopReplay();
        if(!ReplayStorage.TryRead(file,out var doc)){Status="Invalid replay";return false;}
        long first=-1,lastTime=0;
        foreach(var c in doc.Chunks)foreach(var f in c.Frames){
            if(f.TimeMicroseconds<0||f.TimeMicroseconds<lastTime)continue;
            if(first<0)first=f.TimeMicroseconds;
            lastTime=f.TimeMicroseconds;
            playback.Enqueue(new Frame((lastTime-first)*.000001f,
                f.PanelHeldPlayerOne|f.PanelDownPlayerOne,f.PanelHeldPlayerTwo|f.PanelDownPlayerTwo));
        }
        Begin((lastTime-first)*.000001f);
        return Replaying;
    }
}

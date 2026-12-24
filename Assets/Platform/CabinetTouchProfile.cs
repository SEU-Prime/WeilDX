using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using UnityEngine;

// Same Input keys and path convention as LuoMi170 LauncherConfigStore.
public sealed class CabinetTouchProfile
{
    public float Radius=32, GrowMs=80, SpeedMultiplier=1.25f, TurnMultiplier=1.25f;
    public float FullCm=70, FullHeight=2.4f, MinSegment=12, Window=.35f, Threshold=100, Rise=32, Fall=12;
    public float Expansion=60, Safety=10;
    public bool TwoFinger, Dynamic, Motion=true, Grow=true, Ring=true, Visible, Contact=true;
    public int Delay;
    public static string ConfigPath {
        get {
#if UNITY_EDITOR
            return Path.GetFullPath("maiconf.ini");
#elif UNITY_ANDROID || UNITY_IOS
            return Path.Combine(Application.persistentDataPath,"maiconf.ini");
#else
            return Path.GetFullPath(Path.Combine(Application.dataPath,"..","maiconf.ini"));
#endif
        }
    }

    static readonly StringComparer Eq = StringComparer.OrdinalIgnoreCase;
    public static CabinetTouchProfile Parse(string[] lines) {
        var kv=new Dictionary<string,string>(Eq);
        bool active=false;
        foreach (string row in lines) {
            string line=row.Trim().TrimStart('\uFEFF');
            if(line.StartsWith("[")){active=Eq.Equals(line,"[Input]");continue;}
            int split=line.IndexOf('=');
            if(active && split>0)kv[line.Substring(0,split).Trim()]=line.Substring(split+1).Split(';','#')[0].Trim();
        }
        float Read(string key,float fallback,float min,float max) {
            if(!kv.TryGetValue(key,out string v)||!float.TryParse(v,NumberStyles.Float,CultureInfo.InvariantCulture,out float n)
              ||float.IsInfinity(n)||float.IsNaN(n))return fallback;
            return Mathf.Clamp(n,min,max);
        }
        bool Flag(string key,bool fallback) {
            if(!kv.TryGetValue(key,out string v))return fallback;
            if(v=="1"||Eq.Equals(v,"on")||Eq.Equals(v,"true"))return true;
            if(v=="0"||Eq.Equals(v,"off")||Eq.Equals(v,"false"))return false;
            return fallback;
        }
        const string d="DynamicTouchSize";
        return new CabinetTouchProfile {
            Radius=Read("TouchRadius",32,0,256), Grow=Flag("TouchGrowEnabled",true),
            GrowMs=Read("TouchGrowMilliseconds",80,1,500), Dynamic=Flag(d,false),
            Motion=Flag("DynamicTouchMotionEnabled",true),
            SpeedMultiplier=Read(d+"SpeedMultiplier",1.25f,1,2),TurnMultiplier=Read(d+"TurningMultiplier",1.25f,1,2),
            FullCm=Read(d+"FullSpeedCmPerSecond",70,10,200),FullHeight=Read(d+"FullSpeedScreenFraction",2.4f,.5f,6),
            MinSegment=Read(d+"MinSampleDistancePixels",12,1,40),Window=Read(d+"TurningWindowSeconds",.35f,.05f,1.5f),
            Threshold=Read(d+"TurningThresholdDegrees",100,15,180),Rise=Read(d+"SpeedRiseSharpness",32,1,80),
            Fall=Read(d+"SpeedFallSharpness",12,1,80),Expansion=Read("TouchRingExpansion",60,0,512),
            Safety=Read("TouchRingSafety",10,0,256),Ring=Flag("TouchRingEnabled",true),
            TwoFinger=Flag("TwoFingerButtonMapping",false),Visible=Flag("TouchRingVisible",false),Contact=Flag("TouchEffectEnabled",!Flag("HideTouchCircle",false)),
            Delay=(int)Read("TouchInputDelayFrames",0,0,10)
        };
    }

    public void Save(string file) {
        // Patch only the exposed controls, preserving unrelated launcher keys.
        var values=new Dictionary<string,string>(Eq) {
            ["DynamicTouchSize"]=Dynamic?"1":"0",["DynamicTouchMotionEnabled"]=Motion?"1":"0",
            ["TouchRingVisible"]=Visible?"1":"0",["TouchRingEnabled"]=Ring?"1":"0",
            ["TwoFingerButtonMapping"]=TwoFinger?"1":"0",["TouchEffectEnabled"]=Contact?"1":"0",["TouchGrowEnabled"]=Grow?"1":"0",
            ["TouchRadius"]=Radius.ToString(CultureInfo.InvariantCulture),
            ["TouchInputDelayFrames"]=Delay.ToString(CultureInfo.InvariantCulture)
        };
        var rows=File.Exists(file)?new List<string>(File.ReadAllLines(file)):new List<string>();
        int start=rows.FindIndex(s=>Eq.Equals(s.Trim(),"[Input]"));
        if(start<0){start=rows.Count;rows.Add("[Input]");}
        int end=start+1;
        var seen=new HashSet<string>(Eq);
        while(end<rows.Count&&!rows[end].TrimStart().StartsWith("[")){
            int i=rows[end].IndexOf('=');
            if(i>0) {
                string key=rows[end].Substring(0,i).Trim();
                if(values.TryGetValue(key,out var value)){
                    int comment=rows[end].IndexOfAny(new[]{';','#'},i+1);
                    rows[end]=rows[end].Substring(0,i+1)+value+(comment>=0?" "+rows[end].Substring(comment):"");
                    seen.Add(key);
                }
            }
            end++;
        }
        foreach(var pair in values)if(!seen.Contains(pair.Key))rows.Insert(end++,pair.Key+"="+pair.Value);
        string tmp=file+"."+Guid.NewGuid().ToString("N")+".tmp";
        try {
            File.WriteAllLines(tmp,rows);
            if(File.Exists(file))File.Replace(tmp,file,null);else File.Move(tmp,file);
        } finally {if(File.Exists(tmp))File.Delete(tmp);}
    }

    public sealed class Finger {
        public Vector2 Position;
        public float Radius;
        public int Seen;
        Vector2 sample,dir;
        float start,previous,speed,turn;
        bool started;
        public float Step(CabinetTouchProfile c,Vector2 p,float now,float dpi,float height) {
            if(!started){start=previous=now;sample=Position=p;started=true;}
            float dt=Mathf.Max(0,now-previous);
            float v=dt>.0001f?Vector2.Distance(p,Position)/dt:0;
            speed=Mathf.Lerp(speed,v,1-Mathf.Exp(-(v>speed?c.Rise:c.Fall)*dt));
            turn=Mathf.Max(0,turn-dt*c.Threshold/c.Window);
            Vector2 segment=p-sample;
            if(segment.sqrMagnitude>=c.MinSegment*c.MinSegment){
                Vector2 next=segment.normalized;
                if(dir.sqrMagnitude>.5f)turn=Mathf.Min(c.Threshold,turn+Vector2.Angle(dir,next));
                dir=next;sample=p;
            }
            float r=c.Radius;
            if(c.Dynamic && c.Motion){
                float full=dpi>1?dpi*c.FullCm/2.54f:height*c.FullHeight;
                r*=Mathf.Lerp(1,c.SpeedMultiplier,speed/Mathf.Max(1,full));
                r*=Mathf.SmoothStep(1,c.TurnMultiplier,Mathf.InverseLerp(.65f*c.Threshold,c.Threshold,turn));
            }
            previous=now;Position=p;
            Radius=c.Grow?Mathf.Lerp(Mathf.Min(10,r),r,(now-start)*1000/c.GrowMs):r;
            return Radius;
        }
    }

    public static Vector2 Center(Rect view,int player) =>
        new Vector2(view.x+view.width*(player==0?.25f:.75f),view.y+view.width*.25f);
    public float HalfSector(float outer) => Mathf.Max(.1f,22.5f-Mathf.Atan2(Safety,Mathf.Max(1,outer))*Mathf.Rad2Deg);
    public ulong RingMask(Rect view,int player,Vector2 p,float radius) {
        if(!Ring||!view.Contains(p)||player!=(p.x<view.center.x?0:1))return 0;
        Vector2 delta=p-Center(view,player);
        float inner=view.width*.25f,outer=inner+Expansion,dist=delta.magnitude;
        if(dist+radius<inner||dist-radius>outer)return 0;
        float angle=Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg;
        int sector=Mathf.FloorToInt(Mathf.Repeat(90-angle,360)/45f)&7;
        return Mathf.Abs(Mathf.DeltaAngle(angle,67.5f-45*sector))<=HalfSector(outer)?1UL<<sector:0;
    }
}

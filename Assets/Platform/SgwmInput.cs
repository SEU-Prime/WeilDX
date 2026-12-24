using System;
using UnityEngine;

// No storage, logging or network calls. The host decides whether to accept input.
public sealed class SgwmInput
{
    public static event Func<string,bool> Submitted;
    public bool Visible { get; private set; }
    string value = "";
    bool focus, invalid;
    Font font;
    const string Control = "WeilDX.SGWMID";

    public void Open() { Clear(); Visible = focus = true; }
    public void Clear() { value = ""; Visible = focus = invalid = false; }

    public bool Accept(string input, Func<string,bool> handler)
    {
        string text = (input ?? "").Trim();
        if (text.Length == 0 || text.Length > 4096 || handler == null || !handler(text))
        {
            invalid = focus = true;
            return false;
        }
        Clear();
        return true;
    }

    static void Fill(Rect r, Color color)
    {
        var old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, Color.white, 0, 8);
        GUI.color = old;
    }

    public void Draw(Func<string,bool> submit = null, Action cancel = null)
    {
        if (!Visible) return;
        GUI.depth = -1500;
        float w = Mathf.Min(522, Screen.width - 32);
        Rect r = new Rect((Screen.width-w)/2,(Screen.height-68)/2,w,68);
        Event e = Event.current;
        if (e.type == EventType.KeyDown)
        {
            if (e.keyCode == KeyCode.Escape)
            {
                e.Use(); Clear(); cancel?.Invoke(); return;
            }
            if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter)
            {
                e.Use();
                Accept(value,submit ?? Submitted);
                return;
            }
        }
        if (e.type == EventType.MouseDown && !r.Contains(e.mousePosition))
        {
            e.Use(); Clear(); cancel?.Invoke(); return;
        }
        if (!font) font = Resources.Load<Font>("Fonts/NotoSansSC-Bold");
        var style = new GUIStyle { alignment=TextAnchor.MiddleLeft, fontSize=21,
            font=font, clipping=TextClipping.Clip, wordWrap=false };
        style.normal.textColor = style.focused.textColor = new Color32(32,45,64,255);
        Fill(r,invalid ? new Color32(222,83,83,255) : new Color32(86,173,255,255));
        Fill(new Rect(r.x+2,r.y+2,w-4,64),Color.white);
        var inner = new Rect(r.x+23,r.y+3,w-46,62);
        GUI.SetNextControlName(Control);
        string next = GUI.TextField(inner,value,4096,style);
        if (next != value) invalid = false;
        value = next;
        if (focus) { GUI.FocusControl(Control); focus=false; }
        if (value.Length==0)
        {
            style.normal.textColor=new Color32(112,128,144,255);
            inner.x+=4;
            GUI.Label(inner,"输入 SGWMID",style);
        }
    }
}

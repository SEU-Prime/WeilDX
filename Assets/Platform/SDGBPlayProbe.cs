#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine.UI;
using TMPro;
using UnityEngine;
using Manager;

public class SDGBPlayProbe : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        GameObject go = new GameObject("SDGBPlayProbe");
        Object.DontDestroyOnLoad(go);
        go.AddComponent<SDGBPlayProbe>();
    }


    private static string PathOf(Transform t)
    {
        string s = t.name;
        while (t.parent != null)
        {
            t = t.parent;
            s = t.name + "/" + s;
        }
        return s;
    }

    private static void DumpUI(string label)
    {
        StringBuilder sb = new StringBuilder();
        foreach (Image img in Object.FindObjectsOfType<Image>(true))
        {
            if (img == null || !img.enabled || !img.gameObject.activeInHierarchy) continue;
            string p = PathOf(img.transform);
            Vector3[] c = new Vector3[4]; img.rectTransform.GetWorldCorners(c);
            float x = (c[0].x + c[2].x) * 0.5f, y = (c[0].y + c[2].y) * 0.5f;
            sb.AppendLine("IMG " + p + " pos=" + x.ToString("0") + "," + y.ToString("0") + " size=" + (c[2].x-c[0].x).ToString("0") + "x" + (c[2].y-c[0].y).ToString("0") + " color=" + img.color + " sprite=" + (img.sprite == null ? "NULL" : img.sprite.name));
        }
        foreach (TMP_Text t in Object.FindObjectsOfType<TMP_Text>(true))
        {
            if (t == null || !t.enabled || !t.gameObject.activeInHierarchy) continue;
            string p = PathOf(t.transform);
            Vector3[] c = new Vector3[4]; t.rectTransform.GetWorldCorners(c);
            float x = (c[0].x + c[2].x) * 0.5f, y = (c[0].y + c[2].y) * 0.5f;
            sb.AppendLine("TXT " + p + " pos=" + x.ToString("0") + "," + y.ToString("0") + " size=" + (c[2].x-c[0].x).ToString("0") + "x" + (c[2].y-c[0].y).ToString("0") + " text=[" + t.text + "] font=" + (t.font == null ? "NULL" : t.font.name) + " color=" + t.color);
        }
        File.WriteAllText("./ui_dump_" + label + ".txt", sb.ToString());
        Debug.Log("[SDGBPROBE] ui dump " + label);
    }

    private static void DumpGraphics()
    {
        StringBuilder sb = new StringBuilder();
        foreach (Image img in Object.FindObjectsOfType<Image>(true))
        {
            if (img != null && img.enabled && img.gameObject.activeInHierarchy && img.sprite == null)
            {
                sb.AppendLine("ImageNull " + PathOf(img.transform) + " color=" + img.color + " raycast=" + img.raycastTarget);
            }
        }
        foreach (RawImage raw in Object.FindObjectsOfType<RawImage>(true))
        {
            if (raw != null && raw.enabled && raw.gameObject.activeInHierarchy && raw.texture == null)
            {
                sb.AppendLine("RawNull " + PathOf(raw.transform) + " color=" + raw.color);
            }
        }
        foreach (CustomGraphic cg in Object.FindObjectsOfType<CustomGraphic>(true))
        {
            if (cg != null && cg.enabled && cg.gameObject.activeInHierarchy)
            {
                sb.AppendLine("CustomGraphic " + PathOf(cg.transform) + " color=" + cg.color);
            }
        }
        StringBuilder tb = new StringBuilder();
        foreach (TMP_Text txt in Object.FindObjectsOfType<TMP_Text>(true))
        {
            if (txt == null) continue;
            bool bad = txt.font == null || txt.fontSharedMaterial == null || txt.fontMaterial == null || txt.font.atlasTexture == null;
            if (bad)
            {
                tb.AppendLine("TMPBad " + PathOf(txt.transform) + " text=[" + txt.text + "] font=" + (txt.font == null ? "NULL" : txt.font.name) + " mat=" + (txt.fontSharedMaterial == null ? "NULL" : txt.fontSharedMaterial.name) + " atlas=" + ((txt.font != null && txt.font.atlasTexture != null) ? txt.font.atlasTexture.name : "NULL"));
            }
        }
        File.WriteAllText("./tmp_dump.txt", tb.ToString());
        File.WriteAllText("./graphics_dump.txt", sb.ToString());
        Debug.Log("[SDGBPROBE] graphics dump written");
    }

    private IEnumerator SaveManual(string path)
    {
        yield return new WaitForEndOfFrame();
        if (Camera.main == null)
        {
            Debug.LogWarning("[SDGBPROBE] no main camera");
            yield break;
        }
        int w = Screen.width;
        int h = Screen.height;
        RenderTexture rt = RenderTexture.GetTemporary(w, h, 24);
        RenderTexture prev = Camera.main.targetTexture;
        Camera.main.targetTexture = rt;
        Camera.main.Render();
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();
        Camera.main.targetTexture = prev;
        RenderTexture.active = null;
        File.WriteAllBytes(path, tex.EncodeToPNG());
        RenderTexture.ReleaseTemporary(rt);
        Object.Destroy(tex);
        Debug.Log("[SDGBPROBE] manual capture " + path + " " + w + "x" + h);
    }

    private IEnumerator TrackScreens()
    {
        var captures = new System.Collections.Generic.Dictionary<string, int>();
        string previous = "";
        int cycles = 0;
        var wait = new WaitForSecondsRealtime(1f);
        while (true)
        {
            yield return wait;
            string page = "";
            foreach (var img in Object.FindObjectsByType<Image>(FindObjectsSortMode.None))
            {
                if (!img.isActiveAndEnabled || img.canvasRenderer.cull || img.canvasRenderer.GetInheritedAlpha() < .25f || img.sprite == null) continue;
                string sprite = img.sprite.name;
                if (sprite == "UI_GAM_Text_COMBO") { page = "Combo"; break; }
                if (sprite.StartsWith("UI_ADV_Img_chara160_") && page=="") page = "Cover";
                if (sprite.StartsWith("UI_MSS_") && page=="") page = "MusicSelect";
                if (sprite.StartsWith("UI_GAM_") && page=="") page = "Game";
                if ((sprite.Contains("Volume") || sprite.Contains("Option") || sprite.Contains("Setting")) &&
                    sprite.StartsWith("UI_") && img.canvasRenderer.GetAlpha() > .25f && page != "Game")
                {
                    Vector3 p = img.transform.position;
                    if (Mathf.Abs(p.x+540f)<340 && p.y < 0 && p.y > -850) page = "Settings";
                }
            }
            cycles = previous == page ? cycles+1 : 0;
            previous = page;
            if (page == "" || (cycles != 1 && cycles != 4 && cycles != 9)) continue;
            captures.TryGetValue(page,out int n);
            if (n>=6) continue;
            captures[page] = n+1;
            string label = "Review_"+page+"_"+n;
            ScreenCapture.CaptureScreenshot(label+".png");
            DumpUI(label);
            UnityEngine.Debug.Log("[REVIEW] " + label);
        }
    }

    private IEnumerator Start()
    {
        StartCoroutine(TrackScreens());
        foreach (int second in new [] { 10, 60, 105, 125, 141, 153, 165, 180, 210, 240, 300 })
        {
            while (Time.realtimeSinceStartup < second) yield return null;
            ScreenCapture.CaptureScreenshot("debug_" + second + ".png");
            DumpGraphics();
            DumpUI(second.ToString());
            var cam = Camera.main;
            if (cam != null)
            {
                int total = 0, hits = 0;
                foreach (var btn in Object.FindObjectsByType<MeshButton>(FindObjectsSortMode.None))
                {
                    var shape = btn.targetGraphic as CustomGraphic;
                    if (!shape || shape.vertex.Count < 3) continue;
                    Vector2 center = Vector2.zero;
                    foreach (var v in shape.vertex) center += v;
                    center /= shape.vertex.Count;
                    var screen = cam.WorldToScreenPoint(shape.transform.TransformPoint(center));
                    total++;
                    if (btn.IsPointInPolygon(screen)) hits++;
                }
                UnityEngine.Debug.Log("[UI-CHECK] t=" + second + " buttons=" + hits + "/" + total + " rect=" + cam.pixelRect);
            }
        }
    }
}
#endif

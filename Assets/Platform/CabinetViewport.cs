using UnityEngine;

// Both monitor roots share a single 2160 x 1920 orthographic stage.
// Keep this camera's frustum on the stage even in a wide Game view.
[DisallowMultipleComponent, RequireComponent(typeof(Camera))]
[DefaultExecutionOrder(-2000)]
public sealed class CabinetViewport : MonoBehaviour
{
    public const float Aspect = 2160f / 1920f;
    private Camera view, bars;
    private int width, height;
    private Rect initial;

    public static Rect Fit(int w, int h)
    {
        if (w <= 0 || h <= 0) return new Rect(0, 0, 1, 1);
        float scale = Mathf.Min(w / 2160f, h / 1920f);
        float x = 2160f * scale / w, y = 1920f * scale / h;
        return new Rect((1f-x)*.5f, (1f-y)*.5f, x, y);
    }

    void Awake()
    {
        view = GetComponent<Camera>();
        initial = view.rect;
        var background = new GameObject("Cabinet letterbox");
        background.transform.SetParent(transform, false);
        bars = background.AddComponent<Camera>();
        bars.cullingMask = 0;
        bars.clearFlags = CameraClearFlags.SolidColor;
        bars.backgroundColor = Color.black;
        bars.allowHDR = false;
        bars.allowMSAA = false;
        bars.useOcclusionCulling = false;
        bars.depth = view.depth - 1;
        bars.targetDisplay = view.targetDisplay;
    }

    void OnEnable() { width = height = 0; Update(); }
    void Update()
    {
        if (view == null || view.targetTexture != null || !view.enabled)
        {
            if (bars != null) bars.enabled = false;
            width = 0;
            return;
        }
        if (width == Screen.width && height == Screen.height) return;
        width = Screen.width; height = Screen.height;
        var rect = Fit(width, height);
        view.rect = rect;
        view.aspect = Aspect;
        bars.enabled = rect.width < .99999f || rect.height < .99999f;
#if UNITY_EDITOR
        UnityEngine.Debug.Log("[UI-FIT] screen=" + width + "x" + height + " rect=" + view.pixelRect);
#endif
    }
    void OnDisable()
    {
        if (bars != null) bars.enabled = false;
        if (view != null) { view.rect = initial; view.ResetAspect(); }
    }
    void OnDestroy() { if (bars != null) Destroy(bars.gameObject); }
}

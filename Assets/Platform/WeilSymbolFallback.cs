using TMPro;
using UnityEngine;
public static class WeilSymbolFallback
{
    static TMP_FontAsset symbols;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Install()
    {
        var list = TMP_Settings.fallbackFontAssets;
        if (list == null) return;
        if (!symbols) {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            string[] names = { "Segoe UI Symbol", "Arial Unicode MS" };
#else
            string[] names = { "Noto Sans Symbols 2", "Noto Sans Symbols", "Apple Symbols" };
#endif
            foreach (string family in names) {
                var font = TMP_FontAsset.CreateFontAsset(family, "Regular", 90);
                if (!font) continue;
                if (font.HasCharacter('\u2042', false, true)) {
                    symbols = font;
                    symbols.hideFlags = HideFlags.DontSave;
                    break;
                }
                if (Application.isPlaying) Object.Destroy(font);
                else Object.DestroyImmediate(font);
            }
        }
        if (symbols && !list.Contains(symbols)) list.Add(symbols);
    }
}

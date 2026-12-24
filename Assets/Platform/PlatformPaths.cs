using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class PlatformPaths
{
    static string selectedRoot;
    public static string SelectedPack {get;private set;} = "";
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void SelectPack()
    {
        selectedRoot=null;
        SelectedPack="";
        string key=PlayerPrefs.GetString("Weil.ResourcePack","");
        if(!System.Text.RegularExpressions.Regex.IsMatch(key,"^pack-[0-9]{8}-[0-9]{6}-[a-f0-9]{8}$")) return;
        string dir=Path.Combine(Application.persistentDataPath,"ResourcePacks",key);
        if(!IsComplete(dir))return;
        SelectedPack=key;
        selectedRoot=dir;
    }
    public const string StreamingAssetsFolderName = "StreamingAssets";

    public static string StreamingAssets
    {
        get
        {
            if(selectedRoot!=null && IsComplete(selectedRoot))return selectedRoot;
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            // Mobile: the app bundle/APK is read-only. The 10 GB payload is installed
            // separately under the app's own persistent data directory.
            return Path.Combine(Application.persistentDataPath, StreamingAssetsFolderName);
#elif UNITY_EDITOR
            foreach (string candidate in EditorCandidates())
            {
                if (IsComplete(candidate))
                {
                    return candidate;
                }
            }
            foreach (string candidate in EditorCandidates())
            {
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }
            }
            return Application.streamingAssetsPath;
#else
            // Standalone: prefer a StreamingAssets folder next to the player data folder.
            string external = Path.GetFullPath(Path.Combine(Application.dataPath, "..", StreamingAssetsFolderName));
            if (IsComplete(external) || Directory.Exists(external))
            {
                return external;
            }
            return Application.streamingAssetsPath;
#endif
        }
    }

    public static bool IsComplete(string path)
    {
        if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
        {
            return false;
        }
        return Directory.Exists(Path.Combine(path, "A000"))
            && Directory.Exists(Path.Combine(path, "Table"))
            && File.Exists(Path.Combine(path, "RomConfig.xml"));
    }

#if UNITY_EDITOR
    private static IEnumerable<string> EditorCandidates()
    {
        // Repository layout: StreamingAssets sits outside the Unity project folder.
        yield return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", StreamingAssetsFolderName));
        yield return Path.GetFullPath(Path.Combine(Application.dataPath, "..", StreamingAssetsFolderName));
        yield return Application.streamingAssetsPath;
    }
#endif
}

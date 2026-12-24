using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Linq;
using System.IO;
public static class WeilLaunchSetup{
 const string First="Assets/Scenes/WeilLauncher.unity";
 public static void Create(){
    if(!File.Exists(First)){
        var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        new GameObject("WeilLauncher",typeof(WeilLauncher));
        if(!EditorSceneManager.SaveScene(s,First))throw new System.Exception("save failed");
    }
    var scenes=EditorBuildSettings.scenes;
    if(!scenes.Any(s=>s.path==First))EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(First,true)}.Concat(scenes).ToArray();
    AssetDatabase.SaveAssets();
 }
 [MenuItem("SDGB/Launch WeilDX")]
 public static void Start(){
    if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
    EditorSceneManager.OpenScene(First);EditorApplication.isPlaying=true;
 }
}

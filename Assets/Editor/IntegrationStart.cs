using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class IntegrationStart {
[MenuItem("SDGB/Temporary local guest")]
public static void RunGuest(){
 UnityEditor.SessionState.SetBool("SDGB.TempGuest",true);
 UnityEngine.Debug.Log("[LOCAL] Temporary guest mode enabled");
 Run();
}
[MenuItem("SDGB/Restore normal entry")]
public static void Normal(){ UnityEditor.SessionState.EraseBool("SDGB.TempGuest"); }
[MenuItem("SDGB/Launch integrated test")]
public static void Run(){
 var scene=EditorSceneManager.OpenScene("Assets/Scenes/Startup.unity");
 foreach(var go in scene.GetRootGameObjects()) foreach(var c in go.GetComponents<Component>())
 UnityEngine.Debug.Log("[ROOT] "+go.name+" "+(c==null?"missing":c.GetType().FullName));
 EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();
 EditorApplication.isPlaying=true;
}
}


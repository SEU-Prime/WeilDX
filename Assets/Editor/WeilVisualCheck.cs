using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using U=UnityEngine.Object;
public static class WeilVisualCheck {
 static string folder=>System.Environment.GetEnvironmentVariable("WEIL_CAPTURE_DIR");
 static void Render(){
  var cam=new GameObject("Preview").AddComponent<Camera>();
  var rt=new RenderTexture(1080,480,24);
  cam.targetTexture=rt;cam.orthographic=true;cam.orthographicSize=240;cam.aspect=2.25f;
  cam.transform.position=new Vector3(0,0,-20);cam.cullingMask=1<<28;cam.clearFlags=CameraClearFlags.SolidColor;
  cam.backgroundColor=new Color(.08f,.17f,.35f);
  var canvas=new GameObject("UI",typeof(RectTransform),typeof(Canvas)).GetComponent<Canvas>();
  canvas.renderMode=RenderMode.WorldSpace;canvas.worldCamera=cam;canvas.gameObject.layer=28;
  canvas.GetComponent<RectTransform>().sizeDelta=new Vector2(1080,480);
  RectTransform Place(string name,int x,int y,int w,int h){
   var g=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer));g.layer=28;
   var r=g.GetComponent<RectTransform>();r.SetParent(canvas.transform,false);r.sizeDelta=new Vector2(w,h);r.anchoredPosition=new Vector2(x,y);return r;
  }
  void SpriteAt(string path,int x,int y,int w,int h){
   var img=Place(path,x,y,w,h).gameObject.AddComponent<Image>();
   img.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/"+path+".asset");
   if(!img.sprite)throw new System.Exception(path);
  }
  void Label(string prefab,string obj,string text,int y){
   var p=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/process/"+prefab+".prefab");
   var src=p.GetComponentsInChildren<TMP_Text>(true).First(t=>t.name==obj && (obj!="Title1" || t.text=="Tricolor⁂circuS"));
   var t=Place(obj,0,y,1024,74).gameObject.AddComponent<TextMeshProUGUI>();
   t.font=src.font;t.fontSharedMaterial=src.fontSharedMaterial;t.fontSize=44;t.alignment=TextAlignmentOptions.Center;
   t.text=text??src.text;t.ForceMeshUpdate();
   if(t.isTextOverflowing || !t.textInfo.characterInfo.Take(t.textInfo.characterCount).Select(ch=>ch.character).SequenceEqual(t.text))throw new System.Exception("Missing glyph or overflow: "+obj); UnityEngine.Debug.Log("[SAMPLE] "+obj+" text="+t.text+" chars="+t.textInfo.characterCount+" overflow="+t.isTextOverflowing);
   for(int k=0;k<t.textInfo.characterCount;k++)if(t.textInfo.characterInfo[k].character=='⁂')UnityEngine.Debug.Log("[SAMPLE] asterism font "+t.textInfo.characterInfo[k].fontAsset.name);
  }
  Label("advdemo/AdvDemoProcess","Title1",null,177);
  Label("testmode/sub/TestModePageCameraTest","Status1","摄像机状态  ·  触摸测试  A1  B2  C1",100);
  Label("friendbattleresult/prefab/UI_FBR_Result_ALL","TMP_Name","友人对战  玩家 01  101.0000%",25);
  SpriteAt("common/sprites/tab/title/UI_CMN_TabTitle_Original",-327,-97,325,157);
  SpriteAt("process/musicselect/sprites/preparation/UI_MSS_Plate_Title_01",0,-98,192,64);
  SpriteAt("process/musicselect/sprites/preparation/UI_MSS_Plate_Title_02",323,-98,204,80);
  SpriteAt("process/game/sprites/ui/UI_GAM_Text_COMBO",0,-190,400,52);
  Canvas.ForceUpdateCanvases();cam.Render();RenderTexture.active=rt;
  var tex=new Texture2D(1080,480,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1080,480),0,0);tex.Apply();
  File.WriteAllBytes(Path.Combine(folder,"FontPreview.png"),tex.EncodeToPNG());
  RenderTexture.active=null;cam.targetTexture=null;rt.Release();U.DestroyImmediate(canvas.gameObject);U.DestroyImmediate(cam.gameObject);U.DestroyImmediate(tex);
 }
 public static void Run(){ WeilSymbolFallback.Install();
  var issues=new List<string>();
  int count=0,images=0,assigned=0,labels=0,missing=0,fonts=0,glyphs=0;
  foreach(var file in Directory.GetFiles("Assets/Resources","*.prefab",SearchOption.AllDirectories)){
   string path=file.Replace('\\','/');
   var p=AssetDatabase.LoadAssetAtPath<GameObject>(path);
   if(!p){issues.Add("prefab\t"+path);continue;}count++;
   foreach(var i in p.GetComponentsInChildren<Image>(true)){
    images++;
    if(!i.sprite){
     var prop=new SerializedObject(i).FindProperty("m_Sprite");
     if(prop!=null && !prop.objectReferenceEntityIdValue.Equals(default(UnityEngine.EntityId))){missing++;issues.Add("broken\t"+path+"\t"+i.name);}
     continue;
    }
    assigned++;
    var s=i.sprite;
    if(!s.texture||s.rect.width<=0||s.rect.height<=0){missing++;issues.Add("texture\t"+path+"\t"+i.name+"\t"+s.name);}
    else if(!i.material||!i.material.shader||ShaderUtil.ShaderHasError(i.material.shader))issues.Add("shader\t"+path+"\t"+i.name);
   }
   foreach(var t in p.GetComponentsInChildren<TMP_Text>(true)){
    labels++;
    var font=t.font;
    if(!font||!font.atlasTexture||!t.fontSharedMaterial||!t.fontSharedMaterial.shader||!t.fontSharedMaterial.mainTexture){
     issues.Add("font\t"+path+"\t"+t.name+"\t"+(font?font.name:"NULL"));fonts++;continue;
    }
    string absent="";
    foreach(char c in (t.text??"").Distinct())if(!char.IsControl(c)&&!char.IsWhiteSpace(c)&&!char.IsSurrogate(c)&&!font.HasCharacter(c,true,false)&&!TMP_Settings.fallbackFontAssets.Any(f=>f&&f.HasCharacter(c,false,false)))absent+=c;
    if(absent.Length>0){issues.Add("glyph\t"+path+"\t"+t.name+"\t"+font.name+"\t"+absent);glyphs++;}
    if(t.fontSharedMaterial.mainTexture!=font.atlasTexture)issues.Add("atlas\t"+path+"\t"+t.name+"\t"+font.name+"\t"+t.fontSharedMaterial.name);
   }
  }
  string summary=$"prefabs={count} images={images} assigned={assigned} broken={missing} TMP={labels} invalidFonts={fonts} glyphWarnings={glyphs} totalFlags={issues.Count}";
  UnityEngine.Debug.Log("[VISUAL] "+summary);issues.Insert(0,summary);
  File.WriteAllLines(Path.Combine(folder,"VisualAudit.tsv"),issues);Render();
 }
}




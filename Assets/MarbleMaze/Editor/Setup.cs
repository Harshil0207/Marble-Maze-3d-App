using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using Object=UnityEngine.Object;
namespace MM.Editor {
public static class Setup {
 public const string Root="Assets/MarbleMaze/",Config=Root+"Data/Game.asset";
 public static string[] Scenes=>new[]{"Bootstrap","Home","Gameplay"}.Select(s=>Root+"Scenes/"+s+".unity").ToArray();
 static T Asset<T>(string path,Func<T> factory) where T:Object{
    var a=AssetDatabase.LoadAssetAtPath<T>(Root+path);
    if(!a){a=factory();AssetDatabase.CreateAsset(a,Root+path);}
    EditorUtility.SetDirty(a);return a;
 }
 static Texture2D Tex(string name)=>AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Art/"+name+".png");
 static Material Mat(string name,string hex,string texture=null,float metallic=0,float polish=.34f){
    var m=Asset("Materials/"+name+".mat",()=>new Material(Shader.Find("Universal Render Pipeline/Lit")));
    ColorUtility.TryParseHtmlString("#"+hex,out Color color);
    m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",metallic);m.SetFloat("_Smoothness",polish);
    if(texture!=null)m.SetTexture("_BaseMap",Tex(texture));
    if(texture=="oak"){
       m.EnableKeyword("_NORMALMAP");m.SetTexture("_BumpMap",Tex("oak-normal"));m.SetFloat("_BumpScale",.32f);
       m.EnableKeyword("_METALLICSPECGLOSSMAP");m.SetTexture("_MetallicGlossMap",Tex("smooth"));m.SetFloat("_Smoothness",.84f);
    }
    m.enableInstancing=true;return m;
 }
 static void Textures(){
    foreach(string path in Directory.GetFiles(Root+"Art","*.png")){
       var ti=(TextureImporter)AssetImporter.GetAtPath(path.Replace('\\','/'));
       string key=Path.GetFileNameWithoutExtension(path);
       if(key=="studio"){ti.textureShape=TextureImporterShape.TextureCube;ti.generateCubemap=TextureImporterGenerateCubemap.AutoCubemap;var settings=new TextureImporterSettings();ti.ReadTextureSettings(settings);settings.cubemapConvolution=TextureImporterCubemapConvolution.Specular;ti.SetTextureSettings(settings);}
       if(key=="button"){ti.textureType=TextureImporterType.Sprite;ti.spriteImportMode=SpriteImportMode.Single;ti.spriteBorder=Vector4.one*85;}
       if(key=="oak-normal")ti.textureType=TextureImporterType.NormalMap;
       if(key=="smooth"||key=="oak-rough")ti.sRGBTexture=false;
       ti.maxTextureSize=1024;ti.textureCompression=TextureImporterCompression.CompressedHQ;
       ti.SaveAndReimport();
    }
 }
 static TMP_FontAsset Font(string key){
   var path=Root+"Data/"+key+".asset";
   var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
   if(font)return font;
   var source=AssetDatabase.LoadAssetAtPath<Font>(Root+"Art/"+key+".ttf");
   font=TMP_FontAsset.CreateFontAsset(source);
   font.name=key;
   AssetDatabase.CreateAsset(font,path);
   AssetDatabase.AddObjectToAsset(font.material,font);
   foreach(var atlas in font.atlasTextures)if(atlas)AssetDatabase.AddObjectToAsset(atlas,font);
   font.TryAddCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 .,:!?<>/•+-–’…");
   EditorUtility.SetDirty(font);return font;
 }
 static GameObject Store(GameObject o){
   var prefab=PrefabUtility.SaveAsPrefabAsset(o,Root+"Prefabs/"+o.name+".prefab");Object.DestroyImmediate(o);return prefab;
 }
 static void Prefabs(GameConfig c){
   var o=new GameObject("SteelBall");
   var ball=o.AddComponent<SphereCollider>();ball.radius=.012f;
   ball.sharedMaterial=Asset("Materials/Roll.asset",()=>new PhysicsMaterial("Roll"){dynamicFriction=.36f,staticFriction=.47f,bounciness=.07f,frictionCombine=PhysicsMaterialCombine.Average,bounceCombine=PhysicsMaterialCombine.Minimum});
   var body=o.AddComponent<Rigidbody>();body.mass=c.mass;body.useGravity=false;body.linearDamping=.025f;body.angularDamping=.065f;
   body.interpolation=RigidbodyInterpolation.Interpolate;body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
   o.AddComponent<MarbleController>().body=body;c.marble=Store(o);
   o=new GameObject("EngravedButton",typeof(RectTransform),typeof(Image),typeof(Button));
   var im=o.GetComponent<Image>();im.sprite=c.panel;im.type=Image.Type.Sliced;im.pixelsPerUnitMultiplier=4;
   var btn=o.GetComponent<Button>();btn.targetGraphic=im;var colors=btn.colors;colors.fadeDuration=.13f;colors.pressedColor=new Color(.67f,.65f,.62f);btn.colors=colors;
   var label=new GameObject("Caption",typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
   var r=label.rectTransform;r.SetParent(o.transform,false);r.anchorMin=new Vector2(.04f,.06f);r.anchorMax=new Vector2(.96f,.94f);r.offsetMin=r.offsetMax=Vector2.zero;
   label.font=c.bold;label.text="Play";label.alignment=TextAlignmentOptions.Center;label.enableAutoSizing=true;label.fontSizeMin=12;label.fontSizeMax=54;label.raycastTarget=false;
   c.button=Store(o);
 }
 static void Lighting(){
    var camera=new GameObject("Table camera",typeof(Camera),typeof(AudioListener));camera.tag="MainCamera";
    camera.transform.position=Vector3.up*1.6f;camera.transform.rotation=Quaternion.Euler(90,0,0);
    var cam=camera.GetComponent<Camera>();cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.095f,.055f,.04f);
    void Lamp(string label,float yaw,float pitch,Color color,float power,bool shadows){
       var l=new GameObject(label).AddComponent<Light>();l.type=LightType.Directional;l.transform.rotation=Quaternion.Euler(pitch,yaw,0);
       l.intensity=power;l.color=color;if(shadows){l.shadows=LightShadows.Soft;l.shadowBias=.035f;l.shadowNormalBias=.13f;l.shadowNearPlane=.02f;RenderSettings.sun=l;}
    }
    Lamp("Afternoon",137,53,new Color(1,.88f,.73f),1.4f,true);
    Lamp("Steel rim",-45,32,new Color(.66f,.8f,1),.6f,false);
 }
 static void Bootstrap(GameConfig c){
   var o=new GameObject("Workshop");o.AddComponent<GameFlow>().cfg=c;
   var canvas=new GameObject("Interface",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
   canvas.transform.SetParent(o.transform,false);canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
   var scaler=canvas.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
   scaler.referenceResolution=new Vector2(1080,1920);scaler.matchWidthOrHeight=.5f;
   var safe=new GameObject("Safe area",typeof(RectTransform),typeof(CanvasGroup));safe.transform.SetParent(canvas.transform,false);
   canvas.AddComponent<HudPresenter>().safe=(RectTransform)safe.transform;
   var events=new GameObject("Touch",typeof(EventSystem));events.transform.SetParent(o.transform,false);
   events.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
   PrefabUtility.SaveAsPrefabAssetAndConnect(o,Root+"Prefabs/Workshop.prefab",InteractionMode.AutomatedAction);
 }
 static void Mixer(GameConfig c){
    string path=Root+"Audio/Workshop.mixer";
    var mixer=AssetDatabase.LoadAssetAtPath<AudioMixer>(path);
    try{
       var t=typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.Audio.AudioMixerController")??AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("UnityEditor.Audio.AudioMixerController")).First(a=>a!=null);
       const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
       if(!mixer)mixer=(AudioMixer)t.GetMethod("CreateMixerControllerAtPath",flags).Invoke(null,new object[]{path});
       var master=t.GetProperty("masterGroup",flags).GetValue(mixer);
       foreach(string name in new[]{"Effects","Ambience","Music"}){
          if(mixer.FindMatchingGroups(name).Length==0){
             var method=t.GetMethods(flags).First(m=>m.Name=="CreateNewGroup"&&m.GetParameters().Length==3);
             method.Invoke(mixer,new object[]{name,false,master});
          }
       }
       c.effects=mixer.FindMatchingGroups("Effects").First();c.ambient=mixer.FindMatchingGroups("Ambience").First();EditorUtility.SetDirty(mixer);
    }catch(Exception e){Debug.LogWarning("Create Workshop.mixer and assign Effects and Ambience in Game.asset if unavailable. "+e.Message);}
 }
 static void Configure(GameConfig c){
    Textures();
    c.studio=AssetDatabase.LoadAssetAtPath<Cubemap>(Root+"Art/studio.png");
    c.panel=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Art/button.png");
    c.font=Font("DroidSans");c.bold=Font("DroidSans-Bold");
    c.worlds=new[]{"Oak Workshop","Walnut Library","Bamboo Garden","Marble Palace","Frozen Lake","Clockwork Foundry","Forgotten Temple","Circuit Lab","Orbital Observatory","Master Labyrinth"};
    c.names=new[]{"Steel","Brass","Copper","Black Chrome","Pearl","Ceramic","Ruby","Emerald","Sapphire","Galaxy"};
    string[] colors={"E6EBF4","F4BA47","C67446","393842","F6E4EA","FFFCF2","C21843","13966F","154FCA","6645AB"};
    c.skins=c.names.Select((s,i)=>Mat(s,colors[i],null,i<4?.98f:.4f,.87f)).ToArray();
    c.brass=c.skins[1];c.wood=Mat("Joinery","C38857","oak");c.dark=Mat("Depth","180D09");c.red=Mat("Switch","BC4535");c.cyan=Mat("Teal","37C8C0",null,.45f,.72f);
    c.table=Mat("Espresso","9F8271","table");
    string[] tones={"FFF5DD","87553E","CFEDBE","FFFDF7","AADAF5","BD8745","9EAC83","444062","796DA9","CE9664"};
    c.surfaces=tones.Select((t,i)=>Mat("World"+i,t,i==2?"bamboo":i==0||i==1||i==9?"oak":"stone",i==5?.7f:0,i==4?.85f:.36f)).ToArray();
    c.shadow=Mat("Contact","FFFFFF","shadow");c.shadow.SetFloat("_Surface",1);c.shadow.SetInt("_SrcBlend",5);c.shadow.SetInt("_DstBlend",10);c.shadow.SetInt("_ZWrite",0);c.shadow.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");c.shadow.renderQueue=3000;
    c.input=Asset("Data/Tilt.asset",()=>{
       var a=ScriptableObject.CreateInstance<InputActionAsset>();var map=a.AddActionMap("Board");var move=map.AddAction("Move",InputActionType.Value);
       foreach(var keys in new[]{new[]{"w","s","a","d"},new[]{"upArrow","downArrow","leftArrow","rightArrow"}})
         move.AddCompositeBinding("2DVector").With("Up","<Keyboard>/"+keys[0]).With("Down","<Keyboard>/"+keys[1]).With("Left","<Keyboard>/"+keys[2]).With("Right","<Keyboard>/"+keys[3]);
       return a;
    });
    Mixer(c);Prefabs(c);
 }
 static void Pipelines(GameConfig c){
   var rd=Asset("Data/Renderer.asset",ScriptableObject.CreateInstance<UniversalRendererData>);
   c.pipelines=new RenderPipelineAsset[3];
   for(int i=0;i<3;i++){
      var a=Asset("Data/URP"+i+".asset",()=>UniversalRenderPipelineAsset.Create(rd));
      a.renderScale=new[]{.75f,.9f,1f}[i];a.useSRPBatcher=true;a.msaaSampleCount=1<<i;a.shadowDistance=5;
      var so=new SerializedObject(a);var res=so.FindProperty("m_MainLightShadowmapResolution");if(res!=null)res.intValue=512<<i;so.ApplyModifiedPropertiesWithoutUndo();
      c.pipelines[i]=a;
   }
   GraphicsSettings.defaultRenderPipeline=c.pipelines[1];QualitySettings.renderPipeline=c.pipelines[1];
 }
 [MenuItem("Marble Maze/Setup project")]
 public static void Run(){
   if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
   foreach(string dir in new[]{"Scenes","Materials","Prefabs"}){
      if(!AssetDatabase.IsValidFolder(Root+dir))AssetDatabase.CreateFolder(Root.TrimEnd('/'),dir);
   }
   var ps=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").First());
   var input=ps.FindProperty("activeInputHandler");if(input!=null){input.intValue=1;ps.ApplyModifiedPropertiesWithoutUndo();}
   if(!Resources.Load<TMP_Settings>("TMP Settings")){
      var package=UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(TMP_Text).Assembly);
      string archive=Directory.GetFiles(package.resolvedPath,"TMP Essential Resources.unitypackage",SearchOption.AllDirectories).FirstOrDefault();
      if(archive==null)throw new FileNotFoundException("TMP essentials missing from uGUI package");
      AssetDatabase.ImportPackage(archive,false);
      AssetDatabase.Refresh();
      if(!Resources.Load<TMP_Settings>("TMP Settings"))throw new Exception("Import TMP Essential Resources via Window > TextMeshPro, then rerun setup.");
   }
   AndroidBuildTools.Configure();
   var c=Asset("Data/Game.asset",ScriptableObject.CreateInstance<GameConfig>);
   Pipelines(c);Configure(c);EditorUtility.SetDirty(c);AssetDatabase.SaveAssets();
   foreach(string path in Scenes){
      var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
      if(path==Scenes[0])Bootstrap(c);else Lighting();
      if(!EditorSceneManager.SaveScene(scene,path))throw new IOException(path);
   }
   EditorBuildSettings.scenes=Scenes.Select(path=>new EditorBuildSettingsScene(path,true)).ToArray();
   EditorSceneManager.OpenScene(Scenes[0]);AssetDatabase.SaveAssets();
 }
}
}

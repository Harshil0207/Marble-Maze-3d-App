using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using System;
using System.Collections;
namespace MM {
public sealed class GameFlow:MonoBehaviour {
 public static GameFlow I;
 public GameConfig cfg;
 public Profile prefs;
 public SaveService saves;
 public AudioDirector sound;
 public TiltInput input;
 public BoardRun board;
 public RunSession run,first;
 public HudPresenter ui;
 public int chain;
 public InputAction move;
 public DateTime day;
 public bool home,busy;
 Rect safe;
 public void Awake(){
    if(I&&I!=this){Destroy(gameObject);return;}
    I=this;DontDestroyOnLoad(gameObject);
    #if DEVELOPMENT_BUILD && !UNITY_EDITOR
    gameObject.AddComponent<Diagnostics>();
#endif
    Time.fixedDeltaTime=1f/60;Time.maximumDeltaTime=.1f;Time.timeScale=1;
    Physics.defaultContactOffset=.00055f;Physics.bounceThreshold=.2f;
    input=gameObject.AddComponent<TiltInput>();
    sound=gameObject.AddComponent<AudioDirector>();
    ui=GetComponentInChildren<HudPresenter>();ui.flow=this;
    SceneManager.sceneLoaded+=Loaded;
 }
 IEnumerator Start(){
    ui.Launch();yield return null;Initialize();
 }
 public void Initialize(){
    try{
       saves=new SaveService(Application.persistentDataPath);prefs=saves.Load();sound.prefs=prefs;
       if(move==null||!move.enabled){move=cfg.input.FindAction("Move",true);move.Enable();}
       sound.Init(cfg);Apply();
       if(Application.isEditor&&PlayerPrefs.HasKey("MazePreview")){
           int id=PlayerPrefs.GetInt("MazePreview");PlayerPrefs.DeleteKey("MazePreview");Play(id,Mode.Zen);
       }else Home();
    }catch(Exception e){Debug.LogException(e);ui.Error();}
 }
 public void Apply(){
   int hz=Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
   Application.targetFrameRate=hz>0?Mathf.Max(24,hz/Mathf.Max(1,Mathf.CeilToInt((hz-1f)/prefs.fps))):prefs.fps;
   QualitySettings.vSyncCount=0;QualitySettings.renderPipeline=cfg.pipelines[prefs.quality];
   InputSystem.settings.compensateForScreenOrientation=true;
 }
 public void Save(){if(prefs!=null)try{saves.Write(prefs);}catch(Exception e){Debug.LogWarning(e.Message);ui.saveFailed=true;}}
 public void Home(){if(busy)return;first=null;home=true;run=new RunSession{level=1};Load("Home");}
 public void Play(int level,Mode mode,bool continuing=false){
   if(busy)return;
   if(!continuing){chain=0;first=null;day=DateTime.UtcNow.Date;}
   home=false;run=new RunSession{level=level,mode=mode};Load("Gameplay");
 }
 void Load(string scene){
    busy=true;Time.timeScale=1;input.ResetInput();sound.Roll(0,0);ui.Clear();
    if(board)board.gameObject.SetActive(false);
    SceneManager.LoadSceneAsync(scene);
 }
 public void Preview(int id){
    if(board){board.gameObject.SetActive(false);Destroy(board.gameObject);}
    board=null;Spawn(id);
 }
 void Spawn(int id){
    board=new GameObject("Maze "+id).AddComponent<BoardRun>();board.Init(this,id,home);
 }
 void Loaded(Scene scene,LoadSceneMode mode){
   if(scene.name=="Bootstrap")return;
   busy=false;
   try{
      RenderSettings.defaultReflectionMode=DefaultReflectionMode.Custom;
      RenderSettings.customReflectionTexture=cfg.studio;
      RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.54f,.51f,.47f);
      Spawn(run.level);safe=Screen.safeArea;
      if(home)ui.Home();else ui.Hud();
   }catch(Exception e){Debug.LogException(e);ui.Error();}
 }
 public void Restart(){Play(run.level,run.mode,true);}
 public void Next(){
   if(run.mode==Mode.Local&&first==null){first=run;Restart();return;}
   if(run.mode==Mode.Endless){chain++;Play(1+(chain*37)%Math.Min(500,20+chain*12),Mode.Endless,true);return;}
   if(run.level==500||run.mode==Mode.Daily||run.mode==Mode.Local){Home();return;}
   Play(run.level+1,run.mode);
 }
 public void Pause(){
   if(home||busy||run==null)return;
   run.Pause();input.ResetInput();
   if(run.state==Phase.Paused){Time.timeScale=0;ui.Pause();}
 }
 public void Resume(){run.Resume();input.ResetInput();Time.timeScale=1;ui.Hud();}
 public void Win(){run.coins=prefs.Complete(run,day);Save();sound.Cue(5);}
 public void Results(){run.state=Phase.Results;input.ResetInput();Time.timeScale=0;ui.Results();}
 public void CameraMode(){prefs.camera=(prefs.camera+1)%3;Save();}
 void Update(){
   if(busy||!board)return;
   if(safe!=Screen.safeArea){safe=Screen.safeArea;input.ResetInput();ui.Resize();}
   var k=Keyboard.current;
   if(run!=null&&run.state==Phase.Completing&&(Mouse.current?.leftButton.wasPressedThisFrame==true||Touchscreen.current?.primaryTouch.press.wasPressedThisFrame==true)){Results();return;}
   if(k!=null&&k.escapeKey.wasPressedThisFrame){ui.Back();return;}
   if(home||!(run.state==Phase.Ready||run.state==Phase.Playing))return;
   if(k!=null){
      if(k.rKey.wasPressedThisFrame){Restart();return;}
      if(k.cKey.wasPressedThisFrame)CameraMode();
      if(k.hKey.wasPressedThisFrame)board.Hint();
   }
   input.Read(prefs,move);
 }
 void Suspend(){if(!I||prefs==null)return;input.ResetInput();Pause();Save();}
 void OnApplicationFocus(bool focused){if(!focused)Suspend();}
 void OnApplicationPause(bool paused){if(paused)Suspend();AudioListener.pause=paused;}
 void OnDestroy(){if(I==this){SceneManager.sceneLoaded-=Loaded;move?.Disable();Time.timeScale=1;I=null;}}
}
}

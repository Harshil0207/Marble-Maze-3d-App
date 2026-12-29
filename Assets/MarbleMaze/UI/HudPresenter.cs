using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using System;
using System.Linq;
using System.Collections.Generic;
namespace MM {
public sealed class HudPresenter:MonoBehaviour {
 [NonSerialized]public GameFlow flow;
 public bool saveFailed;
 public RectTransform safe;
 GameConfig C=>flow.cfg;
 Profile P=>flow.prefs;
 RunSession R=>flow.run;
 BoardRun B=>flow.board;
 static Color Hex(string s){ColorUtility.TryParseHtmlString("#"+s,out var c);return c;}
 static readonly Color gold=Hex("E8B95E"),cream=Hex("FFF3DC"),dark=Hex("241912"),brown=Hex("70452D");
 Action back,refresh;
 bool wide=>Screen.safeArea.width>Screen.safeArea.height;
 TMP_Text status,tutorial,timer;
 RectTransform stick,knob;
 int world,skin;
 int last=-1;
 float pressed;
 Vector2 down;
 bool map;
 CanvasGroup group;
 float anim;
 readonly Dictionary<int,float> scroll=new();
 public void Clear(){
   if(!safe)return;
   foreach(Transform t in safe){t.gameObject.SetActive(false);Destroy(t.gameObject);}
   back=null;refresh=null;map=false;status=tutorial=timer=null;stick=knob=null;last=-1;
   if(B&&B.sample){B.sample.SetActive(false);B.b.visual.gameObject.SetActive(true);}
 }
 public void Resize(){var s=Screen.safeArea;var size=new Vector2(Screen.width,Screen.height);safe.anchorMin=s.min/size;safe.anchorMax=s.max/size;safe.offsetMin=safe.offsetMax=Vector2.zero;refresh?.Invoke();}
 public void Back(){back?.Invoke();}
 RectTransform RectOf(string name,Transform parent,float x,float y,float w,float h){
   var o=new GameObject(name,typeof(RectTransform));var r=(RectTransform)o.transform;r.SetParent(parent,false);
   Set(r,x,y,w,h);return r;
 }
 static void Set(RectTransform r,float x,float y,float w,float h){
   r.anchorMin=new Vector2(x-w/2,y-h/2);r.anchorMax=new Vector2(x+w/2,y+h/2);r.offsetMin=r.offsetMax=Vector2.zero;
 }
 Image Panel(float x,float y,float w,float h,Color color,bool block=true){
   var im=RectOf("Surface",safe,x,y,w,h).gameObject.AddComponent<Image>();im.color=color;im.raycastTarget=block;return im;
 }
 TMP_Text Text(string s,float x,float y,float w,float h,int px=48,bool accent=false,Transform parent=null){
   var t=RectOf("Label",parent?parent:safe,x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();
   t.font=px>=60?C.bold:C.font;t.text=s;t.enableAutoSizing=true;t.fontSizeMin=14;t.fontSizeMax=px;
   t.color=accent?gold:cream;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;return t;
 }
 Button Btn(string s,Action click,float x,float y,float w,float h,bool primary=false,Transform parent=null){
   var o=Instantiate(C.button,parent?parent:safe);o.name=s;Set((RectTransform)o.transform,x,y,w,h);
   var b=o.GetComponent<Button>();o.GetComponent<Image>().color=primary?gold:P!=null&&P.contrast?Color.black:brown;
   var label=o.GetComponentInChildren<TMP_Text>();label.text=s;label.color=primary?dark:cream;label.fontSizeMax=primary?66:46;
   b.interactable=click!=null;
   if(click!=null)b.onClick.AddListener(()=>{if(!flow.busy){if(P!=null)flow.sound.Cue(0,.23f);click();}});
   return b;
 }
 void Page(Action redraw,Action close,bool cover=true){
   Clear();refresh=redraw;back=close;group=safe.GetComponent<CanvasGroup>();anim=0;
   if(cover)Panel(.5f,.5f,1,1,new Color(.11f,.065f,.043f,.97f));
 }
 public void Launch(){Resize();Page(Launch,null);var mark=RectOf("Maker stamp",safe,.5f,.8f,.32f,.23f).gameObject.AddComponent<Medallion>();mark.logo=mark.animate=true;Text("MARBLE MAZE 3D",.5f,.57f,.9f,.18f,100,true);Text("Preparing the workshop…",.5f,.42f,.8f,.1f);}
 public void Error(){Page(Error,null);Text("Could not open the workshop",.5f,.6f,.92f,.18f);Btn("Retry",()=>{if(R==null)flow.Initialize();else flow.Home();},.5f,.4f,.6f,.14f,true);}
 public void Home(){
   if(B.l.level!=1)flow.Preview(1);
   Page(Home,()=>Confirm("Leave the game?",()=>Application.Quit(),Home),false);
   float x=wide?.232f:.5f,w=wide?.41f:.9f;
   Text("MARBLE MAZE 3D",x,wide?.685f:.835f,w,.104f,100,true);
   Text("Tilt. Navigate. Master the Maze.",x,wide?.57f:.763f,w,.05f,40);
   Btn("Settings",()=>Settings(Home),wide?.125f:.17f,.93f,wide?.2f:.29f,wide?.125f:.067f);
   Btn("Collection",()=>{skin=P.skin;Collection();},wide?.355f:.83f,.93f,wide?.21f:.29f,wide?.125f:.067f);
   Btn("Play  •  Level "+P.unlocked.ToString("000"),()=>flow.Play(P.unlocked,Mode.Classic),x,wide?.37f:.189f,w,wide?.18f:.098f,true);
   float y=wide?.154f:.078f;
   Btn("Levels",Worlds,x-w*.34f,y,w*.315f,wide?.14f:.079f);
   Btn("Daily",Daily,x,y,w*.315f,wide?.14f:.079f);
   Btn("Modes",Modes,x+w*.34f,y,w*.315f,wide?.14f:.079f);
   if(saveFailed)Text("Storage unavailable",x,.018f,w,.03f,28);
 }
 void Menu(string name,Action self,Action close,params (string title,Action action)[] items){
   Page(self,close);Text(name,.5f,.89f,.94f,.145f,75,true);
   int cols=wide?2:1,rows=(items.Length+cols-1)/cols;
   float step=Mathf.Min(.71f/rows,wide?.19f:.106f);
   for(int i=0;i<items.Length;i++)Btn(items[i].title,items[i].action,wide?.265f+i%2*.47f:.5f,.46f+((rows-1)*.5f-i/cols)*step,wide?.44f:.84f,step*.86f,i==0);
 }
 void Confirm(string s,Action yes,Action no)=>Menu(s,()=>Confirm(s,yes,no),no,("Confirm",yes),("Cancel",no));
 void Modes()=>Menu("Game modes",Modes,Home,("Classic Hard",()=>flow.Play(P.unlocked,Mode.Classic)),("Expert - 3 stars",()=>flow.Play(P.unlocked,Mode.Expert)),("Hardcore - no falls",()=>flow.Play(P.unlocked,Mode.Hardcore)),("Perfect - 3 stars, no falls",()=>flow.Play(P.unlocked,Mode.Perfect)),("Zen",()=>flow.Play(P.unlocked,Mode.Zen)),("Time Attack",()=>flow.Play(P.unlocked,Mode.TimeAttack)),("Daily",Daily),("Endless",()=>flow.Play(1,Mode.Endless)),("Local • Player 1",()=>flow.Play(P.unlocked,Mode.Local)),("Back",Home));
 void Daily()=>Menu("Daily • "+P.streak+" day streak",Daily,Home,("Play today's puzzle",()=>flow.Play(RunSession.Daily(DateTime.UtcNow),Mode.Daily)),("New puzzle at 00:00 UTC",null),("Back",Home));
 void Worlds(){world=(P.unlocked-1)/50;World();}
 void World(){
   if(flow.home&&B.l.level!=world*50+1)flow.Preview(world*50+1);
   Page(World,Home,false);map=true;
   float x=wide?.23f:.5f,w=wide?.42f:.9f;
   var records=P.records.Where(r=>(r.id-1)/50==world);
   Text(C.worlds[world],x,wide?.82f:.91f,w,.1f,70,true);
   Text(records.Count()*2+"%   •   "+records.Sum(r=>r.stars)+" / 150 stars",x,wide?.68f:.8f,w,.075f);
   float y=wide?.42f:.19f;
   Btn("<",()=>Shift(-1),x-w*.39f,y,w*.2f,wide?.15f:.08f);
   Btn("Levels",Levels,x,y,w*.52f,wide?.15f:.08f,true);Btn(">",()=>Shift(1),x+w*.39f,y,w*.2f,wide?.15f:.08f);
   Btn("Back",Home,x,wide?.18f:.077f,w*.65f,wide?.14f:.075f);
 }
 void Shift(int d){world=(world+d+10)%10;World();}
 void Levels(){
    Action close=flow.home?World:()=>Leave(flow.Home);
    Page(Levels,close);Text(C.worlds[world],.5f,.91f,.62f,.1f,65,true);
    Btn("Back",close,.1f,.91f,.16f,wide?.14f:.075f);
    var pane=Panel(.5f,.427f,.95f,.765f,dark);var rect=pane.rectTransform;rect.gameObject.AddComponent<RectMask2D>();
    var sr=rect.gameObject.AddComponent<ScrollRect>();sr.horizontal=false;sr.viewport=rect;
    var body=RectOf("Tokens",rect,.5f,.5f,1,1);body.pivot=new Vector2(.5f,1);body.anchorMin=new Vector2(0,1);body.anchorMax=Vector2.one;
    var grid=body.gameObject.AddComponent<GridLayoutGroup>();grid.constraint=GridLayoutGroup.Constraint.FixedColumnCount;int cols=wide?10:5;
    grid.constraintCount=cols;grid.spacing=Vector2.one*10;
    Canvas.ForceUpdateCanvases();float cell=(rect.rect.width-(cols-1)*10)/cols;
    grid.cellSize=new Vector2(cell,Mathf.Max(125,cell*.82f));body.sizeDelta=new Vector2(0,(grid.cellSize.y+10)*(50/cols));sr.content=body;
    for(int j=1;j<=50;j++){
       int id=world*50+j;var r=P.Get(id);
       Btn(id.ToString("000")+(id>P.unlocked?"\nLocked":r==null?"":"\n"+r.stars+" / 3"),id>P.unlocked?null:()=>flow.Play(id,Mode.Classic),0,0,1,1,id==P.unlocked,body);
    }
    Canvas.ForceUpdateCanvases();sr.verticalNormalizedPosition=scroll.TryGetValue(world,out float pos)?pos:1-Mathf.Clamp01((P.unlocked-world*50-1)/49f);
    int selected=world;sr.onValueChanged.AddListener(v=>scroll[selected]=v.y);
 }
 void Leave(Action action){if(!flow.home&&R.elapsed>0&&R.state!=Phase.Results)Confirm("Leave this run?",action,Pause);else action();}
 public void Pause()=>Menu("Paused",Pause,flow.Resume,("Resume",flow.Resume),("Restart",flow.Restart),("Controls",()=>Controls(Pause)),("Settings",()=>Settings(Pause)),("Levels",()=>Leave(()=>{world=(R.level-1)/50;Levels();})),("Home",()=>Leave(flow.Home)));
 static string Clock(float t,bool fine=false)=>((int)t/60).ToString("00")+":"+((int)t%60).ToString("00")+(fine?"."+((int)(t*100)%100).ToString("00"):"");
 public void Hud(){
   Page(Hud,flow.Pause,false);
   float w=wide?.122f:.195f,h=wide?.14f:.069f;
   Btn("Pause",flow.Pause,.011f+w/2,1-h*.64f,w,h);Btn("Restart",flow.Restart,.989f-w/2,1-h*.64f,w,h);
   float x=wide?.072f:.5f;
   status=Text("",x,wide?.646f:.945f,wide?.132f:.54f,wide?.21f:.088f,47,true);
   timer=Text("",x,wide?.46f:.875f,wide?.13f:.45f,.06f,46);
   tutorial=Text("",.5f,wide?.05f:.139f,.68f,.055f,38);
   var labels=new[]{"Hint","Camera","Controls","Center"};
   Action[] actions={B.Hint,flow.CameraMode,()=>{flow.Pause();Controls(Pause);},flow.input.Center};
   int n=P.control==2?4:3;
   for(int i=R.mode==Mode.Hardcore?1:0;i<n;i++)Btn(labels[i],actions[i],wide?.929f:(i+.5f)/n,wide?.718f-i*.171f:.06f,wide?.12f:.92f/n,h);
   stick=Panel(0,0,.1f,.1f,new Color(1,1,1,.13f),false).rectTransform;
   knob=Panel(0,0,.04f,.04f,new Color(1,.81f,.4f,.72f),false).rectTransform;
 }
 public void Results(){
   string title=R.expired&&R.mode!=Mode.TimeAttack?"Objective missed":R.expired?"Time’s up":R.level==500&&R.mode==Mode.Classic?"Campaign mastered!":"Level complete";
   if(R.mode==Mode.Local){int rank=flow.first==null?0:R.Compare(flow.first);title=flow.first==null?"Player 1 finished":rank==0?"Tie":rank>0?"Player 2 wins":"Player 1 wins";}
   var rec=P.Get(R.level);string next=R.mode==Mode.Local&&flow.first==null?"Player 2":R.mode==Mode.Daily||R.mode==Mode.Local||R.level==500?"Home":"Next level";
   Menu(title,Results,flow.Home,(R.expired?"Retry":next,R.expired?flow.Restart:flow.Next),
      (R.Stars+" / 3 stars   •   +"+R.coins+" coins",null),
      (R.mode==Mode.Zen?"Zen":Clock(R.Total,true)+"   •   "+R.falls+" falls   +"+R.falls*3+"s",null),
      (rec==null?R.mode.ToString():"Best   "+Clock(rec.best,true),null),
      ("Replay",()=>flow.Play(R.level,R.mode)),("Levels",()=>{world=(R.level-1)/50;Levels();}),("Home",flow.Home));
   if(!R.expired){
     for(int i=0;i<3;i++){
        var star=RectOf("Earned star",safe,.5f+(i-1)*.09f,wide?.056f:.072f,.085f,wide?.09f:.065f).gameObject.AddComponent<Medallion>();
        star.index=i;star.earned=i<R.Stars;star.animate=star.earned&&!P.reduced;
     }
   }
 }
 void Collection(){
   Page(Collection,Home,false);B.sample.SetActive(true);B.b.visual.gameObject.SetActive(false);
   B.sample.GetComponent<Renderer>().sharedMaterial=C.skins[skin];
   float x=wide?.23f:.5f,w=wide?.42f:.9f;
   Text(C.names[skin],x,wide?.89f:.93f,w,.11f,75,true);Text(P.coins+" coins",x,wide?.75f:.84f,w,.074f);
   float y=wide?.55f:.215f,h=wide?.14f:.077f;
   Btn("<",()=>{skin=(skin+9)%10;Collection();},x-w*.4f,y,w*.17f,h);
   Btn(">",()=>{skin=(skin+1)%10;Collection();},x+w*.4f,y,w*.17f,h);
   Btn(P.owned.Contains(skin)?P.skin==skin?"Equipped":"Equip":"Buy • "+skin*50,P.owned.Contains(skin)||P.coins>=skin*50?()=>{P.Buy(skin);flow.Save();Collection();}:null,x,y,w*.57f,h,true);
   Btn("Awards",Awards,x-w*.25f,wide?.29f:.09f,w*.47f,h);Btn("Back",Home,x+w*.25f,wide?.29f:.09f,w*.47f,h);
 }
 void Awards(){
    Page(Awards,Collection);
    string Mark(bool ok)=>ok?"YES":"–";
    Text("Achievements",.5f,.92f,.85f,.105f,72,true);
    var r=P.records;
    Text("First clear   "+Mark(r.Count>0)+"\n30 stars   "+Mark(r.Sum(i=>i.stars)>=30)+"\n10 flawless   "+Mark(r.Count(i=>i.falls==0)>=10)+"\n7 daily wins   "+Mark(P.bestStreak>=7)+"\nMastery   "+Mark(r.Count==500),wide?.25f:.5f,wide?.55f:.68f,wide?.46f:.9f,wide?.59f:.28f);
    Text(string.Join("\n",C.worlds.Select((s,i)=>s+"    "+r.Count(t=>(t.id-1)/50==i)+"/50")),wide?.75f:.5f,wide?.55f:.347f,wide?.45f:.88f,wide?.59f:.36f,39);
    Btn("Back",Collection,.5f,.086f,.5f,wide?.13f:.07f);
 }
 void Change(Action change,Action redraw){change();flow.Apply();flow.Save();redraw();}
 void Settings(Action close){
   Action self=()=>Settings(close);
   Menu("Settings",self,close,("Controls",()=>Controls(self)),("Sound",()=>Audio(self)),
    ("Quality • "+new[]{"Low","Medium","High"}[P.quality],()=>Change(()=>P.quality=(P.quality+1)%3,self)),
    (P.fps+" FPS",()=>Change(()=>P.fps=P.fps==30?60:30,self)),
    ("Reduced motion • "+P.reduced,()=>Change(()=>P.reduced=!P.reduced,self)),("Contrast • "+P.contrast,()=>Change(()=>P.contrast=!P.contrast,self)),
    ("Help",()=>Menu("How to play",()=>Settings(close),self,("Drag gently • Release to level",null),("Avoid dark holes",null),("Settle in the brass cup",null),("Replay tutorial",()=>Leave(()=>flow.Play(1,Mode.Classic))),("Back",self))),
    ("Reset progress",()=>Confirm("Erase all local progress?",()=>{flow.prefs=flow.sound.prefs=new Profile();flow.Save();flow.Save();flow.Apply();flow.Home();},self)),("Back",close));
 }
 void Controls(Action close){
    Action self=()=>Controls(close);
    Menu("Controls",self,close,("Input • "+new[]{"Drag","Stick","Motion"}[P.control],()=>Change(()=>{P.control=(P.control+1)%3;flow.input.Center();},self)),
     ("Sensitivity • "+P.sensitivity,()=>Change(()=>P.sensitivity=P.sensitivity>=2?.5f:P.sensitivity+.25f,self)),
     ("Precision • "+P.precision,()=>Change(()=>P.precision=!P.precision,self)),("Left stick • "+P.left,()=>Change(()=>P.left=!P.left,self)),
     ("Invert X • "+P.invertX,()=>Change(()=>P.invertX=!P.invertX,self)),("Invert Y • "+P.invertY,()=>Change(()=>P.invertY=!P.invertY,self)),
     ("Prompts • "+P.tutorial,()=>Change(()=>P.tutorial=!P.tutorial,self)),("Back",close));
 }
 void Audio(Action close){
    Action self=()=>Audio(close);Page(self,close);
    Text("Sound",.5f,.9f,.7f,.13f,70,true);
    void Level(string label,float y,float value,Action<float> set){
       Text(label,.17f,y,.27f,.09f);
       var track=Panel(.63f,y,.59f,.07f,brown);
       var bar=track.gameObject.AddComponent<Slider>();var grip=RectOf("Thumb",track.transform,.5f,.5f,.05f,1);
       grip.sizeDelta=new Vector2(48,0);bar.targetGraphic=grip.gameObject.AddComponent<Image>();bar.targetGraphic.color=gold;
       bar.handleRect=grip;bar.value=value;bar.onValueChanged.AddListener(f=>{set(f);flow.Save();});
    }
    Level("Effects",.71f,P.effects,f=>P.effects=f);Level("Rolling",.53f,P.ambient,f=>P.ambient=f);
    Btn("Vibration • "+P.vibration,()=>Change(()=>P.vibration=!P.vibration,self),.5f,.324f,.7f,.116f);
    Btn("Back",close,.5f,.128f,.64f,.12f,true);
 }
 void Update(){
   if(group&&anim<1){anim=Mathf.Min(1,anim+Time.unscaledDeltaTime*7);group.alpha=P!=null&&P.reduced?1:1-(1-anim)*(1-anim)*.65f;}
   if(!B||flow.busy)return;
   if(map&&Pointer.current!=null){
      var p=Pointer.current;if(p.press.wasPressedThisFrame){down=p.position.ReadValue();pressed=Time.unscaledTime;}
      if(p.press.wasReleasedThisFrame&&Time.unscaledTime-pressed<.7f){
         float dx=p.position.ReadValue().x-down.x;if(Mathf.Abs(dx)>Screen.width*.18f)Shift(dx<0?1:-1);
      }
   }
   if(B.sample&&B.sample.activeSelf&&!P.reduced)B.sample.transform.Rotate(0,32*Time.unscaledDeltaTime,0);
   if(!status)return;
   int seconds=(int)(R.mode==Mode.TimeAttack||R.mode==Mode.Perfect?Mathf.Max(0,B.l.par-R.Total):R.Total);
   int code=seconds*10+R.mask;
   if(last!=code){
     status.text=(R.level==500?"Final":R.level<=25?"Hard":R.level<=50?"Very Hard":new[]{"","Expert","Extreme","Insane","Nightmare","Master","Grandmaster","Legendary","Impossible+","Ultimate"}[B.l.w])+" "+R.level.ToString("000")+"\n"+R.Stars+" / 3 stars";
     timer.text=R.mode==Mode.Zen?"":Clock(seconds);last=code;
   }
   tutorial.text=flow.input.missing&&P.control==2?"No motion signal • Drag instead":P.tutorial&&R.elapsed<2.4f?B.message:"";
   bool show=flow.input.held||P.control==1;stick.gameObject.SetActive(show);knob.gameObject.SetActive(show);
   if(show){
     var s=Screen.safeArea;float range=.2f*Mathf.Min(Screen.width,Screen.height);
     var a=flow.input.held?flow.input.anchor:new Vector2(P.left?s.xMin+range:s.xMax-range,s.yMin+range*1.8f);
     var pos=flow.input.held?a+Vector2.ClampMagnitude(flow.input.position-a,range):a;
     var u=(a-s.min)/s.size;var v=(pos-s.min)/s.size;
     Set(stick,u.x,u.y,range/s.width,range/s.height);Set(knob,v.x,v.y,.25f*range/s.width,.25f*range/s.height);
   }
 }
}
}

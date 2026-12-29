using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Profiling;
namespace MM {
public sealed class BoardRun:MonoBehaviour {
 public RunSession run;
 public Layout l;
 public BoardMeshBuilder b;
 public MarbleController[] balls;
 public Quaternion tilt=Quaternion.identity;
 public bool preview;
 public DropLane upper;
 public float radius;
 public string message;
 public GameObject sample;
 GameFlow flow;
 GameConfig c;
 Mechanisms mech;
 float delay,until,refresh;
 Transform[] dots=new Transform[16];
 Transform ripple;
 public Vector2 command;
 public bool overrideCommand;
 public void Init(GameFlow game,int level,bool demo){
    flow=game;c=game.cfg;preview=demo;run=game.run;
    l=Layout.Load(level);
    if(run.mode==Mode.Expert||run.mode==Mode.Hardcore||run.mode==Mode.Perfect)l.checkpoint=-1;
    radius=l.outline.Max(p=>p.magnitude)+.028f;
    b=gameObject.AddComponent<BoardMeshBuilder>();b.Build(l,c,demo);
    mech=new Mechanisms(b,run,flow.sound,demo);
    balls=new MarbleController[l.extra.Length>0?2:1];
    for(int i=0;i<balls.Length;i++){
       var o=Instantiate(c.marble,b.solid);
       var ball=balls[i]=o.GetComponent<MarbleController>();ball.body=o.GetComponent<Rigidbody>();
       ball.audioBus=flow.sound;ball.start=i==0?l.start:l.extra[0];ball.goal=i==0?l.goal:l.extra[1];
       o.GetComponent<SphereCollider>().radius=l.radius;
       ball.body.mass=c.mass;ball.body.maxAngularVelocity=135;
       ball.body.solverIterations=12;ball.body.solverVelocityIterations=5;
       ball.Place(l.nodes[ball.start],l.radius);
       ball.art=b.Piece(PrimitiveType.Sphere,ball.body.position,Vector3.one*l.radius*2,i==0?c.skins[flow.prefs.skin]:c.cyan,"Marble").transform;
       ball.shadow=b.Piece(PrimitiveType.Quad,Vector3.zero,Vector3.one*l.radius*3.1f,c.shadow).transform;
       ball.shadow.localRotation=Quaternion.Euler(90,0,0);
       ball.shadow.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
       if(demo)ball.body.isKinematic=true;
    }
    if(demo){
       sample=b.Piece(PrimitiveType.Sphere,Vector3.zero,Vector3.one*.35f,c.skins[0],"Preview");
       sample.transform.SetParent(transform,false);sample.SetActive(false);b.solid.gameObject.SetActive(false);return;
    }
    if(l.w==8&&level%3==0){upper=new DropLane(b);balls[0].Place(upper.entrance,l.radius);}
    for(int i=0;i<dots.Length;i++){dots[i]=b.Disc(Vector3.zero,.003f,.001f,c.brass).transform;dots[i].gameObject.SetActive(false);}
    ripple=b.Disc(l.nodes[l.goal]+Vector3.up*.002f,.02f,.001f,c.brass).transform;ripple.gameObject.SetActive(false);
    run.state=Phase.Ready;
    message=upper!=null?"Follow blue lights ? Safe drop":level<3?"Drag to tilt":level==3?"Avoid dark holes":l.extra.Length>0?"Silver to brass • Blue to blue":l.w==6?"Cross red bridges quickly":l.key>=0?"Find the gold key":l.switches.Length>0?"Press the red disc":l.w==4?"Ice • Brake early":"Reach the brass cup";
 }
 public void Hint(){if(run.mode==Mode.Hardcore)return;until=Time.time+4;refresh=0;}
 void Dots(){
    bool show=until>Time.time;
    if(!show&&until==0)return;
    if(show&&Time.time<refresh)return;
    refresh=Time.time+.35f;
    foreach(var dot in dots)dot.gameObject.SetActive(false);
    if(!show){until=0;return;}
    var ball=balls.FirstOrDefault(x=>!x.docked);if(!ball)return;
    int target=!run.key&&l.key>=0?l.key:!run.plate&&l.switches.Length>0?l.switches[0]:ball.goal;
    if(upper!=null&&upper.active)return;
    var line=l.Hint(ball.body.position,target,mech.Locked,mech.Wait);
    int k=0;float gap=.01f;
    for(int i=1;i<line.Count;i++){
       var a=line[i-1];var d=line[i]-a;
       while(gap<d.magnitude&&k<dots.Length){
          var dot=dots[k++];dot.localPosition=a+d.normalized*gap+Vector3.up*.002f;dot.gameObject.SetActive(true);gap+=.01f;
       }
       gap-=d.magnitude;
    }
 }
 public static Quaternion Desired(Vector2 input,float max){
    var d=Vector2.ClampMagnitude(input,1);
    return d.sqrMagnitude<.000001f?Quaternion.identity:Quaternion.AngleAxis(d.magnitude*max,new Vector3(d.y,0,-d.x));
 }
 void FixedUpdate(){
    if(preview||run.state==Phase.Paused||run.state==Phase.Results)return;
    float dt=Time.fixedDeltaTime;
    if(run.state==Phase.Completing){
       delay+=dt;ripple.gameObject.SetActive(true);ripple.localScale=Vector3.one*(.022f+.06f*delay);ripple.localScale=new Vector3(ripple.localScale.x,.0004f,ripple.localScale.z);
       if(delay>.45f||flow.prefs.reduced)flow.Results();return;
    }
    if(run.state==Phase.Falling||run.state==Phase.Respawning){
       delay+=dt;
       if(delay<.36f){
          foreach(var ball in balls)if(!ball.docked)ball.Accelerate(Quaternion.identity,c.braking,Vector3.zero);
       }else if(run.state==Phase.Falling){
          run.state=Phase.Respawning;mech.Reset();tilt=Quaternion.identity;flow.input.ResetInput();
          foreach(var ball in balls)if(!ball.docked)ball.Place(l.nodes[ball.start==l.start&&run.checkpoint>=0?run.checkpoint:ball.start],l.radius);
       }else if(delay>.64f){run.state=Phase.Playing;delay=0;}
       return;
    }
    var input=overrideCommand?command:flow.input.value;
    if(!run.Tick(dt,input.sqrMagnitude>.001f,l.par)){
       if(run.expired)flow.Results();return;
    }
    Profiler.BeginSample("MarbleMaze.Roll");
    tilt=Quaternion.RotateTowards(tilt,Quaternion.Slerp(tilt,Desired(input,c.maxTilt*(flow.prefs.precision?.55f:1)),1-Mathf.Exp(-14*dt)),dt*c.rate);
    mech.Tick(dt);
    int remaining=0;
    foreach(var ball in balls){
       if(ball.docked)continue;
       var p=ball.body.position;
       if(p.y<-.055f||p.sqrMagnitude>.28f){
          run.Fall();flow.sound.Cue(3);delay=0;if(run.mode==Mode.Hardcore)flow.Restart();else if(run.mode==Mode.Perfect){run.expired=true;flow.Results();}Profiler.EndSample();return;
       }
       var delta=l.nodes[ball.goal]-p;delta.y=0;
       bool inside=(ball.goal!=l.goal||!mech.Locked)&&p.y<.0005f&&delta.sqrMagnitude<.00014f;
       ball.settle=inside&&ball.body.linearVelocity.sqrMagnitude<.0025f?ball.settle+dt:0;
       if(ball.settle>.16f){
          ball.docked=true;ball.body.isKinematic=true;ball.body.detectCollisions=false;continue;
       }
       remaining++;
       if(upper!=null&&upper.active&&p.y<.026f){upper.Land();flow.sound.Cue(2);message="Reach the brass cup";}
       var field=upper!=null&&upper.active?Vector3.zero:mech.Collect(ball,dt);
       if(inside)field+=delta*90-ball.body.linearVelocity*12;
       if(l.w==8&&p.x>0)field-=MarbleController.Gravity(tilt)*.36f;
       ball.Accelerate(tilt,l.w==4&&p.x<0?.018f:c.braking,field);
    }
    Profiler.EndSample();
    if(remaining==0&&run.Stars<3&&(run.mode==Mode.Expert||run.mode==Mode.Perfect)){run.expired=true;flow.Results();return;}
    if(remaining==0&&run.Finish()){delay=0;flow.Win();}
 }
 Camera view;
 void LateUpdate(){
    if(!view)view=Camera.main;if(!view)return;
    if(preview){
       if(!flow.prefs.reduced)b.visual.localRotation=Quaternion.Euler(0,Time.unscaledTime*4,0);
    }else{
       b.visual.localRotation=tilt;
       if(run.state==Phase.Playing||run.state==Phase.Ready)Dots();
    }
    float speed=0;var focus=balls[0];
    foreach(var ball in balls){
       ball.Sync();
       if(!ball.docked&&focus.docked)focus=ball;
       if(ball.supported&&!ball.docked)speed=Mathf.Max(speed,ball.body.linearVelocity.magnitude);
    }
    flow.sound.Roll(!preview&&run.state==Phase.Playing?speed:0,l.w==4?2:l.w==3||l.w==6?1:0);
    Framing.Fit(view,preview,preview?0:flow.prefs.camera,b.visual,focus.art.localPosition,radius);
 }
}
}

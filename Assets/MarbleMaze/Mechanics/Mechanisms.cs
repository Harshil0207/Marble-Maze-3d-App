using UnityEngine;
namespace MM {
public class Mechanisms {
 readonly BoardMeshBuilder b;
 readonly Layout l;
 readonly GameConfig c;
 readonly RunSession run;
 readonly AudioDirector audio;
 readonly GameObject[] stars=new GameObject[3];
 GameObject key,plate,checkpoint;
 sealed class Motor {
    public Rigidbody body;public Transform art;public Vector3 p;
    public void Step(Vector3 offset,float angle=0){
       body.MovePosition(p+offset);body.MoveRotation(Quaternion.Euler(0,angle,0));
       art.localPosition=p+offset;art.localRotation=Quaternion.Euler(0,angle,0);
    }
 }
 Motor door,arm,deck,lid;
 float lift,crack;
 public bool Locked=>(l.key>=0&&!run.key)||(l.switches.Length>0&&!run.plate);
 public int Wait=>arm!=null&&arm.art.localPosition.y>0?l.rotor:deck!=null&&crack>.3f?l.bridge:-1;
 Motor Make(int i,Vector3 dims,Material mat,string name,float y){
    var p=l.nodes[i]+Vector3.up*y;
    return new Motor{p=p,body=b.Box(p,dims,name,true).GetComponent<Rigidbody>(),art=b.Piece(PrimitiveType.Cube,p,dims,mat,name).transform};
 }
 public Mechanisms(BoardMeshBuilder board,RunSession session,AudioDirector bus,bool preview){
    b=board;l=b.map;c=b.cfg;run=session;audio=bus;
    for(int i=0;i<3;i++)stars[i]=b.Star(l.nodes[l.stars[i]]);
    if(preview)return;
    if(l.key>=0){
       key=b.Disc(l.nodes[l.key]+Vector3.up*.006f,.009f,.006f,c.brass);
       var stem=b.Piece(PrimitiveType.Cube,l.nodes[l.key]+new Vector3(.009f,.006f,0),new Vector3(.017f,.006f,.004f),c.brass);stem.transform.SetParent(key.transform,true);
    }
    if(l.switches.Length>0)plate=b.Disc(l.nodes[l.switches[0]],.016f,.003f,c.red);
    if(l.checkpoint>=0)checkpoint=b.Disc(l.nodes[l.checkpoint],.013f,.001f,c.cyan);
    if(l.gate>=0){
       door=Make(l.gate,new Vector3(.032f,.033f,.032f),c.red,"Seal",.016f);
       lid=Make(l.goal,new Vector3(.036f,.006f,.036f),c.red,"Latch",-.002f);
    }
    if(l.rotor>=0)arm=Make(l.rotor,new Vector3(.036f,.023f,.007f),c.brass,"Spinner",.012f);
    if(l.bridge>=0)deck=Make(l.bridge,new Vector3(.036f,.006f,.036f),l.w==6?c.red:c.brass,"Crossing",-.003f);
    foreach(int i in l.portals)b.Disc(l.nodes[i],.017f,.001f,c.cyan);
    if(l.magnet>=0)b.Disc(l.nodes[l.magnet],.015f,.001f,c.red);
 }
 public void Reset(){crack=0;deck?.Step(Vector3.zero);}
 public void Tick(float dt){
    float t=run.elapsed;
    if(door!=null){
      float last=lift;
      lift=Mathf.MoveTowards(lift,Locked?0:1,dt*3);
      if(last==0&&lift>0)audio.Cue(4);
      door.Step(Vector3.down*(lift*.04f));lid.Step(Vector3.down*(lift*.042f));
    }
    // The bar retracts completely for the second half of every cycle.
    arm?.Step(Vector3.down*(Mathf.SmoothStep(0,.04f,Mathf.Clamp01((t%5.6f-2.3f)*4))*Mathf.Clamp01((5.6f-t%5.6f)*4)),t*80);
    if(deck!=null){
       Vector3 delta=Vector3.zero;
       if(l.w==6&&crack>0){
          crack+=dt;if(crack>3)crack=0;
          delta.y=-.08f*Mathf.Clamp01((crack-1.05f)*7);
          deck.art.GetComponent<Renderer>().sharedMaterial=Mathf.Repeat(crack, .24f)<.12f?c.brass:c.red;
       }
       if(l.w==5||l.w==8)delta.x=.007f*Mathf.Sin(t*2);
       deck.Step(delta,l.w==9?t*20:0);
    }
 }
 public Vector3 Collect(MarbleController ball,float dt){
    Vector3 p=ball.body.position;if(p.y<0)return Vector3.zero;p.y=0;
    bool Near(int i)=>i>=0&&(p-l.nodes[i]).sqrMagnitude<.0004f;
    for(int i=0;i<3;i++)if((run.mask&(1<<i))==0&&Near(l.stars[i])){
       run.mask|=1<<i;stars[i].SetActive(false);audio.Cue(1);
    }
    if(!run.key&&Near(l.key)){run.key=true;key.SetActive(false);audio.Cue(2);}
    if(!run.plate&&plate&&Near(l.switches[0])){run.plate=true;plate.GetComponent<Renderer>().sharedMaterial=c.cyan;audio.Cue(2);}
    if(run.checkpoint<0&&Near(l.checkpoint)&&ball.start==l.start){
       run.checkpoint=l.checkpoint;checkpoint.GetComponent<Renderer>().sharedMaterial=c.brass;audio.Cue(2);
    }
    if(l.w==6&&crack==0&&Near(l.bridge))crack=dt;
    ball.cooldown-=dt;
    for(int j=0;j<l.portals.Length;j++)if(Near(l.portals[j])){
       if(ball.cooldown<=0){
          ball.body.position=l.nodes[l.portals[1-j]]+Vector3.up*(l.radius+.001f);
          ball.body.linearVelocity*=.6f;audio.Cue(4);
       }
       ball.cooldown=.7f;
    }
    if(l.magnet>=0){
      var delta=l.nodes[l.magnet]-p;return delta.normalized*Mathf.Max(0,1-delta.magnitude/.07f)*.95f;
    }
    return Vector3.zero;
 }
}
}

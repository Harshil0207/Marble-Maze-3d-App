using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using NUnit.Framework;
namespace MM.Tests {
public class PhysicsTests {
 GameFlow f;
 IEnumerator Open(int level){
   if(!GameFlow.I){
      yield return SceneManager.LoadSceneAsync("Bootstrap");
      yield return new WaitUntil(()=>GameFlow.I&&GameFlow.I.board&&GameFlow.I.home);
   }
   f=GameFlow.I;
   f.saves=new SaveService(Path.Combine(Application.temporaryCachePath,"Trial"));
   f.prefs=f.sound.prefs=new Profile{vibration=false,ambient=0,effects=0};
   f.Play(level,Mode.Zen);yield return new WaitUntil(()=>!f.busy&&f.board);
   f.board.overrideCommand=true;
 }
 [UnityTearDown] public IEnumerator Cleanup(){if(f){if(f.board)Object.Destroy(f.board.gameObject);Object.Destroy(f.gameObject);}Time.timeScale=1;yield return null;}
 [Test] public void RightAndNeutral(){
   Assert.AreEqual(Vector2.zero,TiltInput.Radial(Vector2.one*.01f));
   Assert.Greater(MarbleController.Gravity(BoardRun.Desired(Vector2.right,14)).x,2);
   Assert.AreEqual(Vector3.down*9.81f,MarbleController.Gravity(Quaternion.identity));
 }
 [UnityTest] public IEnumerator ClockAndRestart(){
   yield return Open(1);var old=f.board;
   old.command=Vector2.right;yield return new WaitForSeconds(.2f);f.Pause();float t=f.run.elapsed;
   yield return new WaitForSecondsRealtime(.12f);Assert.AreEqual(t,f.run.elapsed);f.Resume();f.Restart();
   yield return new WaitUntil(()=>!f.busy);yield return null;
   Assert.IsTrue(!old);Assert.Zero(f.run.elapsed);Assert.AreEqual(Phase.Ready,f.run.state);
 }
 [UnityTest] public IEnumerator DropAndCheckpoint(){
   yield return Open(10);var b=f.board;var ball=b.balls[0];var m=b.l;
   f.run.state=Phase.Playing;ball.Place(m.nodes[m.checkpoint],m.radius);yield return new WaitForSeconds(.12f);
   Assert.AreEqual(m.checkpoint,f.run.checkpoint);ball.Place(m.nodes[m.holes[0]],m.radius);
   yield return new WaitForSeconds(.98f);Assert.AreEqual(1,f.run.falls);
   Assert.Less(Vector3.Distance(ball.body.position,m.nodes[m.checkpoint]),.022f);
 }
 [UnityTest] public IEnumerator GrazingAndWallImpact(){
   yield return Open(3);var b=f.board;var ball=b.balls[0];var m=b.l;
   f.run.state=Phase.Playing;
   ball.Place(m.nodes[m.holes[0]]+Vector3.right*.024f,m.radius);yield return new WaitForSeconds(.15f);
   Assert.Zero(f.run.falls);ball.Place(m.nodes[m.start],m.radius);ball.body.linearVelocity=m.nodes[m.start].normalized*.74f;
   yield return new WaitForSeconds(.4f);Assert.Less(ball.body.position.magnitude,.29f);Assert.Zero(f.run.falls);
 }
 [UnityTest] public IEnumerator Cup(){
    yield return Open(1);var b=f.board;f.run.state=Phase.Playing;
    b.balls[0].Place(b.l.nodes[b.l.goal],b.l.radius);yield return new WaitForSecondsRealtime(1.4f);
    Assert.AreEqual(Phase.Results,f.run.state);
 }
 [UnityTest] public IEnumerator Rates(){
   yield return Open(1);
   foreach(int rate in new[]{30,60}){f.prefs.fps=rate;f.Apply();yield return null;Assert.AreEqual(1f/60,Time.fixedDeltaTime,.00001f);Assert.LessOrEqual(Application.targetFrameRate,rate+1);}
 }
 [UnityTest,Explicit("Long supervised trial. Set MM_FROM and MM_TO to limit the campaign.")]
 public IEnumerator TiltTrials(){
   int Bound(string name,int fallback)=>int.TryParse(System.Environment.GetEnvironmentVariable(name),out int n)?Mathf.Clamp(n,1,500):fallback;
   var failures=new List<int>();Directory.CreateDirectory("Builds/Replays");
   for(int id=Bound("MM_FROM",1);id<=Bound("MM_TO",500);id++){
      yield return Open(id);var b=f.board;
      var replay=new List<string>();int next=0;var points=new List<Vector3>();var wait=new WaitForFixedUpdate();
      for(int tick=0;tick<18000&&f.run.state!=Phase.Completing&&f.run.state!=Phase.Results;tick++){
         if(tick%12==0){
            var ball=b.balls[0].docked&&b.balls.Length>1?b.balls[1]:b.balls[0];
            int target=b.l.key>=0&&!f.run.key?b.l.key:b.l.switches.Length>0&&!f.run.plate?b.l.switches[0]:ball.goal;
            points=b.upper!=null&&b.upper.active?new List<Vector3>{ball.body.position,b.upper.landing}:b.l.Hint(ball.body.position,target,false,-1);next=1;
         }
         var chosen=b.balls[0].docked&&b.balls.Length>1?b.balls[1]:b.balls[0];
         var p=chosen.body.position;p.y=0;
         while(next<points.Count-1&&Vector3.Distance(p,points[next])<.016f)next++;
         var delta=next<points.Count?points[next]-p:Vector3.zero;
         var u=Vector3.ClampMagnitude(delta*5,.115f)-chosen.body.linearVelocity;
         b.command=Vector2.ClampMagnitude(new Vector2(u.x,u.z)*5,1);
         replay.Add(JsonUtility.ToJson(b.command));yield return wait;
      }
      bool won=f.run.state==Phase.Completing||f.run.state==Phase.Results;
      File.WriteAllLines("Builds/Replays/"+id+(won?"-win":"-investigate")+".jsonl",replay);if(!won)failures.Add(id);
   }
   CollectionAssert.IsEmpty(failures);
 }
}
}

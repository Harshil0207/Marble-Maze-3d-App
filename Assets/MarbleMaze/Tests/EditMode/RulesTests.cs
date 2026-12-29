using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace MM.Tests {
public class RulesTests {
 [Test] public void Catalog(){
   var keys=new System.Collections.Generic.HashSet<string>();
   for(int n=1;n<=500;n++){
     var m=Layout.Load(n);
     Assert.IsTrue(keys.Add(JsonUtility.ToJson(new Feature{walls=m.walls})));
     Assert.Greater(m.margin,.0003f);
     Assert.AreEqual(m.start,m.walk[0]);Assert.AreEqual(m.goal,m.walk.Last());
     Assert.IsTrue(m.stars.Distinct().Count()==3&&m.stars.All(i=>m.walk.Contains(i)));
     for(int j=1;j<m.walk.Length;j++){
       int a=m.walk[j-1],b=m.walk[j];
       Assert.IsTrue(m.edges.Any(e=>e.a==a&&e.b==b||e.a==b&&e.b==a));
       Assert.IsFalse(m.holes.Contains(b));
       if(b==m.gate)Assert.IsTrue((m.key<0||m.walk.Take(j).Contains(m.key))&&m.switches.All(i=>m.walk.Take(j).Contains(i)));
     }
   }
 }
 [Serializable]class Feature {public PathData[] walls;}
 [Test] public void Repeatable(){Assert.AreEqual(JsonUtility.ToJson(Layout.Load(500)),JsonUtility.ToJson(Layout.Load(500)));}
 [Test] public void Bests(){
    var p=new Profile();var s=new RunSession{level=1,elapsed=5,falls=1};
    Assert.AreEqual(20,p.Complete(s,DateTime.Today));s.mask=7;s.elapsed=20;s.falls=0;
    Assert.AreEqual(40,p.Complete(s,DateTime.Today));Assert.AreEqual(0,p.Complete(s,DateTime.Today));Assert.AreEqual(8,p.Get(1).best);
    p.version=1;p.claims.Clear();p.Validate();Assert.AreEqual(0,p.Complete(s,DateTime.Today));
 }
 [Test] public void Recovery(){
   string dir=Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString());
   try{
     var service=new SaveService(dir);var p=new Profile{coins=70};service.Write(p);p.Buy(1);service.Write(p);
     var file=Path.Combine(dir,"progress.json");
     File.WriteAllText(file+".tmp","{");Assert.AreEqual(1,service.Load().skin);
     File.WriteAllText(file,"broken");Assert.AreEqual(70,service.Load().coins);
   }finally{if(Directory.Exists(dir))Directory.Delete(dir,true);}
 }
 [Test] public void DailyAndRanking(){
    var d=DateTime.UtcNow.Date;Assert.AreEqual(RunSession.Daily(d),RunSession.Daily(d.AddHours(21)));
    var a=new RunSession{mask=5,elapsed=5};var b=new RunSession{mask=1,elapsed=1};
    Assert.Greater(a.Compare(b),0);Assert.AreEqual(0,b.Compare(b));
    a.mode=Mode.Daily;var p=new Profile();Assert.AreEqual(100,p.Complete(a,d));Assert.Zero(p.Complete(a,d));
 }
 [TestCase(360,800)][TestCase(412,915)][TestCase(800,360)][TestCase(915,412)][TestCase(768,1024)][TestCase(1920,1080)][TestCase(330,736)]
 public void Safe(int w,int h){
    var s=new Rect(15,40,w,h);
    foreach(bool preview in new[]{false,true}){
       var r=Framing.Safe(s,preview);Assert.IsTrue(r.xMin>=s.xMin&&r.xMax<=s.xMax+.01f&&r.yMin>=s.yMin&&r.yMax<=s.yMax+.01f);
    }
 }
}
}

using System;
using System.IO;
using MM;
class Check {
 static void Test(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
 static void Main(){
 var p=new Profile();var s=new RunSession{level=1,state=Phase.Ready};
 Test(!s.Tick(1,false,5)&&s.elapsed==0,"ready");
 s.Tick(.5f,true,5);s.Pause();s.Tick(1,true,5);s.Resume();Test(s.elapsed==.5f,"pause");
 s.Fall();s.Fall();Test(s.Total==3.5f,"one penalty");s.state=Phase.Playing;
 Test(s.Finish()&&!s.Finish(),"single finish");
 var day=new DateTime(2026,12,29);
 Test(p.Complete(s,day)==20&&p.Complete(s,day)==0&&p.unlocked==2,"first clear");
 s.mask=7;s.falls=0;s.elapsed=6;
 Test(p.Complete(s,day)==40&&p.Get(1).best==3.5f&&p.Get(1).falls==0,"independent records");
 Test(s.Compare(new RunSession{mask=5})>0&&s.Compare(s)==0,"ranking");
 s.mode=Mode.Daily;Test(p.Complete(s,day)==100&&p.Complete(s,day)==0&&p.Complete(s,day.AddDays(1))==100&&p.streak==2,"daily");
 Test(RunSession.Daily(day)==RunSession.Daily(day.AddHours(23)),"UTC seed");
 var dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());var saves=new SaveService(dir);var file=Path.Combine(dir,"progress.json");
 saves.Write(p);p.Buy(1);saves.Write(p);Test(saves.Load().skin==1,"equip");
 File.WriteAllText(file+".tmp","{");Test(saves.Load().skin==1,"interrupted");
 File.WriteAllText(file,"broken");Test(saves.Load().coins==260,"backup");
 p.version=1;p.claims.Clear();p.Validate();s.mode=Mode.Classic;Test(p.Complete(s,day)==0,"migration");
 Directory.Delete(dir,true);
 }
}
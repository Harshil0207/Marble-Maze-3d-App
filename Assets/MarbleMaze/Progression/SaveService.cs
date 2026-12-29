using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
#if OFFLINE_CHECK
using System.Web.Script.Serialization;
#endif
namespace MM {
[Serializable] public class Record { public int id,stars,falls;public float legacyBest;public float best; }
[Serializable] public class Profile {
 public int version=3,unlocked=1,coins,skin,quality=1,fps=60,control,camera,streak,bestStreak;
 public float effects=.7f,ambient=.24f,sensitivity=1;
 public bool vibration=true,precision,left,invertX,invertY,reduced,contrast,tutorial=true;
 public List<Record> challenges=new List<Record>();
 public List<Record> records=new List<Record>();
 public List<string> claims=new List<string>();
 public List<int> owned=new List<int>{0};
 public string lastDay="";
 public Record Get(int id){return records.Find(r=>r.id==id);}
 public bool Buy(int i){
   int cost=i*50;
   if(i<0||i>=10)return false;
   if(!owned.Contains(i)){if(coins<cost)return false;coins-=cost;owned.Add(i);}
   skin=i;return true;
 }
 int Grant(string k,int n){if(claims.Contains(k))return 0;claims.Add(k);coins+=n;return n;}
 public int Complete(RunSession s,DateTime date){
   if(s.mode==Mode.Daily){
     var day=date.ToString("yyyyMMdd",System.Globalization.CultureInfo.InvariantCulture);
     int reward=Grant("day"+day,100);
     if(reward>0){streak=lastDay==date.AddDays(-1).ToString("yyyyMMdd",System.Globalization.CultureInfo.InvariantCulture)?streak+1:1;lastDay=day;bestStreak=Math.Max(bestStreak,streak);}
     return reward;
   }
   if(s.mode!=Mode.Classic){
     if(s.mode==Mode.Expert||s.mode==Mode.Hardcore||s.mode==Mode.Perfect||s.mode==Mode.TimeAttack){
       if(challenges==null)challenges=new List<Record>();
       int slot=1000*(int)s.mode+s.level;
       var prior=challenges.Find(item=>item.id==slot);
       if(prior==null){prior=new Record{id=slot,best=s.Total,falls=s.falls};challenges.Add(prior);}
       prior.best=Math.Min(s.Total,prior.best);prior.stars=Math.Max(prior.stars,s.Stars);prior.falls=Math.Min(prior.falls,s.falls);
     }
     return 0;
   }
   int id=s.level;
   unlocked=Math.Max(unlocked,Math.Min(id+1,500));
   var r=Get(id);
   if(r==null){r=new Record{id=id,best=s.Total,falls=s.falls};records.Add(r);}
   r.stars=Math.Max(r.stars,s.Stars);r.best=r.best==0?s.Total:Math.Min(r.best,s.Total);r.falls=Math.Min(r.falls,s.falls);
   return Grant("clear"+id,20)+(s.Stars==3?Grant("perfect"+id,30):0)+(s.falls==0?Grant("clean"+id,10):0);
 }
 public void Validate(){
   if(version<1||version>3||records==null||claims==null||owned==null||unlocked<1||unlocked>500||coins<0||
     !owned.Contains(skin)||skin<0||skin>9||quality<0||quality>2||records.Any(r=>r==null||r.id<1||r.id>500||r.stars<0||r.stars>3||r.best<0))throw new InvalidDataException();
   if(version==1){foreach(var r in records){string id=r.id.ToString();claims.Add("clear"+id);if(r.stars==3)claims.Add("perfect"+id);if(r.falls==0)claims.Add("clean"+id);}version=2;}
   if(version==2){foreach(var r in records){r.legacyBest=r.best;r.best=0;}version=3;}
 }
}
public class SaveService {
 readonly string path;
 public SaveService(string folder){Directory.CreateDirectory(folder);path=Path.Combine(folder,"progress.json");}
 static Profile Read(string file){
   string text=File.ReadAllText(file);
   if(!text.Contains("\"version\"")||!text.TrimEnd().EndsWith("}"))throw new InvalidDataException();
#if OFFLINE_CHECK
   var p=new JavaScriptSerializer().Deserialize<Profile>(text);
#else
   var p=UnityEngine.JsonUtility.FromJson<Profile>(text);
#endif
   p.Validate();return p;
 }
 public Profile Load(){
   foreach(string s in new[]{".tmp","",".bak"})if(File.Exists(path+s))try{return Read(path+s);}catch(Exception){}
   return new Profile();
 }
 public void Write(Profile p){
   p.Validate();string tmp=path+".tmp";
#if OFFLINE_CHECK
   string text=new JavaScriptSerializer().Serialize(p);
#else
   string text=UnityEngine.JsonUtility.ToJson(p);
#endif
   File.WriteAllText(tmp,text);Read(tmp);
   if(File.Exists(path)){
     bool valid=true;try{Read(path);}catch{valid=false;}
     if(valid)File.Copy(path,path+".bak",true);
     try{File.Replace(tmp,path,null);return;}catch(PlatformNotSupportedException){}catch(IOException){}
     File.Delete(path);
   }
   File.Move(tmp,path);
 }
}
}

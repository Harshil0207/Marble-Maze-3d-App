using System;
namespace MM {
 public enum Phase {Loading,Ready,Playing,Falling,Respawning,Paused,Completing,Results}
 public enum Mode {Classic,Zen,TimeAttack,Daily,Endless,Local,Expert,Hardcore,Perfect}
 public sealed class RunSession {
   public Phase state=Phase.Loading;
   Phase before;
   public Mode mode;
   public int level,falls,mask,checkpoint=-1,coins;
   public float elapsed;
   public bool key,plate,expired;
   public int Stars { get { return (mask&1)+((mask>>1)&1)+((mask>>2)&1); } }
   public float Total {get{return elapsed+(mode==Mode.Zen?0:3*falls);}}
   public void Pause(){if(state==Phase.Playing||state==Phase.Ready||state==Phase.Falling||state==Phase.Respawning){before=state;state=Phase.Paused;}}
   public void Resume(){if(state==Phase.Paused)state=before;}
   public bool Tick(float dt,bool input,float par){
     if(state==Phase.Ready&&input)state=Phase.Playing;
     if(state!=Phase.Playing)return false;
     elapsed+=dt;
     if((mode==Mode.TimeAttack||mode==Mode.Perfect)&&Total>=par){expired=true;state=Phase.Results;return false;}
     return true;
   }
   public bool Finish(){if(state!=Phase.Playing)return false;state=Phase.Completing;return true;}
   public void Fall(){if(state==Phase.Playing){state=Phase.Falling;falls++;}}
   public int Compare(RunSession other){
     int c=Stars.CompareTo(other.Stars);if(c!=0)return c;
     c=Math.Round(other.Total,2).CompareTo(Math.Round(Total,2));return c!=0?c:other.falls.CompareTo(falls);
   }
   public static int Daily(DateTime utc){return 1+(int)((utc.Date-new DateTime(2000,1,1)).TotalDays*137%500);}
 }
}

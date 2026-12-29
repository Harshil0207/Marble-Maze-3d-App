#if DEVELOPMENT_BUILD || UNITY_EDITOR
using UnityEngine;
using UnityEngine.Profiling;
using System;
using System.IO;
namespace MM {
 // Development builds only. A bounded sample buffer and one write at the end of each interval.
 public sealed class Diagnostics:MonoBehaviour {
   readonly float[] frameMs=new float[144000];
   float start;long peak;int count;
   void OnEnable(){start=Time.realtimeSinceStartup;}
   void Update(){
      if(count>=frameMs.Length)return;
      frameMs[count++]=Time.unscaledDeltaTime*1000;
      if(count%120==0)peak=Math.Max(peak,Profiler.GetTotalAllocatedMemoryLong());
      if(Time.realtimeSinceStartup-start>=1200||count==frameMs.Length)Export();
   }
   void OnApplicationPause(bool paused){if(paused&&count>60)Export();}
   void Export(){
      Array.Sort(frameMs,0,count);
      var path=Path.Combine(Application.persistentDataPath,"frames.csv");
      string header=File.Exists(path)?"":"model,os,quality,requestedFPS,seconds,frames,p50ms,p95ms,p99ms,peakUnityBytes\n";
      var p=GameFlow.I.prefs;
      if(p==null)return;
      File.AppendAllText(path,header+FormattableString.Invariant($"{SystemInfo.deviceModel.Replace(',',' ')},{SystemInfo.operatingSystem.Replace(',',' ')},{p.quality},{p.fps},{Time.realtimeSinceStartup-start},{count},{frameMs[count/2]},{frameMs[(int)(count*.95f)]},{frameMs[(int)(count*.99f)]},{peak}\n"));
      count=0;peak=0;start=Time.realtimeSinceStartup;
   }
 }
}
#endif

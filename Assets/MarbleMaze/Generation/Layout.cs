using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace MM {
[Serializable] public class PathData { public Vector3[] path; }
[Serializable] public class Edge:PathData {public int a,b;}
[Serializable] public class Bore {public int node;public float r;}
[Serializable] public class Layout {
 public int level,seed,w,start,goal,key,gate,checkpoint,rotor,bridge,magnet,par;
 public int[] extra,stars,holes,portals,switches,way,walk,index;
 public Vector3[] nodes,outline;
 public PathData[] walls;
 public Edge[] edges;
 public Bore[] loops;
 public string id,world,shape;
 public float radius,margin;
 public float[] pts;
 public static Layout Load(int level){
    var asset=Resources.Load<TextAsset>("Boards/"+level.ToString("000"));
    if(!asset)throw new InvalidDataException("Missing board "+level);
    using var reader=new StreamReader(new GZipStream(new MemoryStream(asset.bytes),CompressionMode.Decompress));
    var board=JsonUtility.FromJson<Layout>(reader.ReadToEnd());
    Resources.UnloadAsset(asset);
    if(board.level!=level || board.stars.Length!=3 || board.margin<=0)throw new InvalidDataException("Invalid board "+level);
    return board;
 }
 public static float Distance(Vector3 p,Vector3 a,Vector3 b){
    var d=b-a;return (a+d*Mathf.Clamp01(Vector3.Dot(p-a,d)/Mathf.Max(d.sqrMagnitude,1e-12f))-p).magnitude;
 }
 public bool Clear(Vector3 a,Vector3 b){
    foreach(int h in holes)if(Distance(nodes[h],a,b)<radius+.019f)return false;
    foreach(var l in walls)for(int j=1;j<l.path.Length;j++){
       var c=l.path[j-1];var d=l.path[j]; float r=radius+.00445f;
       if(Distance(c,a,b)<r||Distance(d,a,b)<r||Distance(a,c,d)<r||Distance(b,c,d)<r)return false;
       if(Vector3.Cross(b-a,c-a).y*Vector3.Cross(b-a,d-a).y<0&&Vector3.Cross(d-c,a-c).y*Vector3.Cross(d-c,b-c).y<0)return false;
    }
    return true;
 }
 public List<Vector3> Hint(Vector3 p,int destination,bool locked,int wait){
   p.y=0;
   var avoid=new HashSet<int>(holes.Concat(portals));
   if(locked)avoid.Add(goal);
   if(destination!=goal)avoid.Add(goal);
   int source=nodes.Select((v,i)=>i).Where(i=>!avoid.Contains(i)).OrderBy(i=>(nodes[i]-p).sqrMagnitude).Where(i=>Clear(p,nodes[i])).DefaultIfEmpty(-1).First();
   var line=new List<Vector3>();
   if(source<0||!Clear(p,nodes[source]))return line;
   var q=new Queue<int>();var prev=new Dictionary<int,Edge>{{source,null}};q.Enqueue(source);
   while(q.Count>0){
     int i=q.Dequeue();
     foreach(var e in edges){
       int j=e.a==i?e.b:e.b==i?e.a:-1;
       if(j<0||avoid.Contains(j)||prev.ContainsKey(j))continue;
       prev[j]=e;q.Enqueue(j);
     }
   }
   if(!prev.ContainsKey(destination))return line;
   var path=new Stack<int>();
   for(int i=destination;i!=source;){path.Push(i);var e=prev[i];i=e.a==i?e.b:e.a;}
   line.Add(p);line.Add(nodes[source]);
   foreach(int i in path){if(i==wait)break;var e=prev[i];line.AddRange(i==e.b?e.path:e.path.Reverse());}
   return line;
 }
}
}

using UnityEngine;
using System.Collections.Generic;
using System.Linq;
namespace MM {
public sealed class BoardMeshBuilder:MonoBehaviour {
 public Transform visual,solid;
 public GameConfig cfg;
 public Layout map;
 readonly List<Mesh> meshes=new();
 readonly List<Vector3> v=new();
 readonly List<Vector2> uv=new();
 readonly List<int> tri=new();
 static Vector3 Y(float y)=>Vector3.up*y;
 public GameObject Piece(PrimitiveType shape,Vector3 point,Vector3 size,Material mat,string label="Detail"){
    var o=GameObject.CreatePrimitive(shape);o.name=label;
    var col=o.GetComponent<Collider>();col.enabled=false;Destroy(col);
    o.transform.SetParent(visual,false);o.transform.localPosition=point;o.transform.localScale=size;
    o.GetComponent<Renderer>().sharedMaterial=mat;return o;
 }
 public GameObject Disc(Vector3 p,float r,float h,Material mat)=>Piece(PrimitiveType.Cylinder,p,new Vector3(r*2,h/2,r*2),mat);
 public GameObject Box(Vector3 p,Vector3 size,string label,bool moving=false){
   var go=new GameObject(label);go.transform.SetParent(solid,false);go.transform.localPosition=p;
   go.AddComponent<BoxCollider>().size=size;
   if(moving)go.AddComponent<Rigidbody>().isKinematic=true;
   return go;
 }
 void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float u=0){
    int k=v.Count;v.AddRange(new[]{a,b,c,d});
    float w=(b-a).magnitude/.38f,h=(d-a).magnitude/.12f;
    uv.AddRange(new[]{new Vector2(u,0),new Vector2(u+w,0),new Vector2(u+w,h),new Vector2(u,h)});
    tri.AddRange(new[]{k,k+1,k+2,k,k+2,k+3});
 }
 GameObject Flush(string label,Material mat,bool collision=false){
    Mesh mesh=new Mesh{name=label,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};meshes.Add(mesh);
    mesh.SetVertices(v);mesh.SetTriangles(tri,0);mesh.SetUVs(0,uv);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
    v.Clear();tri.Clear();uv.Clear();
    var o=new GameObject(label);o.transform.SetParent(visual,false);
    o.AddComponent<MeshFilter>().sharedMesh=mesh;o.AddComponent<MeshRenderer>().sharedMaterial=mat;
    if(collision){var c=new GameObject(label+" collider");c.transform.SetParent(solid,false);c.AddComponent<MeshCollider>().sharedMesh=mesh;}
    return o;
 }
 // Sweep a bevelled section along each polyline. Local +side is left of the tangent in x/z.
 void Wall(Vector3[] path,float r,float h,bool loop){
   int n=path.Length,begin=tri.Count;
   Vector3[] last=null;
   float u=0;
   for(int i=0;i<n+(loop?1:0);i++){
      Vector3 p=path[i%n],a=(p-path[(i+n-1)%n]).normalized,b=(path[(i+1)%n]-p).normalized;
      if(!loop&&i==0)a=b;if(!loop&&i==n-1)b=a;
      var side=Vector3.Cross((a+b).normalized,Vector3.up)/Mathf.Max(.5f,Vector3.Dot(a,(a+b).normalized));
      float s=r-.0016f;
      var row=new[]{p-side*r,p-side*r+Y(h-.0016f),p-side*s+Y(h),p+side*s+Y(h),p+side*r+Y(h-.0016f),p+side*r};
      if(i>0){
         for(int j=0;j<5;j++)Quad(last[j],row[j],row[j+1],last[j+1],u);
         u+=(p-path[i-1]).magnitude/.38f;
      }
      last=row;
   }

    // End semicircles share the rail mesh and follow the same clearance radius as validation.
    if(!loop){
       void Cap(Vector3 p,Vector3 outward){
         Vector3 EdgeAt(int j)=>Quaternion.AngleAxis(j*22.5f-90f,Vector3.up)*outward;
         for(int j=0;j<8;j++){
           var a=EdgeAt(j);var d=EdgeAt(j+1);
           var aTop=p+a*(r-.0016f)+Y(h);var dTop=p+d*(r-.0016f)+Y(h);
           Quad(p+d*r,p+a*r,p+a*r+Y(h-.0016f),p+d*r+Y(h-.0016f));
           Quad(p+d*r+Y(h-.0016f),p+a*r+Y(h-.0016f),aTop,dTop);
           int k=v.Count;v.AddRange(new[]{p+Y(h),dTop,aTop});uv.AddRange(new[]{Vector2.zero,Vector2.up,Vector2.right});tri.AddRange(new[]{k,k+1,k+2});
         }
       }
       Cap(path[0],(path[0]-path[1]).normalized);Cap(path[n-1],(path[n-1]-path[n-2]).normalized);
    }
    for(int j=begin;j<tri.Count;j+=3){int t=tri[j];tri[j]=tri[j+2];tri[j+2]=t;}
 }
 public GameObject Star(Vector3 p){
   for(int j=0;j<10;j++){
      Vector3 Point(int i)=>Quaternion.AngleAxis(i*36,Vector3.up)*Vector3.forward*(i%2==0?.016f:.0078f);
      var a=Point(j);var b=Point(j+1);int k=v.Count;
      v.AddRange(new[]{a,b,Y(.006f)});uv.AddRange(new[]{Vector2.zero,Vector2.one,Vector2.up});tri.AddRange(new[]{k,k+1,k+2});
      Quad(b,a,a-Y(.003f),b-Y(.003f));
   }
   var star=Flush("Star",cfg.brass);star.transform.localPosition=p+Y(.012f);return star;
 }
 public void Build(Layout l,GameConfig c,bool preview){
    map=l;cfg=c;visual=new GameObject("Carved board").transform;solid=new GameObject("Local physics").transform;
    visual.SetParent(transform,false);solid.SetParent(transform,false);
    for(int i=0;i<l.pts.Length;i+=3){var p=new Vector3(l.pts[i],0,l.pts[i+2]);v.Add(p);uv.Add(new Vector2(.5f+p.x/.62f,.5f+p.z/.62f));}
    tri.AddRange(l.index);Flush("Deck",c.surfaces[l.w],!preview);
    var border=l.outline;
    for(int j=0;j<border.Length;j++){
      var a=border[j];var b=border[(j+1)%border.Length];
      Quad(a,b,b-Y(.047f),a-Y(.047f));
    }
    Flush("Apron",c.wood);
    foreach(var line in l.walls)Wall(line.path,.0045f,.025f,false);
    Wall(border,.0045f,.032f,true);Flush("Routed rails",l.w==0?c.wood:c.surfaces[l.w],!preview);
    Wall(border.Select(p=>p+Y(.032f)).ToArray(),.002f,.0017f,true);Flush("Inlay",c.brass);
    for(int j=0;j<8;j++){
       Vector3 a=border[j*border.Length/8]+Y(.034f);
       Disc(a,.0036f,.001f,c.brass);Piece(PrimitiveType.Cube,a+Y(.00055f),new Vector3(.005f,.0001f,.00065f),c.dark).transform.localRotation=Quaternion.Euler(0,37*j,0);
    }
    foreach(var bore in l.loops){
      int id=bore.node;var p=l.nodes[id];float r=bore.r;
      bool goal=id==l.goal||(l.extra.Length>0&&id==l.extra[1]);
      var metal=id==l.goal?c.brass:c.cyan;
      int count=Mathf.CeilToInt(2*Mathf.PI*r/.0035f);
      Vector3 Circle(int i)=>p+Quaternion.AngleAxis(-360f*i/count,Vector3.up)*Vector3.right*r;
      for(int i=0;i<count;i++){var a=Circle(i);var b=Circle(i+1);Quad(b,a,a-Y(.046f),b-Y(.046f));}
      Flush("Bore",goal?metal:c.dark,!preview);
      if(goal){
         Disc(p-Y(.019f),r,.002f,metal);
         if(!preview)Box(p-Y(.019f),new Vector3(2*r,.002f,2*r),"Cup");
         Wall(Enumerable.Range(0,count).Select(i=>p+(Circle(i)-p)*1.12f).ToArray(),.0021f,.0018f,true);
         Flush("Socket",metal);
      }
    }
    var table=Piece(PrimitiveType.Cube,Y(-.135f),new Vector3(5,.012f,5),c.table,"Worktop");table.transform.SetParent(transform,false);
 }
 void OnDestroy(){foreach(var mesh in meshes)Destroy(mesh);}
}
}

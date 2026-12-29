using UnityEngine;
namespace MM {
 public static class Framing {
  public static Rect Safe(Rect s,bool home){
    if(s.width>s.height)return home?new Rect(s.x+.45f*s.width,s.y,s.width*.55f,s.height):new Rect(s.x+s.width*.14f,s.y,s.width*.72f,s.height);
    return home?new Rect(s.x,s.y+s.height*.27f,s.width,s.height*.46f):new Rect(s.x,s.y+s.height*.17f,s.width,s.height*.66f);
  }
  public static void Fit(Camera cam,bool home,int mode,Transform visual,Vector3 point,float radius){
    var r=Safe(Screen.safeArea,home);cam.ResetProjectionMatrix();cam.aspect=(float)Screen.width/Screen.height;
    cam.nearClipPlane=.03f;cam.farClipPlane=25;cam.orthographic=mode==1;
    float h=radius*Screen.height/Mathf.Min(r.width,r.height);
    cam.orthographicSize=h;cam.fieldOfView=31;
    cam.transform.rotation=Quaternion.Euler(mode==1?90:home?65:75,0,0);
    var target=mode==2?visual.TransformPoint(point)*.45f:Vector3.zero;
    cam.transform.position=target-cam.transform.forward*(h*(mode==2?2.86f:4.05f));
    var m=cam.projectionMatrix;
    float x=2*r.center.x/Screen.width-1,y=2*r.center.y/Screen.height-1;
    if(cam.orthographic){m.m03=x;m.m13=y;}else{m.m02=-x;m.m12=-y;}
    cam.projectionMatrix=m;
  }
 }
}

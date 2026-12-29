using UnityEngine;
namespace MM {
public sealed class MarbleController:MonoBehaviour {
 public Rigidbody body;
 public Transform art,shadow;
 public int start,goal;
 public bool docked;
 public float settle,cooldown;
 public AudioDirector audioBus;
 public bool supported;
 float nextSound;
 public void Place(Vector3 point,float radius){
   docked=false;settle=0;cooldown=0;supported=false;
   body.isKinematic=false;body.detectCollisions=true;
   body.position=point+Vector3.up*(radius+.001f);body.linearVelocity=body.angularVelocity=Vector3.zero;
 }
 public static Vector3 Gravity(Quaternion tilt)=>Quaternion.Inverse(tilt)*Vector3.down*9.81f;
 public void Accelerate(Quaternion tilt,float drag,Vector3 field){
    var v=body.linearVelocity;
    var planar=new Vector3(v.x,0,v.z);
    if(supported){
       field-=Vector3.ClampMagnitude(planar/Time.fixedDeltaTime,drag);
       field-=planar*planar.magnitude*3.6f;
    }
    body.AddForce(Gravity(tilt)+field,ForceMode.Acceleration);
    supported=false;
 }
 void OnCollisionStay(Collision c){for(int i=0;i<c.contactCount;i++)if(c.GetContact(i).normal.y>.6f)supported=true;}
 void OnCollisionEnter(Collision c){
    OnCollisionStay(c);
    if(Time.time>=nextSound&&c.impulse.magnitude>.006f&&audioBus){audioBus.Cue(0,Mathf.Clamp01(c.impulse.magnitude*30));nextSound=Time.time+.12f;}
 }
 public void Sync(){
    art.localPosition=transform.position;art.localRotation=transform.rotation;
    shadow.localPosition=new Vector3(transform.position.x,.00045f,transform.position.z);
    shadow.gameObject.SetActive(!docked&&transform.position.y>.003f&&transform.position.y<.021f);
 }
}
}

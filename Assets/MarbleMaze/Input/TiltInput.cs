using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using System.Collections.Generic;
using TouchPhase=UnityEngine.InputSystem.TouchPhase;
namespace MM {
public sealed class TiltInput:MonoBehaviour {
 public Vector2 value,anchor,position;
 public bool held,missing;
 int owner=-1;
 Vector2 zero,sample;
 Sensor sensor;
 double last;
 float stale;
 bool calibrate=true;
 readonly List<RaycastResult> hits=new();
 public void ResetInput(){
    value=Vector2.zero;owner=-1;held=false;calibrate=true;
    if(sensor!=null&&sensor.added)InputSystem.DisableDevice(sensor);
    sensor=null;stale=0;
 }
 void OnDisable()=>ResetInput();
 public void Center(){calibrate=true;missing=false;}
 bool Blocked(Vector2 p){
    if(!EventSystem.current)return false;
    hits.Clear();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=p},hits);return hits.Count!=0;
 }
 public static Vector2 Radial(Vector2 d){
    float m=d.magnitude;return m<.03f?Vector2.zero:d.normalized*Mathf.Pow(Mathf.Clamp01((m-.03f)/.97f),1.5f);
 }
 public void Read(Profile prefs,InputAction move){
    Vector2 d=move.ReadValue<Vector2>();
    float range=.2f*Mathf.Min(Screen.width,Screen.height);
    if(prefs.control==2&&!missing){
       if(sensor==null){
          sensor=(Sensor)GravitySensor.current??Accelerometer.current;
          if(sensor!=null){InputSystem.EnableDevice(sensor);last=-1;}
          else missing=true;
       }
       if(sensor!=null){
          stale+=Time.unscaledDeltaTime;
          if(sensor.added&&sensor.lastUpdateTime!=last){
            last=sensor.lastUpdateTime;
            Vector3 g=sensor is GravitySensor gs?gs.gravity.ReadValue():((Accelerometer)sensor).acceleration.ReadValue();
            if(g.sqrMagnitude>.01f){
               stale=0;Vector2 projected=g.normalized;
               if(calibrate){zero=sample=projected;calibrate=false;}
               sample=Vector2.Lerp(sample,projected,1-Mathf.Exp(-15*Time.unscaledDeltaTime));
               d+=(sample-zero)*3.8f;
            }
          }
          if(stale>1){missing=true;ResetInput();}
       }
    }
    if(prefs.control!=2||missing){
      if(held){
         bool found=false;
         if(owner==-2&&Mouse.current!=null&&Mouse.current.leftButton.isPressed){position=Mouse.current.position.ReadValue();found=true;}
         else if(Touchscreen.current!=null)foreach(var t in Touchscreen.current.touches)
            if(t.touchId.ReadValue()==owner&&t.press.isPressed&&t.phase.ReadValue()!=TouchPhase.Canceled){found=true;position=t.position.ReadValue();break;}
         if(!found){owner=-1;held=false;}
      }else{
         void Begin(int id,Vector2 p){
           if(held||Blocked(p))return;
           var safe=Screen.safeArea;
           anchor=prefs.control==1?new Vector2(prefs.left?safe.xMin+range:safe.xMax-range,safe.yMin+range*1.8f):p;
           if((p-anchor).magnitude>range)return;
           owner=id;held=true;position=p;
         }
         if(Touchscreen.current!=null)foreach(var t in Touchscreen.current.touches)if(t.press.wasPressedThisFrame)Begin(t.touchId.ReadValue(),t.position.ReadValue());
         if(Mouse.current!=null&&Mouse.current.leftButton.wasPressedThisFrame)Begin(-2,Mouse.current.position.ReadValue());
      }
      if(held)d+=(position-anchor)/range;
    }
    if(prefs.invertX)d.x=-d.x;if(prefs.invertY)d.y=-d.y;
    value=Radial(d*prefs.sensitivity);
 }
}
}

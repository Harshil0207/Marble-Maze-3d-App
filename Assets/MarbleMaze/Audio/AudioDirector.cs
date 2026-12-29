using UnityEngine;
namespace MM {
public sealed class AudioDirector:MonoBehaviour {
 readonly AudioSource[] rolls=new AudioSource[3];
 AudioSource fx;
 readonly AudioClip[] sounds=new AudioClip[6];
 public Profile prefs;
 AudioClip Sound(float hz,float seconds,float noise,bool loop){
    int n=(int)(24000*seconds);var buffer=new float[n];var rng=new System.Random(n+(int)hz);float smoothed=0;
    for(int i=0;i<n;i++){
       float t=i/24000f;
       smoothed=Mathf.Lerp(smoothed,(float)rng.NextDouble()*2-1,hz/1500f);
       buffer[i]=(smoothed*noise+Mathf.Sin(6.283185f*t*hz)*(loop?.025f:.26f))*(loop?1:Mathf.Exp(-6*t/seconds))*Mathf.Min(1,i/40f);
    }
    var clip=AudioClip.Create("Resonance",n,1,24000,false);clip.SetData(buffer,0);return clip;
 }
 public void Init(GameConfig c){
    fx=gameObject.AddComponent<AudioSource>();fx.outputAudioMixerGroup=c.effects;
    for(int i=0;i<6;i++)sounds[i]=Sound(new[]{179,1260,720,87,330,960}[i],i==5?.75f:.24f,i==1||i==5?.04f:.54f,false);
    for(int i=0;i<3;i++){
      var a=rolls[i]=gameObject.AddComponent<AudioSource>();a.outputAudioMixerGroup=c.ambient;
      a.clip=Sound(160+i*250,1,.7f,true);a.loop=true;a.volume=0;a.Play();
    }
 }
 public void Roll(float speed,int surface){
   for(int i=0;i<3;i++){
     rolls[i].volume=Mathf.MoveTowards(rolls[i].volume,i==surface?Mathf.Clamp01(speed*2)*prefs.ambient:0,Time.unscaledDeltaTime*4);
     rolls[i].pitch=.6f+speed*1.7f;
   }
 }
 public void Cue(int i,float amplitude=1){
   fx.PlayOneShot(sounds[i],amplitude*prefs.effects);
   if(i!=0&&prefs.vibration){
#if UNITY_ANDROID && !UNITY_EDITOR
    try{
     using var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
     using var activity=player.GetStatic<AndroidJavaObject>("currentActivity");
     using var vibrator=activity.Call<AndroidJavaObject>("getSystemService","vibrator");
     if(vibrator.Call<bool>("hasVibrator"))vibrator.Call("vibrate",i==3?35L:14L);
    }catch(System.Exception){prefs.vibration=false;}
#endif
   }
 }
 void OnDestroy(){foreach(var sound in sounds)if(sound)Destroy(sound);foreach(var a in rolls)if(a)Destroy(a.clip);}
}
}

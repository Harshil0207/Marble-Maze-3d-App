using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Audio;
using TMPro;
namespace MM {
[CreateAssetMenu] public class GameConfig:ScriptableObject {
 [Tooltip("Kilograms"),Range(.02f,.1f)] public float mass=.055f;
 [Tooltip("Degrees"),Range(6,18)]public float maxTilt=14;
 [Tooltip("Degrees per second"),Range(25,180)]public float rate=85;
 [Tooltip("Metres per second squared"),Range(0,.5f)]public float braking=.125f;
 public Material[] surfaces,skins;
 public string[] names,worlds;
 public Material wood,brass,dark,cyan,red,table,shadow;
 public Cubemap studio;
 public RenderPipelineAsset[] pipelines;
 public GameObject marble,button;
 public TMP_FontAsset font,bold;
 public AudioMixerGroup effects,ambient;
 public UnityEngine.InputSystem.InputActionAsset input;
 public Sprite panel;
}
}

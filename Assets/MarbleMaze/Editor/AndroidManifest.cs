#if UNITY_ANDROID
using UnityEditor.Android;
using System.IO;
using System.Xml;
namespace MM.Editor {
 public sealed class AndroidManifest:IPostGenerateGradleAndroidProject {
    public int callbackOrder=>250;
    public void OnPostGenerateGradleAndroidProject(string path){
      const string ns="http://schemas.android.com/apk/res/android";
      var file=Path.Combine(path,"src/main/AndroidManifest.xml");
      var xml=new XmlDocument();xml.Load(file);var root=xml.DocumentElement;
      var application=(XmlElement)root.SelectSingleNode("application");
      application.SetAttribute("allowBackup",ns,"false");
      var permission=xml.CreateElement("uses-permission");
      permission.SetAttribute("name",ns,"android.permission.VIBRATE");root.AppendChild(permission);
      foreach(var feature in new[]{"android.hardware.sensor.accelerometer","android.hardware.sensor.gyroscope"}){
        var tag=xml.CreateElement("uses-feature");tag.SetAttribute("name",ns,feature);tag.SetAttribute("required",ns,"false");root.AppendChild(tag);
      }
      xml.Save(file);
    }
 }
}
#endif

using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace MM.Editor {
public class CampaignWindow:EditorWindow {
 int level=1;
 Layout selected;
 bool solution,colliders;
 [MenuItem("Marble Maze/Campaign")]
 public static void Open()=>GetWindow<CampaignWindow>("Campaign");
 void OnEnable()=>SceneView.duringSceneGui+=Draw;
 void OnDisable()=>SceneView.duringSceneGui-=Draw;
 public static void Generate(){
    using var p=Process.Start(new ProcessStartInfo("node","Tools/bake.mjs"){UseShellExecute=false,CreateNoWindow=true});
    p.WaitForExit();if(p.ExitCode!=0)throw new Exception("Generator rejected campaign");
    AssetDatabase.Refresh();ValidateAll();
 }
 public static void ValidateAll(){
    var rows=File.ReadAllLines("Reports/validation.csv");
    if(rows.Length!=501)throw new InvalidDataException("Expected 500 entries");
    var hashes=new System.Collections.Generic.HashSet<string>();
    for(int i=1;i<=500;i++){
       var m=Layout.Load(i);var fields=rows[i].Split(',');
       using var stream=new System.IO.Compression.GZipStream(File.OpenRead(Setup.Root+"Resources/Boards/"+m.id+".bytes"),System.IO.Compression.CompressionMode.Decompress);
       using var sha=System.Security.Cryptography.SHA256.Create();
       string digest=BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant();
       if(fields[0]!=m.id||fields[2]!=digest||fields[5]!="pass"||!hashes.Add(digest)||m.stars.Any(s=>!m.walk.Contains(s))||m.walk.Last()!=m.goal||m.walk.Any(j=>m.holes.Contains(j)))throw new InvalidDataException("Invalid "+i);
    }
    UnityEngine.Debug.Log("500 structural records checked.");
 }
 void OnGUI(){
   level=EditorGUILayout.IntSlider("Level",level,1,500);
   if(GUILayout.Button("Generate"))Generate();
   if(GUILayout.Button("Validate All"))ValidateAll();
   if(GUILayout.Button("Jump to Level")){
     selected=Layout.Load(level);Selection.activeObject=Resources.Load<TextAsset>("Boards/"+selected.id);
     SceneView.lastActiveSceneView?.LookAt(Vector3.zero,Quaternion.Euler(90,0,0),.4f,true);
   }
   if(GUILayout.Button("Play Selected")&&EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()){
     PlayerPrefs.SetInt("MazePreview",level);EditorSceneManager.OpenScene(Setup.Scenes[0]);EditorApplication.isPlaying=true;
   }
   solution=GUILayout.Toggle(solution,"Show Solution");colliders=GUILayout.Toggle(colliders,"Inspect Colliders");
   if(GUILayout.Button("Export Report")){
     var path=EditorUtility.SaveFilePanel("Report","","validation","csv");if(path.Length>0)File.Copy("Reports/validation.csv",path,true);
   }
   if(GUI.changed)SceneView.RepaintAll();
 }
 void Draw(SceneView view){
   if(selected==null)return;
   if(colliders){
     Handles.color=Color.red;foreach(var line in selected.walls)Handles.DrawAAPolyLine(4,line.path);
     foreach(var bore in selected.loops)Handles.DrawWireDisc(selected.nodes[bore.node],Vector3.up,bore.r);
   }
   if(solution){
     Handles.color=Color.yellow;
     for(int i=1;i<selected.walk.Length;i++){
        int a=selected.walk[i-1],b=selected.walk[i];Handles.DrawAAPolyLine(3,selected.edges.First(e=>e.a==a&&e.b==b||e.b==a&&e.a==b).path);
     }
   }
 }
}
}

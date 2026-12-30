using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
namespace MM.Editor {
public static class AndroidBuildTools {
 const string Id="com.oakorbit.marblemaze3d";
 static string Env(string key)=>Environment.GetEnvironmentVariable("MM_"+key);
 static string Require(string key)=>Env(key)??throw new BuildFailedException("Missing environment setting MM_"+key);
 public static void Configure(){
    PlayerSettings.productName="Marble Maze 3D";
    PlayerSettings.companyName="Oak Orbit";
    PlayerSettings.bundleVersion="1.0.0";
    var android=NamedBuildTarget.Android;
    PlayerSettings.SetApplicationIdentifier(android,Env("APP_ID")??Id);
    if(int.TryParse(Env("CODE"),out int code)&&code>0)PlayerSettings.Android.bundleVersionCode=code;
    else if(PlayerSettings.Android.bundleVersionCode<1)PlayerSettings.Android.bundleVersionCode=1;
    PlayerSettings.SetScriptingBackend(android,ScriptingImplementation.IL2CPP);
    PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
    PlayerSettings.Android.minSdkVersion=(AndroidSdkVersions)26;PlayerSettings.Android.targetSdkVersion=(AndroidSdkVersions)36;
    PlayerSettings.Android.optimizedFramePacing=true;
#if UNITY_ANDROID
    UnityEditor.Android.UserBuildSettings.DebugSymbols.level=Unity.Android.Types.DebugSymbolLevel.SymbolTable;
    var kind=UnityEditor.Android.AndroidPlatformIconKind.Adaptive;
    var icons=PlayerSettings.GetPlatformIcons(android,kind);
    var layers=new[]{"background","foreground"}.Select(s=>AssetDatabase.LoadAssetAtPath<Texture2D>(Setup.Root+"Art/"+s+".png")).ToArray();
    foreach(var icon in icons)icon.SetTextures(layers);
    PlayerSettings.SetPlatformIcons(android,kind,icons);
#endif
    PlayerSettings.defaultInterfaceOrientation=UIOrientation.AutoRotation;
    PlayerSettings.allowedAutorotateToPortrait=true;PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
    PlayerSettings.allowedAutorotateToLandscapeLeft=true;PlayerSettings.allowedAutorotateToLandscapeRight=true;
    PlayerSettings.colorSpace=ColorSpace.Linear;
    PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);
    PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{GraphicsDeviceType.Vulkan,GraphicsDeviceType.OpenGLES3});
    foreach(bool bundle in new[]{false,true}){
       string path=Setup.Root+"Editor/"+(bundle?"Release":"Emulator")+".asset";
       if(AssetDatabase.LoadAssetAtPath<AndroidRecipe>(path))continue;
       var profile=ScriptableObject.CreateInstance<AndroidRecipe>();profile.bundle=bundle;profile.x64=!bundle;
       AssetDatabase.CreateAsset(profile,path);
    }
 }
 [MenuItem("Marble Maze/Build/Test APK")] public static void Apk()=>Build(false);
 [MenuItem("Marble Maze/Build/Signed bundle")] public static void Bundle()=>Build(true);
 static void Build(bool release){
    if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android))throw new BuildFailedException("Install Android Build Support including IL2CPP.");
    if(Setup.Scenes.Any(s=>!File.Exists(s)))throw new BuildFailedException("Run Setup first.");
    if(release){
       Require("APP_ID");Require("CODE");
       if(!File.Exists("Reports/release-approved.txt")||!File.ReadAllLines("Reports/release-approved.txt").SequenceEqual(File.ReadAllLines("Reports/validation.csv").Skip(1).Select(line=>line.Split(',')[2])))throw new BuildFailedException("Verify all current layout hashes in release-approved.txt before release.");
    }
    Configure();CampaignWindow.ValidateAll();
    var recipe=AssetDatabase.LoadAssetAtPath<AndroidRecipe>(Setup.Root+"Editor/"+(release?"Release":"Emulator")+".asset");
    if(recipe.bundle!=release)throw new BuildFailedException("Unexpected recipe");
    bool light=!release&&Env("LIGHT_TEST")=="1";
    if(light){
       PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.Mono2x);
       PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARMv7;
    }else if(!release&&recipe.x64)PlayerSettings.Android.targetArchitectures|=AndroidArchitecture.X86_64;
    EditorUserBuildSettings.buildAppBundle=release;EditorUserBuildSettings.development=!release;
    EditorUserBuildSettings.allowDebugging=false;EditorUserBuildSettings.connectProfiler=false;
    Directory.CreateDirectory("Builds");
    var path="Builds/MarbleMaze"+(release?".aab":"-test.apk");
    try{
      PlayerSettings.Android.useCustomKeystore=release;
      if(release){
        PlayerSettings.Android.keystoreName=Require("STORE");PlayerSettings.Android.keyaliasName=Require("ALIAS");
        PlayerSettings.Android.keystorePass=Require("STORE_PASS");PlayerSettings.Android.keyaliasPass=Require("KEY_PASS");
      }
      var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=Setup.Scenes,locationPathName=path,target=BuildTarget.Android,
         options=BuildOptions.CleanBuildCache|(release?BuildOptions.None:BuildOptions.Development)});
      File.WriteAllText(path+".report.txt",result.summary.result+" bytes="+result.summary.totalSize+" errors="+result.summary.totalErrors+" duration="+result.summary.totalTime);
      if(result.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("Build failed, inspect Editor log.");
      using var sha=System.Security.Cryptography.SHA256.Create();using var stream=File.OpenRead(path);
      File.WriteAllText(path+".sha256",BitConverter.ToString(sha.ComputeHash(stream)).Replace("-",""));
    }finally{
      PlayerSettings.Android.keyaliasPass=PlayerSettings.Android.keystorePass="";
      PlayerSettings.Android.keystoreName=PlayerSettings.Android.keyaliasName="";
      PlayerSettings.Android.useCustomKeystore=false;
      if(light)PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
      PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
    }
 }
}
}

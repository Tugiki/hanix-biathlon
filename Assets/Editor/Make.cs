using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;
using static System.Environment;
public static class Make {
 public static void Build()=>Export(false);
 public static void Bundle()=>Export(true);
 static void Export(bool android){
 PlayerSettings.companyName="OldCase Studios";PlayerSettings.productName="Hanix: Biathlon";
 PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.oldcasestudios.hanixbiathlon");
 PlayerSettings.defaultInterfaceOrientation=UIOrientation.AutoRotation;
 PlayerSettings.allowedAutorotateToPortrait=PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
 PlayerSettings.allowedAutorotateToLandscapeLeft=PlayerSettings.allowedAutorotateToLandscapeRight=true;
 PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
 PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
 PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
 PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
 PlayerSettings.Android.targetSdkVersion=(AndroidSdkVersions)36;
 PlayerSettings.Android.bundleVersionCode=1;
 var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Hanix.png");
 if(icon)PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown,new[]{icon});
 string file=Path.Combine(GetEnvironmentVariable("HANIX_OUTPUT")??"Build",android?"Android/Hanix.aab":"Windows/Hanix.exe");
 Directory.CreateDirectory(Path.GetDirectoryName(file));
 try{
 if(android){
 EditorUserBuildSettings.buildAppBundle=true;
 var pass=GetEnvironmentVariable("HANIX_PASS");
 if(string.IsNullOrEmpty(pass))throw new System.Exception("Set HANIX_KEY and HANIX_PASS");
 PlayerSettings.Android.useCustomKeystore=true;
 PlayerSettings.Android.keystoreName=GetEnvironmentVariable("HANIX_KEY");
 PlayerSettings.Android.keyaliasName="hanix";
 PlayerSettings.Android.keystorePass=PlayerSettings.Android.keyaliasPass=pass;}
 var report=BuildPipeline.BuildPlayer(new[]{"Assets/Grid.unity"},file,android?BuildTarget.Android:BuildTarget.StandaloneWindows64,BuildOptions.None);
 if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build failed");
 }finally{if(android){PlayerSettings.Android.useCustomKeystore=false;PlayerSettings.Android.keystoreName="";PlayerSettings.Android.keyaliasName="";PlayerSettings.Android.keystorePass=PlayerSettings.Android.keyaliasPass="";}}
 }
}

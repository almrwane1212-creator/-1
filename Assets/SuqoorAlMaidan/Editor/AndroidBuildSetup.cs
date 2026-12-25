using UnityEditor;
using UnityEngine;

public static class AndroidBuildSetup
{
    [MenuItem("Suqoor AlMaidan/Prepare Android Build Settings")]
    public static void PrepareAndroid()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        PlayerSettings.applicationIdentifier = "com.suqoor.almaidan";
        PlayerSettings.productName = "صقور الميدان";
        PlayerSettings.companyName = "Suqoor AlMaidan Studio";
        PlayerSettings.bundleVersion = "0.1.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.Android.androidIsGame = true;
        PlayerSettings.colorSpace = ColorSpace.Linear;
        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
        EditorUserBuildSettings.development = true;
        Debug.Log("صقور الميدان: تم تجهيز إعدادات Android. استخدم Build Settings لإنشاء APK/AAB.");
    }

    [MenuItem("Suqoor AlMaidan/Open Android Build Settings")]
    public static void OpenBuildSettings() => EditorWindow.GetWindow(System.Type.GetType("UnityEditor.BuildPlayerWindow,UnityEditor"));
}

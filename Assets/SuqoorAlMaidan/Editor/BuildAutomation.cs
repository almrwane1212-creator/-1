using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildAutomation
{
    private const string OutputPath = "Builds/Android/SuqoorAlMaidan.apk";

    public static void BuildAndroid()
    {
        AndroidBuildSetup.PrepareAndroid();
        BuildPlayer(BuildTarget.Android, OutputPath);
    }

    public static void BuildWindows()
    {
        BuildPlayer(BuildTarget.StandaloneWindows64, "Builds/Windows/SuqoorAlMaidan.exe");
    }

    private static void BuildPlayer(BuildTarget target, string outputPath)
    {
        Debug.Log("Suqoor AlMaidan CI: creating Phase 2 scenes and prefabs...");
        Phase2AssetBuilder.CreatePhase2Assets();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (!Phase2ProjectValidator.Validate())
            throw new BuildFailedException("Phase 2 asset validation failed. See the Unity Console for details.");

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
        string[] scenes =
        {
            "Assets/SuqoorAlMaidan/Scenes/MainMenu.unity",
            "Assets/SuqoorAlMaidan/Scenes/Phase1_Training.unity"
        };

        foreach (string scene in scenes)
        {
            if (!File.Exists(scene)) throw new FileNotFoundException("Required scene was not generated", scene);
        }

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = target,
            options = BuildOptions.Development | BuildOptions.AllowDebugging
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException(target + " build failed: " + report.summary.result);
        Debug.Log("Suqoor AlMaidan CI: build created at " + outputPath);
    }
}

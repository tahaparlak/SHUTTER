using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Teslim için Windows build'i alır: SHUTTER > 4 - Windows Build Al
// Çıktı: <proje>/Builds/Windows/SHUTTER.exe (Builds klasörü Git'e girmez).
public static class ShutterBuild
{
    private const string OutputPath = "Builds/Windows/SHUTTER.exe";

    [MenuItem("SHUTTER/4 - Windows Build Al")]
    public static void BuildWindows()
    {
        PlayerSettings.companyName = "CSE4213";
        PlayerSettings.productName = "SHUTTER";
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.SplashScreen.show = false; // oyun kendi diyafram geçişiyle açılır
        PlayerSettings.runInBackground = false;   // pencere arkadayken oyun durur
        var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Art/UI/AppIcon.png");
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.defaultIsNativeResolution = true;

        Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));

        var options = new BuildPlayerOptions
        {
            scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes),
            locationPathName = OutputPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildSummary summary = BuildPipeline.BuildPlayer(options).summary;
        bool ok = summary.result == BuildResult.Succeeded;
        string message = $"SHUTTER build: {summary.result}, hata={summary.totalErrors}, uyarı={summary.totalWarnings}, " +
                         $"boyut={summary.totalSize / (1024f * 1024f):0.0} MB, süre={summary.totalTime.TotalSeconds:0} sn";
        if (ok) Debug.Log(message); else Debug.LogError(message);

        if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        else if (ok) EditorUtility.RevealInFinder(OutputPath);
    }
}

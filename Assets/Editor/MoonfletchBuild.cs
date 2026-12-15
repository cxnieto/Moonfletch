using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class MoonfletchBuild
{
    private const string Product = "Moonfletch";
    private const string Company = "Christian Nieto";
    private const string Version = "1.0.0";
    private const string CatalogFolder = "Assets/Resources";
    private const string CatalogPath = CatalogFolder + "/StageCatalog.asset";

    private static readonly string[] Scenes = { "Assets/Scenes/Menu.unity", "Assets/Scenes/Main.unity" };

    [MenuItem("Moonfletch/Apply Player Settings")]
    public static void ApplyPlayerSettings()
    {
        PlayerSettings.productName = Product;
        PlayerSettings.companyName = Company;
        PlayerSettings.bundleVersion = Version;
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = false;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.christiannieto.moonfletch");
        EditorBuildSettings.scenes = System.Array.ConvertAll(Scenes, path => new EditorBuildSettingsScene(path, true));
        EnsureCatalog();
        MoonfletchArt.EnsureAssets();
        AssetDatabase.SaveAssets();
        Debug.Log("[MoonfletchBuild] Player settings applied");
    }

    [MenuItem("Moonfletch/Build Windows")]
    public static void BuildWindows()
    {
        MoonfletchArt.ApplyArtPass();
        ApplyPlayerSettings();

        string folder = Path.Combine("Builds", "Windows");
        Directory.CreateDirectory(folder);

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = Scenes,
            target = BuildTarget.StandaloneWindows64,
            locationPathName = Path.Combine(folder, Product + ".exe"),
            options = BuildOptions.None
        });

        if (File.Exists("CREDITS.txt")) File.Copy("CREDITS.txt", Path.Combine(folder, "CREDITS.txt"), true);

        BuildSummary summary = report.summary;
        Debug.Log($"[MoonfletchBuild] result={summary.result} errors={summary.totalErrors} warnings={summary.totalWarnings} bytes={summary.totalSize}");

        if (Application.isBatchMode) EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
    }

    private static void EnsureCatalog()
    {
        if (AssetDatabase.LoadAssetAtPath<StageCatalog>(CatalogPath) != null) return;
        if (!AssetDatabase.IsValidFolder(CatalogFolder)) AssetDatabase.CreateFolder("Assets", "Resources");
        AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<StageCatalog>(), CatalogPath);
    }
}

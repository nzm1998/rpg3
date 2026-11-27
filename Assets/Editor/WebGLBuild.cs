using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class WebGLBuild
{
    public static void Build()
    {
        string outDir = Path.GetFullPath(Path.Combine("Builds", "WebGL"));
        if (Directory.Exists(outDir))
        {
            Directory.Delete(outDir, true);
        }
        Directory.CreateDirectory(outDir);

        PlayerSettings.productName = "rpg3";
        PlayerSettings.companyName = "nzm";
        // GitHub Pages 无法自动带 Content-Encoding，禁用压缩避免部署后打不开
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = false;
        PlayerSettings.WebGL.template = "APPLICATION:Default";

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[]
            {
                "Assets/Scenes/RPG1.unity",
                "Assets/Scenes/RPG2.unity"
            },
            locationPathName = outDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        Console.WriteLine($"[WebGLBuild] result={summary.result} errors={summary.totalErrors} " +
                          $"warnings={summary.totalWarnings} size={summary.totalSize} time={summary.totalTime}");

        if (summary.result != BuildResult.Succeeded)
        {
            throw new Exception("WebGL build failed: " + summary.result);
        }
    }
}

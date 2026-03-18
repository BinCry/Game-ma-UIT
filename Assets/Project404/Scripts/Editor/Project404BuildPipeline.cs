using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Project404.Editor
{
    public static class Project404BuildPipeline
    {
        private const string BuildRoot = "Builds/Windows";
        private const string BuildName = "Project404.exe";

        [MenuItem("Project404/Build/Windows x64")]
        public static void BuildWindows64Menu()
        {
            BuildWindows64Internal();
        }

        public static void BuildWindows64Batchmode()
        {
            var result = BuildWindows64Internal();
            EditorApplication.Exit(result == BuildResult.Succeeded ? 0 : 1);
        }

        private static BuildResult BuildWindows64Internal()
        {
            var scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .Where(path => !string.IsNullOrWhiteSpace(path))
                .ToArray();

            if (scenes.Length == 0)
            {
                Debug.LogError("[Project404] No enabled scenes found in Build Settings.");
                return BuildResult.Failed;
            }

            var outputDirectory = Path.GetFullPath(BuildRoot);
            if (Directory.Exists(outputDirectory))
            {
                Directory.Delete(outputDirectory, true);
            }

            Directory.CreateDirectory(outputDirectory);

            var outputPath = Path.Combine(outputDirectory, BuildName);
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None
            };

            Debug.Log($"[Project404] Build start: {outputPath}");
            Debug.Log($"[Project404] Scenes: {string.Join(", ", scenes)}");

            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;

            LogSummary(summary, outputPath);

            return summary.result;
        }

        private static void LogSummary(BuildSummary summary, string outputPath)
        {
            Debug.Log($"[Project404] Build result: {summary.result}");
            Debug.Log($"[Project404] Output path: {outputPath}");
            Debug.Log($"[Project404] Total time: {summary.totalTime}");
            Debug.Log($"[Project404] Total size: {summary.totalSize} bytes");
            Debug.Log($"[Project404] Errors: {summary.totalErrors}");
            Debug.Log($"[Project404] Warnings: {summary.totalWarnings}");
        }
    }
}

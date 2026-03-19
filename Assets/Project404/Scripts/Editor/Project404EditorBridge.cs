using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Project404.Editor
{
    [InitializeOnLoad]
    public static class Project404EditorBridge
    {
        private static readonly string ProjectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        private static readonly string ArtifactsDirectory = Path.Combine(ProjectRoot, "Artifacts");
        private static readonly string CommandPath = Path.Combine(ArtifactsDirectory, "editor-bridge-command.txt");
        private static readonly string LogPath = Path.Combine(ArtifactsDirectory, "editor-bridge.log");
        private static readonly string StatusPath = Path.Combine(ArtifactsDirectory, "editor-bridge-status.txt");

        private static bool isRunning;
        private static double nextPollTime;

        static Project404EditorBridge()
        {
            Directory.CreateDirectory(ArtifactsDirectory);
            EditorApplication.update += Poll;
            WriteStatus("idle");
            AppendLog("Bridge initialized.");
        }

        private static void Poll()
        {
            if (isRunning || EditorApplication.isCompiling || EditorApplication.isUpdating || Application.isPlaying)
            {
                return;
            }

            if (EditorApplication.timeSinceStartup < nextPollTime)
            {
                return;
            }

            nextPollTime = EditorApplication.timeSinceStartup + 1d;

            if (!File.Exists(CommandPath))
            {
                return;
            }

            var command = File.ReadAllText(CommandPath).Trim();
            File.Delete(CommandPath);

            if (string.IsNullOrWhiteSpace(command))
            {
                return;
            }

            isRunning = true;
            WriteStatus($"running:{command}");
            AppendLog($"Received command: {command}");
            EditorApplication.delayCall += () => Execute(command);
        }

        private static void Execute(string command)
        {
            try
            {
                switch (command.Trim().ToLowerInvariant())
                {
                    case "generate":
                        Project404BootstrapGenerator.GenerateAll();
                        break;
                    case "validate":
                        var report = Project404SceneValidator.ValidateProjectSceneSet();
                        AppendLog(report.ToConsoleString());
                        break;
                    case "verify":
                        var failureCount = Project404BatchVerification.VerifyAndLog();
                        AppendLog(failureCount == 0
                            ? "[Project404] Batch verification passed."
                            : $"[Project404] Batch verification failed with {failureCount} issue(s).");
                        break;
                    case "build-windows":
                        Project404BuildPipeline.BuildWindows64Menu();
                        break;
                    case "repair-campus-open":
                        Project404OpenSceneRepair.RepairCampusExteriorOpenScene();
                        break;
                    default:
                        AppendLog($"Unknown command: {command}");
                        break;
                }

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                WriteStatus($"completed:{command}");
                AppendLog($"Completed command: {command}");
            }
            catch (Exception ex)
            {
                WriteStatus($"failed:{command}");
                AppendLog($"Command failed: {command}");
                AppendLog(ex.ToString());
                Debug.LogException(ex);
            }
            finally
            {
                isRunning = false;
            }
        }

        private static void AppendLog(string message)
        {
            var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";
            File.AppendAllText(LogPath, line);
        }

        private static void WriteStatus(string status)
        {
            File.WriteAllText(StatusPath, status);
        }
    }
}

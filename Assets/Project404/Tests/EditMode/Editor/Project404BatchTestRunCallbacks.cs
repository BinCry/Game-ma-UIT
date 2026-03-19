using System;
using System.IO;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace Project404.Tests.Editor
{
    internal sealed class Project404BatchTestRunCallbacks : ICallbacks
    {
        private readonly string modeLabel;

        public Project404BatchTestRunCallbacks(string modeLabel)
        {
            this.modeLabel = string.IsNullOrWhiteSpace(modeLabel) ? "Unknown" : modeLabel;
        }

        public void RunStarted(ITestAdaptor testsToRun)
        {
            Debug.Log($"[Project404] {modeLabel} tests started.");
            WriteSummary($"status=started{Environment.NewLine}");
        }

        public void RunFinished(ITestResultAdaptor result)
        {
            var summary =
                $"status=finished{Environment.NewLine}" +
                $"mode={modeLabel}{Environment.NewLine}" +
                $"passed={result.PassCount}{Environment.NewLine}" +
                $"failed={result.FailCount}{Environment.NewLine}" +
                $"skipped={result.SkipCount}{Environment.NewLine}";

            Debug.Log($"[Project404] {modeLabel} tests finished. Passed={result.PassCount}, Failed={result.FailCount}, Skipped={result.SkipCount}.");
            WriteSummary(summary);
            EditorApplication.Exit(result.FailCount == 0 ? 0 : 1);
        }

        public void TestStarted(ITestAdaptor test)
        {
        }

        public void TestFinished(ITestResultAdaptor result)
        {
        }

        private void WriteSummary(string content)
        {
            var projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            var artifactsDirectory = Path.Combine(projectRoot, "Artifacts");
            Directory.CreateDirectory(artifactsDirectory);
            var summaryPath = Path.Combine(artifactsDirectory, $"{modeLabel}TestSummary.txt");
            File.WriteAllText(summaryPath, content);
        }
    }
}

using UnityEngine;
using UnityEditor.TestTools.TestRunner.Api;

namespace Project404.Tests.PlayMode
{
    public static class Project404PlayModeTestLauncher
    {
        public static void Run()
        {
            var api = ScriptableObject.CreateInstance<TestRunnerApi>();
            var filter = new Filter
            {
                testMode = TestMode.PlayMode
            };

            api.RegisterCallbacks(new Project404.Tests.Editor.Project404BatchTestRunCallbacks("PlayMode"));
            api.Execute(new ExecutionSettings(filter));
        }

        public static void RunBatchmode()
        {
            Run();
        }
    }
}

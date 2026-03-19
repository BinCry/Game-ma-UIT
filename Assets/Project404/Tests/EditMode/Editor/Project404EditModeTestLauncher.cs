using UnityEngine;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;

namespace Project404.Tests.EditMode
{
    public static class Project404EditModeTestLauncher
    {
        public static void Run()
        {
            var api = ScriptableObject.CreateInstance<TestRunnerApi>();
            var filter = new Filter
            {
                testMode = TestMode.EditMode
            };

            api.RegisterCallbacks(new Project404.Tests.Editor.Project404BatchTestRunCallbacks("EditMode"));
            api.Execute(new ExecutionSettings(filter));
        }

        public static void RunBatchmode()
        {
            Run();
        }
    }
}

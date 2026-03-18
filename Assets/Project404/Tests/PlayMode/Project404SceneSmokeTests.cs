using System.Collections;
using NUnit.Framework;
using Project404.Runtime.Core;
using Project404.Runtime.Gameplay;
using Project404.Runtime.Player;
using Project404.Runtime.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Project404.Tests.PlayMode
{
    public sealed class Project404SceneSmokeTests
    {
        [UnityTest]
        public IEnumerator BStorageScene_HasPlayerHudTerminalAndStressZone()
        {
            yield return LoadScene("B_Storage");

            Assert.That(Object.FindFirstObjectByType<PlayerController>(), Is.Not.Null);
            Assert.That(Object.FindFirstObjectByType<SimpleHudController>(), Is.Not.Null);
            Assert.That(Object.FindFirstObjectByType<PhoneTerminalUiController>(), Is.Not.Null);
            Assert.That(Object.FindFirstObjectByType<TerminalAccessPoint>(), Is.Not.Null);
            Assert.That(Object.FindFirstObjectByType<StressZone>(), Is.Not.Null);
            Assert.That(Object.FindFirstObjectByType<SceneSpawnPoint>(), Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator EMainScene_HasChaseEnemyAndTerminalFlowPieces()
        {
            yield return LoadScene("E_Main");

            Assert.That(Object.FindFirstObjectByType<PlayerController>(), Is.Not.Null);
            Assert.That(Object.FindFirstObjectByType<SimpleHudController>(), Is.Not.Null);
            Assert.That(Object.FindFirstObjectByType<PhoneTerminalUiController>(), Is.Not.Null);
            Assert.That(Object.FindFirstObjectByType<TerminalAccessPoint>(), Is.Not.Null);
            Assert.That(Object.FindFirstObjectByType<StressZone>(), Is.Not.Null);
            Assert.That(Object.FindFirstObjectByType<ChaseTrigger>(), Is.Not.Null);
            Assert.That(Object.FindFirstObjectByType<CompilerFragmentAgent>(), Is.Not.Null);
        }

        private static IEnumerator LoadScene(string sceneName)
        {
            var loadOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            Assert.That(loadOperation, Is.Not.Null, $"Could not begin loading scene '{sceneName}'.");

            while (!loadOperation.isDone)
            {
                yield return null;
            }

            yield return null;
        }
    }
}

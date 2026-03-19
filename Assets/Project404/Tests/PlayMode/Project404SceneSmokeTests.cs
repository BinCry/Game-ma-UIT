using System;
using System.Collections;
using System.Linq;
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

            Assert.That(UnityEngine.Object.FindFirstObjectByType<PlayerController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<SimpleHudController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<PhoneTerminalUiController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<TerminalAccessPoint>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<StressZone>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<SceneSpawnPoint>(), Is.Not.Null);
            AssertHasSceneObjectContaining("Rack");
            AssertHasSceneObjectContaining("ArchiveCrate");
        }

        [UnityTest]
        public IEnumerator EMainScene_HasChaseEnemyAndTerminalFlowPieces()
        {
            yield return LoadScene("E_Main");

            Assert.That(UnityEngine.Object.FindFirstObjectByType<PlayerController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<SimpleHudController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<PhoneTerminalUiController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<TerminalAccessPoint>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<StressZone>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<ChaseTrigger>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<CompilerFragmentAgent>(), Is.Not.Null);
            AssertHasSceneObjectContaining("ElevatorPanelL");
            AssertHasSceneObjectContaining("ElevatorPanelR");
            AssertHasSceneObjectContaining("ElevatorFrame");
            AssertHasSceneObjectContaining("LightStrip");
        }

        [UnityTest]
        public IEnumerator CentralLibraryScene_HasBooksLampsAndArchiveProps()
        {
            yield return LoadScene("Central_Library");

            Assert.That(UnityEngine.Object.FindFirstObjectByType<PlayerController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<SimpleHudController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<PhoneTerminalUiController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<TerminalAccessPoint>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<StressZone>(), Is.Not.Null);
            AssertHasSceneObjectContaining("Book_");
            AssertHasSceneObjectContaining("DeskLamp");
            AssertHasSceneObjectContaining("OpenBook");
            AssertHasSceneObjectContaining("Chair");
        }

        [UnityTest]
        public IEnumerator CMazeScene_HasClassroomLightingAndLectureConsole()
        {
            yield return LoadScene("C_Maze");

            Assert.That(UnityEngine.Object.FindFirstObjectByType<PlayerController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<SimpleHudController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<PhoneTerminalUiController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<TerminalAccessPoint>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<StressZone>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<ChaseTrigger>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<CompilerFragmentAgent>(), Is.Not.Null);
            AssertHasSceneObjectContaining("LectureConsole");
            AssertHasSceneObjectContaining("LightStrip");
            AssertHasSceneObjectContaining("TerminalPanel");
            AssertHasSceneObjectContaining("Objective");
        }

        [UnityTest]
        public IEnumerator EFloor13Scene_HasBrokenRealityPropsAndFloor13Console()
        {
            yield return LoadScene("E_Floor13");

            Assert.That(UnityEngine.Object.FindFirstObjectByType<PlayerController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<SimpleHudController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<PhoneTerminalUiController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<TerminalAccessPoint>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<StressZone>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<ChaseTrigger>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<CompilerFragmentAgent>(), Is.Not.Null);
            AssertHasSceneObjectContaining("Floor13Console");
            AssertHasSceneObjectContaining("LightStrip");
            AssertHasSceneObjectContaining("Chair");
            AssertHasSceneObjectContaining("TerminalPanel");
        }

        [UnityTest]
        public IEnumerator AServerRoomScene_HasServerCoreRacksAndFinalTerminal()
        {
            yield return LoadScene("A_ServerRoom");

            Assert.That(UnityEngine.Object.FindFirstObjectByType<PlayerController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<SimpleHudController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<PhoneTerminalUiController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<TerminalAccessPoint>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<StressZone>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<SceneSpawnPoint>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindObjectsByType<EndingTrigger>(FindObjectsInactive.Include, FindObjectsSortMode.None), Has.Length.EqualTo(2));
            AssertHasSceneObjectContaining("ServerRackBody");
            AssertHasSceneObjectContaining("ServerMonitor");
            AssertHasSceneObjectContaining("ServerRoom_CeilingLight");
            AssertHasSceneObjectContaining("RootTerminal");
            AssertHasSceneObjectContaining("ServerCoreField");
        }

        [UnityTest]
        public IEnumerator CampusExteriorScene_HasTreeLampAndCampusRecognitionProps()
        {
            yield return LoadScene("Campus_Exterior");

            Assert.That(UnityEngine.Object.FindFirstObjectByType<PlayerController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<SimpleHudController>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<StressZone>(), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<CompilerFragmentAgent>(), Is.Not.Null);
            AssertHasSceneObjectContaining("TreeTrunk");
            AssertHasSceneObjectContaining("LampPole");
            AssertHasSceneObjectContaining("CampusNameSign");
            AssertHasSceneObjectContaining("DirectionalTotem");
            AssertHasSceneObjectContaining("RoadSign");
            AssertHasSceneObjectContaining("ShuttleStop");
            AssertHasSceneObjectContaining("ServiceHouseSign");
            AssertHasSceneObjectContaining("BlockB");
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

        private static void AssertHasSceneObjectContaining(string fragment)
        {
            var transforms = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var found = transforms.Any(transform => transform != null && transform.name.IndexOf(fragment, StringComparison.OrdinalIgnoreCase) >= 0);
            Assert.That(found, Is.True, $"Expected at least one scene object containing '{fragment}'.");
        }
    }
}

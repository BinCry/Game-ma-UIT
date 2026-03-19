using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Project404.Editor;
using Project404.Runtime.Gameplay;
using Project404.Runtime.Interaction;
using Project404.Runtime.Player;
using Project404.Runtime.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityObject = UnityEngine.Object;

namespace Project404.Tests.EditMode
{
    public sealed class Project404SceneValidatorTests
    {
        [Test]
        public void ValidateProjectSceneSet_PassesForGeneratedScenes()
        {
            var report = Project404SceneValidator.ValidateProjectSceneSet();

            Assert.That(report.HasErrors, Is.False, report.ToConsoleString());
            Assert.That(report.SceneEntries, Has.Count.GreaterThanOrEqualTo(7));
        }

        [Test]
        public void ValidateScene_ReportsMissingScenePiecesAndSerializedReferences()
        {
            try
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

                var playerRoot = new GameObject("P404_Student");
                var characterController = playerRoot.AddComponent<CharacterController>();
                var interactionSystem = playerRoot.AddComponent<InteractionSystem>();
                var playerCameraRoot = new GameObject("CameraRoot");
                playerCameraRoot.transform.SetParent(playerRoot.transform, false);
                var playerCamera = playerCameraRoot.AddComponent<Camera>();

                var flashlightRoot = new GameObject("Flashlight");
                flashlightRoot.transform.SetParent(playerCamera.transform, false);
                var flashlight = flashlightRoot.AddComponent<Light>();
                flashlight.enabled = false;

                var playerController = playerRoot.AddComponent<PlayerController>();
                SetReference(playerController, "characterController", characterController);
                SetReference(playerController, "playerCamera", playerCamera);
                SetReference(playerController, "interactionSystem", interactionSystem);
                SetReference(playerController, "flashlight", flashlight);
                SetReference(interactionSystem, "interactionCamera", playerCamera);

                var entry = Project404SceneValidator.ValidateScene(scene, "E_Main");

                Assert.That(entry.Errors, Has.Some.Contains("PlayerController root object must be tagged Player."));
                Assert.That(entry.Errors, Has.Some.Contains("PlayerController.playerCamera must be tagged MainCamera."));
                Assert.That(entry.Errors, Has.Some.Contains("PlayerController.inputActions"));
                AssertHasErrorContaining(entry.Errors, "SimpleHudController");
                AssertHasErrorContaining(entry.Errors, "PhoneTerminalUiController");
                AssertHasErrorContaining(entry.Errors, "TerminalAccessPoint");
                AssertHasErrorContaining(entry.Errors, "ChapterExitTrigger");
                AssertHasErrorContaining(entry.Errors, "ChaseTrigger");
                AssertHasErrorContaining(entry.Errors, "SceneSpawnPoint");
            }
            finally
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        [Test]
        public void ValidateScene_ReportsServerRoomEndingAndTerminalContracts()
        {
            try
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

                var entry = Project404SceneValidator.ValidateScene(scene, "A_ServerRoom");

                Assert.That(entry.Errors, Has.Some.Contains("Expected 1 SimpleHudController component(s)"));
                Assert.That(entry.Errors, Has.Some.Contains("Expected 1 PhoneTerminalUiController component(s)"));
                Assert.That(entry.Errors, Has.Some.Contains("Expected 1 TerminalAccessPoint component(s)"));
                Assert.That(entry.Errors, Has.Some.Contains("Expected 1 SceneSpawnPoint component(s)"));
                Assert.That(entry.Errors, Has.Some.Contains("Expected 2 EndingTrigger component(s) in scene 'A_ServerRoom', found 0."));
            }
            finally
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        private static void SetReference(UnityObject target, string fieldName, UnityObject value)
        {
            var serializedObject = new SerializedObject(target);
            var property = serializedObject.FindProperty(fieldName);
            Assert.That(property, Is.Not.Null, $"Field '{fieldName}' not found on {target.GetType().Name}.");
            Assert.That(property.propertyType, Is.EqualTo(SerializedPropertyType.ObjectReference), $"Field '{fieldName}' on {target.GetType().Name} is not an object reference.");
            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AssertHasErrorContaining(IEnumerable<string> errors, string fragment)
        {
            Assert.That(
                errors.Any(error => error.IndexOf(fragment, StringComparison.Ordinal) >= 0),
                Is.True,
                $"Expected an error containing '{fragment}'.");
        }
    }
}

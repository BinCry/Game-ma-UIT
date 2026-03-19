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
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var playerRoot = new GameObject("P404_Student");
            playerRoot.tag = "Player";
            var characterController = playerRoot.AddComponent<CharacterController>();
            var interactionSystem = playerRoot.AddComponent<InteractionSystem>();
            var playerCameraRoot = new GameObject("CameraRoot");
            playerCameraRoot.transform.SetParent(playerRoot.transform, false);
            var playerCamera = playerCameraRoot.AddComponent<Camera>();
            playerCamera.tag = "MainCamera";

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

            Assert.That(entry.Errors, Has.Some.Contains("PlayerController.inputActions"));
            Assert.That(entry.Errors, Has.Some.Contains("Missing SimpleHudController"));
            Assert.That(entry.Errors, Has.Some.Contains("Missing TerminalAccessPoint"));

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        private static void SetReference(Object target, string fieldName, Object value)
        {
            var serializedObject = new SerializedObject(target);
            var property = serializedObject.FindProperty(fieldName);
            Assert.That(property, Is.Not.Null, $"Field '{fieldName}' not found on {target.GetType().Name}.");
            Assert.That(property.propertyType, Is.EqualTo(SerializedPropertyType.ObjectReference), $"Field '{fieldName}' on {target.GetType().Name} is not an object reference.");
            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

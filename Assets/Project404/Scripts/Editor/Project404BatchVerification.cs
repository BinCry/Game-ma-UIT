using System;
using System.Collections.Generic;
using System.Linq;
using Project404.Runtime.Core;
using Project404.Runtime.Gameplay;
using Project404.Runtime.Interaction;
using Project404.Runtime.Player;
using Project404.Runtime.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project404.Editor
{
    public static class Project404BatchVerification
    {
        [MenuItem("Project404/Validate/Batch Verification")]
        public static void VerifyMenu()
        {
            var failureCount = VerifyAndLog();
            if (failureCount == 0)
            {
                EditorUtility.DisplayDialog("Project404 Batch Verification", "Verification passed.", "OK");
                return;
            }

            EditorUtility.DisplayDialog("Project404 Batch Verification", $"Verification failed with {failureCount} issue(s). See Console for details.", "OK");
        }

        public static void VerifyBatchmode()
        {
            var failureCount = VerifyAndLog();
            EditorApplication.Exit(failureCount == 0 ? 0 : 1);
        }

        public static int VerifyAndLog()
        {
            var failures = RunVerification();
            if (failures.Count == 0)
            {
                Debug.Log("[Project404] Batch verification passed.");
                return 0;
            }

            foreach (var failure in failures)
            {
                Debug.LogError($"[Project404] {failure}");
            }

            return failures.Count;
        }

        private static List<string> RunVerification()
        {
            var failures = new List<string>();
            var validationReport = Project404SceneValidator.ValidateProjectSceneSet();
            if (validationReport.HasErrors)
            {
                failures.Add(validationReport.ToConsoleString());
            }

            VerifyGeneratedScenes(failures);
            VerifySyntheticValidatorContracts(failures);
            return failures;
        }

        private static void VerifyGeneratedScenes(List<string> failures)
        {
            var requiredSceneFragments = new Dictionary<string, string[]>
            {
                ["B_Storage"] = new[] { "ArchiveLabel", "FilingCabinet", "Pallet", "SoulLinkTerminal" },
                ["Campus_Exterior"] = new[] { "CampusNameSign", "DirectionalTotem", "RoadSign", "ShuttleStop", "ServiceHouseSign", "BlockB", "BlockC", "BlockE" },
                ["E_Main"] = new[] { "TurnstilePedestal", "ElevatorIndicator", "InfoKiosk", "ElevatorConsole" },
                ["Central_Library"] = new[] { "StudyBooth", "ReturnBin", "BookCart", "LibraryConsole" },
                ["C_Maze"] = new[] { "WallClock", "LooseBackpack", "ProjectorBody", "LectureConsole" },
                ["E_Floor13"] = new[] { "FloatingMonitor", "RollingChair", "RiftCable", "Floor13Console" },
                ["A_ServerRoom"] = new[] { "ControlCabinet", "CableTray", "WarningStripe", "RootTerminal" }
            };

            var previousScene = EditorSceneManager.GetActiveScene();
            var previousScenePath = previousScene.path;

            try
            {
                foreach (var pair in requiredSceneFragments)
                {
                    var scenePath = $"Assets/Project404/Scenes/{pair.Key}.unity";
                    var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                    foreach (var fragment in pair.Value)
                    {
                        if (!SceneContainsNameFragment(scene, fragment))
                        {
                            failures.Add($"Scene '{pair.Key}' is missing expected object fragment '{fragment}'.");
                        }
                    }

                    VerifyComponentPresence(scene, pair.Key, failures);

                    if (pair.Key == "Campus_Exterior")
                    {
                        VerifyCampusLocalization(scene, failures);
                    }
                }
            }
            finally
            {
                if (!string.IsNullOrWhiteSpace(previousScenePath))
                {
                    EditorSceneManager.OpenScene(previousScenePath, OpenSceneMode.Single);
                }
            }
        }

        private static void VerifyComponentPresence(Scene scene, string sceneName, List<string> failures)
        {
            ExpectComponent<PlayerController>(scene, sceneName, failures);
            ExpectComponent<SimpleHudController>(scene, sceneName, failures);
            ExpectComponent<PhoneTerminalUiController>(scene, sceneName, failures);
            ExpectComponent<SceneSpawnPoint>(scene, sceneName, failures);

            switch (sceneName)
            {
                case "B_Storage":
                    ExpectComponent<TerminalAccessPoint>(scene, sceneName, failures);
                    ExpectComponent<StressZone>(scene, sceneName, failures);
                    break;
                case "Campus_Exterior":
                    ExpectComponent<StressZone>(scene, sceneName, failures);
                    ExpectComponent<CompilerFragmentAgent>(scene, sceneName, failures);
                    break;
                case "E_Main":
                case "C_Maze":
                case "E_Floor13":
                    ExpectComponent<TerminalAccessPoint>(scene, sceneName, failures);
                    ExpectComponent<StressZone>(scene, sceneName, failures);
                    ExpectComponent<ChaseTrigger>(scene, sceneName, failures);
                    ExpectComponent<CompilerFragmentAgent>(scene, sceneName, failures);
                    break;
                case "Central_Library":
                    ExpectComponent<TerminalAccessPoint>(scene, sceneName, failures);
                    ExpectComponent<StressZone>(scene, sceneName, failures);
                    break;
                case "A_ServerRoom":
                    ExpectComponent<TerminalAccessPoint>(scene, sceneName, failures);
                    ExpectComponent<StressZone>(scene, sceneName, failures);
                    if (FindComponents<EndingTrigger>(scene).Count != 2)
                    {
                        failures.Add("Scene 'A_ServerRoom' must contain exactly 2 EndingTrigger components.");
                    }
                    break;
            }
        }

        private static void VerifySyntheticValidatorContracts(List<string> failures)
        {
            VerifySyntheticEMainContract(failures);
            VerifySyntheticServerRoomContract(failures);
        }

        private static void VerifyCampusLocalization(Scene scene, List<string> failures)
        {
            EnsureTextMesh(scene, "GateSign", "Trường Đại học Công nghệ Thông tin", 0.1f, failures);
            EnsureTextMesh(scene, "UITTowerSign", "Trường Đại học Công nghệ Thông tin", 0.1f, failures);
            EnsureTextMesh(scene, "CampusNameSign", "Trường Đại học", 0.1f, failures);

            var textMeshes = FindComponents<TextMesh>(scene);
            if (textMeshes.Any(textMesh => textMesh != null && string.Equals(textMesh.text, "UIT", StringComparison.Ordinal)))
            {
                failures.Add("Scene 'Campus_Exterior' vẫn còn biển chữ 'UIT' chưa đổi sang tên trường đầy đủ.");
            }
        }

        private static void VerifySyntheticEMainContract(List<string> failures)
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
            EnsureErrorContains(entry.Errors, "PlayerController root object must be tagged Player.", failures);
            EnsureErrorContains(entry.Errors, "PlayerController.playerCamera must be tagged MainCamera.", failures);
            EnsureErrorContains(entry.Errors, "PlayerController.inputActions", failures);
            EnsureErrorContains(entry.Errors, "SimpleHudController", failures);
            EnsureErrorContains(entry.Errors, "PhoneTerminalUiController", failures);
            EnsureErrorContains(entry.Errors, "TerminalAccessPoint", failures);
            EnsureErrorContains(entry.Errors, "ChapterExitTrigger", failures);
            EnsureErrorContains(entry.Errors, "ChaseTrigger", failures);
            EnsureErrorContains(entry.Errors, "SceneSpawnPoint", failures);
        }

        private static void VerifySyntheticServerRoomContract(List<string> failures)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var entry = Project404SceneValidator.ValidateScene(scene, "A_ServerRoom");

            EnsureErrorContains(entry.Errors, "SimpleHudController", failures);
            EnsureErrorContains(entry.Errors, "PhoneTerminalUiController", failures);
            EnsureErrorContains(entry.Errors, "TerminalAccessPoint", failures);
            EnsureErrorContains(entry.Errors, "SceneSpawnPoint", failures);
            EnsureErrorContains(entry.Errors, "EndingTrigger", failures);
        }

        private static void EnsureErrorContains(IEnumerable<string> errors, string fragment, List<string> failures)
        {
            if (!errors.Any(error => error.IndexOf(fragment, StringComparison.Ordinal) >= 0))
            {
                failures.Add($"Synthetic validator contract did not report '{fragment}'.");
            }
        }

        private static void ExpectComponent<T>(Scene scene, string sceneName, List<string> failures) where T : Component
        {
            if (FindComponents<T>(scene).Count == 0)
            {
                failures.Add($"Scene '{sceneName}' is missing component '{typeof(T).Name}'.");
            }
        }

        private static void EnsureTextMesh(Scene scene, string objectName, string expectedFragment, float expectedCharacterSize, List<string> failures)
        {
            var textMesh = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<TextMesh>(true))
                .FirstOrDefault(component => component != null && string.Equals(component.name, objectName, StringComparison.Ordinal));

            if (textMesh == null)
            {
                failures.Add($"Scene '{scene.name}' is missing TextMesh '{objectName}'.");
                return;
            }

            if (textMesh.text.IndexOf(expectedFragment, StringComparison.Ordinal) < 0)
            {
                failures.Add($"TextMesh '{objectName}' in scene '{scene.name}' does not contain expected text '{expectedFragment}'.");
            }

            if (Mathf.Abs(textMesh.characterSize - expectedCharacterSize) > 0.0001f)
            {
                failures.Add($"TextMesh '{objectName}' in scene '{scene.name}' expected characterSize {expectedCharacterSize} but was {textMesh.characterSize}.");
            }
        }

        private static bool SceneContainsNameFragment(Scene scene, string fragment)
        {
            return scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .Any(transform => transform != null && transform.name.IndexOf(fragment, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private static List<T> FindComponents<T>(Scene scene) where T : Component
        {
            return scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<T>(true))
                .Where(component => component != null)
                .ToList();
        }

        private static void SetReference(UnityEngine.Object target, string fieldName, UnityEngine.Object value)
        {
            var serializedObject = new SerializedObject(target);
            var property = serializedObject.FindProperty(fieldName);
            if (property == null || property.propertyType != SerializedPropertyType.ObjectReference)
            {
                throw new InvalidOperationException($"Field '{fieldName}' is not a serialized object reference on '{target.GetType().Name}'.");
            }

            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

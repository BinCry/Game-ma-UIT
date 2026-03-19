using System;
using System.Collections.Generic;
using System.IO;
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
    public static class Project404SceneValidator
    {
        private static readonly string[] DefaultGameplayScenePaths =
        {
            "Assets/Project404/Scenes/Bootstrap.unity",
            "Assets/Project404/Scenes/B_Storage.unity",
            "Assets/Project404/Scenes/Campus_Exterior.unity",
            "Assets/Project404/Scenes/E_Main.unity",
            "Assets/Project404/Scenes/Central_Library.unity",
            "Assets/Project404/Scenes/C_Maze.unity",
            "Assets/Project404/Scenes/E_Floor13.unity",
            "Assets/Project404/Scenes/A_ServerRoom.unity"
        };

        [MenuItem("Project404/Validate/Gameplay Scenes")]
        public static void ValidateGameplayScenesMenu()
        {
            var report = ValidateProjectSceneSet();
            LogReport(report);
            EditorUtility.DisplayDialog(
                "Project404 Scene Validation",
                report.HasErrors
                    ? $"Validation finished with {report.ErrorCount} error(s) and {report.WarningCount} warning(s). See Console for details."
                    : $"Validation passed with {report.WarningCount} warning(s).",
                "OK");
        }

        public static void ValidateGameplayScenesBatchmode()
        {
            var report = ValidateProjectSceneSet();
            LogReport(report);
            EditorApplication.Exit(report.HasErrors ? 1 : 0);
        }

        public static SceneValidationReport ValidateProjectSceneSet()
        {
            return ValidateScenes(DefaultGameplayScenePaths, validateBuildSettings: true);
        }

        public static SceneValidationReport ValidateScenes(IEnumerable<string> scenePaths, bool validateBuildSettings = false)
        {
            var report = new SceneValidationReport();
            var normalizedPaths = scenePaths
                .Where(path => !string.IsNullOrWhiteSpace(path))
                .Select(NormalizePath)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (validateBuildSettings)
            {
                ValidateBuildSettings(report, normalizedPaths);
            }

            var previousScene = EditorSceneManager.GetActiveScene();
            var previousScenePath = previousScene.path;

            try
            {
                foreach (var scenePath in normalizedPaths)
                {
                    ValidateScenePath(report, scenePath);
                }
            }
            finally
            {
                if (!string.IsNullOrWhiteSpace(previousScenePath) && File.Exists(previousScenePath))
                {
                    EditorSceneManager.OpenScene(previousScenePath, OpenSceneMode.Single);
                }
            }

            return report;
        }

        public static SceneValidationEntry ValidateScene(Scene scene, string sceneNameOverride = null, string scenePathOverride = null)
        {
            var entry = new SceneValidationEntry
            {
                SceneName = string.IsNullOrWhiteSpace(sceneNameOverride) ? scene.name : sceneNameOverride,
                ScenePath = string.IsNullOrWhiteSpace(scenePathOverride) ? scene.path : scenePathOverride
            };

            ValidateSceneContent(scene, entry);
            return entry;
        }

        private static void ValidateBuildSettings(SceneValidationReport report, IReadOnlyCollection<string> expectedScenePaths)
        {
            var enabledScenePaths = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => NormalizePath(scene.path))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var expectedPath in expectedScenePaths)
            {
                if (!enabledScenePaths.Contains(expectedPath))
                {
                    report.GeneralErrors.Add($"Build Settings is missing enabled scene: {expectedPath}");
                }
            }
        }

        private static void ValidateScenePath(SceneValidationReport report, string scenePath)
        {
            if (!File.Exists(scenePath))
            {
                report.GeneralErrors.Add($"Scene asset not found: {scenePath}");
                return;
            }

            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            var entry = ValidateScene(scene, string.IsNullOrWhiteSpace(scene.name) ? Path.GetFileNameWithoutExtension(scenePath) : scene.name, scenePath);
            report.SceneEntries.Add(entry);
            EditorSceneManager.CloseScene(scene, true);
        }

        private static void ValidateSceneContent(Scene scene, SceneValidationEntry entry)
        {
            if (!scene.IsValid() || !scene.isLoaded)
            {
                entry.Errors.Add("Scene is not loaded and cannot be validated.");
                return;
            }

            var sceneName = string.IsNullOrWhiteSpace(entry.SceneName) ? scene.name : entry.SceneName;
            switch (sceneName)
            {
                case "Bootstrap":
                    ValidateBootstrap(scene, entry);
                    return;
                case "B_Storage":
                    ValidateStorageScene(scene, entry);
                    return;
                case "Campus_Exterior":
                    ValidateCampusExteriorScene(scene, entry);
                    return;
                case "E_Main":
                    ValidateEMainScene(scene, entry);
                    return;
                case "Central_Library":
                    ValidateCentralLibraryScene(scene, entry);
                    return;
                case "C_Maze":
                    ValidateCMazeScene(scene, entry);
                    return;
                case "E_Floor13":
                    ValidateFloor13Scene(scene, entry);
                    return;
                case "A_ServerRoom":
                    ValidateServerRoomScene(scene, entry);
                    return;
                default:
                    entry.Warnings.Add($"No contract registered for scene '{sceneName}'.");
                    return;
            }
        }

        private static void ValidateBootstrap(Scene scene, SceneValidationEntry entry)
        {
            RequireCount<GameFlowManager>(scene, entry, 1, "GameFlowManager");
            RequireCount<SceneTransitionService>(scene, entry, 1, "SceneTransitionService");
            RequireCount<CheckpointSaveService>(scene, entry, 1, "CheckpointSaveService");
            RequireCount<ObjectiveTracker>(scene, entry, 1, "ObjectiveTracker");
            RequireCount<PuzzleSystem>(scene, entry, 1, "PuzzleSystem");
            RequireCount<LoreArchive>(scene, entry, 1, "LoreArchive");
            RequireCount<MentalStateSystem>(scene, entry, 1, "MentalStateSystem");
            RequireCount<GlitchDirector>(scene, entry, 1, "GlitchDirector");
            RequireCount<AudioStateController>(scene, entry, 1, "AudioStateController");
            RequireCount<EnemyDirector>(scene, entry, 1, "EnemyDirector");
            RequireCount<PhoneTerminalSystem>(scene, entry, 1, "PhoneTerminalSystem");

            var flow = FindSingleComponent<GameFlowManager>(scene, entry, "GameFlowManager");
            if (flow != null)
            {
                RequireReference(flow, "gameDatabase", entry, "GameFlowManager.gameDatabase");
                RequireReference(flow, "startingChapter", entry, "GameFlowManager.startingChapter");
                RequireReference(flow, "sceneTransitionService", entry, "GameFlowManager.sceneTransitionService");
                RequireReference(flow, "checkpointSaveService", entry, "GameFlowManager.checkpointSaveService");
                RequireReference(flow, "objectiveTracker", entry, "GameFlowManager.objectiveTracker");
                RequireReference(flow, "puzzleSystem", entry, "GameFlowManager.puzzleSystem");
                RequireReference(flow, "loreArchive", entry, "GameFlowManager.loreArchive");
                RequireReference(flow, "mentalStateSystem", entry, "GameFlowManager.mentalStateSystem");
                RequireReference(flow, "glitchDirector", entry, "GameFlowManager.glitchDirector");
                RequireReference(flow, "audioStateController", entry, "GameFlowManager.audioStateController");
                RequireReference(flow, "enemyDirector", entry, "GameFlowManager.enemyDirector");
                RequireReference(flow, "phoneTerminalSystem", entry, "GameFlowManager.phoneTerminalSystem");
            }

            var glitchDirector = FindSingleComponent<GlitchDirector>(scene, entry, "GlitchDirector");
            if (glitchDirector != null)
            {
                RequireReference(glitchDirector, "glitchVolume", entry, "GlitchDirector.glitchVolume");
            }
        }

        private static void ValidateStorageScene(Scene scene, SceneValidationEntry entry)
        {
            ValidateSharedGameplayScene(scene, entry, requiresTerminal: true, requiresChase: false, requiresFinaleTriggers: false);

            RequireCount<LorePickup>(scene, entry, 1, "LorePickup");
            RequireCount<SafeNode>(scene, entry, 1, "SafeNode");
            RequireCount<TerminalAccessPoint>(scene, entry, 1, "TerminalAccessPoint");
            RequireCount<StressZone>(scene, entry, 1, "StressZone");
            RequireCount<ObjectiveTrigger>(scene, entry, 1, "ObjectiveTrigger");
            RequireCount<ChapterExitTrigger>(scene, entry, 1, "ChapterExitTrigger");
            RequireCount<CheckpointTrigger>(scene, entry, 1, "CheckpointTrigger");

            ValidateChapterExit(scene, entry, "chapter.campus_exterior");
            ValidateObjectiveTrigger(scene, entry, "obj.chapter.b_storage");
            RequireSceneObjectContaining(scene, entry, "ArchiveLabel");
            RequireSceneObjectContaining(scene, entry, "FilingCabinet");
            RequireSceneObjectContaining(scene, entry, "Pallet");
        }

        private static void ValidateCampusExteriorScene(Scene scene, SceneValidationEntry entry)
        {
            ValidateSharedGameplayScene(scene, entry, requiresTerminal: false, requiresChase: false, requiresFinaleTriggers: false);

            RequireCount<SafeNode>(scene, entry, 1, "SafeNode");
            RequireCount<StressZone>(scene, entry, 1, "StressZone");
            RequireCount<ObjectiveTrigger>(scene, entry, 1, "ObjectiveTrigger");
            RequireCount<ChapterExitTrigger>(scene, entry, 1, "ChapterExitTrigger");
            RequireCount<CheckpointTrigger>(scene, entry, 1, "CheckpointTrigger");
            RequireCount<CompilerFragmentAgent>(scene, entry, 1, "CompilerFragmentAgent");

            ValidateChapterExit(scene, entry, "chapter.e_main");
            ValidateObjectiveTrigger(scene, entry, "obj.chapter.campus_exterior");
            RequireSceneObjectContaining(scene, entry, "DirectionalTotem");
            RequireSceneObjectContaining(scene, entry, "RoadSign");
            RequireSceneObjectContaining(scene, entry, "ShuttleStop");
            RequireSceneObjectContaining(scene, entry, "CrosswalkStripe");
            ValidateCampusArchitecture(scene, entry);
        }

        private static void ValidateEMainScene(Scene scene, SceneValidationEntry entry)
        {
            ValidateSharedGameplayScene(scene, entry, requiresTerminal: true, requiresChase: true, requiresFinaleTriggers: false);

            RequireCount<SafeNode>(scene, entry, 1, "SafeNode");
            RequireCount<StressZone>(scene, entry, 1, "StressZone");
            RequireCount<ObjectiveTrigger>(scene, entry, 1, "ObjectiveTrigger");
            RequireCount<ChapterExitTrigger>(scene, entry, 1, "ChapterExitTrigger");
            RequireCount<CheckpointTrigger>(scene, entry, 1, "CheckpointTrigger");
            RequireCount<CompilerFragmentAgent>(scene, entry, 1, "CompilerFragmentAgent");

            ValidateChapterExit(scene, entry, "chapter.central_library");
            ValidateObjectiveTrigger(scene, entry, "obj.chapter.e_main");
            ValidateTerminalAccessPoint(scene, entry, "ELEVATOR::E_CORE");
            RequireSceneObjectContaining(scene, entry, "TurnstilePedestal");
            RequireSceneObjectContaining(scene, entry, "ElevatorIndicator");
            RequireSceneObjectContaining(scene, entry, "InfoKiosk");
        }

        private static void ValidateCentralLibraryScene(Scene scene, SceneValidationEntry entry)
        {
            ValidateSharedGameplayScene(scene, entry, requiresTerminal: true, requiresChase: false, requiresFinaleTriggers: false);

            RequireCount<SafeNode>(scene, entry, 1, "SafeNode");
            RequireCount<StressZone>(scene, entry, 1, "StressZone");
            RequireCount<ObjectiveTrigger>(scene, entry, 1, "ObjectiveTrigger");
            RequireCount<ChapterExitTrigger>(scene, entry, 1, "ChapterExitTrigger");
            RequireCount<CheckpointTrigger>(scene, entry, 1, "CheckpointTrigger");

            ValidateChapterExit(scene, entry, "chapter.c_maze");
            ValidateObjectiveTrigger(scene, entry, "obj.chapter.central_library");
            ValidateTerminalAccessPoint(scene, entry, "CENTRAL::ARCHIVE");
            RequireSceneObjectContaining(scene, entry, "StudyBooth");
            RequireSceneObjectContaining(scene, entry, "ReturnBin");
            RequireSceneObjectContaining(scene, entry, "BookCart");
        }

        private static void ValidateCMazeScene(Scene scene, SceneValidationEntry entry)
        {
            ValidateSharedGameplayScene(scene, entry, requiresTerminal: true, requiresChase: true, requiresFinaleTriggers: false);

            RequireCount<SafeNode>(scene, entry, 1, "SafeNode");
            RequireCount<StressZone>(scene, entry, 1, "StressZone");
            RequireCount<ObjectiveTrigger>(scene, entry, 1, "ObjectiveTrigger");
            RequireCount<ChapterExitTrigger>(scene, entry, 1, "ChapterExitTrigger");
            RequireCount<CheckpointTrigger>(scene, entry, 1, "CheckpointTrigger");
            RequireCount<CompilerFragmentAgent>(scene, entry, 1, "CompilerFragmentAgent");

            ValidateChapterExit(scene, entry, "chapter.e_floor13");
            ValidateObjectiveTrigger(scene, entry, "obj.chapter.c_maze");
            ValidateTerminalAccessPoint(scene, entry, "C_HALL::CACHE");
            RequireSceneObjectContaining(scene, entry, "WallClock");
            RequireSceneObjectContaining(scene, entry, "LooseBackpack");
            RequireSceneObjectContaining(scene, entry, "ProjectorBody");
        }

        private static void ValidateFloor13Scene(Scene scene, SceneValidationEntry entry)
        {
            ValidateSharedGameplayScene(scene, entry, requiresTerminal: true, requiresChase: true, requiresFinaleTriggers: false);

            RequireCount<SafeNode>(scene, entry, 1, "SafeNode");
            RequireCount<StressZone>(scene, entry, 1, "StressZone");
            RequireCount<ObjectiveTrigger>(scene, entry, 1, "ObjectiveTrigger");
            RequireCount<ChapterExitTrigger>(scene, entry, 1, "ChapterExitTrigger");
            RequireCount<CheckpointTrigger>(scene, entry, 1, "CheckpointTrigger");
            RequireCount<CompilerFragmentAgent>(scene, entry, 1, "CompilerFragmentAgent");

            ValidateChapterExit(scene, entry, "chapter.a_serverroom");
            ValidateObjectiveTrigger(scene, entry, "obj.chapter.e_floor13");
            ValidateTerminalAccessPoint(scene, entry, "FLOOR13::REALITY");
            RequireSceneObjectContaining(scene, entry, "FloatingMonitor");
            RequireSceneObjectContaining(scene, entry, "RollingChair");
            RequireSceneObjectContaining(scene, entry, "RiftCable");
        }

        private static void ValidateServerRoomScene(Scene scene, SceneValidationEntry entry)
        {
            ValidateSharedGameplayScene(scene, entry, requiresTerminal: true, requiresChase: false, requiresFinaleTriggers: true);

            RequireCount<StressZone>(scene, entry, 1, "StressZone");
            RequireCount<CheckpointTrigger>(scene, entry, 1, "CheckpointTrigger");
            RequireCount<TerminalAccessPoint>(scene, entry, 1, "TerminalAccessPoint");
            RequireCount<EndingTrigger>(scene, entry, 2, "EndingTrigger");

            ValidateTerminalAccessPoint(scene, entry, "ROOT::COMPILER");
            RequireSceneObjectContaining(scene, entry, "ControlCabinet");
            RequireSceneObjectContaining(scene, entry, "CableTray");
            RequireSceneObjectContaining(scene, entry, "WarningStripe");
        }

        private static void ValidateSharedGameplayScene(Scene scene, SceneValidationEntry entry, bool requiresTerminal, bool requiresChase, bool requiresFinaleTriggers)
        {
            RequireCount<PlayerController>(scene, entry, 1, "PlayerController");
            RequireCount<SimpleHudController>(scene, entry, 1, "SimpleHudController");
            RequireCount<PhoneTerminalUiController>(scene, entry, 1, "PhoneTerminalUiController");
            RequireCount<SceneSpawnPoint>(scene, entry, 1, "SceneSpawnPoint");

            var spawnPoint = FindSingleComponent<SceneSpawnPoint>(scene, entry, "SceneSpawnPoint");
            if (spawnPoint != null && !string.Equals(spawnPoint.SpawnPointId, "Default", StringComparison.Ordinal))
            {
                entry.Errors.Add($"SceneSpawnPoint.SpawnPointId expected 'Default' but was '{spawnPoint.SpawnPointId}'.");
            }

            var player = FindSingleComponent<PlayerController>(scene, entry, "PlayerController");
            if (player != null)
            {
                RequireReference(player, "characterController", entry, "PlayerController.characterController");
                RequireReference(player, "playerCamera", entry, "PlayerController.playerCamera");
                RequireReference(player, "inputActions", entry, "PlayerController.inputActions");
                RequireReference(player, "interactionSystem", entry, "PlayerController.interactionSystem");
                RequireReference(player, "flashlight", entry, "PlayerController.flashlight");

                if (!player.CompareTag("Player"))
                {
                    entry.Errors.Add("PlayerController root object must be tagged Player.");
                }

                var camera = GetReference<Camera>(player, "playerCamera");
                if (camera != null && !camera.CompareTag("MainCamera"))
                {
                    entry.Errors.Add("PlayerController.playerCamera must be tagged MainCamera.");
                }

                var interactionSystem = GetReference<InteractionSystem>(player, "interactionSystem");
                if (interactionSystem != null)
                {
                    RequireReference(interactionSystem, "interactionCamera", entry, "InteractionSystem.interactionCamera");
                }
            }

            var hud = FindSingleComponent<SimpleHudController>(scene, entry, "SimpleHudController");
            if (hud != null)
            {
                RequireReference(hud, "chapterLabel", entry, "SimpleHudController.chapterLabel");
                RequireReference(hud, "objectiveLabel", entry, "SimpleHudController.objectiveLabel");
                RequireReference(hud, "interactionLabel", entry, "SimpleHudController.interactionLabel");
                RequireReference(hud, "mentalSlider", entry, "SimpleHudController.mentalSlider");
            }

            var terminalUi = FindSingleComponent<PhoneTerminalUiController>(scene, entry, "PhoneTerminalUiController");
            if (terminalUi != null)
            {
                RequireReference(terminalUi, "rootGroup", entry, "PhoneTerminalUiController.rootGroup");
                RequireReference(terminalUi, "titleLabel", entry, "PhoneTerminalUiController.titleLabel");
                RequireReference(terminalUi, "historyLabel", entry, "PhoneTerminalUiController.historyLabel");
                RequireReference(terminalUi, "inputField", entry, "PhoneTerminalUiController.inputField");
                RequireReference(terminalUi, "hintLabel", entry, "PhoneTerminalUiController.hintLabel");
            }

            if (requiresTerminal)
            {
                RequireCount<TerminalAccessPoint>(scene, entry, 1, "TerminalAccessPoint");
            }

            if (requiresChase)
            {
                RequireCount<ChaseTrigger>(scene, entry, 1, "ChaseTrigger");
            }

            if (requiresFinaleTriggers)
            {
                RequireCount<EndingTrigger>(scene, entry, 2, "EndingTrigger");
            }
        }

        private static void ValidateTerminalAccessPoint(Scene scene, SceneValidationEntry entry, string expectedTerminalLabel)
        {
            var terminal = FindSingleComponent<TerminalAccessPoint>(scene, entry, "TerminalAccessPoint");
            if (terminal == null)
            {
                return;
            }

            if (terminal.GetComponent<Collider>() == null)
            {
                entry.Errors.Add("TerminalAccessPoint must have a Collider for interaction.");
            }

            RequireNonEmptyString(terminal, "prompt", entry, "TerminalAccessPoint.prompt");
            RequireNonEmptyString(terminal, "terminalLabel", entry, "TerminalAccessPoint.terminalLabel");
            RequireNonEmptyString(terminal, "bootMessage", entry, "TerminalAccessPoint.bootMessage");

            var actualLabel = GetString(terminal, "terminalLabel");
            if (!string.IsNullOrWhiteSpace(expectedTerminalLabel) && !string.Equals(actualLabel, expectedTerminalLabel, StringComparison.Ordinal))
            {
                entry.Errors.Add($"TerminalAccessPoint terminalLabel expected '{expectedTerminalLabel}' but was '{actualLabel}'.");
            }
        }

        private static void ValidateObjectiveTrigger(Scene scene, SceneValidationEntry entry, string expectedObjectiveId)
        {
            var trigger = FindSingleComponent<ObjectiveTrigger>(scene, entry, "ObjectiveTrigger");
            if (trigger == null)
            {
                return;
            }

            var collider = trigger.GetComponent<Collider>();
            if (collider == null)
            {
                entry.Errors.Add("ObjectiveTrigger must have a Collider.");
            }
            else if (!collider.isTrigger)
            {
                entry.Errors.Add("ObjectiveTrigger collider must be marked as Trigger.");
            }

            RequireNonEmptyString(trigger, "objectiveId", entry, "ObjectiveTrigger.objectiveId");
            var actualObjective = GetString(trigger, "objectiveId");
            if (!string.IsNullOrWhiteSpace(expectedObjectiveId) && !string.Equals(actualObjective, expectedObjectiveId, StringComparison.Ordinal))
            {
                entry.Errors.Add($"ObjectiveTrigger objectiveId expected '{expectedObjectiveId}' but was '{actualObjective}'.");
            }
        }

        private static void ValidateChapterExit(Scene scene, SceneValidationEntry entry, string expectedTargetChapterId)
        {
            var exitTrigger = FindSingleComponent<ChapterExitTrigger>(scene, entry, "ChapterExitTrigger");
            if (exitTrigger == null)
            {
                return;
            }

            if (exitTrigger.GetComponent<Collider>() == null)
            {
                entry.Errors.Add("ChapterExitTrigger must have a Collider for interaction.");
            }

            RequireNonEmptyString(exitTrigger, "targetChapterId", entry, "ChapterExitTrigger.targetChapterId");
            RequireNonEmptyString(exitTrigger, "prompt", entry, "ChapterExitTrigger.prompt");

            var actualTarget = GetString(exitTrigger, "targetChapterId");
            if (!string.IsNullOrWhiteSpace(expectedTargetChapterId) && !string.Equals(actualTarget, expectedTargetChapterId, StringComparison.Ordinal))
            {
                entry.Errors.Add($"ChapterExitTrigger targetChapterId expected '{expectedTargetChapterId}' but was '{actualTarget}'.");
            }
        }

        private static void RequireCount<T>(Scene scene, SceneValidationEntry entry, int expectedCount, string label) where T : Component
        {
            var count = FindComponents<T>(scene).Count;
            if (count != expectedCount)
            {
                entry.Errors.Add($"Expected {expectedCount} {label} component(s) in scene '{entry.SceneName}', found {count}.");
            }
        }

        private static T FindSingleComponent<T>(Scene scene, SceneValidationEntry entry, string label) where T : Component
        {
            var components = FindComponents<T>(scene);
            if (components.Count == 0)
            {
                entry.Errors.Add($"Missing {label} in scene '{entry.SceneName}'.");
                return null;
            }

            if (components.Count > 1)
            {
                entry.Errors.Add($"Expected a single {label} in scene '{entry.SceneName}', found {components.Count}.");
            }

            return components[0];
        }

        private static void RequireSceneObjectContaining(Scene scene, SceneValidationEntry entry, string fragment)
        {
            if (string.IsNullOrWhiteSpace(fragment))
            {
                return;
            }

            var found = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .Any(transform => transform != null && transform.name.IndexOf(fragment, StringComparison.OrdinalIgnoreCase) >= 0);

            if (!found)
            {
                entry.Errors.Add($"Expected at least one scene object containing '{fragment}' in scene '{entry.SceneName}'.");
            }
        }

        private static void ValidateCampusArchitecture(Scene scene, SceneValidationEntry entry)
        {
            ValidateArchitectureSeparation(scene, entry, "BlockA", "BlockB", 0.15f);
            ValidateArchitectureSeparation(scene, entry, "BlockA", "BlockC", 0.15f);
            ValidateArchitectureSeparation(scene, entry, "BlockA", "BlockE", 0.15f);
            ValidateArchitectureSeparation(scene, entry, "BlockB", "BlockC", 0.15f);
            ValidateArchitectureSeparation(scene, entry, "BlockB", "ServiceHouse", 0.15f);
            ValidateArchitectureSeparation(scene, entry, "BlockC", "BlockE", 0.15f);
            ValidateArchitectureSeparation(scene, entry, "DoanOffice", "ServiceHouse", 0.15f);
        }

        private static void ValidateArchitectureSeparation(Scene scene, SceneValidationEntry entry, string prefixA, string prefixB, float padding)
        {
            if (!TryGetBoundsByPrefix(scene, prefixA, out var boundsA))
            {
                entry.Errors.Add($"Missing architecture group '{prefixA}' in scene '{entry.SceneName}'.");
                return;
            }

            if (!TryGetBoundsByPrefix(scene, prefixB, out var boundsB))
            {
                entry.Errors.Add($"Missing architecture group '{prefixB}' in scene '{entry.SceneName}'.");
                return;
            }

            if (BoundsIntersectXZ(boundsA, boundsB, padding))
            {
                entry.Errors.Add($"Architecture groups '{prefixA}' and '{prefixB}' are overlapping in scene '{entry.SceneName}'.");
            }
        }

        private static bool TryGetBoundsByPrefix(Scene scene, string prefix, out Bounds bounds)
        {
            var renderers = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Renderer>(true))
                .Where(renderer => renderer != null && renderer.name.StartsWith(prefix, StringComparison.Ordinal))
                .ToArray();

            if (renderers.Length == 0)
            {
                bounds = default;
                return false;
            }

            bounds = renderers[0].bounds;
            for (var i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            return true;
        }

        private static bool BoundsIntersectXZ(Bounds a, Bounds b, float padding)
        {
            var aMin = a.min - new Vector3(padding, 0f, padding);
            var aMax = a.max + new Vector3(padding, 0f, padding);
            var bMin = b.min;
            var bMax = b.max;
            return aMin.x <= bMax.x && aMax.x >= bMin.x && aMin.z <= bMax.z && aMax.z >= bMin.z;
        }

        private static void RequireReference(Component component, string fieldName, SceneValidationEntry entry, string label)
        {
            var property = new SerializedObject(component).FindProperty(fieldName);
            if (property == null)
            {
                entry.Errors.Add($"Missing serialized field '{label}' on {component.GetType().Name}.");
                return;
            }

            if (property.propertyType != SerializedPropertyType.ObjectReference)
            {
                entry.Errors.Add($"Serialized field '{label}' on {component.GetType().Name} is not an object reference.");
                return;
            }

            if (property.objectReferenceValue == null)
            {
                entry.Errors.Add($"Serialized field '{label}' on {component.GetType().Name} is not assigned.");
            }
        }

        private static void RequireNonEmptyString(Component component, string fieldName, SceneValidationEntry entry, string label)
        {
            var property = new SerializedObject(component).FindProperty(fieldName);
            if (property == null)
            {
                entry.Errors.Add($"Missing serialized field '{label}' on {component.GetType().Name}.");
                return;
            }

            if (property.propertyType != SerializedPropertyType.String)
            {
                entry.Errors.Add($"Serialized field '{label}' on {component.GetType().Name} is not a string.");
                return;
            }

            if (string.IsNullOrWhiteSpace(property.stringValue))
            {
                entry.Errors.Add($"Serialized field '{label}' on {component.GetType().Name} is empty.");
            }
        }

        private static string GetString(Component component, string fieldName)
        {
            var property = new SerializedObject(component).FindProperty(fieldName);
            return property != null && property.propertyType == SerializedPropertyType.String ? property.stringValue : string.Empty;
        }

        private static T GetReference<T>(Component component, string fieldName) where T : UnityEngine.Object
        {
            var property = new SerializedObject(component).FindProperty(fieldName);
            return property != null && property.propertyType == SerializedPropertyType.ObjectReference ? property.objectReferenceValue as T : null;
        }

        private static List<T> FindComponents<T>(Scene scene) where T : Component
        {
            var results = new List<T>();
            foreach (var root in scene.GetRootGameObjects())
            {
                results.AddRange(root.GetComponentsInChildren<T>(true));
            }

            return results;
        }

        private static void LogReport(SceneValidationReport report)
        {
            Debug.Log(report.ToConsoleString());
        }

        private static string NormalizePath(string path)
        {
            return path.Replace("\\", "/");
        }
    }

    public sealed class SceneValidationReport
    {
        public List<string> GeneralErrors { get; } = new List<string>();
        public List<string> GeneralWarnings { get; } = new List<string>();
        public List<SceneValidationEntry> SceneEntries { get; } = new List<SceneValidationEntry>();

        public int ErrorCount => GeneralErrors.Count + SceneEntries.Sum(entry => entry.Errors.Count);
        public int WarningCount => GeneralWarnings.Count + SceneEntries.Sum(entry => entry.Warnings.Count);
        public bool HasErrors => ErrorCount > 0;

        public string ToConsoleString()
        {
            var writer = new StringWriter();
            writer.WriteLine("[Project404] Scene validation report");
            writer.WriteLine($"[Project404] Errors: {ErrorCount}");
            writer.WriteLine($"[Project404] Warnings: {WarningCount}");

            if (GeneralErrors.Count > 0)
            {
                writer.WriteLine("[Project404] General errors:");
                foreach (var error in GeneralErrors)
                {
                    writer.WriteLine($"[Project404]   ERROR: {error}");
                }
            }

            if (GeneralWarnings.Count > 0)
            {
                writer.WriteLine("[Project404] General warnings:");
                foreach (var warning in GeneralWarnings)
                {
                    writer.WriteLine($"[Project404]   WARN: {warning}");
                }
            }

            foreach (var sceneEntry in SceneEntries)
            {
                writer.WriteLine($"[Project404] Scene: {sceneEntry.SceneName} ({sceneEntry.ScenePath})");
                foreach (var warning in sceneEntry.Warnings)
                {
                    writer.WriteLine($"[Project404]   WARN: {warning}");
                }

                foreach (var error in sceneEntry.Errors)
                {
                    writer.WriteLine($"[Project404]   ERROR: {error}");
                }
            }

            return writer.ToString();
        }
    }

    public sealed class SceneValidationEntry
    {
        public string SceneName { get; set; }
        public string ScenePath { get; set; }
        public List<string> Errors { get; } = new List<string>();
        public List<string> Warnings { get; } = new List<string>();
    }
}

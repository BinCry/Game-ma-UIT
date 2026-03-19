using System.Collections.Generic;
using Project404.Runtime.Gameplay;
using Project404.Runtime.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project404.Editor
{
    public static partial class Project404BootstrapGenerator
    {
        private const string UitFullDisplayName = "Trường Đại học Công nghệ Thông tin";

        private static GameObject CreateDetailedPlayerPrefab(Material hoodieMaterial, Material trimMaterial, Material accentMaterial, Material faceMaterial)
        {
            var path = $"{Prefabs}/P404_Student.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            {
                AssetDatabase.DeleteAsset(path);
            }

            var root = new GameObject("P404_Student");
            root.tag = "Player";
            var controller = root.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.32f;
            controller.center = new Vector3(0f, 0.9f, 0f);

            var modelRoot = new GameObject("Model");
            modelRoot.transform.SetParent(root.transform, false);

            CreateDecorPrimitive(PrimitiveType.Capsule, "Torso", modelRoot.transform, new Vector3(0f, 0.94f, 0f), new Vector3(0.58f, 0.86f, 0.38f), hoodieMaterial);
            CreateDecorPrimitive(PrimitiveType.Cube, "Hem", modelRoot.transform, new Vector3(0f, 0.58f, 0f), new Vector3(0.64f, 0.16f, 0.42f), hoodieMaterial);
            CreateDecorPrimitive(PrimitiveType.Sphere, "Head", modelRoot.transform, new Vector3(0f, 1.72f, 0f), Vector3.one * 0.3f, faceMaterial);
            CreateDecorPrimitive(PrimitiveType.Sphere, "Hair", modelRoot.transform, new Vector3(0f, 1.82f, -0.03f), new Vector3(0.31f, 0.22f, 0.32f), trimMaterial);
            CreateDecorPrimitive(PrimitiveType.Cube, "Hood", modelRoot.transform, new Vector3(0f, 1.56f, -0.12f), new Vector3(0.34f, 0.2f, 0.16f), hoodieMaterial);
            CreateDecorPrimitive(PrimitiveType.Cube, "ShoulderPanelL", modelRoot.transform, new Vector3(-0.18f, 1.28f, 0f), new Vector3(0.24f, 0.12f, 0.42f), hoodieMaterial, new Vector3(0f, 0f, 14f));
            CreateDecorPrimitive(PrimitiveType.Cube, "ShoulderPanelR", modelRoot.transform, new Vector3(0.18f, 1.28f, 0f), new Vector3(0.24f, 0.12f, 0.42f), hoodieMaterial, new Vector3(0f, 0f, -14f));
            CreateDecorPrimitive(PrimitiveType.Capsule, "ArmL", modelRoot.transform, new Vector3(-0.34f, 1.02f, 0f), new Vector3(0.15f, 0.56f, 0.15f), hoodieMaterial, new Vector3(0f, 0f, 12f));
            CreateDecorPrimitive(PrimitiveType.Capsule, "ArmR", modelRoot.transform, new Vector3(0.34f, 1.02f, 0f), new Vector3(0.15f, 0.56f, 0.15f), hoodieMaterial, new Vector3(0f, 0f, -12f));
            CreateDecorPrimitive(PrimitiveType.Capsule, "ForearmL", modelRoot.transform, new Vector3(-0.44f, 0.7f, 0.04f), new Vector3(0.12f, 0.42f, 0.12f), trimMaterial, new Vector3(0f, 0f, 18f));
            CreateDecorPrimitive(PrimitiveType.Capsule, "ForearmR", modelRoot.transform, new Vector3(0.44f, 0.7f, 0.04f), new Vector3(0.12f, 0.42f, 0.12f), trimMaterial, new Vector3(0f, 0f, -18f));
            CreateDecorPrimitive(PrimitiveType.Sphere, "HandL", modelRoot.transform, new Vector3(-0.52f, 0.46f, 0.08f), Vector3.one * 0.1f, faceMaterial);
            CreateDecorPrimitive(PrimitiveType.Sphere, "HandR", modelRoot.transform, new Vector3(0.52f, 0.46f, 0.08f), Vector3.one * 0.1f, faceMaterial);
            CreateDecorPrimitive(PrimitiveType.Capsule, "LegL", modelRoot.transform, new Vector3(-0.14f, 0.42f, 0f), new Vector3(0.18f, 0.64f, 0.18f), trimMaterial);
            CreateDecorPrimitive(PrimitiveType.Capsule, "LegR", modelRoot.transform, new Vector3(0.14f, 0.42f, 0f), new Vector3(0.18f, 0.64f, 0.18f), trimMaterial);
            CreateDecorPrimitive(PrimitiveType.Cube, "Backpack", modelRoot.transform, new Vector3(0f, 1.04f, -0.23f), new Vector3(0.34f, 0.46f, 0.16f), trimMaterial);
            CreateDecorPrimitive(PrimitiveType.Cube, "LaptopSleeve", modelRoot.transform, new Vector3(0.02f, 0.98f, -0.18f), new Vector3(0.28f, 0.36f, 0.04f), accentMaterial);
            CreateDecorPrimitive(PrimitiveType.Cube, "BackpackTop", modelRoot.transform, new Vector3(0f, 1.3f, -0.22f), new Vector3(0.28f, 0.08f, 0.14f), accentMaterial);
            CreateDecorPrimitive(PrimitiveType.Cube, "BagStrap", modelRoot.transform, new Vector3(-0.12f, 1.08f, 0.02f), new Vector3(0.08f, 0.88f, 0.04f), accentMaterial, new Vector3(0f, 0f, 24f));
            CreateDecorPrimitive(PrimitiveType.Cube, "Badge", modelRoot.transform, new Vector3(0.12f, 0.98f, 0.21f), new Vector3(0.08f, 0.12f, 0.02f), accentMaterial);
            CreateDecorPrimitive(PrimitiveType.Cube, "Lanyard", modelRoot.transform, new Vector3(0.08f, 1.14f, 0.18f), new Vector3(0.04f, 0.36f, 0.02f), accentMaterial, new Vector3(0f, 0f, 8f));
            CreateDecorPrimitive(PrimitiveType.Cylinder, "DrawStringL", modelRoot.transform, new Vector3(-0.05f, 1.32f, 0.16f), new Vector3(0.015f, 0.12f, 0.015f), accentMaterial);
            CreateDecorPrimitive(PrimitiveType.Cylinder, "DrawStringR", modelRoot.transform, new Vector3(0.05f, 1.32f, 0.16f), new Vector3(0.015f, 0.12f, 0.015f), accentMaterial);
            CreateDecorPrimitive(PrimitiveType.Cube, "ShoeL", modelRoot.transform, new Vector3(-0.14f, 0.05f, 0.05f), new Vector3(0.2f, 0.08f, 0.28f), accentMaterial);
            CreateDecorPrimitive(PrimitiveType.Cube, "ShoeR", modelRoot.transform, new Vector3(0.14f, 0.05f, 0.05f), new Vector3(0.2f, 0.08f, 0.28f), accentMaterial);

            var camRoot = new GameObject("CameraRoot");
            camRoot.transform.SetParent(root.transform, false);
            camRoot.transform.localPosition = new Vector3(0f, 1.63f, 0f);
            var camObj = new GameObject("PlayerCamera");
            camObj.transform.SetParent(camRoot.transform, false);
            var cam = camObj.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.fieldOfView = 68f;
            camObj.AddComponent<AudioListener>();

            var flashObj = new GameObject("Flashlight");
            flashObj.transform.SetParent(camObj.transform, false);
            flashObj.transform.localPosition = new Vector3(0.13f, -0.06f, 0.22f);
            var flash = flashObj.AddComponent<Light>();
            flash.type = LightType.Spot;
            flash.range = 20f;
            flash.spotAngle = 42f;
            flash.intensity = 20f;
            flash.enabled = false;

            var input = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
            var interaction = root.AddComponent<Project404.Runtime.Interaction.InteractionSystem>();
            var player = root.AddComponent<PlayerController>();
            SetRef(interaction, "interactionCamera", cam);
            SetRef(player, "characterController", controller);
            SetRef(player, "playerCamera", cam);
            SetRef(player, "inputActions", input);
            SetRef(player, "interactionSystem", interaction);
            SetRef(player, "flashlight", flash);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static void CreateDetailedCampusScene(string sceneName, GameObject playerPrefab, Dictionary<string, Material> mats, string nextChapterId, bool storage)
        {
            var scene = CreatePlayableScene(sceneName, playerPrefab);
            if (storage)
            {
                MoveDefaultSpawn(new Vector3(0f, 1f, -18f));
                BuildStorageEnvironment(mats);
                CreateTrigger<Project404.Runtime.Gameplay.ObjectiveTrigger>("FindSoulLink", new Vector3(0f, 1f, -2f), new Vector3(4f, 2f, 4f), t => SetString(t, "objectiveId", "obj.chapter.b_storage"));
                CreateTerminalConsole("SoulLinkTerminal", new Vector3(0f, 1.15f, 3.2f), new Vector3(0.9f, 1.1f, 0.55f), mats["Accent"], "B_STORAGE::ARCHIVE", "Soul archive mounted.\nType help or scan soullink to recover the lost binary.");
                CreateTrigger<Project404.Runtime.Gameplay.StressZone>("ColdArchive", new Vector3(0f, 1f, 11f), new Vector3(8f, 2f, 8f), t => SetFloat(t, "stressPerSecond", 7f));
                CreateDetailedPortal("ExitArchivePortal", new Vector3(0f, 1.2f, 18f), new Vector3(2.4f, 2.4f, 0.4f), mats["Trim"], "Leave archive", nextChapterId, "obj.chapter.b_storage");
                CreateTrigger<Project404.Runtime.Gameplay.CheckpointTrigger>("Checkpoint", new Vector3(0f, 1f, -16f), new Vector3(4f, 2f, 4f), t => SetString(t, "checkpointId", "Default"));
                CreateInteractable<Project404.Runtime.Gameplay.LorePickup>("Lore", PrimitiveType.Cylinder, new Vector3(-3f, 1f, 6f), t => SetString(t, "loreId", "lore.2012"));
                CreateInteractable<Project404.Runtime.Gameplay.SafeNode>("SafeNode", PrimitiveType.Sphere, new Vector3(3.2f, 1f, -8f), _ => { });
            }
            else
            {
                MoveDefaultSpawn(new Vector3(-2f, 1f, -28f));
                BuildCampusExterior(mats);
                CreateTrigger<Project404.Runtime.Gameplay.ObjectiveTrigger>("ReachEGate", new Vector3(18f, 1f, 7f), new Vector3(4f, 2f, 5f), t => SetString(t, "objectiveId", "obj.chapter.campus_exterior"));
                CreateTrigger<Project404.Runtime.Gameplay.StressZone>("CampusMist", new Vector3(24f, 1f, 6f), new Vector3(16f, 2f, 18f), t => SetFloat(t, "stressPerSecond", 4.5f));
                var fragment = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                fragment.name = "CompilerFragment_Campus";
                fragment.transform.position = new Vector3(20f, 1f, 12f);
                fragment.transform.localScale = new Vector3(1.2f, 1.5f, 1.2f);
                fragment.GetComponent<MeshRenderer>().sharedMaterial = mats["Accent"];
                fragment.AddComponent<CompilerFragmentAgent>();
                CreateDetailedPortal("EnterEPortal", new Vector3(18f, 1.2f, 10f), new Vector3(2.8f, 2.8f, 0.45f), mats["Glass"], "Enter E block", nextChapterId, "obj.chapter.campus_exterior");
                CreateTrigger<Project404.Runtime.Gameplay.CheckpointTrigger>("Checkpoint", new Vector3(-2f, 1f, -24f), new Vector3(5f, 2f, 5f), t => SetString(t, "checkpointId", "Default"));
                CreateInteractable<Project404.Runtime.Gameplay.LorePickup>("Lore", PrimitiveType.Cylinder, new Vector3(2.5f, 1f, -1.5f), t => SetString(t, "loreId", "lore.2012"));
                CreateInteractable<Project404.Runtime.Gameplay.SafeNode>("SafeNode", PrimitiveType.Sphere, new Vector3(7.2f, 1f, -2.5f), _ => { });
            }

            EditorSceneManager.SaveScene(scene, $"{Scenes}/{sceneName}.unity");
        }

        private static void CreateDetailedHallScene(string sceneName, GameObject playerPrefab, Dictionary<string, Material> mats, string nextChapterId)
        {
            var scene = CreatePlayableScene(sceneName, playerPrefab);
            MoveDefaultSpawn(new Vector3(0f, 1f, -14f));

            BuildHallEnvironment(sceneName, mats);

            CreateTrigger<Project404.Runtime.Gameplay.ObjectiveTrigger>("Objective", new Vector3(0f, 1f, 0f), new Vector3(4f, 2f, 4f), t => SetString(t, "objectiveId", $"obj.chapter.{sceneName.ToLower()}"));
            CreateTrigger<Project404.Runtime.Gameplay.CheckpointTrigger>("Checkpoint", new Vector3(0f, 1f, -12f), new Vector3(5f, 2f, 5f), t => SetString(t, "checkpointId", "Default"));
            CreateInteractable<Project404.Runtime.Gameplay.SafeNode>("SafeNode", PrimitiveType.Sphere, new Vector3(-3f, 1f, -8f), _ => { });
            CreateDetailedPortal("NextPortal", new Vector3(0f, 1.2f, 14f), new Vector3(2.6f, 2.6f, 0.45f), mats["Glass"], "Proceed", nextChapterId, $"obj.chapter.{sceneName.ToLower()}");

            if (sceneName == "E_Main" || sceneName == "C_Maze" || sceneName == "E_Floor13")
            {
                var fragment = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                fragment.name = $"CompilerFragment_{sceneName}";
                fragment.transform.position = new Vector3(0f, 1f, 10f);
                fragment.transform.localScale = new Vector3(1.1f, 1.4f, 1.1f);
                fragment.GetComponent<MeshRenderer>().sharedMaterial = mats["Accent"];
                fragment.AddComponent<CompilerFragmentAgent>();
            }

            EditorSceneManager.SaveScene(scene, $"{Scenes}/{sceneName}.unity");
        }

        private static void CreateDetailedFinalScene(string sceneName, GameObject playerPrefab, Dictionary<string, Material> mats)
        {
            var scene = CreatePlayableScene(sceneName, playerPrefab);
            MoveDefaultSpawn(new Vector3(0f, 1f, -15f));
            BuildServerRoom(mats);
            CreateTrigger<Project404.Runtime.Gameplay.CheckpointTrigger>("Checkpoint", new Vector3(0f, 1f, -12f), new Vector3(5f, 2f, 5f), t => SetString(t, "checkpointId", "Default"));
            CreateTrigger<Project404.Runtime.Gameplay.StressZone>("ServerCoreField", new Vector3(0f, 1f, 5f), new Vector3(10f, 2f, 8f), t => SetFloat(t, "stressPerSecond", 10f));
            CreateTerminalConsole("RootTerminal", new Vector3(0f, 1.1f, 6f), new Vector3(1f, 1.2f, 0.6f), mats["Accent"], "ROOT::COMPILER", "Root access granted.\nType purge compiler to delete it.\nType merge compiler to become part of tang 13.");

            CreateInteractable<Project404.Runtime.Gameplay.EndingTrigger>("DeleteChoice", PrimitiveType.Cube, new Vector3(-3f, 1f, 12f), t =>
            {
                SetString(t, "endingId", "ending.delete");
                SetString(t, "prompt", "Purge The Compiler");
                t.transform.localScale = new Vector3(1.8f, 1.8f, 1.8f);
                t.GetComponent<MeshRenderer>().sharedMaterial = mats["Accent"];
            });

            CreateInteractable<Project404.Runtime.Gameplay.EndingTrigger>("MergeChoice", PrimitiveType.Cube, new Vector3(3f, 1f, 12f), t =>
            {
                SetString(t, "endingId", "ending.merge");
                SetString(t, "prompt", "Merge With The Compiler");
                t.transform.localScale = new Vector3(1.8f, 1.8f, 1.8f);
                t.GetComponent<MeshRenderer>().sharedMaterial = mats["Roof"];
            });

            EditorSceneManager.SaveScene(scene, $"{Scenes}/{sceneName}.unity");
        }

        private static void BuildCampusExterior(Dictionary<string, Material> mats)
        {
            CreatePrimitive(PrimitiveType.Plane, "CampusGround", new Vector3(8f, 0f, 4f), new Vector3(10f, 1f, 10f), mats["Ground"]);
            CreateBlock("FrontRoad", new Vector3(0f, -0.05f, -30f), new Vector3(32f, 0.1f, 10f), mats["Concrete"]);
            CreateBlock("MainDrive", new Vector3(8f, -0.05f, -6f), new Vector3(14f, 0.1f, 34f), mats["Concrete"]);
            CreateBlock("Walkway", new Vector3(8f, 0.02f, -8f), new Vector3(18f, 0.04f, 7f), mats["Trim"]);
            CreatePatch("MainPlaza", new Vector3(4f, 0.03f, -1f), new Vector3(12f, 0.05f, 9f), mats["Trim"]);
            CreateUITGate(new Vector3(0f, 2.2f, -21f), mats);
            CreateSemiCircularBlock("BlockB", new Vector3(-11f, 3f, 9.6f), 6.6f, 2f, 6f, 3, 10, mats);
            CreateLongBlock("BlockC", new Vector3(4.4f, 3.1f, 19.8f), new Vector3(12.8f, 6.2f, 7.2f), 3, 8, mats);
            CreateTower("BlockE", new Vector3(18f, 7.8f, 3.5f), new Vector3(8.5f, 15.6f, 8.2f), mats);
            CreateHub("BlockA", new Vector3(2.2f, 2.05f, 0.4f), 5.4f, mats);
            CreateAdminOffice(new Vector3(-17.4f, 1.35f, 1.2f), mats);
            CreateServiceHouse(new Vector3(-18.2f, 1.35f, -13f), mats);
            CreateCoveredWalkway(new Vector3(-1f, 0f, -8f), new Vector3(10f, 0f, -8f), 2.3f, mats);
            CreateCoveredWalkway(new Vector3(8f, 0f, -5f), new Vector3(18f, 0f, -0.4f), 2.1f, mats);
            CreatePatch("GrassA", new Vector3(-11f, 0.01f, -1f), new Vector3(12f, 0.03f, 12f), mats["Grass"]);
            CreatePatch("GrassB", new Vector3(23f, 0.01f, 6f), new Vector3(12f, 0.03f, 16f), mats["Grass"]);
            CreatePatch("GrassC", new Vector3(4f, 0.01f, 16f), new Vector3(16f, 0.03f, 12f), mats["Grass"]);
            CreateSoccerField(new Vector3(26f, 0.01f, 15f), mats);
            CreateStonePond(new Vector3(-14f, 0f, 14f), mats);
            CreateParkingRow(new Vector3(-19f, 0.02f, -1.5f), 4, 90f, mats);
            CreateParkingRow(new Vector3(-19f, 0.02f, 6f), 4, 90f, mats);
            CreatePlanter(new Vector3(-5.8f, 0.4f, -10.2f), new Vector3(3.4f, 0.8f, 1.4f), mats);
            CreatePlanter(new Vector3(1.8f, 0.4f, -10.2f), new Vector3(3.2f, 0.8f, 1.4f), mats);
            CreatePlanter(new Vector3(11.8f, 0.4f, -11.1f), new Vector3(3.6f, 0.8f, 1.6f), mats);
            CreateBenchCluster(new Vector3(-0.8f, 0f, -10.4f), 3, mats);
            CreateBenchCluster(new Vector3(9.8f, 0f, -10.4f), 2, mats);
            CreateBikeRack(new Vector3(-16.5f, 0f, -6.4f), 5, mats);
            CreateCrosswalk(new Vector3(0f, 0.02f, -24.8f), 7, 1.5f, mats);
            CreateDirectionalTotem(new Vector3(3.6f, 0f, -13.5f), "Khối A\nKhối B\nKhối C\nKhối E", mats);
            CreateShuttleStop(new Vector3(-10.8f, 0f, -20f), mats);
            CreateRoadSignStack(new Vector3(1.4f, 0f, -17.8f), 180f, mats, "KHỐI A", "KHỐI E", "THƯ VIỆN");
            CreateRoadSignStack(new Vector3(-12.8f, 0f, -9.8f), 90f, mats, "NHÀ DỊCH VỤ", "VĂN PHÒNG ĐOÀN");
            CreateRoadSignStack(new Vector3(-1.8f, 0f, 9.4f), 120f, mats, "KHỐI B", "KHỐI C");
            CreateRoadSignStack(new Vector3(13.8f, 0f, -1.8f), 150f, mats, "KHỐI E", "SÂN BÓNG");
            CreateBannerPole(new Vector3(-3f, 0f, -16f), "Open Lab Đêm", mats);
            CreateBannerPole(new Vector3(6f, 0f, -16f), "PROJECT 404", mats);
            CreateGhostStudent(new Vector3(4.2f, 0f, -4.2f), 180f, mats["Glass"], mats["Accent"]);
            CreateGhostStudent(new Vector3(16.8f, 0f, 4.8f), -90f, mats["Glass"], mats["Accent"]);

            for (var i = -3; i <= 3; i++)
            {
                CreateTree(new Vector3(-15f + i * 4.2f, 0f, -10f), mats);
                CreateLamp(new Vector3(2f + i * 2.8f, 0f, -4f), mats);
            }

            for (var i = 0; i < 6; i++)
            {
                CreateTree(new Vector3(19f + (i % 2) * 4f, 0f, -10f + i * 5f), mats);
            }

            CreateTextSign("CampusNameSign", new Vector3(-0.4f, 2.6f, -21.45f), new Vector3(0f, 180f, 0f), 0.1f, "Trường Đại học\nCông nghệ Thông tin", mats["Trim"]);
            CreateTextSign("UITTowerSign", new Vector3(18f, 16.3f, 7.9f), new Vector3(0f, 180f, 0f), 0.1f, UitFullDisplayName, mats["Accent"]);
        }

        private static void BuildStorageEnvironment(Dictionary<string, Material> mats)
        {
            CreateBlock("StorageFloor", new Vector3(0f, 0f, 0f), new Vector3(12f, 0.2f, 44f), mats["Concrete"]);
            CreateBlock("StorageCeiling", new Vector3(0f, 4.4f, 0f), new Vector3(12f, 0.2f, 44f), mats["Concrete"]);
            CreateBlock("StorageWallL", new Vector3(-6f, 2.2f, 0f), new Vector3(0.2f, 4.4f, 44f), mats["Trim"]);
            CreateBlock("StorageWallR", new Vector3(6f, 2.2f, 0f), new Vector3(0.2f, 4.4f, 44f), mats["Trim"]);
            CreateBlock("StorageBack", new Vector3(0f, 2.2f, 22f), new Vector3(12f, 4.4f, 0.2f), mats["Trim"]);
            CreateBlock("StorageFront", new Vector3(0f, 2.2f, -22f), new Vector3(12f, 4.4f, 0.2f), mats["Trim"]);

            for (var row = 0; row < 2; row++)
            {
                for (var shelf = 0; shelf < 4; shelf++)
                {
                    CreateRack(new Vector3(-2.6f + row * 5.2f, 0f, -10f + shelf * 8f), mats);
                }
            }

            CreateOldPcRow(new Vector3(0f, 0.85f, 12f), 4, mats);
            CreateOldPcRow(new Vector3(0f, 0.85f, -14f), 3, mats);
            CreateStorageCrate(new Vector3(-4.2f, 0f, 15.4f), mats, 3);
            CreateStorageCrate(new Vector3(4f, 0f, 15.8f), mats, 2);
            CreateStorageCrate(new Vector3(-4.4f, 0f, -16.5f), mats, 2);
            CreatePallet(new Vector3(4.2f, 0f, 6.4f), mats, 2);
            CreatePallet(new Vector3(-4.2f, 0f, -2.4f), mats, 3);
            CreateFilingCabinet(new Vector3(5.05f, 0f, -18.1f), 3, mats);
            CreateFilingCabinet(new Vector3(-5.05f, 0f, 18.1f), 2, mats);
            CreateScatterBinder(new Vector3(0.78f, 0.84f, 12.14f), mats["Accent"]);
            CreateScatterBinder(new Vector3(-1.52f, 0.84f, -13.58f), mats["UITBlue"]);
            CreateArchiveLabel(new Vector3(-5.75f, 2.7f, -10f), "A01");
            CreateArchiveLabel(new Vector3(5.75f, 2.7f, -2f), "B04");
            CreateLightStrip(new Vector3(0f, 4.2f, -12f), new Vector3(8f, 0.05f, 0.25f), mats["Accent"]);
            CreateLightStrip(new Vector3(0f, 4.2f, 2f), new Vector3(8f, 0.05f, 0.25f), mats["Accent"]);
            CreateLightStrip(new Vector3(0f, 4.2f, 16f), new Vector3(8f, 0.05f, 0.25f), mats["Accent"]);
        }

        private static void BuildHallEnvironment(string sceneName, Dictionary<string, Material> mats)
        {
            BuildCorridorShell(sceneName, new Vector3(14f, 4.4f, 40f), mats["Concrete"], mats["Trim"]);

            if (sceneName == "E_Main")
            {
                CreateGlassWall(new Vector3(0f, 2f, -18f), new Vector3(8f, 4f, 0.15f), mats["Glass"]);
                CreateBlock("LobbyDesk", new Vector3(0f, 0.7f, -8f), new Vector3(3.8f, 1.4f, 1.1f), mats["Trim"]);
                CreateElevatorDoor(new Vector3(0f, 2f, 6f), mats);
                CreateBenchRow(new Vector3(-2.6f, 0.45f, -2f), 2, mats["Concrete"]);
                CreateBenchRow(new Vector3(2.6f, 0.45f, -2f), 2, mats["Concrete"]);
                CreatePlanter(new Vector3(-4.4f, 0.4f, -8f), new Vector3(1.4f, 0.8f, 1.4f), mats);
                CreatePlanter(new Vector3(4.4f, 0.4f, -8f), new Vector3(1.4f, 0.8f, 1.4f), mats);
                CreateNoticeBoard(new Vector3(-5.8f, 2f, -10f), new Vector3(0f, 90f, 0f), "KHỐI E");
                CreateNoticeBoard(new Vector3(5.8f, 2f, -10f), new Vector3(0f, -90f, 0f), "THANG MÁY");
                CreateReceptionCluster(new Vector3(0f, 0f, -9f), mats);
                CreateTurnstileGate(new Vector3(0f, 0f, -5.5f), 3, mats);
                CreateVendingMachine(new Vector3(5.2f, 0f, 2f), mats, "NƯỚC");
                CreateExitSign(new Vector3(0f, 3.7f, -18.6f), "LỐI RA");
                CreateElevatorIndicator(new Vector3(0f, 3.08f, 5.76f), "13", mats["Accent"]);
                CreateInfoKiosk(new Vector3(-5.1f, 0f, 1.8f), mats, "BẢN ĐỒ TRƯỜNG");
                CreateGhostStudent(new Vector3(-2.2f, 0f, 4.4f), 45f, mats["Glass"], mats["Accent"]);
                CreateTerminalConsole("ElevatorConsole", new Vector3(0f, 1.1f, -3.5f), new Vector3(0.9f, 1.1f, 0.55f), mats["Accent"], "ELEVATOR::E_CORE", "The elevator is masked.\nType override route-13 to expose the hidden floor.");
                CreateTrigger<Project404.Runtime.Gameplay.StressZone>("E_GlitchBand", new Vector3(0f, 1f, 5f), new Vector3(8f, 2f, 6f), t => SetFloat(t, "stressPerSecond", 8f));
                CreateTrigger<Project404.Runtime.Gameplay.ChaseTrigger>("E_Chase", new Vector3(0f, 1f, 7.5f), new Vector3(7f, 2f, 4f), t => SetFloat(t, "stressBurst", 18f));
            }
            else if (sceneName == "Central_Library")
            {
                for (var i = -2; i <= 2; i++)
                {
                    CreateBookShelf(new Vector3(i * 2.4f, 0f, 2f), mats);
                }

                CreateReadingTable(new Vector3(-3f, 0f, -6f), mats);
                CreateReadingTable(new Vector3(3f, 0f, -6f), mats);
                CreateReadingTable(new Vector3(0f, 0f, 10f), mats);
                CreateGlassWall(new Vector3(0f, 2f, -20f), new Vector3(10f, 4f, 0.15f), mats["Glass"]);
                CreatePlanter(new Vector3(-5f, 0.4f, -12f), new Vector3(1.6f, 0.8f, 1.2f), mats);
                CreatePlanter(new Vector3(5f, 0.4f, -12f), new Vector3(1.6f, 0.8f, 1.2f), mats);
                CreateNoticeBoard(new Vector3(0f, 2.4f, -19.85f), Vector3.zero, "THƯ VIỆN TRUNG TÂM");
                CreateLibraryFrontDesk(new Vector3(0f, 0f, -13.2f), mats);
                CreateBookCart(new Vector3(-5f, 0f, 6f), mats);
                CreateBookCart(new Vector3(5f, 0f, 7.2f), mats);
                CreateStudyBooth(new Vector3(-4.8f, 0f, 12.2f), mats);
                CreateStudyBooth(new Vector3(4.8f, 0f, 12.2f), mats);
                CreateReturnBin(new Vector3(-5f, 0f, -12.8f), mats);
                CreateReturnBin(new Vector3(5f, 0f, -12.8f), mats);
                CreateExitSign(new Vector3(0f, 3.72f, -19.4f), "READ");
                CreateTerminalConsole("LibraryConsole", new Vector3(0f, 1.1f, -5f), new Vector3(0.9f, 1.1f, 0.55f), mats["Accent"], "CENTRAL::ARCHIVE", "Old compile ritual loaded.\nType javac codex.java to open the sealed drawer.");
                CreateTrigger<Project404.Runtime.Gameplay.StressZone>("LibraryStacks", new Vector3(0f, 1f, 6f), new Vector3(10f, 2f, 8f), t => SetFloat(t, "stressPerSecond", 6f));
            }
            else if (sceneName == "C_Maze")
            {
                CreateMazeWall(new Vector3(-2f, 1.6f, -4f), new Vector3(0.2f, 3.2f, 14f), mats["Trim"]);
                CreateMazeWall(new Vector3(2f, 1.6f, 6f), new Vector3(0.2f, 3.2f, 14f), mats["Trim"]);
                CreateMazeWall(new Vector3(0f, 1.6f, 0f), new Vector3(6f, 3.2f, 0.2f), mats["Trim"]);
                CreateMazeWall(new Vector3(-1f, 1.6f, 10f), new Vector3(6f, 3.2f, 0.2f), mats["Trim"]);
                CreateClassDeskCluster(new Vector3(-3f, 0f, -8f), mats);
                CreateClassDeskCluster(new Vector3(3f, 0f, -2f), mats);
                CreateClassDeskCluster(new Vector3(0f, 0f, 12f), mats);
                CreateLectureBoard(new Vector3(0f, 2f, -18.9f), mats);
                CreateNoticeBoard(new Vector3(-5.8f, 2f, 13f), new Vector3(0f, 90f, 0f), "PHONG HOC C");
                CreateTeacherDesk(new Vector3(0f, 0f, -13f), mats);
                CreateProjectorRig(new Vector3(0f, 3.7f, -11f), mats);
                CreateLockerRow(new Vector3(5.25f, 0f, -8f), 4, mats);
                CreateWallClock(new Vector3(0f, 3.24f, -18.74f), mats["Trim"], mats["Accent"]);
                CreateLooseBackpack(new Vector3(-3.35f, 0f, -7.85f), mats);
                CreateLooseBackpack(new Vector3(3.35f, 0f, -1.65f), mats);
                CreateGhostStudent(new Vector3(1.5f, 0f, 9f), 180f, mats["Glass"], mats["Accent"]);
                CreateTerminalConsole("LectureConsole", new Vector3(-2f, 1.1f, -5f), new Vector3(0.9f, 1.1f, 0.55f), mats["Accent"], "C_HALL::CACHE", "The lecture cache is corrupted.\nType grep 2012 cache.log to pull the hidden comment.");
                CreateTrigger<Project404.Runtime.Gameplay.StressZone>("CMazeNoise", new Vector3(0f, 1f, 4f), new Vector3(9f, 2f, 10f), t => SetFloat(t, "stressPerSecond", 8.5f));
                CreateTrigger<Project404.Runtime.Gameplay.ChaseTrigger>("C_Chase", new Vector3(0f, 1f, 8f), new Vector3(7f, 2f, 4f), t => SetFloat(t, "stressBurst", 16f));
            }
            else
            {
                CreatePatch("GlitchSlabA", new Vector3(0f, 0.9f, -4f), new Vector3(4f, 0.18f, 4f), mats["Accent"]);
                CreatePatch("GlitchSlabB", new Vector3(0f, 1.8f, 6f), new Vector3(2f, 0.12f, 2f), mats["Glass"]);
                CreateOldPcRow(new Vector3(0f, 0.85f, 10f), 5, mats);
                CreateFloatingMonitor(new Vector3(-2.2f, 2.6f, 6f), mats);
                CreateFloatingMonitor(new Vector3(2.1f, 3f, 12f), mats);
                CreateCableRift(new Vector3(0f, 2.2f, 2f), mats);
                CreateRollingChair(new Vector3(-1.6f, 0f, 8.8f), mats);
                CreateRollingChair(new Vector3(1.8f, 0f, 11.7f), mats);
                CreateGhostStudent(new Vector3(-2.2f, 0f, 7.4f), 0f, mats["Glass"], mats["Accent"]);
                CreateGhostStudent(new Vector3(2.8f, 0f, 11.2f), -30f, mats["Glass"], mats["Accent"]);
                CreateTerminalConsole("Floor13Console", new Vector3(0f, 1.1f, -4f), new Vector3(0.9f, 1.1f, 0.55f), mats["Accent"], "FLOOR13::REALITY", "The floor is compiling itself.\nType trace layer-13 to resolve the path to the root server.");
                CreateTrigger<Project404.Runtime.Gameplay.StressZone>("Floor13Field", new Vector3(0f, 1f, 4f), new Vector3(10f, 2f, 12f), t => SetFloat(t, "stressPerSecond", 9f));
                CreateTrigger<Project404.Runtime.Gameplay.ChaseTrigger>("Floor13Chase", new Vector3(0f, 1f, 9f), new Vector3(8f, 2f, 4f), t => SetFloat(t, "stressBurst", 20f));
            }
        }

        private static void BuildServerRoom(Dictionary<string, Material> mats)
        {
            BuildCorridorShell("ServerRoom", new Vector3(16f, 5f, 34f), mats["Concrete"], mats["Trim"]);
            for (var i = -2; i <= 2; i++)
            {
                CreateServerRack(new Vector3(i * 2.4f, 0f, 0f), mats);
                CreateServerRack(new Vector3(i * 2.4f, 0f, 6f), mats);
            }

            CreateBlock("CorePodium", new Vector3(0f, 0.6f, 11f), new Vector3(5f, 1.2f, 3f), mats["Trim"]);
            CreateBlock("CoreRing", new Vector3(0f, 1.8f, 11f), new Vector3(2.8f, 2.4f, 1.2f), mats["Accent"]);
            CreateGlassWall(new Vector3(0f, 2.3f, 15.8f), new Vector3(6f, 3.6f, 0.12f), mats["Glass"]);
            CreateBlock("ServerMonitor", new Vector3(-5f, 1.1f, 10f), new Vector3(0.9f, 1.1f, 0.55f), mats["Accent"]);
            CreateTextSign("ServerMonitorText", new Vector3(-5f, 1.22f, 9.68f), new Vector3(0f, 180f, 0f), 0.05f, "THERMAL\nBLEED", mats["Trim"]);
            CreateControlCabinet(new Vector3(5.4f, 0f, 10.6f), mats);
            CreateCableTray(new Vector3(0f, 4.35f, 3f), 12f, mats);
            CreateCableTray(new Vector3(0f, 4.35f, 9.5f), 12f, mats);
            CreateRaisedFloorPanels(new Vector3(0f, 0.01f, 4f), 4, 3, mats);
            CreateWarningStripe(new Vector3(0f, 0.02f, 9.7f), 5.2f, mats);
            CreateRollingChair(new Vector3(-4.8f, 0f, 10.8f), mats);
            CreateCableBundle(new Vector3(5.1f, 0f, 9.7f), mats);
            CreateGhostStudent(new Vector3(4.8f, 0f, 9.8f), 180f, mats["Glass"], mats["Accent"]);
        }

        private static void CreateDetailedPortal(string name, Vector3 position, Vector3 scale, Material material, string prompt, string targetChapterId, string requiredObjectiveId)
        {
            CreateInteractable<Project404.Runtime.Gameplay.ChapterExitTrigger>(name, PrimitiveType.Cube, position, trigger =>
            {
                trigger.transform.localScale = scale;
                trigger.GetComponent<MeshRenderer>().sharedMaterial = material;
                SetString(trigger, "targetChapterId", targetChapterId);
                SetString(trigger, "prompt", prompt);
                SetString(trigger, "requiredObjectiveId", requiredObjectiveId);
            });
        }

        private static void CreateTerminalConsole(string name, Vector3 position, Vector3 scale, Material material, string label, string bootMessage)
        {
            CreateInteractable<Project404.Runtime.Gameplay.TerminalAccessPoint>(name, PrimitiveType.Cube, position, accessPoint =>
            {
                accessPoint.transform.localScale = scale;
                accessPoint.GetComponent<MeshRenderer>().sharedMaterial = material;
                SetString(accessPoint, "prompt", "Open terminal");
                SetString(accessPoint, "terminalLabel", label);
                SetString(accessPoint, "bootMessage", bootMessage);
                SetBool(accessPoint, "clearHistoryOnOpen", true);
            });
        }

        private static void MoveDefaultSpawn(Vector3 position)
        {
            var player = Object.FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                player.transform.position = position;
            }

            foreach (var spawnPoint in Object.FindObjectsByType<Project404.Runtime.Core.SceneSpawnPoint>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (spawnPoint != null && spawnPoint.SpawnPointId == "Default")
                {
                    spawnPoint.transform.position = position;
                }
            }
        }

        private static void CreateBlock(string name, Vector3 position, Vector3 scale, Material material)
        {
            CreatePrimitive(PrimitiveType.Cube, name, position, scale, material);
        }

        private static void CreatePatch(string name, Vector3 position, Vector3 scale, Material material)
        {
            CreatePrimitive(PrimitiveType.Cube, name, position, scale, material);
        }

        private static GameObject CreateDecorPrimitive(PrimitiveType primitiveType, string name, Transform parent, Vector3 localPosition, Vector3 localScale, Material material, Vector3? localEuler = null)
        {
            var go = GameObject.CreatePrimitive(primitiveType);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;
            if (localEuler.HasValue)
            {
                go.transform.localRotation = Quaternion.Euler(localEuler.Value);
            }

            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            return go;
        }

        private static void BuildCorridorShell(string prefix, Vector3 size, Material floorMaterial, Material wallMaterial)
        {
            var halfWidth = size.x * 0.5f;
            var halfHeight = size.y * 0.5f;
            var halfLength = size.z * 0.5f;
            var accent = AssetDatabase.LoadAssetAtPath<Material>("Assets/Project404/Art/Materials/M_Accent.mat") ?? wallMaterial;
            var trim = AssetDatabase.LoadAssetAtPath<Material>("Assets/Project404/Art/Materials/M_Trim.mat") ?? wallMaterial;
            CreateBlock($"{prefix}_Floor", new Vector3(0f, 0f, 0f), new Vector3(size.x, 0.2f, size.z), floorMaterial);
            CreateBlock($"{prefix}_Ceiling", new Vector3(0f, size.y, 0f), new Vector3(size.x, 0.2f, size.z), wallMaterial);
            CreateBlock($"{prefix}_WallL", new Vector3(-halfWidth, halfHeight, 0f), new Vector3(0.2f, size.y, size.z), wallMaterial);
            CreateBlock($"{prefix}_WallR", new Vector3(halfWidth, halfHeight, 0f), new Vector3(0.2f, size.y, size.z), wallMaterial);
            CreateBlock($"{prefix}_Back", new Vector3(0f, halfHeight, halfLength), new Vector3(size.x, size.y, 0.2f), wallMaterial);
            CreateBlock($"{prefix}_FrontLintel", new Vector3(0f, size.y - 0.6f, -halfLength), new Vector3(size.x, 1.2f, 0.2f), wallMaterial);
            CreateBlock($"{prefix}_SkirtingL", new Vector3(-halfWidth + 0.08f, 0.18f, 0f), new Vector3(0.08f, 0.36f, size.z), trim);
            CreateBlock($"{prefix}_SkirtingR", new Vector3(halfWidth - 0.08f, 0.18f, 0f), new Vector3(0.08f, 0.36f, size.z), trim);
            var lightCount = Mathf.Max(4, Mathf.RoundToInt(size.z / 7f));
            for (var i = 0; i < lightCount; i++)
            {
                var z = -halfLength + 4f + i * ((size.z - 8f) / Mathf.Max(1, lightCount - 1));
                CreateLightStrip(new Vector3(0f, size.y - 0.18f, z), new Vector3(size.x * 0.42f, 0.04f, 0.3f), accent);
                var ceilingLight = new GameObject($"{prefix}_CeilingLight_{i}").AddComponent<Light>();
                ceilingLight.transform.position = new Vector3(0f, size.y - 0.34f, z);
                ceilingLight.type = LightType.Point;
                ceilingLight.range = 8f;
                ceilingLight.intensity = 4.2f;
                ceilingLight.color = new Color(0.72f, 0.86f, 1f);
            }
        }

        private static void CreateUITGate(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("GateBeam", position + new Vector3(0f, 1.8f, 0f), new Vector3(9.4f, 0.45f, 0.6f), mats["Trim"]);
            CreateBlock("GateBeamCap", position + new Vector3(0f, 2.35f, 0f), new Vector3(6.4f, 0.12f, 0.48f), mats["UITBlue"]);
            CreateBlock("GatePostL", position + new Vector3(-4.2f, 0f, 0f), new Vector3(0.7f, 3.8f, 0.7f), mats["Concrete"]);
            CreateBlock("GatePostR", position + new Vector3(4.2f, 0f, 0f), new Vector3(0.7f, 3.8f, 0.7f), mats["Concrete"]);
            CreateBlock("GateWingL", position + new Vector3(-6f, 1f, 0f), new Vector3(2.4f, 2f, 0.22f), mats["Trim"]);
            CreateBlock("GateWingR", position + new Vector3(6f, 1f, 0f), new Vector3(2.4f, 2f, 0.22f), mats["Trim"]);
            CreateBlock("GateGuard", position + new Vector3(0f, 0.7f, -1.25f), new Vector3(2f, 1.4f, 0.3f), mats["UITBlue"]);
            CreateBlock("GateGuardRoof", position + new Vector3(0f, 1.5f, -1.25f), new Vector3(2.2f, 0.08f, 0.34f), mats["Roof"]);
            CreateTextSign("GateSign", position + new Vector3(0f, 3.2f, -0.22f), new Vector3(0f, 180f, 0f), 0.1f, UitFullDisplayName, mats["Accent"]);
        }

        private static void CreateLongBlock(string name, Vector3 position, Vector3 size, int floors, int windowColumns, Dictionary<string, Material> mats)
        {
            CreateBlock(name, position, size, mats["Trim"]);
            CreateBlock($"{name}_Base", position + new Vector3(0f, -size.y * 0.45f, 0f), new Vector3(size.x + 0.3f, 0.4f, size.z + 0.3f), mats["Concrete"]);
            var floorHeight = size.y / floors;
            var startX = position.x - size.x * 0.5f + 1.1f;
            var stepX = (size.x - 2.2f) / windowColumns;
            for (var floor = 0; floor < floors; floor++)
            {
                var y = position.y + size.y * 0.5f - floorHeight * 0.5f - floor * floorHeight;
                CreateBlock($"{name}_Band_{floor}", new Vector3(position.x, y + floorHeight * 0.36f, position.z - size.z * 0.5f - 0.05f), new Vector3(size.x - 1f, 0.12f, 0.08f), mats["UITBlue"]);
                for (var col = 0; col < windowColumns; col++)
                {
                    CreateWindow(new Vector3(startX + col * stepX, y, position.z - size.z * 0.5f - 0.04f), new Vector3(stepX * 0.7f, floorHeight * 0.55f, 0.08f), mats["Glass"]);
                    CreateWindow(new Vector3(startX + col * stepX, y, position.z + size.z * 0.5f + 0.04f), new Vector3(stepX * 0.7f, floorHeight * 0.55f, 0.08f), mats["Glass"]);
                }
            }

            CreateBlock($"{name}_Lobby", position + new Vector3(0f, -size.y * 0.18f, size.z * 0.5f + 0.22f), new Vector3(3.8f, 2.2f, 0.3f), mats["Glass"]);
            CreateBlock($"{name}_Awning", position + new Vector3(0f, size.y * 0.5f + 0.18f, 0f), new Vector3(size.x + 0.5f, 0.18f, size.z + 0.5f), mats["UITBlue"]);
        }

        private static void CreateCShapeBlock(string name, Vector3 position, Vector3 size, int floors, Dictionary<string, Material> mats)
        {
            var wingDepth = size.z * 0.34f;
            var gapDepth = size.z * 0.32f;
            CreateLongBlock($"{name}_Back", position + new Vector3(0f, 0f, size.z * 0.28f), new Vector3(size.x, size.y, wingDepth), floors, 10, mats);
            CreateLongBlock($"{name}_LeftWing", position + new Vector3(-size.x * 0.34f, 0f, -gapDepth * 0.18f), new Vector3(size.x * 0.32f, size.y, size.z), floors, 4, mats);
            CreateLongBlock($"{name}_RightWing", position + new Vector3(size.x * 0.34f, 0f, -gapDepth * 0.18f), new Vector3(size.x * 0.32f, size.y, size.z), floors, 4, mats);
            CreateBlock(name, position + new Vector3(0f, -size.y * 0.48f, 0f), new Vector3(size.x * 0.56f, 0.14f, gapDepth), mats["Concrete"]);
            CreateBlock($"{name}_Court", position + new Vector3(0f, 0.02f, -gapDepth * 0.22f), new Vector3(size.x * 0.54f, 0.04f, gapDepth * 0.9f), mats["Trim"]);
        }

        private static void CreateSemiCircularBlock(string name, Vector3 center, float outerRadius, float thickness, float height, int floors, int segments, Dictionary<string, Material> mats)
        {
            var floorHeight = height / floors;
            var innerRadius = outerRadius - thickness;
            for (var floor = 0; floor < floors; floor++)
            {
                var y = center.y + height * 0.5f - floorHeight * 0.5f - floor * floorHeight;
                for (var i = 0; i < segments; i++)
                {
                    var t = i / (segments - 1f);
                    var angle = Mathf.Lerp(25f, 155f, t) * Mathf.Deg2Rad;
                    var midRadius = innerRadius + thickness * 0.5f;
                    var radial = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                    var tangent = new Vector3(-radial.z, 0f, radial.x);
                    var segmentLength = Mathf.Max(1.2f, outerRadius * 0.34f);
                    var segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    segment.name = $"{name}_ArcSegment_{floor}_{i}";
                    segment.transform.position = center + radial * midRadius + new Vector3(0f, y - center.y, 0f);
                    segment.transform.rotation = Quaternion.LookRotation(radial, Vector3.up);
                    segment.transform.localScale = new Vector3(segmentLength, floorHeight * 0.92f, thickness);
                    segment.GetComponent<MeshRenderer>().sharedMaterial = mats["Trim"];
                    Object.DestroyImmediate(segment.GetComponent<Collider>());

                    CreateBlock($"{name}_Band_{floor}_{i}", segment.transform.position + radial * (thickness * 0.52f) + new Vector3(0f, floorHeight * 0.24f, 0f), new Vector3(segmentLength * 0.72f, 0.12f, 0.08f), mats["UITBlue"]);
                    CreateWindow(segment.transform.position + radial * (thickness * 0.56f), new Vector3(segmentLength * 0.48f, floorHeight * 0.46f, 0.08f), mats["Glass"]);
                    CreateBlock($"{name}_Mullion_{floor}_{i}", segment.transform.position + radial * (thickness * 0.54f), new Vector3(0.08f, floorHeight * 0.82f, 0.1f), mats["Concrete"]);
                    if (i < segments - 1)
                    {
                        CreateDecorPrimitive(PrimitiveType.Cube, $"{name}_Connector_{floor}_{i}", segment.transform, tangent * (segmentLength * 0.12f), new Vector3(0.12f, floorHeight * 0.82f, 0.18f), mats["Concrete"]);
                    }
                }
            }

            CreatePatch($"{name}_Court", center + new Vector3(0f, -height * 0.5f + 0.06f, -2.2f), new Vector3(outerRadius * 1.15f, 0.12f, outerRadius * 0.8f), mats["Trim"]);
            CreateBlock($"{name}_Lobby", center + new Vector3(0f, -height * 0.18f, 3.2f), new Vector3(3.6f, 2.2f, 0.3f), mats["Glass"]);
            CreateTextSign($"{name}_Sign", center + new Vector3(0f, 4.9f, 3.46f), new Vector3(0f, 180f, 0f), 0.06f, GetCampusDisplayName(name), mats["Accent"]);
        }

        private static void CreateTower(string name, Vector3 position, Vector3 size, Dictionary<string, Material> mats)
        {
            CreateBlock(name, position, size, mats["Trim"]);
            CreateBlock($"{name}_GlassFront", position + new Vector3(0f, 0f, size.z * 0.5f + 0.05f), new Vector3(size.x * 0.72f, size.y * 0.94f, 0.08f), mats["Glass"]);
            CreateBlock($"{name}_Core", position + new Vector3(-size.x * 0.34f, 0f, 0f), new Vector3(size.x * 0.22f, size.y * 1.02f, size.z * 1.04f), mats["Concrete"]);
            CreateBlock($"{name}_Roof", position + new Vector3(0f, size.y * 0.52f + 0.18f, 0f), new Vector3(size.x + 0.6f, 0.18f, size.z + 0.6f), mats["Trim"]);
            for (var band = 0; band < 8; band++)
            {
                var y = position.y - size.y * 0.42f + band * (size.y / 7f);
                CreateBlock($"{name}_Band_{band}", new Vector3(position.x + size.x * 0.08f, y, position.z + size.z * 0.5f + 0.06f), new Vector3(size.x * 0.6f, 0.08f, 0.04f), mats["UITBlue"]);
            }

            CreateBlock($"{name}_EntryPodium", position + new Vector3(0f, -size.y * 0.45f, size.z * 0.5f + 0.7f), new Vector3(size.x * 0.84f, 0.6f, 1.4f), mats["Concrete"]);
        }

        private static void CreateHub(string name, Vector3 position, float radius, Dictionary<string, Material> mats)
        {
            var body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            body.name = name;
            body.transform.position = position;
            body.transform.localScale = new Vector3(radius, 1.6f, radius);
            body.GetComponent<MeshRenderer>().sharedMaterial = mats["Trim"];

            var roof = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            roof.name = $"{name}_Roof";
            roof.transform.position = position + new Vector3(0f, 2f, 0f);
            roof.transform.localScale = new Vector3(radius * 1.05f, 0.18f, radius * 1.05f);
            roof.GetComponent<MeshRenderer>().sharedMaterial = mats["Roof"];

            var dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dome.name = $"{name}_Dome";
            dome.transform.position = position + new Vector3(0f, 2.6f, 0f);
            dome.transform.localScale = new Vector3(radius * 0.75f, 0.55f, radius * 0.75f);
            dome.GetComponent<MeshRenderer>().sharedMaterial = mats["Glass"];
            Object.DestroyImmediate(dome.GetComponent<Collider>());

            for (var i = 0; i < 10; i++)
            {
                var angle = i / 10f * Mathf.PI * 2f;
                var columnPosition = position + new Vector3(Mathf.Cos(angle) * radius * 0.72f, 1.05f, Mathf.Sin(angle) * radius * 0.72f);
                CreateBlock($"{name}_Column_{i}", columnPosition, new Vector3(0.22f, 2.1f, 0.22f), mats["Concrete"]);
            }

            for (var i = 0; i < 12; i++)
            {
                var angle = i / 12f * Mathf.PI * 2f;
                var ribbonPosition = position + new Vector3(Mathf.Cos(angle) * radius * 0.88f, 1.55f, Mathf.Sin(angle) * radius * 0.88f);
                CreateBlock($"{name}_Ribbon_{i}", ribbonPosition, new Vector3(0.58f, 0.46f, 0.08f), mats["Glass"]);
            }
        }

        private static void CreateWindow(Vector3 position, Vector3 scale, Material material)
        {
            var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "WindowPanel";
            panel.transform.position = position;
            panel.transform.localScale = scale;
            panel.GetComponent<MeshRenderer>().sharedMaterial = material;
            Object.DestroyImmediate(panel.GetComponent<Collider>());
            var frame = AssetDatabase.LoadAssetAtPath<Material>("Assets/Project404/Art/Materials/M_Trim.mat") ?? material;
            CreateBlock("WindowFrameTop", position + new Vector3(0f, scale.y * 0.55f, 0f), new Vector3(scale.x * 1.04f, 0.04f, scale.z * 1.1f), frame);
            CreateBlock("WindowFrameBottom", position + new Vector3(0f, -scale.y * 0.55f, 0f), new Vector3(scale.x * 1.04f, 0.04f, scale.z * 1.1f), frame);
            CreateBlock("WindowFrameMid", position, new Vector3(0.03f, scale.y * 1.02f, scale.z * 1.06f), frame);
        }

        private static void CreateTree(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("TreeTrunk", position + new Vector3(0f, 1.1f, 0f), new Vector3(0.35f, 2.2f, 0.35f), mats["Concrete"]);
            var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            canopy.name = "TreeCanopy";
            canopy.transform.position = position + new Vector3(0f, 3.2f, 0f);
            canopy.transform.localScale = new Vector3(2.2f, 2f, 2.2f);
            canopy.GetComponent<MeshRenderer>().sharedMaterial = mats["Grass"];
            Object.DestroyImmediate(canopy.GetComponent<Collider>());
            var canopyTop = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            canopyTop.name = "TreeCanopyTop";
            canopyTop.transform.position = position + new Vector3(0.2f, 4f, 0f);
            canopyTop.transform.localScale = new Vector3(1.5f, 1.3f, 1.5f);
            canopyTop.GetComponent<MeshRenderer>().sharedMaterial = mats["Grass"];
            Object.DestroyImmediate(canopyTop.GetComponent<Collider>());
        }

        private static void CreateLamp(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("LampPole", position + new Vector3(0f, 2.2f, 0f), new Vector3(0.16f, 4.4f, 0.16f), mats["Trim"]);
            CreateBlock("LampHead", position + new Vector3(0.4f, 4.35f, 0f), new Vector3(0.9f, 0.12f, 0.22f), mats["Accent"]);
            var lampLight = new GameObject("LampLight").AddComponent<Light>();
            lampLight.transform.position = position + new Vector3(0.55f, 4.05f, 0f);
            lampLight.type = LightType.Point;
            lampLight.range = 8f;
            lampLight.intensity = 3.6f;
            lampLight.color = new Color(0.7f, 0.86f, 1f);
        }

        private static void CreateTextSign(string name, Vector3 position, Vector3 rotation, float characterSize, string text, Material material)
        {
            var sign = new GameObject(name, typeof(TextMesh));
            sign.transform.position = position;
            sign.transform.rotation = Quaternion.Euler(rotation);
            var mesh = sign.GetComponent<TextMesh>();
            mesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            mesh.text = text;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.characterSize = characterSize;
            mesh.fontSize = 64;
            mesh.fontStyle = FontStyle.Bold;
            mesh.color = material.color;
        }

        private static string GetCampusDisplayName(string name)
        {
            return name switch
            {
                "BlockA" => "Khối A",
                "BlockB" => "Khối B",
                "BlockC" => "Khối C",
                "BlockE" => "Khối E",
                "DoanOffice" => "Văn phòng Đoàn",
                "ServiceHouse" => "Nhà dịch vụ",
                _ => name
            };
        }

        private static void CreateSoccerField(Vector3 position, Dictionary<string, Material> mats)
        {
            CreatePatch("SoccerGrass", position, new Vector3(14f, 0.03f, 8f), mats["Grass"]);
            CreateBlock("GoalL", position + new Vector3(-6f, 1f, 0f), new Vector3(0.1f, 2f, 2.8f), mats["Trim"]);
            CreateBlock("GoalR", position + new Vector3(6f, 1f, 0f), new Vector3(0.1f, 2f, 2.8f), mats["Trim"]);
        }

        private static void CreateRack(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("RackFrame", position + new Vector3(0f, 1.2f, 0f), new Vector3(1.8f, 2.4f, 0.7f), mats["Trim"]);
            CreateBlock("RackShelfA", position + new Vector3(0f, 0.5f, 0f), new Vector3(1.7f, 0.08f, 0.66f), mats["Concrete"]);
            CreateBlock("RackShelfB", position + new Vector3(0f, 1.2f, 0f), new Vector3(1.7f, 0.08f, 0.66f), mats["Concrete"]);
            CreateBlock("RackShelfC", position + new Vector3(0f, 1.9f, 0f), new Vector3(1.7f, 0.08f, 0.66f), mats["Concrete"]);
            CreateBlock("RackBoxA", position + new Vector3(-0.35f, 0.72f, 0f), new Vector3(0.36f, 0.34f, 0.54f), mats["Roof"]);
            CreateBlock("RackBoxB", position + new Vector3(0.36f, 1.38f, 0f), new Vector3(0.46f, 0.3f, 0.54f), mats["UITBlue"]);
        }

        private static void CreateOldPcRow(Vector3 center, int count, Dictionary<string, Material> mats)
        {
            for (var i = 0; i < count; i++)
            {
                var offset = -((count - 1) * 0.5f) + i;
                var x = offset * 1.5f;
                CreateBlock("Desk", center + new Vector3(x, 0.74f, 0f), new Vector3(1.2f, 0.08f, 0.7f), mats["Trim"]);
                CreateBlock("DeskLegL", center + new Vector3(x - 0.48f, 0.36f, -0.22f), new Vector3(0.06f, 0.72f, 0.06f), mats["Concrete"]);
                CreateBlock("DeskLegR", center + new Vector3(x + 0.48f, 0.36f, 0.22f), new Vector3(0.06f, 0.72f, 0.06f), mats["Concrete"]);
                CreateBlock("Monitor", center + new Vector3(x, 1.16f, -0.18f), new Vector3(0.48f, 0.36f, 0.08f), mats["Glass"]);
                CreateBlock("MonitorStand", center + new Vector3(x, 0.92f, -0.18f), new Vector3(0.08f, 0.22f, 0.08f), mats["Concrete"]);
                CreateBlock("Keyboard", center + new Vector3(x, 0.82f, 0.02f), new Vector3(0.34f, 0.03f, 0.14f), mats["Concrete"]);
                CreateBlock("CpuTower", center + new Vector3(x + 0.46f, 0.46f, -0.24f), new Vector3(0.22f, 0.7f, 0.18f), mats["UITBlue"]);
                CreateBlock("Chair", center + new Vector3(x, 0.42f, 0.56f), new Vector3(0.48f, 0.82f, 0.48f), mats["Concrete"]);
            }
        }

        private static void CreateLightStrip(Vector3 position, Vector3 scale, Material material)
        {
            CreateBlock("LightStrip", position, scale, material);
        }

        private static void CreateGlassWall(Vector3 position, Vector3 scale, Material material)
        {
            CreateBlock("GlassWall", position, scale, material);
        }

        private static void CreateElevatorDoor(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("ElevatorFrame", position, new Vector3(2.8f, 4f, 0.18f), mats["Trim"]);
            CreateBlock("ElevatorPanelL", position + new Vector3(-0.45f, 0f, -0.02f), new Vector3(0.85f, 3f, 0.1f), mats["Accent"]);
            CreateBlock("ElevatorPanelR", position + new Vector3(0.45f, 0f, -0.02f), new Vector3(0.85f, 3f, 0.1f), mats["Accent"]);
        }

        private static void CreateBenchRow(Vector3 position, int count, Material material)
        {
            for (var i = 0; i < count; i++)
            {
                var offset = i * 1.8f;
                CreateBlock("BenchSeat", position + new Vector3(offset, 0.42f, 0f), new Vector3(1.2f, 0.1f, 0.36f), material);
                CreateBlock("BenchBack", position + new Vector3(offset, 0.82f, -0.12f), new Vector3(1.2f, 0.5f, 0.1f), material);
            }
        }

        private static void CreateBookShelf(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("ShelfBody", position + new Vector3(0f, 1.3f, 0f), new Vector3(1.3f, 2.6f, 0.55f), mats["Trim"]);
            CreateBlock("ShelfCap", position + new Vector3(0f, 2.68f, 0f), new Vector3(1.36f, 0.1f, 0.58f), mats["UITBlue"]);
            for (var i = 0; i < 4; i++)
            {
                CreateBlock("ShelfLayer", position + new Vector3(0f, 0.4f + i * 0.55f, 0f), new Vector3(1.22f, 0.06f, 0.5f), mats["Concrete"]);
                for (var book = 0; book < 5; book++)
                {
                    var tint = book % 2 == 0 ? mats["Accent"] : mats["UITBlue"];
                    CreateBlock($"Book_{i}_{book}", position + new Vector3(-0.45f + book * 0.22f, 0.56f + i * 0.55f, 0.04f), new Vector3(0.12f, 0.28f, 0.18f), tint);
                }

                CreateBlock($"BookStack_{i}", position + new Vector3(0.38f, 0.5f + i * 0.55f, -0.06f), new Vector3(0.26f, 0.08f, 0.22f), mats["Roof"]);
            }
        }

        private static void CreateReadingTable(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("ReadingTable", position + new Vector3(0f, 0.78f, 0f), new Vector3(2.8f, 0.12f, 1.2f), mats["Trim"]);
            CreateBlock("ChairA", position + new Vector3(-0.8f, 0.45f, -0.8f), new Vector3(0.55f, 0.9f, 0.55f), mats["Concrete"]);
            CreateBlock("ChairB", position + new Vector3(0.8f, 0.45f, -0.8f), new Vector3(0.55f, 0.9f, 0.55f), mats["Concrete"]);
            CreateBlock("ChairC", position + new Vector3(-0.8f, 0.45f, 0.8f), new Vector3(0.55f, 0.9f, 0.55f), mats["Concrete"]);
            CreateBlock("ChairD", position + new Vector3(0.8f, 0.45f, 0.8f), new Vector3(0.55f, 0.9f, 0.55f), mats["Concrete"]);
            CreateBlock("DeskLamp", position + new Vector3(0f, 1.08f, 0f), new Vector3(0.18f, 0.48f, 0.18f), mats["Accent"]);
            CreateBlock("OpenBook", position + new Vector3(-0.36f, 0.84f, 0.12f), new Vector3(0.42f, 0.03f, 0.28f), mats["Trim"]);
            CreateBlock("ClosedBook", position + new Vector3(0.38f, 0.84f, -0.12f), new Vector3(0.28f, 0.06f, 0.2f), mats["Roof"]);
        }

        private static void CreateMazeWall(Vector3 position, Vector3 scale, Material material)
        {
            CreateBlock("MazeWall", position, scale, material);
        }

        private static void CreateClassDeskCluster(Vector3 position, Dictionary<string, Material> mats)
        {
            for (var row = 0; row < 2; row++)
            {
                for (var col = 0; col < 2; col++)
                {
                    var offset = new Vector3(col * 1.8f, 0f, row * 1.8f);
                    CreateBlock("ClassDesk", position + offset + new Vector3(0f, 0.72f, 0f), new Vector3(1.2f, 0.1f, 0.72f), mats["Trim"]);
                    CreateBlock("ClassChair", position + offset + new Vector3(0f, 0.42f, -0.6f), new Vector3(0.6f, 0.84f, 0.55f), mats["Concrete"]);
                    CreateBlock("StudentScreen", position + offset + new Vector3(0f, 0.98f, -0.08f), new Vector3(0.34f, 0.22f, 0.05f), mats["Glass"]);
                    CreateBlock("StudentKeyboard", position + offset + new Vector3(0f, 0.78f, 0.1f), new Vector3(0.22f, 0.02f, 0.1f), mats["Concrete"]);
                }
            }
        }

        private static void CreateServerRack(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("ServerRackBody", position + new Vector3(0f, 1.45f, 0f), new Vector3(1.4f, 2.9f, 0.9f), mats["Trim"]);
            for (var unit = 0; unit < 6; unit++)
            {
                CreateBlock("ServerUnit", position + new Vector3(0f, 0.35f + unit * 0.42f, 0.42f), new Vector3(1.2f, 0.18f, 0.04f), mats["Accent"]);
                CreateBlock("StatusLed", position + new Vector3(-0.42f, 0.35f + unit * 0.42f, 0.46f), new Vector3(0.06f, 0.06f, 0.02f), mats["UITBlue"]);
            }

            CreateBlock("RackHandleL", position + new Vector3(-0.52f, 1.45f, 0.46f), new Vector3(0.04f, 2.3f, 0.03f), mats["Concrete"]);
            CreateBlock("RackHandleR", position + new Vector3(0.52f, 1.45f, 0.46f), new Vector3(0.04f, 2.3f, 0.03f), mats["Concrete"]);
        }

        private static void CreatePlanter(Vector3 position, Vector3 scale, Dictionary<string, Material> mats)
        {
            CreateBlock("PlanterBase", position, scale, mats["Concrete"]);
            CreateBlock("PlanterSoil", position + new Vector3(0f, scale.y * 0.22f, 0f), new Vector3(scale.x * 0.88f, scale.y * 0.22f, scale.z * 0.88f), mats["Ground"]);
            CreateBlock("PlanterBush", position + new Vector3(0f, scale.y * 0.7f, 0f), new Vector3(scale.x * 0.62f, scale.y * 0.7f, scale.z * 0.62f), mats["Grass"]);
        }

        private static void CreateParkingRow(Vector3 start, int slots, float yaw, Dictionary<string, Material> mats)
        {
            var rotation = Quaternion.Euler(0f, yaw, 0f);
            for (var i = 0; i < slots; i++)
            {
                var slotPosition = start + rotation * new Vector3(i * 2.8f, 0f, 0f);
                CreatePatch("ParkingLineA", slotPosition + rotation * new Vector3(0f, 0.02f, -1f), new Vector3(0.08f, 0.02f, 2f), mats["Trim"]);
                CreatePatch("ParkingLineB", slotPosition + rotation * new Vector3(0f, 0.02f, 1f), new Vector3(0.08f, 0.02f, 2f), mats["Trim"]);
                if (i % 2 == 0)
                {
                    CreateSimpleCar(slotPosition + rotation * new Vector3(0.8f, 0.28f, 0f), yaw, mats);
                }
            }
        }

        private static void CreateSimpleCar(Vector3 position, float yaw, Dictionary<string, Material> mats)
        {
            var carRoot = new GameObject("CampusCar");
            carRoot.transform.position = position;
            carRoot.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            CreateDecorPrimitive(PrimitiveType.Cube, "CarBody", carRoot.transform, new Vector3(0f, 0.34f, 0f), new Vector3(1.6f, 0.48f, 0.82f), mats["UITBlue"]);
            CreateDecorPrimitive(PrimitiveType.Cube, "CarCabin", carRoot.transform, new Vector3(0.08f, 0.72f, 0f), new Vector3(0.9f, 0.36f, 0.72f), mats["Glass"]);
            CreateDecorPrimitive(PrimitiveType.Cylinder, "WheelFL", carRoot.transform, new Vector3(-0.48f, 0.12f, 0.42f), new Vector3(0.22f, 0.1f, 0.22f), mats["Trim"], new Vector3(90f, 0f, 0f));
            CreateDecorPrimitive(PrimitiveType.Cylinder, "WheelFR", carRoot.transform, new Vector3(-0.48f, 0.12f, -0.42f), new Vector3(0.22f, 0.1f, 0.22f), mats["Trim"], new Vector3(90f, 0f, 0f));
            CreateDecorPrimitive(PrimitiveType.Cylinder, "WheelRL", carRoot.transform, new Vector3(0.48f, 0.12f, 0.42f), new Vector3(0.22f, 0.1f, 0.22f), mats["Trim"], new Vector3(90f, 0f, 0f));
            CreateDecorPrimitive(PrimitiveType.Cylinder, "WheelRR", carRoot.transform, new Vector3(0.48f, 0.12f, -0.42f), new Vector3(0.22f, 0.1f, 0.22f), mats["Trim"], new Vector3(90f, 0f, 0f));
        }

        private static void CreateCoveredWalkway(Vector3 start, Vector3 end, float width, Dictionary<string, Material> mats)
        {
            var delta = end - start;
            var length = delta.magnitude;
            var center = (start + end) * 0.5f + new Vector3(0f, 2.6f, 0f);
            var yaw = Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg;
            var root = new GameObject("CoveredWalkway");
            root.transform.position = center;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            CreateDecorPrimitive(PrimitiveType.Cube, "WalkRoof", root.transform, Vector3.zero, new Vector3(width, 0.12f, length), mats["Trim"]);
            for (var i = -1; i <= 1; i += 2)
            {
                CreateDecorPrimitive(PrimitiveType.Cube, $"WalkRail_{i}", root.transform, new Vector3(i * width * 0.45f, -0.42f, 0f), new Vector3(0.08f, 0.7f, length), mats["Glass"]);
            }

            var segments = Mathf.Max(2, Mathf.RoundToInt(length / 3f));
            for (var i = 0; i <= segments; i++)
            {
                var z = -length * 0.5f + i * (length / segments);
                CreateDecorPrimitive(PrimitiveType.Cube, $"WalkPostL_{i}", root.transform, new Vector3(-width * 0.4f, -1.2f, z), new Vector3(0.12f, 2.4f, 0.12f), mats["Concrete"]);
                CreateDecorPrimitive(PrimitiveType.Cube, $"WalkPostR_{i}", root.transform, new Vector3(width * 0.4f, -1.2f, z), new Vector3(0.12f, 2.4f, 0.12f), mats["Concrete"]);
            }
        }

        private static void CreateGhostStudent(Vector3 position, float yaw, Material bodyMaterial, Material accentMaterial)
        {
            var ghostRoot = new GameObject("GhostStudent");
            ghostRoot.transform.position = position;
            ghostRoot.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            CreateDecorPrimitive(PrimitiveType.Capsule, "GhostTorso", ghostRoot.transform, new Vector3(0f, 0.92f, 0f), new Vector3(0.52f, 0.86f, 0.34f), bodyMaterial);
            CreateDecorPrimitive(PrimitiveType.Sphere, "GhostHead", ghostRoot.transform, new Vector3(0f, 1.62f, 0f), Vector3.one * 0.26f, accentMaterial);
            CreateDecorPrimitive(PrimitiveType.Capsule, "GhostLegL", ghostRoot.transform, new Vector3(-0.12f, 0.34f, 0f), new Vector3(0.14f, 0.58f, 0.14f), bodyMaterial);
            CreateDecorPrimitive(PrimitiveType.Capsule, "GhostLegR", ghostRoot.transform, new Vector3(0.12f, 0.34f, 0f), new Vector3(0.14f, 0.58f, 0.14f), bodyMaterial);
            CreateDecorPrimitive(PrimitiveType.Capsule, "GhostArmL", ghostRoot.transform, new Vector3(-0.3f, 0.94f, 0f), new Vector3(0.12f, 0.48f, 0.12f), bodyMaterial);
            CreateDecorPrimitive(PrimitiveType.Capsule, "GhostArmR", ghostRoot.transform, new Vector3(0.3f, 0.94f, 0f), new Vector3(0.12f, 0.48f, 0.12f), bodyMaterial);
        }

        private static void CreateNoticeBoard(Vector3 position, Vector3 rotation, string text)
        {
            var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.name = "NoticeBoard";
            board.transform.position = position;
            board.transform.localScale = new Vector3(1.8f, 1f, 0.08f);
            board.transform.rotation = Quaternion.Euler(rotation);
            board.GetComponent<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Project404/Art/Materials/M_UITBlue.mat");
            CreateTextSign("NoticeText", position + Quaternion.Euler(rotation) * new Vector3(0f, 0f, -0.05f), rotation + new Vector3(0f, 180f, 0f), 0.09f, text, AssetDatabase.LoadAssetAtPath<Material>("Assets/Project404/Art/Materials/M_Trim.mat"));
        }

        private static void CreateLectureBoard(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("LectureBoard", position, new Vector3(4.4f, 1.6f, 0.08f), mats["Concrete"]);
            CreateTextSign("LectureGlyphs", position + new Vector3(0f, 0f, -0.06f), new Vector3(0f, 180f, 0f), 0.08f, "decode soul()\ntrace memory()", mats["Accent"]);
        }

        private static void CreateStorageCrate(Vector3 position, Dictionary<string, Material> mats, int height)
        {
            for (var i = 0; i < height; i++)
            {
                CreateBlock("ArchiveCrate", position + new Vector3(0f, 0.36f + i * 0.72f, 0f), new Vector3(0.9f, 0.7f, 0.9f), mats["Roof"]);
                CreateBlock("ArchiveTape", position + new Vector3(0f, 0.44f + i * 0.72f, 0.46f), new Vector3(0.22f, 0.08f, 0.02f), mats["Accent"]);
            }
        }

        private static void CreateBenchCluster(Vector3 start, int count, Dictionary<string, Material> mats)
        {
            for (var i = 0; i < count; i++)
            {
                var basePosition = start + new Vector3(i * 2.2f, 0f, 0f);
                CreateBench(basePosition, mats);
            }
        }

        private static void CreateBench(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("BenchSeat", position + new Vector3(0f, 0.46f, 0f), new Vector3(1.5f, 0.1f, 0.42f), mats["Trim"]);
            CreateBlock("BenchBack", position + new Vector3(0f, 0.86f, -0.14f), new Vector3(1.5f, 0.52f, 0.08f), mats["Trim"]);
            CreateBlock("BenchLegL", position + new Vector3(-0.56f, 0.22f, 0f), new Vector3(0.08f, 0.44f, 0.08f), mats["Concrete"]);
            CreateBlock("BenchLegR", position + new Vector3(0.56f, 0.22f, 0f), new Vector3(0.08f, 0.44f, 0.08f), mats["Concrete"]);
        }

        private static void CreateBikeRack(Vector3 position, int slots, Dictionary<string, Material> mats)
        {
            CreateBlock("BikeRackBase", position + new Vector3(0f, 0.08f, 0f), new Vector3(slots * 0.6f + 0.4f, 0.08f, 0.22f), mats["Concrete"]);
            for (var i = 0; i < slots; i++)
            {
                var x = -((slots - 1) * 0.5f) * 0.6f + i * 0.6f;
                CreateBlock("BikeLoop", position + new Vector3(x, 0.42f, 0f), new Vector3(0.08f, 0.7f, 0.18f), mats["Trim"]);
            }
        }

        private static void CreateBannerPole(Vector3 position, string label, Dictionary<string, Material> mats)
        {
            CreateBlock("BannerPole", position + new Vector3(0f, 2.7f, 0f), new Vector3(0.12f, 5.4f, 0.12f), mats["Concrete"]);
            CreateBlock("BannerPanel", position + new Vector3(0.5f, 3.3f, 0f), new Vector3(0.9f, 1.6f, 0.05f), mats["UITBlue"]);
            CreateTextSign("BannerText", position + new Vector3(0.53f, 3.35f, -0.04f), new Vector3(0f, 180f, 0f), 0.07f, label, mats["Trim"]);
        }

        private static void CreateStonePond(Vector3 position, Dictionary<string, Material> mats)
        {
            CreatePatch("PondBase", position + new Vector3(0f, 0.02f, 0f), new Vector3(6f, 0.06f, 4.5f), mats["Glass"]);
            CreateBlock("PondBorder", position + new Vector3(0f, 0.18f, 0f), new Vector3(6.4f, 0.24f, 4.9f), mats["Concrete"]);
            CreateBlock("PondRockA", position + new Vector3(-2.2f, 0.42f, -1.8f), new Vector3(0.9f, 0.5f, 0.8f), mats["Concrete"]);
            CreateBlock("PondRockB", position + new Vector3(2.1f, 0.38f, 1.6f), new Vector3(0.8f, 0.42f, 0.7f), mats["Concrete"]);
            CreatePlanter(position + new Vector3(0f, 0.34f, 0f), new Vector3(1.8f, 0.68f, 1.2f), mats);
        }

        private static void CreatePallet(Vector3 position, Dictionary<string, Material> mats, int boxes)
        {
            CreateBlock("PalletBase", position + new Vector3(0f, 0.12f, 0f), new Vector3(1.2f, 0.2f, 0.9f), mats["Trim"]);
            for (var i = 0; i < boxes; i++)
            {
                CreateBlock("PalletBox", position + new Vector3(-0.28f + i * 0.28f, 0.54f, 0f), new Vector3(0.24f, 0.62f, 0.54f), mats["Roof"]);
            }
        }

        private static void CreateArchiveLabel(Vector3 position, string label)
        {
            var trim = AssetDatabase.LoadAssetAtPath<Material>("Assets/Project404/Art/Materials/M_Trim.mat");
            CreateTextSign("ArchiveLabel", position, new Vector3(0f, -90f, 0f), 0.06f, label, trim);
        }

        private static void CreateFilingCabinet(Vector3 position, int drawers, Dictionary<string, Material> mats)
        {
            CreateBlock("FilingCabinet", position + new Vector3(0f, 1.1f, 0f), new Vector3(0.9f, 2.2f, 0.68f), mats["Concrete"]);
            for (var i = 0; i < drawers; i++)
            {
                CreateBlock("FilingDrawer", position + new Vector3(0f, 0.48f + i * 0.52f, 0.32f), new Vector3(0.7f, 0.28f, 0.04f), mats["Trim"]);
                CreateBlock("DrawerHandle", position + new Vector3(0f, 0.48f + i * 0.52f, 0.38f), new Vector3(0.16f, 0.04f, 0.02f), mats["Accent"]);
            }
        }

        private static void CreateScatterBinder(Vector3 position, Material material)
        {
            CreateBlock("ScatterBinder", position, new Vector3(0.34f, 0.04f, 0.24f), material);
        }

        private static void CreateCrosswalk(Vector3 center, int stripes, float width, Dictionary<string, Material> mats)
        {
            for (var i = 0; i < stripes; i++)
            {
                var z = -((stripes - 1) * 0.5f) * 0.58f + i * 0.58f;
                CreatePatch("CrosswalkStripe", center + new Vector3(0f, 0f, z), new Vector3(width, 0.02f, 0.24f), mats["Trim"]);
            }
        }

        private static void CreateShuttleStop(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("ShuttleStopRoof", position + new Vector3(0f, 2.55f, 0f), new Vector3(3.4f, 0.12f, 1.4f), mats["Trim"]);
            CreateBlock("ShuttlePostL", position + new Vector3(-1.35f, 1.25f, 0f), new Vector3(0.12f, 2.5f, 0.12f), mats["Concrete"]);
            CreateBlock("ShuttlePostR", position + new Vector3(1.35f, 1.25f, 0f), new Vector3(0.12f, 2.5f, 0.12f), mats["Concrete"]);
            CreateBlock("ShuttleBench", position + new Vector3(0f, 0.46f, -0.12f), new Vector3(1.8f, 0.1f, 0.38f), mats["Concrete"]);
            CreateTextSign("ShuttleText", position + new Vector3(0f, 2.14f, -0.62f), new Vector3(0f, 180f, 0f), 0.06f, "XE ĐƯA ĐÓN", mats["Accent"]);
        }

        private static void CreateDirectionalTotem(Vector3 position, string label, Dictionary<string, Material> mats)
        {
            CreateBlock("DirectionalTotem", position + new Vector3(0f, 1.6f, 0f), new Vector3(0.82f, 3.2f, 0.22f), mats["Concrete"]);
            CreateBlock("DirectionalPanel", position + new Vector3(0f, 1.7f, 0.12f), new Vector3(0.68f, 2.2f, 0.04f), mats["UITBlue"]);
            CreateTextSign("DirectionalText", position + new Vector3(0f, 1.72f, 0.24f), Vector3.zero, 0.06f, label, mats["Trim"]);
        }

        private static void CreateRoadSignStack(Vector3 position, float yaw, Dictionary<string, Material> mats, params string[] labels)
        {
            var root = new GameObject("RoadSign");
            root.transform.position = position;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            CreateDecorPrimitive(PrimitiveType.Cube, "RoadSignPole", root.transform, new Vector3(0f, 1.5f, 0f), new Vector3(0.1f, 3f, 0.1f), mats["Concrete"]);

            for (var i = 0; i < labels.Length; i++)
            {
                var y = 1.1f + i * 0.6f;
                CreateDecorPrimitive(PrimitiveType.Cube, $"RoadSignPanel_{i}", root.transform, new Vector3(0.7f, y, 0f), new Vector3(1.4f, 0.28f, 0.06f), mats["UITBlue"]);
                CreateDecorPrimitive(PrimitiveType.Cube, $"RoadSignArrow_{i}", root.transform, new Vector3(1.48f, y, 0f), new Vector3(0.24f, 0.16f, 0.06f), mats["UITBlue"]);
                CreateTextSign($"RoadSignText_{i}", position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0.68f, y, -0.05f), new Vector3(0f, yaw + 180f, 0f), 0.045f, labels[i], mats["Trim"]);
            }
        }

        private static void CreateAdminOffice(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateLongBlock("DoanOffice", position + new Vector3(0f, 0.75f, 0f), new Vector3(5.2f, 1.5f, 4.2f), 1, 4, mats);
            CreateTextSign("DoanOfficeSign", position + new Vector3(0f, 2.1f, 2.35f), new Vector3(0f, 180f, 0f), 0.05f, "VĂN PHÒNG\nĐOÀN", mats["Accent"]);
        }

        private static void CreateServiceHouse(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("ServiceHouse", position + new Vector3(0f, 1.1f, 0f), new Vector3(6f, 2.2f, 4.8f), mats["Concrete"]);
            var roofL = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roofL.name = "ServiceHouseRoofL";
            roofL.transform.position = position + new Vector3(0f, 2.6f, -0.62f);
            roofL.transform.localScale = new Vector3(6.3f, 0.14f, 2.6f);
            roofL.transform.rotation = Quaternion.Euler(22f, 0f, 0f);
            roofL.GetComponent<MeshRenderer>().sharedMaterial = mats["Roof"];
            Object.DestroyImmediate(roofL.GetComponent<Collider>());
            var roofR = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roofR.name = "ServiceHouseRoofR";
            roofR.transform.position = position + new Vector3(0f, 2.6f, 0.62f);
            roofR.transform.localScale = new Vector3(6.3f, 0.14f, 2.6f);
            roofR.transform.rotation = Quaternion.Euler(-22f, 0f, 0f);
            roofR.GetComponent<MeshRenderer>().sharedMaterial = mats["Roof"];
            Object.DestroyImmediate(roofR.GetComponent<Collider>());
            CreateBlock("ServiceHouseDoor", position + new Vector3(0f, 0.9f, 2.44f), new Vector3(1.1f, 1.8f, 0.08f), mats["Glass"]);
            CreateTextSign("ServiceHouseSign", position + new Vector3(0f, 1.85f, 2.5f), new Vector3(0f, 180f, 0f), 0.05f, "NHÀ DỊCH VỤ", mats["Accent"]);
        }

        private static void CreateReceptionCluster(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("ReceptionDeskBody", position + new Vector3(0f, 0.66f, 0f), new Vector3(3.2f, 1.32f, 0.9f), mats["Trim"]);
            CreateBlock("ReceptionDeskTop", position + new Vector3(0f, 1.34f, -0.1f), new Vector3(3.3f, 0.08f, 1f), mats["Concrete"]);
            CreateBlock("ReceptionMonitor", position + new Vector3(-0.62f, 1.56f, -0.22f), new Vector3(0.42f, 0.28f, 0.06f), mats["Glass"]);
            CreateBlock("ReceptionMonitor", position + new Vector3(0.62f, 1.56f, -0.22f), new Vector3(0.42f, 0.28f, 0.06f), mats["Glass"]);
            CreateTextSign("ReceptionSign", position + new Vector3(0f, 1.84f, -0.42f), new Vector3(0f, 180f, 0f), 0.06f, "DỊCH VỤ SINH VIÊN", mats["Accent"]);
        }

        private static void CreateVendingMachine(Vector3 position, Dictionary<string, Material> mats, string label)
        {
            CreateBlock("VendingBody", position + new Vector3(0f, 1.2f, 0f), new Vector3(1f, 2.4f, 0.9f), mats["Trim"]);
            CreateBlock("VendingGlass", position + new Vector3(0f, 1.46f, 0.44f), new Vector3(0.72f, 1.52f, 0.05f), mats["Glass"]);
            CreateTextSign("VendingLabel", position + new Vector3(0f, 2.26f, 0.5f), Vector3.zero, 0.06f, label, mats["Accent"]);
        }

        private static void CreateExitSign(Vector3 position, string label)
        {
            var accent = AssetDatabase.LoadAssetAtPath<Material>("Assets/Project404/Art/Materials/M_Accent.mat");
            CreateTextSign("ExitSign", position, Vector3.zero, 0.06f, label, accent);
        }

        private static void CreateTurnstileGate(Vector3 position, int lanes, Dictionary<string, Material> mats)
        {
            for (var i = 0; i < lanes; i++)
            {
                var x = -((lanes - 1) * 0.5f) * 1.15f + i * 1.15f;
                CreateBlock("TurnstilePedestal", position + new Vector3(x, 0.62f, 0f), new Vector3(0.38f, 1.24f, 0.86f), mats["Trim"]);
                CreateBlock("TurnstileGlassL", position + new Vector3(x - 0.28f, 0.76f, 0f), new Vector3(0.04f, 1.12f, 0.8f), mats["Glass"]);
                CreateBlock("TurnstileGlassR", position + new Vector3(x + 0.28f, 0.76f, 0f), new Vector3(0.04f, 1.12f, 0.8f), mats["Glass"]);
                CreateBlock("TurnstileReader", position + new Vector3(x, 1.16f, 0.32f), new Vector3(0.12f, 0.08f, 0.06f), mats["Accent"]);
            }
        }

        private static void CreateElevatorIndicator(Vector3 position, string label, Material material)
        {
            CreateTextSign("ElevatorIndicator", position, new Vector3(0f, 180f, 0f), 0.08f, label, material);
        }

        private static void CreateInfoKiosk(Vector3 position, Dictionary<string, Material> mats, string label)
        {
            CreateBlock("InfoKioskBody", position + new Vector3(0f, 1.2f, 0f), new Vector3(0.9f, 2.4f, 0.8f), mats["Trim"]);
            CreateBlock("InfoKioskScreen", position + new Vector3(0f, 1.48f, 0.38f), new Vector3(0.62f, 1.22f, 0.04f), mats["Glass"]);
            CreateTextSign("InfoKioskText", position + new Vector3(0f, 2.18f, 0.44f), Vector3.zero, 0.05f, label, mats["Accent"]);
        }

        private static void CreateLibraryFrontDesk(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("LibraryDesk", position + new Vector3(0f, 0.72f, 0f), new Vector3(3.8f, 1.44f, 1.1f), mats["Trim"]);
            CreateBlock("LibraryDeskTop", position + new Vector3(0f, 1.46f, -0.12f), new Vector3(3.9f, 0.08f, 1.2f), mats["Concrete"]);
            CreateBlock("LibraryScreen", position + new Vector3(-0.9f, 1.66f, -0.22f), new Vector3(0.42f, 0.28f, 0.05f), mats["Glass"]);
            CreateBlock("LibraryScreen", position + new Vector3(0.9f, 1.66f, -0.22f), new Vector3(0.42f, 0.28f, 0.05f), mats["Glass"]);
            CreateTextSign("LibraryDeskSign", position + new Vector3(0f, 1.9f, -0.48f), new Vector3(0f, 180f, 0f), 0.055f, "QUẦY THÔNG TIN", mats["Accent"]);
        }

        private static void CreateBookCart(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("BookCartBody", position + new Vector3(0f, 0.56f, 0f), new Vector3(1.1f, 1.12f, 0.62f), mats["Trim"]);
            for (var level = 0; level < 2; level++)
            {
                CreateBlock("BookCartShelf", position + new Vector3(0f, 0.2f + level * 0.54f, 0f), new Vector3(1.02f, 0.05f, 0.56f), mats["Concrete"]);
                for (var i = 0; i < 4; i++)
                {
                    CreateBlock("CartBook", position + new Vector3(-0.32f + i * 0.21f, 0.34f + level * 0.54f, 0.08f), new Vector3(0.1f, 0.24f, 0.16f), i % 2 == 0 ? mats["Roof"] : mats["UITBlue"]);
                }
            }
        }

        private static void CreateStudyBooth(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("StudyBoothShell", position + new Vector3(0f, 1.2f, 0f), new Vector3(1.6f, 2.4f, 1.2f), mats["Trim"]);
            CreateBlock("StudyDesk", position + new Vector3(0f, 0.8f, 0.18f), new Vector3(1.22f, 0.08f, 0.54f), mats["Concrete"]);
            CreateBlock("StudyChair", position + new Vector3(0f, 0.46f, -0.34f), new Vector3(0.58f, 0.84f, 0.52f), mats["Concrete"]);
            CreateBlock("StudyLamp", position + new Vector3(0.36f, 1.18f, 0.06f), new Vector3(0.12f, 0.34f, 0.12f), mats["Accent"]);
            CreateBlock("StudyBook", position + new Vector3(-0.26f, 0.85f, 0.08f), new Vector3(0.3f, 0.04f, 0.2f), mats["Roof"]);
        }

        private static void CreateReturnBin(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("ReturnBin", position + new Vector3(0f, 0.7f, 0f), new Vector3(1.12f, 1.4f, 0.8f), mats["Concrete"]);
            CreateBlock("ReturnSlot", position + new Vector3(0f, 1.18f, 0.36f), new Vector3(0.56f, 0.06f, 0.04f), mats["Accent"]);
            CreateTextSign("ReturnLabel", position + new Vector3(0f, 1.02f, 0.42f), Vector3.zero, 0.05f, "HOÀN TRẢ", mats["Trim"]);
        }

        private static void CreateTeacherDesk(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("TeacherDesk", position + new Vector3(0f, 0.78f, 0f), new Vector3(2.6f, 0.12f, 1.1f), mats["Trim"]);
            CreateBlock("TeacherChair", position + new Vector3(0f, 0.44f, 0.86f), new Vector3(0.72f, 0.88f, 0.6f), mats["Concrete"]);
            CreateBlock("LectureLaptop", position + new Vector3(-0.32f, 0.98f, -0.14f), new Vector3(0.42f, 0.06f, 0.3f), mats["UITBlue"]);
            CreateBlock("LectureNotes", position + new Vector3(0.42f, 0.82f, 0.08f), new Vector3(0.36f, 0.03f, 0.24f), mats["Trim"]);
        }

        private static void CreateProjectorRig(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("ProjectorStem", position + new Vector3(0f, -0.36f, 0f), new Vector3(0.08f, 0.72f, 0.08f), mats["Concrete"]);
            CreateBlock("ProjectorBody", position + new Vector3(0f, -0.72f, 0f), new Vector3(0.5f, 0.2f, 0.34f), mats["Trim"]);
            var projectorLight = new GameObject("ProjectorGlow").AddComponent<Light>();
            projectorLight.transform.position = position + new Vector3(0f, -0.72f, 0.4f);
            projectorLight.type = LightType.Spot;
            projectorLight.range = 18f;
            projectorLight.spotAngle = 26f;
            projectorLight.intensity = 3.5f;
            projectorLight.color = new Color(0.78f, 0.9f, 1f);
            projectorLight.transform.rotation = Quaternion.Euler(20f, 180f, 0f);
        }

        private static void CreateWallClock(Vector3 position, Material ringMaterial, Material handMaterial)
        {
            var clock = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            clock.name = "WallClock";
            clock.transform.position = position;
            clock.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            clock.transform.localScale = new Vector3(0.42f, 0.04f, 0.42f);
            clock.GetComponent<MeshRenderer>().sharedMaterial = ringMaterial;
            Object.DestroyImmediate(clock.GetComponent<Collider>());
            CreateBlock("ClockHandLong", position + new Vector3(0.06f, 0f, 0.05f), new Vector3(0.26f, 0.02f, 0.02f), handMaterial);
            CreateBlock("ClockHandShort", position + new Vector3(-0.04f, 0f, 0.05f), new Vector3(0.14f, 0.02f, 0.02f), handMaterial);
        }

        private static void CreateLooseBackpack(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("LooseBackpack", position + new Vector3(0f, 0.34f, 0f), new Vector3(0.62f, 0.68f, 0.34f), mats["Trim"]);
            CreateBlock("LooseBackpackPocket", position + new Vector3(0f, 0.3f, 0.2f), new Vector3(0.32f, 0.18f, 0.06f), mats["Accent"]);
        }

        private static void CreateLockerRow(Vector3 position, int count, Dictionary<string, Material> mats)
        {
            for (var i = 0; i < count; i++)
            {
                CreateBlock("Locker", position + new Vector3(0f, 1.15f, i * 0.66f), new Vector3(0.62f, 2.3f, 0.58f), mats["Trim"]);
                CreateBlock("LockerVent", position + new Vector3(0.32f, 1.46f, i * 0.66f), new Vector3(0.02f, 0.4f, 0.24f), mats["Accent"]);
            }
        }

        private static void CreateFloatingMonitor(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("FloatingMonitor", position, new Vector3(0.62f, 0.36f, 0.08f), mats["Glass"]);
            CreateBlock("FloatingStand", position + new Vector3(0f, -0.24f, 0f), new Vector3(0.08f, 0.2f, 0.08f), mats["Accent"]);
        }

        private static void CreateCableRift(Vector3 position, Dictionary<string, Material> mats)
        {
            for (var i = 0; i < 5; i++)
            {
                CreateBlock("RiftCable", position + new Vector3(-1.2f + i * 0.6f, 0.2f * i, 0f), new Vector3(0.08f, 1.8f + i * 0.1f, 0.08f), mats["Accent"]);
            }
        }

        private static void CreateControlCabinet(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("ControlCabinet", position + new Vector3(0f, 1.6f, 0f), new Vector3(1.4f, 3.2f, 0.92f), mats["Trim"]);
            CreateBlock("CabinetPanel", position + new Vector3(0f, 1.7f, 0.48f), new Vector3(1.12f, 2.3f, 0.05f), mats["Accent"]);
            CreateBlock("CabinetScreen", position + new Vector3(0f, 2.36f, 0.5f), new Vector3(0.54f, 0.32f, 0.04f), mats["Glass"]);
        }

        private static void CreateCableTray(Vector3 position, float length, Dictionary<string, Material> mats)
        {
            CreateBlock("CableTray", position, new Vector3(0.34f, 0.16f, length), mats["Trim"]);
            for (var i = 0; i < 6; i++)
            {
                var z = -length * 0.5f + 1f + i * ((length - 2f) / 5f);
                CreateBlock("TrayCableBlue", position + new Vector3(-0.08f, 0f, z), new Vector3(0.05f, 0.08f, 0.6f), mats["UITBlue"]);
                CreateBlock("TrayCableAccent", position + new Vector3(0.08f, 0f, z), new Vector3(0.05f, 0.08f, 0.6f), mats["Accent"]);
            }
        }

        private static void CreateRaisedFloorPanels(Vector3 origin, int columns, int rows, Dictionary<string, Material> mats)
        {
            for (var x = 0; x < columns; x++)
            {
                for (var z = 0; z < rows; z++)
                {
                    CreatePatch("FloorPanel", origin + new Vector3((x - (columns - 1) * 0.5f) * 1.2f, 0f, z * 1.2f), new Vector3(1.08f, 0.02f, 1.08f), mats["Trim"]);
                }
            }
        }

        private static void CreateWarningStripe(Vector3 position, float width, Dictionary<string, Material> mats)
        {
            for (var i = 0; i < 6; i++)
            {
                var x = -width * 0.5f + 0.5f + i * (width / 5f);
                CreatePatch("WarningStripe", position + new Vector3(x, 0f, 0f), new Vector3(0.42f, 0.02f, 0.2f), i % 2 == 0 ? mats["Accent"] : mats["Trim"]);
            }
        }

        private static void CreateRollingChair(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("RollingChairSeat", position + new Vector3(0f, 0.56f, 0f), new Vector3(0.56f, 0.12f, 0.56f), mats["Concrete"]);
            CreateBlock("RollingChairBack", position + new Vector3(0f, 0.94f, -0.16f), new Vector3(0.56f, 0.6f, 0.08f), mats["Concrete"]);
            CreateBlock("RollingChairStem", position + new Vector3(0f, 0.34f, 0f), new Vector3(0.08f, 0.44f, 0.08f), mats["Trim"]);
            CreateBlock("RollingChairBase", position + new Vector3(0f, 0.12f, 0f), new Vector3(0.58f, 0.04f, 0.58f), mats["Trim"]);
        }

        private static void CreateCableBundle(Vector3 position, Dictionary<string, Material> mats)
        {
            CreateBlock("CableBundleBlue", position + new Vector3(-0.12f, 0.18f, 0f), new Vector3(0.08f, 0.36f, 0.78f), mats["UITBlue"]);
            CreateBlock("CableBundleAccent", position + new Vector3(0f, 0.16f, 0f), new Vector3(0.08f, 0.32f, 0.82f), mats["Accent"]);
            CreateBlock("CableBundleTrim", position + new Vector3(0.12f, 0.14f, 0f), new Vector3(0.08f, 0.28f, 0.76f), mats["Trim"]);
        }
    }
}

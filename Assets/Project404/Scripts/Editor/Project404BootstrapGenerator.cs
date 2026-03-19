using System.Collections.Generic;
using Project404.Runtime.Core;
using Project404.Runtime.Data;
using Project404.Runtime.Gameplay;
using Project404.Runtime.Interaction;
using Project404.Runtime.Player;
using Project404.Runtime.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Project404.Editor
{
    public static partial class Project404BootstrapGenerator
    {
        private const string Root = "Assets/Project404";
        private const string Scenes = Root + "/Scenes";
        private const string Definitions = Root + "/Data/Definitions";
        private const string ChapterDefinitions = Definitions + "/Chapters";
        private const string ObjectiveDefinitions = Definitions + "/Objectives";
        private const string PuzzleDefinitions = Definitions + "/Puzzles";
        private const string CommandDefinitions = Definitions + "/Commands";
        private const string LoreDefinitions = Definitions + "/Lore";
        private const string EndingDefinitions = Definitions + "/Endings";
        private const string Prefabs = Root + "/Prefabs/Characters";
        private const string Materials = Root + "/Art/Materials";
        private const string Textures = Root + "/Art/Textures";
        private const string Profiles = Root + "/Lighting/Profiles";

        private enum ProceduralTexturePattern
        {
            Solid,
            Asphalt,
            Concrete,
            Grass,
            Glass,
            Roof,
            Panel,
            Accent
        }

        [MenuItem("Project404/Generate Blockout")]
        public static void GenerateAll()
        {
            EnsureFolders();
            Project404ModelAssetGenerator.GenerateModelAssets();
            var mats = CreateMaterials();
            var profile = CreateProfile();
            var player = CreateDetailedPlayerPrefab(mats["UITBlue"], mats["Concrete"], mats["Accent"], mats["Glass"]);
            var database = CreateEnhancedDatabase();
            CreateBootstrapScene(database, profile);
            CreateMenuScene();
            CreateDetailedCampusScene("B_Storage", player, mats, "chapter.campus_exterior", true);
            CreateDetailedCampusScene("Campus_Exterior", player, mats, "chapter.e_main", false);
            CreateDetailedHallScene("E_Main", player, mats, "chapter.central_library");
            CreateDetailedHallScene("Central_Library", player, mats, "chapter.c_maze");
            CreateDetailedHallScene("C_Maze", player, mats, "chapter.e_floor13");
            CreateDetailedHallScene("E_Floor13", player, mats, "chapter.a_serverroom");
            CreateDetailedFinalScene("A_ServerRoom", player, mats);
            CreateEndingScene("Ending_Good", new Color(0.08f, 0.28f, 0.16f));
            CreateEndingScene("Ending_Bad", new Color(0.28f, 0.08f, 0.12f));
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene($"{Scenes}/Bootstrap.unity", true),
                new EditorBuildSettingsScene($"{Scenes}/MainMenu.unity", true),
                new EditorBuildSettingsScene($"{Scenes}/B_Storage.unity", true),
                new EditorBuildSettingsScene($"{Scenes}/Campus_Exterior.unity", true),
                new EditorBuildSettingsScene($"{Scenes}/E_Main.unity", true),
                new EditorBuildSettingsScene($"{Scenes}/Central_Library.unity", true),
                new EditorBuildSettingsScene($"{Scenes}/C_Maze.unity", true),
                new EditorBuildSettingsScene($"{Scenes}/E_Floor13.unity", true),
                new EditorBuildSettingsScene($"{Scenes}/A_ServerRoom.unity", true),
                new EditorBuildSettingsScene($"{Scenes}/Ending_Good.unity", true),
                new EditorBuildSettingsScene($"{Scenes}/Ending_Bad.unity", true)
            };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("PROJECT 404 blockout generated.");
        }

        public static void GenerateAllBatchmode()
        {
            GenerateAll();
            EditorApplication.Exit(0);
        }

        private static void EnsureFolders()
        {
            EnsureFolder("Assets/Project404");
            EnsureFolder(Scenes);
            EnsureFolder(Definitions);
            EnsureFolder(ChapterDefinitions);
            EnsureFolder(ObjectiveDefinitions);
            EnsureFolder(PuzzleDefinitions);
            EnsureFolder(CommandDefinitions);
            EnsureFolder(LoreDefinitions);
            EnsureFolder(EndingDefinitions);
            EnsureFolder(Prefabs);
            EnsureFolder(Materials);
            EnsureFolder(Textures);
            EnsureFolder(Profiles);
        }

        private static Dictionary<string, Material> CreateMaterials()
        {
            return new Dictionary<string, Material>
            {
                { "Ground", CreateMaterial($"{Materials}/M_Ground.mat", $"{Textures}/T_Ground.asset", ProceduralTexturePattern.Asphalt, new Color(0.07f, 0.08f, 0.1f), new Color(0.12f, 0.13f, 0.16f), new Color(0.24f, 0.25f, 0.28f), new Vector2(6f, 6f), 0.26f) },
                { "Concrete", CreateMaterial($"{Materials}/M_Concrete.mat", $"{Textures}/T_Concrete.asset", ProceduralTexturePattern.Concrete, new Color(0.22f, 0.24f, 0.28f), new Color(0.33f, 0.35f, 0.4f), new Color(0.14f, 0.16f, 0.18f), new Vector2(4f, 4f), 0.32f) },
                { "UITBlue", CreateMaterial($"{Materials}/M_UITBlue.mat", $"{Textures}/T_UITBlue.asset", ProceduralTexturePattern.Panel, new Color(0.08f, 0.34f, 0.74f), new Color(0.1f, 0.42f, 0.82f), new Color(0.82f, 0.9f, 1f), new Vector2(2.5f, 2.5f), 0.42f, emissionColor: new Color(0.02f, 0.08f, 0.14f)) },
                { "Accent", CreateMaterial($"{Materials}/M_Accent.mat", $"{Textures}/T_Accent.asset", ProceduralTexturePattern.Accent, new Color(0.18f, 0.55f, 0.9f), new Color(0.12f, 0.72f, 0.98f), new Color(0.85f, 0.98f, 1f), new Vector2(3f, 3f), 0.62f, emissionColor: new Color(0.09f, 0.24f, 0.32f)) },
                { "Glass", CreateMaterial($"{Materials}/M_Glass.mat", $"{Textures}/T_Glass.asset", ProceduralTexturePattern.Glass, new Color(0.4f, 0.76f, 0.92f, 0.78f), new Color(0.16f, 0.28f, 0.42f, 0.54f), new Color(0.86f, 0.96f, 1f, 0.85f), new Vector2(2f, 2f), 0.88f, transparent: true, emissionColor: new Color(0.04f, 0.08f, 0.11f)) },
                { "Roof", CreateMaterial($"{Materials}/M_Roof.mat", $"{Textures}/T_Roof.asset", ProceduralTexturePattern.Roof, new Color(0.67f, 0.32f, 0.16f), new Color(0.49f, 0.24f, 0.12f), new Color(0.84f, 0.44f, 0.24f), new Vector2(4f, 4f), 0.28f) },
                { "Grass", CreateMaterial($"{Materials}/M_Grass.mat", $"{Textures}/T_Grass.asset", ProceduralTexturePattern.Grass, new Color(0.12f, 0.3f, 0.16f), new Color(0.18f, 0.42f, 0.2f), new Color(0.24f, 0.52f, 0.26f), new Vector2(8f, 8f), 0.12f) },
                { "Trim", CreateMaterial($"{Materials}/M_Trim.mat", $"{Textures}/T_Trim.asset", ProceduralTexturePattern.Panel, new Color(0.82f, 0.86f, 0.9f), new Color(0.7f, 0.74f, 0.8f), new Color(0.95f, 0.97f, 1f), new Vector2(3f, 3f), 0.45f) }
            };
        }

        private static VolumeProfile CreateProfile()
        {
            var path = $"{Profiles}/P404_Glitch.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }

            if (!profile.TryGet(out Vignette vignette))
            {
                vignette = profile.Add<Vignette>(true);
            }

            vignette.intensity.Override(0.32f);
            if (!profile.TryGet(out ChromaticAberration chromatic))
            {
                chromatic = profile.Add<ChromaticAberration>(true);
            }

            chromatic.intensity.Override(0.4f);
            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static GameObject CreatePlayerPrefab(Material bodyMaterial, Material backpackMaterial)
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

            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.transform.SetParent(modelRoot.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            body.transform.localScale = new Vector3(0.58f, 0.9f, 0.42f);
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.GetComponent<MeshRenderer>().sharedMaterial = bodyMaterial;

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.transform.SetParent(modelRoot.transform, false);
            head.transform.localPosition = new Vector3(0f, 1.72f, 0f);
            head.transform.localScale = Vector3.one * 0.32f;
            Object.DestroyImmediate(head.GetComponent<Collider>());
            head.GetComponent<MeshRenderer>().sharedMaterial = backpackMaterial;

            var badge = GameObject.CreatePrimitive(PrimitiveType.Cube);
            badge.transform.SetParent(modelRoot.transform, false);
            badge.transform.localPosition = new Vector3(0.12f, 0.95f, 0.22f);
            badge.transform.localScale = new Vector3(0.08f, 0.12f, 0.02f);
            Object.DestroyImmediate(badge.GetComponent<Collider>());
            badge.GetComponent<MeshRenderer>().sharedMaterial = bodyMaterial;

            var backpack = GameObject.CreatePrimitive(PrimitiveType.Cube);
            backpack.transform.SetParent(modelRoot.transform, false);
            backpack.transform.localPosition = new Vector3(0f, 1f, -0.24f);
            backpack.transform.localScale = new Vector3(0.35f, 0.45f, 0.14f);
            Object.DestroyImmediate(backpack.GetComponent<Collider>());
            backpack.GetComponent<MeshRenderer>().sharedMaterial = backpackMaterial;

            var camRoot = new GameObject("CameraRoot");
            camRoot.transform.SetParent(root.transform, false);
            camRoot.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            var camObj = new GameObject("PlayerCamera");
            camObj.transform.SetParent(camRoot.transform, false);
            var cam = camObj.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.fieldOfView = 68f;
            camObj.AddComponent<AudioListener>();

            var flashObj = new GameObject("Flashlight");
            flashObj.transform.SetParent(camObj.transform, false);
            flashObj.transform.localPosition = new Vector3(0.1f, -0.05f, 0.2f);
            var flash = flashObj.AddComponent<Light>();
            flash.type = LightType.Spot;
            flash.range = 18f;
            flash.intensity = 18f;
            flash.enabled = false;

            var input = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
            var interaction = root.AddComponent<InteractionSystem>();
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

        private static GameDatabase CreateDatabase()
        {
            var chB = CreateChapter("chapter.b_storage", "Kho tòa B", "B_Storage", "chapter.campus_exterior");
            var chCampus = CreateChapter("chapter.campus_exterior", "Campus đêm", "Campus_Exterior", "chapter.e_main");
            var chE = CreateChapter("chapter.e_main", "Tòa E", "E_Main", "chapter.central_library");
            var chLib = CreateChapter("chapter.central_library", "Thư viện", "Central_Library", "chapter.c_maze");
            var chC = CreateChapter("chapter.c_maze", "Mê cung C", "C_Maze", "chapter.e_floor13");
            var chE13 = CreateChapter("chapter.e_floor13", "Tầng 13", "E_Floor13", "chapter.a_serverroom");
            var chA = CreateChapter("chapter.a_serverroom", "Server Room", "A_ServerRoom", string.Empty);
            var endingGood = CreateEnding("ending.delete", "Delete The Compiler", "Ending_Good");
            var endingBad = CreateEnding("ending.merge", "Merge With The Compiler", "Ending_Bad");

            var database = LoadOrCreate<GameDatabase>($"{Definitions}/GameDatabase.asset");
            SetObjects(database, "chapters", chB, chCampus, chE, chLib, chC, chE13, chA);
            SetObjects(database, "puzzles");
            SetObjects(database, "terminalCommands");
            SetObjects(database, "encounters");
            SetObjects(database, "loreEntries");
            SetObjects(database, "endings", endingGood, endingBad);
            EditorUtility.SetDirty(database);
            return database;
        }

        private static ChapterDefinition CreateChapter(string id, string title, string sceneName, string nextChapterId)
        {
            var asset = LoadOrCreate<ChapterDefinition>($"{Definitions}/Chapters/{id}.asset");
            SetString(asset, "definitionId", id);
            SetString(asset, "chapterName", title);
            SetString(asset, "sceneName", sceneName);
            SetString(asset, "nextChapterId", nextChapterId);
            var objective = LoadOrCreate<ObjectiveDefinition>($"{Definitions}/Objectives/{id}.asset");
            SetString(objective, "definitionId", $"obj.{id}");
            SetString(objective, "title", $"Hoàn thành {title}");
            SetString(objective, "description", $"Tiến qua khu {title}.");
            SetObjects(asset, "objectives", objective);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static EndingConditionDefinition CreateEnding(string id, string title, string resultScene)
        {
            var asset = LoadOrCreate<EndingConditionDefinition>($"{Definitions}/Endings/{id}.asset");
            SetString(asset, "definitionId", id);
            SetString(asset, "title", title);
            SetString(asset, "resultSceneName", resultScene);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static void CreateBootstrapScene(GameDatabase database, VolumeProfile profile)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Project404_Managers");
            var transition = root.AddComponent<SceneTransitionService>();
            var save = root.AddComponent<CheckpointSaveService>();
            var settings = root.AddComponent<GameSettingsService>();
            var objectives = root.AddComponent<ObjectiveTracker>();
            var puzzles = root.AddComponent<PuzzleSystem>();
            var lore = root.AddComponent<LoreArchive>();
            var mental = root.AddComponent<MentalStateSystem>();
            var glitch = root.AddComponent<GlitchDirector>();
            var audio = root.AddComponent<AudioStateController>();
            var enemy = root.AddComponent<EnemyDirector>();
            var terminal = root.AddComponent<PhoneTerminalSystem>();
            var flow = root.AddComponent<GameFlowManager>();
            var volumeObj = new GameObject("GlitchVolume");
            volumeObj.transform.SetParent(root.transform, false);
            var volume = volumeObj.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = profile;
            SetRef(glitch, "glitchVolume", volume);
            SetRef(flow, "gameDatabase", database);
            SetRef(flow, "startingChapter", database.GetChapter("chapter.b_storage"));
            SetRef(flow, "sceneTransitionService", transition);
            SetRef(flow, "checkpointSaveService", save);
            SetRef(flow, "gameSettingsService", settings);
            SetRef(flow, "objectiveTracker", objectives);
            SetRef(flow, "puzzleSystem", puzzles);
            SetRef(flow, "loreArchive", lore);
            SetRef(flow, "mentalStateSystem", mental);
            SetRef(flow, "glitchDirector", glitch);
            SetRef(flow, "audioStateController", audio);
            SetRef(flow, "enemyDirector", enemy);
            SetRef(flow, "phoneTerminalSystem", terminal);
            EditorSceneManager.SaveScene(scene, $"{Scenes}/Bootstrap.unity");
        }

        private static void CreateMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientLight = new Color(0.04f, 0.06f, 0.09f);

            var cameraObject = new GameObject("MenuCamera", typeof(Camera), typeof(AudioListener));
            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.02f, 0.04f, 0.06f);
            camera.fieldOfView = 58f;

            var canvas = new GameObject("MainMenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvasComponent = canvas.GetComponent<Canvas>();
            canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            CreatePanel(canvas.transform, "Backdrop", new Vector2(1920f, 1080f), Vector2.zero, new Color(0.01f, 0.03f, 0.05f, 0.95f));

            var storyCard = CreatePanel(canvas.transform, "StoryCard", new Vector2(760f, 700f), new Vector2(-300f, 0f), new Color(0.05f, 0.08f, 0.12f, 0.94f));
            CreateText(storyCard.transform, "Title", "PROJECT 404", 46, TextAnchor.UpperLeft, new Vector2(540f, 50f), new Vector2(-70f, -54f), new Color(0.86f, 0.96f, 1f), FontStyle.Bold);
            CreateText(storyCard.transform, "Subtitle", "KY UC BI XOA", 24, TextAnchor.UpperLeft, new Vector2(380f, 30f), new Vector2(-148f, -102f), new Color(0.33f, 0.78f, 0.98f), FontStyle.Bold);
            CreateText(storyCard.transform, "Synopsis", "Soul_Link.exe mo ra mot tang 13 khong ton tai.\nMot sinh vien UIT bi cuon vao dem chay deadline cuoi cung,\nnoi The Compiler dang bien dich ky uc va linh hon.", 22, TextAnchor.UpperLeft, new Vector2(620f, 160f), new Vector2(-70f, -184f), new Color(0.82f, 0.88f, 0.95f));
            CreateText(storyCard.transform, "Hint", "New Game: bat dau tu kho cu toa B\nContinue: tai diem checkpoint cuoi\nSettings duoc luu cung save data", 18, TextAnchor.UpperLeft, new Vector2(540f, 110f), new Vector2(-70f, -356f), new Color(0.62f, 0.74f, 0.84f));

            var actionCard = CreatePanel(canvas.transform, "ActionCard", new Vector2(560f, 700f), new Vector2(430f, 0f), new Color(0.06f, 0.1f, 0.16f, 0.95f));
            var newGameButton = CreateButton(actionCard.transform, "NewGameButton", "New Game", new Vector2(300f, 54f), new Vector2(0f, 220f), new Color(0.12f, 0.38f, 0.78f, 0.98f));
            var continueButton = CreateButton(actionCard.transform, "ContinueButton", "Continue", new Vector2(300f, 54f), new Vector2(0f, 150f), new Color(0.09f, 0.27f, 0.5f, 0.98f));
            var quitButton = CreateButton(actionCard.transform, "QuitButton", "Quit", new Vector2(300f, 54f), new Vector2(0f, 80f), new Color(0.24f, 0.1f, 0.12f, 0.98f));

            CreateText(actionCard.transform, "SettingsTitle", "Settings", 28, TextAnchor.UpperLeft, new Vector2(220f, 32f), new Vector2(-126f, -40f), new Color(0.86f, 0.96f, 1f), FontStyle.Bold);
            CreateText(actionCard.transform, "MasterLabel", "Master Volume", 18, TextAnchor.MiddleLeft, new Vector2(220f, 24f), new Vector2(-94f, -130f), new Color(0.78f, 0.86f, 0.94f));
            var masterSlider = CreateSlider(actionCard.transform, "MasterSlider", new Vector2(300f, 24f), new Vector2(0f, -130f));
            CreateText(actionCard.transform, "MouseLabel", "Mouse Sensitivity", 18, TextAnchor.MiddleLeft, new Vector2(220f, 24f), new Vector2(-72f, -190f), new Color(0.78f, 0.86f, 0.94f));
            var mouseSlider = CreateSlider(actionCard.transform, "MouseSlider", new Vector2(300f, 24f), new Vector2(0f, -190f));
            var subtitlesToggle = CreateToggle(actionCard.transform, "SubtitlesToggle", "Enable subtitles", new Vector2(300f, 30f), new Vector2(0f, -250f));
            var statusLabel = CreateText(actionCard.transform, "StatusLabel", "Signal link ready.", 16, TextAnchor.MiddleCenter, new Vector2(380f, 44f), new Vector2(0f, -320f), new Color(0.66f, 0.78f, 0.88f));

            var controller = canvas.AddComponent<MainMenuController>();
            SetRef(controller, "newGameButton", newGameButton);
            SetRef(controller, "continueButton", continueButton);
            SetRef(controller, "quitButton", quitButton);
            SetRef(controller, "masterVolumeSlider", masterSlider);
            SetRef(controller, "mouseSensitivitySlider", mouseSlider);
            SetRef(controller, "subtitlesToggle", subtitlesToggle);
            SetRef(controller, "statusLabel", statusLabel);

            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            }

            EditorSceneManager.SaveScene(scene, $"{Scenes}/MainMenu.unity");
        }

        private static void CreateCampusScene(string sceneName, GameObject playerPrefab, Dictionary<string, Material> mats, string nextChapterId, bool storage)
        {
            var scene = CreatePlayableScene(sceneName, playerPrefab);
            CreatePrimitive(PrimitiveType.Plane, "Ground", Vector3.zero, new Vector3(6f, 1f, 6f), mats["Ground"]);
            CreatePrimitive(PrimitiveType.Cube, "BuildingA", new Vector3(-10f, 4f, 8f), new Vector3(10f, 8f, 8f), mats["Concrete"]);
            CreatePrimitive(PrimitiveType.Cube, "BuildingE", new Vector3(6f, 8f, 12f), new Vector3(10f, 16f, 8f), mats["UITBlue"]);
            if (storage)
            {
                CreatePrimitive(PrimitiveType.Cube, "StorageHall", new Vector3(0f, 2f, 0f), new Vector3(8f, 4f, 20f), mats["Concrete"]);
                CreateTrigger<ObjectiveTrigger>("FindSoulLink", new Vector3(0f, 1f, 0f), new Vector3(3f, 2f, 3f), t => SetString(t, "objectiveId", "obj.chapter.b_storage"));
                CreateInteractable<TerminalAccessPoint>("SoulLinkTerminal", PrimitiveType.Cube, new Vector3(0f, 1.2f, 3f), t =>
                {
                    SetString(t, "prompt", "Mo terminal");
                    SetString(t, "terminalLabel", "B_STORAGE::ARCHIVE");
                    SetString(t, "bootMessage", "Soul archive mounted.\nType help or scan soullink to recover the lost binary.");
                    SetBool(t, "clearHistoryOnOpen", true);
                });
                CreateTrigger<StressZone>("ColdArchive", new Vector3(0f, 1f, 9f), new Vector3(6f, 2f, 6f), t => SetFloat(t, "stressPerSecond", 7f));
            }
            else
            {
                CreateTrigger<ObjectiveTrigger>("ReachEGate", new Vector3(6f, 1f, 10f), new Vector3(4f, 2f, 4f), t => SetString(t, "objectiveId", "obj.chapter.campus_exterior"));
                CreateTrigger<StressZone>("CampusMist", new Vector3(12f, 1f, -4f), new Vector3(10f, 2f, 8f), t => SetFloat(t, "stressPerSecond", 4.5f));
                var fragment = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                fragment.name = "CompilerFragment_Campus";
                fragment.transform.position = new Vector3(8f, 1f, 12f);
                fragment.GetComponent<MeshRenderer>().sharedMaterial = mats["Accent"];
                fragment.AddComponent<CompilerFragmentAgent>();
            }

            CreatePortal(nextChapterId, new Vector3(0f, 1f, 18f), storage ? "Rời kho" : "Đi tới tòa E");
            CreateTrigger<CheckpointTrigger>("Checkpoint", new Vector3(0f, 1f, -8f), new Vector3(4f, 2f, 4f), t => SetString(t, "checkpointId", "Default"));
            CreateInteractable<LorePickup>("Lore", PrimitiveType.Cylinder, new Vector3(2f, 1f, 2f), t => SetString(t, "loreId", "lore.2012"));
            CreateInteractable<SafeNode>("SafeNode", PrimitiveType.Sphere, new Vector3(-2f, 1f, -1f), _ => { });
            EditorSceneManager.SaveScene(scene, $"{Scenes}/{sceneName}.unity");
        }

        private static void CreateHallScene(string sceneName, GameObject playerPrefab, Dictionary<string, Material> mats, string nextChapterId)
        {
            var scene = CreatePlayableScene(sceneName, playerPrefab);
            CreatePrimitive(PrimitiveType.Cube, "Floor", new Vector3(0f, 0f, 0f), new Vector3(8f, 0.2f, 28f), mats["Concrete"]);
            CreatePrimitive(PrimitiveType.Cube, "Ceiling", new Vector3(0f, 4f, 0f), new Vector3(8f, 0.2f, 28f), mats["Concrete"]);
            CreatePrimitive(PrimitiveType.Cube, "WallL", new Vector3(-4f, 2f, 0f), new Vector3(0.2f, 4f, 28f), mats["Concrete"]);
            CreatePrimitive(PrimitiveType.Cube, "WallR", new Vector3(4f, 2f, 0f), new Vector3(0.2f, 4f, 28f), mats["Concrete"]);
            CreatePortal(nextChapterId, new Vector3(0f, 1f, 12f), "Đi tiếp");
            CreateTrigger<ObjectiveTrigger>("Objective", new Vector3(0f, 1f, 0f), new Vector3(3f, 2f, 3f), t => SetString(t, "objectiveId", $"obj.chapter.{sceneName.ToLower()}"));
            CreateTrigger<CheckpointTrigger>("Checkpoint", new Vector3(0f, 1f, -10f), new Vector3(4f, 2f, 4f), t => SetString(t, "checkpointId", "Default"));
            CreateInteractable<SafeNode>("SafeNode", PrimitiveType.Sphere, new Vector3(-2f, 1f, -4f), _ => { });

            if (sceneName == "E_Main")
            {
                CreateInteractable<TerminalAccessPoint>("ElevatorConsole", PrimitiveType.Cube, new Vector3(0f, 1.2f, 2f), t =>
                {
                    SetString(t, "prompt", "Mo terminal");
                    SetString(t, "terminalLabel", "ELEVATOR::E_CORE");
                    SetString(t, "bootMessage", "The elevator is masked.\nType override route-13 to expose the hidden floor.");
                    SetBool(t, "clearHistoryOnOpen", true);
                });
                CreateTrigger<StressZone>("E_GlitchBand", new Vector3(0f, 1f, 6f), new Vector3(6f, 2f, 6f), t => SetFloat(t, "stressPerSecond", 8f));
                CreateTrigger<ChaseTrigger>("E_Chase", new Vector3(0f, 1f, 8f), new Vector3(6f, 2f, 4f), t => SetFloat(t, "stressBurst", 18f));
            }
            else if (sceneName == "Central_Library")
            {
                CreateInteractable<TerminalAccessPoint>("LibraryConsole", PrimitiveType.Cube, new Vector3(0f, 1.2f, 2f), t =>
                {
                    SetString(t, "prompt", "Mo terminal");
                    SetString(t, "terminalLabel", "CENTRAL::ARCHIVE");
                    SetString(t, "bootMessage", "Old compile ritual loaded.\nType javac codex.java to open the sealed drawer.");
                    SetBool(t, "clearHistoryOnOpen", true);
                });
                CreateTrigger<StressZone>("LibraryStacks", new Vector3(0f, 1f, 7f), new Vector3(6f, 2f, 6f), t => SetFloat(t, "stressPerSecond", 6f));
            }
            else if (sceneName == "C_Maze")
            {
                CreateInteractable<TerminalAccessPoint>("LectureConsole", PrimitiveType.Cube, new Vector3(0f, 1.2f, 3f), t =>
                {
                    SetString(t, "prompt", "Mo terminal");
                    SetString(t, "terminalLabel", "C_HALL::CACHE");
                    SetString(t, "bootMessage", "The lecture cache is corrupted.\nType grep 2012 cache.log to pull the hidden comment.");
                    SetBool(t, "clearHistoryOnOpen", true);
                });
                CreateTrigger<StressZone>("CMazeNoise", new Vector3(0f, 1f, 7f), new Vector3(6f, 2f, 8f), t => SetFloat(t, "stressPerSecond", 8.5f));
                CreateTrigger<ChaseTrigger>("C_Chase", new Vector3(0f, 1f, 5f), new Vector3(6f, 2f, 4f), t => SetFloat(t, "stressBurst", 16f));
            }
            else if (sceneName == "E_Floor13")
            {
                CreateInteractable<TerminalAccessPoint>("Floor13Console", PrimitiveType.Cube, new Vector3(0f, 1.2f, 1f), t =>
                {
                    SetString(t, "prompt", "Mo terminal");
                    SetString(t, "terminalLabel", "FLOOR13::REALITY");
                    SetString(t, "bootMessage", "The floor is compiling itself.\nType trace layer-13 to resolve the path to the root server.");
                    SetBool(t, "clearHistoryOnOpen", true);
                });
                CreateTrigger<StressZone>("Floor13Field", new Vector3(0f, 1f, 7f), new Vector3(7f, 2f, 10f), t => SetFloat(t, "stressPerSecond", 9f));
                CreateTrigger<ChaseTrigger>("Floor13Chase", new Vector3(0f, 1f, 5f), new Vector3(6f, 2f, 4f), t => SetFloat(t, "stressBurst", 20f));
            }

            if (sceneName == "E_Main" || sceneName == "C_Maze" || sceneName == "E_Floor13")
            {
                var fragment = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                fragment.name = $"CompilerFragment_{sceneName}";
                fragment.transform.position = new Vector3(0f, 1f, 10f);
                fragment.GetComponent<MeshRenderer>().sharedMaterial = mats["Accent"];
                fragment.AddComponent<CompilerFragmentAgent>();
            }
            EditorSceneManager.SaveScene(scene, $"{Scenes}/{sceneName}.unity");
        }

        private static void CreateFinalScene(string sceneName, GameObject playerPrefab, Dictionary<string, Material> mats)
        {
            var scene = CreatePlayableScene(sceneName, playerPrefab);
            CreatePrimitive(PrimitiveType.Cube, "Floor", new Vector3(0f, 0f, 0f), new Vector3(10f, 0.2f, 20f), mats["Concrete"]);
            CreatePrimitive(PrimitiveType.Cube, "ServerRackL", new Vector3(-2f, 1.5f, 0f), new Vector3(1f, 3f, 8f), mats["Accent"]);
            CreatePrimitive(PrimitiveType.Cube, "ServerRackR", new Vector3(2f, 1.5f, 0f), new Vector3(1f, 3f, 8f), mats["Accent"]);
            CreateInteractable<EndingTrigger>("DeleteChoice", PrimitiveType.Cube, new Vector3(-3f, 1f, 8f), t => SetString(t, "endingId", "ending.delete"));
            CreateInteractable<EndingTrigger>("MergeChoice", PrimitiveType.Cube, new Vector3(3f, 1f, 8f), t => SetString(t, "endingId", "ending.merge"));
            CreateTrigger<CheckpointTrigger>("Checkpoint", new Vector3(0f, 1f, -8f), new Vector3(4f, 2f, 4f), t => SetString(t, "checkpointId", "Default"));
            CreateInteractable<TerminalAccessPoint>("RootTerminal", PrimitiveType.Cube, new Vector3(0f, 1.2f, 6f), t =>
            {
                SetString(t, "prompt", "Mo terminal");
                SetString(t, "terminalLabel", "ROOT::COMPILER");
                SetString(t, "bootMessage", "Root access granted.\nType purge compiler to delete it.\nType merge compiler to become part of tang 13.");
                SetBool(t, "clearHistoryOnOpen", true);
            });
            CreateTrigger<StressZone>("ServerCoreField", new Vector3(0f, 1f, 6f), new Vector3(7f, 2f, 8f), t => SetFloat(t, "stressPerSecond", 10f));
            EditorSceneManager.SaveScene(scene, $"{Scenes}/{sceneName}.unity");
        }

        private static void CreateEndingScene(string sceneName, Color color)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientLight = color;
            var cameraObject = new GameObject("EndingCamera", typeof(Camera), typeof(AudioListener));
            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = color * 0.8f;

            var canvas = new GameObject("EndingCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvasComponent = canvas.GetComponent<Canvas>();
            canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            CreatePanel(canvas.transform, "EndingBackdrop", new Vector2(1920f, 1080f), Vector2.zero, new Color(color.r, color.g, color.b, 0.9f));
            var card = CreatePanel(canvas.transform, "EndingCard", new Vector2(700f, 420f), Vector2.zero, new Color(0.04f, 0.06f, 0.1f, 0.92f));
            var title = sceneName == "Ending_Good" ? "ENDING :: DELETE" : "ENDING :: MERGE";
            var body = sceneName == "Ending_Good"
                ? "Ban xoa The Compiler khoi server goc.\nCampus tro lai im lang, nhung mot phan ky uc cua ban da bien mat."
                : "Ban hop nhat voi The Compiler de giu lai du lieu.\nTang 13 tiep tuc ton tai, va ten ban duoc bien dich vao no.";
            CreateText(card.transform, "EndingTitle", title, 34, TextAnchor.UpperCenter, new Vector2(500f, 40f), new Vector2(0f, -56f), new Color(0.88f, 0.96f, 1f), FontStyle.Bold, new Vector2(0.5f, 1f));
            CreateText(card.transform, "EndingBody", body, 22, TextAnchor.MiddleCenter, new Vector2(560f, 140f), new Vector2(0f, -164f), new Color(0.82f, 0.88f, 0.94f), FontStyle.Normal, new Vector2(0.5f, 1f));
            var returnButton = CreateButton(card.transform, "ReturnButton", "Return To Menu", new Vector2(280f, 52f), new Vector2(0f, 118f), new Color(0.1f, 0.3f, 0.6f, 0.96f));

            var controller = canvas.AddComponent<MainMenuController>();
            SetRef(controller, "returnToMenuButton", returnButton);

            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            }

            EditorSceneManager.SaveScene(scene, $"{Scenes}/{sceneName}.unity");
        }

        private static Scene CreatePlayableScene(string sceneName, GameObject playerPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientLight = new Color(0.05f, 0.07f, 0.1f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.03f, 0.05f, 0.07f);
            var light = new GameObject("MoonLight").AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.color = new Color(0.45f, 0.62f, 0.95f);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            instance.transform.position = new Vector3(0f, 1f, -10f);
            CreateSpawnPoint("Default", new Vector3(0f, 1f, -10f));
            CreateHud(instance);
            return scene;
        }

        private static void CreateHud(GameObject player)
        {
            var canvas = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvasComponent = canvas.GetComponent<Canvas>();
            canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            var interactionSystem = player == null ? null : player.GetComponent<InteractionSystem>();
            var chapterLabel = CreateText(canvas.transform, "ChapterLabel", "PROJECT 404", 26, TextAnchor.UpperLeft, new Vector2(220f, 30f), new Vector2(130f, -30f), Color.white, FontStyle.Bold);
            var objectiveLabel = CreateText(canvas.transform, "ObjectiveLabel", "Objective pending...", 18, TextAnchor.UpperLeft, new Vector2(360f, 52f), new Vector2(200f, -66f), new Color(0.82f, 0.88f, 0.96f));
            var interactionLabel = CreateText(canvas.transform, "InteractionLabel", string.Empty, 20, TextAnchor.MiddleCenter, new Vector2(520f, 30f), new Vector2(0f, 38f), new Color(0.95f, 0.98f, 1f), FontStyle.Bold, new Vector2(0.5f, 0f));
            CreateText(canvas.transform, "ControlsLabel", "Tab Terminal   F Flashlight   Shift Sprint   Ctrl Crouch", 16, TextAnchor.UpperRight, new Vector2(440f, 26f), new Vector2(-240f, -28f), new Color(0.67f, 0.74f, 0.82f), FontStyle.Normal, new Vector2(1f, 1f));
            var mentalSlider = CreateSlider(canvas.transform, "MentalSlider", new Vector2(250f, 20f), new Vector2(0f, -24f));

            var hudController = canvas.AddComponent<SimpleHudController>();
            SetRef(hudController, "chapterLabel", chapterLabel);
            SetRef(hudController, "objectiveLabel", objectiveLabel);
            SetRef(hudController, "interactionLabel", interactionLabel);
            SetRef(hudController, "mentalSlider", mentalSlider);
            SetRef(hudController, "interactionSystem", interactionSystem);

            var terminalPanel = CreatePanel(canvas.transform, "TerminalPanel", new Vector2(760f, 430f), Vector2.zero, new Color(0.03f, 0.05f, 0.08f, 0.96f));
            var group = terminalPanel.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;

            var terminalTitle = CreateText(terminalPanel.transform, "TerminalTitle", "SYSTEM", 28, TextAnchor.UpperLeft, new Vector2(360f, 28f), new Vector2(-160f, -28f), new Color(0.78f, 0.94f, 1f), FontStyle.Bold, new Vector2(0f, 1f));
            var historyPanel = CreatePanel(terminalPanel.transform, "HistoryPanel", new Vector2(700f, 270f), new Vector2(0f, -18f), new Color(0.06f, 0.08f, 0.11f, 0.92f));
            var historyText = CreateText(historyPanel.transform, "HistoryText", "Type help to inspect available commands.", 18, TextAnchor.UpperLeft, new Vector2(650f, 220f), new Vector2(0f, 0f), new Color(0.82f, 0.92f, 1f));
            historyText.horizontalOverflow = HorizontalWrapMode.Wrap;
            historyText.verticalOverflow = VerticalWrapMode.Overflow;
            var inputField = CreateInputField(terminalPanel.transform, "CommandInput", new Vector2(700f, 38f), new Vector2(0f, 150f));
            var hintLabel = CreateText(terminalPanel.transform, "HintLabel", "Enter command and press Enter. Tab closes the terminal.", 14, TextAnchor.MiddleLeft, new Vector2(700f, 18f), new Vector2(0f, 110f), new Color(0.62f, 0.74f, 0.84f));

            var terminalUi = terminalPanel.AddComponent<PhoneTerminalUiController>();
            SetRef(terminalUi, "rootGroup", group);
            SetRef(terminalUi, "titleLabel", terminalTitle);
            SetRef(terminalUi, "historyLabel", historyText);
            SetRef(terminalUi, "inputField", inputField);
            SetRef(terminalUi, "hintLabel", hintLabel);

            var pauseOverlay = CreatePanel(canvas.transform, "PauseOverlay", new Vector2(1920f, 1080f), Vector2.zero, new Color(0.01f, 0.03f, 0.06f, 0.78f));
            var pauseGroup = pauseOverlay.AddComponent<CanvasGroup>();
            pauseGroup.alpha = 0f;
            pauseGroup.interactable = false;
            pauseGroup.blocksRaycasts = false;

            var pauseCard = CreatePanel(pauseOverlay.transform, "PauseCard", new Vector2(820f, 560f), Vector2.zero, new Color(0.05f, 0.08f, 0.12f, 0.95f));
            CreateText(pauseCard.transform, "PauseTitle", "PAUSED", 34, TextAnchor.UpperCenter, new Vector2(320f, 40f), new Vector2(0f, -52f), new Color(0.86f, 0.96f, 1f), FontStyle.Bold, new Vector2(0.5f, 1f));
            var pauseStatus = CreateText(pauseCard.transform, "PauseStatus", "Paused. Adjust settings or save your progress.", 18, TextAnchor.MiddleCenter, new Vector2(520f, 48f), new Vector2(0f, -112f), new Color(0.72f, 0.82f, 0.9f), FontStyle.Normal, new Vector2(0.5f, 1f));
            var resumeButton = CreateButton(pauseCard.transform, "ResumeButton", "Resume", new Vector2(240f, 48f), new Vector2(0f, 160f), new Color(0.1f, 0.34f, 0.68f, 0.96f));
            var saveButton = CreateButton(pauseCard.transform, "SaveButton", "Save And Resume", new Vector2(240f, 48f), new Vector2(0f, 218f), new Color(0.12f, 0.44f, 0.56f, 0.96f));
            var menuButton = CreateButton(pauseCard.transform, "MenuButton", "Return To Menu", new Vector2(240f, 48f), new Vector2(0f, 276f), new Color(0.22f, 0.16f, 0.2f, 0.96f));

            CreateText(pauseCard.transform, "PauseMasterLabel", "Master Volume", 18, TextAnchor.MiddleLeft, new Vector2(220f, 24f), new Vector2(-124f, -214f), new Color(0.78f, 0.86f, 0.94f));
            var pauseMasterSlider = CreateSlider(pauseCard.transform, "PauseMasterSlider", new Vector2(320f, 24f), new Vector2(56f, -214f));
            CreateText(pauseCard.transform, "PauseMouseLabel", "Mouse Sensitivity", 18, TextAnchor.MiddleLeft, new Vector2(220f, 24f), new Vector2(-102f, -274f), new Color(0.78f, 0.86f, 0.94f));
            var pauseMouseSlider = CreateSlider(pauseCard.transform, "PauseMouseSlider", new Vector2(320f, 24f), new Vector2(56f, -274f));
            var subtitlesToggle = CreateToggle(pauseCard.transform, "PauseSubtitlesToggle", "Enable subtitles", new Vector2(320f, 30f), new Vector2(0f, -334f));

            var pauseMenu = pauseOverlay.AddComponent<PauseMenuController>();
            SetRef(pauseMenu, "rootGroup", pauseGroup);
            SetRef(pauseMenu, "resumeButton", resumeButton);
            SetRef(pauseMenu, "saveButton", saveButton);
            SetRef(pauseMenu, "menuButton", menuButton);
            SetRef(pauseMenu, "masterVolumeSlider", pauseMasterSlider);
            SetRef(pauseMenu, "mouseSensitivitySlider", pauseMouseSlider);
            SetRef(pauseMenu, "subtitlesToggle", subtitlesToggle);
            SetRef(pauseMenu, "statusLabel", pauseStatus);

            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            }
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 size, Vector2 anchoredPosition, Color color)
        {
            var panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
            panel.GetComponent<Image>().color = color;
            return panel;
        }

        private static Text CreateText(Transform parent, string name, string content, int fontSize, TextAnchor anchor, Vector2 size, Vector2 anchoredPosition, Color color, FontStyle fontStyle = FontStyle.Normal, Vector2? anchors = null)
        {
            var textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);
            var rect = textObject.GetComponent<RectTransform>();
            var actualAnchors = anchors ?? new Vector2(0f, 1f);
            rect.anchorMin = actualAnchors;
            rect.anchorMax = actualAnchors;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            var text = textObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = content;
            text.fontSize = fontSize;
            text.fontStyle = fontStyle;
            text.alignment = anchor;
            text.color = color;
            text.supportRichText = false;
            return text;
        }

        private static Slider CreateSlider(Transform parent, string name, Vector2 size, Vector2 anchoredPosition)
        {
            var root = CreatePanel(parent, name, size, anchoredPosition, new Color(0.08f, 0.12f, 0.18f, 0.92f));
            var slider = root.AddComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 100f;
            slider.value = 100f;

            var fillArea = new GameObject("FillArea", typeof(RectTransform));
            fillArea.transform.SetParent(root.transform, false);
            var fillAreaRect = fillArea.GetComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.offsetMin = new Vector2(4f, 4f);
            fillAreaRect.offsetMax = new Vector2(-4f, -4f);

            var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(fillArea.transform, false);
            var fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            var fillImage = fill.GetComponent<Image>();
            fillImage.color = new Color(0.24f, 0.82f, 0.98f, 0.96f);

            slider.fillRect = fillRect;
            slider.targetGraphic = fillImage;
            return slider;
        }

        private static InputField CreateInputField(Transform parent, string name, Vector2 size, Vector2 anchoredPosition)
        {
            var root = CreatePanel(parent, name, size, anchoredPosition, new Color(0.08f, 0.12f, 0.16f, 0.96f));
            var inputField = root.AddComponent<InputField>();

            var text = CreateText(root.transform, "Text", string.Empty, 18, TextAnchor.MiddleLeft, new Vector2(size.x - 28f, size.y), new Vector2(0f, 0f), new Color(0.9f, 0.96f, 1f), FontStyle.Normal, new Vector2(0.5f, 0.5f));
            var placeholder = CreateText(root.transform, "Placeholder", "type command...", 18, TextAnchor.MiddleLeft, new Vector2(size.x - 28f, size.y), new Vector2(0f, 0f), new Color(0.45f, 0.56f, 0.64f), FontStyle.Italic, new Vector2(0.5f, 0.5f));
            inputField.textComponent = text;
            inputField.placeholder = placeholder;
            inputField.lineType = InputField.LineType.SingleLine;
            inputField.characterLimit = 64;
            return inputField;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 size, Vector2 anchoredPosition, Color color)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            root.transform.SetParent(parent, false);
            var rect = root.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            var image = root.GetComponent<Image>();
            image.color = color;

            CreateText(root.transform, "Label", label, 20, TextAnchor.MiddleCenter, size, Vector2.zero, Color.white, FontStyle.Bold, new Vector2(0.5f, 0.5f));
            return root.GetComponent<Button>();
        }

        private static Toggle CreateToggle(Transform parent, string name, string label, Vector2 size, Vector2 anchoredPosition)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Toggle));
            root.transform.SetParent(parent, false);
            var rect = root.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            var background = new GameObject("Background", typeof(RectTransform), typeof(Image));
            background.transform.SetParent(root.transform, false);
            var backgroundRect = background.GetComponent<RectTransform>();
            backgroundRect.anchorMin = new Vector2(0f, 0.5f);
            backgroundRect.anchorMax = new Vector2(0f, 0.5f);
            backgroundRect.anchoredPosition = new Vector2(14f, 0f);
            backgroundRect.sizeDelta = new Vector2(22f, 22f);
            var backgroundImage = background.GetComponent<Image>();
            backgroundImage.color = new Color(0.1f, 0.15f, 0.22f, 0.96f);

            var checkmark = new GameObject("Checkmark", typeof(RectTransform), typeof(Image));
            checkmark.transform.SetParent(background.transform, false);
            var checkRect = checkmark.GetComponent<RectTransform>();
            checkRect.anchorMin = new Vector2(0.5f, 0.5f);
            checkRect.anchorMax = new Vector2(0.5f, 0.5f);
            checkRect.anchoredPosition = Vector2.zero;
            checkRect.sizeDelta = new Vector2(14f, 14f);
            var checkImage = checkmark.GetComponent<Image>();
            checkImage.color = new Color(0.26f, 0.84f, 0.98f, 0.96f);

            CreateText(root.transform, "Label", label, 18, TextAnchor.MiddleLeft, new Vector2(size.x - 44f, size.y), new Vector2(26f, 0f), new Color(0.82f, 0.9f, 0.96f), FontStyle.Normal, new Vector2(0.5f, 0.5f));

            var toggle = root.GetComponent<Toggle>();
            toggle.targetGraphic = backgroundImage;
            toggle.graphic = checkImage;
            toggle.isOn = true;
            return toggle;
        }

        private static void CreatePortal(string targetChapterId, Vector3 position, string prompt, string requiredObjectiveId = "")
        {
            CreateInteractable<ChapterExitTrigger>("Portal", PrimitiveType.Cube, position, t =>
            {
                SetString(t, "targetChapterId", targetChapterId);
                SetString(t, "prompt", prompt);
                SetString(t, "requiredObjectiveId", requiredObjectiveId);
            });
        }

        private static void CreateSpawnPoint(string id, Vector3 position)
        {
            var go = new GameObject("Spawn_" + id);
            go.transform.position = position;
            var spawn = go.AddComponent<SceneSpawnPoint>();
            SetString(spawn, "spawnPointId", id);
        }

        private static void CreateTrigger<T>(string name, Vector3 position, Vector3 size, System.Action<T> configure) where T : Component
        {
            var go = new GameObject(name);
            go.transform.position = position;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = size;
            configure(go.AddComponent<T>());
        }

        private static void CreateInteractable<T>(string name, PrimitiveType primitive, Vector3 position, System.Action<T> configure) where T : Component
        {
            var go = GameObject.CreatePrimitive(primitive);
            go.name = name;
            go.transform.position = position;
            configure(go.AddComponent<T>());
        }

        private static void CreatePrimitive(PrimitiveType primitive, string name, Vector3 position, Vector3 scale, Material material)
        {
            var go = GameObject.CreatePrimitive(primitive);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }
        }

        private static GameDatabase CreateEnhancedDatabase()
        {
            var objB = CreateObjectiveDefinition("obj.chapter.b_storage", "Khoi chay Soul_Link.exe", "Khoi phuc file trong kho cu toa B de mo loi nhan tu he thong.");
            var objCampus = CreateObjectiveDefinition("obj.chapter.campus_exterior", "Bang qua campus dem", "Di den toa E truoc khi The Compiler khoa lai duong di.");
            var objE = CreateObjectiveDefinition("obj.chapter.e_main", "Ghi de khoa thang may E", "Dung terminal de mo route den tang 13.");
            var objLibrary = CreateObjectiveDefinition("obj.chapter.central_library", "Bien dich cuon giay code", "Giai puzzle Java/C++ de mo ngan sach bi phong an.");
            var objC = CreateObjectiveDefinition("obj.chapter.c_maze", "Truy vet log 2012", "Tim comment bi xoa trong me cung toa C.");
            var objFloor13 = CreateObjectiveDefinition("obj.chapter.e_floor13", "Giai ma tang 13", "Mo ban do thuc tai de tim duong den server goc.");
            var objA = CreateObjectiveDefinition("obj.chapter.a_serverroom", "Quyet dinh so phan The Compiler", "Dung terminal root de xoa hoac hop nhat voi thuc the.");

            var chB = CreateEnhancedChapter("chapter.b_storage", "Kho Toa B", "Ban tim thay Soul_Link.exe trong dem chay deadline.", "B_Storage", "chapter.campus_exterior", objB);
            var chCampus = CreateEnhancedChapter("chapter.campus_exterior", "Campus Dem", "Campus UIT mu suong, toa E goi ten ban giua nua dem.", "Campus_Exterior", "chapter.e_main", objCampus);
            var chE = CreateEnhancedChapter("chapter.e_main", "Toa E", "So 13 xuat hien tren bang thang may du toa nha chi co 12 tang.", "E_Main", "chapter.central_library", objE);
            var chLibrary = CreateEnhancedChapter("chapter.central_library", "Thu Vien Central", "Cuon giay code co xua duoc giau sau cac ngan sach toi.", "Central_Library", "chapter.c_maze", objLibrary);
            var chC = CreateEnhancedChapter("chapter.c_maze", "Me Cung Toa C", "Nhung bai giang ve giai ma linh hon vang len tu cac phong trong.", "C_Maze", "chapter.e_floor13", objC);
            var chFloor13 = CreateEnhancedChapter("chapter.e_floor13", "Tang 13", "Khong gian bi keo dai vo han, day ban may tu go code trong bong toi.", "E_Floor13", "chapter.a_serverroom", objFloor13);
            var chA = CreateEnhancedChapter("chapter.a_serverroom", "Server Room Toa A", "Noi The Compiler cang giu linh hon cua nhung sinh vien xuat sac nhat.", "A_ServerRoom", string.Empty, objA);

            var lore2012 = CreateLoreDefinition("lore.2012", "Ho So 2012", "Mot nhom sinh vien tung bien mat trong dem bao ve do an. Ho so tren web truong bi xoa sach nhu chua tung ton tai.", chB.DefinitionId);
            var loreCompiler = CreateLoreDefinition("lore.compiler", "The Compiler", "Thuc the duoc tao ra tu nhung mon no va nhung khoa luan do dang qua nhieu the he.", chE.DefinitionId);
            var loreLibrary = CreateLoreDefinition("lore.library", "Cuon Giay Code", "Java va C++ tro thanh nghi thuc de mo khoa ky uc, khong con la bai tap tren lop nua.", chLibrary.DefinitionId);
            var loreFloor13 = CreateLoreDefinition("lore.floor13", "Tang 13 La That", "Tang 13 khong nam trong ban ve. No la mot lop thuc tai duoc bien dich tu nhung ky uc chua chet.", chFloor13.DefinitionId);

            var puzzleB = CreatePuzzleDefinition("puzzle.b_storage", "Soul Link Recovery", "Phuc hoi file la trong kho cu.", new[] { "cmd.scan" }, objB.DefinitionId, lore2012.DefinitionId, "Soul_Link.exe da duoc khoi phuc. Tin nhan moi: 'Tim toi o tang 13 toa E...'.", "Archive van bi nhieu, tieng quat server re re hon.");
            var puzzleE = CreatePuzzleDefinition("puzzle.e_main", "Elevator Override", "Ghi de khoa thang may toa E.", new[] { "cmd.override" }, objE.DefinitionId, loreCompiler.DefinitionId, "Route 13 duoc mo. Bang thang may nhay len con so khong ton tai.", "Thang may tu choi. Den hanh lang chop tat.");
            var puzzleLibrary = CreatePuzzleDefinition("puzzle.central_library", "Ancient Compile Ritual", "Bien dich cuon giay code co xua.", new[] { "cmd.javac" }, objLibrary.DefinitionId, loreLibrary.DefinitionId, "Ngan sach bi mat mo ra, de lo nghi thuc giai ma linh hon.", "Compiler bao loi. Cuon giay rung len trong tay ban.");
            var puzzleC = CreatePuzzleDefinition("puzzle.c_maze", "Lecture Trace", "Truy vet log bi xoa trong cache bai giang.", new[] { "cmd.grep" }, objC.DefinitionId, lore2012.DefinitionId, "Ban tim thay comment an: DUNG DE COMPILER BIEN DICH LINH HON.", "Cache tan thanh noise.");
            var puzzleFloor13 = CreatePuzzleDefinition("puzzle.e_floor13", "Reality Trace", "Giai ma lop thuc tai cua tang 13.", new[] { "cmd.trace" }, objFloor13.DefinitionId, loreFloor13.DefinitionId, "Tang 13 bi lat nguoc. Loi xuong server room toa A da mo.", "Thuc tai bi vo manh, RAM tam tri sut giam.");

            var cmdHelp = CreateCommandDefinition("cmd.help", "help", new[] { "?" }, "Hien thi cac lenh shell dang con song.", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Available commands:\nhelp\nscan\noverride\njavac\ngrep\ntrace\npurge\nmerge", "No help available.");
            var cmdScan = CreateCommandDefinition("cmd.scan", "scan", new[] { "recover", "decode" }, "Quet va khoi phuc du lieu bi xoa.", objB.DefinitionId, puzzleB.DefinitionId, objB.DefinitionId, lore2012.DefinitionId, string.Empty, "Archive mounted.", "Archive denied.");
            var cmdOverride = CreateCommandDefinition("cmd.override", "override", new[] { "elevator" }, "Ghi de route den tang 13.", objE.DefinitionId, puzzleE.DefinitionId, objE.DefinitionId, loreCompiler.DefinitionId, string.Empty, "Route overwritten.", "Override denied.");
            var cmdJavac = CreateCommandDefinition("cmd.javac", "javac", new[] { "compile" }, "Bien dich archive code.", objLibrary.DefinitionId, puzzleLibrary.DefinitionId, objLibrary.DefinitionId, loreLibrary.DefinitionId, string.Empty, "Archive compiled.", "Compilation failed.");
            var cmdGrep = CreateCommandDefinition("cmd.grep", "grep", new[] { "trace-log" }, "Loc comment 2012 trong cache.", objC.DefinitionId, puzzleC.DefinitionId, objC.DefinitionId, lore2012.DefinitionId, string.Empty, "Ghost log found.", "No matching log.");
            var cmdTrace = CreateCommandDefinition("cmd.trace", "trace", new[] { "unfold" }, "Mo ban do thuc tai cua tang 13.", objFloor13.DefinitionId, puzzleFloor13.DefinitionId, objFloor13.DefinitionId, loreFloor13.DefinitionId, string.Empty, "Reality trace complete.", "Reality trace failed.");
            var cmdPurge = CreateCommandDefinition("cmd.purge", "purge", new[] { "delete", "rm" }, "Xoa The Compiler khoi server goc.", objA.DefinitionId, string.Empty, string.Empty, string.Empty, "ending.delete", "sudo rm -rf /compiler/root --force", "Purge failed.");
            var cmdMerge = CreateCommandDefinition("cmd.merge", "merge", new[] { "sync", "join" }, "Hop nhat voi The Compiler.", objA.DefinitionId, string.Empty, string.Empty, string.Empty, "ending.merge", "Neural merge acknowledged.", "Merge failed.");

            var endingGood = CreateEndingDefinition("ending.delete", "Delete The Compiler", "Ban xoa The Compiler va mat mot phan ky uc cua minh.", "Ending_Good", new[] { objA.DefinitionId });
            var endingBad = CreateEndingDefinition("ending.merge", "Merge With The Compiler", "Ban tro thanh mot phan cua tang 13 de giu lai du lieu.", "Ending_Bad", new[] { objA.DefinitionId });

            var database = LoadOrCreate<GameDatabase>($"{Definitions}/GameDatabase.asset");
            SetObjects(database, "chapters", chB, chCampus, chE, chLibrary, chC, chFloor13, chA);
            SetObjects(database, "puzzles", puzzleB, puzzleE, puzzleLibrary, puzzleC, puzzleFloor13);
            SetObjects(database, "terminalCommands", cmdHelp, cmdScan, cmdOverride, cmdJavac, cmdGrep, cmdTrace, cmdPurge, cmdMerge);
            SetObjects(database, "encounters");
            SetObjects(database, "loreEntries", lore2012, loreCompiler, loreLibrary, loreFloor13);
            SetObjects(database, "endings", endingGood, endingBad);
            EditorUtility.SetDirty(database);
            return database;
        }

        private static ObjectiveDefinition CreateObjectiveDefinition(string id, string title, string description)
        {
            var asset = LoadOrCreate<ObjectiveDefinition>($"{ObjectiveDefinitions}/{id}.asset");
            SetString(asset, "definitionId", id);
            SetString(asset, "title", title);
            SetString(asset, "description", description);
            SetBool(asset, "autoActivate", true);
            return asset;
        }

        private static ChapterDefinition CreateEnhancedChapter(string id, string title, string synopsis, string sceneName, string nextChapterId, params ObjectiveDefinition[] objectives)
        {
            var asset = LoadOrCreate<ChapterDefinition>($"{ChapterDefinitions}/{id}.asset");
            SetString(asset, "definitionId", id);
            SetString(asset, "chapterName", title);
            SetString(asset, "synopsis", synopsis);
            SetString(asset, "sceneName", sceneName);
            SetString(asset, "nextChapterId", nextChapterId);
            SetObjects(asset, "objectives", objectives);
            return asset;
        }

        private static PuzzleDefinition CreatePuzzleDefinition(string id, string title, string prompt, string[] acceptedCommandIds, string completionObjectiveId, string successLoreId, string successResponse, string failureResponse)
        {
            var asset = LoadOrCreate<PuzzleDefinition>($"{PuzzleDefinitions}/{id}.asset");
            SetString(asset, "definitionId", id);
            SetString(asset, "title", title);
            SetString(asset, "prompt", prompt);
            SetStringArray(asset, "acceptedCommandIds", acceptedCommandIds);
            SetString(asset, "completionObjectiveId", completionObjectiveId);
            SetString(asset, "successLoreId", successLoreId);
            SetString(asset, "successResponse", successResponse);
            SetString(asset, "failureResponse", failureResponse);
            SetFloat(asset, "failureMentalPenalty", 8f);
            SetInt(asset, "maxAttempts", 3);
            SetBool(asset, "availableAtStart", true);
            return asset;
        }

        private static TerminalCommandDefinition CreateCommandDefinition(string id, string commandText, string[] aliases, string description, string requiredObjectiveId, string targetPuzzleId, string completesObjectiveId, string revealsLoreId, string triggerEndingId, string successResponse, string failureResponse)
        {
            var asset = LoadOrCreate<TerminalCommandDefinition>($"{CommandDefinitions}/{id}.asset");
            SetString(asset, "definitionId", id);
            SetString(asset, "commandText", commandText);
            SetStringArray(asset, "aliases", aliases);
            SetString(asset, "description", description);
            SetString(asset, "requiredObjectiveId", requiredObjectiveId);
            SetString(asset, "targetPuzzleId", targetPuzzleId);
            SetString(asset, "completesObjectiveId", completesObjectiveId);
            SetString(asset, "revealsLoreId", revealsLoreId);
            SetString(asset, "triggerEndingId", triggerEndingId);
            SetString(asset, "successResponse", successResponse);
            SetString(asset, "failureResponse", failureResponse);
            return asset;
        }

        private static LoreEntryDefinition CreateLoreDefinition(string id, string title, string body, string chapterId)
        {
            var asset = LoadOrCreate<LoreEntryDefinition>($"{LoreDefinitions}/{id}.asset");
            SetString(asset, "definitionId", id);
            SetString(asset, "title", title);
            SetString(asset, "body", body);
            SetString(asset, "chapterId", chapterId);
            return asset;
        }

        private static EndingConditionDefinition CreateEndingDefinition(string id, string title, string description, string resultScene, string[] requiredCompletedObjectiveIds)
        {
            var asset = LoadOrCreate<EndingConditionDefinition>($"{EndingDefinitions}/{id}.asset");
            SetString(asset, "definitionId", id);
            SetString(asset, "title", title);
            SetString(asset, "description", description);
            SetString(asset, "resultSceneName", resultScene);
            SetStringArray(asset, "requiredCompletedObjectiveIds", requiredCompletedObjectiveIds);
            return asset;
        }

        private static Material CreateMaterial(
            string path,
            string texturePath,
            ProceduralTexturePattern pattern,
            Color primaryColor,
            Color secondaryColor,
            Color accentColor,
            Vector2 tiling,
            float smoothness,
            float metallic = 0f,
            bool transparent = false,
            Color? emissionColor = null)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }

            var texture = CreatePatternTexture(texturePath, pattern, primaryColor, secondaryColor, accentColor);
            material.SetColor("_BaseColor", primaryColor);
            material.SetTexture("_BaseMap", texture);
            material.SetTextureScale("_BaseMap", tiling);
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_Metallic", metallic);
            ConfigureMaterialSurface(material, transparent, emissionColor);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Texture2D CreatePatternTexture(string path, ProceduralTexturePattern pattern, Color primaryColor, Color secondaryColor, Color accentColor)
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null)
            {
                texture = new Texture2D(128, 128, TextureFormat.RGBA32, false)
                {
                    name = System.IO.Path.GetFileNameWithoutExtension(path),
                    wrapMode = TextureWrapMode.Repeat,
                    filterMode = FilterMode.Bilinear
                };
                AssetDatabase.CreateAsset(texture, path);
            }

            var width = texture.width;
            var height = texture.height;
            var pixels = new Color[width * height];
            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    var u = x / (float)(width - 1);
                    var v = y / (float)(height - 1);
                    pixels[y * width + x] = SamplePattern(pattern, u, v, primaryColor, secondaryColor, accentColor);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply(false, false);
            EditorUtility.SetDirty(texture);
            return texture;
        }

        private static Color SamplePattern(ProceduralTexturePattern pattern, float u, float v, Color primaryColor, Color secondaryColor, Color accentColor)
        {
            var grainA = Mathf.PerlinNoise(u * 7.3f + 0.13f, v * 7.9f + 0.37f);
            var grainB = Mathf.PerlinNoise(u * 15.4f + 1.1f, v * 15.1f + 2.3f);
            var grime = Mathf.PerlinNoise(u * 2.4f + 4.8f, v * 9.2f + 1.7f);
            var stripe = Mathf.Abs(Mathf.Sin((u + v * 0.15f) * Mathf.PI * 10f));
            var panel = Mathf.Abs(Mathf.Sin(u * Mathf.PI * 6f));

            switch (pattern)
            {
                case ProceduralTexturePattern.Asphalt:
                    return Color.Lerp(primaryColor, secondaryColor, grainA * 0.45f + grainB * 0.15f);
                case ProceduralTexturePattern.Concrete:
                    return Color.Lerp(primaryColor, secondaryColor, grainA * 0.4f + grime * 0.2f);
                case ProceduralTexturePattern.Grass:
                    return Color.Lerp(primaryColor, secondaryColor, grainA * 0.55f + stripe * 0.1f);
                case ProceduralTexturePattern.Glass:
                    return Color.Lerp(primaryColor, accentColor, panel * 0.28f + (1f - v) * 0.18f);
                case ProceduralTexturePattern.Roof:
                    return Color.Lerp(primaryColor, secondaryColor, stripe * 0.45f + grainB * 0.1f);
                case ProceduralTexturePattern.Panel:
                    return Color.Lerp(primaryColor, secondaryColor, panel * 0.3f + grainB * 0.08f);
                case ProceduralTexturePattern.Accent:
                    return Color.Lerp(primaryColor, accentColor, stripe * 0.55f + grainA * 0.12f);
                default:
                    return primaryColor;
            }
        }

        private static void ConfigureMaterialSurface(Material material, bool transparent, Color? emissionColor)
        {
            material.SetFloat("_Surface", transparent ? 1f : 0f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_AlphaClip", 0f);
            material.SetOverrideTag("RenderType", transparent ? "Transparent" : "Opaque");
            material.renderQueue = transparent ? (int)UnityEngine.Rendering.RenderQueue.Transparent : -1;
            if (transparent)
            {
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            }
            else
            {
                material.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            }

            if (emissionColor.HasValue)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emissionColor.Value);
            }
            else
            {
                material.DisableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", Color.black);
            }
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parent = System.IO.Path.GetDirectoryName(path)?.Replace("\\", "/");
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
        }

        private static void SetString(Object target, string property, string value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(property).stringValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetBool(Object target, string property, bool value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(property).boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetInt(Object target, string property, int value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(property).intValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFloat(Object target, string property, float value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(property).floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetStringArray(Object target, string property, params string[] values)
        {
            var so = new SerializedObject(target);
            var array = so.FindProperty(property);
            array.arraySize = values == null ? 0 : values.Length;
            if (values != null)
            {
                for (var i = 0; i < values.Length; i++)
                {
                    array.GetArrayElementAtIndex(i).stringValue = values[i];
                }
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetRef(Object target, string property, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(property).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetObjects(Object target, string property, params Object[] values)
        {
            var so = new SerializedObject(target);
            var array = so.FindProperty(property);
            array.arraySize = values.Length;
            for (var i = 0; i < values.Length; i++)
            {
                array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

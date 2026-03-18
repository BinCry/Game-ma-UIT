using System.Collections.Generic;
using Project404.Runtime.Core;
using Project404.Runtime.Data;
using Project404.Runtime.Gameplay;
using Project404.Runtime.Interaction;
using Project404.Runtime.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Project404.Editor
{
    public static class Project404BootstrapGenerator
    {
        private const string Root = "Assets/Project404";
        private const string Scenes = Root + "/Scenes";
        private const string Definitions = Root + "/Data/Definitions";
        private const string Prefabs = Root + "/Prefabs/Characters";
        private const string Materials = Root + "/Art/Materials";
        private const string Profiles = Root + "/Lighting/Profiles";

        [MenuItem("Project404/Generate Blockout")]
        public static void GenerateAll()
        {
            EnsureFolders();
            var mats = CreateMaterials();
            var profile = CreateProfile();
            var player = CreatePlayerPrefab(mats["UITBlue"], mats["Concrete"]);
            var database = CreateDatabase();
            CreateBootstrapScene(database, profile);
            CreateMenuScene();
            CreateCampusScene("B_Storage", player, mats, "chapter.campus_exterior", true);
            CreateCampusScene("Campus_Exterior", player, mats, "chapter.e_main", false);
            CreateHallScene("E_Main", player, mats, "chapter.central_library");
            CreateHallScene("Central_Library", player, mats, "chapter.c_maze");
            CreateHallScene("C_Maze", player, mats, "chapter.e_floor13");
            CreateHallScene("E_Floor13", player, mats, "chapter.a_serverroom");
            CreateFinalScene("A_ServerRoom", player, mats);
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
            EnsureFolder($"{Definitions}/Chapters");
            EnsureFolder($"{Definitions}/Objectives");
            EnsureFolder($"{Definitions}/Endings");
            EnsureFolder(Prefabs);
            EnsureFolder(Materials);
            EnsureFolder(Profiles);
        }

        private static Dictionary<string, Material> CreateMaterials()
        {
            return new Dictionary<string, Material>
            {
                { "Ground", CreateMaterial($"{Materials}/M_Ground.mat", new Color(0.07f, 0.08f, 0.1f)) },
                { "Concrete", CreateMaterial($"{Materials}/M_Concrete.mat", new Color(0.22f, 0.24f, 0.28f)) },
                { "UITBlue", CreateMaterial($"{Materials}/M_UITBlue.mat", new Color(0.08f, 0.34f, 0.74f)) },
                { "Accent", CreateMaterial($"{Materials}/M_Accent.mat", new Color(0.18f, 0.55f, 0.9f)) }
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
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null)
            {
                return prefab;
            }

            var root = new GameObject("P404_Student");
            root.tag = "Player";
            var controller = root.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.32f;

            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.transform.SetParent(root.transform, false);
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.GetComponent<MeshRenderer>().sharedMaterial = bodyMaterial;

            var backpack = GameObject.CreatePrimitive(PrimitiveType.Cube);
            backpack.transform.SetParent(body.transform, false);
            backpack.transform.localPosition = new Vector3(0f, 0f, -0.3f);
            backpack.transform.localScale = new Vector3(0.35f, 0.4f, 0.12f);
            Object.DestroyImmediate(backpack.GetComponent<Collider>());
            backpack.GetComponent<MeshRenderer>().sharedMaterial = backpackMaterial;

            var camRoot = new GameObject("CameraRoot");
            camRoot.transform.SetParent(root.transform, false);
            camRoot.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            var camObj = new GameObject("PlayerCamera");
            camObj.transform.SetParent(camRoot.transform, false);
            var cam = camObj.AddComponent<Camera>();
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

            prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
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
            new GameObject("MenuCamera", typeof(Camera), typeof(AudioListener));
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
            EditorSceneManager.SaveScene(scene, $"{Scenes}/{sceneName}.unity");
        }

        private static void CreateEndingScene(string sceneName, Color color)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientLight = color;
            new GameObject("EndingCamera", typeof(Camera), typeof(AudioListener));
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
            CreateHud();
            return scene;
        }

        private static void CreateHud()
        {
            var canvas = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var sliderObj = new GameObject("MentalSlider", typeof(RectTransform), typeof(Slider), typeof(Image));
            sliderObj.transform.SetParent(canvas.transform, false);
            sliderObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -24f);
            sliderObj.GetComponent<RectTransform>().sizeDelta = new Vector2(240f, 18f);
            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }
        }

        private static void CreatePortal(string targetChapterId, Vector3 position, string prompt)
        {
            CreateInteractable<ChapterExitTrigger>("Portal", PrimitiveType.Cube, position, t =>
            {
                SetString(t, "targetChapterId", targetChapterId);
                SetString(t, "prompt", prompt);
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

        private static Material CreateMaterial(string path, Color color)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }

            material.SetColor("_BaseColor", color);
            EditorUtility.SetDirty(material);
            return material;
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

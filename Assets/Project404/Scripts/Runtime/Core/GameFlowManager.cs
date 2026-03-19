using System.Collections;
using System.Collections.Generic;
using Project404.Runtime.Data;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project404.Runtime.Core
{
    [DisallowMultipleComponent]
    public class GameFlowManager : MonoBehaviour
    {
        public static GameFlowManager Instance { get; private set; }

        [Header("Definitions")]
        [SerializeField] private GameDatabase gameDatabase;
        [SerializeField] private ChapterDefinition startingChapter;
        [SerializeField] private bool loadSaveOnStart = true;
        [SerializeField] private bool bootToMainMenu = true;
        [SerializeField] private string mainMenuSceneName = "MainMenu";
        [SerializeField] private float respawnStability = 65f;

        [Header("Services")]
        [SerializeField] private SceneTransitionService sceneTransitionService;
        [SerializeField] private CheckpointSaveService checkpointSaveService;
        [SerializeField] private GameSettingsService gameSettingsService;
        [SerializeField] private ObjectiveTracker objectiveTracker;
        [SerializeField] private PuzzleSystem puzzleSystem;
        [SerializeField] private LoreArchive loreArchive;
        [SerializeField] private MentalStateSystem mentalStateSystem;
        [SerializeField] private GlitchDirector glitchDirector;
        [SerializeField] private AudioStateController audioStateController;
        [SerializeField] private EnemyDirector enemyDirector;
        [SerializeField] private PhoneTerminalSystem phoneTerminalSystem;

        public event System.Action<bool> PauseStateChanged;

        public GameDatabase Database => gameDatabase;
        public ChapterDefinition CurrentChapter { get; private set; }
        public bool IsPaused { get; private set; }

        private bool isRespawning;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            WireDependencies();
            if (mentalStateSystem != null)
            {
                mentalStateSystem.StabilityDepleted += HandleStabilityDepleted;
            }
        }

        private IEnumerator Start()
        {
            puzzleSystem.RegisterDefinitions(gameDatabase.Puzzles);
            phoneTerminalSystem.Initialize(gameDatabase, objectiveTracker, puzzleSystem, loreArchive);
            glitchDirector.Bind(mentalStateSystem);

            yield return null;

            if (loadSaveOnStart && checkpointSaveService.HasSave())
            {
                checkpointSaveService.LoadOrNull();
            }

            gameSettingsService?.RefreshFromSaveData();

            if (bootToMainMenu)
            {
                LoadMainMenuScene();
                yield break;
            }

            if (HasSaveData())
            {
                ResumeExistingGame();
                yield break;
            }

            StartNewGame();
        }

        public void StartNewGame()
        {
            var preservedSettings = CloneSettings(gameSettingsService == null ? null : gameSettingsService.CurrentSettings);

            SetPaused(false);
            isRespawning = false;
            puzzleSystem.RegisterDefinitions(gameDatabase.Puzzles);
            loreArchive.RestoreState(System.Array.Empty<string>());
            mentalStateSystem.Restore(100f);
            phoneTerminalSystem.Close();
            phoneTerminalSystem.ClearHistory();
            checkpointSaveService.CreateNewSave(startingChapter.DefinitionId);
            checkpointSaveService.CurrentData.settings = preservedSettings;
            gameSettingsService?.RefreshFromSaveData();
            LoadChapter(startingChapter, true, "Default");
        }

        public void LoadChapterById(string chapterId, string spawnPointId = "Default")
        {
            var chapter = gameDatabase.GetChapter(chapterId);
            if (chapter != null)
            {
                LoadChapter(chapter, false, spawnPointId);
            }
        }

        public bool HasSaveData()
        {
            if (!checkpointSaveService.HasSave())
            {
                return !string.IsNullOrWhiteSpace(checkpointSaveService.CurrentData.currentChapterId);
            }

            if (!string.IsNullOrWhiteSpace(checkpointSaveService.CurrentData.currentChapterId))
            {
                return true;
            }

            var saveData = checkpointSaveService.LoadOrNull();
            gameSettingsService?.RefreshFromSaveData();
            return saveData != null && !string.IsNullOrWhiteSpace(saveData.currentChapterId);
        }

        public void ResumeExistingGame()
        {
            SetPaused(false);
            phoneTerminalSystem.Close();
            phoneTerminalSystem.ClearHistory();

            var saveData = checkpointSaveService.CurrentData;
            if (string.IsNullOrWhiteSpace(saveData.currentChapterId) && checkpointSaveService.HasSave())
            {
                saveData = checkpointSaveService.LoadOrNull();
            }

            gameSettingsService?.RefreshFromSaveData();

            if (saveData == null || string.IsNullOrWhiteSpace(saveData.currentChapterId))
            {
                StartNewGame();
                return;
            }

            RestoreFromSave(saveData);
        }

        public void LoadMainMenuScene()
        {
            SetPaused(false);
            phoneTerminalSystem?.Close();
            audioStateController?.SetState(AudioStateController.MixState.Calm);
            enemyDirector?.StandDownAll();
            CurrentChapter = null;
            sceneTransitionService.LoadScene(mainMenuSceneName, "Default");
        }

        public void SetPaused(bool paused)
        {
            if (paused && (CurrentChapter == null || SceneManager.GetActiveScene().name == mainMenuSceneName))
            {
                return;
            }

            if (IsPaused == paused)
            {
                return;
            }

            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            PauseStateChanged?.Invoke(IsPaused);
        }

        public void TogglePause()
        {
            SetPaused(!IsPaused);
        }

        public void AdvanceToNextChapter()
        {
            if (CurrentChapter != null && !string.IsNullOrWhiteSpace(CurrentChapter.NextChapterId))
            {
                LoadChapterById(CurrentChapter.NextChapterId);
            }
        }

        public void SaveProgress()
        {
            if (CurrentChapter != null)
            {
                checkpointSaveService.UpdateCheckpoint(
                    CurrentChapter.DefinitionId,
                    string.IsNullOrWhiteSpace(checkpointSaveService.CurrentData.currentCheckpointId)
                        ? "Default"
                        : checkpointSaveService.CurrentData.currentCheckpointId);
            }

            checkpointSaveService.UpdateObjectiveStates(new Dictionary<string, ObjectiveProgressState>(objectiveTracker.States));
            checkpointSaveService.UpdatePuzzleStates(new Dictionary<string, PuzzleProgressState>(puzzleSystem.States));
            checkpointSaveService.UpdateLore(loreArchive.UnlockedLoreIds);
            checkpointSaveService.UpdateMental(mentalStateSystem.CurrentStability);
            checkpointSaveService.Save();
        }

        public void SaveCheckpoint(string checkpointId)
        {
            checkpointSaveService.UpdateCheckpoint(CurrentChapter == null ? string.Empty : CurrentChapter.DefinitionId, checkpointId);
            SaveProgress();
        }

        public void TriggerEnding(string endingId)
        {
            SetPaused(false);
            checkpointSaveService.UpdateEnding(endingId);
            SaveProgress();

            var ending = gameDatabase.GetEnding(endingId);
            if (ending != null)
            {
                CurrentChapter = null;
                sceneTransitionService.LoadScene(ending.ResultSceneName, "Default", true);
            }
        }

        private void LoadChapter(ChapterDefinition chapter, bool resetProgress, string spawnPointId)
        {
            SetPaused(false);
            CurrentChapter = chapter;
            objectiveTracker.BeginChapter(chapter, resetProgress);
            checkpointSaveService.UpdateCheckpoint(chapter.DefinitionId, spawnPointId);
            SaveProgress();
            sceneTransitionService.LoadScene(chapter.SceneName, spawnPointId, true);
        }

        private void RestoreFromSave(SaveGameData saveData)
        {
            SetPaused(false);
            isRespawning = false;
            puzzleSystem.RegisterDefinitions(gameDatabase.Puzzles);
            puzzleSystem.RestoreState(saveData.puzzleStates);
            loreArchive.RestoreState(saveData.unlockedLoreIds);
            mentalStateSystem.Restore(saveData.mentalStability);

            var chapter = gameDatabase.GetChapter(saveData.currentChapterId) ?? startingChapter;
            CurrentChapter = chapter;
            objectiveTracker.BeginChapter(chapter);
            objectiveTracker.RestoreState(saveData.objectiveStates);
            sceneTransitionService.LoadScene(chapter.SceneName,
                string.IsNullOrWhiteSpace(saveData.currentCheckpointId) ? "Default" : saveData.currentCheckpointId);
        }

        private void WireDependencies()
        {
            sceneTransitionService ??= GetComponent<SceneTransitionService>();
            checkpointSaveService ??= GetComponent<CheckpointSaveService>();
            gameSettingsService ??= GetComponent<GameSettingsService>();
            objectiveTracker ??= GetComponent<ObjectiveTracker>();
            puzzleSystem ??= GetComponent<PuzzleSystem>();
            loreArchive ??= GetComponent<LoreArchive>();
            mentalStateSystem ??= GetComponent<MentalStateSystem>();
            glitchDirector ??= GetComponent<GlitchDirector>();
            audioStateController ??= GetComponent<AudioStateController>();
            enemyDirector ??= GetComponent<EnemyDirector>();
            phoneTerminalSystem ??= GetComponent<PhoneTerminalSystem>();
        }

        private void Reset()
        {
            WireDependencies();
        }

        private void OnDestroy()
        {
            if (mentalStateSystem != null)
            {
                mentalStateSystem.StabilityDepleted -= HandleStabilityDepleted;
            }

            if (Time.timeScale == 0f)
            {
                Time.timeScale = 1f;
            }
        }

        private void HandleStabilityDepleted()
        {
            if (CurrentChapter == null || isRespawning || SceneManager.GetActiveScene().name == mainMenuSceneName)
            {
                return;
            }

            StartCoroutine(RespawnRoutine());
        }

        private IEnumerator RespawnRoutine()
        {
            isRespawning = true;
            SetPaused(false);
            phoneTerminalSystem?.Close();
            audioStateController?.SetState(AudioStateController.MixState.Calm);
            enemyDirector?.StandDownAll();

            yield return new WaitForSecondsRealtime(1.25f);

            mentalStateSystem.Restore(respawnStability);
            sceneTransitionService.LoadScene(
                CurrentChapter.SceneName,
                string.IsNullOrWhiteSpace(checkpointSaveService.CurrentData.currentCheckpointId)
                    ? "Default"
                    : checkpointSaveService.CurrentData.currentCheckpointId,
                true);
            SaveProgress();
            isRespawning = false;
        }

        private static SaveGameData.SettingsData CloneSettings(SaveGameData.SettingsData source)
        {
            if (source == null)
            {
                return new SaveGameData.SettingsData();
            }

            return new SaveGameData.SettingsData
            {
                masterVolume = source.masterVolume,
                musicVolume = source.musicVolume,
                sfxVolume = source.sfxVolume,
                mouseSensitivity = source.mouseSensitivity,
                subtitlesEnabled = source.subtitlesEnabled
            };
        }
    }
}

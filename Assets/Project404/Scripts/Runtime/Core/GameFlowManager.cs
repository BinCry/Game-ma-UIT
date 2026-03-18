using System.Collections;
using Project404.Runtime.Data;
using UnityEngine;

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

        [Header("Services")]
        [SerializeField] private SceneTransitionService sceneTransitionService;
        [SerializeField] private CheckpointSaveService checkpointSaveService;
        [SerializeField] private ObjectiveTracker objectiveTracker;
        [SerializeField] private PuzzleSystem puzzleSystem;
        [SerializeField] private LoreArchive loreArchive;
        [SerializeField] private MentalStateSystem mentalStateSystem;
        [SerializeField] private GlitchDirector glitchDirector;
        [SerializeField] private AudioStateController audioStateController;
        [SerializeField] private EnemyDirector enemyDirector;
        [SerializeField] private PhoneTerminalSystem phoneTerminalSystem;

        public GameDatabase Database => gameDatabase;
        public ChapterDefinition CurrentChapter { get; private set; }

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
        }

        private IEnumerator Start()
        {
            puzzleSystem.RegisterDefinitions(gameDatabase.Puzzles);
            phoneTerminalSystem.Initialize(gameDatabase, objectiveTracker, puzzleSystem, loreArchive);
            glitchDirector.Bind(mentalStateSystem);

            yield return null;

            if (loadSaveOnStart && checkpointSaveService.HasSave())
            {
                var saveData = checkpointSaveService.LoadOrNull();
                if (saveData != null && !string.IsNullOrWhiteSpace(saveData.currentChapterId))
                {
                    RestoreFromSave(saveData);
                    yield break;
                }
            }

            StartNewGame();
        }

        public void StartNewGame()
        {
            checkpointSaveService.CreateNewSave(startingChapter.DefinitionId);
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

        public void AdvanceToNextChapter()
        {
            if (CurrentChapter != null && !string.IsNullOrWhiteSpace(CurrentChapter.NextChapterId))
            {
                LoadChapterById(CurrentChapter.NextChapterId);
            }
        }

        public void SaveCheckpoint(string checkpointId)
        {
            checkpointSaveService.UpdateCheckpoint(CurrentChapter == null ? string.Empty : CurrentChapter.DefinitionId, checkpointId);
            checkpointSaveService.UpdateObjectiveStates(new System.Collections.Generic.Dictionary<string, ObjectiveProgressState>(objectiveTracker.States));
            checkpointSaveService.UpdatePuzzleStates(new System.Collections.Generic.Dictionary<string, PuzzleProgressState>(puzzleSystem.States));
            checkpointSaveService.UpdateLore(loreArchive.UnlockedLoreIds);
            checkpointSaveService.UpdateMental(mentalStateSystem.CurrentStability);
            checkpointSaveService.Save();
        }

        public void TriggerEnding(string endingId)
        {
            checkpointSaveService.UpdateEnding(endingId);
            checkpointSaveService.Save();

            var ending = gameDatabase.GetEnding(endingId);
            if (ending != null)
            {
                sceneTransitionService.LoadScene(ending.ResultSceneName, "Default");
            }
        }

        private void LoadChapter(ChapterDefinition chapter, bool resetProgress, string spawnPointId)
        {
            CurrentChapter = chapter;
            objectiveTracker.BeginChapter(chapter, resetProgress);
            checkpointSaveService.UpdateCheckpoint(chapter.DefinitionId, spawnPointId);
            sceneTransitionService.LoadScene(chapter.SceneName, spawnPointId);
        }

        private void RestoreFromSave(SaveGameData saveData)
        {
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
    }
}

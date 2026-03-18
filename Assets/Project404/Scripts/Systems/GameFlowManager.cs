using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Project404.Core;
using Project404.Data;

namespace Project404.Systems
{
    public sealed class GameFlowManager : MonoBehaviour
    {
        [Header("Content")]
        [SerializeField] private ChapterDefinition[] chapters = Array.Empty<ChapterDefinition>();
        [SerializeField] private ObjectiveDefinition[] objectives = Array.Empty<ObjectiveDefinition>();
        [SerializeField] private PuzzleDefinition[] puzzles = Array.Empty<PuzzleDefinition>();
        [SerializeField] private TerminalCommandDefinition[] terminalCommands = Array.Empty<TerminalCommandDefinition>();
        [SerializeField] private LoreEntryDefinition[] loreEntries = Array.Empty<LoreEntryDefinition>();
        [SerializeField] private EncounterDefinition[] encounters = Array.Empty<EncounterDefinition>();
        [SerializeField] private EndingConditionDefinition[] endings = Array.Empty<EndingConditionDefinition>();

        [Header("Services")]
        [SerializeField] private SceneTransitionService sceneTransitionService;
        [SerializeField] private CheckpointSaveService checkpointSaveService;
        [SerializeField] private ObjectiveTracker objectiveTracker;
        [SerializeField] private LoreArchive loreArchive;
        [SerializeField] private MentalStateSystem mentalStateSystem;
        [SerializeField] private GlitchDirector glitchDirector;
        [SerializeField] private AudioStateController audioStateController;
        [SerializeField] private PuzzleSystem puzzleSystem;
        [SerializeField] private PhoneTerminalSystem phoneTerminalSystem;
        [SerializeField] private EnemyDirector enemyDirector;

        public string CurrentChapterId { get; private set; } = string.Empty;
        public string CurrentSceneName { get; private set; } = string.Empty;
        public EndingPathType CurrentEndingPath { get; private set; } = EndingPathType.None;
        public event Action<string> ChapterChanged;
        public event Action<string> EndingTriggered;

        private void Awake()
        {
            ResolveServices();
            RegisterContent();
        }

        public void StartNewGame()
        {
            ResetRuntimeState();

            var entryChapter = FindFirstChapter();
            if (entryChapter == null)
            {
                Debug.LogWarning("GameFlowManager: no chapter definitions have been assigned.");
                return;
            }

            BeginChapter(entryChapter);
        }

        public bool TryBeginChapter(string chapterId)
        {
            var chapter = FindChapter(chapterId);
            if (chapter == null)
            {
                return false;
            }

            BeginChapter(chapter);
            return true;
        }

        public void BeginChapter(ChapterDefinition chapter)
        {
            if (chapter == null)
            {
                return;
            }

            CurrentChapterId = chapter.Id;
            CurrentSceneName = chapter.sceneName;
            CurrentEndingPath = EndingPathType.None;

            ApplyChapterMetadata(chapter);

            if (sceneTransitionService != null && !string.IsNullOrWhiteSpace(chapter.sceneName))
            {
                sceneTransitionService.LoadScene(chapter.sceneName, LoadSceneMode.Single, () =>
                {
                    ChapterChanged?.Invoke(CurrentChapterId);
                });
            }
            else
            {
                ChapterChanged?.Invoke(CurrentChapterId);
            }
        }

        public bool TryTriggerEnding(string endingId)
        {
            var ending = FindEnding(endingId);
            if (ending == null)
            {
                return false;
            }

            TriggerEnding(ending);
            return true;
        }

        public void TriggerEnding(EndingConditionDefinition ending)
        {
            if (ending == null)
            {
                return;
            }

            CurrentEndingPath = ending.endingPath;
            CurrentSceneName = ending.sceneName;

            if (sceneTransitionService != null && !string.IsNullOrWhiteSpace(ending.sceneName))
            {
                sceneTransitionService.LoadScene(ending.sceneName, LoadSceneMode.Single, () =>
                {
                    EndingTriggered?.Invoke(ending.Id);
                });
            }
            else
            {
                EndingTriggered?.Invoke(ending.Id);
            }
        }

        public void LoadSave(GameSaveData saveData)
        {
            if (saveData == null)
            {
                return;
            }

            CurrentChapterId = saveData.CurrentChapterId;
            CurrentSceneName = saveData.CurrentSceneName;
            CurrentEndingPath = saveData.EndingPath;

            if (sceneTransitionService != null && !string.IsNullOrWhiteSpace(saveData.CurrentSceneName))
            {
                sceneTransitionService.LoadScene(saveData.CurrentSceneName, LoadSceneMode.Single, () =>
                {
                    RestoreState(saveData);
                    ChapterChanged?.Invoke(CurrentChapterId);
                });
                return;
            }

            RestoreState(saveData);
            ChapterChanged?.Invoke(CurrentChapterId);
        }

        public GameSaveData CaptureSnapshot()
        {
            var snapshot = GameSaveData.CreateDefault();
            snapshot.CurrentChapterId = CurrentChapterId;
            snapshot.CurrentSceneName = CurrentSceneName;
            snapshot.EndingPath = CurrentEndingPath;
            snapshot.MentalStateNormalized = mentalStateSystem != null ? mentalStateSystem.CurrentNormalized : snapshot.MentalStateNormalized;
            snapshot.Objectives = objectiveTracker != null ? new System.Collections.Generic.List<ObjectiveSaveState>(objectiveTracker.CreateSnapshot()) : snapshot.Objectives;
            snapshot.Puzzles = puzzleSystem != null ? new System.Collections.Generic.List<PuzzleSaveState>(puzzleSystem.CreateSnapshot()) : snapshot.Puzzles;
            snapshot.UnlockedLoreIds = loreArchive != null ? new System.Collections.Generic.List<string>(loreArchive.GetUnlockedLoreIds()) : snapshot.UnlockedLoreIds;
            return snapshot;
        }

        public void SaveCheckpoint()
        {
            if (checkpointSaveService == null)
            {
                return;
            }

            checkpointSaveService.Save(CaptureSnapshot());
        }

        public void RestoreFromLatestCheckpoint()
        {
            if (checkpointSaveService == null || !checkpointSaveService.TryLoad(out var saveData))
            {
                return;
            }

            LoadSave(saveData);
        }

        public bool HasChapter(string chapterId)
        {
            return FindChapter(chapterId) != null;
        }

        public bool HasEnding(string endingId)
        {
            return FindEnding(endingId) != null;
        }

        private void ResolveServices()
        {
            if (sceneTransitionService == null)
            {
                sceneTransitionService = FindFirstObjectByType<SceneTransitionService>();
            }

            if (checkpointSaveService == null)
            {
                checkpointSaveService = FindFirstObjectByType<CheckpointSaveService>();
            }

            if (objectiveTracker == null)
            {
                objectiveTracker = FindFirstObjectByType<ObjectiveTracker>();
            }

            if (loreArchive == null)
            {
                loreArchive = FindFirstObjectByType<LoreArchive>();
            }

            if (mentalStateSystem == null)
            {
                mentalStateSystem = FindFirstObjectByType<MentalStateSystem>();
            }

            if (glitchDirector == null)
            {
                glitchDirector = FindFirstObjectByType<GlitchDirector>();
            }

            if (audioStateController == null)
            {
                audioStateController = FindFirstObjectByType<AudioStateController>();
            }

            if (puzzleSystem == null)
            {
                puzzleSystem = FindFirstObjectByType<PuzzleSystem>();
            }

            if (phoneTerminalSystem == null)
            {
                phoneTerminalSystem = FindFirstObjectByType<PhoneTerminalSystem>();
            }

            if (enemyDirector == null)
            {
                enemyDirector = FindFirstObjectByType<EnemyDirector>();
            }
        }

        private void RegisterContent()
        {
            objectiveTracker?.RegisterDefinitions(objectives);
            loreArchive?.RegisterDefinitions(loreEntries);
            puzzleSystem?.RegisterDefinitions(puzzles);
            phoneTerminalSystem?.RegisterDefinitions(terminalCommands);
            enemyDirector?.RegisterEncounterDefinitions(encounters);
        }

        private void ApplyChapterMetadata(ChapterDefinition chapter)
        {
            if (chapter == null)
            {
                return;
            }

            if (objectiveTracker != null)
            {
                objectiveTracker.SetActiveObjectives(chapter.activeObjectiveIds);
            }

            if (loreArchive != null)
            {
                loreArchive.UnlockForChapter(chapter.Id);
                if (chapter.unlockLoreIds != null)
                {
                    for (var index = 0; index < chapter.unlockLoreIds.Length; index++)
                    {
                        loreArchive.Unlock(chapter.unlockLoreIds[index]);
                    }
                }
            }

            if (enemyDirector != null)
            {
                ActivateChapterEncounter(chapter);
            }
        }

        private void ActivateChapterEncounter(ChapterDefinition chapter)
        {
            if (chapter == null || encounters == null)
            {
                return;
            }

            for (var index = 0; index < encounters.Length; index++)
            {
                var encounter = encounters[index];
                if (encounter == null || encounter.triggerChapterIds == null)
                {
                    continue;
                }

                for (var triggerIndex = 0; triggerIndex < encounter.triggerChapterIds.Length; triggerIndex++)
                {
                    if (string.Equals(encounter.triggerChapterIds[triggerIndex], chapter.Id, StringComparison.OrdinalIgnoreCase))
                    {
                        enemyDirector.TryActivateEncounter(encounter.Id);
                        return;
                    }
                }
            }
        }

        private void RestoreState(GameSaveData saveData)
        {
            if (saveData == null)
            {
                return;
            }

            objectiveTracker?.ApplySnapshot(saveData.Objectives);
            puzzleSystem?.ApplySnapshot(saveData.Puzzles);
            loreArchive?.ApplyUnlockedLore(saveData.UnlockedLoreIds);
            mentalStateSystem?.ApplySaveState(saveData.MentalStateNormalized);
            glitchDirector?.ResetGlitch();
            audioStateController?.ApplySettings(saveData.Settings);
            audioStateController?.ApplyMood(saveData.MentalStateNormalized, glitchDirector != null ? glitchDirector.CurrentGlitchIntensity : 0f);
        }

        private void ResetRuntimeState()
        {
            CurrentChapterId = string.Empty;
            CurrentSceneName = string.Empty;
            CurrentEndingPath = EndingPathType.None;

            objectiveTracker?.ResetAllToLocked();
            puzzleSystem?.ResetAll();
            loreArchive?.ApplyUnlockedLore(Array.Empty<string>());
            mentalStateSystem?.ResetState();
            glitchDirector?.ResetGlitch();
            audioStateController?.ApplyMood(1f, 0f);
            phoneTerminalSystem?.SetAccessLevel(TerminalAccessLevel.Student);
            enemyDirector?.ClearEncounter();
        }

        private ChapterDefinition FindFirstChapter()
        {
            if (chapters == null || chapters.Length == 0)
            {
                return null;
            }

            return chapters[0];
        }

        private ChapterDefinition FindChapter(string chapterId)
        {
            if (string.IsNullOrWhiteSpace(chapterId) || chapters == null)
            {
                return null;
            }

            for (var index = 0; index < chapters.Length; index++)
            {
                var chapter = chapters[index];
                if (chapter != null && string.Equals(chapter.Id, chapterId, StringComparison.OrdinalIgnoreCase))
                {
                    return chapter;
                }
            }

            return null;
        }

        private EndingConditionDefinition FindEnding(string endingId)
        {
            if (string.IsNullOrWhiteSpace(endingId) || endings == null)
            {
                return null;
            }

            for (var index = 0; index < endings.Length; index++)
            {
                var ending = endings[index];
                if (ending != null && string.Equals(ending.Id, endingId, StringComparison.OrdinalIgnoreCase))
                {
                    return ending;
                }
            }

            return null;
        }
    }
}

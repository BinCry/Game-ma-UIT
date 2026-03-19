using System;
using System.Collections.Generic;
using Project404.Runtime.Data;
using UnityEngine;

namespace Project404.Runtime.Core
{
    public class PhoneTerminalSystem : MonoBehaviour, ITerminalExecutionContext
    {
        [SerializeField] private GameDatabase gameDatabase;
        [SerializeField] private ObjectiveTracker objectiveTracker;
        [SerializeField] private PuzzleSystem puzzleSystem;
        [SerializeField] private LoreArchive loreArchive;

        private TerminalCommandProcessor processor;
        private readonly List<string> history = new List<string>();

        public bool IsOpen { get; private set; }
        public string CurrentContextLabel { get; private set; } = "SYSTEM";
        public IReadOnlyList<string> History => history;

        public event Action<bool> TerminalVisibilityChanged;
        public event Action<string> ContextChanged;
        public event Action<IReadOnlyList<string>> HistoryChanged;

        public void Initialize(
            GameDatabase database,
            ObjectiveTracker tracker,
            PuzzleSystem puzzles,
            LoreArchive lore)
        {
            gameDatabase = database;
            objectiveTracker = tracker;
            puzzleSystem = puzzles;
            loreArchive = lore;
            processor = new TerminalCommandProcessor(database.TerminalCommands);
        }

        public void Toggle()
        {
            if (IsOpen)
            {
                Close();
            }
            else
            {
                Open(CurrentContextLabel, null, false);
            }
        }

        public void Open(string contextLabel, IEnumerable<string> introLines = null, bool clearHistory = false)
        {
            if (clearHistory)
            {
                history.Clear();
            }

            CurrentContextLabel = string.IsNullOrWhiteSpace(contextLabel) ? "SYSTEM" : contextLabel;
            ContextChanged?.Invoke(CurrentContextLabel);

            if (introLines != null)
            {
                foreach (var line in introLines)
                {
                    AppendHistory(line);
                }
            }

            IsOpen = true;
            TerminalVisibilityChanged?.Invoke(true);
            HistoryChanged?.Invoke(history);
        }

        public void Close()
        {
            IsOpen = false;
            TerminalVisibilityChanged?.Invoke(false);
        }

        public TerminalExecutionResult SubmitCommand(string rawInput)
        {
            processor ??= new TerminalCommandProcessor(gameDatabase.TerminalCommands);
            AppendHistory($"> {rawInput}");
            var result = processor.Execute(rawInput, this);
            AppendHistory(result.output);
            HistoryChanged?.Invoke(history);
            if (!string.IsNullOrWhiteSpace(result.commandId))
            {
                GameFlowManager.Instance?.SaveProgress();
            }

            return result;
        }

        public void ClearHistory()
        {
            history.Clear();
            HistoryChanged?.Invoke(history);
        }

        public bool IsObjectiveCompleted(string objectiveId)
        {
            return objectiveTracker != null && objectiveTracker.IsObjectiveCompleted(objectiveId);
        }

        public bool IsObjectiveActive(string objectiveId)
        {
            return objectiveTracker != null && objectiveTracker.IsObjectiveActive(objectiveId);
        }

        public bool TrySolvePuzzle(string puzzleId, string commandId, string[] arguments, out string output)
        {
            if (puzzleSystem == null)
            {
                output = "Puzzle system unavailable.";
                return false;
            }

            var solved = puzzleSystem.TrySolve(puzzleId, commandId, arguments, out output);
            if (!solved)
            {
                var definition = gameDatabase.GetPuzzle(puzzleId);
                if (definition != null)
                {
                    FindAnyObjectByType<MentalStateSystem>()?.ApplyStress(definition.FailureMentalPenalty);
                }
            }

            return solved;
        }

        public void CompleteObjective(string objectiveId)
        {
            objectiveTracker?.CompleteObjective(objectiveId);
        }

        public void UnlockLore(string loreId)
        {
            loreArchive?.Unlock(loreId);
        }

        public void TriggerEnding(string endingId)
        {
            GameFlowManager.Instance?.TriggerEnding(endingId);
        }

        private void AppendHistory(string line)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                history.Add(line);
            }
        }
    }
}

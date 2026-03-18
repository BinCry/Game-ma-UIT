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

        public bool IsOpen { get; private set; }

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
            IsOpen = !IsOpen;
        }

        public TerminalExecutionResult SubmitCommand(string rawInput)
        {
            processor ??= new TerminalCommandProcessor(gameDatabase.TerminalCommands);
            return processor.Execute(rawInput, this);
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
    }
}

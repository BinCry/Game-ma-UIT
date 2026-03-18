using System.Collections.Generic;
using Project404.Runtime.Data;
using UnityEngine;

namespace Project404.Runtime.Core
{
    public class PuzzleSystem : MonoBehaviour
    {
        private readonly Dictionary<string, PuzzleDefinition> definitions = new Dictionary<string, PuzzleDefinition>();
        private readonly Dictionary<string, PuzzleProgressState> states = new Dictionary<string, PuzzleProgressState>();
        private readonly Dictionary<string, int> attempts = new Dictionary<string, int>();

        public IReadOnlyDictionary<string, PuzzleProgressState> States => states;

        public void RegisterDefinitions(IEnumerable<PuzzleDefinition> puzzleDefinitions)
        {
            definitions.Clear();
            states.Clear();
            attempts.Clear();

            foreach (var definition in puzzleDefinitions)
            {
                if (definition == null)
                {
                    continue;
                }

                definitions[definition.DefinitionId] = definition;
                states[definition.DefinitionId] = definition.AvailableAtStart
                    ? PuzzleProgressState.Available
                    : PuzzleProgressState.Unseen;
                attempts[definition.DefinitionId] = 0;
            }
        }

        public bool TrySolve(string puzzleId, string commandId, string[] arguments, out string output)
        {
            output = "Puzzle not found.";
            if (!definitions.TryGetValue(puzzleId, out var definition))
            {
                return false;
            }

            if (states[puzzleId] == PuzzleProgressState.Solved)
            {
                output = definition.SuccessResponse;
                return true;
            }

            foreach (var acceptedCommandId in definition.AcceptedCommandIds)
            {
                if (acceptedCommandId == commandId)
                {
                    states[puzzleId] = PuzzleProgressState.Solved;
                    output = definition.SuccessResponse;
                    return true;
                }
            }

            attempts[puzzleId] = attempts.TryGetValue(puzzleId, out var currentAttempts) ? currentAttempts + 1 : 1;
            states[puzzleId] = attempts[puzzleId] >= definition.MaxAttempts
                ? PuzzleProgressState.Failed
                : PuzzleProgressState.Available;
            output = definition.FailureResponse;
            return false;
        }

        public void RestoreState(IEnumerable<SaveGameData.StateEntry> entries)
        {
            foreach (var entry in entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.id))
                {
                    continue;
                }

                states[entry.id] = (PuzzleProgressState)entry.value;
            }
        }

        public bool IsSolved(string puzzleId)
        {
            return states.TryGetValue(puzzleId, out var state) && state == PuzzleProgressState.Solved;
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using Project404.Core;
using Project404.Data;

namespace Project404.Systems
{
    public sealed class PuzzleSystem : MonoBehaviour
    {
        private readonly Dictionary<string, PuzzleDefinition> definitions = new Dictionary<string, PuzzleDefinition>();
        private readonly Dictionary<string, PuzzleSaveState> states = new Dictionary<string, PuzzleSaveState>();

        public string ActivePuzzleId { get; private set; } = string.Empty;
        public event Action<PuzzleSaveState> PuzzleStateChanged;

        public void RegisterDefinitions(IEnumerable<PuzzleDefinition> puzzleDefinitions)
        {
            if (puzzleDefinitions == null)
            {
                return;
            }

            foreach (var definition in puzzleDefinitions)
            {
                if (definition == null)
                {
                    continue;
                }

                definitions[definition.Id] = definition;
                if (!states.ContainsKey(definition.Id))
                {
                    states[definition.Id] = new PuzzleSaveState
                    {
                        PuzzleId = definition.Id,
                        Status = definition.defaultStatus
                    };
                }
            }
        }

        public bool ActivatePuzzle(string puzzleId)
        {
            if (string.IsNullOrWhiteSpace(puzzleId))
            {
                return false;
            }

            var state = EnsureState(puzzleId);
            state.Status = PuzzleStatus.Active;
            states[puzzleId] = state;
            ActivePuzzleId = puzzleId;
            PuzzleStateChanged?.Invoke(CloneState(state));
            return true;
        }

        public bool TrySolvePuzzle(string puzzleId, string stepId = "", string message = "")
        {
            if (string.IsNullOrWhiteSpace(puzzleId))
            {
                return false;
            }

            var state = EnsureState(puzzleId);
            state.Status = PuzzleStatus.Solved;
            state.CurrentStepId = stepId ?? string.Empty;
            state.LastMessage = message ?? string.Empty;
            states[puzzleId] = state;

            if (ActivePuzzleId == puzzleId)
            {
                ActivePuzzleId = string.Empty;
            }

            PuzzleStateChanged?.Invoke(CloneState(state));
            return true;
        }

        public bool TryFailPuzzle(string puzzleId, string message = "")
        {
            if (string.IsNullOrWhiteSpace(puzzleId))
            {
                return false;
            }

            var state = EnsureState(puzzleId);
            state.Status = PuzzleStatus.Failed;
            state.LastMessage = message ?? string.Empty;
            states[puzzleId] = state;
            PuzzleStateChanged?.Invoke(CloneState(state));
            return true;
        }

        public bool TrySetStep(string puzzleId, string stepId)
        {
            if (string.IsNullOrWhiteSpace(puzzleId))
            {
                return false;
            }

            var state = EnsureState(puzzleId);
            state.CurrentStepId = stepId ?? string.Empty;
            states[puzzleId] = state;
            PuzzleStateChanged?.Invoke(CloneState(state));
            return true;
        }

        public bool IsSolved(string puzzleId)
        {
            return TryGetState(puzzleId, out var state) && state.Status == PuzzleStatus.Solved;
        }

        public bool TryGetState(string puzzleId, out PuzzleSaveState state)
        {
            if (!states.TryGetValue(puzzleId, out var existing))
            {
                state = default;
                return false;
            }

            state = CloneState(existing);
            return true;
        }

        public PuzzleSaveState[] CreateSnapshot()
        {
            var snapshot = new PuzzleSaveState[states.Count];
            var index = 0;
            foreach (var state in states.Values)
            {
                snapshot[index++] = CloneState(state);
            }

            return snapshot;
        }

        public void ApplySnapshot(IEnumerable<PuzzleSaveState> snapshot)
        {
            states.Clear();
            ActivePuzzleId = string.Empty;

            if (snapshot == null)
            {
                return;
            }

            foreach (var state in snapshot)
            {
                if (state == null || string.IsNullOrWhiteSpace(state.PuzzleId))
                {
                    continue;
                }

                states[state.PuzzleId] = CloneState(state);
                if (state.Status == PuzzleStatus.Active && string.IsNullOrWhiteSpace(ActivePuzzleId))
                {
                    ActivePuzzleId = state.PuzzleId;
                }
            }
        }

        public void ResetAll()
        {
            states.Clear();

            foreach (var definition in definitions.Values)
            {
                if (definition == null)
                {
                    continue;
                }

                states[definition.Id] = new PuzzleSaveState
                {
                    PuzzleId = definition.Id,
                    Status = definition.defaultStatus
                };
            }

            ActivePuzzleId = string.Empty;
        }

        private PuzzleSaveState EnsureState(string puzzleId)
        {
            if (states.TryGetValue(puzzleId, out var state))
            {
                return state;
            }

            state = new PuzzleSaveState
            {
                PuzzleId = puzzleId,
                Status = PuzzleStatus.Locked
            };
            states[puzzleId] = state;
            return state;
        }

        private static PuzzleSaveState CloneState(PuzzleSaveState state)
        {
            if (state == null)
            {
                return new PuzzleSaveState();
            }

            return new PuzzleSaveState
            {
                PuzzleId = state.PuzzleId,
                Status = state.Status,
                CurrentStepId = state.CurrentStepId,
                LastMessage = state.LastMessage
            };
        }
    }
}

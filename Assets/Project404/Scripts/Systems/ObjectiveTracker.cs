using System;
using System.Collections.Generic;
using UnityEngine;
using Project404.Core;
using Project404.Data;

namespace Project404.Systems
{
    public sealed class ObjectiveTracker : MonoBehaviour
    {
        private readonly Dictionary<string, ObjectiveDefinition> definitions = new Dictionary<string, ObjectiveDefinition>();
        private readonly Dictionary<string, ObjectiveSaveState> states = new Dictionary<string, ObjectiveSaveState>();

        public string ActiveObjectiveId { get; private set; } = string.Empty;
        public event Action<ObjectiveSaveState> ObjectiveStateChanged;

        public void RegisterDefinitions(IEnumerable<ObjectiveDefinition> objectiveDefinitions)
        {
            if (objectiveDefinitions == null)
            {
                return;
            }

            foreach (var definition in objectiveDefinitions)
            {
                if (definition == null)
                {
                    continue;
                }

                definitions[definition.Id] = definition;
                if (!states.ContainsKey(definition.Id))
                {
                    states[definition.Id] = new ObjectiveSaveState
                    {
                        ObjectiveId = definition.Id,
                        Status = ObjectiveStatus.Locked,
                        Progress = 0f
                    };
                }
            }
        }

        public bool SetActiveObjectives(IEnumerable<string> objectiveIds)
        {
            var foundAny = false;
            if (objectiveIds == null)
            {
                return false;
            }

            foreach (var objectiveId in objectiveIds)
            {
                if (string.IsNullOrWhiteSpace(objectiveId))
                {
                    continue;
                }

                var state = EnsureState(objectiveId);
                state.Status = ObjectiveStatus.Active;
                states[objectiveId] = state;
                ActiveObjectiveId = objectiveId;
                foundAny = true;
                ObjectiveStateChanged?.Invoke(CloneState(state));
            }

            return foundAny;
        }

        public bool TryCompleteObjective(string objectiveId, float progress = 1f)
        {
            if (string.IsNullOrWhiteSpace(objectiveId))
            {
                return false;
            }

            var state = EnsureState(objectiveId);
            state.Status = ObjectiveStatus.Completed;
            state.Progress = Mathf.Clamp01(progress);
            states[objectiveId] = state;
            ObjectiveStateChanged?.Invoke(CloneState(state));

            if (ActiveObjectiveId == objectiveId)
            {
                ActiveObjectiveId = string.Empty;
            }

            return true;
        }

        public bool TryFailObjective(string objectiveId, float progress = 0f)
        {
            if (string.IsNullOrWhiteSpace(objectiveId))
            {
                return false;
            }

            var state = EnsureState(objectiveId);
            state.Status = ObjectiveStatus.Failed;
            state.Progress = Mathf.Clamp01(progress);
            states[objectiveId] = state;
            ObjectiveStateChanged?.Invoke(CloneState(state));
            return true;
        }

        public bool TrySetProgress(string objectiveId, float progress)
        {
            if (string.IsNullOrWhiteSpace(objectiveId))
            {
                return false;
            }

            var state = EnsureState(objectiveId);
            state.Progress = Mathf.Clamp01(progress);
            states[objectiveId] = state;
            ObjectiveStateChanged?.Invoke(CloneState(state));
            return true;
        }

        public bool IsCompleted(string objectiveId)
        {
            return TryGetState(objectiveId, out var state) && state.Status == ObjectiveStatus.Completed;
        }

        public bool TryGetState(string objectiveId, out ObjectiveSaveState state)
        {
            if (!states.TryGetValue(objectiveId, out var existing))
            {
                state = default;
                return false;
            }

            state = CloneState(existing);
            return true;
        }

        public ObjectiveSaveState[] CreateSnapshot()
        {
            var snapshot = new ObjectiveSaveState[states.Count];
            var index = 0;
            foreach (var state in states.Values)
            {
                snapshot[index++] = CloneState(state);
            }

            return snapshot;
        }

        public void ApplySnapshot(IEnumerable<ObjectiveSaveState> snapshot)
        {
            states.Clear();
            ActiveObjectiveId = string.Empty;

            if (snapshot == null)
            {
                return;
            }

            foreach (var state in snapshot)
            {
                if (state == null || string.IsNullOrWhiteSpace(state.ObjectiveId))
                {
                    continue;
                }

                states[state.ObjectiveId] = CloneState(state);
                if (state.Status == ObjectiveStatus.Active && string.IsNullOrWhiteSpace(ActiveObjectiveId))
                {
                    ActiveObjectiveId = state.ObjectiveId;
                }
            }
        }

        public void ResetAllToLocked()
        {
            foreach (var key in new List<string>(states.Keys))
            {
                var state = states[key];
                state.Status = ObjectiveStatus.Locked;
                state.Progress = 0f;
                states[key] = state;
            }

            ActiveObjectiveId = string.Empty;
        }

        private ObjectiveSaveState EnsureState(string objectiveId)
        {
            if (states.TryGetValue(objectiveId, out var state))
            {
                return state;
            }

            state = new ObjectiveSaveState
            {
                ObjectiveId = objectiveId,
                Status = ObjectiveStatus.Locked,
                Progress = 0f
            };
            states[objectiveId] = state;
            return state;
        }

        private static ObjectiveSaveState CloneState(ObjectiveSaveState state)
        {
            if (state == null)
            {
                return new ObjectiveSaveState();
            }

            return new ObjectiveSaveState
            {
                ObjectiveId = state.ObjectiveId,
                Status = state.Status,
                Progress = state.Progress
            };
        }
    }
}

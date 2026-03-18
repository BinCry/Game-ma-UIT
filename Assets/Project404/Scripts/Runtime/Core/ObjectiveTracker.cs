using System;
using System.Collections.Generic;
using Project404.Runtime.Data;
using UnityEngine;

namespace Project404.Runtime.Core
{
    public class ObjectiveTracker : MonoBehaviour
    {
        private readonly Dictionary<string, ObjectiveProgressState> states = new Dictionary<string, ObjectiveProgressState>();
        private readonly List<ObjectiveDefinition> chapterObjectives = new List<ObjectiveDefinition>();

        public event Action<ObjectiveDefinition, ObjectiveProgressState> ObjectiveStateChanged;

        public string CurrentChapterId { get; private set; }
        public IReadOnlyDictionary<string, ObjectiveProgressState> States => states;

        public void BeginChapter(ChapterDefinition chapter, bool clearPrevious = false)
        {
            CurrentChapterId = chapter == null ? string.Empty : chapter.DefinitionId;

            if (clearPrevious)
            {
                states.Clear();
            }

            chapterObjectives.Clear();
            if (chapter == null)
            {
                return;
            }

            foreach (var objective in chapter.Objectives)
            {
                if (objective == null)
                {
                    continue;
                }

                chapterObjectives.Add(objective);
                if (!states.ContainsKey(objective.DefinitionId))
                {
                    states.Add(objective.DefinitionId, ObjectiveProgressState.Locked);
                }
            }

            ActivateInitialObjectives();
        }

        public bool IsObjectiveActive(string objectiveId)
        {
            return GetState(objectiveId) == ObjectiveProgressState.Active;
        }

        public bool IsObjectiveCompleted(string objectiveId)
        {
            return GetState(objectiveId) == ObjectiveProgressState.Completed;
        }

        public ObjectiveProgressState GetState(string objectiveId)
        {
            return states.TryGetValue(objectiveId, out var state) ? state : ObjectiveProgressState.Locked;
        }

        public void ActivateObjective(string objectiveId)
        {
            if (string.IsNullOrWhiteSpace(objectiveId))
            {
                return;
            }

            states[objectiveId] = ObjectiveProgressState.Active;
            ObjectiveStateChanged?.Invoke(FindDefinition(objectiveId), ObjectiveProgressState.Active);
        }

        public void CompleteObjective(string objectiveId)
        {
            if (string.IsNullOrWhiteSpace(objectiveId))
            {
                return;
            }

            states[objectiveId] = ObjectiveProgressState.Completed;
            ObjectiveStateChanged?.Invoke(FindDefinition(objectiveId), ObjectiveProgressState.Completed);
            ActivateNextLockedObjective();
        }

        public void FailObjective(string objectiveId)
        {
            if (string.IsNullOrWhiteSpace(objectiveId))
            {
                return;
            }

            states[objectiveId] = ObjectiveProgressState.Failed;
            ObjectiveStateChanged?.Invoke(FindDefinition(objectiveId), ObjectiveProgressState.Failed);
        }

        public void RestoreState(IEnumerable<SaveGameData.StateEntry> entries)
        {
            foreach (var entry in entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.id))
                {
                    continue;
                }

                states[entry.id] = (ObjectiveProgressState)entry.value;
            }
        }

        public List<ObjectiveDefinition> GetActiveObjectives()
        {
            var result = new List<ObjectiveDefinition>();
            foreach (var objective in chapterObjectives)
            {
                if (objective != null && GetState(objective.DefinitionId) == ObjectiveProgressState.Active)
                {
                    result.Add(objective);
                }
            }

            return result;
        }

        private void ActivateInitialObjectives()
        {
            var hasActiveObjective = false;
            foreach (var objective in chapterObjectives)
            {
                if (objective == null)
                {
                    continue;
                }

                var state = GetState(objective.DefinitionId);
                if (state == ObjectiveProgressState.Active)
                {
                    hasActiveObjective = true;
                    break;
                }
            }

            if (hasActiveObjective)
            {
                return;
            }

            foreach (var objective in chapterObjectives)
            {
                if (objective != null && objective.AutoActivate)
                {
                    ActivateObjective(objective.DefinitionId);
                    return;
                }
            }
        }

        private void ActivateNextLockedObjective()
        {
            foreach (var objective in chapterObjectives)
            {
                if (objective != null && GetState(objective.DefinitionId) == ObjectiveProgressState.Locked)
                {
                    ActivateObjective(objective.DefinitionId);
                    return;
                }
            }
        }

        private ObjectiveDefinition FindDefinition(string objectiveId)
        {
            return chapterObjectives.Find(objective => objective != null && objective.DefinitionId == objectiveId);
        }
    }
}

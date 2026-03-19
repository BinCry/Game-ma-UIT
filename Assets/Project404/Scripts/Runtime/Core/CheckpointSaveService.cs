using System.Collections.Generic;
using System.IO;
using Project404.Runtime.Data;
using UnityEngine;

namespace Project404.Runtime.Core
{
    public class CheckpointSaveService : MonoBehaviour
    {
        [SerializeField] private string saveFileName = "project404_save.json";

        private SaveGameData currentData;

        public SaveGameData CurrentData
        {
            get
            {
                currentData ??= new SaveGameData();
                currentData.settings ??= new SaveGameData.SettingsData();
                return currentData;
            }
        }
        public string SaveFilePath => Path.Combine(Application.persistentDataPath, saveFileName);

        public void CreateNewSave(string chapterId)
        {
            currentData = new SaveGameData
            {
                currentChapterId = chapterId,
                currentCheckpointId = string.Empty,
                mentalStability = 100f,
                mentalSeed = 404
            };
        }

        public bool HasSave()
        {
            return File.Exists(SaveFilePath);
        }

        public SaveGameData LoadOrNull()
        {
            currentData = SaveFileSerializer.ReadFromFile(SaveFilePath);
            if (currentData != null)
            {
                currentData.settings ??= new SaveGameData.SettingsData();
            }

            return currentData;
        }

        public void DeleteSave()
        {
            if (File.Exists(SaveFilePath))
            {
                File.Delete(SaveFilePath);
            }

            currentData = null;
        }

        public void UpdateCheckpoint(string chapterId, string checkpointId)
        {
            CurrentData.currentChapterId = chapterId;
            CurrentData.currentCheckpointId = checkpointId;
        }

        public void UpdateMental(float mentalStability)
        {
            CurrentData.mentalStability = mentalStability;
        }

        public void UpdateEnding(string endingId)
        {
            CurrentData.currentEndingId = endingId;
        }

        public void UpdateObjectiveStates(Dictionary<string, ObjectiveProgressState> states)
        {
            CurrentData.objectiveStates.Clear();
            foreach (var pair in states)
            {
                CurrentData.objectiveStates.Add(new SaveGameData.StateEntry(pair.Key, (int)pair.Value));
            }
        }

        public void UpdatePuzzleStates(Dictionary<string, PuzzleProgressState> states)
        {
            CurrentData.puzzleStates.Clear();
            foreach (var pair in states)
            {
                CurrentData.puzzleStates.Add(new SaveGameData.StateEntry(pair.Key, (int)pair.Value));
            }
        }

        public void UpdateLore(IReadOnlyCollection<string> loreIds)
        {
            CurrentData.unlockedLoreIds.Clear();
            CurrentData.unlockedLoreIds.AddRange(loreIds);
        }

        public void Save()
        {
            SaveFileSerializer.WriteToFile(SaveFilePath, CurrentData);
        }
    }
}

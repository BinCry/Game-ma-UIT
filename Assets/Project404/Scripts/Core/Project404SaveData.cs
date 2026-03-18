using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Project404.Core
{
    public enum ObjectiveStatus
    {
        Locked = 0,
        Active = 1,
        Completed = 2,
        Failed = 3
    }

    public enum PuzzleStatus
    {
        Locked = 0,
        Active = 1,
        Solved = 2,
        Failed = 3
    }

    public enum EndingPathType
    {
        None = 0,
        Good = 1,
        Bad = 2,
        Secret = 3
    }

    [Serializable]
    public sealed class GameSaveData
    {
        public string SaveVersion = "1.0.0";
        public string CurrentChapterId = string.Empty;
        public string CurrentSceneName = string.Empty;
        public string ActiveObjectiveId = string.Empty;
        public EndingPathType EndingPath = EndingPathType.None;
        public float MentalStateNormalized = 1f;
        public int MentalStateSeed;
        public PlayerSaveData Player = new PlayerSaveData();
        public SettingsSaveData Settings = new SettingsSaveData();
        public List<string> UnlockedLoreIds = new List<string>();
        public List<ObjectiveSaveState> Objectives = new List<ObjectiveSaveState>();
        public List<PuzzleSaveState> Puzzles = new List<PuzzleSaveState>();

        public static GameSaveData CreateDefault()
        {
            return new GameSaveData();
        }
    }

    [Serializable]
    public sealed class PlayerSaveData
    {
        public Vector3 Position;
        public Vector3 RotationEuler;
        public int RemainingBattery = 100;
        public bool HasFlashlight = true;
    }

    [Serializable]
    public sealed class SettingsSaveData
    {
        public float MasterVolume = 1f;
        public float MusicVolume = 1f;
        public float SfxVolume = 1f;
        public float MouseSensitivity = 1f;
        public bool InvertLookY;
        public bool SubtitlesEnabled = true;
    }

    [Serializable]
    public sealed class ObjectiveSaveState
    {
        public string ObjectiveId = string.Empty;
        public ObjectiveStatus Status = ObjectiveStatus.Locked;
        public float Progress;
    }

    [Serializable]
    public sealed class PuzzleSaveState
    {
        public string PuzzleId = string.Empty;
        public PuzzleStatus Status = PuzzleStatus.Locked;
        public string CurrentStepId = string.Empty;
        public string LastMessage = string.Empty;
    }

    public static class Project404SaveSerializer
    {
        public const string DefaultSaveFileName = "project404_save.json";

        public static string Serialize(GameSaveData data, bool prettyPrint = true)
        {
            return JsonUtility.ToJson(data ?? GameSaveData.CreateDefault(), prettyPrint);
        }

        public static GameSaveData Deserialize(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return GameSaveData.CreateDefault();
            }

            var data = JsonUtility.FromJson<GameSaveData>(json);
            return data ?? GameSaveData.CreateDefault();
        }

        public static string GetDefaultSavePath(string fileName = DefaultSaveFileName)
        {
            return Path.Combine(Application.persistentDataPath, fileName);
        }
    }
}

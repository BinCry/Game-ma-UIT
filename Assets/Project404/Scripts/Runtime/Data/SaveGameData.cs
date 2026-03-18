using System;
using System.Collections.Generic;

namespace Project404.Runtime.Data
{
    [Serializable]
    public class SaveGameData
    {
        [Serializable]
        public class StateEntry
        {
            public string id;
            public int value;

            public StateEntry()
            {
            }

            public StateEntry(string id, int value)
            {
                this.id = id;
                this.value = value;
            }
        }

        [Serializable]
        public class SettingsData
        {
            public float masterVolume = 0.85f;
            public float musicVolume = 0.75f;
            public float sfxVolume = 0.9f;
            public float mouseSensitivity = 1f;
            public bool subtitlesEnabled = true;
        }

        public string currentChapterId;
        public string currentCheckpointId;
        public string currentEndingId;
        public float mentalStability = 100f;
        public int mentalSeed = 404;
        public List<StateEntry> objectiveStates = new List<StateEntry>();
        public List<StateEntry> puzzleStates = new List<StateEntry>();
        public List<string> unlockedLoreIds = new List<string>();
        public SettingsData settings = new SettingsData();
        public string savedAtUtc;
    }
}

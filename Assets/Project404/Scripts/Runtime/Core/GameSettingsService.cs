using System;
using Project404.Runtime.Data;
using UnityEngine;

namespace Project404.Runtime.Core
{
    [DisallowMultipleComponent]
    public class GameSettingsService : MonoBehaviour
    {
        [SerializeField] private CheckpointSaveService checkpointSaveService;

        private SaveGameData.SettingsData currentSettings;

        public event Action<SaveGameData.SettingsData> SettingsChanged;

        public SaveGameData.SettingsData CurrentSettings
        {
            get
            {
                checkpointSaveService ??= GetComponent<CheckpointSaveService>();

                if (currentSettings == null)
                {
                    currentSettings = checkpointSaveService != null
                        ? checkpointSaveService.CurrentData.settings ?? new SaveGameData.SettingsData()
                        : new SaveGameData.SettingsData();

                    if (checkpointSaveService != null)
                    {
                        checkpointSaveService.CurrentData.settings = currentSettings;
                    }
                }

                return currentSettings;
            }
        }

        private void Awake()
        {
            checkpointSaveService ??= GetComponent<CheckpointSaveService>();
            ApplyCurrentSettings(false);
        }

        public void RefreshFromSaveData()
        {
            checkpointSaveService ??= GetComponent<CheckpointSaveService>();

            currentSettings = checkpointSaveService != null
                ? checkpointSaveService.CurrentData.settings ?? new SaveGameData.SettingsData()
                : new SaveGameData.SettingsData();

            if (checkpointSaveService != null)
            {
                checkpointSaveService.CurrentData.settings = currentSettings;
            }

            ApplyCurrentSettings(false);
        }

        public void ApplyCurrentSettings(bool persist)
        {
            var settings = CurrentSettings;
            AudioListener.volume = Mathf.Clamp01(settings.masterVolume);
            SettingsChanged?.Invoke(settings);

            if (persist)
            {
                checkpointSaveService?.Save();
            }
        }

        public void SetMasterVolume(float value, bool persist = true)
        {
            CurrentSettings.masterVolume = Mathf.Clamp01(value);
            ApplyCurrentSettings(persist);
        }

        public void SetMusicVolume(float value, bool persist = true)
        {
            CurrentSettings.musicVolume = Mathf.Clamp01(value);
            ApplyCurrentSettings(persist);
        }

        public void SetSfxVolume(float value, bool persist = true)
        {
            CurrentSettings.sfxVolume = Mathf.Clamp01(value);
            ApplyCurrentSettings(persist);
        }

        public void SetMouseSensitivity(float value, bool persist = true)
        {
            CurrentSettings.mouseSensitivity = Mathf.Clamp(value, 0.4f, 2.5f);
            ApplyCurrentSettings(persist);
        }

        public void SetSubtitlesEnabled(bool value, bool persist = true)
        {
            CurrentSettings.subtitlesEnabled = value;
            ApplyCurrentSettings(persist);
        }

        public float GetLookSensitivityMultiplier()
        {
            return CurrentSettings.mouseSensitivity;
        }

        private void Reset()
        {
            checkpointSaveService ??= GetComponent<CheckpointSaveService>();
        }
    }
}

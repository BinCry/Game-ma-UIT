using Project404.Runtime.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Project404.Runtime.UI
{
    public class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup rootGroup;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button saveButton;
        [SerializeField] private Button menuButton;
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider mouseSensitivitySlider;
        [SerializeField] private Toggle subtitlesToggle;
        [SerializeField] private Text statusLabel;

        private GameFlowManager flowManager;
        private GameSettingsService settingsService;
        private PhoneTerminalSystem phoneTerminalSystem;
        private bool suppressCallbacks;

        private void Start()
        {
            flowManager = GameFlowManager.Instance;
            settingsService = flowManager == null ? null : flowManager.GetComponent<GameSettingsService>();
            phoneTerminalSystem = flowManager == null ? null : flowManager.GetComponent<PhoneTerminalSystem>();

            if (flowManager != null)
            {
                flowManager.PauseStateChanged += HandlePauseStateChanged;
            }

            WireControls();
            RefreshSettings();
            HandlePauseStateChanged(flowManager != null && flowManager.IsPaused);
        }

        private void OnDestroy()
        {
            if (flowManager != null)
            {
                flowManager.PauseStateChanged -= HandlePauseStateChanged;
            }
        }

        private void Update()
        {
            if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                return;
            }

            if (SceneManager.GetActiveScene().name == "MainMenu" || flowManager == null)
            {
                return;
            }

            if (phoneTerminalSystem != null && phoneTerminalSystem.IsOpen)
            {
                return;
            }

            flowManager.TogglePause();
        }

        public void ResumeGame()
        {
            flowManager?.SetPaused(false);
        }

        public void SaveAndResume()
        {
            flowManager?.SaveProgress();
            if (statusLabel != null)
            {
                statusLabel.text = "Checkpoint synced.";
            }

            flowManager?.SetPaused(false);
        }

        public void ReturnToMenu()
        {
            flowManager?.SaveProgress();
            flowManager?.LoadMainMenuScene();
        }

        public void ApplyMasterVolume(float value)
        {
            if (suppressCallbacks)
            {
                return;
            }

            settingsService ??= flowManager == null ? null : flowManager.GetComponent<GameSettingsService>();
            settingsService?.SetMasterVolume(value);
            SetStatus($"Master volume: {Mathf.RoundToInt(value * 100f)}%");
        }

        public void ApplyMouseSensitivity(float value)
        {
            if (suppressCallbacks)
            {
                return;
            }

            settingsService ??= flowManager == null ? null : flowManager.GetComponent<GameSettingsService>();
            settingsService?.SetMouseSensitivity(value);
            SetStatus($"Mouse sensitivity: {value:0.00}x");
        }

        public void ApplySubtitles(bool enabled)
        {
            if (suppressCallbacks)
            {
                return;
            }

            settingsService ??= flowManager == null ? null : flowManager.GetComponent<GameSettingsService>();
            settingsService?.SetSubtitlesEnabled(enabled);
            SetStatus(enabled ? "Subtitles enabled." : "Subtitles disabled.");
        }

        private void WireControls()
        {
            if (resumeButton != null)
            {
                resumeButton.onClick.RemoveAllListeners();
                resumeButton.onClick.AddListener(ResumeGame);
            }

            if (saveButton != null)
            {
                saveButton.onClick.RemoveAllListeners();
                saveButton.onClick.AddListener(SaveAndResume);
            }

            if (menuButton != null)
            {
                menuButton.onClick.RemoveAllListeners();
                menuButton.onClick.AddListener(ReturnToMenu);
            }

            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.onValueChanged.RemoveAllListeners();
                masterVolumeSlider.onValueChanged.AddListener(ApplyMasterVolume);
            }

            if (mouseSensitivitySlider != null)
            {
                mouseSensitivitySlider.onValueChanged.RemoveAllListeners();
                mouseSensitivitySlider.onValueChanged.AddListener(ApplyMouseSensitivity);
            }

            if (subtitlesToggle != null)
            {
                subtitlesToggle.onValueChanged.RemoveAllListeners();
                subtitlesToggle.onValueChanged.AddListener(ApplySubtitles);
            }
        }

        private void RefreshSettings()
        {
            settingsService ??= flowManager == null ? null : flowManager.GetComponent<GameSettingsService>();
            if (settingsService == null)
            {
                return;
            }

            var settings = settingsService.CurrentSettings;
            suppressCallbacks = true;

            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.minValue = 0f;
                masterVolumeSlider.maxValue = 1f;
                masterVolumeSlider.SetValueWithoutNotify(settings.masterVolume);
            }

            if (mouseSensitivitySlider != null)
            {
                mouseSensitivitySlider.minValue = 0.4f;
                mouseSensitivitySlider.maxValue = 2.5f;
                mouseSensitivitySlider.SetValueWithoutNotify(settings.mouseSensitivity);
            }

            if (subtitlesToggle != null)
            {
                subtitlesToggle.SetIsOnWithoutNotify(settings.subtitlesEnabled);
            }

            suppressCallbacks = false;
        }

        private void HandlePauseStateChanged(bool isPaused)
        {
            SetVisible(isPaused);
            if (isPaused)
            {
                RefreshSettings();
                SetStatus("Paused. Adjust settings or save your progress.");
            }
        }

        private void SetVisible(bool visible)
        {
            if (rootGroup == null)
            {
                return;
            }

            rootGroup.alpha = visible ? 1f : 0f;
            rootGroup.interactable = visible;
            rootGroup.blocksRaycasts = visible;
        }

        private void SetStatus(string message)
        {
            if (statusLabel != null)
            {
                statusLabel.text = message;
            }
        }
    }
}

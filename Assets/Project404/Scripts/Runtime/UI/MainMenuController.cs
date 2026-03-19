using Project404.Runtime.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Project404.Runtime.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Button returnToMenuButton;
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider mouseSensitivitySlider;
        [SerializeField] private Toggle subtitlesToggle;
        [SerializeField] private Text statusLabel;

        private GameSettingsService settingsService;
        private bool suppressCallbacks;

        private void Start()
        {
            WireControls();
            RefreshView();
        }

        private void OnEnable()
        {
            RefreshView();
        }

        public void StartNewGame()
        {
            GameFlowManager.Instance?.StartNewGame();
        }

        public void LoadExistingGame()
        {
            GameFlowManager.Instance?.ResumeExistingGame();
        }

        public void ReturnToMenu()
        {
            GameFlowManager.Instance?.LoadMainMenuScene();
        }

        public void ApplyMasterVolume(float value)
        {
            if (suppressCallbacks)
            {
                return;
            }

            settingsService ??= GameFlowManager.Instance == null ? null : GameFlowManager.Instance.GetComponent<GameSettingsService>();
            settingsService?.SetMasterVolume(value);
            SetStatus($"Master volume: {Mathf.RoundToInt(value * 100f)}%");
        }

        public void ApplyMouseSensitivity(float value)
        {
            if (suppressCallbacks)
            {
                return;
            }

            settingsService ??= GameFlowManager.Instance == null ? null : GameFlowManager.Instance.GetComponent<GameSettingsService>();
            settingsService?.SetMouseSensitivity(value);
            SetStatus($"Mouse sensitivity: {value:0.00}x");
        }

        public void ApplySubtitles(bool enabled)
        {
            if (suppressCallbacks)
            {
                return;
            }

            settingsService ??= GameFlowManager.Instance == null ? null : GameFlowManager.Instance.GetComponent<GameSettingsService>();
            settingsService?.SetSubtitlesEnabled(enabled);
            SetStatus(enabled ? "Subtitles enabled." : "Subtitles disabled.");
        }

        public void QuitGame()
        {
            Application.Quit();
        }

        private void WireControls()
        {
            if (newGameButton != null)
            {
                newGameButton.onClick.RemoveAllListeners();
                newGameButton.onClick.AddListener(StartNewGame);
            }

            if (continueButton != null)
            {
                continueButton.onClick.RemoveAllListeners();
                continueButton.onClick.AddListener(LoadExistingGame);
            }

            if (quitButton != null)
            {
                quitButton.onClick.RemoveAllListeners();
                quitButton.onClick.AddListener(QuitGame);
            }

            if (returnToMenuButton != null)
            {
                returnToMenuButton.onClick.RemoveAllListeners();
                returnToMenuButton.onClick.AddListener(ReturnToMenu);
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

        private void RefreshView()
        {
            settingsService ??= GameFlowManager.Instance == null ? null : GameFlowManager.Instance.GetComponent<GameSettingsService>();

            if (continueButton != null)
            {
                continueButton.interactable = GameFlowManager.Instance != null && GameFlowManager.Instance.HasSaveData();
            }

            if (settingsService != null)
            {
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

            if (statusLabel != null)
            {
                statusLabel.text = GameFlowManager.Instance != null && GameFlowManager.Instance.HasSaveData()
                    ? "Save detected. Continue the anomaly or restart the night."
                    : "No playable save yet. Start from the archive in block B.";
            }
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

using System.Collections.Generic;
using Project404.Runtime.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Project404.Runtime.UI
{
    public class PhoneTerminalUiController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup rootGroup;
        [SerializeField] private Text titleLabel;
        [SerializeField] private Text historyLabel;
        [SerializeField] private InputField inputField;
        [SerializeField] private Text hintLabel;
        [SerializeField] private string defaultHint = "Enter command, press Enter. Press Tab to close.";

        private PhoneTerminalSystem terminalSystem;

        private void Start()
        {
            terminalSystem = FindAnyObjectByType<PhoneTerminalSystem>();
            if (terminalSystem == null)
            {
                SetVisible(false);
                return;
            }

            terminalSystem.TerminalVisibilityChanged += HandleVisibilityChanged;
            terminalSystem.ContextChanged += HandleContextChanged;
            terminalSystem.HistoryChanged += HandleHistoryChanged;

            hintLabel.text = defaultHint;
            HandleContextChanged(terminalSystem.CurrentContextLabel);
            HandleHistoryChanged(terminalSystem.History);
            HandleVisibilityChanged(terminalSystem.IsOpen);
        }

        private void OnDestroy()
        {
            if (terminalSystem != null)
            {
                terminalSystem.TerminalVisibilityChanged -= HandleVisibilityChanged;
                terminalSystem.ContextChanged -= HandleContextChanged;
                terminalSystem.HistoryChanged -= HandleHistoryChanged;
            }

        }

        private void Update()
        {
            if (terminalSystem == null || !terminalSystem.IsOpen || inputField == null)
            {
                return;
            }

            if (GameFlowManager.Instance != null && GameFlowManager.Instance.IsPaused)
            {
                return;
            }

            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != inputField.gameObject)
            {
                EventSystem.current.SetSelectedGameObject(inputField.gameObject);
            }

            if (Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame)
            {
                SubmitCurrentInput();
            }
        }

        private void HandleVisibilityChanged(bool isVisible)
        {
            SetVisible(isVisible);
            if (isVisible && inputField != null)
            {
                inputField.ActivateInputField();
            }
        }

        private void HandleContextChanged(string contextLabel)
        {
            if (titleLabel != null)
            {
                titleLabel.text = contextLabel;
            }
        }

        private void HandleHistoryChanged(IReadOnlyList<string> history)
        {
            if (historyLabel == null)
            {
                return;
            }

            historyLabel.text = string.Join("\n", history);
        }

        private void SetVisible(bool isVisible)
        {
            if (rootGroup == null)
            {
                return;
            }

            rootGroup.alpha = isVisible ? 1f : 0f;
            rootGroup.interactable = isVisible;
            rootGroup.blocksRaycasts = isVisible;
        }

        private void SubmitCurrentInput()
        {
            if (string.IsNullOrWhiteSpace(inputField.text))
            {
                inputField.text = string.Empty;
                inputField.ActivateInputField();
                return;
            }

            terminalSystem.SubmitCommand(inputField.text);
            inputField.text = string.Empty;
            inputField.ActivateInputField();
        }
    }
}

using System.Collections.Generic;
using Project404.Runtime.Core;
using Project404.Runtime.Interaction;
using UnityEngine;

namespace Project404.Runtime.Gameplay
{
    public class TerminalAccessPoint : MonoBehaviour, IInteractable
    {
        [SerializeField] private string prompt = "Access terminal";
        [SerializeField] private string terminalLabel = "UIT_NODE";
        [SerializeField] [TextArea(2, 6)] private string bootMessage =
            "UIT secure shell initialized.\nType help to inspect available commands.";
        [SerializeField] private bool clearHistoryOnOpen = true;

        public string Prompt => prompt;

        public bool CanInteract(GameObject interactor)
        {
            return FindAnyObjectByType<PhoneTerminalSystem>() != null;
        }

        public void Interact(GameObject interactor)
        {
            var terminal = FindAnyObjectByType<PhoneTerminalSystem>();
            if (terminal == null)
            {
                return;
            }

            terminal.Open(terminalLabel, BuildIntroLines(), clearHistoryOnOpen);
        }

        private IEnumerable<string> BuildIntroLines()
        {
            if (string.IsNullOrWhiteSpace(bootMessage))
            {
                yield break;
            }

            var lines = bootMessage.Split('\n');
            foreach (var line in lines)
            {
                yield return line.TrimEnd('\r');
            }
        }
    }
}

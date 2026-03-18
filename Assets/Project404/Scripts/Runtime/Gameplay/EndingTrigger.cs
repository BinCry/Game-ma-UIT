using Project404.Runtime.Core;
using Project404.Runtime.Interaction;
using UnityEngine;

namespace Project404.Runtime.Gameplay
{
    public class EndingTrigger : MonoBehaviour, IInteractable
    {
        [SerializeField] private string endingId;
        [SerializeField] private string prompt = "Execute ending";

        public string Prompt => prompt;

        public bool CanInteract(GameObject interactor)
        {
            return !string.IsNullOrWhiteSpace(endingId);
        }

        public void Interact(GameObject interactor)
        {
            GameFlowManager.Instance?.TriggerEnding(endingId);
        }
    }
}

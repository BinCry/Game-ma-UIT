using Project404.Runtime.Core;
using Project404.Runtime.Interaction;
using UnityEngine;

namespace Project404.Runtime.Gameplay
{
    public class LorePickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private string loreId;
        [SerializeField] private string prompt = "Read log";
        [SerializeField] private bool destroyAfterPickup = true;

        public string Prompt => prompt;

        public bool CanInteract(GameObject interactor)
        {
            return !string.IsNullOrWhiteSpace(loreId);
        }

        public void Interact(GameObject interactor)
        {
            FindAnyObjectByType<LoreArchive>()?.Unlock(loreId);
            GameFlowManager.Instance?.SaveProgress();
            if (destroyAfterPickup)
            {
                Destroy(gameObject);
            }
        }
    }
}

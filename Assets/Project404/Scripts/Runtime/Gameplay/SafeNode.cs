using Project404.Runtime.Core;
using Project404.Runtime.Interaction;
using UnityEngine;

namespace Project404.Runtime.Gameplay
{
    public class SafeNode : MonoBehaviour, IInteractable
    {
        [SerializeField] private float recoveryAmount = 18f;
        [SerializeField] private string prompt = "Stabilize memory";

        public string Prompt => prompt;

        public bool CanInteract(GameObject interactor)
        {
            return true;
        }

        public void Interact(GameObject interactor)
        {
            FindAnyObjectByType<MentalStateSystem>()?.Recover(recoveryAmount);
            FindAnyObjectByType<EnemyDirector>()?.StandDownAll();
            FindAnyObjectByType<AudioStateController>()?.SetState(AudioStateController.MixState.Calm);
            GameFlowManager.Instance?.SaveProgress();
        }
    }
}

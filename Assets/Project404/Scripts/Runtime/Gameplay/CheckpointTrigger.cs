using Project404.Runtime.Core;
using UnityEngine;

namespace Project404.Runtime.Gameplay
{
    public class CheckpointTrigger : MonoBehaviour
    {
        [SerializeField] private string checkpointId = "Default";
        [SerializeField] private bool triggerOnce = true;

        private bool hasTriggered;

        private void OnTriggerEnter(Collider other)
        {
            if (hasTriggered && triggerOnce)
            {
                return;
            }

            if (!other.CompareTag("Player"))
            {
                return;
            }

            GameFlowManager.Instance?.SaveCheckpoint(checkpointId);
            hasTriggered = true;
        }
    }
}

using Project404.Runtime.Core;
using Project404.Runtime.Player;
using UnityEngine;

namespace Project404.Runtime.Gameplay
{
    public class ChaseTrigger : MonoBehaviour
    {
        [SerializeField] private bool triggerOnce = true;
        [SerializeField] private float stressBurst = 14f;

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

            var player = other.GetComponent<PlayerController>();
            if (player == null)
            {
                player = other.GetComponentInParent<PlayerController>();
            }

            if (player == null)
            {
                return;
            }

            FindAnyObjectByType<EnemyDirector>()?.BroadcastPlayerSeen(player.transform);
            FindAnyObjectByType<AudioStateController>()?.SetState(AudioStateController.MixState.Chase);
            FindAnyObjectByType<MentalStateSystem>()?.ApplyStress(stressBurst);
            hasTriggered = true;
        }
    }
}

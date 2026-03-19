using Project404.Runtime.Core;
using UnityEngine;

namespace Project404.Runtime.Gameplay
{
    public class ObjectiveTrigger : MonoBehaviour
    {
        [SerializeField] private string objectiveId;
        [SerializeField] private bool completeObjective = true;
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

            var tracker = GameFlowManager.Instance == null ? null : GameFlowManager.Instance.GetComponent<ObjectiveTracker>();
            if (tracker == null)
            {
                return;
            }

            if (completeObjective)
            {
                tracker.CompleteObjective(objectiveId);
            }
            else
            {
                tracker.ActivateObjective(objectiveId);
            }

            GameFlowManager.Instance?.SaveProgress();
            hasTriggered = true;
        }
    }
}

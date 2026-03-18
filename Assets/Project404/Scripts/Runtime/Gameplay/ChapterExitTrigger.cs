using System;
using Project404.Runtime.Core;
using Project404.Runtime.Interaction;
using UnityEngine;

namespace Project404.Runtime.Gameplay
{
    public class ChapterExitTrigger : MonoBehaviour, IInteractable
    {
        [SerializeField] private string targetChapterId;
        [SerializeField] private string prompt = "Proceed";
        [SerializeField] private string requiredObjectiveId;

        public string Prompt => prompt;

        public bool CanInteract(GameObject interactor)
        {
            if (string.IsNullOrWhiteSpace(requiredObjectiveId))
            {
                return true;
            }

            return GameFlowManager.Instance != null &&
                   GameFlowManager.Instance.GetComponent<ObjectiveTracker>().IsObjectiveCompleted(requiredObjectiveId);
        }

        public void Interact(GameObject interactor)
        {
            GameFlowManager.Instance?.LoadChapterById(targetChapterId);
        }
    }
}

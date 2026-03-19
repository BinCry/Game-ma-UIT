using Project404.Runtime.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Project404.Runtime.UI
{
    public class SimpleHudController : MonoBehaviour
    {
        [SerializeField] private Text chapterLabel;
        [SerializeField] private Text objectiveLabel;
        [SerializeField] private Text interactionLabel;
        [SerializeField] private Slider mentalSlider;
        [SerializeField] private Project404.Runtime.Interaction.InteractionSystem interactionSystem;

        private ObjectiveTracker objectiveTracker;
        private MentalStateSystem mentalStateSystem;

        private void Start()
        {
            var flow = GameFlowManager.Instance;
            if (flow != null)
            {
                objectiveTracker = flow.GetComponent<ObjectiveTracker>();
                mentalStateSystem = flow.GetComponent<MentalStateSystem>();
            }

            interactionSystem ??= FindFirstObjectByType<Project404.Runtime.Interaction.InteractionSystem>();

            if (mentalStateSystem != null)
            {
                mentalStateSystem.StabilityChanged += UpdateMental;
                UpdateMental(mentalStateSystem.CurrentStability);
            }
        }

        private void Update()
        {
            if (chapterLabel != null && GameFlowManager.Instance != null && GameFlowManager.Instance.CurrentChapter != null)
            {
                chapterLabel.text = GameFlowManager.Instance.CurrentChapter.ChapterName;
            }

            if (objectiveLabel != null && objectiveTracker != null)
            {
                var activeObjectives = objectiveTracker.GetActiveObjectives();
                objectiveLabel.text = activeObjectives.Count > 0 ? activeObjectives[0].Title : "No active objective";
            }

            if (interactionLabel != null)
            {
                interactionLabel.text = interactionSystem != null && interactionSystem.CurrentInteractable != null
                    ? interactionSystem.CurrentInteractable.Prompt
                    : string.Empty;
            }
        }

        private void OnDestroy()
        {
            if (mentalStateSystem != null)
            {
                mentalStateSystem.StabilityChanged -= UpdateMental;
            }
        }

        private void UpdateMental(float value)
        {
            if (mentalSlider != null)
            {
                mentalSlider.value = value;
            }
        }
    }
}

using System;
using UnityEngine;
using Project404.Interaction;

namespace Project404.Player
{
    public sealed class PlayerInteractionRaycaster : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField] private PlayerInputRouter inputRouter;
        [SerializeField] private float interactDistance = 2.5f;
        [SerializeField] private LayerMask interactableMask = ~0;

        public string CurrentPrompt { get; private set; } = string.Empty;
        public event Action<string> PromptChanged;

        private void Awake()
        {
            if (viewCamera == null)
            {
                viewCamera = Camera.main;
            }
        }

        private void Update()
        {
            UpdatePrompt();

            if (inputRouter != null && inputRouter.ConsumeInteractPressed())
            {
                TryInteract();
            }
        }

        public bool TryInteract()
        {
            if (!TryGetInteractable(out var interactable, out var context))
            {
                return false;
            }

            if (!interactable.CanInteract(context))
            {
                return false;
            }

            interactable.Interact(context);
            return true;
        }

        private void UpdatePrompt()
        {
            if (!TryGetInteractable(out var interactable, out var context) || interactable is not IInteractionPromptProvider promptProvider)
            {
                SetPrompt(string.Empty);
                return;
            }

            SetPrompt(promptProvider.GetPromptText(context));
        }

        private bool TryGetInteractable(out IInteractable interactable, out InteractionContext context)
        {
            interactable = null;
            context = default;

            if (viewCamera == null)
            {
                return false;
            }

            var ray = new Ray(viewCamera.transform.position, viewCamera.transform.forward);
            if (!Physics.Raycast(ray, out var hit, interactDistance, interactableMask, QueryTriggerInteraction.Collide))
            {
                return false;
            }

            if (!TryResolveInteractable(hit.collider, out interactable))
            {
                return false;
            }

            context = new InteractionContext
            {
                Interactor = gameObject,
                SourceTransform = viewCamera.transform,
                Origin = ray.origin,
                HitPoint = hit.point,
                HitNormal = hit.normal,
                Distance = hit.distance
            };

            return true;
        }

        private static bool TryResolveInteractable(Collider collider, out IInteractable interactable)
        {
            interactable = null;
            var behaviours = collider.GetComponentsInParent<MonoBehaviour>(true);

            for (var index = 0; index < behaviours.Length; index++)
            {
                if (behaviours[index] is IInteractable candidate)
                {
                    interactable = candidate;
                    return true;
                }
            }

            return false;
        }

        private void SetPrompt(string prompt)
        {
            if (CurrentPrompt == prompt)
            {
                return;
            }

            CurrentPrompt = prompt;
            PromptChanged?.Invoke(CurrentPrompt);
        }
    }
}

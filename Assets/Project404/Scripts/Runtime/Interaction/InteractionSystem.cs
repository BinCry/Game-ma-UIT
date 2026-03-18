using Project404.Runtime.Core;
using UnityEngine;

namespace Project404.Runtime.Interaction
{
    public class InteractionSystem : MonoBehaviour
    {
        [SerializeField] private Camera interactionCamera;
        [SerializeField] private float range = 3.5f;
        [SerializeField] private LayerMask layerMask = ~0;

        public IInteractable CurrentInteractable { get; private set; }

        private void Awake()
        {
            if (interactionCamera == null)
            {
                interactionCamera = GetComponentInChildren<Camera>();
            }
        }

        private void Update()
        {
            ResolveTarget();
        }

        public bool TryInteract(GameObject interactor)
        {
            if (CurrentInteractable == null || !CurrentInteractable.CanInteract(interactor))
            {
                return false;
            }

            CurrentInteractable.Interact(interactor);
            return true;
        }

        private void ResolveTarget()
        {
            CurrentInteractable = null;
            if (interactionCamera == null)
            {
                return;
            }

            if (!Physics.Raycast(interactionCamera.transform.position, interactionCamera.transform.forward, out var hit, range, layerMask, QueryTriggerInteraction.Collide))
            {
                return;
            }

            CurrentInteractable = hit.collider.GetComponentInParent<IInteractable>();
        }
    }
}

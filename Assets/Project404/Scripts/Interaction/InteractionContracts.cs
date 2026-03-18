using UnityEngine;

namespace Project404.Interaction
{
    public struct InteractionContext
    {
        public GameObject Interactor;
        public Transform SourceTransform;
        public Vector3 Origin;
        public Vector3 HitPoint;
        public Vector3 HitNormal;
        public float Distance;
    }

    public interface IInteractable
    {
        bool CanInteract(InteractionContext context);
        void Interact(InteractionContext context);
    }

    public interface IInteractionPromptProvider
    {
        string GetPromptText(InteractionContext context);
    }
}

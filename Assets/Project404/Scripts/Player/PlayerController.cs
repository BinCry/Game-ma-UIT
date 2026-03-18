using UnityEngine;

namespace Project404.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] private PlayerInputRouter inputRouter;
        [SerializeField] private Transform cameraPivot;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 4.5f;
        [SerializeField] private float sprintMultiplier = 1.5f;
        [SerializeField] private float crouchMultiplier = 0.65f;
        [SerializeField] private float jumpHeight = 1.1f;
        [SerializeField] private float gravity = -18f;

        [Header("Look")]
        [SerializeField] private float mouseSensitivity = 1f;
        [SerializeField] private float minPitch = -80f;
        [SerializeField] private float maxPitch = 80f;

        [Header("Crouch")]
        [SerializeField] private float standingHeight = 1.8f;
        [SerializeField] private float crouchingHeight = 1.2f;
        [SerializeField] private float heightLerpSpeed = 12f;

        private CharacterController characterController;
        private float verticalVelocity;
        private float pitch;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();

            if (cameraPivot == null)
            {
                cameraPivot = transform;
            }
        }

        private void Update()
        {
            TickLook();
            TickMovement();
            TickCrouch();
        }

        private void TickLook()
        {
            if (inputRouter == null)
            {
                return;
            }

            var lookDelta = inputRouter.Look * mouseSensitivity;
            var yaw = lookDelta.x;
            var pitchDelta = inputRouter.Look.y * mouseSensitivity;

            transform.Rotate(Vector3.up, yaw, Space.World);
            pitch = Mathf.Clamp(pitch - pitchDelta, minPitch, maxPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void TickMovement()
        {
            if (inputRouter == null)
            {
                return;
            }

            var input = inputRouter.Move;
            var moveDirection = transform.right * input.x + transform.forward * input.y;
            var currentSpeed = moveSpeed;

            if (inputRouter.SprintHeld)
            {
                currentSpeed *= sprintMultiplier;
            }

            if (inputRouter.CrouchHeld)
            {
                currentSpeed *= crouchMultiplier;
            }

            if (characterController.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            if (inputRouter.ConsumeJumpPressed() && characterController.isGrounded)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            verticalVelocity += gravity * Time.deltaTime;

            var motion = moveDirection * (currentSpeed * Time.deltaTime);
            motion.y = verticalVelocity * Time.deltaTime;
            characterController.Move(motion);
        }

        private void TickCrouch()
        {
            var targetHeight = inputRouter != null && inputRouter.CrouchHeld ? crouchingHeight : standingHeight;
            characterController.height = Mathf.Lerp(characterController.height, targetHeight, Time.deltaTime * heightLerpSpeed);
        }
    }
}

using Project404.Runtime.Core;
using Project404.Runtime.Interaction;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project404.Runtime.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CharacterController characterController;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private InteractionSystem interactionSystem;
        [SerializeField] private PhoneTerminalSystem phoneTerminalSystem;
        [SerializeField] private Light flashlight;

        [Header("Movement")]
        [SerializeField] private float walkSpeed = 3.8f;
        [SerializeField] private float sprintSpeed = 6.2f;
        [SerializeField] private float crouchSpeed = 2.3f;
        [SerializeField] private float gravity = -25f;
        [SerializeField] private float lookSensitivity = 0.16f;
        [SerializeField] private float standingHeight = 1.8f;
        [SerializeField] private float crouchHeight = 1.2f;

        private InputAction moveAction;
        private InputAction lookAction;
        private InputAction sprintAction;
        private InputAction crouchAction;
        private InputAction interactAction;
        private float verticalVelocity;
        private float pitch;
        private GameSettingsService settingsService;

        public Camera PlayerCamera => playerCamera;

        private void Awake()
        {
            characterController ??= GetComponent<CharacterController>();
            playerCamera ??= GetComponentInChildren<Camera>();
            interactionSystem ??= GetComponent<InteractionSystem>();
            phoneTerminalSystem ??= FindAnyObjectByType<PhoneTerminalSystem>();
            settingsService = GameFlowManager.Instance == null ? null : GameFlowManager.Instance.GetComponent<GameSettingsService>();

            if (inputActions != null)
            {
                moveAction = inputActions.FindAction("Move", true);
                lookAction = inputActions.FindAction("Look", true);
                sprintAction = inputActions.FindAction("Sprint", false);
                crouchAction = inputActions.FindAction("Crouch", false);
                interactAction = inputActions.FindAction("Interact", false);
            }
        }

        private void OnEnable()
        {
            inputActions?.Enable();
            LockCursor(true);
        }

        private void OnDisable()
        {
            inputActions?.Disable();
            LockCursor(false);
        }

        private void Update()
        {
            var isPaused = GameFlowManager.Instance != null && GameFlowManager.Instance.IsPaused;
            var terminalOpen = phoneTerminalSystem != null && phoneTerminalSystem.IsOpen;
            LockCursor(!terminalOpen && !isPaused);

            if (isPaused)
            {
                return;
            }

            HandleLook();
            HandleMovement();
            HandleActions();
        }

        public void Teleport(Vector3 position, Quaternion rotation)
        {
            if (characterController != null)
            {
                characterController.enabled = false;
            }

            transform.SetPositionAndRotation(position, rotation);
            verticalVelocity = 0f;

            if (characterController != null)
            {
                characterController.enabled = true;
            }
        }

        private void HandleLook()
        {
            if (lookAction == null || playerCamera == null || (phoneTerminalSystem != null && phoneTerminalSystem.IsOpen))
            {
                return;
            }

            settingsService ??= GameFlowManager.Instance == null ? null : GameFlowManager.Instance.GetComponent<GameSettingsService>();
            var look = lookAction.ReadValue<Vector2>() * lookSensitivity * (settingsService == null ? 1f : settingsService.GetLookSensitivityMultiplier());
            pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
            transform.Rotate(Vector3.up, look.x);
            playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void HandleMovement()
        {
            if (moveAction == null || (phoneTerminalSystem != null && phoneTerminalSystem.IsOpen))
            {
                return;
            }

            var moveInput = moveAction.ReadValue<Vector2>();
            var isCrouching = crouchAction != null && crouchAction.IsPressed();
            var targetHeight = isCrouching ? crouchHeight : standingHeight;
            characterController.height = Mathf.Lerp(characterController.height, targetHeight, Time.deltaTime * 10f);

            var speed = isCrouching
                ? crouchSpeed
                : sprintAction != null && sprintAction.IsPressed()
                    ? sprintSpeed
                    : walkSpeed;

            var move = transform.right * moveInput.x + transform.forward * moveInput.y;
            if (characterController.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            verticalVelocity += gravity * Time.deltaTime;
            move.y = verticalVelocity;
            characterController.Move(move * (speed * Time.deltaTime));
        }

        private void HandleActions()
        {
            if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            {
                phoneTerminalSystem?.Toggle();
                return;
            }

            if (phoneTerminalSystem != null && phoneTerminalSystem.IsOpen)
            {
                return;
            }

            if (interactAction != null && interactAction.WasPressedThisFrame())
            {
                interactionSystem?.TryInteract(gameObject);
            }

            if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame && flashlight != null)
            {
                flashlight.enabled = !flashlight.enabled;
            }
        }

        private static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}

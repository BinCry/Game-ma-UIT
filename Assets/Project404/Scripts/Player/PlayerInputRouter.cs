using UnityEngine;
using UnityEngine.InputSystem;

namespace Project404.Player
{
    public sealed class PlayerInputRouter : MonoBehaviour
    {
        [Header("Actions")]
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference lookAction;
        [SerializeField] private InputActionReference sprintAction;
        [SerializeField] private InputActionReference crouchAction;
        [SerializeField] private InputActionReference jumpAction;
        [SerializeField] private InputActionReference interactAction;
        [SerializeField] private InputActionReference menuAction;
        [SerializeField] private InputActionReference terminalAction;

        public Vector2 Move { get; private set; }
        public Vector2 Look { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool CrouchHeld { get; private set; }
        public bool MenuPressedThisFrame { get; private set; }
        public bool TerminalPressedThisFrame { get; private set; }

        private bool jumpPressedThisFrame;
        private bool interactPressedThisFrame;

        private void OnEnable()
        {
            EnableAction(moveAction);
            EnableAction(lookAction);
            EnableAction(sprintAction);
            EnableAction(crouchAction);
            EnableAction(jumpAction);
            EnableAction(interactAction);
            EnableAction(menuAction);
            EnableAction(terminalAction);
        }

        private void OnDisable()
        {
            DisableAction(moveAction);
            DisableAction(lookAction);
            DisableAction(sprintAction);
            DisableAction(crouchAction);
            DisableAction(jumpAction);
            DisableAction(interactAction);
            DisableAction(menuAction);
            DisableAction(terminalAction);
        }

        private void Update()
        {
            Move = ReadVector2(moveAction);
            Look = ReadVector2(lookAction);
            SprintHeld = ReadButton(sprintAction);
            CrouchHeld = ReadButton(crouchAction);

            if (ReadPressedThisFrame(jumpAction))
            {
                jumpPressedThisFrame = true;
            }

            if (ReadPressedThisFrame(interactAction))
            {
                interactPressedThisFrame = true;
            }

            MenuPressedThisFrame = ReadPressedThisFrame(menuAction);
            TerminalPressedThisFrame = ReadPressedThisFrame(terminalAction);
        }

        public bool ConsumeJumpPressed()
        {
            var pressed = jumpPressedThisFrame;
            jumpPressedThisFrame = false;
            return pressed;
        }

        public bool ConsumeInteractPressed()
        {
            var pressed = interactPressedThisFrame;
            interactPressedThisFrame = false;
            return pressed;
        }

        private static void EnableAction(InputActionReference actionReference)
        {
            actionReference?.action?.Enable();
        }

        private static void DisableAction(InputActionReference actionReference)
        {
            actionReference?.action?.Disable();
        }

        private static Vector2 ReadVector2(InputActionReference actionReference)
        {
            if (actionReference?.action == null)
            {
                return Vector2.zero;
            }

            return actionReference.action.ReadValue<Vector2>();
        }

        private static bool ReadButton(InputActionReference actionReference)
        {
            return actionReference?.action != null && actionReference.action.IsPressed();
        }

        private static bool ReadPressedThisFrame(InputActionReference actionReference)
        {
            return actionReference?.action != null && actionReference.action.WasPressedThisFrame();
        }
    }
}

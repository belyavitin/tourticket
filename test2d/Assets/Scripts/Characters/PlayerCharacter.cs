using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{
    [RequireComponent(typeof(PlayerMovementBehavior))]
    [RequireComponent(typeof(PlayerJumpBehaviour))]
    public class PlayerCharacter : AbstractGameplayActionsProcessor, IRespawnable
    {
        private PlayerControls playerControls;
        private PlayerMovementBehavior normalMovement;
        private PlayerJumpBehaviour normalJump;
        private IPlayerMovement movement;
        private IPlayerJump jump;

        private Vector3 startPosition;

        private void Awake()
        {
            startPosition = transform.position;

            playerControls = new PlayerControls();
            playerControls.Gameplay.SetCallbacks(this);

            movement = normalMovement = GetComponent<PlayerMovementBehavior>();
            jump = normalJump = GetComponent<PlayerJumpBehaviour>();
        }

        private void OnDestroy()
        {
            playerControls.Gameplay.RemoveCallbacks(this);
            playerControls = null;
        }

        private void OnEnable()
        {
            playerControls.Enable();
        }

        public void Respawn()
        {
            transform.position = startPosition;
        }

        private void OnDisable()
        {
            playerControls.Disable();
        }

        public override void OnMoveRight(InputAction.CallbackContext context)
        {
            movement?.OnMoveRight(context.action.IsPressed());
        }

        public override void OnMoveLeft(InputAction.CallbackContext context)
        {
            movement?.OnMoveLeft(context.action.IsPressed());
        }

        public override void OnJump(InputAction.CallbackContext context)
        {
            jump?.OnJump(context.action.IsPressed());
        }
    }
}
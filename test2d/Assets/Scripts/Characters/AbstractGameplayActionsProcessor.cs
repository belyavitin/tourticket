using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{
    public abstract class AbstractGameplayActionsProcessor : MonoBehaviour, PlayerControls.IGameplayActions
    {
        private PlayerControls playerControls;

        private void Awake()
        {
            playerControls = new PlayerControls();
            playerControls.Gameplay.SetCallbacks(this);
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

        private void OnDisable()
        {
            playerControls.Disable();
        }

        public abstract void OnJump(InputAction.CallbackContext context);
        public abstract void OnMoveLeft(InputAction.CallbackContext context);
        public abstract void OnMoveRight(InputAction.CallbackContext context);
    }
}
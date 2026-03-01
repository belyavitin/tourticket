using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{
    public class MovementHint : AbstractGameplayActionsProcessor
    {
        [SerializeField]
        TMP_Text left, right, jump;
        [SerializeField]
        Color on = Color.white, off = Color.black;


        // we could do separate classes here too but honestly it's just an extra

        public override void OnJump(InputAction.CallbackContext context)
        {
            jump.color = (context.action.IsPressed()) ? on : off;
        }

        public override void OnMoveLeft(InputAction.CallbackContext context)
        {
            left.color = (context.action.IsPressed()) ? on : off;
        }

        public override void OnMoveRight(InputAction.CallbackContext context)
        {
            right.color = (context.action.IsPressed()) ? on : off;
        }
    }
}
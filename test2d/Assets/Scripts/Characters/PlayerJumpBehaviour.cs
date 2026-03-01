using UnityEngine;

namespace Game
{
    public class PlayerJumpBehaviour : AbstractPlayerMovement, IPlayerJump, IRespawnable
    {
        [SerializeField]
        private float JumpInitialImpulse = 1;
        [SerializeField]
        private float JumpFloatForce = 1;

        float CurrentJumpForce = 0;
        bool queueJump = false;

        protected override void DoMovement(bool isAllowed)
        {
            if (queueJump && isAllowed)
            {
                rigidbody.AddForceY(JumpInitialImpulse, ForceMode2D.Impulse);
            }

            if (!isAllowed)
                rigidbody.AddForceY(CurrentJumpForce);
        }

        public void OnJump(bool isPressed)
        {
            if (isPressed)
            {
                queueJump = true;
                CurrentJumpForce = JumpFloatForce;
            }
            else
            {
                queueJump = false;
                CurrentJumpForce = 0;
            }
        }

        public void Respawn()
        {
            CurrentJumpForce = 0;
            queueJump = false;
            rigidbody.linearVelocity = Vector2.zero;
        }

        protected override bool CheckPoint(ContactPoint2D point)
        {
            return point.normal.normalized.y >= 0.4f;
        }
    }
}
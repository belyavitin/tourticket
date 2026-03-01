using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// allows to tweak a little jump in mid-air (using sheer force of will, I guess) - it's standard for platformers
    /// </summary>
    public class PlayerMovementBehavior : AbstractPlayerMovement, IPlayerMovement, IRespawnable
    {
        [SerializeField, Tooltip("world units per second")]
        private float MoveForce = 120;
        [SerializeField, Tooltip("tweak this to give more or less control while falling")]
        private float MoveInAirForceMultiplier = 0.2f;
        [SerializeField, Tooltip("world units per second")]
        private float MaxVelocity = 3;
        [SerializeField, Tooltip("tweak this if you want to jump when sliding off the ledge")]
        private float MaxContactAngle = 60;

        private float MinNormalY;

        bool CurrentLeftIntent = false;
        bool CurrentRightIntent = false;

        protected override void Awake()
        {
            base.Awake();
            Validate();
        }

        protected override void DoMovement(bool isAllowed)
        {
            float runDirection = (CurrentRightIntent ? 1 : 0) - (CurrentLeftIntent ? 1 : 0);

            float runForce = runDirection * MoveForce;

            if (!isAllowed)
                runForce *= MoveInAirForceMultiplier;

            // we still need to allow movement in another direction even if max velocity is reached

            var nextVelocity = rigidbody.linearVelocityX + runForce * Time.fixedDeltaTime / rigidbody.mass;
            if (MaxVelocity >= Mathf.Abs(nextVelocity))
            {
                rigidbody.AddForceX(runForce);
            }
            else
            {
                var leftovers = MaxVelocity * runDirection - rigidbody.linearVelocityX;
                rigidbody.AddForceX(leftovers);

            }
        }

        /// <summary> player can run if the ground is remotely horizontal and under it's feet </summary>
        protected override bool CheckPoint(ContactPoint2D point)
        {
            return point.normal.y >= MinNormalY
                && point.point.y < rigidbody.position.y;
        }

        public void OnMoveRight(bool isPressed)
        {
            CurrentRightIntent = isPressed;
        }

        public void OnMoveLeft(bool isPressed)
        {
            CurrentLeftIntent = isPressed;
        }

        public void Respawn()
        {
            CurrentLeftIntent = false;
            CurrentRightIntent = false;
        }

        #region some validation for optimization and to show trigonometry usage lol
        private float _lastContactAngle = 0;
        private void OnValidate()
        {
            if (_lastContactAngle != MaxContactAngle)
            {
                _lastContactAngle = MaxContactAngle;
                Validate();
            }

        }

        private void Validate()
        {
            MinNormalY = Vector2.up.y * Mathf.Cos(MaxContactAngle);
        }
        #endregion
    }
}
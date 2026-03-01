using UnityEngine;

namespace Game
{
    /// <summary>
    /// Mainly for better readability and future expansion
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class AbstractPlayerMovement : MonoBehaviour
    {
        protected new Rigidbody2D rigidbody;

        private ContactFilter2D groundFilter = new ContactFilter2D();
        private ContactPoint2D[] groundPoints = new ContactPoint2D[10];
        bool isAllowed = false;

        protected virtual void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();
        }

        protected virtual void FixedUpdate()
        {
            bool isAllowedNow = false;
            int groundCount = rigidbody.GetContacts(groundFilter, groundPoints);
            for (int i = 0; i < groundCount; i++)
            {
                ContactPoint2D curr = groundPoints[i];
                bool thisIsAllowed = CheckPoint(curr);
                isAllowedNow |= thisIsAllowed;
            }
            isAllowed = isAllowedNow;
            DoMovement(isAllowed);
        }

        protected abstract void DoMovement(bool isAllowed);
        protected abstract bool CheckPoint(ContactPoint2D point);
    }
}
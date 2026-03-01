using UnityEngine;

namespace Game
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(IRespawnable))]
    public class Respawner : MonoBehaviour
    {
        private new Rigidbody2D rigidbody;
        private IRespawnable[] respawnable;

        [SerializeField]
        private ContactFilter2D respawnFilter = new ContactFilter2D();
        private Collider2D[] results = new Collider2D[10];

        private void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();

            respawnable = GetComponents<IRespawnable>();

            respawnFilter.useTriggers = true;
            respawnFilter.SetLayerMask(LayerMask.GetMask(LayerNames.Respawn));
        }

        void FixedUpdate()
        {
            int? count = rigidbody?.Overlap(respawnFilter, results);
            if (count.HasValue && count.Value > 0)
                if (respawnable != null)
                    foreach (var r in respawnable)
                        r?.Respawn();

        }
    }
}
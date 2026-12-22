using UnityEngine;

namespace ZombieGame
{
    [RequireComponent(typeof(CircleCollider2D))]
    public sealed class CoinPickup : MonoBehaviour
    {
        private MatchController match;
        private bool collected;

        public float Radius => GetComponent<CircleCollider2D>().radius;

        public void Initialize(MatchController controller) => match = controller;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (collected || !other.TryGetComponent<PlayerMovement>(out _) ||
                match == null || !match.TryCollectCoin())
                return;

            collected = true;
            Destroy(gameObject);
        }
    }
}

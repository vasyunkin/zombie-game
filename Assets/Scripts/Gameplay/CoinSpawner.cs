using UnityEngine;

namespace ZombieGame
{
    public sealed class CoinSpawner : MonoBehaviour
    {
        [SerializeField] private Arena arena;
        [SerializeField] private CoinPickup prefab;
        [SerializeField, Min(0.1f)] private float spawnInterval = 5f;

        private double lastAttemptTime;

        public void Tick(double matchTime, MatchController match)
        {
            if (matchTime - lastAttemptTime < spawnInterval)
                return;

            lastAttemptTime = matchTime;
            float radius = prefab.Radius;
            Vector2 position = arena.Center + Random.insideUnitCircle * (arena.Radius - radius);
            if (Physics2D.OverlapCircle(position, radius, Physics2D.AllLayers) != null)
                return;

            var coin = Instantiate(prefab, position, Quaternion.identity);
            coin.Initialize(match);
        }
    }
}

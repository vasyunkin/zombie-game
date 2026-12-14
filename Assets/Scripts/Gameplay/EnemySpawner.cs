using UnityEngine;

namespace ZombieGame
{
    public sealed class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private EnemyFactory factory;
        [SerializeField] private Arena arena;
        [SerializeField] private GameConfig config;

        private double lastAttemptTime;
        private double matchTime;

        public static int DifficultyAt(double activeSeconds)
        {
            const int firstIncrease = 60;
            const int stepSeconds = 30;
            const int maxLevel = 7;

            if (activeSeconds < firstIncrease)
                return 0;
            return Mathf.Min(maxLevel, 1 + (int)((activeSeconds - firstIncrease) / stepSeconds));
        }

        public static float IntervalAt(GameConfig config, double activeSeconds)
        {
            return Mathf.Max(config.minSpawnInterval,
                config.spawnInterval - DifficultyAt(activeSeconds) * config.spawnIntervalDecreasePerStep);
        }

        private void Update()
        {
            matchTime += Time.deltaTime;
            if (matchTime - lastAttemptTime < IntervalAt(config, matchTime))
                return;

            lastAttemptTime = matchTime;
            if (config.spawnProbability <= 0f || Random.value > config.spawnProbability)
                return;

            float angle = Random.Range(0f, 2f * Mathf.PI);
            float radius = factory.EnemyRadius;
            Vector2 position = arena.Center +
                new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (arena.Radius - radius);

            if (Physics2D.OverlapCircle(position, radius) == null)
                factory.Create(position);
        }
    }
}

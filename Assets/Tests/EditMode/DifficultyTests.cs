using NUnit.Framework;
using UnityEngine;

namespace ZombieGame.Tests
{
    public sealed class DifficultyTests
    {
        [Test]
        public void DifficultyFollowsTheScheduleAndRespectsTheMinimum()
        {
            var config = ScriptableObject.CreateInstance<GameConfig>();
            try
            {
                Assert.That(EnemySpawner.DifficultyAt(0), Is.Zero);
                Assert.That(EnemySpawner.DifficultyAt(59.99), Is.Zero);
                for (int level = 1; level <= 7; level++)
                {
                    int threshold = 60 + (level - 1) * 30;
                    Assert.That(EnemySpawner.DifficultyAt(threshold - 0.01), Is.EqualTo(level - 1));
                    Assert.That(EnemySpawner.DifficultyAt(threshold), Is.EqualTo(level));
                    Assert.That(EnemySpawner.IntervalAt(config, threshold),
                        Is.LessThan(EnemySpawner.IntervalAt(config, threshold - 0.01)));
                }

                Assert.That(EnemySpawner.IntervalAt(config, 400), Is.EqualTo(EnemySpawner.IntervalAt(config, 240)));
                config.spawnIntervalDecreasePerStep = config.spawnInterval;
                Assert.That(EnemySpawner.IntervalAt(config, 240), Is.EqualTo(config.minSpawnInterval));
            }
            finally
            {
                Object.DestroyImmediate(config);
            }
        }
    }
}

using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ZombieGame.Tests
{
    public sealed class EnemyPlayTests
    {
        [UnityTest]
        public IEnumerator FirstEnemySpawnsAtTheEdgeAndPursuesThePlayer()
        {
            yield return SceneManager.LoadSceneAsync("Game");
            var arena = Object.FindFirstObjectByType<Arena>();
            var config = Resources.FindObjectsOfTypeAll<GameConfig>()[0];
            float previousProbability = config.spawnProbability;
            float previousInterval = config.spawnInterval;

            try
            {
                config.spawnProbability = 1f;
                config.spawnInterval = 0.15f;
                Assert.That(Object.FindFirstObjectByType<Enemy>(), Is.Null);

                Enemy enemy = null;
                float deadline = Time.realtimeSinceStartup + 3f;
                while (enemy == null && Time.realtimeSinceStartup < deadline)
                {
                    yield return null;
                    enemy = Object.FindFirstObjectByType<Enemy>();
                }

                Assert.That(enemy, Is.Not.Null);
                Assert.That(Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
                config.spawnInterval = 60f;

                var body = enemy.GetComponent<Rigidbody2D>();
                float radius = enemy.GetComponent<CircleCollider2D>().radius;
                float spawnDistance = (body.position - arena.Center).magnitude;
                Assert.That(spawnDistance, Is.EqualTo(arena.Radius - radius).Within(0.1f));
                yield return new WaitForFixedUpdate();
                yield return new WaitForFixedUpdate();
                Assert.That((body.position - arena.Center).magnitude, Is.LessThan(spawnDistance));
            }
            finally
            {
                config.spawnProbability = previousProbability;
                config.spawnInterval = previousInterval;
            }
        }
    }
}

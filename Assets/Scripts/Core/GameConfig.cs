using UnityEngine;

namespace ZombieGame
{
    [CreateAssetMenu(menuName = "zombie-game/Game Config")]
    public sealed class GameConfig : ScriptableObject
    {
        [Min(1f)] public float arenaRadius = 9f;
        [Min(0.01f)] public float playerSpeed = 5f;
        [Min(0.01f)] public float enemySpeed = 4f;
        [Min(1)] public int enemyMaxHealth = 3;
        [Min(1)] public int flamethrowerDamage = 1;
        [Min(0.01f)] public float flamethrowerRange = 3.3f;
        [Range(0.01f, 360f)] public float flamethrowerAngle = 65f;
        [Min(0.01f)] public float damageInterval = 0.3f;
        [Range(0f, 1f)] public float spawnProbability = 0.85f;
        [Min(0.01f)] public float spawnInterval = 1.8f;
        [Min(0.01f)] public float minSpawnInterval = 0.5f;
        [Min(0.01f)] public float spawnIntervalDecreasePerStep = 0.175f;

        private void OnValidate()
        {
            playerSpeed = Mathf.Max(0.02f, playerSpeed);
            enemySpeed = Mathf.Clamp(enemySpeed, 0.01f, playerSpeed - 0.01f);
            minSpawnInterval = Mathf.Min(minSpawnInterval, spawnInterval);
        }
    }
}

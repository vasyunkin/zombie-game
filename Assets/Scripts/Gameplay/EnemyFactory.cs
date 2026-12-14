using UnityEngine;

namespace ZombieGame
{
    public sealed class EnemyFactory : MonoBehaviour
    {
        [SerializeField] private Enemy prefab;
        [SerializeField] private Arena arena;
        [SerializeField] private Rigidbody2D player;
        [SerializeField] private GameConfig config;

        public float EnemyRadius => prefab.GetComponent<CircleCollider2D>().radius;

        public Enemy Create(Vector2 position)
        {
            Enemy enemy = Instantiate(prefab, position, Quaternion.identity);
            enemy.Initialize(arena, player, config);
            return enemy;
        }
    }
}

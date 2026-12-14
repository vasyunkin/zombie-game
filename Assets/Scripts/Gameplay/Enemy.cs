using UnityEngine;

namespace ZombieGame
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public sealed class Enemy : MonoBehaviour
    {
        private Arena arena;
        private Rigidbody2D player;
        private Rigidbody2D body;
        private CircleCollider2D shape;
        private float speed;

        public void Initialize(Arena arena, Rigidbody2D player, GameConfig config)
        {
            this.arena = arena;
            this.player = player;
            speed = config.enemySpeed;
            body = GetComponent<Rigidbody2D>();
            shape = GetComponent<CircleCollider2D>();
        }

        private void FixedUpdate()
        {
            Vector2 position = arena.Constrain(body.position, shape.radius);
            if (position != body.position)
                body.position = position;

            Vector2 step = (player.position - position).normalized * (speed * Time.fixedDeltaTime);
            body.linearVelocity = (arena.Constrain(position + step, shape.radius) - position) / Time.fixedDeltaTime;
        }
    }
}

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
        private GameConfig config;
        private EnemyHealth health;
        private SpriteRenderer visual;
        private Color normalColor;
        private double flashUntil;

        public Vector2 Position => body.position;
        public bool IsAlive => health.IsAlive;

        public void Initialize(Arena arena, Rigidbody2D player, GameConfig config)
        {
            this.arena = arena;
            this.player = player;
            this.config = config;
            speed = config.enemySpeed;
            health = new EnemyHealth(config.enemyMaxHealth);
            visual = GetComponentInChildren<SpriteRenderer>();
            normalColor = visual.color;
            body = GetComponent<Rigidbody2D>();
            shape = GetComponent<CircleCollider2D>();
        }

        public bool TryHit(double matchTime)
        {
            if (!health.TryHit(config.flamethrowerDamage, config.damageInterval, matchTime))
                return false;

            if (IsAlive)
            {
                flashUntil = matchTime + 0.12;
                visual.color = Color.Lerp(normalColor, Color.white, 0.8f);
            }
            else
            {
                shape.enabled = false;
                body.simulated = false;
                enabled = false;
                Destroy(gameObject);
            }

            return true;
        }

        private void Update()
        {
            if (visual.color != normalColor && Time.timeAsDouble >= flashUntil)
                visual.color = normalColor;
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

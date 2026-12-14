using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace ZombieGame
{
    public sealed class Flamethrower : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private ParticleSystem flame;
        [SerializeField] private Sprite circle;

        private const float ParticlesPerSecond = 100f;
        private readonly List<Collider2D> targets = new();
        private Vector2 aim = Vector2.right;
        private float particlesToEmit;
        private bool waitForMouseRelease;

        public event Action EnemyKilled;

        public void SuppressUntilRelease() => waitForMouseRelease = true;

        private void Update()
        {
            var mouse = Mouse.current;
            if (Time.timeScale == 0f || mouse == null || !mouse.leftButton.isPressed)
            {
                particlesToEmit = 0f;
                waitForMouseRelease = false;
                return;
            }

            if (waitForMouseRelease)
                return;

            Vector2 origin = transform.position;
            Vector2 cursor = worldCamera.ScreenToWorldPoint(mouse.position.ReadValue());
            Vector2 direction = cursor - origin;
            if (direction.sqrMagnitude > 0.000001f)
                aim = direction.normalized;

            float halfAngle = config.flamethrowerAngle * 0.5f;
            float minimumDot = Mathf.Cos(halfAngle * Mathf.Deg2Rad);
            Physics2D.OverlapCircle(origin, config.flamethrowerRange, ContactFilter2D.noFilter, targets);

            foreach (var target in targets)
            {
                if (!target.TryGetComponent(out Enemy enemy))
                    continue;

                Vector2 offset = enemy.Position - origin;
                if (offset.sqrMagnitude > config.flamethrowerRange * config.flamethrowerRange ||
                    (offset.sqrMagnitude > 0f && Vector2.Dot(aim, offset.normalized) + 0.000001f < minimumDot))
                    continue;

                if (!enemy.TryHit(Time.timeAsDouble))
                    continue;

                CombatFeedback.ShowDamage(enemy.Position, config.flamethrowerDamage);
                if (!enemy.IsAlive)
                {
                    CombatFeedback.ShowDeath(enemy.Position, circle);
                    EnemyKilled?.Invoke();
                }
            }

            EmitFlame(origin, halfAngle);
        }

        private void EmitFlame(Vector2 origin, float halfAngle)
        {
            const float speed = 10f;
            particlesToEmit += ParticlesPerSecond * Time.deltaTime;
            int count = Mathf.FloorToInt(particlesToEmit);
            particlesToEmit -= count;

            for (int i = 0; i < count; i++)
            {
                var direction = Quaternion.Euler(0f, 0f, Random.Range(-halfAngle, halfAngle)) * aim;
                var particle = new ParticleSystem.EmitParams
                {
                    position = origin,
                    velocity = direction * speed,
                    startLifetime = config.flamethrowerRange / speed,
                    startSize = Random.Range(0.13f, 0.26f),
                    startColor = Color.Lerp(new Color32(233, 163, 78, 255), new Color32(248, 208, 125, 255), Random.value)
                };
                flame.Emit(particle, 1);
            }
        }
    }
}

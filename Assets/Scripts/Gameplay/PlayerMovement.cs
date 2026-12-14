using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ZombieGame
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private Arena arena;
        [SerializeField] private GameConfig config;
        private Rigidbody2D body;
        private CircleCollider2D shape;

        public event Action HitByEnemy;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            shape = GetComponent<CircleCollider2D>();
            body.position = arena.Center;
        }

        private void FixedUpdate()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            var input = new Vector2(
                (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f),
                (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f));
            var step = input.normalized * (config.playerSpeed * Time.fixedDeltaTime);
            body.MovePosition(arena.Constrain(body.position + step, shape.radius));
        }

        private void OnCollisionEnter2D(Collision2D hit)
        {
            if (hit.gameObject.TryGetComponent(out Enemy enemy) && enemy.IsAlive)
                HitByEnemy?.Invoke();
        }
    }
}

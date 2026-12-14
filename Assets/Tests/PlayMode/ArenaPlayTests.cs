using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ZombieGame.Tests
{
    public sealed class ArenaPlayTests
    {
        [UnityTest]
        public IEnumerator PlayerStartsAtCenterAndMovesAlongTheBoundary()
        {
            yield return SceneManager.LoadSceneAsync("Game");
            var player = Object.FindFirstObjectByType<PlayerMovement>();
            var arena = Object.FindFirstObjectByType<Arena>();
            var body = player.GetComponent<Rigidbody2D>();
            var shape = player.GetComponent<CircleCollider2D>();
            var keyboard = InputSystem.AddDevice<Keyboard>();

            var simulationMode = Physics2D.simulationMode;
            Physics2D.simulationMode = SimulationMode2D.Script;

            try
            {
                Assert.That(body.position, Is.EqualTo(arena.Center));
                Assert.That(Camera.main.orthographicSize, Is.GreaterThan(arena.Radius));

                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W, Key.D));
                InputSystem.Update();
                keyboard.MakeCurrent();
                Assert.That(keyboard.wKey.isPressed && keyboard.dKey.isPressed, Is.True);
                Vector2 start = body.position;
                player.SendMessage("FixedUpdate");
                Physics2D.Simulate(Time.fixedDeltaTime);
                Vector2 step = body.position - start;
                Assert.That(step.x, Is.EqualTo(step.y).Within(0.001f));
                Assert.That(step.magnitude, Is.EqualTo(5f * Time.fixedDeltaTime).Within(0.001f));

                float limit = arena.Radius - shape.radius;
                body.position = arena.Center + Vector2.right * limit;
                player.SendMessage("FixedUpdate");
                Physics2D.Simulate(Time.fixedDeltaTime);
                Assert.That((body.position - arena.Center).magnitude, Is.LessThanOrEqualTo(limit + 0.001f));
                Assert.That(body.position.y, Is.GreaterThan(arena.Center.y));
            }
            finally
            {
                Physics2D.simulationMode = simulationMode;
                InputSystem.RemoveDevice(keyboard);
            }
        }
    }
}

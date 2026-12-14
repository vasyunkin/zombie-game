using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ZombieGame.Tests
{
    public sealed class CombatPlayTests
    {
        [UnityTest]
        public IEnumerator SectorHitsBothTargetsWithoutCoverAndLeavesOutsideTargetAlone()
        {
            yield return SceneManager.LoadSceneAsync("Game");
            var weapon = Object.FindFirstObjectByType<Flamethrower>();
            var factory = Object.FindFirstObjectByType<EnemyFactory>();
            var config = Resources.FindObjectsOfTypeAll<GameConfig>()[0];
            var mouse = InputSystem.AddDevice<Mouse>();
            int originalDamage = config.flamethrowerDamage;

            try
            {
                config.flamethrowerDamage = config.enemyMaxHealth;
                var front = factory.Create(Vector2.right);
                var back = factory.Create(Vector2.right * 2f);
                var outside = factory.Create(Vector2.up * 2f);
                Physics2D.SyncTransforms();

                int kills = 0;
                weapon.EnemyKilled += () => kills++;
                Vector2 cursor = Camera.main.WorldToScreenPoint(Vector3.right * 4f);
                var state = new MouseState { position = cursor };
                InputSystem.QueueStateEvent(mouse, state);
                InputSystem.Update();
                mouse.MakeCurrent();
                weapon.SendMessage("Update");
                Assert.That(kills, Is.Zero);

                InputSystem.QueueStateEvent(mouse, state.WithButton(MouseButton.Left));
                InputSystem.Update();
                weapon.SendMessage("Update");
                weapon.SendMessage("Update");
                Assert.That(kills, Is.EqualTo(2));
                Assert.That(front.GetComponent<CircleCollider2D>().enabled, Is.False);
                Assert.That(back.IsAlive, Is.False);
                Assert.That(outside.IsAlive, Is.True);
                Assert.That(Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None), Has.Length.EqualTo(2));
            }
            finally
            {
                config.flamethrowerDamage = originalDamage;
                InputSystem.RemoveDevice(mouse);
            }
        }
    }
}

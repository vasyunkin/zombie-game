using NUnit.Framework;

namespace ZombieGame.Tests
{
    public sealed class DamageTests
    {
        [Test]
        public void TargetsKeepIndependentCooldownsAcrossSeparateHits()
        {
            var first = new EnemyHealth(3);
            var second = new EnemyHealth(3);
            const double interval = 0.5;
            Assert.That(first.TryHit(1, interval, 0), Is.True);
            Assert.That(first.TryHit(1, interval, 0.49), Is.False);
            Assert.That(second.TryHit(1, interval, 0.49), Is.True);
            Assert.That(first.TryHit(1, interval, 0.5), Is.True);
            Assert.That(second.TryHit(1, interval, 0.5), Is.False);
            Assert.That(first.IsAlive, Is.True);
            Assert.That(first.TryHit(1, interval, 1), Is.True);
            Assert.That(first.IsAlive, Is.False);
            Assert.That(first.TryHit(1, interval, 2), Is.False);
        }
    }
}

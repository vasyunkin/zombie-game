namespace ZombieGame
{
    public sealed class EnemyHealth
    {
        private int remaining;
        private double nextAllowedHit;

        public EnemyHealth(int maxHealth)
        {
            remaining = maxHealth;
            nextAllowedHit = double.NegativeInfinity;
        }

        public bool IsAlive => remaining > 0;

        public bool TryHit(int damage, double interval, double matchTime)
        {
            if (!IsAlive || matchTime < nextAllowedHit)
                return false;

            remaining -= damage;
            nextAllowedHit = matchTime + interval;
            return true;
        }
    }
}

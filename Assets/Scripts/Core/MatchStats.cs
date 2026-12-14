using System;

namespace ZombieGame
{
    [Serializable]
    public struct MatchResult
    {
        public double seconds;
        public int kills;

        public MatchResult(double seconds, int kills)
        {
            this.seconds = seconds;
            this.kills = kills;
        }
    }

    public sealed class MatchStats
    {
        public double Seconds { get; private set; }
        public int Kills { get; private set; }
        public MatchResult Result => new(Seconds, Kills);

        public bool Advance(float deltaTime)
        {
            double previousSecond = Math.Floor(Seconds);
            Seconds += deltaTime;
            return Math.Floor(Seconds) != previousSecond;
        }

        public void AddKill() => Kills++;

        public static string FormatTime(double seconds)
        {
            long wholeSeconds = (long)seconds;
            return $"{wholeSeconds / 60:00}:{wholeSeconds % 60:00}";
        }
    }
}

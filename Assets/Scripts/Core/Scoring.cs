using UnityEngine;

namespace Moonfletch.Core
{
    public static class Scoring
    {
        public static int RingScore(float normalizedRadius, int rings)
        {
            if (rings <= 0 || normalizedRadius > 1f || float.IsNaN(normalizedRadius)) return 0;
            return Mathf.Clamp(rings - Mathf.FloorToInt(normalizedRadius * rings), 1, rings);
        }

        public static int StreakBonus(int streak, int bonusPerLink)
        {
            return streak > 1 ? (streak - 1) * bonusPerLink : 0;
        }

        public static int Moons(int score, int maxBaseScore, float one, float two, float three)
        {
            if (maxBaseScore <= 0) return 0;
            float ratio = (float)score / maxBaseScore;
            if (ratio >= three) return 3;
            if (ratio >= two) return 2;
            return ratio >= one ? 1 : 0;
        }
    }
}

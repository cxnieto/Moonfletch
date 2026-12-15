using Moonfletch.Core;
using NUnit.Framework;

public class ScoringTests
{
    [TestCase(0f, 10)]
    [TestCase(0.05f, 10)]
    [TestCase(0.15f, 9)]
    [TestCase(0.99f, 1)]
    [TestCase(1f, 1)]
    [TestCase(1.01f, 0)]
    public void RingScoreByRadius(float radius, int expected)
    {
        Assert.AreEqual(expected, Scoring.RingScore(radius, 10));
    }

    [Test]
    public void RingScoreRejectsBadInput()
    {
        Assert.AreEqual(0, Scoring.RingScore(0f, 0));
        Assert.AreEqual(0, Scoring.RingScore(float.NaN, 10));
    }

    [TestCase(0, 0)]
    [TestCase(1, 0)]
    [TestCase(2, 5)]
    [TestCase(4, 15)]
    public void StreakBonusGrowsPerLink(int streak, int expected)
    {
        Assert.AreEqual(expected, Scoring.StreakBonus(streak, 5));
    }

    [TestCase(19, 0)]
    [TestCase(21, 1)]
    [TestCase(33, 2)]
    [TestCase(43, 3)]
    [TestCase(70, 3)]
    public void MoonsByScoreRatio(int score, int expected)
    {
        Assert.AreEqual(expected, Scoring.Moons(score, 50, 0.4f, 0.65f, 0.85f));
    }

    [Test]
    public void MoonsWithNoArrowsIsZero()
    {
        Assert.AreEqual(0, Scoring.Moons(10, 0, 0.4f, 0.65f, 0.85f));
    }
}

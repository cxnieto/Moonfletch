using System.Linq;
using Moonfletch.Core;
using NUnit.Framework;
using UnityEditor;

public class ShootTests
{
    static PlaceCard Place(int p) => AssetDatabase.FindAssets("t:PlaceCard").Select(AssetDatabase.GUIDToAssetPath).OrderBy(x => x).Select(AssetDatabase.LoadAssetAtPath<PlaceCard>).ElementAt(p);

    [Test]
    public void EveryStageCanBeDone([NUnit.Framework.Range(0, 39)] int step)
    {
        var card = Place(step / 8);
        int good = Enumerable.Range(0, 12).Count(i => Archer.Play(card.Read(step / 8, step % 8), 0.4f, i).Stars >= 2);
        Assert.GreaterOrEqual(good, 9, card.stages[step % 8].title);
    }

    [Test]
    public void ABeginnerGetsThroughMostOfTheMeadow()
    {
        for (int i = 0; i < 8; i++) Assert.GreaterOrEqual(Enumerable.Range(0, 20).Count(k => Archer.Play(Place(0).Read(0, i), 2f, k).Stars > 0), 10, Place(0).stages[i].title);
    }

    [Test]
    public void TheMiddleIsWorthTen()
    {
        var m = Mark.Read("face d20 r1");
        Assert.AreEqual(10, m.Hit(new P(0f, 1.5f, 19f), new P(0f, 1.5f, 21f), 0f, Shaft.Field, out _));
        Assert.AreEqual(1, m.Hit(new P(0.95f, 1.5f, 19f), new P(0.95f, 1.5f, 21f), 0f, Shaft.Field, out _));
        Assert.AreEqual(0, m.Hit(new P(1.05f, 1.5f, 19f), new P(1.05f, 1.5f, 21f), 0f, Shaft.Field, out _));
    }

    [Test]
    public void ABroadheadFindsTheHeartMoreEasily()
    {
        var m = Mark.Read("stag d20");
        float x = 0.18f * 2f + 0.12f * 2f, y = 0.5f * 2f;
        Assert.AreEqual(5, m.Hit(new P(x, y, 19f), new P(x, y, 21f), 0f, Shaft.Field, out _));
        Assert.AreEqual(10, m.Hit(new P(x, y, 19f), new P(x, y, 21f), 0f, Shaft.Broadhead, out _));
    }

    [Test]
    public void TheWindPushesTheBodkinLess()
    {
        float Drift(Shaft s) { var f = Flight.Loose(0f, 5f, 1f, Bow.Yew, s); while (f.at.z < 40f) f.Tick(8f); return f.at.x; }
        Assert.Greater(Drift(Shaft.Field), 0.3f);
        Assert.Less(Drift(Shaft.Bodkin), Drift(Shaft.Field) * 0.6f);
        Assert.Greater(Drift(Shaft.Flight), Drift(Shaft.Bodkin));
    }

    [Test]
    public void TheWatchEnds()
    {
        var s = Archer.Play(new Stage { mode = Mode.Watch, arrows = 1, seed = 3 }, 1.3f, 1);
        Assert.IsTrue(s.over);
        Assert.Greater(s.wavesHit, 5);
    }

    [Test]
    public void OneGoesHomeAfterEveryRound()
    {
        var c = new Cup(1, 9);
        for (int i = 1; i <= Cup.Ends && !c.Out; i++) { c.Close(30); Assert.AreEqual(i, c.home.Count(h => h)); }
        Assert.IsFalse(c.Out, "thirty points in every round are never the worst");
        Assert.AreEqual(1, c.Place);
    }

    [Test]
    public void TheDayIsTheSameForEverybody()
    {
        var a = Archer.Play(Days.Daily(20261222), 0.5f, 4);
        var b = Archer.Play(Days.Daily(20261222), 0.5f, 4);
        Assert.AreEqual(a.score, b.score);
    }

    [Test]
    public void EveryTrophyCanBeWon()
    {
        var p = new Profile { bows = 63, shafts = 255, watch = 25, hits = 1, bulls = 200, bestStreak = 12, balloons = 60, beasts = 60, farthest = 55, calm = 10, shots = 500, dailies = 7, specials = 50, earned = 3000 };
        for (int i = 0; i < 40; i++) p.moons[i] = 3;
        for (int i = 0; i < 5; i++) { p.bosses[i] = 3; p.cups[i] = 1; }
        Assert.AreEqual(Feats.All.Length, Feats.Check(p).Count);
    }
}

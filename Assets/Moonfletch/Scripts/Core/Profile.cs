using System;
using System.Collections.Generic;
using System.Linq;

namespace Moonfletch.Core
{
    [Serializable]
    public class Profile
    {
        public const int Places = 5, Each = 8, Total = Places * Each;
        public int[] moons = new int[Total], best = new int[Total], cups = new int[Places], bosses = new int[Places];
        public int silver, bows = 1, shafts = 1, bow, shaft, watch, dailyDay, dailyBest, dailies;
        public int shots, hits, bulls, balloons, beasts, bestStreak, stages, earned, calm, farthest, specials;
        public List<int> feats = new List<int>();

        public int Moons => moons.Sum();
        public bool Open(int s) => s == 0 || moons[s - 1] > 0 || moons[s] > 0;
        public bool PlaceOpen(int p) => Open(p * Each);
        public bool CupOpen(int p) => moons[p * Each + Each - 1] > 0;
        public bool OwnsBow(int i) => (bows >> i & 1) == 1;
        public bool OwnsShaft(int i) => (shafts >> i & 1) == 1;
        public int BowCount => Enumerable.Range(0, 6).Count(OwnsBow);
        public int ShaftCount => Enumerable.Range(0, 8).Count(OwnsShaft);

        public bool BuyBow(int i) { int p = Bows.All[i].price; if (OwnsBow(i) || silver < p) return false; silver -= p; bows |= 1 << i; bow = i; return true; }
        public bool BuyShaft(int i) { int p = Shafts.All[i].price; if (OwnsShaft(i) || silver < p) return false; silver -= p; shafts |= 1 << i; shaft = i; return true; }

        /// Writes the stage down and gives back the silver it paid.
        public int Book(Shoot s)
        {
            shots += s.shots;
            hits += s.hits;
            bulls += s.bulls;
            balloons += s.balloons;
            beasts += s.beasts;
            stages++;
            if (s.special != Shaft.Field) specials += Shafts.Carry - s.specials;
            bestStreak = Math.Max(bestStreak, s.bestStreak);
            foreach (var f in s.stuck) if (f.mark >= 0 && s.marks[f.mark].kind == Kind.Face) farthest = Math.Max(farthest, (int)f.at.z);
            int pay = s.score / 4;
            switch (s.stage.mode)
            {
                case Mode.Campaign:
                    int n = s.Stars, i = s.stage.step;
                    pay += Math.Max(0, n - moons[i]) * 20;
                    moons[i] = Math.Max(moons[i], n);
                    best[i] = Math.Max(best[i], s.score);
                    if (s.Boss && n > 0) bosses[s.stage.place]++;
                    if (n > 0 && s.hits == s.shots) calm++;
                    break;
                case Mode.Watch: watch = Math.Max(watch, s.wavesHit); pay += s.wavesHit * 2; break;
                case Mode.Daily:
                    if (dailyDay != s.stage.seed) { dailyDay = s.stage.seed; dailyBest = 0; dailies++; }
                    dailyBest = Math.Max(dailyBest, s.score);
                    break;
            }
            silver += pay;
            earned += pay;
            return pay;
        }

        /// 1 is first. Only a better place counts.
        public int BookCup(int place, int finish)
        {
            int pay = finish == 1 ? 120 + place * 40 : finish == 2 ? 60 : finish == 3 ? 30 : 10;
            if (cups[place] == 0 || finish < cups[place]) cups[place] = finish;
            silver += pay;
            earned += pay;
            return pay;
        }
    }

    public sealed class Feat
    {
        public readonly string Name, Text;
        public readonly int Goal;
        public readonly Func<Profile, int> Now;
        public Feat(string name, string text, int goal, Func<Profile, int> now) { Name = name; Text = text; Goal = goal; Now = now; }
    }

    public static class Feats
    {
        static int Done(Profile p, int place) => Enumerable.Range(place * Profile.Each, Profile.Each).Count(i => p.moons[i] > 0);

        public static readonly Feat[] All =
        {
            new Feat("First feather", "Hit something", 1, p => p.hits),
            new Feat("Meadow lark", "Finish the eight stages of the Meadow", 8, p => Done(p, 0)),
            new Feat("Out of the woods", "Finish the eight stages of the Pine Wood", 8, p => Done(p, 1)),
            new Feat("Dry feet", "Finish the eight stages of the Harbour", 8, p => Done(p, 2)),
            new Feat("Matins", "Finish the eight stages of the Abbey", 8, p => Done(p, 3)),
            new Feat("Top of the world", "Finish the eight stages of the Summit", 8, p => Done(p, 4)),
            new Feat("Crescent", "Get 30 moons", 30, p => p.Moons),
            new Feat("Half moon", "Get 75 moons", 75, p => p.Moons),
            new Feat("Full moon", "Get the 120 moons", 120, p => p.Moons),
            new Feat("Giant feller", "Beat the five big ones", 5, p => p.bosses.Count(b => b > 0)),
            new Feat("Once more", "Beat big ones 12 times", 12, p => p.bosses.Sum()),
            new Feat("In the gold", "Hit 25 bullseyes", 25, p => p.bulls),
            new Feat("Eye of the owl", "Hit 200 bullseyes", 200, p => p.bulls),
            new Feat("Steady", "Get a streak of 5", 5, p => p.bestStreak),
            new Feat("Stone hands", "Get a streak of 12", 12, p => p.bestStreak),
            new Feat("Party over", "Burst 60 balloons", 60, p => p.balloons),
            new Feat("Woodcarver", "Hit 60 wooden animals", 60, p => p.beasts),
            new Feat("A long way", "Hit a face 55 metres away", 55, p => p.farthest),
            new Feat("Not one wasted", "Finish 10 stages without a miss", 10, p => p.calm),
            new Feat("Quiver after quiver", "Shoot 500 arrows", 500, p => p.shots),
            new Feat("Podium", "Finish a cup in the first three", 1, p => p.cups.Count(c => c > 0 && c < 4)),
            new Feat("Champion", "Win a cup", 1, p => p.cups.Count(c => c == 1)),
            new Feat("Five cups", "Win the five cups", 5, p => p.cups.Count(c => c == 1)),
            new Feat("Night shift", "Hit 10 marks in the Long Watch", 10, p => p.watch),
            new Feat("Until dawn", "Hit 25 marks in the Long Watch", 25, p => p.watch),
            new Feat("Every night", "Shoot the stage of the day 7 times", 7, p => p.dailies),
            new Feat("Bowyer", "Own the six bows", 6, p => p.BowCount),
            new Feat("Fletcher", "Own the eight arrows", 8, p => p.ShaftCount),
            new Feat("Trick shot", "Shoot 50 special arrows", 50, p => p.specials),
            new Feat("Silver tongue", "Earn 3000 silver", 3000, p => p.earned)
        };

        public static List<int> Check(Profile p)
        {
            var fresh = new List<int>();
            for (int i = 0; i < All.Length; i++) if (!p.feats.Contains(i) && All[i].Now(p) >= All[i].Goal) { p.feats.Add(i); fresh.Add(i); }
            return fresh;
        }
    }
}

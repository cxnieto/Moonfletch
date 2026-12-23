namespace Moonfletch.Core
{
    /// The stage of the day.
    public static class Days
    {
        public static Stage Daily(int day)
        {
            var d = new Dice(day);
            var s = new Stage { mode = Mode.Daily, place = d.Next(5), arrows = 10, seed = day, windMin = 1f + d.Value * 2f, windMax = 4f + d.Value * 5f, gusts = d.Next(2) == 0 };
            for (int i = 0; i < 9; i++) s.marks.Add(Waves.Make(d, 0.25f + 0.06f * i, 0f));
            foreach (var m in s.marks) if (m.motion == Path.Run) m.phase = d.Value;
            s.marks.Add(new Mark { kind = Kind.Lantern, x = d.In(-4f, 4f), y = d.In(3f, 5f), z = 26f, r = 0.4f, motion = Path.Swing, amp = 1.5f, speed = 0.3f });
            return s;
        }
    }

    public sealed class Rival
    {
        public string name, text;
        /// How far from the middle its arrows go, in rings, on a calm night at thirty metres.
        public float error;
    }

    /// Five archers, three arrows each, and the lowest one goes home.
    public sealed class Cup
    {
        public const int Ends = 4, Each = 3;
        public static readonly Rival[] Rivals =
        {
            new Rival { name = "Brother Oswin", text = "Shoots better after supper", error = 4.4f },
            new Rival { name = "Marta Pine", text = "Never says a word", error = 3.6f },
            new Rival { name = "The Miller", text = "Blames the wind", error = 3f },
            new Rival { name = "Sable", text = "Sleeps in the trees", error = 2.3f },
            new Rival { name = "Lady Quill", text = "Has not lost since the last eclipse", error = 1.7f }
        };

        public readonly int place;
        public int end;
        public readonly int[] total = new int[6], last = new int[6];
        public readonly bool[] home = new bool[6];
        readonly Dice dice;

        public Cup(int place, int seed) { this.place = place; dice = new Dice(seed); }

        /// The face goes further back with every end.
        public Stage End() => new Stage { mode = Mode.Cup, place = place, arrows = Each, seed = 60 + place * 10 + end, windMin = place, windMax = 2f + place * 1.6f, gusts = place > 1, marks = { new Mark { kind = Kind.Face, y = 1.6f, z = 22f + place * 3f + end * 6f, r = 0.95f, motion = place > 2 && end > 1 ? Path.Side : Path.Still, amp = 1.4f, speed = 0.2f } } };

        /// Slot 5 is the player. Gives back who goes home.
        public int Close(int player)
        {
            var s = End();
            float hard = (s.marks[0].z / 30f) * (1f + s.windMax * 0.04f) * (1f - place * 0.07f);
            for (int i = 0; i < 5; i++)
            {
                last[i] = 0;
                if (home[i]) continue;
                for (int k = 0; k < Each; k++) last[i] += System.Math.Max(0, 10 - (int)(System.Math.Abs(dice.Bell) * Rivals[i].error * hard * 3.4f));
                total[i] += last[i];
            }
            last[5] = player;
            total[5] += player;
            int worst = -1;
            for (int i = 0; i < 6; i++) if (!home[i] && (worst < 0 || total[i] < total[worst])) worst = i;
            // a tie saves the player
            if (worst == 5) for (int i = 0; i < 5; i++) if (!home[i] && total[i] == total[5]) worst = i;
            home[worst] = true;
            end++;
            return worst;
        }

        public bool Out => home[5];
        public bool Over => Out || end >= Ends;
        public int Place { get { int n = 1; for (int i = 0; i < 5; i++) if (!home[i] && total[i] > total[5]) n++; return Out ? 7 - end : n; } }
    }
}

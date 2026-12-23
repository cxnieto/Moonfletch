using System;
using System.Collections.Generic;
using System.Linq;

namespace Moonfletch.Core
{
    public enum Mode { Campaign, Cup, Watch, Daily }

    /// What a stage is made of.
    public sealed class Stage
    {
        public Mode mode;
        public int place, step = -1, arrows = 6, boss = -1, seed = 1;
        public float windMin, windMax, seconds;
        /// The wind turns after every arrow.
        public bool gusts;
        public List<Mark> marks = new List<Mark>();
        public int[] goals = { 0, 0, 0 };

        /// "arrows6 wind2~5 gusts time40 | face d25 r1 | balloon ..."
        public static Stage Read(string line)
        {
            var s = new Stage();
            string[] parts = line.Split('|');
            foreach (string w in parts[0].Split(' '))
            {
                float V(int n) => float.Parse(w.Substring(n), System.Globalization.CultureInfo.InvariantCulture);
                if (w.StartsWith("arrows")) s.arrows = (int)V(6);
                else if (w.StartsWith("wind")) { var q = w.Substring(4).Split('~'); s.windMin = float.Parse(q[0], System.Globalization.CultureInfo.InvariantCulture); s.windMax = float.Parse(q[1], System.Globalization.CultureInfo.InvariantCulture); }
                else if (w == "gusts") s.gusts = true;
                else if (w.StartsWith("time")) s.seconds = V(4);
                else if (w.StartsWith("boss")) s.boss = (int)V(4);
                else if (w.Length > 0) throw new FormatException("what is \"" + w + "\" in " + line);
            }
            for (int i = 1; i < parts.Length; i++) s.marks.Add(Mark.Read(parts[i].Trim()));
            return s;
        }
    }

    public enum What { Loosed, Hit, Miss, Blocked, Burst, ArrowBack, WeakUp, WeakGone, BossHit, BossDown, NewMark, HeartLost, Over }

    public struct Note { public What what; public int mark, ring, points, streak; public Flight flight; public P at; }

    /// One stage from the first arrow to the last.
    public sealed class Shoot
    {
        public readonly Stage stage;
        public readonly Bow bow;
        public readonly Shaft special;
        public readonly List<Mark> marks = new List<Mark>();
        public readonly List<Flight> air = new List<Flight>(), stuck = new List<Flight>();
        public readonly List<Note> news = new List<Note>();
        public float time, wind, clock;
        public int arrows, specials, score, streak, bestStreak, hits, shots, bulls, hearts = 3, wave, wavesHit, balloons, beasts;
        public int health, healthMax, stolen;
        public bool over, won;

        readonly Dice dice;
        float settle, carry;
        // the big ones
        int weak = -1;
        float weakAt = 1.6f;

        public Shoot(Stage stage, Bow bow = Bow.Yew, Shaft special = Shaft.Field)
        {
            this.stage = stage;
            this.bow = bow;
            this.special = special;
            dice = new Dice(stage.seed);
            arrows = stage.arrows;
            clock = stage.seconds;
            specials = special == Shaft.Field ? 0 : stage.mode == Mode.Cup ? 0 : Shafts.Carry;
            marks.AddRange(stage.marks);
            if (stage.boss >= 0) health = healthMax = Bosses.All[stage.boss].health;
            Turn();
            if (stage.mode == Mode.Watch) Wave();
        }

        public bool Boss => stage.boss >= 0;
        public bool Can => !over && arrows > 0 && (stage.mode != Mode.Watch || air.Count == 0);
        void Tell(Note n) => news.Add(n);

        void Turn()
        {
            float v = dice.In(stage.windMin, stage.windMax);
            wind = v * (dice.Value < 0.5f ? -1f : 1f);
        }

        /// Lets one go. Angles in degrees, power from 0 to 1.
        public void Loose(float yaw, float pitch, float power, bool useSpecial = false)
        {
            if (!Can) return;
            Shaft kind = useSpecial && specials > 0 ? special : Shaft.Field;
            if (kind != Shaft.Field) specials--;
            arrows--;
            shots++;
            settle = 0f;
            void Go(float side) { var f = Flight.Loose(yaw + side, pitch, power, bow, kind); air.Add(f); Tell(new Note { what = What.Loosed, mark = -1, flight = f }); }
            if (kind == Shaft.Twin) { Go(-0.35f); Go(0.35f); } else Go(0f);
        }

        public void Tick(float dt)
        {
            if (over) return;
            carry += dt;
            while (carry >= Flight.Step && !over) { carry -= Flight.Step; Step(); }
        }

        void Step()
        {
            time += Flight.Step;
            for (int i = air.Count - 1; i >= 0; i--)
            {
                var f = air[i];
                f.Tick(wind);
                Touch(f);
                if (f.done) air.RemoveAt(i);
            }
            if (Boss) Big();
            if (stage.mode == Mode.Watch) { Watch(); return; }
            if (stage.seconds > 0f && (clock -= Flight.Step) <= 0f) { clock = 0f; if (air.Count == 0) End(); else arrows = 0; return; }
            if (air.Count > 0) return;
            bool left = Boss ? health > 0 : marks.Any(m => m.kind != Kind.Shield && !m.Gone(time));
            if (arrows > 0 && left) return;
            if ((settle += Flight.Step) < 1.1f) return;
            if (!Boss && arrows > 0) { score += arrows * 10; arrows = 0; }
            End();
        }

        void End() { if (over) return; over = true; won = Boss ? health <= 0 : Stars > 0; Tell(new Note { what = What.Over, mark = -1 }); }

        void Touch(Flight f)
        {
            int best = -1, ring = 0;
            float near = float.MaxValue;
            P where = f.at;
            for (int i = 0; i < marks.Count; i++)
            {
                int r = marks[i].Hit(f.last, f.at, time, f.shaft, out P w);
                if (r == 0 || (w - f.last).Size >= near) continue;
                (best, ring, near, where) = (i, r, (w - f.last).Size, w);
            }
            if (best >= 0) { Struck(f, best, ring, where); return; }
            if (f.at.y > 0.02f && f.age < 6f && f.at.z < 130f) return;
            f.at.y = Math.Max(0.02f, f.at.y);
            Miss(f, What.Miss);
        }

        void Miss(Flight f, What what, int mark = -1)
        {
            f.done = true;
            f.mark = mark;
            stuck.Add(f);
            streak = 0;
            Tell(new Note { what = what, mark = mark, flight = f, at = f.at });
            if (stage.gusts) Turn();
            if (stage.mode == Mode.Watch) Lose();
        }

        void Struck(Flight f, int i, int ring, P where)
        {
            var m = marks[i];
            f.at = where;
            if (ring < 0) { f.offset = where - m.At(time); Miss(f, What.Blocked, i); return; }
            f.done = true;
            f.mark = i;
            f.offset = where - m.At(time);
            m.hits++;
            hits++;
            if (ring == 10) bulls++;
            streak = ring >= 9 || m.kind == Kind.Balloon ? streak + 1 : 0;
            bestStreak = Math.Max(bestStreak, streak);
            int points = (ring + (streak > 1 ? Math.Min(6, streak - 1) * 2 : 0)) * (f.shaft == Shaft.Moon ? 2 : 1);
            score += points;
            if (m.Stays) stuck.Add(f);
            else { m.down = true; m.downAt = time; }
            if (m.kind == Kind.Balloon) balloons++;
            if (m.Animal) beasts++;
            Tell(new Note { what = m.kind == Kind.Balloon ? What.Burst : What.Hit, mark = i, ring = ring, points = points, streak = streak, flight = f, at = where });
            if (m.kind == Kind.Lantern) { arrows++; Tell(new Note { what = What.ArrowBack, mark = i, at = where }); }
            if (f.shaft == Shaft.Ember) Burn(where, i);
            if (m.kind == Kind.Weak) Hurt(where);
            if (stage.mode == Mode.Watch && !over) { wavesHit++; Wave(); }
            if (stage.gusts) Turn();
        }

        void Burn(P at, int but)
        {
            for (int i = 0; i < marks.Count; i++)
            {
                var m = marks[i];
                if (i == but || m.kind != Kind.Balloon || !m.Shown(time) || (m.At(time) - at).Size > 2.4f) continue;
                m.down = true;
                m.downAt = time;
                balloons++;
                hits++;
                score += 6;
                Tell(new Note { what = What.Burst, mark = i, ring = 6, points = 6, streak = streak, at = m.At(time) });
            }
        }

        // ---- the big ones ---------------------------------------------------------------------------

        void Big()
        {
            var b = Bosses.All[stage.boss];
            if (health <= 0) return;
            if (weak >= 0)
            {
                if (marks[weak].down) { weak = -1; weakAt = time + b.rest; return; }
                if (marks[weak].Shown(time)) return;
                // too late: it takes one of yours
                marks[weak].down = true;
                marks[weak].downAt = -99f;
                weak = -1;
                weakAt = time + b.rest;
                if (arrows > 0) { arrows--; stolen++; }
                Tell(new Note { what = What.WeakGone, mark = -1 });
                return;
            }
            if (time < weakAt || arrows <= 0) return;
            float angry = 1f - health / (float)healthMax;
            var spot = b.spots[dice.Next(b.spots.Length)];
            marks.Add(new Mark { kind = Kind.Weak, x = spot.x, y = spot.y, z = b.distance - 0.6f, r = b.size, motion = angry > 0.5f ? b.late : b.early, amp = b.amp, speed = b.speed * (1f + angry * 0.5f), phase = dice.Value, from = time, stay = b.window * (1f - angry * 0.3f) });
            weak = marks.Count - 1;
            Tell(new Note { what = What.WeakUp, mark = weak });
        }

        void Hurt(P where)
        {
            health--;
            Tell(new Note { what = health <= 0 ? What.BossDown : What.BossHit, mark = -1, at = where });
        }

        // ---- the long watch -------------------------------------------------------------------------

        void Wave()
        {
            wave++;
            for (int i = 0; i < marks.Count; i++) if (!marks[i].down) { marks[i].down = true; marks[i].downAt = time; }
            float hard = Math.Min(1.7f, wave / 28f);
            var m = Waves.Make(dice, hard, time);
            marks.Add(m);
            clock = 11f - 4f * hard;
            float w = 7f * hard;
            wind = dice.In(w * 0.4f, w) * (dice.Value < 0.5f ? -1f : 1f);
            Tell(new Note { what = What.NewMark, mark = marks.Count - 1 });
        }

        void Watch()
        {
            arrows = 1;
            if ((clock -= Flight.Step) > 0f || air.Count > 0) return;
            streak = 0;
            Lose();
        }

        void Lose()
        {
            if (over) return;
            hearts--;
            Tell(new Note { what = What.HeartLost, mark = -1 });
            if (hearts <= 0) { arrows = 0; End(); } else if (air.Count <= 1) Wave();
        }

        public int Stars
        {
            get
            {
                if (Boss) return health > 0 ? 0 : arrows >= stage.goals[2] ? 3 : arrows >= stage.goals[1] ? 2 : 1;
                int n = 0;
                foreach (int g in stage.goals) if (g > 0 && score >= g) n++;
                return n;
            }
        }
    }

    public static class Waves
    {
        public static Mark Make(Dice d, float hard, float now)
        {
            float z = d.In(16f, 26f + 28f * hard), side = d.In(-0.16f, 0.16f) * z;
            switch (d.Next(hard < 0.12f ? 2 : 5))
            {
                case 0: return new Mark { kind = Kind.Face, x = side, y = d.In(1.4f, 2.6f), z = z, r = 1.05f - 0.45f * hard, motion = hard > 0.25f ? Path.Side : Path.Still, amp = d.In(1f, 2.6f), speed = 0.18f + 0.22f * hard, phase = d.Value };
                case 1: return new Mark { kind = Kind.Balloon, x = side, y = d.In(2f, 5f), z = z * 0.85f, r = 0.55f - 0.15f * hard, motion = Path.Rise, amp = 0.7f, speed = 0.3f, phase = d.Value };
                case 2: return new Mark { kind = Kind.Face, x = side, y = 3.2f, z = z, r = 0.95f - 0.35f * hard, motion = Path.Swing, amp = 2.6f, speed = 0.28f, phase = d.Value };
                case 3: { var k = d.Next(2) == 0 ? Kind.Stag : Kind.Boar; return new Mark { kind = k, r = Beast.Tall[k - Kind.Hare], z = z, motion = Path.Run, amp = 9f, speed = (3f + 3f * hard) * (d.Next(2) == 0 ? 1f : -1f), phase = 0.2f, from = now }; }
                default: return new Mark { kind = Kind.Face, x = side, y = 2.6f, z = z, r = 0.9f - 0.3f * hard, motion = Path.Ring, amp = 1.1f, speed = 0.3f + 0.15f * hard, phase = d.Value };
            }
        }
    }

    public sealed class Boss
    {
        public string name;
        public int health;
        public float distance, window, rest, size, amp, speed;
        public Path early, late;
        /// Where it can be hurt.
        public (float x, float y)[] spots;
    }

    public static class Bosses
    {
        public static readonly Boss[] All =
        {
            new Boss { name = "Old Straw", health = 6, distance = 24f, window = 7f, rest = 1f, size = 0.5f, amp = 0.5f, speed = 0.25f, early = Path.Still, late = Path.Side, spots = new[] { (-2.7f, 3.9f), (2.7f, 3.9f), (0f, 3.1f), (0f, 5.4f) } },
            new Boss { name = "The Antler King", health = 7, distance = 30f, window = 6.5f, rest = 0.9f, size = 0.5f, amp = 0.8f, speed = 0.3f, early = Path.Side, late = Path.Side, spots = new[] { (-2.2f, 7.4f), (2.2f, 7.4f), (0f, 5.2f), (0f, 2.6f) } },
            new Boss { name = "The Deep One", health = 8, distance = 34f, window = 6f, rest = 0.8f, size = 0.52f, amp = 1f, speed = 0.3f, early = Path.Rise, late = Path.Rise, spots = new[] { (-4.6f, 4.4f), (4.6f, 4.4f), (0f, 3.4f), (-2.4f, 6f), (2.4f, 6f) } },
            new Boss { name = "The Gargoyle", health = 9, distance = 38f, window = 5.6f, rest = 0.7f, size = 0.52f, amp = 1f, speed = 0.32f, early = Path.Side, late = Path.Ring, spots = new[] { (-3.8f, 7f), (3.8f, 7f), (0f, 7.8f), (0f, 4.6f) } },
            new Boss { name = "The Moon Hare", health = 10, distance = 42f, window = 5.4f, rest = 0.6f, size = 0.55f, amp = 1.1f, speed = 0.34f, early = Path.Ring, late = Path.Ring, spots = new[] { (0f, 4.4f), (-1.6f, 7.6f), (1.6f, 7.6f), (-1.9f, 2.4f), (1.9f, 2.4f) } }
        };
    }
}

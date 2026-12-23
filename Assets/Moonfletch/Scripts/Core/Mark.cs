using System;
using System.Globalization;

namespace Moonfletch.Core
{
    public enum Kind { Face, Balloon, Lantern, Hare, Boar, Stag, Owl, Shield, Weak }
    public enum Path { Still, Side, Rise, Ring, Run, Swing, Come }

    /// Something to shoot at.
    public sealed class Mark
    {
        public Kind kind;
        public Path motion;
        /// Where it is, how big and how it moves. r is the radius of a face or a balloon, and the height of an animal.
        public float x, y, z, r = 0.6f, amp, speed, phase;
        /// The first time it shows up, how long it stays and how long until it comes back. A stay of zero is for ever.
        public float from, stay, gap;
        public bool down;
        public float downAt;
        public int hits;

        public bool Animal => kind >= Kind.Hare && kind <= Kind.Owl;
        /// Faces and shields stay when they are hit. The others can only be hit once.
        public bool Stays => kind == Kind.Face || kind == Kind.Shield;

        public bool Shown(float t)
        {
            if (down || t < from) return false;
            if (stay <= 0f) return true;
            float k = t - from;
            return gap <= 0f ? k < stay : k % (stay + gap) < stay;
        }

        public bool Gone(float t) => down || stay > 0f && gap <= 0f && t > from + stay;

        /// Which way a running animal looks.
        public int Facing(float t)
        {
            if (motion == Path.Run) return speed >= 0f ? 1 : -1;
            return motion == Path.Side && Math.Cos(Angle(t)) < 0 ? -1 : 1;
        }

        double Angle(float t) => (t * speed + phase) * 2.0 * Math.PI;

        public P At(float t)
        {
            float s = (float)Math.Sin(Angle(t)), c = (float)Math.Cos(Angle(t));
            switch (motion)
            {
                case Path.Side: return new P(x + s * amp, y, z);
                case Path.Rise: return new P(x, y + s * amp, z);
                case Path.Ring: return new P(x + s * amp, y + c * amp, z);
                case Path.Swing: float a = s * 0.75f; return new P(x + (float)Math.Sin(a) * amp, y + amp - (float)Math.Cos(a) * amp, z);
                case Path.Come: return new P(x, y, Math.Max(9f, z - Math.Max(0f, t - from) * speed));
                case Path.Run:
                    // from one side to the other, and again
                    float w = amp * 2f, k = (Math.Max(0f, t - from) * Math.Abs(speed) + phase * w) % w - amp;
                    float hop = kind == Kind.Hare ? (float)Math.Abs(Math.Sin(t * 7.0)) * 0.35f : kind == Kind.Stag ? (float)Math.Abs(Math.Sin(t * 4.0)) * 0.22f : 0f;
                    return new P(x + (speed >= 0f ? k : -k), y + hop, z);
                default: return new P(x, y, z);
            }
        }

        /// "stag x2 y0 d30 r1.6 run8 s3 f2 w5 g3 p.5"
        public static Mark Read(string line)
        {
            var m = new Mark { z = 25f, y = float.NaN };
            foreach (string part in line.Split(' '))
            {
                if (part.Length == 0) continue;
                int i = 0;
                while (i < part.Length && char.IsLetter(part[i])) i++;
                string word = part.Substring(0, i);
                float v = i < part.Length ? float.Parse(part.Substring(i), NumberStyles.Float, CultureInfo.InvariantCulture) : 0f;
                switch (word)
                {
                    case "x": m.x = v; break;
                    case "y": m.y = v; break;
                    case "d": m.z = v; break;
                    case "r": m.r = v; break;
                    case "s": m.speed = v; break;
                    case "p": m.phase = v; break;
                    case "f": m.from = v; break;
                    case "w": m.stay = v; break;
                    case "g": m.gap = v; break;
                    default:
                        if (Enum.TryParse(word, true, out Kind k)) { m.kind = k; if (k >= Kind.Hare && k <= Kind.Owl) m.r = Beast.Tall[k - Kind.Hare]; }
                        else if (Enum.TryParse(word, true, out Path o)) { m.motion = o; m.amp = v; }
                        else throw new FormatException("what is \"" + part + "\" in " + line);
                        break;
                }
            }
            if (float.IsNaN(m.y)) m.y = m.kind == Kind.Owl ? 3f : m.Animal ? 0f : 1.5f;
            return m;
        }

        /// Points for an arrow that went from a to b while the mark was where it is now. Zero is a miss, and -1 something that stops arrows.
        public int Hit(P a, P b, float t, Shaft shaft, out P where)
        {
            where = b;
            if (!Shown(t)) return 0;
            P c = At(t);
            if (kind == Kind.Balloon || kind == Kind.Lantern || kind == Kind.Weak)
            {
                P d = b - a;
                float k = Math.Max(0f, Math.Min(1f, (c - a).Dot(d) / Math.Max(1e-6f, d.Dot(d))));
                where = a + d * k;
                return (where - c).Size <= r ? kind == Kind.Balloon ? 6 : 10 : 0;
            }
            if (a.z > c.z || b.z < c.z) return 0;
            float q = (c.z - a.z) / Math.Max(1e-6f, b.z - a.z);
            where = a + (b - a) * q;
            float dx = where.x - c.x, dy = where.y - c.y;
            if (kind == Kind.Shield) return Math.Abs(dx) < r && Math.Abs(dy) < r * 1.3f ? -1 : 0;
            if (kind == Kind.Face)
            {
                float n = (float)Math.Sqrt(dx * dx + dy * dy) / r;
                return n > 1f ? 0 : Math.Max(1, 10 - (int)(n * 10f));
            }
            return Beast.Hit(kind, dx / r * Facing(t), dy / r, shaft == Shaft.Broadhead ? 1.6f : 1f);
        }
    }

    /// The wooden animals: where the body and the heart are, for one that is a metre tall and looks to the right.
    public static class Beast
    {
        public static readonly float[] Tall = { 0.8f, 1.15f, 2f, 0.85f };
        // body: x, y, half width, half height; then a second piece; then the heart and its radius
        static readonly float[][] shape =
        {
            new[] { 0f, 0.34f, 0.42f, 0.26f, 0.36f, 0.66f, 0.17f, 0.3f, 0.16f, 0.36f, 0.12f },
            new[] { 0f, 0.55f, 0.62f, 0.32f, 0.62f, 0.5f, 0.26f, 0.2f, 0.26f, 0.52f, 0.14f },
            new[] { 0f, 0.5f, 0.36f, 0.15f, 0.4f, 0.74f, 0.12f, 0.22f, 0.18f, 0.5f, 0.085f },
            new[] { 0f, 0.5f, 0.3f, 0.48f, 0f, 0.5f, 0.3f, 0.48f, 0f, 0.42f, 0.13f }
        };

        public static P Heart(Kind k) { var s = shape[k - Kind.Hare]; return new P(s[8], s[9], 0f); }

        public static int Hit(Kind k, float x, float y, float wide)
        {
            var s = shape[k - Kind.Hare];
            bool In(int i) { float a = (x - s[i]) / s[i + 2], b = (y - s[i + 1]) / s[i + 3]; return a * a + b * b <= 1f; }
            float hx = x - s[8], hy = y - s[9], hr = s[10] * wide;
            if (hx * hx + hy * hy <= hr * hr) return 10;
            return In(0) || In(4) ? 5 : 0;
        }
    }
}

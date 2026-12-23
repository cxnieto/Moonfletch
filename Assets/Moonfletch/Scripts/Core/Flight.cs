using System;

namespace Moonfletch.Core
{
    public struct P
    {
        public float x, y, z;
        public P(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static P operator +(P a, P b) => new P(a.x + b.x, a.y + b.y, a.z + b.z);
        public static P operator -(P a, P b) => new P(a.x - b.x, a.y - b.y, a.z - b.z);
        public static P operator *(P a, float k) => new P(a.x * k, a.y * k, a.z * k);
        public float Dot(P b) => x * b.x + y * b.y + z * b.z;
        public float Size => (float)Math.Sqrt(Dot(this));
    }

    /// An arrow in the air. The archer stands at the origin and looks along z.
    public sealed class Flight
    {
        public const float Step = 1f / 120f, Eye = 1.6f, Gravity = 9.81f, Drag = 0.008f;

        public P at, last, speed;
        public float age, windShare = 1f;
        public Shaft shaft;
        public bool done;
        /// What it is stuck in: -1 the ground, or the number of a mark.
        public int mark = -1;
        public P offset;

        public static P Aim(float yaw, float pitch)
        {
            double a = yaw * Math.PI / 180, b = pitch * Math.PI / 180;
            return new P((float)(Math.Sin(a) * Math.Cos(b)), (float)Math.Sin(b), (float)(Math.Cos(a) * Math.Cos(b)));
        }

        public static Flight Loose(float yaw, float pitch, float power, Bow bow, Shaft shaft)
        {
            var s = Shafts.Of(shaft);
            float v = (15f + (Bows.All[(int)bow].speed - 15f) * power) * s.speed;
            var f = new Flight { at = new P(0f, Eye, 0f), speed = Aim(yaw, pitch) * v, windShare = s.wind, shaft = shaft };
            f.last = f.at;
            return f;
        }

        public void Tick(float wind)
        {
            last = at;
            P air = speed - new P(wind * windShare, 0f, 0f);
            speed += (air * (-Drag * air.Size) + new P(0f, -Gravity, 0f)) * Step;
            at += speed * Step;
            age += Step;
        }
    }

    public enum Bow { Yew, Hunter, Longbow, Recurve, Horn, Arbalest }
    public enum Shaft { Field, Broadhead, Flight, Bodkin, Twin, Whistler, Ember, Moon }

    public sealed class BowKind
    {
        public string name, text;
        public int price;
        /// Metres per second at full draw, seconds to get there, and how wide and how long the aim holds.
        public float speed, draw, shake = 1f, hold = 1f;
    }

    public static class Bows
    {
        public static readonly BowKind[] All =
        {
            new BowKind { name = "Yew bow", text = "Honest and even. It was your grandmother's", speed = 70f, draw = 1.2f },
            new BowKind { name = "Hunter's bow", text = "Short, quick to draw, not so strong", speed = 64f, draw = 0.8f, price = 250 },
            new BowKind { name = "Longbow", text = "Taller than you are. Flat and fast, slow to draw", speed = 84f, draw = 1.6f, price = 400 },
            new BowKind { name = "Recurve", text = "Holds steady for twice as long", speed = 72f, draw = 1.2f, shake = 0.7f, hold = 2.2f, price = 550 },
            new BowKind { name = "Horn bow", text = "Quick and strong, but it kicks", speed = 78f, draw = 0.9f, shake = 1.35f, hold = 0.7f, price = 700 },
            new BowKind { name = "Arbalest", text = "Barely needs an arc. Take your time", speed = 98f, draw = 2.1f, shake = 0.5f, hold = 4f, price = 950 }
        };
    }

    public sealed class ShaftKind
    {
        public string name, text;
        public int price;
        public float speed = 1f, wind = 1f;
    }

    public static class Shafts
    {
        public static readonly ShaftKind[] All =
        {
            new ShaftKind { name = "Field arrow", text = "The one you always have" },
            new ShaftKind { name = "Broadhead", text = "The heart of an animal is easier to hit", price = 120 },
            new ShaftKind { name = "Flight arrow", text = "Faster, but the wind takes it further", speed = 1.18f, wind = 1.4f, price = 140 },
            new ShaftKind { name = "Bodkin", text = "Heavy. The wind hardly moves it", speed = 0.93f, wind = 0.3f, price = 180 },
            new ShaftKind { name = "Twin", text = "Two arrows side by side", price = 260 },
            new ShaftKind { name = "Whistler", text = "Shows the way it will go before you let it go", price = 220 },
            new ShaftKind { name = "Ember", text = "Bursts the balloons around the one it hits", price = 200 },
            new ShaftKind { name = "Moon arrow", text = "What it hits counts twice", price = 380 }
        };
        /// How many of the special ones you can take to a stage.
        public const int Carry = 3;
        public static ShaftKind Of(Shaft s) => All[(int)s];
    }

    public sealed class Dice
    {
        uint s;
        public Dice(int seed) { s = (uint)seed * 2654435769u + 1u; Raw(); Raw(); }
        uint Raw() { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s; }
        public int Next(int n) => (int)(Raw() % (uint)n);
        public float Value => (Raw() & 0xFFFFFF) / 16777216f;
        public float In(float a, float b) => a + (b - a) * Value;
        public float Bell => (Value + Value + Value - 1.5f) / 1.5f;
    }
}

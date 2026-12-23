using System;
using Moonfletch.Core;

/// Shoots by itself. It works out the shot and then its hands spoil it a little.
public static class Archer
{
    /// Where to aim so that the arrow gets to a mark that moves.
    public static bool Solve(Shoot s, Mark m, Shaft shaft, float power, float wait, out float yaw, out float pitch, bool heart = true)
    {
        yaw = pitch = 0f;
        float t = s.time + wait + 0.4f;
        for (int pass = 0; pass < 14; pass++)
        {
            P goal = m.At(t);
            if (m.Animal) { var h = Beast.Heart(m.kind); goal += new P(h.x * m.r * m.Facing(t), h.y * m.r, 0f); }
            if (pass == 0) { yaw = (float)(Math.Atan2(goal.x, goal.z) * 180 / Math.PI); pitch = (float)(Math.Atan2(goal.y - Flight.Eye, goal.z) * 180 / Math.PI) + 2f; }
            var f = Flight.Loose(yaw, pitch, power, s.bow, shaft);
            while (f.at.z < goal.z && f.age < 5f) f.Tick(s.wind);
            if (f.age >= 5f) return false;
            t = s.time + wait + f.age;
            P now = m.At(t);
            yaw += (float)(Math.Atan2(goal.x - f.at.x, goal.z) * 180 / Math.PI);
            pitch += (float)(Math.Atan2(goal.y - f.at.y, goal.z) * 180 / Math.PI);
            if (pass > 8 && Math.Abs(goal.x - f.at.x) < 0.03f && Math.Abs(goal.y - f.at.y) < 0.03f && Math.Abs(now.x - goal.x) < 0.05f) break;
        }
        return m.Shown(t) && pitch < 35f && pitch > -20f;
    }

    /// Error in degrees: 0.1 is a very good archer and 1 somebody who has just started.
    public static Shoot Play(Stage stage, float error, int seed, Bow bow = Bow.Yew, Shaft special = Shaft.Field)
    {
        var s = new Shoot(stage, bow, special);
        var d = new Dice(seed * 31 + 7);
        float draw = Bows.All[(int)bow].draw, busy = 0.8f;
        const float dt = 1f / 60f;
        for (int n = 0; n < 60 * 400 && !s.over; n++)
        {
            s.Tick(dt);
            s.news.Clear();
            busy -= dt;
            if (busy > 0f || !s.Can || s.air.Count > 0) continue;
            Mark best = null;
            float want = -1f, by = 0f, bp = 0f;
            bool sp = s.specials > 0;
            foreach (var m in s.marks)
            {
                if (m.kind == Kind.Shield || m.Gone(s.time) || !m.Shown(s.time)) continue;
                if (!Solve(s, m, sp ? special : Shaft.Field, 1f, draw, out float y, out float p)) continue;
                float v = (m.kind == Kind.Weak ? 90f : m.kind == Kind.Lantern ? 30f : m.kind == Kind.Balloon ? 12f : 10f) + d.Value * 6f;
                if (v > want) (want, best, by, bp) = (v, m, y, p);
            }
            if (best == null) { busy = 0.15f; continue; }
            for (float w = 0f; w < draw && !s.over; w += dt) { s.Tick(dt); s.news.Clear(); }
            s.Loose(by + d.Bell * error, bp + d.Bell * error, 1f, sp);
            busy = 0.5f + 0.6f * d.Value;
        }
        return s;
    }
}

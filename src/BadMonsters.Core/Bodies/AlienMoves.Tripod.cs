using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// Three legs. When one is in the air the body hangs over the line between the other two, so it circles as it walks. In a hurry it
/// moves like somebody on crutches: the back leg pushes, both front legs land together.
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>Where each leg stands, seen from the middle.</summary>
    private static readonly (string Leg, float X, float Z)[] Three = [("legL", 0.866f, 0.5f), ("legR", -0.866f, 0.5f), ("legB", 0, -1)];

    /// <summary>Lifts one side of the body, given by where it is.</summary>
    private static void Tilt(Stance s, float x, float z, float angle) { s["Roll"] += x * angle; s["Pitch"] -= z * angle; }
    /// <summary>All three feet outward, or inward if less than 0.</summary>
    private static (string, float)[] Out(float by, params (string, float)[] more) => [.. Three.Where(l => l.X != 0).Select(l => (l.Leg + ".X", l.X * by)), .. Three.Select(l => (l.Leg + ".Z", l.Z * by)), .. more];
    private static (string, float)[] Legs(float free, float y) => [.. Three.SelectMany(l => new[] { (l.Leg + ".Free", free), (l.Leg + ".Y", y) })];

    private (string, Func<Clip>)[] TripodMoves() =>
    [
        ("Idle", () => Stay("Idle", 4.0f, (t, s) => { Rest3(t, s); })),
        ("Idle2", () => Stay("Idle2", 6.0f, (t, s) =>
        {
            // Turns the snout to one side, then the other, and tastes the air with its feelers.
            Rest3(t * 2, s);
            float look = Within(t, 0.05f, 0.48f, 0.1f) - Within(t, 0.52f, 0.95f, 0.1f);
            s["Snout.y"] += look * 0.75f; s["Snout.p"] -= MathF.Abs(look) * 0.35f; s["Yaw"] += look * 0.10f; s["X"] += look * 0.10f;
            s["Mouth.Open"] += MathF.Abs(look) * (0.25f + 0.15f * MathF.Sin(t * MathF.Tau * 12));
            s["feelerL.p"] -= MathF.Max(0, look) * 0.20f; s["feelerR.p"] -= MathF.Max(0, -look) * 0.20f;
        })),
        // Cleans its hooks.
        ("Idle3", () => Stay("Idle3", 4.4f, (t, s) =>
        {
            Rest3(t, s);
            float on = Within(t, 0.08f, 0.92f, 0.15f);
            s["Y"] -= 0.10f * on; s["Snout.p"] += 0.20f * on; s["Mouth.Open"] += (0.25f + 0.20f * Wave(t * 6)) * on;
            for (int i = 0; i < 2; i++) { string f = "LR"[i].ToString(); float rub = Wave(t * 6 + i * 0.5f); s[$"feeler{f}.p"] -= (0.16f + 0.10f * rub) * on; s[$"Feeler1{f}.y"] -= (i == 0 ? 1 : -1) * 0.45f * on; }
        })),
        ("Walk", () => Go("Walk", Stride(1.7f, 0.74f, 1.30f, 0.42f, 0.13f, 0.06f, 0.02f))),
        ("Run", () => Go("Run", Crutch(0.95f, 0.42f, 1.70f, 0.50f, 0.13f))),
        ("Sprint", () => Go("Sprint", Crutch(0.72f, 0.33f, 2.00f, 0.55f, 0.19f))),
        ("Sneak", () => Go("Sneak", Stride(2.6f, 0.80f, 1.05f, 0.30f, 0.12f, 0.03f, 0.01f) with { Body = (t, s) => { Circle(t, s, 0.80f, 0.12f, 0.03f); s["Y"] -= 0.75f; s["Snout.p"] -= 0.35f; s.Add("feeler*.p", -0.10f); s["Snout.y"] += 0.2f * Wave(t); } })),
        ("WalkBack", () => Go("WalkBack", Stride(1.8f, 0.74f, 1.00f, 0.38f, 0.12f, 0.06f, 0.02f) with { Heading = 180 })),
        ("WalkLeft", () => Go("WalkLeft", Stride(1.7f, 0.74f, 1.10f, 0.40f, 0.12f, 0.06f, 0.02f) with { Heading = 90 })),
        ("WalkRight", () => Go("WalkRight", Stride(1.7f, 0.74f, 1.10f, 0.40f, 0.12f, 0.06f, 0.02f) with { Heading = -90, Lands = [0.33f, 0, 0.67f] })),
        ("TurnLeft", () => Turning("TurnLeft", 1, 1.5f, 0.74f, 0.75f, 0.36f, Beat, (t, s) => { Circle(t, s, 0.74f, 0.10f, 0.05f); s["Snout.y"] += 0.45f; s["Y"] -= 0.05f; })),
        ("TurnRight", () => Turning("TurnRight", -1, 1.5f, 0.74f, 0.75f, 0.36f, Beat, (t, s) => { Circle(t, s, 0.74f, 0.10f, 0.05f); s["Snout.y"] -= 0.45f; s["Y"] -= 0.05f; })),
        ("Notice", () => Once("Notice", 1.8f, null, new Score(this)
            .At(0.18f, ("Y", 0.10f), ("Snout.p", -0.55f), ("Mouth.Open", 0.45f), ("feeler*.p", -0.22f)).At(0.50f, ("Y", 0.30f), ("Snout.y", 0.25f), ("Pitch", -0.06f))
            .At(1.10f, ("Y", 0.18f), ("Z", 0.20f), ("Pitch", 0.10f), ("Snout.p", -0.45f), ("Snout.y", -0.15f), ("Mouth.Open", 0.20f), ("feeler*.p", -0.12f)).Home(1.8f))),
        ("Roar", () => Once("Roar", 2.9f, 0.75f, new Score(this)
            .At(0.50f, ("Y", -0.45f), ("Z", -0.15f), ("Snout.p", 0.35f), ("Mouth.Open", -0.05f), ("feeler*.p", 0.10f), ("Pitch", 0.10f))
            .At(0.85f, ("Y", 0.35f), ("Z", 0.10f), ("Snout.p", -0.75f), ("Mouth.Open", 0.95f), ("feeler*.p", -0.25f), ("Feeler1*.y", 0.7f), ("Pitch", -0.20f))
            .At(2.15f, ("Y", 0.28f), ("Z", 0.10f), ("Snout.p", -0.65f), ("Mouth.Open", 0.85f), ("feeler*.p", -0.22f), ("Feeler1*.y", 0.6f), ("Pitch", -0.16f)).Home(2.9f), (t, s) =>
            {
                float on = Within(t, 0.75f, 2.3f);
                s["Snout.r"] += MathF.Sin(t * 36) * 0.08f * on; s["Snout.y"] += MathF.Sin(t * 5) * 0.30f * on; s["Mouth.Open"] += MathF.Sin(t * 44) * 0.06f * on; s["Roll"] += MathF.Sin(t * 5) * 0.05f * on;
            })),
        // Stamps with its front legs in turn, hooks wide open.
        ("Threaten", () => Once("Threaten", 2.9f, null, new Score(this)
            .At(0.35f, ("Y", 0.22f), ("Pitch", -0.12f), ("Snout.p", -0.35f), ("Mouth.Open", 0.8f), ("feeler*.p", -0.15f), ("Feeler1*.y", 0.5f), ("X", -0.22f), ("Roll", 0.12f))
            .Step("legL", 0.30f, 0.75f, 0, 0.15f, 0.85f).At(0.80f, ("Y", 0.05f), ("X", 0), ("Roll", -0.02f))
            .At(1.10f, ("Y", 0.22f), ("X", 0.22f), ("Roll", -0.12f)).Step("legR", 1.05f, 1.50f, 0, 0.15f, 0.85f).At(1.55f, ("Y", 0.05f), ("X", 0), ("Roll", 0.02f), ("Mouth.Open", 0.9f))
            .Step("legL", 1.90f, 2.20f, 0, 0, 0.25f).Step("legR", 2.25f, 2.55f, 0, 0, 0.25f).Home(2.9f))),
        // One front leg as a spear.
        ("Attack", () => Once("Attack", 1.7f, 0.72f, new Score(this)
            .At(0.42f, ("X", -0.30f), ("Z", -0.35f), ("Y", 0.10f), ("Roll", 0.16f), ("Pitch", -0.16f), ("Yaw", 0.18f), ("legL.Y", 1.75f), ("legL.X", -0.35f), ("legL.Z", 0.55f), ("legL.p", -0.5f), ("Snout.p", 0.1f), ("Mouth.Open", 0.2f))
            .At(0.56f, ("legL.Y", 1.95f), ("legL.X", -0.55f), ("legL.Z", 0.80f), ("legL.p", -0.7f))
            .At(0.72f, ("legL.Y", 0), ("legL.X", -1.15f), ("legL.Z", 1.75f), ("legL.p", 0)).At(0.78f, ("X", -0.10f), ("Z", 0.42f), ("Y", -0.35f), ("Roll", -0.05f), ("Pitch", 0.24f), ("Yaw", -0.15f), ("Mouth.Open", 0.8f), ("Snout.p", -0.35f))
            .At(1.02f, ("legL.Y", 0), ("legL.X", -1.15f), ("legL.Z", 1.75f)).At(1.08f, ("X", -0.12f), ("Z", 0.30f), ("Y", -0.22f), ("Pitch", 0.16f), ("Mouth.Open", 0.3f))
            .At(1.26f, ("legL.Y", 0.45f), ("legL.X", -0.5f), ("legL.Z", 0.8f)).Home(1.7f))),
        // The whole body drops onto somebody, mouth first.
        ("Attack2", () => Once("Attack2", 1.6f, 0.62f, new Score(this)
            .At(0.36f, ("Z", -0.40f), ("Y", 0.25f), ("Pitch", -0.28f), ("Snout.p", -0.30f), ("Mouth.Open", 0.55f), ("feeler*.p", 0.12f), ("Feeler1*.y", 0.6f))
            .At(0.54f, ("Mouth.Open", 1.05f)).At(0.62f, ("Z", 0.75f), ("Y", -0.62f), ("Pitch", 0.34f), ("Snout.p", -0.45f), ("feeler*.p", -0.20f), ("Feeler1*.y", -0.35f))
            .At(0.68f, ("Mouth.Open", -0.15f)).At(1.00f, ("Z", 0.50f), ("Y", -0.45f), ("Pitch", 0.22f), ("Snout.p", -0.30f), ("Mouth.Open", -0.10f)).Home(1.6f),
            (t, s) => { float on = Within(t, 0.68f, 1.15f, 0.12f); s["Snout.y"] += MathF.Sin((t - 0.68f) * 28) * 0.35f * on; s["Yaw"] += MathF.Sin((t - 0.70f) * 28) * 0.06f * on; })),
        // Rears up on its back leg and comes down with both others.
        ("Attack3", () => Once("Attack3", 2.2f, 1.00f, new Score(this)
            .At(0.30f, ("Y", -0.35f), ("Z", 0.05f), ("Pitch", 0.10f), ("leg*.Y", 0), ("leg*.Z", 0), ("leg*.X", 0), ("leg*.p", 0))
            .At(0.72f, ("Y", 0.45f), ("Z", -0.75f), ("Pitch", -0.52f), ("leg*.Y", 1.90f), ("leg*.Z", 0.75f), ("leg*.X", -0.35f), ("leg*.p", -0.7f), ("Snout.p", -0.25f), ("Mouth.Open", 0.9f), ("feeler*.p", -0.2f))
            .At(0.86f, ("Y", 0.45f), ("Z", -0.70f), ("Pitch", -0.55f), ("leg*.Y", 2.05f), ("leg*.Z", 0.90f))
            .At(1.00f, ("leg*.Y", 0), ("leg*.Z", 1.05f), ("leg*.X", -0.30f), ("leg*.p", 0)).At(1.08f, ("Y", -0.75f), ("Z", 0.35f), ("Pitch", 0.22f), ("Snout.p", -0.40f), ("Mouth.Open", 0.5f))
            .At(1.40f, ("Y", -0.45f), ("Z", 0.30f), ("Pitch", 0.12f), ("leg*.Y", 0), ("leg*.Z", 1.05f), ("leg*.X", -0.30f)).At(1.62f, ("Y", -0.05f), ("legL.Y", 0.35f), ("legL.Z", 0.5f), ("legL.X", -0.15f), ("legR.Y", 0), ("legR.Z", 1.05f), ("legR.X", 0.30f))
            .At(1.84f, ("legL.Y", 0), ("legL.Z", 0), ("legL.X", 0), ("legR.Y", 0.35f), ("legR.Z", 0.5f), ("legR.X", 0.15f)).Home(2.2f))),
        // Feelers put things into the mouth in turn.
        ("Eat", () => Stay("Eat", 2.4f, (t, s) =>
        {
            s["Y"] -= 0.70f; s["Snout.p"] += 0.10f + 0.08f * Wave(t * 2); s["Mouth.Open"] += 0.35f + 0.35f * Wave(t * 2 - 0.05f);
            for (int i = 0; i < 2; i++) { string f = "LR"[i].ToString(); float up = 0.5f + 0.5f * Wave(t + i * 0.5f), m = i == 0 ? 1 : -1; s[$"feeler{f}.p"] -= 0.05f + up * 0.24f; s[$"Feeler1{f}.y"] -= m * up * 0.5f; s["Roll"] += m * up * 0.03f; }
        }, true)),
        ("Hit", () => Once("Hit", 1.0f, null, new Score(this).At(0.10f, ("Z", -0.25f), ("Pitch", -0.16f), ("Y", -0.05f), ("Snout.p", 0.45f), ("Mouth.Open", 0.3f)).At(0.28f, ("Z", -0.32f), ("Pitch", -0.05f), ("Y", -0.22f), ("Snout.p", -0.30f), ("Mouth.Open", 0.6f)).Home(1.0f))),
        ("HitBack", () => Once("HitBack", 1.0f, null, new Score(this).At(0.10f, ("Z", 0.25f), ("Pitch", 0.18f), ("Y", -0.05f), ("Snout.p", -0.50f), ("Mouth.Open", 0.4f)).At(0.28f, ("Z", 0.32f), ("Pitch", 0.06f), ("Y", -0.22f), ("Snout.p", 0.10f), ("Mouth.Open", 0.5f)).Home(1.0f))),
        ("HitLeft", () => Side3("HitLeft", 1)), ("HitRight", () => Side3("HitRight", -1)),
        ("Stagger", () => Once("Stagger", 2.3f, null, new Score(this)
            .At(0.18f, ("Z", -0.45f), ("Pitch", -0.26f), ("Y", -0.05f), ("Snout.p", -0.5f), ("Mouth.Open", 0.6f)).Step("legB", 0.14f, 0.50f, 0.25f, -0.70f, 0.45f)
            .At(0.60f, ("Z", -0.60f), ("X", 0.30f), ("Y", -0.45f), ("Pitch", 0.08f), ("Roll", -0.16f), ("Snout.p", 0.3f), ("Snout.y", -0.4f)).Step("legR", 0.70f, 1.00f, -0.30f, -0.25f, 0.40f)
            .At(1.10f, ("Z", -0.45f), ("X", -0.30f), ("Y", -0.50f), ("Pitch", 0.12f), ("Roll", 0.16f), ("Snout.y", 0.45f)).Step("legB", 1.35f, 1.65f, 0, 0, 0.35f).Step("legR", 1.72f, 2.0f, 0, 0, 0.30f)
            .At(1.70f, ("Z", -0.12f), ("X", 0.05f), ("Y", -0.20f), ("Pitch", 0.04f), ("Roll", 0), ("Snout.y", -0.15f)).Home(2.3f))),
        ("Jump", () => Once("Jump", 0.9f, 0.52f, new Score(this).At(0.36f, [("Y", -0.95f), ("Pitch", 0.10f), ("Snout.p", -0.3f), ("feeler*.p", 0.08f), .. Legs(0, 0)]).At(0.54f, [("Y", 0.45f), .. Out(0), .. Legs(0, 0)]).At(0.90f, [.. Air, ("Y", 0.10f), ("Pitch", 0), ("feeler*.p", 0.05f)]))),
        ("Fall", () => Make("Fall", true, 1.2f, default, null, t =>
        {
            var s = _ready.Copy();
            foreach (var (n, v) in Air) s.Add(n, v);
            s["Y"] += 0.10f; s["feelerL.p"] += 0.05f; s["feelerR.p"] += 0.05f; s["Roll"] += 0.06f * Wave(t); s["Pitch"] += 0.05f * Wave(t + 0.25f);
            for (int i = 0; i < 3; i++) s[Three[i].Leg + ".Y"] += 0.16f * Wave(t * 2 + i / 3f);
            return s;
        }, (_, _) => [], false, new(0, -5, 0))),
        ("Land", () => Once("Land", 1.3f, 0.10f, new Score(this).At(0, [.. Air, ("Y", 0.10f)]).At(0.10f, [.. Out(0.25f), .. Legs(0, 0), ("Y", 0.05f)]).At(0.32f, ("Y", -1.00f), ("Pitch", 0.10f), ("Snout.p", -0.35f), ("Mouth.Open", 0.4f)).At(0.70f, ("Y", -0.55f), ("Pitch", 0.04f))
            .Step("legL", 0.70f, 0.90f, 0, 0, 0.2f, 0.217f, 0.125f).Step("legR", 0.85f, 1.05f, 0, 0, 0.2f, -0.217f, 0.125f).Step("legB", 1.0f, 1.2f, 0, 0, 0.2f, 0, -0.25f).Home(1.3f))),
        ("LieDown", () => Once("LieDown", 2.6f, null, new Score(this).At(0.9f, ("Y", -0.75f), ("Z", -0.10f), ("Pitch", 0.08f), ("Snout.p", -0.2f)).At(1.9f, ("Y", -1.24f), ("Z", 0), ("Pitch", 0.02f), ("Snout.p", -0.55f), ("feeler*.p", 0.10f)).At(2.6f, Down3))),
        ("Sleep", () => Stay("Sleep", 5.0f, (t, s) => { foreach (var (n, v) in Down3) s.Add(n, v); float air = 0.5f - 0.5f * Wave(t); s["Y"] += 0.05f * air; s["Snout.p"] -= 0.05f * air; s["Mouth.Open"] += 0.08f * air; }, true)),
        ("WakeUp", () => Once("WakeUp", 2.2f, null, new Score(this).At(0, Down3).At(0.35f, ("Snout.p", -0.8f), ("Mouth.Open", 0.7f), ("Y", -1.20f)).At(0.8f, ("Snout.p", -0.4f), ("Mouth.Open", 0.1f), ("Y", -1.0f), ("Pitch", -0.10f)).At(1.5f, ("Y", 0.15f), ("Pitch", 0.05f)).Home(2.2f))),
        // The legs give way one after the other and the shell comes down between them.
        ("Death", () => Once("Death", 3.0f, null, new Score(this)
            .At(0.25f, ("Y", 0.18f), ("Pitch", -0.16f), ("Snout.p", -0.6f), ("Mouth.Open", 1.0f), ("Limp", 0)).At(0.75f, [("Y", -0.35f), ("Pitch", 0.10f), ("Roll", -0.30f), ("X", 0.25f), ("Limp", 0.3f), .. Out(0), ("legL.Free", 0.02f), ("legR.Free", 0.02f), ("legB.Free", 0.02f)])
            .At(1.25f, [("Y", -1.35f), ("Pitch", 0.16f), ("Roll", -0.14f), ("X", 0.30f), ("Z", 0.25f), ("Snout.p", -0.75f), ("Mouth.Open", 0.6f), ("Limp", 0.8f), .. Out(0.55f)]).At(1.42f, ("Y", -1.22f), ("Roll", -0.08f)).At(1.62f, ("Y", -1.40f), ("Roll", -0.17f), ("Limp", 1))
            .At(2.4f, ("Mouth.Open", 0.25f), ("Snout.p", -0.55f), ("Snout.r", 0.3f)))),
        // Over on its back, and the legs fold like those of a dead spider.
        ("Death2", () => Once("Death2", 3.6f, null, new Score(this)
            .At(0.20f, [("Roll", 0.15f), ("X", -0.1f), ("Y", 0.10f), ("Mouth.Open", 0.8f), .. Legs(0, 0), .. Out(0), ("Limp", 0)]).At(0.60f, ("Roll", 0.65f), ("X", -0.75f), ("Y", -0.10f), ("legL.Free", 0.6f), ("legL.Y", 0.3f), ("legB.Free", 0.3f))
            .At(1.10f, [("Roll", 2.00f), ("X", -1.35f), ("Y", -0.60f), .. Out(0.35f), .. Legs(1, -0.60f), ("Limp", 0.6f)]).At(1.45f, ("Roll", 2.95f), ("X", -1.55f), ("Y", -1.10f)).At(1.75f, ("Roll", 3.22f)).At(2.0f, ("Roll", 3.08f), ("Limp", 1))
            .At(2.5f, ("legL.X", 0.75f), ("legL.Z", 0.65f), ("legL.Y", -0.65f), ("Mouth.Open", 0.3f)).At(2.7f, ("legR.X", 0.65f), ("legR.Z", 0.10f), ("legR.Y", -0.55f)).At(3.0f, ("legB.Z", -0.95f), ("legB.X", 0.25f), ("legB.Y", -0.45f))
            .At(3.1f, ("legL.X", 0.65f), ("legR.X", 0.50f)).At(3.5f, ("legL.X", 0.72f), ("legR.X", 0.62f)))),
    ];

    private static readonly float[] Beat = [0, 1 / 3f, 2 / 3f];
    private static readonly (string, float)[] Air = [.. Out(0.10f), .. Legs(1, 0.45f), ("Snout.p", -0.2f)], Down3 = [("Y", -1.26f), ("Z", 0), ("Pitch", 0), ("Snout.p", -0.35f), ("feeler*.p", 0.12f), ("Mouth.Open", -0.05f)];

    /// <summary>Breathing and small things that never stop.</summary>
    private static void Rest3(float t, Stance s)
    {
        s["Y"] += 0.035f * MathF.Sin(t * MathF.Tau); s["Pitch"] += 0.015f * MathF.Sin(t * MathF.Tau - 0.6f); s["Snout.p"] += 0.05f * MathF.Sin(t * MathF.Tau - 1.0f);
        s["Mouth.Open"] += 0.08f - 0.08f * Wave(t * 2);
        s["feelerL.p"] -= 0.04f * MathF.Sin(t * MathF.Tau); s["feelerR.p"] -= 0.04f * MathF.Sin(t * MathF.Tau + 0.9f);
    }

    /// <summary>The body goes to where its two standing legs are and lets the third side rise.</summary>
    private static void Circle(float t, Stance s, float stand, float sway, float tilt, float[]? lands = null)
    {
        for (int i = 0; i < 3; i++)
        {
            float w = Wave(t - (lands ?? Beat)[i] - (1 + stand) / 2);
            s["X"] -= Three[i].X * w * sway; s["Z"] -= Three[i].Z * w * sway;
            Tilt(s, Three[i].X, Three[i].Z, w * tilt);
        }
    }

    private static Gait Stride(float cycle, float stand, float step, float lift, float sway, float tilt, float bob) => new(cycle, stand, step, lift, Beat, (t, s) =>
    {
        Circle(t, s, stand, sway, tilt);
        s["Y"] += Wave(3 * (t - stand / 2)) * bob - 0.06f;
        s["Snout.p"] += 0.05f * Wave(3 * t); s["Snout.y"] += 0.08f * Wave(t - 0.3f);
    });

    private static Gait Crutch(float cycle, float stand, float step, float lift, float buck) => new(cycle, stand, step, lift, [0, 0.07f, 0.52f], (t, s) =>
    {
        // Leans forward over the front legs, throws them ahead again from the back one.
        float front = Wave(t - 0.035f - stand / 2);
        s["Pitch"] += 0.12f + front * buck; s["Y"] += -0.22f - 0.09f * Wave(2 * (t - stand / 2)); s["Z"] += 0.10f * Wave(t - 0.3f);
        s["Snout.p"] += -0.30f - Wave(t - stand / 2 - 0.12f) * buck * 1.3f; s["Mouth.Open"] += 0.25f; s["Roll"] += 0.03f * Wave(t);
        s["feelerL.p"] += 0.08f; s["feelerR.p"] += 0.08f;
    });

    private Clip Side3(string name, float side) => Once(name, 1.0f, null, new Score(this)
        .At(0.10f, ("X", -0.25f * side), ("Roll", 0.18f * side), ("Y", -0.05f), ("Snout.y", 0.5f * side), ("Mouth.Open", 0.3f)).At(0.28f, ("X", -0.32f * side), ("Roll", 0.04f * side), ("Y", -0.22f), ("Snout.y", -0.35f * side), ("Mouth.Open", 0.6f)).Home(1.0f));
}

using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>Two big arms in front that carry, two small legs behind that push, and a mouth in between that opens sideways.</summary>
internal sealed partial class AlienMoves
{
    private (string, Func<Clip>)[] GaperMoves() =>
    [
        ("Idle", () => Stay("Idle", 3.6f, Breath)),
        ("Idle2", () => Stay("Idle2", 5.6f, (t, s) =>
        {
            // Turns its whole front, because it has no head to turn.
            Breath(t * 2, s);
            float look = Within(t, 0.05f, 0.48f, 0.1f) - Within(t, 0.52f, 0.95f, 0.1f);
            s["Chest.y"] += look * 0.30f; s["Yaw"] += look * 0.10f; s["Chest.r"] += look * 0.06f; s["X"] += look * 0.05f; s["tail.y"] -= look * 0.25f; s["Mouth.Open"] += MathF.Abs(look) * 0.10f;
        })),
        // Chews on nothing. The teeth do not fit, and it seems to know.
        ("Idle3", () => Stay("Idle3", 4.0f, (t, s) =>
        {
            Breath(t, s);
            float on = Within(t, 0.10f, 0.75f, 0.12f);
            s["Mouth.Open"] += (0.18f + 0.18f * Wave(t * 7)) * on; s["Chest.r"] += 0.05f * Wave(t * 3.5f + 0.1f) * on; s["Chest.p"] += 0.06f * on;
            s["tail.y"] += 0.25f * MathF.Sin(t * MathF.Tau * 2);
        })),
        ("Walk", () => Go("Walk", Four(1.35f, 0.66f, 0.72f, 0.24f))),
        ("Run", () => Go("Run", Gallop(0.70f, 0.38f, 0.98f, 0.34f, 0.15f))),
        ("Sprint", () => Go("Sprint", Gallop(0.54f, 0.30f, 1.12f, 0.38f, 0.21f))),
        ("Sprint2", () => Go("Sprint2", Gallop(0.54f, 0.30f, 1.12f, 0.38f, 0.21f) with { Lands = Staggered })),
        // One leap after the other, mouth first.
        ("SprintLeap", () => Leaping("SprintLeap", new(0.86f, 0.17f, 1.05f, 0.50f, -0.06f, 0.14f, 0.22f), (b, s) =>
        {
            s["Y"] -= 0.05f + 0.12f * b.Press; s["Pitch"] += 0.22f * b.Nose - 0.03f; s["Chest.p"] += 0.14f * b.Press - 0.12f * b.Stretch - 0.10f * b.Nose; s["Mouth.Open"] += 0.06f + 0.34f * b.Stretch;
            s["Chest.r"] += 0.08f * b.Lean; s["Chest.y"] -= 0.07f * b.Lean; s["Roll"] += 0.03f * Wave(b.Time - 0.28f); s["tail.p"] += 0.05f + 0.18f * Wave(b.Time - 0.12f); s["tail.y"] += 0.15f * b.Lean;
        })),
        ("Sneak", () => Go("Sneak", Four(2.2f, 0.72f, 0.62f, 0.18f) with { Body = (t, s) => { Roll4(t, s, 0.6f); s["Y"] -= 0.24f; s["Pitch"] += 0.02f; s["Mouth.Open"] += 0.05f; s["tail.p"] += 0.10f; } })),
        ("WalkBack", () => Go("WalkBack", Four(1.45f, 0.68f, 0.56f, 0.22f) with { Heading = 180, Lands = [0, 0.5f, 0.25f, 0.75f] })),
        ("WalkLeft", () => Go("WalkLeft", Four(1.2f, 0.64f, 0.46f, 0.22f) with { Heading = 90 })),
        ("WalkRight", () => Go("WalkRight", Four(1.2f, 0.64f, 0.46f, 0.22f) with { Heading = -90, Lands = [0.75f, 0.25f, 0.5f, 0] })),
        ("TurnLeft", () => Turning("TurnLeft", 1, 1.15f, 0.62f, 0.50f, 0.22f, [0, 0.5f, 0.5f, 0], (t, s) => { Roll4(t, s, 0.6f); s["Chest.y"] += 0.22f; s["tail.y"] -= 0.2f; })),
        ("TurnRight", () => Turning("TurnRight", -1, 1.15f, 0.62f, 0.50f, 0.22f, [0.5f, 0, 0, 0.5f], (t, s) => { Roll4(t + 0.5f, s, 0.6f); s["Chest.y"] -= 0.22f; s["tail.y"] += 0.2f; })),
        ("Notice", () => Once("Notice", 1.6f, null, new Score(this)
            .At(0.16f, ("Chest.p", -0.12f), ("Mouth.Open", 0.25f), ("Y", 0.04f)).At(0.45f, ("Pitch", -0.12f), ("Chest.p", -0.16f), ("Mouth.Open", 0.05f), ("tail.p", -0.25f), ("Chest.y", 0.12f))
            .At(0.95f, ("Y", -0.14f), ("Pitch", 0.03f), ("Chest.p", 0.02f), ("Chest.y", -0.05f), ("Mouth.Open", 0.18f), ("tail.p", -0.10f)).Home(1.6f))),
        ("Roar", () => Once("Roar", 2.8f, 0.72f, new Score(this)
            .At(0.50f, ("Y", -0.18f), ("Z", -0.12f), ("Pitch", 0.06f), ("Chest.p", 0.12f), ("Mouth.Open", -0.03f), ("tail.p", 0.15f))
            .At(0.80f, ("Y", 0.02f), ("Z", 0.12f), ("Pitch", -0.20f), ("Chest.p", -0.20f), ("Mouth.Open", 0.75f), ("tail.p", -0.35f))
            .At(2.05f, ("Y", 0), ("Z", 0.12f), ("Pitch", -0.16f), ("Chest.p", -0.15f), ("Mouth.Open", 0.68f), ("tail.p", -0.30f)).Home(2.8f), (t, s) =>
            {
                float on = Within(t, 0.72f, 2.2f);
                s["Chest.r"] += MathF.Sin(t * 34) * 0.035f * on; s["Chest.y"] += MathF.Sin(t * 5.5f) * 0.16f * on; s["Mouth.Open"] += MathF.Sin(t * 42) * 0.05f * on;
            })),
        // Drums on the ground and claps its mouth.
        ("Threaten", () => Once("Threaten", 2.7f, null, new Score(this)
            .At(0.30f, ("Pitch", -0.10f), ("Chest.p", -0.10f), ("Mouth.Open", 0.45f), ("Chest.r", 0.10f), ("tail.p", -0.25f))
            .Step("armL", 0.28f, 0.62f, 0.10f, 0.05f, 0.55f).At(0.66f, ("Chest.r", -0.06f), ("Mouth.Open", 0)).At(0.90f, ("Chest.r", -0.12f), ("Mouth.Open", 0.5f))
            .Step("armR", 0.80f, 1.14f, -0.10f, 0.05f, 0.55f).At(1.18f, ("Chest.r", 0.06f), ("Mouth.Open", 0)).At(1.42f, ("Chest.r", 0.12f), ("Mouth.Open", 0.55f))
            .Step("armL", 1.32f, 1.66f, 0, 0, 0.55f).At(1.70f, ("Chest.r", -0.05f), ("Mouth.Open", 0)).At(1.95f, ("Mouth.Open", 0.6f), ("Pitch", -0.04f), ("Chest.p", 0)).Step("armR", 2.05f, 2.3f, 0, 0, 0.12f).Home(2.7f))),
        // Both halves open wide and close on somebody.
        ("Attack", () => Once("Attack", 1.55f, 0.62f, new Score(this)
            .At(0.36f, ("Z", -0.34f), ("Y", -0.10f), ("Pitch", -0.06f), ("Chest.p", -0.10f), ("Mouth.Open", 0.40f), ("tail.p", 0.1f)).Step("armR", 0.30f, 0.56f, -0.05f, 0.45f, 0.30f)
            .At(0.52f, ("Mouth.Open", 0.95f)).At(0.60f, ("Z", 0.42f), ("Y", -0.08f), ("Pitch", 0.08f), ("Chest.p", 0.06f), ("Mouth.Open", 0.95f), ("tail.p", -0.3f)).At(0.67f, ("Mouth.Open", -0.05f))
            .At(1.00f, ("Z", 0.28f), ("Y", -0.12f), ("Pitch", 0.02f), ("Mouth.Open", 0.02f)).Step("armR", 1.05f, 1.32f, 0, 0, 0.18f).Home(1.55f),
            (t, s) => { float on = Within(t, 0.67f, 1.12f, 0.10f); s["Chest.y"] += MathF.Sin((t - 0.67f) * 27) * 0.20f * on; s["Chest.r"] += MathF.Sin((t - 0.71f) * 27) * 0.10f * on; })),
        // One arm across, like a door.
        ("Attack2", () => Once("Attack2", 1.6f, 0.62f, new Score(this)
            .At(0.40f, ("Chest.y", -0.38f), ("Yaw", -0.10f), ("Chest.r", -0.12f), ("X", 0.12f), ("Z", -0.12f), ("armR.X", -0.55f), ("armR.Y", 0.85f), ("armR.Z", -0.05f), ("armR.p", -0.9f), ("Mouth.Open", 0.25f), ("tail.y", 0.35f))
            .At(0.62f, ("Chest.y", 0.10f), ("Z", 0.12f), ("armR.X", 0.45f), ("armR.Y", 0.65f), ("armR.Z", 0.85f), ("armR.p", -1.1f), ("Mouth.Open", 0.5f))
            .At(0.80f, ("Chest.y", 0.42f), ("Yaw", 0.12f), ("Chest.r", 0.05f), ("armR.X", 1.25f), ("armR.Y", 0.50f), ("armR.Z", 0.60f), ("armR.p", -0.8f), ("tail.y", -0.35f))
            .At(1.18f, ("Chest.y", 0.18f), ("armR.X", 0.5f), ("armR.Y", 0.30f), ("armR.Z", 0.35f), ("armR.p", -0.2f)).At(1.42f, ("armR.X", 0), ("armR.Y", 0), ("armR.Z", 0), ("armR.p", 0)).Home(1.6f))),
        // Up on its hind legs, and down with both fists.
        ("Attack3", () => Once("Attack3", 2.0f, 0.92f, new Score(this)
            .At(0.28f, ("Y", -0.14f), ("Pitch", 0.05f), ("arm*.Y", 0), ("arm*.Z", 0), ("arm*.X", 0), ("arm*.p", 0))
            .At(0.66f, ("Y", 0), ("Z", 0.10f), ("Pitch", -0.62f), ("Chest.p", -0.25f), ("arm*.Y", 2.05f), ("arm*.Z", -0.10f), ("arm*.X", -0.20f), ("arm*.p", -1.0f), ("Mouth.Open", 0.7f), ("tail.p", 0.30f))
            .At(0.80f, ("Pitch", -0.66f), ("arm*.Y", 2.15f), ("arm*.Z", 0)).At(0.92f, ("arm*.Y", 0), ("arm*.Z", 0.45f), ("arm*.X", -0.35f), ("arm*.p", 0))
            .At(0.98f, ("Y", -0.20f), ("Z", 0.16f), ("Pitch", 0.12f), ("Chest.p", 0.16f), ("Mouth.Open", 0.1f), ("tail.p", -0.35f)).At(1.25f, ("Y", -0.16f), ("Pitch", 0.07f), ("Chest.p", 0.06f), ("arm*.Y", 0), ("arm*.Z", 0.45f), ("arm*.X", -0.35f))
            .At(1.44f, ("armL.Y", 0.2f), ("armL.Z", 0.2f), ("armL.X", -0.15f), ("armR.Y", 0), ("armR.Z", 0.45f), ("armR.X", 0.35f)).At(1.62f, ("armL.Y", 0), ("armL.Z", 0), ("armL.X", 0), ("armR.Y", 0.2f), ("armR.Z", 0.2f), ("armR.X", 0.15f)).Home(2.0f))),
        // Springs at somebody with its mouth open. The game carries it over the distance.
        ("Leap", () => Once("Leap", 1.9f, 0.95f, new Score(this)
            .At(0.40f, [("Y", -0.28f), ("Z", -0.30f), ("Pitch", 0.02f), ("Mouth.Open", 0.1f), .. Four4(0, 0)]).At(0.56f, [("Y", 0.10f), ("Z", 0.25f), ("Pitch", -0.35f), ("Mouth.Open", 0.5f), ("tail.p", 0.3f), .. Four4(0, 0), .. Placed])
            .At(0.78f, [("Y", 0.55f), ("Z", 0.20f), ("Pitch", -0.15f), ("Chest.p", -0.15f), ("Mouth.Open", 1.0f), .. Four4(1, 0.15f), ("arm*.Z", 0.55f), ("arm*.X", 0.25f), ("arm*.p", -0.9f), ("leg*.Z", -0.45f), ("leg*.p", 0.9f)])
            .At(0.98f, [("Y", 0), ("Z", 0.10f), ("Pitch", 0.10f), ("Mouth.Open", 0), ("arm*.Free", 0), ("arm*.Y", 0), ("arm*.Z", 0.30f), ("arm*.X", 0), ("arm*.p", 0), ("leg*.Free", 0.5f), ("leg*.Y", 0.15f), ("leg*.Z", -0.10f), ("leg*.p", 0.3f)])
            .At(1.10f, [("Y", -0.26f), ("Z", 0.10f), ("Chest.p", 0.08f), ("leg*.Free", 0), ("leg*.Y", 0), ("leg*.Z", 0), ("leg*.p", 0), ("tail.p", -0.3f)]).At(1.35f, ("arm*.Z", 0.30f), ("arm*.Y", 0), ("Y", -0.18f)).At(1.52f, ("armL.Z", 0.12f), ("armL.Y", 0.14f), ("armR.Z", 0.30f), ("armR.Y", 0)).At(1.68f, ("armL.Z", 0), ("armL.Y", 0), ("armR.Z", 0.12f), ("armR.Y", 0.14f)).Home(1.9f))),
        // Shovels something in.
        ("Eat", () => Stay("Eat", 2.0f, (t, s) =>
        {
            float gulp = 0.5f + 0.5f * Wave(t * 2);
            s["Pitch"] += 0.20f + 0.05f * gulp; s["Chest.p"] += 0.14f + 0.08f * gulp; s["Y"] -= 0.06f; s["Mouth.Open"] += 0.06f + 0.42f * gulp; s["Chest.r"] += 0.06f * Wave(t); s["Chest.y"] += 0.10f * Wave(t + 0.2f); s["tail.y"] += 0.2f * Wave(t);
        }, true)),
        ("Hit", () => Once("Hit", 0.9f, null, new Score(this).At(0.09f, ("Z", -0.14f), ("Chest.p", -0.12f), ("Mouth.Open", 0.30f), ("Y", -0.02f)).At(0.24f, ("Z", -0.18f), ("Pitch", 0.04f), ("Chest.p", 0.08f), ("Mouth.Open", 0.05f), ("Y", -0.12f), ("tail.p", -0.3f)).Home(0.9f))),
        ("HitBack", () => Once("HitBack", 0.9f, null, new Score(this).At(0.09f, ("Z", 0.14f), ("Pitch", 0.06f), ("Y", -0.05f), ("Mouth.Open", 0.30f), ("tail.p", 0.3f)).At(0.24f, ("Z", 0.18f), ("Chest.p", -0.12f), ("Mouth.Open", 0.45f), ("Y", -0.12f)).Home(0.9f))),
        ("HitLeft", () => Side4("HitLeft", 1)), ("HitRight", () => Side4("HitRight", -1)),
        ("Stagger", () => Once("Stagger", 2.0f, null, new Score(this)
            .At(0.16f, ("Z", -0.22f), ("Pitch", -0.10f), ("Chest.p", -0.18f), ("Mouth.Open", 0.5f), ("Chest.y", -0.15f)).Step("armR", 0.14f, 0.40f, -0.10f, -0.35f, 0.25f).Step("legL", 0.24f, 0.46f, 0.12f, -0.22f, 0.15f)
            .At(0.52f, ("Z", -0.24f), ("X", -0.12f), ("Y", -0.22f), ("Pitch", 0.08f), ("Chest.p", 0.10f), ("Chest.r", 0.16f), ("Chest.y", 0.22f), ("Mouth.Open", 0.15f))
            .At(0.95f, ("X", 0.12f), ("Y", -0.24f), ("Chest.r", -0.16f), ("Chest.y", -0.20f), ("Pitch", 0.05f), ("Mouth.Open", 0.35f)).Step("legL", 1.10f, 1.34f, 0, 0, 0.12f).Step("armR", 1.30f, 1.60f, 0, 0, 0.18f)
            .At(1.40f, ("X", 0), ("Y", -0.10f), ("Chest.r", 0.05f), ("Chest.y", 0.06f), ("Z", -0.08f)).Home(2.0f))),
        ("Jump", () => Once("Jump", 0.75f, 0.44f, new Score(this).At(0.30f, [("Y", -0.30f), ("Pitch", 0.02f), ("tail.p", -0.1f), .. Four4(0, 0)]).At(0.46f, [("Y", 0.16f), ("Pitch", -0.12f), .. Four4(0, 0), .. Placed]).At(0.75f, [.. Air4, ("Y", 0.10f), ("Pitch", 0)]))),
        ("Fall", () => Make("Fall", true, 0.9f, default, null, t =>
        {
            var s = _ready.Copy();
            foreach (var (n, v) in Air4) s.Add(n, v);
            s["Y"] += 0.10f; s["Pitch"] += 0.04f * Wave(t);
            for (int i = 0; i < 4; i++) { s[_rig.Legs[i] + ".Z"] += 0.12f * Wave(t + i * 0.25f); s[_rig.Legs[i] + ".Y"] += 0.08f * Wave(t + i * 0.25f + 0.25f); }
            return s;
        }, (_, _) => [], false, new(0, -5, 0))),
        ("Land", () => Once("Land", 1.1f, 0.08f, new Score(this).At(0, [.. Air4, ("Y", 0.10f)]).At(0.09f, [.. Four4(0, 0), ("arm*.X", 0), ("arm*.Z", 0), ("arm*.p", 0), ("leg*.Z", 0), ("leg*.p", 0), ("Y", 0)]).At(0.26f, ("Y", -0.32f), ("Pitch", 0.05f), ("Chest.p", 0.10f), ("Mouth.Open", 0.25f), ("tail.p", -0.3f)).At(0.55f, ("Y", -0.14f), ("Pitch", 0), ("Chest.p", 0)).Home(1.1f))),
        ("LieDown", () => Once("LieDown", 2.2f, null, new Score(this).At(0.7f, ("Y", -0.30f), ("Pitch", -0.03f)).At(1.5f, ("Y", -0.58f), ("Pitch", 0.06f), ("tail.y", 0.3f)).At(2.2f, Down4))),
        ("Sleep", () => Stay("Sleep", 4.6f, (t, s) => { foreach (var (n, v) in Down4) s.Add(n, v); float air = 0.5f - 0.5f * Wave(t); s["Y"] += 0.03f * air; s["Chest.p"] -= 0.03f * air; s["Mouth.Open"] += 0.07f * air; }, true)),
        ("WakeUp", () => Once("WakeUp", 1.9f, null, new Score(this).At(0, Down4).At(0.40f, ("Mouth.Open", 0.6f), ("Chest.p", -0.12f)).At(0.80f, ("Mouth.Open", 0), ("Y", -0.45f), ("Pitch", -0.05f)).At(1.35f, ("Y", 0.04f), ("Chest.p", 0.05f), ("Pitch", 0)).Home(1.9f))),
        // The arms slide apart and it goes down on its face.
        ("Death", () => Once("Death", 2.6f, null, new Score(this)
            .At(0.22f, ("Pitch", -0.18f), ("Chest.p", -0.18f), ("Mouth.Open", 0.9f), ("Limp", 0)).At(0.55f, [("Y", -0.10f), ("Pitch", 0.05f), ("Chest.y", 0.15f), ("arm*.X", 0), ("arm*.Z", 0), ("arm*.Free", 0.02f), ("leg*.Free", 0.02f), ("leg*.X", 0)])
            .At(0.98f, ("Y", -0.38f), ("Pitch", 0.30f), ("Chest.p", 0.12f), ("Chest.r", 0.14f), ("arm*.X", 0.42f), ("arm*.Z", 0.40f), ("Mouth.Open", 0.4f), ("Limp", 0.6f)).At(1.12f, ("Y", -0.36f), ("Pitch", 0.25f)).At(1.40f, ("Y", -0.62f), ("Pitch", 0.16f), ("Chest.r", 0.08f), ("leg*.X", 0.22f), ("Mouth.Open", 0.15f), ("Limp", 1))
            .At(2.2f, ("Mouth.Open", 0.38f), ("Chest.p", 0.10f)))),
        // Falls over sideways.
        ("Death2", () => Once("Death2", 2.8f, null, new Score(this)
            .At(0.20f, [("Chest.y", -0.2f), ("Mouth.Open", 0.7f), ("Roll", -0.08f), ("Limp", 0), .. Four4(0, 0), .. Placed]).At(0.65f, [("Roll", 0.45f), ("X", -0.30f), ("Y", -0.05f), ("armL.Free", 0.6f), ("legL.Free", 0.6f), ("armL.Y", 0.2f), ("legL.Y", 0.1f)])
            .At(1.05f, [("Roll", 1.45f), ("X", -0.75f), ("Y", -0.75f), ("armR.Free", 1), ("armL.Free", 1), ("leg*.Free", 1), ("armL.Y", 0.1f), ("leg*.Y", 0.1f), ("armR.Z", 1.55f), ("armR.X", 0.35f), ("armR.Y", 1.30f), ("armR.p", -1.2f), ("Limp", 0.7f)]).At(1.22f, ("Roll", 1.32f)).At(1.40f, ("Roll", 1.42f), ("Limp", 1), ("Mouth.Open", 0.2f))
            .At(1.55f, ("Pitch", -0.20f)).At(2.0f, ("armR.Z", 1.50f), ("armR.X", 0.35f), ("armR.Y", 1.20f), ("armR.p", -1.2f), ("armL.Z", 0.15f), ("armL.X", -0.45f), ("armL.Y", -0.05f), ("legL.Y", -0.05f), ("legR.Y", 0.10f), ("legR.X", 0.20f), ("Mouth.Open", 0.12f), ("Chest.p", 0.10f)))),
    ];

    private static (string, float)[] Four4(float free, float y) => [("arm*.Free", free), ("leg*.Free", free), ("arm*.Y", y), ("leg*.Y", y)];
    private static readonly (string, float)[] Placed = [("arm*.X", 0), ("arm*.Z", 0), ("arm*.p", 0), ("leg*.X", 0), ("leg*.Z", 0), ("leg*.p", 0)];
    private static readonly (string, float)[] Air4 = [.. Four4(1, 0.12f), ("arm*.X", 0.15f), ("arm*.Z", 0.10f), ("arm*.p", 0.3f), ("leg*.Z", -0.12f), ("leg*.p", 0.5f)], Down4 = [("Y", -0.62f), ("Z", 0), ("Pitch", 0.05f), ("Chest.p", 0.06f), ("Mouth.Open", -0.03f), ("tail.y", 0.35f)];

    private static void Breath(float t, Stance s)
    {
        float air = MathF.Sin(t * MathF.Tau);
        s["Y"] += 0.018f * air; s["Chest.p"] -= 0.025f * air; s["Mouth.Open"] += 0.05f + 0.05f * MathF.Sin(t * MathF.Tau - 0.7f); s["tail.y"] += 0.10f * MathF.Sin(t * MathF.Tau + 1); s["Chest.r"] += 0.012f * MathF.Sin(t * MathF.Tau + 0.8f);
    }

    /// <summary>The front rolls over the arm that stands, the hips swing against it.</summary>
    private static void Roll4(float t, Stance s, float big)
    {
        // The left arm lands at 0 and is in the middle of its step a third later.
        float left = Wave(t - 0.33f);
        s["X"] += 0.07f * left * big; s["Chest.r"] += 0.07f * left * big; s["Roll"] -= 0.04f * Wave(t - 0.08f) * big; s["Yaw"] -= 0.07f * Wave(t - 0.08f) * big; s["Chest.y"] += 0.10f * Wave(t - 0.05f) * big;
        s["Y"] += 0.02f * Wave(2 * t - 0.66f) * big; s["Chest.p"] += 0.03f * Wave(2 * t - 0.1f) * big; s["tail.y"] += 0.16f * Wave(t + 0.1f) * big; s["Mouth.Open"] += 0.05f + 0.04f * Wave(2 * t);
    }

    private static Gait Four(float cycle, float stand, float step, float lift) => new(cycle, stand, step, lift, [0, 0.5f, 0.75f, 0.25f], (t, s) => { Roll4(t, s, 1); s["Y"] -= 0.03f; });

    private static Gait Gallop(float cycle, float stand, float step, float lift, float buck) => new(cycle, stand, step, lift, [0.48f, 0.58f, 0, 0.09f], (t, s) =>
    {
        float arms = Wave(t - 0.53f - stand / 2);
        s["Pitch"] += -0.03f + arms * buck; s["Chest.p"] -= Wave(t - 0.62f - stand / 2) * buck * 0.9f; s["Y"] += -0.06f + 0.06f * Wave(2 * t - 0.1f); s["Z"] += 0.06f * Wave(t - 0.2f);
        s["Chest.r"] += 0.05f * Wave(t - 0.7f); s["Mouth.Open"] += 0.16f - 0.10f * arms; s["tail.p"] += 0.10f - 0.30f * Wave(t - 0.75f);
    }) { Tip = 0.7f };

    private Clip Side4(string name, float side) => Once(name, 0.9f, null, new Score(this)
        .At(0.09f, ("X", -0.12f * side), ("Chest.r", 0.12f * side), ("Chest.y", -0.18f * side), ("Mouth.Open", 0.3f), ("Y", -0.02f)).At(0.24f, ("X", -0.16f * side), ("Chest.r", -0.04f * side), ("Chest.y", 0.14f * side), ("Mouth.Open", 0.1f), ("Y", -0.12f), ("tail.y", 0.4f * side)).Home(0.9f));
}

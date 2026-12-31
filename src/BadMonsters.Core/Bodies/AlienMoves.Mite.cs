namespace BadMonsters.Core.Bodies;

/// <summary>Always in a hurry and never alone. It jumps, holds on and drinks until it is round.</summary>
internal sealed partial class AlienMoves
{
    private (string, Func<Clip>)[] MiteMoves()
    {
        var m = new Manner(0.25f, 0.55f, 0.42f, (t, s) => { s["Abdomen.p"] += 0.04f * MathF.Sin(t * MathF.Tau * 3); s["Shears.Open"] += 0.12f + 0.10f * MathF.Sin(t * MathF.Tau * 4); s["Spark.r"] += 0.05f * MathF.Sin(t * MathF.Tau * 2); })
        {
            Walk = (0.62f, 0.58f, 1.10f, 0.34f, 0.05f, -0.04f), Run = (0.40f, 0.34f, 1.75f, 0.50f, 0.14f, -0.10f), Sprint = (0.36f, 0.30f, 1.90f, 0.55f, 0.16f, -0.12f),
            Going = (t, s, haste) => { s["Abdomen.y"] += 0.07f * MathF.Sin(t * MathF.Tau + 0.8f); s["Abdomen.p"] += 0.05f * haste * Wave(2 * t); s["Head.p"] -= 0.05f * haste; s["Shears.Open"] += 0.10f * haste; },
            Open = [("Shears.Open", 0.9f), ("Head.p", -0.25f), ("Abdomen.p", 0.25f)], Shut = [("Shears.Open", -0.1f), ("Head.p", 0.2f)], Dead = [("Shears.Open", 0.3f), ("Head.r", 0.2f)], Wide = 0.15f, Tip = 0.95f,
        };
        return KinMoves(m,
        [
            // Rubs its front legs over its jaws.
            ("Idle2", () => Be(m, "Idle2", 3.2f, (t, s) => { foreach (var (leg, side, at) in new[] { ("legFL", 1f, 0.10f), ("legFR", -1f, 0.52f) }) { float on = Within(t, at, at + 0.36f, 0.08f); s[leg + ".Y"] += (0.55f + 0.12f * MathF.Sin(t * MathF.Tau * 9)) * m.Unit * on; s[leg + ".X"] -= side * 1.0f * m.Unit * on; s[leg + ".Z"] += 0.2f * m.Unit * on; s["Head.r"] += side * 0.12f * on; } s["Pitch"] -= 0.05f; })),
            // Turns its spark about, as if it looked with it.
            ("Idle3", () => Be(m, "Idle3", 3.4f, (t, s) => { float a = Within(t, 0.08f, 0.44f) - Within(t, 0.52f, 0.90f); s["Yaw"] += 0.35f * a; s["Pitch"] -= 0.14f * MathF.Abs(a); s["Abdomen.Size"] += 0.05f * MathF.Sin(t * MathF.Tau * 4); })),
            // Jumps at somebody and bites. The game carries it while its feet are off the ground.
            ("Attack", () => Act(m, "Attack", 1.6f, 0.62f, Kin(m).At(0.28f, [("Y", -0.32f), ("Z", -0.25f), ("Shears.Open", 0.3f), .. Paws(m, 0)]).At(0.40f, [("Y", 0.35f), ("Z", 0.25f), ("Pitch", -0.30f), .. Paws(m, 0)])
                .At(0.56f, [("Y", 0.75f), ("Z", 0.55f), ("Pitch", -0.35f), ("Shears.Open", 1.0f), .. Paws(m, 0.02f, 0.35f, 1)]).At(0.64f, ("Shears.Open", -0.12f)).At(0.86f, [("Y", 0.02f), ("Z", 0.15f), ("Pitch", 0.05f), .. Paws(m, 0)]).At(1.0f, ("Y", -0.25f)).Home(1.6f))),
            ("Attack2", () => Act(m, "Attack2", 1.1f, 0.42f, Kin(m).At(0.24f, ("Z", -0.35f), ("Y", -0.10f), ("Pitch", -0.12f), ("Shears.Open", 1.0f)).At(0.40f, ("Z", 0.65f), ("Pitch", 0.04f), ("Shears.Open", 1.0f)).At(0.47f, ("Shears.Open", -0.12f)).At(0.70f, ("Z", 0.35f), ("Head.p", 0.2f)).Home(1.1f))),
            // Bites, holds on and shakes.
            ("Attack3", () => Act(m, "Attack3", 1.9f, 0.42f, Kin(m).At(0.24f, ("Z", -0.35f), ("Pitch", -0.12f), ("Shears.Open", 1.0f)).At(0.40f, ("Z", 0.60f), ("Pitch", 0.04f), ("Shears.Open", 1.0f)).At(0.47f, ("Shears.Open", 0)).At(1.35f, ("Z", 0.20f), ("Pitch", -0.12f), ("Shears.Open", 0)).Home(1.9f),
                (t, s) => { float on = Within(t, 0.46f, 1.4f, 0.12f); s["Yaw"] += 0.25f * MathF.Sin(t * 24) * on; s["Abdomen.y"] -= 0.25f * MathF.Sin(t * 24 - 0.6f) * on; })),
            // Sits on somebody, legs closed around them, and drinks. The game puts it there.
            ("Latch", () => Be(m, "Latch", 1.8f, (t, s) => { foreach (var (n, v) in Paws(m, -0.30f, -0.05f, 1)) s[n] += v * (n.EndsWith("Free") ? 1 : m.Unit); float gulp = MathF.Pow(0.5f + 0.5f * MathF.Sin(t * MathF.Tau * 3), 2); s["Head.p"] += 0.35f; s["Shears.Open"] -= 0.10f; s["Abdomen.Size"] += 0.06f + 0.09f * gulp; s["Pitch"] += 0.04f * gulp; })),
            // Tumbles out of something that has died, and lands on its feet.
            ("Spill", () => Act(m, "Spill", 1.9f, 1.02f, Kin(m).At(0, [("Y", 1.6f), ("Z", -1.6f), ("Pitch", -2.6f), ("Roll", 0.6f), .. Paws(m, -0.40f, 0.10f, 1)]).At(0.45f, ("Y", 1.7f), ("Z", -0.8f), ("Pitch", -1.3f), ("Roll", 0.3f)).At(0.88f, [("Y", 0.45f), ("Z", -0.10f), ("Pitch", 0), ("Roll", 0), .. Paws(m, 0, 0.10f, 1)])
                .At(1.02f, [("Y", 0.02f), ("Z", 0), .. Paws(m, 0)]).At(1.18f, ("Y", -0.34f), ("Abdomen.p", 0.2f)).At(1.42f, ("Yaw", 0.4f), ("Y", 0.05f), ("Abdomen.p", 0)).At(1.64f, ("Yaw", -0.25f)).Home(1.9f))),
        ]);
    }
}

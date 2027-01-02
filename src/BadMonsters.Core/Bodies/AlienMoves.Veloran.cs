namespace BadMonsters.Core.Bodies;

/// <summary>
/// Moves like something that has never been in a hurry and weighs as much as a truck. It grazes, calls its herd and fans itself with
/// its crest. Whoever comes too close is warned for a long time, pushed away with the head, and only then trampled.
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>What the poses below are made for: length of a hind leg.</summary>
    private const float VeloranLeg = 0.750f;

    /// <summary>Its tail hangs, and has no room for that when it lies: it goes straight back then. With short legs it can go down less.</summary>
    private void FitVeloran(Stance s)
    {
        float laid = Geo.Smooth(-0.20f, -0.55f, s["Y"]) * (1 - Geo.Smooth(-0.5f, -1.1f, s["Roll"]));
        s["Tail1.p"] += 0.30f * laid; s["Tail2.p"] += 0.34f * laid; s["Tail3.p"] += 0.14f * laid;
        // On stout limbs it lies higher, and with short ones it cannot rear up so far without sitting down.
        s["Y"] += 0.07f * _stout * laid;
        foreach (var arm in (string[])["armL", "armR"]) s[arm + ".Y"] += 0.05f * _stout * laid;
        if (s["Pitch"] < 0) s["Pitch"] *= _stride * _stride;
        if (s["Y"] < 0) s["Y"] *= _stride * _stride;
    }

    private (string, Func<Clip>)[] VeloranMoves() =>
    [
        ("Idle", () => Stay("Idle", 5.6f, Ponder)),
        ("Idle2", () => Stay("Idle2", 8.4f, (t, s) =>
        {
            Ponder(Part(t * 2), s);
            float left = Within(t, 0.06f, 0.46f, 0.12f), right = Within(t, 0.52f, 0.94f, 0.12f), look = left - right;
            s["Neck.y"] += 0.26f * look; s["Neck2.y"] += 0.30f * look; s["Head.y"] += 0.24f * look; s["Neck2.p"] -= 0.10f * (left + right); s["Head.p"] += 0.10f * (left + right); s["Chest.y"] += 0.04f * look; Crests(s, 0.10f * (left + right), 0);
        })),
        // Fans itself. The crest is how it gets rid of its warmth.
        ("Idle3", () => Stay("Idle3", 6.4f, (t, s) =>
        {
            Ponder(t, s);
            float on = Within(t, 0.12f, 0.80f, 0.12f);
            Crests(s, on * (0.16f - 0.30f * MathF.Cos(t * MathF.Tau * 7)), on * 0.06f * MathF.Sin(t * MathF.Tau * 7)); s["Neck2.p"] -= 0.05f * on; s["Head.r"] += 0.05f * MathF.Sin(t * MathF.Tau * 2) * on; s["Tail.y"] += 0.22f * MathF.Sin(t * MathF.Tau * 4) * on;
        })),
        ("Walk", () => Go("Walk", Plod(1.70f, 0.68f, 0.56f, 0.10f))),
        ("Trot", () => Go("Trot", new(0.96f, 0.54f, 0.66f, 0.13f, [0, 0.5f, 0.68f, 0.18f], (t, s) =>
        {
            Ramble(t, s, 0.9f); s["Y"] += -0.04f + 0.016f * Wave(2 * t - 0.30f); s["Neck.p"] += 0.10f; s["Neck2.p"] += 0.05f * Wave(2 * t - 0.4f); s["Head.p"] -= 0.05f; Crests(s, -0.10f - 0.05f * Wave(2 * t - 0.5f), 0);
        }) { Tip = 0.30f })),
        // All of them, when one of them runs.
        ("Run", () => Go("Run", Stampede(0.84f, 0.36f, 0.74f, 0.16f, 0.9f))),
        ("Run2", () => Go("Run2", Stampede(0.84f, 0.36f, 0.74f, 0.16f, 0.9f) with { Lands = Staggered })),
        ("Sprint", () => Go("Sprint", Stampede(0.66f, 0.30f, 0.80f, 0.19f, 1.15f))),
        ("Sprint2", () => Go("Sprint2", Stampede(0.66f, 0.30f, 0.80f, 0.19f, 1.15f) with { Lands = Staggered })),
        ("WalkBack", () => Go("WalkBack", Plod(1.80f, 0.72f, 0.38f, 0.09f) with { Heading = 180, Lands = [0, 0.5f, 0.25f, 0.75f] })),
        ("WalkLeft", () => Go("WalkLeft", Plod(1.55f, 0.68f, 0.24f, 0.09f) with { Heading = 90 })),
        ("WalkRight", () => Go("WalkRight", Plod(1.55f, 0.68f, 0.24f, 0.09f) with { Heading = -90, Lands = [0.75f, 0.25f, 0.5f, 0] })),
        ("TurnLeft", () => Turning("TurnLeft", 1, 1.45f, 0.64f, 0.34f, 0.09f, [0, 0.5f, 0.5f, 0], (t, s) => { Ramble(t, s, 0.4f); s["Neck.y"] += 0.22f; s["Neck2.y"] += 0.18f; s["Head.y"] += 0.10f; s["Chest.y"] += 0.05f; s["Spine.y"] += 0.05f; })),
        ("TurnRight", () => Turning("TurnRight", -1, 1.45f, 0.64f, 0.34f, 0.09f, [0.5f, 0, 0, 0.5f], (t, s) => { Ramble(t + 0.5f, s, 0.4f); s["Neck.y"] -= 0.22f; s["Neck2.y"] -= 0.18f; s["Head.y"] -= 0.10f; s["Chest.y"] -= 0.05f; s["Spine.y"] -= 0.05f; })),

        // ---------------- most of its day
        ("Graze", () => Stay("Graze", 6.0f, (t, s) =>
        {
            float pull = MathF.Max(0, Wave(t * 4 - 0.25f)), side = MathF.Sin(t * MathF.Tau);
            Grazing(s, 1);
            s["Neck.p"] -= 0.05f * pull; s["Head.p"] -= 0.14f * pull; s["Neck.y"] += 0.10f * side; s["Neck2.y"] += 0.10f * side; s["Head.r"] += 0.08f * MathF.Sin(t * MathF.Tau * 2); s["Jaw.p"] += 0.05f + 0.07f * Wave(t * 12); s["X"] += 0.02f * side; s["Tail.y"] += 0.14f * MathF.Sin(t * MathF.Tau * 2); Crests(s, -0.12f + 0.06f * Wave(t * 4), 0);
        })),
        ("GrazeDown", () => Once("GrazeDown", 1.8f, null, new Score(this).At(1.3f, Grazed(1.04f)).At(1.8f, Grazed(1)))),
        ("GrazeUp", () => Once("GrazeUp", 1.9f, null, new Score(this).At(0, Grazed(1)).At(0.25f, Grazed(0.96f)).Home(1.9f))),
        // From a tree, as high as it can.
        ("Browse", () => Stay("Browse", 5.0f, (t, s) =>
        {
            Ponder(t, s);
            float tug = Within(t, 0.30f, 0.48f, 0.08f), chew = Within(t, 0.50f, 0.97f, 0.06f), up = 1 - Within(t, 0.50f, 0.98f, 0.16f) * 0.6f;
            s["Pitch"] -= 0.05f * up; s["Neck.p"] -= 0.26f * up; s["Neck2.p"] -= 0.12f * up; s["Head.p"] += 0.02f * up + 0.16f * tug; s["Neck2.y"] += 0.10f * tug; s["Head.r"] += 0.14f * tug; s["Jaw.p"] += 0.16f * Within(t, 0.12f, 0.32f, 0.07f) + chew * (0.05f + 0.06f * Wave(t * 9)); Crests(s, 0.12f * tug, 0);
        })),
        // Calls the herd, and waits for an answer.
        ("Call", () => Once("Call", 3.8f, 0.95f, new Score(this)
            .At(0.50f, ("Y", -0.05f), ("Neck.p", 0.16f), ("Neck2.p", 0.14f), ("Head.p", 0.10f), ("CrestR.y", -0.10f), ("CrestL.y", 0.10f)).At(0.95f, ("Y", 0), ("Pitch", -0.03f), ("Neck.p", -0.24f), ("Neck2.p", -0.12f), ("Head.p", -0.16f), ("Jaw.p", 0.34f), ("CrestR.y", 0.34f), ("CrestL.y", -0.34f))
            .At(2.10f, ("Pitch", -0.03f), ("Neck.p", -0.26f), ("Neck2.p", -0.12f), ("Head.p", -0.12f), ("Jaw.p", 0.28f), ("CrestR.y", 0.30f), ("CrestL.y", -0.30f)).At(2.50f, ("Jaw.p", 0), ("Head.p", 0.02f), ("Neck.p", -0.14f)).At(3.05f, ("Head.r", 0.20f), ("Head.y", 0.16f), ("CrestR.y", 0.10f), ("CrestL.y", -0.10f)).Home(3.8f),
            (t, s) => { float on = Within(t, 0.85f, 2.4f, 0.25f); s["Jaw.p"] += 0.02f * MathF.Sin(t * 36) * on; s["Neck.y"] += 0.04f * MathF.Sin(t * 5) * on; s["Tail.y"] += 0.15f * MathF.Sin(t * 5) * on; })),
        // For one of its own, or somebody who has been patient: the feelers reach out.
        ("Greet", () => Once("Greet", 3.4f, 1.20f, new Score(this)
            .At(0.80f, ("Z", 0.05f), ("Y", -0.07f), ("Neck.p", 0.52f), ("Neck2.p", 0.10f), ("Head.p", -0.34f), ("CrestR.y", -0.14f), ("CrestL.y", 0.14f)).At(1.20f, ("Z", 0.09f), ("Neck.p", 0.58f), ("Head.p", -0.44f), ("Head.r", 0.14f)).At(1.75f, ("Neck.p", 0.54f), ("Head.p", -0.34f), ("Head.r", -0.14f)).At(2.25f, ("Neck.p", 0.56f), ("Head.p", -0.42f), ("Head.r", 0.06f)).Home(3.4f))),

        // ---------------- leave it alone
        ("Notice", () => Once("Notice", 2.0f, null, new Score(this)
            .At(0.20f, ("Neck.p", -0.14f), ("Head.p", 0.06f), ("CrestR.y", 0.20f), ("CrestL.y", -0.20f)).At(0.75f, ("Neck.p", -0.16f), ("Head.p", 0.12f), ("Head.r", 0.16f), ("CrestR.y", 0.26f), ("CrestL.y", -0.26f)).At(1.35f, ("Neck.p", -0.06f), ("Head.r", 0), ("CrestR.y", 0.14f), ("CrestL.y", -0.14f)).Home(2.0f))),
        // Crest out, head low, and it scrapes the ground.
        ("Threaten", () => Stay("Threaten", 3.4f, (t, s) =>
        {
            float shake = MathF.Sin(t * MathF.Tau), paw = Within(t, 0.30f, 0.62f, 0.10f), drag = Geo.Smooth(0.40f, 0.60f, t);
            s["Y"] -= 0.06f; s["Z"] -= 0.02f; s["Pitch"] += 0.03f; s["Neck.p"] += 0.44f; s["Neck2.p"] += 0.10f; s["Head.p"] -= 0.06f; s["Neck.y"] += 0.10f * shake; s["Head.r"] += 0.16f * MathF.Sin(t * MathF.Tau + 0.6f); s["Jaw.p"] += 0.05f + 0.03f * MathF.Sin(t * MathF.Tau * 3); Crests(s, 0.40f + 0.05f * MathF.Sin(t * MathF.Tau * 3), 0.05f * shake);
            s["X"] += 0.045f * paw; s["armR.Y"] += 0.07f * Within(t, 0.28f, 0.46f, 0.08f) + (0.030f + 0.03f * _stout) * paw; s["armR.Z"] += (0.14f - 0.26f * drag) * paw; s["Tail.y"] += 0.16f * MathF.Sin(t * MathF.Tau * 2);
        })),
        // Pushes with its whole neck, from its right to its left.
        ("Attack", () => Once("Attack", 1.7f, 0.66f, new Score(this)
            .At(0.42f, ("Chest.y", -0.06f), ("Neck.y", -0.44f), ("Neck2.y", -0.34f), ("Head.y", -0.20f), ("Neck.p", 0.34f), ("Head.r", 0.14f), ("X", 0.04f), ("Y", -0.04f), ("CrestR.y", 0.24f), ("CrestL.y", -0.24f))
            .At(0.66f, ("Chest.y", 0.05f), ("Neck.y", 0.12f), ("Neck2.y", 0.06f), ("Head.y", 0.06f), ("Neck.p", 0.38f), ("Head.r", -0.16f), ("X", -0.04f), ("Z", 0.06f)).At(0.86f, ("Neck.y", 0.44f), ("Neck2.y", 0.34f), ("Head.y", 0.12f), ("Neck.p", 0.30f)).Home(1.7f))),
        // Up, and down on whatever is there with both front feet.
        ("Attack2", () => Once("Attack2", 2.3f, 1.06f, new Score(this)
            .At(0.34f, [("Y", -0.13f), ("Z", -0.06f), ("Neck.p", 0.14f), .. Four4(0, 0)]).At(0.52f, ("arm*.Free", 0), ("arm*.Y", 0), ("arm*.Z", 0), ("arm*.p", 0))
            .At(0.80f, ("Pitch", -0.50f), ("Y", 0.06f), ("Z", -0.16f), ("Spine.p", -0.09f), ("Neck.p", 0.30f), ("Head.p", 0.06f), ("Jaw.p", 0.20f), ("arm*.Free", 0.90f), ("arm*.Y", 0.10f), ("arm*.Z", 0.10f), ("arm*.p", 0.30f), ("CrestR.y", 0.36f), ("CrestL.y", -0.36f))
            .At(1.06f, ("Pitch", 0.03f), ("Y", -0.07f), ("Z", 0.07f), ("Spine.p", 0), ("Neck.p", 0.26f), ("Jaw.p", 0.06f), ("arm*.Free", 0), ("arm*.Y", 0), ("arm*.Z", 0.10f), ("arm*.p", 0)).At(1.22f, ("Y", -0.13f), ("Neck.p", 0.36f), ("Head.p", 0.10f)).At(1.60f, ("Y", -0.04f), ("armL.Z", 0.10f), ("armL.Y", 0), ("armR.Z", 0.10f), ("armR.Y", 0))
            .At(1.75f, ("armL.Z", 0.05f), ("armL.Y", 0.07f)).At(1.88f, ("armL.Z", 0), ("armL.Y", 0), ("armR.Z", 0.10f), ("armR.Y", 0)).At(2.02f, ("armR.Z", 0.05f), ("armR.Y", 0.07f)).At(2.15f, ("armR.Z", 0), ("armR.Y", 0)).Home(2.3f))),
        // For whoever stands behind it: one hind leg.
        ("Attack3", () => Once("Attack3", 1.5f, 0.60f, new Score(this)
            .At(0.30f, ("X", 0.07f), ("Roll", 0.02f), ("Y", -0.05f), ("Neck.y", -0.24f), ("Neck2.y", -0.20f), ("legR.Y", 0.12f), ("legR.Z", 0.12f), ("legR.p", 0.2f)).At(0.60f, ("X", 0.08f), ("Pitch", 0.05f), ("legR.Y", 0.22f), ("legR.Z", -0.30f), ("legR.p", 1.0f)).At(0.84f, ("legR.Y", 0.10f), ("legR.Z", -0.06f), ("legR.p", 0.3f), ("Pitch", 0)).At(1.08f, ("legR.Y", 0), ("legR.Z", 0), ("legR.p", 0)).Home(1.5f))),

        // ---------------- hurt
        ("Hit", () => Once("Hit", 1.0f, null, new Score(this).At(0.10f, ("Z", -0.05f), ("Neck.p", -0.16f), ("Head.p", -0.12f), ("Jaw.p", 0.24f), ("CrestR.y", 0.24f), ("CrestL.y", -0.24f)).At(0.32f, ("Z", -0.06f), ("Neck.p", 0.10f), ("Head.p", 0.06f), ("Jaw.p", 0.04f), ("Y", -0.05f)).Home(1.0f))),
        ("HitBack", () => Once("HitBack", 1.0f, null, new Score(this).At(0.10f, ("Z", 0.05f), ("Pitch", 0.02f), ("Y", -0.04f), ("Neck.p", -0.20f), ("Jaw.p", 0.24f), ("CrestR.y", 0.20f), ("CrestL.y", -0.20f)).At(0.32f, ("Z", 0.06f), ("Neck.p", -0.04f), ("Jaw.p", 0.06f), ("Y", -0.06f)).Home(1.0f))),
        ("HitLeft", () => Bumped("HitLeft", 1)), ("HitRight", () => Bumped("HitRight", -1)),
        ("Stagger", () => Once("Stagger", 2.6f, null, new Score(this)
            .At(0.20f, ("Z", -0.06f), ("Neck.p", -0.20f), ("Jaw.p", 0.30f), ("Chest.y", -0.05f), ("CrestR.y", 0.24f), ("CrestL.y", -0.24f)).Step("armR", 0.20f, 0.55f, -0.07f, -0.10f, 0.09f)
            .At(0.75f, ("X", -0.06f), ("Y", -0.11f), ("Neck.p", 0.30f), ("Neck.y", 0.20f), ("Chest.r", 0.05f), ("Head.r", 0.14f), ("Jaw.p", 0.08f), ("CrestR.y", -0.06f), ("CrestL.y", 0.06f)).At(1.30f, ("X", 0.05f), ("Y", -0.10f), ("Chest.r", -0.05f), ("Neck.y", -0.18f), ("Head.r", -0.12f)).Step("armR", 1.55f, 1.90f, 0, 0, 0.08f).At(1.95f, ("X", 0), ("Y", -0.05f), ("Chest.r", 0), ("Neck.y", 0.04f), ("Neck.p", 0.10f)).Home(2.6f))),

        // ---------------- down
        ("LieDown", () => Once("LieDown", 4.0f, null, new Score(this)
            .At(0.9f, ("Y", -0.12f), ("Neck.p", 0.10f), ("arm*.Free", 0.02f), ("leg*.Free", 0.02f), ("arm*.Z", 0), ("arm*.X", 0), ("leg*.Z", 0), ("leg*.X", 0)).At(1.8f, ("Y", -0.20f), ("Pitch", 0.07f), ("arm*.X", 0.08f), ("arm*.Y", 0.05f), ("arm*.Z", 0.58f), ("Neck.p", 0)).At(2.9f, [.. RestingV.Where(l => !l.Item1.StartsWith("Neck") && !l.Item1.StartsWith("Head") && !l.Item1.StartsWith("Crest"))]).At(4.0f, RestingV))),
        ("Sleep", () => Stay("Sleep", 7.0f, (t, s) => { foreach (var (n, v) in RestingV) s.Add(n, v); float air = 0.5f - 0.5f * Wave(t); s["Y"] += 0.014f * air; s["Chest.p"] -= 0.012f * air; s["Neck.p"] += 0.012f * air; Crests(s, 0.03f * air, 0); }, true)),
        ("WakeUp", () => Once("WakeUp", 3.4f, null, new Score(this).At(0, RestingV).At(0.60f, ("Neck.p", 0.06f), ("Neck2.p", 0), ("Neck.y", 0), ("Neck2.y", 0), ("Head.p", 0.04f), ("Head.r", 0), ("CrestL.p", 0), ("CrestR.p", 0)).At(1.30f, ("Y", -0.40f), ("Pitch", 0)).At(1.45f, [.. RestingV.Where(l => l.Item1.Contains("arm") || l.Item1.Contains("leg"))])
            .Step("legR", 1.50f, 1.80f, 0, 0, 0.08f).Step("armL", 1.85f, 2.30f, 0, 0, 0.10f).Step("legL", 1.95f, 2.25f, 0, 0, 0.08f).Step("armR", 2.22f, 2.66f, 0, 0, 0.10f).At(1.80f, ("Y", -0.22f), ("Pitch", 0.03f)).At(2.15f, ("Y", -0.09f)).At(2.70f, ("Y", -0.05f), ("Pitch", 0), ("arm*.Free", 0), ("leg*.Free", 0)).Home(3.4f))),
        // Its knees give way, the front ones first.
        ("Death", () => Once("Death", 4.4f, null, new Score(this)
            .At(0.40f, ("Neck.p", -0.24f), ("Head.p", -0.14f), ("Jaw.p", 0.34f), ("Limp", 0), ("CrestR.y", 0.24f), ("CrestL.y", -0.24f)).At(1.00f, ("Y", -0.14f), ("Neck.p", 0.16f), ("Neck.y", 0.10f), ("Jaw.p", 0.12f), ("arm*.Free", 0.02f), ("leg*.Free", 0.02f), ("arm*.X", 0), ("arm*.Z", 0), ("leg*.X", 0), ("leg*.Z", 0))
            .At(1.60f, ("Y", -0.22f), ("Pitch", 0.07f), ("Neck.p", 0), ("arm*.X", 0.08f), ("arm*.Y", 0.05f), ("arm*.Z", 0.58f), ("Limp", 0.2f)).At(2.35f, [.. RestingV.Where(l => l.Item1 is "Y" || l.Item1.Contains("arm") || l.Item1.Contains("leg")), ("Pitch", -0.03f), ("Roll", 0.03f), ("Neck.p", 0.10f), ("Limp", 0.6f)])
            .At(3.20f, ("Roll", 0.06f), ("Neck.p", 0.64f), ("Neck2.p", 0.32f), ("Neck.y", 0.24f), ("Neck2.y", 0.14f), ("Head.p", -0.46f), ("CrestL.p", -0.34f), ("CrestR.p", -0.34f), ("Head.r", 0.20f), ("Limp", 1), ("CrestR.y", -0.10f), ("CrestL.y", 0.10f)).At(3.45f, ("Neck.p", 0.61f), ("Jaw.p", 0.16f)).At(4.4f, ("Neck.p", 0.66f), ("Neck2.p", 0.33f), ("Head.r", 0.26f), ("Jaw.p", 0.10f)))),
        // Falls over like a tree.
        ("Death2", () => Once("Death2", 3.6f, null, new Score(this)
            .At(0.25f, [("Neck.y", 0.24f), ("Neck.p", -0.12f), ("Jaw.p", 0.34f), ("Roll", 0.03f), ("Limp", 0), .. Four4(0, 0), .. Placed]).At(0.95f, ("Roll", -0.30f), ("X", 0.12f), ("Y", -0.05f), ("armR.Free", 0.5f), ("legR.Free", 0.5f), ("armR.Y", 0.06f), ("legR.Y", 0.04f))
            .At(1.55f, [("Roll", -1.36f), ("X", 0.50f), ("Y", -0.66f), ("CrestL.y", 0.46f), ("CrestR.y", -0.10f), ("arm*.X", -0.10f), ("leg*.X", -0.10f), ("Neck.y", 0), ("Neck2.r", 0.06f), ("Neck.r", 0.08f), .. Four4(1, 0.03f), ("Limp", 0.7f)]).At(1.75f, ("Roll", -1.27f), ("Neck.r", -0.10f), ("Neck2.r", -0.14f)).At(1.98f, ("Roll", -1.36f), ("Limp", 1), ("Jaw.p", 0.16f), ("Neck.r", -0.04f), ("Neck2.r", -0.10f)).At(3.6f, ("Neck.p", 0.14f), ("Jaw.p", 0.10f), ("arm*.p", 0.2f), ("leg*.p", 0.2f)))),
    ];

    /// <summary>On its belly, legs folded, head on the ground beside them.</summary>
    private static readonly (string, float)[] RestingV = [("Y", -0.58f), ("Pitch", -0.03f), ("Neck.p", 0.68f), ("Neck2.p", 0.33f), ("Neck.y", 0.20f), ("Neck2.y", 0.16f), ("Head.p", -0.58f), ("Head.r", 0.05f), ("CrestL.p", -0.24f), ("CrestR.p", -0.24f), ("arm*.Free", 0.02f), ("arm*.X", 0.10f), ("arm*.Y", 0.030f), ("arm*.Z", 0.58f), ("leg*.Free", 0.02f), ("leg*.X", 0.15f), ("leg*.Z", 0.22f)];

    private static (string, float)[] Grazed(float much) => [("Y", -0.125f * much), ("Pitch", 0.07f * much), ("Chest.p", 0.10f * much), ("Neck.p", 0.79f * much), ("Neck2.p", 0.34f * much), ("Head.p", 0.05f * much), ("CrestL.p", -0.34f * much), ("CrestR.p", -0.34f * much)];
    private static void Grazing(Stance s, float much) { foreach (var (n, v) in Grazed(much)) s[n] += v; }

    /// <summary>The leaves of its crest: spread to both sides, or laid back with less than 0.</summary>
    private static void Crests(Stance s, float spread, float lift) { s["CrestL.y"] -= spread; s["CrestR.y"] += spread; s["CrestL.p"] -= lift; s["CrestR.p"] -= lift; }

    private static void Ponder(float t, Stance s)
    {
        float air = MathF.Sin(t * MathF.Tau), late = MathF.Sin(t * MathF.Tau - 0.9f);
        s["Y"] += 0.006f * air - 0.006f; s["Chest.p"] -= 0.008f * air; s["Neck.p"] += 0.020f * late; s["Neck2.p"] += 0.014f * late; s["Head.p"] -= 0.016f * late; s["X"] += 0.014f * MathF.Sin(t * MathF.Tau + 1.1f); s["Neck.y"] += 0.04f * MathF.Sin(t * MathF.Tau + 0.4f); s["Neck2.y"] += 0.03f * MathF.Sin(t * MathF.Tau); s["Jaw.p"] += 0.012f + 0.012f * late;
        s["Tail.y"] += 0.10f * MathF.Sin(t * MathF.Tau + 2); Crests(s, 0.03f * late, 0);
    }

    /// <summary>Its weight goes from one side to the other, and the head nods with every front foot.</summary>
    private static void Ramble(float t, Stance s, float big)
    {
        float left = Wave(t - 0.34f), ahead = Wave(t - 0.05f);
        s["X"] += 0.028f * left * big; s["Roll"] += 0.022f * left * big; s["Chest.r"] += 0.022f * left * big; s["Yaw"] -= 0.026f * ahead * big; s["Spine.y"] += 0.030f * Wave(t - 0.10f) * big; s["Chest.y"] += 0.030f * ahead * big; s["Neck.y"] -= 0.040f * ahead * big; s["Neck.r"] -= 0.02f * left * big;
        s["Y"] += 0.010f * Wave(2 * t - 0.68f) * big; s["Neck.p"] += (0.05f + 0.040f * Wave(2 * t - 0.42f)) * big; s["Neck2.p"] += 0.030f * Wave(2 * t - 0.52f) * big; s["Head.p"] -= 0.045f * Wave(2 * t - 0.46f) * big; s["Tail.y"] += 0.12f * MathF.Sin(t * MathF.Tau - 0.5f) * big; Crests(s, 0.035f * Wave(2 * t - 0.60f) * big, 0.02f * Wave(2 * t - 0.60f) * big);
    }

    private static Gait Plod(float cycle, float stand, float step, float lift) => new(cycle, stand, step, lift, [0, 0.5f, 0.75f, 0.25f], (t, s) => { Ramble(t, s, 1); s["Y"] -= 0.03f; }) { Tip = 0.25f };

    /// <summary>A gallop that shakes the ground: the back stays stiff, the whole animal rocks.</summary>
    private static Gait Stampede(float cycle, float stand, float step, float lift, float big) => new(cycle, stand, step, lift, [0.50f, 0.56f, 0, 0.09f], (t, s) =>
    {
        float fold = Wave(t - 0.04f) * big, front = Wave(t - 0.55f - stand / 2) * big;
        s["Pitch"] += -0.055f * fold + 0.040f * front; s["Spine.p"] += 0.045f * fold; s["Chest.p"] += 0.02f * fold; s["Neck.p"] += 0.26f - 0.05f * fold + 0.07f * front; s["Neck2.p"] += 0.05f * front; s["Head.p"] -= 0.16f + 0.05f * front; s["Chest.r"] += 0.02f * Wave(t - 0.7f);
        s["Y"] += -0.05f + 0.030f * Wave(2 * t - 0.80f) * big; s["Jaw.p"] += 0.07f - 0.05f * front; Crests(s, -0.20f + 0.08f * Wave(t - 0.75f) * big, 0.05f * Wave(t - 0.65f) * big); s["Tail.p"] += 0.30f + 0.10f * Wave(t - 0.3f); s["Tail.y"] += 0.08f * Wave(t);
    }) { Tip = 0.45f };

    private Clip Bumped(string name, float side) => Once(name, 1.0f, null, new Score(this)
        .At(0.10f, ("X", -0.05f * side), ("Chest.r", 0.04f * side), ("Neck.y", 0.20f * side), ("Head.r", 0.12f * side), ("Jaw.p", 0.24f), ("CrestR.y", 0.20f), ("CrestL.y", -0.20f)).At(0.32f, ("X", -0.06f * side), ("Chest.r", -0.01f * side), ("Neck.y", -0.10f * side), ("Head.r", 0), ("Jaw.p", 0.05f), ("Y", -0.05f)).Home(1.0f));
}

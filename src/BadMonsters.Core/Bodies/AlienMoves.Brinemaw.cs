namespace BadMonsters.Core.Bodies;

/// <summary>
/// Moves like a crocodile that has eaten a bus: on land its body bends from side to side over four legs that stand far out, and its
/// belly is never far from the mud. In the water its legs lie back along its sides and all of it is a tail.
/// <para>In the water it has the same origin and the same height as on land, so that a game can go from one to the other wherever its
/// feet lose the ground. How far up the water stands when it floats is in the file, as "waterline".</para>
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>What the poses below are made for: length of a hind leg.</summary>
    private const float BrinemawLeg = 0.965f;
    /// <summary>And how high its belly is when it stands.</summary>
    private const float BrinemawBelly = 0.40f;

    /// <summary>
    /// Lays its tail along the ground when the body goes down or rears up. Left alone it would be pushed up at its root and stand in
    /// the air like a scorpion's.
    /// </summary>
    private void FitBrinemaw(Stance s)
    {
        // Short legs do not reach as far when it lunges.
        s["Z"] *= _stride;
        float low = Geo.Clamp01(-s["Y"] / (0.42f * _higher)), up = Geo.Clamp01(-s["Pitch"] / 0.46f);
        s["Tail1.p"] += 0.23f * low + 0.24f * up; s["Tail2.p"] += 0.03f * low + 0.28f * up; s["Tail3.p"] += 0.12f * up; s["Tail4.p"] -= 0.07f * low; s["Tail5.p"] -= 0.11f * low; s["Tail6.p"] -= 0.13f * low;
    }

    /// <summary>The movements that need water under them from beginning to end.</summary>
    private static readonly string[] Waterborne = ["Float", "Swim", "SwimFast", "SwimBack", "SwimLeft", "SwimRight", "FloatLeft", "FloatRight", "Sink", "Lurk", "Rise", "SwimAttack", "DeathRoll", "SwimHit", "SwimDeath"];

    private (string, Func<Clip>)[] BrinemawMoves() =>
    [
        // ---------------- on land
        ("Idle", () => Stay("Idle", 4.6f, Gills)),
        // Tastes the air to both sides.
        ("Idle2", () => Stay("Idle2", 6.4f, (t, s) =>
        {
            Gills(Part(t * 2), s);
            float look = Within(t, 0.04f, 0.48f, 0.12f) - Within(t, 0.52f, 0.96f, 0.12f);
            s["Neck.y"] += 0.26f * look; s["Head.y"] += 0.20f * look; s["Chest.y"] += 0.07f * look; s["Head.p"] -= 0.10f * MathF.Abs(look); Taste(t, s, 4, 0.5f * MathF.Abs(look));
        })),
        // Yawns, and one sees how far that goes.
        ("Idle3", () => Stay("Idle3", 5.6f, (t, s) =>
        {
            Gills(t, s);
            float on = Within(t, 0.18f, 0.70f, 0.20f);
            s["Neck.p"] -= 0.12f * on; s["Head.p"] -= 0.26f * on; s["Jaw.p"] += 0.62f * on; s["Head.r"] += 0.10f * on * MathF.Sin(t * MathF.Tau); s["Chest.p"] -= 0.04f * on; Taste(t, s, 6, 0.3f * on);
        })),
        ("Walk", () => Go("Walk", Wallow(1.75f, 0.66f, 0.62f, 0.13f, 1))),
        ("Run", () => Go("Run", Wallow(0.86f, 0.46f, 0.80f, 0.19f, 1.15f) with { Lands = [0, 0.5f, 0.54f, 0.04f], Tip = 0.6f })),
        // Everything it has, for a few seconds: nobody outruns it on the beach.
        ("Sprint", () => Go("Sprint", Wallow(0.62f, 0.38f, 0.86f, 0.22f, 1.25f) with { Lands = [0, 0.5f, 0.54f, 0.04f], Tip = 0.7f })),
        // The same two as a wolf would do them: the back folds and stretches, up and down instead of from side to side.
        ("Gallop", () => Go("Gallop", Lope(0.84f, 0.34f, 0.88f, 0.26f, 1.15f))),
        ("GallopFast", () => Go("GallopFast", Lope(0.62f, 0.27f, 0.92f, 0.30f, 1.45f))),
        ("Gallop2", () => Go("Gallop2", Lope(0.84f, 0.34f, 0.88f, 0.26f, 1.15f) with { Lands = Staggered })),
        ("GallopFast2", () => Go("GallopFast2", Lope(0.62f, 0.27f, 0.92f, 0.30f, 1.45f) with { Lands = Staggered })),
        // One leap after the other, and the whole length of it whips through each.
        ("SprintLeap", () => Leaping("SprintLeap", new(0.90f, 0.17f, 0.80f, 0.42f, -0.10f, -0.03f, 0.16f, 0.12f), Whip)),
        // On its belly through reeds.
        ("Crawl", () => Go("Crawl", Wallow(2.4f, 0.72f, 0.50f, 0.09f, 1.35f, 0.24f))),
        ("WalkBack", () => Go("WalkBack", Wallow(1.9f, 0.68f, 0.46f, 0.12f, 0.8f) with { Heading = 180, Lands = [0, 0.5f, 0.25f, 0.75f] })),
        ("WalkLeft", () => Go("WalkLeft", Wallow(1.5f, 0.64f, 0.30f, 0.12f, 0.35f) with { Heading = 90 })),
        ("WalkRight", () => Go("WalkRight", Wallow(1.5f, 0.64f, 0.30f, 0.12f, 0.35f) with { Heading = -90, Lands = [0.75f, 0.25f, 0.5f, 0] })),
        ("TurnLeft", () => Turning("TurnLeft", 1, 1.5f, 0.64f, 0.34f, 0.12f, [0, 0.5f, 0.5f, 0], (t, s) => { Gills(t, s); Bend(s, 0.16f); s["Y"] -= 0.02f; })),
        ("TurnRight", () => Turning("TurnRight", -1, 1.5f, 0.64f, 0.34f, 0.12f, [0.5f, 0, 0, 0.5f], (t, s) => { Gills(t, s); Bend(s, -0.16f); s["Y"] -= 0.02f; })),
        ("Notice", () => Once("Notice", 1.9f, null, new Score(this)
            .At(0.20f, ("Jaw.p", -0.12f), ("Neck.p", 0.06f)).At(0.62f, ("Neck.p", -0.16f), ("Head.p", -0.12f), ("Head.r", 0.12f), ("Y", 0.04f), ("Jaw.p", 0.08f))
            .At(1.20f, ("Neck.p", 0.10f), ("Head.p", -0.10f), ("Head.r", 0), ("Y", -0.10f), ("Jaw.p", 0.20f)).Home(1.9f), (t, s) => Taste(t, s, 3, 0.6f * Within(t, 0.3f, 1.5f)))),
        ("Roar", () => Once("Roar", 3.4f, 0.95f, new Score(this)
            .At(0.60f, ("Y", -0.10f), ("Z", -0.08f), ("Neck.p", 0.14f), ("Head.p", 0.12f), ("Jaw.p", -0.12f), ("Chest.p", 0.05f))
            .At(1.00f, ("Y", 0.03f), ("Z", 0.10f), ("Pitch", -0.05f), ("Chest.p", -0.08f), ("Neck.p", -0.14f), ("Head.p", -0.28f), ("Jaw.p", 0.62f))
            .At(2.60f, ("Y", 0.02f), ("Z", 0.10f), ("Pitch", -0.04f), ("Chest.p", -0.06f), ("Neck.p", -0.10f), ("Head.p", -0.22f), ("Jaw.p", 0.58f)).Home(3.4f), (t, s) =>
            {
                float on = Within(t, 0.9f, 2.8f);
                s["Neck.y"] += MathF.Sin(t * 3.8f) * 0.16f * on; s["Head.r"] += MathF.Sin(t * 31) * 0.025f * on; s["Jaw.p"] += MathF.Sin(t * 37) * 0.025f * on; Taste(t, s, 5, 0.9f * on);
            })),
        // Up on its hind legs and its tail, and down with all its weight.
        ("Threaten", () => Once("Threaten", 3.8f, 2.36f, Heaved(new Score(this), 0.40f, 1.20f).At(2.05f, [.. Upright, ("Jaw.p", 0.60f)]).At(2.36f, Slammed).At(2.50f, ("Y", -0.22f), ("Pitch", 0.05f), ("Neck.p", 0.10f), ("Jaw.p", 0.10f))
            .At(2.95f, ("arm*.Z", 0.20f), ("arm*.Y", 0), ("Y", -0.10f)).At(3.12f, ("armL.Y", 0.10f), ("armL.Z", 0.10f)).At(3.28f, ("armL.Y", 0), ("armL.Z", 0), ("armR.Y", 0), ("armR.Z", 0.20f)).At(3.44f, ("armR.Y", 0.10f), ("armR.Z", 0.10f)).At(3.60f, ("armR.Y", 0), ("armR.Z", 0)).Home(3.8f), (t, s) =>
            {
                float on = Within(t, 1.0f, 2.2f);
                s["Chest.y"] += 0.10f * MathF.Sin(t * 3.6f) * on; s["Neck.y"] += 0.12f * MathF.Sin(t * 3.6f + 0.6f) * on; Taste(t, s, 5, 0.8f * on);
            })),
        // The whole front end goes forward and shuts.
        ("Attack", () => Once("Attack", 1.7f, 0.64f, new Score(this)
            .At(0.38f, ("Z", -0.24f), ("Y", -0.10f), ("Neck.p", -0.06f), ("Head.p", -0.12f), ("Jaw.p", 0.30f)).Step("armL", 0.34f, 0.58f, 0, 0.30f, 0.14f)
            .At(0.55f, ("Jaw.p", 0.68f), ("Head.p", -0.26f)).At(0.64f, ("Z", 0.34f), ("Y", -0.10f), ("Pitch", 0.03f), ("Neck.p", 0.10f), ("Head.p", -0.16f), ("Jaw.p", 0.50f)).At(0.74f, ("Jaw.p", -0.20f), ("Head.p", 0.06f))
            .At(1.10f, ("Z", 0.18f), ("Y", -0.10f), ("Neck.p", 0.04f), ("Jaw.p", -0.16f)).Step("armL", 1.14f, 1.42f, 0, 0, 0.12f).Home(1.7f))),
        // One hand, from outside in.
        ("Attack2", () => Once("Attack2", 1.7f, 0.66f, new Score(this)
            .At(0.40f, ("Chest.y", -0.18f), ("Yaw", -0.06f), ("X", 0.10f), ("Z", -0.08f), ("Pitch", -0.04f), ("Neck.y", 0.18f), ("Jaw.p", 0.20f), ("armR.X", -0.26f), ("armR.Y", 0.48f), ("armR.Z", 0.05f), ("armR.p", -0.6f))
            .At(0.66f, ("Chest.y", 0.08f), ("Z", 0.12f), ("Pitch", 0), ("Neck.y", 0), ("Jaw.p", 0.35f), ("armR.X", 0.14f), ("armR.Y", 0.36f), ("armR.Z", 0.46f), ("armR.p", -0.7f), ("armR.y", 0.4f))
            .At(0.82f, ("Chest.y", 0.18f), ("Yaw", 0.06f), ("Neck.y", -0.10f), ("armR.X", 0.42f), ("armR.Y", 0.20f), ("armR.Z", 0.34f), ("armR.p", -0.3f), ("armR.y", 0.7f))
            .At(1.22f, ("Chest.y", 0.06f), ("armR.X", 0.16f), ("armR.Y", 0.12f), ("armR.Z", 0.16f), ("armR.p", 0), ("armR.y", 0.1f), ("Jaw.p", 0.05f), ("Y", -0.05f)).At(1.46f, ("armR.X", 0), ("armR.Y", 0), ("armR.Z", 0), ("armR.y", 0)).Home(1.7f))),
        // The tail sweeps to its left, over all that stands behind and beside it.
        ("Attack3", () => Once("Attack3", 2.0f, 0.86f, Swept(new Score(this)).Home(2.0f))),
        // Takes somebody up, throws the head back and swallows.
        ("Swallow", () => Once("Swallow", 3.6f, 0.60f, new Score(this)
            .At(0.36f, ("Z", -0.20f), ("Y", -0.12f), ("Neck.p", 0.08f), ("Jaw.p", 0.55f), ("Head.p", -0.12f)).At(0.60f, ("Z", 0.22f), ("Y", -0.20f), ("Pitch", 0.05f), ("Neck.p", 0.22f), ("Head.p", 0), ("Jaw.p", 0.45f)).At(0.70f, ("Jaw.p", -0.06f))
            .At(1.20f, ("Z", 0.05f), ("Y", 0.02f), ("Pitch", -0.08f), ("Chest.p", -0.08f), ("Neck.p", -0.30f), ("Head.p", -0.34f), ("Jaw.p", 0)).At(1.38f, ("Jaw.p", 0.42f)).At(1.54f, ("Jaw.p", -0.08f), ("Neck.p", -0.22f)).At(1.78f, ("Jaw.p", 0.40f), ("Neck.p", -0.32f)).At(1.96f, ("Jaw.p", -0.10f), ("Neck.p", -0.22f), ("Head.p", -0.24f))
            .At(2.70f, ("Pitch", 0), ("Chest.p", 0), ("Neck.p", 0.08f), ("Head.p", 0.04f), ("Y", -0.05f), ("Jaw.p", -0.10f)).At(3.05f, ("Jaw.p", 0.16f)).Home(3.6f), (t, s) => { float on = Within(t, 0.7f, 1.25f, 0.1f); s["Head.r"] += 0.16f * MathF.Sin(t * 19) * on; s["Neck.y"] += 0.10f * MathF.Sin(t * 19 + 0.6f) * on; })),
        ("Eat", () => Stay("Eat", 2.8f, (t, s) =>
        {
            float pull = 0.5f - 0.5f * Wave(t * 2);
            s["Y"] -= 0.14f; s["Pitch"] += 0.02f; s["Chest.p"] += 0.02f; s["Neck.p"] += 0.10f - 0.12f * pull; s["Head.p"] += 0.02f - 0.14f * pull; s["Head.r"] += 0.14f * Wave(t); s["Neck.y"] += 0.10f * Wave(t); s["Jaw.p"] += 0.04f + 0.18f * MathF.Max(0, Wave(t * 4 + 0.3f)); s["armR.Z"] += 0.10f;
        }, true)),
        ("Hit", () => Once("Hit", 1.1f, null, new Score(this).At(0.11f, ("Z", -0.08f), ("Neck.p", 0.12f), ("Head.p", 0.12f), ("Jaw.p", 0.30f), ("Y", -0.02f)).At(0.30f, ("Z", -0.11f), ("Neck.p", -0.08f), ("Head.p", -0.06f), ("Jaw.p", 0), ("Y", -0.09f)).Home(1.1f))),
        ("HitBack", () => Once("HitBack", 1.1f, null, new Score(this).At(0.11f, ("Z", 0.08f), ("Pitch", 0.03f), ("Y", -0.04f), ("Neck.p", -0.16f), ("Jaw.p", 0.35f)).At(0.30f, ("Z", 0.10f), ("Neck.p", -0.04f), ("Jaw.p", 0.20f), ("Y", -0.09f)).Home(1.1f))),
        ("HitLeft", () => Shoved("HitLeft", 1)), ("HitRight", () => Shoved("HitRight", -1)),
        ("Stagger", () => Once("Stagger", 2.4f, null, new Score(this)
            .At(0.18f, ("Z", -0.12f), ("Pitch", -0.03f), ("Neck.p", -0.18f), ("Jaw.p", 0.45f), ("Chest.y", -0.08f)).Step("armR", 0.16f, 0.46f, -0.08f, -0.18f, 0.12f).Step("legL", 0.28f, 0.54f, 0.07f, -0.12f, 0.10f)
            .At(0.60f, ("Z", -0.14f), ("X", -0.08f), ("Y", -0.18f), ("Neck.p", 0.12f), ("Neck.y", 0.20f), ("Chest.r", 0.08f), ("Chest.y", 0.10f), ("Jaw.p", 0.05f))
            .At(1.10f, ("X", 0.08f), ("Y", -0.18f), ("Chest.r", -0.08f), ("Chest.y", -0.10f), ("Neck.y", -0.22f), ("Head.r", 0.12f), ("Jaw.p", 0.20f)).Step("legL", 1.30f, 1.58f, 0, 0, 0.09f).Step("armR", 1.54f, 1.88f, 0, 0, 0.11f)
            .At(1.66f, ("X", 0), ("Y", -0.07f), ("Chest.r", 0), ("Chest.y", 0), ("Neck.y", 0.06f), ("Z", -0.04f)).Home(2.4f))),
        ("LieDown", () => Once("LieDown", 2.8f, null, new Score(this).At(0.8f, [("Y", -0.16f), ("Neck.p", 0.05f), .. Pads(0.02f, 0, 0)]).At(1.8f, [.. Beached.Where(l => l.Item1 is not ("Y" or "Neck.y")), ("Y", -0.32f)]).At(2.8f, Beached))),
        // In the sun, with its mouth open, as crocodiles do.
        ("Sleep", () => Stay("Sleep", 6.0f, (t, s) => { foreach (var (n, v) in Beached) s.Add(n, v); float air = 0.5f - 0.5f * Wave(t); s["Y"] += 0.012f * air; s["Chest.p"] -= 0.012f * air; s["Jaw.p"] += 0.03f * air; }, true)),
        ("WakeUp", () => Once("WakeUp", 2.4f, null, new Score(this).At(0, Beached).At(0.50f, ("Neck.y", 0), ("Head.p", -0.10f), ("Jaw.p", 0.30f)).At(1.10f, ("Y", -0.22f), ("Jaw.p", 0.05f)).At(1.12f, Pads(0.02f, 0.10f, 0.05f)).Step("armL", 1.15f, 1.38f, 0, 0, 0.09f, 0.10f, 0.05f).Step("legR", 1.30f, 1.53f, 0, 0, 0.09f, -0.10f, 0.05f).Step("armR", 1.52f, 1.75f, 0, 0, 0.09f, -0.10f, 0.05f).Step("legL", 1.67f, 1.90f, 0, 0, 0.09f, 0.10f, 0.05f).At(2.0f, ("arm*.Free", 0), ("leg*.Free", 0)).Home(2.4f))),
        // Its front gives way, it tries once more, then lies there with its mouth open.
        ("Death", () => Once("Death", 3.6f, null, new Score(this)
            .At(0.30f, ("Pitch", -0.05f), ("Neck.p", -0.20f), ("Head.p", -0.18f), ("Jaw.p", 0.62f), ("Limp", 0)).At(0.75f, [("Y", -0.14f), ("Pitch", 0.05f), ("Neck.p", 0.08f), ("Jaw.p", 0.20f), .. Pads(0.02f, 0, 0)])
            .At(1.10f, ("Y", -0.24f), ("Pitch", 0.14f), ("Neck.p", -0.10f), ("arm*.X", 0.12f), ("arm*.Z", 0.12f), ("Jaw.p", 0.35f)).At(1.60f, ("Y", -0.20f), ("Pitch", 0.06f), ("Neck.p", -0.16f), ("Neck.y", 0.12f), ("Jaw.p", 0.45f), ("Limp", 0.2f))
            .At(2.10f, [.. Beached.Where(l => l.Item1 is not ("Jaw.p" or "Neck.y" or "Head.r")), ("Roll", 0.05f), ("Neck.y", 0.16f), ("Head.r", 0.06f), ("Jaw.p", 0.20f), ("Limp", 0.7f)]).At(2.30f, ("Jaw.p", 0.32f), ("Y", -0.38f)).At(2.55f, ("Y", -0.42f), ("Limp", 1)).At(3.5f, ("Jaw.p", 0.24f), ("Roll", 0.09f)))),
        // Over on its side.
        ("Death2", () => Once("Death2", 3.4f, null, new Score(this)
            .At(0.25f, [("Chest.y", -0.10f), ("Neck.y", 0.22f), ("Jaw.p", 0.6f), ("Roll", 0.05f), ("Limp", 0), .. Four4(0, 0), .. Placed]).At(0.85f, [("Roll", -0.32f), ("X", 0.20f), ("Y", -0.06f), ("armR.Free", 0.6f), ("legR.Free", 0.6f), ("armR.Y", 0.08f), ("legR.Y", 0.06f)])
            .At(1.40f, [("Roll", -1.30f), ("X", 0.60f), ("Y", -0.40f), ("Chest.y", 0), ("Neck.y", 0), ("Neck.r", 0.08f), .. Four4(1, 0.05f), ("Limp", 0.7f)]).At(1.56f, ("Roll", -1.20f), ("Neck.r", -0.10f)).At(1.76f, ("Roll", -1.28f), ("Limp", 1), ("Jaw.p", 0.25f), ("Neck.r", -0.04f))
            .At(2.1f, ("arm*.Z", 0.08f), ("leg*.Z", 0), ("armR.Y", 0.08f), ("legR.Y", 0.06f)).At(3.0f, ("arm*.Z", 0.02f), ("arm*.p", 0.5f), ("leg*.p", 0.4f), ("leg*.Z", 0.08f), ("Jaw.p", 0.16f)))),

        // ---------------- from one into the other. The game carries it over the distance
        ("Launch", () => Once("Launch", 1.9f, 0.62f, new Score(this)
            .At(0.36f, ("Y", -0.18f), ("Z", -0.20f), ("Neck.p", 0.06f), ("Jaw.p", -0.10f)).At(0.62f, [("Y", -0.06f), ("Z", 0.26f), ("Pitch", 0.03f), ("Neck.p", -0.04f), .. Four4(0, 0), .. Placed]).At(1.10f, [.. Trailing, ("Y", -0.14f), ("Z", 0.10f), ("Pitch", 0.10f), ("Jaw.p", -0.16f)]).At(1.9f, [.. Adrift, ("Y", 0), ("Z", 0), ("Pitch", 0), ("Neck.p", 0), ("Jaw.p", 0)]), Wag(0.62f, 1.7f, 1.5f), grounded: false)),
        // Hands on the beach first, then the rest of it.
        ("Ashore", () => Once("Ashore", 2.8f, 0.70f, new Score(this).At(0, Adrift)
            .At(0.40f, ("armL.X", 0.04f), ("armL.Y", 0.34f), ("armL.Z", 0.34f), ("armL.p", -0.4f), ("Pitch", -0.06f), ("Jaw.p", 0.15f)).At(0.70f, ("armL.Free", 0), ("armL.X", 0), ("armL.Y", 0), ("armL.Z", 0.24f), ("armL.p", 0), ("Roll", -0.05f)).At(0.80f, ("armR.X", -0.04f), ("armR.Y", 0.34f), ("armR.Z", 0.34f), ("armR.p", -0.4f))
            .At(1.15f, ("armR.Free", 0), ("armR.X", 0), ("armR.Y", 0), ("armR.Z", 0.24f), ("armR.p", 0), ("Roll", 0.05f), ("Y", -0.10f), ("Z", 0.12f), ("Pitch", -0.02f)).At(1.30f, [.. Hind(1, 0.30f, -0.10f, 0.4f)]).At(1.65f, [.. Hind(0, 0, 0, 0), ("Roll", 0), ("Y", -0.14f), ("Z", 0.14f)])
            .At(1.80f, ("armL.Z", 0.24f), ("armL.Y", 0)).At(1.96f, ("armL.Z", 0.12f), ("armL.Y", 0.10f)).At(2.12f, ("armL.Z", 0), ("armL.Y", 0), ("armR.Z", 0.24f), ("armR.Y", 0)).At(2.28f, ("armR.Z", 0.12f), ("armR.Y", 0.10f)).At(2.44f, ("armR.Z", 0), ("armR.Y", 0)).Home(2.8f), grounded: false)),
        // What it is known for: out of flat water onto the beach, mouth first.
        ("Ambush", () => Once("Ambush", 2.3f, 0.72f, new Score(this).At(0, Hidden)
            .At(0.24f, ("Z", -0.16f), ("Y", -0.33f), ("Pitch", 0.01f), ("Jaw.p", -0.05f)).At(0.55f, [("Y", 0.10f), ("Z", 0.20f), ("Pitch", -0.28f), ("Head.p", -0.24f), ("Neck.p", -0.10f), ("Jaw.p", 0.66f), ("arm*.Free", 1), ("arm*.X", 0.10f), ("arm*.Y", 0.36f), ("arm*.Z", 0.30f), ("arm*.p", -0.5f), .. Hind(1, 0.10f, -0.26f, 0.7f)])
            .At(0.72f, ("Y", 0.10f), ("Z", 0.34f), ("Pitch", -0.18f), ("Head.p", -0.12f), ("Neck.p", 0.02f), ("Jaw.p", 0.56f)).At(0.82f, ("Jaw.p", -0.18f), ("Head.p", 0.04f)).At(0.98f, [("Y", -0.06f), ("Z", 0.26f), ("Pitch", 0), ("arm*.Free", 0), ("arm*.X", 0), ("arm*.Y", 0), ("arm*.Z", 0.26f), ("arm*.p", 0), .. Hind(0, 0, 0, 0)]).At(1.17f, ("Y", -0.18f), ("Pitch", 0.02f), ("Neck.p", 0.06f))
            .At(1.45f, ("Y", -0.12f), ("arm*.Z", 0.26f), ("arm*.Y", 0)).At(1.60f, ("armL.Z", 0.13f), ("armL.Y", 0.10f)).At(1.74f, ("armL.Z", 0), ("armL.Y", 0), ("armR.Z", 0.26f), ("armR.Y", 0)).At(1.88f, ("armR.Z", 0.13f), ("armR.Y", 0.10f)).At(2.02f, ("armR.Z", 0), ("armR.Y", 0)).Home(2.3f), Wag(0.2f, 0.9f, 2.4f), grounded: false)),

        // ---------------- in the water
        ("Float", () => Water("Float", 5.0f, 0, (t, s) => Idling(t, s))),
        ("Swim", () => Water("Swim", 2.0f, 1.25f, (t, s) => Swimming(t, s, 1))),
        ("SwimFast", () => Water("SwimFast", 0.95f, 3.4f, (t, s) => { Swimming(t, s, 1.25f); s["Neck.p"] -= 0.03f; s["Jaw.p"] -= 0.08f; })),
        // Rows itself backward with its hands.
        ("SwimBack", () => Water("SwimBack", 2.4f, 0.45f, (t, s) => { Idling(t, s); Paddle(t, s, 1, -1); Paddle(t + 0.5f, s, -1, -1); }, 180)),
        ("SwimLeft", () => Water("SwimLeft", 2.0f, 1.10f, (t, s) => { Swimming(t, s, 0.75f); Bend(s, 0.20f); s["Roll"] -= 0.16f; }) with { Turn = 26 / _slow }),
        ("SwimRight", () => Water("SwimRight", 2.0f, 1.10f, (t, s) => { Swimming(t + 0.5f, s, 0.75f); Bend(s, -0.20f); s["Roll"] += 0.16f; }) with { Turn = -26 / _slow }),
        ("FloatLeft", () => Water("FloatLeft", 2.4f, 0, (t, s) => { Idling(t, s); Bend(s, 0.20f); Paddle(t, s, 1, -1); Paddle(t + 0.5f, s, -1, 1); }) with { Turn = 24 / _slow }),
        ("FloatRight", () => Water("FloatRight", 2.4f, 0, (t, s) => { Idling(t, s); Bend(s, -0.20f); Paddle(t, s, 1, 1); Paddle(t + 0.5f, s, -1, -1); }) with { Turn = -24 / _slow }),
        // Sinks until only its eyes and the tips of its sail look out, and waits.
        ("Sink", () => Once("Sink", 2.2f, null, new Score(this).At(0, Adrift).At(0.9f, ("Y", -0.14f), ("Pitch", 0.02f), ("Jaw.p", -0.10f)).At(2.2f, Hidden), grounded: false)),
        ("Lurk", () => Water("Lurk", 6.0f, 0, (t, s) => { foreach (var (n, v) in Hidden) s.Add(n, v); s["Y"] += 0.014f * Wave(t); s["Neck.y"] += 0.05f * MathF.Sin(t * MathF.Tau); Tail(s, t, 0.05f); Taste(t, s, 2, 0.25f); }, bare: true)),
        ("Rise", () => Once("Rise", 2.0f, null, new Score(this).At(0, Hidden).At(1.2f, ("Y", 0.03f), ("Head.p", -0.10f)).At(2.0f, [.. Adrift, ("Y", 0), ("Z", 0), ("Pitch", 0), ("Head.p", 0), ("Neck.p", 0), ("Jaw.p", 0)]), grounded: false)),
        ("SwimAttack", () => Once("SwimAttack", 1.6f, 0.56f, new Score(this).At(0, Adrift)
            .At(0.32f, ("Z", -0.24f), ("Pitch", 0.03f), ("Jaw.p", 0.20f), ("Chest.y", 0.10f), ("Neck.y", 0.12f), ("Spine.y", -0.10f)).At(0.48f, ("Jaw.p", 0.66f), ("Head.p", -0.22f)).At(0.56f, ("Z", 0.44f), ("Pitch", -0.05f), ("Jaw.p", 0.52f), ("Chest.y", -0.04f), ("Neck.y", -0.04f), ("Spine.y", 0.06f)).At(0.66f, ("Jaw.p", -0.20f), ("Head.p", 0.06f))
            .At(1.05f, ("Z", 0.18f), ("Pitch", 0), ("Jaw.p", -0.12f), ("Neck.y", 0), ("Chest.y", 0), ("Spine.y", 0)).At(1.6f, [.. Adrift, ("Z", 0), ("Head.p", 0), ("Jaw.p", 0)]), Wag(0.2f, 1.2f, 2.0f), grounded: false)),
        // Has somebody between its teeth and turns twice around itself. The roll is not taken back: after two turns it is where it was.
        ("DeathRoll", () => Once("DeathRoll", 3.4f, 0.50f, new Score(this).At(0, Adrift)
            .At(0.30f, ("Z", -0.12f), ("Jaw.p", 0.50f), ("Head.p", -0.12f)).At(0.50f, ("Z", 0.20f), ("Jaw.p", 0.45f), ("Roll", 0)).At(0.60f, ("Jaw.p", -0.04f), ("Head.p", 0)).At(0.85f, ("Roll", 0.7f), ("Y", 0.35f), ("arm*.Y", 0.46f), ("leg*.Y", 0.34f)).At(2.30f, ("Roll", 2 * MathF.Tau - 0.7f), ("Y", 0.35f), ("Jaw.p", -0.06f), ("arm*.Y", 0.46f), ("leg*.Y", 0.34f)).At(2.70f, ("Roll", 2 * MathF.Tau), ("Z", 0.08f))
            .At(3.4f, [.. Adrift, ("Y", 0), ("Z", 0), ("Jaw.p", 0)]), Wag(0.5f, 2.6f, 1.6f), grounded: false)),
        ("SwimHit", () => Once("SwimHit", 1.2f, null, new Score(this).At(0, Adrift).At(0.12f, ("Z", -0.10f), ("Neck.p", 0.12f), ("Jaw.p", 0.35f), ("Roll", 0.10f)).At(0.36f, ("Z", -0.12f), ("Neck.p", -0.08f), ("Jaw.p", 0), ("Roll", -0.05f), ("Y", -0.06f)).At(1.2f, [.. Adrift, ("Z", 0), ("Y", 0), ("Roll", 0), ("Neck.p", 0), ("Jaw.p", 0)]), Wag(0, 0.9f, 1.4f), grounded: false)),
        // Turns over and drifts, belly up.
        ("SwimDeath", () => Once("SwimDeath", 4.4f, null, new Score(this).At(0, [.. Adrift, ("Limp", 0)])
            .At(0.35f, ("Pitch", -0.10f), ("Neck.p", -0.20f), ("Head.p", -0.14f), ("Jaw.p", 0.60f), ("Roll", 0.15f)).At(1.0f, ("Roll", -0.20f), ("Pitch", 0.04f), ("Neck.p", 0.08f), ("Jaw.p", 0.20f), ("Y", -0.05f)).At(2.6f, [("Roll", 2.75f), ("Pitch", 0), ("Y", 0.20f), ("Neck.p", 0.04f), ("Head.p", 0), ("Limp", 0.35f), ("arm*.X", 0.12f), ("arm*.Y", 0.20f), ("arm*.Z", -0.10f), ("arm*.p", 0.6f), ("leg*.Y", 0.20f), ("leg*.Z", -0.10f)]).At(3.3f, ("Roll", 3.02f), ("Y", 0.26f), ("Jaw.p", 0.34f)).At(4.4f, ("Roll", 2.90f), ("Y", 0.20f), ("Jaw.p", 0.28f)), Wag(0, 1.6f, 1.2f), grounded: false)),
    ];

    // ---------------- poses

    /// <summary>On its hind legs and its tail, hands in the air.</summary>
    private static readonly (string, float)[] Upright = [("Y", 0.10f), ("Z", -0.06f), ("Pitch", -0.46f), ("Spine.p", -0.08f), ("Chest.p", -0.02f), ("Neck.p", 0.12f), ("Head.p", 0.08f), ("arm*.Free", 0), ("arm*.X", 0.06f), ("arm*.Y", 0.62f), ("arm*.Z", 0.12f), ("arm*.p", 0.3f)],
        /// <summary>The moment its hands hit the ground again.</summary>
        Slammed = [("Y", -0.10f), ("Z", 0.10f), ("Pitch", 0), ("Spine.p", 0), ("Chest.p", 0.03f), ("Neck.p", 0.02f), ("Head.p", -0.10f), ("Jaw.p", 0.40f), ("arm*.X", 0), ("arm*.Y", 0), ("arm*.Z", 0.20f), ("arm*.p", 0)],
        /// <summary>On its belly, chin in the sand, mouth open.</summary>
        Beached = [("Y", -0.42f), ("Z", 0), ("Pitch", -0.02f), ("Neck.p", 0.03f), ("Neck.y", 0.10f), ("Head.p", -0.12f), ("Head.r", 0), ("Jaw.p", 0.16f), .. Pads(0.02f, 0.10f, 0.05f)],
        /// <summary>Legs back along its sides, soles up.</summary>
        Trailing = [("arm*.Free", 1), ("arm*.X", -0.22f), ("arm*.Y", 0.40f), ("arm*.Z", -0.66f), ("arm*.p", 1.45f), .. Hind(1, 0.30f, -0.60f, 1.45f), ("leg*.X", -0.16f)],
        /// <summary>Legs out and hanging, as when it floats.</summary>
        Adrift = [("leg*.X", 0), ("arm*.Free", 1), ("arm*.X", 0.10f), ("arm*.Y", 0.22f), ("arm*.Z", -0.14f), ("arm*.p", 0.55f), .. Hind(1, 0.16f, -0.18f, 0.75f)],
        /// <summary>Under water but for its eyes, legs drawn up to its sides.</summary>
        Hidden = [("leg*.X", 0), ("arm*.Free", 1), ("arm*.X", 0.12f), ("arm*.Y", 0.58f), ("arm*.Z", -0.10f), ("arm*.p", 0.30f), .. Hind(1, 0.54f, -0.12f, 0.40f), ("Y", -0.40f), ("Z", 0), ("Pitch", -0.02f), ("Neck.p", -0.03f), ("Head.p", -0.03f), ("Jaw.p", -0.14f)];

    private static (string, float)[] Pads(float free, float x, float z) => [("arm*.Free", free), ("arm*.X", x), ("arm*.Z", z), ("arm*.p", 0), ("leg*.Free", free), ("leg*.X", x), ("leg*.Z", z), ("leg*.p", 0)];
    private static (string, float)[] Hind(float free, float y, float z, float tip) => [("leg*.Free", free), ("leg*.Y", y), ("leg*.Z", z), ("leg*.p", tip)];

    private static Score Heaved(Score s, float from, float to) => s
        .At(from, ("Y", -0.18f), ("Z", -0.12f), ("Neck.p", 0.08f), ("Jaw.p", -0.10f), ("arm*.X", 0), ("arm*.Y", 0), ("arm*.Z", 0), ("arm*.p", 0), ("arm*.Free", 0), ("Spine.p", 0), ("Chest.p", 0), ("Head.p", 0)).At(to, [.. Upright, ("Jaw.p", 0.45f)]);

    private static Score Swept(Score s) => s
        .At(0.42f, ("Yaw", 0.10f), ("Spine.y", 0.10f), ("tail.y", 0.20f), ("tail.p", 0.03f), ("Chest.y", 0.08f), ("Neck.y", 0.16f), ("Y", -0.06f), ("Jaw.p", 0.10f))
        .At(0.86f, ("Yaw", -0.12f), ("Spine.y", -0.12f), ("tail.y", -0.26f), ("Chest.y", 0.04f), ("Neck.y", 0.26f), ("Head.y", 0.12f), ("Jaw.p", 0.30f), ("Y", -0.10f)).At(1.20f, ("Yaw", -0.14f), ("Spine.y", -0.10f), ("tail.y", -0.24f), ("Neck.y", 0.12f));

    private Clip Shoved(string name, float side) => Once(name, 1.1f, null, new Score(this)
        .At(0.11f, ("X", -0.08f * side), ("Chest.r", 0.06f * side), ("Neck.y", 0.18f * side), ("Head.r", 0.10f * side), ("Jaw.p", 0.35f), ("Y", -0.02f)).At(0.30f, ("X", -0.10f * side), ("Chest.r", -0.03f * side), ("Neck.y", -0.10f * side), ("Head.r", 0), ("Jaw.p", 0), ("Y", -0.09f)).Home(1.1f));

    // ---------------- what never stops

    /// <summary>Slow breath of something that would rather be in the water. The whiskers are never quite still.</summary>
    private static void Gills(float t, Stance s)
    {
        float air = MathF.Sin(t * MathF.Tau);
        s["Y"] += 0.012f * air - 0.012f; s["Chest.p"] -= 0.012f * air; s["Neck.p"] += 0.014f * air; s["Head.p"] += 0.016f * MathF.Sin(t * MathF.Tau - 0.7f); s["Jaw.p"] += 0.06f * MathF.Sin(t * MathF.Tau - 0.5f); s["X"] += 0.010f * MathF.Sin(t * MathF.Tau + 1.2f);
        Tail(s, t, 0.05f); Taste(t, s, 1, 0.22f);
    }

    /// <summary>The whiskers feel around, each a little later than the one before it.</summary>
    /// <param name="times">Whole numbers close a loop.</param>
    private static void Taste(float t, Stance s, float times, float size)
    {
        for (int i = 1; i <= 4; i++)
        {
            float at = t * times * MathF.Tau - i * 0.8f;
            s[$"feeler{i}L.p"] += 0.10f * size * MathF.Sin(at); s[$"feeler{i}R.p"] += 0.10f * size * MathF.Sin(at + 1.4f);
            s[$"feeler{i}L.y"] += 0.12f * size * MathF.Cos(at); s[$"feeler{i}R.y"] -= 0.12f * size * MathF.Cos(at + 1.4f);
        }
    }

    /// <summary>All of it bent to one side, tail included.</summary>
    private static void Bend(Stance s, float by) { s["Spine.y"] += 0.5f * by; s["Chest.y"] += 0.6f * by; s["Neck.y"] += by; s["Head.y"] += 0.5f * by; s["tail.y"] -= 0.35f * by; }

    /// <summary>A wave that runs down the tail and grows.</summary>
    private static void Tail(Stance s, float t, float size)
    {
        for (int i = 1; i <= 6; i++) s[$"Tail{i}.y"] += size * (0.55f + 0.16f * i) * MathF.Sin(t * MathF.Tau - 0.4f - i * 0.75f);
    }

    /// <summary>A walk in which the shoulders go one way and the hips the other.</summary>
    /// <param name="low">How much closer to the ground its belly is.</param>
    private static Gait Wallow(float cycle, float stand, float step, float lift, float big, float low = 0) => new(cycle, stand, step, lift, [0, 0.5f, 0.75f, 0.25f], (t, s) =>
    {
        // The left hand is ahead at 0: the chest has turned to the right then, and the head looks where it goes.
        float ahead = Wave(t - 0.02f), over = Wave(t - 0.33f), haste = MathF.Min(1, 0.6f / cycle);
        s["Yaw"] += 0.05f * ahead * big; s["Spine.y"] -= 0.07f * ahead * big; s["Chest.y"] -= 0.09f * ahead * big; s["Neck.y"] += 0.07f * ahead * big; s["Head.y"] += 0.05f * ahead * big;
        s["X"] += 0.035f * over * big; s["Chest.r"] += 0.05f * over * big; s["Roll"] += 0.03f * over * big; s["Neck.r"] -= 0.04f * over * big;
        s["Y"] += -0.03f - low + (0.012f + 0.022f * haste) * Wave(2 * t - 0.66f); s["Neck.p"] += 0.02f + 0.03f * Wave(2 * t - 0.10f); s["Head.p"] += -0.02f + 0.02f * Wave(2 * t - 0.25f); s["Jaw.p"] += 0.04f + 0.12f * haste + 0.05f * Wave(2 * t - 0.2f);
        Tail(s, t + 0.1f, 0.12f * big); Taste(t, s, 1, 0.2f);
    }) { Tip = 0.45f };

    /// <summary>In the water: no foot stands. Without speed it stays where it is.</summary>
    /// <param name="bare">The pose comes with all of its pulls.</param>
    private Clip Water(string name, float seconds, float speed, Action<float, Stance> body, float heading = 0, bool bare = false) => Glide(name, seconds, speed, heading, (t, s) =>
    {
        if (!bare) foreach (var (n, v) in speed > 0.6f ? Trailing : Adrift) s.Add(n, v);
        body(t, s);
    });

    private static void Idling(float t, Stance s)
    {
        float air = MathF.Sin(t * MathF.Tau);
        s["Y"] += 0.030f * air; s["Pitch"] += 0.012f * MathF.Sin(t * MathF.Tau + 1); s["Roll"] += 0.020f * MathF.Sin(t * MathF.Tau + 2); s["Jaw.p"] += 0.06f * MathF.Sin(t * MathF.Tau - 0.5f); s["Neck.y"] += 0.04f * MathF.Sin(t * MathF.Tau - 1);
        Tail(s, t, 0.13f); Taste(t, s, 1, 0.5f);
        s["armL.Z"] += 0.05f * air; s["armR.Z"] += 0.05f * MathF.Sin(t * MathF.Tau + 1.5f); s["legL.Z"] += 0.04f * MathF.Sin(t * MathF.Tau + 2.5f); s["legR.Z"] += 0.04f * MathF.Sin(t * MathF.Tau + 0.7f);
    }

    /// <summary>
    /// One wave that runs through all of it, from the nose to the tip of the tail, and grows on its way. Written as where each part
    /// points, because that is what has to be a wave; a bone turns by the difference to the one it hangs on.
    /// </summary>
    private static void Swimming(float t, Stance s, float size)
    {
        float a = t * MathF.Tau;
        // How far behind the nose a part is, in metres of the sculpture, and how far it swings.
        float Points(float behind, float swing) => swing * size * MathF.Sin(a - behind * 1.15f);
        float head = Points(0.3f, 0.10f), neck = Points(0.8f, 0.17f), chest = Points(1.4f, 0.23f), spine = Points(2.0f, 0.27f), hips = Points(2.6f, 0.28f);
        s["Yaw"] += hips; s["Spine.y"] += spine - hips; s["Chest.y"] += chest - spine; s["Neck.y"] += neck - chest; s["Head.y"] += head - neck;
        // The hips go aside so that the head, where the eyes are, hardly does.
        s["X"] -= 0.8f * (0.58f * hips + 0.54f * spine + 0.64f * chest + 0.54f * neck);
        float before = hips;
        for (int i = 1; i <= 6; i++) { float own = Points(2.8f + 0.42f * i, 0.30f + 0.07f * i); s[$"Tail{i}.y"] += own - before; before = own; }
        s["Roll"] += 0.05f * MathF.Sin(a - 1.4f) * size; s["Chest.r"] += 0.04f * MathF.Sin(a - 0.6f) * size; s["Y"] += 0.015f * MathF.Sin(2 * a);
        s["legL.Z"] += 0.05f * MathF.Sin(a + 1); s["legR.Z"] -= 0.05f * MathF.Sin(a + 1);
    }

    /// <summary>
    /// A gallop: hind feet, then hands. The back folds when the hind feet reach under it and stretches when they push off, and the tail
    /// follows it up and down.
    /// </summary>
    private static Gait Lope(float cycle, float stand, float step, float lift, float big) => new(cycle, stand, step, lift, [0.50f, 0.60f, 0, 0.09f], (t, s) =>
    {
        float fold = Wave(t - 0.02f) * big, front = Wave(t - 0.55f - stand / 2) * big;
        s["Pitch"] += -0.17f * fold + 0.05f * front; s["Spine.p"] += 0.24f * fold; s["Chest.p"] += 0.18f * fold - 0.03f * front; s["Neck.p"] -= 0.14f * fold + 0.03f * front; s["Head.p"] -= 0.08f * fold + 0.02f;
        s["Y"] += 0.01f + 0.075f * Wave(2 * t - 0.80f) * big; s["Z"] += 0.05f * Wave(t - 0.2f) * big; s["Chest.r"] += 0.04f * Wave(t - 0.7f) * big; s["Jaw.p"] += 0.16f - 0.10f * front;
        for (int i = 1; i <= 6; i++) s[$"Tail{i}.p"] += (0.05f + 0.005f * i) * MathF.Sin(t * MathF.Tau - i * 0.5f);
        s["Tail1.p"] += 0.14f * fold + 0.10f; Taste(t, s, 1, 0.2f);
    }) { Tip = 0.75f };

    /// <summary>The back folds over the gathered legs and straightens like a bow; the bend runs on down the tail.</summary>
    private static void Whip(Airtime b, Stance s)
    {
        float t = b.Time;
        s["Y"] -= 0.05f * b.Press; s["Pitch"] += 0.18f * b.Nose - 0.06f * b.Press - 0.04f; s["Spine.p"] += 0.26f * b.Press - 0.14f * b.Stretch; s["Chest.p"] += 0.18f * b.Press - 0.10f * b.Stretch;
        s["Neck.p"] -= 0.14f * b.Nose + 0.10f * b.Press - 0.05f * b.Stretch; s["Head.p"] -= 0.06f * b.Nose; s["Jaw.p"] += 0.10f + 0.26f * b.Stretch;
        s["Chest.r"] += 0.06f * b.Lean; s["Chest.y"] -= 0.07f * b.Lean; s["Spine.y"] += 0.05f * b.Lean; s["Neck.y"] += 0.06f * b.Lean;
        for (int i = 1; i <= 6; i++) { s[$"Tail{i}.p"] += 0.11f * Wave(t - 0.10f - i * 0.07f) + 0.02f; s[$"Tail{i}.y"] += 0.05f * Wave(t - 0.2f - i * 0.08f); }
        Taste(t, s, 1, 0.2f);
    }

    /// <summary>One hand rows: broad on the way that pushes, flat on the way back.</summary>
    /// <param name="side">1 for the left hand.</param>
    /// <param name="way">1 pushes it ahead, -1 back.</param>
    private static void Paddle(float t, Stance s, int side, float way)
    {
        string arm = side > 0 ? "armL" : "armR";
        float a = t * MathF.Tau;
        s[arm + ".Z"] += 0.20f * MathF.Cos(a) * way; s[arm + ".Y"] += 0.08f - 0.10f * MathF.Sin(a); s[arm + ".p"] += 0.35f * MathF.Sin(a) * way; s[arm + ".X"] += side * 0.06f * MathF.Sin(a);
    }

    /// <summary>The tail beats while something else happens.</summary>
    private static Action<float, Stance> Wag(float from, float to, float perSecond) => (t, s) => { float on = Within(t, from, to, 0.25f); Tail(s, t * perSecond, 0.22f * on); s["Spine.y"] += 0.04f * MathF.Sin(t * perSecond * MathF.Tau) * on; };
}

namespace BadMonsters.Core.Bodies;

/// <summary>
/// Moves like a large lizard that has decided to be a wolf: it sways when it walks and gallops when it has to. It would rather not
/// fight, so most of what it says it says with its spines.
/// <para>A warning in three steps: Notice, then Warn for as long as somebody stands there, then Display. After that it bites.</para>
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>What the poses below are made for: length of a hind leg.</summary>
    private const float VardikLeg = 0.940f;

    /// <summary>With short legs it can go down less, and a tail that is pulled at as a whole turns at every joint.</summary>
    private void FitVardik(Stance s)
    {
        // Lying down there is no room for the bend of its tail: it leaves the rump flatter and is straight after that.
        float laid = Geo.Smooth(-0.30f, -0.62f, s["Y"]) * (1 - Geo.Smooth(-0.5f, -1.1f, s["Roll"]));
        s["Tail1.p"] += 0.26f * laid;
        for (int i = 2; i <= AlienMaker.VardikTail; i++) s[$"Tail{i}.p"] -= 0.085f * laid;
        if (s["Y"] < 0) s["Y"] *= _stride * _stride;
        s["Quills.Open"] = Math.Clamp(s["Quills.Open"], -0.30f, 1.05f);
    }

    private (string, Func<Clip>)[] VardikMoves() =>
    [
        ("Idle", () => Stay("Idle", 4.2f, Bask)),
        // Looks around, and the mane goes up a little with every look.
        ("Idle2", () => Stay("Idle2", 7.0f, (t, s) =>
        {
            Bask(Part(t * 2), s);
            float left = Within(t, 0.08f, 0.44f, 0.08f), right = Within(t, 0.54f, 0.92f, 0.08f), look = left - right;
            s["Neck.y"] += 0.36f * look; s["Head.y"] += 0.28f * look; s["Neck.p"] -= 0.14f * (left + right); s["Head.p"] += 0.08f * (left + right); s["Head.r"] += 0.18f * MathF.Sin(t * MathF.Tau * 2) * (left + right); s["Chest.y"] += 0.06f * look; s["Quills.Open"] += 0.16f * (left + right);
        })),
        // Shakes itself until every spine lies where it should.
        ("Idle3", () => Stay("Idle3", 5.0f, (t, s) =>
        {
            Bask(t, s);
            float on = Within(t, 0.22f, 0.60f, 0.10f), late = Within(t, 0.28f, 0.68f, 0.10f), turn = t * MathF.Tau * 18;
            s["Head.r"] += 0.28f * MathF.Sin(turn) * on; s["Neck.r"] += 0.14f * MathF.Sin(turn - 0.7f) * on; s["Chest.r"] += 0.06f * MathF.Sin(turn - 1.4f) * late; s["Spine.r"] += 0.06f * MathF.Sin(turn - 2.1f) * late; s["Tail.y"] += 0.09f * MathF.Sin(t * MathF.Tau * 12) * late;
            s["Neck.p"] += 0.12f * on; s["Y"] -= 0.05f * on; s["Quills.Open"] += 0.55f * late; Bristle(s, t * 20, 0.10f * late);
        })),
        ("Walk", () => Go("Walk", Patrol(1.30f, 0.66f, 0.70f, 0.13f))),
        ("Trot", () => Go("Trot", new(0.70f, 0.47f, 0.76f, 0.16f, [0, 0.5f, 0.53f, 0.03f], (t, s) =>
        {
            Waddle(t, s, 0.65f); s["Y"] += -0.03f + 0.028f * Wave(2 * t - 0.72f); s["Neck.p"] += 0.08f + 0.02f * Wave(2 * t - 0.3f); s["Jaw.p"] += 0.05f; s["Quills.Open"] -= 0.10f; Bristle(s, 2 * t, 0.04f);
        }) { Tip = 0.55f })),
        ("Run", () => Go("Run", Dash(0.64f, 0.34f, 0.92f, 0.20f, 0.85f))),
        ("Run2", () => Go("Run2", Dash(0.64f, 0.34f, 0.92f, 0.20f, 0.85f) with { Lands = Staggered })),
        ("Sprint", () => Go("Sprint", Dash(0.48f, 0.27f, 0.90f, 0.22f, 1.15f))),
        ("Sprint2", () => Go("Sprint2", Dash(0.48f, 0.27f, 0.90f, 0.22f, 1.15f) with { Lands = Staggered })),
        ("SprintLeap", () => Leaping("SprintLeap", new(0.80f, 0.15f, 0.70f, 0.34f, -0.06f, 0.08f, 0.17f, 0.18f), (b, s) =>
        {
            s["Y"] -= 0.04f * b.Press; s["Pitch"] += 0.15f * b.Nose - 0.05f * b.Press; s["Spine.p"] += 0.20f * b.Press - 0.11f * b.Stretch; s["Chest.p"] += 0.12f * b.Press - 0.08f * b.Stretch;
            s["Neck.p"] += 0.20f - 0.13f * b.Nose - 0.14f * b.Press; s["Head.p"] -= 0.10f + 0.05f * b.Nose; s["Jaw.p"] += 0.08f + 0.16f * b.Stretch;
            s["Chest.r"] += 0.06f * b.Lean; s["Roll"] += 0.03f * Wave(b.Time - 0.28f); s["Neck.y"] += 0.04f * b.Lean; s["Tail.p"] += 0.035f * Wave(b.Time - 0.15f) - 0.02f; s["Quills.Open"] += -0.20f + 0.22f * b.Press; Bristle(s, b.Time * 2, 0.05f);
        })),
        // Flat, from one bush to the next. Every spine lies down.
        ("Sneak", () => Go("Sneak", Patrol(1.9f, 0.72f, 0.58f, 0.11f) with { Body = (t, s) => { Waddle(t, s, 0.8f); s["Y"] -= 0.20f; s["Neck.p"] += 0.34f; s["Head.p"] -= 0.24f; s["Quills.Open"] -= 0.28f; } })),
        ("WalkBack", () => Go("WalkBack", Patrol(1.35f, 0.68f, 0.48f, 0.12f) with { Heading = 180, Lands = [0, 0.5f, 0.25f, 0.75f] })),
        ("WalkLeft", () => Go("WalkLeft", Patrol(1.15f, 0.64f, 0.32f, 0.12f) with { Heading = 90 })),
        ("WalkRight", () => Go("WalkRight", Patrol(1.15f, 0.64f, 0.32f, 0.12f) with { Heading = -90, Lands = [0.75f, 0.25f, 0.5f, 0] })),
        ("TurnLeft", () => Turning("TurnLeft", 1, 1.05f, 0.60f, 0.44f, 0.12f, [0, 0.5f, 0.5f, 0], (t, s) => { Waddle(t, s, 0.4f); s["Neck.y"] += 0.30f; s["Head.y"] += 0.12f; s["Chest.y"] += 0.10f; s["Spine.y"] += 0.10f; s["Tail.y"] += 0.05f; })),
        ("TurnRight", () => Turning("TurnRight", -1, 1.05f, 0.60f, 0.44f, 0.12f, [0.5f, 0, 0, 0.5f], (t, s) => { Waddle(t + 0.5f, s, 0.4f); s["Neck.y"] -= 0.30f; s["Head.y"] -= 0.12f; s["Chest.y"] -= 0.10f; s["Spine.y"] -= 0.10f; s["Tail.y"] -= 0.05f; })),

        // ---------------- what it says before it bites
        ("Notice", () => Once("Notice", 1.6f, null, new Score(this)
            .At(0.12f, ("Neck.p", -0.24f), ("Head.p", 0.12f), ("Quills.Open", 0.22f)).At(0.55f, ("Neck.p", -0.28f), ("Head.p", 0.18f), ("Head.r", 0.20f), ("Quills.Open", 0.34f)).At(1.0f, ("Neck.p", -0.10f), ("Head.p", 0.02f), ("Head.r", 0), ("Y", -0.04f), ("Quills.Open", 0.28f)).Home(1.6f))),
        // Hisses with the mane half up, and shifts from one front foot to the other.
        ("Warn", () => Stay("Warn", 3.2f, (t, s) =>
        {
            float slow = MathF.Sin(t * MathF.Tau), hiss = Within(t, 0.10f, 0.52f, 0.10f);
            s["Y"] -= 0.06f; s["Z"] -= 0.04f; s["X"] += 0.035f * slow; s["Chest.r"] += 0.04f * slow; s["Neck.p"] += 0.10f + 0.03f * slow; s["Head.p"] -= 0.08f; s["Neck.y"] += 0.12f * MathF.Sin(t * MathF.Tau + 0.6f); s["Jaw.p"] += 0.06f + 0.18f * hiss; s["Chest.p"] += 0.02f * hiss;
            s["Quills.Open"] += 0.48f + 0.14f * hiss; Bristle(s, t * 16, 0.05f * hiss); s["Tail.y"] += 0.06f * MathF.Sin(t * MathF.Tau * 2);
        })),
        // Makes itself as large as it can: on stiff front legs, everything open that opens.
        ("Display", () => Once("Display", 3.2f, 0.62f, new Score(this)
            .At(0.34f, ("Y", -0.13f), ("Z", -0.10f), ("Neck.p", 0.26f), ("Head.p", 0.06f), ("Jaw.p", -0.04f), ("Quills.Open", -0.20f))
            .At(0.62f, ("Y", 0.01f), ("Z", 0.08f), ("Pitch", -0.08f), ("Chest.p", -0.06f), ("Neck.p", 0.04f), ("Head.p", -0.16f), ("Jaw.p", 0.70f), ("Quills.Open", 0.98f), ("Tail.p", -0.06f))
            .At(2.20f, ("Y", 0), ("Z", 0.10f), ("Pitch", -0.06f), ("Chest.p", -0.05f), ("Neck.p", 0.08f), ("Head.p", -0.14f), ("Jaw.p", 0.64f), ("Quills.Open", 0.92f), ("Tail.p", -0.05f)).Home(3.2f), (t, s) =>
            {
                float on = Within(t, 0.55f, 2.5f);
                s["Neck.y"] += 0.16f * MathF.Sin(t * 4.2f) * on; s["Head.r"] += 0.03f * MathF.Sin(t * 33) * on; s["Jaw.p"] += 0.03f * MathF.Sin(t * 38) * on; Bristle(s, t * 7, 0.08f * on); s["Tail.y"] += 0.08f * MathF.Sin(t * 6) * on;
            })),
        ("Threaten", () => Stay("Threaten", 2.4f, (t, s) =>
        {
            float shake = MathF.Sin(t * MathF.Tau * 22), slow = MathF.Sin(t * MathF.Tau);
            s["Y"] -= 0.12f; s["Z"] -= 0.05f; s["Pitch"] += 0.03f; s["Spine.p"] += 0.05f; s["Neck.p"] += 0.20f + 0.03f * slow; s["Head.p"] -= 0.20f; s["Neck.y"] += 0.16f * slow; s["Head.r"] += 0.06f * MathF.Sin(t * MathF.Tau + 0.8f); s["X"] += 0.03f * MathF.Sin(t * MathF.Tau + 0.5f);
            s["Jaw.p"] += 0.40f + 0.012f * shake + 0.08f * MathF.Sin(t * MathF.Tau * 2); s["Quills.Open"] += 0.80f; Bristle(s, t * 12, 0.06f); s["Tail.y"] += 0.10f * MathF.Sin(t * MathF.Tau * 2); s["Tail.p"] -= 0.05f;
        })),

        // ---------------- fighting
        ("Attack", () => Once("Attack", 1.3f, 0.44f, new Score(this)
            .At(0.26f, ("Z", -0.18f), ("Y", -0.13f), ("Neck.p", -0.18f), ("Head.p", 0.06f), ("Jaw.p", 0.25f), ("Quills.Open", 0.60f)).Step("armR", 0.22f, 0.42f, 0, 0.28f, 0.14f)
            .At(0.38f, ("Jaw.p", 0.68f)).At(0.44f, ("Z", 0.30f), ("Y", -0.10f), ("Chest.p", 0.04f), ("Neck.p", 0.26f), ("Head.p", -0.26f), ("Jaw.p", 0.62f), ("Quills.Open", 0.20f)).At(0.51f, ("Jaw.p", -0.08f), ("Head.p", -0.04f))
            .At(0.84f, ("Z", 0.16f), ("Y", -0.11f), ("Neck.p", 0.14f), ("Jaw.p", -0.05f)).Step("armR", 0.88f, 1.10f, 0, 0, 0.11f).Home(1.3f),
            (t, s) => { float on = Within(t, 0.51f, 0.90f, 0.08f); s["Neck.y"] += MathF.Sin((t - 0.51f) * 25) * 0.20f * on; s["Head.r"] += MathF.Sin((t - 0.54f) * 25) * 0.28f * on; })),
        // Claws, from above and inward.
        ("Attack2", () => Once("Attack2", 1.3f, 0.48f, new Score(this)
            .At(0.30f, ("Chest.y", -0.14f), ("Z", -0.08f), ("Pitch", -0.07f), ("X", 0.08f), ("Neck.y", 0.10f), ("Jaw.p", 0.25f), ("Quills.Open", 0.50f), ("armR.X", -0.10f), ("armR.Y", 0.58f), ("armR.Z", 0.14f), ("armR.p", -0.6f))
            .At(0.48f, ("Chest.y", 0.10f), ("Z", 0.14f), ("Pitch", 0.02f), ("Neck.y", 0), ("Jaw.p", 0.40f), ("armR.X", 0.06f), ("armR.Y", 0.36f), ("armR.Z", 0.50f), ("armR.p", -0.6f))
            .At(0.62f, ("Chest.y", 0.14f), ("armR.X", 0.22f), ("armR.Y", 0.08f), ("armR.Z", 0.34f), ("armR.p", 0.1f), ("Y", -0.08f), ("Quills.Open", 0.20f)).At(0.86f, ("armR.X", 0.12f), ("armR.Y", 0.12f), ("armR.Z", 0.16f), ("armR.p", 0), ("Chest.y", 0.05f), ("Jaw.p", 0.08f)).At(1.06f, ("armR.X", 0), ("armR.Y", 0), ("armR.Z", 0)).Home(1.3f))),
        // For whoever stands behind it: the tail, from its right to its left.
        ("Attack3", () => Once("Attack3", 1.6f, 0.66f, new Score(this)
            .At(0.40f, ("Yaw", -0.10f), ("Spine.y", -0.12f), ("Chest.y", -0.06f), ("Neck.y", -0.20f), ("Head.y", -0.14f), ("Y", -0.06f), ("Tail.y", -0.20f), ("Tail.p", -0.05f), ("Quills.Open", 0.55f), ("Jaw.p", 0.20f))
            .At(0.66f, ("Yaw", 0.06f), ("Spine.y", 0.08f), ("Chest.y", 0.06f), ("Neck.y", 0.10f), ("Head.y", 0), ("Tail.y", 0.10f), ("Tail.p", -0.04f)).At(0.84f, ("Yaw", 0.11f), ("Spine.y", 0.13f), ("Tail.y", 0.26f), ("Neck.y", 0.24f), ("Quills.Open", 0.35f)).At(1.15f, ("Yaw", 0.04f), ("Spine.y", 0.05f), ("Tail.y", 0.08f), ("Neck.y", 0.10f), ("Jaw.p", 0.05f)).Home(1.6f))),
        // The game carries it over the distance.
        ("Pounce", () => Once("Pounce", 1.6f, 0.76f, new Score(this)
            .At(0.36f, [("Y", -0.27f), ("Z", -0.18f), ("Spine.p", 0.10f), ("Neck.p", 0.14f), ("Head.p", -0.14f), ("Jaw.p", 0.10f), ("Quills.Open", -0.10f), .. Four4(0, 0)]).At(0.49f, [("Y", 0.04f), ("Z", 0.18f), ("Pitch", -0.20f), ("Spine.p", -0.08f), ("Jaw.p", 0.35f), .. Four4(0, 0), .. Placed])
            .At(0.64f, [("Y", 0.34f), ("Z", 0.18f), ("Pitch", -0.06f), ("Spine.p", -0.06f), ("Neck.p", 0.16f), ("Head.p", -0.22f), ("Jaw.p", 0.68f), ("Quills.Open", 0.60f), ("arm*.Free", 1), ("leg*.Free", 1), ("leg*.Y", 0.08f), ("arm*.Z", 0.36f), ("arm*.Y", 0.20f), ("arm*.p", -0.6f), ("leg*.Z", -0.32f), ("leg*.p", 0.6f)])
            .At(0.78f, [("Y", 0), ("Z", 0.10f), ("Pitch", 0.07f), ("Spine.p", 0.06f), ("Jaw.p", 0.12f), ("arm*.Free", 0), ("arm*.Y", 0), ("arm*.Z", 0.22f), ("arm*.p", 0), ("leg*.Free", 0.5f), ("leg*.Y", 0.10f), ("leg*.Z", -0.08f), ("leg*.p", 0.3f)])
            .At(0.92f, [("Y", -0.23f), ("Z", 0.10f), ("Spine.p", 0.04f), ("Neck.p", 0.06f), ("Quills.Open", 0.20f), ("leg*.Free", 0), ("leg*.Y", 0), ("leg*.Z", 0), ("leg*.p", 0)]).At(1.10f, ("arm*.Z", 0.22f), ("arm*.Y", 0), ("Y", -0.11f)).At(1.22f, ("armL.Z", 0.10f), ("armL.Y", 0.10f), ("armR.Z", 0.22f), ("armR.Y", 0)).At(1.34f, ("armL.Z", 0), ("armL.Y", 0), ("armR.Z", 0.10f), ("armR.Y", 0.10f)).At(1.46f, ("armR.Z", 0), ("armR.Y", 0)).Home(1.6f))),

        // Nose to the ground, pecks, and looks up with something in its beak.
        ("Eat", () => Stay("Eat", 4.0f, (t, s) =>
        {
            float down = 1 - Within(t, 0.60f, 0.96f, 0.10f), peck = MathF.Max(0, Wave(t * 8)) * Within(t, 0.04f, 0.58f, 0.06f), chew = Within(t, 0.68f, 0.94f, 0.06f);
            s["Y"] -= 0.16f * down; s["Pitch"] += 0.13f * down; s["Chest.p"] += 0.16f * down; s["Neck.p"] += (0.66f + 0.05f * peck) * down; s["Head.p"] += (-0.16f + 0.10f * peck) * down; s["Neck.y"] += 0.14f * Wave(t * 2) * down; s["Head.r"] += 0.12f * Wave(t * 2 + 0.2f) * down; s["Jaw.p"] += 0.05f + 0.16f * peck + chew * (0.08f + 0.10f * Wave(t * 12));
            s["Quills.Open"] -= 0.14f * down; s["Tail.y"] += 0.04f * Wave(t);
        })),
        ("Hit", () => Once("Hit", 0.8f, null, new Score(this).At(0.08f, ("Z", -0.11f), ("Neck.p", 0.18f), ("Head.p", 0.18f), ("Jaw.p", 0.35f), ("Y", -0.03f), ("Quills.Open", 0.55f)).At(0.22f, ("Z", -0.13f), ("Neck.p", -0.14f), ("Head.p", -0.06f), ("Jaw.p", 0.05f), ("Y", -0.09f), ("Quills.Open", 0.30f)).Home(0.8f))),
        ("HitBack", () => Once("HitBack", 0.8f, null, new Score(this).At(0.08f, ("Z", 0.10f), ("Pitch", 0.04f), ("Y", -0.05f), ("Neck.p", -0.24f), ("Jaw.p", 0.38f), ("Quills.Open", 0.55f)).At(0.22f, ("Z", 0.12f), ("Neck.p", 0), ("Jaw.p", 0.20f), ("Y", -0.10f), ("Quills.Open", 0.30f)).Home(0.8f))),
        ("HitLeft", () => SideV("HitLeft", 1)), ("HitRight", () => SideV("HitRight", -1)),
        ("Stagger", () => Once("Stagger", 1.9f, null, new Score(this)
            .At(0.15f, ("Z", -0.14f), ("Pitch", -0.04f), ("Neck.p", -0.20f), ("Jaw.p", 0.40f), ("Chest.y", -0.10f), ("Quills.Open", 0.60f)).Step("armR", 0.13f, 0.38f, -0.08f, -0.20f, 0.13f).Step("legL", 0.24f, 0.46f, 0.08f, -0.14f, 0.10f)
            .At(0.50f, ("Z", -0.15f), ("X", -0.08f), ("Y", -0.18f), ("Neck.p", 0.20f), ("Neck.y", 0.24f), ("Chest.r", 0.10f), ("Chest.y", 0.12f), ("Jaw.p", 0.10f), ("Quills.Open", 0.10f))
            .At(0.90f, ("X", 0.08f), ("Y", -0.17f), ("Chest.r", -0.10f), ("Chest.y", -0.10f), ("Neck.y", -0.26f), ("Head.r", 0.16f), ("Jaw.p", 0.18f)).Step("legL", 1.02f, 1.26f, 0, 0, 0.09f).Step("armR", 1.22f, 1.50f, 0, 0, 0.11f)
            .At(1.34f, ("X", 0), ("Y", -0.07f), ("Chest.r", 0), ("Chest.y", 0), ("Neck.y", 0.06f), ("Z", -0.04f)).Home(1.9f))),
        ("Jump", () => Once("Jump", 0.66f, 0.38f, new Score(this).At(0.26f, [("Y", -0.26f), ("Spine.p", 0.08f), ("Neck.p", 0.12f), ("Quills.Open", -0.15f), .. Four4(0, 0)]).At(0.40f, [("Y", 0.06f), ("Pitch", -0.10f), ("Spine.p", -0.05f), .. Four4(0, 0), .. Placed]).At(0.66f, [.. AirM, ("Y", 0.05f), ("Pitch", 0), ("Spine.p", 0), ("Neck.p", 0), ("Quills.Open", 0.30f)]))),
        ("Fall", () => Make("Fall", true, 0.8f, default, null, t =>
        {
            var s = _ready.Copy();
            foreach (var (n, v) in AirM) s.Add(n, v);
            s["Y"] += 0.05f; s["Pitch"] += 0.03f * Wave(t); s["Jaw.p"] += 0.16f; s["Quills.Open"] += 0.30f; Bristle(s, t * 3, 0.07f); s["Tail.p"] += 0.03f * Wave(t);
            for (int i = 0; i < 4; i++) { s[_rig.Legs[i] + ".Z"] += 0.08f * Wave(t + i * 0.25f); s[_rig.Legs[i] + ".Y"] += 0.05f * Wave(t + i * 0.25f + 0.25f); }
            return s;
        }, (_, _) => [], false, new(0, -5, 0))),
        ("Land", () => Once("Land", 1.0f, 0.08f, new Score(this).At(0, [.. AirM, ("Y", 0.05f), ("Jaw.p", 0.16f), ("Quills.Open", 0.30f)]).At(0.09f, [.. Four4(0, 0), .. Placed, ("Y", 0)]).At(0.25f, ("Y", -0.28f), ("Spine.p", 0.06f), ("Neck.p", 0.08f), ("Head.p", 0.02f), ("Jaw.p", 0.22f), ("Quills.Open", -0.15f)).At(0.50f, ("Y", -0.10f), ("Spine.p", 0), ("Neck.p", 0)).Home(1.0f))),

        // ---------------- down
        ("LieDown", () => Once("LieDown", 2.6f, null, new Score(this).At(0.7f, ("Y", -0.24f), ("Neck.p", 0.10f), ("arm*.Free", 0.02f), ("leg*.Free", 0.02f), ("arm*.Z", 0), ("arm*.X", 0), ("leg*.Z", 0), ("leg*.X", 0)).At(1.7f, [.. LaidV.Where(l => l.Item1 is not ("Y" or "Neck.p" or "Neck.y")), ("Y", -0.60f), ("Neck.p", 0.20f)]).At(2.6f, LaidV))),
        ("Sleep", () => Stay("Sleep", 5.2f, (t, s) => { foreach (var (n, v) in LaidV) s.Add(n, v); float air = 0.5f - 0.5f * Wave(t); s["Y"] += 0.012f * air; s["Chest.p"] -= 0.02f * air; s["Neck.p"] += 0.02f * air; s["Quills.Open"] += 0.06f * air; }, true)),
        ("WakeUp", () => Once("WakeUp", 2.1f, null, new Score(this).At(0, LaidV).At(0.30f, ("Neck.p", -0.05f), ("Neck.y", 0), ("Head.r", 0), ("Head.p", 0.06f), ("Quills.Open", 0.35f)).At(0.92f, ("Y", -0.46f), ("Jaw.p", 0.05f)).At(1.02f, [.. LaidV.Where(l => l.Item1.Contains("arm") || l.Item1.Contains("leg"))])
            .Step("armL", 1.04f, 1.24f, 0, 0, 0.08f, 0.10f, 0.14f).Step("legR", 1.14f, 1.34f, 0, 0, 0.08f, -0.10f, 0.12f).Step("armR", 1.30f, 1.50f, 0, 0, 0.08f, -0.10f, 0.14f).Step("legL", 1.40f, 1.60f, 0, 0, 0.08f, 0.10f, 0.12f).At(1.68f, ("Y", -0.05f), ("arm*.Free", 0), ("leg*.Free", 0)).Home(2.1f))),
        // The front goes first. The spines rise once more, and then they do not.
        ("Death", () => Once("Death", 3.0f, null, new Score(this)
            .At(0.22f, ("Pitch", -0.05f), ("Neck.p", -0.26f), ("Head.p", -0.14f), ("Jaw.p", 0.60f), ("Limp", 0), ("Quills.Open", 0.90f)).At(0.58f, [("Y", -0.16f), ("Pitch", 0.06f), ("Neck.p", 0.12f), ("Jaw.p", 0.28f), ("arm*.Free", 0.02f), ("leg*.Free", 0.02f), ("arm*.X", 0), ("arm*.Z", 0), ("leg*.X", 0), ("leg*.Z", 0), ("leg*.p", 0), ("arm*.p", 0)])
            .At(0.95f, ("Y", -0.27f), ("Pitch", 0.22f), ("Neck.p", 0), ("arm*.X", 0.12f), ("arm*.Z", 0.16f), ("Jaw.p", 0.15f), ("Quills.Open", 0.40f)).At(1.28f, ("Y", -0.29f), ("Pitch", 0.16f), ("Neck.p", -0.04f), ("Neck.y", 0.16f), ("Jaw.p", 0.32f), ("Limp", 0.2f))
            .At(1.75f, ("Y", -0.66f), ("Pitch", 0), ("Roll", 0.08f), ("Neck.p", 0.42f), ("Neck.y", 0.22f), ("Head.r", 0.20f), ("arm*.X", 0.20f), ("arm*.Z", 0.16f), ("leg*.X", 0.18f), ("leg*.Z", 0.10f), ("Jaw.p", 0.18f), ("Limp", 0.7f)).At(1.94f, ("Y", -0.63f), ("Jaw.p", 0.28f)).At(2.2f, ("Y", -0.68f), ("Head.p", -0.20f), ("Limp", 1), ("Roll", 0.12f), ("Quills.Open", -0.05f)).At(3.0f, ("Jaw.p", 0.16f), ("Neck.p", 0.72f), ("Head.p", -0.44f), ("Quills.Open", -0.20f)))),
        // Thrown on its side.
        ("Death2", () => Once("Death2", 2.7f, null, new Score(this)
            .At(0.18f, [("Chest.y", -0.13f), ("Neck.y", 0.26f), ("Jaw.p", 0.6f), ("Roll", 0.05f), ("Limp", 0), ("Quills.Open", 0.80f), .. Four4(0, 0), .. Placed]).At(0.60f, [("Roll", -0.42f), ("X", 0.22f), ("Y", -0.06f), ("armR.Free", 0.6f), ("legR.Free", 0.6f), ("armR.Y", 0.10f), ("legR.Y", 0.06f)])
            .At(1.00f, [("Roll", -1.35f), ("X", 0.55f), ("Y", -0.70f), ("Chest.y", 0), ("Neck.y", 0), ("Neck.r", 0.12f), .. Four4(1, 0.05f), ("Limp", 0.7f), ("Quills.Open", 0.20f)]).At(1.14f, ("Roll", -1.24f), ("Neck.r", -0.16f)).At(1.30f, ("Roll", -1.35f), ("Limp", 1), ("Jaw.p", 0.25f), ("Neck.r", -0.08f))
            .At(1.6f, ("arm*.Z", 0.10f), ("leg*.Z", 0), ("armR.Y", 0.10f), ("legR.Y", 0.08f), ("Quills.Open", -0.10f)).At(2.4f, ("arm*.Z", 0.05f), ("arm*.p", 0.5f), ("leg*.p", 0.4f), ("leg*.Z", 0.10f), ("Jaw.p", 0.14f), ("Neck.p", 0.14f), ("Quills.Open", -0.22f)))),
    ];

    /// <summary>On its belly, chin on the ground between its front feet.</summary>
    private static readonly (string, float)[] LaidV = [("Y", -0.68f), ("Z", 0), ("Pitch", 0), ("Spine.p", 0), ("Chest.p", 0.02f), ("Neck.p", 0.74f), ("Neck.y", 0.18f), ("Head.p", -0.50f), ("Head.r", 0.08f), ("Jaw.p", -0.05f), ("Quills.Open", -0.22f), ("arm*.Free", 0.02f), ("arm*.X", 0.10f), ("arm*.Z", 0.14f), ("arm*.p", 0), ("leg*.Free", 0.02f), ("leg*.X", 0.10f), ("leg*.Z", 0.12f), ("leg*.p", 0)];

    /// <summary>Lets the spines tremble, a wave that runs from the head to the rump.</summary>
    private static void Bristle(Stance s, float turns, float size)
    {
        for (int i = 1; i <= AlienMaker.Mane + AlienMaker.Ridge; i++)
        {
            float lift = size * Wave(turns - i * 0.11f);
            s[$"Quill{i}.p"] += lift;
            if (i > AlienMaker.Mane) continue;
            s[$"Quill{i}L.y"] += lift; s[$"Quill{i}R.y"] -= lift;
        }
    }

    /// <summary>Slow breath of something that has time. The spines rise and sink with it.</summary>
    private static void Bask(float t, Stance s)
    {
        float air = MathF.Sin(t * MathF.Tau), late = MathF.Sin(t * MathF.Tau - 0.8f);
        s["Y"] += 0.008f * air - 0.01f; s["Chest.p"] -= 0.014f * air; s["Spine.p"] += 0.008f * air; s["Neck.p"] += 0.020f * late; s["Head.p"] -= 0.012f * late; s["Jaw.p"] += 0.02f + 0.02f * late; s["X"] += 0.012f * MathF.Sin(t * MathF.Tau + 1.2f); s["Neck.y"] += 0.04f * MathF.Sin(t * MathF.Tau + 0.5f);
        s["Tail.y"] += 0.035f * MathF.Sin(t * MathF.Tau + 2); s["Quills.Open"] += 0.05f * air;
    }

    /// <summary>The whole spine sways from side to side, hips against shoulders, and the head stays where it looks.</summary>
    private static void Waddle(float t, Stance s, float big)
    {
        float left = Wave(t - 0.33f), ahead = Wave(t - 0.05f);
        s["X"] += 0.035f * left * big; s["Chest.r"] += 0.055f * left * big; s["Roll"] -= 0.040f * Wave(t - 0.10f) * big; s["Yaw"] -= 0.085f * ahead * big; s["Spine.y"] += 0.10f * Wave(t - 0.10f) * big; s["Chest.y"] += 0.10f * ahead * big; s["Neck.y"] -= 0.13f * ahead * big; s["Neck.r"] -= 0.05f * left * big;
        s["Y"] += 0.014f * Wave(2 * t - 0.66f) * big; s["Neck.p"] += (0.04f + 0.025f * Wave(2 * t - 0.45f)) * big; s["Head.p"] -= 0.02f * Wave(2 * t - 0.30f) * big; s["Jaw.p"] += 0.03f + 0.015f * Wave(2 * t - 0.2f);
        for (int i = 1; i <= AlienMaker.VardikTail; i++) s[$"Tail{i}.y"] += 0.085f * big * MathF.Sin(t * MathF.Tau - i * 0.75f + 1.2f);
        Bristle(s, 2 * t, 0.03f * big);
    }

    private static Gait Patrol(float cycle, float stand, float step, float lift) => new(cycle, stand, step, lift, [0, 0.5f, 0.75f, 0.25f], (t, s) => { Waddle(t, s, 1); s["Y"] -= 0.04f; }) { Tip = 0.45f };

    /// <summary>A gallop: the back folds when the hind legs reach forward and stretches in flight. The spines lie back in the wind.</summary>
    private static Gait Dash(float cycle, float stand, float step, float lift, float big) => new(cycle, stand, step, lift, [0.50f, 0.56f, 0, 0.09f], (t, s) =>
    {
        float fold = Wave(t - 0.02f) * big, front = Wave(t - 0.55f - stand / 2) * big;
        s["Pitch"] += -0.10f * fold + 0.05f * front; s["Spine.p"] += 0.16f * fold; s["Chest.p"] += 0.10f * fold - 0.03f * front; s["Neck.p"] += 0.24f - 0.10f * fold - 0.03f * front; s["Head.p"] -= 0.14f + 0.03f * fold; s["Chest.r"] += 0.04f * Wave(t - 0.7f);
        s["Y"] += -0.06f + 0.050f * Wave(2 * t - 0.80f) * big; s["Z"] += 0.04f * Wave(t - 0.2f) * big; s["Jaw.p"] += 0.12f - 0.07f * front; s["Quills.Open"] += -0.20f + 0.10f * fold; Bristle(s, t, 0.05f * big);
        for (int i = 1; i <= AlienMaker.VardikTail; i++) { s[$"Tail{i}.p"] += 0.05f * big * MathF.Sin(t * MathF.Tau - i * 0.6f + 1.0f) - 0.02f; s[$"Tail{i}.y"] += 0.03f * MathF.Sin(t * MathF.Tau - i * 0.7f); }
    }) { Tip = 0.7f };

    private Clip SideV(string name, float side) => Once(name, 0.8f, null, new Score(this)
        .At(0.08f, ("X", -0.09f * side), ("Chest.r", 0.09f * side), ("Spine.y", -0.07f * side), ("Neck.y", 0.28f * side), ("Head.r", 0.16f * side), ("Jaw.p", 0.36f), ("Y", -0.03f), ("Quills.Open", 0.55f)).At(0.22f, ("X", -0.11f * side), ("Chest.r", -0.03f * side), ("Spine.y", 0), ("Neck.y", -0.15f * side), ("Head.r", 0), ("Jaw.p", 0.08f), ("Y", -0.09f), ("Quills.Open", 0.30f)).Home(0.8f));
}

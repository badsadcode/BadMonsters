namespace BadMonsters.Core.Bodies;

/// <summary>
/// Moves like something that weighs as much as a house and has never had to step aside: slow to start, slower to stop, head low
/// behind its horn. Its slabs stand up when it is annoyed and lie flat when it charges or waits behind them.
/// <para>For a fight: ChargeStart, Charge for as long as the way is, then ChargeHit, or ChargeCrash into a wall, Stunned and Recover.</para>
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>What the poses below are made for: length of a hind leg.</summary>
    private const float IronbackLeg = 1.077f;
    /// <summary>How high its chin hangs when it stands.</summary>
    private const float IronbackChin = 0.34f;
    /// <summary>How much of that there is on this one, from 0 to 1.</summary>
    private readonly float _room = 1;

    private static float ChinRoom(Sculpture body, Level skin)
    {
        uint jaw = (uint)body.Skeleton["Jaw"];
        return Geo.Clamp01(skin.Vertices.Where(v => v.Bone0 == jaw).Min(v => v.Position.Y) / body.Scale / IronbackChin);
    }

    /// <summary>With short legs, or a head that hangs low anyway, there is less room to go down, and the chin would lift it off its feet.</summary>
    private void FitIronback(Stance s)
    {
        // What turns the short tail once turns a long one at each of its joints. Lying down it does not lift it: it has its own place on the ground.
        if (_trailing) { s["Tail.p"] = Geo.Lerp(s["Tail.p"] * 0.22f, -0.13f, Geo.Smooth(-0.30f, -0.55f, s["Y"])); s["Tail.y"] *= 0.55f; }
        // Short legs leave less room under the knees.
        float legs = Geo.Clamp01(1 - 2.5f * (1 - MathF.Min(1, _stride)));
        if (s["Y"] < 0) s["Y"] *= MathF.Min(_stride * _stride, legs);
        if (_room >= 1) return;
        if (s["Neck.p"] > 0) s["Neck.p"] *= _room;
        if (s["Head.p"] > 0) s["Head.p"] *= _room;
        // The head gives way to what the body does.
        s["Neck.p"] -= (1 - _room) * (0.12f + 0.5f * MathF.Max(0, -s["Y"]) + 0.8f * MathF.Max(0, s["Pitch"]));
    }

    private (string, Func<Clip>)[] IronbackMoves() =>
    [
        ("Idle", () => Stay("Idle", 5.0f, Weigh)),
        // Rubs its horn on the ground, first one side, then the other.
        ("Idle2", () => Stay("Idle2", 7.0f, (t, s) =>
        {
            Weigh(Part(t * 2), s);
            float down = Within(t, 0.10f, 0.90f, 0.16f), rub = MathF.Sin(t * MathF.Tau * 5) * Within(t, 0.26f, 0.78f, 0.10f);
            s["Neck.p"] += 0.20f * down; s["Head.p"] += 0.12f * down; s["Y"] -= 0.04f * down; s["Neck.y"] += 0.20f * rub; s["Head.r"] += 0.24f * MathF.Sin(t * MathF.Tau) * down; s["Head.y"] += 0.10f * rub; s["Chest.y"] += 0.05f * rub; s["Jaw.p"] -= 0.04f * down;
        })),
        // Shakes the dust out of its slabs, from the neck to the rump.
        ("Idle3", () => Stay("Idle3", 5.0f, (t, s) =>
        {
            Weigh(t, s);
            float on = Within(t, 0.24f, 0.60f, 0.10f), late = Within(t, 0.30f, 0.68f, 0.10f), turn = t * MathF.Tau * 15;
            s["Head.r"] += 0.26f * MathF.Sin(turn) * on; s["Neck.r"] += 0.12f * MathF.Sin(turn - 0.6f) * on; s["Chest.r"] += 0.06f * MathF.Sin(turn - 1.3f) * late; s["Spine.r"] += 0.06f * MathF.Sin(turn - 2.0f) * late;
            s["Neck.p"] += 0.10f * on; s["Y"] -= 0.04f * on; s["Tail.y"] += 0.4f * MathF.Sin(t * MathF.Tau * 10) * late;
            Rattle(s, t * 15, 0.10f, i => Within(t, 0.22f + 0.03f * i, 0.62f + 0.03f * i, 0.10f));
        })),
        ("Walk", () => Go("Walk", Trudge(2.0f, 0.70f, 0.62f, 0.10f, 1))),
        ("Trot", () => Go("Trot", new(1.02f, 0.50f, 0.78f, 0.15f, [0, 0.5f, 0.5f, 0], (t, s) => { Plod(t, s, 0.8f); s["Y"] += -0.04f + 0.022f * Wave(2 * t - 0.45f); s["Neck.p"] += 0.05f; Rattle(s, 2 * t, 0.035f, _ => 1); }) { Tip = 0.5f })),
        ("Run", () => Go("Run", Bound(0.80f, 0.40f, 1.04f, 0.19f, 0.07f) with { Body = (t, s) => { Thunder(t, s, 0.40f, 0.07f); Rattle(s, t, 0.05f, _ => 1); } })),
        ("Run2", () => Go("Run2", Bound(0.80f, 0.40f, 1.04f, 0.19f, 0.07f) with { Lands = Staggered, Body = (t, s) => { Thunder(t, s, 0.40f, 0.07f); Rattle(s, t, 0.05f, _ => 1); } })),
        // One leap after the other: front paws catch it, hind legs throw it.
        ("Sprint", () => Leaping("Sprint", new(1.12f, 0.18f, 1.00f, 0.40f, -0.40f, 0.36f, 0.21f), Heavy)),
        ("Limping", () => Go("Limping", Trudge(2.1f, 0.72f, 0.46f, 0.08f, 0.7f) with { Body = (t, s) => { Plod(t, s, 0.7f); float hurt = MathF.Max(0, Wave(t - 0.86f)); s["Y"] -= 0.07f + 0.06f * hurt; s["Chest.r"] -= 0.09f * hurt; s["Neck.p"] += 0.14f + 0.10f * hurt; s["Head.r"] += 0.08f; s["Jaw.p"] += 0.12f; } })),
        ("WalkBack", () => Go("WalkBack", Trudge(2.0f, 0.70f, 0.44f, 0.10f, 0.9f) with { Heading = 180, Lands = [0, 0.5f, 0.25f, 0.75f] })),
        ("WalkLeft", () => Go("WalkLeft", Trudge(1.7f, 0.66f, 0.30f, 0.10f, 0.9f) with { Heading = 90 })),
        ("WalkRight", () => Go("WalkRight", Trudge(1.7f, 0.66f, 0.30f, 0.10f, 0.9f) with { Heading = -90, Lands = [0.75f, 0.25f, 0.5f, 0] })),
        ("TurnLeft", () => Turning("TurnLeft", 1, 1.45f, 0.64f, 0.42f, 0.10f, [0, 0.5f, 0.5f, 0], (t, s) => { Plod(t, s, 0.6f); s["Neck.y"] += 0.26f; s["Head.y"] += 0.10f; s["Chest.y"] += 0.08f; })),
        ("TurnRight", () => Turning("TurnRight", -1, 1.45f, 0.64f, 0.42f, 0.10f, [0.5f, 0, 0, 0.5f], (t, s) => { Plod(t + 0.5f, s, 0.6f); s["Neck.y"] -= 0.26f; s["Head.y"] -= 0.10f; s["Chest.y"] -= 0.08f; })),
        ("Notice", () => Once("Notice", 2.0f, null, new Score(this)
            .At(0.20f, ("Neck.p", -0.10f), ("Head.p", 0.02f), ("Slabs.Open", 0.05f)).At(0.65f, ("Neck.p", -0.24f), ("Head.p", 0.10f), ("Head.r", 0.12f), ("Pitch", -0.03f), ("Slabs.Open", 0.16f))
            .At(1.25f, ("Neck.p", 0.12f), ("Head.p", -0.06f), ("Head.r", 0), ("Y", -0.05f), ("Pitch", 0.02f), ("Jaw.p", 0.12f), ("Slabs.Open", 0.24f)).Home(2.0f))),
        ("Roar", () => Once("Roar", 3.4f, 0.95f, new Score(this)
            .At(0.62f, ("Y", -0.09f), ("Z", -0.08f), ("Neck.p", 0.24f), ("Head.p", 0.18f), ("Jaw.p", -0.05f), ("Chest.p", 0.05f), ("Slabs.Open", -0.02f))
            .At(1.00f, ("Y", 0.01f), ("Z", 0.08f), ("Pitch", -0.07f), ("Chest.p", -0.07f), ("Neck.p", -0.22f), ("Head.p", -0.20f), ("Jaw.p", 0.42f), ("Slabs.Open", 0.42f))
            .At(2.50f, ("Y", 0), ("Z", 0.08f), ("Pitch", -0.05f), ("Chest.p", -0.05f), ("Neck.p", -0.14f), ("Head.p", -0.15f), ("Jaw.p", 0.38f), ("Slabs.Open", 0.36f)).Home(3.4f), (t, s) =>
            {
                float on = Within(t, 0.92f, 2.7f);
                s["Neck.y"] += MathF.Sin(t * 3.8f) * 0.18f * on; s["Head.r"] += MathF.Sin(t * 30) * 0.025f * on; s["Jaw.p"] += MathF.Sin(t * 36) * 0.025f * on; Rattle(s, t * 5, 0.05f, _ => on);
            })),
        // Scrapes the ground with one foot, slabs up, horn down. Whoever is still there after this has been told.
        ("Threaten", () => Once("Threaten", 3.6f, null, Scrape(new Score(this).At(0.40f, ("Neck.p", 0.22f), ("Head.p", 0.10f), ("Y", -0.05f), ("Slabs.Open", 0.36f), ("Jaw.p", 0.10f)), 0.45f)
            .At(2.70f, ("Neck.p", 0.20f), ("Head.p", 0.08f), ("Y", -0.05f), ("Slabs.Open", 0.38f), ("Jaw.p", 0.14f)).Home(3.6f), (t, s) => { float on = Within(t, 0.4f, 3.0f); s["Neck.y"] += 0.10f * MathF.Sin(t * 5) * on; s["Head.r"] += 0.06f * MathF.Sin(t * 5 + 1) * on; Rattle(s, t * 6, 0.05f, _ => on); })),

        // ---------------- with the horn
        // Down, under it, and up with everything behind the horn.
        ("Attack", () => Once("Attack", 1.7f, 0.68f, new Score(this)
            .At(0.42f, ("Z", -0.12f), ("Y", -0.12f), ("Pitch", 0.05f), ("Neck.p", 0.40f), ("Head.p", 0.20f), ("Jaw.p", -0.05f), ("Slabs.Open", 0.10f)).Step("armR", 0.40f, 0.62f, 0, 0.26f, 0.12f)
            .At(0.60f, ("Z", 0.18f), ("Y", -0.10f), ("Pitch", 0.03f), ("Neck.p", 0.28f), ("Head.p", 0.02f)).At(0.78f, ("Z", 0.24f), ("Y", 0), ("Pitch", -0.10f), ("Chest.p", -0.08f), ("Neck.p", -0.34f), ("Head.p", -0.36f), ("Jaw.p", 0.10f), ("Slabs.Open", 0.26f))
            .At(1.05f, ("Z", 0.16f), ("Y", -0.04f), ("Pitch", -0.02f), ("Chest.p", 0), ("Neck.p", -0.10f), ("Head.p", -0.10f)).Step("armR", 1.10f, 1.38f, 0, 0, 0.10f).Home(1.7f))),
        // A sweep from its right to its left.
        ("Attack2", () => Once("Attack2", 1.7f, 0.70f, new Score(this)
            .At(0.42f, ("X", -0.06f), ("Chest.y", -0.16f), ("Yaw", -0.06f), ("Neck.y", -0.40f), ("Head.y", -0.18f), ("Neck.p", 0.24f), ("Head.r", -0.26f), ("Y", -0.06f)).Step("armL", 0.44f, 0.66f, 0.14f, 0.16f, 0.12f)
            .At(0.70f, ("X", 0.05f), ("Z", 0.12f), ("Chest.y", 0.04f), ("Neck.y", 0.06f), ("Head.y", 0.05f), ("Neck.p", 0.14f), ("Head.r", 0.20f), ("Jaw.p", 0.16f)).At(0.86f, ("Chest.y", 0.18f), ("Yaw", 0.06f), ("Neck.y", 0.42f), ("Head.y", 0.20f), ("Neck.p", -0.02f), ("Head.r", 0.30f))
            .At(1.12f, ("X", 0.04f), ("Z", 0.08f), ("Chest.y", 0.08f), ("Yaw", 0), ("Neck.y", 0.16f), ("Head.y", 0.06f), ("Head.r", 0.08f)).Step("armL", 1.12f, 1.40f, 0, 0, 0.10f).Home(1.7f))),
        // Both front feet off the ground, and down again.
        ("Attack3", () => Once("Attack3", 2.4f, 1.10f, new Score(this)
            .At(0.36f, ("Y", -0.12f), ("Z", -0.08f), ("Pitch", 0.04f), ("Neck.p", 0.12f), ("arm*.Y", 0), ("arm*.Z", 0), ("arm*.p", 0))
            .At(0.86f, ("Y", 0.10f), ("Z", -0.06f), ("Pitch", -0.52f), ("Chest.p", -0.04f), ("Neck.p", 0.10f), ("Head.p", 0.10f), ("Jaw.p", 0.36f), ("Slabs.Open", 0.34f), ("arm*.Y", 0.62f), ("arm*.Z", 0.18f), ("arm*.p", 0.5f))
            .At(0.96f, ("Pitch", -0.54f), ("arm*.Y", 0.64f)).At(1.10f, ("Y", -0.05f), ("Z", 0.10f), ("Pitch", 0.02f), ("Chest.p", 0.04f), ("Neck.p", 0.10f), ("arm*.Y", 0), ("arm*.Z", 0.14f), ("arm*.p", 0))
            .At(1.20f, ("Y", -0.16f), ("Pitch", 0.07f), ("Neck.p", 0.20f), ("Head.p", -0.05f), ("Slabs.Open", 0.02f)).At(1.50f, ("Y", -0.10f), ("Pitch", 0.03f), ("Jaw.p", 0.10f), ("Slabs.Open", 0.12f), ("arm*.Z", 0.14f), ("arm*.Y", 0))
            .At(1.66f, ("armL.Y", 0.10f), ("armL.Z", 0.06f)).At(1.82f, ("armL.Y", 0), ("armL.Z", 0), ("armR.Y", 0), ("armR.Z", 0.14f)).At(1.98f, ("armR.Y", 0.10f), ("armR.Z", 0.06f)).At(2.14f, ("armR.Y", 0), ("armR.Z", 0)).Home(2.4f))),
        // For whoever stands beside it: the whole flank.
        ("Slam", () => Once("Slam", 1.7f, 0.66f, new Score(this)
            .At(0.40f, ("X", -0.14f), ("Y", -0.08f), ("Roll", 0.05f), ("Chest.r", 0.06f), ("Neck.y", 0.30f), ("Slabs.Open", 0.30f)).Step("armL", 0.40f, 0.62f, 0.22f, 0, 0.12f).Step("legL", 0.44f, 0.64f, 0.20f, 0, 0.10f)
            .At(0.66f, ("X", 0.26f), ("Y", -0.08f), ("Roll", -0.10f), ("Chest.r", -0.08f), ("Neck.y", 0.16f), ("Jaw.p", 0.2f), ("Slabs.Open", 0.36f)).At(0.92f, ("X", 0.18f), ("Y", -0.06f), ("Roll", -0.03f), ("Chest.r", 0), ("Neck.y", 0.10f), ("Slabs.Open", 0.10f))
            .Step("legL", 1.00f, 1.24f, 0, 0, 0.09f).Step("armL", 1.16f, 1.42f, 0, 0, 0.10f).Home(1.7f))),

        // ---------------- the charge
        ("ChargeStart", () => Once("ChargeStart", 2.2f, null, Scrape(new Score(this).At(0.35f, ("Neck.p", 0.26f), ("Head.p", 0.06f), ("Y", -0.06f), ("Slabs.Open", 0.30f)), 0.35f, 2)
            .At(1.75f, ("Z", -0.16f), ("Y", -0.14f), ("Neck.p", 0.26f), ("Head.p", 0.04f), ("Slabs.Open", 0.06f), ("Jaw.p", -0.05f)).At(2.2f, Horned))),
        ("Charge", () => Go("Charge", Bound(0.58f, 0.32f, 1.08f, 0.21f, 0.07f) with { Body = (t, s) => { Thunder(t, s, 0.32f, 0.07f); foreach (var (n, v) in Horned) s.Add(n, v); Rattle(s, t, 0.03f, _ => 1); } })),
        ("ChargeHit", () => Once("ChargeHit", 1.6f, 0.16f, new Score(this).At(0, Horned)
            .At(0.16f, ("Z", 0.16f), ("Y", -0.10f), ("Neck.p", 0.22f), ("Head.p", 0.02f)).At(0.34f, ("Z", 0.20f), ("Y", 0.01f), ("Pitch", -0.12f), ("Chest.p", -0.08f), ("Neck.p", -0.36f), ("Head.p", -0.38f), ("Jaw.p", 0.20f), ("Slabs.Open", 0.34f))
            .At(0.75f, ("Z", 0.08f), ("Y", -0.07f), ("Pitch", 0), ("Chest.p", 0), ("Neck.p", 0.02f), ("Head.p", -0.05f), ("Slabs.Open", 0.14f)).Home(1.6f))),
        // Into a wall. The wall is not impressed.
        ("ChargeCrash", () => Once("ChargeCrash", 1.8f, 0.10f, new Score(this).At(0, Horned)
            .At(0.10f, ("Z", 0.10f), ("Y", -0.08f), ("Pitch", 0.04f), ("Neck.p", 0.10f), ("Head.p", 0.10f)).At(0.20f, ("Z", -0.02f), ("Pitch", 0.09f), ("Y", -0.05f), ("Neck.p", -0.32f), ("Head.p", 0.30f), ("Jaw.p", 0.30f), ("Slabs.Open", 0.44f))
            .Step("armL", 0.30f, 0.56f, 0.10f, -0.20f, 0.13f).Step("armR", 0.52f, 0.80f, -0.06f, -0.12f, 0.11f).At(0.62f, ("Z", -0.18f), ("Pitch", -0.05f), ("Y", -0.10f), ("Neck.p", -0.05f), ("Neck.y", 0.26f), ("Head.p", 0.05f), ("Head.r", 0.24f), ("X", 0.06f), ("Slabs.Open", 0.20f))
            .At(1.10f, ("X", -0.06f), ("Neck.y", -0.20f), ("Head.r", -0.20f), ("Y", -0.14f)).At(1.8f, Dazed))),
        ("Stunned", () => Stay("Stunned", 3.2f, (t, s) =>
        {
            foreach (var (n, v) in Dazed) s.Add(n, v);
            float a = t * MathF.Tau;
            s["X"] += 0.07f * MathF.Sin(a); s["Z"] += 0.03f * MathF.Cos(a); s["Roll"] += 0.03f * MathF.Sin(a); s["Neck.y"] += 0.22f * MathF.Sin(a - 0.6f); s["Head.r"] += 0.20f * MathF.Sin(a - 1.1f); s["Neck.p"] += 0.05f * MathF.Cos(2 * a); s["Jaw.p"] += 0.03f * MathF.Sin(2 * a); Rattle(s, t, 0.03f, _ => 1);
        })),
        ("Recover", () => Once("Recover", 1.7f, null, new Score(this).At(0, Dazed).At(0.30f, ("Neck.p", 0.10f), ("Y", -0.12f)).At(0.80f, ("Neck.p", -0.08f), ("Jaw.p", 0.05f), ("Y", -0.05f), ("Slabs.Open", 0.18f)).Step("armL", 0.80f, 1.06f, 0, 0, 0.10f, 0.10f, -0.20f).Step("armR", 1.04f, 1.32f, 0, 0, 0.10f, -0.06f, -0.12f).Home(1.7f),
            (t, s) => { float on = Within(t, 0.30f, 0.95f, 0.12f); s["Head.r"] += 0.32f * MathF.Sin(t * 26) * on; s["Neck.r"] += 0.12f * MathF.Sin(t * 26 - 0.6f) * on; })),

        // ---------------- behind its slabs
        ("Brace", () => Once("Brace", 0.7f, null, new Score(this).At(0.18f, ("Slabs.Open", 0.20f), ("Neck.p", -0.05f)).At(0.7f, Shut))),
        ("Braced", () => Stay("Braced", 4.0f, (t, s) => { foreach (var (n, v) in Shut) s.Add(n, v); float air = MathF.Sin(t * MathF.Tau); s["Y"] += 0.010f * air; s["Chest.p"] -= 0.012f * air; s["Head.y"] += 0.08f * MathF.Sin(t * MathF.Tau * 2); }, true)),
        ("BracedHit", () => Once("BracedHit", 0.6f, null, new Score(this).At(0, Shut).At(0.07f, ("Z", -0.09f), ("Y", -0.45f), ("Pitch", 0)).At(0.6f, Shut), (t, s) => Rattle(s, t * 9, 0.08f, _ => Within(t, 0.02f, 0.45f, 0.06f)))),
        ("Unbrace", () => Once("Unbrace", 0.9f, null, new Score(this).At(0, Shut).At(0.45f, ("Y", -0.12f), ("Neck.p", 0.02f), ("Slabs.Open", 0.22f)).Home(0.9f))),

        // Breaks a rock with its horn, chews what comes off. That is where the slabs come from.
        ("Eat", () => Stay("Eat", 3.6f, (t, s) =>
        {
            float knock = MathF.Max(0, Wave(t * 3)) * Within(t, 0.02f, 0.52f, 0.06f), chew = Within(t, 0.55f, 0.97f, 0.08f);
            s["Y"] -= 0.05f; s["Pitch"] += 0.03f; s["Chest.p"] += 0.04f; s["Neck.p"] += (0.20f + 0.08f * knock - 0.08f * chew) * _stride * _stride; s["Head.p"] += 0.10f - 0.16f * knock; s["Head.r"] += 0.10f * Wave(t); s["Jaw.p"] += chew * (0.10f + 0.12f * Wave(t * 9)); s["Head.y"] += chew * 0.06f * Wave(t * 9 + 0.25f); s["Tail.y"] += 0.3f * Wave(t * 2);
        })),
        ("Hit", () => Once("Hit", 0.9f, null, new Score(this).At(0.08f, ("Z", -0.06f), ("Neck.p", 0.12f), ("Head.p", 0.14f), ("Jaw.p", 0.20f), ("Slabs.Open", 0.16f)).At(0.24f, ("Z", -0.08f), ("Neck.p", -0.06f), ("Head.p", -0.04f), ("Jaw.p", 0.04f), ("Y", -0.05f), ("Slabs.Open", 0.04f)).Home(0.9f))),
        ("HitBack", () => Once("HitBack", 0.9f, null, new Score(this).At(0.08f, ("Z", 0.06f), ("Pitch", 0.03f), ("Y", -0.03f), ("Neck.p", -0.16f), ("Jaw.p", 0.22f), ("Slabs.Open", 0.20f)).At(0.24f, ("Z", 0.08f), ("Neck.p", -0.03f), ("Y", -0.06f), ("Jaw.p", 0.12f), ("Slabs.Open", 0.05f)).Home(0.9f))),
        ("HitLeft", () => SideM("HitLeft", 1)), ("HitRight", () => SideM("HitRight", -1)),
        ("Stagger", () => Once("Stagger", 2.3f, null, new Score(this)
            .At(0.18f, ("Z", -0.12f), ("Pitch", -0.04f), ("Neck.p", -0.18f), ("Jaw.p", 0.30f), ("Chest.y", -0.08f), ("Slabs.Open", 0.36f)).Step("armR", 0.16f, 0.46f, -0.08f, -0.20f, 0.12f).Step("legL", 0.30f, 0.56f, 0.08f, -0.14f, 0.09f)
            .At(0.62f, ("Z", -0.14f), ("X", -0.07f), ("Y", -0.13f), ("Neck.p", 0.18f), ("Neck.y", 0.20f), ("Chest.r", 0.08f), ("Chest.y", 0.10f), ("Jaw.p", 0.10f), ("Slabs.Open", 0.10f))
            .At(1.10f, ("X", 0.07f), ("Y", -0.14f), ("Chest.r", -0.08f), ("Chest.y", -0.08f), ("Neck.y", -0.22f), ("Head.r", 0.12f)).Step("legL", 1.28f, 1.56f, 0, 0, 0.09f).Step("armR", 1.52f, 1.84f, 0, 0, 0.10f)
            .At(1.60f, ("X", 0), ("Y", -0.06f), ("Chest.r", 0), ("Chest.y", 0), ("Neck.y", 0.06f), ("Z", -0.04f)).Home(2.3f))),
        // It does not jump. It can still fall off things.
        ("Fall", () => Make("Fall", true, 1.0f, default, null, t =>
        {
            var s = _ready.Copy();
            foreach (var (n, v) in AirM) s.Add(n, v);
            s["Pitch"] += 0.05f + 0.03f * Wave(t); s["Jaw.p"] += 0.20f; s["Slabs.Open"] += 0.34f; Rattle(s, t * 4, 0.06f, _ => 1);
            for (int i = 0; i < 4; i++) { s[_rig.Legs[i] + ".Z"] += 0.10f * Wave(t + i * 0.25f); s[_rig.Legs[i] + ".Y"] += 0.05f * Wave(t + i * 0.25f + 0.25f); }
            return s;
        }, (_, _) => [], false, new(0, -5, 0))),
        ("Land", () => Once("Land", 1.5f, 0.08f, new Score(this).At(0, [.. AirM, ("Pitch", 0.05f), ("Jaw.p", 0.20f), ("Slabs.Open", 0.34f)]).At(0.09f, [.. Four4(0, 0), .. Placed, ("Y", 0), ("Pitch", 0.02f)])
            .At(0.28f, ("Y", -0.27f), ("Pitch", 0.03f), ("Neck.p", 0.22f), ("Head.p", 0.02f), ("Jaw.p", 0.20f), ("Slabs.Open", -0.03f)).At(0.75f, ("Y", -0.12f), ("Pitch", 0), ("Neck.p", 0.06f), ("Slabs.Open", 0.10f)).Home(1.5f), (t, s) => Rattle(s, t * 8, 0.07f, _ => Within(t, 0.10f, 0.7f, 0.1f)))),
        ("LieDown", () => Once("LieDown", 3.0f, null, new Score(this).At(0.8f, ("Y", -0.18f), ("Pitch", 0.05f), ("Neck.p", 0.10f), ("arm*.Free", 0.02f), ("leg*.Free", 0.02f), ("arm*.Z", 0), ("arm*.X", 0), ("leg*.Z", 0), ("leg*.X", 0))
            .At(1.9f, [.. Resting.Where(l => l.Item1 is not ("Y" or "Neck.p" or "Neck.y")), ("Y", -0.38f), ("Neck.p", -0.18f)]).At(3.0f, Resting))),
        ("Sleep", () => Stay("Sleep", 6.0f, (t, s) => { foreach (var (n, v) in Resting) s.Add(n, v); float air = 0.5f - 0.5f * Wave(t); s["Y"] += 0.012f * air; s["Chest.p"] -= 0.02f * air; s["Neck.p"] += 0.015f * air; s["Jaw.p"] += 0.04f * air; s["Slabs.Open"] += 0.05f * air; }, true)),
        ("WakeUp", () => Once("WakeUp", 2.6f, null, new Score(this).At(0, Resting).At(0.50f, ("Neck.p", 0.02f), ("Neck.y", 0), ("Head.r", 0), ("Slabs.Open", 0.16f)).At(1.25f, ("Y", -0.26f), ("Pitch", -0.03f)).At(1.35f, [.. Resting.Where(l => l.Item1.Contains("arm") || l.Item1.Contains("leg"))])
            .Step("armL", 1.38f, 1.62f, 0, 0, 0.08f, 0.08f, 0.10f).Step("armR", 1.60f, 1.86f, 0, 0, 0.08f, -0.08f, 0.10f).Step("legL", 1.80f, 2.05f, 0, 0, 0.07f, 0.10f, 0.12f).Step("legR", 2.0f, 2.26f, 0, 0, 0.07f, -0.10f, 0.12f).At(1.9f, ("Y", -0.10f)).At(2.3f, ("arm*.Free", 0), ("leg*.Free", 0)).Home(2.6f))),
        // The front legs give way, then the rest. The slabs rattle and lie down last.
        ("Death", () => Once("Death", 3.8f, null, new Score(this)
            .At(0.28f, ("Pitch", -0.05f), ("Neck.p", -0.26f), ("Head.p", -0.12f), ("Jaw.p", 0.42f), ("Slabs.Open", 0.42f)).At(0.75f, [("Y", -0.10f), ("Pitch", 0.06f), ("Neck.p", 0.08f), ("Jaw.p", 0.20f), ("arm*.Free", 0.02f), ("leg*.Free", 0.02f), ("arm*.X", 0), ("arm*.Z", 0), ("leg*.X", 0), ("leg*.Z", 0), ("leg*.p", 0), ("arm*.p", 0)])
            .At(1.25f, ("Y", -0.18f), ("Pitch", 0.26f), ("Neck.p", -0.12f), ("arm*.X", 0.10f), ("arm*.Z", 0.14f), ("Slabs.Open", 0.20f)).At(1.75f, ("Y", -0.20f), ("Pitch", 0.20f), ("Neck.p", -0.16f), ("Neck.y", 0.12f), ("Jaw.p", 0.30f), ("Slabs.Open", 0.26f))
            .At(2.30f, ("Tail.p", 0.28f), ("Y", -0.58f), ("Pitch", -0.10f), ("Roll", 0.07f), ("Neck.p", -0.26f), ("Neck.y", 0.18f), ("Head.r", 0.18f), ("arm*.X", 0.18f), ("arm*.Z", 0.14f), ("leg*.X", 0.16f), ("leg*.Z", 0.10f), ("Slabs.Open", 0.30f)).At(2.46f, ("Y", -0.50f), ("Slabs.Open", 0.04f))
            .At(2.80f, ("Y", -0.66f), ("Pitch", -0.14f), ("Neck.p", -0.24f), ("Head.p", 0.10f), ("Head.r", 0.26f), ("Jaw.p", 0.16f), ("Slabs.Open", 0.10f)).At(3.8f, ("Y", -0.67f), ("Neck.p", -0.22f), ("Jaw.p", 0.14f), ("Slabs.Open", 0)))),
        // Over on its side like a wall.
        ("Death2", () => Once("Death2", 3.4f, null, new Score(this)
            .At(0.25f, [("Chest.y", -0.10f), ("Neck.y", 0.24f), ("Jaw.p", 0.4f), ("Roll", 0.05f), ("Slabs.Open", 0.36f), .. Four4(0, 0), .. Placed]).At(0.90f, [("Roll", -0.36f), ("X", 0.20f), ("Y", -0.04f), ("armR.Free", 0.6f), ("legR.Free", 0.6f), ("armR.Y", 0.08f), ("legR.Y", 0.05f)])
            .At(1.35f, [("Roll", -1.25f), ("X", 0.55f), ("Y", -0.42f), ("Chest.y", 0), ("Neck.y", 0), ("Neck.r", 0.12f), .. Four4(1, 0.05f), ("Slabs.Open", 0.02f)]).At(1.52f, ("Roll", -1.14f), ("Neck.r", -0.16f), ("Slabs.Open", 0.14f)).At(1.72f, ("Roll", -1.25f), ("Jaw.p", 0.2f), ("Neck.r", -0.10f), ("Slabs.Open", 0))
            .At(2.1f, ("arm*.Z", 0.08f), ("leg*.Z", 0), ("armR.Y", 0.10f), ("legR.Y", 0.08f)).At(3.0f, ("arm*.Z", 0.05f), ("arm*.p", 0.4f), ("leg*.p", 0.4f), ("leg*.Z", 0.10f), ("Jaw.p", 0.14f), ("Neck.p", 0.10f)))),
    ];

    /// <summary>Head down, horn ahead, slabs flat: how it runs at something.</summary>
    private static readonly (string, float)[] Horned = [("Z", 0), ("Y", -0.07f), ("Pitch", 0), ("Neck.p", 0.08f), ("Head.p", 0.06f), ("Jaw.p", -0.06f), ("Slabs.Open", -0.02f), ("arm*.Y", 0), ("arm*.X", 0), ("arm*.Z", 0), ("arm*.p", 0)],
        /// <summary>After a wall.</summary>
        Dazed = [("X", 0), ("Z", -0.16f), ("Y", -0.13f), ("Pitch", 0.01f), ("Neck.p", 0.12f), ("Neck.y", 0), ("Head.p", 0.05f), ("Head.r", 0), ("Jaw.p", 0.16f), ("Slabs.Open", 0.06f), ("armL.X", 0.10f), ("armL.Z", -0.20f), ("armR.X", -0.06f), ("armR.Z", -0.12f)],
        /// <summary>Behind its slabs: low, head between the front feet.</summary>
        Shut = [("Z", 0), ("Y", -0.42f), ("Pitch", -0.02f), ("Spine.p", 0.02f), ("Chest.p", 0.02f), ("Neck.p", -0.20f), ("Head.p", 0.18f), ("Jaw.p", -0.06f), ("Slabs.Open", -0.03f)],
        Resting = [("Tail.p", 0.30f), ("Y", -0.66f), ("Pitch", -0.15f), ("Chest.p", 0.0f), ("Neck.p", -0.24f), ("Neck.y", 0.16f), ("Head.p", -0.06f), ("Head.r", 0.12f), ("Jaw.p", -0.05f), ("Slabs.Open", 0), ("arm*.Free", 0.02f), ("arm*.X", 0.08f), ("arm*.Z", 0.10f), ("arm*.p", 0), ("leg*.Free", 0.02f), ("leg*.X", 0.10f), ("leg*.Z", 0.12f), ("leg*.p", 0)];

    /// <summary>Scrapes the ground with its right front foot a few times.</summary>
    private static Score Scrape(Score s, float from, int times = 3)
    {
        s.At(from, ("armR.Y", 0), ("armR.Z", 0), ("armR.p", 0), ("X", 0));
        for (int i = 0; i < times; i++)
        {
            float at = from + i * 0.62f;
            s.At(at + 0.20f, ("armR.Y", 0.16f), ("armR.Z", 0.20f), ("armR.p", -0.15f), ("X", 0.07f)).At(at + 0.32f, ("armR.Y", 0.02f), ("armR.Z", 0.18f), ("armR.p", 0.05f)).At(at + 0.52f, ("armR.Y", 0.02f), ("armR.Z", -0.16f), ("armR.p", 0.45f), ("X", 0.06f));
        }
        float end = from + times * 0.62f;
        return s.At(end + 0.10f, ("armR.Y", 0.08f), ("armR.Z", -0.06f), ("armR.p", 0.15f)).At(end + 0.28f, ("armR.Y", 0), ("armR.Z", 0), ("armR.p", 0), ("X", 0));
    }

    /// <summary>Lets its slabs tremble, one ring after the other.</summary>
    /// <param name="turns">Where in the trembling it is, in turns.</param>
    /// <param name="on">How much each ring takes part.</param>
    private static void Rattle(Stance s, float turns, float size, Func<int, float> on)
    {
        for (int i = 0; i < AlienMaker.Rings; i++)
        {
            float lift = size * on(i);
            s[$"Plate{i + 1}.p"] += lift * (0.5f + 0.5f * Wave(turns - i * 0.13f)); s[$"Plate{i + 1}L.p"] += lift * (0.5f + 0.5f * Wave(turns - i * 0.13f - 0.08f)); s[$"Plate{i + 1}R.p"] += lift * (0.5f + 0.5f * Wave(turns - i * 0.13f + 0.08f));
        }
    }

    /// <summary>Breath of a hill.</summary>
    private static void Weigh(float t, Stance s)
    {
        float air = MathF.Sin(t * MathF.Tau);
        s["Y"] += 0.008f * air - 0.01f; s["Chest.p"] -= 0.014f * air; s["Neck.p"] += 0.022f * air + 0.03f; s["Head.p"] += 0.02f * MathF.Sin(t * MathF.Tau - 0.7f); s["Jaw.p"] += 0.02f + 0.03f * MathF.Sin(t * MathF.Tau - 0.5f); s["X"] += 0.010f * MathF.Sin(t * MathF.Tau + 1.2f); s["Tail.y"] += 0.12f * MathF.Sin(t * MathF.Tau * 2);
        Rattle(s, t, 0.045f, _ => 1);
    }

    /// <summary>The weight goes from one front foot to the other, the head hangs and follows late.</summary>
    private static void Plod(float t, Stance s, float big)
    {
        float left = Wave(t - 0.33f), ahead = Wave(t - 0.05f);
        s["X"] += 0.040f * left * big; s["Chest.r"] += 0.055f * left * big; s["Roll"] -= 0.035f * Wave(t - 0.10f) * big; s["Yaw"] -= 0.035f * ahead * big; s["Chest.y"] += 0.07f * ahead * big; s["Neck.y"] -= 0.09f * Wave(t - 0.13f) * big; s["Neck.r"] -= 0.04f * left * big; s["Head.r"] -= 0.03f * Wave(t - 0.42f) * big;
        s["Y"] += 0.013f * Wave(2 * t - 0.66f) * big; s["Neck.p"] += 0.05f + 0.045f * Wave(2 * t - 0.12f) * big; s["Head.p"] += 0.03f * Wave(2 * t - 0.30f) * big; s["Jaw.p"] += 0.02f + 0.02f * Wave(2 * t - 0.2f); s["Tail.y"] += 0.2f * Wave(t);
        Rattle(s, 2 * t - 0.2f, 0.05f * big, _ => 1);
    }

    private static Gait Trudge(float cycle, float stand, float step, float lift, float big) => new(cycle, stand, step, lift, [0, 0.5f, 0.75f, 0.25f], (t, s) => { Plod(t, s, big); s["Y"] -= 0.03f; }) { Tip = 0.40f };

    /// <summary>Five tonnes in the air. The slabs float up with it and clap shut when it lands.</summary>
    private static void Heavy(Airtime b, Stance s)
    {
        s["Y"] -= 0.11f * b.Press + 0.01f; s["Pitch"] += 0.15f * b.Nose; s["Spine.p"] += 0.09f * b.Press - 0.05f * b.Stretch; s["Chest.p"] += 0.05f * b.Press - 0.04f * b.Stretch;
        s["Neck.p"] -= 0.13f * b.Nose + 0.10f * b.Press - 0.04f * b.Stretch; s["Head.p"] -= 0.05f * b.Nose; s["Jaw.p"] += 0.10f + 0.12f * b.Stretch; s["Tail.p"] += 0.10f + 0.22f * Wave(b.Time - 0.12f);
        // The shoulders lean onto the paw that has just landed, and the hips follow.
        s["Chest.r"] += 0.06f * b.Lean; s["Chest.y"] -= 0.05f * b.Lean; s["Roll"] += 0.03f * Wave(b.Time - 0.28f); s["Neck.y"] += 0.04f * b.Lean; s["Head.r"] -= 0.04f * b.Lean;
        s["Slabs.Open"] += 0.20f * b.Stretch * b.Fall + 0.10f * b.Press;
        Rattle(s, b.Time, 0.03f, _ => 1);
    }

    /// <summary>A gallop in which the back hardly bends: all of it rocks over the front legs.</summary>
    private static void Thunder(float t, Stance s, float stand, float buck)
    {
        float fold = Wave(t + 0.02f), front = Wave(t - 0.53f - stand / 2);
        s["Pitch"] += -0.01f + front * buck; s["Spine.p"] += 0.05f * fold; s["Chest.p"] += 0.03f * fold - 0.03f * front; s["Neck.p"] -= 0.03f * fold + buck * 0.6f * front - 0.04f; s["Head.p"] -= 0.04f * front; s["Y"] += -0.07f + 0.035f * Wave(2 * t - 0.1f); s["Z"] += 0.04f * Wave(t - 0.2f);
        s["Chest.r"] += 0.03f * Wave(t - 0.7f); s["Jaw.p"] += 0.06f - 0.05f * front; s["Tail.p"] += 0.08f;
    }
}

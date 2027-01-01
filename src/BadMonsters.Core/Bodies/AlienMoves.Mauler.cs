namespace BadMonsters.Core.Bodies;

/// <summary>
/// Moves like the heavy animal it was: rolling shoulders, a head that swings low, up on its hind legs when it wants to look large.
/// The arm on its shoulder does what it wants, a little late. The lower jaw comes apart when it opens wide.
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>What the poses below are made for: length of a hind leg.</summary>
    private const float MaulerLeg = 0.875f;

    /// <summary>Lets a low body stay above the ground on longer and shorter legs, and splits the jaw when it opens wide.</summary>
    private void FitMauler(Stance s)
    {
        if (s["Y"] < 0) s["Y"] *= _stride * _stride;
        if (!_whole) s["Split.Open"] += MathF.Max(0, s["Jaw.p"] - 0.22f) * 0.95f;
    }

    private (string, Func<Clip>)[] MaulerMoves() =>
    [
        ("Idle", () => Stay("Idle", 4.0f, Heave)),
        // Sniffs the air, first to one side, then to the other.
        ("Idle2", () => Stay("Idle2", 6.0f, (t, s) =>
        {
            Heave(Part(t * 2), s);
            float look = Within(t, 0.05f, 0.48f, 0.10f) - Within(t, 0.54f, 0.95f, 0.10f), sniff = MathF.Max(0, Wave(t * 18)) * Within(MathF.Abs(look), 0.6f, 1.6f, 0.2f);
            s["Neck.y"] += look * 0.42f; s["Head.y"] += look * 0.28f; s["Head.p"] -= 0.18f * MathF.Abs(look) + 0.05f * sniff; s["Neck.p"] -= 0.10f * MathF.Abs(look); s["Chest.y"] += look * 0.08f; s["vestige.y"] += 0.3f * look;
        })),
        // Shakes itself like something wet. It does not help.
        ("Idle3", () => Stay("Idle3", 5.0f, (t, s) =>
        {
            Heave(t, s);
            float on = Within(t, 0.22f, 0.62f, 0.10f), late = Within(t, 0.27f, 0.66f, 0.10f);
            s["Head.r"] += 0.42f * MathF.Sin(t * MathF.Tau * 20) * on; s["Neck.r"] += 0.18f * MathF.Sin(t * MathF.Tau * 20 - 0.6f) * on; s["Chest.r"] += 0.09f * MathF.Sin(t * MathF.Tau * 20 - 1.3f) * late; s["Spine.r"] += 0.08f * MathF.Sin(t * MathF.Tau * 20 - 2.0f) * late;
            s["Y"] -= 0.05f * on; s["Neck.p"] += 0.12f * on; s["Jaw.p"] += 0.08f * on; s["Tail.y"] += 0.4f * MathF.Sin(t * MathF.Tau * 10) * late;
        })),
        ("Walk", () => Go("Walk", Amble(1.45f, 0.66f, 0.70f, 0.13f))),
        ("Run", () => Go("Run", Bound(0.66f, 0.36f, 1.06f, 0.24f, 0.10f))),
        ("Sprint", () => Go("Sprint", Bound(0.50f, 0.30f, 1.02f, 0.26f, 0.12f))),
        ("Sprint2", () => Go("Sprint2", Bound(0.50f, 0.30f, 1.02f, 0.26f, 0.12f) with { Lands = Staggered })),
        // One leap after the other. In plate it flies lower and lands harder; pistons for tendons only let it reach a short way ahead.
        ("SprintLeap", () => Leaping("SprintLeap", _whole ? new(0.78f, 0.155f, 0.80f, 0.28f, -0.02f, 0.04f, 0.14f, 0.24f) : new(0.74f, 0.15f, _machine ? 0.64f : 0.80f, 0.40f, -0.02f, _machine ? 0.01f : 0.04f, _machine ? 0.12f : 0.18f, 0.32f), (b, s) =>
        {
            float heavy = _whole ? 1.5f : 1, limber = _whole ? 0.7f : 1;
            // The hips go up as the back folds, or its chest would end on the ground.
            s["Y"] -= 0.03f * b.Press * heavy; s["Pitch"] += (0.16f * b.Nose - 0.15f * b.Press) * limber - 0.02f; s["Spine.p"] += (0.20f * b.Press - 0.12f * b.Stretch) * limber; s["Chest.p"] += (0.13f * b.Press - 0.08f * b.Stretch) * limber;
            s["Neck.p"] -= 0.15f * b.Nose * limber + 0.10f * b.Press * limber - 0.05f * b.Stretch - 0.04f * (heavy - 1); s["Head.p"] -= 0.07f * b.Nose; s["Jaw.p"] += 0.08f + 0.20f * b.Stretch; s["Tail.p"] -= 0.4f;
            s["Chest.r"] += 0.07f * b.Lean; s["Chest.y"] -= 0.06f * b.Lean; s["Roll"] += 0.03f * Wave(b.Time - 0.28f); s["Neck.y"] += 0.05f * b.Lean; s["Head.r"] -= 0.05f * b.Lean;
        })),
        ("Sneak", () => Go("Sneak", Amble(2.3f, 0.72f, 0.58f, 0.10f) with { Body = (t, s) => { Lumber(t, s, 0.7f); s["Y"] -= 0.16f; s["Neck.p"] += 0.14f; s["Head.p"] -= 0.16f; s["Chest.p"] += 0.03f; } })),
        ("WalkBack", () => Go("WalkBack", Amble(1.55f, 0.68f, 0.50f, 0.12f) with { Heading = 180, Lands = [0, 0.5f, 0.25f, 0.75f] })),
        ("WalkLeft", () => Go("WalkLeft", Amble(1.25f, 0.64f, 0.34f, 0.12f) with { Heading = 90 })),
        ("WalkRight", () => Go("WalkRight", Amble(1.25f, 0.64f, 0.34f, 0.12f) with { Heading = -90, Lands = [0.75f, 0.25f, 0.5f, 0] })),
        ("TurnLeft", () => Turning("TurnLeft", 1, 1.15f, 0.62f, 0.46f, 0.12f, [0, 0.5f, 0.5f, 0], (t, s) => { Lumber(t, s, 0.6f); s["Neck.y"] += 0.30f; s["Head.y"] += 0.12f; s["Chest.y"] += 0.10f; })),
        ("TurnRight", () => Turning("TurnRight", -1, 1.15f, 0.62f, 0.46f, 0.12f, [0.5f, 0, 0, 0.5f], (t, s) => { Lumber(t + 0.5f, s, 0.6f); s["Neck.y"] -= 0.30f; s["Head.y"] -= 0.12f; s["Chest.y"] -= 0.10f; })),
        ("Notice", () => Once("Notice", 1.7f, null, new Score(this)
            .At(0.14f, ("Neck.p", -0.22f), ("Head.p", 0.06f), ("Y", 0.02f), ("Jaw.p", -0.02f)).At(0.55f, ("Neck.p", -0.30f), ("Head.p", 0.16f), ("Head.r", 0.16f), ("Pitch", -0.04f), ("vestige.p", -0.4f))
            .At(1.05f, ("Neck.p", 0.10f), ("Head.p", -0.08f), ("Head.r", 0), ("Y", -0.08f), ("Pitch", 0.02f), ("Jaw.p", 0.14f), ("vestige.p", 0.1f)).Home(1.7f))),
        ("Roar", () => Once("Roar", 3.0f, 0.80f, new Score(this)
            .At(0.55f, ("Y", -0.10f), ("Z", -0.08f), ("Neck.p", 0.24f), ("Head.p", 0.26f), ("Jaw.p", -0.03f), ("Chest.p", 0.06f), ("vestige.p", 0.3f))
            .At(0.86f, ("Y", 0.01f), ("Z", 0.10f), ("Pitch", -0.07f), ("Chest.p", -0.08f), ("Neck.p", -0.20f), ("Head.p", -0.24f), ("Jaw.p", 0.66f), ("vestige.p", -0.8f))
            .At(2.25f, ("Y", 0), ("Z", 0.10f), ("Pitch", -0.05f), ("Chest.p", -0.06f), ("Neck.p", -0.12f), ("Head.p", -0.18f), ("Jaw.p", 0.62f), ("vestige.p", -0.7f)).Home(3.0f), (t, s) =>
            {
                float on = Within(t, 0.78f, 2.4f);
                s["Neck.y"] += MathF.Sin(t * 4.6f) * 0.20f * on; s["Head.r"] += MathF.Sin(t * 34) * 0.035f * on; s["Jaw.p"] += MathF.Sin(t * 40) * 0.03f * on; s["vestige.y"] += MathF.Sin(t * 13) * 0.35f * on;
            })),
        // Up on its hind legs, as tall as it gets, and lets everybody see what it has instead of a chin.
        ("Threaten", () => Once("Threaten", 4.0f, null, Rear(new Score(this), 0.25f, 0.95f)
            .At(1.25f, ("Jaw.p", 0.60f), ("Head.p", 0.30f), ("Neck.p", 0.34f), ("arm*.X", 0.34f)).At(2.40f, ("Jaw.p", 0.55f), ("Head.p", 0.28f), ("Neck.p", 0.34f), ("arm*.X", 0.30f)).At(2.65f, Reared)
            .At(3.02f, Dropped).At(3.20f, ("Y", -0.16f), ("Pitch", 0.05f), ("Neck.p", 0.12f), ("Jaw.p", 0.05f)).At(3.35f, Under).At(3.52f, HalfBack).At(3.70f, AllBack).At(3.85f, ("armR.Y", 0), ("armR.Z", 0)).Home(4.0f), (t, s) =>
            {
                float on = Within(t, 0.95f, 2.6f, 0.3f);
                s["Chest.y"] += 0.12f * MathF.Sin(t * 3.4f) * on; s["Neck.y"] += 0.16f * MathF.Sin(t * 3.4f + 0.7f) * on; s["Head.r"] += 0.04f * MathF.Sin(t * 33) * on; s["armL.Y"] += 0.10f * MathF.Sin(t * 3.4f) * on; s["armR.Y"] -= 0.10f * MathF.Sin(t * 3.4f) * on; s["vestige.y"] += 0.4f * MathF.Sin(t * 11) * on;
            })),
        // One paw across, from outside in.
        ("Attack", () => Once("Attack", 1.45f, 0.56f, new Score(this)
            .At(0.34f, ("Chest.y", -0.24f), ("Yaw", -0.06f), ("X", 0.10f), ("Z", -0.10f), ("Pitch", -0.05f), ("Neck.y", 0.22f), ("Jaw.p", 0.20f), ("armR.X", -0.34f), ("armR.Y", 0.62f), ("armR.Z", 0.06f), ("armR.p", -0.7f), ("vestige.p", -0.4f))
            .At(0.56f, ("Chest.y", 0.08f), ("Z", 0.14f), ("Pitch", 0), ("Neck.y", -0.04f), ("Jaw.p", 0.42f), ("armR.X", 0.18f), ("armR.Y", 0.50f), ("armR.Z", 0.62f), ("armR.p", -0.9f), ("armR.y", 0.4f))
            .At(0.70f, ("Chest.y", 0.26f), ("Yaw", 0.06f), ("Neck.y", -0.14f), ("armR.X", 0.58f), ("armR.Y", 0.26f), ("armR.Z", 0.44f), ("armR.p", -0.4f), ("armR.y", 0.7f))
            .At(1.05f, ("Chest.y", 0.08f), ("armR.X", 0.20f), ("armR.Y", 0.16f), ("armR.Z", 0.20f), ("armR.p", 0), ("armR.y", 0.1f), ("Jaw.p", 0.10f), ("Y", -0.05f)).At(1.26f, ("armR.X", 0), ("armR.Y", 0), ("armR.Z", 0), ("armR.y", 0)).Home(1.45f))),
        // Lunges, bites, and shakes what it has.
        ("Attack2", () => Once("Attack2", 1.6f, 0.52f, new Score(this)
            .At(0.32f, ("Z", -0.22f), ("Y", -0.08f), ("Neck.p", -0.14f), ("Head.p", 0.10f), ("Jaw.p", 0.20f)).Step("armL", 0.26f, 0.48f, 0, 0.34f, 0.16f)
            .At(0.45f, ("Jaw.p", 0.72f)).At(0.52f, ("Z", 0.34f), ("Y", -0.10f), ("Pitch", 0.04f), ("Neck.p", 0.16f), ("Head.p", -0.28f), ("Jaw.p", 0.70f)).At(0.60f, ("Jaw.p", -0.05f), ("Head.p", -0.10f))
            .At(1.08f, ("Z", 0.20f), ("Y", -0.10f), ("Neck.p", 0.06f), ("Jaw.p", -0.04f)).Step("armL", 1.12f, 1.36f, 0, 0, 0.12f).Home(1.6f),
            (t, s) => { float on = Within(t, 0.60f, 1.14f, 0.10f); s["Neck.y"] += MathF.Sin((t - 0.6f) * 24) * 0.24f * on; s["Head.r"] += MathF.Sin((t - 0.64f) * 24) * 0.30f * on; s["Chest.r"] += MathF.Sin((t - 0.68f) * 24) * 0.05f * on; })),
        // Rears up and comes down with everything it weighs.
        ("Attack3", () => Once("Attack3", 2.2f, 1.02f, Rear(new Score(this), 0.22f, 0.72f).At(0.86f, ("Pitch", -0.92f), ("Jaw.p", 0.55f), ("arm*.Y", 1.02f), ("arm*.Z", 0.42f)).At(1.02f, Dropped)
            .At(1.10f, ("Y", -0.19f), ("Z", 0.18f), ("Pitch", 0.10f), ("Chest.p", 0.08f), ("Neck.p", 0.16f), ("Head.p", -0.15f), ("Jaw.p", 0.40f)).At(1.40f, ("Y", -0.14f), ("Z", 0.18f), ("Pitch", 0.05f), ("Jaw.p", 0.10f), ("arm*.Z", 0.32f), ("arm*.Y", 0))
            .At(1.58f, ("armL.Y", 0.12f), ("armL.Z", 0.16f)).At(1.74f, ("armL.Y", 0), ("armL.Z", 0), ("armR.Y", 0), ("armR.Z", 0.32f)).At(1.90f, ("armR.Y", 0.12f), ("armR.Z", 0.16f)).At(2.05f, ("armR.Y", 0), ("armR.Z", 0)).Home(2.2f))),
        // The game carries it over the distance.
        ("Leap", () => Once("Leap", 1.8f, 0.88f, new Score(this)
            .At(0.36f, [("Y", -0.20f), ("Z", -0.22f), ("Pitch", 0.02f), ("Neck.p", 0.08f), .. Four4(0, 0)]).At(0.52f, [("Y", 0.06f), ("Z", 0.20f), ("Pitch", -0.26f), ("Jaw.p", 0.3f), .. Four4(0, 0), .. Placed])
            .At(0.72f, [("Y", 0.34f), ("Z", 0.20f), ("Pitch", -0.10f), ("Neck.p", 0.05f), ("Head.p", -0.15f), ("Jaw.p", 0.65f), ("arm*.Free", 1), ("leg*.Free", 1), ("leg*.Y", 0.08f), ("arm*.Z", 0.46f), ("arm*.Y", 0.22f), ("arm*.p", -0.7f), ("leg*.Z", -0.34f), ("leg*.p", 0.7f)])
            .At(0.90f, [("Y", 0), ("Z", 0.12f), ("Pitch", 0.08f), ("Jaw.p", 0.1f), ("arm*.Free", 0), ("arm*.Y", 0), ("arm*.Z", 0.28f), ("arm*.p", 0), ("leg*.Free", 0.5f), ("leg*.Y", 0.10f), ("leg*.Z", -0.10f), ("leg*.p", 0.3f)])
            .At(1.04f, [("Y", -0.19f), ("Z", 0.12f), ("Neck.p", 0.12f), ("leg*.Free", 0), ("leg*.Y", 0), ("leg*.Z", 0), ("leg*.p", 0)]).At(1.28f, ("arm*.Z", 0.28f), ("arm*.Y", 0), ("Y", -0.12f)).At(1.42f, ("armL.Z", 0.12f), ("armL.Y", 0.11f), ("armR.Z", 0.28f), ("armR.Y", 0)).At(1.56f, ("armL.Z", 0), ("armL.Y", 0), ("armR.Z", 0.12f), ("armR.Y", 0.11f)).At(1.68f, ("armR.Z", 0), ("armR.Y", 0)).Home(1.8f))),
        // Up on its hind legs to look around, there for as long as the game wants, and down again.
        ("RearUp", () => Once("RearUp", 1.1f, null, Rear(new Score(this), 0.25f, 0.90f).At(1.1f, Reared))),
        ("Standing", () => Stay("Standing", 4.2f, (t, s) =>
        {
            foreach (var (n, v) in Reared) s.Add(n, v);
            float air = MathF.Sin(t * MathF.Tau);
            s["Chest.p"] -= 0.025f * air; s["Jaw.p"] += 0.03f * air; s["Neck.y"] += 0.26f * MathF.Sin(t * MathF.Tau + 0.6f); s["Head.y"] += 0.14f * MathF.Sin(t * MathF.Tau + 0.3f); s["X"] += 0.025f * MathF.Sin(t * MathF.Tau + 1); s["armL.Y"] += 0.03f * air; s["armR.Y"] += 0.03f * MathF.Sin(t * MathF.Tau + 0.7f); Pluck(t, s, 0.25f);
        })),
        ("StandingAttack", () => Once("StandingAttack", 1.3f, 0.48f, new Score(this).At(0, Reared)
            .At(0.30f, ("Chest.y", -0.30f), ("Yaw", -0.08f), ("Jaw.p", 0.25f), ("armR.X", -0.30f), ("armR.Y", 1.15f), ("armR.Z", 0.05f), ("armR.p", -1.1f), ("Neck.y", 0.2f))
            .At(0.48f, ("Chest.y", 0.10f), ("Pitch", -0.80f), ("Jaw.p", 0.45f), ("armR.X", 0.10f), ("armR.Y", 0.92f), ("armR.Z", 0.70f), ("armR.p", -0.9f), ("Neck.y", 0))
            .At(0.62f, ("Chest.y", 0.30f), ("Yaw", 0.08f), ("Pitch", -0.78f), ("armR.X", 0.42f), ("armR.Y", 0.42f), ("armR.Z", 0.58f), ("armR.p", -0.4f)).At(1.3f, [.. Reared, ("Chest.y", 0), ("Yaw", 0), ("Neck.y", 0)]))),
        ("Drop", () => Once("Drop", 1.35f, 0.38f, new Score(this).At(0, Reared).At(0.38f, Dropped).At(0.54f, ("Y", -0.16f), ("Pitch", 0.05f), ("Neck.p", 0.12f), ("Jaw.p", 0.05f)).At(0.68f, Under).At(0.86f, HalfBack).At(1.04f, AllBack).At(1.20f, ("armR.Y", 0), ("armR.Z", 0)).Home(1.35f))),
        ("Eat", () => Stay("Eat", 2.4f, (t, s) =>
        {
            // One paw on it, and pulls.
            float pull = 0.5f - 0.5f * Wave(t * 2);
            s["Y"] -= 0.12f; s["Pitch"] += 0.10f; s["Chest.p"] += 0.12f; s["Neck.p"] += (0.52f - 0.24f * pull) * _stride * _stride; s["Head.p"] += 0.22f - 0.30f * pull; s["Head.r"] += 0.22f * Wave(t); s["Neck.y"] += 0.10f * Wave(t); s["Jaw.p"] += 0.05f + 0.20f * MathF.Max(0, Wave(t * 4 + 0.3f)); s["armR.Z"] += 0.16f; Pluck(t, s, 0.5f);
        })),
        // Digs with both front paws, in turn.
        ("Dig", () => Stay("Dig", 1.1f, (t, s) =>
        {
            s["Y"] -= 0.10f; s["Pitch"] += 0.08f; s["Chest.p"] += 0.08f; s["Neck.p"] += 0.24f; s["Head.p"] += 0.12f; s["Neck.y"] += 0.10f * Wave(t); s["Chest.r"] += 0.07f * Wave(t); s["Jaw.p"] += 0.10f;
            foreach (var (arm, off) in new[] { ("armL", 0f), ("armR", 0.5f) })
            {
                float u = Part(t + off), reach = u < 0.5f ? Geo.Smooth(0, 0.5f, u) : 1 - Geo.Smooth(0.5f, 1, u);
                s[arm + ".Free"] = 0.02f; s[arm + ".Z"] += 0.06f + 0.30f * reach; s[arm + ".Y"] += 0.02f + (u < 0.5f ? 0.22f * MathF.Sin(u * MathF.Tau) : 0); s[arm + ".p"] += u < 0.5f ? -0.4f * MathF.Sin(u * MathF.Tau) : 0.5f * MathF.Sin((u - 0.5f) * MathF.Tau);
            }
        })),
        ("Hit", () => Once("Hit", 0.9f, null, new Score(this).At(0.09f, ("Z", -0.10f), ("Neck.p", 0.22f), ("Head.p", 0.20f), ("Jaw.p", 0.30f), ("Y", -0.02f)).At(0.24f, ("Z", -0.13f), ("Pitch", 0.02f), ("Neck.p", -0.12f), ("Head.p", -0.08f), ("Jaw.p", 0.05f), ("Y", -0.09f)).Home(0.9f))),
        ("HitBack", () => Once("HitBack", 0.9f, null, new Score(this).At(0.09f, ("Z", 0.10f), ("Pitch", 0.05f), ("Y", -0.04f), ("Neck.p", -0.25f), ("Jaw.p", 0.35f)).At(0.24f, ("Z", 0.12f), ("Neck.p", -0.05f), ("Head.p", 0.06f), ("Jaw.p", 0.25f), ("Y", -0.10f)).Home(0.9f))),
        ("HitLeft", () => SideM("HitLeft", 1)), ("HitRight", () => SideM("HitRight", -1)),
        ("Stagger", () => Once("Stagger", 2.0f, null, new Score(this)
            .At(0.16f, ("Z", -0.15f), ("Pitch", -0.05f), ("Neck.p", -0.25f), ("Jaw.p", 0.45f), ("Chest.y", -0.10f)).Step("armR", 0.14f, 0.40f, -0.08f, -0.24f, 0.14f).Step("legL", 0.24f, 0.46f, 0.08f, -0.16f, 0.10f)
            .At(0.52f, ("Z", -0.17f), ("X", -0.08f), ("Y", -0.16f), ("Neck.p", 0.20f), ("Neck.y", 0.25f), ("Chest.r", 0.10f), ("Chest.y", 0.14f), ("Jaw.p", 0.10f))
            .At(0.95f, ("X", 0.08f), ("Y", -0.17f), ("Chest.r", -0.10f), ("Chest.y", -0.12f), ("Neck.y", -0.28f), ("Head.r", 0.15f), ("Jaw.p", 0.20f)).Step("legL", 1.10f, 1.34f, 0, 0, 0.09f).Step("armR", 1.30f, 1.60f, 0, 0, 0.11f)
            .At(1.40f, ("X", 0), ("Y", -0.07f), ("Chest.r", 0), ("Chest.y", 0), ("Neck.y", 0.08f), ("Z", -0.05f)).Home(2.0f))),
        ("Jump", () => Once("Jump", 0.72f, 0.42f, new Score(this).At(0.28f, [("Y", -0.22f), ("Pitch", 0.02f), ("Neck.p", 0.08f), .. Four4(0, 0)]).At(0.44f, [("Y", 0.08f), ("Pitch", -0.12f), .. Four4(0, 0), .. Placed]).At(0.72f, [.. AirM, ("Y", 0.06f), ("Pitch", 0), ("Neck.p", 0)]))),
        ("Fall", () => Make("Fall", true, 0.9f, default, null, t =>
        {
            var s = _ready.Copy();
            foreach (var (n, v) in AirM) s.Add(n, v);
            s["Y"] += 0.06f; s["Pitch"] += 0.03f * Wave(t); s["Jaw.p"] += 0.15f;
            for (int i = 0; i < 4; i++) { s[_rig.Legs[i] + ".Z"] += 0.08f * Wave(t + i * 0.25f); s[_rig.Legs[i] + ".Y"] += 0.05f * Wave(t + i * 0.25f + 0.25f); }
            return s;
        }, (_, _) => [], false, new(0, -5, 0))),
        ("Land", () => Once("Land", 1.1f, 0.08f, new Score(this).At(0, [.. AirM, ("Y", 0.06f), ("Jaw.p", 0.15f)]).At(0.09f, [.. Four4(0, 0), .. Placed, ("Y", 0)]).At(0.26f, ("Y", -0.26f), ("Pitch", 0.03f), ("Neck.p", 0.20f), ("Head.p", 0.06f), ("Jaw.p", 0.25f)).At(0.55f, ("Y", -0.10f), ("Pitch", 0), ("Neck.p", 0.05f)).Home(1.1f))),
        ("LieDown", () => Once("LieDown", 2.6f, null, new Score(this).At(0.7f, ("Y", -0.18f), ("Pitch", 0.05f), ("Neck.p", 0.10f), ("arm*.Free", 0.02f), ("leg*.Free", 0.02f), ("arm*.Z", 0), ("arm*.X", 0), ("leg*.Z", 0), ("leg*.X", 0)).At(1.6f, [.. LaidM.Where(l => l.Item1 is not ("Y" or "Neck.p" or "Neck.y")), ("Y", -0.40f), ("Neck.p", 0.05f)]).At(2.6f, LaidM))),
        ("Sleep", () => Stay("Sleep", 5.0f, (t, s) => { foreach (var (n, v) in LaidM) s.Add(n, v); float air = 0.5f - 0.5f * Wave(t); s["Y"] += 0.015f * air; s["Chest.p"] -= 0.025f * air; s["Neck.p"] += 0.02f * air; s["Jaw.p"] += 0.05f * air; Pluck(t, s, 0.3f); }, true)),
        ("WakeUp", () => Once("WakeUp", 2.1f, null, new Score(this).At(0, LaidM).At(0.40f, ("Neck.p", -0.15f), ("Neck.y", 0), ("Head.r", 0), ("Jaw.p", 0.30f)).At(0.95f, ("Y", -0.32f), ("Pitch", -0.04f), ("Jaw.p", 0.05f)).At(1.05f, [.. LaidM.Where(l => l.Item1.Contains("arm") || l.Item1.Contains("leg"))]).Step("armL", 1.08f, 1.28f, 0, 0, 0.09f, 0.10f, 0.14f).Step("legR", 1.18f, 1.38f, 0, 0, 0.09f, 0.12f, 0.16f).Step("armR", 1.34f, 1.54f, 0, 0, 0.09f, 0.10f, 0.14f).Step("legL", 1.44f, 1.64f, 0, 0, 0.09f, 0.12f, 0.16f).At(1.70f, ("Y", -0.05f), ("arm*.Free", 0), ("leg*.Free", 0)).Home(2.1f))),
        // The front legs give way first. It tries to get up once.
        ("Death", () => Once("Death", 3.2f, null, new Score(this)
            .At(0.24f, ("Pitch", -0.06f), ("Neck.p", -0.30f), ("Head.p", -0.15f), ("Jaw.p", 0.65f), ("Limp", 0)).At(0.60f, [("Y", -0.12f), ("Pitch", 0.08f), ("Neck.p", 0.10f), ("Jaw.p", 0.30f), ("arm*.Free", 0.02f), ("leg*.Free", 0.02f), ("arm*.X", 0), ("arm*.Z", 0), ("leg*.X", 0), ("leg*.Z", 0), ("leg*.p", 0), ("arm*.p", 0)])
            .At(0.95f, ("Y", -0.19f), ("Pitch", 0.32f), ("Neck.p", -0.10f), ("arm*.X", 0.14f), ("arm*.Z", 0.18f), ("arm*.p", 0.05f), ("Jaw.p", 0.15f)).At(1.35f, ("Y", -0.20f), ("Pitch", 0.22f), ("Neck.p", -0.25f), ("Neck.y", 0.15f), ("Jaw.p", 0.35f), ("Limp", 0.2f))
            .At(1.80f, ("Y", -0.50f), ("Pitch", 0.16f), ("Roll", 0.10f), ("Neck.p", 0), ("Neck.y", 0.20f), ("Head.r", 0.2f), ("arm*.X", 0.24f), ("arm*.Z", 0.16f), ("leg*.X", 0.18f), ("leg*.Z", 0.10f), ("Jaw.p", 0.20f), ("Limp", 0.7f)).At(2.0f, ("Y", -0.49f), ("Jaw.p", 0.30f)).At(2.25f, ("Y", -0.57f), ("Neck.p", 0.40f), ("Head.p", 0.06f), ("Limp", 1), ("Pitch", -0.06f), ("Roll", 0.24f), ("Chest.p", 0.08f)).At(3.1f, ("Jaw.p", 0.16f), ("Neck.p", 0.46f)))),
        // Over on its side like a tree.
        ("Death2", () => Once("Death2", 3.0f, null, new Score(this)
            .At(0.20f, [("Chest.y", -0.14f), ("Neck.y", 0.3f), ("Jaw.p", 0.6f), ("Roll", 0.06f), ("Limp", 0), .. Four4(0, 0), .. Placed]).At(0.70f, [("Roll", -0.40f), ("X", 0.22f), ("Y", -0.05f), ("armR.Free", 0.6f), ("legR.Free", 0.6f), ("armR.Y", 0.10f), ("legR.Y", 0.06f)])
            .At(1.10f, [("Roll", -1.42f), ("X", 0.55f), ("Y", -0.55f), ("Chest.y", 0), ("Neck.y", 0), ("Neck.r", 0.15f), .. Four4(1, 0.05f), ("Limp", 0.7f)]).At(1.24f, ("Roll", -1.30f), ("Neck.r", -0.20f)).At(1.40f, ("Roll", -1.40f), ("Limp", 1), ("Jaw.p", 0.25f), ("Neck.r", -0.10f))
            .At(1.7f, ("arm*.Z", 0.10f), ("leg*.Z", 0), ("armR.Y", 0.10f), ("legR.Y", 0.08f)).At(2.6f, ("arm*.Z", 0.05f), ("arm*.p", 0.5f), ("leg*.p", 0.4f), ("leg*.Z", 0.10f), ("Jaw.p", 0.14f), ("Neck.p", 0.12f)))),
    ];

    /// <summary>On its hind legs with hanging paws.</summary>
    private static readonly (string, float)[] Reared = [("Y", 0.13f), ("Z", 0.02f), ("Pitch", -0.92f), ("Spine.p", -0.10f), ("Chest.p", 0.06f), ("Neck.p", 0.42f), ("Head.p", 0.42f), ("Jaw.p", 0.06f), ("arm*.Free", 0), ("arm*.X", 0.02f), ("arm*.Y", 0.86f), ("arm*.Z", 0.08f), ("arm*.p", 0.25f), ("arm*.y", 0), ("leg*.Y", 0), ("leg*.X", 0), ("leg*.Z", 0)],
        // One front paw after the other comes back under the body.
        Under = [("arm*.Y", 0), ("arm*.Z", 0.32f)], HalfBack = [("armL.Y", 0.12f), ("armL.Z", 0.16f)], AllBack = [("armL.Y", 0), ("armL.Z", 0), ("armR.Y", 0.12f), ("armR.Z", 0.16f)],
        /// <summary>The moment the front paws hit the ground again.</summary>
        Dropped = [("Y", -0.06f), ("Z", 0.12f), ("Pitch", -0.04f), ("Spine.p", 0), ("Chest.p", 0), ("Neck.p", 0.02f), ("Head.p", -0.05f), ("Jaw.p", 0.35f), ("arm*.X", 0), ("arm*.Y", 0), ("arm*.Z", 0.32f), ("arm*.p", 0), ("arm*.y", 0)],
        AirM = [.. Four4(1, 0.06f), ("arm*.X", 0.06f), ("arm*.Z", 0.10f), ("arm*.p", 0.2f), ("leg*.Z", -0.10f), ("leg*.p", 0.5f)],
        /// <summary>On its belly, front paws ahead, head on the ground beside them.</summary>
        LaidM = [("Y", -0.52f), ("Z", 0), ("Pitch", -0.05f), ("Chest.p", 0.06f), ("Neck.p", 0.40f), ("Neck.y", 0.18f), ("Head.p", -0.04f), ("Head.r", 0.14f), ("Jaw.p", -0.04f), ("arm*.Free", 0.02f), ("arm*.X", 0.10f), ("arm*.Z", 0.14f), ("arm*.p", 0), ("leg*.Free", 0.02f), ("leg*.X", 0.12f), ("leg*.Z", 0.16f), ("leg*.p", 0)];

    /// <summary>Crouches and goes up on its hind legs.</summary>
    private static Score Rear(Score s, float from, float to) => s
        .At(from, ("Y", -0.14f), ("Z", -0.05f), ("Pitch", 0.03f), ("Neck.p", 0.08f), ("Jaw.p", 0), ("arm*.X", 0), ("arm*.Y", 0), ("arm*.Z", 0), ("arm*.p", 0), ("arm*.Free", 0), ("Spine.p", 0), ("Chest.p", 0), ("Head.p", 0)).At(to, Reared);

    /// <summary>The little arm feels around, sometimes it twitches.</summary>
    private static void Pluck(float t, Stance s, float size)
    {
        // Where somebody has bolted an engine there is no arm any more.
        if (!s.Has("Vestige1.p")) return;
        s["Vestige1.p"] += size * 0.5f * MathF.Sin(t * MathF.Tau * 2); s["Vestige2.p"] += size * 0.7f * MathF.Sin(t * MathF.Tau * 2 + 1.2f); s["Vestige3.p"] += size * MathF.Sin(t * MathF.Tau * 4 + 2); s["Vestige1.y"] += size * 0.4f * MathF.Sin(t * MathF.Tau + 0.5f);
    }

    /// <summary>Breath of something heavy, with an open mouth.</summary>
    private static void Heave(float t, Stance s)
    {
        float air = MathF.Sin(t * MathF.Tau);
        s["Y"] += 0.010f * air - 0.01f; s["Chest.p"] -= 0.018f * air; s["Neck.p"] += 0.020f * air + 0.02f; s["Head.p"] += 0.02f * MathF.Sin(t * MathF.Tau - 0.7f); s["Jaw.p"] += 0.05f + 0.04f * MathF.Sin(t * MathF.Tau - 0.5f); s["X"] += 0.012f * MathF.Sin(t * MathF.Tau + 1.2f); s["Tail.y"] += 0.15f * MathF.Sin(t * MathF.Tau * 2);
        Pluck(t, s, 0.22f);
    }

    /// <summary>The shoulders roll over the paw that stands, the head nods and swings against them.</summary>
    private static void Lumber(float t, Stance s, float big)
    {
        float left = Wave(t - 0.33f), ahead = Wave(t - 0.05f);
        s["X"] += 0.045f * left * big; s["Chest.r"] += 0.075f * left * big; s["Roll"] -= 0.05f * Wave(t - 0.10f) * big; s["Yaw"] -= 0.05f * ahead * big; s["Chest.y"] += 0.10f * ahead * big; s["Neck.y"] -= 0.08f * ahead * big; s["Neck.r"] -= 0.05f * left * big;
        s["Y"] += 0.014f * Wave(2 * t - 0.66f) * big; s["Neck.p"] += (0.05f + 0.05f * Wave(2 * t - 0.10f)) * big; s["Head.p"] += 0.03f * Wave(2 * t - 0.25f) * big; s["Jaw.p"] += 0.05f + 0.03f * Wave(2 * t - 0.2f); s["Tail.y"] += 0.2f * Wave(t);
    }

    private static Gait Amble(float cycle, float stand, float step, float lift) => new(cycle, stand, step, lift, [0, 0.5f, 0.75f, 0.25f], (t, s) => { Lumber(t, s, 1); s["Y"] -= 0.03f; }) { Tip = 0.45f };

    /// <summary>A gallop: the back folds when the hind legs come forward and stretches when they push.</summary>
    private static Gait Bound(float cycle, float stand, float step, float lift, float buck) => new(cycle, stand, step, lift, [0.48f, 0.59f, 0, 0.10f], (t, s) =>
    {
        float fold = Wave(t + 0.02f), front = Wave(t - 0.53f - stand / 2);
        s["Pitch"] += -0.02f + front * buck; s["Spine.p"] += 0.10f * fold; s["Chest.p"] += 0.07f * fold - 0.05f * front; s["Neck.p"] -= 0.06f * fold + buck * 0.7f * front - 0.04f; s["Head.p"] -= 0.05f * front; s["Y"] += -0.07f + 0.045f * Wave(2 * t - 0.1f); s["Z"] += 0.05f * Wave(t - 0.2f);
        s["Chest.r"] += 0.04f * Wave(t - 0.7f); s["Jaw.p"] += 0.16f - 0.10f * front; s["Tail.p"] -= 0.4f;
    }) { Tip = 0.75f };

    private Clip SideM(string name, float side) => Once(name, 0.9f, null, new Score(this)
        .At(0.09f, ("X", -0.09f * side), ("Chest.r", 0.08f * side), ("Neck.y", 0.28f * side), ("Head.r", 0.15f * side), ("Jaw.p", 0.35f), ("Y", -0.02f)).At(0.24f, ("X", -0.11f * side), ("Chest.r", -0.03f * side), ("Neck.y", -0.16f * side), ("Head.r", 0), ("Jaw.p", 0.08f), ("Y", -0.09f)).Home(0.9f));
}

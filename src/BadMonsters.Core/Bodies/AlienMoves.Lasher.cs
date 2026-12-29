using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// On two legs when it has time, on all fours when it has none. The tail balances it, and is its longest arm.
/// Its hands are legs that are carried most of the time: arm.Free is 1 in the pose it waits in.
/// </summary>
internal sealed partial class AlienMoves
{
    private const float No = float.NaN;
    /// <summary>What the poses below are made for: length of a leg, height of an ankle and of a carried hand.</summary>
    private const float LasherLeg = 1.2033f, LasherAnkle = 0.44f, LasherHand = 1.385f;

    /// <summary>Makes a pose fit longer and shorter limbs, so that a low body stays above the ground and hands reach it. The lower jaw goes with the mandibles.</summary>
    private void FitLasher(Stance s)
    {
        s["Jaw.p"] += s["Mouth.Open"] * 0.75f;
        if (s["Y"] < 0) s["Y"] *= _rig.Reach("legL") / LasherLeg;
        foreach (string side in (string[])["L", "R"])
        {
            string leg = "leg" + side + ".Y", arm = "arm" + side;
            if (s[leg] < 0) s[leg] *= _rig.FootAt("leg" + side).Y / LasherAnkle;
            s[arm + ".Y"] += (LasherHand - _rig.FootAt(arm).Y) * (1 - Math.Clamp(s[arm + ".Free"], 0, 1));
        }
    }

    private (string, Func<Clip>)[] LasherMoves() =>
    [
        ("Idle", () => Stay("Idle", 3.6f, Poised)),
        ("Idle2", () => Stay("Idle2", 5.6f, (t, s) =>
        {
            // The head goes first, then stops dead, like a bird's.
            Poised(t * 2, s);
            float look = Within(t, 0.05f, 0.45f, 0.05f) - Within(t, 0.52f, 0.92f, 0.05f), slow = Within(t, 0.08f, 0.48f, 0.12f) - Within(t, 0.55f, 0.95f, 0.12f);
            s["Neck.y"] += look * 0.35f; s["Head.y"] += look * 0.40f; s["Head.r"] += look * 0.25f; s["Chest.y"] += slow * 0.18f; s["Yaw"] += slow * 0.08f; s["tail.y"] -= slow * 0.05f; s["Mouth.Open"] += 0.12f * Within(t, 0.20f, 0.40f, 0.06f);
        })),
        // Brings the tail round over its shoulder and looks at the blades, one after the other.
        ("Idle3", () => Stay("Idle3", 6.0f, (t, s) =>
        {
            Poised(t * 2, s);
            float on = Within(t, 0.06f, 0.90f, 0.20f);
            s["tail.y"] += 0.30f * on; s["tail.p"] += 0.055f * on; s["Fork.Open"] += (0.15f + 0.30f * MathF.Max(0, Wave(t * 5))) * on; s["Neck.y"] += 0.40f * on; s["Head.y"] += 0.45f * on; s["Head.p"] += 0.15f * on; s["Head.r"] += 0.25f * Wave(t * 2.5f) * on;
            s["armL.Y"] += 0.12f * on; s["armL.Z"] += 0.08f * on; s["Chest.y"] += 0.15f * on;
        })),
        ("Walk", () => Go("Walk", Pace(1.05f, 0.60f, 0.76f, 0.16f))),
        ("Run", () => Go("Run", new(0.56f, 0.34f, 1.02f, 0.26f, [No, No, 0, 0.5f], (t, s) =>
        {
            Tread(t, s, 0.7f); Trail(s, 1);
            s["Y"] += -0.12f + 0.035f * Wave(2 * t - 0.50f); s["Pitch"] += 0.42f + 0.03f * Wave(2 * t); s["Neck.p"] -= 0.12f; s["Neck2.p"] -= 0.14f; s["Head.p"] -= 0.12f; s["tail.p"] -= 0.03f; s["Mouth.Open"] += 0.15f;
        }) { Tip = 0.8f })),
        ("Sprint", () => Go("Sprint", new(0.46f, 0.29f, 0.95f, 0.17f, [0.52f, 0.63f, 0, 0.10f], (t, s) =>
        {
            Prone(s, 0.37f, 0.04f); s["Pitch"] += 0.14f;
            // Folds up when the hind legs come forward, and stretches when they push.
            float fold = Wave(t + 0.03f), front = Wave(t - 0.72f);
            s["Pitch"] += 0.05f * front; s["Spine.p"] += 0.08f + 0.17f * fold; s["Chest.p"] += 0.03f + 0.09f * fold; s["Neck.p"] -= 0.08f + 0.14f * fold + 0.04f * front; s["Y"] += 0.05f * Wave(2 * t - 0.35f); s["Z"] += 0.05f * fold;
            s["tail.p"] -= 0.030f * fold; s["Mouth.Open"] += 0.22f; s["Roll"] += 0.03f * Wave(t + 0.2f);
        }) { Tip = 0.8f })),
        ("Sneak", () => Go("Sneak", new(1.9f, 0.70f, 0.56f, 0.13f, [0.25f, 0.75f, 0, 0.5f], (t, s) =>
        {
            Prone(s, 0.50f, 0.08f); s["Pitch"] += 0.06f;
            float left = Wave(t - 0.35f);
            s["Y"] -= 0.04f; s["X"] += 0.03f * left; s["Hips.y"] += 0.10f * Wave(t); s["Chest.y"] -= 0.14f * Wave(t); s["Chest.r"] += 0.06f * left; s["Neck.y"] += 0.06f * Wave(t); s["Neck.p"] += 0.10f; s["Head.p"] -= 0.05f;
            Snake(t, s, 0.10f); s["tail.p"] += 0.030f; s["Fork.Open"] += 0.08f + 0.06f * Wave(2 * t);
        }) { Tip = 0.4f })),
        ("WalkBack", () => Go("WalkBack", Pace(1.15f, 0.62f, 0.58f, 0.15f) with { Heading = 180, Tip = -0.15f })),
        ("WalkLeft", () => Go("WalkLeft", Pace(0.95f, 0.60f, 0.40f, 0.14f) with { Heading = 90 })),
        ("WalkRight", () => Go("WalkRight", Pace(0.95f, 0.60f, 0.40f, 0.14f) with { Heading = -90, Lands = [No, No, 0.5f, 0] })),
        ("TurnLeft", () => Turning("TurnLeft", 1, 0.95f, 0.62f, 0.55f, 0.13f, [No, No, 0, 0.5f], (t, s) => { Tread(t, s, 0.5f); s["Neck.y"] += 0.22f; s["Head.y"] += 0.16f; s["Chest.y"] += 0.12f; s["tail.y"] += 0.05f; s["Y"] -= 0.03f; })),
        ("TurnRight", () => Turning("TurnRight", -1, 0.95f, 0.62f, 0.55f, 0.13f, [No, No, 0.5f, 0], (t, s) => { Tread(t + 0.5f, s, 0.5f); s["Neck.y"] -= 0.22f; s["Head.y"] -= 0.16f; s["Chest.y"] -= 0.12f; s["tail.y"] -= 0.05f; s["Y"] -= 0.03f; })),
        ("Notice", () => Once("Notice", 1.5f, null, new Score(this)
            .At(0.12f, ("Y", 0.03f), ("Neck.p", -0.25f), ("Head.p", 0.20f), ("Head.y", 0.10f), ("arm*.Y", 0.06f)).At(0.40f, ("Y", 0.05f), ("Pitch", -0.10f), ("Neck.p", -0.28f), ("Head.p", 0.24f), ("Head.r", 0.30f), ("tail.p", 0.04f), ("Fork.Open", 0.35f))
            .At(0.78f, ("Head.r", 0.30f)).At(0.90f, ("Head.r", -0.22f), ("Mouth.Open", 0.15f), ("Y", -0.05f), ("Pitch", 0.08f), ("Neck.p", -0.15f), ("Claws*.Open", 0.2f)).Home(1.5f))),
        ("Roar", () => Once("Roar", 2.6f, 0.62f, new Score(this)
            .At(0.42f, ("Y", -0.16f), ("Pitch", 0.22f), ("Chest.p", 0.15f), ("Neck.p", 0.20f), ("Head.p", 0.25f), ("Mouth.Open", -0.03f), ("arm*.X", -0.06f), ("arm*.Z", -0.10f), ("tail.p", -0.03f))
            .At(0.70f, ("Y", 0.04f), ("Pitch", -0.14f), ("Chest.p", -0.20f), ("Neck.p", -0.06f), ("Head.p", -0.18f), ("Mouth.Open", 0.75f), ("arm*.X", 0.34f), ("arm*.Y", 0.10f), ("arm*.Z", -0.20f), ("arm*.r", 0.4f), ("Claws*.Open", 0.45f), ("tail.p", 0.11f), ("Fork.Open", 0.7f))
            .At(1.95f, ("Y", 0.02f), ("Pitch", -0.08f), ("Chest.p", -0.14f), ("Neck.p", -0.02f), ("Head.p", -0.14f), ("Mouth.Open", 0.68f), ("arm*.X", 0.30f), ("arm*.Y", 0.08f), ("arm*.Z", -0.18f), ("arm*.r", 0.4f), ("Claws*.Open", 0.40f), ("tail.p", 0.10f), ("Fork.Open", 0.65f)).Home(2.6f), (t, s) =>
            {
                float on = Within(t, 0.62f, 2.05f);
                s["Head.r"] += MathF.Sin(t * 37) * 0.05f * on; s["Neck.y"] += MathF.Sin(t * 5.5f) * 0.18f * on; s["Mouth.Open"] += MathF.Sin(t * 45) * 0.05f * on;
            })),
        // Low, wide, and the tail stands over it with open blades.
        ("Threaten", () => Once("Threaten", 3.0f, null, new Score(this)
            .At(0.45f, ("Y", -0.22f), ("Pitch", 0.30f), ("Neck.p", -0.22f), ("Head.p", -0.12f), ("arm*.X", 0.24f), ("arm*.Z", 0.02f), ("arm*.Y", -0.05f), ("Claws*.Open", 0.35f), ("tail.p", 0.20f), ("Fork.Open", 0.55f), ("Mouth.Open", 0.35f))
            .At(2.35f, ("Y", -0.22f), ("Pitch", 0.28f), ("Neck.p", -0.20f), ("Head.p", -0.12f), ("arm*.X", 0.24f), ("arm*.Z", 0.04f), ("arm*.Y", -0.05f), ("Claws*.Open", 0.35f), ("tail.p", 0.20f), ("Fork.Open", 0.55f), ("Mouth.Open", 0.35f)).Home(3.0f), (t, s) =>
            {
                float on = Within(t, 0.35f, 2.45f, 0.25f);
                s["X"] += 0.07f * MathF.Sin(t * 5) * on; s["Chest.y"] += 0.12f * MathF.Sin(t * 5 + 0.6f) * on; s["tail.y"] += 0.035f * MathF.Sin(t * 5 + 2) * on; s["Mouth.Open"] += 0.25f * MathF.Max(0, MathF.Sin(t * 14)) * on; s["Fork.Open"] += 0.25f * MathF.Sin(t * 10) * on;
            })),
        // Claws from the right, and again from the left.
        ("Attack", () => Once("Attack", 1.45f, 0.42f, new Score(this)
            .At(0.26f, ("Chest.y", -0.40f), ("Yaw", -0.12f), ("Z", -0.06f), ("Y", -0.05f), ("armR.X", -0.20f), ("armR.Y", 0.75f), ("armR.Z", -0.30f), ("armR.p", -0.9f), ("ClawsR.Open", 0.40f), ("Mouth.Open", 0.2f), ("Neck.y", 0.25f))
            .Step("legL", 0.20f, 0.40f, 0, 0.28f, 0.12f)
            .At(0.42f, ("Chest.y", 0.18f), ("Yaw", 0.05f), ("Z", 0.16f), ("Y", -0.12f), ("Pitch", 0.18f), ("armR.X", 0.22f), ("armR.Y", 0.42f), ("armR.Z", 0.42f), ("armR.p", -0.5f), ("Mouth.Open", 0.45f), ("Neck.y", 0), ("Neck.p", -0.15f))
            .At(0.54f, ("Chest.y", 0.42f), ("Yaw", 0.12f), ("armR.X", 0.55f), ("armR.Y", -0.10f), ("armR.Z", 0.12f), ("armR.p", 0.1f), ("armL.X", 0.20f), ("armL.Y", 0.72f), ("armL.Z", -0.30f), ("armL.p", -0.9f), ("ClawsL.Open", 0.40f), ("Neck.y", -0.25f))
            .At(0.72f, ("Chest.y", -0.15f), ("Z", 0.22f), ("Pitch", 0.20f), ("armL.X", -0.22f), ("armL.Y", 0.42f), ("armL.Z", 0.44f), ("armL.p", -0.5f), ("Neck.y", 0))
            .At(0.86f, ("Chest.y", -0.38f), ("armL.X", -0.50f), ("armL.Y", -0.10f), ("armL.Z", 0.12f), ("armL.p", 0.1f), ("Mouth.Open", 0.2f), ("Neck.y", 0.2f)).Step("legL", 1.02f, 1.25f, 0, 0, 0.08f).Home(1.45f))),
        // The neck shoots forward and the mandibles close.
        ("Attack2", () => Once("Attack2", 1.25f, 0.46f, new Score(this)
            .At(0.30f, ("Z", -0.16f), ("Y", -0.10f), ("Pitch", -0.10f), ("Chest.p", 0.10f), ("Neck.p", -0.45f), ("Neck2.p", 0.20f), ("Head.p", 0.30f), ("Mouth.Open", 0.30f), ("arm*.X", 0.12f), ("arm*.Z", -0.05f)).Step("legR", 0.22f, 0.42f, 0, 0.30f, 0.12f)
            .At(0.40f, ("Mouth.Open", 0.80f)).At(0.46f, ("Z", 0.34f), ("Y", -0.20f), ("Pitch", 0.42f), ("Chest.p", 0.12f), ("Neck.p", 0.16f), ("Neck2.p", -0.20f), ("Head.p", -0.42f), ("Mouth.Open", 0.78f), ("arm*.Z", 0.15f), ("tail.p", 0.05f)).At(0.52f, ("Mouth.Open", -0.10f))
            .At(0.80f, ("Z", 0.22f), ("Y", -0.14f), ("Pitch", 0.28f), ("Neck.p", 0), ("Head.p", -0.15f), ("Mouth.Open", -0.05f)).Step("legR", 0.86f, 1.06f, 0, 0, 0.08f).Home(1.25f),
            (t, s) => { float on = Within(t, 0.50f, 0.88f, 0.08f); s["Head.y"] += MathF.Sin((t - 0.5f) * 32) * 0.30f * on; s["Neck.y"] += MathF.Sin((t - 0.54f) * 32) * 0.14f * on; })),
        // The tail comes over the head like a scorpion's.
        ("Attack3", () => Once("Attack3", 1.9f, 0.86f, new Score(this)
            .At(0.55f, ("Y", -0.18f), ("Z", -0.08f), ("Pitch", 0.22f), ("Neck.p", -0.10f), ("Head.p", -0.12f), ("tail.p", 0.13f), ("Tail1.p", 0.30f), ("Fork.Open", 0.10f), ("arm*.X", 0.16f), ("arm*.Z", 0.05f))
            .At(0.70f, ("Fork.Open", 0.60f), ("tail.p", 0.13f), ("Tail1.p", 0.32f)).At(0.84f, ("Y", -0.42f), ("Z", 0.10f), ("Pitch", 1.00f), ("Neck.p", -0.05f), ("Neck2.p", -0.12f), ("Head.p", -0.42f), ("tail.p", 0.070f), ("Tail1.p", 0.62f), ("Tail2.p", 0.44f), ("Tail3.p", 0.20f), ("Tail4.p", 0.05f), ("arm*.X", 0.22f), ("arm*.Y", 0.25f), ("arm*.Z", -0.10f), ("Fork.Open", 0.55f)).At(0.92f, ("Fork.Open", -0.12f))
            .At(1.14f, ("Y", -0.38f), ("Z", 0.08f), ("Pitch", 0.92f), ("Neck2.p", -0.10f), ("Head.p", -0.38f), ("tail.p", 0.070f), ("Tail1.p", 0.60f), ("Tail2.p", 0.42f), ("Tail3.p", 0.20f), ("Tail4.p", 0.05f), ("Fork.Open", -0.12f)).At(1.45f, ("Y", -0.10f), ("Pitch", 0.18f), ("tail.p", 0.12f), ("Tail1.p", 0.15f), ("Tail2.p", 0), ("Tail3.p", 0), ("Tail4.p", 0)).Home(1.9f))),
        // Turns its back for a moment and the tail comes round at the height of somebody's knees.
        ("Sweep", () => Once("Sweep", 1.7f, 0.66f, new Score(this)
            .At(0.36f, ("Y", -0.14f), ("Yaw", 0.45f), ("Chest.y", 0.25f), ("Neck.y", -0.35f), ("Head.y", -0.25f), ("tail.y", 0.08f), ("tail.p", -0.01f), ("arm*.X", 0.10f))
            .At(0.62f, ("Y", -0.26f), ("Yaw", -0.75f), ("Pitch", 0.25f), ("Chest.y", -0.45f), ("Neck.y", 0.45f), ("Head.y", 0.40f), ("tail.y", -0.26f), ("tail.p", -0.015f), ("Fork.Open", 0.35f), ("Mouth.Open", 0.3f))
            .At(0.84f, ("Yaw", -0.80f), ("tail.y", -0.34f), ("Y", -0.24f), ("Pitch", 0.22f)).At(1.20f, ("Yaw", -0.25f), ("tail.y", -0.12f), ("Neck.y", 0.15f), ("Head.y", 0.1f), ("Chest.y", -0.1f), ("Fork.Open", 0)).Home(1.7f))),
        // Springs with all four claws ahead. The game carries it over the distance.
        ("Leap", () => Once("Leap", 1.7f, 0.80f, new Score(this)
            .At(0.32f, [("Y", -0.42f), ("Z", -0.12f), ("Pitch", 0.45f), ("Neck.p", -0.20f), ("Head.p", -0.15f), ("arm*.Z", -0.12f), ("tail.p", 0.04f), .. Legs2(0, 0)]).At(0.46f, [("Y", 0.14f), ("Z", 0.20f), ("Pitch", 0.35f), ("arm*.Z", 0.25f), ("arm*.Y", 0.30f), ("Mouth.Open", 0.5f), .. Legs2(0, 0), ("leg*.Z", 0), ("leg*.p", 0)])
            .At(0.64f, [("Y", 0.45f), ("Z", 0.15f), ("Pitch", 0.10f), ("arm*.X", 0.10f), ("arm*.Y", 0.42f), ("arm*.Z", 0.38f), ("arm*.p", -0.8f), ("Claws*.Open", 0.5f), ("Mouth.Open", 0.75f), ("tail.p", -0.04f), .. Legs2(1, 0.15f), ("leg*.Z", 0.10f), ("leg*.p", -0.3f)])
            .At(0.82f, [("Y", 0.02f), ("Z", 0.10f), ("Pitch", 0.35f), ("arm*.Y", 0), ("arm*.Z", 0.40f), ("arm*.X", -0.05f), ("arm*.p", 0), .. Legs2(0, 0), ("leg*.Z", 0), ("leg*.p", 0)]).At(1.00f, ("Y", -0.45f), ("Pitch", 0.62f), ("Neck.p", -0.2f), ("Head.p", -0.2f), ("arm*.Y", -0.20f), ("arm*.Z", 0.25f), ("Claws*.Open", 0), ("Mouth.Open", 0.1f), ("tail.p", 0.08f)).Home(1.7f))),
        ("Eat", () => Stay("Eat", 2.2f, (t, s) =>
        {
            // On its haunches over something, tearing.
            float pull = 0.5f - 0.5f * Wave(t * 2);
            s["Y"] -= 0.55f; s["Pitch"] += 0.70f; s["Z"] -= 0.05f; s["Chest.p"] += 0.10f - 0.12f * pull; s["Neck.p"] += 0.35f - 0.40f * pull; s["Neck2.p"] += 0.20f - 0.20f * pull; s["Head.p"] += 0.10f - 0.25f * pull; s["Head.r"] += 0.25f * Wave(t); s["Neck.y"] += 0.12f * Wave(t);
            s["Mouth.Open"] += 0.05f + 0.30f * MathF.Max(0, Wave(t * 4 + 0.3f)); s["tail.p"] += 0.02f; Snake(t, s, 0.06f);
            foreach (string a in (string[])["armL", "armR"]) Grip(s, a, 1, 0.22f, a == "armL" ? -0.14f : 0.14f);
        })),
        ("Crouch", () => Once("Crouch", 0.95f, null, new Score(this).At(0.30f, ("Y", -0.20f), ("Pitch", 0.40f), ("Neck.p", -0.10f), ("arm*.Y", -0.30f), ("arm*.Z", 0.20f), ("arm*.Free", 0)).At(0.80f, Reached).At(0.95f, Reached))),
        ("Crouching", () => Stay("Crouching", 3.2f, (t, s) => { foreach (var (n, v) in Low) s.Add(n, v); float air = MathF.Sin(t * MathF.Tau); s["Y"] += 0.012f * air; s["Chest.p"] -= 0.02f * air; s["Neck.y"] += 0.14f * MathF.Sin(t * MathF.Tau + 1); s["Head.r"] += 0.10f * MathF.Sin(t * MathF.Tau + 2); s["Fork.Open"] += 0.10f + 0.10f * Wave(t * 2); Snake(t, s, 0.07f); })),
        ("Rise", () => Once("Rise", 0.9f, null, new Score(this).At(0, Low).At(0.45f, ("Y", -0.18f), ("Pitch", 0.35f), ("Neck.p", -0.15f), ("arm*.Free", 0), ("arm*.Y", -0.15f), ("arm*.Z", 0.20f), ("arm*.p", 0)).Home(0.9f))),
        // Straight up a wall. The game lifts it.
        ("Climb", () => Scale4("Climb", 0.95f, 0.62f, 0.52f)),
        ("Hit", () => Once("Hit", 0.8f, null, new Score(this).At(0.08f, ("Z", -0.12f), ("Pitch", -0.14f), ("Chest.p", -0.14f), ("Neck.p", 0.30f), ("Head.p", 0.20f), ("Mouth.Open", 0.35f), ("arm*.Z", 0.10f)).At(0.24f, ("Z", -0.14f), ("Y", -0.12f), ("Pitch", 0.14f), ("Chest.p", 0.10f), ("Neck.p", -0.20f), ("Head.p", -0.15f), ("arm*.X", 0.08f)).Home(0.8f))),
        ("HitBack", () => Once("HitBack", 0.8f, null, new Score(this).At(0.08f, ("Z", 0.12f), ("Pitch", 0.16f), ("Chest.p", -0.18f), ("Neck.p", -0.35f), ("Head.p", -0.25f), ("Mouth.Open", 0.40f), ("tail.p", 0.06f)).At(0.24f, ("Z", 0.15f), ("Y", -0.13f), ("Pitch", 0.24f), ("Neck.p", 0.05f), ("Head.p", 0.05f)).Home(0.8f))),
        ("HitLeft", () => SideL("HitLeft", 1)), ("HitRight", () => SideL("HitRight", -1)),
        ("Stagger", () => Once("Stagger", 1.9f, null, new Score(this)
            .At(0.14f, ("Z", -0.18f), ("Pitch", -0.20f), ("Chest.p", -0.12f), ("Neck.p", 0.25f), ("Mouth.Open", 0.5f), ("arm*.X", 0.25f), ("arm*.Y", 0.10f)).Step("legR", 0.12f, 0.34f, -0.08f, -0.35f, 0.14f)
            .At(0.46f, ("Z", -0.22f), ("X", -0.08f), ("Y", -0.22f), ("Pitch", 0.25f), ("Roll", 0.10f), ("Chest.y", 0.25f), ("Neck.p", 0.10f), ("Neck.y", -0.3f), ("Mouth.Open", 0.1f), ("arm*.X", 0.10f), ("arm*.Y", -0.05f)).Step("legL", 0.55f, 0.78f, 0.12f, -0.20f, 0.12f)
            .At(0.90f, ("X", 0.08f), ("Y", -0.24f), ("Pitch", 0.30f), ("Roll", -0.10f), ("Chest.y", -0.20f), ("Neck.y", 0.35f), ("Head.r", 0.2f)).Step("legR", 1.05f, 1.27f, 0, 0, 0.10f).Step("legL", 1.32f, 1.54f, 0, 0, 0.08f).At(1.35f, ("X", 0), ("Z", -0.05f), ("Y", -0.10f), ("Pitch", 0.08f), ("Roll", 0)).Home(1.9f))),
        ("Jump", () => Once("Jump", 0.62f, 0.38f, new Score(this).At(0.24f, [("Y", -0.36f), ("Pitch", 0.34f), ("Neck.p", -0.15f), ("arm*.Z", -0.12f), .. Legs2(0, 0)]).At(0.39f, [("Y", 0.16f), ("Pitch", 0.05f), ("arm*.Y", 0.20f), .. Legs2(0, 0), ("leg*.Z", 0), ("leg*.p", 0)]).At(0.62f, [.. Aloft, ("Y", 0.08f)]))),
        ("Fall", () => Make("Fall", true, 0.8f, default, null, t =>
        {
            var s = _ready.Copy();
            foreach (var (n, v) in Aloft) s.Add(n, v);
            s["Y"] += 0.08f; s["Pitch"] += 0.03f * Wave(t); s["legL.Z"] += 0.08f * Wave(t); s["legR.Z"] -= 0.08f * Wave(t); s["armL.Y"] += 0.06f * Wave(t + 0.2f); s["armR.Y"] += 0.06f * Wave(t + 0.6f); Snake(t, s, 0.05f);
            return s;
        }, (_, _) => [], false, new(0, -4, 0))),
        ("Land", () => Once("Land", 0.95f, 0.07f, new Score(this).At(0, [.. Aloft, ("Y", 0.08f)]).At(0.08f, [.. Legs2(0, 0), ("leg*.X", 0), ("leg*.Z", 0), ("leg*.p", 0), ("Y", 0.02f)]).At(0.24f, ("Y", -0.48f), ("Pitch", 0.50f), ("Neck.p", -0.25f), ("Head.p", -0.15f), ("arm*.X", 0.12f), ("arm*.Y", -0.25f), ("arm*.Z", 0.20f), ("tail.p", 0.06f)).At(0.50f, ("Y", -0.20f), ("Pitch", 0.20f)).Home(0.95f))),
        ("LieDown", () => Once("LieDown", 2.0f, null, new Score(this).At(0.6f, Reached).At(1.3f, [.. Curled.Where(c => c.Item1 is not ("Y" or "tail.y")), ("tail.y", 0.12f), ("Y", -0.80f)]).At(2.0f, Curled))),
        ("Sleep", () => Stay("Sleep", 4.4f, (t, s) => { foreach (var (n, v) in Curled) s.Add(n, v); float air = 0.5f - 0.5f * Wave(t); s["Y"] += 0.015f * air; s["Chest.p"] -= 0.035f * air; s["Neck.p"] += 0.02f * air; }, true)),
        ("WakeUp", () => Once("WakeUp", 1.5f, null, new Score(this).At(0, Curled).At(0.25f, ("Neck.p", -0.25f), ("Neck.y", 0), ("Head.p", -0.1f), ("Head.y", 0.3f)).At(0.55f, ("Head.y", -0.3f)).At(0.85f, [.. Reached.Where(l => l.Item1 != "leg*.Free"), ("leg*.Free", 0.01f)]).Home(1.5f))),
        // The knees go, then the rest, and the tail falls last.
        ("Death", () => Once("Death", 2.3f, null, new Score(this)
            .At(0.18f, ("Pitch", -0.22f), ("Chest.p", -0.18f), ("Neck.p", -0.30f), ("Head.p", -0.25f), ("Mouth.Open", 0.8f), ("arm*.X", 0.30f), ("arm*.Y", 0.12f), ("Limp", 0), ("tail.p", 0.10f))
            .At(0.60f, ("Y", -0.45f), ("Pitch", 0.20f), ("Roll", 0.10f), ("Chest.p", 0.10f), ("Neck.p", 0.10f), ("Head.p", 0.10f), ("Mouth.Open", 0.3f), ("arm*.X", 0.10f), ("arm*.Y", -0.15f), ("Limp", 0.2f), ("tail.p", 0.05f), ("Tail1.p", 0), ("leg*.Free", 0.02f), ("leg*.X", 0), ("leg*.Y", 0), ("leg*.Z", 0), ("leg*.p", 0.2f))
            .At(0.82f, ("Y", -0.62f)).At(1.00f, ("Y", -0.92f), ("Z", 0.22f), ("Pitch", 0.62f), ("Roll", 0.12f), ("Spine.p", 0.30f), ("Chest.p", 0.20f), ("Neck.p", -0.50f), ("Neck2.p", -0.40f), ("Head.p", -0.24f), ("Head.r", 0.35f), ("arm*.Z", 0.10f), ("arm*.Y", 0.50f), ("arm*.X", 0.28f), ("arm*.p", -0.9f), ("leg*.Z", -0.84f), ("leg*.Y", -0.24f), ("leg*.X", 0.16f), ("leg*.p", 1.70f), ("Limp", 0.7f), ("Tail1.p", -0.3f))
            .At(1.12f, ("Y", -0.98f), ("Pitch", 0.60f)).At(1.28f, ("Y", -1.10f), ("Pitch", 0.62f), ("Limp", 1), ("Mouth.Open", 0.35f), ("Claws*.Open", 0.10f)).At(2.2f, ("Mouth.Open", 0.15f), ("Neck.y", 0.15f)))),
        // Thrown on its side, it curls up like a dead insect.
        ("Death2", () => Once("Death2", 2.9f, null, new Score(this)
            .At(0.16f, ("Chest.y", -0.25f), ("Roll", -0.10f), ("Neck.y", 0.35f), ("Mouth.Open", 0.7f), ("arm*.X", 0.20f), ("arm*.Y", 0.15f), ("Limp", 0), ("leg*.Free", 0), ("leg*.X", 0), ("leg*.Y", 0), ("leg*.Z", 0), ("leg*.p", 0))
            .At(0.55f, ("Roll", 0.55f), ("X", -0.35f), ("Y", -0.20f), ("legL.Free", 0.7f), ("legL.Y", 0.10f), ("legR.Free", 0.1f), ("Limp", 0.3f))
            .At(0.95f, ("Roll", 1.50f), ("X", -0.75f), ("Y", -1.05f), ("Chest.y", 0), ("Neck.y", 0.1f), ("leg*.Free", 1), ("legL.Y", 0.05f), ("legR.Y", 0.05f), ("Limp", 0.8f)).At(1.08f, ("Roll", 1.40f)).At(1.22f, ("Roll", 1.52f), ("Limp", 1), ("Mouth.Open", 0.3f))
            .At(1.7f, ("Pitch", 0), ("Chest.p", 0), ("Spine.p", 0), ("Neck.p", 0), ("arm*.X", 0), ("arm*.Y", 0), ("arm*.Z", 0), ("leg*.Z", 0), ("leg*.Y", 0.10f))
            .At(2.7f, ("Spine.p", 0.35f), ("Chest.p", 0.30f), ("Neck.p", 0.35f), ("Head.p", 0.30f), ("arm*.X", -0.10f), ("arm*.Y", 0.05f), ("arm*.Z", -0.12f), ("arm*.p", 0.5f), ("leg*.Y", 0.45f), ("leg*.Z", 0.30f), ("leg*.p", 0.5f), ("Claws*.Open", -0.2f), ("Mouth.Open", 0.05f)))),
    ];

    private static (string, float)[] Legs2(float free, float y) => [("leg*.Free", free), ("leg*.Y", y)];
    /// <summary>In the air, on all fours, and rolled up to sleep.</summary>
    private static readonly (string, float)[] Aloft = [.. Legs2(1, 0.22f), ("leg*.Z", 0.06f), ("leg*.p", 0.5f), ("Pitch", 0.12f), ("Neck.p", -0.10f), ("arm*.X", 0.18f), ("arm*.Y", 0.28f), ("arm*.Z", 0.02f), ("Claws*.Open", 0.25f), ("tail.p", 0.02f)],
        Low = [("Y", -0.66f), ("Z", -0.02f), ("Pitch", 0.72f), ("Spine.p", 0), ("Chest.p", 0.06f), ("Neck.p", -0.22f), ("Neck2.p", -0.15f), ("Head.p", -0.25f), ("arm*.Free", -1), ("arm*.Y", -1.24f), ("arm*.Z", 0.12f), ("arm*.X", 0.02f), ("arm*.p", -0.60f), ("leg*.Free", 0), ("leg*.X", 0), ("leg*.Y", 0), ("leg*.Z", 0), ("leg*.p", 0), ("Tail1.p", 0), ("tail.p", 0.065f)],
        Curled = [("Y", -1.06f), ("Z", 0), ("Pitch", 0.36f), ("Spine.p", 0.42f), ("Chest.p", 0.24f), ("Neck.p", -0.35f), ("Neck2.p", -0.25f), ("Neck.y", 0.45f), ("Head.p", -0.12f), ("Head.y", 0.30f), ("arm*.Free", -0.98f), ("arm*.Y", -1.24f), ("arm*.Z", 0.25f), ("arm*.X", 0.02f), ("arm*.p", -0.75f), .. Folded, ("Tail1.p", -0.35f), ("tail.p", -0.02f), ("tail.y", 0.24f), ("Mouth.Open", -0.03f)];
    /// <summary>On all fours, with hands that have only just come down and do not count as standing yet.</summary>
    private static (string, float)[] Reached => [.. Low.Select(l => l.Item1 == "arm*.Free" ? (l.Item1, -0.998f) : l)];
    /// <summary>The long feet flat on the ground.</summary>
    private static (string, float)[] Folded => [("leg*.Free", 0.02f), ("leg*.Y", -0.36f), ("leg*.Z", -0.02f), ("leg*.p", -1.15f), ("leg*.X", 0.06f)];

    /// <summary>A bend that runs down the tail and never ends.</summary>
    private static void Snake(float t, Stance s, float size)
    {
        for (int i = 1; i <= 8; i++) s[$"Tail{i}.y"] += size * (0.5f + i * 0.09f) * MathF.Sin(t * MathF.Tau - i * 0.75f);
    }

    /// <summary>Breath, a tail that is never still, and claws that feel the air.</summary>
    private static void Poised(float t, Stance s)
    {
        float air = MathF.Sin(t * MathF.Tau);
        s["Y"] += -0.02f + 0.010f * air; s["Chest.p"] -= 0.025f * air; s["Neck.p"] += 0.02f * air; s["Head.p"] += 0.02f * MathF.Sin(t * MathF.Tau - 0.8f); s["Mouth.Open"] += 0.03f + 0.03f * MathF.Sin(t * MathF.Tau - 0.6f);
        Snake(t, s, 0.075f); s["Fork.Open"] += 0.05f + 0.06f * Wave(t);
        foreach (var (a, p) in new[] { ("armL", 0f), ("armR", 0.4f) }) { s[a + ".Y"] += 0.012f * MathF.Sin((t - 0.1f - p * 0.3f) * MathF.Tau); s["Claws" + a[3] + ".Open"] += 0.06f * MathF.Sin((t * 2 + p) * MathF.Tau); }
    }

    /// <summary>Hips and shoulders against each other, the head still. The left foot lands at 0.</summary>
    private static void Tread(float t, Stance s, float big)
    {
        float left = Wave(t - 0.30f), ahead = Wave(t);
        s["X"] += 0.035f * left * big; s["Roll"] -= 0.05f * left * big; s["Yaw"] -= 0.10f * ahead * big; s["Chest.y"] += 0.20f * ahead * big; s["Chest.r"] += 0.05f * left * big; s["Neck.y"] -= 0.08f * ahead * big;
        s["armL.Z"] -= 0.13f * ahead * big; s["armR.Z"] += 0.13f * ahead * big; s["armL.Y"] += 0.03f * ahead * big; s["armR.Y"] -= 0.03f * ahead * big;
        for (int i = 1; i <= 8; i++) s[$"Tail{i}.y"] += 0.07f * big * MathF.Sin((t - i * 0.07f) * MathF.Tau);
        s["Mouth.Open"] += 0.03f;
    }

    private static Gait Pace(float cycle, float stand, float step, float lift) => new(cycle, stand, step, lift, [No, No, 0, 0.5f], (t, s) =>
    {
        Tread(t, s, 1);
        s["Y"] += -0.06f + 0.018f * Wave(2 * t - 0.60f); s["Pitch"] += 0.07f; s["Neck.p"] += -0.05f + 0.04f * Wave(2 * t); s["Head.p"] += 0.04f - 0.05f * Wave(2 * t + 0.1f);
    }) { Tip = 0.55f };

    /// <summary>Arms laid back along the body.</summary>
    private static void Trail(Stance s, float on) { foreach (string a in (string[])["armL", "armR"]) { s[a + ".Y"] += 0.12f * on; s[a + ".Z"] -= 0.30f * on; s[a + ".X"] += (a == "armL" ? 0.06f : -0.06f) * on; s[a + ".p"] += 0.5f * on; } }

    /// <summary>A hand that stands on the ground.</summary>
    private static void Grip(Stance s, string arm, float on, float z, float x) { s[arm + ".Free"] -= on; s[arm + ".Y"] -= 1.24f * on; s[arm + ".Z"] += z * on; s[arm + ".X"] += x * on; s[arm + ".p"] -= 0.60f * on; }

    /// <summary>All fours: hips down, chest between the arms, eyes ahead.</summary>
    private static void Prone(Stance s, float down, float z)
    {
        s["Y"] -= down; s["Pitch"] += 0.80f; s["Neck.p"] -= 0.22f; s["Neck2.p"] -= 0.18f; s["Head.p"] -= 0.28f;
        Grip(s, "armL", 1, z, -0.04f); Grip(s, "armR", 1, z, 0.04f);
    }

    /// <summary>Hands and feet in turn up a wall in front of it.</summary>
    /// <param name="step">How far it gets with one reach.</param>
    private Clip Scale4(string name, float cycle, float stand, float step)
    {
        step *= _stride;
        float[] lands = [0, 0.5f, 0.5f, 0];
        var clip = Make(name, true, cycle, default, null, t =>
        {
            var s = _ready.Copy();
            float left = Wave(t - 0.3f);
            s["Pitch"] -= 0.05f; s["Chest.p"] -= 0.10f; s["Neck.p"] -= 0.25f; s["Head.p"] -= 0.15f; s["Roll"] += 0.09f * left; s["Chest.y"] += 0.12f * left; s["Chest.r"] += 0.08f * left; s["X"] += 0.03f * left; s["tail.p"] -= 0.05f; Snake(t, s, 0.08f);
            for (int i = 0; i < 4; i++)
            {
                string limb = _rig.Legs[i];
                var (along, u) = BruteMoves.Path(Part(t - lands[i]), stand, step);
                float off = u > 0 ? MathF.Sin(u * MathF.PI) * 0.16f : 0, side = i % 2 == 0 ? 1 : -1;
                s[limb + ".Free"] = 1;
                s[limb + ".Y"] += along + (i < 2 ? 0.95f : 0.42f); s[limb + ".Z"] += (i < 2 ? 0.16f : 0.62f) - off; s[limb + ".p"] += i < 2 ? -1.35f : -1.05f; s[limb + ".X"] += side * (i < 2 ? 0.02f : 0.12f);
            }
            return s;
        }, (_, _) => [], false);
        return clip with { Climb = step / (stand * cycle) * _scale / _slow };
    }

    private Clip SideL(string name, float side) => Once(name, 0.8f, null, new Score(this)
        .At(0.08f, ("X", -0.11f * side), ("Roll", 0.12f * side), ("Chest.y", -0.22f * side), ("Neck.y", 0.40f * side), ("Head.r", 0.2f * side), ("Mouth.Open", 0.35f), ("Y", -0.02f)).At(0.24f, ("X", -0.13f * side), ("Roll", 0.02f), ("Chest.y", 0.18f * side), ("Neck.y", -0.20f * side), ("Y", -0.13f), ("Pitch", 0.12f), ("tail.y", 0.05f * side)).Home(0.8f));
}

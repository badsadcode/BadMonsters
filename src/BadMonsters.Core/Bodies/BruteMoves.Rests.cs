using static BadMonsters.Core.Bodies.Pull;

namespace BadMonsters.Core.Bodies;

/// <summary>Leaving the ground, and lying on it.</summary>
internal sealed partial class BruteMoves
{
    /// <summary>In the air: feet hang below the body, so that the game's ground and the monster's meet when it lands.</summary>
    private void Air(Score s, float time)
    {
        var (arms, bend) = _take switch { "glutton" => (1.0f, 0.5f), "stalker" => (0.9f, 0.7f), _ => (0.8f, 0.4f) };
        s.Body(time, (HipsY, 0.02f), (HipsZ, 0), (HipsPitch, 0.14f), (SpinePitch, 0.06f), (ChestPitch, 0), (HeadPitch, 0.10f), (Jaw, 0.25f))
         .Limb(Both, time, (Swing, 0.25f), (Spread, arms), (Elbow, bend), (Curl, -0.1f), (Hang, -0.4f), (Shrug, 0.15f), (FootY, 0.12f), (FootPitch, 0.40f), (ToePitch, 0.45f), (KneeOut, 0.10f))
         .Limb(Left, time, (FootZ, 0.14f)).Limb(Right, time, (FootZ, -0.14f));
    }

    /// <summary>Takes off and ends in the air. The game moves it up from the moment that counts.</summary>
    private Clip Jump()
    {
        float u = _take switch { "glutton" => 1.25f, "stalker" => 0.85f, _ => 1.1f };
        var s = new Score(this);
        s.Body(0.34f * u, (HipsY, -0.34f), (HipsZ, -0.10f), (HipsPitch, 0.42f), (SpinePitch, 0.18f), (HeadPitch, 0.02f), (Jaw, 0)).Limb(Both, 0.34f * u, (Swing, -0.75f), (Spread, 0.25f), (Elbow, 0.05f), (FootPitch, 0), (FootY, 0), (ToePitch, 0));
        s.Body(0.54f * u, (HipsY, 0.10f), (HipsZ, 0.04f), (HipsPitch, 0.06f), (SpinePitch, -0.10f), (HeadPitch, -0.10f), (Jaw, 0.3f)).Limb(Both, 0.54f * u, (Swing, 1.15f), (Spread, 0.45f), (Elbow, 0.3f), (FootPitch, 0.65f), (FootY, 0.01f), (FootZ, 0), (ToePitch, 0.1f));
        Air(s, 0.88f * u);
        return Once("Jump", 0.88f * u, 0.54f * u, s, false, t => t < 0.40f * u ? [_rig.Toe(0), _rig.Toe(1)] : []);
    }

    private Clip Fall()
    {
        var s = new Score(this);
        Air(s, 0);
        return Once("Fall", 0.8f, null, s, false, _ => [], (t, p) =>
        {
            float wave = t / 0.8f;
            for (int i = 0; i < 2; i++)
            {
                float mark = i == 0 ? 1 : -1;
                p[Spread, i] += Wave(wave * 2 + 0.1f * i) * 0.10f - 0.10f; p[Swing, i] += mark * MathF.Sin(wave * MathF.Tau) * 0.22f;
                p[FootZ, i] += mark * (Wave(wave) - 1) * 0.10f; p[FootY, i] += (1 - Wave(wave * 2)) * 0.02f;
            }
            p[ChestYaw] += MathF.Sin(wave * MathF.Tau) * 0.06f;
        }, loop: true);
    }

    /// <summary>Begins in the air just above the ground, and gives way as far as its weight asks.</summary>
    private Clip Land()
    {
        float deep = _take switch { "glutton" => 0.34f, "stalker" => 0.42f, _ => 0.36f }, u = _take switch { "glutton" => 1.25f, "stalker" => 0.85f, _ => 1.1f };
        var s = new Score(this);
        Air(s, 0);
        s.Limb(Both, 0.10f, (FootY, 0), (FootPitch, 0), (ToePitch, 0)).Limb(Left, 0.10f, (FootZ, 0.10f)).Limb(Right, 0.10f, (FootZ, -0.10f));
        s.Body(0.10f, (HipsY, -0.04f));
        s.Body(0.30f * u, (HipsY, -deep), (HipsZ, 0.02f), (HipsPitch, 0.45f), (SpinePitch, 0.28f), (ChestPitch, 0.12f), (HeadPitch, 0.18f), (Jaw, 0.05f)).Limb(Both, 0.32f * u, (Swing, 0.50f), (Spread, 0.30f), (Elbow, 0.05f), (Hang, -0.2f), (KneeOut, 0.25f));
        s.Body(0.48f * u, (HipsY, -deep * 0.92f), (HipsPitch, 0.42f), (SpinePitch, 0.26f));
        s.Limb(Both, 0.70f * u, (FootY, 0)).Limb(Left, 0.72f * u, (FootZ, 0.10f)).Limb(Right, 0.95f * u, (FootZ, -0.10f)).Limb(Left, 0.84f * u, (FootY, 0.05f)).Limb(Left, 0.98f * u, (FootY, 0), (FootZ, 0)).Limb(Right, 1.0f * u, (FootY, 0)).Limb(Right, 1.12f * u, (FootY, 0.05f)).Limb(Right, 1.25f * u, (FootY, 0), (FootZ, 0));
        s.Home(1.35f * u);
        return Once("Land", 1.35f * u, 0.10f, s, true, t => t < 0.12f ? [] : t < 0.70f * u ? [_rig.Toe(0), _rig.Toe(1)] : t < 0.98f * u ? [_rig.Toe(1)] : [_rig.Toe(0)]);
    }

    // ---------------------------------------------------------------- sleep

    /// <summary>All three sleep sitting: the hauler leans on its fists, the glutton holds its belly, the stalker hides behind its knees.</summary>
    private void Bed(Score s, float time)
    {
        float leg = _rig.Leg, hip = _rig.HipHeight;
        switch (_take)
        {
            case "glutton":
                s.Body(time, (HipsY, -hip * 0.80f), (HipsZ, -0.12f), (HipsPitch, -0.12f), (HipsRoll, 0), (SpinePitch, 0.24f), (ChestPitch, 0.20f), (NeckPitch, 0.12f), (HeadPitch, 0.62f), (HeadRoll, 0.18f), (Jaw, 0.12f), (Steady, 0))
                 .Limb(Both, time, (Swing, 0.35f), (Spread, 0.30f), (Touch, 1), (Elbow, 0.55f), (Hang, -0.6f), (Curl, 0.2f), (FootZ, leg * 0.62f), (FootY, 0), (FootX, 0.10f), (FootPitch, -0.45f), (ToePitch, -0.40f), (FootYaw, 0.15f), (KneeOut, 0.45f));
                break;
            case "stalker":
                s.Body(time, (HipsY, -hip * 0.88f), (HipsZ, -0.22f), (HipsPitch, -0.50f), (HipsRoll, 0), (SpinePitch, 0.36f), (ChestPitch, 0.30f), (NeckPitch, 0.25f), (HeadPitch, 0.45f), (HeadRoll, 0.15f), (Jaw, 0), (Steady, -0.6f))
                 .Limb(Both, time, (Swing, 0.75f), (Spread, 0.05f), (Elbow, 0.25f), (Hold, 1), (Curl, 0.4f), (FootPitch, 0), (FootY, 0), (KneeOut, 0.30f), (FootX, 0.04f)).Limb(Left, time, (FootZ, leg * 0.30f)).Limb(Right, time, (FootZ, leg * 0.38f));
                break;
            default:
                s.Body(time, (HipsY, -hip * 0.80f), (HipsZ, -0.20f), (HipsPitch, -0.04f), (HipsRoll, 0), (SpinePitch, 0.34f), (ChestPitch, 0.24f), (NeckPitch, 0.08f), (HeadPitch, 0.35f), (HeadRoll, 0.18f), (HeadYaw, 0.10f), (Jaw, 0.06f), (Steady, -0.2f))
                 .Limb(Both, time, (Swing, 0.75f), (Spread, 0.20f), (Elbow, 0.25f), (Hold, 1), (Curl, 0.7f), (FootZ, leg * 0.50f), (FootY, 0), (FootX, 0.08f), (FootPitch, -0.30f), (ToePitch, -0.25f), (KneeOut, 0.55f));
                break;
        }
    }

    /// <summary>Where the hands lie in bed.</summary>
    private void Tuck(Pulls p)
    {
        float leg = _rig.Leg;
        for (int s = 0; s < 2; s++)
            if (_take == "glutton") Lay(p, s, 0.20f, Belly, 0.12f);
            else (p[HandX, s], p[HandY, s], p[HandZ, s]) = _take == "stalker" ? (0.34f, HandFloor, _rig.Ball.Z + leg * 0.62f) : (_rig.Knuckles.X * 0.62f, HandFloor, _rig.Ball.Z + leg * 0.92f);
    }

    /// <summary>Half way down, which is also half way up.</summary>
    private void HalfDown(Score s, float time)
    {
        float leg = _rig.Leg, hip = _rig.HipHeight;
        switch (_take)
        {
            case "glutton":
                s.Body(time, (HipsY, -hip * 0.42f), (HipsZ, -0.26f), (HipsPitch, 0.36f), (HipsRoll, 0.06f), (SpinePitch, 0.18f), (ChestPitch, 0.05f), (HeadPitch, 0.05f), (Jaw, 0.25f), (Steady, 0))
                 .Limb(Both, time, (Swing, -0.35f), (Spread, 0.55f), (Twist, 0), (Elbow, 0.1f), (Hang, 0), (FootZ, leg * 0.12f), (FootY, 0), (FootPitch, 0), (ToePitch, 0), (KneeOut, 0.35f), (Touch, 0));
                break;
            case "stalker":
                s.Body(time, (HipsY, -hip * 0.38f), (HipsZ, -0.12f), (HipsPitch, 0.40f), (HipsRoll, -0.05f), (SpinePitch, 0.25f), (ChestPitch, 0.12f), (HeadPitch, 0.20f), (Steady, 0)).Limb(Both, time, (Swing, 0.35f), (Spread, 0.25f), (Elbow, 0), (KneeOut, 0.25f), (FootY, 0), (Hold, 0.5f)).Limb(Left, time, (FootZ, 0)).Limb(Right, time, (FootZ, 0));
                break;
            default:
                s.Body(time, (HipsY, -hip * 0.42f), (HipsZ, 0.02f), (HipsPitch, 0.55f), (HipsRoll, 0.06f), (SpinePitch, 0.25f), (ChestPitch, 0.10f), (HeadPitch, 0.05f), (Jaw, 0.10f), (Steady, 0))
                 .Limb(Both, time, (Swing, 0.75f), (Spread, 0.25f), (Elbow, 0), (Hang, 0), (Curl, 0.6f), (FootPitch, 0), (ToePitch, 0), (FootZ, leg * 0.08f), (FootY, 0), (KneeOut, 0.30f), (Hold, 0.8f));
                break;
        }
    }

    private float Lazy => _take switch { "glutton" => 1.2f, "stalker" => 0.85f, _ => 1.0f };

    private Clip LieDown()
    {
        float u = Lazy;
        var s = new Score(this);
        s.Body(0.45f * u, (HeadPitch, 0.20f), (HeadYaw, 0.35f), (HipsY, -0.04f));
        s.Body(0.80f * u, (HeadYaw, -0.15f));
        HalfDown(s, 1.35f * u);
        Bed(s, 2.40f * u);
        return Once("LieDown", 2.8f * u, null, s, true, _ => [], (_, p) => Tuck(p));
    }

    private Clip Sleep()
    {
        var s = new Score(this);
        Bed(s, 0);
        float depth = _take switch { "glutton" => 0.09f, "stalker" => 0.05f, _ => 0.07f };
        return Once("Sleep", 4.4f, null, s, true, _ => [], (t, p) =>
        {
            Tuck(p);
            // In for a third, out for two.
            float turn = t / 4.4f, breath = 0.5f - 0.5f * Wave(turn < 0.38f ? turn / 0.76f : 0.5f + (turn - 0.38f) / 1.24f);
            p[SpinePitch] -= breath * depth * 0.5f; p[ChestPitch] -= breath * depth; p[NeckPitch] += breath * depth * 0.6f; p[Jaw] += breath * (_take == "glutton" ? 0.14f : 0.03f);
            for (int i = 0; i < 2; i++) { p[Shrug, i] += breath * depth; p[Spread, i] += breath * depth * 0.4f; }
        }, loop: true);
    }

    private Clip WakeUp()
    {
        float u = Lazy;
        var s = new Score(this);
        Bed(s, 0);
        s.Body(0.40f * u, (HeadPitch, 0.10f), (NeckPitch, 0), (HeadRoll, 0)).Body(0.75f * u, (HeadYaw, 0.35f), (Jaw, 0.1f)).Body(1.05f * u, (HeadYaw, -0.20f));
        HalfDown(s, 1.55f * u);
        // Stretches before it stands as usual.
        s.Body(2.15f * u, (HipsY, 0.03f), (HipsZ, 0.03f), (HipsPitch, -0.08f), (SpinePitch, -0.18f), (ChestPitch, -0.15f), (HeadPitch, -0.30f), (Jaw, 0.50f)).Limb(Both, 2.15f * u, (Swing, -0.35f), (Spread, 0.55f), (Elbow, 0.55f), (Curl, 0.7f), (Shrug, 0.2f), (FootZ, 0), (FootPitch, 0), (Hold, 0), (Touch, 0));
        s.Home(2.85f * u);
        return Once("WakeUp", 2.85f * u, null, s, true, _ => [], (_, p) => Tuck(p));
    }
}

using static BadMonsters.Core.Bodies.Pull;

namespace BadMonsters.Core.Bodies;

/// <summary>Three tempers. The hauler is an ape made of rock, the glutton a cupboard that waddles, the stalker never stops sneaking.</summary>
internal sealed partial class BruteMoves
{
    private const int Left = 0, Right = 1, Both = 2;

    /// <summary>How a take stands when nothing happens. Everything starts and ends here.</summary>
    private Pulls Ready()
    {
        var p = new Pulls(new float[Pulls.Size]);
        for (int s = 0; s < 2; s++) p[Hang, s] = 0.75f;
        if (_gaunt) { Hunch(p); return p; }
        switch (_take)
        {
            case "glutton":
                (p[HipsY], p[HipsPitch], p[Steady]) = (-0.03f, -0.03f, 0.5f);
                for (int s = 0; s < 2; s++) (p[Spread, s], p[Elbow, s], p[Curl, s], p[FootYaw, s], p[KneeOut, s]) = (0.05f, 0.15f, 0.2f, 0.22f, 0.15f);
                break;
            case "stalker":
                (p[HipsY], p[HipsPitch], p[SpinePitch], p[HeadPitch], p[Steady]) = (-0.10f, 0.10f, 0.08f, 0.0f, 0.8f);
                for (int s = 0; s < 2; s++) (p[Swing, s], p[Spread, s], p[Elbow, s], p[Wrist, s], p[Curl, s], p[FootYaw, s]) = (0.05f, 0.04f, 0.55f, -0.25f, 0.15f, 0.06f);
                // One foot ahead of the other.
                (p[FootZ, 0], p[FootZ, 1]) = (0.10f, -0.12f);
                break;
            default:
                (p[HipsY], p[HipsPitch], p[Steady]) = (-0.05f, 0.04f, 0.6f);
                for (int s = 0; s < 2; s++) (p[Spread, s], p[Elbow, s], p[Curl, s], p[FootYaw, s], p[KneeOut, s]) = (0.06f, 0.18f, 0.45f, 0.14f, 0.1f);
                break;
        }
        return p;
    }

    private Gait Walking() => _take switch
    {
        _ when _gaunt => Shamble,
        "glutton" => new() { Cycle = 1.25f, Stand = 0.66f, Step = 0.62f, Lift = 0.09f, Heel = 0.28f, Toe = 0.12f, Width = 0.86f, Crouch = 0.03f, Bob = 0.022f, Sway = 0.13f, Drop = 0.09f, Twist = 0.16f, Counter = 0.10f, Lean = -0.03f, Arms = 0.26f, Late = 0.6f, Bend = 0.2f, Out = 0.07f, Nod = 0.03f },
        "stalker" => new() { Cycle = 1.22f, Stand = 0.60f, Step = 0.86f, Lift = 0.17f, Heel = 0.45f, Toe = 0.25f, Width = 0.45f, Crouch = 0.10f, Bob = 0.014f, Sway = 0.035f, Drop = 0.05f, Twist = 0.17f, Counter = 0.18f, Lean = 0.12f, Arms = 0.30f, Late = 0.9f, Bend = 0.25f, Out = 0.0f, Nod = 0.02f },
        _ => new() { Cycle = 1.30f, Stand = 0.64f, Step = 0.80f, Lift = 0.12f, Heel = 0.40f, Toe = 0.18f, Width = 0.85f, Crouch = 0.05f, Bob = 0.026f, Sway = 0.085f, Drop = 0.07f, Twist = 0.15f, Counter = 0.24f, Lean = 0.06f, Arms = 0.34f, Late = 0.6f, Bend = 0.2f, Out = 0.05f, Nod = 0.045f },
    };

    private Gait Running() => _take switch
    {
        _ when _gaunt => Lunge,
        "glutton" => new() { Cycle = 0.86f, Stand = 0.50f, Step = 0.86f, Lift = 0.17f, Heel = 0.5f, Toe = 0.15f, Width = 0.75f, Crouch = 0.07f, Bob = -0.035f, Sway = 0.085f, Drop = 0.09f, Twist = 0.2f, Counter = 0.2f, Lean = 0.13f, Arms = 0.5f, Late = 0.4f, Bend = 0.7f, Out = 0.05f, Nod = 0.06f },
        "stalker" => new() { Cycle = 0.68f, Stand = 0.33f, Step = 1.05f, Lift = 0.25f, Heel = 0.75f, Toe = 0.2f, Width = 0.4f, Crouch = 0.10f, Bob = -0.05f, Sway = 0.02f, Drop = 0.06f, Twist = 0.22f, Counter = 0.25f, Lean = 0.42f, Arms = 0.75f, Late = 0.4f, Bend = 0.5f, Out = 0.0f, Nod = 0.05f },
        _ => new() { Cycle = 0.80f, Stand = 0.36f, Step = 1.0f, Other = 0.10f, Lift = 0.20f, Heel = 0.75f, Toe = 0.15f, Width = 0.95f, Crouch = 0.24f, Bob = -0.05f, Sway = 0, Drop = 0.02f, Twist = 0.04f, Counter = 0.02f, Lean = 0.55f, Arms = 0, Late = 0, Bend = 0, Out = 0.05f, Nod = 0,
            HandStand = 0.34f, HandLands = 0.52f, HandOther = 0.09f, HandAhead = 1.0f, Buck = 0.16f },
    };

    private Clip Idle()
    {
        // Breaths and weight shifts have to fit the loop a whole number of times.
        var (seconds, breaths, depth, shift, look) = _take switch { "glutton" => (5.0f, 2, 0.045f, 0.05f, 0.10f), "stalker" => (4.0f, 2, 0.028f, 0.03f, 0.32f), _ => (4.6f, 2, 0.05f, 0.04f, 0.14f) };
        return Make("Idle", true, seconds, 0, null, t =>
        {
            var p = _ready.Copy();
            float breath = Wave(t * breaths), late = Wave(t * breaths - 0.12f), side = MathF.Sin(t * MathF.Tau);
            p[HipsX] += side * shift;
            p[HipsRoll] += side * shift * 0.7f;
            p[SpineRoll] -= side * shift * 0.7f;
            p[HipsY] += late * 0.008f - side * side * 0.01f;
            p[SpinePitch] += breath * depth * 0.5f;
            p[ChestPitch] += breath * depth;
            p[NeckPitch] -= late * depth * 0.8f;
            // Looks to one side, waits, and looks back.
            float turn = Geo.Smooth(0.10f, 0.22f, t) - 2 * Geo.Smooth(0.45f, 0.62f, t) + Geo.Smooth(0.84f, 0.97f, t);
            p[HeadYaw] += turn * look;
            p[NeckYaw] += turn * look * 0.4f;
            p[HeadRoll] += turn * look * (_take == "stalker" ? 0.5f : 0.15f);
            p[Jaw] += (1 - late) * 0.03f;
            for (int s = 0; s < 2; s++)
            {
                p[Shrug, s] -= breath * depth * 0.8f;
                p[Swing, s] += late * 0.03f;
                p[Spread, s] -= late * 0.02f;
                p[Elbow, s] += late * 0.04f;
                p[Curl, s] += (_take == "stalker" ? MathF.Max(0, Wave(t * 3 + s * 0.4f)) * 0.35f : Wave(t + s * 0.5f) * 0.12f);
            }
            return p;
        }, _ => [_rig.Toe(0), _rig.Toe(1)]);
    }


    /// <summary>Both fists over the head and down into the ground.</summary>
    private Clip Slam(string name = "Attack")
    {
        var s = new Score(this);
        s.Body(0.22f, (HipsY, -0.14f), (SpinePitch, 0.12f), (HeadPitch, 0.05f))
         .Limb(Both, 0.22f, (Swing, -0.25f), (Elbow, 0.2f), (Curl, 0.6f), (Hang, -0.25f));
        s.Body(0.72f, (HipsY, 0.02f), (HipsZ, -0.12f), (HipsPitch, -0.16f), (SpinePitch, -0.24f), (ChestPitch, -0.18f), (HeadPitch, -0.10f), (Jaw, 0.35f))
         .Limb(Both, 0.72f, (Swing, 2.75f), (Elbow, 0.75f), (Spread, 0.05f), (Shrug, 0.25f), (Curl, 0.9f), (Hang, -0.25f), (FootPitch, 0.18f));
        s.Body(0.86f, (HipsY, 0.03f), (HipsZ, -0.14f), (HipsPitch, -0.19f), (SpinePitch, -0.28f), (ChestPitch, -0.21f), (Jaw, 0.45f))
         .Limb(Both, 0.86f, (Swing, 2.85f), (Elbow, 0.85f), (FootPitch, 0.20f));
        s.Body(1.04f, (HipsY, -0.24f), (HipsZ, 0.08f), (HipsPitch, 0.42f), (SpinePitch, 0.26f), (ChestPitch, 0.18f), (HeadPitch, 0.10f), (Jaw, 0.5f))
         .Limb(Both, 1.04f, (Swing, 0.62f), (Elbow, 0.0f), (FootPitch, 0), (Shrug, 0), (KneeOut, 0.15f));
        // The weight arrives after the fists.
        s.Body(1.16f, (HipsY, -0.31f), (HipsPitch, 0.47f), (SpinePitch, 0.31f), (ChestPitch, 0.22f), (HeadPitch, 0.18f), (Jaw, 0.2f));
        s.Body(1.45f, (HipsY, -0.24f), (HipsZ, 0.06f), (HipsPitch, 0.40f), (SpinePitch, 0.24f), (ChestPitch, 0.17f), (HeadPitch, 0.05f), (Jaw, 0.1f))
         .Limb(Both, 1.45f, (Swing, 0.58f), (Elbow, 0.05f), (Curl, 0.9f), (Hang, -0.25f), (KneeOut, 0.15f));
        s.Limb(Both, 1.75f, (Swing, 0.40f), (Elbow, 0.35f));
        s.Home(2.35f);
        return Once(name, 2.35f, 1.04f, s, true, t => t is < 0.3f or > 1.04f ? [_rig.Toe(0), _rig.Toe(1)] : []);
    }

    /// <summary>A wide blow with the right arm, with the whole belly behind it.</summary>
    private Clip Swipe(string name = "Attack")
    {
        var s = new Score(this);
        s.Body(0.60f, (HipsY, -0.08f), (HipsX, -0.16f), (HipsYaw, -0.38f), (SpineYaw, -0.26f), (ChestYaw, -0.30f), (HipsRoll, -0.05f), (SpinePitch, -0.05f), (HeadYaw, 0.0f), (Jaw, 0.1f), (Steady, 0.4f))
         .Limb(Right, 0.60f, (Swing, -0.45f), (Spread, 1.15f), (Elbow, 0.75f), (Hang, -0.75f), (Shrug, 0.2f), (Curl, -0.1f))
         .Limb(Left, 0.60f, (Swing, 0.75f), (Spread, 0.15f), (Elbow, 0.75f), (FootPitch, 0.12f), (Hang, -0.5f));
        s.Body(0.74f, (HipsYaw, -0.43f), (SpineYaw, -0.30f), (ChestYaw, -0.35f), (HipsX, -0.17f), (Jaw, 0.3f))
         .Limb(Right, 0.74f, (Swing, -0.55f), (Spread, 1.25f), (Elbow, 0.85f)).Limb(Left, 0.74f, (FootY, 0), (FootZ, 0), (FootPitch, 0.12f));
        // The left foot goes ahead to catch the weight.
        s.Limb(Left, 0.86f, (FootY, 0.14f), (FootZ, 0.18f), (FootPitch, -0.1f)).Limb(Left, 0.98f, (FootY, 0), (FootZ, 0.38f), (FootPitch, 0));
        s.Body(1.04f, (HipsY, -0.12f), (HipsX, 0.14f), (HipsZ, 0.20f), (HipsYaw, 0.20f), (SpineYaw, 0.18f), (ChestYaw, 0.22f), (HipsRoll, 0.05f), (SpinePitch, 0.12f), (Jaw, 0.5f))
         .Limb(Right, 1.04f, (Swing, 1.30f), (Spread, 0.45f), (Elbow, 0.15f), (Forward, 0.3f)).Limb(Left, 1.04f, (Swing, -0.35f), (Spread, 0.55f), (Elbow, 0.5f));
        s.Body(1.24f, (HipsYaw, 0.42f), (SpineYaw, 0.34f), (ChestYaw, 0.36f), (HipsX, 0.18f), (HipsZ, 0.24f), (SpinePitch, 0.16f), (HeadYaw, 0.1f), (Jaw, 0.35f))
         .Limb(Right, 1.24f, (Swing, 1.15f), (Spread, -0.55f), (Elbow, 0.65f), (Forward, 0.35f), (FootPitch, 0.35f)).Limb(Left, 1.24f, (Swing, -0.55f), (Spread, 0.7f));
        s.Body(1.50f, (HipsYaw, 0.38f), (SpineYaw, 0.30f), (ChestYaw, 0.30f), (HipsY, -0.12f), (HipsX, 0.14f), (HipsZ, 0.20f), (Steady, 0.3f), (Jaw, 0.1f))
         .Limb(Right, 1.50f, (Swing, 0.9f), (Spread, -0.35f), (Elbow, 0.7f), (Hang, -0.5f)).Limb(Left, 1.75f, (FootZ, 0.38f), (FootY, 0), (FootPitch, 0.1f)).Limb(Left, 2.0f, (FootZ, 0.17f), (FootY, 0.09f), (FootPitch, 0.1f));
        s.Home(2.3f);
        return Once(name, 2.3f, 1.04f, s, true, t => t < 0.7f || t is > 1.0f and < 1.7f ? [_rig.Toe(0), _rig.Toe(1)] : [_rig.Toe(1)]);
    }

    /// <summary>A leap forward with both sets of claws, and away again.</summary>
    private Clip Rake(string name = "Attack")
    {
        float leg = _rig.Leg;
        var s = new Score(this);
        s.Body(0.40f, (HipsY, -0.30f), (HipsZ, -0.22f), (HipsPitch, 0.22f), (SpinePitch, 0.12f), (ChestPitch, -0.05f), (HeadPitch, 0.05f), (Jaw, 0.1f))
         .Limb(Both, 0.40f, (Swing, -0.55f), (Spread, 0.55f), (Elbow, 0.85f), (Wrist, -0.2f), (Curl, -0.1f), (Shrug, 0.2f), (Hang, -0.2f), (FootZ, 0), (FootY, 0), (FootPitch, 0));
        s.Body(0.52f, (HipsY, -0.32f), (HipsZ, -0.20f), (Jaw, 0.35f)).Limb(Both, 0.52f, (Swing, 0.7f), (Spread, 0.75f), (Elbow, 1.15f));
        s.Limb(Left, 0.60f, (FootZ, leg * 0.30f), (FootY, 0.18f), (FootPitch, 0.1f));
        s.Body(0.62f, (HipsY, -0.12f), (HipsZ, 0.22f), (HipsPitch, 0.12f), (SpinePitch, -0.12f), (ChestPitch, -0.12f), (Jaw, 0.55f))
         .Limb(Both, 0.62f, (Swing, 2.35f), (Spread, 0.45f), (Elbow, 0.75f), (Wrist, -0.5f));
        s.Limb(Left, 0.70f, (FootZ, leg * 0.62f), (FootY, 0), (FootPitch, 0)).Limb(Right, 0.62f, (FootPitch, 0.35f));
        s.Body(0.78f, (HipsY, -0.36f), (HipsZ, 0.50f), (HipsPitch, 0.42f), (SpinePitch, 0.25f), (ChestPitch, 0.18f), (HeadPitch, -0.05f), (Jaw, 0.6f), (ChestYaw, 0.12f))
         .Limb(Both, 0.78f, (Swing, 1.15f), (Spread, 0.05f), (Elbow, 0.0f), (Wrist, 0.25f), (Curl, 0.5f), (Shrug, 0), (Forward, 0.3f)).Limb(Right, 0.78f, (FootPitch, 0.75f));
        s.Body(0.94f, (HipsY, -0.40f), (HipsZ, 0.54f), (HipsPitch, 0.50f), (SpinePitch, 0.30f), (ChestYaw, 0.2f), (Jaw, 0.25f))
         .Limb(Both, 0.94f, (Swing, 0.15f), (Spread, -0.1f), (Elbow, 0.35f), (Wrist, 0.45f), (Curl, 0.8f), (Forward, 0.05f));
        s.Body(1.15f, (HipsY, -0.36f), (HipsZ, 0.46f), (HipsPitch, 0.40f), (SpinePitch, 0.22f), (Jaw, 0.1f)).Limb(Left, 1.12f, (FootZ, leg * 0.62f), (FootY, 0), (FootPitch, 0)).Limb(Right, 1.12f, (FootPitch, 0.7f));
        s.Limb(Left, 1.32f, (FootZ, leg * 0.28f), (FootY, 0.16f), (FootPitch, 0.15f));
        s.Home(1.70f);
        return Once(name, 1.70f, 0.78f, s, true, t => t < 0.38f || t is > 0.72f and < 1.1f ? [_rig.Toe(0), _rig.Toe(1)] : [_rig.Toe(1)]);
    }

    /// <summary>Down on its knees, then on its face.</summary>
    private Clip FallForward(string name = "Death", float tilt = 0, float neck = 1)
    {
        float leg = _rig.Leg;
        var s = new Score(this);
        s.Body(0.30f, (HipsZ, -0.12f), (HipsPitch, -0.12f), (SpinePitch, -0.16f), (HeadPitch, -0.35f), (Jaw, 0.5f), (Steady, 0)).Limb(Both, 0.30f, (Swing, 0.35f), (Spread, 0.45f), (Elbow, 0.5f), (Shrug, 0.2f));
        s.Body(0.85f, (HipsY, -0.36f), (HipsZ, 0.10f), (HipsPitch, 0.12f), (SpinePitch, 0.15f), (HeadPitch, 0.25f), (Jaw, 0.25f), (HipsRoll, 0.05f), (Steady, -0.6f)).Limb(Both, 0.85f, (Swing, 0.1f), (Spread, 0.15f), (Elbow, 0.1f), (Shrug, 0), (Curl, -0.2f), (FootPitch, 0.75f));
        s.Body(1.15f, (HipsY, -0.62f), (HipsZ, 0.22f), (HipsPitch, 0.05f), (SpinePitch, 0.22f), (ChestPitch, 0.14f), (HeadPitch, 0.35f)).Limb(Both, 1.15f, (FootPitch, 1.15f), (Swing, -0.1f), (Hang, 0));
        s.Body(1.45f, (HipsY, -0.64f), (HipsZ, 0.26f), (HipsPitch, 0.12f), (SpinePitch, 0.18f), (ChestPitch, 0.12f), (HeadPitch, 0.30f), (NeckPitch, 0)).Limb(Both, 1.45f, (FootPitch, 1.3f), (FootZ, 0), (Swing, 0.05f), (Spread, 0.2f), (Sweep, 0), (ToePitch, 0));
        s.Body(1.98f, (HipsY, -1.0f), (HipsZ, 0.95f), (HipsPitch, 1.22f + tilt), (SpinePitch, -0.04f), (ChestPitch, -0.10f), (NeckPitch, -0.90f * neck), (HeadPitch, -0.62f * neck), (HipsRoll, 0.03f), (Jaw, 0.3f))
         .Limb(Left, 1.98f, (Swing, 0.1f), (Spread, 1.75f), (Sweep, 0.35f), (Elbow, -0.25f), (Hang, -0.75f)).Limb(Right, 1.98f, (Swing, 0.30f), (Spread, 0.40f), (Sweep, 0.1f), (Elbow, -0.15f), (Hang, -0.75f))
         .Limb(Both, 1.98f, (FootPitch, 2.75f), (FootZ, -leg * 0.68f), (KneeOut, 0.2f), (ToePitch, 2.85f));
        s.Body(2.10f, (HipsPitch, 1.17f + tilt), (NeckPitch, -0.82f * neck), (Jaw, 0.12f));
        s.Body(2.34f, (HipsPitch, 1.24f + tilt), (NeckPitch, -0.92f * neck), (HeadRoll, 0.22f), (HeadYaw, 0.35f), (Jaw, 0.18f)).Limb(Both, 2.34f, (Curl, -0.35f));
        return Once(name, 2.8f, null, s, true, _ => []);
    }

    /// <summary>Staggers, tips over backward like a wardrobe, and the belly settles last.</summary>
    private Clip FallBack(string name = "Death", float tilt = 0, float neck = 0, float sink = 0)
    {
        var s = new Score(this);
        s.Body(0.35f, (HipsZ, 0.08f), (SpinePitch, 0.22f), (ChestPitch, 0.12f), (HeadPitch, 0.35f), (Jaw, 0.2f), (Steady, -_ready[Steady]), (HipsX, 0.05f)).Limb(Both, 0.35f, (Swing, 0.7f), (Spread, 0.1f), (Elbow, 0.9f), (Curl, 0.3f));
        s.Body(0.80f, (HipsZ, -0.10f), (HipsX, -0.08f), (HipsRoll, -0.08f), (SpinePitch, -0.05f), (ChestPitch, -0.05f), (HeadPitch, -0.15f), (Jaw, 0.5f)).Limb(Both, 0.80f, (Swing, 0.3f), (Spread, 0.6f), (Elbow, 0.3f), (Hang, -0.1f), (Sweep, 0), (Twist, 0)).Limb(Both, 0.85f, (FootPitch, 0));
        s.Body(1.15f, (HipsY, -0.10f), (HipsZ, -0.30f), (HipsPitch, -0.30f), (HipsRoll, 0), (HipsX, 0), (HeadPitch, 0.1f)).Limb(Both, 1.15f, (Swing, 0.9f), (Spread, 0.9f), (FootPitch, -0.15f));
        s.Body(1.62f, (HipsY, -0.72f - sink), (HipsZ, -0.72f), (HipsPitch, -1.38f - tilt), (SpinePitch, -0.08f), (ChestPitch, -0.05f), (HeadPitch, -0.35f), (NeckPitch, -0.40f - neck * 0.8f), (Steady, -_ready[Steady]), (Jaw, 0.6f))
         .Limb(Both, 1.62f, (Swing, -0.1f), (Hang, -0.75f), (FootPitch, -0.55f), (FootY, 0.18f), (FootZ, 0.05f), (KneeOut, 0.25f), (ToePitch, -0.5f))
         .Limb(Left, 1.62f, (Spread, 1.35f), (Sweep, -0.35f), (Twist, 1.3f), (Elbow, 0.45f)).Limb(Right, 1.62f, (Spread, 0.95f), (Sweep, -0.35f), (Twist, 1.2f), (Elbow, 0.2f));
        s.Body(1.76f, (HipsPitch, -1.30f - tilt), (HeadPitch, -0.10f)).Limb(Both, 1.78f, (FootY, 0.24f), (FootPitch, -0.6f), (Sweep, -0.2f));
        s.Body(2.02f, (HipsPitch, -1.42f - tilt), (NeckPitch, -0.50f - neck), (HeadPitch, -0.42f), (HeadYaw, 0.2f), (HeadRoll, 0.1f), (Jaw, 0.35f)).Limb(Both, 2.05f, (FootY, 0), (FootPitch, -0.35f), (FootYaw, 0.35f), (FootZ, 0.10f), (ToePitch, -0.35f), (Sweep, -0.6f), (KneeOut, 0.45f), (Curl, 0.1f));
        return Once(name, 2.7f, null, s, true, _ => []);
    }

    /// <summary>The strings are cut: it folds up and drops, twisted, with one leg drawn up.</summary>
    private Clip Crumple(string name = "Death")
    {
        float leg = _rig.Leg;
        var s = new Score(this);
        s.Body(0.22f, (HipsZ, -0.15f), (HipsPitch, -0.25f), (SpinePitch, -0.30f), (ChestPitch, -0.15f), (HeadPitch, -0.6f), (Jaw, 0.65f), (Steady, -0.2f)).Limb(Both, 0.22f, (Swing, 0.3f), (Spread, 0.6f), (Elbow, 0.7f), (Curl, -0.1f));
        s.Body(0.62f, (HipsY, -0.45f), (HipsZ, 0.10f), (HipsPitch, 0.25f), (HipsYaw, 0.10f), (SpinePitch, 0.25f), (ChestPitch, 0.18f), (HeadPitch, 0.35f), (NeckPitch, 0), (HipsRoll, -0.08f), (Jaw, 0.3f), (Steady, -0.8f))
         .Limb(Both, 0.62f, (Swing, 0.2f), (Spread, 0.2f), (Elbow, 0.1f), (FootPitch, 0.5f), (Hang, -0.2f), (Sweep, 0), (ToePitch, 0));
        s.Body(0.88f, (HipsY, -0.80f), (HipsZ, 0.42f), (HipsPitch, 0.62f), (SpinePitch, 0.20f), (HeadPitch, 0.2f)).Limb(Both, 0.88f, (FootPitch, 0.95f), (FootZ, 0));
        s.Body(1.26f, (HipsY, -1.6f), (HipsZ, 1.10f), (HipsX, 0.05f), (HipsPitch, 1.14f), (HipsYaw, 0.32f), (HipsRoll, 0.05f), (SpinePitch, -0.04f), (SpineRoll, 0.10f), (ChestPitch, -0.10f), (ChestYaw, 0.10f), (NeckPitch, -0.75f), (NeckYaw, 0.2f), (HeadPitch, -0.55f), (HeadYaw, 0.35f), (Jaw, 0.4f))
         .Limb(Left, 1.26f, (Swing, 0.15f), (Spread, 2.05f), (Sweep, 0.35f), (Elbow, -0.3f), (Hang, -0.75f), (FootPitch, 2.25f), (FootZ, -leg * 0.98f), (FootX, 0.10f), (KneeOut, 1.0f), (ToePitch, 2.4f))
         .Limb(Right, 1.26f, (Swing, 0.30f), (Spread, 0.65f), (Sweep, 0.1f), (Elbow, -0.2f), (Hang, -0.75f), (FootPitch, 2.15f), (FootZ, -leg * 0.70f), (FootX, 0.20f), (KneeOut, 1.45f), (ToePitch, 2.3f));
        s.Body(1.36f, (HipsPitch, 1.08f), (NeckPitch, -0.62f), (Jaw, 0.2f));
        s.Body(1.58f, (HipsPitch, 1.15f), (NeckPitch, -0.77f), (HeadRoll, 0.25f), (Jaw, 0.25f)).Limb(Both, 1.75f, (Curl, 0.5f));
        // Thin arms do not hold a body up.
        if (_gaunt) s.Body(1.80f, (HipsPitch, 1.27f), (NeckPitch, -0.35f), (HeadPitch, -0.30f));
        return Once(name, 2.3f, null, s, true, _ => []);
    }
}

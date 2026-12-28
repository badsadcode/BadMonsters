using static BadMonsters.Core.Bodies.Pull;

namespace BadMonsters.Core.Bodies;

/// <summary>Meeting somebody: noticing, roaring, further blows, and being hit.</summary>
internal sealed partial class BruteMoves
{
    /// <summary>How big something is that dies away within some seconds.</summary>
    private static float Fade(float t, float start, float rise, float end) => Geo.Smooth(start, start + rise, t) * (1 - Geo.Smooth(start + rise, end, t));
    /// <summary>There between two times, softly in and out.</summary>
    private static float Within(float t, float from, float to, float soft = 0.2f) => Geo.Smooth(from, from + soft, t) * (1 - Geo.Smooth(to - soft, to, t));

    /// <summary>The head snaps up, the body follows and stiffens.</summary>
    private Clip Notice()
    {
        float quick = _take switch { "glutton" => 1.5f, "stalker" => 0.7f, _ => 1.0f };
        var s = new Score(this);
        s.Body(0.16f * quick, (HeadPitch, -0.12f), (HeadYaw, 0.10f), (HipsY, 0));
        s.Body(0.40f * quick, (HeadPitch, -0.16f), (HeadYaw, 0), (NeckPitch, -0.15f), (SpinePitch, -0.12f), (ChestPitch, -0.10f), (HipsY, 0.03f), (HipsZ, -0.05f), (Jaw, 0.15f))
         .Limb(Both, 0.42f * quick, (Shrug, 0.18f), (Spread, 0.22f), (Elbow, 0.30f), (Curl, 0.4f));
        s.Body(0.95f * quick, (HeadPitch, 0.02f), (HeadRoll, _take == "hauler" ? 0 : 0.25f), (NeckPitch, 0.05f), (SpinePitch, 0.10f), (ChestPitch, 0.05f), (HipsY, -0.09f), (HipsZ, 0.05f), (HipsPitch, 0.10f), (Jaw, 0.05f))
         .Limb(Both, 0.95f * quick, (Shrug, 0.10f), (Spread, 0.25f), (Elbow, 0.35f), (Curl, 0.2f));
        s.Body(1.35f * quick, (HeadPitch, 0.02f), (HeadRoll, 0), (HipsY, -0.09f), (HipsZ, 0.05f), (HipsPitch, 0.10f), (SpinePitch, 0.10f));
        s.Home(1.9f * quick);
        return Once("Notice", 1.9f * quick, null, s, false);
    }

    private Clip Roar()
    {
        var s = new Score(this);
        float shake, start, end, seconds;
        switch (_take)
        {
            case "glutton":
                // Belly out, head back, more a bellow than a roar.
                (start, end, seconds, shake) = (0.75f, 2.3f, 3.1f, 0.05f);
                s.Body(0.55f, (HipsY, -0.08f), (SpinePitch, 0.18f), (ChestPitch, 0.10f), (HeadPitch, 0.35f), (Jaw, 0)).Limb(Both, 0.55f, (Swing, 0.35f), (Elbow, 0.5f), (Shrug, 0.1f), (Spread, 0.1f), (Hang, 0));
                s.Body(0.85f, (HipsY, 0), (HipsZ, 0.10f), (HipsPitch, -0.14f), (SpinePitch, -0.20f), (ChestPitch, -0.14f), (HeadPitch, -0.45f), (Jaw, 0.62f)).Limb(Both, 0.90f, (Swing, -0.45f), (Spread, 0.55f), (Elbow, 0.6f), (Curl, 0.8f), (Shrug, 0.15f), (Hang, -0.3f));
                s.Body(2.1f, (HipsY, -0.02f), (HipsZ, 0.12f), (HipsPitch, -0.12f), (SpinePitch, -0.16f), (ChestPitch, -0.12f), (HeadPitch, -0.35f), (Jaw, 0.58f)).Limb(Both, 2.1f, (Swing, -0.40f), (Spread, 0.50f), (Elbow, 0.6f), (Curl, 0.8f), (Shrug, 0.15f), (Hang, -0.3f));
                break;
            case "stalker":
                // A scream at the sky.
                (start, end, seconds, shake) = (0.60f, 1.9f, 2.5f, 0.09f);
                s.Body(0.45f, (HipsY, -0.26f), (HipsPitch, 0.25f), (SpinePitch, 0.25f), (ChestPitch, 0.12f), (HeadPitch, 0.55f), (Jaw, 0)).Limb(Both, 0.45f, (Swing, 0.3f), (Spread, -0.05f), (Elbow, 0.7f), (Curl, 0.7f), (Hang, 0), (Shrug, 0));
                s.Body(0.72f, (HipsY, 0.05f), (HipsZ, -0.02f), (HipsPitch, -0.16f), (SpinePitch, -0.32f), (ChestPitch, -0.25f), (NeckPitch, -0.15f), (HeadPitch, -0.85f), (Jaw, 0.70f)).Limb(Both, 0.74f, (Swing, -0.55f), (Spread, 0.95f), (Elbow, 0.45f), (Curl, -0.25f), (Wrist, -0.2f), (Shrug, 0.2f), (Hang, -0.5f));
                s.Body(1.75f, (HipsY, 0.03f), (HipsZ, -0.02f), (HipsPitch, -0.12f), (SpinePitch, -0.28f), (ChestPitch, -0.22f), (NeckPitch, -0.12f), (HeadPitch, -0.70f), (Jaw, 0.65f)).Limb(Both, 1.75f, (Swing, -0.50f), (Spread, 0.85f), (Elbow, 0.5f), (Curl, -0.2f), (Wrist, -0.2f), (Shrug, 0.2f), (Hang, -0.5f));
                break;
            default:
                // Forward, into somebody's face.
                (start, end, seconds, shake) = (0.70f, 2.2f, 2.9f, 0.07f);
                s.Body(0.52f, (HipsY, -0.02f), (HipsZ, -0.12f), (HipsPitch, -0.12f), (SpinePitch, -0.20f), (ChestPitch, -0.15f), (HeadPitch, 0.25f), (Jaw, 0.05f)).Limb(Both, 0.52f, (Swing, 0.2f), (Spread, 0.3f), (Elbow, 0.4f), (Shrug, 0.25f), (Curl, 0.6f), (Hang, -0.2f));
                s.Body(0.86f, (HipsY, -0.18f), (HipsZ, 0.12f), (HipsPitch, 0.30f), (SpinePitch, 0.12f), (ChestPitch, 0.05f), (NeckPitch, -0.20f), (HeadPitch, -0.22f), (Jaw, 0.62f)).Limb(Both, 0.88f, (Swing, -0.35f), (Spread, 0.75f), (Elbow, 0.35f), (Shrug, 0.2f), (Curl, 0.2f), (Hang, -0.2f));
                s.Body(2.0f, (HipsY, -0.16f), (HipsZ, 0.12f), (HipsPitch, 0.26f), (SpinePitch, 0.10f), (ChestPitch, 0.05f), (NeckPitch, -0.20f), (HeadPitch, -0.16f), (Jaw, 0.58f)).Limb(Both, 2.0f, (Swing, -0.30f), (Spread, 0.70f), (Elbow, 0.35f), (Shrug, 0.2f), (Curl, 0.2f), (Hang, -0.2f));
                break;
        }
        s.Home(seconds);
        return Once("Roar", seconds, start, s, false, extra: (t, p) =>
        {
            float on = Within(t, start, end), slow = MathF.Sin((t - start) * MathF.Tau * 0.9f);
            p[HeadYaw] += slow * 0.22f * on;
            p[ChestYaw] += slow * 0.08f * on;
            p[HeadRoll] += MathF.Sin(t * MathF.Tau * 5.5f) * shake * on;
            p[Jaw] += MathF.Sin(t * MathF.Tau * 7) * 0.03f * on;
        });
    }

    /// <summary>Makes itself big: the hauler beats its chest, the glutton drums on its belly, the stalker weaves with open claws.</summary>
    private Clip Threaten()
    {
        var s = new Score(this);
        if (_take == "stalker")
        {
            foreach (float t in new[] { 0.45f, 2.1f })
                s.Body(t, (HipsY, -0.30f), (HipsZ, -0.05f), (HipsPitch, 0.25f), (SpinePitch, 0.12f), (HeadPitch, -0.02f), (Jaw, 0.35f)).Limb(Both, t, (Swing, 0.55f), (Spread, 0.85f), (Elbow, 0.45f), (Wrist, -0.35f), (Curl, -0.1f), (Shrug, 0.2f), (Hang, -0.3f));
            s.Home(2.7f);
            return Once("Threaten", 2.7f, null, s, false, extra: (t, p) =>
            {
                float on = Within(t, 0.25f, 2.4f, 0.35f), weave = MathF.Sin((t - 0.25f) * MathF.Tau * 0.95f);
                p[HipsX] += weave * 0.10f * on; p[SpineRoll] += weave * -0.10f * on; p[HeadYaw] -= weave * 0.12f * on; p[HeadRoll] += weave * 0.22f * on; p[ChestYaw] += weave * 0.14f * on;
                for (int i = 0; i < 2; i++) { float claw = MathF.Sin(t * MathF.Tau * 1.9f + i * MathF.PI); p[Curl, i] += claw * 0.35f * on; p[Swing, i] += claw * 0.16f * on; }
            });
        }
        bool chest = _take != "glutton";
        const float from = 0.55f, to = 2.35f, rate = 2.2f;
        foreach (float t in new[] { 0.5f, 2.35f })
            s.Body(t, (HipsY, 0.03f), (HipsPitch, chest ? -0.14f : -0.10f), (SpinePitch, chest ? -0.22f : -0.12f), (ChestPitch, chest ? -0.18f : 0), (HeadPitch, chest ? -0.22f : 0.05f), (Jaw, 0.45f))
             .Limb(Both, t, (Touch, 1), (Curl, chest ? 0.8f : 0.1f), (Shrug, 0.1f));
        s.Home(3.0f);
        float x = chest ? 0.22f : 0.26f, y = chest ? _rig.Joint("Chest").Y - (_rig.Joint("Neck").Y - _rig.Joint("Chest").Y) * 0.80f : Belly, skin = _rig.Front(x, y);
        return Once("Threaten", 3.0f, null, s, false, extra: (t, p) =>
        {
            float on = Within(t, from, to, 0.12f);
            for (int i = 0; i < 2; i++)
            {
                // Slowly away, quickly in.
                float beat = Part((t - from) * rate + i * 0.5f), away = (beat < 0.7f ? MathF.Sin(beat / 0.7f * MathF.PI / 2) : MathF.Cos((beat - 0.7f) / 0.3f * MathF.PI / 2)) * on + 0.4f * (1 - on);
                (p[HandX, i], p[HandY, i], p[HandZ, i]) = (x + away * 0.22f, y + away * 0.06f, skin + 0.13f + away * 0.34f);
                float hit = beat < 0.25f ? 1 - beat / 0.25f : 0;
                p[ChestPitch] += hit * 0.04f * on; p[ChestYaw] += (i == 0 ? 1 : -1) * (away - 0.5f) * 0.10f * on;
            }
            p[HeadRoll] += MathF.Sin(t * MathF.Tau * rate) * 0.05f * on;
        });
    }

    // ---------------------------------------------------------------- blows

    /// <summary>One foot up and down on whatever lies there.</summary>
    private Clip Stomp(string name)
    {
        float leg = _rig.Leg;
        var s = new Score(this);
        s.Body(0.30f, (HipsX, 0.10f), (HipsY, -0.08f), (HipsRoll, 0), (SpinePitch, 0.05f)).Limb(Right, 0.30f, (FootY, 0), (FootZ, 0), (FootPitch, 0.25f));
        s.Body(0.72f, (HipsX, 0.26f), (HipsY, -0.02f), (HipsZ, -0.04f), (HipsRoll, -0.16f), (HipsPitch, -0.10f), (SpineRoll, 0.12f), (SpinePitch, -0.05f), (HeadPitch, 0.15f), (Jaw, 0.25f))
         .Limb(Right, 0.72f, (FootY, leg * 0.52f), (FootZ, 0.22f), (FootPitch, -0.15f), (Swing, -0.35f), (Spread, 0.55f), (Elbow, 0.4f)).Limb(Left, 0.72f, (Swing, 0.55f), (Spread, 0.45f), (Elbow, 0.4f));
        s.Body(0.86f, (HipsX, 0.27f), (HipsY, 0), (HipsZ, -0.04f), (HipsRoll, -0.18f), (Jaw, 0.4f)).Limb(Right, 0.86f, (FootY, leg * 0.56f), (FootZ, 0.24f), (FootPitch, -0.2f));
        s.Limb(Right, 1.02f, (FootY, 0), (FootZ, 0.24f), (FootPitch, 0));
        s.Body(1.06f, (HipsX, -0.02f), (HipsY, -0.18f), (HipsZ, 0.10f), (HipsRoll, 0.05f), (HipsPitch, 0.16f), (SpineRoll, -0.03f), (SpinePitch, 0.14f), (HeadPitch, 0.22f), (Jaw, 0.5f)).Limb(Right, 1.08f, (Swing, 0.25f), (Spread, 0.35f), (Elbow, 0.2f)).Limb(Left, 1.08f, (Swing, -0.2f), (Spread, 0.35f), (Elbow, 0.2f));
        s.Body(1.18f, (HipsY, -0.22f), (SpinePitch, 0.18f), (Jaw, 0.25f));
        s.Body(1.50f, (HipsX, 0.02f), (HipsY, -0.12f), (HipsZ, 0.08f), (HipsPitch, 0.12f), (HeadPitch, 0.15f)).Limb(Right, 1.50f, (FootY, 0), (FootZ, 0.24f), (FootPitch, 0.1f)).Limb(Right, 1.72f, (FootY, 0.09f), (FootZ, 0.10f), (FootPitch, 0.15f));
        s.Home(2.1f);
        return Once(name, 2.1f, 1.02f, s, true, t => t is > 0.25f and < 1.02f or > 1.5f and < 2.09f ? [_rig.Toe(0)] : [_rig.Toe(0), _rig.Toe(1)]);
    }

    /// <summary>The belly as a battering ram.</summary>
    private Clip BellyBump(string name)
    {
        float leg = _rig.Leg;
        var s = new Score(this);
        s.Body(0.50f, (HipsY, -0.12f), (HipsZ, -0.26f), (HipsPitch, 0.18f), (SpinePitch, 0.16f), (HeadPitch, 0), (Jaw, 0.1f)).Limb(Both, 0.50f, (Swing, -0.35f), (Spread, 0.45f), (Elbow, 0.7f), (Hang, 0)).Limb(Right, 0.52f, (FootZ, 0), (FootY, 0), (FootPitch, 0.05f));
        s.Limb(Right, 0.66f, (FootZ, leg * 0.26f), (FootY, 0.16f), (FootPitch, -0.1f)).Limb(Right, 0.80f, (FootZ, leg * 0.50f), (FootY, 0), (FootPitch, 0));
        s.Body(0.86f, (HipsY, -0.10f), (HipsZ, 0.42f), (HipsPitch, -0.26f), (SpinePitch, -0.20f), (ChestPitch, -0.08f), (HeadPitch, 0.12f), (Jaw, 0.45f)).Limb(Both, 0.88f, (Swing, -0.75f), (Spread, 0.85f), (Elbow, 0.55f)).Limb(Left, 0.88f, (FootPitch, 0.55f));
        s.Body(1.02f, (HipsZ, 0.46f), (HipsY, -0.12f), (HipsPitch, -0.20f), (SpinePitch, -0.12f), (Jaw, 0.3f)).Limb(Right, 1.25f, (FootZ, leg * 0.50f), (FootY, 0), (FootPitch, 0));
        s.Body(1.25f, (HipsZ, 0.34f), (HipsY, -0.12f), (HipsPitch, 0.05f), (SpinePitch, 0.10f), (ChestPitch, 0.04f)).Limb(Both, 1.25f, (Swing, 0.35f), (Spread, 0.25f), (Elbow, 0.3f)).Limb(Left, 1.25f, (FootPitch, 0.35f)).Limb(Right, 1.50f, (FootZ, leg * 0.24f), (FootY, 0.10f), (FootPitch, 0.1f));
        s.Home(1.95f);
        return Once(name, 1.95f, 0.86f, s, true, t => t < 0.5f || t is > 0.82f and < 1.2f ? [_rig.Toe(0), _rig.Toe(1)] : [_rig.Toe(0)]);
    }

    /// <summary>The head goes first and the mouth closes on the beat.</summary>
    private Clip Bite(string name)
    {
        bool quick = _take == "stalker";
        float leg = _rig.Leg, u = quick ? 0.8f : 1.15f, far = quick ? 0.55f : 0.34f;
        var s = new Score(this);
        s.Body(0.38f * u, (HipsY, -0.16f), (HipsZ, -0.18f), (HipsPitch, 0.05f), (SpinePitch, -0.10f), (NeckPitch, -0.30f), (HeadPitch, -0.20f), (Jaw, 0.20f)).Limb(Both, 0.38f * u, (Swing, -0.2f), (Spread, 0.4f), (Elbow, 0.6f), (Hang, -0.2f)).Limb(Left, 0.36f * u, (FootZ, 0), (FootY, 0), (FootPitch, 0.05f));
        s.Limb(Left, 0.50f * u, (FootZ, leg * far * 0.5f), (FootY, 0.14f), (FootPitch, 0)).Limb(Left, 0.62f * u, (FootZ, leg * far), (FootY, 0), (FootPitch, 0));
        s.Body(0.62f * u, (Jaw, 0.75f), (HeadPitch, -0.35f));
        s.Body(0.72f * u, (HipsY, -0.26f), (HipsZ, leg * far * 0.75f), (HipsPitch, 0.48f), (SpinePitch, 0.28f), (ChestPitch, 0.12f), (NeckPitch, 0.05f), (HeadPitch, -0.02f)).Limb(Both, 0.72f * u, (Swing, 0.75f), (Spread, 0.35f), (Elbow, 0.5f), (Curl, 0.5f)).Limb(Right, 0.72f * u, (FootPitch, 0.5f));
        s.Body(0.76f * u, (Jaw, 0.02f));
        // Shakes what it has.
        s.Body(1.15f * u, (HipsY, -0.22f), (HipsZ, leg * far * 0.6f), (HipsPitch, 0.38f), (SpinePitch, 0.20f), (ChestPitch, 0.08f), (NeckPitch, 0), (HeadPitch, 0.05f), (Jaw, 0.06f)).Limb(Both, 1.15f * u, (Swing, 0.4f), (Spread, 0.35f), (Elbow, 0.5f), (Curl, 0.5f)).Limb(Right, 1.15f * u, (FootPitch, 0.4f));
        s.Limb(Left, 1.15f * u, (FootZ, leg * far), (FootY, 0), (FootPitch, 0)).Limb(Left, 1.35f * u, (FootZ, leg * far * 0.45f), (FootY, 0.12f), (FootPitch, 0.1f));
        s.Home(1.75f * u);
        return Once(name, 1.75f * u, 0.75f * u, s, true, t => t < 0.35f * u || t > 0.64f * u && t < 1.12f * u ? [_rig.Toe(0), _rig.Toe(1)] : [_rig.Toe(1)], (t, p) =>
        {
            float on = Within(t, 0.76f * u, 1.25f * u, 0.12f);
            p[HeadYaw] += MathF.Sin((t / u - 0.76f) * MathF.Tau * 4) * 0.30f * on; p[NeckYaw] += MathF.Sin((t / u - 0.80f) * MathF.Tau * 4) * 0.15f * on;
        });
    }

    /// <summary>One quick cut across with the right claws, without a step.</summary>
    private Clip Slash(string name)
    {
        var s = new Score(this);
        s.Body(0.26f, (HipsY, -0.16f), (HipsZ, -0.06f), (HipsYaw, -0.28f), (SpineYaw, -0.22f), (ChestYaw, -0.28f), (SpinePitch, 0.02f), (Jaw, 0.2f)).Limb(Right, 0.26f, (Swing, 1.05f), (Spread, 1.05f), (Elbow, 0.85f), (Wrist, -0.35f), (Curl, -0.2f), (Hang, -0.75f), (Shrug, 0.25f)).Limb(Left, 0.26f, (Swing, 0.45f), (Spread, 0.25f), (Elbow, 0.4f), (Hang, -0.3f));
        s.Body(0.44f, (HipsY, -0.22f), (HipsZ, 0.16f), (HipsYaw, 0.12f), (SpineYaw, 0.12f), (ChestYaw, 0.18f), (SpinePitch, 0.18f), (HipsPitch, 0.14f), (Jaw, 0.5f)).Limb(Right, 0.44f, (Swing, 1.35f), (Spread, 0.15f), (Elbow, -0.35f), (Wrist, 0.05f), (Forward, 0.3f), (Curl, 0.2f), (FootPitch, 0.2f));
        s.Body(0.58f, (HipsYaw, 0.30f), (SpineYaw, 0.24f), (ChestYaw, 0.32f), (HipsY, -0.22f), (HipsZ, 0.16f), (SpinePitch, 0.20f), (HipsPitch, 0.14f), (Jaw, 0.3f)).Limb(Right, 0.58f, (Swing, 0.65f), (Spread, -0.45f), (Elbow, 0.05f), (Wrist, 0.35f), (Forward, 0.3f), (Curl, 0.6f), (FootPitch, 0.35f)).Limb(Left, 0.58f, (Swing, -0.45f), (Spread, 0.55f), (Elbow, 0.4f), (Hang, -0.3f));
        s.Body(0.74f, (HipsYaw, 0.26f), (SpineYaw, 0.20f), (ChestYaw, 0.28f)).Home(1.25f);
        return Once(name, 1.25f, 0.44f, s, true);
    }

    /// <summary>Crouches, flies at somebody with its claws ahead, and lands on all fours. The game carries it over the distance.</summary>
    private Clip Leap()
    {
        float leg = _rig.Leg;
        var s = new Score(this);
        s.Body(0.45f, (HipsY, -0.42f), (HipsZ, -0.25f), (HipsPitch, 0.55f), (SpinePitch, 0.25f), (HeadPitch, 0), (Jaw, 0.1f)).Limb(Both, 0.45f, (Swing, -0.65f), (Spread, 0.45f), (Elbow, 0.2f), (Hang, -0.2f), (FootY, 0), (FootZ, 0), (FootPitch, 0.1f), (ToePitch, 0));
        s.Body(0.62f, (HipsY, 0.02f), (HipsZ, 0.35f), (HipsPitch, 0.62f), (SpinePitch, -0.05f), (Jaw, 0.4f)).Limb(Both, 0.62f, (Swing, 1.2f), (Spread, 0.35f), (Elbow, 0.1f), (FootPitch, 0.95f), (FootY, 0.02f), (FootZ, 0), (ToePitch, 0.2f));
        s.Body(0.85f, (HipsY, 0.42f), (HipsZ, 0.30f), (HipsPitch, 0.75f), (SpinePitch, -0.12f), (ChestPitch, -0.10f), (HeadPitch, -0.05f), (Jaw, 0.6f)).Limb(Both, 0.85f, (Swing, 2.0f), (Spread, 0.40f), (Elbow, -0.05f), (Wrist, -0.35f), (Curl, -0.2f), (FootY, 0.62f), (FootZ, -leg * 0.45f), (FootPitch, 1.1f), (ToePitch, 1.2f));
        s.Body(1.08f, (HipsY, 0.05f), (HipsZ, 0.20f), (HipsPitch, 0.62f), (SpinePitch, 0.12f), (ChestPitch, 0.08f), (Jaw, 0.65f)).Limb(Both, 1.08f, (Swing, 1.35f), (Spread, 0.15f), (Elbow, -0.2f), (Wrist, 0.2f), (Curl, 0.4f), (FootY, 0.25f), (FootZ, leg * 0.05f), (FootPitch, 0.1f), (ToePitch, 0.1f));
        s.Limb(Both, 1.16f, (FootY, 0), (FootZ, 0), (FootPitch, 0), (ToePitch, 0));
        s.Body(1.26f, (HipsY, -0.50f), (HipsZ, 0.02f), (HipsPitch, 0.70f), (SpinePitch, 0.28f), (ChestPitch, 0.10f), (Jaw, 0.3f)).Limb(Both, 1.26f, (Swing, 0.75f), (Spread, 0.15f), (Elbow, -0.35f), (Wrist, 0.1f), (Curl, 0.3f));
        s.Body(1.50f, (HipsY, -0.45f), (HipsZ, 0), (HipsPitch, 0.58f), (SpinePitch, 0.22f), (Jaw, 0.15f)).Limb(Both, 1.50f, (Swing, 0.6f), (Spread, 0.2f), (Elbow, -0.2f));
        s.Home(2.05f);
        return Once("Leap", 2.05f, 1.08f, s, true, t => t is < 0.5f or > 1.17f ? [_rig.Toe(0), _rig.Toe(1)] : []);
    }

    /// <summary>Tears a rock out of the ground and throws it with both arms. The game puts the rock between the hands.</summary>
    private Clip Throw()
    {
        float leg = _rig.Leg;
        var s = new Score(this);
        s.Body(0.60f, (HipsY, -0.30f), (HipsZ, -0.10f), (HipsPitch, 0.62f), (SpinePitch, 0.36f), (ChestPitch, 0.18f), (HeadPitch, 0.35f), (Jaw, 0.05f)).Limb(Both, 0.60f, (Swing, 0.55f), (Spread, -0.15f), (Elbow, 0.0f), (Curl, 0.1f), (Hang, -0.3f), (Twist, 0));
        s.Body(0.85f, (HipsY, -0.32f), (HipsZ, -0.10f), (HipsPitch, 0.62f), (SpinePitch, 0.38f), (ChestPitch, 0.18f), (HeadPitch, 0.35f), (Jaw, 0.15f)).Limb(Both, 0.85f, (Swing, 0.55f), (Spread, -0.35f), (Elbow, 0.05f), (Curl, 0.45f), (Hang, -0.3f), (Twist, -0.3f));
        s.Body(1.45f, (HipsY, 0), (HipsZ, -0.12f), (HipsPitch, -0.14f), (SpinePitch, -0.22f), (ChestPitch, -0.18f), (HeadPitch, -0.05f), (Jaw, 0.3f)).Limb(Both, 1.45f, (Swing, 2.45f), (Spread, -0.42f), (Elbow, 0.55f), (Curl, 0.45f), (Hang, -0.75f), (Twist, -0.3f), (Shrug, 0.25f)).Limb(Left, 1.40f, (FootY, 0), (FootZ, 0), (FootPitch, 0.05f));
        s.Body(1.62f, (HipsY, -0.02f), (HipsZ, -0.16f), (HipsPitch, -0.20f), (SpinePitch, -0.30f), (ChestPitch, -0.22f)).Limb(Both, 1.62f, (Swing, 2.55f), (Elbow, 0.85f)).Limb(Left, 1.58f, (FootY, 0.15f), (FootZ, leg * 0.25f), (FootPitch, -0.1f)).Limb(Left, 1.74f, (FootY, 0), (FootZ, leg * 0.45f), (FootPitch, 0));
        s.Body(1.84f, (HipsY, -0.12f), (HipsZ, 0.24f), (HipsPitch, 0.20f), (SpinePitch, 0.12f), (ChestPitch, 0.10f), (Jaw, 0.55f)).Limb(Both, 1.84f, (Swing, 1.75f), (Spread, -0.35f), (Elbow, 0.05f), (Curl, 0.1f)).Limb(Right, 1.84f, (FootPitch, 0.45f));
        s.Body(2.05f, (HipsY, -0.22f), (HipsZ, 0.28f), (HipsPitch, 0.42f), (SpinePitch, 0.26f), (ChestPitch, 0.15f), (Jaw, 0.3f)).Limb(Both, 2.05f, (Swing, 0.55f), (Elbow, 0.1f), (Curl, 0.2f), (Shrug, 0));
        s.Limb(Left, 2.30f, (FootY, 0), (FootZ, leg * 0.45f), (FootPitch, 0)).Limb(Left, 2.55f, (FootY, 0.10f), (FootZ, leg * 0.2f), (FootPitch, 0.1f));
        s.Home(3.0f);
        return Once("Throw", 3.0f, 1.84f, s, true, t => t is > 1.38f and < 1.76f or > 2.28f ? [_rig.Toe(1)] : [_rig.Toe(0), _rig.Toe(1)]);
    }

    /// <summary>Whatever it has found, it goes in. Hands take turns.</summary>
    private Clip Eat() => Make("Eat", true, 2.8f, 0, null, t =>
    {
        var p = _ready.Copy();
        p[HipsY] -= 0.04f; p[SpinePitch] += 0.10f; p[HeadPitch] += 0.14f;
        for (int s = 0; s < 2; s++)
        {
            float u = Part(t + s * 0.5f), up = Geo.Smooth(0.10f, 0.40f, u) * (1 - Geo.Smooth(0.52f, 0.85f, u));
            // From the belly to the mouth, which is ahead of the neck.
            var mouth = _rig.Joint("Jaw");
            p[Touch, s] = 1;
            Lay(p, s, 0.24f, Belly + 0.12f, 0.16f);
            (p[HandX, s], p[HandY, s], p[HandZ, s]) = (Geo.Lerp(p[HandX, s], 0.10f, up), Geo.Lerp(p[HandY, s], mouth.Y - 0.20f, up), Geo.Lerp(p[HandZ, s], mouth.Z + 0.42f, up) + MathF.Sin(up * MathF.PI) * 0.12f);
            p[Curl, s] += 0.35f + up * 0.35f;
            float bite = Geo.Smooth(0.28f, 0.40f, u) * (1 - Geo.Smooth(0.44f, 0.50f, u));
            p[Jaw] += bite * 0.45f; p[HeadPitch] += bite * 0.10f; p[HeadYaw] += (s == 0 ? 1 : -1) * up * 0.10f; p[ChestYaw] -= (s == 0 ? 1 : -1) * up * 0.08f;
            // Chews with its whole face.
            float chew = Geo.Smooth(0.52f, 0.58f, u) * (1 - Geo.Smooth(0.70f, 0.78f, u));
            p[Jaw] += chew * (0.10f + 0.10f * MathF.Sin(u * MathF.Tau * 12)); p[HeadRoll] += chew * 0.05f * MathF.Sin(u * MathF.Tau * 6);
        }
        return p;
    }, _ => [_rig.Toe(0), _rig.Toe(1)]);

    // ---------------------------------------------------------------- being hit

    /// <param name="way">1 when struck from the front, -1 from behind.</param>
    private Clip Hit(string name, float way)
    {
        float hard = _take switch { "glutton" => 0.75f, "stalker" => 1.25f, _ => 0.85f }, k = way * hard, slow = _take == "glutton" ? 1.2f : 1;
        var s = new Score(this);
        s.Body(0.10f * slow, (HipsZ, -0.09f * k), (HipsY, -0.03f), (SpinePitch, -0.16f * k), (ChestPitch, -0.14f * k), (HeadPitch, 0.18f * k), (Jaw, 0.15f)).Limb(Both, 0.12f * slow, (Swing, 0.35f * k), (Spread, 0.30f * hard), (Elbow, 0.35f), (Shrug, 0.12f));
        s.Body(0.24f * slow, (HipsZ, -0.13f * k), (HipsY, -0.07f), (HipsPitch, -0.06f * k), (SpinePitch, -0.06f * k), (ChestPitch, -0.05f * k), (HeadPitch, -0.26f * k), (HeadYaw, 0.12f), (Jaw, 0.40f)).Limb(Both, 0.28f * slow, (Swing, -0.15f * k), (Spread, 0.25f * hard), (Elbow, 0.45f));
        s.Body(0.46f * slow, (HipsZ, -0.03f * k), (HipsY, -0.09f), (SpinePitch, 0.10f), (ChestPitch, 0.05f), (HeadPitch, 0.10f), (Jaw, 0.10f));
        s.Home(0.90f * slow);
        return Once(name, 0.90f * slow, null, s, false);
    }

    /// <param name="side">1 when struck on its left, -1 on its right.</param>
    private Clip HitSide(string name, float side)
    {
        float hard = _take switch { "glutton" => 0.75f, "stalker" => 1.25f, _ => 0.85f }, k = side * hard, slow = _take == "glutton" ? 1.2f : 1;
        int near = side > 0 ? Left : Right;
        var s = new Score(this);
        s.Body(0.10f * slow, (HipsX, -0.08f * k), (HipsY, -0.03f), (SpineRoll, 0.16f * k), (ChestRoll, 0.12f * k), (ChestYaw, -0.18f * k), (HeadRoll, -0.20f * k), (HeadYaw, 0), (Jaw, 0.15f)).Limb(near, 0.12f * slow, (Swing, 0.2f), (Spread, 0.45f * hard), (Elbow, 0.4f), (Shrug, 0.15f)).Limb(1 - near, 0.14f * slow, (Swing, -0.2f), (Spread, 0.25f * hard), (Elbow, 0.2f));
        s.Body(0.24f * slow, (HipsX, -0.12f * k), (HipsY, -0.07f), (HipsRoll, 0.05f * k), (SpineRoll, 0.10f * k), (ChestRoll, 0.06f * k), (ChestYaw, -0.24f * k), (HeadRoll, 0.24f * k), (HeadYaw, -0.18f * k), (Jaw, 0.38f));
        s.Body(0.46f * slow, (HipsX, -0.03f * k), (HipsY, -0.08f), (SpineRoll, -0.05f * k), (ChestYaw, 0.05f * k), (HeadYaw, 0.22f * k), (HeadRoll, 0), (Jaw, 0.12f));
        s.Home(0.90f * slow);
        return Once(name, 0.90f * slow, null, s, false);
    }

    /// <summary>Loses its balance: a step back to catch itself, a sway, and slowly together again.</summary>
    private Clip Stagger()
    {
        float leg = _rig.Leg, u = _take switch { "glutton" => 1.2f, "stalker" => 0.9f, _ => 1.05f };
        var s = new Score(this);
        s.Body(0.16f * u, (HipsZ, -0.18f), (SpinePitch, -0.22f), (ChestPitch, -0.16f), (HeadPitch, -0.30f), (HipsX, 0.04f), (Jaw, 0.45f), (Steady, -0.4f), (HipsRoll, 0)).Limb(Both, 0.18f * u, (Swing, 0.55f), (Spread, 0.65f), (Elbow, 0.45f), (Hang, -0.2f)).Limb(Right, 0.12f * u, (FootZ, 0), (FootY, 0), (FootPitch, 0));
        s.Limb(Right, 0.28f * u, (FootZ, -leg * 0.28f), (FootY, 0.13f), (FootPitch, 0.3f)).Limb(Right, 0.42f * u, (FootZ, -leg * 0.52f), (FootY, 0), (FootPitch, 0.1f));
        s.Body(0.50f * u, (HipsZ, -0.34f), (HipsY, -0.16f), (HipsX, -0.10f), (HipsRoll, 0.10f), (SpinePitch, 0.12f), (ChestPitch, 0.10f), (HeadPitch, 0.30f), (HeadRoll, -0.15f), (Jaw, 0.2f)).Limb(Both, 0.55f * u, (Swing, -0.1f), (Spread, 0.55f), (Elbow, 0.2f));
        s.Body(0.95f * u, (HipsZ, -0.28f), (HipsY, -0.20f), (HipsX, 0.10f), (HipsRoll, -0.08f), (SpinePitch, 0.22f), (ChestPitch, 0.12f), (HeadPitch, 0.35f), (HeadRoll, 0.20f), (Jaw, 0.25f), (Steady, -0.4f)).Limb(Both, 1.0f * u, (Swing, 0.15f), (Spread, 0.25f), (Elbow, 0.05f));
        s.Body(1.35f * u, (HipsZ, -0.22f), (HipsY, -0.15f), (HipsX, 0.04f), (HipsRoll, 0), (SpinePitch, 0.14f), (HeadPitch, 0.12f), (HeadRoll, -0.12f)).Limb(Right, 1.35f * u, (FootZ, -leg * 0.52f), (FootY, 0), (FootPitch, 0.1f)).Limb(Right, 1.58f * u, (FootZ, -leg * 0.24f), (FootY, 0.11f), (FootPitch, 0.1f));
        s.Home(2.05f * u);
        return Once("Stagger", 2.05f * u, null, s, false, t => t < 0.10f * u || t > 0.44f * u && t < 1.33f * u ? [_rig.Toe(0), _rig.Toe(1)] : [_rig.Toe(0)]);
    }
}

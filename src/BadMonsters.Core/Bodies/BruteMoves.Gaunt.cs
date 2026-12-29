using static BadMonsters.Core.Bodies.Pull;

namespace BadMonsters.Core.Bodies;

/// <summary>What only the wailer does: it shambles, lunges with its arms trailing, goes on all fours like a spider, screams at the sky and climbs walls.</summary>
internal sealed partial class BruteMoves
{
    /// <summary>The pitch at which an open hand lies on the ground with its fingers ahead.</summary>
    private const float OpenHand = -1.38f;

    /// <summary>It stands like a coat on a hook.</summary>
    private static void Hunch(Pulls p)
    {
        (p[HipsY], p[HipsPitch], p[SpinePitch], p[ChestPitch], p[NeckPitch], p[HeadRoll], p[Steady]) = (-0.06f, 0.06f, 0.16f, 0.14f, 0.20f, 0.10f, 0.8f);
        for (int s = 0; s < 2; s++) (p[Swing, s], p[Spread, s], p[Elbow, s], p[Wrist, s], p[Curl, s], p[FootYaw, s], p[Forward, s]) = (0.06f, 0.02f, 0.22f, 0.10f, 0.12f, 0.10f, 0.15f);
        (p[FootZ, 0], p[FootZ, 1]) = (0.08f, -0.08f);
    }

    private static readonly Gait Shamble = new() { Cycle = 1.45f, Stand = 0.63f, Step = 0.68f, Other = 0.46f, Lift = 0.08f, Heel = 0.50f, Toe = 0.12f, Width = 0.6f, Crouch = 0.04f, Bob = 0.018f, Sway = 0.045f, Drop = 0.08f, Twist = 0.16f, Counter = 0.10f, Lean = 0.10f, Arms = 0.20f, Late = 1.1f, Bend = 0.12f, Out = 0.02f, Nod = 0.05f };
    private static readonly Gait Lunge = new() { Cycle = 0.70f, Stand = 0.36f, Step = 0.98f, Lift = 0.24f, Heel = 0.75f, Toe = 0.2f, Width = 0.5f, Crouch = 0.12f, Bob = -0.045f, Sway = 0.02f, Drop = 0.07f, Twist = 0.20f, Counter = 0.12f, Lean = 0.85f, Arms = 0.22f, Late = 1.0f, Bend = 0.15f, Out = 0, Nod = 0.06f, Trail = 1.05f };
    private static readonly Gait Gallop = new() { Cycle = 0.48f, Stand = 0.30f, Step = 0.74f, Other = 0.14f, Lift = 0.14f, Heel = 0.8f, Toe = 0.2f, Width = 1.3f, Crouch = 0.33f, Bob = -0.03f, Sway = 0, Drop = 0.03f, Twist = 0.06f, Counter = 0.04f, Lean = 0.80f, Arms = 0, Late = 0, Bend = 0, Out = 0.05f, Nod = 0, HandStand = 0.26f, HandLands = 0.50f, HandOther = 0.14f, HandAhead = 0.46f, Buck = 0.13f };
    private static readonly Gait Creep = new() { Cycle = 1.9f, Stand = 0.70f, Step = 0.48f, Lift = 0.10f, Heel = 0.35f, Toe = 0.1f, Width = 1.5f, Crouch = 0.50f, Bob = 0.008f, Sway = 0.04f, Drop = 0.07f, Twist = 0.14f, Counter = 0.05f, Lean = 1.0f, Arms = 0, Late = 0, Bend = 0, Out = 0.06f, Nod = 0, HandStand = 0.70f, HandLands = 0.62f, HandOther = 0.5f, HandAhead = 0.52f };

    /// <summary>Something pulls at its head from inside.</summary>
    private Clip Twitch()
    {
        var s = new Score(this);
        s.Body(0.8f, (HeadRoll, 0), (HeadYaw, 0), (NeckRoll, 0), (HeadPitch, 0), (Jaw, 0));
        s.Body(0.93f, (HeadRoll, 0.45f), (HeadYaw, -0.15f), (NeckRoll, 0.15f)).Limb(Right, 0.95f, (Curl, 0.7f), (Shrug, 0.18f));
        s.Body(1.25f, (HeadRoll, 0.40f), (NeckRoll, 0.12f)).Body(1.36f, (HeadRoll, -0.50f), (HeadYaw, 0.25f), (NeckRoll, -0.18f), (Jaw, -0.15f));
        s.Body(2.2f, (HeadRoll, -0.42f), (HeadYaw, 0.22f), (HeadPitch, 0.10f), (NeckRoll, -0.15f), (Jaw, -0.10f), (SpinePitch, 0), (ChestPitch, 0)).Limb(Both, 2.2f, (Curl, 0.1f), (Elbow, 0), (Shrug, 0));
        s.Body(2.9f, (HeadRoll, 0), (HeadPitch, 0.35f), (HeadYaw, 0), (NeckRoll, 0), (SpinePitch, 0.18f), (ChestPitch, 0.12f)).Limb(Both, 2.9f, (Curl, 0.8f), (Elbow, 0.55f), (Shrug, 0.12f));
        s.Body(3.05f, (HeadPitch, -0.35f), (HeadRoll, 0.20f), (Jaw, 0.22f), (SpinePitch, -0.05f), (ChestPitch, -0.05f));
        s.Body(3.6f, (HeadPitch, -0.25f), (HeadRoll, 0.12f), (Jaw, 0.12f));
        s.Home(4.7f);
        return Once("Idle3", 5.2f, null, s, false, extra: (t, p) =>
        {
            Breathe(p, t / 5.2f * 3, 0.035f);
            float on = Within(t, 1.4f, 2.8f, 0.3f);
            p[HeadRoll] += MathF.Sin(t * MathF.Tau * 9) * 0.025f * on; p[Curl, Right] += MathF.Sin(t * MathF.Tau * 5) * 0.15f * on;
        }, loop: true);
    }

    /// <summary>Folds up, then screams at the sky with one arm stretched after it.</summary>
    private Clip Scream()
    {
        const float start = 0.72f, end = 2.6f;
        var s = new Score(this);
        s.Body(0.50f, (HipsY, -0.26f), (HipsZ, -0.06f), (HipsPitch, 0.30f), (SpinePitch, 0.30f), (ChestPitch, 0.18f), (NeckPitch, 0.1f), (HeadPitch, 0.55f), (HeadRoll, 0), (Jaw, -0.22f)).Limb(Both, 0.50f, (Swing, 0.55f), (Spread, 0), (Elbow, 1.0f), (Curl, 0.9f), (Hang, 0), (Shrug, 0.1f), (Wrist, 0.2f));
        foreach (float t in new[] { 0.84f, 2.4f })
        {
            float k = t < 1 ? 1 : 0.9f;
            s.Body(t, (HipsY, -0.02f), (HipsZ, 0.05f), (HipsPitch, -0.20f * k), (SpinePitch, -0.42f * k), (ChestPitch, -0.40f * k), (NeckPitch, -0.40f * k), (HeadPitch, -0.85f * k), (HeadRoll, -0.1f), (Jaw, 0.34f))
             .Limb(Right, t + 0.08f, (Swing, 2.45f * k), (Spread, 0.35f), (Elbow, 0.12f), (Curl, -0.05f), (Wrist, -0.35f), (Shrug, 0.30f), (Hang, -0.6f))
             .Limb(Left, t + 0.04f, (Swing, -0.65f), (Spread, 0.55f), (Elbow, 0.35f), (Curl, 0.35f), (Wrist, -0.2f), (Shrug, 0.12f), (Hang, -0.5f));
        }
        s.Home(3.3f);
        return Once("Roar", 3.3f, start, s, false, extra: (t, p) =>
        {
            float on = Within(t, start, end), slow = MathF.Sin((t - start) * MathF.Tau * 0.75f);
            p[HeadYaw] += slow * 0.20f * on; p[ChestYaw] += slow * 0.08f * on;
            p[HeadRoll] += MathF.Sin(t * MathF.Tau * 6.5f) * 0.06f * on;
            p[Jaw] += MathF.Sin(t * MathF.Tau * 8) * 0.03f * on;
            p[Curl, Right] += (0.5f + 0.5f * MathF.Sin(t * MathF.Tau * 1.6f)) * 0.55f * on;
        });
    }

    // ---------------------------------------------------------------- down on all fours

    private void AllFours(Score s, float time, float low = 0)
    {
        float leg = _rig.Leg;
        s.Body(time, (HipsY, -leg * (0.50f + low)), (HipsZ, -leg * 0.20f), (HipsPitch, 0.80f), (HipsYaw, 0), (SpinePitch, 0.25f), (SpineRoll, 0), (ChestPitch, 0.10f), (ChestYaw, 0), (NeckPitch, 0), (HeadPitch, 0.05f), (HeadYaw, 0), (HeadRoll, 0.05f), (Jaw, 0), (HipsX, 0))
         .Limb(Both, time, (Hold, 1), (Curl, -0.25f), (KneeOut, 0.60f), (FootX, 0.10f), (FootYaw, 0.25f), (FootZ, 0), (FootY, 0), (FootPitch, 0), (Shrug, 0.12f));
    }

    /// <summary>Where the hands stand while it is down.</summary>
    private void Lean(Pulls p, int side) => (p[HandX, side], p[HandY, side], p[HandZ, side], p[HandPitch, side]) = (_rig.Knuckles.X * 1.05f, Floor, _rig.Leg * (side == 0 ? 0.52f : 0.42f), OpenHand);

    private Clip Crouch()
    {
        var s = new Score(this);
        s.Body(0.30f, (HeadPitch, 0.25f), (SpinePitch, 0.15f)).Limb(Both, 0.35f, (Hold, 0), (Swing, 0.4f), (Elbow, 0.2f)).Limb(Both, 0.12f, (FootX, 0), (FootZ, 0), (FootY, 0));
        AllFours(s, 0.95f, 0.05f);
        AllFours(s, 1.35f);
        return Once("Crouch", 1.35f, null, s, false, _ => [], (_, p) => { Lean(p, 0); Lean(p, 1); });
    }

    private Clip Crouching()
    {
        var s = new Score(this);
        AllFours(s, 0);
        return Once("Crouching", 4.8f, null, s, false, t => [_rig.Toe(0), _rig.Toe(1), _rig.Knuckle(0), _rig.Knuckle(1)], (t, p) =>
        {
            float u = t / 4.8f, breath = Wave(u * 3), turn = Geo.Smooth(0.10f, 0.16f, u) - 2 * Geo.Smooth(0.46f, 0.53f, u) + Geo.Smooth(0.84f, 0.92f, u);
            Lean(p, 0); Lean(p, 1);
            p[HipsY] += breath * 0.012f; p[ChestPitch] += breath * 0.04f; p[HipsX] += MathF.Sin(u * MathF.Tau) * 0.035f;
            p[HeadYaw] += turn * 0.50f; p[NeckYaw] += turn * 0.20f; p[HeadRoll] += turn * 0.30f; p[Jaw] += breath * 0.03f;
        }, loop: true);
    }

    /// <summary>From down there one hand comes after somebody, opens, closes, and drags back what it has.</summary>
    private Clip ReachOut()
    {
        float leg = _rig.Leg;
        var s = new Score(this);
        AllFours(s, 0);
        s.Body(0.45f, (HipsZ, -leg * 0.26f), (HeadPitch, 0.10f), (ChestYaw, -0.15f), (Jaw, 0));
        foreach (float t in new[] { 0.95f, 1.25f })
            s.Body(t, (HipsY, -leg * 0.50f), (HipsZ, 0), (HipsPitch, 0.82f), (SpinePitch, 0.12f), (ChestPitch, 0.02f), (ChestYaw, 0.30f), (SpineRoll, 0.05f), (HeadPitch, 0), (HeadRoll, 0.25f), (Jaw, 0.20f));
        s.Limb(Right, 1.05f, (Curl, -0.15f)).Limb(Right, 1.22f, (Curl, 1.0f)).Limb(Right, 1.6f, (Curl, 0.9f));
        AllFours(s, 2.2f);
        return Once("Reach", 2.2f, 1.12f, s, false, _ => [_rig.Toe(0), _rig.Toe(1), _rig.Knuckle(0)], (t, p) =>
        {
            Lean(p, 0); Lean(p, 1);
            float far = Geo.Smooth(0.35f, 0.98f, t) * (1 - Geo.Smooth(1.25f, 2.0f, t)), high = MathF.Sin(Geo.Clamp01((t - 0.3f) / 1.75f) * MathF.PI);
            p[HandZ, Right] += far * leg * 0.52f; p[HandY, Right] += high * high * leg * 0.24f; p[HandX, Right] -= far * _rig.Knuckles.X * 0.6f; p[HandPitch, Right] += far * -0.15f;
        });
    }

    private Clip Rise()
    {
        var s = new Score(this);
        AllFours(s, 0);
        s.Body(0.35f, (HeadPitch, -0.20f), (HipsY, -_rig.Leg * 0.54f));
        s.Limb(Both, 0.45f, (Hold, 1)).Limb(Both, 0.85f, (Hold, 0), (Swing, 0.35f), (Elbow, 0.1f), (Curl, 0.1f)).Limb(Left, 0.80f, (FootX, 0.10f)).Limb(Right, 1.05f, (FootX, 0.10f)).Limb(Left, 0.92f, (FootY, 0.06f)).Limb(Right, 1.18f, (FootY, 0.06f)).Limb(Left, 1.05f, (FootX, 0), (FootY, 0)).Limb(Right, 1.32f, (FootX, 0), (FootY, 0));
        s.Body(0.95f, (HipsY, -0.12f), (HipsZ, 0), (HipsPitch, 0.35f), (SpinePitch, 0.35f), (ChestPitch, 0.20f), (HeadPitch, 0.30f));
        s.Home(1.6f);
        return Once("Rise", 1.6f, null, s, false, _ => [], (_, p) => { Lean(p, 0); Lean(p, 1); });
    }

    /// <summary>Up a wall that stands just ahead of it. The game lifts it at the speed called climb.</summary>
    private Clip Climb()
    {
        const float cycle = 1.3f, stand = 0.66f;
        float leg = _rig.Leg, wall = _rig.Ball.Z + leg * 0.20f, step = leg * 0.42f, top = _rig.Joint("Neck").Y;
        return Make("Climb", true, cycle, 0, null, t =>
        {
            var p = _ready.Copy();
            float side = Wave(t - stand / 2);
            p[HipsZ] -= leg * 0.10f; p[HipsY] -= leg * 0.10f + Wave(2 * (t - stand / 2)) * 0.02f;
            p[HipsPitch] += 0.10f; p[SpinePitch] -= 0.12f; p[ChestPitch] -= 0.16f; p[NeckPitch] -= 0.35f; p[HeadPitch] = -0.55f;
            p[HipsX] -= side * 0.06f; p[HipsRoll] += side * 0.10f; p[SpineRoll] -= side * 0.20f; p[ChestYaw] += side * 0.10f; p[HeadYaw] += side * 0.15f;
            for (int s = 0; s < 2; s++)
            {
                var (along, u) = Path(Part(t - s * 0.5f), stand, step);
                float off = u > 0 ? MathF.Sin(u * MathF.PI) : 0;
                (p[FootX, s], p[FootY, s], p[FootZ, s]) = (0.14f + off * 0.05f, leg * 0.32f + along, wall - 0.05f - off * 0.12f - _rig.Ball.Z);
                (p[FootPitch, s], p[ToePitch, s], p[KneeOut, s], p[FootYaw, s]) = (-0.55f + off * 0.4f, -1.0f + off * 0.4f, 0.75f, 0.25f);
                var (hand, v) = Path(Part(t - 0.5f - s * 0.5f), stand, step);
                off = v > 0 ? MathF.Sin(v * MathF.PI) : 0;
                (p[Hold, s], p[HandX, s], p[HandY, s], p[HandZ, s]) = (1, _rig.Knuckles.X * 0.95f, top + leg * 0.16f + hand, wall - 0.03f - off * 0.16f);
                (p[HandPitch, s], p[Curl, s], p[Shrug, s]) = (-2.95f + off * 0.35f, 0.15f + off * 0.25f, hand / step * 0.35f + 0.1f);
            }
            return p;
        }, _ => []) with { Climb = step / (stand * cycle) * _scale / _slow };
    }
}

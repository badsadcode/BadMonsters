using static BadMonsters.Core.Bodies.Pull;

namespace BadMonsters.Core.Bodies;

/// <summary>The list of everything a brute can do, and its other ways of standing and getting about.</summary>
internal sealed partial class BruteMoves
{
    public Moves All()
    {
        List<(string, Func<Clip>)> all =
        [
            ("Idle", Idle), ("Idle2", LookAround), ("Idle3", _gaunt ? Twitch : Fidget),
            ("Walk", () => Loop("Walk", Walking())), ("Run", () => Loop("Run", Running())), ("Sprint", () => Loop("Sprint", Sprinting())), ("Sneak", () => Loop("Sneak", Sneaking())),
            ("WalkBack", () => Loop("WalkBack", Backing())), ("WalkLeft", () => Loop("WalkLeft", Siding(90))), ("WalkRight", () => Loop("WalkRight", Siding(-90))),
            ("TurnLeft", () => Turning("TurnLeft", 1)), ("TurnRight", () => Turning("TurnRight", -1)),
            ("Notice", Notice), ("Roar", _gaunt ? Scream : Roar), ("Threaten", Threaten),
        ];
        all.AddRange(_take switch
        {
            "glutton" => [("Attack", () => Swipe()), ("Attack2", () => BellyBump("Attack2")), ("Attack3", () => Bite("Attack3")), ("Eat", Eat)],
            "stalker" => [("Attack", () => Rake()), ("Attack2", () => Slash("Attack2")), ("Attack3", () => Bite("Attack3")), ("Leap", Leap)],
            _ => new List<(string, Func<Clip>)> { ("Attack", () => Slam()), ("Attack2", () => Swipe("Attack2")), ("Attack3", () => Stomp("Attack3")), ("Throw", Throw) },
        });
        if (_gaunt) all.AddRange([("Crouch", Crouch), ("Crouching", Crouching), ("Reach", ReachOut), ("Rise", Rise), ("Climb", Climb)]);
        all.AddRange(
        [
            ("Hit", () => Hit("Hit", 1)), ("HitBack", () => Hit("HitBack", -1)), ("HitLeft", () => HitSide("HitLeft", 1)), ("HitRight", () => HitSide("HitRight", -1)), ("Stagger", Stagger),
            ("Jump", Jump), ("Fall", Fall), ("Land", Land),
            ("LieDown", LieDown), ("Sleep", Sleep), ("WakeUp", WakeUp),
        ]);
        all.AddRange(_take switch
        {
            "glutton" => [("Death", () => FallBack()), ("Death2", () => FallForward("Death2", 0.36f, 0.30f))],
            "stalker" => [("Death", () => Crumple()), ("Death2", () => _gaunt ? FallBack("Death2", 0.16f, 0.10f, 1.1f) : FallBack("Death2", 0.40f, 0.75f, 0.7f))],
            _ => new List<(string, Func<Clip>)> { ("Death", () => FallForward()), ("Death2", () => FallBack("Death2", 0.45f, 0.75f, 0.2f)) },
        });
        return new(all);
    }

    // ---------------------------------------------------------------- getting about

    /// <summary>Arms too short to run on: it stays on two legs whatever its take would like.</summary>
    private bool Upright => _rig.ArmReach < 0.70f;

    private Gait Sprinting() => _take switch
    {
        _ when _gaunt => Gallop,
        "stalker" when Upright => Running() with { Cycle = 0.58f, Lean = 0.50f, Arms = 0.9f },
        "hauler" when Upright => new() { Cycle = 0.72f, Stand = 0.40f, Step = 1.0f, Lift = 0.22f, Heel = 0.7f, Toe = 0.15f, Width = 0.75f, Crouch = 0.10f, Bob = -0.04f, Sway = 0.05f, Drop = 0.08f, Twist = 0.2f, Counter = 0.25f, Lean = 0.40f, Arms = 0.8f, Late = 0.4f, Bend = 0.7f, Nod = 0.06f },
        // Everything it has, which is not much.
        "glutton" => Running() with { Cycle = 0.70f, Stand = 0.42f, Step = 0.92f, Lift = 0.22f, Lean = 0.24f, Arms = 0.85f, Bend = 1.0f, Sway = 0.06f, Drop = 0.12f, Crouch = 0.09f, Nod = 0.08f },
        // Down on all fours.
        "stalker" => new() { Cycle = 0.58f, Stand = 0.29f, Step = 1.05f, Other = 0.12f, Lift = 0.18f, Heel = 0.8f, Toe = 0.2f, Width = 0.7f, Crouch = 0.12f, Bob = -0.05f, Sway = 0, Drop = 0.02f, Twist = 0.05f, Counter = 0.03f, Lean = 1.0f, Arms = 0, Late = 0, Bend = 0, Out = 0.05f, Nod = 0,
            HandStand = 0.27f, HandLands = 0.50f, HandOther = 0.12f, HandAhead = 1.15f, Buck = 0.24f },
        _ => Running() with { Cycle = 0.66f, Stand = 0.30f, Step = 1.05f, HandStand = 0.28f, Lean = 0.60f, Buck = 0.22f, Lift = 0.24f, Bob = -0.07f },
    };

    private Gait Sneaking() => _take switch
    {
        _ when _gaunt => Creep,
        not "glutton" when Upright => Walking() with { Cycle = 1.8f, Stand = 0.66f, Step = 0.62f, Lift = 0.16f, Crouch = 0.20f, Bob = 0.01f, Lean = 0.40f, Arms = 0.12f, Bend = 0.4f, Nod = 0.01f },
        // Subtle, in its own opinion.
        "glutton" => new() { Cycle = 1.9f, Stand = 0.66f, Step = 0.58f, Lift = 0.24f, Heel = 0.35f, Toe = -0.25f, Width = 0.7f, Crouch = 0.13f, Bob = 0.03f, Sway = 0.12f, Drop = 0.06f, Twist = 0.10f, Counter = 0.05f, Lean = 0.22f, Arms = 0.12f, Late = 0.5f, Bend = 0.5f, Out = 0.04f, Nod = 0.02f },
        "stalker" => new() { Cycle = 1.9f, Stand = 0.70f, Step = 0.72f, Lift = 0.15f, Heel = 0.35f, Toe = 0.2f, Width = 0.8f, Crouch = 0.42f, Bob = 0.008f, Sway = 0.03f, Drop = 0.05f, Twist = 0.10f, Counter = 0.04f, Lean = 0.85f, Arms = 0, Late = 0, Bend = 0, Out = 0.05f, Nod = 0,
            HandStand = 0.70f, HandLands = 0.62f, HandOther = 0.5f, HandAhead = 1.05f },
        _ => new() { Cycle = 1.8f, Stand = 0.68f, Step = 0.66f, Lift = 0.13f, Heel = 0.35f, Toe = 0.1f, Width = 0.9f, Crouch = 0.22f, Bob = 0.01f, Sway = 0.05f, Drop = 0.05f, Twist = 0.10f, Counter = 0.05f, Lean = 0.55f, Arms = 0, Late = 0, Bend = 0, Out = 0.05f, Nod = 0,
            HandStand = 0.68f, HandLands = 0.60f, HandOther = 0.5f, HandAhead = 0.95f },
    };

    private Gait Backing() { var g = Walking(); return g with { Heading = 180, Cycle = g.Cycle * 1.08f, Step = g.Step * 0.72f, Heel = 0.30f, Lean = g.Lean + 0.05f, Crouch = g.Crouch + 0.03f, Arms = g.Arms * 0.6f, Width = MathF.Max(g.Width, 0.8f) }; }

    private Gait Siding(float heading)
    {
        // Feet that pass sideways must not meet: a step is shorter than the room between them.
        var g = Walking();
        return g with { Heading = heading, Cycle = g.Cycle * 0.92f, Step = MathF.Min(0.46f, 1.5f * _rig.Ball.X / _rig.Leg), Width = 1.12f, Heel = 0.15f, Out = 0, Crouch = g.Crouch + 0.05f, Lift = MathF.Min(g.Lift, 0.11f), Sway = 0.04f, Drop = 0.05f, Lean = g.Lean + 0.04f };
    }

    private Clip Turning(string name, float side) => _take switch
    {
        "glutton" => Spin(name, side, 1.30f, 0.62f, 0.10f), "stalker" => Spin(name, side, 0.95f, 0.85f, 0.15f), _ => Spin(name, side, 1.20f, 0.72f, 0.12f),
    };

    // ---------------------------------------------------------------- waiting

    /// <summary>Chest and shoulders go on breathing in everything that takes a while.</summary>
    private static void Breathe(Pulls p, float turns, float depth)
    {
        float breath = Wave(turns), late = Wave(turns - 0.12f);
        p[SpinePitch] += (breath - 1) * depth * 0.5f;
        p[ChestPitch] += (breath - 1) * depth;
        p[NeckPitch] -= (late - 0.73f) * depth * 0.8f;
        for (int s = 0; s < 2; s++) { p[Shrug, s] -= (breath - 1) * depth * 0.8f; p[Swing, s] += (late - 0.73f) * 0.03f; }
    }

    private float Belly => _rig.HipHeight + (_rig.Joint("Chest").Y - _rig.HipHeight) * 0.45f;
    /// <summary>Puts a hand on the body, this far out, this high, and this far in front of the skin.</summary>
    private void Lay(Pulls p, int side, float x, float y, float away) => (p[HandX, side], p[HandY, side], p[HandZ, side]) = (x, y, _rig.Front(x, y) + away);

    /// <summary>Hears something: a long look to one side, then to the other.</summary>
    private Clip LookAround()
    {
        float seconds = _take == "stalker" ? 5.2f : 6.4f, far = _take switch { "glutton" => 0.55f, "stalker" => 0.85f, _ => 0.60f }, u = seconds / 6.4f;
        var s = new Score(this);
        s.Body(0.5f * u, (HeadYaw, 0), (ChestYaw, 0), (HipsX, 0));
        s.Body(1.1f * u, (HeadYaw, far), (NeckYaw, far * 0.4f), (ChestYaw, far * 0.35f), (SpineYaw, far * 0.2f), (HipsX, 0.05f), (HeadPitch, -0.06f), (HeadRoll, 0));
        s.Body(2.3f * u, (HeadYaw, far * 1.05f), (NeckYaw, far * 0.4f), (ChestYaw, far * 0.38f), (SpineYaw, far * 0.2f), (HipsX, 0.05f), (HeadPitch, 0.04f), (HeadRoll, _take == "stalker" ? 0.35f : 0.12f));
        s.Body(3.3f * u, (HeadYaw, -far * 0.9f), (NeckYaw, -far * 0.4f), (ChestYaw, -far * 0.32f), (SpineYaw, -far * 0.2f), (HipsX, -0.05f), (HeadPitch, -0.04f), (HeadRoll, -0.05f));
        s.Body(4.6f * u, (HeadYaw, -far), (NeckYaw, -far * 0.4f), (ChestYaw, -far * 0.36f), (SpineYaw, -far * 0.2f), (HipsX, -0.05f), (HeadPitch, 0.06f), (HeadRoll, _take == "stalker" ? -0.35f : -0.10f));
        s.Home(5.9f * u);
        return Once("Idle2", seconds, null, s, false, extra: (t, p) => Breathe(p, t / seconds * 3, 0.04f), loop: true);
    }

    private Clip Fidget()
    {
        var s = new Score(this);
        if (_take == "glutton")
        {
            // Scratches its belly and is pleased with it.
            s.Body(0.8f, (HipsPitch, -0.04f), (SpinePitch, -0.06f), (HeadPitch, 0.25f), (HeadYaw, -0.15f), (HeadRoll, 0), (Jaw, 0)).Limb(Right, 0.8f, (Touch, 1), (Curl, 0.3f));
            s.Body(3.0f, (HipsPitch, -0.04f), (SpinePitch, -0.06f), (HeadPitch, 0.25f), (HeadYaw, -0.15f), (HeadRoll, 0)).Limb(Right, 3.0f, (Touch, 1), (Curl, 0.3f));
            s.Body(3.5f, (HeadPitch, -0.30f), (HeadRoll, 0.15f), (Jaw, 0.35f));
            s.Home(4.6f);
            return Once("Idle3", 5.0f, null, s, false, extra: (t, p) =>
            {
                Breathe(p, t / 5 * 2, 0.045f);
                float on = Geo.Smooth(0.7f, 1.0f, t) - Geo.Smooth(2.8f, 3.1f, t), scratch = MathF.Sin(t * MathF.Tau * 2.4f) * on;
                Lay(p, Right, 0.20f + scratch * 0.03f, Belly + scratch * 0.07f, 0.10f);
                p[Curl, Right] += scratch * 0.3f;
            }, loop: true);
        }
        if (_take == "stalker")
        {
            // Scents the air, head high, then low over the ground.
            s.Body(0.7f, (HipsY, 0.04f), (SpinePitch, -0.10f), (HeadPitch, -0.45f), (NeckPitch, -0.15f), (HeadYaw, 0.2f), (Jaw, 0.08f), (HipsPitch, 0), (HipsZ, 0));
            s.Body(1.6f, (HeadPitch, -0.50f), (HeadYaw, -0.25f), (HipsY, 0.04f), (SpinePitch, -0.10f), (NeckPitch, -0.15f), (HipsPitch, 0), (HipsZ, 0));
            s.Body(2.6f, (HipsY, -0.30f), (HipsZ, -0.12f), (HipsPitch, 0.38f), (SpinePitch, 0.28f), (NeckPitch, 0.25f), (HeadPitch, 0.35f), (HeadYaw, 0.15f)).Limb(Both, 2.6f, (Swing, 0.25f), (Spread, 0.2f), (Elbow, -0.2f));
            s.Body(3.5f, (HipsY, -0.32f), (HipsZ, -0.10f), (HipsPitch, 0.40f), (SpinePitch, 0.28f), (NeckPitch, 0.25f), (HeadPitch, 0.25f), (HeadYaw, -0.35f)).Limb(Both, 3.5f, (Swing, 0.25f), (Spread, 0.2f), (Elbow, -0.2f));
            s.Home(4.5f);
            return Once("Idle3", 4.8f, null, s, false, extra: (t, p) =>
            {
                Breathe(p, t / 4.8f * 2, 0.028f);
                float on = Geo.Smooth(0.6f, 0.8f, t) - Geo.Smooth(3.4f, 3.7f, t);
                p[HeadPitch] += MathF.Max(0, MathF.Sin(t * MathF.Tau * 2.5f)) * 0.05f * on;
            }, loop: true);
        }
        // Rests on its knuckles, as heavy apes do, and grumbles.
        float ahead = _rig.Knuckles.Z + _rig.Leg * 0.75f;
        foreach (float t in new[] { 1.1f, 3.9f })
            s.Body(t, (HipsY, -0.18f), (HipsZ, -0.10f), (HipsPitch, 0.42f), (SpinePitch, 0.22f), (HeadPitch, 0.02f), (HeadYaw, t < 2 ? 0.25f : -0.3f), (Jaw, 0.05f)).Limb(Both, t, (Hold, 1), (HandX, _rig.Knuckles.X), (HandY, HandFloor), (HandZ, ahead), (Curl, 0.7f));
        s.Limb(Both, 4.5f, (Hold, 0)).Home(5.3f);
        return Once("Idle3", 5.6f, null, s, false, extra: (t, p) =>
        {
            Breathe(p, t / 5.6f * 2, 0.04f);
            for (int i = 0; i < 2; i++) if (p[Hold, i] > 0) (p[HandX, i], p[HandZ, i]) = (_rig.Knuckles.X, ahead);
        }, loop: true);
    }
}

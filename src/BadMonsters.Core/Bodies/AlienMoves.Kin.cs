using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// What the later kinds of the hive have in common: they all go on six legs, three at a time. Written once, with lengths as parts of
/// how high their hips are and times for a middling pace, so that a mite and a broodmother can use it. What makes each kind itself,
/// how it fights, waits and shows off, is in a file of its own and goes over this.
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>How long their middle legs are, stretched, in metres of their sculptures.</summary>
    private static readonly Dictionary<string, float> KinLeg = new() { ["mite"] = 0.683f, ["burrower"] = 1.099f, ["weaver"] = 1.800f, ["mirrorback"] = 1.404f, ["choir"] = 1.618f, ["broodmother"] = 4.050f, ["wirewasp"] = 1.145f };

    /// <summary>How one kind goes about.</summary>
    /// <param name="Unit">How high its hips are, in metres of the sculpture.</param>
    /// <param name="Pace">How much slower than a middling bug it is.</param>
    /// <param name="Low">How far it sinks to lie on the ground, in units.</param>
    /// <param name="Breath">What never stops. Its time runs from 0 to 1 through a loop, so only whole waves close it.</param>
    private sealed record Manner(float Unit, float Pace, float Low, Action<float, Stance> Breath)
    {
        /// <summary>Seconds, how long a foot stands, how far a step goes and how high, in units.</summary>
        public required (float Cycle, float Stand, float Step, float Lift, float Bob, float Sink) Walk { get; init; }
        public required (float Cycle, float Stand, float Step, float Lift, float Bob, float Sink) Run { get; init; }
        public required (float Cycle, float Stand, float Step, float Lift, float Bob, float Sink) Sprint { get; init; }
        /// <summary>What it does while it goes, more the faster it is: 1 walking, 2 running, 3 with all it has.</summary>
        public Action<float, Stance, float> Going { get; init; } = (_, _, _) => { };
        /// <summary>Spread out, to look large.</summary>
        public (string, float)[] Open { get; init; } = [];
        /// <summary>Drawn in, before something or against something.</summary>
        public (string, float)[] Shut { get; init; } = [];
        /// <summary>Dead: what hangs, on top of what falls by itself.</summary>
        public (string, float)[] Dead { get; init; } = [];
        /// <summary>How far it tips when it rears or ducks. Something long tips less.</summary>
        public float Tips { get; init; } = 1;
        /// <summary>Whether it can leave the ground by itself.</summary>
        public bool Jumps { get; init; } = true;
        /// <summary>How far over it lies when it has died on its side.</summary>
        public float Tip { get; init; } = 0.42f;
        /// <summary>How far its feet are apart when it lies, as a part of how far out they stand.</summary>
        public float Wide { get; init; } = 0.12f;
    }

    private static void Pull(Stance s, (string, float)[] pulls, float by) { foreach (var (n, v) in pulls) s.Add(n, v * by); }
    private static (string, float)[] Times((string, float)[] pulls, float by) => [.. pulls.Select(p => (p.Item1, p.Item2 * by))];

    /// <summary>All feet outward by a part of how far out they stand, and up, in units.</summary>
    private (string, float)[] Paws(Manner m, float by, float up = 0, float free = 0) =>
        [.. _rig.Legs.SelectMany(l => { var at = _rig.FootAt(l); return new[] { (l + ".X", at.X * by / m.Unit), (l + ".Z", (at.Z - _rig.Joint("Body").Z) * by / m.Unit), (l + ".Y", up), (l + ".Free", free) }; })];

    private Score Kin(Manner m) => new(this, m.Pace, m.Unit);
    /// <summary>A movement that happens once. Times and lengths as in its score, and the time given to <paramref name="extra"/> too.</summary>
    private Clip Act(Manner m, string name, float seconds, float? contact, Score score, Action<float, Stance>? extra = null, bool digs = false) =>
        Once(name, seconds * m.Pace, contact * m.Pace, score, (t, s) => { m.Breath(0, s); Unbreath(m, s); extra?.Invoke(t / m.Pace, s); }, digs: digs);
    /// <summary>Takes back the breath of the first moment. Movements that happen once start from a pose, not from a breath.</summary>
    private void Unbreath(Manner m, Stance s) { var still = _ready.Copy(); m.Breath(0, still); for (int i = 0; i < s.Values.Length; i++) s.Values[i] -= still.Values[i] - _ready.Values[i]; }

    private Clip Be(Manner m, string name, float seconds, Action<float, Stance> body, bool grounded = false) => Stay(name, seconds * m.Pace, (t, s) => { m.Breath(t, s); body(t, s); }, grounded);

    /// <summary>A gait of three legs at a time.</summary>
    private static Gait Tread(Manner m, (float Cycle, float Stand, float Step, float Lift, float Bob, float Sink) g, float haste, Action<float, Stance>? more = null) => new(g.Cycle * m.Pace, g.Stand, g.Step * m.Unit, g.Lift * m.Unit, Tripods, (t, s) =>
    {
        float twice = 2 * (t - g.Stand / 2), turn = t * MathF.Tau;
        m.Breath(t, s);
        s["Y"] += (g.Sink - g.Bob * Wave(twice)) * m.Unit; s["Pitch"] += g.Bob * 0.30f * m.Tips * MathF.Sin(twice * MathF.Tau); s["Roll"] += g.Bob * 0.30f * Wave(t - g.Stand / 2); s["Yaw"] += 0.030f * m.Tips * MathF.Sin(turn);
        m.Going(t, s, haste);
        more?.Invoke(t, s);
    }) { Tip = 0.2f };

    private (string, Func<Clip>)[] KinMoves(Manner m, (string Name, Func<Clip> Make)[] own)
    {
        float u = m.Unit, tips = m.Tips;
        var (w, r) = (m.Walk, m.Run);
        (string, float)[] down = [("Y", -m.Low), .. Paws(m, m.Wide)];
        (string, float)[] air = [("Pitch", -0.08f * tips), .. Times(m.Open, 0.5f), .. Paws(m, -0.10f, 0.25f, 1)];
        void Lies(Stance s) { foreach (var (n, v) in down) s[n] += v * (n == "Y" || n.EndsWith(".X") || n.EndsWith(".Y") || n.EndsWith(".Z") ? u : 1); }
        Clip Side(string name, float side) => Act(m, name, 0.65f, null, Kin(m).At(0.07f, [("X", -0.20f * side), ("Roll", 0.13f * side * tips), .. Times(m.Open, 0.35f)]).At(0.21f, [("X", -0.24f * side), ("Roll", -0.05f * side * tips), ("Y", -0.14f), .. Times(m.Shut, 0.5f)]).Home(0.65f));
        // Which legs give way first.
        void Twitch(Stance s, float t, float from, float to, float much) { float on = Within(t, from, to, 0.3f); for (int i = 0; i < 6; i++) { s[_rig.Legs[i] + ".Y"] += much * u * on * MathF.Max(0, MathF.Sin(t * 19 + i * 1.9f)); s[_rig.Legs[i] + ".Z"] += much * 0.7f * u * on * MathF.Sin(t * 15 + i * 2.6f); } }
        // Legs under it slide outward and lie flat, those in the air draw in.
        (string, float)[] Fold(float by) => [.. _rig.Legs.SelectMany(l =>
        {
            var at = _rig.FootAt(l);
            float x = at.X / u, z = (at.Z - _rig.Joint("Body").Z) / u;
            return l[^1] == 'R' ? new[] { (l + ".X", x * 0.10f * by - 0.30f), (l + ".Z", z * 0.12f * by), (l + ".Y", 0.01f) } : [(l + ".X", -x * 0.45f * by), (l + ".Z", -z * 0.30f * by), (l + ".Y", 0.18f * by), (l + ".Free", MathF.Min(1, by * 2))];
        })];
        void Scatter(Stance s, float by) { for (int i = 0; i < 6; i++) { s[_rig.Legs[i] + ".X"] += Astray[i].X * by * u; s[_rig.Legs[i] + ".Z"] += Astray[i].Z * by * u; } }

        (string Name, Func<Clip> Make)[] common =
        [
            ("Idle", () => Be(m, "Idle", 3.6f, (t, s) => { float look = Within(t, 0.10f, 0.40f, 0.08f) - Within(t, 0.56f, 0.86f, 0.08f); s["Yaw"] += 0.06f * tips * look; s["Roll"] += 0.02f * look; Tap(t, s, "legFL", 0.44f, 0.08f, 0.10f * u); Tap(t, s, "legBR", 0.90f, 0.08f, 0.09f * u); })),
            ("Walk", () => Go("Walk", Tread(m, w, 1))), ("Run", () => Go("Run", Tread(m, r, 2))), ("Sprint", () => Go("Sprint", Tread(m, m.Sprint, 3))),
            ("Sneak", () => Go("Sneak", Tread(m, (w.Cycle * 2.1f, 0.70f, w.Step * 0.75f, w.Lift * 0.8f, w.Bob * 0.4f, w.Sink - 0.22f * MathF.Min(1, m.Low)), 0.5f, (_, s) => Pull(s, m.Shut, 0.35f)))),
            ("WalkBack", () => Go("WalkBack", Tread(m, w with { Step = w.Step * 0.85f }, 0.8f, (_, s) => Pull(s, m.Open, 0.20f)) with { Heading = 180 })),
            ("WalkLeft", () => Go("WalkLeft", Tread(m, w with { Step = w.Step * 0.72f }, 0.8f, (_, s) => s["Roll"] -= 0.035f) with { Heading = 90 })),
            ("WalkRight", () => Go("WalkRight", Tread(m, w with { Step = w.Step * 0.72f }, 0.8f, (_, s) => s["Roll"] += 0.035f) with { Heading = -90 })),
            // Home with somebody: it leans back against the load, and is pulled down at every step.
            ("Drag", () => Go("Drag", Tread(m, (w.Cycle * 1.12f, w.Stand, w.Step, w.Lift, w.Bob * 1.6f, w.Sink - 0.05f), 1, (t, s) => { s["Pitch"] -= 0.05f * tips; s["Yaw"] += 0.03f * MathF.Sin(t * MathF.Tau); Pull(s, m.Open, 0.15f); }))),
            ("TurnLeft", () => Turning("TurnLeft", 1, w.Cycle * m.Pace * 0.9f, w.Stand, 0.50f, w.Lift * u, Tripods, (t, s) => { m.Breath(t, s); s["Y"] += (w.Sink - w.Bob * Wave(2 * t)) * u; m.Going(t, s, 0.6f); })),
            ("TurnRight", () => Turning("TurnRight", -1, w.Cycle * m.Pace * 0.9f, w.Stand, 0.50f, w.Lift * u, Tripods, (t, s) => { m.Breath(t, s); s["Y"] += (w.Sink - w.Bob * Wave(2 * t)) * u; m.Going(t, s, 0.6f); })),
            ("Notice", () => Act(m, "Notice", 1.2f, null, Kin(m).At(0.14f, [("Y", -0.13f), .. Times(m.Shut, 0.6f)]).At(0.36f, [("Y", 0.16f), ("Pitch", -0.16f * tips), .. Times(m.Open, 0.45f)]).At(0.78f, [("Y", 0.13f), ("Pitch", -0.13f * tips), .. Times(m.Open, 0.35f)]).Home(1.2f))),
            ("Roar", () => Act(m, "Roar", 2.3f, 0.60f, Kin(m)
                .At(0.36f, [("Y", -0.26f), ("Z", -0.10f), ("Pitch", 0.08f * tips), .. Times(m.Shut, 1)]).At(0.64f, [("Y", 0.20f), ("Z", -0.10f), ("Pitch", -0.30f * tips), .. m.Open]).At(1.60f, [("Y", 0.16f), ("Z", -0.10f), ("Pitch", -0.26f * tips), .. Times(m.Open, 0.92f)]).Home(2.3f),
                (t, s) => { float on = Within(t, 0.6f, 1.7f); s["Yaw"] += 0.04f * MathF.Sin(t * 8) * on; s["Roll"] += 0.012f * MathF.Sin(t * 46) * on; })),
            ("Threaten", () => Act(m, "Threaten", 2.1f, null, Kin(m)
                .At(0.30f, [("Y", 0.08f), ("Pitch", -0.16f * tips), .. Times(m.Open, 0.8f)]).At(0.60f, [("Z", 0.26f), ("Y", -0.05f), ("Pitch", 0), .. Times(m.Shut, 0.5f)]).At(0.95f, [("Z", 0), ("Y", 0.08f), ("Yaw", 0.10f * tips), ("Pitch", -0.15f * tips), .. Times(m.Open, 0.8f)])
                .At(1.25f, [("Z", 0.26f), ("Y", -0.05f), ("Yaw", -0.05f * tips), ("Pitch", 0), .. Times(m.Shut, 0.5f)]).At(1.60f, [("Z", -0.04f), ("Yaw", 0), .. Times(m.Open, 0.4f)]).Home(2.1f))),
            ("Eat", () => Be(m, "Eat", 2.2f, (t, s) => { s["Y"] -= 0.22f * MathF.Min(1, m.Low) * u; s["Pitch"] += (0.08f + 0.03f * Wave(t * 4)) * tips; s["Yaw"] += 0.05f * tips * MathF.Sin(t * MathF.Tau); Pull(s, m.Open, 0.20f + 0.16f * MathF.Sin(t * MathF.Tau * 4)); })),
            ("Hit", () => Act(m, "Hit", 0.65f, null, Kin(m).At(0.07f, [("Z", -0.22f), ("Pitch", -0.13f * tips), .. Times(m.Open, 0.4f)]).At(0.21f, [("Z", -0.26f), ("Pitch", 0.03f * tips), ("Y", -0.15f), .. Times(m.Shut, 0.5f)]).Home(0.65f))),
            ("HitBack", () => Act(m, "HitBack", 0.65f, null, Kin(m).At(0.07f, [("Z", 0.22f), ("Pitch", 0.11f * tips), .. Times(m.Open, 0.4f)]).At(0.21f, [("Z", 0.26f), ("Pitch", -0.02f * tips), ("Y", -0.15f), .. Times(m.Shut, 0.5f)]).Home(0.65f))),
            ("HitLeft", () => Side("HitLeft", 1)), ("HitRight", () => Side("HitRight", -1)),
            ("Stagger", () => Act(m, "Stagger", 1.7f, null, Kin(m)
                .At(0.12f, [("Z", -0.26f), ("Pitch", -0.17f * tips), ("Roll", 0.07f * tips), .. Times(m.Open, 0.6f)]).Step("legBL", 0.10f, 0.28f, 0.08f, -0.32f, 0.20f).Step("legBR", 0.22f, 0.40f, -0.08f, -0.32f, 0.20f)
                .At(0.46f, [("Z", -0.34f), ("X", 0.14f), ("Pitch", 0.05f * tips), ("Y", -0.26f), ("Roll", -0.10f * tips), .. Times(m.Shut, 0.6f)]).At(0.82f, ("X", -0.10f), ("Z", -0.26f), ("Y", -0.22f), ("Roll", 0.07f * tips))
                .Step("legBL", 0.95f, 1.12f, 0, 0, 0.18f).Step("legBR", 1.12f, 1.29f, 0, 0, 0.18f).At(1.25f, ("X", 0.02f), ("Z", -0.06f), ("Y", -0.06f), ("Roll", 0)).Home(1.7f))),
            ("Jump", () => Act(m, "Jump", 0.60f, 0.32f, Kin(m).At(0.20f, [("Y", -0.32f), ("Pitch", 0), .. Paws(m, 0), .. Times(m.Shut, 0.4f)]).At(0.34f, [("Y", 0.28f), ("Pitch", -0.10f * tips), .. Paws(m, 0)]).At(0.60f, [.. air, ("Y", 0.12f)]))),
            ("Fall", () => Make("Fall", true, 0.9f * m.Pace, default, null, t =>
            {
                var s = _ready.Copy();
                foreach (var (n, v) in air) s.Add(n, v * (n.EndsWith(".X") || n.EndsWith(".Y") || n.EndsWith(".Z") ? u : 1));
                s["Y"] += 0.12f * u; s["Roll"] += 0.05f * tips * Wave(t); s["Pitch"] += 0.04f * tips * Wave(t + 0.25f);
                for (int i = 0; i < 6; i++) { s[_rig.Legs[i] + ".Y"] += 0.12f * u * Wave(t * 2 + i / 6f); s[_rig.Legs[i] + ".Z"] += 0.10f * u * Wave(t * 2 + i / 6f + 0.25f); }
                return s;
            }, (_, _) => [], false, new(0, -5, 0))),
            ("Land", () => Act(m, "Land", 0.85f, 0.08f, Kin(m).At(0, [.. air, ("Y", 0.12f)]).At(0.08f, [.. Paws(m, 0), ("Y", 0.05f)]).At(0.24f, [("Y", -0.34f), ("Pitch", 0.03f * tips), .. Times(m.Shut, 0.6f)]).At(0.52f, ("Y", -0.06f)).Home(0.85f))),
            ("LieDown", () => Act(m, "LieDown", 1.8f, null, Kin(m).At(0.6f, [("Y", -m.Low * 0.5f), ("Pitch", -0.03f * tips), .. Times(m.Shut, 0.3f)]).At(1.8f, [.. Times(m.Shut, 0.6f), ("Pitch", 0), .. down]), (t, s) => { foreach (var l in _rig.Legs) s[l + ".Y"] += 0.012f * u * Within(t, 0.01f, 1.79f, 0.1f); })),
            ("Sleep", () => Stay("Sleep", 4.6f * m.Pace, (t, s) => { Lies(s); Pull(s, m.Shut, 0.6f); s["Y"] += 0.03f * u * (0.5f - 0.5f * Wave(t)); }, true)),
            ("WakeUp", () => Act(m, "WakeUp", 1.3f, null, Kin(m).At(0, [.. Times(m.Shut, 0.6f), .. down]).At(0.25f, [("Y", -m.Low * 0.92f), .. Times(m.Open, 0.3f)]).At(0.70f, [("Y", 0.10f), ("Pitch", -0.07f * tips), .. Paws(m, 0.02f), .. Times(m.Open, 0.15f)]).Home(1.3f), (t, s) => { foreach (var l in _rig.Legs) s[l + ".Y"] += 0.012f * u * Within(t, 0, 1.29f, 0.05f); })),
            // The front gives way first, and the rest follows.
            ("Death", () => Act(m, "Death", 2.4f, 1.0f, Kin(m)
                .At(0.16f, [("Pitch", -0.18f * tips), ("Y", 0.10f), ("Roll", 0), ("Limp", 0), .. Times(m.Open, 0.9f), .. Paws(m, 0)]).At(0.55f, [("Pitch", 0.17f * tips), ("Y", -m.Low * 0.45f), ("Z", 0.10f), ("Roll", 0.08f * tips), ("Limp", 0.3f), .. Times(m.Open, 0.5f), .. Paws(m, 0, 0.01f)])
                .At(1.00f, [("Pitch", 0.03f * tips), ("Y", -m.Low - 0.08f), ("Roll", -0.04f * tips), ("Limp", 0.8f), .. Paws(m, 0.12f, 0.01f, 1)]).At(1.16f, ("Y", -m.Low + 0.05f)).At(1.36f, ("Y", -m.Low - 0.08f)).At(2.0f, [("Limp", 1), ("Roll", 0.02f), .. m.Dead, .. Paws(m, m.Wide + 0.10f, 0.01f, 1)]).At(2.4f, Paws(m, m.Wide + 0.06f, 0.01f, 1)),
                (t, s) => { Twitch(s, t, 1.1f, 2.0f, 0.08f); Scatter(s, 0.5f * Geo.Smooth(0.9f, 1.8f, t)); })),
            // One side gives way: it falls on its edge, and the legs in the air fold up.
            ("Death2", () => Act(m, "Death2", 2.7f, 0.85f, Kin(m)
                .At(0.14f, [("Roll", -0.08f), ("X", 0.06f), ("Y", 0.06f), ("Limp", 0), .. Times(m.Open, 0.9f), .. Paws(m, 0)]).At(0.50f, [("Roll", 0.16f), ("X", -0.14f), ("Y", -m.Low * 0.35f), .. Paws(m, 0, 0.01f)])
                .At(0.85f, [("Roll", m.Tip), ("X", -0.30f), ("Y", -m.Low), ("Limp", 0.8f), .. Fold(0.5f)]).At(1.02f, ("Roll", m.Tip * 0.75f)).At(1.25f, [("Roll", m.Tip * 1.05f), .. Times(m.Open, 0.3f)]).At(1.5f, ("Roll", m.Tip * 0.95f)).At(2.2f, [("Limp", 1), .. m.Dead, .. Fold(1.1f)]).At(2.7f, Fold(1)),
                (t, s) => { float on = Within(t, 0.9f, 2.1f, 0.3f); for (int i = 0; i < 6; i++) if (_rig.Legs[i][^1] == 'L') { s[_rig.Legs[i] + ".Y"] += 0.14f * u * on * MathF.Sin(t * 17 + i * 1.9f); s[_rig.Legs[i] + ".Z"] += 0.12f * u * on * MathF.Sin(t * 13 + i * 2.6f); } })),
        ];
        var mine = own.Select(o => o.Name).ToHashSet();
        return [.. common.Where(c => !mine.Contains(c.Name) && (m.Jumps || c.Name != "Jump")), .. own];
    }
}

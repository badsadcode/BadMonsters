using System.Numerics;
using static BadMonsters.Core.Bodies.Pull;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// How brutes move. This file: the shared machinery of standing and walking; what makes each take its own is in .Takes.
/// Times are for a monster of its designed height. Twice as tall swings its limbs by the square root of two slower, as pendulums do.
/// </summary>
internal sealed partial class BruteMoves
{
    /// <summary>One way of walking. Lengths are parts of the length of the leg, angles in radians.</summary>
    private sealed record Gait
    {
        /// <summary>Seconds for a step of each foot, and the part of it that a foot stands.</summary>
        public float Cycle = 1.2f, Stand = 0.62f;
        /// <summary>How far the body travels over a standing foot.</summary>
        public float Step = 0.8f;
        /// <summary>When the right foot follows the left, as part of the cycle.</summary>
        public float Other = 0.5f;
        public float Lift = 0.12f, Heel = 0.5f, Toe = 0.2f, Width = 0.8f;
        public float Crouch = 0.03f, Bob = 0.025f, Sway = 0.05f, Drop = 0.05f, Twist = 0.12f, Counter = 0.2f, Nod = 0.03f;
        public float Lean = 0.05f, Arms = 0.35f, Late = 0.35f, Bend = 0.25f, Out = 0.03f;
        /// <summary>For running on knuckles: when the hands land, how long they stand and how far ahead of the feet. None if 0.</summary>
        public float HandStand, HandLands = 0.5f, HandOther = 0.1f, HandAhead = 0.5f, Buck;
        /// <summary>How far the arms trail behind.</summary>
        public float Trail;
        /// <summary>Which way it goes, in degrees to its left.</summary>
        public float Heading;
    }

    private readonly BruteRig _rig;
    private readonly string _take;
    private readonly bool _gaunt;
    private readonly float _scale, _slow;
    private readonly Pulls _ready;

    public BruteMoves(Recipe recipe, Sculpture body, Level skin)
    {
        _rig = new(body, skin);
        _gaunt = recipe.Take == "wailer";
        // The wailer has the temper of the stalker, wherever it has none of its own.
        (_take, _scale) = (_gaunt ? "stalker" : recipe.Take, body.Scale);
        _slow = MathF.Sqrt(recipe[Body.Height] / recipe.Design.Height);
        _ready = Ready();
    }


    // ---------------------------------------------------------------- from pulls to clips

    private Clip Make(string name, bool loop, float seconds, float speed, float? contact, Func<float, Pulls> at, Func<float, IEnumerable<int>> planted, bool grounded = false, float heading = 0)
    {
        seconds *= _slow;
        int count = Math.Max(2, (int)MathF.Round(seconds * 30) + (loop ? 0 : 1));
        float Time(int i) => i / (float)(loop ? count : count - 1);
        var pulls = Enumerable.Range(0, count).Select(i => at(Time(i))).ToArray();
        var frames = _rig.Solve(pulls, loop, grounded, new Vector3(MathF.Sin(heading * MathF.PI / 180), 0, MathF.Cos(heading * MathF.PI / 180)) * speed).Select(f => f with { Shift = f.Shift * _scale }).ToArray();
        return new(name, loop, seconds, speed * _scale / _slow, contact * _slow, _rig.Mover, frames, [.. Enumerable.Range(0, count).Select(i => planted(Time(i)).ToArray())]);
    }

    private static float Wave(float turns) => MathF.Cos(turns * MathF.Tau);
    private static float Part(float v) => v - MathF.Floor(v);

    /// <summary>Where something that stands and swings is along its way: from half a step ahead to half a step behind and back.</summary>
    internal static (float Along, float Swing) Path(float phase, float stand, float step)
    {
        if (phase < stand) return (step * (0.5f - phase / stand), -1);
        float u = (phase - stand) / (1 - stand), u2 = u * u, u3 = u2 * u, pace = -step / stand * (1 - stand);
        // Leaves and arrives at the speed of the ground, so nothing jerks.
        return (-step / 2 * (2 * u3 - 3 * u2 + 1) + pace * (u3 - 2 * u2 + u) + step / 2 * (3 * u2 - 2 * u3) + pace * (u3 - u2), u);
    }

    private Clip Loop(string name, Gait g)
    {
        // Short arms only reach the ground from a lower back.
        if (g.HandStand > 0) g = g with { Lean = g.Lean + Math.Clamp((0.82f - _rig.ArmReach) * 3.5f, -0.2f, 0.7f) };
        float ahead = MathF.Cos(g.Heading * MathF.PI / 180), aside = MathF.Sin(g.Heading * MathF.PI / 180);
        float leg = _rig.Leg, step = g.Step * leg, hand = step * (g.HandStand > 0 ? g.HandStand / g.Stand : 0);
        float[] offset = [0, g.Other], lands = [g.HandLands, g.HandLands + g.HandOther];
        return Make(name, true, g.Cycle, step / (g.Stand * g.Cycle), null, t =>
        {
            var p = _ready.Copy();
            float middle = g.Stand / 2, half = g.Other / 2;
            // Side to side goes with the left foot, up and down with both.
            float side = Wave(t - middle), both = g.Other > 0.4f ? Wave(2 * (t - middle)) : Wave(t - middle - half);
            p[HipsX] += side * g.Sway * leg;
            p[HipsY] += (both * g.Bob - g.Crouch) * leg;
            p[HipsZ] += (g.Other > 0.4f ? Wave(2 * (t - middle) - 0.2f) : 0) * g.Bob * 0.4f * leg;
            p[HipsRoll] += side * g.Drop;
            p[HipsYaw] -= Wave(t) * g.Twist * ahead;
            p[HipsPitch] += g.Lean * 0.6f;
            p[SpineYaw] += ahead * Wave(t - 0.03f) * (g.Twist + g.Counter) * 0.5f;
            p[ChestYaw] += ahead * Wave(t - 0.06f) * (g.Twist + g.Counter) * 0.5f;
            p[SpineRoll] -= side * g.Drop * 0.8f;
            p[ChestRoll] -= Wave(t - middle - 0.05f) * g.Drop * 0.8f;
            p[SpinePitch] += g.Lean * 0.4f - Wave(2 * (t - middle) - 0.12f) * g.Nod;
            p[HeadPitch] += Wave(2 * (t - middle) - 0.25f) * g.Nod;
            if (g.Buck != 0)
            {
                // The back folds when the feet reach forward and stretches when they push.
                float fold = Wave(t - g.HandLands + 0.02f);
                p[HipsPitch] += fold * g.Buck;
                p[SpinePitch] -= Wave(t - g.HandLands - 0.12f) * g.Buck * 0.7f;
                p[HeadPitch] += Wave(t - g.HandLands - 0.15f) * g.Buck * 0.25f;
            }
            for (int s = 0; s < 2; s++)
            {
                float phase = Part(t - offset[s]);
                var (along, u) = Path(phase, g.Stand, step);
                p[FootZ, s] = along * ahead + _rig.HipHeight * 0.02f;
                p[FootX, s] = -_rig.Ball.X * (1 - g.Width) + along * aside * (s == 0 ? 1 : -1) + (u > 0 ? MathF.Sin(u * MathF.PI) * g.Out * leg : 0);
                if (ahead < 0.5f)
                {
                    // Going back or aside the foot lands on its toes and then settles on the heel.
                    if (u > 0) p[FootY, s] = MathF.Pow(MathF.Sin(u * MathF.PI), 1.3f) * g.Lift * leg;
                    p[FootPitch, s] = g.Heel * (u < 0 ? 1 - Geo.Smooth(0, 0.35f, phase / g.Stand) : Geo.Smooth(0, 0.7f, u));
                }
                else if (u < 0)
                {
                    float heel = Geo.Smooth(0.55f, 1.05f, phase / g.Stand) * g.Heel;
                    p[FootPitch, s] = heel;
                }
                else
                {
                    p[FootY, s] = MathF.Pow(MathF.Sin(MathF.Pow(u, 0.85f) * MathF.PI), 1.3f) * g.Lift * leg;
                    float start = Geo.Smooth(0.55f, 1.05f, 1) * g.Heel;
                    p[FootPitch, s] = Geo.Lerp(start * (1 + MathF.Sin(MathF.Min(1, u * 2.5f) * MathF.PI) * 0.35f), 0, Geo.Smooth(0.1f, 0.7f, u)) - MathF.Sin(Geo.Clamp01((u - 0.45f) / 0.55f) * MathF.PI) * g.Toe;
                    p[ToePitch, s] = MathF.Sin(MathF.Min(1, u * 1.6f) * MathF.PI) * 0.45f * g.Heel - MathF.Sin(Geo.Clamp01((u - 0.45f) / 0.55f) * MathF.PI) * g.Toe * 1.2f;
                }
                // The arm goes with the other leg, the forearm later still.
                float swing = -Wave(phase - 0.02f - g.Late * 0.15f) * ahead;
                p[Swing, s] += swing * g.Arms - g.Trail;
                p[Elbow, s] += g.Bend * (0.5f - 0.5f * Wave(phase - 0.02f - g.Late * 0.4f));
                p[Wrist, s] -= Wave(phase - g.Late * 0.6f) * g.Arms * 0.25f;
                p[Forward, s] += swing * g.Arms * 0.25f;
                p[Shrug, s] += Wave(2 * (t - middle) - 0.15f) * g.Nod * 1.2f;
                if (g.HandStand > 0)
                {
                    float beat = Part(t - lands[s]);
                    var (reach, v) = Path(beat, g.HandStand, hand);
                    p[Hold, s] = 1;
                    p[HandX, s] = _rig.Knuckles.X * (_gaunt ? 1.05f : 0.92f);
                    p[HandZ, s] = reach + g.HandAhead * leg;
                    p[HandY, s] = Floor + (v > 0 ? MathF.Pow(MathF.Sin(MathF.Pow(v, 0.8f) * MathF.PI), 1.3f) * g.Lift * 1.5f * leg : 0);
                    p[HandPitch, s] = v < 0 ? Geo.Lerp(-0.25f, 0.45f, beat / g.HandStand) : Geo.Lerp(0.45f, -0.25f, Geo.Smooth(0.1f, 0.9f, v)) + MathF.Sin(v * MathF.PI) * 0.5f;
                    p[Curl, s] = 1.15f;
                    if (_gaunt) (p[HandPitch, s], p[Curl, s]) = (p[HandPitch, s] * 0.7f + OpenHand, v > 0 ? MathF.Sin(v * MathF.PI) * 0.35f : -0.12f);
                }
            }
            return p;
        }, t =>
        {
            var down = new List<int>();
            for (int s = 0; s < 2; s++)
            {
                if (Part(t - offset[s]) < g.Stand) down.Add(_rig.Toe(s));
                if (g.HandStand > 0 && Part(t - lands[s]) < g.HandStand) down.Add(_rig.Knuckle(s));
            }
            return down;
        }, heading: g.Heading) with { Heading = g.Heading };
    }

    /// <summary>Turns on the spot in small steps. The planted foot stays on the ground while the body turns over it.</summary>
    /// <param name="side">1 to its left, -1 to its right.</param>
    private Clip Spin(string name, float side, float cycle, float angle, float lift)
    {
        const float stand = 0.64f;
        float leg = _rig.Leg;
        var clip = Make(name, true, cycle, 0, null, t =>
        {
            var p = _ready.Copy();
            // The foot on the inner side goes first.
            float inner = Wave(t - stand / 2) * side, both = Wave(2 * (t - stand / 2));
            p[HipsX] += inner * 0.05f * leg;
            p[HipsY] += (both * 0.02f - 0.05f) * leg;
            p[HipsRoll] += inner * 0.05f;
            p[SpineRoll] -= inner * 0.05f;
            // Head first, then the chest, then the rest.
            p[HipsYaw] += side * 0.06f * both;
            p[ChestYaw] += side * 0.14f; p[SpineYaw] += side * 0.10f;
            p[NeckYaw] += side * 0.14f; p[HeadYaw] += side * 0.38f;
            for (int s = 0; s < 2; s++)
            {
                float mark = s == 0 ? 1 : -1, phase = Part(t - (mark == side ? 0 : 0.5f));
                var (turned, u) = Path(phase, stand, angle);
                turned *= side;
                float x = _rig.Ball.X * mark, z = _rig.Ball.Z + _ready[FootZ, s];
                p[FootX, s] = (x * MathF.Cos(turned) + z * MathF.Sin(turned)) * mark - _rig.Ball.X;
                p[FootZ, s] = z * MathF.Cos(turned) - x * MathF.Sin(turned) - _rig.Ball.Z;
                p[FootYaw, s] += turned * mark;
                if (u > 0) (p[FootY, s], p[FootPitch, s]) = (MathF.Pow(MathF.Sin(u * MathF.PI), 1.3f) * lift * leg, MathF.Sin(u * MathF.PI) * 0.25f);
                p[Swing, s] += -side * mark * 0.15f + Wave(phase - 0.2f) * 0.08f;
                p[Spread, s] += 0.10f;
            }
            return p;
        }, t => Enumerable.Range(0, 2).Where(s => Part(t - ((s == 0 ? 1 : -1) == side ? 0 : 0.5f)) < stand).Select(_rig.Toe));
        return clip with { Turn = side * angle / (stand * clip.Duration) * 180 / MathF.PI };
    }

    /// <summary>How high the root of the fingers is when a fist stands on the ground.</summary>
    public const float HandFloor = 0.10f;
    private float Floor => _gaunt ? 0.045f : HandFloor;

    /// <summary>A movement that happens once, written as keys on top of the ready pose.</summary>
    private sealed class Score(BruteMoves moves)
    {
        public Keys Keys { get; } = new(moves._ready.Values);
        /// <summary>At a time, some pulls reach a value, counted from the ready pose.</summary>
        public Score Body(float time, params (Pull Pull, float Value)[] pulls)
        {
            foreach (var (p, v) in pulls) Keys.Set((int)p, time, moves._ready[p] + v);
            return this;
        }
        /// <summary>The same for a side: 0 left, 1 right, 2 both.</summary>
        public Score Limb(int side, float time, params (Pull Pull, float Value)[] pulls)
        {
            for (int s = 0; s < 2; s++) if (side == 2 || side == s) foreach (var (p, v) in pulls) Keys.Set(Pulls.At(p, s), time, (p is HandX or HandY or HandZ or HandPitch or Hold or Touch ? 0 : moves._ready[p, s]) + v);
            return this;
        }
        /// <summary>Everything that has moved is back in the ready pose.</summary>
        public Score Home(float time) { Keys.Home(time); return this; }
        public Pulls At(float time) => new(Keys.At(time));
    }

    /// <param name="extra">Changes the pulls afterwards, for what trembles or swings on top of the keys. Times in seconds.</param>
    private Clip Once(string name, float seconds, float? contact, Score score, bool grounded, Func<float, IEnumerable<int>>? planted = null, Action<float, Pulls>? extra = null, bool loop = false) =>
        Make(name, loop, seconds, 0, contact, t => { var p = score.At(t * seconds); extra?.Invoke(t * seconds, p); return p; }, t => planted?.Invoke(t * seconds) ?? [_rig.Toe(0), _rig.Toe(1)], grounded);
}

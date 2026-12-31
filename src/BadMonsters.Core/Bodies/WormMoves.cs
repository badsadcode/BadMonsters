using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// How the worm moves. It has no feet and no springs: its spine is laid along a path in space, and what changes is the path and how
/// far along it the snout has got. So it goes through one hole in the ground, however fast it moves, and never cuts through the sand
/// sideways.
/// <para>Lengths along a path are in the units it was designed in, about 4 m each. All movements are on the spot: those out of a hole have the hole at the
/// origin, those that travel have the middle of the body there.</para>
/// </summary>
internal sealed class WormMoves
{
    /// <summary>What the movements out of a hole are made of, as keys over time.</summary>
    private enum Pull
    {
        /// <summary>How far the snout is out of the hole, along the body.</summary>
        Out,
        /// <summary>By how many degrees its front leans over ahead, and how much of that only its throat does.</summary>
        Lean, Hook,
        /// <summary>Degrees by which it lies over right from the hole on, so that its whole front comes down.</summary>
        Fall,
        /// <summary>Bows its middle back, like a snake before it strikes.</summary>
        Bow,
        /// <summary>Degrees to its left: tips the whole tower, turns it around itself, rolls its front.</summary>
        Side, Turn, Roll,
        /// <summary>How far its mouth is open, 0 to 1, and how much of the seam is shut again, from the throat to the snout.</summary>
        Open, Zip,
        /// <summary>1 lays the path in one leap over to a second hole ahead.</summary>
        Over,
        /// <summary>Folds its paddles back.</summary>
        Fold,
        /// <summary>A shiver.</summary>
        Shake,
        /// <summary>Something large on its way down: where, from 0 at the throat to 1 in the ground, and how large.</summary>
        Meal, Lump,
    }

    /// <summary>Its spine at one moment.</summary>
    private sealed class Pose
    {
        /// <summary>The way of the path at a place along it: its frame, Z ahead and Y out of its back.</summary>
        public required Func<float, Quaternion> Way { get; init; }
        /// <summary>Where the path is at 0.</summary>
        public Vector3 Start { get; init; }
        /// <summary>How far along the path the snout is.</summary>
        public required float Snout { get; init; }
        /// <summary>Whether it lies down on the ground where it meets it from above, instead of going through.</summary>
        public bool Lands { get; init; }
        public float Open { get; init; }
        public float Zip { get; init; }
        public float Fold { get; init; }
        /// <summary>Where its paddles are in their stroke, in turns, and how far they go.</summary>
        public float Stroke { get; init; }
        public float Row { get; init; }
        public float Shake { get; init; }
        public float Meal { get; init; }
        public float Lump { get; init; }
    }

    /// <summary>How deep it goes under the sand, from its middle, and how far the curve from there up to a hole reaches along the path.</summary>
    private const float Deep = 1.9f, Up = Deep * MathF.PI / 2;
    /// <summary>The path of a leap: straight up, a half circle, straight down.</summary>
    private const float Rise = 1.5f, Round = 1.35f, Leap = 2 * Rise + MathF.PI * Round;
    private const float Raised = 5.7f, Buried = -Up - 0.3f;
    private const float Length = BugMaker.Snout - BugMaker.TailTip;
    private static readonly int Middle = Array.FindIndex(BugMaker.Spine, s => s.Name == "Body");

    private readonly Skeleton _skeleton;
    private readonly float _scale, _slow, _long, _core;
    /// <summary>How high its middle runs when it lies on the ground: higher than modelled if somebody gave it ribs that reach below its belly.</summary>
    private readonly float _lies;
    /// <summary>The bones of its spine from the head to the tail.</summary>
    private readonly int[] _spine;
    /// <summary>Its joints from the snout to the tail, as modelled, and how far each is behind the snout along the path.</summary>
    private readonly Vector3[] _nodes;
    private readonly float[] _behind;

    public WormMoves(Recipe recipe, Sculpture body, Level skin)
    {
        (_skeleton, _scale) = (body.Skeleton, body.Scale);
        _slow = MathF.Sqrt(recipe[Core.Body.Height] / recipe.Design.Height);
        _spine = [.. BugMaker.Spine.Select(s => _skeleton[s.Name])];
        var bones = _skeleton.Bones;
        _nodes = [bones[_spine[0]].End, .. _spine.Select((b, i) => i <= Middle ? bones[b].Joint : bones[b].End)];
        _long = (_nodes[0].Z - _nodes[^1].Z) / Length;
        _behind = [.. _nodes.Select(n => (_nodes[0].Z - n.Z) / _long)];
        _core = bones[_spine[Middle]].Joint.Y;
        _lies = _core + MathF.Max(0, -skin.Vertices.Min(v => v.Position.Y) / _scale);
    }

    // ---------------------------------------------------------------- from a path to bones

    private static Quaternion Around(Vector3 axis, float degrees) => Quaternion.CreateFromAxisAngle(axis, degrees * MathF.PI / 180);
    /// <summary>Turns something on by the shortest way until what pointed one way points the other.</summary>
    private static Quaternion Bend(Vector3 from, Vector3 to)
    {
        float same = Vector3.Dot(from, to);
        return same < -0.9999f ? Quaternion.Identity : Quaternion.Normalize(new Quaternion(Vector3.Cross(from, to), 1 + same));
    }

    private Frame Solve(Pose pose)
    {
        const float step = 0.05f;
        // The path in small steps, from its start to the snout and to the tail.
        int ahead = Math.Max(1, (int)MathF.Ceiling(pose.Snout / step) + 1), behind = Math.Max(1, (int)MathF.Ceiling((Length * 1.1f - pose.Snout) / step) + 1);
        var at = new Vector3[ahead + behind + 1];
        var way = new Quaternion[at.Length];
        at[behind] = pose.Start;
        way[behind] = pose.Way(0);
        bool high = false;
        for (int i = behind + 1; i < at.Length; i++)
        {
            var q = pose.Way((i - behind - 0.5f) * step);
            Vector3 d = Vector3.Transform(Vector3.UnitZ, q), next = at[i - 1] + d * step * _long;
            high |= at[i - 1].Y > _lies * 1.05f;
            if (pose.Lands && high && next.Y < _lies)
            {
                // Lies down: on as before, but along the ground.
                float y = Math.Clamp((_lies - at[i - 1].Y) / (step * _long), -1, 1);
                var flat = d with { Y = 0 };
                var to = Geo.Unit(flat.LengthSquared() < 1e-4f ? Vector3.UnitZ : flat) * MathF.Sqrt(1 - y * y) + Vector3.UnitY * y;
                q = Quaternion.Normalize(Bend(d, to) * q);
                next = at[i - 1] + to * step * _long;
            }
            (at[i], way[i]) = (next, q);
        }
        for (int i = behind - 1; i >= 0; i--) { way[i] = pose.Way((i - behind + 0.5f) * step); at[i] = at[i + 1] - Vector3.Transform(Vector3.UnitZ, way[i]) * step * _long; }

        (Vector3 At, Quaternion Way) On(float u)
        {
            float x = Math.Clamp(u / step + behind, 0, at.Length - 1.001f);
            int i = (int)x;
            return (Vector3.Lerp(at[i], at[i + 1], x - i), Quaternion.Slerp(way[i], way[i + 1], x - i));
        }
        // Every joint aims for its place on the path. Bones keep their length, so in a bend it is a little ahead of that.
        int n = _nodes.Length;
        var joints = new Vector3[n];
        var turns = new Quaternion[n - 1];
        Vector3 Place(int i) { var (p, q) = On(pose.Snout - _behind[i]); return p + Vector3.Transform(Vector3.UnitY, q) * (_nodes[i].Y - _core); }
        joints[0] = Place(0);
        for (int i = 1; i < n; i++)
        {
            Vector3 rest = _nodes[i - 1] - _nodes[i], to = Geo.Unit(joints[i - 1] - Place(i));
            joints[i] = joints[i - 1] - to * rest.Length();
            var frame = On(pose.Snout - (_behind[i - 1] + _behind[i]) / 2).Way;
            turns[i - 1] = Quaternion.Normalize(Bend(Vector3.Transform(Geo.Unit(rest), frame), to) * frame);
        }

        var bones = _skeleton.Bones;
        var local = new Quaternion[bones.Count];
        Array.Fill(local, Quaternion.Identity);
        for (int i = 0; i < _spine.Length; i++)
        {
            int parent = i < Middle ? i + 1 : i - 1;
            local[_spine[i]] = i == Middle ? turns[i] : Quaternion.Normalize(Quaternion.Conjugate(turns[parent]) * turns[i]);
        }
        foreach (var (mark, s) in (ReadOnlySpan<(string, float)>)[("L", 1f), ("R", -1f)])
        {
            for (int i = 0; i < BugMaker.Ribs; i++)
            {
                // Shuts from the throat to the snout, one pair after the other.
                float shut = Geo.Smooth(BugMaker.Ribs - 1 - i, BugMaker.Ribs + 0.6f - i, pose.Zip * (BugMaker.Ribs + 0.6f)), open = pose.Open * (1 - shut);
                float shiver = pose.Shake * MathF.Sin(i * 2.1f + s) * 7;
                local[_skeleton[$"Rib{i + 1}{mark}"]] = Around(Vector3.UnitY, -s * open * (16 - 9 * i)) * Around(Vector3.UnitZ, s * MathF.Max(0, open * (124 - 7 * i) + shiver * open));
            }
            for (int i = 0; i < BugMaker.Paddles; i++)
            {
                float turn = (pose.Stroke - i * 0.13f + (s < 0 ? 0.06f : 0)) * MathF.Tau, sweep = MathF.Sin(turn) * pose.Row * 30, lift = MathF.Cos(turn) * pose.Row * 17;
                local[_skeleton[$"Paddle{i + 1}{mark}"]] = Around(Vector3.UnitY, s * (sweep + pose.Fold * 38)) * Around(Vector3.UnitZ, s * lift);
            }
            local[_skeleton["Fluke" + mark]] = Around(Vector3.UnitY, -s * (MathF.Sin(pose.Stroke * MathF.Tau) * 6 * pose.Row - pose.Fold * 12));
        }

        // What it has swallowed. A bone hands its size on to the next, so each takes back what the one before it gave.
        var sizes = new float[bones.Count];
        Array.Fill(sizes, 1);
        float Fat(int i) => i is < 2 || i >= Middle ? 1 : 1 + pose.Lump * MathF.Exp(-MathF.Pow((i - 2 - pose.Meal * (Middle - 1)) / 0.85f, 2));
        for (int i = 0; i < Middle; i++) sizes[_spine[i]] = Fat(i) / Fat(i + 1);
        // The spine is worked out from the snout, but hangs on its middle.
        return new((joints[Middle + 1] - bones[_spine[Middle]].Joint) * _scale, local) { Sizes = sizes };
    }

    // ---------------------------------------------------------------- out of a hole

    /// <summary>The path up through the hole and on as the keys say.</summary>
    private Pose Tower(float[] k, float time)
    {
        float P(Pull p) => k[(int)p];
        float reach = MathF.Max(1, P(Pull.Out)), over = P(Pull.Over), shake = P(Pull.Shake);
        // It keeps moving a little while it stands.
        float breath = time * MathF.Tau;
        Quaternion Way(float u)
        {
            float v = Geo.Clamp01(u / reach), above = Geo.Smooth(-0.8f, 1.6f, u);
            float pitch = u < 0 ? 90 * Geo.Clamp01(1 + u / Up) : 90 - P(Pull.Fall) * Geo.Smooth(-0.6f, 2.6f, u) - P(Pull.Lean) * v * MathF.Sqrt(v) + P(Pull.Bow) * MathF.Sin(v * MathF.PI) - P(Pull.Hook) * Geo.Smooth(reach - 3.0f, reach - 0.2f, u);
            float leap = u < 0 ? pitch : u < Rise ? 90 : u < Leap - Rise ? 90 - 180 * (u - Rise) / (MathF.PI * Round) : -90 * Geo.Clamp01(1 - (u - Leap) / Up);
            pitch = Geo.Lerp(pitch, leap, over) + shake * MathF.Sin(time * 47 + u * 2.3f) * 2.2f * v;
            float side = (P(Pull.Side) * Geo.Smooth(0, 1, v) + shake * MathF.Sin(time * 39 + u * 1.7f) * 2.5f * v) * (1 - over);
            return Around(Vector3.UnitZ, side) * Around(Vector3.UnitY, P(Pull.Turn) * above * (1 - over)) * Around(Vector3.UnitX, -pitch) * Around(Vector3.UnitZ, P(Pull.Roll) * v);
        }
        return new()
        {
            Way = Way, Snout = P(Pull.Out), Lands = over < 0.01f, Open = P(Pull.Open), Zip = P(Pull.Zip), Fold = P(Pull.Fold), Shake = shake, Meal = P(Pull.Meal), Lump = P(Pull.Lump),
            Stroke = breath / MathF.Tau * 0.4f, Row = 0.22f * (1 - P(Pull.Fold)),
        };
    }

    private static float[] Standing()
    {
        var k = new float[Enum.GetValues<Pull>().Length];
        (k[(int)Pull.Out], k[(int)Pull.Lean], k[(int)Pull.Hook], k[(int)Pull.Bow]) = (Raised, 72, 24, 26);
        return k;
    }
    private static float[] Under()
    {
        var k = Standing();
        (k[(int)Pull.Out], k[(int)Pull.Lean], k[(int)Pull.Hook], k[(int)Pull.Bow], k[(int)Pull.Fold]) = (Buried, 0, 0, 0, 1);
        return k;
    }

    /// <summary>A movement that happens once: keys, counted from the pose it begins in.</summary>
    private sealed class Score(float[] from)
    {
        private readonly Keys _keys = new(from);
        public Score At(float time, params (Pull Pull, float Value)[] pulls) { foreach (var (p, v) in pulls) _keys.Set((int)p, time, v); return this; }
        /// <summary>Back in the pose it waits in.</summary>
        public Score Home(float time) { var rest = Standing(); for (int i = 0; i < rest.Length; i++) _keys.Set(i, time, rest[i]); return this; }
        public float[] Values(float time) => _keys.At(time);
    }

    private Clip Once(string name, float seconds, float? contact, Score score)
    {
        int count = Math.Max(2, (int)MathF.Round(seconds * _slow * 30) + 1);
        var frames = Together([.. Enumerable.Range(0, count).Select(i => { float t = seconds * i / (count - 1); return Solve(Tower(score.Values(t), t)); })]);
        return new(name, false, seconds * _slow, 0, contact * _slow, _spine[Middle], frames, [.. frames.Select(_ => Array.Empty<int>())]) { Digs = true };
    }

    /// <summary>Stays in its hole. What it does is given over one round, from 0 to 1.</summary>
    private Clip Stay(string name, float seconds, Action<float, float[]> body)
    {
        int count = (int)MathF.Round(seconds * _slow * 30);
        var frames = Together([.. Enumerable.Range(0, count).Select(i =>
        {
            float t = i / (float)count;
            var k = Standing();
            body(t, k);
            var pose = Tower(k, 0);
            return Solve(new() { Way = pose.Way, Snout = pose.Snout, Lands = true, Open = pose.Open, Zip = pose.Zip, Stroke = t, Row = 0.30f });
        })]);
        return new(name, true, seconds * _slow, 0, null, _spine[Middle], frames, [.. frames.Select(_ => Array.Empty<int>())]) { Digs = true };
    }

    // ---------------------------------------------------------------- from place to place

    /// <summary>One way of travelling: a wave that stays where it is in the world while the body runs through it.</summary>
    /// <param name="Speed">Designed lengths per second along the wave.</param>
    /// <param name="Wave">How long the wave is.</param>
    /// <param name="Aside">How far the wave turns it aside, in degrees, and how far up and down.</param>
    /// <param name="Depth">How far below its place on the ground its middle runs.</param>
    private sealed record Course(float Speed, float Wave, float Aside, float Nod, float Depth, float Row, float Fold);

    /// <param name="bend">Degrees that its path turns to its left for each length.</param>
    private Clip Travel(string name, Course c, float bend)
    {
        float seconds = c.Wave / c.Speed;
        int count = (int)MathF.Round(seconds * _slow * 30);
        float k = 360 / c.Wave, gone = 0;
        const int parts = 60;
        // How far it gets with every length of itself that runs through the wave.
        for (int i = 0; i < parts; i++) gone += MathF.Cos(c.Aside * MathF.Sin(i * MathF.Tau / parts) * MathF.PI / 180) * MathF.Cos(c.Nod * MathF.Cos(i * MathF.Tau / parts) * MathF.PI / 180) / parts;
        float middle = _behind[Middle + 1];
        var frames = Together([.. Enumerable.Range(0, count).Select(i =>
        {
            float t = i / (float)count;
            float At(float u) => (u / c.Wave + t) * MathF.Tau;
            // Where the wave is off its line at the middle of the body, so that the line itself goes through the origin.
            float unit = c.Wave / MathF.Tau * MathF.PI / 180 * _long;
            Vector3 start = new(-c.Aside * MathF.Cos(At(0)) * unit, _lies - c.Depth + c.Nod * MathF.Sin(At(0)) * unit, _nodes[Middle + 1].Z);
            return Solve(new()
            {
                Start = start, Snout = middle, Row = c.Row, Fold = c.Fold, Stroke = t * MathF.Max(1, MathF.Round(c.Wave / 3)),
                Way = u => Around(Vector3.UnitY, c.Aside * MathF.Sin(At(u)) + bend * u) * Around(Vector3.UnitX, -c.Nod * MathF.Cos(At(u))),
            });
        })]);
        return new(name, true, seconds * _slow, c.Speed * gone * _long * _scale / _slow, null, _spine[Middle], frames, [.. frames.Select(_ => Array.Empty<int>())]) { Turn = bend * c.Speed * gone / _slow, Digs = c.Depth > 0 };
    }

    /// <summary>The same turn can be written in two ways. All frames take the one nearest to the frame before.</summary>
    private static Frame[] Together(Frame[] frames)
    {
        for (int i = 1; i < frames.Length; i++) for (int b = 0; b < frames[i].Turns.Length; b++)
            if (Quaternion.Dot(frames[i - 1].Turns[b], frames[i].Turns[b]) < 0) frames[i].Turns[b] = Quaternion.Negate(frames[i].Turns[b]);
        return frames;
    }

    // ---------------------------------------------------------------- all it can do

    private static readonly Course Crawl = new(1.25f, 5.2f, 27, 0, 0, 1, 0), Swim = new(3.4f, 5.4f, 7, 13, 0.42f, 1.1f, 0.25f), Burrow = new(3.4f, 5.4f, 9, 6, Deep, 0.7f, 0.6f);

    public Moves All() => new(
    [
        ("Idle", () => Stay("Idle", 6, (t, k) =>
        {
            float turn = t * MathF.Tau;
            k[(int)Pull.Side] = 7 * MathF.Sin(turn); k[(int)Pull.Turn] = 9 * MathF.Sin(turn - 0.9f) + 9 * MathF.Sin(0.9f); k[(int)Pull.Hook] += 5 * MathF.Sin(turn * 2); k[(int)Pull.Bow] += 3 * MathF.Sin(turn);
            k[(int)Pull.Out] += 0.10f * MathF.Sin(turn * 2); k[(int)Pull.Open] = 0.05f - 0.05f * MathF.Cos(turn * 2);
        })),
        ("Walk", () => Travel("Walk", Crawl, 0)), ("WalkArcL", () => Travel("WalkArcL", Crawl, 8)), ("WalkArcR", () => Travel("WalkArcR", Crawl, -8)),
        ("Run", () => Travel("Run", Swim, 0)), ("RunArcL", () => Travel("RunArcL", Swim, 8)), ("RunArcR", () => Travel("RunArcR", Swim, -8)),
        ("Burrow", () => Travel("Burrow", Burrow, 0)), ("BurrowArcL", () => Travel("BurrowArcL", Burrow, 8)), ("BurrowArcR", () => Travel("BurrowArcR", Burrow, -8)),
        ("Emerge", () => Once("Emerge", 4.2f, 0.9f, new Score(Under())
            .At(0.9f, (Pull.Out, 0.3f), (Pull.Fold, 1), (Pull.Bow, 0), (Pull.Lean, 0), (Pull.Turn, -25)).At(2.1f, (Pull.Out, 3.6f), (Pull.Bow, 30), (Pull.Lean, 20), (Pull.Side, -9), (Pull.Fold, 0.7f)).At(3.2f, (Pull.Out, 6.0f), (Pull.Lean, 62), (Pull.Bow, 34), (Pull.Side, 5), (Pull.Hook, 10), (Pull.Turn, 8)).Home(4.2f))),
        ("Burst", () => Once("Burst", 3.4f, 0.42f, new Score(Under())
            .At(0.10f, (Pull.Out, Buried)).At(0.42f, (Pull.Out, 0.4f), (Pull.Open, 0), (Pull.Lean, 0), (Pull.Bow, 0)).At(1.0f, (Pull.Out, 7.4f), (Pull.Open, 1.0f), (Pull.Bow, 24), (Pull.Lean, -14), (Pull.Fold, 0), (Pull.Hook, -20)).At(1.7f, (Pull.Out, 7.0f), (Pull.Lean, 40), (Pull.Open, 1.05f), (Pull.Shake, 1), (Pull.Hook, 0))
            .At(2.3f, (Pull.Open, 0.8f), (Pull.Shake, 0.8f), (Pull.Lean, 92), (Pull.Out, 6.1f)).Home(3.4f))),
        ("Attack", () => Once("Attack", 3.6f, 1.12f, new Score(Standing())
            .At(0.75f, (Pull.Out, 6.1f), (Pull.Lean, 8), (Pull.Bow, 40), (Pull.Hook, 6), (Pull.Open, 1.0f)).At(0.88f, (Pull.Open, 1.05f), (Pull.Lean, 14), (Pull.Out, 6.4f), (Pull.Fall, 0)).At(1.12f, (Pull.Fall, 97), (Pull.Lean, 40), (Pull.Bow, 10), (Pull.Hook, 0), (Pull.Out, 7.4f), (Pull.Open, 0.95f), (Pull.Zip, 0))
            .At(1.62f, (Pull.Zip, 1), (Pull.Out, 7.3f), (Pull.Fall, 95), (Pull.Lean, 40)).At(1.95f, (Pull.Fall, 86), (Pull.Lean, 48), (Pull.Shake, 0.5f)).At(2.7f, (Pull.Fall, 8), (Pull.Lean, 80), (Pull.Bow, 34), (Pull.Shake, 0), (Pull.Out, 6.2f), (Pull.Open, 0)).At(2.8f, (Pull.Zip, 1)).Home(3.6f))),
        ("Slam", () => Once("Slam", 4.0f, 1.25f, new Score(Standing())
            .At(0.85f, (Pull.Out, 8.2f), (Pull.Lean, 4), (Pull.Bow, 28), (Pull.Hook, -14), (Pull.Side, 8)).At(0.98f, (Pull.Out, 8.3f), (Pull.Lean, 12), (Pull.Fall, 0)).At(1.25f, (Pull.Fall, 96), (Pull.Lean, 40), (Pull.Bow, 10), (Pull.Hook, 0), (Pull.Side, 0), (Pull.Out, 8.6f))
            .At(1.9f, (Pull.Fall, 94), (Pull.Lean, 40), (Pull.Out, 8.5f), (Pull.Shake, 0.4f)).At(3.0f, (Pull.Fall, 12), (Pull.Lean, 90), (Pull.Out, 6.2f), (Pull.Bow, 34), (Pull.Shake, 0)).Home(4.0f))),
        ("Sweep", () => Once("Sweep", 3.8f, 1.45f, new Score(Standing())
            .At(0.9f, (Pull.Fall, 48), (Pull.Lean, 62), (Pull.Bow, 16), (Pull.Turn, 78), (Pull.Out, 6.6f), (Pull.Roll, 14), (Pull.Hook, 6)).At(1.05f, (Pull.Fall, 76), (Pull.Lean, 40), (Pull.Turn, 80)).At(1.95f, (Pull.Fall, 76), (Pull.Lean, 40), (Pull.Turn, -78), (Pull.Roll, -14), (Pull.Bow, 14)).At(2.6f, (Pull.Fall, 36), (Pull.Lean, 70), (Pull.Turn, -66), (Pull.Bow, 26)).Home(3.8f))),
        ("Swallow", () => Once("Swallow", 4.6f, 1.0f, new Score(Standing())
            .At(0.6f, (Pull.Lean, 6), (Pull.Bow, 14), (Pull.Hook, -22), (Pull.Open, 0.30f), (Pull.Lump, 0), (Pull.Meal, 0)).At(1.0f, (Pull.Open, 0), (Pull.Lump, 0.32f), (Pull.Meal, 0), (Pull.Hook, -28), (Pull.Out, 6.0f)).At(1.35f, (Pull.Open, 0.16f), (Pull.Out, 5.7f)).At(1.7f, (Pull.Open, 0), (Pull.Out, 6.0f)).At(2.0f, (Pull.Lump, 0.32f))
            .At(3.3f, (Pull.Meal, 1), (Pull.Lump, 0.26f), (Pull.Lean, 24), (Pull.Bow, 22), (Pull.Hook, -10)).At(3.7f, (Pull.Lump, 0)).At(3.8f, (Pull.Meal, 1)).Home(4.6f))),
        ("Roar", () => Once("Roar", 3.4f, 0.9f, new Score(Standing())
            .At(0.55f, (Pull.Lean, 96), (Pull.Hook, 44), (Pull.Bow, 34), (Pull.Out, 5.3f), (Pull.Shake, 0)).At(0.9f, (Pull.Lean, 20), (Pull.Hook, -8), (Pull.Bow, 34), (Pull.Out, 6.6f), (Pull.Open, 1.05f), (Pull.Shake, 1)).At(1.6f, (Pull.Side, 9), (Pull.Lean, 28)).At(2.3f, (Pull.Side, -9), (Pull.Lean, 24), (Pull.Open, 1.0f), (Pull.Shake, 0.9f), (Pull.Out, 6.5f)).Home(3.4f))),
        ("Listen", () => Once("Listen", 6.0f, 1.7f, new Score(Standing())
            .At(1.7f, (Pull.Fall, 64), (Pull.Lean, 84), (Pull.Bow, 24), (Pull.Hook, 0), (Pull.Out, 6.6f), (Pull.Turn, 14)).At(2.6f, (Pull.Turn, 15)).At(3.4f, (Pull.Turn, -12)).At(4.5f, (Pull.Fall, 64), (Pull.Turn, -14), (Pull.Lean, 84), (Pull.Bow, 24), (Pull.Out, 6.6f)).Home(6.0f))),
        ("Hit", () => Once("Hit", 1.5f, null, new Score(Standing())
            .At(0.14f, (Pull.Lean, 34), (Pull.Bow, 40), (Pull.Hook, -6), (Pull.Side, -13), (Pull.Open, 0.35f), (Pull.Shake, 0.8f), (Pull.Out, 5.3f)).At(0.55f, (Pull.Lean, 82), (Pull.Side, 7), (Pull.Open, 0.12f), (Pull.Hook, 30)).Home(1.5f))),
        ("Dive", () => Once("Dive", 5.0f, 1.25f, new Score(Standing())
            .At(0.45f, (Pull.Lean, 50), (Pull.Bow, 36), (Pull.Out, 6.1f), (Pull.Over, 0), (Pull.Hook, 6)).At(1.25f, (Pull.Over, 1), (Pull.Out, Leap - 0.3f), (Pull.Fold, 0.6f)).At(4.2f, (Pull.Out, Leap + Length + 1.2f), (Pull.Fold, 1)).At(5.0f, (Pull.Out, Leap + Length + Up + 1.8f)))),
        ("Sink", () => Once("Sink", 2.6f, null, new Score(Standing())
            .At(0.5f, (Pull.Out, 6.0f), (Pull.Lean, 40), (Pull.Hook, 6)).At(1.2f, (Pull.Out, 3.6f), (Pull.Lean, 10), (Pull.Bow, 12), (Pull.Hook, 0), (Pull.Fold, 0.7f)).At(2.2f, (Pull.Out, Buried), (Pull.Lean, 0), (Pull.Bow, 0), (Pull.Fold, 1)).At(2.6f, (Pull.Out, Buried)))),
        ("Breach", () => Once("Breach", 4.6f, 0.75f, new Score(Leaping())
            .At(0.75f, (Pull.Out, 0.3f), (Pull.Open, 0)).At(1.25f, (Pull.Open, 0.9f), (Pull.Zip, 0), (Pull.Fold, 0)).At(1.75f, (Pull.Out, Leap - 0.6f), (Pull.Open, 0.8f), (Pull.Zip, 0.5f)).At(2.0f, (Pull.Zip, 1), (Pull.Open, 0)).At(3.7f, (Pull.Out, Leap + Length + 1.2f), (Pull.Fold, 1)).At(4.6f, (Pull.Out, Leap + Length + Up + 1.8f)))),
        ("Death", () => Once("Death", 5.4f, 3.0f, new Score(Standing())
            .At(0.35f, (Pull.Lean, 10), (Pull.Bow, 34), (Pull.Hook, -20), (Pull.Open, 1.05f), (Pull.Shake, 1.2f), (Pull.Out, 6.8f), (Pull.Side, -12)).At(0.9f, (Pull.Side, 14), (Pull.Turn, 14)).At(1.5f, (Pull.Side, -10), (Pull.Lean, 4), (Pull.Out, 7.6f), (Pull.Bow, 26), (Pull.Shake, 1.2f), (Pull.Open, 0.8f)).At(2.2f, (Pull.Lean, 28), (Pull.Fall, 6), (Pull.Side, 0), (Pull.Shake, 0.3f), (Pull.Hook, 14))
            .At(3.0f, (Pull.Fall, 96), (Pull.Lean, 40), (Pull.Bow, 6), (Pull.Shake, 0), (Pull.Hook, 0), (Pull.Turn, 24), (Pull.Out, 7.9f), (Pull.Open, 0.70f)).At(3.5f, (Pull.Open, 1.0f)).At(5.4f, (Pull.Fall, 98), (Pull.Lean, 40), (Pull.Open, 0.92f), (Pull.Out, 7.7f), (Pull.Bow, 4), (Pull.Fold, 0.5f)))),
        ("DeathSink", () => Once("DeathSink", 4.6f, null, new Score(Standing())
            .At(0.4f, (Pull.Lean, 16), (Pull.Bow, 34), (Pull.Open, 0.9f), (Pull.Shake, 1), (Pull.Out, 6.6f), (Pull.Hook, -10)).At(1.4f, (Pull.Lean, 90), (Pull.Side, 16), (Pull.Open, 0.6f), (Pull.Shake, 0.4f), (Pull.Hook, 40), (Pull.Out, 5.0f)).At(3.6f, (Pull.Out, 0.2f), (Pull.Lean, 24), (Pull.Bow, 0), (Pull.Side, 4), (Pull.Open, 0.2f), (Pull.Shake, 0), (Pull.Fold, 0.9f)).At(4.6f, (Pull.Out, Buried), (Pull.Open, 0), (Pull.Lean, 0), (Pull.Hook, 0), (Pull.Side, 0)))),
    ]);

    private static float[] Leaping() { var k = Under(); k[(int)Pull.Over] = 1; return k; }
}

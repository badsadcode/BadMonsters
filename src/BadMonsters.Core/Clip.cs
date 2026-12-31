using System.Numerics;

namespace BadMonsters.Core;

/// <summary>How the bones stand at one moment: each turned against its parent, and one bone moved from its place.</summary>
public sealed record Frame(Vector3 Shift, Quaternion[] Turns)
{
    /// <summary>How large each bone and all that hangs on it is, 1 for as modelled. Nothing for the many movements in which no bone changes its size.</summary>
    public float[]? Sizes { get; init; }
}

/// <summary>One movement in finished metres and seconds, on the spot. A loop does not repeat its first frame at the end.</summary>
/// <param name="Mover">The bone that <see cref="Frame.Shift"/> moves.</param>
/// <param name="Speed">Metres per second at which the ground has to pass so that no foot slides.</param>
/// <param name="Contact">The second that counts: a blow lands, a roar begins, feet leave the ground or meet it.</param>
/// <param name="Planted">For each frame, the bones whose joints stand still on the ground.</param>
public sealed record Clip(string Name, bool Loop, float Duration, float Speed, float? Contact, int Mover, Frame[] Frames, int[][] Planted)
{
    /// <summary>Where it walks, in degrees to its left: 0 ahead, 90 to the left, 180 back.</summary>
    public float Heading { get; init; }
    /// <summary>Degrees per second, to its left, at which the game has to turn it so that no foot slides.</summary>
    public float Turn { get; init; }
    /// <summary>Metres per second that the game has to lift it, for a monster on a wall.</summary>
    public float Climb { get; init; }
    /// <summary>It goes through the ground on purpose, as a worm does.</summary>
    public bool Digs { get; init; }
    /// <summary>It is in the water, without ground under it. The origin is still where the ground would be if it stood.</summary>
    public bool Swims { get; init; }

    /// <summary>How far it has got: metres in X and Z, and in Y the angle it has turned.</summary>
    public Vector3 Travel(float seconds)
    {
        float way = Speed * seconds, heading = Heading * MathF.PI / 180;
        return new(way * MathF.Sin(heading), Turn * seconds * MathF.PI / 180, way * MathF.Cos(heading));
    }

    /// <summary>The name in the file. Game engines take the ending as the sign for a loop.</summary>
    public string FileName => Loop ? Name + "-loop" : Name;
    /// <summary>When a frame is shown.</summary>
    public float Time(int frame) => Duration * frame / (Loop ? Frames.Length : Frames.Length - 1);

    /// <summary>The pose at any moment, between frames as a game engine would do it.</summary>
    public Frame At(float seconds)
    {
        float at = Loop ? (seconds / Duration - MathF.Floor(seconds / Duration)) * Frames.Length : Math.Clamp(seconds / Duration, 0, 1) * (Frames.Length - 1);
        int i = Math.Min((int)at, Frames.Length - 1), next = Loop ? (i + 1) % Frames.Length : Math.Min(i + 1, Frames.Length - 1);
        float t = at - i;
        Frame a = Frames[i], b = Frames[next];
        return new(Vector3.Lerp(a.Shift, b.Shift, t), [.. a.Turns.Zip(b.Turns, (p, q) => Quaternion.Slerp(p, q, t))]) { Sizes = a.Sizes is { } from && b.Sizes is { } to ? [.. from.Zip(to, (p, q) => p + (q - p) * t)] : null };
    }
}

/// <summary>Everything a monster can do, by name. A movement is worked out when somebody first asks for it.</summary>
public sealed class Moves(IEnumerable<(string Name, Func<Clip> Make)> all)
{
    private readonly List<(string Name, Lazy<Clip> Clip)> _all = [.. all.Select(m => (m.Name, new Lazy<Clip>(m.Make)))];

    public IReadOnlyList<string> Names => [.. _all.Select(m => m.Name)];
    public Clip? Find(string? name) => _all.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).Clip?.Value;
    public IReadOnlyList<Clip> All()
    {
        Parallel.ForEach(_all, Work.Options, m => _ = m.Clip.Value);
        return [.. _all.Select(m => m.Clip.Value)];
    }
}

/// <summary>Where the bones of a posed skeleton are, in the metres of the sculpture unless a scale is given.</summary>
public sealed class Posed
{
    private readonly IReadOnlyList<Bone> _bones;
    private readonly float _scale;
    private readonly float[]? _sizes;
    public Vector3[] Joints { get; }
    public Quaternion[] Turns { get; }

    public Posed(Skeleton skeleton, Frame frame, int mover, float scale = 1)
    {
        (_bones, _scale) = (skeleton.Bones, scale);
        (Joints, Turns) = (new Vector3[_bones.Count], new Quaternion[_bones.Count]);
        _sizes = frame.Sizes is { } own ? [.. own] : null;
        for (int i = 0; i < _bones.Count; i++)
        {
            var b = _bones[i];
            if (b.Parent < 0) (Joints[i], Turns[i]) = (b.Joint * scale, frame.Turns[i]);
            else
            {
                Turns[i] = Quaternion.Normalize(Turns[b.Parent] * frame.Turns[i]);
                var step = (b.Joint - _bones[b.Parent].Joint) * scale + (i == mover ? frame.Shift : default);
                if (_sizes is not null) { step *= _sizes[b.Parent]; _sizes[i] *= _sizes[b.Parent]; }
                Joints[i] = Joints[b.Parent] + Vector3.Transform(step, Turns[b.Parent]);
            }
        }
    }

    /// <summary>What each bone does to the skin that hangs on it.</summary>
    public Matrix4x4[] Matrices() => [.. _bones.Select((b, i) => Matrix4x4.CreateTranslation(-b.Joint * _scale) * (_sizes is null ? Matrix4x4.Identity : Matrix4x4.CreateScale(_sizes[i])) * Matrix4x4.CreateFromQuaternion(Turns[i]) * Matrix4x4.CreateTranslation(Joints[i]))];

    public static Vector3 Skin(in Vertex v, Matrix4x4[] m)
    {
        var p = Vector3.Transform(v.Position, m[v.Bone0]) * v.Weights.X;
        if (v.Weights.Y > 0) p += Vector3.Transform(v.Position, m[v.Bone1]) * v.Weights.Y;
        if (v.Weights.Z > 0) p += Vector3.Transform(v.Position, m[v.Bone2]) * v.Weights.Z;
        if (v.Weights.W > 0) p += Vector3.Transform(v.Position, m[v.Bone3]) * v.Weights.W;
        return p;
    }
}

/// <summary>Two bones that reach for a point, such as a leg for the place its foot stands on.</summary>
public readonly struct Reach
{
    private readonly Vector3 _upper, _lower, _pole, _normal, _along;
    public float Length { get; }

    public Reach(Vector3 root, Vector3 middle, Vector3 end)
    {
        (_upper, _lower) = (middle - root, end - middle);
        Length = _upper.Length() + _lower.Length();
        var along = Geo.Unit(end - root);
        _along = along;
        _pole = Geo.Across(_upper, along);
        _normal = Vector3.Cross(along, _pole);
    }

    /// <summary>How much higher the root has to be for a foot that is too near: of two bones of unlike length the shorter cannot fold the longer away.</summary>
    public float TooNear(Vector3 root, Vector3 end)
    {
        float least = MathF.Abs(_upper.Length() - _lower.Length()) + 0.03f, flat = new Vector2(root.X - end.X, root.Z - end.Z).Length();
        return MathF.Max(0, MathF.Sqrt(MathF.Max(0, least * least - flat * flat)) - (root.Y - end.Y));
    }

    /// <summary>How both bones have to be turned in the world. What is out of reach is reached for with a nearly straight limb.</summary>
    /// <param name="body">Turns the side to which the middle joint bends.</param>
    public (Quaternion Upper, Quaternion Lower) Solve(Vector3 root, Vector3 end, Quaternion body)
    {
        float a = _upper.Length(), b = _lower.Length();
        var way = end - root;
        float d = Math.Clamp(way.Length(), MathF.Abs(a - b) + 0.02f, Length * 0.998f);
        var along = Geo.Unit(way);
        // The limb swings from where it points at rest and takes the bend along. Only pointing the opposite way would leave it undecided.
        Vector3 rest = Vector3.Transform(_along, body), bend = Vector3.Transform(_pole, body);
        float same = Vector3.Dot(rest, along);
        if (same > -0.98f) { var axis = Vector3.Cross(rest, along); bend = Vector3.Transform(bend, Quaternion.Normalize(new Quaternion(axis, 1 + same))); }
        var pole = Geo.Across(bend, along);
        float x = (a * a - b * b + d * d) / (2 * d), y = MathF.Sqrt(MathF.Max(0, a * a - x * x));
        Vector3 upper = along * x + pole * y, lower = along * d - upper, normal = Vector3.Cross(along, pole);
        return (Turn(_upper, _normal, upper, normal), Turn(_lower, _normal, lower, normal));
    }

    private static Quaternion Turn(Vector3 from, Vector3 fromNormal, Vector3 to, Vector3 toNormal) => Quaternion.Normalize(Frame(to, toNormal) * Quaternion.Conjugate(Frame(from, fromNormal)));
    private static Quaternion Frame(Vector3 way, Vector3 normal)
    {
        var x = Geo.Unit(way);
        var y = Geo.Across(normal, x);
        var z = Vector3.Cross(x, y);
        return Quaternion.CreateFromRotationMatrix(new(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, 0, 0, 0, 1));
    }
}

/// <summary>Values over time for one-shot movements: every channel runs softly through its own keys and never beyond them.</summary>
public sealed class Keys(float[] start)
{
    private readonly SortedDictionary<int, List<(float Time, float Value)>> _tracks = [];

    public void Set(int channel, float time, float value)
    {
        if (!_tracks.TryGetValue(channel, out var track)) _tracks[channel] = track = [(0, start[channel])];
        if (time <= track[^1].Time && track.Count > 1) throw new InvalidOperationException("Keys have to follow each other.");
        if (time <= 0) track[0] = (0, value); else track.Add((time, value));
    }

    /// <summary>Lets every channel return to where it started.</summary>
    public void Home(float time) { foreach (int channel in _tracks.Keys.ToArray()) Set(channel, time, start[channel]); }

    public float[] At(float time)
    {
        var values = (float[])start.Clone();
        foreach (var (channel, k) in _tracks)
        {
            int i = k.FindLastIndex(x => x.Time <= time);
            if (i >= k.Count - 1) { values[channel] = k[^1].Value; continue; }
            float w = k[i + 1].Time - k[i].Time, t = (time - k[i].Time) / w, a = Slope(i) * w, b = Slope(i + 1) * w, t2 = t * t, t3 = t2 * t;
            values[channel] = k[i].Value * (2 * t3 - 3 * t2 + 1) + a * (t3 - 2 * t2 + t) + k[i + 1].Value * (3 * t2 - 2 * t3) + b * (t3 - t2);

            float Slope(int n)
            {
                if (n == 0 || n == k.Count - 1) return 0;
                float before = (k[n].Value - k[n - 1].Value) / (k[n].Time - k[n - 1].Time), after = (k[n + 1].Value - k[n].Value) / (k[n + 1].Time - k[n].Time);
                return before * after <= 0 ? 0 : 2 * before * after / (before + after);
            }
        }
        return values;
    }
}

/// <summary>Measures what an eye would catch: feet that slide and skin under the ground.</summary>
public static class Motion
{
    /// <param name="Slide">Farthest a planted foot strays from its place on the ground, in metres.</param>
    /// <param name="Below">Deepest point under the ground, in metres.</param>
    /// <param name="Jump">Largest turn of a bone within a thirtieth of a second, in degrees.</param>
    /// <param name="Digger">The bone whose skin goes deepest.</param>
    public readonly record struct Result(float Slide, float Below, float Jump, string Jumper, string Digger = "", string Slider = "");

    /// <summary>The movements that an eye would call broken, and why. Pushed far enough, some proportions leave nothing to stand on.</summary>
    public static IReadOnlyList<(string Name, string Why)> Trouble(Monster m, Func<bool>? stop = null)
    {
        // A giant may be off by more than a dwarf.
        float size = m.Sculpture.Scale;
        var found = new List<(string, string)>();
        foreach (string name in m.Moves.Names)
        {
            if (stop?.Invoke() == true) break;
            var c = m.Moves.Find(name)!;
            var q = Check(m, c);
            var why = new List<string>();
            if (q.Slide > 0.02f * size) why.Add($"its feet slide {q.Slide * 100:0} cm");
            if (!c.Digs && !c.Swims && q.Below > 0.05f * size) why.Add($"it sinks {q.Below * 100:0} cm into the ground");
            if (q.Jump > 100) why.Add("a limb jerks");
            if (c.Name.StartsWith("Death") && Rest(m, c).First().Height > 0.05f * size) why.Add($"it ends up {Rest(m, c).First().Height * 100:0} cm above the ground");
            if (why.Count > 0) found.Add((name, string.Join(" and ", why)));
        }
        return found;
    }

    /// <summary>How high the lowest point of each part is in the last frame, in metres: tells what a fallen body lies on.</summary>
    public static IEnumerable<(string Bone, float Height)> Rest(Monster m, Clip c)
    {
        var bones = m.Sculpture.Skeleton.Bones;
        var matrices = new Posed(m.Sculpture.Skeleton, c.Frames[^1], c.Mover, m.Sculpture.Scale).Matrices();
        return m.Levels[0].Vertices.Where(v => v.Weights.X > 0.5f).GroupBy(v => (int)v.Bone0).Select(g => (bones[g.Key].Name, g.Min(v => Posed.Skin(v, matrices).Y))).OrderBy(x => x.Item2);
    }

    public static Result Check(Monster m, Clip c)
    {
        var skeleton = m.Sculpture.Skeleton;
        float slide = 0, below = 0, jump = 0;
        string jumper = "", digger = "", slider = "";
        var places = new Dictionary<int, Vector3>();
        int n = c.Frames.Length;
        // Twice around, so that the seam of a loop is looked at as well.
        for (int i = 0; i < (c.Loop ? n * 2 : n); i++)
        {
            float time = c.Loop ? c.Duration * i / n : c.Time(i);
            var posed = new Posed(skeleton, c.Frames[i % n], c.Mover, m.Sculpture.Scale);
            foreach (int b in places.Keys.Except(c.Planted[i % n]).ToArray()) places.Remove(b);
            foreach (int b in c.Planted[i % n])
            {
                var way = c.Travel(time);
                var at = Vector3.Transform(posed.Joints[b], Quaternion.CreateFromAxisAngle(Vector3.UnitY, way.Y)) + way with { Y = 0 };
                if (!places.TryGetValue(b, out var place)) places[b] = place = at;
                float moved = new Vector2(at.X - place.X, at.Z - place.Z).Length();
                if (moved > slide) (slide, slider) = (moved, $"{skeleton.Bones[b].Name} at {time:0.00} s");
            }
            if (i < n)
            {
                var matrices = posed.Matrices();
                foreach (var v in m.Levels[0].Vertices)
                {
                    float y = Posed.Skin(v, matrices).Y;
                    if (y < below) (below, digger) = (y, skeleton.Bones[(int)v.Bone0].Name);
                }
                if (!c.Loop && i == n - 1) continue;
                float step = 30 * (c.Loop ? c.Duration / n : c.Duration / (n - 1));
                for (int b = 0; b < skeleton.Bones.Count; b++)
                {
                    float turn = 2 * MathF.Acos(Math.Clamp(MathF.Abs(Quaternion.Dot(c.Frames[i].Turns[b], c.Frames[(i + 1) % n].Turns[b])), 0, 1)) * 180 / MathF.PI / step;
                    if (turn > jump) (jump, jumper) = (turn, skeleton.Bones[b].Name);
                }
            }
        }
        return new(slide, -below, jump, jumper, digger, slider);
    }
}

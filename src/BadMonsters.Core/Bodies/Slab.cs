using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// One plate of an armour that grew: it lies on whatever is below it, starts under the plate before it, lifts off toward its free
/// end and is broken there. Places on it are counted across from -1 to 1 and along from 0 to 1.
/// </summary>
internal sealed class Slab
{
    /// <summary>What it lies on.</summary>
    public required Func<Vector3, float> Skin { get; init; }
    /// <summary>Where its middle line starts, inside of the body, and where that runs to.</summary>
    public required Vector3 From { get; init; }
    public required Vector3 Along { get; init; }
    /// <summary>The way out to it, and from there around the line to where across is 1.</summary>
    public required Vector3 Up { get; init; }
    public required Vector3 Side { get; init; }
    public required float Length { get; init; }
    /// <summary>From which angle to which it reaches, in degrees from up toward the side, at even steps along.</summary>
    public required (float From, float To)[] Rows { get; init; }
    /// <summary>How much longer it is at even steps across: the teeth of its free edge.</summary>
    public required float[] Teeth { get; init; }
    public required float Thick { get; init; }
    /// <summary>How far its underside is off the skin at its start and at its free end.</summary>
    public float Low { get; init; }
    public float High { get; init; } = 0.05f;
    /// <summary>How much higher it is along its middle.</summary>
    public float Ridge { get; init; } = 0.02f;

    /// <summary>How far the teeth of its free edge bend up, for each metre that they are long.</summary>
    public float Curl { get; init; }
    /// <summary>How much further off the skin its edge toward the side is, like the edge of a roof.</summary>
    public float Flare { get; init; }

    private const float Part = MathF.PI / 180;
    private static float Step(float[] line, float at) { at = Geo.Clamp01(at) * (line.Length - 1); int k = Math.Min((int)at, line.Length - 2); return Geo.Lerp(line[k], line[k + 1], at - k); }
    private float Tooth(float u) => Step(Teeth, (u + 1) / 2);
    private (float From, float To) Row(float v) { float at = Geo.Clamp01(v) * (Rows.Length - 1); int k = Math.Min((int)at, Rows.Length - 2); return (Geo.Lerp(Rows[k].From, Rows[k + 1].From, at - k), Geo.Lerp(Rows[k].To, Rows[k + 1].To, at - k)); }
    private float Under(float u, float v) { v = Geo.Clamp01(v); return Geo.Lerp(Low, High, v * v) + Curl * MathF.Max(0, Tooth(Math.Clamp(u, -1, 1))) * v * v * v * v + Flare * Geo.Smooth(0.1f, 1, u) * Geo.Smooth(0, 0.5f, v); }
    private float Over(float u, float v) => Under(u, v) + Thick * (0.75f + 0.5f * Geo.Clamp01(v)) + Ridge * (1 - MathF.Min(1, MathF.Abs(u))) * Geo.Smooth(0, 0.6f, v);

    /// <summary>Where a point is on it, and how far that is outside of its edge, less than 0 inside.</summary>
    public (float U, float V, float Rim) Place(Vector3 p)
    {
        var d = p - From;
        float at = Vector3.Dot(d, Along), x = Vector3.Dot(d, Side), y = Vector3.Dot(d, Up), far = MathF.Sqrt(x * x + y * y), angle = MathF.Atan2(x, y) / Part, v = at / Length, u = 0, tooth = 0, half = 1;
        for (int i = 0; i < 4; i++)
        {
            var (from, to) = Row(v);
            half = (to - from) / 2;
            u = (angle - (from + to) / 2) / half;
            tooth = Tooth(Math.Clamp(u, -1, 1));
            // Solves at = v * length + v * v * tooth.
            float root = Length * Length + 4 * tooth * MathF.Max(0, at);
            v = MathF.Abs(tooth) < 1e-4f ? at / Length : (MathF.Sqrt(MathF.Max(0, root)) - Length) / (2 * tooth);
        }
        return (u, v, MathF.Max(MathF.Max(-at, at - Length - tooth), (MathF.Abs(u) - 1) * half * Part * far));
    }

    public Vector3 At(float u, float v, bool over)
    {
        var (from, to) = Row(v);
        float angle = Geo.Lerp(from, to, (u + 1) / 2) * Part, high = over ? Over(u, v) : Under(u, v);
        return Clay.Touch(p => Skin(p) - high, From + Along * (v * Length + v * v * Tooth(u)), Up * MathF.Cos(angle) + Side * MathF.Sin(angle), 1.5f);
    }

    public float Distance(Vector3 p)
    {
        var (u, v, rim) = Place(p);
        float d = Skin(p);
        return MathF.Max(MathF.Max(d - Over(u, v), Under(u, v) - d), rim);
    }

    public Part Make(string name, string bone, int columns, int rows, int[] budget, IFinish finish, float density = 1)
    {
        var c = new Cage();
        int zone = c.Zone("bone:" + bone), chart = c.Chart(name, density), below = c.Chart("under " + name, 0.5f);
        int Point(int r, int k, bool over) => c.Add(At(k * 2f / columns - 1, r / (float)rows, over));
        var top = new int[rows + 1, columns + 1];
        for (int r = 0; r <= rows; r++) for (int k = 0; k <= columns; k++) top[r, k] = Point(r, k, true);
        for (int r = 0; r < rows; r++) for (int k = 0; k < columns; k++) c.Face(top[r, k], top[r, k + 1], top[r + 1, k + 1], top[r + 1, k], chart, zone);
        // Its rim: up one side, along the free end, down the other. Its start is under another plate and stays open.
        (int R, int K)[] round = [.. Enumerable.Range(0, rows).Select(r => (r, 0)), .. Enumerable.Range(0, columns).Select(k => (rows, k)), .. Enumerable.Range(0, rows + 1).Select(r => (rows - r, columns))];
        int[] foot = [.. round.Select(q => Point(q.R, q.K, false))];
        for (int i = 0; i + 1 < round.Length; i++) c.Face(top[round[i].R, round[i].K], top[round[i + 1].R, round[i + 1].K], foot[i + 1], foot[i], chart, zone);
        c.Cut(top[rows, 0], foot[rows]);
        c.Cut(top[rows, columns], foot[rows + columns]);
        // And as much of its underside as one sees when it is raised.
        int[] inner = [.. Enumerable.Range(0, columns + 1).Select(k => k == 0 ? foot[rows - 1] : k == columns ? foot[rows + columns + 1] : Point(rows - 1, k, false))];
        for (int k = 0; k < columns; k++) c.Face(foot[rows + k], foot[rows + k + 1], inner[k + 1], inner[k], below, zone);
        // The same along the edge that stands off like a roof.
        if (Flare > 0)
        {
            int Edge(int r) => foot[rows + columns + rows - r];
            int near = inner[columns - 1];
            for (int r = rows - 2; r >= 0; r--) { int next = Point(r, columns - 1, false); c.Face(near, Edge(r + 1), Edge(r), next, below, zone); near = next; }
        }
        return new() { Name = name, Slot = Slot.Horn, Skin = Distance, Cage = c, Budget = budget, Finish = finish, Finer = 1, Rounds = 1, Relax = 0, SoftWeights = 0 };
    }
}

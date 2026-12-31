using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>The shape of one scale: a pointed tile with a low roof, a bevel all around, and a bend. All its faces are flat cuts.</summary>
internal sealed record Scute
{
    /// <summary>Across in half widths, along in lengths from the middle; its free end is a point.</summary>
    public Vector2[] Outline { get; init; } = [new(0, -0.55f), new(0.80f, -0.48f), new(1, -0.12f), new(0.74f, 0.33f), new(0, 0.58f), new(-0.74f, 0.33f), new(-1, -0.12f), new(-0.80f, -0.48f)];

    public required Vector3 Middle { get; init; }
    public required Vector3 Up { get; init; }
    public required Vector3 Along { get; init; }
    public required Vector3 Across { get; init; }
    public required float Half { get; init; }
    public required float Length { get; init; }
    public required float Thick { get; init; }
    public required float Lift { get; init; }
    public required float Bend { get; init; }
    public required float Sag { get; init; }
    /// <summary>How much thicker it gets toward its free end, and how much its roof falls to both sides.</summary>
    public float Tilt { get; init; } = 1.70f;
    public float Ridge { get; init; } = 0.10f;
    public float Bevel => Thick * 0.62f;

    /// <summary>One that is bent like what it lies on.</summary>
    /// <param name="skin">What it lies on.</param>
    /// <param name="inside">A point inside of that, below its middle.</param>
    /// <param name="up">From there out to it.</param>
    public static Scute On(Func<Vector3, float> skin, Vector3 inside, Vector3 up, Vector3 back, float half, float length, float thick, float lift)
    {
        const float reach = 0.6f;
        var middle = Clay.Touch(skin, inside, Geo.Unit(up), reach);
        var n = Geo.Unit(Clay.Slope(skin, middle, half * 0.3f));
        Vector3 along = Geo.Across(back, n), across = Vector3.Cross(along, n);
        float Drop(Vector3 way, float far) => MathF.Max(0, -Vector3.Dot(Clay.Touch(skin, middle + way * far - n * half * 2, n, half * 4) - middle, n));
        float bend = Math.Clamp((Drop(across, half * 0.7f) + Drop(-across, half * 0.7f)) / 2 / (0.49f * half * half), 0, 1.1f / half), sag = Math.Clamp((Drop(along, length * 0.4f) + Drop(-along, length * 0.4f)) / 2 / (0.16f * length * length), 0, 0.5f / length);
        return new() { Middle = middle, Up = n, Along = along, Across = across, Half = half, Length = length, Thick = thick, Lift = lift, Bend = bend, Sag = sag };
    }

    /// <summary>Its rim, its bevel and its roof as a cage.</summary>
    public Cage Cage(string name, float density, string zone)
    {
        var c = new Cage();
        int chart = c.Chart(name, density), on = c.Zone(zone), count = Outline.Length;
        int[] Ring(Vector2[] outline, Func<Vector2, float> high) => [.. outline.Select(p => c.Add(World(p.X, p.Y, high(p))))];
        int[] foot = Ring(Edge(0), _ => -0.35f * Thick), rim = Ring(Edge(0), p => Top(p.X, p.Y) - Bevel), top = Ring(Edge(Bevel), p => Top(p.X, p.Y));
        c.Join(foot, rim, _ => (chart, on));
        c.Join(rim, top, _ => (chart, on));
        for (int i = 0; i < count; i += 2) c.Cut(foot[i], rim[i]);
        int peak = c.Add(World(0, 0, Top(0, 0)));
        for (int i = 0; i < count; i += 2) c.Face(top[(i + count - 1) % count], top[i], top[i + 1], peak, chart, on);
        return c;
    }

    private (Vector2 Way, float Far)[]? _sides;
    /// <summary>The sides of the outline as lines: which way they look, and how far from the middle.</summary>
    private (Vector2 Way, float Far)[] Lines => _sides ??= [.. Outline.Select((p, i) =>
    {
        Vector2 a = p * new Vector2(Half, Length), b = Outline[(i + 1) % Outline.Length] * new Vector2(Half, Length), d = Vector2.Normalize(b - a), way = new(d.Y, -d.X);
        return (way, Vector2.Dot(way, a));
    })];

    /// <summary>The corners, moved inward.</summary>
    public Vector2[] Edge(float inward) => [.. Enumerable.Range(0, Outline.Length).Select(i =>
    {
        var (a, b) = (Lines[(i + Outline.Length - 1) % Outline.Length], Lines[i]);
        float p = a.Far - inward, q = b.Far - inward, det = a.Way.X * b.Way.Y - a.Way.Y * b.Way.X;
        return new Vector2(p * b.Way.Y - q * a.Way.Y, a.Way.X * q - b.Way.X * p) / det;
    })];

    /// <summary>How high its roof is.</summary>
    public float Top(float u, float v) => Lift + Thick * (1.25f + Tilt * v / Length) - MathF.Abs(u) * Ridge;
    public Vector3 World(float u, float v, float high) => Middle + Across * u + Along * v + Up * (high - Bend * u * u - Sag * v * v);
    /// <summary>Which way its roof looks at a place.</summary>
    public Vector3 Normal(float u, float v) => Geo.Unit(Up + Across * 2 * Bend * u + Along * 2 * Sag * v);
    public Vector3 Local(Vector3 p)
    {
        var d = p - Middle;
        float u = Vector3.Dot(d, Across), v = Vector3.Dot(d, Along);
        return new(u, v, Vector3.Dot(d, Up) + Bend * u * u + Sag * v * v);
    }
    /// <summary>How far outside of its outline, less than 0 inside.</summary>
    public float Outside(Vector2 at) { float most = float.MinValue; foreach (var (way, far) in Lines) most = MathF.Max(most, Vector2.Dot(way, at) - far); return most; }

    public float Distance(Vector3 p)
    {
        var q = Local(p);
        float side = Outside(new(q.X, q.Y)), roof = q.Z - Top(q.X, q.Y);
        return MathF.Max(MathF.Max(MathF.Max(side, roof), (side + roof + Bevel) * 0.7071f), -q.Z - 0.5f * Thick - 0.01f);
    }
}

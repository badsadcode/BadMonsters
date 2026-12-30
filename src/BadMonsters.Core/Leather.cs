using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// The shape of a bat's wing: skin stretched between an arm, long fingers that spread from its wrist, and the body. It is laid out
/// flat, x away from the body and y forward, from the shoulder; how high each place lies follows from that.
/// </summary>
public sealed class Sail
{
    public required Vector3 Root { get; init; }
    public required Vector3 Out { get; init; }
    public required Vector3 Fore { get; init; }
    public required Vector3 Up { get; init; }
    /// <summary>Lines across the skin, each from the front of the wing over a middle point to its edge.</summary>
    public required (Vector2 From, Vector2 Over, Vector2 To)[] Ribs { get; init; }
    /// <summary>What holds the skin up: the arm and the fingers, as short straight pieces, each with its half width.</summary>
    public required (Vector2 A, Vector2 B, float Wide)[] Bones { get; init; }
    public required float Rise { get; init; }
    public required float Droop { get; init; }
    /// <summary>How far the skin sags between two fingers.</summary>
    public required float Sag { get; init; }
    public required float Size { get; init; }
    private Vector2[]? _outline;

    public Vector2 On(int rib, float part)
    {
        var (a, over, b) = Ribs[rib];
        return Vector2.Lerp(Vector2.Lerp(a, over, part), Vector2.Lerp(over, b, part), part);
    }
    public Vector2 Place(Vector3 p) => new(Vector3.Dot(p - Root, Out), Vector3.Dot(p - Root, Fore));

    /// <summary>How far the nearest bone is, and its half width.</summary>
    public (float Off, float Wide) Bone(Vector2 q)
    {
        float best = 9, wide = 0;
        foreach (var (a, b, w) in Bones) { float off = To(q, a, b); if (off < best) (best, wide) = (off, w); }
        return (best, wide);
    }
    private static float To(Vector2 q, Vector2 a, Vector2 b) { var ab = b - a; return Vector2.Distance(q, a + ab * Geo.Clamp01(Vector2.Dot(q - a, ab) / ab.LengthSquared())); }

    /// <summary>Metres to its edge, less than 0 inside.</summary>
    public float Edge(Vector2 q)
    {
        // Up the first finger, along the torn edge, and back along the front.
        _outline ??= [.. Enumerable.Range(0, 5).Select(i => On(0, i / 4f)), .. Enumerable.Range(1, Ribs.Length - 1).Select(i => Ribs[i].To), .. Enumerable.Range(1, Ribs.Length - 1).Reverse().Select(i => Ribs[i].From)];
        float best = float.MaxValue;
        bool inside = false;
        for (int i = 0, j = _outline.Length - 1; i < _outline.Length; j = i++)
        {
            Vector2 a = _outline[i], b = _outline[j];
            if (a == b) continue;
            best = MathF.Min(best, To(q, a, b));
            if (a.Y > q.Y != b.Y > q.Y && q.X < (b.X - a.X) * (q.Y - a.Y) / (b.Y - a.Y) + a.X) inside = !inside;
        }
        return inside ? -best : best;
    }
    public float Lies(Vector2 q) => q.X * Rise - Droop * q.X * q.X / Size - Sag * Geo.Smooth(0, 0.17f * Size, Bone(q).Off);
    public static float Half(float edge) => 0.003f + 0.007f * Geo.Smooth(0, -0.12f, edge);
    public Vector3 At(int rib, float part, float side)
    {
        var q = On(rib, part);
        return Root + Out * q.X + Fore * q.Y + Up * (Lies(q) + side * Half(Edge(q)));
    }

    /// <summary>To one side only, 1 for the upper one: everything beyond it is inside.</summary>
    public float Side(Vector3 p, float side)
    {
        var q = Place(p);
        float edge = Edge(q), d = side * (Vector3.Dot(p - Root, Up) - Lies(q)) - Half(edge), past = edge - 0.03f;
        return past > 0 ? MathF.Sqrt(past * past + MathF.Max(0, d) * MathF.Max(0, d)) : d;
    }

    /// <summary>To its upper or lower side. Goes on a little past its edge, so that a side looks up or down to its very end.</summary>
    public float Distance(Vector3 p)
    {
        float away = Vector3.Distance(p, Root) - Size * 1.75f;
        if (away > 0.1f) return away;
        var q = Place(p);
        float edge = Edge(q), flat = MathF.Abs(Vector3.Dot(p - Root, Up) - Lies(q)) - Half(edge), past = edge - 0.03f;
        return past > 0 ? MathF.Sqrt(past * past + MathF.Max(0, flat) * MathF.Max(0, flat)) : MathF.Max(flat, past);
    }
}

/// <summary>Bare skin of a bat's wing: thin, wrinkled, dark where it is thick, veins with light in them, black and torn at the edge.</summary>
public sealed class Leather : IFinish
{
    public required Sail Wing { get; init; }
    public required Vector3 Skin { get; init; }
    /// <summary>Where it is so thin that light comes through.</summary>
    public required Vector3 Thin { get; init; }
    public required Vector3 Bone { get; init; }
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    public float Glow { get; init; } = 1;
    public float Worn { get; init; } = 0.5f;
    public float Dirt { get; init; } = 0.4f;
    public uint Seed { get; init; }

    private static Vector3 Flat(Vector2 q) => new(q.X, 0, q.Y);
    private float Finger(Vector2 q) { var (off, wide) = Wing.Bone(q); return MathF.Sqrt(MathF.Max(0, 1 - off * off / (wide * wide))); }
    /// <summary>Vessels that branch: thick ones and a net of thin ones.</summary>
    private (float Thick, float Fine) Vessels(Vector2 q)
    {
        var p = Flat(q) + Noise.Vector(Flat(q) * 5, Seed) * 0.05f;
        return (Geo.Smooth(0.052f, 0.012f, Noise.Cells(p / 0.23f, Seed + 1).Edge), Geo.Smooth(0.10f, 0.02f, Noise.Cells(p / 0.075f, Seed + 2).Edge));
    }
    private float Wrinkle(Vector2 q) => 1 - MathF.Abs(Noise.Value(Flat(q) * 24 + Noise.Vector(Flat(q) * 7, Seed + 3) * 1.3f, Seed + 4)) * 2;

    public float Relief(Vector3 p)
    {
        var q = Wing.Place(p);
        var (thick, fine) = Vessels(q);
        float bone = Finger(q);
        return bone * 0.016f + (1 - bone) * (thick * 0.0032f + fine * 0.0010f + Wrinkle(q) * 0.0022f * Geo.Smooth(0.16f, 0.01f, Wing.Bone(q).Off) + Noise.Fractal(Flat(q) * 8, Seed + 5, 3) * 0.005f);
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        var q = Wing.Place(p);
        var at = Flat(q);
        var (thick, fine) = Vessels(q);
        float bone = Finger(q), off = Wing.Bone(q).Off, edge = -Wing.Edge(q), patch = Noise.Fractal(at * 4, Seed + 6, 3), grain = Noise.Fractal(at * 45, Seed + 7, 2);
        // Thinnest in the middle between two fingers and toward the edge.
        float thin = Geo.Clamp01(Geo.Smooth(0.02f, 0.17f, off) * 0.75f + Geo.Smooth(0.35f, 0.05f, edge) * 0.25f + patch * 0.45f);
        var color = Vector3.Lerp(Skin * 0.62f, Thin, thin * 0.85f) * (1 + grain * 0.22f + Wrinkle(q) * 0.10f);
        color = Vector3.Lerp(color, Skin * 0.40f, fine * 0.35f + thick * 0.35f);
        float scar = Worn * Geo.Smooth(0.05f, 0, MathF.Abs(Noise.Value(new Vector3(at.X * 5, 0, at.Z * 26), Seed + 8))) * Geo.Smooth(0.2f, 0.5f, Noise.Value(at * 4, Seed + 9));
        color = Vector3.Lerp(color, new Vector3(0.52f, 0.36f, 0.32f), scar * 0.6f);
        color = Vector3.Lerp(color, new Vector3(0.050f, 0.030f, 0.035f), Geo.Smooth(0.050f, 0.004f, edge + patch * 0.05f) * 0.9f);
        color = Vector3.Lerp(color, Bone * (0.85f + grain * 0.3f + patch * 0.3f), Geo.Smooth(0.15f, 0.75f, bone));
        // Light runs out from the wrist in the thick vessels and fades before the edge.
        float reach = Vector2.Distance(q, Wing.Ribs[0].From) / Wing.Size;
        float glow = Geo.Clamp01(thick * Geo.Smooth(0.85f, 0.10f, reach + patch * 0.35f) * (1 - Geo.Smooth(0.1f, 0.5f, bone)) * Geo.Smooth(0.03f, 0.10f, edge) * 0.62f * Glow);
        color = Vector3.Lerp(color, Vector3.Lerp(Light * new Vector3(0.95f, 0.62f, 0.45f), Hot, Geo.Smooth(0.55f, 1, glow)), Geo.Smooth(0, 0.5f, glow));
        color = Vector3.Lerp(color, new Vector3(0.235f, 0.180f, 0.135f), Dirt * Geo.Smooth(0.15f, 0.55f, Noise.Fractal(at * 5, Seed + 10, 3)) * 0.5f * (1 - glow));
        color *= Geo.Lerp(0.6f, 1, Geo.Smooth(0.05f, 0.6f, open));
        return new(Vector3.Clamp(color, Vector3.Zero, Vector3.One), Math.Clamp(0.46f + thin * 0.10f + bone * 0.05f + grain * 0.10f, 0.12f, 1), glow);
    }
}

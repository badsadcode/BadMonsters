using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// The shape of a fungus that grows out of something: a half round shelf, or a whole cap. It arches, its rim is wavy and torn. A point
/// of it is told by its turn around the root and by how far out it is, from 0 to 1 at the rim.
/// </summary>
public sealed class Shelf
{
    public required Vector3 Root { get; init; }
    /// <summary>The way it grows, and the way its upper side looks.</summary>
    public required Vector3 Out { get; init; }
    public required Vector3 Up { get; init; }
    /// <summary>Turns in radians of the corners of its rim, smallest first, and how far out each is. A whole cap begins and ends at the same one.</summary>
    public required float[] Turns { get; init; }
    public required float[] Reach { get => _reach; init { _reach = value; _most = value.Max(); _mean = value.Average(); } }
    private readonly float[] _reach = [];
    private readonly float _most, _mean;
    /// <summary>How much higher its root is than its rim, as a part of its size.</summary>
    public required float Dome { get; init; }
    /// <summary>How far its rim goes up and down, as a part of its size, how often, and where it begins.</summary>
    public required float Wave { get; init; }
    public required int Waves { get; init; }
    /// <summary>How far the rim rolls down, as a part of its size.</summary>
    public float Curl { get; init; }
    public float Phase { get; init; }
    /// <summary>Half as thick as it is at the root, and at the rim.</summary>
    public required float Thick { get; init; }
    public float Rim { get; init; } = 0.0045f;
    public bool Whole => Turns[^1] - Turns[0] > 6.2f;
    public float Size => _mean;
    private Vector3 Side => Vector3.Cross(Up, Out);

    public (float Turn, float Far, float High) Place(Vector3 p)
    {
        var d = p - Root;
        float x = Vector3.Dot(d, Out), z = Vector3.Dot(d, Side);
        return (MathF.Atan2(z, x), MathF.Sqrt(x * x + z * z), Vector3.Dot(d, Up));
    }
    public float Edge(float turn)
    {
        int i = 0;
        while (i < Turns.Length - 2 && turn > Turns[i + 1]) i++;
        return Geo.Lerp(_reach[i], _reach[i + 1], Geo.Clamp01((turn - Turns[i]) / (Turns[i + 1] - Turns[i])));
    }
    /// <summary>How high its middle is.</summary>
    public float Lies(float turn, float part)
    {
        float q = part * part, roll = Geo.Clamp01((part - 0.55f) / 0.45f);
        return _mean * (Dome * (1 - q) - Curl * roll * roll + Wave * q * (MathF.Sin(Waves * turn + Phase) + 0.45f * MathF.Sin((Waves + 2) * turn + Phase * 2.3f)));
    }
    public float Half(float part) => Geo.Lerp(Thick, Rim, Geo.Smooth(0, 1, part));
    public Vector3 At(float turn, float part, float side = 0)
    {
        float far = Edge(turn) * part;
        return Root + (Out * MathF.Cos(turn) + Side * MathF.Sin(turn)) * far + Up * (Lies(turn, part) + side * Half(part));
    }

    /// <summary>To its upper or lower side. Goes on a little past its rim, so that a side looks up or down to its very end.</summary>
    public float Distance(Vector3 p)
    {
        float away = Vector3.Distance(p, Root) - _most * (1.1f + Dome + Wave);
        if (away > 0.1f) return away;
        var (turn, far, high) = Place(p);
        float part = far / Edge(turn);
        return Past(turn, far, (MathF.Abs(high - Lies(turn, MathF.Min(part, 1.05f))) - Half(part)) * Flat(part));
    }

    /// <summary>To one side only, 1 for the upper one: everything beyond it is inside.</summary>
    public float One(Vector3 p, float side)
    {
        var (turn, far, high) = Place(p);
        float part = far / Edge(turn);
        return Past(turn, far, (side * (high - Lies(turn, MathF.Min(part, 1.05f))) - Half(part)) * Flat(part));
    }
    /// <summary>A height is more than a distance where it is steep.</summary>
    private float Flat(float part) { float steep = 2 * Dome * MathF.Min(part, 1) + Wave * 2 + Curl * 4 * Geo.Clamp01((part - 0.55f) / 0.45f); return 1 / MathF.Sqrt(1 + steep * steep); }
    private float Past(float turn, float far, float d)
    {
        float past = MathF.Max(far - Edge(turn), Whole ? -1 : MathF.Max(Turns[0] - turn, turn - Turns[^1]) * far) - 0.03f;
        return past > 0 ? MathF.Sqrt(past * past + MathF.Max(0, d) * MathF.Max(0, d)) : d;
    }
}

/// <summary>
/// The skin of a <see cref="Shelf"/>. Above: rings of colour from year to year, radial wrinkles, slime. Below: gills that fork on their
/// way to the rim, and light between them where the spores ripen.
/// </summary>
public sealed class Fungus : IFinish
{
    public required Shelf Shape { get; init; }
    public required bool Above { get; init; }
    public required Vector3 Cap { get; init; }
    public required Vector3 Edge { get; init; }
    /// <summary>The ridges of the gills. Between them it is the colour of the cap, but darker.</summary>
    public required Vector3 Gills { get; init; }
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    public float Glow { get; init; } = 1;
    /// <summary>How deep gills and wrinkles are.</summary>
    public float Deep { get; init; } = 1;
    public float Wet { get; init; } = 0.5f;
    public float Dirt { get; init; } = 0.4f;
    public uint Seed { get; init; }

    /// <summary>1 on a gill, 0 between two. They fork where there is room for twice as many.</summary>
    private float Gill(Vector3 p, float turn, float far)
    {
        const float wide = 0.0105f;
        float bent = turn + Noise.Fractal(p * 9, Seed + 1, 2) * 0.10f, count = MathF.Max(1, far * MathF.Tau / wide), step = MathF.Log2(count), less = MathF.Floor(step);
        float On(float n) => 1 - MathF.Abs(2 * (bent * n / MathF.Tau - MathF.Floor(bent * n / MathF.Tau)) - 1);
        float n = MathF.Pow(2, less);
        return Geo.Lerp(On(n), On(n * 2), Geo.Smooth(0.35f, 0.75f, step - less));
    }

    public float Relief(Vector3 p)
    {
        var (turn, far, _) = Shape.Place(p);
        float part = far / Shape.Edge(turn);
        if (!Above) return Geo.Smooth(0.1f, 0.9f, Gill(p, turn, far)) * 0.0055f * Deep * Geo.Smooth(1.0f, 0.93f, part) + Noise.Fractal(p * 30, Seed + 2, 2) * 0.0008f;
        // Wrinkles run out from the root: noise that is long in that direction.
        var ray = new Vector3(MathF.Cos(turn), 0, MathF.Sin(turn)) * (5 + 3 * part) + Vector3.UnitY * far * 7;
        float wrinkle = 1 - MathF.Abs(Noise.Fractal(ray, Seed + 3, 2)) * 2.4f, ring = part * 5 + Noise.Fractal(p * 7, Seed + 4, 2) * 0.9f;
        return (wrinkle * 0.0042f * Geo.Smooth(0.05f, 0.5f, part) + MathF.Sin(ring * MathF.Tau) * 0.0016f + Noise.Fractal(p * 11, Seed + 5, 2) * 0.005f) * Deep + Noise.Fractal(p * 60, Seed + 6, 2) * 0.0005f;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        var (turn, far, _) = Shape.Place(p);
        float part = far / Shape.Edge(turn), cloud = Noise.Fractal(p * 5, Seed + 7, 3), fine = Noise.Fractal(p * 50, Seed + 8, 2), glow = 0;
        Vector3 color;
        float rough;
        if (Above)
        {
            float ring = part + Noise.Fractal(p * 7, Seed + 4, 2) * 0.16f, band = 0.5f + 0.5f * MathF.Sin(ring * 5 * MathF.Tau), wrinkle = Geo.Smooth(-0.004f, 0.006f, relief);
            color = Vector3.Lerp(Cap * 0.62f, Cap * 1.18f, band * 0.45f + wrinkle * 0.55f) * (1 + cloud * 0.5f + fine * 0.22f);
            // Paler outward, and something like rust in the newest ring.
            color = Vector3.Lerp(color, Edge, Geo.Smooth(0.45f, 1.02f, ring + cloud * 0.35f) * 0.62f);
            color = Vector3.Lerp(color, new Vector3(0.62f, 0.33f, 0.13f) * (0.8f + wrinkle * 0.4f), Geo.Smooth(0.22f, 0.50f, Noise.Fractal(p * 6.5f + new Vector3(9), Seed + 9, 3) + part * 0.12f) * 0.55f);
            var (near, _, id) = Noise.Cells(p * 26, Seed + 10);
            color = Vector3.Lerp(color, Cap * 0.26f, Geo.Smooth(0.26f, 0.16f, near) * (id > 0.62f ? 0.75f : 0));
            color = Vector3.Lerp(color, new Vector3(0.16f, 0.13f, 0.11f), Dirt * Geo.Smooth(0.10f, 0.45f, cloud) * 0.5f);
            rough = Geo.Lerp(0.78f, 0.30f, Geo.Clamp01(Wet * (0.75f + cloud))) + fine * 0.08f;
        }
        else
        {
            float gill = Gill(p, turn, far), fold = Geo.Smooth(0.15f, 0.85f, gill);
            color = Vector3.Lerp(Cap * 0.30f, Gills * Geo.Lerp(0.75f, 1.15f, part), fold) * (1 + cloud * 0.45f + fine * 0.15f);
            // Spores ripen between the gills, in patches, and some of them are brighter than the rest.
            float ripe = Geo.Smooth(-0.12f, 0.42f, Noise.Fractal(p * 8, Seed + 11, 3) + 0.10f - part * 0.22f);
            var (near, _, id) = Noise.Cells(p * 85, Seed + 12);
            float spore = Geo.Smooth(0.30f, 0.12f, near) * (id > 0.55f ? 1 : 0) * Geo.Smooth(0.05f, 0.35f, ripe + 0.1f);
            glow = Geo.Clamp01(Glow * MathF.Max((1 - fold) * ripe * 0.55f, spore)) * Geo.Smooth(1.0f, 0.90f, part);
            color = Vector3.Lerp(color, Vector3.Lerp(Light, Hot, spore), Geo.Smooth(0, 0.55f, glow));
            rough = Geo.Lerp(0.72f, 0.38f, Wet) + fine * 0.06f;
        }
        // The rim is dry, pale, and here and there burnt.
        color = Vector3.Lerp(color, Vector3.Lerp(Edge * 1.10f, Cap * 0.25f, Geo.Smooth(0.05f, 0.25f, cloud)), Geo.Smooth(0.955f, 0.995f, part) * 0.8f);
        color *= Geo.Lerp(0.45f, 1, Geo.Smooth(0.05f, 0.6f, open)) * (Above ? 1 : 0.9f);
        return new(Vector3.Clamp(color, Vector3.Zero, Vector3.One), Math.Clamp(rough, 0.12f, 1), glow);
    }
}

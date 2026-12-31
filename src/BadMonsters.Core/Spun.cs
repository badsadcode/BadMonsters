using System.Numerics;

namespace BadMonsters.Core;

/// <summary>Silk wound around something in bands of thread, with a soft light behind it. Cheaper than <see cref="Silk"/>, which shows who is in it.</summary>
public sealed class Spun : IFinish
{
    /// <summary>What it is wound around: from one end to the other.</summary>
    public required Vector3 A { get; init; }
    public required Vector3 B { get; init; }
    public required float Radius { get; init; }
    public required Vector3 Thread { get; init; }
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    /// <summary>How bright it is at a point, from 0 to 1.</summary>
    public required Func<Vector3, float> Bright { get; init; }
    public float Glow { get; init; } = 1;
    public float Dirt { get; init; } = 0.3f;
    public uint Seed { get; init; }

    /// <summary>Threads and the bands they lie in. Lengths in radii, so that it looks the same on something large.</summary>
    private (float Line, float Band) Wound(Vector3 p)
    {
        Vector3 way = Geo.Unit(B - A), off = p - A, side = Geo.Across(MathF.Abs(way.X) < 0.8f ? Vector3.UnitX : Vector3.UnitZ, way);
        float along = Vector3.Dot(off, way) / Radius, turn = MathF.Atan2(Vector3.Dot(off, Vector3.Cross(way, side)), Vector3.Dot(off, side)) / MathF.Tau, wild = Noise.Fractal(p / Radius * 1.4f, Seed, 2);
        // A whole number of threads per turn, so that they meet.
        float One(float up, float round, float bend) { float v = along * up + turn * round + wild * bend; return MathF.Abs(v - MathF.Round(v)) * 2; }
        float a = along * 1.9f + turn * 2 + wild * 0.7f, b = along * 1.5f - turn * 3 + wild * 0.6f, inA = a - MathF.Floor(a), inB = b - MathF.Floor(b);
        bool over = inA > 0.45f;
        float fine = over ? One(13, 6, 2.2f) : One(11, -8, 2.4f), cord = MathF.Min(One(1.6f, 3, 0.8f) / 0.08f, One(1.3f, -4, 0.9f) / 0.07f);
        return (MathF.Max(Geo.Smooth(0.70f, 0.15f, fine) * 0.45f, Geo.Smooth(1, 0.35f, cord)), over ? 0.45f + 0.55f * inA : 0.45f * inB);
    }

    public float Relief(Vector3 p) { var (line, band) = Wound(p); return (line * 0.012f + (band - 0.5f) * 0.035f + Noise.Fractal(p / Radius * 3, Seed + 1, 2) * 0.014f) * Radius; }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        var (line, band) = Wound(p);
        float patch = Noise.Fractal(p / Radius * 1.5f, Seed + 2, 3), fine = Noise.Fractal(p / Radius * 18, Seed + 3, 2);
        var color = Thread * (0.84f + 0.20f * line + 0.16f * (band - 0.5f) + patch * 0.18f + fine * 0.05f) * Geo.Lerp(0.5f, 1, Geo.Smooth(0.05f, 0.7f, open));
        color = Vector3.Lerp(color, new Vector3(0.24f, 0.19f, 0.15f), Geo.Clamp01(Dirt * Geo.Smooth(0.05f, 0.6f, patch) * 0.8f));
        // Threads hold the light back, gaps between the bands let it through.
        float glow = Geo.Clamp01(Bright(p) * (1 - 0.50f * line) * (1.15f - 0.55f * band) * (1 + patch * 0.6f));
        color = Vector3.Lerp(color, Vector3.Lerp(Light * new Vector3(0.96f, 0.80f, 0.62f), Hot, Geo.Smooth(0.5f, 0.9f, glow)), Geo.Smooth(0.05f, 0.70f, glow) * 0.85f);
        return new(color, 0.55f - line * 0.10f, Geo.Clamp01(glow * Glow));
    }
}

/// <summary>Shell that has been polished until the world shows in it: almost black, wet to the eye, with hairlines and chips where something struck it.</summary>
public sealed class Mirror : IFinish
{
    public required Vector3 Middle { get; init; }
    /// <summary>Upward on the plate, as long as half of it.</summary>
    public required Vector3 High { get; init; }
    public required Vector3 Shell { get; init; }
    public required Vector3 Plate { get; init; }
    /// <summary>How near its edge a point is, from 0 inside to 1.</summary>
    public required Func<Vector3, float> Edge { get; init; }
    public float Worn { get; init; } = 0.5f;
    public float Dirt { get; init; } = 0.4f;
    public uint Seed { get; init; }

    private float Tall => High.Length();
    /// <summary>Rings of growth, as on a tortoise.</summary>
    private float Growth(Vector3 p) { float v = Edge(p) * 5 + Noise.Value(p / Tall * 3, Seed) * 0.35f, f = v - MathF.Floor(v); return Geo.Smooth(0.16f, 0.02f, MathF.Min(f, 1 - f)) * Geo.Smooth(0.10f, 0.35f, Edge(p)); }
    /// <summary>Cracks that run out from where it was hit.</summary>
    private float Crack(Vector3 p) => Geo.Smooth(0.030f, 0.004f, Noise.Cells((p + Noise.Vector(p / Tall * 5, Seed + 1) * Tall * 0.10f) / (Tall * 0.62f), Seed + 2).Edge) * Geo.Smooth(0.02f, 0.30f, Noise.Fractal(p / Tall * 1.7f, Seed + 3, 2)) * Geo.Clamp01(Worn * 1.6f);
    private float Chip(Vector3 p) => Geo.Smooth(0.30f, 0.42f, Noise.Fractal(p / Tall * 7, Seed + 4, 3) + (Edge(p) - 0.85f) * 0.9f * Worn) * Geo.Smooth(0.6f, 0.95f, Edge(p));

    public float Relief(Vector3 p) => (-Growth(p) * 0.005f - Crack(p) * 0.009f - Chip(p) * 0.022f) * Tall;

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float up = Vector3.Dot(p - Middle, High) / High.LengthSquared(), patch = Noise.Fractal(p / Tall * 2.2f, Seed + 5, 3), fine = Noise.Fractal(p / Tall * 30, Seed + 6, 2), edge = Edge(p);
        var color = Vector3.Lerp(Shell * 0.16f, Shell * 0.42f, Geo.Smooth(-0.5f, 0.6f, patch + up * 0.35f));
        // Oil on black water, in slow bands.
        float oil = Noise.Fractal(p / Tall * 1.3f + new Vector3(0, up, 0), Seed + 7, 2), rim = Geo.Smooth(0.45f, 1, edge);
        color = Vector3.Lerp(color, Vector3.Lerp(new(0.05f, 0.24f, 0.30f), new(0.21f, 0.10f, 0.30f), Geo.Smooth(-0.25f, 0.25f, oil)), 0.22f + 0.30f * rim);
        color = Vector3.Lerp(color, Plate, Growth(p) * 0.10f * (0.4f + rim) + rim * 0.20f);
        float crack = Crack(p), chip = Chip(p), scuff = Worn * Geo.Smooth(0.22f, 0.5f, Noise.Fractal(p * new Vector3(9, 3, 9) / Tall, Seed + 8, 3)) * 0.5f;
        color = Vector3.Lerp(color, new(0.40f, 0.42f, 0.38f), Geo.Clamp01(chip * 0.8f + scuff * 0.18f));
        color *= (1 - crack * 0.7f) * Geo.Lerp(0.5f, 1, Geo.Smooth(0.05f, 0.7f, open)) * (1 + fine * 0.08f);
        float mud = Geo.Clamp01(Dirt * 1.5f * Geo.Smooth(-0.55f, -1.05f, up + patch * 0.25f));
        color = Vector3.Lerp(color, new Vector3(0.235f, 0.180f, 0.135f) * (1 + fine * 0.3f), mud * 0.85f);
        return new(color, Math.Clamp(0.09f + scuff * 0.30f + chip * 0.6f + crack * 0.4f + mud * 0.8f, 0.07f, 1));
    }
}

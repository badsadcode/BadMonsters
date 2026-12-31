using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// The soft hide of something that lives under sand: folded in rings, pale and scoured below, with sand that stays in every fold.
/// Sizes are for a body one unit high.
/// </summary>
public sealed record Sandhide : IFinish
{
    public required Vector3 Skin { get; init; }
    public required Vector3 Pale { get; init; }
    public required Vector3 Sand { get; init; }
    public required Vector3 Flesh { get; init; }
    public required Vector3 Light { get; init; }
    /// <summary>Where it is not hide but the wet inside of the throat, from 0 to 1.</summary>
    public Func<Vector3, float> Inner { get; init; } = _ => 0;
    /// <summary>Where one looks down its throat and sees nothing, from 0 to 1.</summary>
    public Func<Vector3, float> Hole { get; init; } = _ => 0;
    /// <summary>Spots that send out light.</summary>
    public (Vector3 At, float Radius)[] Spots { get; init; } = [];
    public float Glow { get; init; } = 1;
    public float Worn { get; init; } = 0.5f;
    public float Dirt { get; init; } = 0.5f;
    public float Wet { get; init; } = 0.4f;
    public uint Seed { get; init; }

    /// <summary>0 in a fold, 1 on the back of a ring.</summary>
    private float Ring(Vector3 p)
    {
        float at = p.Z / 0.115f + Noise.Fractal(p * 2.2f, Seed, 2) * 0.7f, f = at - MathF.Floor(at);
        return MathF.Pow(MathF.Sin(f * MathF.PI), 0.6f);
    }
    private float Spot(Vector3 p, float reach) { float most = 0; foreach (var (at, r) in Spots) most = MathF.Max(most, Geo.Smooth(reach, reach * 0.55f, Vector3.Distance(p, at) / r)); return most; }

    public float Relief(Vector3 p)
    {
        float folds = Ring(p) * 0.020f - 0.012f, wrinkles = Geo.Smooth(0.16f, 0.02f, Noise.Cells(p * new Vector3(9, 9, 16), Seed + 1).Edge) * -0.006f;
        return Geo.Lerp(folds + wrinkles + Noise.Fractal(p * 7, Seed + 2, 3) * 0.008f, Noise.Fractal(p * 5, Seed + 3, 2) * 0.02f, Inner(p)) + (Spot(p, 1.5f) - Spot(p, 1)) * 0.012f;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float ring = Ring(p), patch = Noise.Fractal(p * 1.7f, Seed + 4, 3), fine = Noise.Fractal(p * 26, Seed + 5, 2), below = Geo.Smooth(0.15f, -0.55f, normal.Y + patch * 0.25f);
        var color = Vector3.Lerp(Skin * (0.95f + patch * 0.5f), Pale, below * 0.75f);
        color *= Geo.Lerp(0.42f, 1, Geo.Smooth(0.05f, 0.6f, ring)) * (1 + fine * 0.2f);
        // Rubbed raw where the rings stand out.
        color = Vector3.Lerp(color, Pale * 1.05f, Geo.Smooth(0.8f, 1, ring) * Geo.Smooth(0.0f, 0.35f, patch + Worn * 0.3f) * Worn * 0.55f);
        // Sand lies in the folds and on whatever looks up.
        float sand = Dirt * Geo.Clamp01(Geo.Smooth(0.75f, 0.2f, ring) * 0.55f + Geo.Smooth(0.25f, 0.95f, normal.Y) * Geo.Smooth(-0.25f, 0.35f, Noise.Fractal(p * 4.5f, Seed + 6, 3)) * 1.1f);
        color = Vector3.Lerp(color, Sand * (1 + fine * 0.25f), sand);
        float rough = Geo.Lerp(0.72f, 0.95f, sand), inner = Inner(p);
        if (inner > 0)
        {
            var flesh = Flesh * (0.75f + 0.8f * Geo.Smooth(-0.4f, 0.4f, Noise.Fractal(p * new Vector3(6, 6, 2.5f), Seed + 7, 3))) * Geo.Lerp(0.5f, 1, open);
            (color, rough) = (Vector3.Lerp(color, flesh, inner), Geo.Lerp(rough, 0.55f - 0.35f * Wet, inner));
        }
        float hole = Hole(p);
        (color, rough) = (color * (1 - 0.94f * hole), Geo.Lerp(rough, 1, hole));
        float lit = Spot(p, 1), rim = Spot(p, 1.6f) - lit;
        color = Vector3.Lerp(color * (1 - rim * 0.6f), Light, lit);
        return new(color, Math.Clamp(Geo.Lerp(rough, 0.3f, lit), 0.1f, 1), Geo.Clamp01(lit * Glow));
    }
}

/// <summary>Hide that has turned to stone: layer upon layer in the colours of a canyon, dark where wind and sun got to it, broken at its edges.</summary>
public sealed record Sandstone : IFinish
{
    public required Vector3 Stone { get; init; }
    /// <summary>The dark crust of its oldest faces.</summary>
    public required Vector3 Varnish { get; init; }
    public required Vector3 Sand { get; init; }
    public required Vector3 Flesh { get; init; }
    /// <summary>The way in which it has grown: layers lie across it.</summary>
    public required Vector3 Along { get; init; }
    public float Layer { get; init; } = 0.075f;
    public Func<Vector3, float> Inner { get; init; } = _ => 0;
    /// <summary>Where it is ground bare and bright, such as the edge of a spade, from 0 to 1.</summary>
    public Func<Vector3, float> Edge { get; init; } = _ => 0;
    public float Worn { get; init; } = 0.5f;
    public float Dirt { get; init; } = 0.5f;
    public float Wet { get; init; } = 0.4f;
    public uint Seed { get; init; }

    private (float Step, float Id) Bed(Vector3 p)
    {
        float at = Vector3.Dot(p, Along) / Layer + Noise.Fractal(p * 3.1f, Seed, 3) * 1.3f, floor = MathF.Floor(at);
        return (at - floor, Noise.Value(new(floor * 7.31f, 3.7f, Seed % 97), Seed + 1));
    }
    private float Crack(Vector3 p) => Geo.Smooth(0.07f, 0.015f, Noise.Cells(p * 2.2f + Noise.Vector(p * 6, Seed + 2) * 0.22f, Seed + 3).Edge) * Geo.Smooth(0.0f, -0.28f, Noise.Fractal(p * 2, Seed + 4, 2) - 0.25f * Worn);
    private float Chip(Vector3 p) => Geo.Smooth(0.26f, 0.38f, Noise.Fractal(p * 6.5f, Seed + 5, 2) + 0.12f * Worn);

    public float Relief(Vector3 p)
    {
        var (step, id) = Bed(p);
        float beds = MathF.Sqrt(step) * 0.014f + id * 0.010f - Geo.Smooth(0.88f, 1, step) * 0.014f;
        float stone = beds - Crack(p) * 0.022f - Chip(p) * 0.018f + Noise.Fractal(p * 15, Seed + 6, 2) * 0.005f;
        return Geo.Lerp(stone, Noise.Fractal(p * 6, Seed + 7, 2) * 0.016f, Inner(p));
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        var (step, id) = Bed(p);
        float patch = Noise.Fractal(p * 1.9f, Seed + 8, 3), fine = Noise.Fractal(p * 28, Seed + 9, 2), chip = Chip(p), crack = Crack(p);
        // Every layer had its own weather: pale, ochre, or red with iron.
        var color = Stone * (0.86f + id * 0.42f) * Vector3.Lerp(Vector3.One, new(0.92f, 0.62f, 0.46f), Geo.Smooth(0.12f, 0.55f, id + patch * 0.35f));
        color = Vector3.Lerp(color, Varnish * (0.9f + patch * 0.5f), Geo.Smooth(-0.55f, 0.42f, patch + id * 0.35f + normal.Y * 0.22f) * (1 - chip) * (0.95f - 0.25f * Worn));
        color = Vector3.Lerp(color, Stone * 1.18f, chip * 0.55f + Edge(p) * 0.7f * Geo.Smooth(-0.5f, 0.2f, patch + Worn * 0.4f));
        color *= (1 + fine * 0.22f) * Geo.Lerp(0.62f, 1, Geo.Smooth(0, 0.35f, step)) * (1 - crack * 0.6f) * Geo.Lerp(0.55f, 1, Geo.Smooth(0.05f, 0.6f, open));
        float sand = Dirt * Geo.Clamp01(Geo.Smooth(0.45f, 1, normal.Y) * Geo.Smooth(-0.05f, 0.40f, Noise.Fractal(p * 3.7f, Seed + 10, 3) + 0.05f) * 1.1f + crack * 0.7f + Geo.Smooth(0.55f, 0.15f, open) * 0.6f);
        color = Vector3.Lerp(color, Sand * (1 + fine * 0.25f), sand);
        float rough = Geo.Lerp(0.78f - 0.16f * Edge(p), 0.95f, sand), inner = Inner(p);
        if (inner > 0)
        {
            var flesh = Flesh * (0.75f + 0.8f * Geo.Smooth(-0.4f, 0.4f, Noise.Fractal(p * new Vector3(3, 6, 7), Seed + 11, 3))) * Geo.Lerp(0.5f, 1, open);
            (color, rough) = (Vector3.Lerp(color, flesh, inner), Geo.Lerp(rough, 0.55f - 0.35f * Wet, inner));
        }
        return new(color, Math.Clamp(rough, 0.1f, 1));
    }
}

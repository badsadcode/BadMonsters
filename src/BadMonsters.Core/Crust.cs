using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// What bugs build with: rock and earth, chewed to pellets and glued together with resin in layers. It has cracked while it dried,
/// drips of resin have run down it, and scraps of old shells stick in it.
/// </summary>
public sealed record Crust : IFinish
{
    public required Vector3 Rock { get; init; }
    public required Vector3 Earth { get; init; }
    /// <summary>The colour of the shells that are in it.</summary>
    public required Vector3 Scrap { get; init; }
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    /// <summary>How coarse all of it is.</summary>
    public float Grain { get; init; } = 1;
    /// <summary>How much of the light inside comes out through the cracks, from 0 to 1.</summary>
    public Func<Vector3, float> Heat { get; init; } = _ => 0;
    /// <summary>Where one looks right into the light, from 0 to 1.</summary>
    public Func<Vector3, float>? Fire { get; init; }
    /// <summary>Round holes to see into, such as the ends of pipes.</summary>
    public (Vector3 At, float Radius)[] Holes { get; init; } = [];
    public float Glow { get; init; } = 1;
    public float Cracks { get; init; } = 0.5f;
    public float Wet { get; init; } = 0.4f;
    public float Dirt { get; init; } = 0.5f;
    /// <summary>Up to where the mud of the place has splashed.</summary>
    public float Mud { get; init; }
    public uint Seed { get; init; }

    private Vector3 Warp(Vector3 p) => p + Noise.Vector(p * 5, Seed + 1) * 0.055f + Noise.Vector(p * 16, Seed + 21) * 0.010f;
    /// <summary>1 in the middle of a crack. They run mostly up and down, like in something that has dried from outside.</summary>
    private float Crack(Vector3 p) => Geo.Smooth(0.075f, 0.018f, Noise.Cells(Warp(Warp(p)) * new Vector3(7.0f, 2.7f, 7.0f) / Grain, Seed + 2).Edge) * Geo.Smooth(0.40f, 0.0f, Noise.Fractal(p * 2.6f, Seed + 3, 2) + 0.75f - 1.15f * Cracks);
    /// <summary>1 where resin has run down over it.</summary>
    private float Resin(Vector3 p) => Geo.Smooth(0.20f, 0.46f, Noise.Fractal(p * new Vector3(9, 1.6f, 9) / Grain, Seed + 4, 2) - 0.12f + 0.30f * Wet);
    private float Hole(Vector3 p) { float most = 0; foreach (var (at, r) in Holes) most = MathF.Max(most, Geo.Smooth(1.05f, 0.72f, Vector3.Distance(p, at) / r)); return most; }

    public float Relief(Vector3 p)
    {
        float layer = p.Y / 0.052f + Noise.Fractal(p * 4, Seed + 5, 2) * 1.6f, step = layer - MathF.Floor(layer), resin = Resin(p);
        // Each course of the wall bulges out over the one below.
        float courses = (MathF.Sqrt(step) * (1 - Geo.Smooth(0.86f, 1, step)) - 0.5f) * 0.0085f;
        float pellets = (Geo.Smooth(0.62f, 0.10f, Noise.Cells(p / 0.030f, Seed + 6).Near) - 0.5f) * 0.0075f;
        return (Geo.Lerp(courses + pellets + Noise.Fractal(p * 11, Seed + 7, 3) * 0.011f, Noise.Value(p * 14, Seed + 8) * 0.003f + 0.006f, resin * 0.75f) - Crack(p) * 0.017f - Hole(p) * 0.020f) * Grain;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float patch = Noise.Fractal(p * 2.8f, Seed + 9, 3), fine = Noise.Fractal(p * 30, Seed + 10, 2), resin = Resin(p), crack = Crack(p), hole = Hole(p), high = Geo.Smooth(-0.002f, 0.010f, relief / Grain);
        var pellet = Noise.Cells(p / 0.030f, Seed + 6);
        var color = Vector3.Lerp(Rock * (0.95f + patch * 0.45f), Earth, Geo.Clamp01(high * (0.36f + patch * 0.55f) + Geo.Smooth(0.75f, 1, pellet.Id) * 0.35f));
        // Bits of shell among the pellets.
        color = Vector3.Lerp(color, Scrap * 0.85f, Geo.Smooth(0.925f, 0.94f, pellet.Id) * Geo.Smooth(0.45f, 0.30f, pellet.Near) * 0.8f);
        color *= 1 + fine * 0.24f;
        float rough = 0.88f - 0.12f * high;
        color = Vector3.Lerp(color, Vector3.Lerp(Rock * 0.9f, Light * new Vector3(0.36f, 0.27f, 0.25f), 0.42f + patch * 0.3f), resin * 0.72f);
        rough = Geo.Lerp(rough, 0.52f - 0.36f * Wet, resin);
        rough = Geo.Lerp(rough, 0.35f, Wet * Geo.Smooth(0.1f, 0.6f, patch + 0.35f) * 0.4f);
        color *= Geo.Lerp(0.42f, 1, Geo.Smooth(0.05f, 0.7f, open)) * (1 - crack * 0.72f);
        float mud = Dirt * 1.3f * Geo.Smooth(Mud, Mud * 0.15f, p.Y + patch * 0.08f) * (Mud > 0 ? 1 : 0);
        color = Vector3.Lerp(color, new Vector3(0.215f, 0.165f, 0.125f) * (1 + fine * 0.3f), Geo.Clamp01(mud) * 0.7f);
        float heat = Geo.Clamp01(Heat(p)), fire = Fire?.Invoke(p) ?? 0;
        // Light in the cracks, light through the resin, and the open light of a mouth or a pipe.
        float glow = MathF.Max(MathF.Max(crack * Geo.Smooth(0.05f, 0.5f, heat) * Geo.Clamp01(0.55f + 0.9f * Noise.Fractal(p * 3.3f, Seed + 22, 2) + heat * 0.4f), resin * heat * 0.32f), MathF.Max(fire * (0.80f + 0.35f * patch), hole * (0.35f + 0.65f * heat)));
        color = Vector3.Lerp(color, Vector3.Lerp(Light * new Vector3(0.90f, 0.68f, 0.50f), Hot, Geo.Smooth(0.70f, 1, glow)), Geo.Smooth(0.04f, 0.55f, glow));
        return new(color, Math.Clamp(rough, 0.10f, 1), Geo.Clamp01(glow * Glow));
    }
}

/// <summary>A single thread of slime or silk.</summary>
public sealed record Strand : IFinish
{
    public required Vector3 Color { get; init; }
    public float Rough { get; init; } = 0.4f;
    public float Glow { get; init; }
    public float Size { get; init; } = 0.05f;
    public uint Seed { get; init; }
    public float Relief(Vector3 p) => Noise.Value(p / Size, Seed) * Size * 0.05f;
    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open) => new(Color * (0.92f + 0.30f * Noise.Fractal(p / Size, Seed, 2)) * Geo.Lerp(0.6f, 1, open), Rough, Geo.Clamp01(Glow));
}

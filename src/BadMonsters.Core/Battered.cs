using System.Numerics;

namespace BadMonsters.Core;

/// <summary>A shell that has been shot at for years: dents, bullet holes with cracked rims, and moss where rain stays. Lies over another finish.</summary>
public sealed record Battered : IFinish
{
    public required Carapace Shell { get; init; }
    /// <summary>How much it has been hit, from 0 to 1.</summary>
    public float Hits { get; init; } = 0.6f;
    public float Moss { get; init; } = 0.6f;
    /// <summary>Where it digs or wades, from 0 to 1.</summary>
    public Func<Vector3, float>? Earth { get; init; }
    public uint Seed { get; init; }

    private const float Apart = 0.30f;

    /// <summary>Hole: 1 inside of one. Rim: chipped ring around it. Few places are hit, but those often.</summary>
    private (float Hole, float Rim) Shot(Vector3 p)
    {
        var (near, _, id) = Noise.Cells(p / Apart, Seed + 40);
        float there = id < Hits * 0.80f ? 1 : 0, size = 0.075f + 0.055f * Geo.Smooth(0, 0.6f, id), far = near / size + Noise.Value(p * 38, Seed + 41) * 0.35f;
        return (Geo.Smooth(1.0f, 0.55f, far) * there, Geo.Smooth(2.5f, 1.5f, far) * Geo.Smooth(0.7f, 1.1f, far) * there);
    }

    /// <summary>Wide shallow bowls.</summary>
    private float Dent(Vector3 p) { var (near, _, id) = Noise.Cells(p / 0.62f, Seed + 42); return id < Hits * 0.8f ? Geo.Smooth(0.34f, 0.05f, near) : 0; }
    /// <summary>Long gouges, all in about the same direction.</summary>
    private float Gouge(Vector3 p)
    {
        var way = Geo.Unit(new Vector3(0.45f, 0.1f, 1));
        var q = p - way * (Vector3.Dot(p, way) * 0.975f);
        return Geo.Smooth(0.075f, 0.015f, MathF.Abs(Noise.Value(q * 6, Seed + 43))) * Geo.Smooth(0.30f, 0.50f, Noise.Value(p * 2.4f, Seed + 44)) * Geo.Smooth(0, 0.4f, Hits);
    }

    public float Relief(Vector3 p)
    {
        var (hole, rim) = Shot(p);
        return Shell.Relief(p) - Dent(p) * 0.022f - hole * 0.020f - rim * 0.0050f * (0.6f + Noise.Value(p * 50, Seed + 45)) - Gouge(p) * 0.009f;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        var t = Shell.Paint(p, normal, MathF.Max(relief, -0.004f), open);
        var (hole, rim) = Shot(p);
        float gouge = Gouge(p), fine = Noise.Fractal(p * 48, Seed + 46, 2), bare = Geo.Clamp01(rim * (0.65f + fine * 0.5f) + gouge * 0.75f + Dent(p) * Geo.Smooth(0.1f, 0.4f, Noise.Fractal(p * 14, Seed + 47, 2)) * 0.5f);
        var color = Vector3.Lerp(t.Color, new Vector3(0.50f, 0.49f, 0.40f) * (1 + fine * 0.25f), bare * 0.80f);
        color = Vector3.Lerp(color, new Vector3(0.035f, 0.032f, 0.035f), hole * 0.88f);
        float rough = Geo.Lerp(MathF.Min(0.95f, t.Rough + 0.16f), 0.78f, MathF.Max(bare, hole));
        // Moss: on top, in hollows, in cushions with a ragged rim.
        float patch = Noise.Fractal(p * 2.6f, Seed + 48, 3) + Noise.Fractal(p * 13, Seed + 49, 2) * 0.35f + Geo.Smooth(0, -0.012f, relief) * 0.22f;
        float moss = Geo.Smooth(0.44f - 0.36f * Moss, 0.52f - 0.36f * Moss, patch) * Geo.Smooth(0.25f, 0.75f, normal.Y) * (1 - rim * 0.7f) * Geo.Smooth(0, 0.15f, Moss) * (1 - t.Glow);
        color = Vector3.Lerp(color, Vector3.Lerp(new(0.060f, 0.075f, 0.030f), new(0.165f, 0.180f, 0.070f), Geo.Smooth(-0.35f, 0.4f, Noise.Fractal(p * 30, Seed + 50, 3))), moss * 0.88f);
        rough = Geo.Lerp(rough, 0.96f, moss);
        if (Earth is not null)
        {
            float caked = Geo.Smooth(0.42f, 0.62f, Earth(p) + Noise.Fractal(p * 7, Seed + 51, 3) * 0.55f + (relief < 0 ? 0.08f : 0)) * (1 - t.Glow);
            color = Vector3.Lerp(color, new Vector3(0.150f, 0.112f, 0.078f) * (1 + fine * 0.45f + Noise.Fractal(p * 16, Seed + 52, 2) * 0.35f), caked * 0.90f);
            rough = Geo.Lerp(rough, 0.93f, caked);
        }
        return t with { Color = color, Rough = rough };
    }
}

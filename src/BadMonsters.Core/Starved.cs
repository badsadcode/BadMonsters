using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// Skin with nothing left under it but tendons: strands that run along every limb, dry pale ridges between dark furrows, and splits
/// through which one sees raw flesh.
/// </summary>
public sealed class Starved : IFinish
{
    /// <summary>Flush is the flesh in the splits, crease the dark between the strands, spot the dry ridges.</summary>
    public required Palette Palette { get; init; }
    public required IReadOnlyList<Mark> Marks { get; init; }
    /// <summary>The lines along which the strands run.</summary>
    public required IReadOnlyList<(Vector3 A, Vector3 B, float Radius)> Grain { get; init; }
    /// <summary>From 0 on the skin to 1 inside the mouth.</summary>
    public required Func<Vector3, float> Inside { get; init; }
    public uint Seed { get; init; }
    public float Rough { get; init; } = 1;
    public float Raw { get; init; } = 0.5f;
    public float Wet { get; init; } = 0.3f;
    public float Dirt { get; init; } = 0.35f;

    private float Most(MarkKind kind, Vector3 p)
    {
        float most = 0;
        foreach (var m in Marks) if (m.Kind == kind) most = MathF.Max(most, m.At(p));
        return most;
    }

    /// <summary>Strands along the limbs near a point: 1 on top of one, 0 between two.</summary>
    /// <param name="Thick">Tendons as thick as a finger.</param>
    /// <param name="Thin">Fibres of the skin over them.</param>
    private (float Thick, float Thin) Strands(Vector3 p)
    {
        float thick = 0, thin = 0, all = 0;
        foreach (var (a, b, radius) in Grain)
        {
            float near = 1 - Geo.Smooth(0.8f, 1.9f, Geo.ToSegment(p, a, b) / radius);
            if (near <= 0) continue;
            near *= near;
            var way = Geo.Unit(b - a);
            var q = p + Noise.Vector(p * 5, Seed + 1) * 0.026f;
            q -= way * (Vector3.Dot(q, way) * 0.84f);
            thick += near * Geo.Clamp01(1 - MathF.Abs(Noise.Fractal(q * 20, Seed + 2, 2)) * 2.6f);
            thin += near * Geo.Clamp01(1 - MathF.Abs(Noise.Fractal(q * 52, Seed + 3, 2)) * 2.2f);
            all += near;
        }
        return all > 0.001f ? (thick / all, thin / all) : (0.5f, 0.5f);
    }

    /// <summary>Where the skin has split: along the strands, more where somebody has marked it.</summary>
    private float Split(Vector3 p, float thick)
    {
        float here = Noise.Fractal(p * 3.4f + Noise.Vector(p * 8, Seed + 5) * 0.12f, Seed + 4, 3) + Most(MarkKind.Raw, p) * 0.62f + (0.45f - thick) * 0.55f;
        return Geo.Smooth(0.60f, 0.72f, here + Raw * 0.34f) * Geo.Smooth(0, 0.08f, Raw) * (1 - Most(MarkKind.Tender, p));
    }

    public float Relief(Vector3 p)
    {
        float inside = Inside(p), firm = 1 - MathF.Max(Most(MarkKind.Tender, p) * 0.75f, inside);
        var (thick, thin) = Strands(p);
        float height = ((thick - 0.5f) * 0.0105f + (thin - 0.5f) * 0.0034f) * Rough * firm + Noise.Fractal(p * 7, Seed + 6, 3) * 0.005f * firm + Noise.Fractal(p * 48, Seed + 7, 2) * 0.0014f;
        height -= Split(p, thick) * 0.0065f * firm;
        foreach (var m in Marks)
        {
            if (m.Kind != MarkKind.Fold) continue;
            float far = Vector3.Distance(p, m.A) / m.Radius;
            if (far >= 1) continue;
            float at = Vector3.Dot(p - m.A, Geo.Unit(m.B - m.A)) + Noise.Fractal(p * 7, Seed + 8, 2) * 0.03f, spacing = m.Radius * 0.19f, wave = MathF.Abs(at / spacing - MathF.Floor(at / spacing) - 0.5f) * 2;
            height -= Geo.Smooth(0.55f, 0, wave) * 0.007f * m.Amount * Rough * (1 - Geo.Smooth(0.4f, 1, far));
        }
        // Ridges across the roof of the mouth.
        return height + (1 - MathF.Abs(Noise.Fractal(p * new Vector3(6, 16, 16), Seed + 9, 2)) * 2.2f) * 0.006f * inside;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float cloud = Noise.Fractal(p * 3.0f, Seed + 10, 3), fine = Noise.Fractal(p * 44, Seed + 11, 2), blotch = Noise.Fractal(p * 8 + Noise.Vector(p * 6, Seed + 13) * 0.4f, Seed + 12, 3);
        var (thick, thin) = Strands(p);
        float under = Geo.Smooth(0.05f, 0.9f, -normal.Y + cloud * 0.5f), above = Geo.Smooth(0.10f, 0.9f, normal.Y + cloud * 0.6f);
        var color = Vector3.Lerp(Vector3.Lerp(Palette.Side, Palette.Belly, under), Palette.Back, above) * (1 + fine * 0.20f + cloud * 0.30f);
        color = Vector3.Lerp(color, Palette.Back, Geo.Smooth(0.12f, 0.5f, blotch) * 0.45f);
        color = Vector3.Lerp(Palette.Crease, color, 0.34f + 0.66f * Geo.Smooth(0.02f, 0.55f, thick * 0.75f + thin * 0.35f));
        // What stands out is dry and pale.
        color = Vector3.Lerp(color, Palette.Spot, Geo.Smooth(0.58f, 1.02f, thick * 0.55f + thin * 0.45f + cloud * 0.35f + fine * 0.25f) * 0.55f);
        // Blood shows through where the skin is thin, long before it splits.
        float split = Split(p, thick), sore = Geo.Clamp01(Most(MarkKind.Flush, p) * (0.60f + blotch * 0.5f) + Geo.Smooth(0.10f, 0.50f, blotch + Most(MarkKind.Raw, p) * 0.5f) * Raw * 0.35f + Most(MarkKind.Tender, p) * 0.35f);
        color = Vector3.Lerp(color, Palette.Flush * (0.55f + 0.55f * thick), sore * 0.72f);
        color = Vector3.Lerp(color, Vector3.Lerp(Palette.Flush * 0.45f, Palette.Flush * 1.30f, Geo.Smooth(0.2f, 0.9f, thin)), split * 0.88f);
        color = Vector3.Lerp(color, new Vector3(0.25f, 0.22f, 0.19f) * (1 + fine * 0.3f), Dirt * Geo.Smooth(0.38f, 0.0f, p.Y + cloud * 0.25f) * 0.55f);
        color *= Geo.Lerp(0.34f, 1, Geo.Smooth(0.08f, 0.75f, open));
        float rough = Geo.Lerp(0.80f, 0.36f, Wet) + fine * 0.08f - split * 0.30f, inside = Inside(p);
        if (inside > 0)
        {
            var flesh = Palette.Flush * (0.65f + 0.55f * Geo.Smooth(-0.35f, 0.4f, Noise.Fractal(p * 14, Seed + 14, 3))) * Geo.Lerp(0.30f, 1.05f, open);
            (color, rough) = (Vector3.Lerp(color, flesh, inside), Geo.Lerp(rough, 0.30f, inside));
        }
        return new(Vector3.Clamp(color, Vector3.Zero, Vector3.One), Math.Clamp(rough, 0.12f, 1));
    }
}

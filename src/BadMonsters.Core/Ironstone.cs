using System.Numerics;

namespace BadMonsters.Core;

/// <summary>Armour that is half stone and half ore: layers that have split, chipped edges, and rust that starts in the cracks and runs down.</summary>
public sealed class Ironstone : IFinish
{
    public required Vector3 Stone { get; init; }
    public required Vector3 Dark { get; init; }
    public required Vector3 Pale { get; init; }
    /// <summary>How far a point is outside of its edge, less than 0 inside.</summary>
    public required Func<Vector3, float> Edge { get; init; }
    /// <summary>The way its layers run.</summary>
    public required Vector3 Along { get; init; }
    public uint Seed { get; init; }
    public float Rough { get; init; } = 1;
    public float Rust { get; init; } = 0.5f;
    public float Dirt { get; init; } = 0.4f;
    public float Wet { get; init; }

    private static readonly Vector3 Brown = Geo.Rgb(0x4E2817), Orange = Geo.Rgb(0x96491E), Bright = Geo.Rgb(0xC2712F);

    private Vector3 Drawn(Vector3 p) => p - Along * Vector3.Dot(p, Along) * 0.72f;
    /// <summary>Steps where one layer has come off the next.</summary>
    private float Layer(Vector3 p) { float at = Noise.Fractal(Drawn(p) * 5.5f + Noise.Vector(p * 3, Seed) * 0.4f, Seed + 1, 3) * 3.2f, f = at - MathF.Floor(at); return Geo.Smooth(0, 0.35f, f) * Geo.Smooth(1, 0.35f, f); }
    private float Crack(Vector3 p) => Geo.Smooth(0.050f, 0.008f, Noise.Cells(p * 4.2f + Noise.Vector(p * 5, Seed + 2) * 0.60f, Seed + 3).Edge) * Geo.Smooth(0.0f, 0.30f, Noise.Fractal(p * 3.2f, Seed + 4, 2));
    private float Pit(Vector3 p) => Geo.Smooth(0.30f, 0.12f, Noise.Cells(p * 34, Seed + 5).Near) * Geo.Smooth(0.0f, 0.3f, Noise.Value(p * 7, Seed + 6));
    private float Worn(Vector3 p) => Geo.Smooth(-0.060f, -0.012f, Edge(p) + Noise.Fractal(p * 26, Seed + 7, 2) * 0.030f);

    public float Relief(Vector3 p) => Rough * ((Layer(p) - 0.5f) * 0.0055f - Crack(p) * 0.009f - Pit(p) * 0.004f + Noise.Fractal(p * 16, Seed + 8, 3) * 0.007f + Noise.Fractal(p * 60, Seed + 9, 2) * 0.0018f - Worn(p) * 0.004f);

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float cloud = Noise.Fractal(p * 4.5f, Seed + 10, 3), fine = Noise.Fractal(p * 48, Seed + 11, 2), layer = Layer(p), crack = Crack(p), worn = Worn(p), streak = Noise.Fractal(Drawn(p) * 17, Seed + 12, 3);
        var color = Vector3.Lerp(Dark, Stone, Geo.Clamp01(0.74f + cloud * 0.60f + (layer - 0.5f) * 0.18f)) * (1 + fine * 0.28f + streak * 0.35f);
        color = Vector3.Lerp(color, Pale * (1 + fine * 0.2f), Geo.Clamp01(worn * 0.72f + Geo.Smooth(0.62f, 0.95f, layer + fine * 0.3f) * 0.15f));
        // Rust: in patches with a ragged rim, more in cracks, less where edges rub.
        float patch = Noise.Fractal(p * 5.2f + Noise.Vector(p * 11, Seed + 14) * 0.25f, Seed + 13, 4) + crack * 0.22f + streak * 0.30f - worn * 0.10f + (0.5f - layer) * 0.12f + Geo.Smooth(-0.11f, -0.03f, Edge(p)) * 0.20f;
        float rust = Geo.Smooth(0.55f, 0.78f, patch + Rust * 0.55f) * Geo.Smooth(0, 0.06f, Rust), stain = Geo.Smooth(0.16f, 0.55f, patch + Rust * 0.55f) * Rust;
        color = Vector3.Lerp(color, color * new Vector3(1.15f, 0.72f, 0.48f), stain);
        var ore = Vector3.Lerp(Vector3.Lerp(Brown, Orange, Geo.Clamp01(0.5f + Noise.Fractal(p * 20, Seed + 15, 3) * 1.4f)), Bright, Geo.Smooth(0.18f, 0.5f, Noise.Fractal(p * 33, Seed + 16, 2)) * 0.7f);
        color = Vector3.Lerp(color, ore, rust * 0.78f);
        color = Vector3.Lerp(color, Dark * 0.35f, crack * 0.60f);
        float dust = Dirt * Geo.Smooth(0.3f, 0.95f, normal.Y + cloud * 0.5f);
        color = Vector3.Lerp(color, new Vector3(0.42f, 0.37f, 0.30f) * (1 + fine * 0.2f), dust * 0.32f);
        color *= Geo.Lerp(0.38f, 1, Geo.Smooth(0.08f, 0.75f, open));
        float rough = Geo.Lerp(0.80f - worn * 0.20f + rust * 0.12f, 0.34f, Wet * 0.8f) + fine * 0.08f;
        return new(Vector3.Clamp(color, Vector3.Zero, Vector3.One), Math.Clamp(rough, 0.15f, 1)) { Metal = 0.25f * worn * (1 - rust) };
    }
}

/// <summary>Skin as thick as a boot sole: folds that lie around the limbs, a net of cracks, and rust that has run down from the armour above.</summary>
public sealed class Thickhide : IFinish
{
    public required Palette Palette { get; init; }
    public required IReadOnlyList<Mark> Marks { get; init; }
    /// <summary>The bones of the limbs, around which the folds lie.</summary>
    public required IReadOnlyList<(Vector3 A, Vector3 B, float Radius)> Limbs { get; init; }
    public required Func<Vector3, float> Inside { get; init; }
    public uint Seed { get; init; }
    public float Rough { get; init; } = 1;
    public float Rust { get; init; } = 0.5f;
    public float Wet { get; init; }
    public float Dirt { get; init; } = 0.4f;

    private float Most(MarkKind kind, Vector3 p)
    {
        float most = 0;
        foreach (var m in Marks) if (m.Kind == kind) most = MathF.Max(most, m.At(p));
        return most;
    }

    private (float High, float Edge) Net(Vector3 p)
    {
        var c = Noise.Cells((p + Noise.Vector(p * 7, Seed) * 0.045f) * new Vector3(26, 38, 26), Seed + 1);
        return (Geo.Smooth(0, 0.30f, c.Edge) * (0.75f + 0.25f * c.Id), c.Edge);
    }

    /// <summary>Folds, deep and wide apart: 0 in one, 1 between two.</summary>
    private float Fold(Vector3 p)
    {
        float near = float.MaxValue, along = 0;
        foreach (var (a, b, r) in Limbs) { float d = Geo.ToSegment(p, a, b) / r; if (d < near) (near, along) = (d, Vector3.Dot(p - a, Geo.Unit(b - a))); }
        // Strands along the limb below, folds across it above.
        float at = along * 12.5f + Noise.Fractal(p * 4.2f, Seed + 2, 3) * 2.4f, fold = MathF.Pow(MathF.Abs(MathF.Sin(at * MathF.PI)), 0.45f);
        return Geo.Lerp(1, fold, Geo.Smooth(-0.35f, 0.25f, Noise.Fractal(p * 3.1f, Seed + 3, 2)));
    }

    private float Furrow(Vector3 p) => 1 - MathF.Abs(Noise.Fractal(p * new Vector3(8, 3.2f, 8) + Noise.Vector(p * 4, Seed + 4) * 0.4f, Seed + 5, 3)) * 2.4f;

    public float Relief(Vector3 p)
    {
        float inside = Inside(p), tender = MathF.Max(Most(MarkKind.Tender, p) * 0.7f, inside), folds = Most(MarkKind.Fold, p);
        float height = ((Net(p).High - 0.5f) * 0.0026f + (Fold(p) - 0.8f) * (0.015f + 0.010f * folds) + (Furrow(p) - 0.4f) * 0.0115f) * Rough * (1 - tender) + Noise.Fractal(p * 44, Seed + 6, 2) * 0.0020f;
        return height + (1 - MathF.Abs(Noise.Fractal(p * new Vector3(6, 14, 14), Seed + 7, 2)) * 2.2f) * 0.007f * inside;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float cloud = Noise.Fractal(p * 2.6f, Seed + 10, 3), fine = Noise.Fractal(p * 42, Seed + 11, 2), inside = Inside(p), fold = Fold(p);
        var (high, _) = Net(p);
        float under = Geo.Smooth(0.0f, 0.9f, -normal.Y + cloud * 0.5f), above = Geo.Smooth(0.0f, 0.9f, normal.Y + cloud * 0.6f);
        var color = Vector3.Lerp(Vector3.Lerp(Palette.Side, Palette.Belly, under), Palette.Back, above) * (1 + fine * 0.22f + cloud * 0.35f);
        color = Vector3.Lerp(Palette.Crease, color, (0.88f + 0.12f * Geo.Smooth(0.05f, 0.7f, high)) * (0.35f + 0.65f * Geo.Smooth(0.25f, 0.85f, fold)) * (0.45f + 0.55f * Geo.Smooth(-0.7f, 0.4f, Furrow(p))));
        // What stands out is dry and pale.
        color = Vector3.Lerp(color, Palette.Spot, Geo.Smooth(0.55f, 1.0f, high * 0.6f + fold * 0.35f + fine * 0.5f + cloud * 0.4f) * 0.42f);
        float run = Noise.Fractal(p * new Vector3(15, 1.9f, 15), Seed + 12, 3) + cloud * 0.4f;
        color = Vector3.Lerp(color, Geo.Rgb(0x86401A) * (0.8f + fine * 0.5f), Geo.Smooth(0.52f, 0.85f, run + Rust * 0.45f) * Rust * 0.75f * (1 - inside));
        color = Vector3.Lerp(color, Palette.Flush * (0.8f + 0.3f * high), Geo.Clamp01(Most(MarkKind.Flush, p) * 0.6f + Most(MarkKind.Tender, p) * 0.38f));
        color = Vector3.Lerp(color, new Vector3(0.36f, 0.31f, 0.25f) * (1 + fine * 0.3f), Dirt * Geo.Smooth(0.42f, 0.0f, p.Y + cloud * 0.25f) * 0.65f);
        color *= Geo.Lerp(0.36f, 1, Geo.Smooth(0.08f, 0.75f, open));
        float rough = Geo.Lerp(0.84f, 0.40f, Wet) + fine * 0.08f;
        if (inside > 0)
        {
            var flesh = Palette.Flush * (0.7f + 0.5f * Geo.Smooth(-0.35f, 0.4f, Noise.Fractal(p * 14, Seed + 13, 3))) * Geo.Lerp(0.35f, 1.05f, open);
            (color, rough) = (Vector3.Lerp(color, flesh, inside), Geo.Lerp(rough, 0.35f, inside));
        }
        return new(Vector3.Clamp(color, Vector3.Zero, Vector3.One), Math.Clamp(rough, 0.12f, 1));
    }
}

using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// Skin of a large lizard: bulging scales with dark furrows between them, coarse on the back and fine below, and bright patches
/// that follow the edges of the scales instead of running across them.
/// </summary>
public sealed class Scales : IFinish
{
    /// <summary>Back is the dark cape, side and belly the plain skin, spot the patches in the cape, flush the mouth.</summary>
    public required Palette Palette { get; init; }
    public required IReadOnlyList<Mark> Marks { get; init; }
    /// <summary>The bones of the limbs, across which the skin folds.</summary>
    public required IReadOnlyList<(Vector3 A, Vector3 B, float Radius)> Limbs { get; init; }
    public required Func<Vector3, float> Inside { get; init; }
    /// <summary>Where it has no cape although it faces up or out, from 0 to 1.</summary>
    public required Func<Vector3, float> Plain { get; init; }
    public uint Seed { get; init; }
    public float Rough { get; init; } = 1;
    public float Pattern { get; init; } = 1;
    public float Wet { get; init; }
    public float Dirt { get; init; } = 0.4f;

    private float Most(MarkKind kind, Vector3 p)
    {
        float most = 0;
        foreach (var m in Marks) if (m.Kind == kind) most = MathF.Max(most, m.At(p));
        return most;
    }

    /// <summary>Large scales and the small ones between and on them.</summary>
    private (float High, float Edge, float Id, float Small) Net(Vector3 p)
    {
        var q = p + Noise.Vector(p * 6, Seed) * 0.022f;
        var c = Noise.Cells(q * new Vector3(33, 40, 30), Seed + 1);
        var s = Noise.Cells(q * 86, Seed + 2);
        return (Geo.Smooth(0.01f, 0.24f, c.Edge) * (1.15f - 0.55f * c.Near) * (0.75f + 0.25f * c.Id), c.Edge, c.Id, Geo.Smooth(0, 0.30f, s.Edge));
    }

    /// <summary>Folds across the nearest limb: 0 in one, 1 between two.</summary>
    private float Fold(Vector3 p)
    {
        float near = float.MaxValue, along = 0;
        foreach (var (a, b, r) in Limbs) { float d = Geo.ToSegment(p, a, b) / r; if (d < near) (near, along) = (d, Vector3.Dot(p - a, Geo.Unit(b - a))); }
        return MathF.Pow(MathF.Abs(MathF.Sin((along * 15 + Noise.Fractal(p * 5, Seed + 3, 3) * 1.9f) * MathF.PI)), 0.45f);
    }

    /// <summary>How much of the cape is on a place: above and outside, not below, not between the legs.</summary>
    private float Cape(Vector3 p, Vector3 normal, float cloud)
    {
        float out_ = MathF.Abs(p.X) > 0.02f ? normal.X * MathF.Sign(p.X) : 0;
        return Geo.Smooth(0.02f, 0.42f, normal.Y * 0.75f + out_ * 0.42f - MathF.Max(0, normal.Z) * 0.22f + cloud * 0.42f) * (1 - Plain(p)) * (1 - 0.85f * Geo.Clamp01(Most(MarkKind.Flush, p)));
    }

    public float Relief(Vector3 p)
    {
        float inside = Inside(p), tender = MathF.Max(Most(MarkKind.Tender, p) * 0.7f, inside), folds = Most(MarkKind.Fold, p);
        var (high, _, _, small) = Net(p);
        float height = ((high - 0.6f) * 0.0050f + (small - 0.5f) * 0.0022f + (Fold(p) - 0.8f) * 0.017f * folds) * Rough * (1 - tender) + Noise.Fractal(p * 6, Seed + 4, 3) * 0.006f * (1 - inside) + Noise.Fractal(p * 60, Seed + 5, 2) * 0.0012f;
        return height + (1 - MathF.Abs(Noise.Fractal(p * new Vector3(6, 16, 16), Seed + 6, 2)) * 2.2f) * 0.006f * inside;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float cloud = Noise.Fractal(p * 3.0f, Seed + 10, 3), fine = Noise.Fractal(p * 46, Seed + 11, 2), inside = Inside(p);
        var (high, _, id, small) = Net(p);
        // Each scale is one thing or the other, so the edge of a patch is ragged like the scales are.
        float cape = Cape(p, normal, cloud + (id - 0.5f) * 0.5f);
        // Patches are taller than long, like stripes that did not quite work out.
        float patch = Noise.Fractal(p * new Vector3(3.2f, 2.5f, 6.4f) + Noise.Vector(p * 4, Seed + 12) * 0.5f, Seed + 13, 2) + (id - 0.5f) * 0.20f;
        float bright = Geo.Smooth(0.02f, 0.10f, patch) * Geo.Clamp01(Pattern);
        float under = Geo.Smooth(0.0f, 0.9f, -normal.Y + cloud * 0.5f);
        var plain = Vector3.Lerp(Palette.Side, Palette.Belly, under) * (1 + cloud * 0.35f);
        // Pattern past its usual strength brings more of the bright colour down the sides.
        cape = Geo.Clamp01(cape * (0.35f + 0.65f * MathF.Min(1, Pattern)) + 0.25f * MathF.Max(0, Pattern - 1) * bright);
        var dark = Vector3.Lerp(Palette.Back, Palette.Spot * (0.78f + 0.40f * id), bright);
        var color = Vector3.Lerp(plain, dark, cape) * (1 + fine * 0.18f + (id - 0.5f) * 0.22f);
        color = Vector3.Lerp(Palette.Crease, color, (0.56f + 0.44f * Geo.Smooth(0.0f, 0.50f, high)) * (0.80f + 0.20f * small) * Geo.Lerp(1, 0.45f + 0.55f * Geo.Smooth(0.2f, 0.85f, Fold(p)), Geo.Clamp01(Most(MarkKind.Fold, p))));
        // The tops of the scales are worn.
        color = Vector3.Lerp(color, color * 1.28f + new Vector3(0.025f), Geo.Smooth(0.75f, 1.05f, high + fine * 0.3f) * 0.6f);
        color = Vector3.Lerp(color, Palette.Flush * (0.8f + 0.3f * high), Geo.Clamp01(Most(MarkKind.Tender, p) * 0.45f));
        color = Vector3.Lerp(color, Palette.Crease * 1.9f, Geo.Clamp01(Most(MarkKind.Flush, p) * (0.9f + cloud)) * 0.75f);
        color = Vector3.Lerp(color, new Vector3(0.40f, 0.34f, 0.27f) * (1 + fine * 0.3f), Dirt * Geo.Smooth(0.42f, 0.0f, p.Y + cloud * 0.25f) * 0.55f);
        color *= Geo.Lerp(0.36f, 1, Geo.Smooth(0.08f, 0.75f, open));
        float rough = Geo.Lerp(0.78f, 0.36f, Wet) + fine * 0.08f - 0.06f * high;
        if (inside > 0)
        {
            var flesh = Palette.Flush * (0.7f + 0.5f * Geo.Smooth(-0.35f, 0.4f, Noise.Fractal(p * 14, Seed + 14, 3))) * Geo.Lerp(0.35f, 1.05f, open);
            (color, rough) = (Vector3.Lerp(color, flesh, inside), Geo.Lerp(rough, 0.32f, inside));
        }
        return new(Vector3.Clamp(color, Vector3.Zero, Vector3.One), Math.Clamp(rough, 0.12f, 1));
    }
}

/// <summary>A long spine, bright along its blade, dark where it leaves the skin, along its edges and at its end.</summary>
public sealed class Quill : IFinish
{
    public required Vector3 Root { get; init; }
    public required Vector3 Tip { get; init; }
    public required Vector3 Bright { get; init; }
    public required Vector3 Dark { get; init; }
    public uint Seed { get; init; }

    /// <summary>Streaks that run along it.</summary>
    private float Streak(Vector3 p)
    {
        var axis = Geo.Unit(Tip - Root);
        return Noise.Fractal((p - axis * (Vector3.Dot(p - Root, axis) * 0.93f)) * 62, Seed, 2);
    }
    public float Relief(Vector3 p) => Streak(p) * 0.0022f;
    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float t = Geo.Along(p, Root, Tip), streak = Streak(p);
        float dark = MathF.Max(Geo.Smooth(0.30f, 0.08f, t + streak * 0.12f), Geo.Smooth(0.50f, 0.92f, t + streak * 0.45f));
        dark = MathF.Max(dark, Geo.Smooth(0.08f, 0.38f, streak) * 0.85f);
        var color = Vector3.Lerp(Bright * Geo.Lerp(0.82f, 1.15f, t), Dark, dark) * (1 + streak * 0.25f) * Geo.Lerp(0.5f, 1, Geo.Smooth(0.05f, 0.6f, open));
        return new(Vector3.Clamp(color, Vector3.Zero, Vector3.One), 0.46f + streak * 0.08f);
    }
}

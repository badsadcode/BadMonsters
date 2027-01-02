using System.Numerics;

namespace BadMonsters.Core;

/// <summary>A spot that shines on a skin: an oval between two points.</summary>
public readonly record struct Shine(Vector3 A, Vector3 B, float Wide, float Strength = 1)
{
    public float At(Vector3 p) => Strength * (1 - Geo.Smooth(0.55f, 1, Geo.ToSegment(p, A, B) / Wide));
    public float Around(Vector3 p) => Strength * (1 - Geo.Smooth(0.6f, 2.6f, Geo.ToSegment(p, A, B) / Wide));
}

/// <summary>
/// Hide of something large that eats grass: wrinkled like an elephant's, sand with dark bands that break up into blotches, moss on
/// its back, and spots that shine.
/// </summary>
public sealed class Furrowed : IFinish
{
    /// <summary>Back is the colour of the bands, side and belly the plain hide, flush the face, spot the moss.</summary>
    public required Palette Palette { get; init; }
    /// <summary>The bare inside of the mouth.</summary>
    public Vector3 Flesh { get; init; } = Geo.Rgb(0x8A4540);
    public required IReadOnlyList<Mark> Marks { get; init; }
    /// <summary>The bones of the limbs, across which wrinkles and bands run.</summary>
    public required IReadOnlyList<(Vector3 A, Vector3 B, float Radius)> Limbs { get; init; }
    public required Func<Vector3, float> Inside { get; init; }
    public IReadOnlyList<Shine> Shines { get; init; } = [];
    /// <summary>Where moss can grow, from 0 to 1. Only what looks up has any.</summary>
    public Func<Vector3, float> Moss { get; init; } = _ => 0;
    public Vector3 Light { get; init; }
    public Vector3 Hot { get; init; }
    public float Glow { get; init; }
    public uint Seed { get; init; }
    public float Rough { get; init; } = 1;
    public float Pattern { get; init; } = 1;
    public float Wet { get; init; }
    public float Dirt { get; init; } = 0.4f;
    /// <summary>Bands in a metre of a limb.</summary>
    public float Bands { get; init; } = 3.4f;

    private float Most(MarkKind kind, Vector3 p)
    {
        float most = 0;
        foreach (var m in Marks) if (m.Kind == kind) most = MathF.Max(most, m.At(p));
        return most;
    }

    /// <summary>Folds and bands across the limbs around a place. Each limb has its own, and between two of them one fades into the other.</summary>
    private (float Fold, float Band) Lies(Vector3 p)
    {
        float wave = Noise.Fractal(p * 4.6f, Seed + 3, 3) * 2.3f, bend = Noise.Fractal(p * 2.4f, Seed + 12, 2) * 0.55f, fold = 0, band = 0, all = 1e-9f;
        for (int i = 0; i < Limbs.Count; i++)
        {
            var (a, b, r) = Limbs[i];
            float w = MathF.Exp(-Geo.ToSegment(p, a, b) / r * 10);
            if (w < 1e-7f) continue;
            float along = Vector3.Dot(p - a, Geo.Unit(b - a));
            fold += w * MathF.Pow(MathF.Abs(MathF.Sin((along * 17 + wave) * MathF.PI)), 0.42f); band += w * MathF.Sin((along * Bands + i * 0.37f + bend) * MathF.Tau); all += w;
        }
        return (Geo.Lerp(1, fold / all, Geo.Smooth(-0.5f, 0.15f, Noise.Fractal(p * 3.3f, Seed + 4, 2))), band / all);
    }

    /// <summary>A net of fine cracks: 0 in one, 1 on the pads between them.</summary>
    private float Net(Vector3 p)
    {
        var q = p + Noise.Vector(p * 7, Seed) * 0.035f;
        float big = Geo.Smooth(0, 0.26f, Noise.Cells(q * new Vector3(44, 60, 44), Seed + 1).Edge), small = Geo.Smooth(0, 0.35f, Noise.Cells(q * 105, Seed + 2).Edge);
        return big * (0.72f + 0.28f * small);
    }

    private float Mossy(Vector3 p, Vector3 normal)
    {
        float where = Moss(p);
        if (where <= 0) return 0;
        float cloud = Noise.Fractal(p * 7, Seed + 20, 3), fine = Noise.Fractal(p * 38, Seed + 21, 2);
        return Geo.Smooth(0.42f, 0.72f, where * (0.35f + 0.65f * Geo.Smooth(0.05f, 0.7f, normal.Y)) + cloud * 0.62f + fine * 0.30f);
    }

    public float Relief(Vector3 p)
    {
        float inside = Inside(p), tender = MathF.Max(Most(MarkKind.Tender, p) * 0.5f, inside);
        // Which way the skin looks is not known here; moss stands out wherever it may grow, and the paint decides.
        float moss = Geo.Smooth(0.45f, 0.75f, Moss(p) + Noise.Fractal(p * 7, Seed + 20, 3) * 0.42f);
        float height = ((Net(p) - 0.6f) * 0.0019f + (Lies(p).Fold - 0.8f) * (0.015f + 0.010f * Most(MarkKind.Fold, p))) * Rough * (1 - tender) * (1 - 0.6f * moss) + Noise.Fractal(p * 48, Seed + 5, 2) * 0.0014f;
        height += moss * (0.004f + 0.011f * Noise.Fractal(p * 62, Seed + 22, 2));
        foreach (var s in Shines) height -= 0.006f * s.At(p);
        return height;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float cloud = Noise.Fractal(p * 2.7f, Seed + 10, 3), fine = Noise.Fractal(p * 44, Seed + 11, 2), inside = Inside(p), net = Net(p);
        var (fold, band) = Lies(p);
        float face = Geo.Clamp01(Most(MarkKind.Flush, p));
        float under = Geo.Smooth(0.0f, 0.9f, -normal.Y + cloud * 0.4f);
        var color = Vector3.Lerp(Palette.Side, Palette.Belly, under) * (1 + fine * 0.20f + cloud * 0.35f);
        // Bands around whatever it is, broken up by blotches, and fewer below.
        float blotch = Noise.Fractal(p * new Vector3(7, 7, 9), Seed + 13, 3), fleck = Noise.Fractal(p * 21, Seed + 14, 2);
        float low = Geo.Smooth(0.85f, 0.15f, p.Y) * 0.35f;
        float dark = Geo.Smooth(0.02f, 0.34f, band * 0.34f + blotch * 0.85f + fleck * 0.35f + cloud * 0.25f + normal.Y * 0.30f - under * 0.5f - low - face * 0.35f + 0.17f) * MathF.Min(1, Pattern);
        dark = Geo.Clamp01(dark + MathF.Max(0, Pattern - 1) * Geo.Smooth(-0.15f, 0.25f, blotch + band * 0.4f) * (1 - under) * 0.5f);
        color = Vector3.Lerp(color, Palette.Back * (1 + fine * 0.25f + blotch * 0.3f), dark * 0.90f);
        color = Vector3.Lerp(color, Palette.Flush * (0.95f + 0.3f * cloud + fine * 0.2f), face * Geo.Smooth(-0.35f, 0.15f, normal.Y * 0.5f + cloud * 0.5f + fleck * 0.25f) * 0.85f);
        color = Vector3.Lerp(Palette.Crease, color, (0.74f + 0.26f * net) * (0.36f + 0.64f * Geo.Smooth(0.15f, 0.8f, fold)));
        // What stands out is dry and pale.
        color = Vector3.Lerp(color, color * 1.35f + new Vector3(0.03f), Geo.Smooth(0.75f, 1.05f, net * 0.6f + fold * 0.35f + fine * 0.4f) * 0.35f);
        color = Vector3.Lerp(color, new Vector3(0.36f, 0.30f, 0.23f) * (1 + fine * 0.3f), Dirt * Geo.Smooth(0.55f, 0.0f, p.Y + cloud * 0.3f) * 0.6f);
        float moss = Mossy(p, normal), rough = Geo.Lerp(0.84f, 0.40f, Wet) + fine * 0.08f, glow = 0;
        if (moss > 0)
        {
            float tuft = Noise.Fractal(p * 62, Seed + 22, 2), patch = Noise.Fractal(p * 9, Seed + 23, 2);
            var green = Vector3.Lerp(Palette.Spot * new Vector3(0.72f, 0.78f, 0.72f), Palette.Spot * new Vector3(1.28f, 1.18f, 0.95f), Geo.Smooth(-0.6f, 0.6f, tuft + patch * 0.5f));
            (color, rough) = (Vector3.Lerp(color, green * (0.95f + 0.25f * tuft), moss * 0.92f), Geo.Lerp(rough, 0.95f, moss));
        }
        // The dark between the lips must not spread over them.
        open = MathF.Max(open, 0.55f * Most(MarkKind.Tender, p) * (1 - inside));
        color *= Geo.Lerp(0.42f, 1, Geo.Smooth(0.05f, 0.65f, open));
        if (inside > 0) (color, rough) = (Vector3.Lerp(color, Flesh * Geo.Lerp(0.35f, 1.05f, open) * (1 + fine * 0.2f), inside), Geo.Lerp(rough, 0.35f, inside));
        foreach (var s in Shines)
        {
            float at = s.At(p), halo = s.Around(p);
            if (halo <= 0) continue;
            float on = MathF.Max(at * (0.85f + 0.3f * fine), halo * halo * 0.14f);
            color = Vector3.Lerp(Vector3.Lerp(color, Light * 0.5f, halo * 0.35f), Vector3.Lerp(Light, Hot, Geo.Smooth(0.7f, 1, at) * 0.7f), at);
            glow = MathF.Max(glow, on);
            rough = Geo.Lerp(rough, 0.25f, at);
        }
        return new(Vector3.Clamp(color, Vector3.Zero, Vector3.One), Math.Clamp(rough, 0.12f, 1), Geo.Clamp01(glow * Glow));
    }
}

/// <summary>Skin stretched over a <see cref="Frond"/>: veins that branch off its first edge, a bright hollow side, and light that runs along the veins.</summary>
public sealed class Lobed : IFinish
{
    public required Frond Shape { get; init; }
    public required Vector3 Color { get; init; }
    /// <summary>Its rim and its tip.</summary>
    public required Vector3 Edge { get; init; }
    /// <summary>Blotches on its outer side, and the dark ones between the veins.</summary>
    public required Vector3 Dark { get; init; }
    public Vector3 Light { get; init; }
    public Vector3 Hot { get; init; }
    public float Glow { get; init; }
    public uint Seed { get; init; }

    /// <summary>1 on a vein. They leave the first edge at an angle and bend toward the tip.</summary>
    private float Vein(float t, float s, Vector3 p)
    {
        float far = (s + 1) / 2, at = (t - 0.34f * MathF.Pow(far, 1.5f)) * 9 + Noise.Fractal(p * 8, Seed + 1, 2) * 0.35f, small = at * 3 + far * 3;
        float One(float v, float wide) => 1 - Geo.Smooth(0, wide, MathF.Abs(v - MathF.Round(v)));
        return MathF.Max(One(at, Geo.Lerp(0.16f, 0.07f, far)), One(small, 0.12f) * 0.45f);
    }

    public float Relief(Vector3 p)
    {
        var (t, s, _) = Shape.Place(p);
        return Vein(t, s, p) * 0.0045f + Noise.Fractal(p * 34, Seed + 2, 2) * 0.0016f;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        var (t, s, at) = Shape.Place(p);
        bool hollow = Vector3.Dot(normal, Shape.Out(t)) > 0;
        float vein = Vein(t, s, p), cloud = Noise.Fractal(p * 6, Seed + 3, 3), fine = Noise.Fractal(p * 40, Seed + 4, 2), rim = MathF.Max(MathF.Abs(s), Geo.Smooth(0.75f, 1, t));
        var color = Color * (0.92f + cloud * 0.45f + fine * 0.18f) * (hollow ? 1.05f : 0.85f);
        color = Vector3.Lerp(color, color * 0.55f, vein * (hollow ? 0.55f : 0.35f));
        // The outer side has the blotches of the body, most of them near the root.
        color = Vector3.Lerp(color, Dark, Geo.Smooth(0.05f, 0.40f, cloud + fine * 0.3f + (hollow ? -0.35f : 0.10f) - t * 0.35f) * 0.75f);
        color = Vector3.Lerp(color, Edge, Geo.Smooth(0.80f, 1, rim + cloud * 0.12f) * 0.7f);
        float glow = 0;
        if (hollow && Glow > 0)
        {
            // Drops of light between the veins, long the way these run, near the root more than near the tip.
            float far = (s + 1) / 2;
            var q = new Vector3((t - 0.34f * MathF.Pow(far, 1.5f)) * 17, far * 5.5f, 0.5f);
            var (near, _, id) = Noise.Cells(q, Seed + 5);
            float on = Geo.Smooth(0.34f, 0.18f, near) * (id > 0.42f ? 1 : 0) * Geo.Smooth(0.72f, 0.35f, t) * Geo.Smooth(0.94f, 0.75f, MathF.Abs(s));
            color = Vector3.Lerp(color, Vector3.Lerp(Light, Hot, Geo.Smooth(0.4f, 1, on)), on);
            glow = Geo.Clamp01(MathF.Max(on, 0.10f * Geo.Smooth(0.75f, 0.35f, near) * Geo.Smooth(0.7f, 0.3f, t) * (id > 0.42f ? 1 : 0)) * Glow);
        }
        color *= Geo.Lerp(0.5f, 1, Geo.Smooth(0.05f, 0.6f, open));
        return new(Vector3.Clamp(color, Vector3.Zero, Vector3.One), Math.Clamp(0.62f + fine * 0.08f - 0.1f * vein, 0.12f, 1), glow);
    }
}

/// <summary>A thread of flesh that starts to shine toward its end.</summary>
public sealed class Wick : IFinish
{
    public required Vector3 Root { get; init; }
    public required Vector3 End { get; init; }
    public required Vector3 Color { get; init; }
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    public float Glow { get; init; }
    /// <summary>Where on its way the light begins, from 0 to 1.</summary>
    public float From { get; init; } = 0.8f;
    public uint Seed { get; init; }
    public float Relief(Vector3 p) => Noise.Fractal(p * 70, Seed, 2) * 0.0010f;
    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float t = Geo.Along(p, Root, End), lit = Geo.Smooth(From, From + 0.10f, t);
        var color = Vector3.Lerp(Color * (0.9f + Noise.Fractal(p * 40, Seed + 1, 2) * 0.3f) * Geo.Lerp(0.85f, 1.2f, t), Vector3.Lerp(Light, Hot, Geo.Smooth(From + 0.08f, 1, t)), lit);
        return new(Vector3.Clamp(color, Vector3.Zero, Vector3.One), Geo.Lerp(0.45f, 0.2f, lit), Geo.Clamp01(lit * Glow));
    }
}

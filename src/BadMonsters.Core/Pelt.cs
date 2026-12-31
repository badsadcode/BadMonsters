using System.Numerics;

namespace BadMonsters.Core;

/// <summary>Matted fur in clumps that lie along the body, bare sick skin where it fell out, and flesh and bone where the skin is gone too.</summary>
public sealed class Pelt : IFinish
{
    /// <summary>Back, side and belly are fur. Flush is flesh, crease the dark between the hair, spot the bare skin.</summary>
    public required Palette Palette { get; init; }
    public required Vector3 Bone { get; init; }
    public Vector3 Light { get; init; }
    public Vector3 Hot { get; init; }
    public required IReadOnlyList<Mark> Marks { get; init; }
    /// <summary>Which way the hair lies: from A to B, around that line.</summary>
    public required IReadOnlyList<(Vector3 A, Vector3 B, float Radius)> Grain { get; init; }
    /// <summary>From 0 on the skin to 1 inside the mouth.</summary>
    public Func<Vector3, float> Inside { get; init; } = _ => 0;
    /// <summary>1 on a bone that lies open.</summary>
    public Func<Vector3, float> Bones { get; init; } = _ => 0;
    /// <summary>Above 0 where hair is less likely to grow, below 0 where it is more.</summary>
    public Func<Vector3, float> Thin { get; init; } = _ => 0;
    /// <summary>Whether something lies on it there, so that no long fur can stand up.</summary>
    public Func<Vector3, bool> Covered { get; init; } = _ => false;
    public uint Seed { get; init; }
    public float Depth { get; init; } = 1;
    /// <summary>How much of its fur is gone: 0 nothing, 1 usual, 2 most.</summary>
    public float Bare { get; init; } = 1;
    public float Wounds { get; init; } = 1;
    public float Wet { get; init; } = 0.3f;
    public float Dirt { get; init; } = 0.4f;
    public float Glow { get; init; } = 1;

    private float Most(MarkKind kind, Vector3 p)
    {
        float most = 0;
        foreach (var m in Marks) if (m.Kind == kind) most = MathF.Max(most, m.At(p));
        return most;
    }

    /// <summary>1 in the fur, 0 on bare skin, flesh and bone.</summary>
    public float Hairy(Vector3 p) => Covered(p) ? 0 : 1 - MathF.Max(Bald(p), MathF.Max(Torn(p).Open, Bones(p)));

    /// <summary>1 where there is no hair.</summary>
    private float Bald(Vector3 p)
    {
        float tender = MathF.Max(Most(MarkKind.Tender, p), Inside(p));
        float patch = Bare <= 0 ? 0 : Geo.Smooth(0.30f, 0.40f, Noise.Fractal(p * 2.4f, Seed + 20, 4) + Noise.Fractal(p * 21, Seed + 21, 2) * 0.10f + Thin(p) + (Bare - 1) * 0.22f);
        return MathF.Max(patch, Geo.Smooth(0.25f, 0.65f, tender + Noise.Fractal(p * 21, Seed + 21, 2) * 0.15f));
    }

    /// <summary>Raw places end in a ragged edge. Beyond 1 it is only wet around them.</summary>
    private (float Open, float Around, float Strand) Torn(Vector3 p)
    {
        float open = 0, around = 0, strand = 0;
        foreach (var m in Marks)
        {
            if (m.Kind != MarkKind.Raw) continue;
            float far = Geo.ToSegment(p, m.A, m.B) / m.Radius;
            if (far > 1.6f) continue;
            far += Noise.Fractal(p * 14, Seed + 60, 3) * 0.40f;
            float here = m.Amount * Wounds * (1 - Geo.Smooth(0.72f, 0.84f, far));
            around = MathF.Max(around, m.Amount * Wounds * (1 - Geo.Smooth(0.85f, 1.30f, far)));
            if (here <= open) continue;
            var way = Geo.Unit(m.B - m.A);
            var q = p + Noise.Vector(p * 9, Seed + 61) * 0.02f;
            q -= way * Vector3.Dot(q, way) * 0.88f;
            (open, strand) = (here, Geo.Clamp01(1 - MathF.Abs(Noise.Value(q * 42, Seed + 62)) * 1.7f) * 0.6f + Geo.Clamp01(1 - MathF.Abs(Noise.Value(q * 100, Seed + 63)) * 1.6f) * 0.4f);
        }
        return (open, around, strand);
    }

    /// <summary>How high the fur stands, from 0 between two clumps to 1, a number for each clump, and single hairs from 0 to 1.</summary>
    private (float High, float Id, float Hair) Fur(Vector3 p)
    {
        float high = 0, id = 0, hair = 0, all = 0;
        var curl = p + Noise.Vector(p * 3.3f, Seed + 1) * 0.075f + Noise.Vector(p * 11, Seed + 2) * 0.012f;
        foreach (var (a, b, radius) in Grain)
        {
            float near = 1 - Geo.Smooth(0.8f, 1.6f, Geo.ToSegment(p, a, b) / radius);
            if (near <= 0) continue;
            near *= near;
            var way = Geo.Unit(b - a);
            float along = Vector3.Dot(curl, way);
            var across = curl - way * along;
            var clump = Noise.Cells(across / 0.048f + way * (along / 0.34f), Seed + 3);
            var small = Noise.Cells(across / 0.017f + way * (along / 0.20f), Seed + 4);
            high += near * (Geo.Smooth(0, 0.6f, clump.Edge) * 0.32f + (0.8f - clump.Near) * 0.45f + Geo.Smooth(0, 0.55f, small.Edge) * 0.24f + (0.8f - small.Near) * 0.18f);
            id += near * (clump.Id * 0.6f + small.Id * 0.4f);
            hair += near * (0.5f + 0.32f * Noise.Value(across / 0.0075f + way * (along / 0.10f), Seed + 5) + 0.22f * Noise.Value(across / 0.0035f + way * (along / 0.08f), Seed + 6));
            all += near;
        }
        return all > 0 ? (high / all, id / all, hair / all) : (0.5f, 0.5f, 0.5f);
    }

    public float Relief(Vector3 p)
    {
        float bald = Bald(p), bone = Bones(p);
        var (open, _, strand) = Torn(p);
        var (high, _, hair) = bald > 0.99f || open > 0.99f ? (0.5f, 0, 0.5f) : Fur(p);
        float fur = ((high - 0.45f) * 0.024f + (hair - 0.5f) * 0.0050f) * Depth;
        // Bare skin lies lower than the fur, in fine wrinkles.
        var cell = bald < 0.01f ? default : Noise.Cells((p + Noise.Vector(p * 9, Seed + 11) * 0.02f) / 0.024f, Seed + 10);
        float skin = -0.008f * Depth + Noise.Fractal(p * 9, Seed + 12, 3) * 0.006f + (Geo.Smooth(0, 0.3f, cell.Edge) - 1) * 0.0004f + Noise.Value(p * new Vector3(14, 60, 14), Seed + 16) * 0.0012f;
        float vein = Most(MarkKind.Vein, p);
        if (vein > 0.01f) skin += Geo.Smooth(0.10f, 0, MathF.Abs(Noise.Value(p * 7 + Noise.Vector(p * 9, Seed + 13) * 0.4f, Seed + 14))) * 0.006f * vein;
        float height = Geo.Lerp(fur, skin, bald);
        height = Geo.Lerp(height, -0.014f + strand * 0.008f, open);
        height = Geo.Lerp(height, Noise.Fractal(p * 30, Seed + 15, 2) * 0.0015f, bone);
        foreach (var m in Marks)
            if (m.Kind == MarkKind.Glow) { float far = Geo.ToSegment(p, m.A, m.B) / m.Radius; if (far < 1.4f) height = Geo.Lerp(height, MathF.Sqrt(MathF.Max(0, 1 - far * far * 0.6f)) * m.Radius * 0.55f, Geo.Smooth(1.4f, 0.9f, far)); }
        return height;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float patch = Noise.Fractal(p * 2.2f, Seed + 40, 3), fine = Noise.Fractal(p * 19, Seed + 41, 2);
        var (high, id, hair) = Fur(p);
        float under = Geo.Smooth(-0.2f, 0.9f, -normal.Y + patch * 0.4f), above = Geo.Smooth(0.0f, 0.9f, normal.Y + patch * 0.6f);
        var coat = Vector3.Lerp(Vector3.Lerp(Palette.Side, Palette.Belly, under), Palette.Back, above) * (0.80f + 0.40f * id);
        // Dark between the clumps, pale at the ends of the hair.
        coat = Vector3.Lerp(Palette.Crease, coat, 0.30f + 0.70f * Geo.Smooth(0.10f, 0.50f, high)) * (0.45f + 1.10f * hair);
        coat = Vector3.Lerp(coat, Palette.Side * 1.45f, Geo.Smooth(0.50f, 0.85f, high) * hair * 0.55f);
        float rough = Geo.Lerp(0.88f, 0.52f, Wet) + (0.5f - hair) * 0.12f;
        // Old blood in the fur.
        float stain = Geo.Clamp01(Most(MarkKind.Flush, p) * (0.9f + patch));
        coat = Vector3.Lerp(coat, Palette.Flush * 0.42f * (0.5f + hair), stain * 0.8f);

        float bald = Bald(p);
        var cell = Noise.Cells((p + Noise.Vector(p * 9, Seed + 11) * 0.02f) / 0.024f, Seed + 10);
        float cloud = Noise.Fractal(p * 6 + Noise.Vector(p * 8, Seed + 43) * 0.3f, Seed + 42, 3);
        var skin = Vector3.Lerp(Palette.Spot, Palette.Flush * 0.95f, Geo.Clamp01(Geo.Smooth(-0.1f, 0.5f, cloud) * 0.55f + stain * 0.5f)) * (1 + fine * 0.2f) * Geo.Lerp(0.94f, 1, Geo.Smooth(0, 0.3f, cell.Edge)) * (0.85f + 0.3f * Noise.Fractal(p * 55, Seed + 44, 2));
        float vein = Most(MarkKind.Vein, p);
        if (vein > 0.01f) skin = Vector3.Lerp(skin, new Vector3(0.24f, 0.13f, 0.20f), Geo.Smooth(0.13f, 0.02f, MathF.Abs(Noise.Value(p * 7 + Noise.Vector(p * 9, Seed + 13) * 0.4f, Seed + 14))) * 0.5f * vein);
        var color = Vector3.Lerp(coat, skin, bald);
        rough = Geo.Lerp(rough, Geo.Lerp(0.62f, 0.30f, Wet), bald);

        var (torn, around, strand) = Torn(p);
        color = Vector3.Lerp(color, Palette.Flush * 0.30f * (0.5f + hair), around * (1 - torn) * 0.85f);
        color = Vector3.Lerp(color, Vector3.Lerp(Palette.Flush * 0.28f, Palette.Flush, Geo.Smooth(0.15f, 0.9f, strand)) * (1 + fine * 0.2f), torn);
        rough = Geo.Lerp(rough, 0.38f, MathF.Max(torn, around * 0.6f));
        float bone = Bones(p);
        color = Vector3.Lerp(color, Vector3.Lerp(Bone, Palette.Flush * 0.6f, Geo.Clamp01(0.25f + cloud * 0.9f)) * (1 + fine * 0.15f), bone);
        rough = Geo.Lerp(rough, 0.42f, bone);

        color = Vector3.Lerp(Palette.Crease * 0.6f, color, Geo.Lerp(0.55f, 1, Geo.Smooth(0.1f, 0.75f, open)));
        float mud = Dirt * Geo.Smooth(0.6f, 0.02f, p.Y + patch * 0.3f);
        color = Vector3.Lerp(color, new Vector3(0.24f, 0.195f, 0.15f) * (0.7f + 0.6f * hair), mud * 0.7f);
        rough += mud * 0.2f;
        float inside = Inside(p);
        color = Vector3.Lerp(color, Palette.Flush * (0.30f + 0.5f * open) * (1 + fine * 0.25f), inside);
        rough = Geo.Lerp(rough, 0.25f, inside * 0.8f);

        float glow = 0;
        foreach (var m in Marks) if (m.Kind == MarkKind.Glow) glow = MathF.Max(glow, Geo.Smooth(1.05f, 0.1f, Geo.ToSegment(p, m.A, m.B) / m.Radius) * m.Amount * (0.85f + cloud * 0.4f));
        if (glow > 0) rough = Geo.Lerp(rough, 0.18f, Geo.Smooth(0, 0.3f, glow));
        glow = Geo.Clamp01(glow * Glow);
        color = Vector3.Lerp(color, Vector3.Lerp(Light, Hot, Geo.Smooth(0.7f, 1, glow)), Geo.Smooth(0, 0.7f, glow));
        return new(Vector3.Clamp(color, Vector3.Zero, Vector3.One), Math.Clamp(rough, 0.12f, 1), glow);
    }
}

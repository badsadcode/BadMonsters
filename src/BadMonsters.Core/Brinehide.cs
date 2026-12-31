using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// The hide of something that has lain in salt water for a long time: flakes that lie toward the tail, furrows that the water has worn,
/// weed that runs down from its back, barnacles where nothing rubs them off, and ringed leather around the legs.
/// </summary>
public sealed class Brinehide : IFinish
{
    /// <summary>Flush is the flesh of lips and throat, crease the dark between the flakes, spot the weed.</summary>
    public required Palette Palette { get; init; }
    /// <summary>The colour of the leather around its legs.</summary>
    public required Vector3 Leather { get; init; }
    public required Vector3 Shell { get; init; }
    public required IReadOnlyList<Mark> Marks { get; init; }
    /// <summary>The bones of its legs, around which the leather lies in rings.</summary>
    public required IReadOnlyList<(Vector3 A, Vector3 B, float Radius)> Limbs { get; init; }
    /// <summary>1 on a leg, 0 on the trunk.</summary>
    public required Func<Vector3, float> Limb { get; init; }
    /// <summary>From 0 on the skin to 1 inside the mouth.</summary>
    public required Func<Vector3, float> Inside { get; init; }
    /// <summary>From 0 at the lips to 1 where no light gets to.</summary>
    public required Func<Vector3, float> Deep { get; init; }
    public uint Seed { get; init; }
    public float Rough { get; init; } = 1;
    public float Weed { get; init; } = 1;
    public float Crust { get; init; } = 1;
    public float Wet { get; init; } = 0.6f;
    public float Dirt { get; init; } = 0.3f;

    private float Most(MarkKind kind, Vector3 p)
    {
        float most = 0;
        foreach (var m in Marks) if (m.Kind == kind) most = MathF.Max(most, m.At(p));
        return most;
    }

    private (float High, float Id) Flake(Vector3 p)
    {
        var c = Noise.Cells((p + Noise.Vector(p * 5, Seed + 1) * 0.035f) * new Vector3(24, 17, 12), Seed + 2);
        // Only in some places are they real flakes. Elsewhere the skin is smooth and wet, as on a catfish.
        return (Geo.Lerp(0.55f, Geo.Smooth(0, 0.30f, c.Edge) * 0.55f + (0.75f - c.Near) * 0.6f, 0.12f + 0.60f * Geo.Smooth(-0.15f, 0.40f, Noise.Fractal(p * 1.6f, Seed + 6, 2))), c.Id);
    }

    /// <summary>Worn furrows, longer from top to bottom than across.</summary>
    private float Furrow(Vector3 p) => 1 - MathF.Abs(Noise.Fractal(p * new Vector3(4.2f, 1.5f, 4.2f) + Noise.Vector(p * 3, Seed + 4) * 0.25f, Seed + 3, 3)) * 2.6f;

    /// <summary>0 between two rings of the leather, 1 on top of one.</summary>
    private float Ring(Vector3 p)
    {
        float near = float.MaxValue, along = 0;
        foreach (var (a, b, r) in Limbs) { float d = Geo.ToSegment(p, a, b) / r; if (d < near) (near, along) = (d, Vector3.Dot(p - a, Geo.Unit(b - a))); }
        float at = along / 0.062f + Noise.Fractal(p * 7, Seed + 5, 2) * 2.2f;
        return MathF.Pow(MathF.Abs(MathF.Sin(at * MathF.PI)), 0.7f);
    }

    /// <summary>How thick the crust is, and the barnacles in it: how high, and how far down one looks into them.</summary>
    private (float Thick, float High, float Pit, float Id) Barnacles(Vector3 p)
    {
        float most = Most(MarkKind.Plate, p), stray = Noise.Fractal(p * 2.6f, Seed + 7, 2) - 0.34f;
        float thick = Geo.Smooth(0.25f, 0.55f, (most + MathF.Max(0, stray) * 2.2f) * Crust + Noise.Fractal(p * 7, Seed + 8, 3) * 0.75f - (1 - MathF.Min(1, Crust)) * 0.5f);
        if (thick <= 0) return default;
        var c = Noise.Cells(p / 0.058f, Seed + 9);
        float cone = Geo.Smooth(0.62f, 0.22f, c.Near), pit = Geo.Smooth(0.20f, 0.11f, c.Near) * (c.Id > 0.35f ? 1 : 0);
        return (thick, cone, pit, c.Id);
    }

    public float Relief(Vector3 p)
    {
        float inside = Inside(p), tender = MathF.Max(Most(MarkKind.Tender, p), inside), limb = Limb(p), firm = (1 - tender * 0.85f) * Rough;
        float trunk = (Flake(p).High - 0.4f) * 0.009f + Furrow(p) * 0.020f, leather = (Ring(p) - 0.6f) * 0.010f + (Flake(p).High - 0.4f) * 0.009f;
        float height = Geo.Lerp(trunk, leather, limb) * firm + Noise.Fractal(p * 24, Seed + 10, 2) * 0.003f;
        // Inside, ridges that run down the throat.
        if (inside > 0) height += (1 - MathF.Abs(Noise.Fractal(p * new Vector3(11, 11, 2.2f), Seed + 11, 2)) * 2.4f) * 0.010f * inside;
        var (thick, cone, pit, id) = Barnacles(p);
        if (thick > 0) height = Geo.Lerp(height, 0.006f + cone * (0.012f + id * 0.012f) - pit * 0.018f, thick * (1 - tender));
        float hole = Most(MarkKind.Hole, p);
        return height + (hole * (1 - hole) * 4 * 0.012f - Geo.Smooth(0.4f, 1, hole) * 0.03f);
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float patch = Noise.Fractal(p * 1.8f, Seed + 20, 3), fine = Noise.Fractal(p * 26, Seed + 21, 2), limb = Limb(p), inside = Inside(p);
        var (high, id) = Flake(p);
        float under = Geo.Smooth(0.05f, 0.95f, -normal.Y + patch * 0.5f), above = Geo.Smooth(-0.1f, 0.85f, normal.Y + patch * 0.6f);
        var color = Vector3.Lerp(Vector3.Lerp(Palette.Side, Palette.Belly, under), Palette.Back, above) * (0.90f + id * 0.20f);
        // The flakes are pale where they stand out, as if salt had dried on them.
        color = Vector3.Lerp(Palette.Crease, color, 0.55f + 0.45f * Geo.Smooth(0.05f, 0.5f, high));
        color = Vector3.Lerp(Palette.Crease, color, 0.45f + 0.55f * Geo.Smooth(-0.9f, 0.5f, Furrow(p)));
        color = Vector3.Lerp(color, Vector3.Lerp(Palette.Belly, new(0.66f, 0.69f, 0.66f), 0.45f), Geo.Smooth(0.72f, 0.98f, high + patch * 0.35f + fine * 0.25f) * 0.55f);
        // Weed runs down from its back.
        float streak = Noise.Fractal(p * new Vector3(13, 1.7f, 13) + Noise.Vector(p * 2.5f, Seed + 24) * 0.5f, Seed + 25, 3);
        color *= 1 + streak * 0.75f;
        color = Vector3.Lerp(color, new Vector3(0.52f, 0.54f, 0.50f), Geo.Smooth(0.30f, 0.62f, streak + fine * 0.3f) * 0.45f);
        float run = Noise.Fractal(p * new Vector3(6.5f, 0.9f, 6.5f), Seed + 22, 3) + patch * 0.35f;
        color = Vector3.Lerp(color, Palette.Spot * (0.75f + 0.5f * high + fine * 0.3f), Geo.Clamp01(Geo.Smooth(0.10f, 0.42f, run) * 0.75f * Weed * (1 - under * 0.6f)));
        float rough = Geo.Lerp(0.72f, 0.30f, Wet) + fine * 0.10f + (0.5f - high) * 0.10f;

        if (limb > 0)
        {
            float ring = Ring(p);
            var leather = Vector3.Lerp(Leather, Palette.Back, Geo.Clamp01(above * 0.35f + patch * 0.6f)) * (1 + fine * 0.25f);
            leather = Vector3.Lerp(Palette.Crease, leather, 0.55f + 0.45f * Geo.Smooth(0.1f, 0.7f, ring));
            leather = Vector3.Lerp(leather, leather * 1.35f + new Vector3(0.03f), Geo.Smooth(0.85f, 1, ring) * 0.6f);
            color = Vector3.Lerp(color, leather, limb * 0.85f);
        }
        color = Vector3.Lerp(color, Palette.Flush * (0.75f + 0.4f * high), Geo.Clamp01(Most(MarkKind.Flush, p) * (0.75f + patch * 0.8f)));
        color = Vector3.Lerp(color, Vector3.Lerp(Palette.Flush, Palette.Belly, 0.20f + patch * 0.5f + streak * 0.4f) * (1 + fine * 0.2f), Most(MarkKind.Tender, p) * 0.75f);

        var (thick, cone, pit, own) = Barnacles(p);
        if (thick > 0)
        {
            var shell = Vector3.Lerp(Vector3.Lerp(Palette.Spot * 0.7f, Shell * 0.75f, 0.4f + patch * 0.5f), Shell * (0.8f + own * 0.4f), cone) * (1 + fine * 0.3f);
            shell = Vector3.Lerp(shell, Palette.Crease * 0.5f, pit);
            color = Vector3.Lerp(color, shell, thick * (1 - inside));
            rough = Geo.Lerp(rough, 0.78f, thick);
        }
        color = Vector3.Lerp(Palette.Crease * 0.6f, color, Geo.Lerp(0.5f, 1, Geo.Smooth(0.08f, 0.75f, open)));
        color = Vector3.Lerp(color, Palette.Crease * 0.35f, Geo.Smooth(0.45f, 1, Most(MarkKind.Hole, p)) * 0.92f);
        float mud = Dirt * Geo.Smooth(0.55f, 0.02f, p.Y + patch * 0.3f);
        color = Vector3.Lerp(color, new Vector3(0.20f, 0.18f, 0.14f) * (1 + fine * 0.3f), mud * 0.7f);
        if (inside > 0)
        {
            var flesh = Palette.Flush * (0.55f + 0.55f * Geo.Smooth(-0.35f, 0.4f, Noise.Fractal(p * new Vector3(9, 9, 2.2f), Seed + 23, 3))) * Geo.Lerp(0.75f, 1.05f, open) * (1 - 0.93f * Deep(p));
            color = Vector3.Lerp(color, flesh, inside);
            rough = Geo.Lerp(rough, 0.42f, inside * 0.85f);
        }
        return new(Vector3.Clamp(color, Vector3.Zero, Vector3.One), Math.Clamp(rough, 0.12f, 1));
    }
}

/// <summary>One hook of a sail: skin between fine rays, dark at its front edge, with a tip of horn.</summary>
public sealed class Hooked : IFinish
{
    public required Vector3 Root { get; init; }
    public required Vector3 Middle { get; init; }
    public required Vector3 Tip { get; init; }
    /// <summary>Half as wide as it is at its root.</summary>
    public required float Wide { get; init; }
    public required Vector3 Skin { get; init; }
    public required Vector3 Dark { get; init; }
    public required Vector3 Horn { get; init; }
    public float Wet { get; init; } = 0.6f;
    public uint Seed { get; init; }

    /// <summary>How far up a point is, and how far across: -1 at its front edge, 1 at its back.</summary>
    private (float Up, float Across) At(Vector3 p)
    {
        float best = float.MaxValue, up = 0;
        Vector3 on = default, way = default;
        for (int i = 0; i < 10; i++)
        {
            Vector3 a = On(i / 10f), b = On((i + 1) / 10f);
            float t = Geo.Along(p, a, b), d = Vector3.DistanceSquared(p, Vector3.Lerp(a, b, t));
            if (d < best) (best, up, on, way) = (d, (i + t) / 10, Vector3.Lerp(a, b, t), Geo.Unit(b - a));
        }
        return (up, Vector3.Dot(p - on, Geo.Across(-Vector3.UnitZ, way)) / (Wide * MathF.Max(0.07f, MathF.Pow(1 - up, 0.72f))));
    }
    private Vector3 On(float t) => Vector3.Lerp(Vector3.Lerp(Root, Middle, t), Vector3.Lerp(Middle, Tip, t), t);
    private float Ray(float across, float up) => MathF.Pow(MathF.Abs(MathF.Cos((across * 2.6f + Noise.Value(new(across * 3, up * 4, 1), Seed) * 0.25f) * MathF.PI)), 6);

    public float Relief(Vector3 p)
    {
        var (up, across) = At(p);
        return Ray(across, up) * 0.010f * (1 - Geo.Smooth(0.6f, 0.85f, up)) + Noise.Fractal(p * 22, Seed + 1, 2) * 0.004f;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        var (up, across) = At(p);
        float patch = Noise.Fractal(p * 5, Seed + 2, 3), fine = Noise.Fractal(p * 30, Seed + 3, 2), ray = Ray(across, up);
        var color = Vector3.Lerp(Skin, Dark, Geo.Clamp01(Geo.Smooth(0.25f, -0.1f, up + patch * 0.3f) * 0.7f + Geo.Smooth(-0.35f, -0.85f, across + patch * 0.5f) * 0.8f + Geo.Smooth(0.15f, 0.5f, patch) * 0.5f));
        color = Vector3.Lerp(color, Dark * 0.7f, ray * 0.45f) * (1 + fine * 0.25f);
        color = Vector3.Lerp(color, Horn, Geo.Smooth(0.66f, 0.95f, up + patch * 0.12f));
        return new(color * Geo.Lerp(0.55f, 1, Geo.Smooth(0.05f, 0.6f, open)), Math.Clamp(Geo.Lerp(0.70f, 0.34f, Wet) + fine * 0.1f, 0.12f, 1));
    }
}

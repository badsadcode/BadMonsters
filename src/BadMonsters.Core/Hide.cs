using System.Numerics;

namespace BadMonsters.Core;

public enum MarkKind
{
    /// <summary>Wrinkles across a joint. A is the joint, B a point further along the limb.</summary>
    Fold,
    /// <summary>Thick plates, like a rhino's.</summary>
    Plate,
    Wart, Vein,
    /// <summary>Skin with blood under it: knuckles, nose, lips, elbows.</summary>
    Flush,
    /// <summary>Fine, almost bare skin, such as eyelids and lips.</summary>
    Tender,
    /// <summary>An old cut from A to B.</summary>
    Scar,
    /// <summary>A dark hole that is only painted and pressed in: too small to spend triangles on.</summary>
    Hole,
    /// <summary>A pit or a slit that sends out light.</summary>
    Glow,
    /// <summary>Light that shines through the skin, in a net of veins.</summary>
    Glimmer,
    /// <summary>No skin at all: wet red strands that run from A to B.</summary>
    Raw,
    /// <summary>Tendons and thin muscle under skin that is far too tight, running from A to B.</summary>
    Sinew,
}

/// <summary>A place on a body where the skin is different, between two points.</summary>
public readonly record struct Mark(MarkKind Kind, Vector3 A, Vector3 B, float Radius, float Amount = 1)
{
    public float At(Vector3 p) => Amount * (1 - Geo.Smooth(0.45f, 1, Geo.ToSegment(p, A, B) / Radius));
}

public sealed record Palette(Vector3 Back, Vector3 Side, Vector3 Belly, Vector3 Flush, Vector3 Crease, Vector3 Spot);

/// <summary>Thick animal skin: cracked, folded at the joints, with plates, warts, veins and scars where the body asks for them.</summary>
public sealed class Hide : IFinish
{
    public required Palette Palette { get; init; }
    public required IReadOnlyList<Mark> Marks { get; init; }
    public uint Seed { get; init; }
    /// <summary>Width of the larger cracks' cells, in the sculpture.</summary>
    public float Cell { get; init; } = 0.05f;
    public float Cracks { get; init; } = 1;
    public float Lumps { get; init; } = 1;
    public float Folds { get; init; } = 1;
    public float Warts { get; init; } = 1;
    public float Dirt { get; init; } = 0.5f;
    public float Gloss { get; init; }
    /// <summary>Clouds of blood under the skin.</summary>
    public float Blotch { get; init; }
    /// <summary>How fine the net of veins is.</summary>
    public float Veins { get; init; } = 1;
    /// <summary>From 0 on the skin to 1 inside the mouth.</summary>
    public Func<Vector3, float>? Mouth { get; init; }

    private float Sum(MarkKind kind, Vector3 p)
    {
        float sum = 0;
        foreach (var m in Marks) if (m.Kind == kind) sum = MathF.Max(sum, m.At(p));
        return sum;
    }

    /// <summary>Scars end in points.</summary>
    private static float Taper(Vector3 p, Mark m) { float t = Geo.Along(p, m.A, m.B) * 2 - 1; return 0.3f + 0.7f * (1 - t * t); }

    /// <summary>Raw places end in a ragged edge.</summary>
    private float Torn(Vector3 p, Mark m) => m.Amount * (1 - Geo.Smooth(0.62f, 0.82f, Geo.ToSegment(p, m.A, m.B) / m.Radius + Noise.Fractal(p * 26, Seed + 60, 2) * 0.32f));
    private static float Tight(Vector3 p, Mark m) => m.Amount * (1 - Geo.Smooth(0.6f, 1.0f, Geo.ToSegment(p, m.A, m.B) / m.Radius));
    /// <summary>1 on a cord, 0 in the furrow beside it: wide cords with finer ones between.</summary>
    private float Cords(Vector3 p, Mark m)
    {
        var way = Geo.Unit(m.B - m.A);
        var q = p + Noise.Vector(p * 7, Seed + 63) * 0.022f;
        q -= way * Vector3.Dot(q, way) * 0.91f;
        return Geo.Clamp01(1 - MathF.Abs(Noise.Value(q * 34, Seed + 64)) * 1.7f) * 0.65f + Geo.Clamp01(1 - MathF.Abs(Noise.Value(q * 85, Seed + 65)) * 1.6f) * 0.35f;
    }
    private float Strands(Vector3 p, Mark m)
    {
        var way = Geo.Unit(m.B - m.A);
        var q = p + Noise.Vector(p * 16, Seed + 61) * 0.008f;
        q -= way * Vector3.Dot(q, way) * 0.88f;
        return 1 - MathF.Abs(Noise.Value(q * 95, Seed + 62)) * 1.6f;
    }

    public float Relief(Vector3 p)
    {
        float tender = MathF.Max(Sum(MarkKind.Tender, p), Mouth?.Invoke(p) ?? 0), plate = Sum(MarkKind.Plate, p), firm = 1 - tender * 0.85f;
        // Cells are squeezed and bent a little; perfectly even ones look like a football.
        var q = p + Noise.Vector(p * 5, Seed + 7) * 0.035f + Noise.Vector(p * 21, Seed + 9) * 0.006f;
        float height = Noise.Fractal(p * 7.5f, Seed, 3) * 0.006f * Lumps * firm;

        var big = Noise.Cells(q / Cell, Seed + 1);
        float worn = Geo.Smooth(-0.35f, 0.45f, Noise.Value(p * 3.1f, Seed + 21));
        height += ((Geo.Smooth(0, 0.34f, big.Edge) - 1) * 0.0034f + (0.5f - big.Near) * 0.0026f) * Cracks * firm * Geo.Lerp(0.35f, 1, worn);
        var small = Noise.Cells(q / (Cell * 0.36f), Seed + 2);
        height += (Geo.Smooth(0, 0.4f, small.Edge) - 1) * 0.0011f * Cracks * Geo.Lerp(0.6f, 1, firm);

        if (plate > 0.01f)
        {
            var c = Noise.Cells((p + Noise.Vector(p * 6, Seed + 4) * 0.03f) / (Cell * 3.1f), Seed + 3);
            height += (Geo.Smooth(0.02f, 0.26f, c.Edge) * 0.014f + (0.6f - c.Near) * 0.008f + c.Id * 0.006f) * plate;
        }
        float wart = Sum(MarkKind.Wart, p) * Warts;
        if (wart > 0.01f)
        {
            var c = Noise.Cells(p / 0.075f, Seed + 5);
            if (c.Id > 0.55f) height += Geo.Smooth(0.42f, 0.12f, c.Near) * 0.013f * wart * (c.Id * 1.6f - 0.6f);
        }
        float vein = Sum(MarkKind.Vein, p);
        if (vein > 0.01f)
        {
            float line = MathF.Abs(Noise.Value(p * new Vector3(7, 3.6f, 7) * Veins + Noise.Vector(p * 9 * Veins, Seed + 12) * 0.35f, Seed + 11));
            height += Geo.Smooth(0.1f, 0.0f, line) * 0.0045f / Veins * vein;
        }
        foreach (var m in Marks)
        {
            if (m.Kind == MarkKind.Sinew && Tight(p, m) is > 0.01f and var tight) height += (Cords(p, m) - 0.55f) * 0.0055f * tight;
            if (m.Kind == MarkKind.Raw && Torn(p, m) is > 0.01f and var torn) height -= (0.0035f + (1 - Strands(p, m)) * 0.0045f) * torn * MathF.Min(1, m.Radius / 0.04f);
            if (m.Kind == MarkKind.Fold)
            {
                float far = Vector3.Distance(p, m.A) / m.Radius;
                if (far >= 1) continue;
                float at = Vector3.Dot(p - m.A, Geo.Unit(m.B - m.A)) + Noise.Fractal(p * 6, Seed + 14, 2) * 0.035f, spacing = m.Radius * 0.16f;
                float wave = MathF.Abs(at / spacing - MathF.Floor(at / spacing) - 0.5f) * 2, deep = 0.5f + 0.5f * Noise.Value(p * 9, Seed + 15);
                height -= Geo.Smooth(0.5f, 0, wave) * 0.0085f * m.Amount * Folds * (1 - Geo.Smooth(0.4f, 1, far)) * (0.35f + 0.65f * deep);
            }
            else if (m.Kind == MarkKind.Hole) height -= Geo.Smooth(1, 0.35f, Geo.ToSegment(p, m.A, m.B) / m.Radius) * m.Radius * 0.9f - Geo.Smooth(1.7f, 1.1f, Geo.ToSegment(p, m.A, m.B) / m.Radius) * m.Radius * 0.12f;
            else if (m.Kind == MarkKind.Scar)
            {
                float far = Geo.ToSegment(p + Noise.Vector(p * 14, Seed + 16) * 0.012f, m.A, m.B) / (m.Radius * Taper(p, m));
                if (far < 1) height += (Geo.Smooth(0.75f, 0.45f, far) * 0.003f - Geo.Smooth(0.34f, 0, far) * 0.013f) * m.Amount;
            }
        }
        return height;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float patch = Noise.Fractal(p * 2.6f, Seed + 40, 3), fine = Noise.Fractal(p * 17, Seed + 41, 2);
        // Dark above and behind, light below and in front, as on most large animals.
        float under = Geo.Smooth(-0.35f, 0.75f, -normal.Y * 0.75f + normal.Z * 0.45f + patch * 0.45f - 0.1f), above = Geo.Smooth(0.0f, 0.95f, normal.Y * 0.7f - normal.Z * 0.5f + patch * 0.5f + 0.12f);
        var color = Vector3.Lerp(Vector3.Lerp(Palette.Side, Palette.Belly, under), Palette.Back, above);
        var spot = Noise.Cells(p * 8.5f + Noise.Vector(p * 11, Seed + 43) * 0.5f, Seed + 42);
        color = Vector3.Lerp(color, Palette.Spot, Geo.Smooth(0.46f, 0.2f, spot.Near) * (spot.Id > 0.55f ? 0.5f : 0.12f) * (Blotch > 0 ? 0.08f : 1) * Geo.Smooth(-0.3f, 0.5f, patch + above * 0.6f));
        color *= 1 + fine * 0.13f + patch * 0.1f;
        float flush = Sum(MarkKind.Flush, p), scar = 0;
        foreach (var m in Marks) if (m.Kind == MarkKind.Scar) scar = MathF.Max(scar, 1 - Geo.Smooth(0.3f, 0.8f, Geo.ToSegment(p, m.A, m.B) / (m.Radius * Taper(p, m))));
        color = Vector3.Lerp(color, Palette.Flush, Geo.Clamp01(flush * (0.75f + patch * 0.5f)));
        color = Vector3.Lerp(color, Vector3.Lerp(Palette.Flush, new(0.70f, 0.60f, 0.54f), 0.45f), scar * 0.4f);
        if (Blotch > 0)
        {
            float cloud = Noise.Fractal(p * 5.5f + Noise.Vector(p * 9, Seed + 45) * 0.25f, Seed + 44, 4), speck = Noise.Fractal(p * 38, Seed + 46, 2);
            color = Vector3.Lerp(color, Palette.Flush * 1.15f, Geo.Clamp01(Geo.Smooth(0.02f, 0.55f, cloud) * 0.45f * Blotch));
            color = Vector3.Lerp(color, new Vector3(0.45f, 0.42f, 0.44f), Geo.Clamp01(Geo.Smooth(0.10f, 0.6f, -cloud) * 0.35f * Blotch));
            color = Vector3.Lerp(color, Palette.Spot * 0.8f, Geo.Smooth(0.35f, 0.6f, speck) * 0.45f * MathF.Min(1, Blotch));
        }
        foreach (var m in Marks)
            if (m.Kind == MarkKind.Sinew && Tight(p, m) is > 0.01f and var tight)
            {
                float cord = Cords(p, m);
                color = Vector3.Lerp(color, Palette.Flush * 0.85f, Geo.Smooth(0.55f, 0.10f, cord) * 0.24f * tight);
                color = Vector3.Lerp(color, Palette.Belly * 1.12f, Geo.Smooth(0.60f, 0.95f, cord) * 0.35f * tight);
            }
        float raw = 0, strand = 0;
        foreach (var m in Marks) if (m.Kind == MarkKind.Raw && Torn(p, m) is > 0.01f and var torn && torn > raw) (raw, strand) = (torn, Strands(p, m));
        if (raw > 0) color = Vector3.Lerp(color, Vector3.Lerp(new Vector3(0.16f, 0.045f, 0.045f), Vector3.Lerp(new(0.52f, 0.25f, 0.21f), color, 0.55f), Geo.Smooth(0.15f, 0.95f, strand)), raw * 0.9f);
        // Grime stays in the cracks, edges are rubbed pale.
        float deep = Geo.Smooth(0.001f, -0.0085f, relief), high = Geo.Smooth(0.003f, 0.014f, relief);
        color = Vector3.Lerp(color, Palette.Crease, deep * 0.6f);
        color = Vector3.Lerp(color, color * 1.22f + new Vector3(0.03f), high * 0.5f);
        color = Vector3.Lerp(Palette.Crease * 0.8f, color, Geo.Lerp(0.62f, 1, Geo.Smooth(0.12f, 0.75f, open)));
        foreach (var m in Marks) if (m.Kind == MarkKind.Hole) color = Vector3.Lerp(color, new(0.035f, 0.022f, 0.02f), Geo.Smooth(0.95f, 0.45f, Geo.ToSegment(p, m.A, m.B) / m.Radius));
        float mud = Dirt * Geo.Smooth(0.75f, 0.02f, p.Y + patch * 0.35f);
        color = Vector3.Lerp(color, new Vector3(0.27f, 0.215f, 0.16f) * (1 + fine * 0.25f), mud * 0.75f);
        float mouth = Mouth?.Invoke(p) ?? 0, tender = Sum(MarkKind.Tender, p);
        color = Vector3.Lerp(color, new Vector3(0.36f, 0.13f, 0.12f) * (0.45f + 0.75f * open) * (1 + fine * 0.2f), mouth);
        float rough = Geo.Lerp(0.66f, 0.86f, deep) - high * 0.12f - Gloss * 0.2f - tender * 0.1f + mud * 0.2f + fine * 0.05f;
        return new Texel(color, Math.Clamp(Geo.Lerp(rough, 0.8f - open * 0.35f, mouth), 0.12f, 1));
    }
}

/// <summary>Teeth, tusks, claws and horns: grown in rings, dark at the root and worn at the tip, or the other way round.</summary>
public sealed class Growth : IFinish
{
    public required Vector3 Root { get; init; }
    public required Vector3 Tip { get; init; }
    public required Vector3 AtRoot { get; init; }
    public required Vector3 AtTip { get; init; }
    /// <summary>Rings along its length, 0 for smooth ones.</summary>
    public float Rings { get; init; }
    public float RingDepth { get; init; } = 0.004f;
    public float Rough { get; init; } = 0.45f;
    public uint Seed { get; init; }

    private float Along(Vector3 p) => Geo.Along(p, Root, Tip);
    public float Relief(Vector3 p)
    {
        var axis = Tip - Root;
        // Streaks along it: noise that is stretched in its direction.
        var q = p - axis * (Vector3.Dot(p - Root, axis) / MathF.Max(axis.LengthSquared(), 1e-8f) * 0.85f);
        float height = Noise.Fractal(q * 90, Seed, 2) * 0.0007f + Noise.Fractal(p * 25, Seed + 3, 2) * 0.0012f;
        if (Rings > 0)
        {
            float at = Along(p) * Rings + Noise.Value(p * 14, Seed + 2) * 0.3f, f = at - MathF.Floor(at);
            height += (Geo.Smooth(0, 0.7f, f) - Geo.Smooth(0.75f, 1, f)) * RingDepth * (1 - Along(p) * 0.7f);
        }
        return height;
    }
    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float t = Geo.Clamp01(Along(p) + Noise.Fractal(p * 22, Seed + 5, 2) * 0.16f);
        var color = Vector3.Lerp(AtRoot, AtTip, Geo.Smooth(0.05f, 0.9f, t)) * (1 + Noise.Fractal(p * 60, Seed + 6, 2) * 0.14f);
        color *= Geo.Lerp(0.5f, 1, Geo.Smooth(0.05f, 0.6f, open)) * (1 + Math.Clamp(relief * 40, -0.25f, 0.12f));
        return new(color, Math.Clamp(Rough - t * 0.1f + Noise.Value(p * 40, Seed + 7) * 0.06f, 0.1f, 1));
    }
}

public sealed class Eye : IFinish
{
    public required Vector3 Middle { get; init; }
    public required Vector3 Look { get; init; }
    public required float Radius { get; init; }
    public required Vector3 Iris { get; init; }
    public bool Slit { get; init; }
    /// <summary>How bright the white around the iris is.</summary>
    public float White { get; init; } = 1;
    public uint Seed { get; init; }
    public float Relief(Vector3 p) => 0;
    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        var way = Geo.Unit(p - Middle);
        float off = MathF.Acos(Math.Clamp(Vector3.Dot(way, Look), -1, 1));
        Vector3 side = Geo.Across(Vector3.UnitX, Look), up = Vector3.Cross(Look, side);
        float x = Vector3.Dot(way, side), y = Vector3.Dot(way, up), turn = MathF.Atan2(y, x);
        const float iris = 0.62f;
        float pupil = Slit ? MathF.Sqrt(x * x * 14 + y * y * 0.8f) / 0.36f : off / 0.22f;
        float rays = Noise.Value(new(MathF.Cos(turn) * 7, MathF.Sin(turn) * 7, off * 3), Seed) * 0.5f + 0.5f;
        var white = Vector3.Lerp(new(0.62f, 0.5f, 0.36f), new(0.42f, 0.16f, 0.12f), Geo.Smooth(0.6f, 1.5f, off)) * White;
        var colour = Iris * (0.55f + 0.75f * rays) * Geo.Lerp(1.15f, 0.45f, Geo.Smooth(iris * 0.6f, iris, off));
        var c = Vector3.Lerp(Vector3.Lerp(new(0.02f, 0.015f, 0.015f), colour, Geo.Smooth(0.85f, 1.1f, pupil)), white, Geo.Smooth(iris * 0.94f, iris * 1.06f, off));
        return new(c * Geo.Lerp(0.55f, 1, open), 0.1f);
    }
}

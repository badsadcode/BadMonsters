using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// Metal that has seen use: bare where edges rub, brown where water stays, with bolts, scratches, oil and what is left of its paint.
/// It finds its own edges and corners from the shape, so it fits anything.
/// </summary>
public sealed record Steel : IFinish
{
    /// <summary>What it is made of, to find edges and corners in.</summary>
    public required Func<Vector3, float> Shape { get; init; }
    public Vector3 Color { get; init; } = Geo.Rgb(0x6C7074);
    /// <summary>What it was painted with, if it was.</summary>
    public Vector3? Coat { get; init; }
    /// <summary>1 where the paint is black, for warning stripes.</summary>
    public Func<Vector3, float>? Stripes { get; init; }
    public IReadOnlyList<(Vector3 At, Vector3 Up, float Radius)> Bolts { get; init; } = [];
    /// <summary>How deep it is cut at a point, in metres.</summary>
    public Func<Vector3, float>? Groove { get; init; }
    /// <summary>What burns behind it, from 0 to 1.</summary>
    public Func<Vector3, float>? Fire { get; init; }
    /// <summary>Where it has been in somebody, from 0 to 1.</summary>
    public Func<Vector3, float>? Blood { get; init; }
    public Vector3 Light { get; init; }
    public Vector3 Hot { get; init; }
    public float Glow { get; init; } = 1;
    /// <summary>1 for the rod of a piston: no rust, hardly a scratch.</summary>
    public float Polish { get; init; }
    public float Rust { get; init; } = 0.45f;
    public float Dirt { get; init; } = 0.4f;
    /// <summary>Whether dirt collects where two faces meet. A thin sheet has no such place, and could not tell.</summary>
    public bool Corners { get; init; } = true;
    /// <summary>How far from an edge it is rubbed bare, in metres.</summary>
    public float Edge { get; init; } = 0.010f;
    public uint Seed { get; init; }

    private static readonly Vector3 Brown = Geo.Rgb(0x6B3517), Orange = Geo.Rgb(0xA8562A), Gore = Geo.Rgb(0x2A0605);

    /// <summary>How high a bolt stands, and how dark the ring around it is.</summary>
    private (float High, float Ring) Bolt(Vector3 p)
    {
        foreach (var (at, up, r) in Bolts)
        {
            var d = p - at;
            if (d.LengthSquared() > r * r * 6) continue;
            d -= up * Vector3.Dot(d, up);
            float far = d.Length() / r;
            if (far > 1.7f) continue;
            // Six sides.
            Vector3 x = Geo.Across(MathF.Abs(up.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitX, up), y = Vector3.Cross(up, x);
            float turn = MathF.Atan2(Vector3.Dot(d, y), Vector3.Dot(d, x)) + r * 900, part = MathF.PI / 3, hex = far * MathF.Cos(turn - part * MathF.Round(turn / part));
            return (Geo.Smooth(0.96f, 0.74f, hex) * r * 0.42f, Geo.Smooth(1.5f, 1.05f, far) * Geo.Smooth(0.80f, 0.95f, hex));
        }
        return default;
    }

    private float Scratch(Vector3 p)
    {
        var q = p + Noise.Vector(p * 5, Seed + 3) * 0.03f;
        q = new(q.X * 60, q.Y * 9, q.Z * 34);
        return Geo.Smooth(0.10f, 0.0f, MathF.Abs(Noise.Value(q, Seed + 4))) * Geo.Smooth(0.10f, 0.45f, Noise.Value(p * 8, Seed + 5));
    }

    private float Rusty(Vector3 p, float corner) => Geo.Smooth(0.50f, 0.68f, Noise.Fractal(p * 6.5f, Seed + 7, 4) * 0.8f + corner * 0.30f + Rust * 0.75f) * (1 - Polish) * Geo.Smooth(0, 0.08f, Rust);

    public float Relief(Vector3 p)
    {
        float rust = Rusty(p, 0);
        return Bolt(p).High - (Groove?.Invoke(p) ?? 0) + (1 - Polish) * (Noise.Fractal(p * 11, Seed + 1, 2) * 0.0010f - Scratch(p) * 0.0005f + rust * Noise.Fractal(p * 85, Seed + 2, 2) * 0.0010f);
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float edge = Geo.Clamp01((Shape(p - normal * Edge) + Edge) / Edge), corner = Corners ? Geo.Clamp01((Edge * 2 - Shape(p + normal * Edge * 2)) / (Edge * 2)) : 0;
        float cloud = Noise.Fractal(p * 9, Seed + 8, 3), fine = Noise.Fractal(p * 55, Seed + 9, 2), scratch = Scratch(p) * (1 - Polish);
        var (_, ring) = Bolt(p);
        float cut = Groove is null ? 0 : Geo.Smooth(0.001f, 0.004f, Groove(p)), rust = Rusty(p, MathF.Max(corner, MathF.Max(ring, cut * 0.8f)));
        var color = Color * (1 + cloud * 0.20f + fine * 0.10f);
        float rough = Geo.Lerp(0.46f + cloud * 0.12f + fine * 0.06f, 0.17f, Polish), metal = 1;
        float bare = Geo.Clamp01(Geo.Smooth(0.25f, 0.75f, edge + fine * 0.35f + cloud * 0.25f) + scratch * 0.8f) * (1 - Polish);
        if (Coat is { } coat)
        {
            // Paint holds in the middle of a face and nowhere else.
            float holds = Geo.Smooth(0.10f, 0.02f, edge * 0.55f + Noise.Fractal(p * 13, Seed + 10, 4) * 0.55f + scratch * 0.5f + Rust * 0.22f - 0.12f);
            var paint = Vector3.Lerp(coat, new(0.055f, 0.052f, 0.050f), Stripes?.Invoke(p) ?? 0) * (0.88f + cloud * 0.35f + fine * 0.10f);
            color = Vector3.Lerp(color, paint, holds);
            (rough, metal) = (Geo.Lerp(rough, 0.62f, holds), 1 - holds);
            rust *= 1 - holds * 0.75f;
        }
        else color = Vector3.Lerp(color * 0.72f, color, Geo.Clamp01(bare + Polish));
        color = Vector3.Lerp(color, Geo.Rgb(0xB4B6B5), bare * 0.55f * (1 - rust * 0.8f));
        rough = Geo.Lerp(rough, 0.32f, bare * 0.7f);
        color = Vector3.Lerp(color, Vector3.Lerp(Brown, Orange, Geo.Smooth(-0.2f, 0.5f, fine + cloud * 0.6f)) * (0.75f + fine * 0.3f), rust * 0.92f);
        (rough, metal) = (Geo.Lerp(rough, 0.88f, rust), metal * (1 - rust * 0.95f));
        // Old oil and soot in every corner.
        float grime = Geo.Clamp01(corner * 0.75f + ring * 0.8f + cut * 0.75f + Geo.Smooth(0.6f, 0.15f, open) * 0.7f) * (0.35f + Dirt * 0.8f) * (1 - Polish * 0.5f);
        color = Vector3.Lerp(color, new Vector3(0.050f, 0.042f, 0.036f), Geo.Clamp01(grime));
        metal *= 1 - Geo.Clamp01(grime) * 0.8f;
        float mud = Dirt * Geo.Smooth(0.42f, 0.02f, p.Y + cloud * 0.25f) * (1 - Polish * 0.6f);
        color = Vector3.Lerp(color, new Vector3(0.24f, 0.195f, 0.15f) * (1 + fine * 0.3f), mud * 0.6f);
        (rough, metal) = (Geo.Lerp(rough, 0.9f, mud * 0.6f), metal * (1 - mud * 0.6f));
        if (Blood is not null)
        {
            float wet = Geo.Smooth(0.46f, 0.56f, Blood(p) * 0.75f + Noise.Fractal(p * 17, Seed + 11, 3) * 0.55f);
            color = Vector3.Lerp(color, Gore * (1 + fine * 0.3f), wet * 0.93f);
            (rough, metal) = (Geo.Lerp(rough, 0.30f, wet), metal * (1 - wet * 0.9f));
        }
        float glow = Geo.Clamp01((Fire?.Invoke(p) ?? 0) * Glow * (0.92f + cloud * 0.25f));
        if (glow > 0) (color, metal) = (Vector3.Lerp(color, Vector3.Lerp(Light, Hot, Geo.Smooth(0.6f, 1, glow)), Geo.Smooth(0, 0.6f, glow)), metal * (1 - Geo.Smooth(0, 0.3f, glow)));
        return new(Vector3.Clamp(color, new(0.01f), Vector3.One), Math.Clamp(rough, 0.12f, 1), glow) { Metal = Geo.Clamp01(metal) };
    }
}

/// <summary>A hose of rubber with ribs around it, bare wire at its end if it was torn off.</summary>
public sealed class Hose : IFinish
{
    /// <summary>How far along it a point is, in metres.</summary>
    public required Func<Vector3, float> Along { get; init; }
    public required Vector3 Color { get; init; }
    public float Ribs { get; init; } = 0.022f;
    /// <summary>Metres from where on it sparks. Nowhere if it is whole.</summary>
    public float Torn { get; init; } = float.MaxValue;
    public Vector3 Light { get; init; }
    public Vector3 Hot { get; init; }
    public float Glow { get; init; } = 1;
    public float Dirt { get; init; } = 0.4f;
    public uint Seed { get; init; }

    private float Rib(Vector3 p) { float at = Along(p) / Ribs, f = MathF.Abs(at - MathF.Floor(at) - 0.5f) * 2; return Geo.Smooth(0.15f, 0.55f, f); }
    public float Relief(Vector3 p) => Along(p) > Torn ? Noise.Value(p * 160, Seed + 2) * 0.0016f : (Rib(p) - 1) * 0.0026f;
    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float fine = Noise.Fractal(p * 30, Seed, 3), rib = Rib(p), torn = Geo.Smooth(Torn - 0.004f, Torn + 0.004f, Along(p) + fine * 0.012f);
        var color = Color * (0.55f + 0.45f * rib) * (1 + fine * 0.35f);
        color = Vector3.Lerp(color, new(0.22f, 0.18f, 0.14f), Geo.Clamp01(Dirt * Geo.Smooth(0.0f, 0.5f, fine) * 0.7f));
        color = Vector3.Lerp(color, new(0.62f, 0.32f, 0.17f), torn);
        float glow = Geo.Clamp01(torn * Geo.Smooth(Torn + 0.02f, Torn + 0.06f, Along(p)) * Glow);
        color = Vector3.Lerp(color, Vector3.Lerp(Light, Hot, Geo.Smooth(0.5f, 1, glow)), glow);
        return new(Vector3.Clamp(color * Geo.Lerp(0.6f, 1, open), new(0.012f), Vector3.One), Geo.Lerp(0.58f, 0.35f, torn), glow) { Metal = torn * (1 - glow) * 0.9f };
    }
}

/// <summary>A lens with something bright far behind it.</summary>
public sealed class Lens : IFinish
{
    public required Vector3 Middle { get; init; }
    public required Vector3 Look { get; init; }
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    public float Glow { get; init; } = 1;
    public float Relief(Vector3 p) => 0;
    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float off = MathF.Acos(Math.Clamp(Vector3.Dot(Geo.Unit(p - Middle), Look), -1, 1));
        float lit = Geo.Clamp01(Geo.Smooth(1.05f, 0.60f, off) * 0.62f + Geo.Smooth(0.42f, 0.12f, off) * 0.6f - Geo.Smooth(0.07f, 0.02f, MathF.Abs(off - 0.55f)) * 0.35f);
        var color = Vector3.Lerp(new(0.03f, 0.015f, 0.015f), Vector3.Lerp(Light, Hot, Geo.Smooth(0.7f, 1, lit)), Geo.Smooth(0, 0.5f, lit));
        return new(color, 0.06f, Geo.Clamp01(lit * Glow));
    }
}

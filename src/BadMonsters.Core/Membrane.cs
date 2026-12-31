using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// The shape of an insect's wing: veins spread from its root like the ribs of a fan, with skin between them that is torn at the
/// edge. A point of it is told by its turn around the root and by how far out it is, from 0 to 1 at the edge.
/// </summary>
public sealed class Fan
{
    public required Vector3 Root { get; init; }
    /// <summary>Away from the body.</summary>
    public required Vector3 Out { get; init; }
    public required Vector3 Fore { get; init; }
    public required Vector3 Up { get; init; }
    /// <summary>Turn of each rib in radians, from the front edge back, and how far out the edge is there. Every other rib is a vein.</summary>
    public required float[] Turns { get; init; }
    public required float[] Reach { get => _reach; init { _reach = value; _most = value.Max(); } }
    private readonly float[] _reach = [];
    private readonly float _most;
    /// <summary>How steeply it rises from the body, and by how much its tip hangs down again.</summary>
    public required float Rise { get; init; }
    public required float Droop { get; init; }
    /// <summary>How deep the folds between the veins are, as a part of the distance from the root.</summary>
    public float Pleat { get; init; } = 0.011f;
    /// <summary>Half as thick as it is at the root.</summary>
    public float Thick { get; init; } = 0.013f;

    /// <summary>Between which two ribs a turn lies, and where between them.</summary>
    private (int Rib, float Part) Between(float turn)
    {
        int i = 0;
        while (i < Turns.Length - 2 && turn < Turns[i + 1]) i++;
        return (i, Geo.Clamp01((Turns[i] - turn) / (Turns[i] - Turns[i + 1])));
    }

    public (float Turn, float Far, float High) Place(Vector3 p)
    {
        var d = p - Root;
        float x = Vector3.Dot(d, Out), z = Vector3.Dot(d, Fore);
        return (MathF.Atan2(z, x), MathF.Sqrt(x * x + z * z), Vector3.Dot(d, Up));
    }
    public float Edge(float turn) { var (i, t) = Between(turn); return Geo.Lerp(Reach[i], Reach[i + 1], t); }
    /// <summary>How high its middle is.</summary>
    public float Lies(float turn, float far)
    {
        var (i, t) = Between(turn);
        float fold = i % 2 == 0 ? t : 1 - t;
        return far * Rise - Droop * far * far / _most - fold * Pleat * far;
    }
    public float Half(float part) => Geo.Lerp(Thick, 0.003f, Geo.Clamp01(part * 1.1f));
    public Vector3 At(int rib, float part, float from, float side)
    {
        float far = Geo.Lerp(from, Reach[rib], part), high = Lies(Turns[rib], far) + side * Half(part);
        return Root + (Out * MathF.Cos(Turns[rib]) + Fore * MathF.Sin(Turns[rib])) * far + Up * high;
    }

    /// <summary>To its upper or lower side. Goes on a little past its edge, so that a side looks up or down to its very end.</summary>
    public float Distance(Vector3 p)
    {
        // Far from it nobody needs to know exactly.
        float away = Vector3.Distance(p, Root) - _most * 1.1f;
        if (away > 0.1f) return away;
        var (turn, far, high) = Place(p);
        float edge = Edge(turn), flat = MathF.Abs(high - Lies(turn, MathF.Min(far, edge * 1.05f))) - Half(far / edge);
        float past = MathF.Max(far - edge, MathF.Max(turn - Turns[0], Turns[^1] - turn) * far) - 0.03f;
        return past > 0 ? MathF.Sqrt(past * past + MathF.Max(0, flat) * MathF.Max(0, flat)) : MathF.Max(flat, past);
    }

    /// <summary>To one side only, 1 for the upper one: everything beyond it is inside.</summary>
    public float Side(Vector3 p, float side)
    {
        var (turn, far, high) = Place(p);
        float edge = Edge(turn), d = side * (high - Lies(turn, MathF.Min(far, edge * 1.05f))) - Half(far / edge);
        float past = MathF.Max(far - edge, MathF.Max(turn - Turns[0], Turns[^1] - turn) * far) - 0.03f;
        return past > 0 ? MathF.Sqrt(past * past + MathF.Max(0, d) * MathF.Max(0, d)) : d;
    }

    /// <summary>The nearest vein: how many metres away, and its number.</summary>
    public (float Off, int Vein) Vein(float turn, float far)
    {
        float best = 9;
        int which = 0;
        for (int i = 0; i < Turns.Length; i += 2) { float off = MathF.Abs(turn - Turns[i]) * far; if (off < best) (best, which) = (off, i); }
        return (best, which);
    }
}

/// <summary>A moth's wing: rust and dark dust in rows of tiny scales, pale veins, a burnt edge, and an eye that glows on both sides.</summary>
public sealed class Membrane : IFinish
{
    public required Fan Wing { get; init; }
    public required Vector3 Color { get; init; }
    public required Vector3 Veins { get; init; }
    public required Vector3 Fluff { get; init; }
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    /// <summary>Middle of the eye spot, on the wing or near it, and how large it is.</summary>
    public required Vector3 Eye { get; init; }
    public required float Size { get; init; }
    public float Glow { get; init; } = 1;
    public float Worn { get; init; } = 0.5f;
    public float Dirt { get; init; } = 0.4f;
    public uint Seed { get; init; }

    private float Net(Vector3 p, float part) => Geo.Smooth(0.10f, 0.02f, Noise.Cells(p / (0.10f + 0.05f * part), Seed + 2).Edge);
    private float Rib(float turn, float far, float part) { var (off, _) = Wing.Vein(turn, far); float wide = Geo.Lerp(0.015f, 0.0055f, part); return Geo.Smooth(wide, wide * 0.45f, off); }
    private float Spot(Vector3 p) => ((p - Eye) - Wing.Up * Vector3.Dot(p - Eye, Wing.Up)).Length() / Size + Noise.Fractal(p * 16, Seed + 7, 2) * 0.07f;

    public float Relief(Vector3 p)
    {
        var (turn, far, _) = Wing.Place(p);
        float part = far / Wing.Edge(turn), dust = Noise.Value(new Vector3(far * 40, turn * 90, 0), Seed + 5);
        return Rib(turn, far, part) * 0.0055f + Net(p, part) * 0.0016f + dust * 0.0006f + Noise.Fractal(p * 9, Seed + 6, 2) * 0.004f;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        var (turn, far, _) = Wing.Place(p);
        bool under = Vector3.Dot(normal, Wing.Up) < 0;
        float part = far / Wing.Edge(turn), patch = Noise.Fractal(p * 4, Seed + 9, 3), fine = Noise.Fractal(p * 48, Seed + 10, 2);
        // Dust lies in rows from the root out.
        float dust = Noise.Value(new Vector3(far * 26, turn * 120, 0), Seed + 11) * 0.6f + fine * 0.6f, wave = part + patch * 0.10f + MathF.Cos((turn - Wing.Turns[0]) / (Wing.Turns[1] - Wing.Turns[0]) * MathF.PI) * 0.018f;
        var color = Color * (0.68f + patch * 0.40f) * Geo.Lerp(0.80f, 1.08f, Geo.Smooth(0.1f, 0.7f, part));
        // Two dark bands across it, a pale one between them and the edge.
        float band = Geo.Smooth(0.045f, 0.015f, MathF.Abs(wave - 0.36f)) + Geo.Smooth(0.10f, 0.03f, MathF.Abs(wave - 0.84f));
        color = Vector3.Lerp(color, Fluff * 0.48f, Geo.Clamp01(band) * 0.78f);
        color = Vector3.Lerp(color, Veins * 0.80f, Geo.Smooth(0.030f, 0.010f, MathF.Abs(wave - 0.745f)) * 0.45f);
        color = Vector3.Lerp(color, Fluff * 0.65f, Geo.Smooth(0.30f, 0.06f, wave) * 0.9f);
        if (under) color = Vector3.Lerp(color, Veins * 0.55f, 0.20f);
        color *= 1 + dust * 0.20f;
        // Where dust is rubbed off, the bare skin shows.
        float bare = Worn * Geo.Smooth(0.22f, 0.45f, Noise.Fractal(p * 6, Seed + 12, 4) + part * 0.14f - 0.05f);
        color = Vector3.Lerp(color, new Vector3(0.46f, 0.30f, 0.20f), bare * 0.55f);
        color = Vector3.Lerp(color, new Vector3(0.10f, 0.055f, 0.05f), Geo.Smooth(0.93f, 1.0f, part + patch * 0.06f) * 0.9f);
        float vein = Rib(turn, far, part), net = Net(p, part) * (1 - vein);
        color = Vector3.Lerp(color, Veins * 0.88f, vein * Geo.Lerp(0.55f, 0.75f, Geo.Smooth(0, 0.4f, part)) * Geo.Lerp(1, 0.6f, part) + net * 0.20f);
        // The eye: a dark ring, light, a dark pupil and a spark in it.
        float at = Spot(p), ring = Geo.Smooth(1.42f, 1.22f, at) , pale = Geo.Smooth(1.72f, 1.62f, at) * Geo.Smooth(1.36f, 1.44f, at), iris = Geo.Smooth(1.0f, 0.86f, at) * Geo.Smooth(0.36f, 0.48f, at), spark = Geo.Smooth(0.20f, 0.12f, at);
        color = Vector3.Lerp(color, Veins, pale * 0.8f);
        color = Vector3.Lerp(color, new Vector3(0.055f, 0.030f, 0.045f), ring);
        float glow = Geo.Clamp01(MathF.Max(iris * (0.72f + 0.28f * Geo.Smooth(0.9f, 0.5f, at) + dust * 0.15f - net * 0.25f), spark) * Glow);
        color = Vector3.Lerp(color, Vector3.Lerp(Light, Hot, Geo.Smooth(0.75f, 1, glow)), Geo.Smooth(0, 0.6f, glow));
        float mud = Dirt * Geo.Smooth(0.15f, 0.55f, Noise.Fractal(p * 5, Seed + 14, 3) + part * 0.2f - 0.1f) * (1 - ring);
        color = Vector3.Lerp(color, new Vector3(0.235f, 0.180f, 0.135f), mud * 0.55f) * Geo.Lerp(0.6f, 1, Geo.Smooth(0.05f, 0.6f, open));
        return new(Vector3.Clamp(color, Vector3.Zero, Vector3.One), Math.Clamp(0.78f - vein * 0.25f - iris * 0.4f + fine * 0.08f, 0.12f, 1), glow);
    }
}

/// <summary>One long lamp in dark rings: the hind body of the lantern moth.</summary>
public sealed class Ringed : IFinish
{
    public required Lantern Lamp { get; init; }
    public required Vector3 A { get; init; }
    public required Vector3 B { get; init; }
    public required Vector3 Dark { get; init; }
    public float Rings { get; init; } = 6;
    /// <summary>How wide the rings are. Less when the skin between them is stretched.</summary>
    public float Tight { get; init; } = 1;
    public float Worn { get; init; } = 0.5f;
    public uint Seed { get; init; }

    /// <summary>1 on a ring, and where it is on its way from the front of one to the front of the next.</summary>
    private (float Ring, float Part) Ring(Vector3 p)
    {
        float at = Vector3.Dot(p - A, B - A) / (B - A).LengthSquared() * Rings + Noise.Value(p * 14, Seed) * 0.05f, part = at - MathF.Floor(at);
        // Wider toward the end, where the body is dark.
        float wide = (0.095f + 0.07f * Geo.Smooth(Rings - 2, Rings, at)) * Tight;
        return (at > Rings - 0.35f || at < 0.12f ? 1 : MathF.Max(Geo.Smooth(wide, wide - 0.05f, part), Geo.Smooth(1 - wide, 1.05f - wide, part)), part);
    }

    public float Relief(Vector3 p)
    {
        var (ring, part) = Ring(p);
        return Geo.Lerp(Lamp.Relief(p) * 0.5f + MathF.Sin(part * MathF.PI) * 0.012f, 0.010f + Noise.Fractal(p * 30, Seed + 1, 2) * 0.0016f, ring);
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        var (ring, part) = Ring(p);
        var lamp = Lamp.Paint(p, normal, relief, open);
        // Brightest in the middle between two rings, and calmer than a lantern of its own.
        float middle = 0.45f + 0.55f * MathF.Sin(part * MathF.PI), calm = 0.55f * middle + 0.10f * Noise.Fractal(p * 9, Seed + 4, 3);
        var even = Vector3.Lerp(Lamp.Light * new Vector3(0.50f, 0.27f, 0.16f), Vector3.Lerp(Lamp.Light * new Vector3(0.95f, 0.74f, 0.55f), Lamp.Hot * new Vector3(1, 0.88f, 0.75f), Geo.Smooth(0.48f, 0.68f, calm) * 0.55f), Geo.Smooth(0.22f, 0.52f, calm));
        if (Lamp.Pink > 0) { float heart = Lamp.Pink * Lantern.Meal(p / Lamp.Radius, Lamp.Seed + 5) * middle; even = Vector3.Lerp(even, Lantern.Meat(heart), Geo.Smooth(0.12f, 0.42f, heart)); }
        lamp = lamp with { Color = Vector3.Lerp(lamp.Color * new Vector3(0.95f, 0.8f, 0.7f), even, 0.72f), Glow = Geo.Lerp(lamp.Glow, Geo.Clamp01((0.25f + calm) * Lamp.Glow), 0.68f) };
        float fine = Noise.Fractal(p * 40, Seed + 2, 2), chalk = Worn * Geo.Smooth(0.10f, 0.45f, Noise.Fractal(p * 18, Seed + 3, 3));
        var dark = Vector3.Lerp(Dark * (1 + fine * 0.3f), new Vector3(0.50f, 0.44f, 0.38f), chalk * 0.4f);
        return new(Vector3.Lerp(lamp.Color * (0.75f + 0.25f * middle), dark, ring), Geo.Lerp(lamp.Rough, 0.34f + chalk * 0.3f, ring), lamp.Glow * middle * (1 - ring));
    }
}

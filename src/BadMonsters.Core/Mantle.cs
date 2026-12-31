using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// The body and the wings of a ray in one: an upper and a lower side that meet at a sharp edge all around, thick in the middle and
/// thin as leather at the tips. Laid out as a grid, columns from the left tip to the right one and rows from the front edge back.
/// </summary>
public sealed class Mantle
{
    public required Vector3 Root { get; init; }
    /// <summary>From the middle to a tip, and the scale of everything along and up.</summary>
    public required float Span { get; init; }
    public required float Size { get; init; }
    /// <summary>Where the front and the back edge are, at even steps from the middle to the left tip, in sizes, and where the back edge of the right side is.</summary>
    public required float[] Front { get; init; }
    public required float[] BackLeft { get; init; }
    public required float[] BackRight { get; init; }
    /// <summary>The back edge before it was torn. What is drawn on it follows this one.</summary>
    public required float[] Whole { get; init; }
    public float Drawn(Vector3 p) { float u = MathF.Min(1, MathF.Abs(p.X - Root.X) / Span), front = Along(Front, u), back = Along(Whole, u); return (front - (p.Z - Root.Z) / Size) / (front - back); }

    private static float Along(float[] line, float u) { float at = Geo.Clamp01(u) * (line.Length - 1); int k = Math.Min((int)at, line.Length - 2); return Geo.Lerp(line[k], line[k + 1], at - k); }
    /// <summary>Where a place is across, -1 to 1, how far from the front edge to the back one, 0 to 1, and how much that is in metres.</summary>
    public (float Across, float Part, float Chord) Place(Vector3 p)
    {
        float x = (p.X - Root.X) / Span, u = MathF.Min(1, MathF.Abs(x)), front = Along(Front, u) * Size, back = Along(x > 0 ? BackLeft : BackRight, u) * Size;
        return (x, (Root.Z + front - p.Z) / (front - back), front - back);
    }
    public float Lies(float across) { float u = MathF.Abs(across); return (0.30f * u - 0.40f * u * u) * Size; }
    public float Half(float across, float part, float side)
    {
        float u = MathF.Abs(across), body = MathF.Exp(-u * u / 0.030f), v = Geo.Clamp01(part);
        float most = side > 0 ? 0.075f * (1 - u) + 0.23f * body : 0.045f * (1 - u) + 0.15f * body;
        return (0.004f + most * MathF.Sqrt(v) * (1 - v) * 2.6f) * Size;
    }
    public Vector3 At(float across, float part, float side)
    {
        float u = MathF.Abs(across), z = Geo.Lerp(Along(Front, u), Along(across > 0 ? BackLeft : BackRight, u), part) * Size;
        return Root + new Vector3(across * Span, Lies(across) + side * Half(across, part, side), z);
    }

    private float Past(float across, float part, float chord) => MathF.Max((MathF.Abs(across) - 1) * Span, MathF.Max(-part, part - 1) * chord) - 0.03f * Size;
    /// <summary>To its upper or lower side, a little past its edge too.</summary>
    public float Distance(Vector3 p)
    {
        var (x, v, chord) = Place(p);
        float high = p.Y - Root.Y - Lies(Math.Clamp(x, -1, 1)), flat = MathF.Abs(high) - Half(Math.Clamp(x, -1, 1), v, high), past = Past(x, v, chord);
        return past > 0 ? MathF.Sqrt(past * past + MathF.Max(0, flat) * MathF.Max(0, flat)) : MathF.Max(flat, past);
    }
    /// <summary>To one side only, 1 for the upper one: everything beyond it is inside.</summary>
    public float Side(Vector3 p, float side)
    {
        var (x, v, chord) = Place(p);
        float d = side * (p.Y - Root.Y - Lies(Math.Clamp(x, -1, 1))) - Half(Math.Clamp(x, -1, 1), v, side), past = Past(x, v, chord);
        return past > 0 ? MathF.Sqrt(past * past + MathF.Max(0, d) * MathF.Max(0, d)) : d;
    }
}

/// <summary>The hide of a ray: above dark, ribbed and scarred, with an oily edge; below soft and pale, with lamps in rows.</summary>
public sealed class Cloak : IFinish
{
    public required Mantle Shape { get; init; }
    public required bool Above { get; init; }
    public required Vector3 Shell { get; init; }
    public required Vector3 Plate { get; init; }
    public required Vector3 Soft { get; init; }
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    public required (Vector3 At, float Radius)[] Lamps { get; init; }
    public float Glow { get; init; } = 1;
    public float Worn { get; init; } = 0.5f;
    public float Dirt { get; init; } = 0.3f;
    public uint Seed { get; init; }

    /// <summary>Ribs that run out from the body and sweep back, as fingers would.</summary>
    private float Rib(float x, float v)
    {
        float u = MathF.Abs(x), at = (v - 0.10f * u) * 6.5f + u * 1.1f, off = MathF.Abs(at - MathF.Round(at));
        return Geo.Smooth(0.20f, 0.03f, off) * Geo.Smooth(0.10f, 0.24f, u) * Geo.Smooth(1, 0.86f, u);
    }
    private float Lamp(Vector3 p) { float best = 9; foreach (var (at, r) in Lamps) best = MathF.Min(best, new Vector2(p.X - at.X, p.Z - at.Z).Length() / r); return best; }

    public float Relief(Vector3 p)
    {
        float x = Shape.Place(p).Across, v = Shape.Drawn(p);
        float s = Shape.Size, hide = Noise.Cells(p / s / 0.045f, Seed).Edge;
        return (Rib(x, v) * (Above ? 0.016f : 0.009f) - Geo.Smooth(0.16f, 0.02f, hide) * 0.0035f + Noise.Fractal(p / s * 5, Seed + 1, 3) * 0.010f + (Above ? 0 : Geo.Smooth(1.5f, 0.9f, Lamp(p)) * 0.016f)) * s;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        var (x, v, _) = Shape.Place(p);
        float s = Shape.Size, u = MathF.Abs(x), patch = Noise.Fractal(p / s * 2.1f, Seed + 2, 3), fine = Noise.Fractal(p / s * 26, Seed + 3, 2), drawn = Shape.Drawn(p), rib = Rib(x, drawn), hide = Noise.Cells(p / s / 0.045f, Seed).Edge;
        float rim = MathF.Max(Geo.Smooth(0.90f, 1, v), MathF.Max(Geo.Smooth(0.10f, 0, v), Geo.Smooth(0.88f, 1, u))), dark = Geo.Lerp(0.55f, 1, Geo.Smooth(0.05f, 0.7f, open));
        float scuff = Worn * Geo.Smooth(0.10f, 0.42f, Noise.Fractal(p / s * 6, Seed + 4, 3) + rim * 0.25f + rib * 0.18f), mud = Geo.Clamp01(Dirt * Geo.Smooth(0.10f, 0.6f, patch) * 0.7f);
        if (Above)
        {
            var color = Vector3.Lerp(Shell * 0.35f, Shell * 0.85f, Geo.Smooth(-0.35f, 0.35f, patch));
            // Bars across the wings, like the shade of leaves.
            color = Vector3.Lerp(color, Plate * 0.60f, Geo.Smooth(0.05f, 0.45f, MathF.Sin(u * 17 + drawn * 3 + patch * 3.5f) + patch * 0.6f - 0.35f) * 0.45f * Geo.Smooth(0.08f, 0.25f, u));
            color = Vector3.Lerp(color, Plate * 0.85f, rib * 0.28f + scuff * 0.35f);
            color = Vector3.Lerp(color, Vector3.Lerp(new(0.10f, 0.30f, 0.40f), new(0.24f, 0.16f, 0.36f), Geo.Smooth(-0.2f, 0.2f, Noise.Fractal(p / s * 3, Seed + 5, 2))), rim * 0.40f);
            color = Vector3.Lerp(color, new(0.23f, 0.19f, 0.15f), mud) * dark * (1 + fine * 0.10f - Geo.Smooth(0.12f, 0, hide) * 0.18f);
            return new(color, Math.Clamp(0.36f + scuff * 0.3f + mud * 0.4f + patch * 0.12f, 0.15f, 1));
        }
        var below = Vector3.Lerp(Soft * 1.15f, Vector3.Lerp(Soft, Plate, 0.65f) * 1.15f, Geo.Smooth(-0.3f, 0.4f, patch) * 0.8f);
        below = Vector3.Lerp(below, Soft * 0.7f, rib * 0.45f);
        below = Vector3.Lerp(below, Shell, rim * 0.7f) * dark * (1 + fine * 0.10f - Geo.Smooth(0.12f, 0, hide) * 0.14f);
        float lamp = Lamp(p), glow = Geo.Smooth(1.05f, 0.55f, lamp), veil = Geo.Smooth(3.6f, 0.9f, lamp) * 0.30f, warm = Geo.Clamp01(glow + veil);
        below = Vector3.Lerp(below, Vector3.Lerp(Light, Hot, glow * glow), Geo.Clamp01(glow + veil * 0.8f));
        return new(below, Geo.Lerp(0.50f, 0.3f, glow), Geo.Clamp01(warm * Glow));
    }
}

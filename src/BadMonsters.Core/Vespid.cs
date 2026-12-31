using System.Numerics;

namespace BadMonsters.Core;

/// <summary>A dark shell that is golden in places, with a ragged border between the two, and in others full of cells like a honeycomb.</summary>
public sealed class Gilded : IFinish
{
    public required Carapace Dark { get; init; }
    public required Carapace Gold { get; init; }
    /// <summary>Where it is golden, from 0 to 1.</summary>
    public required Func<Vector3, float> Where { get; init; }
    /// <summary>Where it is made of cells, from 0 to 1.</summary>
    public Func<Vector3, float>? Comb { get; init; }
    /// <summary>How wide a cell is, in metres.</summary>
    public float Cell { get; init; } = 0.034f;
    public uint Seed { get; init; }

    private float Part(Vector3 p) => Geo.Smooth(0.44f, 0.58f, Where(p) + Noise.Fractal(p * 30, Seed + 1, 3) * 0.10f);
    /// <summary>How much of a cell there is, from its border to its middle.</summary>
    private float Dome(Vector3 p) => Geo.Smooth(0.02f, 0.42f, Noise.Cells(p / Cell, Seed + 2).Edge);

    public float Relief(Vector3 p)
    {
        float part = Part(p), comb = Comb?.Invoke(p) ?? 0, plain = Geo.Lerp(Dark.Relief(p), Gold.Relief(p) + 0.002f, part);
        return comb > 0 ? Geo.Lerp(plain, Dome(p) * Cell * 0.22f, comb) : plain;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float part = Part(p), comb = Comb?.Invoke(p) ?? 0;
        // Each finish judges what is worn and what lies deep by its own relief.
        Texel dark = Dark.Paint(p, normal, Dark.Relief(p), open), gold = Gold.Paint(p, normal, Gold.Relief(p), open);
        // Black like soot, without the blue of the hive.
        dark = dark with { Color = Vector3.Lerp(dark.Color, new Vector3(1.12f, 0.98f, 0.86f) * Vector3.Dot(dark.Color, new(0.3f, 0.5f, 0.2f)), 0.8f) };
        // Old varnish: burnt toward the border, thin and pale in the middle.
        float burnt = 1 - Geo.Smooth(0.5f, 0.95f, Where(p) + Noise.Fractal(p * 13, Seed + 3, 3) * 0.35f), spots = Geo.Smooth(0.20f, 0.42f, Noise.Fractal(p * 60, Seed + 4, 3));
        var color = Vector3.Lerp(dark.Color, gold.Color * (Vector3.One - burnt * new Vector3(0.18f, 0.36f, 0.45f)) * (1 - spots * 0.45f), part);
        float rough = Geo.Lerp(dark.Rough, gold.Rough + 0.04f, part);
        if (comb > 0)
        {
            float dome = Dome(p), id = Noise.Cells(p / Cell, Seed + 2).Id;
            var cell = Vector3.Lerp(dark.Color * 0.45f, gold.Color * new Vector3(1.10f, 0.92f, 0.70f) * (0.65f + id * 0.55f), dome);
            (color, rough) = (Vector3.Lerp(color, cell, comb), Geo.Lerp(rough, 0.30f, comb * dome));
        }
        return new(Vector3.Clamp(color, Vector3.Zero, Vector3.One), rough);
    }
}

/// <summary>An eye of many small lenses: black, with an ember deep inside that is brightest low and ahead.</summary>
public sealed class Facets : IFinish
{
    public required Vector3 Middle { get; init; }
    public required float Radius { get; init; }
    /// <summary>Where the ember glows, seen from the middle.</summary>
    public required Vector3 Toward { get; init; }
    public required Vector3 Dark { get; init; }
    public required Vector3 Ember { get; init; }
    public float Glow { get; init; } = 1;
    public uint Seed { get; init; }

    private float Lens(Vector3 p) => Geo.Smooth(0.0f, 0.30f, Noise.Cells(p / (Radius * 0.085f), Seed).Edge);
    public float Relief(Vector3 p) => Lens(p) * Radius * 0.022f;
    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float deep = Geo.Smooth(0.30f, 1.15f, Vector3.Dot(Geo.Unit(p - Middle), Toward) + Noise.Fractal(p / Radius * 1.6f, Seed + 1, 2) * 0.25f), lens = Lens(p);
        var color = Vector3.Lerp(Dark, Ember, deep * (0.35f + 0.65f * lens)) * Geo.Lerp(0.5f, 1, Geo.Smooth(0.05f, 0.5f, open));
        return new(color, 0.13f + (1 - lens) * 0.15f, Geo.Clamp01(deep * deep * lens * 0.60f * Glow));
    }
}

/// <summary>
/// The wing of a wasp: skin like old glass between a few dark veins. The long ones follow the ribs of its <see cref="Fan"/>, short ones
/// close them into cells, and beyond the last cells there is nothing but skin, torn at its edge.
/// </summary>
public sealed class Pane : IFinish
{
    public required Fan Wing { get; init; }
    public required Vector3 Skin { get; init; }
    public required Vector3 Veins { get; init; }
    /// <summary>How much one sees through it between the veins.</summary>
    public float Clear { get; init; } = 0.62f;
    /// <summary>Metres of the thickest vein, at its front edge.</summary>
    public float Thick { get; init; } = 0.016f;
    public float Worn { get; init; } = 0.5f;
    public float Dirt { get; init; } = 0.4f;
    public uint Seed { get; init; }

    /// <summary>Long veins: where each is from the front edge to the back one, how far out it goes, and how thick it is.</summary>
    private static readonly (float At, float Bend, float To, float Thick)[] Long = [(0.015f, 0, 1.0f, 1), (0.16f, 0.05f, 0.94f, 0.75f), (0.36f, 0.06f, 0.88f, 0.55f), (0.58f, 0.03f, 0.84f, 0.50f), (0.82f, -0.02f, 0.76f, 0.45f)];
    /// <summary>Short ones across: between which two long ones, how far out they begin and end.</summary>
    private static readonly (int Between, float From, float To)[] Short = [(0, 0.62f, 0.70f), (0, 0.80f, 0.78f), (1, 0.40f, 0.34f), (1, 0.60f, 0.66f), (1, 0.84f, 0.76f), (2, 0.30f, 0.36f), (2, 0.52f, 0.46f), (2, 0.72f, 0.78f), (3, 0.40f, 0.46f), (3, 0.66f, 0.60f)];

    private float Vein(Vector3 p, out float part, out float at)
    {
        var (turn, far, _) = Wing.Place(p);
        float edge = Wing.Edge(turn), span = Wing.Turns[0] - Wing.Turns[^1];
        part = far / edge;
        at = (Wing.Turns[0] - turn) / span;
        // Veins are never quite straight.
        at += Noise.Value(p * 7, Seed + 1) * 0.014f;
        float most = 0, out_ = part;
        float Where(int i) => Long[i].At + Long[i].Bend * MathF.Sin(out_ * 5.2f);
        for (int i = 0; i < Long.Length; i++)
        {
            float wide = Thick * Long[i].Thick * Geo.Lerp(1, 0.45f, part), off = MathF.Abs(at - Where(i)) * span * far;
            most = MathF.Max(most, Geo.Smooth(wide, wide * 0.45f, off) * Geo.Smooth(Long[i].To + 0.02f, Long[i].To - 0.03f, part));
        }
        foreach (var (i, from, to) in Short)
        {
            float a = Where(i), b = Where(i + 1), u = (at - a) / (b - a);
            if (u is < -0.02f or > 1.02f) continue;
            float wide = Thick * 0.42f, off = MathF.Abs(part - Geo.Lerp(from, to, u)) * edge;
            most = MathF.Max(most, Geo.Smooth(wide, wide * 0.4f, off));
        }
        return most;
    }

    public float Relief(Vector3 p) => Vein(p, out _, out _) * 0.005f + Noise.Fractal(p * 16, Seed + 2, 2) * 0.0022f;

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float vein = Vein(p, out float part, out _), patch = Noise.Fractal(p * 5, Seed + 3, 3), fine = Noise.Fractal(p * 40, Seed + 4, 2);
        float smoke = Geo.Smooth(0.35f, 0, part) * 0.6f + Geo.Smooth(0.95f, 1.0f, part + fine * 0.02f), stain = Dirt * Geo.Smooth(0.10f, 0.42f, Noise.Fractal(p * 8, Seed + 5, 3));
        // Milky where it was creased, brown at its root and along its edge.
        float milk = Worn * Geo.Smooth(0.10f, 0.40f, Noise.Fractal(p * 11, Seed + 6, 3)) * 0.6f;
        var color = Skin * (0.95f + patch * 0.45f + fine * 0.12f);
        color = Vector3.Lerp(color, new Vector3(0.80f, 0.74f, 0.58f), milk * 0.5f);
        color = Vector3.Lerp(color, new Vector3(0.235f, 0.180f, 0.135f), stain * 0.5f);
        color = Vector3.Lerp(color, Veins * 1.7f, Geo.Clamp01(smoke) * 0.6f);
        color = Vector3.Lerp(color, Veins * (1 + fine * 0.3f), vein);
        float solid = Geo.Clamp01(1 - Clear + patch * 0.10f + milk * 0.25f + stain * 0.30f + smoke * 0.30f);
        return new(Vector3.Clamp(color, Vector3.Zero, Vector3.One), Geo.Lerp(0.20f + milk * 0.4f + stain * 0.4f, 0.42f, vein)) { Clear = 1 - Geo.Lerp(solid, 1, vein) };
    }
}

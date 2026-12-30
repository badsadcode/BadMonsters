using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// Shell that has been through fire, over something that still burns: charcoal and rust in chunks, molten where it has cracked,
/// ash on the edges, mud from below.
/// </summary>
public sealed record Cinder : IFinish
{
    /// <summary>The piece from its start to its end.</summary>
    public required Vector3 A { get; init; }
    public required Vector3 B { get; init; }
    /// <summary>The direction in which it is wide, and half that width.</summary>
    public required Vector3 Wide { get; init; }
    public required float Half { get; init; }
    public required Vector3 Shell { get; init; }
    public required Vector3 Rust { get; init; }
    public required Vector3 Joint { get; init; }
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    /// <summary>How large the chunks are, in metres.</summary>
    public float Grain { get; init; } = 0.20f;
    /// <summary>How deep all of it is, 1 for a piece as large as a plate of the back.</summary>
    public float Size { get; init; } = 1;
    /// <summary>How hot it is below, from 0 to 1: at 0 no crack glows, at 1 only islands of crust are left.</summary>
    public Func<Vector3, float> Heat { get; init; } = _ => 0.2f;
    /// <summary>Where it is an open flame, from 0 to 1.</summary>
    public Func<Vector3, float>? Fire { get; init; }
    /// <summary>Where it is soft skin, folded into bands, from 0 to 1.</summary>
    public Func<Vector3, float>? Tender { get; init; }
    /// <summary>The part of its length at either end that is soft and dark.</summary>
    public Vector2 Soft { get; init; }
    public float Glow { get; init; } = 1;
    public float Worn { get; init; } = 0.5f;
    public float Dirt { get; init; } = 0.4f;
    /// <summary>Up to where it walks through mud.</summary>
    public float Mud { get; init; } = 0.6f;
    public uint Seed { get; init; }

    private float Along(Vector3 p) => Vector3.Dot(p - A, B - A) / (B - A).LengthSquared();
    private float Across(Vector3 p) => Vector3.Dot(p - Vector3.Lerp(A, B, Geo.Along(p, A, B)), Wide) / Half;

    private float Softness(Vector3 p, float along)
    {
        float ragged = Noise.Value(p * 18, Seed + 4) * 0.03f, soft = Tender?.Invoke(p) ?? 0;
        if (Soft.X > 0) soft = MathF.Max(soft, Geo.Smooth(Soft.X, Soft.X * 0.6f, along + ragged));
        if (Soft.Y > 0) soft = MathF.Max(soft, Geo.Smooth(1 - Soft.Y, 1 - Soft.Y * 0.6f, along + ragged));
        return soft;
    }

    /// <summary>Line: 1 in the middle of a crack that glows. Halo: around it, where the crust is thin. Dark: a crack that has gone cold. Id: a number for each chunk.</summary>
    private (float Line, float Halo, float Dark, float Id) Crack(Vector3 p)
    {
        float heat = Geo.Clamp01(Heat(p));
        var cell = Noise.Cells(p / Grain + Noise.Vector(p / Grain * 1.7f, Seed + 1) * 0.22f + Noise.Vector(p / Grain * 6, Seed + 2) * 0.05f, Seed + 3);
        // Cracks open in some places and stay shut in others, unless it is hot everywhere.
        float open = heat <= 0 ? 0 : Geo.Smooth(0.50f - heat * 1.5f, 0.75f - heat * 1.5f, Noise.Fractal(p / Grain * 0.45f, Seed + 5, 2));
        float wide = (0.055f + 0.50f * heat * heat) * (0.75f + 0.5f * open);
        return (Geo.Smooth(wide, wide * 0.42f, cell.Edge) * open, Geo.Smooth(wide * 2.6f, wide * 0.9f, cell.Edge) * open, Geo.Smooth(0.075f, 0.02f, cell.Edge) * (1 - open), cell.Id);
    }

    public float Relief(Vector3 p)
    {
        float along = Along(p), soft = Softness(p, along);
        var (line, halo, dark, id) = Crack(p);
        float hard = (id - 0.5f) * 0.007f + Noise.Fractal(p * 16, Seed + 6, 3) * 0.0045f - Geo.Smooth(0.36f, 0.12f, Noise.Cells(p / 0.045f, Seed + 7).Near) * 0.0030f;
        // The rims of a crack curl up, and what glows lies deep.
        hard += halo * (1 - line) * 0.0040f - line * 0.013f - dark * 0.0060f;
        float fold = along * (B - A).Length() / 0.055f + Noise.Value(p * 9, Seed + 8) * 0.5f;
        return Size * Geo.Lerp(hard, MathF.Abs(fold - MathF.Floor(fold) - 0.5f) * 0.012f - 0.006f - line * 0.006f, soft);
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float along = Along(p), across = Across(p), soft = Softness(p, along), patch = Noise.Fractal(p * 3.5f, Seed + 9, 3), fine = Noise.Fractal(p * 42, Seed + 10, 2);
        var (line, halo, dark, id) = Crack(p);
        var color = Shell * (0.80f + id * 0.55f + patch * 0.35f);
        color = Vector3.Lerp(color, Rust, Geo.Clamp01(Geo.Smooth(0.60f, 1.10f, id + patch * 0.9f) * 0.75f + Geo.Smooth(0.1f, 0.5f, Noise.Fractal(p * 9, Seed + 11, 3)) * 0.25f));
        // Ash where it stands out, and along the rim of the piece.
        float high = Geo.Smooth(0.0008f, 0.0050f, relief / Size), rim = MathF.Max(Geo.Smooth(0.80f, 1.0f, MathF.Abs(across)), Geo.Smooth(0.90f, 1.02f, along));
        float ash = Worn * Geo.Clamp01(high * Geo.Smooth(-0.25f, 0.35f, Noise.Fractal(p * 15, Seed + 12, 3)) * 0.9f + rim * Geo.Smooth(-0.15f, 0.35f, Noise.Fractal(p * 19, Seed + 13, 2)) * 0.8f + Geo.Smooth(0.6f, 1, normal.Y) * Geo.Smooth(0.05f, 0.5f, patch) * 0.35f);
        color = Vector3.Lerp(color, new(0.37f, 0.33f, 0.30f), ash * 0.62f);
        color *= (1 + fine * 0.22f) * (1 - dark * 0.65f);
        float rough = 0.62f + ash * 0.28f + fine * 0.08f - Geo.Smooth(0.6f, 0.9f, id) * 0.18f;
        color = Vector3.Lerp(color, Joint * (0.80f + fine * 0.3f + patch * 0.25f), soft);
        rough = Geo.Lerp(rough, 0.55f, soft);
        color *= Geo.Lerp(0.45f, 1, Geo.Smooth(0.05f, 0.7f, open));
        float mud = Geo.Clamp01(Dirt * 1.4f * (Geo.Smooth(Mud, Mud * 0.1f, p.Y + patch * 0.22f) + Geo.Smooth(0.05f, 0.5f, Noise.Fractal(p * 7, Seed + 14, 3)) * 0.35f)) * (1 - halo);
        color = Vector3.Lerp(color, new Vector3(0.215f, 0.165f, 0.125f) * (1 + fine * 0.3f + patch * 0.2f), mud * 0.85f);
        rough = Geo.Lerp(rough, 0.92f, mud);
        float fire = Fire?.Invoke(p) ?? 0;
        // Slow swirls: brightest where it is deepest.
        float swirl = 0.80f + 0.45f * Noise.Fractal(p / Grain * 2.2f + Noise.Vector(p / Grain, Seed + 15), Seed + 16, 2);
        float glow = Geo.Clamp01(MathF.Max(line * swirl, fire * (0.85f + 0.3f * patch)));
        color = Vector3.Lerp(color, Light * 0.30f, Geo.Clamp01(halo * 0.65f));
        color = Vector3.Lerp(color, Vector3.Lerp(Light, Hot, Geo.Smooth(0.78f, 1.0f, glow)), Geo.Smooth(0.05f, 0.55f, glow));
        return new(color, Math.Clamp(Geo.Lerp(rough, 0.4f, line), 0.12f, 1), Geo.Clamp01(MathF.Max(glow, halo * 0.13f) * Glow));
    }
}

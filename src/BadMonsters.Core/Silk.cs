using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// Layers of pale silk, wound around somebody. It is not really transparent, which would cost a game far more than it is worth: each
/// point looks into the pod and is darker the closer behind it something lies. Light from below makes that an outline.
/// </summary>
public sealed record Silk : IFinish
{
    /// <summary>The shape of who is in it.</summary>
    public required Func<Vector3, float> Inside { get; init; }
    public required Vector3 Thread { get; init; }
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    public required float Tall { get; init; }
    /// <summary>The middle of the visor, which looks to +Z, and half its width and height.</summary>
    public required Vector3 Visor { get; init; }
    public required Vector2 VisorSize { get; init; }
    /// <summary>How thin the silk is in front of it, from 0 to 1.</summary>
    public float Clear { get; init; } = 0.5f;
    /// <summary>How high the glow of the young has climbed.</summary>
    public required float Climb { get; init; }
    public float Glow { get; init; } = 1;
    public float Loose { get; init; } = 0.5f;
    public float Wet { get; init; } = 0.4f;
    public float Dirt { get; init; } = 0.5f;
    public uint Seed { get; init; }

    /// <summary>The light of a trooper's suit. Nothing alive in the hive has it.</summary>
    private static readonly Vector3 Cyan = Geo.Rgb(0x35DDFF), Pale = Geo.Rgb(0xB8F6FF);

    /// <summary>Fine threads and the edges of the bands they lie in, from 0 to 1 each. Both run around the pod, some steeply.</summary>
    private (float Line, float Band) Wound(Vector3 p)
    {
        float turn = MathF.Atan2(p.X, p.Z) / MathF.Tau, wild = Noise.Fractal(p * 3.5f, Seed + 1, 2);
        // A whole number of threads per turn, so that they meet behind.
        float One(float up, float round, float bend) { float v = p.Y * up + turn * round + wild * bend; return MathF.Abs(v - MathF.Round(v)) * 2; }
        // Bands, one over the other, each with fine threads that run its own way, and a few loose cords over all of it.
        float a = p.Y * 4.6f + turn * 3 + wild * 0.8f, b = p.Y * 3.4f - turn * 4 + Noise.Value(p * 2.7f, Seed + 2) * 0.8f, inA = a - MathF.Floor(a), inB = b - MathF.Floor(b);
        bool over = inA > 0.42f;
        float fine = over ? One(46, 21, 7.0f) : One(36, -26, 8.0f), cord = MathF.Min(One(5, 6, 1.8f) / 0.10f, MathF.Min(One(4, -7, 2.2f) / 0.09f, One(9, 2, 1.6f) / 0.13f));
        return (MathF.Max(Geo.Smooth(0.70f, 0.15f, fine) * 0.42f, Geo.Smooth(1, 0.35f, cord)), over ? 0.45f + 0.55f * inA : 0.45f * inB);
    }

    public float Relief(Vector3 p)
    {
        var (line, band) = Wound(p);
        return line * (0.0016f + 0.0030f * Loose) + (band - 0.5f) * 0.0085f + Noise.Fractal(p * 9, Seed + 3, 2) * 0.0035f;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        var (line, band) = Wound(p);
        float patch = Noise.Fractal(p * 4, Seed + 4, 3), fine = Noise.Fractal(p * 48, Seed + 5, 2), body = 0;
        // Straight in, but not along a surface that looks up or down.
        var into = -Geo.Unit(normal with { Y = normal.Y * 0.3f });
        for (int i = 0; i < 20; i++)
        {
            float deep = 0.008f + i * 0.009f;
            body = MathF.Max(body, Geo.Smooth(0.012f, -0.012f, Inside(p + into * deep)) * MathF.Exp(-deep * 4.6f));
        }
        body *= 1 - 0.22f * line;
        var color = Thread * (0.90f + 0.16f * line + 0.13f * (band - 0.5f) + patch * 0.16f + fine * 0.05f);
        color = Vector3.Lerp(color, new Vector3(0.150f, 0.105f, 0.095f), body * 0.90f);
        color *= Geo.Lerp(0.55f, 1, Geo.Smooth(0.05f, 0.7f, open));
        float rough = 0.74f - 0.42f * Wet * Geo.Smooth(-0.2f, 0.4f, patch) - line * 0.08f;
        float mud = Geo.Clamp01(Dirt * 1.3f * Geo.Smooth(0.26f, 0.02f, p.Y + patch * 0.10f));
        color = Vector3.Lerp(color, new Vector3(0.235f, 0.180f, 0.135f) * (1 + fine * 0.3f), mud * 0.75f);
        rough = Geo.Lerp(rough, 0.9f, mud);

        // Amber from below, held back by whoever stands in it.
        float up = p.Y + Noise.Fractal(p * 5, Seed + 6, 2) * 0.10f, vein = Geo.Smooth(0.13f, 0.03f, Noise.Cells(p * new Vector3(8, 4, 8) + Noise.Vector(p * 7, Seed + 7) * 0.3f, Seed + 8).Edge) * Geo.Smooth(Climb * 1.25f, Climb * 0.6f, up);
        float amber = Geo.Clamp01(0.10f + 0.70f * MathF.Pow(Geo.Smooth(Climb * 1.25f, 0, up), 1.4f) + 0.20f * vein) * (1 - body * 0.92f) * (0.72f + 0.28f * line) * (1 - mud * 0.55f);
        color = Vector3.Lerp(color, Vector3.Lerp(Light * new Vector3(0.94f, 0.74f, 0.55f), Hot, Geo.Smooth(0.60f, 0.95f, amber)), Geo.Smooth(0.10f, 0.75f, amber) * 0.85f);

        float front = Geo.Smooth(-0.02f, 0.05f, p.Z - Visor.Z * 0.45f);
        Vector2 off = new((p.X - Visor.X) / VisorSize.X, (p.Y - Visor.Y - 0.22f * (p.X - Visor.X) * (p.X - Visor.X) / VisorSize.X) / VisorSize.Y);
        // Straight sides and round corners, not an eye.
        float away = MathF.Pow(MathF.Pow(MathF.Abs(off.X), 3.2f) + MathF.Pow(MathF.Abs(off.Y), 3.2f), 1 / 3.2f);
        float core = Geo.Smooth(1.18f, 0.82f, away) * front, halo = MathF.Exp(-MathF.Max(0, off.Length() - 0.8f) * 1.15f) * front * 0.42f;
        float cyan = Geo.Clamp01(core * (0.62f + 0.38f * Clear) * (1 - line * (0.42f - 0.25f * Clear)) + halo * (1 - core));
        color = Vector3.Lerp(color, Vector3.Lerp(Cyan * 0.92f, Pale, core * 0.55f), Geo.Smooth(0.03f, 0.55f, cyan));
        return new(color, Math.Clamp(rough, 0.12f, 1), Geo.Clamp01(MathF.Max(amber * 0.80f, cyan) * Glow));
    }
}

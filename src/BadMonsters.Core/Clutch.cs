using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// Skin stretched so far that one sees the eggs behind it. Nothing is transparent: every point looks straight in and paints the first
/// egg it meets, dimmer the deeper it lies. The eggs lie in a grid that has been shaken, so they need no list and never overlap much.
/// </summary>
public sealed class Clutch : IFinish
{
    /// <summary>How far apart the eggs are, in metres of the sculpture.</summary>
    public required float Egg { get; init; }
    public required Vector3 Skin { get; init; }
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    /// <summary>Where it can be looked through, from 0 to 1.</summary>
    public required Func<Vector3, float> Clear { get; init; }
    /// <summary>The line from its front to its end. Folds run around it.</summary>
    public required Vector3 A { get; init; }
    public required Vector3 B { get; init; }
    public float Glow { get; init; } = 1;
    public float Dirt { get; init; } = 0.4f;
    public uint Seed { get; init; }

    private float Hash(int x, int y, int z, uint n) => Noise.Value(new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) * 7.31f, Seed + n);

    /// <summary>The first egg behind a point: how far from its middle the look passes, in radii, how deep it lies, in eggs, and where its young is.</summary>
    private (float Off, float Deep, float Young) Look(Vector3 p, Vector3 into)
    {
        Vector3 at = p / Egg, ahead = at + into * 0.75f;
        int cx = (int)MathF.Floor(ahead.X), cy = (int)MathF.Floor(ahead.Y), cz = (int)MathF.Floor(ahead.Z);
        (float Off, float Deep, float Young) best = (9, 9, 9);
        for (int x = cx - 1; x <= cx + 1; x++) for (int y = cy - 1; y <= cy + 1; y++) for (int z = cz - 1; z <= cz + 1; z++)
        {
            var middle = new Vector3(x + 0.5f + Hash(x, y, z, 1) * 0.26f, y + 0.5f + Hash(x, y, z, 2) * 0.26f, z + 0.5f + Hash(x, y, z, 3) * 0.26f);
            float r = 0.44f + 0.07f * Hash(x, y, z, 4), deep = Vector3.Dot(middle - at, into);
            if (deep < -0.10f || deep > 1.9f) continue;
            var past = at + into * deep - middle;
            float off = past.Length() / r, front = MathF.Max(0, deep - r * MathF.Sqrt(MathF.Max(0, 1 - off * off)));
            if (off > 1.12f || front + off * 0.15f > best.Deep + best.Off * 0.15f) continue;
            // Curled up a little beside the middle.
            var curl = new Vector3(Hash(x, y, z, 5), Hash(x, y, z, 6), Hash(x, y, z, 7)) * 0.22f;
            best = (off, front, (past + curl - into * Vector3.Dot(curl, into)).Length() / r);
        }
        return best;
    }

    private float Along(Vector3 p) => Vector3.Dot(p - A, Geo.Unit(B - A)) / Egg;
    private float Vein(Vector3 p) => Geo.Smooth(0.10f, 0.02f, Noise.Cells(p / Egg * 0.85f + Noise.Vector(p / Egg * 1.7f, Seed + 20) * 0.35f, Seed + 21).Edge);
    private float Fold(Vector3 p) { float v = Along(p) * 1.15f + Noise.Value(p / Egg * 0.8f, Seed + 22) * 0.4f; return Geo.Smooth(0.14f, 0.02f, MathF.Abs(v - MathF.Round(v))); }

    public float Relief(Vector3 p)
    {
        float clear = Clear(p);
        // Those that lie right behind the skin push it out.
        var (off, deep, _) = clear > 0.05f ? Look(p, Geo.Unit(((A + B) / 2 - p) with { Z = 0 })) : (9, 9, 9);
        float bump = off < 1 ? MathF.Sqrt(1 - off * off) * Geo.Smooth(0.7f, 0, deep) : 0;
        return (bump * 0.075f * clear + Vein(p) * 0.020f - Fold(p) * 0.055f + Noise.Fractal(p / Egg * 2.5f, Seed + 23, 3) * 0.022f) * Egg;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float clear = Clear(p), patch = Noise.Fractal(p / Egg * 0.8f, Seed + 24, 3), fine = Noise.Fractal(p / Egg * 12, Seed + 25, 2), vein = Vein(p), fold = Fold(p), dark = Geo.Lerp(0.55f, 1, Geo.Smooth(0.05f, 0.7f, open));
        var color = Skin * (1 + patch * 0.45f + fine * 0.12f) * (1 - fold * 0.45f) * dark;
        var (off, deep, young) = Look(p, -Geo.Unit(normal));
        float egg = Geo.Smooth(1.08f, 0.90f, off), near = MathF.Exp(-deep * 1.25f);
        // Brightest in the middle, a darker shell, and in some a small shadow.
        float light = egg * near * (0.45f + 0.55f * Geo.Smooth(1, 0.25f, off)) * (1 - 0.62f * Geo.Smooth(0.46f, 0.30f, young));
        light = (light + 0.13f * (1 - egg)) * clear * (1 - vein * 0.60f) * (1 - fold * 0.75f) * (1 + patch * 0.35f);
        color = Vector3.Lerp(color, Skin * 0.45f, egg * (1 - near) * clear * 0.6f + vein * 0.35f);
        color = Vector3.Lerp(color, Vector3.Lerp(Light * new Vector3(0.92f, 0.70f, 0.50f), Hot, Geo.Smooth(0.55f, 0.95f, light)), Geo.Smooth(0.03f, 0.55f, light));
        float mud = Geo.Clamp01(Dirt * 1.5f * Geo.Smooth(-0.30f, -0.95f, normal.Y + patch * 0.3f));
        color = Vector3.Lerp(color, new Vector3(0.235f, 0.180f, 0.135f) * (1 + fine * 0.3f), mud * 0.8f);
        return new(color, Math.Clamp(0.22f + mud * 0.6f + fold * 0.2f + patch * 0.10f, 0.1f, 1), Geo.Clamp01(light * (1 - mud * 0.7f) * Glow));
    }
}

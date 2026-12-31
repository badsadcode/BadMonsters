using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// The hard shell of an insect: ridges or belts, pits, scratches, chalky where it is worn, a faint oily blue at its rim, soft and
/// dark where two pieces meet, mud from below.
/// </summary>
public sealed class Carapace : IFinish
{
    /// <summary>The piece from its start to its end.</summary>
    public required Vector3 A { get; init; }
    public required Vector3 B { get; init; }
    /// <summary>The direction in which it is wide, and half that width.</summary>
    public required Vector3 Wide { get; init; }
    public required float Half { get; init; }
    public required Vector3 Shell { get; init; }
    public required Vector3 Plate { get; init; }
    public required Vector3 Joint { get; init; }
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    /// <summary>Ridges along it, counted over its width.</summary>
    public float Ridges { get; init; }
    /// <summary>Belts across it.</summary>
    public float Belts { get; init; }
    /// <summary>How deep all of that is, 1 for a piece as large as a wing case.</summary>
    public float Size { get; init; } = 1;
    /// <summary>The part of its length at either end that is soft and dark.</summary>
    public Vector2 Soft { get; init; }
    /// <summary>Where else it is soft, from 0 to 1.</summary>
    public Func<Vector3, float>? Tender { get; init; }
    /// <summary>Where light comes through, from 0 to 1.</summary>
    public Func<Vector3, float>? Lit { get; init; }
    /// <summary>Where acid has eaten the colour out of it, from 0 to 1.</summary>
    public Func<Vector3, float>? Bleached { get; init; }
    public float Glow { get; init; } = 1;
    public float Worn { get; init; } = 0.5f;
    public float Dirt { get; init; } = 0.4f;
    /// <summary>Up to where it walks through mud.</summary>
    public float Mud { get; init; } = 0.6f;
    public uint Seed { get; init; }

    /// <summary>The same shell with other features.</summary>
    /// <summary>Off for a shell that brings its own, larger damage.</summary>
    private bool _scratched = true;
    public Carapace Unscratched() { _scratched = false; return this; }

    public Carapace With(float ridges = 0, float belts = 0, float size = 1, Vector2 soft = default, Func<Vector3, float>? tender = null, Func<Vector3, float>? lit = null, Func<Vector3, float>? bleached = null) => new()
    {
        A = A, B = B, Wide = Wide, Half = Half, Shell = Shell, Plate = Plate, Joint = Joint, Light = Light, Hot = Hot, Glow = Glow, Worn = Worn, Dirt = Dirt, Mud = Mud, Seed = Seed,
        Ridges = ridges, Belts = belts, Size = size, Soft = soft, Tender = tender, Lit = lit, Bleached = bleached,
    };

    private (float Along, float Across) Place(Vector3 p) => (Vector3.Dot(p - A, B - A) / (B - A).LengthSquared(), Vector3.Dot(p - Vector3.Lerp(A, B, Geo.Along(p, A, B)), Wide) / Half);

    private float Softness(Vector3 p, float along)
    {
        float ragged = Noise.Value(p * 26, Seed + 4) * 0.03f, soft = Tender?.Invoke(p) ?? 0;
        if (Soft.X > 0) soft = MathF.Max(soft, Geo.Smooth(Soft.X, Soft.X * 0.6f, along + ragged));
        if (Soft.Y > 0) soft = MathF.Max(soft, Geo.Smooth(1 - Soft.Y, 1 - Soft.Y * 0.6f, along + ragged));
        return soft;
    }

    /// <summary>1 on top of a ridge or at the free edge of a belt.</summary>
    private float Crest(Vector3 p, float along, float across)
    {
        float high = 0;
        if (Ridges > 0) { float at = across * Ridges * 0.5f + Noise.Value(p * 3, Seed + 1) * 0.12f; high = Geo.Smooth(0.45f, 1, MathF.Abs(at - MathF.Floor(at) - 0.5f) * 2) * Geo.Smooth(1.02f, 0.9f, along); }
        if (Belts > 0) { float at = along * Belts + Noise.Value(p * 5, Seed + 2) * 0.10f, f = at - MathF.Floor(at); high = MathF.Max(high, Geo.Smooth(0, 0.85f, f) * Geo.Smooth(1, 0.93f, f)); }
        return high;
    }

    /// <summary>Thin scratches, 1 in the middle of one.</summary>
    private float Scratch(Vector3 p)
    {
        if (!_scratched) return 0;
        var way = Geo.Unit(B - A + Wide * (B - A).Length() * 0.35f);
        var q = p - way * (Vector3.Dot(p, way) * 0.93f) + Noise.Vector(p * 4, Seed + 20) * 0.015f;
        return Geo.Smooth(0.05f, 0, MathF.Abs(Noise.Value(q * 42, Seed + 21))) * Geo.Smooth(0.25f, 0.55f, Noise.Value(p * 6, Seed + 22));
    }

    public float Relief(Vector3 p)
    {
        var (along, across) = Place(p);
        float soft = Softness(p, along), pit = Noise.Cells(p / (0.030f * (0.5f + 0.5f * Size)), Seed + 5).Near;
        float hard = Crest(p, along, across) * 0.0075f * Size - Geo.Smooth(0.42f, 0.15f, pit) * 0.0016f * Size - Scratch(p) * 0.0010f + Noise.Fractal(p * 14, Seed + 6, 2) * 0.0016f * Size;
        // Pieces broken out of the crests.
        hard -= Geo.Smooth(0.34f, 0.46f, Noise.Fractal(p * 11, Seed + 7, 2)) * 0.0045f * Size * Worn;
        // Soft skin is folded across its length.
        float fold = along * (B - A).Length() / 0.016f + Noise.Value(p * 20, Seed + 8) * 0.5f;
        return Geo.Lerp(hard, MathF.Abs(fold - MathF.Floor(fold) - 0.5f) * 0.0024f * Size - 0.005f * Size, soft);
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        var (along, across) = Place(p);
        float soft = Softness(p, along), crest = Crest(p, along, across), patch = Noise.Fractal(p * 5, Seed + 9, 3), fine = Noise.Fractal(p * 45, Seed + 10, 2);
        var color = Vector3.Lerp(Shell * 0.42f, Shell * 0.90f, Geo.Smooth(-0.45f, 0.45f, patch));
        color = Vector3.Lerp(color, Plate, Geo.Clamp01(crest * 0.26f + Geo.Smooth(0.35f, 1, normal.Y) * 0.10f + patch * 0.15f));
        // Oil on water, only at the rim.
        float rim = MathF.Max(Geo.Smooth(0.68f, 0.98f, MathF.Abs(across)), MathF.Max(Geo.Smooth(0.84f, 1, along), Geo.Smooth(0.12f, 0, along) * 0.6f));
        color = Vector3.Lerp(color, Vector3.Lerp(new(0.10f, 0.24f, 0.52f), new(0.24f, 0.16f, 0.46f), Geo.Smooth(-0.3f, 0.3f, Noise.Value(p * 13, Seed + 11))), rim * 0.20f * Size);
        // Chalk where it rubs, and in the scratches.
        float chalk = Worn * Geo.Clamp01(Geo.Smooth(0.55f, 1, crest) * Geo.Smooth(-0.60f, 0.25f, Noise.Fractal(p * 17, Seed + 12, 3)) * 1.35f + rim * Geo.Smooth(0.05f, 0.45f, Noise.Fractal(p * 21, Seed + 13, 2)) * 0.7f + Scratch(p) * 0.75f);
        color = Vector3.Lerp(color, new(0.56f, 0.54f, 0.44f), chalk * 0.75f);
        color *= 1 + fine * 0.16f;
        color *= Geo.Lerp(0.55f, 1, Geo.Smooth(-0.006f, 0.0005f, relief / Size));
        float rough = 0.36f + chalk * 0.38f + patch * 0.08f + fine * 0.05f;
        color = Vector3.Lerp(color, Joint * (1 + fine * 0.3f + patch * 0.25f), soft);
        rough = Geo.Lerp(rough, 0.68f, soft);
        color *= Geo.Lerp(0.45f, 1, Geo.Smooth(0.05f, 0.7f, open));
        if (Bleached is not null)
        {
            // Spots with a sharp, burnt edge, bone inside.
            float eaten = Bleached(p) + Noise.Fractal(p * 16, Seed + 15, 3) * 0.55f, inside = Geo.Smooth(0.46f, 0.60f, eaten), edge = Geo.Smooth(0.36f, 0.47f, eaten) * (1 - inside);
            color = Vector3.Lerp(color * (1 - edge * 0.55f), new Vector3(0.66f, 0.65f, 0.50f) * (1 + fine * 0.2f + patch * 0.15f), inside * 0.80f);
            rough = Geo.Lerp(rough, 0.80f, inside);
        }
        // Mud splashes up from the ground and stays in the hollows.
        float mud = Geo.Clamp01(Dirt * 1.5f * (Geo.Smooth(Mud, Mud * 0.1f, p.Y + patch * 0.22f) + Geo.Smooth(-0.05f, 0.45f, Noise.Fractal(p * 7, Seed + 14, 3)) * 0.55f * (1 - crest * 0.8f)));
        color = Vector3.Lerp(color, new Vector3(0.235f, 0.180f, 0.135f) * (1 + fine * 0.3f + patch * 0.2f), mud * 0.85f);
        rough = Geo.Lerp(rough, 0.92f, mud);
        float glow = Geo.Clamp01((Lit?.Invoke(p) ?? 0) * (0.80f + patch * 0.4f) * Glow);
        color = Vector3.Lerp(color, Vector3.Lerp(Light, Hot, Geo.Smooth(0.7f, 1, glow)), Geo.Smooth(0, 0.6f, glow));
        return new(color, Math.Clamp(rough, 0.12f, 1), glow);
    }
}

/// <summary>A lamp like a paper lantern: skin so thin that the light comes through, held by veins, brightest in the middle.</summary>
public sealed class Lantern : IFinish
{
    public required Vector3 Middle { get; init; }
    /// <summary>From its middle to where it hangs, as long as half of it.</summary>
    public required Vector3 Axis { get; init; }
    public required float Radius { get; init; }
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    public required Vector3 Joint { get; init; }
    public float Glow { get; init; } = 1;
    /// <summary>How much of something pink floats in its middle, from 0 to 1: it has eaten.</summary>
    public float Pink { get; init; }
    public uint Seed { get; init; }

    /// <summary>Main veins run from end to end, small ones make a net between them.</summary>
    private float Vein(Vector3 p)
    {
        Vector3 way = Geo.Unit(Axis), off = p - Middle, side = Geo.Across(MathF.Abs(way.X) < 0.8f ? Vector3.UnitX : Vector3.UnitZ, way);
        float turn = MathF.Atan2(Vector3.Dot(off, Vector3.Cross(way, side)), Vector3.Dot(off, side)) / MathF.Tau * 7 + Noise.Value(p / Radius * 2.2f, Seed) * 0.22f;
        float main = Geo.Smooth(0.13f, 0.03f, MathF.Abs(turn - MathF.Round(turn))), net = Noise.Cells((p + Noise.Vector(p / Radius * 3, Seed + 1) * Radius * 0.08f) / (Radius * 0.42f), Seed + 2).Edge;
        return MathF.Max(main, Geo.Smooth(0.13f, 0.02f, net) * 0.62f);
    }

    /// <summary>Clumps of what it has eaten. <paramref name="p"/> in radii.</summary>
    internal static float Meal(Vector3 p, uint seed) => Geo.Smooth(-0.22f, 0.22f, Noise.Fractal(p * 1.5f + Noise.Vector(p * 1.3f, seed + 1) * 0.4f, seed, 3) - 0.06f);
    /// <summary>From dark red at its rim to pink that shines.</summary>
    internal static Vector3 Meat(float heart) => Vector3.Lerp(new(0.62f, 0.07f, 0.11f), new(0.95f, 0.38f, 0.42f), Geo.Smooth(0.35f, 0.9f, heart));

    public float Relief(Vector3 p) => (Vein(p) * 0.045f + Noise.Value(p / Radius * 5, Seed + 3) * 0.02f) * Radius;

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float end = Vector3.Dot(p - Middle, Axis) / Axis.LengthSquared(), vein = Vein(p), patch = Noise.Fractal(p / Radius * 2.5f, Seed + 4, 2);
        float middle = Geo.Smooth(1.0f, 0.15f, MathF.Abs(end + 0.12f) + patch * 0.15f), root = Geo.Smooth(0.78f, 0.98f, end);
        float glow = (0.34f + 0.60f * middle) * (1 - vein * 0.52f) * (1 - root);
        var skin = Vector3.Lerp(Light * new Vector3(0.62f, 0.50f, 0.42f), Vector3.Lerp(Light * new Vector3(0.94f, 0.84f, 0.75f), Hot, Geo.Smooth(0.78f, 1, glow)), Geo.Smooth(0.15f, 0.62f, glow));
        skin = Vector3.Lerp(skin, Light * new Vector3(0.62f, 0.42f, 0.35f), vein * 0.55f);
        if (Pink > 0)
        {
            float heart = Pink * Meal(p / Radius, Seed + 5) * Geo.Smooth(0.10f, 0.75f, middle);
            (skin, glow) = (Vector3.Lerp(skin, Meat(heart), Geo.Smooth(0.12f, 0.42f, heart)), glow * (1 + 0.12f * Pink));
        }
        return new(Vector3.Lerp(skin, Joint, root), 0.34f + vein * 0.12f, Geo.Clamp01(glow * Glow));
    }
}

/// <summary>Glowing acid that has only a skin of its own tension around it: bright, wet, with bubbles that rise in it.</summary>
public sealed class Acid : IFinish
{
    public required Vector3 Middle { get; init; }
    public required float Radius { get; init; }
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    public float Glow { get; init; } = 1;
    /// <summary>See <see cref="Lantern.Pink"/>.</summary>
    public float Pink { get; init; }
    public uint Seed { get; init; }

    private float Bubble(Vector3 p) => Noise.Cells(p / (Radius * 0.36f), Seed).Near;

    public float Relief(Vector3 p) => (Geo.Smooth(0.34f, 0.10f, Bubble(p)) * 0.045f + Noise.Value(p / Radius * 2.5f, Seed + 1) * 0.03f) * Radius;

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float bubble = Bubble(p), rim = Geo.Smooth(0.44f, 0.36f, bubble) * Geo.Smooth(0.26f, 0.34f, bubble), inside = Geo.Smooth(0.28f, 0.10f, bubble);
        float swirl = Noise.Fractal((p + Noise.Vector(p / Radius * 1.6f, Seed + 2) * Radius * 0.45f) / Radius * 2.2f, Seed + 3, 3);
        float glow = Geo.Clamp01(0.66f + swirl * 0.55f + inside * 0.28f - rim * 0.32f);
        var color = Vector3.Lerp(Light * new Vector3(0.42f, 0.62f, 0.50f), Vector3.Lerp(Light, Hot, Geo.Smooth(0.72f, 1, glow)), Geo.Smooth(0.25f, 0.70f, glow));
        if (Pink > 0) { float heart = Pink * Lantern.Meal((p - Middle) / Radius * 1.2f, Seed + 5) * (1 - inside * 0.6f); color = Vector3.Lerp(color, Lantern.Meat(heart), Geo.Smooth(0.12f, 0.42f, heart)); }
        return new(color, 0.10f + rim * 0.08f, Geo.Clamp01(glow * Glow));
    }
}

using System.Numerics;

namespace BadMonsters.Core;

/// <summary>Two rows of suckers along one stretch of a tentacle.</summary>
/// <param name="Under">The side they are on.</param>
public readonly record struct Suckers(Vector3 A, Vector3 B, Vector3 Under, float RadiusA, float RadiusB);

/// <summary>
/// Skin from somewhere else: strands of flesh under a wet film, markings like those of a deep-sea animal, a shell that grew in
/// layers, and light that comes from inside.
/// </summary>
public sealed class Slick : IFinish
{
    public required Palette Palette { get; init; }
    public required Vector3 Shell { get; init; }
    public required Vector3 ShellEdge { get; init; }
    /// <summary>The colour of the light, and its colour where it is brightest.</summary>
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    public required IReadOnlyList<Mark> Marks { get; init; }
    public required IReadOnlyList<(Vector3 A, Vector3 B, float Radius)> Grain { get; init; }
    public required Func<Vector3, float> Inside { get; init; }
    public required Func<Vector3, float> Throat { get; init; }
    public required Func<Vector3, float> Armour { get; init; }
    /// <summary>The rows of the shell and the scales in a row, counted.</summary>
    public required Func<Vector3, Vector2> Growth { get; init; }
    /// <summary>Where the shell lies in belts instead of scales.</summary>
    public Func<Vector3, bool>? Belts { get; init; }
    public IReadOnlyList<Suckers> Suckers { get; init; } = [];
    public uint Seed { get; init; }
    public float Glow { get; init; } = 1;
    public float Rough { get; init; } = 1;
    public float Pattern { get; init; } = 1;
    /// <summary>Dark spots with a light middle instead of winding bands.</summary>
    public bool Spotted { get; init; }
    /// <summary>Markings per metre.</summary>
    public float Stripes { get; init; } = 3;
    public float Wet { get; init; } = 0.5f;
    public float Dirt { get; init; } = 0.4f;

    private float Most(MarkKind kind, Vector3 p)
    {
        float most = 0;
        foreach (var m in Marks) if (m.Kind == kind) most = MathF.Max(most, m.At(p));
        return most;
    }

    private float Hard(Vector3 p) => Geo.Clamp01(MathF.Max(Armour(p), Most(MarkKind.Plate, p) * 0.9f));

    /// <summary>Noise drawn out along the limb it lies on.</summary>
    private float Strands(Vector3 p)
    {
        float sum = 0, all = 0;
        foreach (var (a, b, radius) in Grain)
        {
            float near = 1 - Geo.Smooth(0.9f, 1.7f, Geo.ToSegment(p, a, b) / radius);
            if (near <= 0) continue;
            var way = Geo.Unit(b - a);
            var q = p + Noise.Vector(p * 4, Seed + 51) * 0.05f;
            q -= way * (Vector3.Dot(q, way) * 0.86f);
            float ridge = 1 - MathF.Abs(Noise.Fractal(q * 17, Seed + 52, 2)) * 2.4f;
            sum += ridge * near * near;
            all += near * near;
        }
        return all > 0 ? sum / all * MathF.Min(1, all * 1.5f) : 0;
    }

    /// <summary>
    /// The scale that is on top at a point: how high it is, where on it the point lies (0 at the root, 1 at the free edge; -1 to 1
    /// across), and a number that differs from scale to scale. Each scale runs out to nothing at its borders and the higher one
    /// counts, so the shell has no jumps, which would show as specks.
    /// </summary>
    private (float High, float Along, float Across, float Id) Scale(Vector3 p)
    {
        float most = Armour(p);
        var at = Growth(p);
        // On a limb the plates are bands that reach from one side to the other.
        bool bands = Belts?.Invoke(p) ?? false;
        foreach (var m in Marks) if (m.Kind == MarkKind.Plate && m.At(p) is var here && here > most) (most, at, bands) = (here, new(Vector3.Dot(p - m.A, Geo.Unit(m.B - m.A)) / 0.13f, 0), true);
        var q = Noise.Vector(p * 3.2f, Seed + 61) * 0.16f;
        float u = at.X + q.X, v = at.Y + q.Y, row = MathF.Floor(u);
        (float High, float Along, float Across, float Id) top = (0, 0, 0, 0.5f);
        // A scale of the row before may reach over this one.
        for (float r = row - 1; r <= row; r++)
        {
            float w = bands ? 0.5f : v + 0.5f * MathF.Abs(r % 2), across = (w - MathF.Floor(w) - 0.5f) * 2, along = (u - r) / (1 + 0.75f * (1 - across * across));
            if (along >= 1) continue;
            float id = Noise.Value(new(r * 7.31f + 0.5f, MathF.Floor(w) * 3.17f + 0.4f, 0.7f), Seed + 60) * 0.5f + 0.5f, line = along * 6 + Noise.Value(p * 9, Seed + 62) * 0.4f;
            float rib = MathF.Abs(Noise.Value(new(across * 7, id * 40, along * 1.5f), Seed + 63)), wave = 1 - MathF.Abs(line - MathF.Floor(line) - 0.5f) * 2;
            float high = Geo.Smooth(1, 0.90f, along) * Geo.Smooth(1, 0.82f, MathF.Abs(across)) * (0.004f + MathF.Pow(along, 0.7f) * 0.022f + (1 - across * across) * 0.006f * along + id * 0.004f * along + rib * 0.003f + wave * 0.0016f);
            if (high > top.High) top = (high, along, across, id);
        }
        return top;
    }

    /// <summary>How far from the middle of a sucker a point is, 1 at its rim, and how large the sucker is.</summary>
    private (float Far, float Size) Sucker(Vector3 p)
    {
        (float Far, float Size) best = (9, 0);
        foreach (var s in Suckers)
        {
            Vector3 way = s.B - s.A;
            float length = way.Length(), t = Vector3.Dot(p - s.A, way) / (length * length);
            if (t is < 0 or > 1) continue;
            float r = Geo.Lerp(s.RadiusA, s.RadiusB, t);
            var off = p - s.A - way * t;
            if (off.LengthSquared() > r * r * 2.2f || Vector3.Dot(off, s.Under) <= 0) continue;
            float turn = MathF.Atan2(Vector3.Dot(off, Vector3.Cross(way / length, s.Under)), Vector3.Dot(off, s.Under));
            // As many as fit into this stretch, the two rows half a step apart.
            float count = MathF.Max(1, MathF.Round(length / ((s.RadiusA + s.RadiusB) * 0.5f * 0.95f))), u = t * count + (turn > 0 ? 0.5f : 0);
            float along = (u - MathF.Floor(u) - 0.5f) * length / count, across = (MathF.Abs(turn) - 0.52f) * r, size = r * 0.40f;
            float far = MathF.Sqrt(along * along + across * across) / size;
            if (far < best.Far) best = (far, size);
        }
        return best;
    }

    private float Layers(Vector3 p) => Scale(p).High + Noise.Fractal(p * 34, Seed + 64, 2) * 0.0012f;

    /// <summary>A net of veins that carries light: 1 in the middle of a vein.</summary>
    private float Net(Vector3 p)
    {
        var q = p + Noise.Vector(p * 6, Seed + 81) * 0.05f;
        var c = Noise.Cells(q / 0.15f, Seed + 80);
        var d = Noise.Cells(q / 0.055f, Seed + 82);
        return MathF.Max(Geo.Smooth(0.16f, 0.02f, c.Edge), Geo.Smooth(0.14f, 0.0f, d.Edge) * 0.45f);
    }

    public float Relief(Vector3 p)
    {
        float inside = Inside(p), tender = MathF.Max(Most(MarkKind.Tender, p), inside), firm = 1 - tender * 0.8f, hard = Hard(p);
        float soft = Noise.Fractal(p * 6, Seed, 3) * 0.006f * firm + Strands(p) * 0.0042f * Rough * firm;
        // Pores and small blisters.
        var pore = Noise.Cells((p + Noise.Vector(p * 9, Seed + 5) * 0.02f) / 0.026f, Seed + 6);
        soft += (Geo.Smooth(0.5f, 0.1f, pore.Near) * (pore.Id > 0.6f ? 1 : 0.3f) - 0.3f) * 0.0020f * Rough * firm;
        float vein = Most(MarkKind.Vein, p);
        if (vein > 0.01f) soft += Geo.Smooth(0.12f, 0, MathF.Abs(Noise.Value(p * 5 + Noise.Vector(p * 7, Seed + 12) * 0.4f, Seed + 11))) * Geo.Smooth(0.0f, 0.35f, Noise.Value(p * 2.7f, Seed + 13)) * 0.006f * vein;
        float glimmer = Most(MarkKind.Glimmer, p);
        if (glimmer > 0.01f) soft += Net(p) * 0.005f * glimmer;
        if (Suckers.Count > 0 && Sucker(p) is { Far: < 1.2f } cup) soft = Geo.Lerp(soft, 0, Geo.Smooth(1.2f, 0.9f, cup.Far)) + (Geo.Smooth(1.15f, 0.82f, cup.Far) * 0.24f - Geo.Smooth(0.72f, 0.35f, cup.Far) * 0.42f) * cup.Size;
        foreach (var m in Marks)
        {
            if (m.Kind == MarkKind.Fold)
            {
                float far = Vector3.Distance(p, m.A) / m.Radius;
                if (far >= 1) continue;
                float at = Vector3.Dot(p - m.A, Geo.Unit(m.B - m.A)) + Noise.Fractal(p * 5, Seed + 14, 2) * 0.025f, spacing = m.Radius * 0.17f;
                float wave = MathF.Abs(at / spacing - MathF.Floor(at / spacing) - 0.5f) * 2;
                soft -= Geo.Smooth(0.6f, 0, wave) * 0.009f * m.Amount * Rough * (1 - Geo.Smooth(0.4f, 1, far));
            }
            else if (m.Kind == MarkKind.Glow)
            {
                float far = Geo.ToSegment(p, m.A, m.B) / m.Radius;
                if (far < 1.9f) soft += (Geo.Smooth(1.8f, 1.15f, far) * 0.22f - Geo.Smooth(1.15f, 0.55f, far) * 0.55f) * m.Radius;
            }
        }
        return hard < 0.01f ? soft : Geo.Lerp(soft, Layers(p) * Geo.Lerp(0.5f, 1, Rough) + 0.006f, Geo.Smooth(0.22f, 0.8f, hard)) ;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float patch = Noise.Fractal(p * 2.2f, Seed + 40, 3), fine = Noise.Fractal(p * 19, Seed + 41, 2);
        float under = Geo.Smooth(-0.3f, 0.8f, -normal.Y * 0.85f + normal.Z * 0.15f + patch * 0.4f), above = Geo.Smooth(0.0f, 0.95f, normal.Y * 0.85f + patch * 0.5f);
        var color = Vector3.Lerp(Vector3.Lerp(Palette.Side, Palette.Belly, under), Palette.Back, above);
        // Markings that wind around each other: two bands of one noise, one inside the other.
        float wind = Noise.Fractal(p * Stripes + Noise.Vector(p * 3.1f, Seed + 44) * 0.55f, Seed + 43, 2);
        float band = Geo.Smooth(0.13f, 0.06f, MathF.Abs(wind)), core = Geo.Smooth(0.035f, 0.01f, MathF.Abs(wind));
        if (Spotted)
        {
            var spot = Noise.Cells((p + Noise.Vector(p * 5, Seed + 45) * 0.05f) / 0.21f, Seed + 46);
            float far = spot.Near + Noise.Fractal(p * 13, Seed + 47, 2) * 0.16f, size = 0.20f + spot.Id * 0.24f;
            band = Geo.Smooth(size + 0.05f, size - 0.03f, far) * Geo.Smooth(0.25f, 0.5f, spot.Id);
            core = band * Geo.Smooth(size - 0.08f, size - 0.18f, far) * 0.6f;
        }
        color = Vector3.Lerp(color, Palette.Spot, Geo.Clamp01(band * 0.66f * Pattern * (1 - under * 0.75f)));
        color = Vector3.Lerp(color, Palette.Side * 1.15f, Geo.Clamp01(core * 0.5f * Pattern));
        color *= 1 + fine * 0.12f + patch * 0.08f;
        color = Vector3.Lerp(color, Palette.Flush, Geo.Clamp01(Most(MarkKind.Flush, p) * (0.6f + patch * 0.6f)));
        float deep = Geo.Smooth(0.001f, -0.009f, relief), high = Geo.Smooth(0.003f, 0.012f, relief);
        color = Vector3.Lerp(color, Palette.Crease, deep * 0.6f);
        color = Vector3.Lerp(color, color * 1.18f + new Vector3(0.02f), high * 0.4f);
        float rough = Geo.Lerp(0.62f, 0.34f, Wet) + deep * 0.15f + fine * 0.06f + patch * 0.08f;

        if (Suckers.Count > 0 && Sucker(p) is { Far: < 1.2f } cup) color = Vector3.Lerp(color, Vector3.Lerp(Palette.Belly, Palette.Flush * 0.7f, Geo.Smooth(0.75f, 0.3f, cup.Far)), Geo.Smooth(1.15f, 0.9f, cup.Far) * 0.85f);

        float hard = Geo.Smooth(0.35f, 0.6f, Hard(p));
        if (hard > 0)
        {
            var (height, along, across, id) = Scale(p);
            float ribs = Noise.Value(new(across * 7, id * 40, along * 1.5f), Seed + 63);
            var shell = Vector3.Lerp(Shell, ShellEdge, Geo.Clamp01(Geo.Smooth(0.35f, 1, along) * 0.42f + Geo.Smooth(0.88f, 0.97f, along) * 0.25f + ribs * 0.12f)) * (1 + (id - 0.5f) * 0.4f + fine * 0.2f);
            shell = Vector3.Lerp(Palette.Crease * 0.6f, shell, Geo.Smooth(0.003f, 0.013f, height));
            color = Vector3.Lerp(color, shell, hard);
            rough = Geo.Lerp(rough, Geo.Lerp(0.55f, 0.36f, Wet) + fine * 0.08f, hard);
        }
        color = Vector3.Lerp(Palette.Crease * 0.7f, color, Geo.Lerp(0.6f, 1, Geo.Smooth(0.1f, 0.75f, open)));
        float mud = Dirt * Geo.Smooth(0.7f, 0.02f, p.Y + patch * 0.3f);
        color = Vector3.Lerp(color, new Vector3(0.25f, 0.21f, 0.165f) * (1 + fine * 0.25f), mud * 0.7f);
        rough += mud * 0.25f;

        float inside = Inside(p);
        color = Vector3.Lerp(color, Palette.Flush * (0.35f + 0.5f * open) * (1 + fine * 0.25f), inside);
        rough = Geo.Lerp(rough, 0.25f, inside * 0.8f);

        // Light: lamps, the net of veins, the throat.
        float glow = 0;
        foreach (var m in Marks) if (m.Kind == MarkKind.Glow) glow = MathF.Max(glow, Geo.Smooth(1.0f, 0.35f, Geo.ToSegment(p, m.A, m.B) / m.Radius));
        float net = Most(MarkKind.Glimmer, p) * (1 - hard) * (1 - inside);
        if (net > 0.01f) glow = MathF.Max(glow, net * (Net(p) * 0.50f * Geo.Smooth(-0.35f, 0.35f, Noise.Value(p * 2.4f, Seed + 90)) + 0.05f));
        float throat = Throat(p);
        if (throat > 0.01f) glow = MathF.Max(glow, throat * (0.55f + 0.45f * Net(p * 1.4f)));
        glow = Geo.Clamp01(glow * Glow);
        color = Vector3.Lerp(color, Vector3.Lerp(Light, Hot, Geo.Smooth(0.75f, 1, glow)), Geo.Smooth(0, 0.6f, glow));
        return new(color, Math.Clamp(rough, 0.12f, 1), glow);
    }
}

/// <summary>An eye that shines by itself: a dark glassy ball with a bright ring, and a bar or a slit across it.</summary>
public sealed class Lamp : IFinish
{
    public required Vector3 Middle { get; init; }
    public required Vector3 Look { get; init; }
    public required Vector3 Light { get; init; }
    public required Vector3 Hot { get; init; }
    public float Glow { get; init; } = 1;
    public bool Slit { get; init; }
    public uint Seed { get; init; }
    public float Relief(Vector3 p) => 0;
    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        var way = Geo.Unit(p - Middle);
        float off = MathF.Acos(Math.Clamp(Vector3.Dot(way, Look), -1, 1));
        Vector3 side = Geo.Across(MathF.Abs(Look.X) < 0.9f ? Vector3.UnitX : Vector3.UnitZ, Look), up = Vector3.Cross(Look, side);
        float x = Vector3.Dot(way, side), y = Vector3.Dot(way, up), turn = MathF.Atan2(y, x);
        if (Slit) (x, y) = (y, x);
        float rays = Noise.Value(new(MathF.Cos(turn) * 6, MathF.Sin(turn) * 6, off * 2), Seed + 3) * 0.5f + 0.5f;
        float iris = Geo.Smooth(0.86f, 0.70f, off) * (0.60f + 0.4f * rays), pupil = Geo.Smooth(0.75f, 1.05f, MathF.Sqrt(x * x * 1.6f + y * y * 22) / 0.55f);
        float lit = iris * pupil * Geo.Lerp(1, 0.75f, Geo.Smooth(0.3f, 0.8f, off));
        var color = Vector3.Lerp(new(0.02f, 0.018f, 0.022f), Vector3.Lerp(Light, Hot, Geo.Smooth(0.75f, 1, lit)), Geo.Smooth(0, 0.5f, lit));
        return new(color, 0.08f, Geo.Clamp01(lit * Glow));
    }
}

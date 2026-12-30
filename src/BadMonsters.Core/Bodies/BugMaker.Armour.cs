using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The armored kinds: the same bug with rows of scales on its back that lie over each other like roof tiles. A scale is cut
/// from flat faces, so its edges are as sharp as those of something made of metal.
/// </summary>
internal sealed partial class BugMaker
{
    /// <summary>Lays one scale on a piece.</summary>
    /// <param name="skin">What it lies on.</param>
    /// <param name="inside">A point inside of that, below the middle of the scale.</param>
    /// <param name="up">From there out to the scale.</param>
    /// <param name="back">Where its free end points.</param>
    /// <param name="lift">How high its start lies; the free end lies higher by its thickness and more, over the next one.</param>
    private void Scale(string name, string bone, Func<Vector3, float> skin, Vector3 inside, Vector3 up, Vector3 back, float half, float length, float thick, float lift = 0)
    {
        const float reach = 0.6f;
        var middle = Clay.Touch(skin, inside, Geo.Unit(up), reach);
        var n = Geo.Unit(Clay.Slope(skin, middle, half * 0.3f));
        Vector3 along = Geo.Across(back, n), across = Vector3.Cross(along, n);
        // Bent like what it lies on.
        float Drop(Vector3 way, float far) => MathF.Max(0, -Vector3.Dot(Clay.Touch(skin, middle + way * far - n * half * 2, n, half * 4) - middle, n));
        float bend = Math.Clamp((Drop(across, half * 0.7f) + Drop(-across, half * 0.7f)) / 2 / (0.49f * half * half), 0, 1.1f / half), sag = Math.Clamp((Drop(along, length * 0.4f) + Drop(-along, length * 0.4f)) / 2 / (0.16f * length * length), 0, 0.5f / length);
        var s = new Scute { Middle = middle, Up = n, Along = along, Across = across, Half = half, Length = length, Thick = thick, Lift = lift, Bend = bend, Sag = sag };
        var c = new Cage();
        int chart = c.Chart(name, 1.25f), zone = c.Zone("bone:" + bone), count = Scute.Outline.Length;
        int[] Ring(Vector2[] outline, Func<Vector2, float> high) => [.. outline.Select(p => c.Add(s.World(p.X, p.Y, high(p))))];
        int[] foot = Ring(s.Edge(0), _ => -0.35f * thick), rim = Ring(s.Edge(0), p => s.Top(p.X, p.Y) - s.Bevel), top = Ring(s.Edge(s.Bevel), p => s.Top(p.X, p.Y));
        c.Join(foot, rim, _ => (chart, zone));
        c.Join(rim, top, _ => (chart, zone));
        for (int i = 0; i < count; i += 2) c.Cut(foot[i], rim[i]);
        int peak = c.Add(s.World(0, 0, s.Top(0, 0)));
        for (int i = 0; i < count; i += 2) c.Face(top[(i + count - 1) % count], top[i], top[i + 1], peak, chart, zone);
        _parts.Add(new()
        {
            Name = name, Slot = Slot.Chitin, Skin = s.Distance, Cage = c, Budget = [32, 14, 6, 0], Finer = 1, Rounds = 1, Relax = 0, SoftWeights = 0,
            Finish = new Plating { Shape = s, Shell = _look.Shell, Armour = _look.Armour, Worn = Geo.Clamp01(_recipe["worn"] + _wear), Dirt = Geo.Clamp01(_recipe["dirt"] + _mud), Seed = Own(name) },
        });
    }

    /// <summary>What the back looks like from so far away that its scales are not there one by one.</summary>
    private Cinder FarBack(Cinder plain) => !_armoured ? plain : plain with { Shell = _look.Armour * 0.72f, Rust = _look.Armour * 0.5f, Heat = _ => 0, Worn = plain.Worn * 0.4f };

    private Carapace FarBack(Carapace plain) => !_armoured ? plain : new()
    {
        A = plain.A, B = plain.B, Wide = plain.Wide, Half = plain.Half, Shell = _look.Armour * 0.72f, Plate = _look.Armour, Joint = plain.Joint, Light = plain.Light, Hot = plain.Hot,
        Belts = 8, Ridges = 3, Worn = plain.Worn * 0.4f, Dirt = plain.Dirt, Mud = plain.Mud, Seed = plain.Seed,
    };

    private void SkitterArmour(Func<Vector3, float> shield, Dictionary<string, Func<Vector3, float>> cases, Func<Vector3, float> head, Func<float, float, float, Vector3> at)
    {
        float b = _body;
        Vector3 back = -Z;
        Scale("scale head", "Head", head, at(0, 0.47f, 0.70f), Y, back, 0.120f * b, 0.28f * b, 0.024f * b);
        Scale("scale neck", "Body", shield, at(0, 0.52f, 0.42f), Y, back, 0.170f * b, 0.27f * b, 0.030f * b);
        for (int i = 0; i < 3; i++)
        {
            float z = 0.25f - i * 0.165f;
            Scale($"scale {i + 1}", "Body", shield, at(0, 0.55f, z), Y, back, 0.165f * b, 0.290f * b, 0.034f * b, 0.010f * b);
            foreach (var (mark, s) in Sides) Scale($"scale {i + 1} {mark}", "Body", shield, at(s * (0.195f + i * 0.012f), 0.54f, z - 0.03f), new(s * 0.35f, 1, 0), back + X * s * 0.12f, 0.140f * b, 0.275f * b, 0.028f * b);
        }
        foreach (var (mark, s) in Sides)
            for (int i = 0; i < 5; i++)
                Scale($"case scale {i + 1} {mark}", "Case" + mark, cases[mark], at(s * new[] { 0.150f, 0.166f, 0.160f, 0.136f, 0.100f }[i], 0.57f, -0.19f - i * 0.172f), new(s * 0.22f, 1, 0), back - X * s * 0.05f * i, new[] { 0.152f, 0.170f, 0.162f, 0.138f, 0.102f }[i] * b, (i == 4 ? 0.23f : 0.285f) * b, 0.032f * b);
    }

    private void SlingerArmour(Func<Vector3, float> shield, Func<Vector3, float> abdomen, Func<Vector3, float> head, Vector3[] tail, Func<Vector3, float>[] beads, Func<float, float, float, Vector3> at)
    {
        float b = _body;
        Vector3 back = -Z;
        Scale("scale head", "Head", head, at(0, 1.96f, 0.56f), new(0, 1, 0.25f), back + Y * 0.2f, 0.086f * b, 0.21f * b, 0.020f * b);
        Scale("scale neck", "Body", shield, at(0, 2.00f, 0.37f), Y, back, 0.122f * b, 0.22f * b, 0.025f * b);
        for (int i = 0; i < 3; i++)
        {
            float z = 0.235f - i * 0.140f;
            Scale($"scale {i + 1}", "Body", shield, at(0, 2.03f, z), Y, back, 0.118f * b, 0.240f * b, 0.029f * b, 0.008f * b);
            foreach (var (mark, s) in Sides) Scale($"scale {i + 1} {mark}", "Body", shield, at(s * 0.135f, 2.02f, z - 0.02f), new(s * 0.45f, 1, 0), back + X * s * 0.10f, 0.105f * b, 0.230f * b, 0.024f * b);
        }
        for (int i = 0; i < 4; i++)
        {
            float z = -0.215f - i * 0.135f, w = new[] { 0.125f, 0.140f, 0.128f, 0.090f }[i];
            Scale($"rear scale {i + 1}", "Abdomen", abdomen, at(0, 2.00f, z), Y, back, w * b, 0.235f * b, 0.029f * b, 0.008f * b);
            if (i < 3) foreach (var (mark, s) in Sides) Scale($"rear scale {i + 1} {mark}", "Abdomen", abdomen, at(s * 0.135f, 1.99f, z - 0.02f), new(s * 0.55f, 1, 0), back, w * 0.82f * b, 0.225f * b, 0.024f * b);
        }
        for (int i = 0; i < 6; i++)
        {
            Vector3 way = Geo.Unit(tail[i + 1] - tail[i]);
            Scale($"tail scale {i + 1}", "Tail" + (i + 1), beads[i], Vector3.Lerp(tail[i], tail[i + 1], 0.60f), Vector3.Cross(way, X), way, (0.074f - i * 0.004f) * b, 1.02f * Vector3.Distance(tail[i], tail[i + 1]), 0.026f * b);
        }
    }

    /// <summary>Two columns of scales on the plates of the back, so that the fire still shows between them, and one down the middle of the shield.</summary>
    private void ScorcherArmour(Func<Vector3, float> shield, Dictionary<string, Func<Vector3, float>> plates, Func<Vector3, float> head, Func<float, float, float, Vector3> at)
    {
        float b = _body;
        Vector3 back = -Z;
        Scale("scale head", "Head", head, at(0, 0.97f, 1.16f), Y, back, 0.270f * b, 0.42f * b, 0.042f * b);
        for (int i = 0; i < 4; i++) Scale($"scale {i + 1}", "Body", shield, at(0, 1.05f, 0.88f - i * 0.225f), Y, back, new[] { 0.330f, 0.300f, 0.235f, 0.300f }[i] * b, 0.44f * b, 0.052f * b, i * 0.006f * b);
        foreach (var (mark, s) in Sides)
        {
            // Past the chimneys on the outside.
            for (int i = 0; i < 3; i++) Scale($"side scale {i + 1} {mark}", "Body", shield, at(s * (0.55f + i * 0.02f), 1.00f, 0.72f - i * 0.215f), new(s * 0.40f, 1, 0), back + X * s * 0.10f, 0.215f * b, 0.40f * b, 0.044f * b);
            for (int i = 0; i < 6; i++)
            {
                var skin = plates[mark + i / 2];
                bool rear = i % 2 == 1;
                float z = -0.10f - i / 2 * 0.425f - (rear ? 0.19f : 0), x = new[] { 0.43f, 0.44f, 0.45f, 0.45f, 0.38f, 0.36f }[i], half = new[] { 0.40f, 0.41f, 0.42f, 0.42f, 0.36f, 0.31f }[i];
                Scale($"plate scale {i + 1} {mark}", "Shell" + mark, skin, at(s * x, i < 4 ? 1.17f : 1.04f, z), new(s * 0.45f, 1, i < 4 ? 0 : -0.3f), back, half * b, 0.45f * b, 0.050f * b);
            }
        }
    }

    /// <summary>Two rows on each dome, set like bricks. The rear row of the second dome leaves room for the lanterns.</summary>
    /// <summary>Light plates only where it does not cost a wing beat or hide the light: head, shoulders, and a narrow row down the lamp.</summary>
    private void MothArmour(Func<Vector3, float> trunk, Func<Vector3, float> head, Rib[][] lamp, Func<float, float, float, Vector3> at)
    {
        float b = _body;
        Scale("scale head", "Head", head, at(0, 0.01f, 0.62f), Y, -Z, 0.088f * b, 0.19f * b, 0.018f * b);
        for (int i = 0; i < 3; i++)
        {
            float z = 0.38f - i * 0.165f;
            Scale($"scale {i + 1}", "Body", trunk, at(0, 0.05f, z), Y, -Z, (0.128f - i * 0.006f) * b, 0.27f * b, 0.028f * b, 0.022f * b);
        }
        for (int i = 0; i < 6; i++)
        {
            var piece = lamp[i / 2];
            Rib p = piece[i % 2], q = piece[i % 2 + 1];
            var middle = Vector3.Lerp(p.At, q.At, 0.35f);
            float half = Geo.Lerp(p.Wide, q.Wide, 0.35f);
            Scale($"lamp scale {i + 1}", "Lamp" + (i / 2 + 1), x => Geo.ToSegment(x, piece[0].At, piece[2].At) - half, middle, Y, -Z, 0.44f * half, 0.205f * b, 0.020f * b, 0.004f * b);
        }
    }

    private void BruteArmour(Func<Vector3, float>[] plates, Func<Vector3, float> skull, (float Z, float Half, float Top, float Rim, float Deep, float Tilt)[] domes, Func<float, float, float, Vector3> at)
    {
        float b = _body;
        Scale("scale skull", "Head", skull, at(0, 1.00f, 1.36f), Y, -Z, 0.46f * b, 0.60f * b, 0.060f * b);
        for (int i = 0; i < 4; i++)
        {
            var (z, half, top, rim, deep, tilt) = domes[i];
            int count = 0;
            foreach (var (side, along) in new[] { (0f, 0.22f), (0.56f, 0.22f), (-0.56f, 0.22f), (0.27f, -0.40f), (-0.27f, -0.40f), (0.78f, -0.40f), (-0.78f, -0.40f) })
            {
                float a = MathF.Asin(side * MathF.Sin(1.42f)), y = rim + (top - rim) * MathF.Pow(MathF.Cos(a), 0.80f) - tilt * along * deep;
                var up = Geo.Unit(new Vector3(MathF.Sin(a) * 0.75f, MathF.Cos(a), 0));
                Scale($"plate {i + 1} scale {++count}", "Plate" + (i + 1), plates[i], at(side * half, y, z + along * deep) - up * 0.04f * b, up, new Vector3(side * 0.12f, 0, -1), (along > 0 ? 0.54f : i == 1 ? 0.43f : 0.46f) * half / 1.44f * b, deep * 1.34f * b, 0.066f * b, along > 0 ? 0.024f * b : 0);
            }
        }
    }
}

/// <summary>The shape of one scale: a pointed tile with a low roof, a bevel all around, and a bend. All its faces are flat cuts.</summary>
internal sealed class Scute
{
    /// <summary>Across in half widths, along in lengths from the middle; its free end is a point.</summary>
    public static readonly Vector2[] Outline = [new(0, -0.55f), new(0.80f, -0.48f), new(1, -0.12f), new(0.74f, 0.33f), new(0, 0.58f), new(-0.74f, 0.33f), new(-1, -0.12f), new(-0.80f, -0.48f)];

    public required Vector3 Middle { get; init; }
    public required Vector3 Up { get; init; }
    public required Vector3 Along { get; init; }
    public required Vector3 Across { get; init; }
    public required float Half { get; init; }
    public required float Length { get; init; }
    public required float Thick { get; init; }
    public required float Lift { get; init; }
    public required float Bend { get; init; }
    public required float Sag { get; init; }
    public float Bevel => Thick * 0.62f;

    private (Vector2 Way, float Far)[]? _sides;
    /// <summary>The sides of the outline as lines: which way they look, and how far from the middle.</summary>
    private (Vector2 Way, float Far)[] Lines => _sides ??= [.. Outline.Select((p, i) =>
    {
        Vector2 a = p * new Vector2(Half, Length), b = Outline[(i + 1) % Outline.Length] * new Vector2(Half, Length), d = Vector2.Normalize(b - a), way = new(d.Y, -d.X);
        return (way, Vector2.Dot(way, a));
    })];

    /// <summary>The corners, moved inward.</summary>
    public Vector2[] Edge(float inward) => [.. Enumerable.Range(0, Outline.Length).Select(i =>
    {
        var (a, b) = (Lines[(i + Outline.Length - 1) % Outline.Length], Lines[i]);
        float p = a.Far - inward, q = b.Far - inward, det = a.Way.X * b.Way.Y - a.Way.Y * b.Way.X;
        return new Vector2(p * b.Way.Y - q * a.Way.Y, a.Way.X * q - b.Way.X * p) / det;
    })];

    /// <summary>How high its roof is.</summary>
    public float Top(float u, float v) => Lift + Thick * (1.25f + 1.70f * v / Length) - MathF.Abs(u) * 0.10f;
    public Vector3 World(float u, float v, float high) => Middle + Across * u + Along * v + Up * (high - Bend * u * u - Sag * v * v);
    public Vector3 Local(Vector3 p)
    {
        var d = p - Middle;
        float u = Vector3.Dot(d, Across), v = Vector3.Dot(d, Along);
        return new(u, v, Vector3.Dot(d, Up) + Bend * u * u + Sag * v * v);
    }
    /// <summary>How far outside of its outline, less than 0 inside.</summary>
    public float Outside(Vector2 at) { float most = float.MinValue; foreach (var (way, far) in Lines) most = MathF.Max(most, Vector2.Dot(way, at) - far); return most; }

    public float Distance(Vector3 p)
    {
        var q = Local(p);
        float side = Outside(new(q.X, q.Y)), roof = q.Z - Top(q.X, q.Y);
        return MathF.Max(MathF.Max(MathF.Max(side, roof), (side + roof + Bevel) * 0.7071f), -q.Z - 0.5f * Thick - 0.01f);
    }
}

/// <summary>Armour of pale, bony chitin, so that it stands out from the dark shell below: stained with the colour of the shell where it grows out of it, a dark groove along the rim, dents and scratches.</summary>
internal sealed class Plating : IFinish
{
    public required Scute Shape { get; init; }
    public required Vector3 Shell { get; init; }
    public required Vector3 Armour { get; init; }
    public float Worn { get; init; } = 0.5f;
    public float Dirt { get; init; } = 0.4f;
    public uint Seed { get; init; }

    private (float Inside, float Along, float Across) Place(Vector3 p) { var q = Shape.Local(p); return (-Shape.Outside(new(q.X, q.Y)) / Shape.Half, q.Y / Shape.Length, q.X / Shape.Half); }
    /// <summary>1 in the groove that follows the rim, and in the one that runs to its tip.</summary>
    private static float Groove(float inside, float along, float across) =>
        MathF.Max(Geo.Smooth(0.062f, 0.022f, MathF.Abs(inside - 0.36f)) * Geo.Smooth(-0.20f, -0.12f, along), Geo.Smooth(0.055f, 0.018f, MathF.Abs(across)) * Geo.Smooth(0.36f, 0.42f, inside) * 0.8f);
    private float Scratch(Vector3 p)
    {
        var way = Geo.Unit(Shape.Along + Shape.Across * 0.5f);
        var q = p - way * (Vector3.Dot(p, way) * 0.94f);
        return Geo.Smooth(0.045f, 0, MathF.Abs(Noise.Value(q * 60, Seed + 1))) * Geo.Smooth(0.15f, 0.45f, Noise.Value(p * 9, Seed + 2));
    }

    public float Relief(Vector3 p)
    {
        var (inside, along, across) = Place(p);
        float dent = Geo.Smooth(0.30f, 0.10f, Noise.Cells(p / 0.055f, Seed + 3).Near) * Geo.Smooth(0.0f, 0.35f, Noise.Value(p * 7, Seed + 4));
        float chip = Geo.Smooth(0.12f, 0.0f, inside) * Geo.Smooth(0.15f, 0.40f, Noise.Fractal(p * 34, Seed + 5, 2)) * Worn;
        return -Groove(inside, along, across) * 0.0034f - dent * 0.0022f - chip * 0.0035f - Scratch(p) * 0.0007f + Noise.Fractal(p * 60, Seed + 6, 2) * 0.0003f;
    }

    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        var (inside, along, across) = Place(p);
        float patch = Noise.Fractal(p * 6, Seed + 7, 3), fine = Noise.Fractal(p * 50, Seed + 8, 2), groove = Groove(inside, along, across);
        // No two scales are quite as pale.
        var color = Armour * (0.68f + (Seed % 7) * 0.02f + patch * 0.34f);
        // It grows out of the shell, and keeps some of its colour there and in patches.
        float stain = Geo.Smooth(0.02f, -0.48f, along) * 0.75f + Geo.Smooth(-0.05f, 0.50f, Noise.Fractal(p * 11, Seed + 9, 2)) * 0.28f;
        color = Vector3.Lerp(color, Shell * 1.1f, Geo.Clamp01(stain));
        // The bevel is worn bare.
        float edge = Geo.Smooth(Shape.Bevel / Shape.Half * 1.25f, Shape.Bevel / Shape.Half * 0.85f, inside), bare = Worn * Geo.Clamp01(edge * (0.62f + Geo.Smooth(-0.3f, 0.3f, Noise.Fractal(p * 24, Seed + 10, 2)) * 0.6f) + Scratch(p) * 0.6f);
        color = Vector3.Lerp(color, Vector3.Lerp(Armour, new(0.80f, 0.77f, 0.66f), 0.40f), bare * 0.75f);
        color *= (1 + fine * 0.12f) * (1 - groove * 0.80f) * Geo.Lerp(0.40f, 1, Geo.Smooth(0.05f, 0.65f, open));
        float rough = 0.30f + bare * 0.22f + patch * 0.08f + groove * 0.35f;
        float mud = Geo.Clamp01(Dirt * (groove * 0.8f + Geo.Smooth(-0.25f, -0.5f, along) * 0.7f + Geo.Smooth(0.10f, 0.45f, Noise.Fractal(p * 8, Seed + 11, 3)) * 0.45f));
        color = Vector3.Lerp(color, new Vector3(0.215f, 0.170f, 0.130f) * (1 + fine * 0.3f), mud * 0.75f);
        return new(color, Math.Clamp(Geo.Lerp(rough, 0.92f, mud), 0.12f, 1));
    }
}

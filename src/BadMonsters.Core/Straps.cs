using System.Numerics;

namespace BadMonsters.Core;

/// <summary>A strap that has been wet and dry again too often: cracked, dark in the middle, pale at the edges, stitched along both, with studs.</summary>
public sealed class StrapLeather : IFinish
{
    public required Vector3 Color { get; init; }
    /// <summary>How far outside of its edge a point is, in metres.</summary>
    public required Func<Vector3, float> Edge { get; init; }
    /// <summary>Where around the limb it is, as an angle.</summary>
    public required Func<Vector3, float> Turn { get; init; }
    public required float Half { get; init; }
    public float Dirt { get; init; } = 0.4f;
    public uint Seed { get; init; }

    private float Stud(Vector3 p) { float a = Turn(p) * 10 / MathF.Tau, off = (a - MathF.Round(a)) * 0.075f, across = Edge(p) + Half; return Geo.Smooth(0.0110f, 0.0085f, new Vector2(off, across).Length()); }
    private float Stitch(Vector3 p) { float along = MathF.Cos(Turn(p) * 90); return Geo.Smooth(0.0030f, 0.0015f, MathF.Abs(Edge(p) + 0.007f)) * Geo.Smooth(-0.2f, 0.3f, along); }
    private float Crack(Vector3 p) => Geo.Smooth(0.09f, 0, MathF.Abs(Noise.Fractal(p * 42, Seed + 1, 3))) * Geo.Smooth(-0.1f, 0.3f, Noise.Value(p * 7, Seed + 2));

    public float Relief(Vector3 p) => Stud(p) * 0.005f + Stitch(p) * 0.0012f - Crack(p) * 0.0012f + Noise.Fractal(p * 18, Seed + 3, 3) * 0.0016f;
    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float cloud = Noise.Fractal(p * 9, Seed + 4, 3), worn = Geo.Smooth(-0.010f, 0, Edge(p) + cloud * 0.008f), stud = Stud(p), stitch = Stitch(p);
        var color = Color * (1 + cloud * 0.5f);
        color = Vector3.Lerp(color, Color * 1.9f + new Vector3(0.03f), worn * 0.6f);
        color = Vector3.Lerp(color, Color * 0.25f, Crack(p) * 0.7f);
        color = Vector3.Lerp(color, new(0.42f, 0.34f, 0.24f), stitch * 0.6f);
        color = Vector3.Lerp(color, new(0.22f, 0.18f, 0.14f), Dirt * Geo.Smooth(0.0f, 0.5f, cloud) * 0.5f);
        color = Vector3.Lerp(color, new(0.46f, 0.44f, 0.41f), stud);
        return new(Vector3.Clamp(color * Geo.Lerp(0.55f, 1, open), new(0.01f), Vector3.One), Geo.Lerp(0.66f + cloud * 0.15f, 0.36f, stud), 0) { Metal = stud * 0.9f };
    }
}

/// <summary>Links of a chain, every second one seen from its edge.</summary>
public sealed class Links : IFinish
{
    public required Func<Vector3, float> Along { get; init; }
    public required Func<Vector3, float> Skin { get; init; }
    public required float Radius { get; init; }
    public float Rust { get; init; }
    public uint Seed { get; init; }

    /// <summary>1 on iron, 0 in the holes and between two links.</summary>
    private float Iron(Vector3 p)
    {
        float at = Along(p) / (Radius * 3.4f), part = at - MathF.Floor(at);
        float gap = Geo.Smooth(0.05f, 0.16f, MathF.Min(part, 1 - part));
        // The hole, on the sides that the slope of the hose shows from ahead.
        var n = Clay.Slope(Skin, p, Radius * 0.2f);
        bool odd = ((int)MathF.Floor(at) & 1) == 0;
        float flat = MathF.Abs(odd ? n.X : n.Z);
        float hole = Geo.Smooth(0.55f, 0.35f, flat) * Geo.Smooth(0.27f, 0.18f, MathF.Abs(part - 0.5f));
        return gap * (1 - hole);
    }
    public float Relief(Vector3 p) => (Iron(p) - 1) * Radius * 0.45f;
    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float iron = Iron(p), fine = Noise.Fractal(p * 60, Seed, 3), rust = Geo.Smooth(0.15f, 0.55f, fine * 0.7f + Rust * 0.75f);
        var color = Vector3.Lerp(new Vector3(0.36f, 0.37f, 0.38f) * (1 + fine * 0.4f), new(0.33f, 0.17f, 0.09f), rust * 0.8f);
        return new(Vector3.Clamp(Vector3.Lerp(new(0.02f, 0.018f, 0.016f), color, iron), new(0.01f), Vector3.One), Geo.Lerp(0.9f, Geo.Lerp(0.42f, 0.85f, rust), iron), 0) { Metal = iron * (1 - rust * 0.8f) };
    }
}

/// <summary>Bone that has hung in the rain: ivory, brown in every hollow.</summary>
public sealed class OldBone : IFinish
{
    public required Vector3 Color { get; init; }
    /// <summary>1 in eye sockets, nose, and between the teeth.</summary>
    public required Func<Vector3, float> Holes { get; init; }
    public required float Size { get; init; }
    public float Dirt { get; init; } = 0.4f;
    public uint Seed { get; init; }

    public float Relief(Vector3 p) => -Holes(p) * Size * 0.16f + Noise.Fractal(p * 40, Seed, 3) * 0.0012f;
    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float hole = Holes(p), cloud = Noise.Fractal(p * 22, Seed + 1, 3), crack = Geo.Smooth(0.05f, 0, MathF.Abs(Noise.Fractal(p * 16, Seed + 2, 2))) * 0.6f;
        var color = Vector3.Lerp(Color * (1 + cloud * 0.35f), new(0.20f, 0.12f, 0.06f), Geo.Clamp01(crack + Geo.Smooth(0, 0.5f, cloud) * (0.2f + Dirt * 0.6f)));
        color = Vector3.Lerp(color, new(0.035f, 0.022f, 0.015f), hole * 0.95f);
        return new(Vector3.Clamp(color * Geo.Lerp(0.45f, 1, open), new(0.01f), Vector3.One), 0.62f + cloud * 0.12f, 0);
    }
}

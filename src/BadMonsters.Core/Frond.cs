using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// A thin leaf of skin that grows along a curve and is cupped across it: a crest, an ear, a lobe. A point of it is told by how far along
/// it is, from 0 at the root to 1 at the tip, and how far across, from -1 at its first edge to 1 at its second.
/// </summary>
public sealed class Frond
{
    /// <summary>Four points of a curve; it starts at the first, ends at the last and bends toward the others.</summary>
    public required Vector3[] Curve { get; init; }
    /// <summary>The way from its first edge to its second, at the root and at the tip.</summary>
    public required Vector3 WideRoot { get; init; }
    public required Vector3 WideTip { get; init; }
    /// <summary>Half as wide as it is at each place along it.</summary>
    public required Func<float, float> Half { get; init; }
    /// <summary>How far its edges bend up, as a part of its half width. The hollow side is the one that <see cref="Hollow"/> says.</summary>
    public required float Cup { get; init; }
    /// <summary>1 or -1: which side is the hollow one. A mirrored leaf needs the other number.</summary>
    public required float Hollow { get; init; }
    /// <summary>Half as thick as it is: at the root, at its rim, and how much more along the first edge, which carries it.</summary>
    public float Thick { get; init; } = 0.022f;
    public float Rim { get; init; } = 0.006f;
    public float Rib { get; init; } = 0.014f;

    private const int Along = 12, Across = 6;
    private Vector3[,]? _grid;

    private Vector3 Middle(float t) { float u = 1 - t; return Curve[0] * (u * u * u) + Curve[1] * (3 * u * u * t) + Curve[2] * (3 * u * t * t) + Curve[3] * (t * t * t); }
    private Vector3 Way(float t) { float u = 1 - t; return Geo.Unit((Curve[1] - Curve[0]) * (u * u) + (Curve[2] - Curve[1]) * (2 * u * t) + (Curve[3] - Curve[2]) * (t * t)); }

    /// <summary>The way out of its hollow side.</summary>
    public Vector3 Out(float t) { var way = Way(t); return Vector3.Cross(way, Geo.Across(Vector3.Lerp(WideRoot, WideTip, t), way)) * Hollow; }
    /// <param name="side">1 for the surface of the hollow side, -1 for the other one, 0 for between them.</param>
    public Vector3 At(float t, float s, float side = 0)
    {
        var way = Way(t);
        var wide = Geo.Across(Vector3.Lerp(WideRoot, WideTip, t), way);
        float half = MathF.Max(Half(t), 0.012f);
        return Middle(t) + wide * (s * half) + Vector3.Cross(way, wide) * Hollow * (Cup * half * (s * s - 0.35f) + side * Deep(t, s));
    }
    private float Deep(float t, float s) => Geo.Lerp(Thick, Rim, Geo.Smooth(0, 1, MathF.Max(MathF.Abs(s) * 0.9f, t))) + Rib * (1 - 0.75f * t) * Geo.Smooth(-0.55f, -0.95f, s);

    /// <summary>The closest place on it.</summary>
    public (float Along, float Across, Vector3 At) Place(Vector3 p)
    {
        var grid = _grid ??= Lay();
        float best = float.MaxValue, t = 0, s = 0;
        for (int i = 0; i <= Along; i++) for (int k = 0; k <= Across; k++)
        {
            float d = Vector3.DistanceSquared(grid[i, k], p);
            if (d < best) (best, t, s) = (d, i / (float)Along, k * 2f / Across - 1);
        }
        var at = At(t, s);
        // A few steps downhill from the closest corner.
        for (int n = 0; n < 8; n++)
        {
            const float e = 0.01f;
            float t1 = t > 0.5f ? t - e : t + e, s1 = s > 0 ? s - e : s + e;
            Vector3 a = (At(t1, s) - at) / (t1 - t), b = (At(t, s1) - at) / (s1 - s), off = p - at;
            float aa = Vector3.Dot(a, a), ab = Vector3.Dot(a, b), bb = Vector3.Dot(b, b), det = aa * bb - ab * ab, x = Vector3.Dot(a, off), y = Vector3.Dot(b, off);
            if (det < 1e-10f) break;
            t = Geo.Clamp01(t + Math.Clamp((x * bb - y * ab) / det, -0.1f, 0.1f));
            // On an edge the other way is free to follow alone.
            s = Math.Clamp(s + Math.Clamp((y * aa - x * ab) / det, -0.35f, 0.35f), -1, 1);
            at = At(t, s);
        }
        return (t, s, at);
    }
    private Vector3[,] Lay()
    {
        var grid = new Vector3[Along + 1, Across + 1];
        for (int i = 0; i <= Along; i++) for (int k = 0; k <= Across; k++) grid[i, k] = At(i / (float)Along, k * 2f / Across - 1);
        return grid;
    }

    public float Distance(Vector3 p)
    {
        var (t, s, at) = Place(p);
        return Vector3.Distance(p, at) - Deep(t, s);
    }

    /// <summary>Its skin in two pieces of texture, one for each side.</summary>
    public Part Part(string name, Slot slot, string bone, int rows, int[] budget, IFinish finish, float density)
    {
        var c = new Cage();
        int hollow = c.Chart(name + ", hollow side", density), back = c.Chart(name + ", back", density * 0.8f), zone = c.Zone("bone:" + bone);
        (float S, float Side)[] around = [(-1, 0), (-0.55f, 1), (0, 1), (0.55f, 1), (1, 0), (0.55f, -1), (0, -1), (-0.55f, -1)];
        int[]? last = null;
        for (int i = 0; i <= rows; i++)
        {
            float t = MathF.Min(i / (float)rows, 0.985f);
            int[] ring = [.. around.Select(q => c.Add(At(t, q.S, q.Side)))];
            if (last is not null) c.Join(last, ring, k => (k < 4 ? hollow : back, zone));
            last = ring;
        }
        Bodies.Pieces.Close(c, last!, c.Chart(name + ", tip", density), zone);
        return new() { Name = name, Slot = slot, Skin = Distance, Cage = c, Finish = finish, Budget = budget, Finer = 1, Rounds = 4, Relax = 0.25f, SoftWeights = 0 };
    }
}

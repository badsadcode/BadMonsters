using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// One lump of clay: a tube with an oval cross-section that may swell in the middle and bow to a side.
/// Bones, muscles, fat, lips and finger joints are all this one shape. With both ends in the same place it is an ellipsoid.
/// </summary>
public sealed class Lump
{
    private readonly Vector3 _a, _x, _y, _z;
    private readonly float _length, _w0, _w1, _w2, _h0, _h1, _h2, _cap, _bowX, _bowY;
    /// <summary>How softly it melts into what is there already, in metres.</summary>
    public readonly float Blend;
    /// <summary>Takes clay away instead of adding it.</summary>
    public readonly bool Cut;
    public readonly Vector3 Middle;
    public readonly float Reach;

    /// <param name="wide">Direction of the first number of each size; the second one lies across it.</param>
    /// <param name="cap">How far the ends stick out; the usual is the thinner radius.</param>
    public Lump(Vector3 a, Vector3 b, Vector2 start, Vector2 belly, Vector2 end, Vector3 wide, float blend, Vector3 bow = default, float cap = 0, bool cut = false)
    {
        (_a, _length) = (a, Vector3.Distance(a, b));
        _z = _length > 1e-5f ? (b - a) / _length : MathF.Abs(wide.Y) < 0.9f ? Geo.Across(Vector3.UnitY, wide) : Geo.Across(Vector3.UnitZ, wide);
        _x = Geo.Across(wide, _z);
        _y = Vector3.Cross(_z, _x);
        (_w0, _w1, _w2, _h0, _h1, _h2) = (start.X, belly.X, end.X, start.Y, belly.Y, end.Y);
        _cap = cap;
        (_bowX, _bowY) = (Vector3.Dot(bow, _x), Vector3.Dot(bow, _y));
        (Blend, Cut) = (blend, cut);
        Middle = (a + b) / 2;
        float most = MathF.Max(MathF.Max(MathF.Max(_w0, _w1), MathF.Max(_w2, _h0)), MathF.Max(MathF.Max(_h1, _h2), cap));
        Reach = _length / 2 + most + bow.Length();
    }

    /// <summary>Close to the distance to its surface, negative inside.</summary>
    public float Distance(Vector3 p)
    {
        var q = p - _a;
        float along = Vector3.Dot(q, _z), t = _length > 1e-5f ? Math.Clamp(along / _length, 0, 1) : 0.5f;
        float bow = 4 * t * (1 - t), x = Vector3.Dot(q, _x) - _bowX * bow, y = Vector3.Dot(q, _y) - _bowY * bow, z = along - (_length > 1e-5f ? t * _length : 0);
        float s = t < 0.5f ? t * 2 : t * 2 - 1;
        s = s * s * (3 - 2 * s);
        float w = t < 0.5f ? Geo.Lerp(_w0, _w1, s) : Geo.Lerp(_w1, _w2, s), h = t < 0.5f ? Geo.Lerp(_h0, _h1, s) : Geo.Lerp(_h1, _h2, s), c = _cap > 0 ? _cap : MathF.Min(w, h);
        (x, y, z) = (x / w, y / h, z / c);
        float k0 = MathF.Sqrt(x * x + y * y + z * z);
        if (k0 < 1e-4f) return -MathF.Min(MathF.Min(w, h), c);
        (x, y, z) = (x / w, y / h, z / c);
        return k0 * (k0 - 1) / MathF.Sqrt(x * x + y * y + z * z);
    }
}

/// <summary>
/// One limb. Its lumps melt together, but it only melts into the rest of the body near its joint. Without that, an arm
/// hanging down would grow into the ribs.
/// </summary>
public sealed class Limb(string name, Vector3 joint, float near, float far, float jointBlend, float farBlend)
{
    private readonly List<Lump> _lumps = [];
    private Lump[] _all = [];
    private Vector3 _middle;
    private float _reach;
    public string Name { get; } = name;

    public Limb Add(Lump lump)
    {
        _lumps.Add(lump);
        _all = [.. _lumps];
        Vector3 min = new(float.MaxValue), max = new(float.MinValue);
        foreach (var l in _all.Where(l => !l.Cut)) { min = Vector3.Min(min, l.Middle - new Vector3(l.Reach)); max = Vector3.Max(max, l.Middle + new Vector3(l.Reach)); }
        _middle = (min + max) / 2;
        _reach = Vector3.Distance(min, max) / 2;
        return this;
    }

    /// <summary>A tube between two points: sizes at the start, in the middle and at the end.</summary>
    public Limb Tube(Vector3 a, Vector3 b, Vector2 start, Vector2 belly, Vector2 end, Vector3 wide, float blend, Vector3 bow = default, float cap = 0) => Add(new(a, b, start, belly, end, wide, blend, bow, cap));
    public Limb Tube(Vector3 a, Vector3 b, float start, float belly, float end, float blend, Vector3 bow = default) => Tube(a, b, new Vector2(start), new Vector2(belly), new Vector2(end), Vector3.UnitX, blend, bow);
    public Limb Ball(Vector3 at, float radius, float blend) => Add(new(at, at, new(radius), new(radius), new(radius), Vector3.UnitX, blend, cap: radius));
    /// <param name="size">Half its width (X), height (Y) and depth (Z), before it is turned.</param>
    public Limb Oval(Vector3 at, Vector3 size, float blend, Quaternion? turn = null, bool cut = false)
    {
        var q = turn ?? Quaternion.Identity;
        // With no length the lump's long axis is Y across the wide direction, so depth is the second size.
        Vector3 x = Vector3.Transform(Vector3.UnitX, q), y = Vector3.Transform(Vector3.UnitY, q);
        var s = new Vector2(size.X, size.Z);
        const float tiny = 2e-5f;
        return Add(new(at - y * tiny, at + y * tiny, s, s, s, x, blend, cap: size.Y, cut: cut));
    }
    public Limb Cut(Vector3 a, Vector3 b, Vector2 start, Vector2 belly, Vector2 end, Vector3 wide, float blend, Vector3 bow = default, float cap = 0) => Add(new(a, b, start, belly, end, wide, blend, bow, cap, true));

    internal float Bound(Vector3 p) => Vector3.Distance(p, _middle) - _reach;
    internal float Melt(Vector3 p) => Geo.Lerp(jointBlend, farBlend, Geo.Smooth(near, far, Vector3.Distance(p, joint)));

    public float Distance(Vector3 p)
    {
        float d = float.MaxValue;
        foreach (var l in _all)
        {
            float bound = Vector3.Distance(p, l.Middle) - l.Reach;
            if (l.Cut) { if (bound <= l.Blend - d) d = -Clay.Melt(-d, l.Distance(p), l.Blend); }
            else if (d > 1e30f) d = l.Distance(p);
            else if (bound < d + l.Blend) d = Clay.Melt(d, l.Distance(p), l.Blend);
        }
        return d;
    }
}

/// <summary>A sculpture, as a function that tells how far any point is from its skin. It has no triangles and no resolution.</summary>
public sealed class Clay
{
    private readonly List<Limb> _limbs = [];
    private readonly List<Lump> _cuts = [];
    /// <summary>Everything ends flat at this height, like a foot on the ground.</summary>
    public float? Floor { get; set; }

    /// <param name="near">Up to this distance from the joint the limb melts with <paramref name="jointBlend"/>, after <paramref name="far"/> with <paramref name="farBlend"/>.</param>
    public Limb Limb(string name, Vector3 joint = default, float near = 0, float far = 1, float jointBlend = 0.1f, float farBlend = 0.004f)
    {
        var limb = new Limb(name, joint, near, far, jointBlend, farBlend);
        _limbs.Add(limb);
        return limb;
    }
    public Limb this[string name] => _limbs.First(l => l.Name == name);

    /// <summary>Taken away at the very end, from every limb.</summary>
    public void Carve(Lump lump) => _cuts.Add(lump);

    public float Distance(Vector3 p)
    {
        float d = float.MaxValue;
        foreach (var limb in _limbs)
        {
            float bound = limb.Bound(p);
            if (d > 1e30f) { d = limb.Distance(p); continue; }
            if (bound > d + 0.25f) continue;
            float blend = limb.Melt(p);
            if (bound < d + blend) d = Melt(d, limb.Distance(p), blend);
        }
        foreach (var cut in _cuts)
            if (Vector3.Distance(p, cut.Middle) - cut.Reach <= cut.Blend - d) d = -Melt(-d, cut.Distance(p), cut.Blend);
        if (Floor is { } floor) d = -Melt(-d, p.Y - floor, 0.015f);
        return d;
    }

    /// <summary>The smaller of two distances, rounded where they meet.</summary>
    public static float Melt(float a, float b, float k)
    {
        float h = MathF.Max(k - MathF.Abs(a - b), 0);
        return MathF.Min(a, b) - (k > 0 ? h * h / (4 * k) : 0);
    }

    /// <summary>Points out of the skin; not a unit vector. A larger step gives the direction of the larger shape.</summary>
    public static Vector3 Slope(Func<Vector3, float> field, Vector3 p, float step)
    {
        // Four corners of a tetrahedron.
        float a = field(p + new Vector3(step, -step, -step)), b = field(p + new Vector3(-step, -step, step)), c = field(p + new Vector3(-step, step, -step)), d = field(p + new Vector3(step, step, step));
        return new Vector3(a - b - c + d, -a - b + c + d, -a + b - c + d) / (4 * step);
    }

    /// <summary>Moves a point onto the skin nearby.</summary>
    public static Vector3 Settle(Func<Vector3, float> field, Vector3 p, int steps = 4, float most = 0.2f)
    {
        for (int i = 0; i < steps; i++)
        {
            float d = field(p);
            if (MathF.Abs(d) < 1e-5f) break;
            var g = Slope(field, p, 0.004f);
            float l = g.LengthSquared();
            if (l < 1e-6f) break;
            p -= g * (Math.Clamp(d, -most, most) / MathF.Max(l, 0.2f));
        }
        return p;
    }

    /// <summary>Comes from outside toward a middle until it touches the skin.</summary>
    public static Vector3 Touch(Func<Vector3, float> field, Vector3 middle, Vector3 direction, float from)
    {
        var way = Geo.Unit(direction);
        float t = from, step = from / 160;
        while (t > 0)
        {
            float d = field(middle + way * t);
            if (d <= 0) break;
            t -= Math.Clamp(d * 0.6f, step * 0.3f, step * 12);
        }
        if (t <= 0) return middle + way * step;
        float lo = t, hi = MathF.Min(t + step * 12, from);
        for (int i = 0; i < 18; i++) { float m = (lo + hi) / 2; if (field(middle + way * m) <= 0) lo = m; else hi = m; }
        return middle + way * lo;
    }
}

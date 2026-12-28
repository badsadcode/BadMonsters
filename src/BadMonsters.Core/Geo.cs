using System.Numerics;

namespace BadMonsters.Core;

/// <summary>Small helpers. Metres, right-handed, +Y up, monsters face +Z, so their left is +X.</summary>
public static class Geo
{
    public static float Lerp(float a, float b, float t) => a + (b - a) * t;
    public static float Clamp01(float v) => Math.Clamp(v, 0, 1);
    /// <summary>0 before <paramref name="a"/>, 1 after <paramref name="b"/>, and soft between them.</summary>
    public static float Smooth(float a, float b, float v)
    {
        float t = Clamp01((v - a) / (b - a));
        return t * t * (3 - 2 * t);
    }
    public static Vector3 Unit(Vector3 v) => v.LengthSquared() > 1e-20f ? Vector3.Normalize(v) : Vector3.UnitY;
    public static Vector3 Mirror(Vector3 v, float side) => new(v.X * side, v.Y, v.Z);
    /// <summary>The part of <paramref name="v"/> that lies across <paramref name="axis"/>, as a unit vector.</summary>
    public static Vector3 Across(Vector3 v, Vector3 axis) => Unit(v - axis * Vector3.Dot(v, axis));
    public static float Cross(Vector2 a, Vector2 b) => a.X * b.Y - a.Y * b.X;

    /// <summary>How far along a-b the closest point to p is, from 0 to 1.</summary>
    public static float Along(Vector3 p, Vector3 a, Vector3 b)
    {
        var ab = b - a;
        float l = ab.LengthSquared();
        return l < 1e-12f ? 0 : Clamp01(Vector3.Dot(p - a, ab) / l);
    }
    public static float ToSegment(Vector3 p, Vector3 a, Vector3 b) => Vector3.Distance(p, Vector3.Lerp(a, b, Along(p, a, b)));

    public static Vector3 Rgb(int hex) => new((hex >> 16 & 255) / 255f, (hex >> 8 & 255) / 255f, (hex & 255) / 255f);
}

/// <summary>How hard this program may work. Several generators often run beside each other on one PC, so it never takes all cores.</summary>
public static class Work
{
    public static ParallelOptions Options { get; } = new() { MaxDegreeOfParallelism = Math.Clamp(Environment.ProcessorCount / 4, 1, 8) };
}

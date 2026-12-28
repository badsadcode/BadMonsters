using System.Numerics;
using System.Runtime.CompilerServices;

namespace BadMonsters.Core;

/// <summary>Patterns in space. They are read at the surface, so they run over texture seams without a break.</summary>
public static class Noise
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static uint Hash(int x, int y, int z, uint seed)
    {
        uint h = seed ^ (uint)x * 0x8da6b343 ^ (uint)y * 0xd8163841 ^ (uint)z * 0xcb1ab31f;
        h = (h ^ h >> 15) * 0x2c1b3c6d;
        h = (h ^ h >> 12) * 0x297a2d39;
        return h ^ h >> 15;
    }
    private static float Unit(uint h) => (h & 0xffffff) / (float)0x1000000;

    /// <summary>Smooth noise from -1 to 1, one bump per unit.</summary>
    public static float Value(Vector3 p, uint seed)
    {
        int x = (int)MathF.Floor(p.X), y = (int)MathF.Floor(p.Y), z = (int)MathF.Floor(p.Z);
        float fx = Fade(p.X - x), fy = Fade(p.Y - y), fz = Fade(p.Z - z);
        float a = Geo.Lerp(Row(y, z), Row(y + 1, z), fy), b = Geo.Lerp(Row(y, z + 1), Row(y + 1, z + 1), fy);
        return Geo.Lerp(a, b, fz) * 2 - 1;
        float Row(int cy, int cz) => Geo.Lerp(Unit(Hash(x, cy, cz, seed)), Unit(Hash(x + 1, cy, cz, seed)), fx);
        static float Fade(float t) => t * t * t * (t * (t * 6 - 15) + 10);
    }

    public static float Fractal(Vector3 p, uint seed, int octaves)
    {
        float sum = 0, size = 1, all = 0;
        for (int i = 0; i < octaves; i++, size *= 0.5f, p *= 2.03f) { sum += Value(p, seed + (uint)i * 101) * size; all += size; }
        return sum / all;
    }

    public static Vector3 Vector(Vector3 p, uint seed) => new(Value(p, seed), Value(p, seed + 17), Value(p, seed + 31));

    /// <summary>Cells like cracked mud. Near: distance to the closest middle. Edge: distance to the border. Id: a random number per cell.</summary>
    public static (float Near, float Edge, float Id) Cells(Vector3 p, uint seed)
    {
        int cx = (int)MathF.Floor(p.X), cy = (int)MathF.Floor(p.Y), cz = (int)MathF.Floor(p.Z);
        float first = 9, second = 9, id = 0;
        for (int z = cz - 1; z <= cz + 1; z++) for (int y = cy - 1; y <= cy + 1; y++) for (int x = cx - 1; x <= cx + 1; x++)
        {
            uint h = Hash(x, y, z, seed);
            var at = new Vector3(x + 0.1f + 0.8f * ((h & 1023) / 1023f), y + 0.1f + 0.8f * ((h >> 10 & 1023) / 1023f), z + 0.1f + 0.8f * ((h >> 20 & 1023) / 1023f));
            float d = Vector3.DistanceSquared(at, p);
            if (d < first) { second = first; first = d; id = Unit(h * 0x9E3779B1u >> 4); }
            else if (d < second) second = d;
        }
        return (MathF.Sqrt(first), MathF.Sqrt(second) - MathF.Sqrt(first), id);
    }
}

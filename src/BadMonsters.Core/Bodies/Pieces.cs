using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>Pieces that every family can use: spikes, eyes, and lids that close a tube.</summary>
internal static class Pieces
{
    public static Vector2 Round(float degrees) => new(MathF.Cos(degrees * MathF.PI / 180), MathF.Sin(degrees * MathF.PI / 180));
    public static Vector2[] Around(int sides) => [.. Enumerable.Range(0, sides).Select(i => Round(i * 360f / sides))];

    /// <summary>Anything that grows to a point: from its root over a middle point to the tip.</summary>
    public static Part Spike(string name, Slot slot, string bone, Vector3 root, Vector3 middle, Vector3 tip, float radius, int rows, int sides, int[] budget, IFinish finish, float density)
    {
        Vector3 On(float t) => Vector3.Lerp(Vector3.Lerp(root, middle, t), Vector3.Lerp(middle, tip, t), t);
        var clay = new Clay();
        var l = clay.Limb("spike");
        for (int i = 0; i < rows; i++)
        {
            float a = i / (float)rows, b = (i + 1f) / rows;
            float R(float t) => radius * MathF.Max(0.07f, MathF.Pow(1 - t, 0.72f));
            l.Tube(On(a), On(b), R(a), R((a + b) / 2), R(b), radius * 0.08f);
        }
        var c = new Cage();
        int chart = c.Chart(name, density), zone = c.Zone("bone:" + bone);
        var ways = Around(sides);
        var across = Geo.Across(MathF.Abs(Geo.Unit(tip - root).X) < 0.8f ? Vector3.UnitX : Vector3.UnitZ, Geo.Unit(tip - root));
        int[]? last = null;
        for (int i = 0; i <= rows; i++)
        {
            float t = i == rows ? 0.985f : i / (float)rows;
            var way = Geo.Unit(On(MathF.Min(t + 0.05f, 1)) - On(MathF.Max(t - 0.05f, 0)));
            var side = Geo.Across(across, way);
            var ring = c.Ring(On(t), side, Vector3.Cross(way, side), ways, clay.Distance, radius * 2);
            if (last is not null) { c.Join(last, ring, _ => (chart, zone)); c.Cut(last[0], ring[0]); }
            last = ring;
        }
        Close(c, last!, chart, zone);
        return new() { Name = name, Slot = slot, Skin = clay.Distance, Cage = c, Finish = finish, Budget = budget, Finer = 1, Rounds = 3, Relax = 0.2f, SoftWeights = 0 };
    }

    /// <summary>Closes a small ring with a strip of quads that meets the cut of its tube at one place only.</summary>
    public static void Close(Cage c, int[] ring, int chart, int zone)
    {
        for (int i = 0; i + 3 < ring.Length; i += 2) c.Face(ring[0], ring[i + 1], ring[i + 2], ring[i + 3], chart, zone);
    }

    /// <summary>Closes a wide ring with a grid of quads, <paramref name="wide"/> along its front and <paramref name="deep"/> along its sides.</summary>
    /// <param name="place">Where each point inside belongs, from where it would be on a flat lid.</param>
    public static void Lid(Cage c, int[] ring, int wide, int deep, Func<Vector3, Vector3> place, int chart, int zone)
    {
        int n = ring.Length, start = n - wide / 2;
        if (n != 2 * (wide + deep) || wide % 2 != 0) throw new ArgumentException("This lid does not fit the ring.");
        var grid = new int[wide + 1, deep + 1];
        int k = start;
        int Next() => ring[k++ % n];
        for (int u = 0; u < wide; u++) grid[u, 0] = Next();
        for (int v = 0; v < deep; v++) grid[wide, v] = Next();
        for (int u = wide; u > 0; u--) grid[u, deep] = Next();
        for (int v = deep; v > 0; v--) grid[0, v] = Next();
        Vector3 P(int u, int v) => c.Points[grid[u, v]];
        for (int v = 1; v < deep; v++) for (int u = 1; u < wide; u++)
        {
            float x = u / (float)wide, y = v / (float)deep;
            var flat = Vector3.Lerp(P(u, 0), P(u, deep), y) + Vector3.Lerp(P(0, v), P(wide, v), x) - Vector3.Lerp(Vector3.Lerp(P(0, 0), P(wide, 0), x), Vector3.Lerp(P(0, deep), P(wide, deep), x), y);
            grid[u, v] = c.Add(place(flat));
        }
        for (int v = 0; v < deep; v++) for (int u = 0; u < wide; u++) c.Face(grid[u, v], grid[u + 1, v], grid[u + 1, v + 1], grid[u, v + 1], chart, zone);
    }

    /// <summary>The front of an eyeball.</summary>
    public static Part Eye(string name, string bone, Vector3 at, Vector3 look, float radius, IFinish finish, int[] budget, float density = 2.6f)
    {
        var c = new Cage();
        int chart = c.Chart(name, density), zone = c.Zone("bone:" + bone);
        Vector3 side = Geo.Across(MathF.Abs(look.X) < 0.9f ? Vector3.UnitX : Vector3.UnitZ, look), up = Vector3.Cross(look, side);
        var ways = Around(8);
        int[] Ring(float angle) => [.. ways.Select(w => c.Add(at + (look * MathF.Cos(angle) + (side * w.X + up * w.Y) * MathF.Sin(angle)) * radius))];
        int[] a = Ring(1.35f), b = Ring(0.75f);
        c.Join(a, b, _ => (chart, zone));
        int m = c.Add(at + look * radius);
        for (int i = 0; i < 8; i += 2) c.Face(b[(i + 7) % 8], b[i], b[i + 1], m, chart, zone);
        return new() { Name = name, Slot = Slot.Eyes, Skin = p => Vector3.Distance(p, at) - radius, Cage = c, Finish = finish, Budget = budget, Finer = 1, Rounds = 2, Relax = 0.2f, SoftWeights = 0 };
    }
}

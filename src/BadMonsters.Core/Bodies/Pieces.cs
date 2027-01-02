using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>Pieces that every family can use: spikes, eyes, and lids that close a tube.</summary>
internal static class Pieces
{
    public static Vector2 Round(float degrees) => new(MathF.Cos(degrees * MathF.PI / 180), MathF.Sin(degrees * MathF.PI / 180));
    public static Vector2[] Around(int sides) => [.. Enumerable.Range(0, sides).Select(i => Round(i * 360f / sides))];

    /// <summary>Anything that grows to a point: from its root over a middle point to the tip.</summary>
    public static Part Spike(string name, Slot slot, string bone, Vector3 root, Vector3 middle, Vector3 tip, float radius, int rows, int sides, int[] budget, IFinish finish, float density, Vector3? wide = null, float thin = 1, Func<Vector3, float>? care = null)
    {
        Vector3 On(float t) => Vector3.Lerp(Vector3.Lerp(root, middle, t), Vector3.Lerp(middle, tip, t), t);
        var clay = new Clay();
        var l = clay.Limb("spike");
        for (int i = 0; i < rows; i++)
        {
            float a = i / (float)rows, b = (i + 1f) / rows;
            float R(float t) => radius * MathF.Max(0.07f, MathF.Pow(1 - t, 0.72f));
            if (wide is { } flat) l.Tube(On(a), On(b), new Vector2(1, thin) * R(a), new Vector2(1, thin) * R((a + b) / 2), new Vector2(1, thin) * R(b), flat, radius * 0.08f);
            else l.Tube(On(a), On(b), R(a), R((a + b) / 2), R(b), radius * 0.08f);
        }
        var c = new Cage();
        int chart = c.Chart(name, density), zone = c.Zone("bone:" + bone);
        var ways = Around(sides);
        var across = wide is { } w ? Geo.Across(w, Geo.Unit(tip - root)) : Geo.Across(MathF.Abs(Geo.Unit(tip - root).X) < 0.8f ? Vector3.UnitX : Vector3.UnitZ, Geo.Unit(tip - root));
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
        return new() { Name = name, Slot = slot, Skin = clay.Distance, Cage = c, Finish = finish, Budget = budget, Finer = 1, Rounds = 3, Relax = 0.2f, SoftWeights = 0, Care = care };
    }

    /// <summary>Something round that sits in something else: a nail as wide as the toe, a drop at the end of a thread. Its back is open.</summary>
    /// <param name="size">Half its width, half its height, and half its length along <paramref name="way"/>.</param>
    public static Part Pebble(string name, Slot slot, string bone, Vector3 at, Vector3 way, Vector3 up, Vector3 size, int sides, int[] budget, IFinish finish, float density, Func<Vector3, float>? cut = null)
    {
        up = Geo.Across(up, way);
        var side = Vector3.Cross(up, way);
        var clay = new Clay();
        clay.Limb("pebble").Oval(at, size, 0, Quaternion.CreateFromRotationMatrix(new Matrix4x4(side.X, side.Y, side.Z, 0, up.X, up.Y, up.Z, 0, way.X, way.Y, way.Z, 0, 0, 0, 0, 1)));
        Func<Vector3, float> skin = cut is null ? clay.Distance : p => MathF.Max(clay.Distance(p), cut(p));
        var c = new Cage();
        int chart = c.Chart(name, density), zone = c.Zone("bone:" + bone);
        int[]? last = null;
        foreach (float z in (float[])[-0.55f, 0.15f, 0.72f, 0.96f])
        {
            var ring = c.Ring(at + way * size.Z * z, side, up, Around(sides), skin, MathF.Max(size.X, size.Y) * 1.5f);
            if (last is not null) { c.Join(last, ring, _ => (chart, zone)); c.Cut(last[0], ring[0]); }
            last = ring;
        }
        Close(c, last!, chart, zone);
        return new() { Name = name, Slot = slot, Skin = skin, Cage = c, Finish = finish, Budget = budget, Finer = 1, Rounds = 2, Relax = 0.15f, SoftWeights = 0 };
    }

    /// <summary>A stiff piece between two joints, thicker at both than in the middle.</summary>
    public static Part Rod(string name, Slot slot, string bone, Vector3 a, Vector3 b, float start, float end, int[] budget, IFinish finish, float density)
    {
        var clay = new Clay();
        clay.Limb("rod").Tube(a, b, start, (start + end) * 0.38f, end, 0);
        var c = new Cage();
        int chart = c.Chart(name, density), zone = c.Zone("bone:" + bone);
        var way = Geo.Unit(b - a);
        var side = Geo.Across(MathF.Abs(way.X) < 0.8f ? Vector3.UnitX : Vector3.UnitZ, way);
        int[]? last = null;
        foreach (float t in (float[])[0, 0.5f, 1])
        {
            var ring = c.Ring(Vector3.Lerp(a, b, t), side, Vector3.Cross(way, side), Around(6), clay.Distance, start * 2.5f);
            if (last is not null) { c.Join(last, ring, _ => (chart, zone)); c.Cut(last[0], ring[0]); }
            last = ring;
        }
        // The far end shows when the joint bends.
        var cap = c.Ring(b + way * end * 0.55f, side, Vector3.Cross(way, side), Around(6), clay.Distance, end * 2);
        c.Join(last!, cap, _ => (chart, zone));
        c.Cut(last![0], cap[0]);
        Close(c, cap, chart, zone);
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

    /// <summary>
    /// An eyelid, or the ridge of shell over the eye of a bug: a fold that lies on a ball from one corner of the eye to the other.
    /// </summary>
    /// <param name="toward">From the middle of the eye to its inner corner.</param>
    /// <param name="edge">How far from the middle its edge is, as an angle. An upper one has <paramref name="up"/> up, a lower one down.</param>
    /// <param name="wide">Half of what it covers, as an angle.</param>
    public static Part Eyelid(string name, Slot slot, string bone, Vector3 at, Vector3 look, Vector3 toward, Vector3 up, float radius, float edge, float wide, float thick, int[] budget, IFinish finish, Func<Vector3, float> around)
    {
        Vector3 Along(float t) => look * MathF.Cos(edge + wide * t) + up * MathF.Sin(edge + wide * t);
        const int steps = 6;
        const float reach = 1.35f;
        // The middle line, and across it the way along the ball.
        (Vector3 At, Vector3 Way, Vector3 Side) On(int i)
        {
            float a = Geo.Lerp(-reach, reach, i / (float)steps);
            Vector3 middle = Along(1), way = toward * MathF.Cos(a) - middle * MathF.Sin(a), out_ = toward * MathF.Sin(a) + middle * MathF.Cos(a);
            return (at + out_ * radius, way, Vector3.Cross(way, out_));
        }
        Vector2 Size(int i) => new Vector2(MathF.Sin(wide) * (0.30f + 0.70f * MathF.Cos(Geo.Lerp(-reach, reach, i / (float)steps))), thick * (0.55f + 0.45f * MathF.Cos(Geo.Lerp(-reach, reach, i / (float)steps)))) * radius;
        var clay = new Clay();
        var l = clay.Limb("lid");
        for (int i = 0; i < steps; i++) l.Tube(On(i).At, On(i + 1).At, Size(i), (Size(i) + Size(i + 1)) / 2, Size(i + 1), On(i).Side, i == 0 ? 0 : radius * 0.12f);
        var c = new Cage();
        int chart = c.Chart(name, 1.6f), zone = c.Zone("bone:" + bone);
        int[]? last = null;
        for (int i = 0; i <= steps; i++)
        {
            var (p, way, side) = On(i);
            var ring = c.Ring(p, side, Vector3.Cross(way, side), Around(6), clay.Distance, radius);
            if (last is not null) { c.Join(last, ring, _ => (chart, zone)); c.Cut(last[0], ring[0]); }
            last = ring;
        }
        return new() { Name = name, Slot = slot, Skin = clay.Distance, Solid = p => MathF.Min(clay.Distance(p), around(p)), Cage = c, Finish = finish, Budget = budget, Finer = 1, Rounds = 2, Relax = 0.1f, SoftWeights = 0 };
    }

    /// <summary>Which way is up and which way is the nose, for an eye that looks along <paramref name="look"/>. An eye in the middle has no side with a nose.</summary>
    public static (Vector3 Up, Vector3 Toward, float Sided) EyeFrame(Vector3 at, Vector3 look, float radius)
    {
        var up = Geo.Across(MathF.Abs(look.Y) < 0.94f ? Vector3.UnitY : Vector3.UnitZ, look);
        var side = Vector3.Cross(up, look);
        // The nose is toward the middle and in front.
        float nose = Vector3.Dot(side, new Vector3(at.X > 0 ? -1 : 1, 0, 1));
        return (up, nose < 0 ? -side : side, Geo.Smooth(0.2f, 1.2f, MathF.Abs(at.X) / radius) * MathF.Min(1, MathF.Abs(nose) * 1.5f));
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

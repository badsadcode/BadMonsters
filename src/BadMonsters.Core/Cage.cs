using System.Numerics;

namespace BadMonsters.Core;

/// <summary>One piece of the flat texture.</summary>
/// <param name="Density">Texels per metre compared with the rest of the monster. Faces get more, soles less.</param>
/// <param name="Upright">Never turned when packed, so that a painter finds it the right way up.</param>
public sealed record Chart(string Name, float Density = 1, bool Upright = false);

/// <summary>Four corners, the piece of texture it belongs to, and the part of the body that may move it.</summary>
public readonly record struct Quad(int A, int B, int C, int D, int Chart, int Zone)
{
    public int this[int i] => i switch { 0 => A, 1 => B, 2 => C, _ => D };
}

/// <summary>
/// A coarse box model that gets stretched over the clay. It is built the way a modeller would do it: rings along a limb, a limb
/// growing out of a hole in another one, fingers out of the end of a hand. What it consists of never depends on a slider, only
/// where its points are. That is what keeps textures and levels of detail stable.
/// </summary>
public sealed class Cage
{
    public List<Vector3> Points { get; private init; } = [];
    public List<Quad> Quads { get; private init; } = [];
    public List<Chart> Charts { get; private init; } = [];
    /// <summary>Names of the zones; the body says which bones move them.</summary>
    public List<string> Zones { get; private init; } = [];
    /// <summary>Edges inside a chart where the texture is cut open, like the inside of a sleeve.</summary>
    public HashSet<(int, int)> Cuts { get; private init; } = [];

    public int Add(Vector3 p) { Points.Add(p); return Points.Count - 1; }
    public int Chart(string name, float density = 1, bool upright = false)
    {
        int i = Charts.FindIndex(c => c.Name == name);
        if (i >= 0) return i;
        Charts.Add(new(name, density, upright));
        return Charts.Count - 1;
    }
    public int Zone(string name)
    {
        int i = Zones.IndexOf(name);
        if (i >= 0) return i;
        Zones.Add(name);
        return Zones.Count - 1;
    }
    public static (int, int) Edge(int a, int b) => a < b ? (a, b) : (b, a);
    public void Cut(int a, int b) => Cuts.Add(Edge(a, b));
    public void Face(int a, int b, int c, int d, int chart, int zone) => Quads.Add(new(a, b, c, d, chart, zone));

    /// <summary>Points around a middle. Each looks for the skin in its own direction, coming from outside.</summary>
    /// <param name="ways">Per point: how far across and up, in units of the two axes.</param>
    public int[] Ring(Vector3 middle, Vector3 across, Vector3 up, IReadOnlyList<Vector2> ways, Func<Vector3, float> skin, float from, Func<int, Vector3>? shift = null)
    {
        var ring = new int[ways.Count];
        for (int i = 0; i < ring.Length; i++) ring[i] = Add(Clay.Touch(skin, middle + (shift?.Invoke(i) ?? default), across * ways[i].X + up * ways[i].Y, from));
        return ring;
    }

    /// <summary>Joins two rings with as many points each.</summary>
    /// <param name="look">Chart and zone of each quad, or null for a hole.</param>
    public void Join(int[] a, int[] b, Func<int, (int Chart, int Zone)?> look, bool closed = true)
    {
        for (int i = 0; i < a.Length - (closed ? 0 : 1); i++)
        {
            int j = (i + 1) % a.Length;
            if (look(i) is { } l) Face(a[i], a[j], b[j], b[i], l.Chart, l.Zone);
        }
    }

    /// <summary>Forgets points that no quad uses, such as the one in the middle of an arm hole.</summary>
    public void Tidy()
    {
        var used = new SortedSet<int>(Quads.SelectMany(q => new[] { q.A, q.B, q.C, q.D }));
        var number = used.Select((old, i) => (old, i)).ToDictionary(u => u.old, u => u.i);
        var points = used.Select(i => Points[i]).ToArray();
        Points.Clear();
        Points.AddRange(points);
        for (int i = 0; i < Quads.Count; i++) { var q = Quads[i]; Quads[i] = q with { A = number[q.A], B = number[q.B], C = number[q.C], D = number[q.D] }; }
        var cuts = Cuts.Select(c => Edge(number[c.Item1], number[c.Item2])).ToArray();
        Cuts.Clear();
        Cuts.UnionWith(cuts);
    }

    /// <summary>Makes all quads look outward, which nobody has to think about while building.</summary>
    public void Orient(Func<Vector3, float> skin)
    {
        var at = new Dictionary<(int, int), List<int>>();
        for (int q = 0; q < Quads.Count; q++) for (int i = 0; i < 4; i++)
        {
            var e = Edge(Quads[q][i], Quads[q][(i + 1) % 4]);
            if (!at.TryGetValue(e, out var list)) at[e] = list = [];
            list.Add(q);
        }
        if (at.FirstOrDefault(e => e.Value.Count > 2) is { Value: not null } bad) throw new InvalidOperationException($"Three quads share the edge {bad.Key}.");
        var seen = new bool[Quads.Count];
        for (int start = 0; start < Quads.Count; start++)
        {
            if (seen[start]) continue;
            var piece = new List<int> { start };
            seen[start] = true;
            for (int k = 0; k < piece.Count; k++)
            {
                var q = Quads[piece[k]];
                for (int i = 0; i < 4; i++) foreach (int other in at[Edge(q[i], q[(i + 1) % 4])])
                {
                    if (seen[other]) continue;
                    var o = Quads[other];
                    // Neighbours run along their common edge in opposite directions.
                    if (Enumerable.Range(0, 4).Any(j => o[j] == q[i] && o[(j + 1) % 4] == q[(i + 1) % 4])) Quads[other] = o with { B = o.D, D = o.B };
                    seen[other] = true;
                    piece.Add(other);
                }
            }
            float outward = 0;
            foreach (int k in piece)
            {
                var q = Quads[k];
                var normal = Vector3.Cross(Points[q.C] - Points[q.A], Points[q.D] - Points[q.B]);
                var middle = (Points[q.A] + Points[q.B] + Points[q.C] + Points[q.D]) / 4;
                outward += Vector3.Dot(normal, Geo.Unit(Clay.Slope(skin, middle, 0.01f)));
            }
            if (outward < 0) foreach (int k in piece) { var q = Quads[k]; Quads[k] = q with { B = q.D, D = q.B }; }
        }
    }

    /// <summary>Every quad becomes four, a little rounder. Points of the coarse cage keep their numbers.</summary>
    public Cage Finer()
    {
        var next = new Cage { Charts = Charts, Zones = Zones, Points = [.. Points] };
        var middles = new Dictionary<(int, int), int>();
        var sums = new Vector3[Points.Count];
        var counts = new int[Points.Count];
        var use = new Dictionary<(int, int), int>();
        foreach (var q in Quads) for (int i = 0; i < 4; i++) { var e = Edge(q[i], q[(i + 1) % 4]); use[e] = use.GetValueOrDefault(e) + 1; }
        foreach (var q in Quads)
        {
            var middle = (Points[q.A] + Points[q.B] + Points[q.C] + Points[q.D]) / 4;
            int c = next.Add(middle);
            var e = new int[4];
            for (int i = 0; i < 4; i++)
            {
                int a = q[i], b = q[(i + 1) % 4];
                if (!middles.TryGetValue(Edge(a, b), out e[i]))
                {
                    middles[Edge(a, b)] = e[i] = next.Add((Points[a] + Points[b]) / 2);
                    if (Cuts.Contains(Edge(a, b))) { next.Cut(a, e[i]); next.Cut(e[i], b); }
                }
                sums[a] += middle; counts[a]++;
            }
            for (int i = 0; i < 4; i++) next.Face(q[i], e[i], c, e[(i + 3) % 4], q.Chart, q.Zone);
        }
        var open = use.Where(u => u.Value == 1).SelectMany(u => new[] { u.Key.Item1, u.Key.Item2 }).ToHashSet();
        for (int i = 0; i < Points.Count; i++) if (counts[i] > 0 && !open.Contains(i)) next.Points[i] = Vector3.Lerp(Points[i], sums[i] / counts[i], 0.35f);
        return next;
    }

    /// <summary>In a crease narrower than its quads the cage folds over itself. Those points leave the skin and bridge it.</summary>
    public void Untangle()
    {
        var near = new HashSet<int>[Points.Count];
        for (int i = 0; i < near.Length; i++) near[i] = [];
        var use = new Dictionary<(int, int), int>();
        foreach (var q in Quads) for (int i = 0; i < 4; i++) { int a = q[i], b = q[(i + 1) % 4]; near[a].Add(b); near[b].Add(a); use[Edge(a, b)] = use.GetValueOrDefault(Edge(a, b)) + 1; }
        var open = use.Where(u => u.Value == 1).SelectMany(u => new[] { u.Key.Item1, u.Key.Item2 }).ToHashSet();
        for (int round = 0; round < 30; round++)
        {
            var normals = new Vector3[Points.Count];
            var faces = new Vector3[Quads.Count * 4];
            for (int f = 0; f < Quads.Count; f++)
                for (int i = 0; i < 4; i++)
                {
                    var q = Quads[f];
                    var n = Geo.Unit(Vector3.Cross(Points[q[(i + 1) % 4]] - Points[q[i]], Points[q[(i + 3) % 4]] - Points[q[i]]));
                    faces[f * 4 + i] = n;
                    normals[q[i]] += n;
                }
            var bad = new HashSet<int>();
            for (int f = 0; f < Quads.Count; f++)
            {
                var q = Quads[f];
                bool folded = false;
                for (int i = 0; i < 4; i++) folded |= Vector3.Dot(faces[f * 4 + i], Geo.Unit(normals[q[i]])) < 0.15f || Vector3.Dot(faces[f * 4 + i], faces[f * 4 + (i + 1) % 4]) < 0;
                if (folded) for (int i = 0; i < 4; i++) if (!open.Contains(q[i])) bad.Add(q[i]);
            }
            if (bad.Count == 0) break;
            var moved = new List<(int, Vector3)>();
            foreach (int i in bad)
            {
                var mean = Vector3.Zero;
                foreach (int n in near[i]) mean += Points[n];
                moved.Add((i, Vector3.Lerp(Points[i], mean / near[i].Count, 0.6f)));
            }
            foreach (var (i, p) in moved) Points[i] = p;
        }
    }

    /// <summary>Lets the points slide along the skin until they are spread evenly, and puts them onto it.</summary>
    /// <param name="rim">Where points on an open edge belong, if that is not left to themselves: eyelids lie on the eye.</param>
    /// <param name="pull">Points crowd where this is larger than 1, like around eyes.</param>
    public void Wrap(Func<Vector3, float> skin, int rounds, float relax, Func<Vector3, float>? pull = null, Func<Vector3, Vector3>? rim = null)
    {
        var near = new List<int>[Points.Count];
        for (int i = 0; i < near.Length; i++) near[i] = [];
        var use = new Dictionary<(int, int), int>();
        foreach (var q in Quads) for (int i = 0; i < 4; i++) { var e = Edge(q[i], q[(i + 1) % 4]); use[e] = use.GetValueOrDefault(e) + 1; }
        var open = use.Where(u => u.Value == 1).SelectMany(u => new[] { u.Key.Item1, u.Key.Item2 }).ToHashSet();
        foreach (var ((a, b), n) in use)
        {
            // The rim of an open piece only slides along itself.
            if (n == 1 || !open.Contains(a)) near[a].Add(b);
            if (n == 1 || !open.Contains(b)) near[b].Add(a);
        }
        var points = Points.ToArray();
        for (int round = 0; round < rounds; round++)
        {
            var from = points;
            var to = new Vector3[from.Length];
            Parallel.For(0, from.Length, Work.Options, i =>
            {
                var p = from[i];
                if (rim is not null && open.Contains(i)) { to[i] = rim(p); return; }
                if (near[i].Count > 0)
                {
                    var mean = Vector3.Zero;
                    float all = 0;
                    foreach (int n in near[i]) { float w = pull?.Invoke((from[n] + p) / 2) ?? 1; mean += from[n] * w; all += w; }
                    var move = mean / all - p;
                    var normal = Geo.Unit(Clay.Slope(skin, p, 0.008f));
                    p += (move - normal * Vector3.Dot(move, normal)) * relax;
                }
                to[i] = Clay.Settle(skin, p, round == rounds - 1 ? 5 : 2, 0.06f);
            });
            points = to;
        }
        for (int i = 0; i < points.Length; i++) Points[i] = points[i];
    }
}

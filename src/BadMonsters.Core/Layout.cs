using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// Where everything is in the texture. It is worked out once per body, on that body with all sliders in the middle, and then used
/// for every monster made from it. So a texture painted for one fits the others.
/// </summary>
public sealed class Layout
{
    /// <summary>Per cage: the texture place of each corner of each quad (four per quad).</summary>
    public required int[][] Places { get; init; }
    /// <summary>Per cage: 0 to 1, top left first.</summary>
    public required Vector2[][] Uvs { get; init; }
    /// <summary>How much of the picture is used.</summary>
    public required float Used { get; init; }
    /// <summary>Texture widths per metre, at density 1.</summary>
    public required float PerMetre { get; init; }

    private const int Grid = 256;

    private sealed class Piece
    {
        public int Cage;
        public Chart Chart = new("");
        public List<int> Places = [];
        public List<int> Triangles = [];
        public Vector2[] Flat = [];
        public Vector2 At;
        public int Turn;
    }

    public static Layout Of(IReadOnlyList<Cage> cages)
    {
        var numbers = cages.Select(Number).ToArray();
        var pieces = new List<Piece>();
        for (int c = 0; c < cages.Count; c++) pieces.AddRange(Pieces(cages[c], c, numbers[c].Places));
        Parallel.ForEach(pieces, Work.Options, p => Flatten(p, cages[p.Cage], numbers[p.Cage]));
        float scale = Pack(pieces, out float used);
        var uvs = numbers.Select(n => new Vector2[n.Count]).ToArray();
        foreach (var p in pieces) for (int i = 0; i < p.Places.Count; i++) uvs[p.Cage][p.Places[i]] = (Turned(p.Flat[i], p.Turn) + p.At) * scale;
        return new() { Places = [.. numbers.Select(n => n.Places)], Uvs = uvs, Used = used, PerMetre = scale };
    }

    // ---------------------------------------------------------------- cutting

    private static (int[] Places, int Count, int[] Point) Number(Cage cage)
    {
        int n = cage.Quads.Count * 4;
        var parent = Enumerable.Range(0, n).ToArray();
        int Root(int i) { while (parent[i] != i) i = parent[i] = parent[parent[i]]; return i; }
        void Unite(int a, int b) { a = Root(a); b = Root(b); if (a != b) parent[Math.Max(a, b)] = Math.Min(a, b); }
        var sides = new Dictionary<(int, int), int>();
        for (int q = 0; q < cage.Quads.Count; q++) for (int i = 0; i < 4; i++)
        {
            int a = cage.Quads[q][i], b = cage.Quads[q][(i + 1) % 4];
            var key = Cage.Edge(a, b);
            if (!sides.TryGetValue(key, out int other)) { sides[key] = q * 4 + i; continue; }
            int o = other / 4;
            if (cage.Quads[o].Chart != cage.Quads[q].Chart || cage.Cuts.Contains(key)) continue;
            // The neighbour runs the other way.
            Unite(q * 4 + i, o * 4 + (other % 4 + 1) % 4);
            Unite(q * 4 + (i + 1) % 4, other);
        }
        var place = new int[n];
        var found = new Dictionary<int, int>();
        var point = new List<int>();
        for (int i = 0; i < n; i++)
        {
            int root = Root(i);
            if (!found.TryGetValue(root, out place[i])) { found[root] = place[i] = found.Count; point.Add(cage.Quads[i / 4][i % 4]); }
        }
        return (place, found.Count, [.. point]);
    }

    private static List<Piece> Pieces(Cage cage, int index, int[] places)
    {
        // Quads that share texture places belong together.
        int count = places.Max() + 1;
        var parent = Enumerable.Range(0, count).ToArray();
        int Root(int i) { while (parent[i] != i) i = parent[i] = parent[parent[i]]; return i; }
        for (int q = 0; q < cage.Quads.Count; q++) for (int i = 1; i < 4; i++) { int a = Root(places[q * 4]), b = Root(places[q * 4 + i]); if (a != b) parent[Math.Max(a, b)] = Math.Min(a, b); }
        var pieces = new SortedDictionary<int, Piece>();
        var local = new int[count];
        Array.Fill(local, -1);
        for (int q = 0; q < cage.Quads.Count; q++)
        {
            int root = Root(places[q * 4]);
            if (!pieces.TryGetValue(root, out var p)) pieces[root] = p = new() { Cage = index, Chart = cage.Charts[cage.Quads[q].Chart] };
            var c = new int[4];
            for (int i = 0; i < 4; i++)
            {
                int place = places[q * 4 + i];
                if (local[place] < 0) { local[place] = p.Places.Count; p.Places.Add(place); }
                c[i] = local[place];
            }
            p.Triangles.AddRange([c[0], c[1], c[2], c[0], c[2], c[3]]);
        }
        return [.. pieces.Values];
    }

    // ---------------------------------------------------------------- flattening

    /// <summary>Lays a piece flat with as little stretching as possible (after Liu and others, "as rigid as possible").</summary>
    private static void Flatten(Piece piece, Cage cage, (int[] Places, int Count, int[] Point) numbers)
    {
        int n = piece.Places.Count, triangles = piece.Triangles.Count / 3;
        var p = piece.Places.Select(i => cage.Points[numbers.Point[i]]).ToArray();
        var t = piece.Triangles;

        // Rims: the longest goes onto a circle, others are closed with a point in their middle.
        var next = new Dictionary<int, int>();
        var directed = new HashSet<(int, int)>();
        for (int i = 0; i < t.Count; i++) directed.Add((t[i], t[i / 3 * 3 + (i + 1) % 3]));
        foreach (var (a, b) in directed) if (!directed.Contains((b, a)))
            if (!next.TryAdd(a, b)) throw new InvalidOperationException($"The texture piece '{piece.Chart.Name}' touches itself in one point.");
        var rims = new List<List<int>>();
        var seen = new HashSet<int>();
        foreach (int start in next.Keys.Order())
        {
            if (!seen.Add(start)) continue;
            var rim = new List<int> { start };
            for (int v = next[start]; v != start; v = next[v]) { rim.Add(v); seen.Add(v); }
            rims.Add(rim);
        }
        if (rims.Count == 0) throw new InvalidOperationException($"The texture piece '{piece.Chart.Name}' is closed and needs a cut.");
        float Length(List<int> r) => Enumerable.Range(0, r.Count).Sum(i => Vector3.Distance(p[r[i]], p[r[(i + 1) % r.Count]]));
        rims = [.. rims.OrderByDescending(Length)];

        var links = new Dictionary<(int, int), double>();
        foreach (var (a, b) in directed) links[Cage.Edge(a, b)] = 1;
        int all = n;
        foreach (var rim in rims.Skip(1)) { foreach (int v in rim) links[(v, all)] = 1; all++; }
        var x = new double[all];
        var y = new double[all];
        var held = new bool[all];
        double area = 0, at = 0, around = Length(rims[0]);
        for (int f = 0; f < triangles; f++) area += Vector3.Cross(p[t[f * 3 + 1]] - p[t[f * 3]], p[t[f * 3 + 2]] - p[t[f * 3]]).Length() / 2;
        double radius = Math.Sqrt(area / Math.PI);
        for (int i = 0; i < rims[0].Count; i++)
        {
            int v = rims[0][i];
            (x[v], y[v], held[v]) = (Math.Cos(at / around * Math.Tau) * radius, Math.Sin(at / around * Math.Tau) * radius, true);
            at += Vector3.Distance(p[v], p[rims[0][(i + 1) % rims[0].Count]]);
        }
        var flat = new Matrix(all, links);
        flat.Solve(x, new double[all], held, 400);
        flat.Solve(y, new double[all], held, 400);

        // Each triangle on its own, lying flat, and how stiff its sides are.
        var own = new Vector2[triangles * 3];
        var stiff = new double[triangles * 3];
        links.Clear();
        for (int f = 0; f < triangles; f++)
        {
            Vector3 a = p[t[f * 3]], b = p[t[f * 3 + 1]], c = p[t[f * 3 + 2]];
            float ab = MathF.Max(Vector3.Distance(a, b), 1e-6f);
            var e = (b - a) / ab;
            float cx = Vector3.Dot(c - a, e), cy = MathF.Max(((c - a) - e * cx).Length(), 1e-6f);
            (own[f * 3], own[f * 3 + 1], own[f * 3 + 2]) = (Vector2.Zero, new(ab, 0), new(cx, cy));
            for (int i = 0; i < 3; i++)
            {
                Vector2 o = own[f * 3 + (i + 2) % 3], u = own[f * 3 + i] - o, v = own[f * 3 + (i + 1) % 3] - o;
                stiff[f * 3 + i] = Math.Clamp(Vector2.Dot(u, v) / Math.Max(Math.Abs(Geo.Cross(u, v)), 1e-9), 0.05, 20);
                var key = Cage.Edge(t[f * 3 + i], t[f * 3 + (i + 1) % 3]);
                links[key] = links.GetValueOrDefault(key) + stiff[f * 3 + i];
            }
        }
        var system = new Matrix(n, links);
        Array.Resize(ref x, n);
        Array.Resize(ref y, n);
        var pin = new bool[n];
        pin[0] = true;
        for (int round = 0; round < 60; round++)
        {
            double[] bx = new double[n], by = new double[n];
            for (int f = 0; f < triangles; f++)
            {
                double s = 0, c = 0;
                for (int i = 0; i < 3; i++)
                {
                    int a = t[f * 3 + i], b = t[f * 3 + (i + 1) % 3];
                    var o = own[f * 3 + (i + 1) % 3] - own[f * 3 + i];
                    double dx = x[b] - x[a], dy = y[b] - y[a], w = stiff[f * 3 + i];
                    c += w * (o.X * dx + o.Y * dy);
                    s += w * (o.X * dy - o.Y * dx);
                }
                double l = Math.Sqrt(s * s + c * c);
                if (l < 1e-15) (c, s) = (1, 0); else { c /= l; s /= l; }
                for (int i = 0; i < 3; i++)
                {
                    int a = t[f * 3 + i], b = t[f * 3 + (i + 1) % 3];
                    var o = own[f * 3 + (i + 1) % 3] - own[f * 3 + i];
                    double w = stiff[f * 3 + i], rx = (c * o.X - s * o.Y) * w, ry = (s * o.X + c * o.Y) * w;
                    bx[b] += rx; bx[a] -= rx; by[b] += ry; by[a] -= ry;
                }
            }
            system.Solve(x, bx, pin, 60);
            system.Solve(y, by, pin, 60);
        }

        // Up on the monster is up in the picture, where that means anything; otherwise its front is.
        Vector2 up = default, front = default;
        for (int f = 0; f < triangles; f++)
        {
            int a = t[f * 3], b = t[f * 3 + 1], c = t[f * 3 + 2];
            Vector2 u = new((float)(x[b] - x[a]), (float)(y[b] - y[a])), v = new((float)(x[c] - x[a]), (float)(y[c] - y[a]));
            float d = Geo.Cross(u, v);
            if (d <= 0) continue;
            Vector2 Slope(float db, float dc) => new Vector2(db * v.Y - dc * u.Y, dc * u.X - db * v.X) / 2;
            up += Slope(p[b].Y - p[a].Y, p[c].Y - p[a].Y);
            front += Slope(p[b].Z - p[a].Z, p[c].Z - p[a].Z);
        }
        var way = up.Length() > front.Length() * 0.6f ? up : front;
        way = way.Length() > 1e-9f ? Vector2.Normalize(way) : Vector2.UnitY;
        piece.Flat = new Vector2[n];
        // Pictures count from the top, so this also turns the piece over to look right from outside.
        for (int i = 0; i < n; i++) piece.Flat[i] = new Vector2((float)(x[i] * way.Y - y[i] * way.X), -(float)(x[i] * way.X + y[i] * way.Y)) * piece.Chart.Density;
    }

    /// <summary>A symmetric matrix of springs, solved step by step.</summary>
    private sealed class Matrix
    {
        private readonly int[] _start, _to;
        private readonly double[] _weight, _sum;
        public Matrix(int n, Dictionary<(int, int), double> links)
        {
            _start = new int[n + 1];
            _sum = new double[n];
            foreach (var ((a, b), w) in links) { _start[a + 1]++; _start[b + 1]++; _sum[a] += w; _sum[b] += w; }
            for (int i = 0; i < n; i++) _start[i + 1] += _start[i];
            var fill = _start[..n];
            _to = new int[links.Count * 2];
            _weight = new double[links.Count * 2];
            foreach (var ((a, b), w) in links) { (_to[fill[a]], _weight[fill[a]++]) = (b, w); (_to[fill[b]], _weight[fill[b]++]) = (a, w); }
        }
        private void Times(double[] x, double[] y, bool[] held)
        {
            for (int i = 0; i < y.Length; i++)
            {
                if (held[i]) { y[i] = 0; continue; }
                double s = _sum[i] * x[i];
                for (int k = _start[i]; k < _start[i + 1]; k++) s -= _weight[k] * x[_to[k]];
                y[i] = s;
            }
        }
        /// <summary>Conjugate gradients, starting from what x holds. Held values stay.</summary>
        public void Solve(double[] x, double[] b, bool[] held, int rounds)
        {
            int n = b.Length;
            double[] r = new double[n], q = new double[n], z = new double[n];
            Times(x, q, held);
            double rz = 0;
            for (int i = 0; i < n; i++) { if (held[i]) continue; r[i] = b[i] - q[i]; z[i] = r[i] / _sum[i]; rz += r[i] * z[i]; }
            var d = (double[])z.Clone();
            double stop = rz * 1e-10 + 1e-24;
            for (int round = 0; round < rounds && rz > stop; round++)
            {
                Times(d, q, held);
                double dq = 0;
                for (int i = 0; i < n; i++) dq += d[i] * q[i];
                if (dq <= 0) break;
                double step = rz / dq, old = rz;
                rz = 0;
                for (int i = 0; i < n; i++) { x[i] += step * d[i]; r[i] -= step * q[i]; z[i] = held[i] ? 0 : r[i] / _sum[i]; rz += r[i] * z[i]; }
                for (int i = 0; i < n; i++) d[i] = z[i] + rz / old * d[i];
            }
        }
    }

    // ---------------------------------------------------------------- packing

    private static Vector2 Turned(Vector2 p, int turn) => turn switch { 1 => new(-p.Y, p.X), 2 => -p, 3 => new(p.Y, -p.X), _ => p };

    /// <summary>Finds the largest scale at which all pieces fit into the square with a gap between them.</summary>
    private static float Pack(List<Piece> pieces, out float used)
    {
        double area = 0;
        foreach (var p in pieces) for (int f = 0; f < p.Triangles.Count; f += 3) area += Math.Abs(Geo.Cross(p.Flat[p.Triangles[f + 1]] - p.Flat[p.Triangles[f]], p.Flat[p.Triangles[f + 2]] - p.Flat[p.Triangles[f]])) / 2;
        var order = pieces.OrderByDescending(p => { var (a, b) = Box(p, 0); return (b.X - a.X) * (b.Y - a.Y); }).ToList();
        float lo = 0.3f * (float)Math.Sqrt(1 / area), hi = (float)Math.Sqrt(1 / area);
        for (int i = 0; i < 7; i++) { float m = (lo + hi) / 2; if (Try(order, m)) lo = m; else hi = m; }
        if (!Try(order, lo)) throw new InvalidOperationException("The texture pieces do not fit.");
        used = (float)area * lo * lo;
        return lo;
    }

    private static (Vector2 Min, Vector2 Max) Box(Piece p, int turn)
    {
        Vector2 min = new(float.MaxValue), max = new(float.MinValue);
        foreach (var f in p.Flat) { var q = Turned(f, turn); min = Vector2.Min(min, q); max = Vector2.Max(max, q); }
        return (min, max);
    }

    private static bool Try(List<Piece> order, float scale)
    {
        var taken = new bool[Grid * Grid];
        // How many cells to the right are free, so that a whole row of a piece is one question.
        var free = new int[Grid * Grid];
        for (int y = 0; y < Grid; y++) for (int x = 0; x < Grid; x++) free[y * Grid + x] = Grid - x;
        foreach (var piece in order)
        {
            (int Cost, int X, int Y, int Turn) best = (int.MaxValue, 0, 0, 0);
            (List<(int Y, int From, int To)> Runs, Vector2 Min)[] masks = new (List<(int, int, int)>, Vector2)[4];
            for (int turn = 0; turn < (piece.Chart.Upright ? 1 : 4); turn++)
            {
                var (min, max) = Box(piece, turn);
                int w = (int)((max.X - min.X) * scale * Grid) + 1, h = (int)((max.Y - min.Y) * scale * Grid) + 1;
                var runs = Mask(piece, turn, min, scale, w, h);
                masks[turn] = (runs, min);
                // One cell stays free all around.
                for (int y = 1; y + h < Grid && y + h < best.Cost; y++) for (int x = 1; x + w < Grid; x++)
                {
                    int cost = Math.Max(y + h, (x + w) / 2);
                    if (cost >= best.Cost) break;
                    bool fits = true;
                    foreach (var (ry, from, to) in runs) if (free[(y + ry) * Grid + x + from] < to - from) { fits = false; break; }
                    if (fits) { best = (cost, x, y, turn); break; }
                }
            }
            if (best.Cost == int.MaxValue) return false;
            var (mask, corner) = masks[best.Turn];
            piece.Turn = best.Turn;
            piece.At = new Vector2(best.X, best.Y) / (Grid * scale) - corner;
            foreach (var (ry, from, to) in mask)
                for (int y = best.Y + ry - 1; y <= best.Y + ry + 1; y++) for (int x = best.X + from - 1; x < best.X + to + 1; x++) taken[y * Grid + x] = true;
            for (int y = 0; y < Grid; y++) for (int x = Grid - 1, run = 0; x >= 0; x--) free[y * Grid + x] = run = taken[y * Grid + x] ? 0 : run + 1;
        }
        return true;
    }

    private static List<(int, int, int)> Mask(Piece piece, int turn, Vector2 min, float scale, int w, int h)
    {
        var on = new bool[w * h];
        var q = piece.Flat.Select(f => (Turned(f, turn) - min) * scale * Grid).ToArray();
        for (int f = 0; f < piece.Triangles.Count; f += 3)
        {
            Vector2 a = q[piece.Triangles[f]], b = q[piece.Triangles[f + 1]], c = q[piece.Triangles[f + 2]];
            // The triangles are smaller than a cell or not much larger, so their boxes will do.
            Vector2 lo = Vector2.Min(a, Vector2.Min(b, c)), hi = Vector2.Max(a, Vector2.Max(b, c));
            for (int y = (int)lo.Y; y <= Math.Min((int)hi.Y, h - 1); y++) for (int x = (int)lo.X; x <= Math.Min((int)hi.X, w - 1); x++) on[y * w + x] = true;
        }
        var runs = new List<(int, int, int)>();
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            if (!on[y * w + x]) continue;
            int from = x;
            while (x < w && on[y * w + x]) x++;
            runs.Add((y, from, x));
        }
        // Long rows fail first.
        runs.Sort((a, b) => (b.Item3 - b.Item2, a.Item1, a.Item2).CompareTo((a.Item3 - a.Item2, b.Item1, b.Item2)));
        return runs;
    }
}

using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// Takes away the points that are missed least (after Garland and Heckbert). Points never move, they only disappear, so what is
/// left keeps its place in the texture, its normal and its bones. All levels of detail therefore share one texture set.
/// Edges along a texture seam only collapse along the seam.
/// </summary>
public sealed class Simplifier
{
    private readonly Mesh _mesh;
    private readonly int[] _corner, _place;
    private readonly bool[] _gone;
    private readonly List<int>[] _faces;
    private readonly Quadric[] _errors;
    private readonly int[] _stamp;
    private readonly float[] _uvSign;
    private readonly HashSet<int> _open = [];
    private readonly PriorityQueue<(int From, int To, int A, int B), double> _queue = new();
    public int Triangles { get; private set; }

    private struct Quadric
    {
        private double _xx, _xy, _xz, _xw, _yy, _yz, _yw, _zz, _zw, _ww;
        public void Add(Vector3 n, float d, double weight)
        {
            double x = n.X, y = n.Y, z = n.Z, w = d;
            _xx += x * x * weight; _xy += x * y * weight; _xz += x * z * weight; _xw += x * w * weight; _yy += y * y * weight;
            _yz += y * z * weight; _yw += y * w * weight; _zz += z * z * weight; _zw += z * w * weight; _ww += w * w * weight;
        }
        public void Add(in Quadric o)
        {
            _xx += o._xx; _xy += o._xy; _xz += o._xz; _xw += o._xw; _yy += o._yy; _yz += o._yz; _yw += o._yw; _zz += o._zz; _zw += o._zw; _ww += o._ww;
        }
        public readonly double At(Vector3 p)
        {
            double x = p.X, y = p.Y, z = p.Z;
            return x * x * _xx + 2 * x * y * _xy + 2 * x * z * _xz + 2 * x * _xw + y * y * _yy + 2 * y * z * _yz + 2 * y * _yw + z * z * _zz + 2 * z * _zw + _ww;
        }
    }

    /// <param name="care">Per point: how much its shape matters. Joints and faces keep more triangles.</param>
    public Simplifier(Mesh mesh, float[] care)
    {
        _mesh = mesh;
        _corner = [.. mesh.Corners];
        _place = [.. mesh.Places];
        Triangles = mesh.Triangles;
        _gone = new bool[Triangles];
        _uvSign = new float[Triangles];
        _faces = new List<int>[mesh.Points.Length];
        for (int i = 0; i < _faces.Length; i++) _faces[i] = [];
        _errors = new Quadric[mesh.Points.Length];
        _stamp = new int[mesh.Points.Length];
        var edges = new Dictionary<(int, int), (int Count, int Face, int PlaceA, int PlaceB, bool Seam)>();
        for (int f = 0; f < Triangles; f++)
        {
            _uvSign[f] = MathF.Sign(UvArea(_place[f * 3], _place[f * 3 + 1], _place[f * 3 + 2]));
            var normal = Normal(f, out float area);
            for (int i = 0; i < 3; i++)
            {
                int a = _corner[f * 3 + i], b = _corner[f * 3 + (i + 1) % 3];
                _faces[a].Add(f);
                _errors[a].Add(normal, -Vector3.Dot(normal, mesh.Points[a]), area / 3 * care[a]);
                var key = Cage.Edge(a, b);
                int pa = _place[f * 3 + i], pb = _place[f * 3 + (i + 1) % 3];
                if (a > b) (pa, pb) = (pb, pa);
                edges[key] = edges.TryGetValue(key, out var e) ? (e.Count + 1, f, pa, pb, e.PlaceA != pa || e.PlaceB != pb) : (1, f, pa, pb, false);
            }
        }
        foreach (var ((a, b), e) in edges)
        {
            if (e.Count == 1) { _open.Add(a); _open.Add(b); }
            if (e.Count == 1 || e.Seam)
            {
                // An upright wall along the edge holds the seam in its place.
                var along = mesh.Points[b] - mesh.Points[a];
                var wall = Geo.Unit(Vector3.Cross(along, Normal(e.Face, out _)));
                double weight = along.LengthSquared() * (e.Count == 1 ? 2 : 0.35);
                _errors[a].Add(wall, -Vector3.Dot(wall, mesh.Points[a]), weight);
                _errors[b].Add(wall, -Vector3.Dot(wall, mesh.Points[b]), weight);
            }
        }
        foreach (var (a, b) in edges.Keys) { Offer(a, b); Offer(b, a); }
    }

    private float UvArea(int a, int b, int c) => Geo.Cross(_mesh.Uvs[b] - _mesh.Uvs[a], _mesh.Uvs[c] - _mesh.Uvs[a]);

    private Vector3 Normal(int f, out float area)
    {
        Vector3 a = _mesh.Points[_corner[f * 3]], b = _mesh.Points[_corner[f * 3 + 1]], c = _mesh.Points[_corner[f * 3 + 2]], n = Vector3.Cross(b - a, c - a);
        float l = n.Length();
        area = l / 2;
        return l > 1e-14f ? n / l : Vector3.UnitY;
    }

    private void Offer(int from, int to)
    {
        if (_open.Contains(from) && !_open.Contains(to)) return;
        var sum = _errors[from];
        sum.Add(_errors[to]);
        // A little for length and for bent normals, so that flat places are thinned out evenly.
        double cost = Math.Max(0, sum.At(_mesh.Points[to])), length = Vector3.DistanceSquared(_mesh.Points[from], _mesh.Points[to]);
        cost += length * length * 2e-4 + length * length * Math.Max(0, 1 - Vector3.Dot(_mesh.Normals[from], _mesh.Normals[to])) * 0.02;
        _queue.Enqueue((from, to, _stamp[from], _stamp[to]), cost);
    }

    /// <summary>Goes on until so many triangles are left, or nothing can be taken away without harm.</summary>
    public void Reduce(int target)
    {
        while (Triangles > target && _queue.TryDequeue(out var c, out _))
            if (_stamp[c.From] == c.A && _stamp[c.To] == c.B) Collapse(c.From, c.To);
    }

    private bool Collapse(int from, int to)
    {
        Span<(int, int)> map = stackalloc (int, int)[4];
        int maps = 0, dead = 0;
        foreach (int f in _faces[from])
        {
            int i = Index(f, from), j = Index(f, to);
            if (j < 0) continue;
            if (++dead > 2) return false;
            map[maps++] = (_place[f * 3 + i], _place[f * 3 + j]);
        }
        if (dead == 0 || dead == 1 && !(_open.Contains(from) && _open.Contains(to))) return false;
        if (dead == 2 && _open.Contains(from)) return false;
        if (maps == 2 && map[0].Item1 == map[1].Item1 && map[0].Item2 != map[1].Item2) return false;
        // Two sheets must not get stuck together.
        var ring = new HashSet<int>();
        foreach (int f in _faces[from]) for (int i = 0; i < 3; i++) ring.Add(_corner[f * 3 + i]);
        var shared = new HashSet<int>();
        foreach (int f in _faces[to]) for (int i = 0; i < 3; i++) { int v = _corner[f * 3 + i]; if (v != from && v != to && ring.Contains(v)) shared.Add(v); }
        if (shared.Count != dead) return false;

        foreach (int f in _faces[from])
        {
            if (Index(f, to) >= 0) continue;
            int i = Index(f, from), place = Find(_place[f * 3 + i], map[..maps]);
            if (place < 0) return false;
            Vector3 b = _mesh.Points[_corner[f * 3 + (i + 1) % 3]], c = _mesh.Points[_corner[f * 3 + (i + 2) % 3]], p = _mesh.Points[to];
            var before = Normal(f, out _);
            var after = Vector3.Cross(b - p, c - p);
            float size = after.Length(), longest = MathF.Max(Vector3.DistanceSquared(b, c), MathF.Max(Vector3.DistanceSquared(b, p), Vector3.DistanceSquared(c, p)));
            if (size < longest * 0.03f || Vector3.Dot(before, after) < size * 0.35f) return false;
            // Nor may it look against the normals of its corners.
            var looks = _mesh.Normals[to] + _mesh.Normals[_corner[f * 3 + (i + 1) % 3]] + _mesh.Normals[_corner[f * 3 + (i + 2) % 3]];
            if (Vector3.Dot(after, looks) < size * 0.3f && Vector3.Dot(after / size, looks) < Vector3.Dot(before, looks)) return false;
            // The triangle must not turn over in the texture either.
            float uv = UvArea(place, _place[f * 3 + (i + 1) % 3], _place[f * 3 + (i + 2) % 3]);
            if (uv * _uvSign[f] < 1e-9f) return false;
        }

        foreach (int f in _faces[from])
        {
            int i = Index(f, from);
            if (Index(f, to) >= 0)
            {
                _gone[f] = true;
                Triangles--;
                for (int k = 0; k < 3; k++) if (_corner[f * 3 + k] != from) _faces[_corner[f * 3 + k]].Remove(f);
                continue;
            }
            _place[f * 3 + i] = Find(_place[f * 3 + i], map[..maps]);
            _corner[f * 3 + i] = to;
            _faces[to].Add(f);
        }
        _faces[from].Clear();
        _stamp[from] = -1;
        _errors[to].Add(_errors[from]);
        // What a neighbour could do has changed too, even though its error has not.
        var around = new SortedSet<int>();
        foreach (int f in _faces[to]) for (int i = 0; i < 3; i++) around.Add(_corner[f * 3 + i]);
        foreach (int v in around) _stamp[v]++;
        foreach (int v in around)
            foreach (int n in Neighbours(v)) { Offer(v, n); if (!around.Contains(n)) Offer(n, v); }
        return true;

        static int Find(int place, Span<(int, int)> map) { foreach (var (a, b) in map) if (a == place) return b; return -1; }
    }

    private SortedSet<int> Neighbours(int v)
    {
        var found = new SortedSet<int>();
        foreach (int f in _faces[v]) for (int i = 0; i < 3; i++) if (_corner[f * 3 + i] != v) found.Add(_corner[f * 3 + i]);
        return found;
    }

    private int Index(int f, int v) => _corner[f * 3] == v ? 0 : _corner[f * 3 + 1] == v ? 1 : _corner[f * 3 + 2] == v ? 2 : -1;

    /// <summary>What is left now, without the points nobody uses.</summary>
    public Mesh Take()
    {
        var points = new Dictionary<int, int>();
        var places = new Dictionary<int, int>();
        List<int> corners = [], uvs = [];
        for (int f = 0; f < _gone.Length; f++)
        {
            if (_gone[f]) continue;
            for (int i = 0; i < 3; i++) { corners.Add(Number(points, _corner[f * 3 + i])); uvs.Add(Number(places, _place[f * 3 + i])); }
        }
        return new()
        {
            Points = [.. points.Keys.Select(i => _mesh.Points[i])], Normals = [.. points.Keys.Select(i => _mesh.Normals[i])], Grips = [.. points.Keys.Select(i => _mesh.Grips[i])],
            Uvs = [.. places.Keys.Select(i => _mesh.Uvs[i])], Corners = [.. corners], Places = [.. uvs],
        };
        static int Number(Dictionary<int, int> map, int key) { if (!map.TryGetValue(key, out int n)) map[key] = n = map.Count; return n; }
    }
}

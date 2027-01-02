using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// Sculpts one alien, or one of the old ones. All of them are a trunk made of rings with holes in it, and stalks that grow out of the holes: a leg, an arm,
/// a feeler, a fin and a snout are the same thing with other measures. What makes each one is in .Takes, .Lasher and .Old, the skin in .Dress.
/// </summary>
internal sealed partial class AlienMaker
{
    private static readonly Vector3 X = Vector3.UnitX, Y = Vector3.UnitY, Z = Vector3.UnitZ;
    private static Vector2 V(float a, float b) => new(a, b);
    private static Vector2 V(float a) => new(a);

    private readonly Recipe _recipe;
    private readonly Clay _clay = new() { Floor = 0 };
    private readonly Skeleton _bones = new();
    private readonly Cage _cage = new();
    private readonly Dictionary<string, string[]> _zones = [];
    private readonly List<Part> _hard = [];
    private readonly List<Mark> _marks = [];
    /// <summary>Lines along which the flesh of the limbs runs.</summary>
    private readonly List<(Vector3 A, Vector3 B, float Radius)> _grain = [];
    /// <summary>Two rows of suckers under each stretch of a tentacle.</summary>
    private readonly List<Suckers> _suckers = [];
    private readonly Dictionary<string, Vector3> _landmarks = [];
    private readonly uint _seed;
    private readonly float _thick, _body, _long, _mouthSize, _eyes, _spikes, _feelers = 1, _growing = 1, _shag = 1;
    /// <summary>Inside the mouth: 0 on the skin, 1 behind the lips.</summary>
    private Func<Vector3, float> _inside = _ => 0;
    /// <summary>How brightly the throat glows.</summary>
    private Func<Vector3, float> _throat = _ => 0;
    /// <summary>Where the hard shell is, from 0 to 1.</summary>
    private Func<Vector3, float> _shell = _ => 0;
    private Func<Vector3, Vector2> _growth = _ => default;
    private Func<Vector3, bool>? _belts;
    private float _top;
    private Func<Vector3, float> _care = _ => 1;
    private int[] _budget = [5200, 2400, 900, 280];

    public AlienMaker(Recipe recipe)
    {
        _recipe = recipe;
        _seed = (uint)Rng.For(recipe.Seed, "skin").Next();
        // A small, private difference per seed. Seed 1 with nothing changed is the design itself.
        var random = Rng.For(recipe.Seed, "proportions");
        float Way(string key, float by, float vary) { float v = MathF.Pow(1 + by, recipe[key]); return recipe.Seed == 1 ? v : v * (1 + random.Signed() * vary); }
        float size = MathF.Log2(recipe[Body.Height] / recipe.Design.Height);
        (_thick, _body, _long) = (Way("bulk", 0.22f, 0.07f) * MathF.Pow(1.06f, size), Way("body", 0.14f, 0.05f), Way("limbs", 0.18f, 0.05f));
        (_mouthSize, _eyes, _spikes) = (Way("mouth", 0.25f, 0.08f), Way("eyes", 0.35f, 0.12f), Way("spikes", 0.5f, 0.15f));
        if (recipe.Body is "old" or "deep") _feelers = Way("feelers", 0.3f, 0.08f);
        if (recipe.Body == "beast") (_growing, _shag) = (Way("growth", 0.25f, 0.10f), Way("shag", 0.5f, 0.12f));
    }

    public Sculpture Make()
    {
        _bones.Add("Root", null, default, new(0, 0.1f, 0));
        switch (_recipe.Take) { case "gaper": Gaper(); break; case "lasher": Lasher(); break; case "mauler" or "mauler" + Beast.Machine or "mauler" + Beast.War: Mauler(); break; case "brinemaw" or "brinemaw" + Deep.Wide: Brinemaw(); break; case "ironback" or "ironback" + Iron.Longtail: Ironback(); break; case "shade": Shade(); break; case "hollow": Hollow(); break; case "siren": Siren(); break; case "vardik": Vardik(); break; case "veloran": Veloran(); break; case "drifter": Drifter(); break; case "dreamer": Dreamer(); break; case "brood": Brood(); break; case "thicket": Thicket(); break; default: Tripod(); break; }
        _cage.Tidy();
        foreach (var b in _bones.Bones) _zones["bone:" + b.Name] = [b.Name];
        var skin = _finish ?? Skin();
        var parts = new List<Part>
        {
            new() { Name = "body", Slot = Slot.Skin, Skin = _clay.Distance, Cage = _cage, Finish = skin, Budget = _budget, Rounds = 12, Relax = 0.45f, SoftWeights = 7, Care = p => _care(p) + 2.5f * NearEye(p), Pull = p => 1 + 1.0f * NearEye(p) },
        };
        parts.AddRange(_hard);
        parts.AddRange(Lids(skin));
        // What has many eyes pays for their lids with triangles of its body: 6000 for all of it is the limit.
        int over = parts.Sum(p => p.Budget[0]) - 5920;
        if (over > 0) _budget[0] -= over;
        float top = _top;
        for (int i = -6; i <= 6; i++) top = MathF.Max(top, Clay.Touch(_clay.Distance, new(0, 0.8f, i * 0.12f), Y, 4).Y);
        return new() { Skeleton = _bones, Parts = parts, Zones = _zones, Distances = [15, 34, 75, 400], Scale = _recipe[Body.Height] / top, Landmarks = _landmarks, Glows = _recipe["glow"] > 0, Waterline = _afloat };
    }

    // ---------------------------------------------------------------- stalks

    private enum End { Point, Foot, Open }

    /// <summary>A limb of any kind: its joints, how wide and how thick it is at each, and what it ends in.</summary>
    private sealed class Stalk
    {
        public required string Name;
        /// <summary>One for each stretch between two joints.</summary>
        public required string[] Bones;
        public required string Parent;
        public required Vector3[] Joints;
        public required Vector2[] Sizes;
        /// <summary>The direction of the first number of each size.</summary>
        public Vector3 Wide = Vector3.UnitX;
        /// <summary>Rings between the joints, for each stretch.</summary>
        public required int[] Rows;
        public End End;
        public float Melt = 0.14f, Density = 1;
        /// <summary>Strands of muscle that can be told apart, from 0 to 1.</summary>
        public float Muscle;
        public Vector2 Foot;
        /// <summary>Half the height of the foot.</summary>
        public float Instep = 0.15f;
        /// <summary>Two texture pieces that meet at the first joint, for a limb that folds back there.</summary>
        public bool Split;
        /// <summary>The side on which it has suckers, if it has any.</summary>
        public Vector3? Suckers;
    }

    private void Grow(Stalk s, int[] hole)
    {
        int n = s.Joints.Length;
        float r0 = MathF.Max(s.Sizes[0].X, s.Sizes[0].Y);
        for (int i = 0; i + 1 < n; i++) _bones.Add(s.Bones[i], i == 0 ? s.Parent : s.Bones[i - 1], s.Joints[i], s.Joints[i + 1]);
        _zones[s.Name] = [s.Parent, .. s.Bones];

        for (int i = 0; i < n; i++) _top = MathF.Max(_top, s.Joints[i].Y + s.Sizes[i].Y * 0.9f);

        // Flesh.
        var l = _clay.Limb(s.Name, s.Joints[0], r0 * 1.1f, r0 * 2.4f, s.Melt, 0.012f);
        for (int i = 0; i + 1 < n; i++)
        {
            Vector3 a = s.Joints[i], b = s.Joints[i + 1], way = Geo.Unit(b - a), wide = Geo.Across(s.Wide, way), deep = Vector3.Cross(way, wide);
            Vector2 ra = s.Sizes[i], rb = s.Sizes[i + 1], rm = (ra + rb) / 2;
            float core = 1 - 0.2f * s.Muscle;
            l.Tube(a, b, ra * core, rm * (core - 0.04f * s.Muscle), rb * Geo.Lerp(1, 0.94f, s.Muscle), wide, i == 0 ? 0.05f : MathF.Min(ra.X, ra.Y) * 0.5f);
            if (s.Muscle > 0)
            {
                // Strands around the bone, each at another height so that they do not look turned on a lathe.
                const int strands = 5;
                for (int k = 0; k < strands; k++)
                {
                    float turn = (k + 0.3f * i) * MathF.Tau / strands, high = 0.10f * (k % 3);
                    Vector3 Off(Vector2 r, float f) => (wide * (MathF.Cos(turn) * r.X) + deep * (MathF.Sin(turn) * r.Y)) * f;
                    float ma = MathF.Min(ra.X, ra.Y), mb = MathF.Min(rb.X, rb.Y), mm = (ma + mb) / 2;
                    l.Tube(Vector3.Lerp(a, b, high * 0.6f) + Off(ra, 0.5f), Vector3.Lerp(a, b, 0.80f + high * 0.7f) + Off(rb, 0.52f), ma * 0.40f, mm * 0.60f * s.Muscle, mb * 0.30f, mm * 0.16f, Off(rm, 0.24f));
                }
            }
            if (s.Suckers is { } under) _suckers.Add(new(a, b, Geo.Across(under, way), MathF.Max(ra.X, ra.Y), MathF.Max(rb.X, rb.Y)));
            _grain.Add((a, b, MathF.Max(MathF.Max(ra.X, rb.X), MathF.Max(ra.Y, rb.Y))));
        }
        if (s.End == End.Foot)
        {
            var at = s.Joints[^1];
            l.Oval(new(at.X, s.Instep * 0.10f / 0.15f, at.Z), new(s.Foot.X, s.Instep, s.Foot.Y), 0.12f * s.Instep / 0.15f);
        }

        // Cage. The first ring decides how the others are turned, so that nothing gets twisted.
        var c = _cage;
        int chart = c.Chart(s.Name, s.Density), zone = c.Zone(s.Name);
        var middle = hole.Aggregate(Vector3.Zero, (sum, h) => sum + c.Points[h]) / hole.Length;
        Vector3 first = Geo.Unit(s.Joints[1] - s.Joints[0]), front = Geo.Across(c.Points[hole[0]] - middle, first), side = Vector3.Cross(first, front);
        int sides = hole.Length;
        float[] angle = [.. hole.Select(h => { var d = c.Points[h] - middle; return MathF.Atan2(Vector3.Dot(d, side), Vector3.Dot(d, front)); })];
        // Which way round the hole goes. Measured by its area, because a limb may leave it at a very flat angle.
        var area = Vector3.Zero;
        for (int i = 0; i < sides; i++) area += Vector3.Cross(c.Points[hole[i]] - middle, c.Points[hole[(i + 1) % sides]] - middle);
        float sign = Vector3.Dot(area, first) >= 0 ? 1 : -1, sin = 0, cos = 0;
        for (int i = 0; i < sides; i++) { float d = angle[i] - sign * i * MathF.Tau / sides; sin += MathF.Sin(d); cos += MathF.Cos(d); }
        float phase = MathF.Atan2(sin, cos);
        Vector2[] ways = [.. Enumerable.Range(0, sides).Select(i => { float a = phase + sign * i * MathF.Tau / sides; return V(MathF.Cos(a), MathF.Sin(a)); })];

        int cut = Enumerable.Range(0, sides).MinBy(i => Vector3.Dot(front * ways[i].X + side * ways[i].Y, new(-s.Joints[0].X * 2, -0.2f, -0.6f)) * -1);
        var last = hole;
        var facing = first;
        int[] Put(Vector3 at, Vector3 way, float from)
        {
            // Carries the frame along the bend.
            if (Vector3.Dot(facing, way) > -0.99f) { var q = Quaternion.Normalize(new Quaternion(Vector3.Cross(facing, way), 1 + Vector3.Dot(facing, way))); front = Vector3.Transform(front, q); side = Vector3.Transform(side, q); }
            facing = way;
            var ring = c.Ring(at, front, side, ways, l.Distance, from);
            c.Join(last, ring, _ => (chart, zone));
            c.Cut(last[cut], ring[cut]);
            return last = ring;
        }
        for (int i = 0; i + 1 < n; i++)
        {
            Vector3 a = s.Joints[i], b = s.Joints[i + 1], way = Geo.Unit(b - a);
            float ra = MathF.Max(s.Sizes[i].X, s.Sizes[i].Y), rb = MathF.Max(s.Sizes[i + 1].X, s.Sizes[i + 1].Y);
            if (i == 1 && s.Split) chart = c.Chart("lower " + s.Name, s.Density);
            float from = i == 0 ? 0.30f : 0, to = i + 2 == n && s.End == End.Foot ? 0.72f : 1;
            for (int k = 1; k <= s.Rows[i]; k++) { float t = from + (to - from) * k / (s.Rows[i] + 1f); Put(Vector3.Lerp(a, b, t), way, Geo.Lerp(ra, rb, t) * 2.2f); }
            if (i + 2 < n) Put(b, Geo.Unit(way + Geo.Unit(s.Joints[i + 2] - b)), rb * 2.2f);
        }
        var end = s.Joints[^1];
        if (s.End == End.Foot)
        {
            float wide = MathF.Max(s.Foot.X, s.Foot.Y) * 2;
            Put(new(end.X, 0.15f, end.Z), -Y, wide);
            var ground = Put(new(end.X, 0.02f, end.Z), -Y, wide);
            int sole = c.Chart("sole " + s.Name, 0.6f);
            Pieces.Close(c, ground, sole, zone);
        }
        else if (s.End == End.Point)
        {
            var way = Geo.Unit(end - s.Joints[^2]);
            // Rotated so that the strip that closes the tip meets the cut.
            var tip = Put(end + way * MathF.Min(s.Sizes[^1].X, s.Sizes[^1].Y) * 0.4f, way, MathF.Max(s.Sizes[^1].X, s.Sizes[^1].Y) * 2.5f);
            Pieces.Close(c, [.. Enumerable.Range(0, sides).Select(i => tip[(i + cut) % sides])], chart, zone);
        }
        _open = last;
    }
    private int[] _open = [];

    // ---------------------------------------------------------------- trunk

    /// <summary>The points around a hole that is two quads wide and two high, in order.</summary>
    private static int[] Hole(int[][] rows, int row, int column)
    {
        int n = rows[0].Length;
        int P(int r, int c) => rows[row + r][(column + c + n) % n];
        return [P(-1, -1), P(-1, 0), P(-1, 1), P(0, 1), P(1, 1), P(1, 0), P(1, -1), P(0, -1)];
    }

    /// <summary>Joins the rings of a trunk and leaves out the holes.</summary>
    private void Shell(int[][] rows, (int Row, int Column)[] holes, Func<int, int, int> chart, int zone, Func<int, int, int>? zones = null)
    {
        int n = rows[0].Length;
        for (int r = 0; r + 1 < rows.Length; r++)
        {
            int row = r;
            _cage.Join(rows[r], rows[r + 1], i => holes.Any(h => (row == h.Row || row == h.Row - 1) && (i == (h.Column + n) % n || i == (h.Column - 1 + n) % n)) ? null : (chart(row, i), zones?.Invoke(row, i) ?? zone));
        }
    }

    /// <summary>A pocket that goes in from a rim, to be laid over clay that was carved out.</summary>
    /// <param name="at">Where point i lies at depth t, both from the rim.</param>
    private void Pocket(int[] rim, float[] depths, Func<int, float, Vector3> at, int wide, int deep, int chart, Func<int, int> zone, int bottom, string name = "mouth")
    {
        var last = rim;
        foreach (float t in depths)
        {
            int[] ring = [.. Enumerable.Range(0, rim.Length).Select(i => _cage.Add(at(i, t)))];
            _cage.Join(last, ring, i => (chart, zone(i)));
            _cage.Cut(last[0], ring[0]);
            last = ring;
        }
        // A deep cup does not lie flat: its wall is slit open and its bottom is a piece of its own.
        Pieces.Lid(_cage, last, wide, deep, p => p, _cage.Chart("bottom of the " + name, 0.8f), bottom);
    }

    /// <summary>A short tube that ends in a round mouth: thick lips, teeth all around that point inward, and a throat.</summary>
    /// <param name="lip">Radius of the opening.</param>
    /// <param name="deep">How far one can look in.</param>
    private void Maw(string name, string bone, string parent, Vector3 root, Vector3 lips, float lip, Vector2 size, int[] hole, int rows, float melt, float deep)
    {
        var c = _cage;
        bool snout = name == "snout";
        string teeth = snout ? "" : name + " ";
        Vector3 way = Geo.Unit(lips - root), up = Geo.Across(Y, way), side = snout ? X : Geo.Unit(Vector3.Cross(up, way));
        Grow(new() { Name = name, Bones = [bone], Parent = parent, Joints = [root, lips], Sizes = [size, V(lip * 1.42f)], Rows = [rows], End = End.Open, Melt = melt, Density = 1.3f }, hole);
        // Thick lips, and the throat carved out behind them.
        for (int i = 0; i < 9; i++)
        {
            float a = i * MathF.Tau / 9, z = (i + 1) * MathF.Tau / 9;
            Vector3 L(float q) => lips - way * 0.02f + (side * MathF.Sin(q) + up * MathF.Cos(q)) * lip * 1.12f;
            _clay[name].Tube(L(a), L(z), lip * 0.36f, lip * 0.44f, lip * 0.36f, 0.04f);
        }
        var throat = new Lump(snout ? lips - way * 0.55f * _body : lips - way * (deep - 0.4f * lip), lips + way * 0.4f, V(lip * 0.7f), V(lip * 0.84f), V(lip * 0.95f), side, 0.05f);
        _clay.Carve(throat);
        int inside = c.Chart(snout ? "mouth" : name + " inside", 0.8f), zone = Zone(snout ? "throat" : name + " throat", bone);
        var open = _open;
        Vector3[] rim = [.. open.Select(i => c.Points[i])];
        foreach (var (i, p) in open.Zip(rim)) { var off = Geo.Across(p - lips, way); c.Points[i] = lips + way * lip * 0.30f + off * lip * 1.15f; }
        Vector3[] spokes = [.. rim.Select(p => Geo.Across(p - lips, way))];
        Pocket(open, [0.1f, 0.5f, 1], (i, d) => lips + way * (lip * 0.1f - d * deep) + spokes[i] * lip * Geo.Lerp(0.86f, 0.66f, d), 2, 2, inside, _ => zone, zone, snout ? "mouth" : name);
        var (insides, throats, body) = (_inside, _throat, _body);
        float In(Vector3 p) => Geo.Smooth(0.03f, 0.008f, throat.Distance(p)) * Geo.Smooth(lip * 0.35f, -lip * 0.25f, Vector3.Dot(p - lips, way)) * (snout ? 1 : Geo.Smooth(lip * 1.6f, lip * 1.2f, Geo.ToSegment(p, lips - way * deep, lips)));
        _inside = p => MathF.Max(insides(p), In(p));
        _throat = p => MathF.Max(throats(p), In(p) * Geo.Smooth(-0.05f, snout ? -0.30f * body : -deep * 0.9f, Vector3.Dot(p - lips, way)) * (snout ? 1 : 0.55f));
        for (int i = 0; i < 9; i++)
        {
            float a = (i + 0.5f) * MathF.Tau / 9;
            var spoke = side * MathF.Sin(a) + up * MathF.Cos(a);
            Spike($"{teeth}tooth {i + 1}", Slot.Teeth, bone, lips + spoke * lip * 0.96f - way * 0.02f, lips + spoke * lip * 0.75f + way * (snout ? 0.05f : lip * 0.45f), lips + spoke * lip * (0.75f - 0.42f * _spikes) + way * (snout ? -0.01f : lip * 0.12f), snout ? 0.034f * _mouthSize : lip * 0.21f, 2, 4, [8, 4, 0, 0], Tooth(), 1.4f);
        }
    }

    private int Zone(string name, params string[] bones) { _zones[name] = bones; return _cage.Zone(name); }
    /// <param name="limb">The limb whose skin is meant, or nothing for the nearest one.</param>
    private Vector3 OnSkin(Vector3 p, string? limb = null) => Clay.Settle(limb is null ? _clay.Distance : _clay[limb].Distance, p, 12);
    private Vector3 Outward(Vector3 p) => Geo.Unit(Clay.Slope(_clay.Distance, p, 0.03f));
}

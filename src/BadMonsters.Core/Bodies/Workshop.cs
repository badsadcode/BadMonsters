using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// Machine parts that any monster can wear. A maker gives it its skeleton and its list of parts, says where things go, and gets
/// steel, hoses and pistons that follow the bones. None of it knows what kind of body it is bolted to.
/// </summary>
/// <param name="look">How all of its steel looks. Single pieces change that for themselves.</param>
internal sealed class Workshop(Skeleton bones, Dictionary<string, string[]> zones, List<Part> parts, Steel look, uint seed)
{
    /// <summary>How the bones of the two halves of a piston begin. They end in the same number.</summary>
    public const string Barrel = "Piston", Rod = "Rod", Saw = "Saw";
    /// <summary>Whether a bone is a machine part on a limb, and no hand or foot that it could stand on.</summary>
    public static bool Is(string bone) => bone.StartsWith(Barrel) || bone.StartsWith(Rod) || bone.StartsWith(Saw);
    private static readonly Vector3 X = Vector3.UnitX, Y = Vector3.UnitY, Z = Vector3.UnitZ;
    private int _pistons;
    private readonly List<Func<Vector3, bool>> _covers = [];
    /// <summary>Whether a hammered plate or a strap lies over a place on the body, or so near that hair would lie on it.</summary>
    public bool Covers(Vector3 p) { foreach (var c in _covers) if (c(p)) return true; return false; }

    private uint Own(string name) => seed + (uint)(name.Length * 11 + name[^1] * 5 + name[0]);
    private Part Put(string name, string bone, Cage c, Func<Vector3, float> shape, int[] budget, Func<Steel, Steel>? change, int finer = 0, Func<Vector3, float>? solid = null, Func<Vector3, float>? edges = null)
    {
        var steel = look with { Shape = edges ?? solid ?? shape, Seed = Own(name), Corners = edges is null };
        var part = new Part { Name = name, Slot = Slot.Steel, Skin = shape, Solid = solid, Cage = c, Budget = budget, Finer = finer, Rounds = finer == 0 ? 0 : 1, Relax = 0, SoftWeights = 0, Finish = change?.Invoke(steel) ?? steel };
        parts.Add(part);
        return part;
    }
    private static (Vector3 Side, Vector3 Up) Frame(Vector3 axis, Vector3? wide = null) { var side = Geo.Across(wide ?? (MathF.Abs(axis.X) < 0.8f ? X : Z), axis); return (side, Vector3.Cross(axis, side)); }

    /// <summary>Bolts in a circle.</summary>
    public static (Vector3, Vector3, float)[] Ring(Vector3 at, Vector3 axis, float far, int count, float radius, float turn = 0)
    {
        var (side, up) = Frame(Geo.Unit(axis));
        return [.. Enumerable.Range(0, count).Select(i => { float a = turn + i * MathF.Tau / count; return (at + (side * MathF.Cos(a) + up * MathF.Sin(a)) * far, Geo.Unit(axis), radius); })];
    }

    // ---------------------------------------------------------------- made on a lathe

    /// <summary>Anything round: drums, cuffs, pipes, hubs. The outline is turned around the axis and may come back inside, as in a pipe.</summary>
    /// <param name="outline">How far along the axis, and how far from it.</param>
    /// <param name="flat">How much thinner it is across <paramref name="wide"/>.</param>
    public Part Turned(string name, string bone, Vector3 at, Vector3 axis, (float Along, float Far)[] outline, int sides, int[] budget, Func<Steel, Steel>? change = null, float density = 1.1f, Vector3? wide = null, float flat = 1, bool start = true, bool end = true)
    {
        axis = Geo.Unit(axis);
        var (side, up) = Frame(axis, wide);
        Vector2[] shape = [new(outline[0].Along, 0), .. outline.Select(o => new Vector2(o.Along, o.Far)), new(outline[^1].Along, 0)];
        float Distance(Vector3 p)
        {
            var d = p - at;
            return Inside(shape, new(Vector3.Dot(d, axis), new Vector2(Vector3.Dot(d, side), Vector3.Dot(d, up) / flat).Length())) * MathF.Min(1, flat);
        }
        var c = new Cage();
        int zone = c.Zone("bone:" + bone), chart = -1, count = 0;
        bool? disc = null;
        int[]? last = null;
        for (int i = 0; i < outline.Length; i++)
        {
            var o = outline[i];
            int[] ring = [.. Pieces.Around(sides).Select(w => c.Add(at + axis * o.Along + (side * w.X + up * w.Y * flat) * o.Far))];
            if (last is null) { if (start) Pieces.Close(c, ring, c.Chart("start of " + name, density), zone); }
            else
            {
                // The side of a drum and its face are pieces of their own.
                bool now = MathF.Abs(o.Far - outline[i - 1].Far) > MathF.Abs(o.Along - outline[i - 1].Along) * 1.05f;
                if (now != disc || now) (chart, disc) = (c.Chart(count++ == 0 ? name : $"{name}, piece {count}", density), now);
                int here = chart;
                c.Join(last, ring, _ => (here, zone));
                c.Cut(last[0], ring[0]);
            }
            last = ring;
        }
        if (end) Pieces.Close(c, last!, c.Chart("end of " + name, density), zone);
        return Put(name, bone, c, Distance, budget, change);
    }

    /// <summary>How far a point is from a closed outline, less than 0 inside.</summary>
    private static float Inside(Vector2[] shape, Vector2 p)
    {
        float least = float.MaxValue;
        bool inside = false;
        for (int i = 0, j = shape.Length - 1; i < shape.Length; j = i++)
        {
            Vector2 a = shape[j], ab = shape[i] - a, ap = p - a;
            // The line on the axis itself is no surface.
            if (a.Y != 0 || shape[i].Y != 0) least = MathF.Min(least, (ap - ab * Geo.Clamp01(Vector2.Dot(ap, ab) / MathF.Max(1e-12f, ab.LengthSquared()))).LengthSquared());
            if (shape[i].Y > p.Y != a.Y > p.Y && p.X < (a.X - shape[i].X) * (p.Y - shape[i].Y) / (a.Y - shape[i].Y) + shape[i].X) inside = !inside;
        }
        return MathF.Sqrt(least) * (inside ? -1 : 1);
    }

    // ---------------------------------------------------------------- cut from bars and sheets

    /// <summary>A bar with four faces and blunt edges between two points.</summary>
    /// <param name="wide">Direction of the first number of each size. Sizes are from the middle out.</param>
    public Part Beam(string name, string bone, Vector3 a, Vector3 b, Vector3 wide, Vector2 start, Vector2 end, float blunt, int[] budget, Func<Steel, Steel>? change = null, float density = 1.1f)
    {
        float length = Vector3.Distance(a, b);
        var axis = (b - a) / length;
        var (side, up) = Frame(axis, wide);
        float Distance(Vector3 p)
        {
            var d = p - a;
            float z = Vector3.Dot(d, axis), x = MathF.Abs(Vector3.Dot(d, side)), y = MathF.Abs(Vector3.Dot(d, up));
            var s = Vector2.Lerp(start, end, Geo.Clamp01(z / length));
            return MathF.Max(MathF.Max(MathF.Max(x - s.X, y - s.Y), (x + y - s.X - s.Y + blunt) * 0.7071f), MathF.Max(-z, z - length));
        }
        var c = new Cage();
        int zone = c.Zone("bone:" + bone), chart = c.Chart(name, density);
        int[] Corners(Vector3 at, Vector2 s) => [.. new Vector2[] { new(s.X, s.Y - blunt), new(s.X - blunt, s.Y), new(blunt - s.X, s.Y), new(-s.X, s.Y - blunt), new(-s.X, blunt - s.Y), new(blunt - s.X, -s.Y), new(s.X - blunt, -s.Y), new(s.X, blunt - s.Y) }.Select(q => c.Add(at + side * q.X + up * q.Y))];
        int[] first = Corners(a, start), last = Corners(b, end);
        c.Join(first, last, _ => (chart, zone));
        c.Cut(first[0], last[0]);
        Pieces.Close(c, first, c.Chart("start of " + name, density), zone);
        Pieces.Close(c, last, c.Chart("end of " + name, density), zone);
        return Put(name, bone, c, Distance, budget, change);
    }

    private static readonly Vector2[] Oblong = [new(0.74f, -0.5f), new(1, -0.34f), new(1, 0.34f), new(0.74f, 0.5f), new(-0.74f, 0.5f), new(-1, 0.34f), new(-1, -0.34f), new(-0.74f, -0.5f)];
    /// <summary>A plate that is bent to fit what it lies on, with a bolt in each corner.</summary>
    /// <param name="inside">A point inside of the body, below the middle of the plate.</param>
    /// <param name="up">From there out to the plate.</param>
    public Scute Sheet(string name, string bone, Func<Vector3, float> skin, Vector3 inside, Vector3 up, Vector3 along, float half, float length, float thick, int[] budget, float bolt, Func<Steel, Steel>? change = null, float lift = 0, float density = 1.0f)
    {
        var s = Scute.On(skin, inside, up, along, half, length, thick, lift) with { Outline = Oblong, Tilt = 0, Ridge = 0 };
        var c = s.Cage(name, density, "bone:" + bone);
        (Vector3, Vector3, float)[] bolts = [.. from x in new[] { -0.78f, 0.78f } from y in new[] { -0.36f, 0.36f } select (s.World(x * half, y * length, s.Top(0, 0)), s.Normal(x * half, y * length), bolt)];
        Put(name, bone, c, s.Distance, budget, steel => { steel = steel with { Bolts = bolts }; return change?.Invoke(steel) ?? steel; }, 1);
        return s;
    }

    /// <summary>A plate that was hammered over what is below it, whatever shape that has: it keeps one thickness and follows every dent.</summary>
    /// <param name="inside">Where its middle line starts, inside of the body.</param>
    /// <param name="rows">Along that line in metres, and from which angle to which it reaches there, in degrees from <paramref name="up"/> toward <paramref name="side"/>.</param>
    public void Hammered(string name, string bone, Func<Vector3, float> skin, Vector3 inside, Vector3 along, Vector3 up, Vector3 side, (float At, float From, float To)[] rows, int columns, float thick, int[] budget, Func<Steel, Steel>? change = null, float density = 1.2f)
    {
        along = Geo.Unit(along);
        up = Geo.Across(up, along);
        side = Vector3.Dot(Vector3.Cross(up, along), side) > 0 ? Vector3.Cross(up, along) : Vector3.Cross(along, up);
        const float part = MathF.PI / 180;
        Vector3 On(float at, float angle, float high) { var way = up * MathF.Cos(angle * part) + side * MathF.Sin(angle * part); return Clay.Touch(p => skin(p) - high, inside + along * at, way, 0.8f); }
        float Rim(Vector3 p)
        {
            var d = p - inside;
            float at = Vector3.Dot(d, along), x = Vector3.Dot(d, side), y = Vector3.Dot(d, up), far = MathF.Sqrt(x * x + y * y), angle = MathF.Atan2(x, y) / part;
            int i = 0;
            while (i < rows.Length - 2 && at > rows[i + 1].At) i++;
            float t = Geo.Clamp01((at - rows[i].At) / (rows[i + 1].At - rows[i].At)), from = Geo.Lerp(rows[i].From, rows[i + 1].From, t), to = Geo.Lerp(rows[i].To, rows[i + 1].To, t);
            return MathF.Max(MathF.Max(rows[0].At - at, at - rows[^1].At), MathF.Max(from - angle, angle - to) * part * far);
        }
        _covers.Add(p => MathF.Abs(skin(p)) < 0.20f && Rim(p) < 0.045f);
        var c = new Cage();
        int zone = c.Zone("bone:" + bone), chart = c.Chart(name, density), count = rows.Length, rim = 2 * (count + columns) - 2;
        // Around its edge: along one end, up one side, back along the other end, and down.
        (int R, int C)[] round = [.. Enumerable.Range(0, columns).Select(i => (0, i)), .. Enumerable.Range(0, count - 1).Select(i => (i, columns)), .. Enumerable.Range(0, columns).Select(i => (count - 1, columns - i)), .. Enumerable.Range(0, count - 1).Select(i => (count - 1 - i, 0))];
        int Point(int r, int k, float high) { var (at, from, to) = rows[r]; return c.Add(On(at, Geo.Lerp(from, to, k / (float)columns), high)); }
        var top = new int[count, columns + 1];
        for (int r = 0; r < count; r++) for (int k = 0; k <= columns; k++) top[r, k] = Point(r, k, thick);
        bool turned = Vector3.Dot(Vector3.Cross(side, along), up) < 0;
        for (int r = 0; r < count - 1; r++)
            for (int k = 0; k < columns; k++)
                if (turned) c.Face(top[r, k], top[r + 1, k], top[r + 1, k + 1], top[r, k + 1], chart, zone); else c.Face(top[r, k], top[r, k + 1], top[r + 1, k + 1], top[r + 1, k], chart, zone);
        int[] edge = [.. round.Select(q => top[q.R, q.C])], foot = [.. round.Select(q => Point(q.R, q.C, -thick * 0.5f))];
        if (turned) (edge, foot) = ([.. edge.Reverse()], [.. foot.Reverse()]);
        c.Join(foot, edge, _ => (chart, zone));
        for (int i = 0; i < edge.Length; i += Math.Max(2, edge.Length / 4)) c.Cut(foot[i], edge[i]);
        Vector3 Out(Vector3 p) => Geo.Unit(Clay.Slope(skin, p, 0.02f));
        (Vector3, Vector3, float)[] bolts = [.. from r in new[] { 0, count - 1 } from k in new[] { 0.12f, 0.5f, 0.88f } let row = rows[r] let p = On(Geo.Lerp(row.At, rows[count / 2].At, 0.14f), Geo.Lerp(row.From, row.To, k), thick) select (p, Out(p), thick * 0.85f)];
        Put(name, bone, c, p => MathF.Max(MathF.Max(skin(p) - thick, -skin(p) - thick), Rim(p)), budget, steel => { steel = steel with { Bolts = bolts }; return change?.Invoke(steel) ?? steel; }, edges: Rim);
    }

    /// <summary>A strip that is bent around a part of a circle, such as the guard of a saw.</summary>
    /// <param name="from">Where it starts, in degrees from <paramref name="zero"/> on around the axis.</param>
    public Part Band(string name, string bone, Vector3 middle, Vector3 axis, Vector3 zero, float radius, float from, float to, float half, float thick, int rows, int[] budget, Func<Steel, Steel>? change = null)
    {
        axis = Geo.Unit(axis);
        var side = Geo.Across(zero, axis);
        var up = Vector3.Cross(axis, side);
        (from, to) = (from * MathF.PI / 180, to * MathF.PI / 180);
        float centre = (from + to) / 2, reach = (to - from) / 2;
        float Distance(Vector3 p)
        {
            var d = p - middle;
            float x = Vector3.Dot(d, side), y = Vector3.Dot(d, up), r = MathF.Sqrt(x * x + y * y), turn = MathF.Abs(MathF.IEEERemainder(MathF.Atan2(y, x) - centre, MathF.Tau));
            return MathF.Max(MathF.Max(MathF.Abs(Vector3.Dot(d, axis)) - half, MathF.Abs(r - radius) - thick), (turn - reach) * r);
        }
        var c = new Cage();
        int zone = c.Zone("bone:" + bone), chart = c.Chart(name, 1.1f);
        int[]? last = null;
        for (int i = 0; i <= rows; i++)
        {
            float a = Geo.Lerp(from, to, i / (float)rows);
            var out_ = side * MathF.Cos(a) + up * MathF.Sin(a);
            int[] ring = [.. new Vector2[] { new(1, -1), new(1, 1), new(-1, 1), new(-1, -1) }.Select(q => c.Add(middle + axis * q.X * half + out_ * (radius + q.Y * thick)))];
            if (last is null) c.Face(ring[0], ring[1], ring[2], ring[3], c.Chart("start of " + name, 1), zone);
            else { c.Join(last, ring, _ => (chart, zone)); c.Cut(last[3], ring[3]); }
            last = ring;
        }
        c.Face(last![0], last[1], last[2], last[3], c.Chart("end of " + name, 1), zone);
        return Put(name, bone, c, Distance, budget, change);
    }

    /// <summary>The blade of a circular saw, each side for itself, because one side of something so thin does not know where the other is.</summary>
    public void Blade(string name, string bone, Vector3 middle, Vector3 axis, float radius, int teeth, float thick, int[] budget, Func<Steel, Steel>? change = null)
    {
        axis = Geo.Unit(axis);
        var (side, up) = Frame(axis);
        const float root = 0.83f, lean = 0.72f, hub = 0.30f;
        float Edge(float turn)
        {
            float t = turn / MathF.Tau * teeth;
            t -= MathF.Floor(t);
            return radius * (t < lean ? Geo.Lerp(1, root, t / lean) : Geo.Lerp(root, 1, (t - lean) / (1 - lean)));
        }
        (float High, float Rim) Local(Vector3 p) { var d = p - middle; float x = Vector3.Dot(d, side), y = Vector3.Dot(d, up); return (Vector3.Dot(d, axis), MathF.Sqrt(x * x + y * y) - Edge(MathF.Atan2(y, x))); }
        float Half(float rim) => thick * Geo.Lerp(0.25f, 1, Geo.Smooth(0, -0.25f * radius, rim));
        foreach (int way in (int[])[1, -1])
        {
            string own = name + (way > 0 ? ", outside" : ", inside");
            var c = new Cage();
            int chart = c.Chart(own, 1.1f), zone = c.Zone("bone:" + bone);
            int[] Row(Func<int, float> far) => [.. Enumerable.Range(0, teeth * 2).Select(i =>
            {
                float turn = (i / 2 + (i % 2 == 0 ? 0 : lean)) * MathF.Tau / teeth, r = far(i);
                return c.Add(middle + (side * MathF.Cos(turn) + up * MathF.Sin(turn)) * r + axis * way * Half(r - Edge(turn)));
            })];
            int[] inner = Row(_ => hub * radius), outer = Row(i => i % 2 == 0 ? radius : root * radius);
            c.Join(inner, outer, _ => (chart, zone));
            c.Cut(inner[0], outer[0]);
            Put(own, bone, c, p => { var (high, rim) = Local(p); return high * way - Half(rim); }, budget, change, solid: p => { var (high, rim) = Local(p); return MathF.Max(MathF.Abs(high) - Half(rim), rim); }, edges: p => Local(p).Rim);
        }
    }

    // ---------------------------------------------------------------- what moves by itself

    /// <summary>A piston between two bones: the barrel hangs on one, the rod on the other, and both always look at each other. See <see cref="Pistons"/>.</summary>
    /// <param name="barrel">Length of the barrel, and of the rod, as parts of the way between them at rest.</param>
    public void Piston(string boneA, Vector3 a, string boneB, Vector3 b, float radius, float barrel, float rod, Func<Steel, Steel>? change = null, bool small = false)
    {
        string n = $"{++_pistons}", one = Barrel + n, two = Rod + n;
        bones.Add(one, boneA, a, b);
        bones.Add(two, boneB, b, a);
        float far = Vector3.Distance(a, b), l = barrel * far, r = radius;
        var way = b - a;
        Turned("barrel " + n, one, a, way, [(-0.6f * r, 0.75f * r), (0.3f * r, r), (l - 1.3f * r, r), (l - 1.3f * r, 1.24f * r), (l, 1.24f * r)], 6, small ? [34, 16, 0, 0] : [48, 24, 12, 0], change, 1.2f);
        Turned("rod " + n, two, b, -way, [(-0.9f * r, 0.85f * r), (0.9f * r, 0.95f * r), (0.9f * r, 0.55f * r), (rod * far, 0.55f * r)], 6, small ? [22, 12, 0, 0] : [32, 18, 8, 0], s => s with { Polish = 1, Color = Geo.Rgb(0xB9BCBF) }, 1.1f, end: false);
    }

    /// <summary>A hose between two places that may move apart. It bends with every bone it passes.</summary>
    /// <param name="ways">Which way it leaves at each end, and how far it keeps to that.</param>
    public void Cable(string name, string[] follows, Vector3 a, Vector3 wayA, Vector3 b, Vector3 wayB, float radius, Vector3 color, int[] budget, int rows = 8, int soft = 14) =>
        Cable(name, follows, t => { float u = 1 - t; return a * u * u * u + (a + wayA) * 3 * u * u * t + (b + wayB) * 3 * u * t * t + b * t * t * t; }, radius, color, budget, rows, soft);

    /// <param name="on">Its middle line, from 0 to 1.</param>
    /// <param name="torn">The part of it at its end that is bare wire.</param>
    public void Cable(string name, string[] follows, Func<float, Vector3> on, float radius, Vector3 color, int[] budget, int rows, int soft, float torn = 0, Func<Func<Vector3, float>, Func<Vector3, float>, IFinish>? finish = null)
    {
        const int pieces = 24;
        Vector3[] line = [.. Enumerable.Range(0, pieces + 1).Select(i => on(i / (float)pieces))];
        float[] upto = new float[pieces + 1];
        for (int i = 1; i <= pieces; i++) upto[i] = upto[i - 1] + Vector3.Distance(line[i], line[i - 1]);
        float length = upto[^1];
        // A collar at each end that is not torn.
        float Wide(float at) => radius * (at < 0.030f || torn == 0 && at > length - 0.030f ? 1.45f : at > length * (1 - torn) ? 0.62f : 1);
        (float Far, float Along) Near(Vector3 p)
        {
            float far = float.MaxValue, along = 0;
            for (int i = 0; i < pieces; i++)
            {
                float t = Geo.Along(p, line[i], line[i + 1]), d = Vector3.Distance(p, Vector3.Lerp(line[i], line[i + 1], t));
                if (d < far) (far, along) = (d, Geo.Lerp(upto[i], upto[i + 1], t));
            }
            return (far, along);
        }
        var c = new Cage();
        zones[name] = follows;
        int chart = c.Chart(name, 0.8f), zone = c.Zone(name);
        var across = Geo.Unit(Vector3.Cross(line[pieces / 2] - line[0], line[^1] - line[0]) + new Vector3(1e-4f, 0, 0));
        int[]? last = null;
        for (int i = 0; i <= rows; i++)
        {
            float t = i / (float)rows;
            var way = Geo.Unit(on(MathF.Min(1, t + 0.03f)) - on(MathF.Max(0, t - 0.03f)));
            across = Geo.Across(across, way);
            var up = Vector3.Cross(way, across);
            var at = on(t);
            float wide = Wide(Near(at).Along);
            int[] ring = [.. Pieces.Around(4).Select(w => c.Add(at + (across * w.X + up * w.Y) * wide * 1.12f))];
            if (last is not null) { c.Join(last, ring, _ => (chart, zone)); c.Cut(last[0], ring[0]); }
            last = ring;
        }
        float Skin(Vector3 p) { var (far, along) = Near(p); return far - Wide(along); }
        parts.Add(new()
        {
            Name = name, Slot = Slot.Steel, Skin = Skin, Cage = c, Budget = budget, Finer = 0, Rounds = 0, Relax = 0, SoftWeights = soft, Rim = p => p,
            Finish = finish?.Invoke(p => Near(p).Along, Skin) ?? new Hose { Along = p => Near(p).Along, Color = color, Torn = torn > 0 ? length * (1 - torn) : float.MaxValue, Light = look.Light, Hot = look.Hot, Glow = look.Glow, Dirt = look.Dirt, Seed = Own(name) },
        });
    }

    /// <summary>A strap of leather, tight around a limb or a trunk.</summary>
    /// <param name="skin">What it goes around.</param>
    /// <param name="lift">How far it stays off, when it goes over something.</param>
    public void Strap(string name, string[] follows, Func<Vector3, float> skin, Vector3 middle, Vector3 axis, float half, float lift, Vector3 color, int sides, int[] budget, int soft = 0)
    {
        axis = Geo.Unit(axis);
        var (side, up) = Frame(axis);
        const float thick = 0.011f;
        zones[name] = follows;
        var c = new Cage();
        int zone = c.Zone(name), chart = c.Chart(name, 0.9f);
        int[]? last = null;
        foreach (var (at, high) in new[] { (-1f, -0.4f), (-1f, 1f), (1f, 1f), (1f, -0.4f) })
        {
            int[] ring = [.. Pieces.Around(sides).Select(w => c.Add(Clay.Touch(p => skin(p) - lift - high * thick, middle + axis * at * half, side * w.X + up * w.Y, 1.4f)))];
            if (last is not null) { c.Join(last, ring, _ => (chart, zone)); c.Cut(last[0], ring[0]); }
            last = ring;
        }
        float Edge(Vector3 p) => MathF.Abs(Vector3.Dot(p - middle, axis)) - half;
        _covers.Add(p => MathF.Abs(skin(p)) < 0.10f && Edge(p) < 0.02f);
        parts.Add(new()
        {
            Name = name, Slot = Slot.Steel, Cage = c, Budget = budget, Finer = 0, Rounds = 0, Relax = 0, SoftWeights = soft, Rim = p => p,
            Skin = p => MathF.Max(skin(p) - lift - thick, Edge(p)),
            Finish = new StrapLeather { Color = color, Edge = Edge, Turn = p => MathF.Atan2(Vector3.Dot(p - middle, up), Vector3.Dot(p - middle, side)), Half = half, Dirt = look.Dirt, Seed = Own(name) },
        });
    }

    /// <summary>A chain: a hose in shape, with the links in its picture.</summary>
    public void Chain(string name, string[] follows, Func<float, Vector3> on, float radius, int[] budget, int rows, int soft) =>
        Cable(name, follows, on, radius, default, budget, rows, soft, 0, (along, skin) => new Links { Along = along, Skin = skin, Radius = radius, Rust = look.Rust, Seed = Own(name) });

    /// <summary>A skull of somebody.</summary>
    /// <param name="face">Where it looks.</param>
    /// <param name="size">Half of its height.</param>
    public void Skull(string name, string bone, Vector3 at, Vector3 face, float size, Vector3 color, int[] budget)
    {
        face = Geo.Across(face, Y);
        var side = Vector3.Cross(Y, face);
        Vector3 P(float x, float y, float z) => at + (side * x + Y * y + face * z) * size;
        var clay = new Clay();
        var l = clay.Limb("skull");
        l.Oval(P(0, 0.30f, -0.12f), new Vector3(0.68f, 0.66f, 0.80f) * size, 0.10f * size, Quaternion.CreateFromAxisAngle(Y, MathF.Atan2(face.X, face.Z)));
        l.Tube(P(0, -0.10f, 0.32f), P(0, -0.88f, 0.42f), new Vector2(0.52f, 0.34f) * size, new Vector2(0.40f, 0.30f) * size, new Vector2(0.27f, 0.20f) * size, side, 0.16f * size);
        float Holes(Vector3 p)
        {
            var d = p - at;
            float x = MathF.Abs(Vector3.Dot(d, side)) / size, y = Vector3.Dot(d, Y) / size, z = Vector3.Dot(d, face) / size;
            if (z < 0) return 0;
            float eye = new Vector2((x - 0.27f) / 0.19f, (y - 0.06f) / 0.18f).Length(), nose = new Vector2(x / (0.10f + MathF.Max(0, 0.2f - (y + 0.26f)) * 0.25f), (y + 0.26f) / 0.14f).Length();
            float teeth = Geo.Smooth(0.045f, 0.020f, MathF.Abs(y + 0.60f)) * Geo.Smooth(0.36f, 0.28f, x), gaps = Geo.Smooth(0.16f, 0.10f, MathF.Abs(y + 0.60f)) * Geo.Smooth(0.75f, 0.95f, MathF.Cos(x * 52)) * Geo.Smooth(0.34f, 0.28f, x);
            return MathF.Max(MathF.Max(Geo.Smooth(1.1f, 0.8f, eye), Geo.Smooth(1.15f, 0.8f, nose)), MathF.Max(teeth, gaps * 0.7f));
        }
        var c = new Cage();
        int zone = c.Zone("bone:" + bone), chart = c.Chart(name, 1.6f);
        int[]? last = null;
        foreach (var (y, z) in new[] { (0.80f, -0.12f), (0.52f, -0.10f), (0.10f, -0.05f), (-0.30f, 0.20f), (-0.72f, 0.38f), (-1.02f, 0.40f) })
        {
            int[] ring = [.. Pieces.Around(8).Select(w => c.Add(Clay.Touch(clay.Distance, P(0, y, z), side * w.Y - face * w.X, 2 * size)))];
            if (last is not null) { c.Join(last, ring, _ => (chart, zone)); c.Cut(last[0], ring[0]); }
            else Pieces.Close(c, ring, c.Chart("top of " + name, 1), zone);
            last = ring;
        }
        Pieces.Close(c, last!, c.Chart("chin of " + name, 1), zone);
        parts.Add(new() { Name = name, Slot = Slot.Horn, Skin = clay.Distance, Cage = c, Budget = budget, Finer = 1, Rounds = 3, Relax = 0.2f, SoftWeights = 0, Finish = new OldBone { Color = color, Holes = Holes, Size = size, Dirt = look.Dirt, Seed = Own(name) } });
    }

    /// <summary>A camera for an eye: a housing with a lens that glows.</summary>
    public void Lens(string name, string bone, Vector3 at, Vector3 way, float radius, float deep)
    {
        way = Geo.Unit(way);
        Turned(name + " housing", bone, at, way, [(-deep, 1.35f * radius), (0.10f * radius, 1.35f * radius), (0.10f * radius, 1.62f * radius), (0.75f * radius, 1.62f * radius), (0.75f * radius, 1.05f * radius), (0.35f * radius, 1.0f * radius)], 8, [80, 38, 14, 0], s => s with { Bolts = Ring(at + way * 0.75f * radius, way, 1.34f * radius, 4, 0.16f * radius, 0.4f), Edge = 0.005f }, 1.8f, start: false, end: false);
        var middle = at - way * 0.35f * radius;
        parts.Add(Pieces.Eye(name, bone, middle, way, radius, new Lens { Middle = middle, Look = way, Light = look.Light, Hot = look.Hot, Glow = look.Glow }, [28, 14, 8, 4]));
    }
}

/// <summary>Turns the two halves of every piston toward each other. Any rig can do it as its last step: the bones say by their names what belongs together.</summary>
internal static class Pistons
{
    /// <summary>Which bones are the two halves of one piston.</summary>
    public static IEnumerable<(int Barrel, int Rod)> Of(Skeleton skeleton) =>
        from b in skeleton.Bones where b.Name.StartsWith(Workshop.Barrel) select (skeleton[b.Name], skeleton[Workshop.Rod + b.Name[Workshop.Barrel.Length..]]);

    public static void Aim(Skeleton skeleton, Frame[] frames, int mover)
    {
        var pairs = Of(skeleton).ToArray();
        if (pairs.Length == 0) return;
        foreach (var f in frames)
        {
            var posed = new Posed(skeleton, f, mover);
            foreach (var (barrel, rod) in pairs) { Look(posed, f, barrel, rod); Look(posed, f, rod, barrel); }
        }
        void Look(Posed posed, Frame f, int own, int other)
        {
            var bone = skeleton.Bones[own];
            var parent = posed.Turns[bone.Parent];
            Vector3 from = Geo.Unit(Vector3.Transform(bone.End - bone.Joint, parent)), to = Geo.Unit(posed.Joints[other] - posed.Joints[own]);
            float same = Vector3.Dot(from, to);
            var turn = same < -0.999f ? parent : Quaternion.Normalize(Quaternion.Normalize(new Quaternion(Vector3.Cross(from, to), 1 + same)) * parent);
            f.Turns[own] = Quaternion.Normalize(Quaternion.Conjugate(parent) * turn);
        }
    }
}

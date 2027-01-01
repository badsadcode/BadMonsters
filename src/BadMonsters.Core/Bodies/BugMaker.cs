using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// Builds the bugs. Unlike the others they have no skin that stretches: every plate and every piece of a leg is a hull of its own on
/// one bone, and they overlap at the joints. That is how insects are made, and it costs few triangles. What makes each kind is in a
/// file of its own.
/// </summary>
internal sealed partial class BugMaker
{
    private static readonly Vector3 X = Vector3.UnitX, Y = Vector3.UnitY, Z = Vector3.UnitZ;
    private static readonly (string Mark, float Side)[] Sides = [("L", 1), ("R", -1)];

    /// <summary>What all bugs share: petrol teal, lighter plates, dark plum joints, amber light.</summary>
    private sealed record Look(Vector3 Shell, Vector3 Plate, Vector3 Joint, Vector3 Light, Vector3 Hot, Vector3 Armour);
    private static readonly Look Hive = new(Geo.Rgb(0x12454A), Geo.Rgb(0x338075), Geo.Rgb(0x332133), Geo.Rgb(0xFF9424), Geo.Rgb(0xFFC466), Geo.Rgb(0x9E8F68));
    /// <summary>Violet instead, and the only one whose light is green.</summary>
    private static readonly Look Violet = new(Geo.Rgb(0x453461), Geo.Rgb(0x8F7A9C), Geo.Rgb(0x332133), Geo.Rgb(0xB8FF33), Geo.Rgb(0xE6FF8C), Geo.Rgb(0xA8966C));

    /// <summary>Charcoal and rust, with fire in the cracks.</summary>
    private static readonly Look Ember = new(Geo.Rgb(0x211A1A), Geo.Rgb(0x6B2412), Geo.Rgb(0x332133), Geo.Rgb(0xFF520D), Geo.Rgb(0xFFB347), Geo.Rgb(0x94785A));

    /// <summary>The colours of the hive, weathered: greyer and greener.</summary>
    private static readonly Look Moor = new(Geo.Rgb(0x1C4243), Geo.Rgb(0x557C6B), Geo.Rgb(0x332133), Geo.Rgb(0xFF9424), Geo.Rgb(0xFFC466), Geo.Rgb(0x8F7D58));

    /// <summary>The head and legs of the hive, almost black. Its fluff and wings have colours of their own.</summary>
    private static readonly Look Dusk = new(Geo.Rgb(0x16343A), Geo.Rgb(0x3B6E6C), Geo.Rgb(0x332133), Geo.Rgb(0xFF9424), Geo.Rgb(0xFFC466), Geo.Rgb(0xA08C62));

    private readonly Recipe _recipe;
    private readonly Skeleton _bones = new();
    private readonly List<Part> _parts = [];
    private readonly Dictionary<string, Vector3> _landmarks = [];
    private readonly uint _seed;
    private readonly float _thick, _body, _long, _mouth, _lamp, _eyes, _spikes, _wear, _mud, _dark, _hue, _fed;
    private readonly Look _look;
    private readonly Dictionary<string, string[]> _zones = [];
    private float _top;
    private readonly bool _armoured;
    /// <summary>One of the fed kinds, however little it has eaten: the same pieces for every setting, or the texture would not fit.</summary>
    private readonly bool _eaten;

    public BugMaker(Recipe recipe)
    {
        _recipe = recipe;
        if (recipe.Body == "hive") _fed = Math.Clamp(recipe["fed"] + (recipe.Take.EndsWith(Bodies.Hive.Fed) ? 1 : 0), 0, 4);
        else if (recipe.Take.EndsWith(Bodies.Hive.Fed)) (_eaten, _fed) = (true, Math.Clamp(1 + recipe["fed"], 0, 4));
        _armoured = recipe.Take.EndsWith(Bug.Armoured);
        _seed = (uint)Rng.For(recipe.Seed, "skin").Next();
        // Many of them stand side by side, so a seed makes more of a difference than with the others. Seed 1 with nothing changed is the design itself.
        var random = Rng.For(recipe.Seed, "proportions");
        float Way(string key, float by, float vary) { float v = MathF.Pow(1 + by, recipe[key]); return recipe.Seed == 1 ? v : v * (1 + random.Signed() * vary); }
        (_thick, _body, _long) = (Way("bulk", 0.30f, 0.16f), Way("body", 0.16f, 0.09f), Way("limbs", 0.18f, 0.09f));
        (_mouth, _lamp, _eyes, _spikes) = (Way("mouth", 0.28f, 0.24f), Way("lamp", 0.28f, 0.20f), recipe.Body == "hive" ? 1 : Way("eyes", 0.35f, 0.20f), Way("spikes", 0.6f, 0.4f));
        if (recipe.Body != "hive") _lamp *= 1 + (Bug.Kind(recipe.Take) == "slinger" ? 0.20f : 0.30f) * _fed;
        float dark = recipe["dark"], hue = recipe["hue"], vivid = recipe["vivid"], light = recipe["light"];
        var colour = Rng.For(recipe.Seed, "colour");
        if (recipe.Seed != 1) { dark += colour.Signed() * 0.40f; hue += colour.Signed() * 9; _wear = colour.Signed() * 0.25f; _mud = colour.Signed() * 0.3f; }
        (_dark, _hue) = (dark, hue);
        Vector3 Tint(Vector3 c) => AlienMaker.Tinted(c, hue, vivid, dark);
        var own = Bug.Kind(recipe.Take) switch { "slinger" => Violet, "scorcher" => Ember, "brute" => Moor, "moth" => Dusk, "czerw" => Dune, "burrower" => Loam, "weaver" => Pale, "mirrorback" => Jet, "choir" => Reed, "leechray" => Night, "broodmother" => Moor, "wirewasp" => Vespine, _ => Hive };
        var glow = recipe.Colour("light", AlienMaker.Hue(own.Light, light));
        _look = new(recipe.Colour("shell", Tint(own.Shell)), recipe.Colour("plate", Tint(own.Plate)), recipe.Colour("joint", Tint(own.Joint)), glow,
            recipe.Colour("hot", AlienMaker.Brightest(recipe, glow, AlienMaker.Hue(own.Hot, light))), recipe.Colour("armour", Tint(own.Armour)));
    }

    public IReadOnlyList<Swatch> Swatches()
    {
        string kind = Bug.Kind(_recipe.Take);
        // Only what is somewhere on it. A test looks.
        var all = new List<Swatch>();
        if (kind != "cocoon") all.AddRange([new("shell", "Shell", "", _look.Shell), new("plate", "Plates", "", _look.Plate)]);
        all.Add(new("joint", "Joints", "And other soft places", _look.Joint));
        if (_armoured || kind is "wirewasp" or "czerw") all.Add(new("armour", kind == "czerw" ? "Sand" : "Armour", "", _look.Armour));
        if (kind == "moth") all.Add(new("fluff", "Fluff", "", Fluffy));
        if (kind is "moth" or "wirewasp") all.Add(new("wings", "Wings", "", Winged));
        if (kind is "weaver" or "broodmother" or "cocoon" || kind != "nest" && _recipe.Take.EndsWith(Bodies.Hive.Fed)) all.Add(new("silk", "Silk", "", SilkColour));
        all.Add(new("light", "Glow", "", _look.Light));
        if (kind != "wirewasp") all.Add(new("hot", "Glow, brightest", "", _look.Hot));
        return all;
    }

    public Sculpture Make()
    {
        _bones.Add("Root", null, default, new(0, 0.1f, 0));
        float[] distances;
        switch (Bug.Kind(_recipe.Take))
        {
            case "slinger": Slinger(); distances = [18, 45, 110, 500]; break;
            case "scorcher": Scorcher(); distances = [16, 40, 95, 450]; break;
            case "brute": Brute(); distances = [22, 55, 130, 600]; break;
            case "nest": Nest(); distances = [14, 35, 80, 400]; break;
            case "cocoon": Cocoon(); distances = [16, 38, 90, 400]; break;
            case "czerw": Czerw(); distances = [14, 34, 85, 500]; break;
            case "mite": Mite(); distances = [9, 22, 55, 300]; break;
            case "burrower": Burrower(); distances = [18, 45, 105, 500]; break;
            case "weaver": Weaver(); distances = [14, 36, 85, 420]; break;
            case "mirrorback": Mirrorback(); distances = [18, 45, 110, 520]; break;
            case "choir": Choir(); distances = [18, 45, 110, 520]; break;
            case "leechray": LeechRay(); distances = [18, 45, 115, 520]; break;
            case "broodmother": Broodmother(); distances = [20, 50, 125, 600]; break;
            case "wirewasp": Wirewasp(); distances = [10, 26, 65, 340]; break;
            case "moth": Moth(); distances = [16, 40, 95, 450]; break;
            default: Skitter(); distances = [12, 30, 75, 400]; break;
        }
        foreach (var b in _bones.Bones) _zones["bone:" + b.Name] = [b.Name];
        return new()
        {
            Skeleton = _bones, Parts = _parts, Zones = _zones, Distances = distances,
            Scale = _recipe[Body.Height] / _top, Landmarks = _landmarks, Glows = _recipe["glow"] > 0, Middle = _middle,
        };
    }

    // ---------------------------------------------------------------- pieces

    /// <summary>One stretch of a hull: where, half its width and half its height.</summary>
    private readonly record struct Rib(Vector3 At, float Wide, float High);

    private uint Own(string name) => _seed + (uint)(name.Length * 7 + name[^1] + name[0] * 3);

    /// <summary>Shell for a piece between two points.</summary>
    private Carapace Plated(string name, Vector3 a, Vector3 b, Vector3 wide, float half) => new()
    {
        A = a, B = b, Wide = Geo.Across(wide, Geo.Unit(b - a)), Half = half, Shell = _look.Shell, Plate = _look.Plate, Joint = _look.Joint, Light = _look.Light, Hot = _look.Hot,
        Glow = _recipe["glow"], Worn = Geo.Clamp01(_recipe["worn"] + _wear * MathF.Min(1, _recipe["worn"] * 2)), Dirt = Geo.Clamp01(_recipe["dirt"] + _mud * MathF.Min(1, _recipe["dirt"] * 2)), Mud = _mudline, Seed = Own(name),
    };
    /// <summary>How high mud splashes, in metres of the sculpture.</summary>
    private float _mudline = 0.6f;

    /// <summary>A closed shape around a row of ribs. Large ones have a texture piece for above and one for below, small ones one that is cut open below.</summary>
    /// <param name="wide">The direction in which it is wide.</param>
    /// <param name="between">Rings between two ribs.</param>
    /// <param name="open">Leaves the start open, for a piece whose start is inside another one.</param>
    /// <param name="more">Clay to add before the cage is laid around it.</param>
    /// <param name="bones">If it bends: all the bones that it follows, instead of one.</param>
    private Part Hull(string name, Slot slot, string bone, Rib[] ribs, Vector3 wide, int sides, int between, int[] budget, IFinish finish, float density = 1, bool split = false, bool open = false, Action<Limb>? more = null, bool stiff = false, string[]? bones = null)
    {
        var clay = new Clay();
        var l = clay.Limb("hull");
        for (int i = 0; i + 1 < ribs.Length; i++)
        {
            Rib p = ribs[i], q = ribs[i + 1];
            Vector2 a = new(p.Wide, p.High), b = new(q.Wide, q.High);
            l.Tube(p.At, q.At, a, (a + b) / 2, b, wide, i == 0 ? 0 : MathF.Min(p.Wide, p.High) * 0.3f);
        }
        more?.Invoke(l);
        var c = new Cage();
        int above = c.Chart(name, density), below = split ? c.Chart("under " + name, density * 0.75f) : above, zone = c.Zone(bones is null ? "bone:" + bone : name);
        if (bones is not null) _zones[name] = bones;
        bool Up(int i) => !split || i < sides / 4 || i >= sides - sides / 4;
        int cut = sides / 2, n = ribs.Length;
        int[]? last = null;
        int[] first = [];
        // Points spread over a flat shape as they would over a round one, so that its edges get some.
        void Put(Vector3 at, Vector3 way, float from, float flat)
        {
            var side = Geo.Across(wide, way);
            Vector2[] ways = [.. Pieces.Around(sides).Select(w => new Vector2(w.X * flat, w.Y))];
            var ring = c.Ring(at, Vector3.Cross(way, side), side, ways, clay.Distance, from * 2.6f);
            if (last is null) first = ring;
            else { c.Join(last, ring, i => (Up(i) ? above : below, zone)); if (!split) c.Cut(last[cut], ring[cut]); }
            last = ring;
        }
        Vector3 start = Geo.Unit(ribs[1].At - ribs[0].At), end = Geo.Unit(ribs[^1].At - ribs[^2].At);
        float Most(Rib r) => MathF.Max(r.Wide, r.High);
        float Flat(Rib r) => r.High / r.Wide;
        float Cap(Rib r) => MathF.Min(r.Wide, r.High) * 0.72f;
        if (!open) Put(ribs[0].At - start * Cap(ribs[0]), start, Most(ribs[0]), Flat(ribs[0]));
        for (int i = 0; i < n; i++)
        {
            var way = i == 0 ? start : i == n - 1 ? end : Geo.Unit(Geo.Unit(ribs[i].At - ribs[i - 1].At) + Geo.Unit(ribs[i + 1].At - ribs[i].At));
            Put(ribs[i].At, way, Most(ribs[i]), Flat(ribs[i]));
            if (i + 1 < n) for (int k = 1; k <= between; k++) { float t = k / (between + 1f); Put(Vector3.Lerp(ribs[i].At, ribs[i + 1].At, t), Geo.Unit(ribs[i + 1].At - ribs[i].At), MathF.Max(Most(ribs[i]), Most(ribs[i + 1])), Geo.Lerp(Flat(ribs[i]), Flat(ribs[i + 1]), t)); }
        }
        Put(ribs[^1].At + end * Cap(ribs[^1]), end, Most(ribs[^1]), Flat(ribs[^1]));
        int[] From(int[] ring) => [.. Enumerable.Range(0, sides).Select(i => ring[(i + cut) % sides])];
        Pieces.Close(c, From(last!), split ? c.Chart("end of " + name, density * 0.7f) : above, zone);
        if (!open) Pieces.Close(c, From(first), c.Chart("start of " + name, density * 0.6f), zone);
        var part = new Part { Name = name, Slot = slot, Skin = clay.Distance, Cage = c, Finish = finish, Budget = budget, Finer = 1, Rounds = 5, Relax = 0.3f, SoftWeights = bones is null ? 0 : 6, Care = stiff ? Ends(ribs[0].At, ribs[^1].At) : null };
        _parts.Add(part);
        return part;
    }

    /// <summary>Keeps both ends of a thin piece where they are when triangles are taken away.</summary>
    private static Func<Vector3, float> Ends(Vector3 a, Vector3 b) { float l = Vector3.Distance(a, b); return p => 1 + 7 * Geo.Smooth(0.16f * l, 0.04f * l, MathF.Min(Vector3.Distance(p, a), Vector3.Distance(p, b))); }

    /// <summary>
    /// A simple shape for the farthest level only. It stands for several pieces at once and bends at its ribs, because the detailed
    /// pieces fall apart when they are left with four triangles each.
    /// </summary>
    /// <param name="bent">Whether each part between two ribs gets its own place in the texture, as a leg with a knee needs.</param>
    private void Far(string name, string[] bones, Rib[] ribs, Vector3 wide, int sides, int budget, IFinish finish, bool split = false, bool bent = false)
    {
        var clay = new Clay();
        var l = clay.Limb("far");
        for (int i = 0; i + 1 < ribs.Length; i++) { Vector2 a = new(ribs[i].Wide, ribs[i].High), b = new(ribs[i + 1].Wide, ribs[i + 1].High); l.Tube(ribs[i].At, ribs[i + 1].At, a, (a + b) / 2, b, wide, 0); }
        var c = new Cage();
        string group = "far " + name;
        _zones[group] = bones;
        int chart = c.Chart(group, 0.35f), other = split ? c.Chart("other half of " + group, 0.35f) : chart, zone = c.Zone(group);
        int[]? last = null;
        for (int i = 0; i < ribs.Length; i++)
        {
            // Halfway between the piece before and the one after, however long each is.
            var way = Geo.Unit((i + 1 < ribs.Length ? Geo.Unit(ribs[i + 1].At - ribs[i].At) : default) + (i > 0 ? Geo.Unit(ribs[i].At - ribs[i - 1].At) : default));
            Vector3 side = Geo.Across(wide, way), up = Vector3.Cross(way, side);
            int[] ring = [.. Pieces.Around(sides).Select(w => c.Add(ribs[i].At + up * w.X * ribs[i].High + side * w.Y * ribs[i].Wide))];
            // A sharply bent tube cannot be laid flat, but its two halves can.
            if (bent && i > 1) { chart = other = c.Chart($"{group}, piece {i}", 0.35f); if (split) other = c.Chart($"other half of {group}, piece {i}", 0.35f); }
            var (near, far) = (chart, other);
            if (last is not null) { c.Join(last, ring, i => (i * 2 < sides ? near : far, zone)); if (!split) c.Cut(last[0], ring[0]); }
            last = ring;
        }
        _parts.Add(new() { Name = group, Slot = Slot.Skin, Skin = clay.Distance, Cage = c, Finish = finish, Budget = [0, 0, 0, budget], Finer = 0, Rounds = 0, Relax = 0, SoftWeights = 0 });
    }

    /// <summary>A thorn, a claw, a feeler: grows to a point.</summary>
    private void Thorn(string name, Slot slot, string bone, Vector3 root, Vector3 middle, Vector3 tip, float radius, int rows, int sides, int[] budget, float density = 1, Vector3? wide = null, float thin = 1, Vector3? color = null) =>
        _parts.Add(Pieces.Spike(name, slot, bone, root, middle, tip, radius, rows, sides, budget, new Growth { Root = root, Tip = tip, AtRoot = color ?? _look.Shell * 0.8f, AtTip = Vector3.Lerp(_look.Plate * 0.8f, new(0.50f, 0.50f, 0.42f), 0.5f), Rings = 0, Rough = 0.40f, Seed = Own(name) }, density, wide, thin));

    /// <summary>A bead of an eye on a hull, under a ridge of shell. What has pits instead of eyes has no ridge.</summary>
    private void Bead(string name, string bone, Func<Vector3, float> skin, Vector3 from, Vector3 way, float radius, int[] budget)
    {
        way = Geo.Unit(way);
        bool sees = _recipe.Body == "bug";
        float deep = sees ? Math.Clamp(0.25f + 0.35f * _recipe["sockets"], 0, 1.2f) : 0, angry = sees ? Math.Clamp(0.45f + 0.65f * _recipe["angry"], -0.4f, 1.4f) : 0;
        var skinned = Clay.Touch(skin, from, way, 0.6f * _body);
        var at = skinned - way * radius * 0.35f;
        _parts.Add(Pieces.Eye(name, bone, at, way, radius, new Lantern { Middle = at, Axis = -way * radius * 1.6f, Radius = radius * 2, Light = _look.Light, Hot = _look.Hot, Joint = _look.Joint, Glow = _recipe["glow"], Seed = Own(name) }, budget));
        _landmarks[name] = at + way * radius;
        // The small ones beside it have none.
        if (!sees || name[4] is '2' or '3' or '4') return;
        var (up, toward, sided) = Pieces.EyeFrame(at, way, radius);
        foreach (bool below in (bool[])[false, true])
        {
            // The deeper the eye, the further its rim stands out around it.
            float slant = (below ? 0.10f : 0.40f) * angry * sided, open = below ? 0.75f - 0.10f * angry : 0.62f - 0.25f * angry;
            Vector3 across = toward * MathF.Cos(slant) - up * MathF.Sin(slant), high = up * MathF.Cos(slant) + toward * MathF.Sin(slant);
            string lid = (below ? "lower rim of " : "ridge over ") + name;
            _parts.Add(Pieces.Eyelid(lid, Slot.Chitin, bone, at, way, across, below ? -high : high, radius * (1.08f + 0.45f * deep), open, 0.44f, 0.22f + 0.25f * deep, below ? [14, 0, 0, 0] : [24, 8, 0, 0], Plated(lid, at - across * radius, at + across * radius, high, radius), skin));
        }
    }
}

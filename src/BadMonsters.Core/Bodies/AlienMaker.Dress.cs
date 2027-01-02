using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>Colours, skin, eyes and everything hard.</summary>
internal sealed partial class AlienMaker
{
    /// <param name="Shell">Colour of plates and spikes.</param>
    /// <param name="Light">What glows.</param>
    private sealed record Look(Palette Skin, Vector3 Shell, Vector3 ShellTip, Vector3 Light, Vector3 Hot);

    private static readonly Dictionary<string, Look> Looks = new()
    {
        ["tripod"] = new(new(Geo.Rgb(0x6A5A40), Geo.Rgb(0x94835F), Geo.Rgb(0xBBAA85), Geo.Rgb(0x9A4E34), Geo.Rgb(0x33271B), Geo.Rgb(0x4B3524)), Geo.Rgb(0x3A2620), Geo.Rgb(0x9C7350), Geo.Rgb(0xFF9A2A), Geo.Rgb(0xFFD98A)),
        ["gaper"] = new(new(Geo.Rgb(0x241D2B), Geo.Rgb(0x43324A), Geo.Rgb(0x6E5262), Geo.Rgb(0x8E2F3F), Geo.Rgb(0x120E17), Geo.Rgb(0x19141F)), Geo.Rgb(0x1C191F), Geo.Rgb(0x7C6E6E), Geo.Rgb(0xFF3D1E), Geo.Rgb(0xFFB257)),
        ["drifter"] = new(new(Geo.Rgb(0x1F474C), Geo.Rgb(0x4B7F80), Geo.Rgb(0xA9BDAE), Geo.Rgb(0x6B5F92), Geo.Rgb(0x102A30), Geo.Rgb(0x17343C)), Geo.Rgb(0x23333B), Geo.Rgb(0xA8B0A0), Geo.Rgb(0x27E8D0), Geo.Rgb(0xC8FFF0)),
        ["lasher"] = new(new(Geo.Rgb(0x1E2030), Geo.Rgb(0x3B3448), Geo.Rgb(0x5E4756), Geo.Rgb(0x8A3350), Geo.Rgb(0x0E0D16), Geo.Rgb(0x15172A)), Geo.Rgb(0x9A917F), Geo.Rgb(0xDCD3BC), Geo.Rgb(0x8A4DFF), Geo.Rgb(0xE6D2FF)),
        ["mauler"] = new(new(Geo.Rgb(0x3A2A1E), Geo.Rgb(0x553F2C), Geo.Rgb(0x34271D), Geo.Rgb(0x6E2E27), Geo.Rgb(0x140E0B), Geo.Rgb(0x84695C)), Geo.Rgb(0x1E1814), Geo.Rgb(0x8A7A62), Geo.Rgb(0x5FC4F5), Geo.Rgb(0xEAFAFF)),
        ["mauler" + Beast.War] = new(new(Geo.Rgb(0x20242A), Geo.Rgb(0x343A43), Geo.Rgb(0x1F2125), Geo.Rgb(0x4A2A28), Geo.Rgb(0x0A0B0E), Geo.Rgb(0x55483F)), Geo.Rgb(0x25211C), Geo.Rgb(0x8E8064), Geo.Rgb(0xFF7A14), Geo.Rgb(0xFFDF9A)),
        ["brinemaw"] = new(new(Geo.Rgb(0x2C332F), Geo.Rgb(0x4B4E42), Geo.Rgb(0x827A5F), Geo.Rgb(0x74382F), Geo.Rgb(0x13181A), Geo.Rgb(0x5C4526)), Geo.Rgb(0x844A1C), Geo.Rgb(0xC4AC84), Geo.Rgb(0x8E3A14), Geo.Rgb(0xD98A3C)),
        ["ironback"] = new(new(Geo.Rgb(0x6A5E50), Geo.Rgb(0x55493E), Geo.Rgb(0x332B26), Geo.Rgb(0x6B2F24), Geo.Rgb(0x16110E), Geo.Rgb(0x94877A)), Geo.Rgb(0x736A5F), Geo.Rgb(0xB5A893), Geo.Rgb(0xE0641A), Geo.Rgb(0xFFC27A)),
        ["hollow"] = new(new(Geo.Rgb(0x999286), Geo.Rgb(0x7C726A), Geo.Rgb(0x54433F), Geo.Rgb(0x6E1F1B), Geo.Rgb(0x2A1E1B), Geo.Rgb(0xABA294)), Geo.Rgb(0x2C2321), Geo.Rgb(0x6A5949), Geo.Rgb(0xC43A1C), Geo.Rgb(0xFFB48A)),
        ["siren"] = new(new(Geo.Rgb(0xA39A8C), Geo.Rgb(0x8F867B), Geo.Rgb(0x5E5350), Geo.Rgb(0x7A2A28), Geo.Rgb(0x352A29), Geo.Rgb(0xC2B9A9)), Geo.Rgb(0x8A3F3C), Geo.Rgb(0xC9A08E), Geo.Rgb(0xB452E0), Geo.Rgb(0xFFC8F0)),
        ["veloran"] = new(new(Geo.Rgb(0x494B51), Geo.Rgb(0x9C7B56), Geo.Rgb(0xB3946E), Geo.Rgb(0x9E5740), Geo.Rgb(0x2B211B), Geo.Rgb(0x6C6836)), Geo.Rgb(0xB04F30), Geo.Rgb(0xCB8F78), Geo.Rgb(0x0E9AE8), Geo.Rgb(0x7FE6FF)),
        ["vardik"] = new(new(Geo.Rgb(0x3A3032), Geo.Rgb(0x9C8B75), Geo.Rgb(0xBBA98E), Geo.Rgb(0x93444A), Geo.Rgb(0x1D1715), Geo.Rgb(0xD64E1E)), Geo.Rgb(0xE25F1E), Geo.Rgb(0x3E1A16), Geo.Rgb(0xD9821C), Geo.Rgb(0xFFC45A)),
        ["shade"] = new(new(Geo.Rgb(0x4B444B), Geo.Rgb(0x6C6468), Geo.Rgb(0x52474A), Geo.Rgb(0x5E241B), Geo.Rgb(0x15100F), Geo.Rgb(0x9C9496)), Geo.Rgb(0x4A1F1C), Geo.Rgb(0x8C6A5C), Geo.Rgb(0xFF4A36), Geo.Rgb(0xFFE6DC)),
        ["dreamer"] = new(new(Geo.Rgb(0x2B342E), Geo.Rgb(0x55604F), Geo.Rgb(0x9A9880), Geo.Rgb(0x7C4A4C), Geo.Rgb(0x1A231B), Geo.Rgb(0x26352C)), Geo.Rgb(0x262A24), Geo.Rgb(0x9A9270), Geo.Rgb(0xE0B020), Geo.Rgb(0xFFF0A0)),
        ["brood"] = new(new(Geo.Rgb(0x15171B), Geo.Rgb(0x2A2D33), Geo.Rgb(0x4B4650), Geo.Rgb(0x7A3340), Geo.Rgb(0x08090B), Geo.Rgb(0x1B3336)), Geo.Rgb(0x141518), Geo.Rgb(0x5E6A60), Geo.Rgb(0x9BE03A), Geo.Rgb(0xECFFB0)),
        ["thicket"] = new(new(Geo.Rgb(0x2A221F), Geo.Rgb(0x4A3D35), Geo.Rgb(0x75655A), Geo.Rgb(0x86303C), Geo.Rgb(0x120E0D), Geo.Rgb(0x33203A)), Geo.Rgb(0x1B1716), Geo.Rgb(0x83735E), Geo.Rgb(0xD8265A), Geo.Rgb(0xFFB0A8)),
    };

    /// <summary>Turns a colour around the wheel without making it lighter or darker.</summary>
    internal static Vector3 Hue(Vector3 c, float degrees)
    {
        var grey = Vector3.Normalize(Vector3.One);
        var turned = Vector3.Transform(c, Quaternion.CreateFromAxisAngle(grey, degrees * MathF.PI / 180));
        float Seen(Vector3 v) => Vector3.Dot(v, new(0.3f, 0.59f, 0.11f));
        turned = Vector3.Clamp(turned, Vector3.Zero, Vector3.One);
        return Vector3.Clamp(turned * (Seen(c) / MathF.Max(Seen(turned), 0.02f)), Vector3.Zero, Vector3.One);
    }

    private Vector3 Tint(Vector3 c)
    {
        float dark = _recipe["dark"], hue = _recipe["hue"], vivid = _recipe["vivid"];
        var random = Rng.For(_recipe.Seed, "colour");
        if (_recipe.Seed != 1) { dark += random.Signed() * 0.25f; hue += random.Signed() * 14; }
        return Tinted(c, hue, vivid, dark);
    }
    /// <summary>A colour of the design after the colour sliders.</summary>
    internal static Vector3 Tinted(Vector3 c, float hue, float vivid, float dark)
    {
        c = Hue(c, hue);
        c = Vector3.Lerp(new(Vector3.Dot(c, new(0.3f, 0.59f, 0.11f))), c, 1 + vivid * 0.7f) * MathF.Pow(1.45f, -dark);
        return Vector3.Clamp(c, new(0.01f), new(0.97f));
    }
    private Vector3 Lit(Vector3 c) => Hue(c, _recipe["light"]);
    /// <summary>As it was designed, before any slider.</summary>
    private Look Design => _recipe.Take == "shade" ? Coat(Looks["shade"]) : _recipe.Take == "vardik" ? Kinds(Looks["vardik"]) : Looks.TryGetValue(_recipe.Take, out var own) ? own : Looks[Bug.Kind(_recipe.Take)];
    private Look? _colours;
    /// <summary>The colours of the design after seed, sliders and what somebody picked. Nothing that comes from here is tinted again.</summary>
    private Look Colours => _colours ??= Coloured();

    private Look Coloured()
    {
        var (skin, shell, tip, light, hot) = Design;
        var side = Tint(skin.Side);
        // One colour for all of the skin keeps its light and dark places apart.
        Vector3 Skin(string key, Vector3 design)
        {
            var c = Tint(design);
            if (_recipe.Colours.ContainsKey("skin")) c = Vector3.Clamp(_recipe.Colour("skin", c) * (Seen(c) / MathF.Max(Seen(side), 0.02f)), Vector3.Zero, Vector3.One);
            return _recipe.Colour(key, c);
        }
        // The raw flesh of the large animals is red whatever their skin looks like.
        var flush = _recipe.Body is "beast" or "deep" or "iron" or "pack" or "lurker" or "spore" or "wild" ? skin.Flush : Tint(skin.Flush);
        var glow = _recipe.Colour("light", Lit(light));
        return new(new(Skin("back", skin.Back), Skin("side", skin.Side), Skin("belly", skin.Belly), _recipe.Colour("flush", flush), Skin("crease", skin.Crease), Skin("spot", skin.Spot)),
            _recipe.Colour("shell", Tint(shell)), _recipe.Colour("tip", Tint(tip)), glow, _recipe.Colour("hot", Brightest(_recipe, glow, Lit(hot))));
    }

    /// <summary>The hottest places of a light somebody picked are paler, like those of the designs.</summary>
    internal static Vector3 Brightest(Recipe r, Vector3 light, Vector3 design) => r.Colours.ContainsKey("light") ? Vector3.Lerp(light, Vector3.One, 0.5f) : design;
    private static float Seen(Vector3 v) => Vector3.Dot(v, new(0.3f, 0.59f, 0.11f));

    public IReadOnlyList<Swatch> Swatches()
    {
        var c = Colours;
        // Without those that are nowhere on it. A test looks.
        string[] none = _recipe.Take switch { "brood" => ["shell", "tip"], "dreamer" or "drifter" or "veloran" => ["teeth"], _ => [] };
        List<Swatch> all =
        [
            new("skin", "Whole skin", "All of its skin at once. Light and dark places stay apart", _recipe.Colour("skin", Tint(Design.Skin.Side))),
            new("back", "Back", "", c.Skin.Back), new("side", "Sides", "", c.Skin.Side), new("belly", "Belly", "", c.Skin.Belly),
            new("spot", "Markings", "", c.Skin.Spot), new("crease", "Creases", "", c.Skin.Crease), new("flush", "Raw flesh", "Lips, gums and sore places", c.Skin.Flush),
            new("shell", "Shell", "Plates, spikes and claws", c.Shell), new("tip", "Shell edges", "And the tips of spikes", c.ShellTip), new("teeth", "Teeth", "", Bone),
            new("light", "Glow", "", c.Light), new("hot", "Glow, brightest", "", c.Hot),
        ];
        if (_recipe.Take == "siren")
        {
            // Its shells are caps.
            int shell = all.FindIndex(s => s.Key == "shell");
            (all[shell], all[shell + 1]) = (new("shell", "Caps", "All the fungus, from above. Claws too", c.Shell), new("tip", "Rims", "Of caps and shelves", c.ShellTip));
            all.Insert(shell + 2, new("gills", "Gills", "All the fungus, from below", Gills));
        }
        if (_recipe.Take == "vardik")
        {
            int shell = all.FindIndex(s => s.Key == "shell");
            (all[shell], all[shell + 1]) = (new("shell", "Spines", "", c.Shell), new("tip", "Ends of the spines", "And their edges", c.ShellTip));
            all.Insert(shell + 2, new("claws", "Beak and claws", "", Claws));
        }
        if (_recipe.Take == "veloran")
        {
            int shell = all.FindIndex(s => s.Key == "shell");
            (all[shell], all[shell + 1]) = (new("shell", "Crest", "", c.Shell), new("tip", "Plates", "The row on its back, and the rim of its crest", c.ShellTip));
            all.Insert(shell + 2, new("claws", "Nails", "", Claws));
            all[all.FindIndex(s => s.Key == "spot")] = new("spot", "Moss", "", c.Skin.Spot);
            all[all.FindIndex(s => s.Key == "back")] = new("back", "Bands", "The dark blotches", c.Skin.Back);
            all[all.FindIndex(s => s.Key == "flush")] = new("flush", "Face", "", c.Skin.Flush);
        }
        if (_recipe.Take.EndsWith(Beast.Machine)) all.AddRange([new("lamps", "Lamps", "What glows on the machine", Lamps), new("paint", "Paint", "Of guards and pistons", Warning), new("coat", "Steel coat", "Paint on the other steel", Drab)]);
        if (_recipe.Take.EndsWith(Beast.War)) all.Add(new("runes", "Runes", "The light in its armour", RuneLight));
        return [.. all.Where(s => !none.Contains(s.Key))];
    }

    private void Mark(MarkKind kind, Vector3 a, Vector3 b, float radius, float amount = 1) => _marks.Add(new(kind, a, b, radius, amount));

    private Slick Skin()
    {
        return new()
        {
            Palette = Colours.Skin, Shell = Colours.Shell, ShellEdge = Colours.ShellTip,
            Light = Colours.Light, Hot = Colours.Hot, Glow = _recipe["glow"], Marks = _marks, Grain = _grain, Inside = _inside, Throat = _throat, Armour = _shell, Suckers = _suckers, Growth = _growth, Belts = _belts, Spotted = _recipe.Take == "tripod", Seed = _seed,
            Rough = _recipe["rough"], Pattern = _recipe["pattern"], Wet = _recipe["wet"], Dirt = _recipe["dirt"] * (_recipe.Take == "drifter" ? 0.3f : 1), Stripes = _recipe.Take switch { "tripod" => 2.6f, "gaper" => 3.4f, "lasher" => 5.5f, "dreamer" => 2.8f, "brood" => 1.7f, "thicket" => 3.0f, _ => 2.1f },
        };
    }

    private Func<Vector3, Vector3, uint, IFinish> Growing(Vector3 root, Vector3 tip, float rings, float rough) => (a, b, seed) => new Growth { Root = a, Tip = b, AtRoot = root, AtTip = tip, Rings = rings, Rough = rough, Seed = seed, RingDepth = 0.006f };
    private Func<Vector3, Vector3, uint, IFinish> Chitin(float rings) => Growing(Colours.Shell, Colours.ShellTip, rings, 0.38f);
    private Vector3 Bone => _recipe.Colour("teeth", Geo.Rgb(0xDCCBA6));
    private static readonly Vector3 Gum = Geo.Rgb(0x6B3B30);
    private Func<Vector3, Vector3, uint, IFinish> Tooth() => Growing(Gum, Bone, 0, 0.3f);

    private void Spike(string name, Slot slot, string bone, Vector3 root, Vector3 middle, Vector3 tip, float radius, int rows, int sides, int[] budget, Func<Vector3, Vector3, uint, IFinish> finish, float density)
        => _hard.Add(Pieces.Spike(name, slot, bone, root, middle, tip, radius, rows, sides, budget, finish(root, tip, _seed + (uint)(name.Length * 7 + name[^1])), density));

    /// <summary>How deep eyes lie, in their own radius, and how angry they look, from 0 up. The usual monster is not in a good mood.</summary>
    private float Sunken => Math.Clamp((_recipe.Take switch { "hollow" => 0.95f, "veloran" => 0.34f, _ => 0.75f }) + 0.45f * _recipe["sockets"], 0.1f, 2);
    private float Anger => Math.Clamp((_recipe.Take == "veloran" ? -0.10f : 0.45f) + 0.65f * _recipe["angry"], -0.4f, 1.4f);
    private readonly List<(string Name, string Bone, Vector3 At, Vector3 Look, float Radius, bool Below)> _lids = [];

    /// <summary>
    /// An eye in the skin in the direction <paramref name="way"/> from <paramref name="from"/>: a pit, a brow over it, two lids.
    /// </summary>
    /// <param name="skull">Whether it lies in bare bone, which has a hole for it already and no lids.</param>
    /// <param name="brow">How heavy its brow is, or 0 for a small eye beside another.</param>
    private void Eye(string name, string bone, Vector3 from, Vector3 way, float radius, float far, float sunk = 0, bool skull = false, float brow = 1)
    {
        way = Geo.Unit(way);
        var trunk = _clay["trunk"];
        var skin = Clay.Touch(trunk.Distance, from, way, far);
        var look = Geo.Unit(Geo.Unit(Clay.Slope(trunk.Distance, skin, 0.05f)) + way);
        float deep = skull ? Math.Clamp(0.8f * _recipe["sockets"], 0, 1.5f) : Sunken, angry = skull ? MathF.Max(0, _recipe["angry"]) : Anger;
        if (brow == 0) deep *= 0.45f;
        var (up, toward, sided) = Pieces.EyeFrame(skin, look, radius);
        var at = skin + look * radius * (0.12f - (skull ? sunk : 0) - deep);
        if (deep > 0.01f)
        {
            // Turned a little with the brow, and wider at the skin than at the eye.
            var turn = Quaternion.CreateFromRotationMatrix(new Matrix4x4(toward.X, toward.Y, toward.Z, 0, up.X, up.Y, up.Z, 0, Vector3.Cross(toward, up).X, Vector3.Cross(toward, up).Y, Vector3.Cross(toward, up).Z, 0, 0, 0, 0, 1));
            trunk.Oval(skin - look * radius * 0.1f - up * radius * 0.2f, new Vector3(1.75f + 0.45f * deep, 1.45f + 0.35f * deep, 0.35f + 0.95f * deep) * (brow > 0 ? 1 : 0.62f) * radius, radius * 0.7f, turn, cut: true);
        }
        trunk.Ball(at - look * radius * 0.42f, radius * 1.22f, radius * 0.7f);
        if (brow > 0 && (!skull || angry > 0))
        {
            // The brow: with anger its inner end comes down and forward.
            float slant = 0.55f * angry * sided * brow, high = 1.85f - 0.22f * angry + 0.25f * deep;
            Vector3 On(float x, float y, float z) => skin + (toward * x + up * y + look * z) * radius;
            float thick = (0.42f + 0.20f * MathF.Max(0, angry) + 0.10f * deep) * brow;
            trunk.Tube(On(1.55f, high - 0.35f - slant, 0.02f + 0.25f * angry * brow), On(-1.70f, high - 0.45f + slant * 0.7f, -0.25f), V(1.5f, 0.85f) * thick * radius, V(1.7f, 1) * thick * radius, V(1.2f, 0.6f) * thick * radius, up, radius * 0.7f, On(0, 0.45f, 0.10f + 0.25f * angry * brow) - skin);
        }
        _hard.Add(Pieces.Eye(name, bone, at, look, radius, _recipe.Take == "veloran" ? new Core.Eye { Middle = at, Look = look, Radius = radius, Iris = Geo.Rgb(0x3E2415), White = 0.22f, Seed = _seed } : new Lamp { Middle = at, Look = look, Light = Colours.Light, Hot = Colours.Hot, Glow = _recipe["glow"], Seed = _seed, Slit = _recipe.Take is "gaper" or "brood" or "lasher" or "vardik" }, [36, 16, 8, 4]));
        if (!skull) { _lids.Add((name, bone, at, look, radius, false)); _lids.Add((name, bone, at, look, radius, true)); }
        _spots.Add((skin, radius));
        Mark(MarkKind.Fold, at - look * radius * 0.4f, at + look, radius * 2.3f, 0.35f);
        Mark(MarkKind.Tender, at, at, radius * 2.0f, 0.9f);
        _landmarks.TryAdd(name, at);
    }

    /// <summary>Where eyes are: the mesh is finer there.</summary>
    private readonly List<(Vector3 At, float Radius)> _spots = [];
    private float NearEye(Vector3 p) { float near = 0; foreach (var (at, r) in _spots) near = MathF.Max(near, 1 - Geo.Smooth(1.2f, 2.7f, Vector3.Distance(p, at) / r)); return near; }

    /// <summary>Lids wear the same skin as the body, so they are made when that is finished.</summary>
    private IEnumerable<Part> Lids(IFinish skin)
    {
        foreach (var (name, bone, at, look, radius, below) in _lids)
        {
            var (up, toward, sided) = Pieces.EyeFrame(at, look, radius);
            float slant = (below ? 0.12f : 0.42f) * Anger * sided + 0.05f;
            Vector3 across = toward * MathF.Cos(slant) - up * MathF.Sin(slant), high = up * MathF.Cos(slant) + toward * MathF.Sin(slant);
            float open = below ? 0.62f - 0.16f * MathF.Max(0, Anger) : 0.60f - 0.30f * Anger;
            yield return Pieces.Eyelid((below ? "lower lid of " : "upper lid of ") + name, Slot.Skin, bone, at, look, across, below ? -high : high, radius * 1.05f, open, 0.46f, below ? 0.13f : 0.16f, (below, _spots.Count > 6) switch { (true, false) => [24, 8, 0, 0], (false, false) => [38, 14, 0, 0], (true, true) => [10, 4, 0, 0], _ => [20, 8, 0, 0] }, skin, _clay.Distance);
        }
    }
}

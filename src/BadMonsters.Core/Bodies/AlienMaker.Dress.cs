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
    private Look Colours => Looks.TryGetValue(_recipe.Take, out var own) ? own : Looks[Bug.Kind(_recipe.Take)];

    private void Mark(MarkKind kind, Vector3 a, Vector3 b, float radius, float amount = 1) => _marks.Add(new(kind, a, b, radius, amount));

    private Slick Skin()
    {
        var p = Colours.Skin;
        return new()
        {
            Palette = new(Tint(p.Back), Tint(p.Side), Tint(p.Belly), Tint(p.Flush), Tint(p.Crease), Tint(p.Spot)), Shell = Tint(Colours.Shell), ShellEdge = Tint(Colours.ShellTip),
            Light = Lit(Colours.Light), Hot = Lit(Colours.Hot), Glow = _recipe["glow"], Marks = _marks, Grain = _grain, Inside = _inside, Throat = _throat, Armour = _shell, Suckers = _suckers, Growth = _growth, Belts = _belts, Spotted = _recipe.Take == "tripod", Seed = _seed,
            Rough = _recipe["rough"], Pattern = _recipe["pattern"], Wet = _recipe["wet"], Dirt = _recipe["dirt"] * (_recipe.Take == "drifter" ? 0.3f : 1), Stripes = _recipe.Take switch { "tripod" => 2.6f, "gaper" => 3.4f, "lasher" => 5.5f, "dreamer" => 2.8f, "brood" => 1.7f, "thicket" => 3.0f, _ => 2.1f },
        };
    }

    private Func<Vector3, Vector3, uint, IFinish> Growing(Vector3 root, Vector3 tip, float rings, float rough) => (a, b, seed) => new Growth { Root = a, Tip = b, AtRoot = root, AtTip = tip, Rings = rings, Rough = rough, Seed = seed, RingDepth = 0.006f };
    private Func<Vector3, Vector3, uint, IFinish> Chitin(float rings) => Growing(Tint(Colours.Shell), Tint(Colours.ShellTip), rings, 0.38f);
    private static readonly Vector3 Bone = Geo.Rgb(0xDCCBA6), Gum = Geo.Rgb(0x6B3B30);
    private Func<Vector3, Vector3, uint, IFinish> Tooth() => Growing(Gum, Bone, 0, 0.3f);

    private void Spike(string name, Slot slot, string bone, Vector3 root, Vector3 middle, Vector3 tip, float radius, int rows, int sides, int[] budget, Func<Vector3, Vector3, uint, IFinish> finish, float density)
        => _hard.Add(Pieces.Spike(name, slot, bone, root, middle, tip, radius, rows, sides, budget, finish(root, tip, _seed + (uint)(name.Length * 7 + name[^1])), density));

    /// <summary>An eye that sits on the skin in the direction <paramref name="way"/> from <paramref name="from"/>, in a ring of flesh.</summary>
    private void Eye(string name, string bone, Vector3 from, Vector3 way, float radius, float far, float sunk = 0)
    {
        way = Geo.Unit(way);
        var trunk = _clay["trunk"];
        var skin = Clay.Touch(trunk.Distance, from, way, far);
        var look = Geo.Unit(Geo.Unit(Clay.Slope(trunk.Distance, skin, 0.05f)) + way);
        var at = skin + look * radius * (0.12f - sunk);
        trunk.Ball(at - look * radius * 0.42f, radius * 1.22f, radius * 0.7f);
        _hard.Add(Pieces.Eye(name, bone, at, look, radius, new Lamp { Middle = at, Look = look, Light = Lit(Colours.Light), Hot = Lit(Colours.Hot), Glow = _recipe["glow"], Seed = _seed, Slit = _recipe.Take is "gaper" or "brood" or "lasher" }, [28, 14, 8, 4]));
        Mark(MarkKind.Fold, at - look * radius * 0.4f, at + look, radius * 2.3f, 0.35f);
        Mark(MarkKind.Tender, at, at, radius * 2.0f, 0.9f);
        _landmarks.TryAdd(name, at);
    }
}

using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The fed kinds: the same bug after it has eaten. Its belly has swollen until its plates no longer meet, light shows through the
/// skin between them, its lamps are fat with something pink in the middle, and what is left of its meal still hangs on its back.
/// Everything here does nothing at all while <see cref="_fed"/> is 0, except for the scraps, so that the plain kinds stay what they are.
/// </summary>
internal sealed partial class BugMaker
{
    /// <summary>How thick a leg is. The front ones of a fed one have to carry more. On the brute they are pillars already: much thicker, however much it eats, and it could not fold them under itself.</summary>
    private float Leg(int row) => _thick * (1 + (row != 0 ? 0.08f : Bug.Kind(_recipe.Take) == "brute" ? 0.20f : 0.42f) * (row != 0 ? _fed : MathF.Min(1, _fed)));
    /// <summary>How pink the middle of a light is.</summary>
    private float Heart => 0.85f * MathF.Min(1.2f, _fed);

    /// <summary>Lets the light of the belly through the skin of a piece.</summary>
    /// <param name="skin">What it is where no light comes through.</param>
    /// <param name="where">Where it is stretched so thin, from 0 to 1.</param>
    private IFinish Stretched(string name, IFinish skin, Vector3 from, Vector3 to, float radius, Func<Vector3, float> where, float bright = 1) => _fed <= 0 ? skin : new Swollen
    {
        Skin = skin, Where = where, Seed = Own(name) + 40,
        Light = new() { Middle = (from + to) / 2, Axis = (from - to) * 0.62f, Radius = radius, Light = _look.Light, Hot = _look.Hot, Joint = _look.Joint, Glow = _recipe["glow"] * bright * MathF.Min(1, 0.4f + 0.6f * _fed), Pink = Heart, Seed = Own(name) + 41 },
    };

    /// <summary>A piece of somebody's armour, torn out and grown fast on it.</summary>
    private void Scrap(string name, string bone, Func<Vector3, float> skin, Vector3 inside, Vector3 up, Vector3 back, float half, float length, float thick, int shape)
    {
        var s = Scute.On(skin, inside, up, back, half, length, thick, thick * 0.4f) with { Tilt = 0.5f, Ridge = 0.03f, Outline = Torn[shape % Torn.Length] };
        Vector3 Bolt(float u, float v) => s.World(u * half, v * length, s.Top(u * half, v * length));
        _parts.Add(new()
        {
            Name = name, Slot = Slot.Steel, Skin = s.Distance, Cage = s.Cage(name, 1.0f, "bone:" + bone), Budget = [32, 14, 0, 0], Finer = 1, Rounds = 1, Relax = 0, SoftWeights = 0,
            Finish = new Steel
            {
                Shape = s.Distance, Color = Geo.Rgb(0x64686A), Coat = shape % 3 == 1 ? Geo.Rgb(0x7D7A6C) : Geo.Rgb(0x4B5237), Bolts = [(Bolt(-0.45f, -0.30f), s.Up, half * 0.09f), (Bolt(0.45f, -0.30f), s.Up, half * 0.09f)],
                Blood = p => Geo.Smooth(0.05f, 0.45f, Noise.Fractal(p / half * 0.9f, Own(name) + 3, 3) + 0.12f), Rust = 0.35f, Dirt = _recipe["dirt"], Edge = half * 0.05f, Corners = false, Seed = Own(name),
            },
        });
    }

    private static readonly Vector2[][] Torn =
    [
        [new(0, -0.50f), new(0.90f, -0.52f), new(1, 0.10f), new(0.55f, 0.32f), new(0.10f, 0.52f), new(-0.45f, 0.30f), new(-0.95f, 0.38f), new(-0.92f, -0.46f)],
        [new(0.1f, -0.52f), new(0.70f, -0.50f), new(0.96f, -0.05f), new(0.90f, 0.50f), new(0.15f, 0.40f), new(-0.50f, 0.52f), new(-1.0f, 0.02f), new(-0.72f, -0.45f)],
        [new(0, -0.55f), new(0.62f, -0.40f), new(1, -0.25f), new(0.80f, 0.42f), new(0, 0.50f), new(-0.70f, 0.36f), new(-0.85f, -0.10f), new(-0.60f, -0.52f)],
    ];

    /// <summary>A thread of silk that sticks to its back at both ends, or hangs down at one.</summary>
    private void Silken(string name, string bone, Func<Vector3, float> skin, Vector3 from, Vector3 upFrom, Vector3 to, Vector3 upTo, float sag, float radius)
    {
        Vector3 On(Vector3 at, Vector3 up) => Clay.Touch(skin, at, up, 1.2f * _body);
        Vector3 a = On(from, upFrom), b = upTo == default ? to : On(to, upTo);
        // One that hangs falls away from where it sticks, and grows thin.
        if (upTo == default) sag = 0.22f * Vector3.Distance(a, b);
        Thread(name, bone, a, bone, b, sag, radius * (upTo == default ? 0.7f : 0.8f), [34, 12, 0, 0], new Strand { Color = AlienMaker.Tinted(Geo.Rgb(0xC7B38F), _hue, _recipe["vivid"], _dark), Rough = 0.5f, Seed = Own(name) }, upTo == default ? 2.0f : 2.6f, upTo == default ? 0.5f : 2.6f);
    }
}

/// <summary>Skin of any kind that has been stretched until light comes through it in places.</summary>
internal sealed class Swollen : IFinish
{
    public required IFinish Skin { get; init; }
    public required Lantern Light { get; init; }
    public required Func<Vector3, float> Where { get; init; }
    public uint Seed { get; init; }

    private float Thin(Vector3 p) => Geo.Smooth(0.35f, 0.65f, Where(p) + Noise.Fractal(p / Light.Radius * 4, Seed, 2) * 0.16f);
    public float Relief(Vector3 p) => Geo.Lerp(Skin.Relief(p), Light.Relief(p) * 0.6f, Thin(p));
    public Texel Paint(Vector3 p, Vector3 normal, float relief, float open)
    {
        float thin = Thin(p);
        Texel a = Skin.Paint(p, normal, relief, open), b = Light.Paint(p, normal, relief, open);
        // Dark where it goes under a plate, as light does not make its own hole wider.
        return new(Vector3.Lerp(a.Color, b.Color, thin), Geo.Lerp(a.Rough, b.Rough, thin), Geo.Lerp(a.Glow, b.Glow, thin) * Geo.Lerp(0.55f, 1, Geo.Smooth(0.1f, 0.6f, open)));
    }
}

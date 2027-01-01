namespace BadMonsters.Core.Bodies;

/// <summary>What people turn into when something goes on using them. Built by the brute's maker, with bones where the brute has meat.</summary>
public sealed class Ghoul : Body
{
    public override string Id => "ghoul";
    public override string Label => "Ghoul";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("wailer", "Wailer", "Starved and far too tall, with hands down to its knees and a mouth that has torn its own cheeks.", 2.5f),
    ];
    public override IReadOnlyList<Slider> Sliders { get; } =
    [
        new(Height, "Height", "Size", 1f, 8f, 2.5f, "In metres"),
        new("bulk", "Bulk", "Size", -1, 1, 0, "Thickness of everything"),
        new("shoulders", "Shoulders", "Body", -1, 1, 0),
        new("ribs", "Ribcage", "Body", -1, 1, 0),
        new("arms", "Arm length", "Limbs", -1, 1, 0),
        new("hands", "Hands", "Limbs", -1, 1, 0),
        new("legs", "Leg length", "Limbs", -1, 1, 0),
        new("claws", "Claws", "Limbs", -1, 1, 0),
        new("head", "Head", "Head", -1, 1, 0),
        new("mouth", "Mouth", "Head", -1, 1, 0, "How far it is torn open"),
        new("teeth", "Teeth", "Head", -1, 1, 0),
        new("hair", "Hair", "Head", -1, 1, 0, "How long it is"),
        new("rough", "Wrinkles", "Skin", 0, 2, 1, "", false),
        new("blotch", "Blotches", "Skin", 0, 2, 1, "Blood under the skin", false),
        new("scars", "Wounds", "Skin", 0, 1, 0.5f, "", false),
        new("warts", "Warts", "Skin", 0, 2, 0, "", false),
        new("dirt", "Dirt", "Skin", 0, 1, 0.3f, "", false),
        new("dark", "Darkness", "Colour", -1, 1, 0, "", false),
        new("warm", "Warmth", "Colour", -1, 1, 0, "From cold grey to red-brown", false),
        new("vivid", "Strength", "Colour", -1, 1, 0, "", false),
    ];

    public override IReadOnlyList<Slider> Own(string take) => Alien.Gaze;

    public override IReadOnlyList<Swatch> Swatches(Recipe recipe) => BruteMaker.Swatches(recipe);
    public override Sculpture Sculpt(Recipe r) => new BruteMaker(r, Shape(r)).Make();
    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new BruteMoves(recipe, body, skin).All();

    private static float Up(float v, float by) => MathF.Pow(1 + by, v);

    private static BruteShape Shape(Recipe r)
    {
        var s = BruteShape.Wailer;
        var random = Rng.For(r.Seed, "proportions");
        float Vary(float by) => r.Seed == 1 ? 1 : 1 + random.Signed() * by;
        float size = MathF.Log2(r[Height] / r.Design.Height);
        float thick = Up(r["bulk"], 0.20f) * Up(size, 0.07f) * Vary(0.05f), head = Up(r["head"], 0.18f) * Up(size, -0.11f) * Vary(0.04f), arms = Up(r["arms"], 0.17f) * Vary(0.04f), legs = Up(r["legs"], 0.17f) * Vary(0.03f);
        float hands = Up(r["hands"], 0.22f), broad = Up(r["shoulders"], 0.18f) * Vary(0.04f), cage = Up(r["ribs"], 0.14f) * Vary(0.04f), mouth = Up(r["mouth"], 0.26f) * Vary(0.05f);
        float rise = (legs - 1) * (s.Hips.X - 0.1f);
        System.Numerics.Vector2 Lift(System.Numerics.Vector2 v) => v with { X = v.X + rise };
        float limb = thick * Geo.Lerp(1, legs, 0.3f);
        return s with
        {
            Hips = Lift(s.Hips), Waist = Lift(s.Waist), Ribs = Lift(s.Ribs), Shoulders = Lift(s.Shoulders), Neck = Lift(s.Neck), Head = Lift(s.Head), BellyAt = s.BellyAt + System.Numerics.Vector3.UnitY * rise,
            HipSize = s.HipSize * thick, WaistSize = s.WaistSize * thick, RibSize = s.RibSize * Geo.Lerp(1, thick, 0.6f) * cage,
            ShoulderOut = s.ShoulderOut * broad * Geo.Lerp(1, thick, 0.4f), NeckRadius = s.NeckRadius * Geo.Lerp(1, thick, 0.7f),
            HeadSize = s.HeadSize * head, Gape = s.Gape * mouth, JawDepth = s.JawDepth + (mouth - 1) * s.Gape * 1.25f, Hair = s.Hair * Up(r["hair"], 0.6f), Teeth = s.Teeth * Up(r["teeth"], 0.5f) * Vary(0.1f), Claw = s.Claw * Up(r["claws"], 0.6f) * Vary(0.1f),
            Upper = s.Upper * arms, Fore = s.Fore * arms, UpperR = s.UpperR * thick, ElbowR = s.ElbowR * thick, ForeR = s.ForeR * thick, WristR = s.WristR * thick,
            Hand = s.Hand * hands, PalmR = s.PalmR * hands, FingerR = s.FingerR * hands, Finger = s.Finger * hands,
            Knee = s.Knee with { X = 0.1f + (s.Knee.X - 0.1f) * legs },
            ThighR = s.ThighR * limb, KneeR = s.KneeR * limb, CalfR = s.CalfR * limb, AnkleR = s.AnkleR * Geo.Lerp(1, thick, 0.7f), FootR = s.FootR * Geo.Lerp(1, thick, 0.5f), HipOut = s.HipOut * thick, KneeOut = s.KneeOut * Geo.Lerp(1, thick, 0.7f), FootOut = s.FootOut * Geo.Lerp(1, thick, 0.7f),
        };
    }
}

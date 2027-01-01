using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>The big one on two legs. This file: what can be chosen, and how the pieces come together.</summary>
public sealed class Brute : Body
{
    public override string Id => "brute";
    public override string Label => "Brute";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("hauler", "Hauler", "All shoulders. A hump, arms down to the ground, short legs and rhino plates on its back.", 2.7f),
        new("glutton", "Glutton", "All belly. Fat and folds on legs like columns, a small head with a huge jaw.", 3.0f),
        new("stalker", "Stalker", "All sinew. Starved, up on its toes, with a long skull, horns and claws.", 3.2f),
    ];
    public override IReadOnlyList<Slider> Sliders { get; } =
    [
        new(Height, "Height", "Size", 1f, 9f, 3f, "In metres. Large ones get thicker limbs and a smaller head, small ones the opposite."),
        new("bulk", "Bulk", "Size", -1, 1, 0, "Thickness of everything"),
        new("fat", "Fat", "Body", -1, 1, 0),
        new("muscle", "Muscle", "Body", -1, 1, 0, "How clearly the muscles stand out"),
        new("shoulders", "Shoulders", "Body", -1, 1, 0),
        new("hump", "Hump", "Body", -1, 1, 0),
        new("arms", "Arm length", "Limbs", -1, 1, 0),
        new("hands", "Hands", "Limbs", -1, 1, 0),
        new("legs", "Leg length", "Limbs", -1, 1, 0),
        new("head", "Head", "Head", -1, 1, 0),
        new("jaw", "Jaw", "Head", -1, 1, 0),
        new("tusks", "Tusks", "Head", -1, 1, 0),
        new("horns", "Horns", "Head", -1, 1, 0, "Only on takes that have horns"),
        new("rough", "Rough skin", "Skin", 0, 2, 1, "Depth of cracks and wrinkles", false),
        new("warts", "Warts", "Skin", 0, 2, 1, "", false),
        new("scars", "Scars", "Skin", 0, 1, 0.5f, "", false),
        new("dirt", "Dirt", "Skin", 0, 1, 0.5f, "", false),
        new("dark", "Darkness", "Colour", -1, 1, 0, "", false),
        new("warm", "Warmth", "Colour", -1, 1, 0, "From cold grey to red-brown", false),
        new("vivid", "Strength", "Colour", -1, 1, 0, "", false),
    ];

    public override IReadOnlyList<Slider> Own(string take) => Alien.Gaze;

    public override IReadOnlyList<Swatch> Swatches(Recipe recipe) => BruteMaker.Swatches(recipe);
    public override Sculpture Sculpt(Recipe r)
    {
        var usual = r.Take switch { "glutton" => BruteShape.Glutton, "stalker" => BruteShape.Stalker, _ => BruteShape.Hauler };
        return new BruteMaker(r, Shape(usual, r)).Make();
    }

    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new BruteMoves(recipe, body, skin).All();

    private static float Up(float v, float by) => MathF.Pow(1 + by, v);

    private static BruteShape Shape(BruteShape s, Recipe r)
    {
        // A small, private difference per seed. Seed 1 with nothing changed is the design itself.
        var random = Rng.For(r.Seed, "proportions");
        float Vary(float by) => r.Seed == 1 ? 1 : 1 + random.Signed() * by;
        // Twice as tall is eight times as heavy on legs four times as strong, so giants need thicker ones.
        float size = MathF.Log2(r[Height] / r.Design.Height);
        float thick = Up(r["bulk"], 0.18f) * Up(size, 0.07f) * Vary(0.05f), head = Up(r["head"], 0.24f) * Up(size, -0.11f) * Vary(0.05f), arms = Up(r["arms"], 0.17f) * Vary(0.04f), legs = Up(r["legs"], 0.2f) * Up(size, -0.03f) * Vary(0.03f);
        float hands = Up(r["hands"], 0.25f) * Up(size, -0.04f), broad = Up(r["shoulders"], 0.18f) * Vary(0.04f), jaw = Up(r["jaw"], 0.28f) * Vary(0.06f);
        float fat = Math.Clamp(s.Fat + r["fat"] * 0.6f, 0, 1.7f), more = fat - s.Fat;
        float rise = (legs - 1) * (s.Hips.X - 0.1f);
        Vector2 Lift(Vector2 v) => v with { X = v.X + rise };
        return s with
        {
            Hips = Lift(s.Hips), Waist = Lift(s.Waist), Ribs = Lift(s.Ribs), Shoulders = Lift(s.Shoulders), Neck = Lift(s.Neck), Head = Lift(s.Head), BellyAt = s.BellyAt + Vector3.UnitY * rise,
            HipSize = s.HipSize * thick * (1 + more * 0.12f), WaistSize = s.WaistSize * thick * (1 + more * 0.25f), RibSize = s.RibSize * thick * new Vector2(Geo.Lerp(1, broad, 0.6f), 1),
            ShoulderOut = s.ShoulderOut * broad * Geo.Lerp(1, thick, 0.6f), NeckRadius = s.NeckRadius * thick, Hump = MathF.Max(0, s.Hump + r["hump"] * 0.5f), Belly = MathF.Max(0, s.Belly + more * 0.55f), Fat = fat,
            HeadSize = s.HeadSize * head, JawWidth = s.JawWidth * Geo.Lerp(1, jaw, 0.4f), JawDepth = s.JawDepth * jaw, Tusks = s.Tusks * Up(r["tusks"], 0.7f) * Vary(0.15f), Horns = s.Horns * Up(r["horns"], 0.6f) * Vary(0.12f),
            Upper = s.Upper * arms, Fore = s.Fore * arms, UpperR = s.UpperR * thick, ElbowR = s.ElbowR * thick, ForeR = s.ForeR * thick, WristR = s.WristR * thick,
            Hand = s.Hand * hands, PalmR = s.PalmR * hands, FingerR = s.FingerR * hands, Finger = s.Finger * hands,
            Knee = s.Knee with { X = 0.1f + (s.Knee.X - 0.1f) * legs }, Ankle = s.OnToes ? s.Ankle with { X = 0.1f + (s.Ankle.X - 0.1f) * legs } : s.Ankle,
            ThighR = s.ThighR * thick, KneeR = s.KneeR * thick, CalfR = s.CalfR * thick, AnkleR = s.AnkleR * thick, FootR = s.FootR * Geo.Lerp(1, thick, 0.7f), HipOut = s.HipOut * Geo.Lerp(1, thick, 0.6f), KneeOut = s.KneeOut * Geo.Lerp(1, thick, 0.7f), FootOut = s.FootOut * Geo.Lerp(1, thick, 0.7f),
            Cut = Math.Clamp(s.Cut + r["muscle"] * 0.45f - more * 0.25f, 0, 1.4f),
        };
    }
}

namespace BadMonsters.Core.Bodies;

/// <summary>What waits for somebody who is alone. Two legs to be seen on, four to get there.</summary>
public sealed class Lurker : Body
{
    public override string Id => "lurker";
    public override string Label => "Ambush predator";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("hollow", "Hollow Stalker", "Was somebody once. It crouches on hands that are far too long, under a bald skull whose jaw has come off its hinge, and waits until one of you falls behind. When it stands up, it is too late.", 2.3f),
    ];
    public override IReadOnlyList<Slider> Sliders { get; } =
    [
        new(Height, "Height", "Size", 0.5f, 8f, 2.3f, "In metres, when it stands up. It seldom does"),
        .. Alien.Common.Skip(1).Take(6),
        new("waist", "Waist", "Body", -1, 1, 0, "To the left it is even more starved"),
        new("ribs", "Ribs", "Body", -1, 1, 0, "How far they stick out"),
        new("reach", "Arm length", "Body", -1, 1, 0),
        new("hands", "Hands", "Body", -1, 1, 0, "How long its fingers are"),
        new("neck", "Neck length", "Body", -1, 1, 0),
        new("skull", "Skull", "Body", -1, 1, 0, "How large it is"),
        new("mane", "Mane", "Body", -1, 1, 0, "How long the spines on its back are"),
        new("rags", "Rags", "Body", -1, 1, 0, "How long the torn skin hangs down"),
        new("holes", "Holes", "Skin", 0, 1, 0.55f, "Where its flesh has been eaten through", false),
        new("rough", "Rough skin", "Skin", 0, 2, 1, "Depth of strands, folds and wrinkles", false),
        new("raw", "Raw places", "Skin", 0, 1, 0.45f, "Where its skin has split over the flesh", false),
        new("wet", "Wet", "Skin", 0, 1, 0.35f, "", false),
        new("dirt", "Dirt", "Skin", 0, 1, 0.4f, "", false),
        .. Alien.Common.Skip(11),
    ];

    public override IReadOnlyList<Slider> Own(string take) => Alien.Gaze;

    public override IReadOnlyList<Swatch> Swatches(Recipe recipe) => new AlienMaker(recipe).Swatches();
    public override Sculpture Sculpt(Recipe recipe) => new AlienMaker(recipe).Make();
    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new AlienMoves(recipe, body, skin).All();
}

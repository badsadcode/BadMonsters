namespace BadMonsters.Core.Bodies;

/// <summary>What never comes alone. One design, and every seed is another animal of the same herd.</summary>
public sealed class Pack : Body
{
    public override string Id => "pack";
    public override string Label => "Pack hunter";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("shade", "Shade", "A starved hound as tall as a man, with a row of hooks down its back and a tail that has frayed. You see one. The others are behind you. Every seed is another one of the herd.", 1.9f),
    ];
    public override IReadOnlyList<Slider> Sliders { get; } =
    [
        new(Height, "Height", "Size", 0.5f, 8f, 1.9f, "In metres, to the top of its back when it stands, without the hooks"),
        .. Alien.Common.Skip(1).Take(6),
        new("arch", "Arched back", "Body", -1, 1, 0, "How far its back bends up"),
        new("waist", "Waist", "Body", -1, 1, 0, "To the left it is even more starved"),
        new("ribs", "Ribs", "Body", -1, 1, 0, "How far they stick out"),
        new("neck", "Neck length", "Body", -1, 1, 0),
        new("carry", "Head height", "Body", -1, 1, 0, "How high it carries its head"),
        new("ears", "Ears", "Body", -1, 1, 0, "How long they are"),
        new("mane", "Hooks", "Body", -1, 1, 0, "How high the row along its back is"),
        new("tail", "Tail length", "Body", -1, 1, 0),
        new("tuft", "Frayed tail", "Body", -1, 1, 0, "How long the strands at the end of its tail are"),
        new("rough", "Rough skin", "Skin", 0, 2, 1, "Depth of strands, folds and wrinkles", false),
        new("raw", "Raw places", "Skin", 0, 1, 0.5f, "Where its skin has split over the flesh", false),
        new("wet", "Wet", "Skin", 0, 1, 0.3f, "", false),
        new("dirt", "Dirt", "Skin", 0, 1, 0.35f, "", false),
        .. Alien.Common.Skip(11),
    ];

    public override IReadOnlyList<Slider> Own(string take) => Alien.Gaze;

    public override IReadOnlyList<Swatch> Swatches(Recipe recipe) => new AlienMaker(recipe).Swatches();
    public override Sculpture Sculpt(Recipe recipe) => new AlienMaker(recipe).Make();
    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new AlienMoves(recipe, body, skin).All();
}

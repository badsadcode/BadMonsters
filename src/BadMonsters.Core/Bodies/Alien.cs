namespace BadMonsters.Core.Bodies;

/// <summary>Things that did not grow here: other numbers of limbs, no face where one expects it, light under the skin.</summary>
public sealed class Alien : Body
{
    public override string Id => "alien";
    public override string Label => "Alien";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("tripod", "Tripod", "Three heavy legs under one shell. It has eyes all around, so it has no back to sneak up on.", 3.6f),
        new("gaper", "Gaper", "No head. The whole chest is a mouth that opens sideways, between two rows of eyes.", 2.6f),
        new("drifter", "Drifter", "No legs. It hangs in the air on two fins, with two long arms and a train of feelers.", 3.4f),
        new("lasher", "Lasher", "Slim, quick, and in a shell from crest to tail. The tail is longer than the rest of it and ends in three blades that grab.", 2.4f),
    ];
    public override IReadOnlyList<Slider> Sliders => Common;
    /// <summary>What everything made by the <see cref="AlienMaker"/> has in common.</summary>
    internal static readonly Slider[] Common =
    [
        new(Height, "Height", "Size", 0.8f, 12f, 3f, "In metres"),
        new("bulk", "Bulk", "Size", -1, 1, 0, "Thickness of the limbs"),
        new("body", "Body", "Body", -1, 1, 0, "Size of the trunk"),
        new("limbs", "Limb length", "Body", -1, 1, 0),
        new("mouth", "Mouth", "Body", -1, 1, 0),
        new("eyes", "Eyes", "Body", -1, 1, 0),
        new("spikes", "Spikes", "Body", -1, 1, 0, "Spikes, claws and teeth"),
        new("rough", "Rough skin", "Skin", 0, 2, 1, "Depth of ridges, plates and wrinkles", false),
        new("pattern", "Pattern", "Skin", 0, 2, 1, "Strength of its markings", false),
        new("wet", "Wet", "Skin", 0, 1, 0.5f, "", false),
        new("dirt", "Dirt", "Skin", 0, 1, 0.4f, "", false),
        new("hue", "Skin colour", "Colour", -180, 180, 0, "Turns the colour of its skin around the colour wheel, in degrees", false),
        new("dark", "Darkness", "Colour", -1, 1, 0, "", false),
        new("vivid", "Strength", "Colour", -1, 1, 0, "", false),
        new("glow", "Glow", "Glow", 0, 1.5f, 1, "", false),
        new("light", "Glow colour", "Glow", -180, 180, 0, "Turns the colour of its light around the colour wheel, in degrees", false),
    ];

    /// <summary>For everything whose eyes sit in something.</summary>
    internal static readonly Slider[] Gaze =
    [
        new("sockets", "Eye sockets", "Eyes", -1, 1, 0, "How deep its eyes lie"),
        new("angry", "Angry look", "Eyes", -1, 1, 0, "Pulls brows and lids down toward the nose. To the left it looks almost friendly"),
    ];
    public override IReadOnlyList<Slider> Own(string take) => Gaze;

    public override IReadOnlyList<Swatch> Swatches(Recipe recipe) => new AlienMaker(recipe).Swatches();
    public override Sculpture Sculpt(Recipe recipe) => new AlienMaker(recipe).Make();

    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new AlienMoves(recipe, body, skin).All();
}

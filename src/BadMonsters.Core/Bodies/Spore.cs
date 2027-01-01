namespace BadMonsters.Core.Bodies;

/// <summary>Fungus that has learned to stand up.</summary>
public sealed class Spore : Body
{
    public override string Id => "spore";
    public override string Label => "Spore entity";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("siren", "Fungal Siren", "From a distance somebody tall in a wide hat is standing in the cave, and sings. Nearer there is no hat and no dress, only caps and shelves that have grown out of her, and light between the gills. Whoever breathes it in comes closer.", 2.5f),
    ];
    public override IReadOnlyList<Slider> Sliders { get; } =
    [
        new(Height, "Height", "Size", 0.5f, 10f, 2.5f, "In metres, to the top of its cap"),
        .. Alien.Common.Skip(1).Take(6),
        new("waist", "Waist", "Body", -1, 1, 0, "To the left it is thinner"),
        new("reach", "Arm length", "Body", -1, 1, 0),
        new("hands", "Hands", "Body", -1, 1, 0, "How long its fingers are"),
        new("neck", "Neck length", "Body", -1, 1, 0),
        new("cap", "Cap size", "Fungus", -1, 1, 0, "All the caps on its head"),
        new("dome", "Cap shape", "Fungus", -1, 1, 0, "To the left a flat plate, to the right a bell"),
        new("frill", "Wavy rims", "Fungus", -1, 1, 0, "How far all rims go up and down"),
        new("mantle", "Mantle", "Fungus", -1, 1, 0, "Size of the shelves on chest, back and arms"),
        new("skirt", "Skirt", "Fungus", -1, 1, 0, "Size of the shelves around hips and legs"),
        new("threads", "Threads", "Fungus", -1, 1, 0, "How long the slime hangs from its rims"),
        new("gills", "Gills and wrinkles", "Skin", 0, 2, 1, "How deep they are", false),
        new("mould", "Mould", "Skin", 0, 1, 0.5f, "How far the fungus has spread under its skin", false),
        new("rough", "Rough skin", "Skin", 0, 2, 1, "Depth of strands, folds and wrinkles", false),
        new("raw", "Raw places", "Skin", 0, 1, 0.15f, "Where its skin has split over the flesh", false),
        new("wet", "Wet", "Skin", 0, 1, 0.55f, "", false),
        new("dirt", "Dirt", "Skin", 0, 1, 0.35f, "", false),
        .. Alien.Common.Skip(11),
    ];

    public override IReadOnlyList<Slider> Own(string take) => Alien.Gaze;

    public override IReadOnlyList<Swatch> Swatches(Recipe recipe) => new AlienMaker(recipe).Swatches();
    public override Sculpture Sculpt(Recipe recipe) => new AlienMaker(recipe).Make();
    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new AlienMoves(recipe, body, skin).All();
}

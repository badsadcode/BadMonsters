namespace BadMonsters.Core.Bodies;

/// <summary>Animals of another world. They are not out to get anybody; some of them only want to be left alone, and say so.</summary>
public sealed class Wild : Body
{
    public override string Id => "wild";
    public override string Label => "Alien wildlife";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("vardik", "Vardik", "A territorial lizard with the beak of an eagle and a mane of spines. Lying flat they mean that you may pass. Standing up they mean that you have just been told.", 1.15f),
        new("veloran", "Veloran", "A gentle giant that eats grass and carries a meadow on its back. Its neck glows when it talks to its herd, and the crest keeps it cool.", 2.7f),
    ];
    public override IReadOnlyList<Slider> Sliders { get; } =
    [
        new(Height, "Height", "Size", 0.3f, 8f, 1.2f, "In metres, to the top of its back when it stands, without what grows on it"),
        .. Alien.Common.Skip(1).Take(6),
        new("neck", "Neck length", "Body", -1, 1, 0),
        new("carry", "Head height", "Body", -1, 1, 0, "How high it carries its head"),
        new("tail", "Tail length", "Body", -1, 1, 0),
        new("rough", "Rough skin", "Skin", 0, 2, 1, "Depth of scales, folds and wrinkles", false),
        new("pattern", "Pattern", "Skin", 0, 2, 1, "Strength of its markings", false),
        new("wet", "Wet", "Skin", 0, 1, 0.15f, "", false),
        new("dirt", "Dust", "Skin", 0, 1, 0.35f, "", false),
        .. Alien.Common.Skip(11).Take(3),
    ];

    public override IReadOnlyList<Slider> Own(string take) => take == "veloran" ?
    [
        .. Alien.Gaze,
        new("crest", "Crest", "Body", -1, 1, 0, "Size of the two leaves on its head"),
        new("feelers", "Feelers", "Body", -1, 1, 0, "How long the four under its chin are"),
        new("moss", "Moss", "Skin", 0, 1.5f, 1, "How much grows on its back", false),
        Alien.Common[^2], Alien.Common[^1],
    ] :
    [
        .. Alien.Gaze,
        new("quills", "Spines", "Spines", -1, 1, 0, "How long they are"),
        new("raised", "Raised spines", "Spines", -1, 1, 0, "How far they stand up when it is calm. In a threat they rise from there"),
        new("coat", "Coat", "Colour", -1, 1, 0, "Left the yellow kind, in the middle the red one, right the blue one, and everything between them", false),
        new("glow", "Eyeshine", "Glow", 0, 1.5f, 0.25f, "How much its eyes shine in the dark", false),
        Alien.Common[^1],
    ];

    public override IReadOnlyList<Swatch> Swatches(Recipe recipe) => new AlienMaker(recipe).Swatches();
    public override Sculpture Sculpt(Recipe recipe) => new AlienMaker(recipe).Make();
    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new AlienMoves(recipe, body, skin).All();
}

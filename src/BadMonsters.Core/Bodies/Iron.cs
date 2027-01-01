namespace BadMonsters.Core.Bodies;

/// <summary>Big animals that grew their own armour, out of what they eat: rock.</summary>
public sealed class Iron : Body
{
    /// <summary>How the name of the one ends whose tail is nearly as long as the rest of it.</summary>
    internal const string Longtail = "_longtail";

    public override string Id => "iron";
    public override string Label => "Ironclad";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("ironback", "Ironback", "A hill that has noticed you. Slabs of rusty stone from its nose to its rump, a horn as long as a man, and one way to settle an argument: in a straight line. When it is annoyed the slabs stand up.", 4.5f),
        new("ironback" + Longtail, "Ironback Longtail", "The ironback with a tail nearly as long as the rest of it, in slabs and points down to the tip. It swings behind it, a moment late, and nobody stands there twice.", 4.5f),
    ];
    public override IReadOnlyList<Slider> Sliders { get; } =
    [
        new(Height, "Height", "Size", 0.6f, 14f, 4.5f, "In metres, to the top of its back when it stands, without the armour"),
        .. Alien.Common.Skip(1).Take(6),
        new("horn", "Horn", "Body", -1, 1, 0, "How long the one on its nose is"),
        new("carry", "Head height", "Body", -1, 1, 0, "How high it carries its head"),
        new("plates", "Plates", "Armour", -1, 1, 0, "How large its slabs are"),
        new("ragged", "Broken edges", "Armour", -1, 1, 0, "How long the teeth at the free ends of its slabs are"),
        new("raised", "Raised plates", "Armour", -1, 1, 0, "How far its slabs stand off its back"),
        new("rough", "Rough skin", "Skin", 0, 2, 1, "Depth of cracks, folds and layers", false),
        new("rust", "Rust", "Skin", 0, 1, 0.5f, "", false),
        new("wet", "Wet", "Skin", 0, 1, 0.15f, "", false),
        new("dirt", "Dust", "Skin", 0, 1, 0.4f, "", false),
        .. Alien.Common.Skip(11),
    ];

    public override IReadOnlyList<Slider> Own(string take) => take.EndsWith(Longtail) ? [.. Alien.Gaze, new("tail", "Tail length", "Body", -1, 1, 0, "")] : Alien.Gaze;

    public override IReadOnlyList<Swatch> Swatches(Recipe recipe) => new AlienMaker(recipe).Swatches();
    public override Sculpture Sculpt(Recipe recipe) => new AlienMaker(recipe).Make();

    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new AlienMoves(recipe, body, skin).All();
}

namespace BadMonsters.Core.Bodies;

/// <summary>What lives under the sand. It has no legs and no front end that bites: its mouth is a seam under its throat.</summary>
public sealed class Worm : Body
{
    public override string Id => "worm";
    public override string Label => "Worm";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("czerw", "Czerw", "Nine times as long as it is high. A blind plough for a skull, tiles of sandstone down its back, spades along its sides. Its mouth is a seam under the throat: ten ribs that unfold like a hood and close over what stands below.", 4f),
    ];
    public override IReadOnlyList<Slider> Sliders { get; } =
    [
        new(Height, "Height", "Size", 0.3f, 12f, 4f, "In metres, lying on the ground. It is nine times as long"),
        new("bulk", "Bulk", "Size", -1, 1, 0, "How thick it is for its length"),
        new("limbs", "Length", "Body", -1, 1, 0),
        new("body", "Paddles", "Body", -1, 1, 0, "The spades along its sides and at its tail"),
        new("mouth", "Mouth", "Body", -1, 1, 0, "The ribs that close it"),
        new("eyes", "Pits", "Body", -1, 1, 0, "The pits in its skull with which it listens"),
        new("lamp", "Light", "Body", -1, 1, 0, "The spots along its sides"),
        new("spikes", "Spikes", "Body", -1, 1, 0, "Teeth and horns"),
        new("worn", "Worn", "Skin", 0, 1, 0.55f, "Cracks, chips and scoured rings", false),
        new("dirt", "Sand", "Skin", 0, 1, 0.5f, "How much of it stays on", false),
        new("wet", "Wet", "Skin", 0, 1, 0.5f, "The inside of its mouth", false),
        .. Alien.Common.Skip(11),
    ];

    public override IReadOnlyList<Swatch> Swatches(Recipe recipe) => new BugMaker(recipe).Swatches();
    public override Sculpture Sculpt(Recipe recipe) => new BugMaker(recipe).Make();
    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new WormMoves(recipe, body, skin).All();
}

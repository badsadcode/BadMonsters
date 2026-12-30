namespace BadMonsters.Core.Bodies;

/// <summary>Animals that something went wrong with. Fur, four paws, and more of everything than they were born with.</summary>
public sealed class Beast : Body
{
    public override string Id => "beast";
    public override string Label => "Beast";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("mauler", "Mauler", "It was a bear. Its spine grew through its hump, its ribs through its side, and something with eyes and an arm of its own sits on its shoulder.", 2.1f),
    ];
    public override IReadOnlyList<Slider> Sliders { get; } =
    [
        new(Height, "Height", "Size", 0.8f, 9f, 2.1f, "In metres, to the top of its back when it stands on all fours"),
        .. Alien.Common.Skip(1).Take(5),
        new("spikes", "Bones", "Body", -1, 1, 0, "Claws, teeth and the bones that stick out"),
        new("growth", "Growth", "Body", -1, 1, 0, "The thing on its shoulder"),
        new("shag", "Shaggy", "Body", -1, 1, 0, "How long the tufts are"),
        new("rough", "Fur depth", "Skin", 0, 2, 1, "", false),
        new("bare", "Bare skin", "Skin", 0, 2, 1, "Where its fur fell out", false),
        new("wounds", "Wounds", "Skin", 0, 1, 1, "How raw the open places are", false),
        new("wet", "Wet", "Skin", 0, 1, 0.3f, "", false),
        new("dirt", "Dirt", "Skin", 0, 1, 0.4f, "", false),
        .. Alien.Common.Skip(11),
    ];

    public override Sculpture Sculpt(Recipe recipe) => new AlienMaker(recipe).Make();

    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new AlienMoves(recipe, body, skin).All();
}

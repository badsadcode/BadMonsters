namespace BadMonsters.Core.Bodies;

/// <summary>The hive of Lantern War: six legs with knees above the back, hard plates, and a lamp by which each kind is known from afar.</summary>
public sealed class Bug : Body
{
    public override string Id => "bug";
    public override string Label => "Bug";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("skitter", "Skitter", "The many. Low, flat and fast, with two shears that close from the sides and a lantern on a stalk above its back.", 1.3f),
    ];
    public override IReadOnlyList<Slider> Sliders { get; } =
    [
        new(Height, "Height", "Size", 0.2f, 8f, 1.3f, "In metres, to the top of its lantern"),
        new("bulk", "Bulk", "Size", -1, 1, 0, "Thickness of the legs"),
        new("body", "Body", "Body", -1, 1, 0, "Size of the trunk"),
        new("limbs", "Leg length", "Body", -1, 1, 0),
        new("mouth", "Shears", "Body", -1, 1, 0),
        new("lamp", "Lantern", "Body", -1, 1, 0),
        new("eyes", "Eyes", "Body", -1, 1, 0),
        new("spikes", "Spikes", "Body", -1, 1, 0, "Thorns on its legs, and feelers"),
        new("worn", "Worn", "Skin", 0, 1, 0.55f, "Chalky ridges, scratches and chips", false),
        new("dirt", "Mud", "Skin", 0, 1, 0.5f, "", false),
        .. Alien.Common.Skip(11),
    ];

    public override Sculpture Sculpt(Recipe recipe) => new BugMaker(recipe).Make();

    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new AlienMoves(recipe, body, skin).All();
}

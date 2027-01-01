namespace BadMonsters.Core.Bodies;

/// <summary>What comes out of the water, and goes back into it. It has two sets of movements, one for each.</summary>
public sealed class Deep : Body
{
    /// <summary>How the name of the one ends whose mouth runs back along its head.</summary>
    internal const string Wide = "_wide";

    public override string Id => "deep";
    public override string Label => "Sea beast";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("brinemaw", "Brine Maw", "Ten metres of appetite. A round maw full of needles, whiskers that taste the mud, a sail of hooks, and a tail that takes it from the bottom to the beach before anybody has looked up. It walks and it swims.", 3f),
        new("brinemaw" + Wide, "Brine Maw Wide", "The brine maw with a mouth that is not round: its corners run back along the sides of the head, to under its eyes.", 3f),
    ];
    public override IReadOnlyList<Slider> Sliders { get; } =
    [
        new(Height, "Height", "Size", 0.5f, 12f, 3f, "In metres, to the top of its back when it stands, without the sail. It is more than three times as long"),
        .. Alien.Common.Skip(1).Take(6),
        new("corners", "Mouth corners", "Body", -1, 1, 0, "How far they run back along the head. The round mouth only has them above 0"),
        new("fin", "Sail", "Body", -1, 1, 0, "How high the hooks on its back are"),
        new("feelers", "Whiskers", "Body", -1, 1, 0, "How long they are"),
        new("rough", "Rough skin", "Skin", 0, 2, 1, "Depth of flakes, furrows and wrinkles", false),
        new("weed", "Weed", "Skin", 0, 2, 1, "How much grows on it and runs down from its back", false),
        new("crust", "Barnacles", "Skin", 0, 2, 1, "", false),
        new("wet", "Wet", "Skin", 0, 1, 0.65f, "", false),
        new("dirt", "Mud", "Skin", 0, 1, 0.35f, "", false),
        .. Alien.Common.Skip(11),
    ];

    public override IReadOnlyList<Slider> Own(string take) => Alien.Gaze;

    public override IReadOnlyList<Swatch> Swatches(Recipe recipe) => new AlienMaker(recipe).Swatches();
    public override Sculpture Sculpt(Recipe recipe) => new AlienMaker(recipe).Make();
    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new AlienMoves(recipe, body, skin).All();
}

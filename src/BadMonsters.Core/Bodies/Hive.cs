namespace BadMonsters.Core.Bodies;

/// <summary>What the bugs build. It stands where it grew, but it is alive: it breathes, swallows, shudders and dies.</summary>
public sealed class Hive : Body
{
    /// <summary>How the name of a kind ends that has eaten its prisoners.</summary>
    internal const string Fed = "_fed";

    public override string Id => "hive";
    public override string Label => "Hive";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("cocoon", "Cocoon", "A pod of silk, tied to the ground with threads. There is a trooper in it, and their visor still shines through.", 2.2f),
        new("nest", "Nest", "Half termite mound, half organ pipes, 12 m across. Chimneys of chewed rock and resin with a lamp on each, openings that breathe light, slime between the towers.", 10f),
        new("cocoon" + Fed, "Cocoon Fed", "The same cocoon late in the meal: its young have grown fat, and their glow has climbed to the trooper's hips.", 2.2f),
        new("nest" + Fed, "Nest Fed", "The same nest after it has eaten: fatter, wetter, brighter, with swollen lamps and brood that shows through the mound.", 10f),
    ];
    public override IReadOnlyList<Slider> Sliders { get; } =
    [
        new(Height, "Height", "Size", 0.5f, 20f, 10f, "In metres"),
        new("fed", "Fed", "Size", 0, 1, 0, "How much it has eaten. A fed one starts full: -1 empties it"),
        new("bulk", "Thickness", "Size", -1, 1, 0, "Of the towers, or of the pod"),
        new("body", "Base", "Body", -1, 1, 0, "The mound, or the skirt of silk on the ground"),
        new("limbs", "Slender", "Body", -1, 1, 0, "Taller for its width"),
        new("mouth", "Openings", "Body", -1, 1, 0, "The mouths of a nest, or how much of the visor shows"),
        new("lamp", "Light", "Body", -1, 1, 0, "Its lamps, or the sacs with the young"),
        new("spikes", "Threads", "Body", -1, 1, 0, "How thick they are"),
        new("worn", "Cracks", "Skin", 0, 1, 0.55f, "On a cocoon: how far its threads stand out", false),
        new("dirt", "Mud", "Skin", 0, 1, 0.5f, "", false),
        new("wet", "Wet", "Skin", 0, 1, 0.4f, "", false),
        .. Alien.Common.Skip(11),
    ];

    public override IReadOnlyList<Swatch> Swatches(Recipe recipe) => new BugMaker(recipe).Swatches();
    public override Sculpture Sculpt(Recipe recipe) => new BugMaker(recipe).Make();
    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new AlienMoves(recipe, body, skin).All();
}

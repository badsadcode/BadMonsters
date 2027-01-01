namespace BadMonsters.Core.Bodies;

/// <summary>Animals that something went wrong with. Fur, four paws, and more of everything than they were born with.</summary>
public sealed class Beast : Body
{
    /// <summary>How the name of an animal ends that somebody has repaired with what lay around.</summary>
    internal const string Machine = "_biomech";

    /// <summary>And how one ends that serves in a war and is paid in meat.</summary>
    internal const string War = "_war";

    public override string Id => "beast";
    public override string Label => "Beast";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("mauler", "Mauler", "It was a bear. Its spine grew through its hump, its ribs through its side, and something with eyes and an arm of its own sits on its shoulder.", 2.1f),
        new("mauler" + Machine, "Mauler Biomech", "Somebody found the mauler half dead and put it back together with what lay around: a saw for a paw, pistons for a leg, an engine in its shoulder, half a face of steel. Nobody asked the bear.", 2.1f),
        new("mauler" + War, "War Bear", "A bear that nothing is wrong with, which is worse. No neck to speak of, sabre teeth, steel over its shoulders with old signs cut into it, and the skulls of the ones before you on a chain.", 2.3f),
    ];
    public override IReadOnlyList<Slider> Sliders { get; } =
    [
        new(Height, "Height", "Size", 0.8f, 9f, 2.1f, "In metres, to the top of its back when it stands on all fours"),
        .. Alien.Common.Skip(1).Take(5),
        new("neck", "Neck length", "Neck and shoulders", -1, 1, 0, "To the left its head sinks into its shoulders"),
        new("nape", "Neck thickness", "Neck and shoulders", -1, 1, 0),
        new("carry", "Head height", "Neck and shoulders", -1, 1, 0, "How high it carries its head"),
        new("muzzle", "Muzzle length", "Neck and shoulders", -1, 1, 0),
        new("hump", "Hump", "Neck and shoulders", -1, 1, 0),
        new("slope", "Sloping back", "Neck and shoulders", -1, 1, 0, "Fills the dips before and behind the hump, so that its back is one line. To the left it only does something where they are filled already, as on the war bear"),
        new("front", "Heavy front", "Neck and shoulders", -1, 1, 0, "Chest and front legs against rump and hind legs"),
        new("spikes", "Bones", "Body", -1, 1, 0, "Claws, teeth and the bones that stick out"),
        new("growth", "Growth", "Body", -1, 1, 0, "The thing on its shoulder, grown, built or forged"),
        new("shag", "Shaggy", "Body", -1, 1, 0, "How long the tufts are"),
        new("rough", "Fur depth", "Skin", 0, 2, 1, "", false),
        new("bare", "Bare skin", "Skin", 0, 2, 1, "Where its fur fell out", false),
        new("wounds", "Wounds", "Skin", 0, 1, 1, "How raw the open places are", false),
        new("wet", "Wet", "Skin", 0, 1, 0.3f, "", false),
        new("dirt", "Dirt", "Skin", 0, 1, 0.4f, "", false),
        .. Alien.Common.Skip(11),
    ];

    public override IReadOnlyList<Slider> Own(string take) => [.. Alien.Gaze, .. take.EndsWith(Machine) ? Metal : take.EndsWith(War) ? Armour : []];
    private static readonly Slider[] Armour =
    [
        new("rust", "Rust", "Armour", 0, 1, 0.25f, "How long it has been out in the rain", false),
        new("plates", "Plates", "Armour", -1, 1, 0, "How large its plates are"),
        new("runes", "Signs", "Armour", 0, 1.5f, 1, "How bright the signs in its steel are", false),
        new("fangs", "Sabre teeth", "Armour", -1, 1, 0),
    ];
    private static readonly Slider[] Metal =
    [
        new("rust", "Rust", "Machine", 0, 1, 0.45f, "How long it has been out in the rain", false),
        new("cables", "Cables", "Machine", -1, 1, 0, "How thick they are"),
        new("plates", "Plates", "Machine", -1, 1, 0, "How large its bolted plates are"),
    ];

    public override IReadOnlyList<Swatch> Swatches(Recipe recipe) => new AlienMaker(recipe).Swatches();
    public override Sculpture Sculpt(Recipe recipe) => new AlienMaker(recipe).Make();

    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new AlienMoves(recipe, body, skin).All();
}

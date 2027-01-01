namespace BadMonsters.Core.Bodies;

/// <summary>The hive of Lantern War: six legs with knees above the back, hard plates, and a lamp by which each kind is known from afar.</summary>
public sealed class Bug : Body
{
    /// <summary>How the name of an armoured kind ends. It has the body and the movements of the plain one.</summary>
    internal const string Armoured = "_armored";
    internal static string Kind(string take) => take.EndsWith(Armoured) ? take[..^Armoured.Length] : take.EndsWith(Batwing) ? take[..^Batwing.Length] : take.EndsWith(Hive.Fed) ? take[..^Hive.Fed.Length] : take.EndsWith(Beast.Machine) ? take[..^Beast.Machine.Length] : take.EndsWith(Deep.Wide) ? take[..^Deep.Wide.Length] : take.EndsWith(Iron.Longtail) ? take[..^Iron.Longtail.Length] : take.EndsWith(Beast.War) ? take[..^Beast.War.Length] : take;
    /// <summary>How the name of the moth with the wings of a bat ends.</summary>
    internal const string Batwing = "_bat";

    public override string Id => "bug";
    public override string Label => "Bug";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("skitter", "Skitter", "The many. Low, flat and fast, with two shears that close from the sides and a lantern on a stalk above its back.", 1.3f),
        new("slinger", "Slinger", "Thin and patient on six stilts. The tail arches over its head and ends in a cup that cradles a glob of glowing acid, which it throws.", 3.8f),
        new("scorcher", "Scorcher", "A living fuel tank, as wide as a small car. Its charred back has cracked over the fire inside; it breathes that through its muzzle, and bursts when it dies.", 2.0f),
        new("brute", "Brute", "A living bulldozer, 4.5 m long. Four dome plates full of dents and bullet holes, a shovel for a head, three lanterns upright across its back.", 2.6f),
        new("moth", "Lantern Moth", "Flies. A small body in dark fluff between four ragged wings with an eye that glows on each, and a hind body that is one long lamp with a sting. It hovers 1.3 m above the ground; its height is that of the moth itself.", 0.9f),
        new("moth" + Batwing, "Lantern Moth Batwing", "The nasty cousin of the lantern moth. Bare, torn skin between long finger bones instead of dust and eye spots, light in its veins, a hooked claw on each wrist, and longer fangs.", 0.9f),
        new("skitter" + Armoured, "Skitter Armored", "The same skitter with rows of hard scales on its back, one over the other.", 1.3f),
        new("slinger" + Armoured, "Slinger Armored", "The same slinger with rows of hard scales on its back and up its tail.", 3.8f),
        new("scorcher" + Armoured, "Scorcher Armored", "The same scorcher with hard scales on the plates of its back. The fire still shows between them.", 2.0f),
        new("brute" + Armoured, "Brute Armored", "The brute with two rows of bony scales on every plate. Nothing short of a cannon gets through that.", 2.6f),
        new("moth" + Armoured, "Lantern Moth Armored", "The lantern moth with light scales on its head and shoulders and a narrow row down its lamp. Its wings are as bare as ever.", 0.9f),
        new("skitter" + Hive.Fed, "Skitter Fed", "A skitter that has eaten. Its wing cases no longer close over its belly, and what glows between them is not only its own light.", 1.6f),
        new("slinger" + Hive.Fed, "Slinger Fed", "The slinger, heavy with food. The plates of its hind body have come apart, and something pink floats in its acid.", 4.6f),
        new("scorcher" + Hive.Fed, "Scorcher Fed", "The scorcher, filled up. Its back has split down the middle over a belly about to burst.", 2.5f),
        new("brute" + Hive.Fed, "Brute Fed", "The brute after a good week. Its four domes stand apart like the plates of a cracked road, with light in between.", 3.2f),
        new("moth" + Hive.Fed, "Lantern Moth Fed", "The lantern moth with a lamp so full that it can hardly carry it.", 1.1f),
        new("mite", "Mite", "A tick as long as a forearm, with one bright spark on its back. They spill out of dead brutes by the dozen.", 0.22f),
        new("burrower", "Burrower", "A beetle with the body of a worm. A crown of plates closes into a drill where its face should be; it has no eyes, and hides its lamps under a hood until it strikes.", 1.15f),
        new("weaver", "Weaver", "The nurse. Pale, on long thin legs, with arms that end in needles and a sack of silk that glows softly. It carries off the wounded and wraps them.", 1.8f),
        new("mirrorback", "Mirrorback", "A flat crab behind two shields of dark, polished shell. Whatever walks behind it is safe. From the side it is not.", 1.9f),
        new("choir", "Choir", "A stalk on thin legs with a ring of hollow horns around one large lamp. It drives the others on, and when its light goes out, they falter.", 2.5f),
        new("leechray", "Leech Ray", "A slow, flat flyer, 5 m from tip to tip, dark above and with rows of small lamps below. It carries skitters and drops them. It flies 2.2 m above the ground; its height is that of the ray itself.", 0.95f),
        new("broodmother", "Broodmother", "A brute that never stopped growing, 9 m long. Eggs glow in the belly that she drags behind her, and six small arms sort the cocoons on her back.", 3.95f),
        new("wirewasp", "Wirewasp", "Not one of the hive: a black and golden wasp that nests in wrecks. It walks on six needles and flies on wings like amber glass, stings from under its own body, and never comes alone.", 0.9f),
    ];
    public override IReadOnlyList<Slider> Sliders { get; } =
    [
        new(Height, "Height", "Size", 0.2f, 8f, 1.3f, "In metres, to the top of its light"),
        new("bulk", "Bulk", "Size", -1, 1, 0, "Thickness of the legs"),
        new("body", "Body", "Body", -1, 1, 0, "Size of the trunk"),
        new("limbs", "Leg length", "Body", -1, 1, 0),
        new("mouth", "Jaws", "Body", -1, 1, 0, "Shears, fangs, muzzle or shovel"),
        new("lamp", "Light", "Body", -1, 1, 0, "Its lanterns, its glob of acid, its belly full of fire, or the venom in its hind body"),
        new("eyes", "Eyes", "Body", -1, 1, 0),
        new("spikes", "Spikes", "Body", -1, 1, 0, "Thorns on its legs, feelers, chimneys"),
        new("worn", "Worn", "Skin", 0, 1, 0.55f, "Chalky ridges, scratches and chips", false),
        new("dirt", "Mud", "Skin", 0, 1, 0.5f, "", false),
        .. Alien.Common.Skip(11),
    ];

    public override IReadOnlyList<Slider> Own(string take) => [.. Sees(take) ? Alien.Gaze : [], .. take.EndsWith(Hive.Fed) ? Meal : []];
    /// <summary>Whether its eyes sit in its head. Those of the mirrorback are on stalks, and those of the wasp are most of its head.</summary>
    internal static bool Sees(string take) => Kind(take) is not ("mirrorback" or "wirewasp");
    private static readonly Slider[] Meal = [new("fed", "Fed", "Size", -1, 0.5f, 0, "How much it has eaten. At -1 it is as lean as the plain one")];

    public override IReadOnlyList<Swatch> Swatches(Recipe recipe) => new BugMaker(recipe).Swatches();
    public override Sculpture Sculpt(Recipe recipe) => new BugMaker(recipe).Make();

    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new AlienMoves(recipe, body, skin).All();
}

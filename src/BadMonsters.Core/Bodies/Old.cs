namespace BadMonsters.Core.Bodies;

/// <summary>
/// The old ones, after the kind of thing H. P. Lovecraft dreamt of: too many arms, eyes that opened wherever there was room, and
/// shapes that do not care whether they make sense. Grown by the same maker as the aliens.
/// </summary>
public sealed class Old : Body
{
    public override string Id => "old";
    public override string Label => "Old one";
    public override IReadOnlyList<Take> Takes { get; } =
    [
        new("dreamer", "Dreamer", "A hunched colossus with a swollen head, tentacles for a face and wings that will never carry it.", 6f),
        new("brood", "Brood", "A heap of flesh that boils. Eyes and mouths open wherever there is room, and it pulls itself along.", 2.8f),
        new("thicket", "Thicket", "From afar a dead tree. It has hooves, and mouths in its bark.", 5f),
    ];
    public override IReadOnlyList<Slider> Sliders { get; } = [.. Alien.Common.Take(6), new("feelers", "Tentacles", "Body", -1, 1, 0, "How long they are"), .. Alien.Common.Skip(6)];

    public override IReadOnlyList<Slider> Own(string take) => Alien.Gaze;

    public override IReadOnlyList<Swatch> Swatches(Recipe recipe) => new AlienMaker(recipe).Swatches();
    public override Sculpture Sculpt(Recipe recipe) => new AlienMaker(recipe).Make();

    public override Moves Move(Recipe recipe, Sculpture body, Level skin) => new AlienMoves(recipe, body, skin).All();
}

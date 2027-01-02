namespace BadMonsters.Core;

/// <summary>
/// One thing that can be changed. In the middle, at <paramref name="Usual"/>, a take looks as it was designed. From Min to Max it is
/// known to look right. Beyond that anything may happen, and is allowed to.
/// </summary>
/// <param name="Fits">False for sliders that only change textures, or true if they move the body under them.</param>
public sealed record Slider(string Key, string Label, string Group, float Min, float Max, float Usual, string Help = "", bool Shape = true);

/// <summary>One designed version of a body. Each has its own texture layout.</summary>
/// <param name="Height">Usual height in metres.</param>
public sealed record Take(string Id, string Label, string About, float Height);

/// <summary>A family of monsters: a body that can be sculpted from sliders. Two legs, eight or none; nothing outside cares.</summary>
public abstract class Body
{
    public const string Height = "height";
    public abstract string Id { get; }
    public abstract string Label { get; }
    public abstract IReadOnlyList<Take> Takes { get; }
    public abstract IReadOnlyList<Slider> Sliders { get; }
    /// <summary>What only this take has, such as the rust on one that is half machine.</summary>
    public virtual IReadOnlyList<Slider> Own(string take) => [];
    /// <summary>What its family sculpts, without the sizes of single parts.</summary>
    public IReadOnlyList<Slider> Sculpted(string take) => [.. Sliders, .. Own(take)];
    /// <summary>The colours that can be picked, each as it is now.</summary>
    public abstract IReadOnlyList<Swatch> Swatches(Recipe recipe);
    /// <summary>With the one for its fur, which begins as the colour of the skin below it.</summary>
    public IReadOnlyList<Swatch> SwatchesOf(Recipe recipe)
    {
        var own = Swatches(recipe);
        return [.. own, new(Swatch.Fur, "Fur", "Instead of the colour of the skin below it", recipe.Colour(Swatch.Fur, Fur.Tinted(recipe, own[0].Color)))];
    }
    /// <summary>Shapes the body. The cages must be built the same way for every recipe of a take.</summary>
    public abstract Sculpture Sculpt(Recipe recipe);
    /// <summary>Everything it can do. <paramref name="skin"/> is the closest level, to keep it above the ground.</summary>
    public abstract Moves Move(Recipe recipe, Sculpture body, Level skin);

    public Take Take(string id) => Takes.FirstOrDefault(t => t.Id == id) ?? throw new FormatException($"There is no {Id} '{id}'. There are: {string.Join(", ", Takes.Select(t => t.Id))}.");
    /// <summary>All that can be changed on a take: what its family sculpts, and the sizes of the parts it has.</summary>
    public IReadOnlyList<Slider> SlidersOf(string take) => [.. Sculpted(take), .. Proportions.Of(this, take), .. Fur.Of(this, take)];
    public Slider Slider(string take, string key) => Sliders.FirstOrDefault(s => s.Key == key) ?? Own(take).FirstOrDefault(s => s.Key == key) ?? (Fur.IsFur(key) ? Fur.Of(this, take) : Proportions.Of(this, take)).FirstOrDefault(s => s.Key == key) ?? throw new FormatException($"A {take} has no slider '{key}'. It has: {string.Join(", ", SlidersOf(take).Select(s => s.Key))}.");

    public static IReadOnlyList<Body> All { get; } = [new Bodies.Brute(), new Bodies.Alien(), new Bodies.Old(), new Bodies.Ghoul(), new Bodies.Beast(), new Bodies.Bug(), new Bodies.Hive(), new Bodies.Worm(), new Bodies.Deep(), new Bodies.Iron(), new Bodies.Pack(), new Bodies.Lurker(), new Bodies.Spore(), new Bodies.Wild()];
    public static Body Get(string id) => All.FirstOrDefault(b => b.Id == id) ?? throw new FormatException($"There is no body '{id}'. There are: {string.Join(", ", All.Select(b => b.Id))}.");
}

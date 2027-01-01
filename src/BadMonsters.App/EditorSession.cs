using BadMonsters.Core;

namespace BadMonsters.App;

/// <summary>The document: the recipe, its history and the finished monster. Knows nothing about controls.</summary>
public sealed class EditorSession
{
    private readonly Stack<Recipe> _undo = new(), _redo = new();
    private string? _lastEdit;
    private DateTime _lastEditTime;
    private bool _busy;
    private volatile bool _dirty;

    public Recipe Recipe { get; private set; } = Recipe.For("brute");
    public Monster? Monster { get; private set; }
    /// <summary>The newest textures of this take. While a slider moves they are a little older than the body.</summary>
    public Textures? Textures { get; private set; }
    private string _textured = "";
    /// <summary>The movements that no longer hold with these proportions, and why. Nothing while they are still being looked at.</summary>
    public IReadOnlyList<(string Name, string Why)>? Trouble { get; private set; }
    public event Action? TroubleChanged;
    public bool CanUndo => _undo.Count > 0;
    public bool CanRedo => _redo.Count > 0;

    public event Action? RecipeChanged;
    public event Action? MonsterChanged;
    /// <summary>What is being worked on, or nothing when all is done.</summary>
    public event Action<string>? Working;
    public event Action<string>? Failed;

    /// <summary>One edit. Quick repeats of the same one, like dragging a slider, are a single step to undo.</summary>
    public void Edit(string key, Func<Recipe, Recipe> change)
    {
        var next = change(Recipe);
        if (next.ToJson() == Recipe.ToJson()) return;
        var now = DateTime.UtcNow;
        if (key == "" || key != _lastEdit || now - _lastEditTime > TimeSpan.FromSeconds(1)) _undo.Push(Recipe);
        (_lastEdit, _lastEditTime) = (key, now);
        _redo.Clear();
        Set(next);
    }

    /// <summary>A name changes nothing about the body, so nothing is made again.</summary>
    public void Rename(string name) { Recipe = Recipe with { Name = name }; RecipeChanged?.Invoke(); }

    public void Open(Recipe recipe) => Edit("", _ => recipe);

    /// <summary>Another take as it was designed. Its colours and skin stay with it.</summary>
    public void Choose(Body body, Take take) => Edit("", r => Recipe.For(body.Id, take.Id) with { Name = r.Name });

    public void Shuffle() => Edit("", r => r with { Seed = NewSeed() });

    /// <summary>Another seed and other proportions, mostly near the middle, and a few single parts that stand out.</summary>
    public void Surprise() => Edit("", r =>
    {
        var random = Random.Shared;
        r = r with { Seed = NewSeed(), Values = r.Values.Clear(), Colours = r.Colours.Clear() };
        foreach (var s in r.Family.Sculpted(r.Take).Where(s => s.Key != Body.Height))
            r = r.With(s.Key, Math.Clamp(s.Usual + (s.Max - s.Min) * 0.5f * (random.NextSingle() + random.NextSingle() - 1), s.Min, s.Max));
        foreach (var s in Proportions.Of(r.Family, r.Take).OrderBy(_ => random.Next()).Take(random.Next(5)))
            r = r.With(s.Key, random.NextSingle() * 2 - 1);
        return r;
    });

    private static ulong NewSeed() => (ulong)Random.Shared.Next(2, 1_000_000);

    public void Undo() => Step(_undo, _redo);
    public void Redo() => Step(_redo, _undo);
    public void Start() => Set(Recipe);

    private void Step(Stack<Recipe> from, Stack<Recipe> to)
    {
        if (!from.TryPop(out var recipe)) return;
        to.Push(Recipe);
        _lastEdit = null;
        Set(recipe);
    }

    private void Set(Recipe recipe)
    {
        Recipe = recipe;
        RecipeChanged?.Invoke();
        _ = Remake();
    }

    /// <summary>
    /// Works beside the window: first the body, then coarse textures, then finer ones. An edit that comes in meanwhile starts
    /// from the body again as soon as the current step is done.
    /// </summary>
    private async Task Remake()
    {
        _dirty = true;
        if (_busy) return;
        _busy = true;
        while (_dirty)
        {
            _dirty = false;
            var recipe = Recipe;
            string take = recipe.Body + "/" + recipe.Take;
            try
            {
                Working?.Invoke("Sculpting...");
                var shape = await Task.Run(() => Monster.Make(recipe, 0));
                if (_textured != take) Textures = null;
                Monster = shape;
                Trouble = null;
                MonsterChanged?.Invoke();
                foreach (int size in (int[])[512, 1024])
                {
                    if (_dirty) break;
                    Working?.Invoke(size == 512 ? "Painting..." : "Painting finer...");
                    Textures = (await Task.Run(() => shape.Painted(size))).Textures;
                    _textured = take;
                    MonsterChanged?.Invoke();
                }
                if (_dirty) continue;
                Working?.Invoke("Watching it move...");
                var trouble = await Task.Run(() => Motion.Trouble(shape, () => _dirty));
                if (_dirty) continue;
                Trouble = trouble;
                TroubleChanged?.Invoke();
                Working?.Invoke("");
            }
            catch (Exception e) { Failed?.Invoke(e.Message); }
        }
        _busy = false;
    }
}

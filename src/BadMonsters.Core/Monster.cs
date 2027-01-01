using System.Collections.Concurrent;
using System.Numerics;

namespace BadMonsters.Core;

/// <summary>One level of detail, ready to draw. The triangles of each slot follow each other.</summary>
/// <param name="Until">Metres from the camera at which the next level takes over; the last one goes on.</param>
public sealed record Level(Vertex[] Vertices, int[] Indices, IReadOnlyList<(Slot Slot, int First, int Count)> Runs, float Until)
{
    public int Triangles => Indices.Length / 3;
    /// <summary>Where the see-through triangles begin. They are always the last ones.</summary>
    public int Solid => Runs.Count > 0 && Runs[^1].Slot == Slot.Wings ? Runs[^1].First : Indices.Length;
}

/// <summary>A finished monster. Making one again from the same recipe gives the same bytes.</summary>
public sealed class Monster
{
    private static readonly ConcurrentDictionary<(string, string), Lazy<Layout>> Layouts = new();

    public required Recipe Recipe { get; init; }
    public required Sculpture Sculpture { get; init; }
    public required Layout Layout { get; init; }
    public required IReadOnlyList<Level> Levels { get; init; }
    /// <summary>The finely divided version that the textures are made from, in the metres of the sculpture.</summary>
    public required IReadOnlyList<Mesh> Dense { get; init; }
    public Textures? Textures { get; init; }
    /// <summary>Strips of hair for the closest levels, if it wears any. See <see cref="Core.Fur"/>.</summary>
    public IReadOnlyList<Level> Fur { get; private init; } = [];
    /// <summary>The same monster before the sizes of its parts were changed. The textures are made from it, so they fit both.</summary>
    public Monster? Modelled { get; private init; }
    public required Moves Moves { get; init; }
    public IReadOnlyList<Clip> Clips => Moves.All();
    public Clip Clip(string name) => Moves.Find(name) ?? throw new FormatException($"There is no movement '{name}'. There are: {string.Join(", ", Moves.Names)}.");
    public (Vector3 Min, Vector3 Max) Bounds { get; private init; }
    /// <summary>Texels per metre on the finished monster for a texture this wide.</summary>
    public float TexelsPerMetre(int size) => Layout.PerMetre * size / Sculpture.Scale;

    /// <param name="texture">Width of the textures, or 0 to leave them out.</param>
    public static Monster Make(Recipe recipe, int texture)
    {
        var shape = Shape(recipe);
        return texture > 0 ? shape.Painted(texture) : shape;
    }

    public Monster Painted(int texture) => new()
    {
        Recipe = Recipe, Sculpture = Sculpture, Layout = Layout, Levels = Levels, Dense = Dense, Bounds = Bounds, Moves = Moves, Modelled = Modelled, Fur = Fur, Textures = Baker.Bake(Modelled ?? this, texture),
    };

    /// <summary>The layout belongs to the take: it is made on the body with every slider in the middle and seed 1.</summary>
    public static Layout LayoutFor(Recipe recipe) => Layouts.GetOrAdd((recipe.Body, recipe.Take), _ => new Lazy<Layout>(() =>
        Layout.Of([.. Recipe.For(recipe.Body, recipe.Take).Family.Sculpt(Recipe.For(recipe.Body, recipe.Take)).Parts.Select(Refined)]))).Value;

    private static Cage Refined(Part part)
    {
        var cage = part.Cage;
        cage.Orient(part.Skin);
        cage.Wrap(part.Skin, 3, part.Relax * 0.4f, part.Pull, part.Rim);
        for (int i = 0; i < part.Finer; i++) { cage = cage.Finer(); cage.Wrap(part.Skin, i == part.Finer - 1 ? part.Rounds : 8, part.Relax, part.Pull, part.Rim); }
        // A cage that is not divided is already where its maker wants it, even where it bends sharply like a knee.
        if (part.Finer > 0) cage.Untangle();
        return cage;
    }

    /// <summary>Sizes of parts are put on a body that is already there, so while only they change it does not have to be sculpted again.</summary>
    private static Monster Shape(Recipe recipe)
    {
        var plain = Proportions.Without(recipe);
        bool resized = !ReferenceEquals(plain, recipe);
        if (plain.Values.Keys.Any(Core.Fur.IsFur)) plain = plain with { Values = plain.Values.RemoveRange(plain.Values.Keys.Where(Core.Fur.IsFur)) };
        if (plain.Colours.ContainsKey(Swatch.Fur)) plain = plain.WithColour(Swatch.Fur, null);
        if (ReferenceEquals(plain, recipe)) return Sculpted(recipe);
        plain = plain with { Name = "" };
        if (_last is not { } last || last.Recipe.ToJson() != plain.ToJson()) _last = last = Sculpted(plain);
        // Fur grows on the body as it was sculpted, where the skin still knows its colours, and is stretched with it.
        var (body, levels) = (last.Sculpture, (Level[])[.. last.Levels, .. Core.Fur.Wanted(recipe) ? Core.Fur.Grow(recipe, last) : []]);
        if (resized) (body, levels) = Proportions.Apply(recipe, body, levels);
        var fur = levels[last.Levels.Count..];
        levels = levels[..last.Levels.Count];
        return new() { Recipe = recipe, Sculpture = body, Layout = last.Layout, Levels = levels, Dense = last.Dense, Bounds = Around(levels[0]), Moves = recipe.Family.Move(recipe, body, levels[0]), Modelled = last, Fur = fur };
    }

    private static volatile Monster? _last;

    private static (Vector3, Vector3) Around(Level level)
    {
        Vector3 min = new(float.MaxValue), max = new(float.MinValue);
        foreach (var v in level.Vertices) (min, max) = (Vector3.Min(min, v.Position), Vector3.Max(max, v.Position));
        return (min, max);
    }

    private static Monster Sculpted(Recipe recipe)
    {
        var layout = LayoutFor(recipe);
        var sculpture = recipe.Family.Sculpt(recipe);
        var cages = sculpture.Parts.Select(Refined).ToArray();
        var dense = new Mesh[cages.Length];
        for (int c = 0; c < cages.Length; c++)
        {
            var (cage, part) = (cages[c], sculpture.Parts[c]);
            if (cage.Quads.Count * 4 != layout.Places[c].Length) throw new InvalidOperationException($"The cage of '{part.Name}' is not built like that of the take.");
            var normals = new Vector3[cage.Points.Count];
            Parallel.For(0, normals.Length, Work.Options, i => normals[i] = Geo.Unit(Clay.Slope(part.Skin, cage.Points[i], 0.01f)));
            List<int> corners = [], places = [];
            for (int q = 0; q < cage.Quads.Count; q++)
            {
                var quad = cage.Quads[q];
                // The shorter diagonal follows the shape better.
                bool other = Vector3.DistanceSquared(cage.Points[quad.B], cage.Points[quad.D]) < Vector3.DistanceSquared(cage.Points[quad.A], cage.Points[quad.C]);
                foreach (int i in other ? new[] { 0, 1, 3, 1, 2, 3 } : [0, 1, 2, 0, 2, 3]) { corners.Add(quad[i]); places.Add(layout.Places[c][q * 4 + i]); }
            }
            Mesh.Mend(normals, [.. cage.Points], [.. corners]);
            dense[c] = new() { Points = [.. cage.Points], Normals = normals, Grips = sculpture.Skeleton.Hold(cage, sculpture.Zones, part.SoftWeights), Uvs = layout.Uvs[c], Corners = [.. corners], Places = [.. places] };
        }
        int count = sculpture.Distances.Length;
        var levels = new Mesh?[count, dense.Length];
        Parallel.For(0, dense.Length, Work.Options, c =>
        {
            var part = sculpture.Parts[c];
            var care = dense[c].Points.Select(p => part.Care?.Invoke(p) ?? 1).ToArray();
            var simplifier = new Simplifier(dense[c], care);
            for (int l = 0; l < count; l++) if (part.Budget[l] > 0) { simplifier.Reduce(part.Budget[l]); levels[l, c] = simplifier.Take(); }
        });
        var built = new Level[count];
        for (int l = 0; l < count; l++) built[l] = Build(sculpture, [.. Enumerable.Range(0, dense.Length).Select(c => levels[l, c])], sculpture.Distances[l] * sculpture.Scale);
        return new() { Recipe = recipe, Sculpture = sculpture, Layout = layout, Levels = built, Dense = dense, Bounds = Around(built[0]), Moves = recipe.Family.Move(recipe, sculpture, built[0]) };
    }

    private static Level Build(Sculpture sculpture, Mesh?[] meshes, float until)
    {
        List<Vertex> vertices = [];
        List<int> indices = [];
        var runs = new List<(Slot, int, int)>();
        foreach (var slot in Enum.GetValues<Slot>())
        {
            int first = indices.Count;
            for (int c = 0; c < meshes.Length; c++)
            {
                if (meshes[c] is not { } mesh || sculpture.Parts[c].Slot != slot) continue;
                Mesh.Mend(mesh.Normals, mesh.Points, mesh.Corners);
                var known = new Dictionary<(int, int), int>();
                var tangents = Tangents(mesh, out var number, known);
                int start = vertices.Count;
                foreach (var ((point, place), i) in known.OrderBy(k => k.Value))
                {
                    var g = mesh.Grips[point];
                    vertices.Add(new() { Position = mesh.Points[point] * sculpture.Scale, Normal = mesh.Normals[point], Tangent = tangents[i], Uv = mesh.Uvs[place], Weights = g.Weights, Bone0 = (ushort)g.A, Bone1 = (ushort)g.B, Bone2 = (ushort)g.C, Bone3 = (ushort)g.D });
                }
                indices.AddRange(number.Select(n => start + n));
            }
            if (indices.Count > first) runs.Add((slot, first, indices.Count - first));
        }
        return new([.. vertices], [.. indices], runs, until);
    }

    /// <summary>The direction in which U grows, per vertex, as glTF wants it.</summary>
    private static Vector4[] Tangents(Mesh mesh, out int[] number, Dictionary<(int, int), int> known)
    {
        number = new int[mesh.Corners.Length];
        for (int i = 0; i < number.Length; i++)
        {
            var key = (mesh.Corners[i], mesh.Places[i]);
            if (!known.TryGetValue(key, out number[i])) known[key] = number[i] = known.Count;
        }
        var sum = new Vector3[known.Count];
        var side = new float[known.Count];
        for (int f = 0; f < number.Length; f += 3)
        {
            Vector3 p = mesh.Points[mesh.Corners[f]], a = mesh.Points[mesh.Corners[f + 1]] - p, b = mesh.Points[mesh.Corners[f + 2]] - p;
            Vector2 u = mesh.Uvs[mesh.Places[f]], s = mesh.Uvs[mesh.Places[f + 1]] - u, t = mesh.Uvs[mesh.Places[f + 2]] - u;
            float d = Geo.Cross(s, t);
            if (MathF.Abs(d) < 1e-14f) continue;
            var along = Geo.Unit((a * t.Y - b * s.Y) / d);
            for (int i = 0; i < 3; i++)
            {
                Vector3 at = mesh.Points[mesh.Corners[f + i]], one = Geo.Unit(mesh.Points[mesh.Corners[f + (i + 1) % 3]] - at), two = Geo.Unit(mesh.Points[mesh.Corners[f + (i + 2) % 3]] - at);
                float angle = MathF.Acos(Math.Clamp(Vector3.Dot(one, two), -1, 1));
                sum[number[f + i]] += along * angle;
                // Pictures count V downward and green points up, hence the sign.
                side[number[f + i]] += d < 0 ? angle : -angle;
            }
        }
        var tangents = new Vector4[sum.Length];
        foreach (var ((point, _), i) in known)
        {
            var normal = mesh.Normals[point];
            var t = sum[i] - normal * Vector3.Dot(sum[i], normal);
            t = t.LengthSquared() > 1e-10f ? Vector3.Normalize(t) : Geo.Across(MathF.Abs(normal.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitX, normal);
            tangents[i] = new(t, side[i] >= 0 ? 1 : -1);
        }
        return tangents;
    }
}

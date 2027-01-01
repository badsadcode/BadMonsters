using System.Numerics;
using System.Text.RegularExpressions;
using BadMonsters.Core.Bodies;

namespace BadMonsters.Core;

/// <summary>
/// Fur that anybody can wear: strips of hair that are rooted in the finished skin, take their colour from it and move with its
/// bones. Off unless asked for, because it costs triangles and a second material. The body itself does not know about it.
/// </summary>
public static class Fur
{
    /// <param name="Usual">How dense and how long it is there compared to the back.</param>
    private sealed record Region(string Key, string Label, string Bones, float Amount, float Long)
    {
        public Regex Pattern { get; } = new($"^(?:{Bones})$", RegexOptions.CultureInvariant);
    }

    private static readonly Region[] Regions =
    [
        new("head", "Head", "Head|Jaw[LR]?|Snout", 0.8f, 0.55f), new("neck", "Neck", "Neck2?", 1.2f, 1.25f), new("chest", "Chest", "Chest|Shoulder[LR]|Top|Bag|Crown", 1.1f, 1.15f),
        new("trunk", "Trunk", "Spine|Body|Heap|Abdomen|Belly", 1, 1), new("hips", "Hips", "Hips", 1, 1), new("back", "Back plates", "(Plate[0-9][LR]?|Case[LR]|Shell[LR])", 1, 0.9f),
        new("upperarms", "Upper arms", "UpperArm[LR]", 1, 0.9f), new("forearms", "Forearms", "LowerArm[LR]", 1, 0.9f), new("hands", "Hands", "Hand[LR]", 0.6f, 0.45f),
        new("thighs", "Thighs", "Upper(Leg|Limb)?[FMB]?[LRB]", 1, 0.9f), new("calves", "Calves", "Lower(Leg|Limb)?[FMB]?[LRB]", 1, 0.8f), new("feet", "Feet", "(Foot|Pad)[FMB]?[LRB]", 0.6f, 0.5f),
        new("tail", "Tail", "Tail[0-9]?", 1, 0.9f), new("arms", "Arms", "Arm[0-9][LR]|Arm[A-E]_[0-9]", 0.8f, 0.7f), new("branches", "Branches", "Branch.+", 0.8f, 0.7f),
    ];

    private const string On = "fur", Parts = "Fur density on parts", Lengths = "Fur length on parts";
    private static readonly Slider[] Common =
    [
        new(On, "Fur", "Fur", 0, 1, 0, "Strips of hair on the skin. 0 is none, 1 costs up to 3600 triangles", false),
        new("fur-dense", "Density", "Fur", -1, 1, 0, "Each step has three times as many strips, a little finer. 1 costs up to 11000 triangles", false),
        new("fur-long", "Length", "Fur", -1, 1, 0, "", false),
        new("fur-wide", "Width", "Fur", -1, 1, 0, "Width of the strips", false),
        new("fur-stand", "Standing up", "Fur", -1, 1, 0, "From sleek to a hedgehog", false),
        new("fur-wild", "Tangled", "Fur", 0, 1, 0.3f, "How much each strip goes its own way", false),
        new("fur-soft", "Softness", "Fur", 0, 1, 0.5f, "How far it is swung about by movements and wind. 0 is stiff", false),
        new("fur-wind", "Wind", "Fur", 0, 1, 0.25f, "How strongly the air moves it", false),
        new("fur-dark", "Fur darkness", "Fur", -1, 1, 0, "Otherwise it has the colour of the skin below it", false),
        new("fur-hue", "Fur colour", "Fur", -180, 180, 0, "Turns its colour around the colour wheel, in degrees", false),
        new("fur-vivid", "Fur strength", "Fur", -1, 1, 0, "Strength of its colour", false),
    ];

    public static IReadOnlyList<Slider> Of(Body body, string take)
    {
        var there = Regions.Where(r => Proportions.Bones(body, take).Any(r.Pattern.IsMatch)).ToArray();
        return [.. Common, .. there.Select(r => new Slider($"fur-{r.Key}", r.Label, Parts, -1, 1, 0, "-1 is none", false)), .. there.Select(r => new Slider($"fur-{r.Key}-long", r.Label, Lengths, -1, 1, 0, "", false))];
    }

    public static bool IsFur(string key) => key == On || key.StartsWith("fur-");
    /// <summary>Whether a slider is one of those for a single part.</summary>
    public static bool IsPart(Slider s) => s.Group is Parts or Lengths;
    public static bool Wanted(Recipe r) => r.Values.TryGetValue(On, out float v) && v > 0;

    /// <summary>How strong the wind in its fur is.</summary>
    public static float Wind(Recipe r) => Math.Clamp(r.Values.TryGetValue("fur-wind", out float v) ? v : 0.25f, 0, 4);

    /// <summary>The colour of hair on skin of this colour. A little lighter, because its roots are dark.</summary>
    internal static Vector3 Tinted(Recipe r, Vector3 skin)
    {
        float Value(string key) => r.Values.TryGetValue(key, out float v) ? v : 0;
        return AlienMaker.Tinted(skin, Value("fur-hue"), Value("fur-vivid"), Value("fur-dark")) * 1.18f;
    }

    /// <summary>More strips than this help nobody, however far somebody pushes the slider.</summary>
    private const int Most = 30_000;
    /// <summary>How many of the strips each level keeps, how much larger those are, and in how many pieces they bend.</summary>
    private static readonly (float Keep, float Larger, int Rows)[] Levels = [(1, 1, 2), (0.45f, 1.35f, 1), (0.14f, 2.1f, 1)];

    /// <summary>The fur of the closest three levels. The farthest has none: there it would only shimmer.</summary>
    internal static Level[] Grow(Recipe recipe, Monster body)
    {
        var sculpture = body.Sculpture;
        var bones = sculpture.Skeleton.Bones;
        var parts = sculpture.Parts;
        float Value(string key, float usual = 0) => recipe.Values.TryGetValue(key, out float v) ? v : usual;
        var region = bones.Select(b => Array.FindIndex(Regions, r => r.Pattern.IsMatch(b.Name))).ToArray();
        float[] amount = [.. Regions.Select(r => r.Amount * MathF.Max(0, 1 + Value($"fur-{r.Key}")))], length = [.. Regions.Select(r => r.Long * MathF.Pow(1.7f, Value($"fur-{r.Key}-long")))];

        // Every triangle that hair can grow on, and how much of it all lies on each.
        var ground = new List<(int Part, int Face, int Region, float Upto)>();
        float area = 0, sum = 0;
        for (int c = 0; c < parts.Count; c++)
        {
            if (parts[c].Budget[0] <= 0 || parts[c].Solid is not null || parts[c].Slot is not (Slot.Skin or Slot.Chitin)) continue;
            var mesh = body.Dense[c];
            for (int f = 0; f < mesh.Triangles; f++)
            {
                Vector3 a = mesh.Points[mesh.Corners[f * 3]], b = mesh.Points[mesh.Corners[f * 3 + 1]], d = mesh.Points[mesh.Corners[f * 3 + 2]];
                int r = region[Main(mesh.Grips[mesh.Corners[f * 3]])];
                if (r < 0) continue;
                float size = Vector3.Cross(b - a, d - a).Length() / 2;
                area += size;
                sum += size * amount[r];
                if (amount[r] > 0) ground.Add((c, f, r, sum));
            }
        }
        if (ground.Count == 0) return [];
        // Hairs are as long as suits the size of the body.
        float unit = MathF.Sqrt(area), longest = 0.092f * unit * MathF.Pow(1.7f, Value("fur-long")), dense = MathF.Pow(3, Value("fur-dense")), soft = Math.Clamp(Value("fur-soft", 0.5f), 0, 2);
        float wide = 0.056f * unit * MathF.Pow(1.6f, Value("fur-wide")) / MathF.Pow(dense, 0.25f);
        float stand = Geo.Lerp(0.05f, 0.95f, 1 / (1 + MathF.Exp(1.1f - 1.6f * Value("fur-stand")))), wild = Value("fur-wild", 0.3f);
        int count = (int)Math.Clamp(900 * Value(On) * dense * sum / area, 1, Most);
        var beside = parts.Where(p => p.Budget[0] > 0 && p.Slot is Slot.Skin or Slot.Chitin).ToArray();
        Vector3[] eyes = [.. parts.Where(p => p.Slot == Slot.Eyes && p.Budget[0] > 0).Select(p => p.Cage.Points.Aggregate(Vector3.Add) / p.Cage.Points.Count)];
        float[] eye = [.. parts.Where(p => p.Slot == Slot.Eyes && p.Budget[0] > 0).Zip(eyes, (p, at) => p.Cage.Points.Max(q => Vector3.Distance(q, at)))];

        var random = Rng.For(recipe.Seed, "fur");
        // The dice are thrown in order, so that the work below can be shared out.
        var dice = Enumerable.Range(0, count).Select(i => (U: (i + random.Value()) / count * sum, A: random.Value(), B: random.Value(), Turn: random.Signed(), Long: random.Signed(), Lift: random.Signed(), Shade: random.Signed(), Order: random.Value(), Look: (int)(random.Value() * 3.999f))).ToArray();
        var strips = new Strip?[count];
        Parallel.For(0, count, Work.Options, i => strips[i] = Plant(dice[i]));
        var all = strips.OfType<Strip>().OrderBy(s => s.Order).ToArray();
        return [.. Levels.Select((l, i) => Build(all.AsSpan(0, (int)MathF.Ceiling(all.Length * l.Keep)), l.Larger, l.Rows, body.Levels[i].Until))];

        Strip? Plant((float U, float A, float B, float Turn, float Long, float Lift, float Shade, float Order, int Look) d)
        {
            int low = 0, high = ground.Count - 1;
            while (low < high) { int m = (low + high) / 2; if (ground[m].Upto < d.U) low = m + 1; else high = m; }
            var (c, f, r, _) = ground[low];
            var mesh = body.Dense[c];
            var part = parts[c];
            float a = d.A, b = d.B;
            if (a + b > 1) (a, b) = (1 - a, 1 - b);
            int i0 = mesh.Corners[f * 3], i1 = mesh.Corners[f * 3 + 1], i2 = mesh.Corners[f * 3 + 2];
            var root = mesh.Points[i0] * (1 - a - b) + mesh.Points[i1] * a + mesh.Points[i2] * b;
            var normal = Geo.Unit(mesh.Normals[i0] * (1 - a - b) + mesh.Normals[i1] * a + mesh.Normals[i2] * b);
            var grip = mesh.Grips[a > b ? a > 1 - a - b ? i1 : i0 : b > 1 - a - b ? i2 : i0];
            // Not in mouths, folds and joints, not under another plate, and not over an eye.
            float room = 0.035f * unit;
            foreach (var other in beside) if (other.Skin(root + normal * room) < room * 0.55f) return null;
            float reach = longest * length[r] * (1 + d.Long * 0.25f), broad = wide * MathF.Min(1, 0.45f + 0.55f * length[r]) * (1 + d.Long * 0.15f);
            for (int e = 0; e < eyes.Length; e++) if (Vector3.Distance(eyes[e], root) < eye[e] * 1.5f + reach * 0.35f) return null;
            if (part.Finish is Pelt pelt && pelt.Hairy(root) < 0.5f) return null;

            var bone = bones[Main(grip)];
            var way = Geo.Across(part.Finish is Pelt { Grain: var grain } ? Along(grain, root) : Lies(bone), normal);
            way = Vector3.Transform(way, Quaternion.CreateFromAxisAngle(normal, d.Turn * (0.25f + wild * 1.3f)));
            if (!float.IsFinite(way.X)) return null;
            // Nor hanging far over a place without any.
            if (part.Finish is Pelt bare && bare.Hairy(root + way * reach * 0.6f) < 0.3f) reach *= 0.4f;
            float lift = Math.Clamp(stand + d.Lift * (0.06f + wild * 0.22f), 0.02f, 1);

            // The skin has fine hair and cracks painted on it: its colour here is the mean of a few places.
            Vector3 side = Vector3.Cross(normal, way), color = default;
            foreach (var at in (Vector3[])[root, root + way * wide * 0.4f, root - way * wide * 0.4f, root + side * wide * 0.4f, root - side * wide * 0.4f])
            {
                var look = part.Finish.Paint(at, normal, 0, 1);
                if (look.Glow > 0.15f) return null;
                color += look.Color / 5;
            }
            color = recipe.Colour(Swatch.Fur, Tinted(recipe, color)) * (1 + d.Shade * 0.16f);
            return new(root, normal, way, side, reach, broad, lift, Vector3.Clamp(color, Vector3.Zero, Vector3.One), grip, d.Look, d.Order);
        }

        Level Build(ReadOnlySpan<Strip> strips, float larger, int rows, float until)
        {
            var vertices = new Vertex[strips.Length * (rows + 1) * 2];
            var indices = new int[strips.Length * rows * 6];
            int v = 0, t = 0;
            foreach (var s in strips)
            {
                int first = v;
                for (int row = 0; row <= rows; row++)
                {
                    float u = row / (float)rows, half = s.Wide * larger * (row == 0 ? 0.40f : 0.5f);
                    // It leaves the skin steeply and bends over.
                    var middle = s.Root - s.Normal * 0.006f * unit + s.Way * (s.Long * larger * u * (1 - s.Lift * 0.55f)) + s.Normal * (s.Long * larger * s.Lift * (u - u * u * 0.32f) + 0.007f * unit * u);
                    var shade = s.Color * Geo.Lerp(0.60f, 1.10f, u);
                    foreach (int k in (int[])[-1, 1])
                    {
                        // Lit like the skin it grows on, and a little by its own bend, or every strip would show by itself.
                        vertices[v++] = new() { Position = (middle + s.Side * half * k) * sculpture.Scale, Normal = Geo.Unit(s.Normal + s.Way * 0.25f * u), Tangent = new(Geo.Across(s.Side, Geo.Unit(s.Normal + s.Way * 0.25f * u)), 1), Uv = new((s.Look + 0.5f + k * 0.48f) / 4, 1 - u), Weights = s.Grip.Weights, Bone0 = (ushort)s.Grip.A, Bone1 = (ushort)s.Grip.B, Bone2 = (ushort)s.Grip.C, Bone3 = (ushort)s.Grip.D, Color = Linear(shade), Sway = new(s.Long * larger * sculpture.Scale * soft * u * u, s.Order) };
                    }
                }
                for (int row = 0; row < rows; row++) { int p = first + row * 2; foreach (int o in (int[])[0, 2, 1, 1, 2, 3]) indices[t++] = p + o; }
            }
            return new(vertices, indices, [(Slot.Hair, 0, indices.Length)], until);
        }
    }

    private sealed record Strip(Vector3 Root, Vector3 Normal, Vector3 Way, Vector3 Side, float Long, float Wide, float Lift, Vector3 Color, Grip Grip, int Look, float Order);

    private static int Main(Grip g) { var w = g.Weights; float m = MathF.Max(MathF.Max(w.X, w.Y), MathF.Max(w.Z, w.W)); return m == w.X ? g.A : m == w.Y ? g.B : m == w.Z ? g.C : g.D; }

    private static Vector3 Along(IReadOnlyList<(Vector3 A, Vector3 B, float Radius)> grain, Vector3 p)
    {
        var (a, b, _) = grain.MinBy(g => Geo.ToSegment(p, g.A, g.B) / g.Radius);
        return Geo.Unit(b - a) - Vector3.UnitY * 0.25f;
    }

    /// <summary>Down a limb, and backward and down on everything else.</summary>
    private static Vector3 Lies(Bone bone)
    {
        bool limb = Regex.IsMatch(bone.Name, "^(Upper|Lower|Arm|Branch|Tail|Hand|Foot|Pad)");
        return limb ? Geo.Unit(bone.End - bone.Joint) - Vector3.UnitY * 0.15f : bone.Name.StartsWith("Head") ? new(0, -0.35f, -1) : new(0, -0.8f, -0.6f);
    }

    private static Vector3 Linear(Vector3 c) { c = Vector3.Clamp(c, Vector3.Zero, Vector3.One); return new(One(c.X), One(c.Y), One(c.Z)); static float One(float v) => v <= 0.04045f ? v / 12.92f : MathF.Pow((v + 0.055f) / 1.055f, 2.4f); }

    /// <summary>Where the picture of the hair is less opaque than this, there is none.</summary>
    public const float Cut = 0.4f;
    private static readonly Lazy<Image> Drawn = new(Draw);
    /// <summary>Four locks of pale hair side by side, tips up, the same for every monster. The colour is in the vertices.</summary>
    public static Image Picture => Drawn.Value;

    private static Image Draw()
    {
        const int wide = 1024, high = 512, locks = 4, one = wide / locks;
        var image = new Image(wide, high);
        var (light, cover) = (new float[wide * high], new float[wide * high]);
        var random = Rng.For(1, "hair");
        for (int l = 0; l < locks; l++)
        {
            for (int h = 0; h < 120; h++)
            {
                // Hairs start side by side and gather toward the tips of a few strands.
                float from = random.Signed() * 0.42f, strand = Geo.Lerp(from, MathF.Round(from * 7) / 7, 0.55f) * 0.92f + random.Signed() * 0.03f, tall = Geo.Lerp(0.42f, 0.99f, MathF.Sqrt(random.Value())) * (1 - 0.40f * MathF.Pow(MathF.Abs(from) / 0.42f, 2)), bend = random.Signed() * 0.035f, tone = Geo.Lerp(0.55f, 1, random.Value()), thick = Geo.Lerp(1.2f, 2.4f, random.Value());
                for (int y = (int)(random.Value() * random.Value() * 0.30f * high); y < (int)(tall * high); y++)
                {
                    float u = y / (tall * high), x = (0.5f + Geo.Lerp(from, strand, Geo.Smooth(0.1f, 1, u)) + bend * MathF.Sin(u * 5)) * one, half = thick * 1.6f * (1 - u * u * 0.80f);
                    for (int px = (int)(x - half - 1); px <= x + half + 1; px++)
                    {
                        if (px < 1 || px >= one - 1) continue;
                        float here = Geo.Clamp01(half + 0.5f - MathF.Abs(px + 0.5f - x));
                        int i = (high - 1 - y) * wide + l * one + px;
                        // Later hairs lie on top, with a dark edge toward those below.
                        light[i] = Geo.Lerp(light[i], tone * Geo.Lerp(0.72f, 1, Geo.Clamp01(here * 1.2f)) * Geo.Lerp(0.75f, 1, u), here);
                        cover[i] = MathF.Max(cover[i], here);
                    }
                }
            }
        }
        for (int i = 0; i < light.Length; i++)
        {
            // Where there is no hair the colour is that of hair all the same, or its edges would turn dark when seen small.
            float v = Geo.Lerp(0.72f, light[i], cover[i]);
            image.Set(i % wide, i / wide, new(v));
            image.Pixels[i * 4 + 3] = (byte)(cover[i] * 255);
        }
        return image;
    }
}

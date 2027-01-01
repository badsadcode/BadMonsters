using System.Collections.Concurrent;
using System.Numerics;
using System.Text.RegularExpressions;

namespace BadMonsters.Core;

/// <summary>
/// Sizes of single parts: a thicker thigh, a longer neck, one huge arm. They are not sculpted. The finished skin is stretched along
/// its bones and the skeleton with it, so every monster has them without knowing, the texture never moves, and there is no end to
/// how far they go. Which sliders a take has follows from the names of its bones.
/// </summary>
public static class Proportions
{
    private enum Grow
    {
        /// <summary>Across the bone, and not what hangs on it.</summary>
        Thick,
        /// <summary>Along the bone. What hangs on it moves away, but keeps its size.</summary>
        Long,
        /// <summary>Every way, but not what hangs on it: a larger chest has the same arms.</summary>
        Own,
        /// <summary>Every way, with all that hangs on it: a larger hand has larger fingers.</summary>
        Whole,
    }

    /// <param name="Bones">The names of the bones that it changes. Of bones that hang on each other a <see cref="Grow.Whole"/> takes the first.</param>
    /// <param name="Unless">A slider of the family that already does the same, only better, because it sculpts it.</param>
    private sealed record Knob(string Key, string Label, Grow Grow, string Bones, string Help = "", string? Unless = null)
    {
        public Regex Pattern { get; } = new($"^(?:{Bones})$", RegexOptions.CultureInvariant);
        /// <summary>How many times larger at 1.</summary>
        public float Step => Grow switch { Grow.Thick => 1.7f, Grow.Long => 1.4f, _ => 1.5f };
        public string Group => Grow switch { Grow.Thick => "Thickness of parts", Grow.Long => "Length of parts", _ => "Size of parts" };
    }

    private const string Leg = "(Leg|Limb)?";
    private static readonly Knob[] All =
    [
        new("limbs-thick", "All limbs", Grow.Thick, "(Upper|Lower).+", "All arms and legs together"),
        .. Both("upperarm", "Upper arms", "UpperArm[LR]"), .. Both("forearm", "Forearms", "LowerArm[LR]"),
        .. Both("thigh", "Thighs", $"Upper{Leg}[FMB]?[LRB]"), .. Both("calf", "Calves", $"Lower{Leg}[FMB]?[LRB]"),
        .. Both("frontlegs", "Front legs", $"(Upper|Lower){Leg}F[LR]"), .. Both("middlelegs", "Middle legs", $"(Upper|Lower){Leg}M[LR]"), .. Both("rearlegs", "Rear legs", $"(Upper|Lower){Leg}B[LR]?"),
        .. Both("fingers", "Fingers", "(Finger|Thumb).+"), .. Both("neck", "Neck", "Neck2?"), .. Both("tail", "Tail", "Tail[0-9]?"), .. Both("stalk", "Stalk", "Stalk[0-9]"),
        .. Both("arms", "Arms", "Arm[0-9][LR]"), .. Both("fins", "Fins", "Fin[0-9][LR]"), .. Both("feelers", "Feelers", "Feeler.*"), .. Both("wings", "Wings", "Wing[0-9][LR]"),
        .. Both("forewings", "Front wings", "ForeWing[0-9][LR]"), .. Both("hindwings", "Hind wings", "HindWing[0-9][LR]"), .. Both("lantern", "Lantern", "Lamp[0-9]"), .. Both("extraarm", "Extra arm", "Vestige[0-9]"),
        .. Both("loosehose", "Loose hose", "Loose[0-9]"), new("pistons-thick", "Pistons", Grow.Thick, "(Piston|Rod)[0-9]"),
        .. Both("front", "Front body", "Front[0-9]"), .. Both("back", "Hind body", "Back[0-9]"), .. Both("towers", "Towers", "Tower[0-9]_[0-9]"), .. Both("pod", "Pod", "Pod[0-9]"),
        new("tentacles-thick", "Tentacles", Grow.Thick, "(Beard[0-9]|Arm[A-E])_[0-9]"), new("branches-thick", "Branches", Grow.Thick, "Branch[A-F]_[0-9]"), new("hair-thick", "Hair", Grow.Thick, "Hair.+"),
        new("chest-size", "Chest", Grow.Own, "Chest"), new("waist-size", "Waist", Grow.Own, "Spine"), new("hips-size", "Hips", Grow.Own, "Hips"),
        new("trunk-size", "Trunk", Grow.Own, "Body"), new("abdomen-size", "Hind body", Grow.Own, "Abdomen"), new("bag-size", "Bag", Grow.Own, "Bag"), new("heap-size", "Heap", Grow.Own, "Heap"), new("top-size", "Top", Grow.Own, "Top"), new("crown-size", "Crown", Grow.Own, "Crown"),
        new("head-size", "Head", Grow.Whole, "Head", Unless: "head"), new("snout-size", "Snout", Grow.Whole, "Snout"), new("jaw-size", "Jaw", Grow.Whole, "Jaw[LR]?", Unless: "jaw"), new("mandibles-size", "Mandibles", Grow.Whole, "Mandible[LR]"), new("shears-size", "Shears", Grow.Whole, "Shear[LR]"), new("mouths-size", "Mouths", Grow.Whole, "Maw[0-9]"),
        new("hands-size", "Hands", Grow.Whole, "Hand[LR]", "With their fingers and claws", "hands"), new("claws-size", "Claws", Grow.Whole, "Claw[0-9][LR]"),
        new("feet-size", "Feet", Grow.Whole, "(Foot|Pad)[FMB]?[LRB]", "With their toes and claws"), new("toes-size", "Toes", Grow.Whole, "Toes[LR]"), new("hooks-size", "Foot hooks", Grow.Whole, "Hooks.+"),
        new("horns-size", "Chimneys", Grow.Whole, "Horn[LR]"), new("plates-size", "Back plates", Grow.Whole, "Plate[0-9][LR]?"), new("cases-size", "Wing cases", Grow.Whole, "(Case|Shell)[LR]"),
        new("blades-size", "Tail blades", Grow.Whole, "Prong[0-9]"), new("cup-size", "Cup", Grow.Whole, "Petal[0-9]"), new("sting-size", "Sting", Grow.Whole, "Sting"),
        new("saw-size", "Saw", Grow.Whole, "Saw"),
        new("ribs-size", "Ribs", Grow.Whole, "Rib[0-9][LR]"), new("paddles-size", "Paddles", Grow.Whole, "Paddle[0-9][LR]"), new("flukes-size", "Tail spades", Grow.Whole, "Fluke[LR]"),
        new("drill-size", "Drill", Grow.Whole, "Drill[0-9]"), new("hood-size", "Hood", Grow.Whole, "Hood"), new("sack-size", "Silk sack", Grow.Whole, "Sack"), new("shields-size", "Shields", Grow.Whole, "Shield[LR]"),
        new("ringhorns-size", "Horns", Grow.Whole, "Horn[0-9]"), .. Both("belly", "Belly", "Belly[0-9]"), .. Both("nursearms", "Small arms", "Nurse(Upper|Lower)[0-9][LR]"), new("cocoons-size", "Cocoons", Grow.Whole, "Cocoon[0-9]"),
        new("lights-size", "Lamps", Grow.Whole, "Light[0-9]"), new("gates-size", "Openings", Grow.Whole, "Mouth[0-9]"), new("sacs-size", "Sacs", Grow.Whole, "Sac[0-9]"),
        new("leftarm-size", "Left arm", Grow.Whole, "UpperArmL", "One arm alone, from the shoulder down"), new("rightarm-size", "Right arm", Grow.Whole, "UpperArmR", "One arm alone, from the shoulder down"),
    ];
    private static Knob[] Both(string key, string label, string bones) => [new(key + "-thick", label, Grow.Thick, bones), new(key + "-long", label, Grow.Long, bones)];

    private static readonly ConcurrentDictionary<(string, string), Lazy<Slider[]>> Known = new();
    private static readonly ConcurrentDictionary<(string, string), Lazy<string[]>> Names = new();
    internal static IReadOnlyList<string> Bones(Body body, string take) => Names.GetOrAdd((body.Id, take), _ => new(() => [.. body.Sculpt(Recipe.For(body.Id, take)).Skeleton.Bones.Select(b => b.Name)])).Value;

    /// <summary>The sliders for the parts that this take has.</summary>
    public static IReadOnlyList<Slider> Of(Body body, string take) => Known.GetOrAdd((body.Id, take), _ => new(() =>
    {
        var bones = Bones(body, take);
        return [.. All.Where(k => !body.Sliders.Any(s => s.Key == k.Unless) && bones.Any(k.Pattern.IsMatch)).OrderBy(k => (int)k.Grow == 3 ? 2 : (int)k.Grow).Select(k => new Slider(k.Key, k.Label, k.Group, -1, 1, 0, k.Help))];
    })).Value;

    public static bool IsPart(string key) => All.Any(k => k.Key == key);
    /// <summary>The same monster with every part as it was sculpted.</summary>
    public static Recipe Without(Recipe r) => r.Values.Keys.Any(IsPart) ? r with { Values = r.Values.RemoveRange(r.Values.Keys.Where(IsPart)) } : r;

    /// <summary>What becomes of a bone and all that is modelled around it: first turned and stretched around its joint, then moved with it.</summary>
    private struct Change { public Vector3 From, To; public Matrix4x4 Turn; public readonly Vector3 Of(Vector3 p) => To + Vector3.TransformNormal(p - From, Turn); }

    /// <summary>Stretches a finished body. The feet stay where the ground is, and what flies keeps clear of it.</summary>
    internal static (Sculpture Body, Level[] Levels) Apply(Recipe recipe, Sculpture body, IReadOnlyList<Level> levels)
    {
        var bones = body.Skeleton.Bones;
        int n = bones.Count;
        float[] thick = new float[n], along = new float[n], size = new float[n];
        Array.Fill(thick, 1); Array.Fill(along, 1); Array.Fill(size, 1);
        foreach (var k in All)
        {
            if (!recipe.Values.TryGetValue(k.Key, out float v)) continue;
            float by = MathF.Pow(k.Step, v);
            for (int i = 0; i < n; i++)
            {
                if (!k.Pattern.IsMatch(bones[i].Name)) continue;
                if (k.Grow is Grow.Thick or Grow.Own) thick[i] *= by;
                if (k.Grow is Grow.Long or Grow.Own) along[i] *= by;
                if (k.Grow == Grow.Whole && !Above(i).Any(a => k.Pattern.IsMatch(bones[a].Name))) size[i] *= by;
            }
        }
        for (int i = 0; i < n; i++) if (bones[i].Parent >= 0) size[i] *= size[bones[i].Parent];

        IEnumerable<int> Above(int i) { for (i = bones[i].Parent; i >= 0; i = bones[i].Parent) yield return i; }
        Matrix4x4 Stretch(int i)
        {
            var d = Geo.Unit(bones[i].End - bones[i].Joint);
            float a = size[i] * thick[i], b = size[i] * along[i] - a;
            return new(a + b * d.X * d.X, b * d.X * d.Y, b * d.X * d.Z, 0, b * d.Y * d.X, a + b * d.Y * d.Y, b * d.Y * d.Z, 0, b * d.Z * d.X, b * d.Z * d.Y, a + b * d.Z * d.Z, 0, 0, 0, 0, 1);
        }
        var turns = new Quaternion[n];
        Array.Fill(turns, Quaternion.Identity);
        float rise = 0;
        var pistons = Bodies.Pistons.Of(body.Skeleton).ToArray();
        Change[] Changes()
        {
            var all = new Change[n];
            for (int i = 0; i < n; i++)
            {
                int parent = bones[i].Parent;
                all[i] = new() { From = bones[i].Joint, Turn = Stretch(i) * Matrix4x4.CreateFromQuaternion(turns[i]), To = parent < 0 ? bones[i].Joint : all[parent].Of(bones[i].Joint) + (bones[parent].Parent < 0 ? Vector3.UnitY * rise : default) };
            }
            // The two halves of a piston still look at each other, and are as much longer as the way between them is.
            foreach (var (barrel, rod) in pistons)
                foreach (var (i, other) in ((int, int)[])[(barrel, rod), (rod, barrel)])
                {
                    Vector3 was = bones[other].Joint - bones[i].Joint, now = all[other].To - all[i].To, d = Geo.Unit(was), to = Geo.Unit(now);
                    float same = Vector3.Dot(d, to), a = size[i] * thick[i], b = now.Length() / was.Length() - a;
                    if (same < -0.999f || !float.IsFinite(same + b)) continue;
                    all[i].Turn = new Matrix4x4(a + b * d.X * d.X, b * d.X * d.Y, b * d.X * d.Z, 0, b * d.Y * d.X, a + b * d.Y * d.Y, b * d.Y * d.Z, 0, b * d.Z * d.X, b * d.Z * d.Y, a + b * d.Z * d.Z, 0, 0, 0, 0, 1)
                        * Matrix4x4.CreateFromQuaternion(Quaternion.Normalize(new Quaternion(Vector3.Cross(d, to), 1 + same)));
                }
            return all;
        }

        var change = Changes();
        var skin = levels[0].Vertices;
        float scale = body.Scale;
        var main = skin.Select(v => { var w = v.Weights; float m = MathF.Max(MathF.Max(w.X, w.Y), MathF.Max(w.Z, w.W)); return (int)(m == w.X ? v.Bone0 : m == w.Y ? v.Bone1 : m == w.Z ? v.Bone2 : v.Bone3); }).ToArray();
        float top = skin.Max(v => v.Position.Y) / scale;
        // Every limb with a hand or a foot: how high its lowest point was, and where that is now against the joint.
        var limbs = new List<(int Upper, int Lower, int End, float Before, float Sole, float Longer)>();
        for (int end = 0; end < n; end++)
        {
            int lower = bones[end].Parent, upper = lower >= 0 ? bones[lower].Parent : -1;
            if (upper < 0 || Bodies.Workshop.Is(bones[end].Name) || !bones[lower].Name.StartsWith("Lower") || !bones[upper].Name.StartsWith("Upper")) continue;
            float before = float.MaxValue, now = float.MaxValue;
            for (int i = 0; i < skin.Length; i++)
                // Not by a piston on it, which looks elsewhere as long as the limb is not bent yet.
                if (main[i] == end || Above(main[i]).Contains(end) && !pistons.Any(p => p.Barrel == main[i] || p.Rod == main[i])) { before = MathF.Min(before, skin[i].Position.Y / scale); now = MathF.Min(now, change[main[i]].Of(skin[i].Position / scale).Y); }
            limbs.Add((upper, lower, end, before, now - change[end].To.Y, (Vector3.Distance(change[upper].To, change[lower].To) + Vector3.Distance(change[lower].To, change[end].To)) / (Vector3.Distance(bones[upper].Joint, bones[lower].Joint) + Vector3.Distance(bones[lower].Joint, bones[end].Joint))));
        }
        var standing = limbs.Where(l => l.Before < 0.04f * top).ToArray();
        if (standing.Length > 0)
        {
            // Each stands as it did, only larger. The shortest decides how high the body is, and the longer ones bend for it.
            rise = standing.Min(l => l.Before - l.Sole + (bones[l.Upper].Joint.Y - bones[l.End].Joint.Y) * l.Longer - change[l.Upper].To.Y);
            foreach (var l in limbs)
            {
                Vector3 up = Vector3.UnitY * rise, hip = change[l.Upper].To + up, end = change[l.End].To + up, old = bones[l.End].Joint - bones[l.Upper].Joint;
                if (standing.Contains(l)) end = hip + old * l.Longer; else if (end.Y + l.Sole > 0) continue;
                (turns[l.Upper], turns[l.Lower]) = new Reach(hip, change[l.Lower].To + up, change[l.End].To + up).Solve(hip, end with { Y = MathF.Max(0, l.Before) - l.Sole }, Quaternion.Identity);
            }
        }
        else if (skin.Min(v => v.Position.Y) / scale > 0.05f)
        {
            int middle = Enumerable.Range(0, n).First(i => bones[i].Parent == 0);
            rise = 0.8f * MathF.Max(0, skin.Select((v, i) => Vector3.Distance(change[main[i]].Of(v.Position / scale), change[middle].To)).Max() - skin.Max(v => Vector3.Distance(v.Position / scale, bones[middle].Joint)));
        }
        change = Changes();

        var skeleton = new Skeleton();
        for (int i = 0; i < n; i++) skeleton.Add(bones[i].Name, bones[i].Parent < 0 ? null : bones[bones[i].Parent].Name, change[i].To, change[i].Of(bones[i].End));
        // Normals go with the inverse of what stretches the skin.
        var moved = levels.Select(l => l with { Vertices = [.. l.Vertices.Select(Moved)] }).ToArray();
        if (moved.Any(l => l.Vertices.Any(v => !float.IsFinite(v.Position.LengthSquared()) || !float.IsFinite(v.Normal.LengthSquared())))) throw new FormatException("Too far: these sizes of parts can no longer be reckoned with.");
        return (body.With(skeleton, body.Middle + rise), moved);

        Vertex Moved(Vertex v)
        {
            var p = v.Position / scale;
            Vector3 to = default;
            Matrix4x4 turn = default;
            foreach (var (bone, weight) in ((int, float)[])[(v.Bone0, v.Weights.X), (v.Bone1, v.Weights.Y), (v.Bone2, v.Weights.Z), (v.Bone3, v.Weights.W)])
            {
                if (weight <= 0) continue;
                to += change[bone].Of(p) * weight;
                turn += change[bone].Turn * weight;
            }
            turn.M44 = 1;
            var normal = Matrix4x4.Invert(turn, out var back) ? Geo.Unit(Vector3.TransformNormal(v.Normal, Matrix4x4.Transpose(back))) : v.Normal;
            var tangent = Geo.Across(Vector3.TransformNormal(new(v.Tangent.X, v.Tangent.Y, v.Tangent.Z), turn), normal);
            return v with { Position = to * scale, Normal = normal, Tangent = new(tangent, v.Tangent.W) };
        }
    }
}

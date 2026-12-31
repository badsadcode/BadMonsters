using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The worm. It is built like the bugs, from hulls on one bone each, around one long skin that bends. It lies stretched out along Z,
/// one unit high and ten long, with its belly on the ground.
/// </summary>
internal sealed partial class BugMaker
{
    private static readonly Look Dune = new(Geo.Rgb(0x5C3B2A), Geo.Rgb(0xC09A66), Geo.Rgb(0x7A2A2A), Geo.Rgb(0x35E0C4), Geo.Rgb(0xC2FFF2), Geo.Rgb(0xD0AE78));

    /// <summary>Its spine from the snout to the tail: each bone, and where it ends. The first number is where the snout is.</summary>
    internal const float Snout = 5.2f, TailTip = -4.9f;
    internal static readonly (string Name, float End)[] Spine =
    [
        ("Head", 3.9f), ("Neck", 2.9f), ("Front4", 2.25f), ("Front3", 1.6f), ("Front2", 0.95f), ("Front1", 0.3f), ("Body", -0.35f),
        ("Back1", -1.0f), ("Back2", -1.65f), ("Back3", -2.3f), ("Back4", -2.95f), ("Tail1", -3.6f), ("Tail2", -4.25f), ("Tail3", TailTip),
    ];
    /// <summary>How many pairs of ribs close its mouth, and how many pairs of paddles it has.</summary>
    internal const int Ribs = 5, Paddles = 9;

    /// <summary>Half its width and half its height at a place.</summary>
    private static (float Wide, float High) Girth(float z)
    {
        (float Z, float Wide, float High)[] at = [(-5.2f, 0.13f, 0.11f), (-4.2f, 0.27f, 0.21f), (-2.9f, 0.45f, 0.34f), (-1.4f, 0.61f, 0.45f), (0, 0.70f, 0.51f), (1.2f, 0.71f, 0.52f), (2.4f, 0.65f, 0.49f), (3.1f, 0.58f, 0.44f)];
        int i = 0;
        while (i < at.Length - 2 && z > at[i + 1].Z) i++;
        float t = Geo.Smooth(0, 1, Geo.Clamp01((z - at[i].Z) / (at[i + 1].Z - at[i].Z)));
        return (Geo.Lerp(at[i].Wide, at[i + 1].Wide, t), Geo.Lerp(at[i].High, at[i + 1].High, t));
    }

    private void Czerw()
    {
        float t = _thick, l = _long, m = _mouth, sp = _spikes, pad = _body * _body;
        float wear = Geo.Clamp01(_recipe["worn"] + _wear), dirt = Geo.Clamp01(_recipe["dirt"] + _mud);
        Vector3 B(float x, float y, float z) => new(x * t, y * t, z * l);
        Rib R(float x, float y, float z, float w, float h) => new(B(x, y, z), w * t, h * t);
        Vector3 Core(float z) => B(0, z > 2.9f ? 0.50f : Girth(z).High + 0.017f, z);
        Sandstone Stony(string name, Vector3 along) => new() { Stone = _look.Plate, Varnish = _look.Shell, Sand = _look.Armour, Flesh = _look.Joint, Along = Geo.Unit(along), Worn = wear, Dirt = dirt, Wet = _recipe["wet"], Seed = Own(name) };

        // ---------------- the spine hangs on its middle: one half goes forward from there, the other back
        int middle = Array.FindIndex(Spine, s => s.Name == "Body");
        float Start(int i) => i == 0 ? Snout : Spine[i - 1].End;
        for (int i = middle; i >= 0; i--) _bones.Add(Spine[i].Name, i == middle ? "Root" : Spine[i + 1].Name, Core(Spine[i].End), Core(Start(i)));
        for (int i = middle + 1; i < Spine.Length; i++) _bones.Add(Spine[i].Name, Spine[i - 1].Name, Core(Start(i)), Core(Spine[i].End));

        // ---------------- one long hide
        var clay = new Clay();
        var hide = clay.Limb("hide");
        const int stretches = 16;
        for (int i = 0; i < stretches; i++)
        {
            float a = Geo.Lerp(-5.0f, 3.0f, i / (float)stretches), b = Geo.Lerp(-5.0f, 3.0f, (i + 1f) / stretches);
            Vector2 G(float z) { var g = Girth(z); return new Vector2(g.Wide, g.High) * t; }
            hide.Tube(Core(a), Core(b), G(a), G((a + b) / 2), G(b), X, 0.06f);
        }
        const int around = 16;
        (Vector3, Vector3)[] Hoop(float z, float ahead = 0) => [.. Enumerable.Range(0, around).Select(i => { var w = Pieces.Round(i * 360f / around); var g = Girth(z); return (Core(z), new Vector3(w.X * g.Wide, w.Y * g.High, 0) * t + Z * ahead); })];
        var spots = Enumerable.Range(0, Paddles * 2).Select(i =>
        {
            float z = 2.55f - (i / 2) * 0.65f - 0.32f;
            return (Clay.Touch(clay.Distance, Core(z) + Y * 0.10f * t, new(i % 2 == 0 ? 1 : -1, 0.12f, 0), 1.5f * t), (0.060f - 0.0045f * (i / 2)) * t * _lamp);
        }).ToArray();
        float throat = 2.96f * l;
        var hidden = new Sandhide
        {
            Skin = Vector3.Lerp(_look.Shell, _look.Plate, 0.12f), Pale = Vector3.Lerp(_look.Plate, new(0.80f, 0.70f, 0.60f), 0.45f), Sand = _look.Armour, Flesh = _look.Joint, Light = _look.Light, Spots = spots,
            Inner = p => Geo.Smooth(throat - 0.10f, throat + 0.06f, p.Z), Hole = p => p.Z < throat ? 0 : Geo.Smooth(0.38f * t, 0.24f * t, new Vector2(p.X * 0.80f, p.Y - 0.45f * t).Length()), Glow = _recipe["glow"], Worn = wear, Dirt = dirt, Wet = _recipe["wet"], Seed = Own("hide"),
        };
        string[] chain = [.. Spine.Skip(2).Select(s => s.Name)];
        Wall("hide", chain, clay, [.. Enumerable.Range(0, 27).Select(i => Hoop(-5.0f + i * 8f / 26)), Hoop(3.0f, 0.55f * t), Hoop(3.0f, 1.8f * t)], 1.6f * t, 2, [1240, 540, 230, 90], hidden, 0.62f, 3);

        // ---------------- a roof of stone over the mouth: neck and plough
        float Under(Vector3 p, float roof) => Geo.Smooth(0.02f, -0.06f, p.Y - roof * t);
        var neck = Hull("neck", Slot.Horn, "Neck", [R(0, 0.66f, 2.72f, 0.60f, 0.34f), R(0, 0.72f, 3.25f, 0.67f, 0.28f), R(0, 0.73f, 3.98f, 0.64f, 0.26f)], X, 12, 1, [190, 84, 36, 14],
            Stony("neck", Z) with { Inner = p => Under(p, 0.60f) * Geo.Smooth(0.60f, 0.50f, MathF.Abs(p.X) / t) }, 0.8f, split: true);
        var skull = Hull("skull", Slot.Horn, "Head", [R(0, 0.71f, 3.84f, 0.62f, 0.28f), R(0, 0.70f, 4.40f, 0.61f, 0.27f), R(0, 0.57f, 4.90f, 0.58f, 0.25f), R(0, 0.36f, 5.17f, 0.54f, 0.25f), R(0, 0.10f, 5.36f, 0.42f, 0.045f)], X, 14, 1, [290, 126, 52, 22],
            Stony("skull", new(0, 0.5f, 1)) with { Layer = 0.10f, Edge = p => Geo.Smooth(5.02f * l, 5.34f * l, p.Z), Inner = p => Under(p, 0.52f) * Geo.Smooth(4.75f * l, 4.55f * l, p.Z) * Geo.Smooth(0.56f, 0.46f, MathF.Abs(p.X) / t) }, 0.9f, split: true);
        _landmarks["snout"] = B(0, 0.2f, 5.3f);

        // ---------------- tiles down its back, each over the one behind it
        int tiles = 0;
        void Tile(string name, string bone, Func<Vector3, float> on, Vector3 inside, Vector3 up, Vector3 back, float half, float length, float thick, int[] budget)
        {
            var shape = Slabs[tiles++ % Slabs.Length];
            var s = Scute.On(on, inside, up, back, half, length, thick, thick * 0.15f) with { Tilt = 1.3f, Ridge = 0.16f, Outline = shape };
            _parts.Add(new() { Name = name, Slot = Slot.Horn, Skin = s.Distance, Cage = s.Cage(name, 0.85f, "bone:" + bone), Budget = budget, Finer = 1, Rounds = 1, Relax = 0, SoftWeights = 0, Finish = Stony(name, back + Y * 0.6f) with { Edge = p => Geo.Smooth(0.25f, 0.55f, s.Local(p).Y / s.Length) * 0.8f } });
        }
        Tile("brow", "Head", skull.Skin, B(0, 0.70f, 4.40f), Y, -Z, 0.44f * t, 0.86f * l, 0.085f * t, [72, 32, 12, 0]);
        Tile("nape", "Neck", neck.Skin, B(0, 0.70f, 3.60f), Y, -Z, 0.50f * t, 0.86f * l, 0.085f * t, [72, 32, 12, 0]);
        for (int i = 2; i < Spine.Length - 1; i++)
        {
            float z = (Start(i) + Spine[i].End) / 2 - 0.08f;
            var g = Girth(z);
            Tile($"tile {i - 1}", Spine[i].Name, clay.Distance, Core(z), Y, -Z, g.Wide * 0.90f * t, 0.98f * l * Geo.Lerp(0.8f, 1, g.Wide / 0.71f), (0.03f + 0.10f * g.Wide) * t, [72, 32, 12, 0]);
        }

        // ---------------- ribs that close its mouth like a seam. Those of one side reach between those of the other
        for (int i = 0; i < Ribs; i++) foreach (var (mark, s) in Sides)
        {
            float z = 4.80f - i * 0.40f - (s < 0 ? 0.19f : 0), wide = 0.215f;
            string name = $"rib {i + 1} {mark}", bone = $"Rib{i + 1}{mark}";
            Vector3 hinge = B(s * 0.56f, 0.62f, z);
            // Longer ribs bow farther out, they do not reach through the ground.
            Vector3 P(float x, float y, float back) => B(s * x * (x > 0.5f ? 1 + (m - 1) * 0.4f : 1), y, z - back * m);
            _bones.Add(bone, z > 3.9f ? "Head" : "Neck", hinge, P(0, 0.08f, 0));
            Rib[] row = [new(hinge, wide * 0.80f * l, 0.075f * t), new(P(0.66f, 0.38f, 0.02f), wide * l, 0.070f * t), new(P(0.50f, 0.155f, 0.04f), wide * 0.95f * l, 0.062f * t), new(P(0.20f, 0.080f, 0.05f), wide * 0.62f * l, 0.050f * t), new(P(-0.10f, 0.060f, 0.05f), wide * 0.16f * l, 0.030f * t)];
            var heart = B(0, 0.45f, z);
            Hull(name, Slot.Teeth, bone, row, Z, 8, 0, [92, 40, 18, 0], Stony(name, new(0, 1, 0.25f)) with { Layer = 0.09f }, 0.85f);
            // Teeth on its inside.
            for (int k = 0; k < 2; k++)
            {
                var root = Vector3.Lerp(row[k + 1].At, row[k + 2].At, 0.35f) + Z * (k == 0 ? 0.08f : -0.07f) * l;
                var way = Geo.Unit(heart - root);
                float tall = (0.20f - 0.03f * k) * sp * t;
                Thorn($"tooth {i + 1}{k + 1} {mark}", Slot.Teeth, bone, root + way * 0.03f * t, root + way * tall * 0.6f, root + way * tall - Z * tall * 0.45f, 0.048f * t * MathF.Sqrt(sp), 2, 5, [16, 6, 0, 0], 0.7f, color: _look.Plate * 1.1f);
            }
        }
        Far("throat", ["Neck", "Head"], [R(0, 0.36f, 2.9f, 0.60f, 0.33f), R(0, 0.36f, 3.9f, 0.62f, 0.33f), R(0, 0.33f, 4.75f, 0.52f, 0.28f)], X, 6, 24, Stony("far throat", Z));

        // ---------------- a ring of teeth where the throat begins
        for (int i = 0; i < 7; i++)
        {
            float a = (185 + i * 170 / 6f) * MathF.PI / 180;
            Vector3 out_ = new(MathF.Cos(a), MathF.Sin(a), 0), root = Core(2.9f) + new Vector3(out_.X * 0.45f, out_.Y * 0.33f, 0) * t + Z * 0.27f * t;
            Thorn($"fang {i + 1}", Slot.Teeth, "Front4", root, root + (Z * 0.20f - out_ * 0.02f) * t * sp, root + (Z * 0.32f - out_ * 0.20f) * t * sp, 0.058f * t, 2, 5, [14, 6, 0, 0], 0.7f, color: _look.Plate * 1.1f);
        }

        // ---------------- horns that keep the sand off its neck, and pits with which it listens
        foreach (var (mark, s) in Sides)
        {
            for (int i = 0; i < 2; i++)
            {
                Vector3 root = B(s * 0.54f, 0.78f - i * 0.10f, 4.25f - i * 0.55f), way = Geo.Unit(new Vector3(s * 0.55f, 0.30f - i * 0.22f, -1));
                float tall = (0.85f - 0.20f * i) * sp * t;
                Thorn($"horn {i + 1} {mark}", Slot.Horn, i == 0 ? "Head" : "Neck", root, root + way * tall * 0.5f + X * s * tall * 0.10f, root + way * tall + Y * tall * 0.10f, 0.105f * t * MathF.Sqrt(sp), 3, 6, [40, 18, 8, 4], 0.8f, color: _look.Shell);
            }
            for (int i = 0; i < 3; i++)
                Bead($"pit {i + 1} {mark}", "Head", skull.Skin, B(0, 0.64f - 0.05f * i, 4.42f + 0.21f * i), new(s, 0.12f, 0.25f * i), (0.062f - 0.010f * i) * _eyes * t, [20, 8, 0, 0]);
        }

        // ---------------- spades along its sides
        for (int i = 0; i < Paddles; i++) foreach (var (mark, s) in Sides)
        {
            string bone = $"Paddle{i + 1}{mark}", on = Spine[i + 2].Name;
            float z = (Start(i + 2) + Spine[i + 2].End) / 2, size = pad * Geo.Lerp(1.45f, 0.75f, i / (Paddles - 1f)) * (i == 0 ? 0.8f : 1);
            var g = Girth(z);
            Vector3 root = B(s * g.Wide * 0.90f, g.High * 0.78f, z), way = Geo.Unit(new Vector3(s, -0.16f, -0.55f)), wide = Geo.Unit(new Vector3(-s * 0.45f, 0.10f, -1) * new Vector3(-1, 1, 1));
            Vector3 P(float along) => root + way * along * size * t;
            _bones.Add(bone, on, root, P(0.56f));
            Hull($"paddle {i + 1} {mark}", Slot.Claws, bone, [new(P(-0.02f), 0.085f * size * t, 0.060f * size * t), new(P(0.24f), 0.190f * size * t, 0.052f * size * t), new(P(0.46f), 0.200f * size * t, 0.034f * size * t), new(P(0.62f), 0.080f * size * t, 0.014f * size * t)], wide, 6, 0, [44, 20, 10, 4],
                Stony($"paddle {i + 1}", way) with { Layer = 0.055f, Edge = p => Geo.Smooth(0.30f, 0.62f, Vector3.Dot(p - root, way) / (size * t)) }, 0.8f);
        }

        // ---------------- two larger ones at its end, which close to a point
        foreach (var (mark, s) in Sides)
        {
            Vector3 root = Core(-4.72f) + X * s * 0.06f * t, way = Geo.Unit(new Vector3(s * 0.62f, 0, -1)), wide = Vector3.Cross(Y, way);
            Vector3 P(float along) => root + way * along * pad * t;
            _bones.Add("Fluke" + mark, "Tail3", root, P(0.9f));
            Rib F(float along, float w, float h) => new(P(along), w * pad * t, MathF.Min(h * pad, 0.105f) * t);
            Hull("fluke " + mark, Slot.Claws, "Fluke" + mark, [F(-0.10f, 0.10f, 0.085f), F(0.35f, 0.25f, 0.075f), F(0.80f, 0.29f, 0.045f), F(1.15f, 0.10f, 0.018f)], wide, 8, 0, [70, 32, 14, 8], Stony("fluke", way) with { Edge = p => Geo.Smooth(0.6f, 1.15f, Vector3.Dot(p - root, way) / (pad * t)) }, 0.8f);
        }
        _landmarks["tail"] = Core(-4.9f);
        _top = 1.12f * t;
    }

    /// <summary>Outlines of the tiles, broken in different ways.</summary>
    private static readonly Vector2[][] Slabs =
    [
        [new(0, -0.50f), new(0.78f, -0.46f), new(1, -0.10f), new(0.92f, 0.34f), new(0.18f, 0.55f), new(-0.60f, 0.42f), new(-1, 0.05f), new(-0.82f, -0.47f)],
        [new(0, -0.50f), new(0.84f, -0.47f), new(1, 0.08f), new(0.55f, 0.46f), new(-0.10f, 0.54f), new(-0.90f, 0.36f), new(-1, -0.14f), new(-0.76f, -0.46f)],
        [new(0, -0.50f), new(0.80f, -0.48f), new(1, -0.02f), new(0.74f, 0.45f), new(0, 0.50f), new(-0.72f, 0.48f), new(-1, 0), new(-0.80f, -0.48f)],
    ];
}

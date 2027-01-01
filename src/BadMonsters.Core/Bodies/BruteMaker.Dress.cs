using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>What goes on the body: hide, eyes, teeth, claws, horns, ears.</summary>
internal sealed partial class BruteMaker
{
    private static readonly Dictionary<string, Palette> Palettes = new()
    {
        ["hauler"] = new(Geo.Rgb(0x35322E), Geo.Rgb(0x565047), Geo.Rgb(0x7C6D5C), Geo.Rgb(0x7A4438), Geo.Rgb(0x1D1916), Geo.Rgb(0x2B2826)),
        ["glutton"] = new(Geo.Rgb(0x454733), Geo.Rgb(0x6B674C), Geo.Rgb(0x9A8666), Geo.Rgb(0x96543F), Geo.Rgb(0x2C261B), Geo.Rgb(0x3A3927)),
        ["stalker"] = new(Geo.Rgb(0x262422), Geo.Rgb(0x453832), Geo.Rgb(0x6C5143), Geo.Rgb(0x7A2F24), Geo.Rgb(0x151110), Geo.Rgb(0x1C1716)),
    };

    /// <summary>The colours of its hide after seed, sliders and what somebody picked.</summary>
    private static Palette Coloured(Recipe r)
    {
        var p = Palettes.GetValueOrDefault(r.Take, Pale);
        var side = Tint(r, p.Side);
        static float Seen(Vector3 v) => Vector3.Dot(v, new(0.3f, 0.59f, 0.11f));
        // One colour for all of the skin keeps its light and dark places apart.
        Vector3 Skin(string key, Vector3 design)
        {
            var c = Tint(r, design);
            if (r.Colours.ContainsKey("skin")) c = Vector3.Clamp(r.Colour("skin", c) * (Seen(c) / MathF.Max(Seen(side), 0.02f)), Vector3.Zero, Vector3.One);
            return r.Colour(key, c);
        }
        return new(Skin("back", p.Back), Skin("side", p.Side), Skin("belly", p.Belly), r.Colour("flush", Tint(r, p.Flush)), Skin("crease", p.Crease), Skin("spot", p.Spot));
    }

    public static IReadOnlyList<Swatch> Swatches(Recipe r)
    {
        var p = Coloured(r);
        return
        [
            new("skin", "Whole skin", "All of its skin at once. Light and dark places stay apart", r.Colour("skin", Tint(r, Palettes.GetValueOrDefault(r.Take, Pale).Side))),
            new("back", "Back", "", p.Back), new("side", "Sides", "", p.Side), new("belly", "Belly", "", p.Belly), new("spot", "Markings", "", p.Spot), new("crease", "Creases", "", p.Crease),
            new("flush", "Raw flesh", "Lips, gums and sore places", p.Flush), new("teeth", "Teeth", "", Ivory(r)), new("claws", "Claws", "", Claw(r)), new("eyes", "Eyes", "", Iris(r)),
        ];
    }

    private static Vector3 Ivory(Recipe r) => r.Colour("teeth", Geo.Rgb(0xD9C9A2));
    private static Vector3 Claw(Recipe r) => r.Colour("claws", Tint(r, r.Body == "ghoul" ? Geo.Rgb(0x5A3A30) : Geo.Rgb(0x3A322B)));
    private static Vector3 Iris(Recipe r) => r.Colour("eyes", r.Take switch { "glutton" => new(0.50f, 0.42f, 0.16f), "stalker" => new(0.95f, 0.50f, 0.08f), "wailer" => new(0.075f, 0.055f, 0.05f), _ => new(0.62f, 0.34f, 0.10f) });

    private Vector3 Tint(Vector3 c) => Tint(_recipe, c);
    private static Vector3 Tint(Recipe _recipe, Vector3 c)
    {
        float dark = _recipe["dark"], warm = _recipe["warm"], vivid = _recipe["vivid"], grey = Vector3.Dot(c, new(0.3f, 0.59f, 0.11f));
        var random = Rng.For(_recipe.Seed, "colour");
        if (_recipe.Seed != 1) { dark += random.Signed() * 0.25f; warm += random.Signed() * 0.3f; }
        c = Vector3.Lerp(new(grey), c, 1 + vivid * 0.7f) * MathF.Pow(1.45f, -dark);
        return Vector3.Clamp(c * new Vector3(1 + warm * 0.13f, 1 - MathF.Abs(warm) * 0.02f, 1 - warm * 0.16f), new(0.01f), new(0.97f));
    }

    private Hide MakeHide()
    {
        var m = _m;
        var marks = new List<Mark>();
        void Mark(MarkKind kind, Vector3 a, Vector3 b, float radius, float amount = 1) => marks.Add(new(kind, a, b, radius, amount));
        Vector3 chest = At(m.Shoulders), ribs = At(m.Ribs), waist = At(m.Waist), hips = At(m.Hips);
        string take = _recipe.Take;
        if (take == "hauler")
        {
            Mark(MarkKind.Plate, chest + new Vector3(0, 0.38f, -0.30f), ribs + new Vector3(0, 0.05f, -0.55f), 0.52f);
            foreach (var h in _halves) { Mark(MarkKind.Plate, h.Shoulder + new Vector3(h.S * 0.18f, 0.16f, -0.04f), Vector3.Lerp(h.Shoulder, h.Elbow, 0.45f) + new Vector3(h.S * 0.2f, 0, -0.03f), 0.27f, 0.9f); Mark(MarkKind.Plate, Vector3.Lerp(h.Elbow, h.Wrist, 0.1f) + new Vector3(h.S * 0.17f, 0, -0.12f), Vector3.Lerp(h.Elbow, h.Wrist, 0.6f) + new Vector3(h.S * 0.16f, 0, -0.02f), 0.2f, 0.7f); }
            Mark(MarkKind.Plate, H(0, 0.75f, 0.1f), H(0, 0.7f, -0.5f), 0.26f, 0.7f);
        }
        if (take == "glutton")
        {
            Mark(MarkKind.Wart, chest + new Vector3(0, 0.15f, -0.45f), ribs - Z * 0.5f, 0.55f);
            foreach (var h in _halves) { Mark(MarkKind.Wart, h.Shoulder + new Vector3(h.S * 0.12f, 0.12f, 0), h.Elbow, 0.3f, 0.8f); Mark(MarkKind.Wart, H(h.S * 0.7f, -0.6f, 0.5f), H(h.S * 0.6f, 0.4f, 0), 0.16f, 0.6f); }
            Mark(MarkKind.Fold, waist + new Vector3(0, -0.28f, 0.45f), waist + new Vector3(0, 0.3f, 0.45f), 0.45f, 0.6f);
            Mark(MarkKind.Vein, m.BellyAt + new Vector3(-0.3f, 0, 0.45f), m.BellyAt + new Vector3(0.3f, 0.1f, 0.45f), 0.42f, 0.45f);
            Mark(MarkKind.Flush, m.BellyAt + new Vector3(0, -0.1f, 0.55f), m.BellyAt + new Vector3(0, 0.2f, 0.5f), 0.5f, 0.35f);
        }
        if (take == "stalker") Mark(MarkKind.Plate, H(0, 0.7f, 0.3f), H(0, 0.6f, -0.6f), 0.2f, 0.5f);
        Mark(MarkKind.Fold, Vector3.Lerp(chest, _head, 0.6f), _head, m.NeckRadius * 1.9f, 0.9f);
        // Wrinkles above the nose, bags under the eyes.
        Mark(MarkKind.Fold, H(0, 0.22f, 0.95f + m.Snout * 0.3f), H(0, 0.22f, 2), 0.12f, 0.5f);
        for (int i = 0; i < 6; i++)
        {
            float a = -1 + i / 3f, b = a + 1 / 3f;
            Mark(MarkKind.Tender, Lips(a), Lips(b), m.HeadSize * 0.24f, 0.8f);
            Mark(MarkKind.Flush, Lips(a), Lips(b), m.HeadSize * 0.25f, 0.42f);
        }
        Mark(MarkKind.Flush, H(0, 0.05f, 0.95f + m.Snout), H(0, 0.1f, 0.8f + m.Snout), m.HeadSize * 0.40f, 0.38f);
        foreach (var h in _halves)
        {
            Vector3 Nose(float x, float y) => Clay.Settle(_clay.Distance, H(h.S * x * m.SnoutWidth / 0.6f, y, 0.95f + m.Snout), 8);
            Mark(MarkKind.Hole, Nose(0.10f, -0.09f), Nose(0.21f, -0.01f), m.HeadSize * 0.050f * m.SnoutWidth / 0.6f);
            var eye = EyeAt(h.S);
            Mark(MarkKind.Tender, eye, eye, EyeR * 1.9f, 0.9f);
            Mark(MarkKind.Flush, eye, eye, EyeR * 1.9f, 0.4f);
            Mark(MarkKind.Fold, eye - Y * EyeR * 1.3f + EyeLook(h.S) * EyeR * 0.6f, eye - Y, EyeR * 2.2f, 0.4f);
            Mark(MarkKind.Fold, h.Elbow, h.Wrist, m.ElbowR * 1.9f, 0.9f);
            Mark(MarkKind.Fold, h.Wrist, h.Palm, m.WristR * 1.5f, 0.7f);
            Mark(MarkKind.Fold, h.Knee, h.Ankle, m.KneeR * 1.8f, 1);
            Mark(MarkKind.Fold, h.Ankle + Y * 0.02f, h.Knee, m.AnkleR * 2.1f, 0.9f);
            Mark(MarkKind.Fold, Vector3.Lerp(h.Shoulder, h.Elbow, 0.1f) - new Vector3(h.S * m.UpperR * 0.7f, m.UpperR * 0.4f, 0), h.Elbow, m.UpperR * 1.4f, 0.6f);
            Mark(MarkKind.Fold, h.Hip + Z * m.ThighR, h.Knee, m.ThighR * 1.1f, 0.6f);
            Mark(MarkKind.Flush, h.Elbow - Z * m.ElbowR, h.Elbow - Z * m.ElbowR, m.ElbowR * 1.2f, 0.28f);
            Mark(MarkKind.Flush, h.Knee + Z * m.KneeR, h.Knee + Z * m.KneeR, m.KneeR * 1.1f, 0.22f);
            foreach (var d in h.Fingers.Append(h.Thumb))
            {
                Mark(MarkKind.Flush, d.Root + d.Top * d.Radius, d.Root + d.Top * d.Radius, d.Radius * 2f, 0.6f);
                Mark(MarkKind.Flush, d.Joint, d.Tip, d.Radius * 1.8f, 0.4f);
                Mark(MarkKind.Fold, d.Joint, d.Tip, d.Radius * 1.5f, 0.45f);
            }
            float vein = Geo.Clamp01(m.Cut - 0.35f) * (1 - Geo.Clamp01(m.Fat));
            Mark(MarkKind.Vein, h.Elbow, h.Palm, m.ForeR * 1.5f, vein);
            Mark(MarkKind.Vein, Vector3.Lerp(h.Shoulder, h.Elbow, 0.35f) + Z * m.UpperR * 0.8f, h.Elbow + Z * m.ElbowR, m.UpperR * 0.9f, vein);
            Mark(MarkKind.Vein, h.Knee, h.Ankle, m.CalfR * 1.5f, vein * 0.8f);
        }
        var random = Rng.For(_recipe.Seed, "scars");
        int scars = (int)MathF.Round(_recipe["scars"] * 12);
        for (int i = 0; i < scars; i++)
        {
            var h = _halves[random.Index(2)];
            Vector3 middle = random.Index(5) switch
            {
                0 => chest + new Vector3(random.Signed() * 0.4f, random.Signed() * 0.2f, m.RibSize.Y),
                1 => m.BellyAt + new Vector3(random.Signed() * 0.3f, random.Signed() * 0.25f, m.WaistSize.Y),
                2 => Vector3.Lerp(h.Shoulder, h.Elbow, random.Value()) + new Vector3(h.S, 0, random.Signed()) * m.UpperR,
                3 => Vector3.Lerp(h.Elbow, h.Wrist, random.Value()) + new Vector3(h.S, 0, random.Signed()) * m.ForeR,
                _ => ribs + new Vector3(random.Signed() * 0.4f, random.Signed() * 0.3f, -m.RibSize.Y),
            };
            middle = Clay.Settle(_clay.Distance, middle, 8);
            var way = Geo.Across(new(random.Signed(), random.Signed(), random.Signed() * 0.4f), Geo.Unit(Clay.Slope(_clay.Distance, middle, 0.02f))) * random.Range(0.05f, 0.17f);
            Mark(MarkKind.Scar, Clay.Settle(_clay.Distance, middle - way), Clay.Settle(_clay.Distance, middle + way), random.Range(0.022f, 0.034f));
        }

        float rough = _recipe["rough"], size = MathF.Pow(_recipe[Body.Height] / _recipe.Design.Height, -0.35f);
        return new()
        {
            Palette = Coloured(_recipe),
            Marks = marks, Mouth = p => Geo.Smooth(0.035f, 0.012f, _mouth.Distance(p)) * Geo.Smooth(0.10f, -0.05f, Vector3.Dot(p - Lips(0), Vector3.Transform(Z, _tilt)) / m.HeadSize + MathF.Pow(p.X / (m.SnoutWidth * m.HeadSize), 2) * (0.52f + m.Snout) * 0.45f), Seed = _seed,
            Cell = (take == "glutton" ? 0.050f : take == "stalker" ? 0.036f : 0.056f) * size, Cracks = rough * (take == "stalker" ? 0.7f : 1), Folds = rough, Lumps = take == "glutton" ? 1.3f : 1,
            Warts = _recipe["warts"], Dirt = _recipe["dirt"], Gloss = take == "stalker" ? 0.5f : 0.15f,
        };
    }

    private Vector3 Bone => Ivory(_recipe);
    private static readonly Vector3 Root = Geo.Rgb(0x7A5B38), NailTip = Geo.Rgb(0x8D7D66);

    private IEnumerable<Part> Hard()
    {
        var m = _m;
        float k = m.HeadSize;
        if (m.Gaunt) foreach (var p in GauntPieces()) yield return p;
        if (m.Gaunt) yield break;
        foreach (var h in _halves)
        {
            float s = h.S;
            yield return EyeBall(h);
            // Tusks grow from the lower jaw, a little to the side, and curve up over the lip.
            float t = m.Tusks;
            yield return Spike("tusk " + h.Mark, Slot.Teeth, "Jaw", Lips(s * 0.56f, -0.20f, -0.08f), Lips(s * 0.60f, 0.02f + 0.10f * t, 0.10f + 0.10f * t), Lips(s * 0.58f, 0.18f + 0.34f * t, 0.08f + 0.05f * t),
                k * (0.085f + 0.05f * t), 4, 6, [40, 20, 8, 0], Growing(Root, Bone, 0, 0.35f), 1.6f);
            if (m.Horns > 0)
            {
                float l = m.Horns;
                yield return Spike("horn " + h.Mark, Slot.Horn, "Head", H(s * 0.42f, 0.50f, 0.05f), H(s * (0.75f + 0.55f * l), 0.85f + 0.55f * l, -0.55f - 0.55f * l), H(s * (0.70f + 0.60f * l), 1.15f + 1.15f * l, -0.45f - 1.05f * l), k * 0.24f, 6, 8, [96, 48, 22, 10], Growing(Geo.Rgb(0x2A2420), Geo.Rgb(0x857158), 15, 0.5f), 1);
                yield return Spike("spur " + h.Mark, Slot.Horn, "Head", H(s * 0.60f, 0.24f, 0.10f), H(s * (0.90f + 0.1f * l), 0.30f, -0.1f), H(s * (0.95f + 0.2f * l), 0.42f, -0.3f - 0.25f * l), k * 0.13f, 3, 6, [30, 16, 0, 0], Growing(Geo.Rgb(0x2A2420), Geo.Rgb(0x857158), 7, 0.5f), 1);
            }
            if (m.Ears > 0) yield return Ear(h);
            // Claws.
            float claw = m.Claw;
            for (int i = 0; i <= Fingers; i++)
            {
                var d = i < Fingers ? h.Fingers[i] : h.Thumb;
                yield return Talon(i < Fingers ? $"claw {i + 1} {h.Mark}" : "claw of thumb " + h.Mark, i < Fingers ? $"Finger{i + 1}B{h.Mark}" : "ThumbB" + h.Mark, d, claw);
            }
            for (int i = 0; i < Toes; i++) yield return Talon($"toe claw {i + 1} {h.Mark}", "Toes" + h.Mark, h.Toes[i], 0.35f + claw * 0.55f);
        }
        // Teeth: a row above and one below, behind the lips.
        int per = 4;
        var teeth = Rng.For(_recipe.Seed, "teeth");
        foreach (float s in (float[])[1, -1])
            for (int i = 0; i < per; i++)
            {
                float f = s * (0.12f + i * 0.235f), big = (i == 2 ? 1.35f : i == 1 ? 0.62f : i == 0 ? 0.8f : 0.9f) * m.Teeth * (0.85f + 0.3f * teeth.Value());
                string side = s > 0 ? "L" : "R";
                yield return Spike($"upper tooth {i + 1} {side}", Slot.Teeth, "Head", Lips(f, 0.16f, -0.10f), Lips(f, 0.02f, -0.075f), Lips(f, 0.07f - 0.15f * big, -0.09f), k * 0.08f * (0.7f + 0.3f * big), 2, 4, [8, 4, 0, 0], Growing(Root, Bone, 0, 0.35f), 1.5f);
                if (i != 2) yield return Spike($"lower tooth {i + 1} {side}", Slot.Teeth, "Jaw", Lips(f, -0.17f, -0.13f), Lips(f, -0.05f, -0.11f), Lips(f, -0.07f + 0.12f * big, -0.12f), k * 0.076f * (0.7f + 0.3f * big), 2, 4, [8, 4, 0, 0], Growing(Root, Bone, 0, 0.35f), 1.5f);
            }
    }

    private Func<Vector3, Vector3, uint, IFinish> Growing(Vector3 root, Vector3 tip, float rings, float rough) => (a, b, seed) => new Growth { Root = a, Tip = b, AtRoot = root, AtTip = tip, Rings = rings, Rough = rough, Seed = seed, RingDepth = 0.005f };

    /// <summary>Anything that grows to a point: from its root over a middle point to the tip.</summary>
    private Part Spike(string name, Slot slot, string bone, Vector3 root, Vector3 middle, Vector3 tip, float radius, int rows, int sides, int[] budget, Func<Vector3, Vector3, uint, IFinish> finish, float density)
        => Pieces.Spike(name, slot, bone, root, middle, tip, radius, rows, sides, budget, finish(root, tip, _seed + (uint)name.Length), density);

    private Part Talon(string name, string bone, Digit d, float length)
    {
        Vector3 way = Geo.Unit(d.Tip - d.Joint);
        var root = d.Tip + d.Top * d.Radius * 0.32f - way * d.Radius * 0.35f;
        float l = d.Radius * (1.1f + 1.9f * length), r = d.Radius * 0.62f;
        // Thin fingers lose their tips when triangles are taken away, so their claws start deeper and are thicker.
        if (_m.Gaunt) { root -= way * d.Radius * 1.0f; l += d.Radius * 1.0f; r = d.Radius * 0.78f; }
        // Toe claws rest on the ground, not in it.
        Vector3 Above(Vector3 p, float height) => p with { Y = MathF.Max(p.Y, height) };
        return Spike(name, Slot.Claws, bone, Above(root, r), Above(root + way * l * 0.75f + d.Top * d.Radius * 0.22f, r * 0.8f), Above(root + way * l - d.Top * d.Radius * (0.25f + 0.65f * length), 0.008f), r, 2, 4, [14, 8, 0, 0], Growing(Claw(_recipe), _m.Gaunt ? Geo.Rgb(0x9A8468) : NailTip, 0, 0.42f), 1.3f);
    }

    private Part EyeBall(Half h)
    {
        var look = EyeLook(h.S);
        var at = EyeAt(h.S);
        float r = EyeR;
        float ball(Vector3 p) => Vector3.Distance(p, at) - r;
        var c = new Cage();
        int chart = c.Chart("eye " + h.Mark, 2.6f), zone = c.Zone("bone:Head");
        Vector3 side = Geo.Across(X, look), up = Vector3.Cross(look, side);
        var ways = Enumerable.Range(0, 8).Select(i => Round(i * 45)).ToArray();
        int[] Ring(float angle) => [.. ways.Select(w => c.Add(at + (look * MathF.Cos(angle) + (side * w.X + up * w.Y) * MathF.Sin(angle)) * r))];
        int[] a = Ring(1.35f), b = Ring(0.75f);
        c.Join(a, b, _ => (chart, zone));
        int m = c.Add(at + look * r);
        for (int i = 0; i < 8; i += 2) c.Face(b[(i + 7) % 8], b[i], b[i + 1], m, chart, zone);
        return new() { Name = "eye " + h.Mark, Slot = Slot.Eyes, Skin = ball, Cage = c, Finish = new Eye { Middle = at, Look = look, Radius = r, Iris = Iris(_recipe), White = _m.Gaunt ? 0.16f : 1, Slit = _recipe.Take == "stalker", Seed = _seed }, Budget = [24, 10, 0, 0], Finer = 1, Rounds = 2, Relax = 0.2f, SoftWeights = 0 };
    }

    private Part Ear(Half h)
    {
        var m = _m;
        float k = m.HeadSize * m.Ears, s = h.S;
        // A thick leaf, hollow in front.
        Vector3 root = H(s * 0.60f, 0.06f, -0.20f), tip = root + Vector3.Transform(new Vector3(s * 0.80f, 0.20f, -0.42f), _tilt) * k, way = Geo.Unit(tip - root);
        var flat = Geo.Across(new Vector3(-s * 0.2f, 0, 1), way);
        var wide = Vector3.Cross(way, flat);
        var clay = new Clay();
        var l = clay.Limb("ear");
        l.Tube(root - way * 0.02f, tip, V(k * 0.24f, k * 0.15f), V(k * 0.30f, k * 0.10f), V(k * 0.022f, k * 0.02f), wide, 0.01f);
        l.Cut(root + way * k * 0.12f + flat * k * 0.11f, tip + flat * k * 0.05f, V(k * 0.12f, k * 0.09f), V(k * 0.19f, k * 0.09f), V(k * 0.012f, k * 0.01f), wide, 0.02f);
        var c = new Cage();
        int front = c.Chart("ear front " + h.Mark, 1.2f), back = c.Chart("ear back " + h.Mark), zone = c.Zone("bone:Head");
        Vector2[] ways = [new(1, 0.15f), new(0.5f, 1), new(-0.5f, 1), new(-1, 0.15f), new(-0.5f, -1), new(0.5f, -1)];
        int[]? last = null;
        foreach (float t in (float[])[0.02f, 0.35f, 0.7f, 1.0f])
        {
            var ring = c.Ring(Vector3.Lerp(root, tip, t), wide, flat, ways, p => l.Distance(p), k);
            if (last is not null) c.Join(last, ring, i => (i < 3 ? front : back, zone));
            last = ring;
        }
        c.Face(last![0], last[1], last[2], last[3], front, zone);
        c.Face(last[3], last[4], last[5], last[0], back, zone);
        var hide = MakeHide();
        return new() { Name = "ear " + h.Mark, Slot = Slot.Skin, Skin = clay.Distance, Cage = c, Finish = hide, Budget = [44, 22, 8, 0], Finer = 1, Rounds = 4, Relax = 0.3f, SoftWeights = 0 };
    }
}

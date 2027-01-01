using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>What has been bolted to the mauler, in the metres of its sculpture. The parts themselves come from the <see cref="Workshop"/>.</summary>
internal sealed partial class AlienMaker
{
    private Vector3 Lamps => _recipe.Colour("lamps", Lit(Geo.Rgb(0xFF2408)));
    private Vector3 Warning => _recipe.Colour("paint", Tint(Geo.Rgb(0xB57A1C)));
    private Vector3 Drab => _recipe.Colour("coat", Tint(Geo.Rgb(0x4A5148)));

    /// <param name="k">Its trunk and head.</param>
    /// <param name="up">Up and ahead as its head sees them.</param>
    private void Machine(Limb k, Func<float, float, float, Vector3> B, Func<float, float, float, Vector3> H, Vector3 up, Vector3 ahead)
    {
        float b = _body, t = _thick, g = _growing, plates = MathF.Pow(1.25f, _recipe["plates"]), thick = MathF.Pow(1.5f, _recipe["cables"]);
        Vector3 red = Lamps, hot = _recipe.Colours.ContainsKey("lamps") ? Vector3.Lerp(red, Vector3.One, 0.5f) : Lit(Geo.Rgb(0xFFC27A)), ochre = Warning, drab = Drab, black = Geo.Rgb(0x1B1A1C), oxide = Tint(Geo.Rgb(0x5A1F17));
        var look = new Steel { Shape = _ => 1, Light = red, Hot = hot, Glow = _recipe["glow"], Rust = _recipe["rust"], Dirt = _recipe["dirt"] };
        var shop = new Workshop(_bones, _zones, _hard, look, _seed);
        float Trunk(Vector3 p) => k.Distance(p);
        Steel Gory(Steel s, Func<Vector3, float> where) => s with { Blood = p => where(p) * _recipe["wounds"] };

        // ---------------- right front leg: a cuff, a hinge, a bar, and a saw beside it
        Vector3 shoulder = _bones.Bones[_bones["UpperArmR"]].Joint, elbow = _landmarks["armJoint"], wrist = _landmarks["armAnkle"], paw = _landmarks["armSole"];
        Vector3 down = Geo.Unit(elbow - shoulder), fore = Geo.Unit(wrist - elbow), front = Geo.Across(Z, fore);
        _bones.Add("LowerArmR", "UpperArmR", elbow, wrist);
        _bones.Add("HandR", "LowerArmR", wrist, paw);
        Vector3 cuff = Vector3.Lerp(shoulder, elbow, 0.60f);
        float high = Vector3.Distance(shoulder, elbow);
        shop.Turned("arm cuff", "UpperArmR", cuff, down, [(0, 0.170f * t), (0.018f, 0.188f * t), (high * 0.24f, 0.172f * t), (high * 0.32f, 0.105f * t)], 10, [76, 36, 16, 8], s => Gory(s with { Coat = drab, Bolts = Workshop.Ring(cuff + down * high * 0.12f, down, 0.18f * t, 0, 0) }, p => Geo.Smooth(0.10f, 0, Vector3.Dot(p - cuff, down))), wide: X, flat: 1.14f);
        shop.Turned("elbow", "LowerArmR", elbow - X * 0.105f * t, X, [(0, 0.055f * t), (0.018f * t, 0.080f * t), (0.192f * t, 0.080f * t), (0.210f * t, 0.055f * t)], 8, [44, 22, 10, 0], s => s with { Bolts = [(elbow - X * 0.105f * t, -X, 0.026f * t), (elbow + X * 0.105f * t, X, 0.026f * t)] });
        Vector3 inward = X * 0.050f * t;
        shop.Beam("forearm", "LowerArmR", elbow + inward + fore * 0.02f, wrist + inward - fore * 0.01f, X, V(0.046f, 0.075f) * t, V(0.040f, 0.056f) * t, 0.016f * t, [28, 28, 16, 8], s => s with { Coat = drab, Bolts = [.. Enumerable.Range(0, 3).Select(i => (Vector3.Lerp(elbow, wrist, 0.25f + i * 0.25f) + inward + X * 0.044f * t, X, 0.013f * t))] });
        // The saw stands beside the bar and reaches out ahead of it.
        float reach = 0.245f * MathF.Pow(_spikes, 0.4f) * _long;
        Vector3 hub = Vector3.Lerp(elbow, wrist, 0.50f) + front * 0.115f * _long - X * 0.075f * t;
        _bones.Add("Saw", "LowerArmR", hub, hub - X * 0.1f);
        shop.Turned("saw motor", "LowerArmR", hub + X * 0.155f * t, -X, [(0, 0.062f * t), (0.014f * t, 0.078f * t), (0.115f * t, 0.078f * t), (0.115f * t, 0.045f * t), (0.140f * t, 0.045f * t)], 8, [56, 26, 10, 0], s => s with { Groove = p => 0.006f * Geo.Smooth(0.3f, 0.6f, MathF.Sin(p.X * 330)) * Geo.Smooth(0.070f * t, 0.076f * t, Geo.Across(p - hub, X) is var o ? Vector3.Dot(p - hub, o) : 0) });
        shop.Blade("saw", "Saw", hub, -X, reach, 14, 0.010f, [56, 32, 16, 8], s => Gory(s with { Color = Geo.Rgb(0x8A8D8E), Rust = s.Rust * 0.75f, Edge = 0.03f }, p => Geo.Smooth(reach * 0.62f, reach, Vector3.Distance(p, hub)) * 0.95f));
        shop.Turned("saw hub", "Saw", hub + X * 0.004f, -X, [(0, 0.088f * t), (0.024f * t, 0.080f * t), (0.024f * t, 0.036f * t), (0.050f * t, 0.030f * t)], 8, [40, 20, 8, 0], s => s with { Bolts = Workshop.Ring(hub - X * 0.020f * t, -X, 0.058f * t, 6, 0.011f * t) });
        shop.Band("saw guard", "LowerArmR", hub, X, -front, reach * 1.10f, -72, 62, 0.046f * t, 0.007f, 6, [56, 32, 16, 8], s => Gory(s with { Coat = ochre, Edge = 0.007f, Stripes = p => { var d = p - hub; float at = MathF.Atan2(Vector3.Dot(d, fore), Vector3.Dot(d, front)) * 5.2f + p.X * 9; return Geo.Smooth(-0.06f, 0.06f, MathF.Sin(at * 1.6f)); } }, p => Geo.Smooth(0.0f, 0.3f, Vector3.Dot(p - hub, fore)) * 0.7f));
        shop.Beam("guard arm", "LowerArmR", elbow - X * 0.02f * t + fore * 0.03f, hub - front * reach * 0.62f - fore * reach * 0.88f, X, V(0.030f, 0.018f) * t, V(0.030f, 0.012f), 0.006f, [20, 12, 0, 0]);
        shop.Piston("UpperArmR", Vector3.Lerp(shoulder, elbow, 0.70f) - Z * 0.205f * t + inward, "LowerArmR", Vector3.Lerp(elbow, wrist, 0.70f) - front * 0.075f * t + inward, 0.034f * t, 0.62f, 0.72f, s => s with { Coat = ochre });
        // A steel paw: a block, three talons ahead and one behind.
        Vector3 palm = wrist with { Y = 0.075f } + Z * 0.05f;
        shop.Turned("wrist", "HandR", wrist - X * 0.066f * t, X, [(0, 0.062f * t), (0.132f * t, 0.062f * t)], 8, [28, 16, 8, 0]);
        shop.Beam("palm", "HandR", wrist + Y * 0.01f, palm, X, V(0.062f, 0.050f) * t, V(0.108f, 0.085f) * t, 0.022f * t, [28, 20, 12, 8], s => s with { Coat = drab });
        for (int i = 0; i < 4; i++)
        {
            var way = Turned(i == 3 ? -Z : Z, i == 3 ? 0 : (i - 1) * 27);
            float far = (i == 3 ? 0.17f : 0.30f) * MathF.Pow(_spikes, 0.6f);
            Vector3 root = palm + way * 0.045f * t, tip = (root + way * far) with { Y = 0.006f };
            _hard.Add(Pieces.Spike($"talon {i + 1}", Slot.Steel, "HandR", root, root + way * far * 0.62f + Y * 0.085f, tip, 0.046f * t, 3, 4, [22, 14, 8, i < 3 ? 4 : 0], look with { Shape = _ => 1, Color = Geo.Rgb(0x85888A), Seed = _seed + (uint)i, Blood = p => Geo.Along(p, root, tip) * 0.35f * _recipe["wounds"] }, 1, Vector3.Cross(Y, way), 0.8f));
        }

        // ---------------- left hind leg: pistons for muscles
        Vector3 hip = _bones.Bones[_bones["UpperLegL"]].Joint, knee = _landmarks["legJoint"], heel = _landmarks["legAnkle"], toe = _landmarks["legSole"];
        Vector3 thigh = Geo.Unit(knee - hip), shin = Geo.Unit(heel - knee), calf = -Geo.Across(Z, shin);
        _bones.Add("LowerLegL", "UpperLegL", knee, heel);
        _bones.Add("FootL", "LowerLegL", heel, toe);
        float tall = Vector3.Distance(hip, knee);
        Vector3 sleeve = Vector3.Lerp(hip, knee, 0.56f);
        shop.Turned("leg cuff", "UpperLegL", sleeve, thigh, [(0, 0.160f * t), (0.018f, 0.178f * t), (tall * 0.26f, 0.158f * t), (tall * 0.36f, 0.095f * t)], 10, [76, 36, 16, 8], s => Gory(s with { Coat = drab }, p => Geo.Smooth(0.10f, 0, Vector3.Dot(p - sleeve, thigh))), wide: X, flat: 1.18f);
        shop.Turned("knee", "LowerLegL", knee - X * 0.110f * t, X, [(0, 0.060f * t), (0.018f * t, 0.088f * t), (0.202f * t, 0.088f * t), (0.220f * t, 0.060f * t)], 8, [44, 22, 10, 0], s => s with { Bolts = [(knee + X * 0.110f * t, X, 0.030f * t), (knee - X * 0.110f * t, -X, 0.030f * t)] });
        foreach (float side in (float[])[1, -1])
            shop.Beam("shin, " + (side > 0 ? "outside" : "inside"), "LowerLegL", knee + X * side * 0.062f * t, heel + X * side * 0.052f * t, X, V(0.018f, 0.062f) * t, V(0.018f, 0.042f) * t, 0.010f * t, [28, 16, 12, 8], s => s with { Coat = drab, Bolts = [.. Enumerable.Range(0, 4).Select(i => (Vector3.Lerp(knee, heel, 0.2f + i * 0.2f) + X * side * 0.080f * t, X * side, 0.010f * t))] });
        shop.Piston("UpperLegL", Vector3.Lerp(hip, knee, 0.42f) - Z * 0.265f * t, "LowerLegL", Vector3.Lerp(knee, heel, 0.42f) + calf * 0.050f * t, 0.046f * t, 0.58f, 0.63f, s => s with { Coat = ochre });
        shop.Turned("heel", "FootL", heel - X * 0.085f * t, X, [(0, 0.045f * t), (0.015f * t, 0.064f * t), (0.155f * t, 0.064f * t), (0.170f * t, 0.045f * t)], 8, [40, 20, 8, 0]);
        Vector3 sole = toe with { Y = 0.052f };
        shop.Beam("instep", "FootL", heel, sole + Z * 0.02f, X, V(0.034f, 0.045f) * t, V(0.055f, 0.034f) * t, 0.014f * t, [28, 16, 8, 0]);
        shop.Beam("sole", "FootL", sole with { Y = 0.040f } - Z * 0.13f * t, sole with { Y = 0.040f } + Z * 0.13f * t, X, V(0.088f * t, 0.040f), V(0.115f * t, 0.040f), 0.014f, [28, 20, 12, 8], s => s with { Coat = drab });
        for (int i = 0; i < 3; i++)
        {
            var way = Turned(Z, (i - 1) * 16);
            Vector3 root = sole + X * (i - 1) * 0.075f * t + Z * 0.10f * t;
            float far = 0.17f * MathF.Pow(_spikes, 0.6f);
            _hard.Add(Pieces.Spike($"toe {i + 1}", Slot.Steel, "FootL", root, root + way * far * 0.6f + Y * 0.03f, (root + way * far) with { Y = 0.006f }, 0.040f * t, 2, 4, [14, 8, 4, 0], look with { Shape = _ => 1, Seed = _seed + 20 + (uint)i }, 1));
        }
        shop.Piston("LowerLegL", Vector3.Lerp(knee, heel, 0.16f) - calf * 0.095f * t, "FootL", Vector3.Lerp(heel, sole, 0.55f) + Z * 0.045f * t + Y * 0.02f, 0.026f * t, 0.60f, 0.70f, small: true);

        // ---------------- the engine in its left shoulder
        Vector3 out_ = Geo.Unit(new(0.78f, 0.62f, 0.05f)), flat = Geo.Across(Y, out_), seat = Clay.Touch(Trunk, B(0.05f, 1.30f, 0.44f), out_, 0.9f * b), block = seat + out_ * 0.045f * g;
        shop.Beam("engine", "Chest", block - Z * 0.175f * g, block + Z * 0.165f * g, flat, V(0.150f, 0.090f) * g, V(0.125f, 0.075f) * g, 0.030f * g, [28, 28, 20, 12], s => Gory(s with
        {
            Coat = drab, Bolts = [.. from z in new[] { -0.14f, 0.13f } from y in new[] { -0.095f, 0.095f } select (block + Z * z * g + flat * y * g + out_ * 0.084f * g, out_, 0.014f * g)],
            Groove = p => 0.014f * Geo.Smooth(0.1f, 0.5f, MathF.Sin((p.Z - block.Z) / g * 190)) * Geo.Smooth(0.100f * g, 0.108f * g, MathF.Abs(Vector3.Dot(p - block, flat))),
        }, p => Geo.Smooth(0.03f * g, -0.04f * g, Vector3.Dot(p - block, out_))));
        Vector3 port = block + out_ * 0.075f * g;
        shop.Turned("fire door", "Chest", port, out_, [(0, 0.098f * g), (0.050f * g, 0.092f * g), (0.050f * g, 0.062f * g), (0.022f * g, 0.056f * g)], 10, [76, 36, 14, 8], s => s with { Bolts = Workshop.Ring(port + out_ * 0.050f * g, out_, 0.077f * g, 8, 0.0095f * g), Fire = p => { var d = p - port; float far = (d - out_ * Vector3.Dot(d, out_)).Length() / g; return Geo.Smooth(0.066f, 0.050f, far) * (MathF.Abs(MathF.Sin(Vector3.Dot(d, flat) / g * 105)) < 0.30f ? 0.08f : 1); } }, start: false);
        for (int i = 0; i < 3; i++)
        {
            Vector3 foot = block + flat * (0.085f - i * 0.075f) * g - Z * (0.07f - i * 0.045f) * g + out_ * 0.05f * g, way = Geo.Unit(new Vector3(0.40f + i * 0.13f, 0.95f - i * 0.12f, -0.75f));
            float l = (0.33f - i * 0.055f) * g, r = 0.037f * g;
            shop.Turned($"exhaust {i + 1}", "Chest", foot, way, [(0, r), (l * 0.72f, r), (l * 0.72f, 1.22f * r), (l, 1.22f * r), (l, 0.85f * r), (l * 0.80f, 0.80f * r)], 6, [48, 24, 10, i == 0 ? 6 : 0], s => s with { Color = Geo.Rgb(0x4E4642), Rust = MathF.Min(1, s.Rust * 1.35f), Fire = p => { var d = p - foot; float z = Vector3.Dot(d, way); return Geo.Smooth(l * 0.93f, l * 0.80f, z) * Geo.Smooth(0.92f * r, 0.80f * r, (d - way * z).Length()) * Geo.Smooth(l * 0.74f, l * 0.78f, z) * 0.9f; } }, start: false);
        }
        Mark(MarkKind.Raw, seat - Z * 0.17f * g, seat + Z * 0.17f * g, 0.250f * g);

        // ---------------- a pump that somebody has pushed in between its ribs
        float face = -Clay.Touch(Trunk, B(0, 1.05f, 0.005f), -X, 0.9f * b).X;
        Vector3 pump = B(0, 1.05f, 0.005f) with { X = -face };
        shop.Turned("pump", "Spine", pump, -X, [(-0.03f * b, 0.108f * b), (0.075f * b, 0.108f * b), (0.090f * b, 0.096f * b), (0.090f * b, 0.066f * b), (0.068f * b, 0.060f * b)], 10, [60, 30, 12, 0], s => Gory(s with { Bolts = Workshop.Ring(pump - X * 0.090f * b, -X, 0.081f * b, 8, 0.010f * b), Fire = p => Geo.Smooth(0.070f, 0.052f, new Vector2(p.Y - pump.Y, p.Z - pump.Z).Length() / b) * (0.75f + 0.25f * MathF.Sin(MathF.Atan2(p.Y - pump.Y, p.Z - pump.Z) * 6)) }, p => Geo.Smooth(0.04f * b, 0, -p.X + pump.X)), start: false);

        // ---------------- half a face, a lens where the right eye was
        float broad = MathF.Sqrt(plates), m = Vector3.Distance(H(0, 0, 1), H(0, 0, 0));
        shop.Hammered("mask", "Head", Trunk, H(0, 0, 0), ahead, up, -X, [(0.030f * m, 64 - 50 * broad, 62 + 48 * broad), (0.095f * m, 60 - 58 * broad, 62 + 48 * broad), (0.165f * m, 60 - 58 * broad, 62 + 40 * broad), (0.230f * m, 60 - 44 * broad, 62 + 26 * broad)], 4, 0.021f * b, [54, 28, 14, 8], s => Gory(s, _ => 0.30f));
        shop.Sheet("snout plate", "Head", Trunk, H(-0.01f, 0.00f, 0.26f), Geo.Unit(new Vector3(-0.55f, 0, 0) + up * 0.85f), ahead, 0.052f * b * plates, 0.20f * b * plates, 0.010f * b, [32, 16, 0, 0], 0.007f * b);
        Vector3 look_ = Geo.Unit(-X * 0.72f + up * 0.18f + ahead * 0.66f), socket = Clay.Touch(Trunk, H(0, 0.050f, 0.110f), look_, 0.4f * b);
        shop.Lens("lens", "Head", socket + look_ * 0.030f * b, look_, 0.036f * MathF.Sqrt(_eyes) * b, 0.07f * b);
        _landmarks["lens"] = socket;
        Mark(MarkKind.Raw, H(-0.13f, 0.09f, -0.10f), H(-0.11f, 0.07f, 0.16f), 0.13f * b);

        // ---------------- plates, bolted right into it
        void Plate(string name, string bone, Vector3 inside, Vector3 way, Vector3 along, float half, float length, Vector3? coat, float lift = 0)
        {
            (half, length) = (half * b * plates, length * b * plates);
            var s = shop.Sheet(name, bone, Trunk, inside, way, along, half, length, 0.020f * b, [40, 22, 12, 6], 0.017f * b, x => Gory(x with { Coat = coat }, _ => 0.28f), lift * b);
            Mark(MarkKind.Raw, s.World(0, -length * 0.36f, 0), s.World(0, length * 0.36f, 0), half * 1.30f, 0.9f);
        }
        Plate("shoulder plate", "Chest", B(-0.02f, 1.32f, 0.36f), new(-0.85f, 0.55f, 0), Y, 0.190f, 0.36f, ochre);
        for (int i = 2; i >= 0; i--) Plate($"back plate {i + 1}", i == 0 ? "Spine" : "Hips", B(0, 1.10f, -0.21f - i * 0.225f), Y, -Z, 0.215f - i * 0.012f, 0.27f, i == 1 ? null : drab, 0.004f + 0.012f * (2 - i));
        Plate("haunch plate", "Hips", B(-0.05f, 1.08f, -0.68f), new(-1, 0.18f, 0), Y, 0.165f, 0.30f, null, 0.022f);

        // ---------------- hoses
        Vector3 nose = block + Z * 0.16f * g;
        string[] neck = ["Chest", "Neck", "Head"];
        shop.Cable("hose 1", neck, nose + flat * 0.05f * g, Z * 0.20f * b + X * 0.06f, H(0.115f, 0.075f, -0.10f), new Vector3(0.12f, 0.10f, -0.18f) * b, 0.024f * thick * b, black, [52, 28, 12, 0]);
        shop.Cable("hose 2", neck, nose - flat * 0.03f * g, Z * 0.24f * b + X * 0.10f, H(0.145f, 0.000f, -0.09f), new Vector3(0.20f, 0.00f, -0.16f) * b, 0.019f * thick * b, oxide, [48, 26, 0, 0]);
        shop.Cable("hose 3", ["Chest", "Spine", "Hips", "UpperLegL"], block - Z * 0.17f * g - flat * 0.06f * g, new Vector3(0.10f, -0.05f, -0.28f) * b, Vector3.Lerp(hip, knee, 0.60f) + X * 0.165f * t, new Vector3(0.16f, 0.22f, 0.12f) * b, 0.026f * thick * b, black, [52, 28, 12, 0], soft: 20);
        shop.Cable("hose 4", ["Spine", "Chest", "UpperArmR"], pump + new Vector3(-0.045f, -0.085f, 0.055f) * b, new Vector3(-0.16f, -0.10f, 0.05f) * b, Vector3.Lerp(shoulder, elbow, 0.70f) - Z * 0.14f * t - X * 0.10f * t, new Vector3(-0.10f, -0.06f, -0.20f) * b, 0.020f * thick * b, oxide, [48, 26, 0, 0]);
        // One came off and swings. It still has current.
        Vector3 loose = block - flat * 0.135f * g + Z * 0.08f * g;
        Vector3[] hangs = [loose, loose + new Vector3(0.055f, -0.13f, 0.05f), loose + new Vector3(0.065f, -0.29f, 0.05f), loose + new Vector3(0.045f, -0.44f, 0.07f)];
        for (int i = 0; i < 3; i++) _bones.Add($"Loose{i + 1}", i == 0 ? "Chest" : $"Loose{i}", hangs[i], hangs[i + 1]);
        shop.Cable("loose hose", ["Loose1", "Loose2", "Loose3"], q => { float u = q * 3; int i = Math.Min(2, (int)u); u -= i; Vector3 p0 = hangs[Math.Max(0, i - 1)], p1 = hangs[i], p2 = hangs[i + 1], p3 = hangs[Math.Min(3, i + 2)]; return 0.5f * (2 * p1 + (p2 - p0) * u + (2 * p0 - 5 * p1 + 4 * p2 - p3) * u * u + (3 * p1 - p0 - 3 * p2 + p3) * u * u * u); }, 0.018f * thick, black, [60, 28, 10, 0], 9, 3, 0.10f);
    }
}

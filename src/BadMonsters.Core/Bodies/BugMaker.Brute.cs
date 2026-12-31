using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// A living bulldozer, part rhino beetle, part horseshoe crab, part crab: four dome plates over each other, a shovel for a head, and
/// three lanterns upright across its back. In metres of a sculpture 2.6 m tall.
/// </summary>
internal sealed partial class BugMaker
{
    private Battered Battle(string name, Vector3 a, Vector3 b, Vector3 wide, float half, float ridges = 0, float belts = 0, float size = 1.3f, Vector2 soft = default, float moss = 1, Func<Vector3, float>? earth = null) => new()
    {
        Shell = Plated(name, a, b, wide, half).With(ridges: ridges, belts: belts, size: size, soft: soft).Unscratched(),
        Hits = Geo.Clamp01(_recipe["worn"] * 1.15f + _wear), Moss = moss * Geo.Clamp01(_recipe["dirt"] * 1.1f + _mud), Seed = Own(name),
        Earth = earth is null ? null : p => earth(p) * Geo.Clamp01((_recipe["dirt"] + _mud) * 1.7f),
    };

    /// <summary>Pieces broken out of the free edge of a plate, from its left to its right: how much shorter it is there.</summary>
    private static readonly float[][] Chips =
    [
        [0, 0.05f, 0, 0.13f, 0.02f, 0, 0.07f, 0.01f, 0], [0, 0.02f, 0.12f, 0, 0, 0.06f, 0, 0.14f, 0.02f],
        [0.03f, 0, 0.05f, 0.02f, 0.15f, 0.02f, 0, 0.04f, 0], [0, 0.10f, 0, 0.03f, 0.05f, 0, 0.13f, 0, 0.02f],
    ];

    private void Brute()
    {
        const float hip = 0.80f;
        float fat = _fed, b = _body, t = _thick, l = _long, m = _mouth;
        Vector3 B(float x, float y, float z) => new(x * b, hip * l + (y - hip) * b, z * b);
        Rib R(float x, float y, float z, float w, float h) => new(B(x, y, z), w * b, h * b);

        _bones.Add("Body", "Root", B(0, 1.05f, 0.15f), B(0, 1.05f, 1.10f));
        _bones.Add("Abdomen", "Body", B(0, 1.10f, -0.30f), B(0, 1.00f, -1.80f));
        _bones.Add("Head", "Body", B(0, 1.00f, 1.15f), B(0, 0.72f, 2.10f));

        // ---------------- below: a soft, dark body
        Vector3[] hips = [.. ((float[])[0.80f, 0.12f, -0.62f]).Select(z => B(0.92f, hip, z))];
        Hull("breast", Slot.Skin, "Body", [R(0, 0.98f, -0.45f, 0.92f, 0.38f), R(0, 0.95f, 0.25f, 1.02f, 0.44f), R(0, 1.00f, 1.10f, 0.72f, 0.34f)], X, 10, 1, [190, 90, 34, 0],
            Plated("breast", B(0, 0.95f, -0.5f), B(0, 0.95f, 1.2f), X, 1.0f * b).With(belts: 4, size: 1.6f, tender: p => Geo.Smooth(0.30f, 0.75f, MathF.Abs(p.X) / b) * 0.9f), 0.7f, split: true, more: k => { foreach (var h in hips) foreach (var (_, s) in Sides) k.Ball(Geo.Mirror(h, s), 0.27f * t, 0.12f); });
        Hull("abdomen", Slot.Skin, "Abdomen", [R(0, 1.00f, -0.40f, 0.90f, 0.40f), R(0, 0.96f, -1.05f, 0.98f, 0.42f), R(0, 0.98f, -1.72f, 0.60f, 0.30f)], X, 10, 1, [170, 80, 32, 0],
            Plated("abdomen", B(0, 1, -0.3f), B(0, 1, -2.0f), X, 1.0f * b).With(belts: 6, size: 1.8f, tender: p => Geo.Smooth(0.45f, 0.85f, MathF.Abs(p.X) / b) * 0.8f), 0.7f, split: true);

        // ---------------- four domes, each over the next one, broken at the rim
        (float Z, float Half, float Top, float Rim, float Deep, float Tilt)[] domes = [(0.94f, 1.40f, 1.72f, 1.00f, 0.54f, 0.50f), (0.27f, 1.44f, 1.88f, 0.98f, 0.62f, 0.32f), (-0.66f, 1.46f, 1.82f, 0.98f, 0.62f, 0.14f), (-1.48f, 1.14f, 1.50f, 0.88f, 0.58f, -0.10f)];
        // Pushed away from the gap with the lanterns, and what pushes shows in between.
        if (_eaten)
        {
            for (int i = 0; i < 4; i++) domes[i] = domes[i] with { Z = domes[i].Z + new[] { 0.20f, -0.10f, -0.30f, -0.50f }[i] * fat, Top = domes[i].Top + 0.05f * fat, Deep = domes[i].Deep * MathF.Max(0.4f, 1 - 0.27f * fat) };
            // There from the start, only that nobody sees it on one that is lean.
            float grown = Geo.Lerp(0.6f, 1, MathF.Min(1, fat));
            foreach (var (name, bone, from, to) in new[] { ("bulge", "Body", 0, 1), ("rear bulge", "Abdomen", 2, 3) })
            {
                // Lower than the domes, except where it is free to rise. It grows up, not down: with a belly on the ground it could not lie down.
                Rib Under(int i, float along, float rise) { var d = domes[i]; return R(0, 1.22f, d.Z + along * d.Deep, d.Half * (0.80f + 0.06f * rise) * grown, (d.Top - 1.22f - 0.17f + 0.09f * rise) * grown); }
                Hull(name, Slot.Skin, bone, bone == "Body" ? [Under(0, 0.1f, -0.8f), Under(0, -0.7f, 0), R(0, 1.22f, (domes[0].Z - domes[0].Deep + domes[1].Z + domes[1].Deep) / 2, 1.20f * grown, 0.60f * grown), Under(1, 0.4f, 0), Under(1, -0.9f, 0.6f), Under(1, -1.35f, 0)] : [Under(2, 1.30f, 0), Under(2, 0.9f, 0.6f), Under(2, -0.4f, 0), R(0, 1.20f, (domes[2].Z - domes[2].Deep + domes[3].Z + domes[3].Deep) / 2, 1.14f * grown, 0.50f * grown), Under(3, 0.2f, 0), R(0, 1.00f, domes[3].Z - domes[3].Deep - 0.02f, 0.62f * grown, 0.26f * grown)],
                    X, 12, 0, [170, 80, 30, 0], Stretched(name, Plated(name, B(0, 1.2f, domes[from].Z + 0.5f), B(0, 1.2f, domes[to].Z - 0.6f), X, 1.2f * b).With(belts: 5, size: 1.6f, tender: _ => 0.8f), B(0, 1.5f, domes[from].Z + 0.7f), B(0, 1.5f, domes[to].Z - 0.7f), 0.85f * b, p => Geo.Smooth(1.00f, 1.20f, (p.Y - hip * l) / b + hip)), 0.8f, split: true);
            }
        }
        var plates = new Func<Vector3, float>[4];
        for (int i = 0; i < 4; i++)
        {
            var (z, half, top, rim, deep, tilt) = domes[i];
            string name = "Plate" + (i + 1);
            Vector3 wide = Geo.Unit(new(0, -tilt, 1));
            _bones.Add(name, i < 2 ? "Body" : "Abdomen", B(0, top - 0.25f, z + deep * 0.6f), B(0, top - 0.10f, z - deep));
            Rib[] arch = [.. Enumerable.Range(0, 9).Select(k =>
            {
                float a = (1 - k / 4f) * 1.42f, side = MathF.Sin(a) / MathF.Sin(1.42f), up = MathF.Pow(MathF.Cos(a), 0.80f), chip = Chips[i][k];
                float reach = deep * Geo.Lerp(0.55f, 1, MathF.Pow(MathF.Cos(a), 0.45f));
                // Broken from behind: its front edge stays where it is.
                return R(side * half, rim + (top - rim) * up, z + chip * 0.5f, reach - chip * 0.5f, 0.150f - 0.035f * MathF.Abs(side));
            })];
            Vector3 front = B(0, top, z + deep), back = B(0, top, z - deep);
            plates[i] = Hull("plate " + (i + 1), Slot.Chitin, name, arch, wide, 8, 1, [400, 176, 74, 0], Battle("plate " + (i + 1), front, back, X, half * b, belts: 0.98f, size: 1.1f), 1.05f, split: true, more: k =>
            {
                // Low humps that run back, one in the middle and one on each shoulder.
                foreach (float x in (float[])[-0.52f, 0, 0.52f])
                {
                    float a = MathF.Asin(x * MathF.Sin(1.42f)), y = rim + (top - rim) * MathF.Pow(MathF.Cos(a), 0.80f);
                    k.Tube(B(x * half, y + 0.06f - tilt * deep * 0.45f, z + deep * 0.45f), B(x * half, y + 0.11f + tilt * deep * 0.62f, z - deep * 0.62f), 0.13f * b, 0.17f * b, 0.08f * b, 0.13f * b);
                }
            }).Skin;
            _landmarks["plate " + (i + 1)] = B(half * 0.5f, top, z);
        }

        // ---------------- head: a blunt blade, wide as the body, on a thick neck
        var skull = Hull("skull", Slot.Chitin, "Head", [R(0, 1.02f, 1.05f, 0.62f, 0.30f), R(0, 0.98f, 1.42f, 0.74f, 0.29f), R(0, 0.86f, 1.80f, 0.66f, 0.19f)], X, 12, 1, [230, 104, 40, 0],
            Battle("skull", B(0, 1, 1.0f), B(0, 0.85f, 1.9f), X, 0.75f * b, soft: new(0.12f, 0), moss: 0.7f), 1.2f, split: true, more: k =>
            {
                foreach (var (_, s) in Sides) k.Tube(B(s * 0.62f, 1.10f, 1.36f), B(s * 0.70f, 1.00f, 1.66f), 0.15f * b, 0.17f * b, 0.11f * b, 0.08f * b);
                k.Tube(B(0, 1.24f, 1.15f), B(0, 0.98f, 1.85f), 0.09f * b, 0.12f * b, 0.07f * b, 0.12f * b);
            });
        // From its left to its right: how far ahead its edge is, and where it is broken.
        float[] edge = [-0.26f, -0.08f, 0.00f, -0.11f, 0.05f, 0.04f, -0.05f, 0.04f, -0.13f, -0.03f, -0.28f];
        var slope = Geo.Unit(new Vector3(0, -0.42f, 1));
        Hull("shovel", Slot.Claws, "Head", [.. edge.Select((e, k) =>
        {
            float x = (1 - k / 5f) * 1.42f, side = MathF.Abs(x) / 1.42f, back = 1.42f + 0.05f * side, ahead = back + (0.88f + e) * m;
            return R(x, 0.70f + 0.20f * side * side - (ahead - 2.30f) * 0.2f, (back + ahead) / 2, (ahead - back) / 2 + 0.06f, 0.095f);
        })], slope, 8, 1, [400, 176, 72, 0], Battle("shovel", B(0, 0.85f, 1.55f), B(0, 0.5f, 2.30f), X, 1.42f * b, belts: 0.98f, moss: 0.25f, earth: p => Geo.Smooth(1.75f, 2.30f, p.Z / b) * 0.85f), 1.2f, split: true, more: k =>
        {
            // Ribs that carry the blade.
            foreach (float x in (float[])[-0.95f, -0.34f, 0.34f, 0.95f]) k.Tube(B(x * 0.8f, 0.96f, 1.50f), B(x * 1.04f, 0.68f, 2.10f), 0.10f * b, 0.10f * b, 0.055f * b, 0.05f * b);
        });
        foreach (var (mark, s) in Sides)
        {
            Bead("eye " + mark, "Head", skull.Skin, B(s * 0.55f, 1.02f, 1.62f), new(s * 0.75f, 0.42f, 0.75f), 0.062f * _eyes * b, [26, 12, 6, 0]);
            Vector3 jaw = B(s * 0.42f, 0.60f, 1.62f), tip = jaw + new Vector3(-s * 0.20f, -0.10f, 0.52f) * b * m;
            _bones.Add("Shear" + mark, "Head", jaw, jaw + new Vector3(s * 0.03f, -0.05f, 0.50f) * b * m);
            _parts.Add(Pieces.Spike("shear " + mark, Slot.Claws, "Shear" + mark, jaw - Z * 0.04f * b, jaw + new Vector3(s * 0.22f, -0.12f, 0.28f) * b * m, tip, 0.11f * b, 4, 6, [60, 28, 10, 0], Plated("shear " + mark, jaw, tip, X, 0.2f * b).With(belts: 4, size: 0.7f), 1.1f, null, 1, Ends(jaw, tip)));
        }

        if (_eaten)
        {
            Scrap("scrap 1", "Plate2", plates[1], B(0.55f, 1.55f, 0.36f), new(0.45f, 1, 0), new(0.4f, 0, -1), 0.30f * b, 0.55f * b, 0.040f * b, 0);
            Scrap("scrap 2", "Plate1", plates[0], B(-0.40f, 1.40f, 1.05f), new(-0.3f, 1, 0.3f), new(-0.5f, 0, -1), 0.24f * b, 0.44f * b, 0.036f * b, 1);
            Scrap("scrap 3", "Plate3", plates[2], B(-0.62f, 1.45f, -0.90f), new(-0.5f, 1, 0), new(0.2f, 0, -1), 0.26f * b, 0.46f * b, 0.036f * b, 2);
            Silken("silk 1", "Plate3", plates[2], B(0.80f, 1.40f, -0.70f), new(0.7f, 1, 0), B(-0.30f, 1.50f, -1.05f), new(-0.2f, 1, 0), -0.10f * b, 0.018f * b);
            Silken("silk 2", "Plate2", plates[1], B(1.15f, 1.05f, 0.30f), new(1, 0.1f, 0), B(1.52f, 0.84f, 0.36f), default, 0.02f * b, 0.018f * b);
            Silken("silk 3", "Plate4", plates[3], B(-0.90f, 1.0f, -1.95f), new(-1, 0.1f, 0), B(-1.22f, 0.80f, -2.00f), default, 0.02f * b, 0.016f * b);
        }

        if (_armoured) BruteArmour(plates, skull.Skin, domes, B);

        // ---------------- three lanterns, upright in the gap between the second and the third plate
        foreach (var (mark, x, root, tall, lean) in new[] { ("", 0f, 1.74f, 1f, 0f), ("L", 0.70f, 1.58f, 0.88f, 0.18f), ("R", -0.70f, 1.58f, 0.88f, -0.18f) })
        {
            Vector3 foot = B(x, root + 0.04f * fat, -0.20f - 0.19f * fat), up = Geo.Unit(new(lean, 1, -0.06f));
            float half = 0.375f * b * _lamp * tall, round = 0.170f * b * MathF.Sqrt(_lamp);
            var middle = foot + up * (0.09f * b + half);
            string bone = "Lamp" + mark;
            _bones.Add(bone, "Body", foot, middle + up * half);
            Hull("collar " + bone, Slot.Chitin, bone, [new(foot - up * 0.10f * b, 0.15f * b, 0.15f * b), new(foot + up * 0.06f * b, 0.165f * b, 0.165f * b), new(foot + up * 0.13f * b, 0.125f * b, 0.125f * b)], X, 8, 0, [44, 22, 0, 0], Plated("collar " + bone, foot - up * 0.1f * b, foot + up * 0.15f * b, X, 0.16f * b).With(ridges: 6, size: 0.8f), 1, open: true);
            var light = new Lantern { Middle = middle, Axis = -up * half * 1.12f, Radius = round, Light = _look.Light, Hot = _look.Hot, Joint = _look.Joint, Glow = _recipe["glow"], Pink = Heart, Seed = Own(bone) };
            Hull("lantern " + bone, Slot.Skin, bone, [new(middle - up * half * 0.86f, round * 0.70f, round * 0.70f), new(middle - up * half * 0.25f, round, round), new(middle + up * half * 0.35f, round * 0.92f, round * 0.92f), new(middle + up * half * 0.84f, round * 0.45f, round * 0.45f)], X, 8, 0, [110, 52, 26, 0], light, 1.2f, split: true);
            Far("lantern " + bone, [bone], [new(middle - up * half, round, round), new(middle + up * half * 0.4f, round * 1.05f, round * 1.05f), new(middle + up * half * 1.05f, round * 0.2f, round * 0.2f)], X, 4, 14, light);
            _landmarks["lantern " + bone] = middle + X * round;
            if (x == 0) _top = middle.Y + half * 0.84f + round * 0.45f * 0.72f;
        }

        // ---------------- six pillars that end in blunt points
        (string Name, float Knee, float KneeZ, float Foot, float FootZ)[] rows = [("F", 0.70f, 0.42f, 0.88f, 0.74f), ("M", 0.86f, 0.02f, 1.10f, 0.00f), ("B", 0.72f, -0.44f, 0.90f, -0.88f)];
        float f = MathF.Sqrt(t);
        foreach (var (mark, s) in Sides)
            for (int i = 0; i < 3; i++)
            {
                var (row, kneeX, kneeZ, footX, footZ) = rows[i];
                t = Leg(i);
                Vector3 joint = Geo.Mirror(hips[i], s), out_ = Geo.Unit(new(s * footX, 0, footZ)), knee = joint + new Vector3(s * kneeX, 0.86f, kneeZ) * l, ankle = new Vector3(joint.X, 0, joint.Z) + new Vector3(s * footX, 0, footZ) * l + Y * 0.36f * f, toe = ankle with { Y = 0 } + out_ * 0.05f * f;
                string leg = row + mark;
                _bones.Add("Upper" + leg, "Body", joint, knee);
                _bones.Add("Lower" + leg, "Upper" + leg, knee, ankle);
                _bones.Add("Foot" + leg, "Lower" + leg, ankle, toe);
                Vector3 across = Geo.Unit(Vector3.Cross(knee - joint, ankle - knee)), up = Geo.Unit(Vector3.Cross(across, knee - joint)), shin = Geo.Unit(ankle - knee), outer = Geo.Unit(Vector3.Cross(across, shin));
                if (up.Y < 0) up = -up;
                if (Vector3.Dot(outer, out_) < 0) outer = -outer;
                var thigh = Hull("thigh " + leg, Slot.Chitin, "Upper" + leg, [new(joint, 0.200f * t, 0.240f * t), new(Vector3.Lerp(joint, knee, 0.45f) + up * 0.04f * t, 0.250f * t, 0.340f * t), new(Vector3.Lerp(joint, knee, 0.96f), 0.200f * t, 0.240f * t)], across, 8, 1, [104, 48, 20, 0],
                    Battle("thigh " + leg, joint, knee, across, 0.18f * t, size: 0.55f, soft: new(0.14f, 0.07f), moss: 0.6f), 0.9f, stiff: true);
                if (_armoured) Scale("thigh scale " + leg, "Upper" + leg, thigh.Skin, Vector3.Lerp(joint, knee, 0.56f), up, Geo.Unit(knee - joint), 0.31f * t, 0.72f * l, 0.060f * t);
                Hull("shin " + leg, Slot.Chitin, "Lower" + leg, [new(knee, 0.180f * t, 0.215f * t), new(Vector3.Lerp(knee, ankle, 0.28f) + outer * 0.04f * t, 0.255f * t, 0.315f * t), new(Vector3.Lerp(knee, ankle, 0.74f), 0.215f * t, 0.245f * t), new(ankle, 0.240f * t, 0.260f * t)], across, 8, 0, [92, 42, 20, 0],
                    Battle("shin " + leg, knee, ankle, across, 0.18f * t, size: 0.55f, soft: new(0.10f, 0), moss: 0.3f, earth: p => Geo.Smooth(1.05f, 0.35f, p.Y / l)), 0.9f, stiff: true);
                // One blunt point: a stake driven into the ground at every step.
                Hull("hoof " + leg, Slot.Claws, "Foot" + leg, [new(ankle + Y * 0.02f * f, 0.200f * f, 0.200f * f), new(ankle with { Y = 0.17f * f } + out_ * 0.03f * f, 0.165f * f, 0.165f * f), new(toe with { Y = 0.087f * f }, 0.075f * f, 0.075f * f)], X, 7 + 1, 0, [44, 22, 12, 0], Plated("hoof " + leg, ankle, toe, X, 0.13f * f).With(ridges: 5, size: 0.7f), 0.8f, open: true);
                Vector3 spur = Vector3.Lerp(knee, ankle, 0.06f) + outer * 0.17f * t;
                Thorn("spur " + leg, Slot.Horn, "Lower" + leg, spur, spur + outer * 0.10f * t * _spikes - shin * 0.06f, spur + (outer * 0.12f * t - shin * 0.22f) * _spikes, 0.11f * t, 2, 5, [18, 10, 0, 0], 0.8f);
                Far("leg " + leg, ["Upper" + leg, "Lower" + leg], [new(joint, 0.30f * t, 0.36f * t), new(knee, 0.30f * t, 0.36f * t), new(toe, 0.15f * f, 0.15f * f)], across, 4, 14, Plated("far leg", joint, knee, across, 0.2f * t).With(size: 0.9f), bent: true);
                if (i == 1) _landmarks["knee " + mark] = knee;
            }

        // ---------------- all of it again, for when it is a few pixels high
        Far("back", ["Body", "Abdomen"], [R(0, 1.10f, 1.40f, 0.70f, 0.20f), R(0, 1.20f, 0.95f, 1.12f, 0.44f), R(0, 1.28f, 0.30f, 1.42f, 0.70f), R(0, 1.25f, -0.65f - 0.14f * fat, 1.42f, 0.68f), R(0, 1.12f, -1.45f - 0.40f * fat, 1.06f, 0.50f), R(0, 0.98f, -1.98f - 0.42f * fat, 0.40f, 0.16f)], X, 8, 90,
            Stretched("far back", FarBack(Plated("far back", B(0, 1.2f, 1.4f), B(0, 1.2f, -2.0f), X, 1.4f * b).With(belts: 4, size: 2)), B(0, 1.5f, 1.2f), B(0, 1.5f, -2.4f), 1.0f * b, p => (p.Y - hip * l) / b + hip < 1.1f ? 0 : new[] { 0.68f, -0.40f, -1.46f }.Max(z => Geo.Smooth(0.17f, 0.10f, MathF.Abs(p.Z / b - z)))), bent: true);
        Far("head", ["Head"], [R(0, 1.00f, 1.10f, 0.62f, 0.30f), R(0, 0.90f, 1.58f, 0.90f, 0.24f), R(0, 0.72f, 2.00f, 1.36f, 0.14f), R(0, 0.62f, 2.28f, 1.20f, 0.05f)], X, 6, 34, Plated("far head", B(0, 1, 1), B(0, 0.6f, 2.2f), X, 1.1f * b).With(size: 1.4f), bent: true);
        (_landmarks["nose"], _landmarks["back"]) = (B(0, 0.70f, 2.10f), B(0, 2.0f, 0.4f));
    }
}

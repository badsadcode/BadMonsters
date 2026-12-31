using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The mother of the hive, 9 m long: in front a brute with a crown, behind it a belly full of eggs that she can only drag. Six small
/// arms stand between the plates of her back and look after three cocoons. In metres of a sculpture 4.6 m tall.
/// </summary>
internal sealed partial class BugMaker
{
    /// <summary>The line of her belly along the ground: how far back, and how thick it is there.</summary>
    private static readonly (float Z, float Round)[] Belly = [(-0.95f, 0.98f), (-2.15f, 1.40f), (-3.45f, 1.38f), (-4.70f, 1.00f), (-5.75f, 0.46f)];

    private void Broodmother()
    {
        const float hip = 1.50f;
        float b = _body, t = _thick, l = _long, m = _mouth;
        _mudline = 1.1f;
        Vector3 B(float x, float y, float z) => new(x * b, hip * l + (y - hip) * b, z * b);
        Rib R(float x, float y, float z, float w, float h) => new(B(x, y, z), w * b, h * b);
        // Her belly lies on the ground however long her legs are, and only its front end goes up to her body.
        Vector3 G(float x, float y, float z) => Vector3.Lerp(B(x, y, z), new(x * b, y * b, z * b), Geo.Smooth(-0.9f, -2.1f, z));
        _bones.Add("Body", "Root", B(0, 1.90f, -0.20f), B(0, 1.90f, 1.70f));
        _bones.Add("Head", "Body", B(0, 1.85f, 1.75f), B(0, 1.45f, 2.95f));

        // ---------------- front: soft below, three domes above
        Vector3[] hips = [.. ((float[])[1.30f, 0.35f, -0.55f]).Select(z => B(1.20f, hip, z))];
        Hull("breast", Slot.Skin, "Body", [R(0, 1.80f, -1.00f, 1.02f, 0.66f), R(0, 1.72f, 0.05f, 1.30f, 0.72f), R(0, 1.78f, 1.10f, 1.18f, 0.64f), R(0, 1.86f, 1.85f, 0.72f, 0.46f)], X, 12, 1, [220, 96, 34, 0],
            Plated("breast", B(0, 1.75f, -1.1f), B(0, 1.75f, 1.9f), X, 1.3f * b).With(belts: 6, size: 2.2f, tender: p => Geo.Smooth(0.5f, 1.0f, MathF.Abs(p.X) / b) * 0.9f), 0.6f, split: true, more: k => { foreach (var h in hips) foreach (var (_, s) in Sides) k.Ball(Geo.Mirror(h, s), 0.36f * t, 0.16f); });
        (float Z, float Half, float Top, float Rim, float Deep, float Tilt)[] domes = [(1.42f, 1.50f, 2.86f, 1.75f, 0.68f, 0.46f), (0.52f, 1.74f, 3.20f, 1.68f, 0.76f, 0.20f), (-0.52f, 1.72f, 3.16f, 1.66f, 0.78f, -0.02f)];
        var plates = new Func<Vector3, float>[3];
        for (int i = 0; i < 3; i++)
        {
            var (z, half, top, rim, deep, tilt) = domes[i];
            plates[i] = Dome("plate " + (i + 1), "Body", R, z, half, top, rim, deep, tilt, 0.165f, [.. Chips[i].Select(c => c * 1.3f)], [330, 140, 54, 0], Battle("plate " + (i + 1), B(0, top, z + deep), B(0, top, z - deep), X, half * b, ridges: 5, belts: 0.98f, size: 1.5f), 0.85f).Skin;
        }

        // ---------------- head: a broad shield with a crown of horns, and jaws that could cut a door
        var skull = Hull("skull", Slot.Chitin, "Head", [R(0, 1.90f, 1.72f, 0.72f, 0.42f), R(0, 1.86f, 2.15f, 0.82f, 0.40f), R(0, 1.62f, 2.62f, 0.60f, 0.27f), R(0, 1.42f, 2.94f, 0.30f, 0.14f)], X, 12, 1, [250, 108, 40, 0],
            Battle("skull", B(0, 1.9f, 1.65f), B(0, 1.4f, 3.05f), X, 0.82f * b, ridges: 5, size: 1.2f, moss: 0.4f), 1.1f, split: true, more: k => { foreach (var (_, s) in Sides) k.Tube(B(s * 0.55f, 2.05f, 1.95f), B(s * 0.50f, 1.78f, 2.62f), 0.20f * b, 0.20f * b, 0.11f * b, 0.10f * b); });
        for (int i = 0; i < 7; i++)
        {
            float a = (i - 3) * 0.44f, x = MathF.Sin(a), y = MathF.Cos(a), far = (1.45f - 0.17f * MathF.Abs(i - 3)) * MathF.Sqrt(_spikes);
            Vector3 root = B(x * 0.66f, 1.86f + y * 0.32f, 2.26f), tip = root + new Vector3(x * 0.85f, y * 0.78f + 0.06f, -0.16f) * far * b;
            Thorn($"crown {i + 1}", Slot.Horn, "Head", root - new Vector3(x, y, 0) * 0.12f * b, root + new Vector3(x * 0.50f, y * 0.30f, 0.16f) * far * b, tip, 0.185f * b, 4, 5, [38, 16, 6, 0], 0.9f, new(y, -x, 0), 0.5f);
        }
        foreach (var (mark, s) in Sides)
        {
            for (int i = 0; i < 3; i++) Bead($"eye {i + 1} {mark}", "Head", skull.Skin, B(s * 0.50f, 1.76f, 2.40f - i * 0.21f), new(s * 0.85f, 0.42f - i * 0.10f, 0.45f - i * 0.2f), (0.085f - i * 0.018f) * _eyes * b, [22, i == 0 ? 10 : 6, i == 0 ? 4 : 0, 0]);
            Vector3 jaw = B(s * 0.34f, 1.40f, 2.62f), tip = jaw + new Vector3(-s * 0.26f, -0.26f, 0.96f) * b * m;
            _bones.Add("Shear" + mark, "Head", jaw, jaw + new Vector3(s * 0.05f, -0.16f, 0.90f) * b * m);
            _parts.Add(Pieces.Spike("shear " + mark, Slot.Claws, "Shear" + mark, jaw - Z * 0.10f * b, jaw + new Vector3(s * 0.46f, -0.12f, 0.46f) * b * m, tip, 0.190f * b, 5, 6, [84, 36, 12, 0], Plated("shear " + mark, jaw, tip, X, 0.3f * b).With(belts: 5, size: 1.0f), 1.0f, null, 1, Ends(jaw, tip)));
            Thorn("shear tooth " + mark, Slot.Claws, "Shear" + mark, jaw + new Vector3(s * 0.20f, -0.12f, 0.45f) * b * m, jaw + new Vector3(s * 0.08f, -0.14f, 0.50f) * b * m, jaw + new Vector3(-s * 0.06f, -0.17f, 0.56f) * b * m, 0.08f * b, 1, 4, [10, 4, 0, 0]);
            Vector3 lip = B(s * 0.13f, 1.33f, 2.84f);
            Thorn("palp " + mark, Slot.Chitin, "Head", lip, lip + new Vector3(s * 0.06f, -0.20f, 0.13f) * b * m, lip + new Vector3(-s * 0.02f, -0.50f, 0.06f) * b * m, 0.065f * b, 3, 4, [16, 6, 0, 0]);
        }

        // ---------------- belly: four parts that bend, and the eggs behind their skin
        Vector3 Middle(int i) => G(0, i == 0 ? 1.72f : Belly[i].Round * 0.90f + 0.17f, Belly[i].Z);
        // The bones lie on the ground that it is dragged over: so it swells upward.
        Vector3 Low(int i) => i == 0 ? Middle(0) : G(0, 0.04f, Belly[i].Z);
        for (int i = 0; i < 4; i++) _bones.Add("Belly" + (i + 1), i == 0 ? "Body" : "Belly" + i, Low(i), Low(i + 1));
        // How high a point is on it, from -1 on the ground to 1 on top.
        float High(Vector3 p)
        {
            int i = 0;
            while (i < 3 && p.Z < Belly[i + 1].Z * b) i++;
            float u = Geo.Clamp01((Belly[i].Z * b - p.Z) / ((Belly[i].Z - Belly[i + 1].Z) * b));
            return (p.Y - Geo.Lerp(Middle(i).Y, Middle(i + 1).Y, u)) / (Geo.Lerp(Belly[i].Round, Belly[i + 1].Round, u) * 0.90f * b);
        }
        Clutch Eggs(string name, int i, int j) => new()
        {
            Egg = 0.46f * b * MathF.Sqrt(_lamp), Skin = Vector3.Lerp(_look.Joint, Tone(0x6B4038), 0.55f), Light = _look.Light, Hot = _look.Hot, A = Middle(i), B = Middle(j), Glow = _recipe["glow"], Dirt = _recipe["dirt"], Seed = Own("clutch"),
            Clear = p => { float h = High(p); return Geo.Smooth(0.92f, 0.60f, h) * Geo.Smooth(-0.95f, -0.62f, h) * Geo.Smooth(-0.95f, -1.35f, p.Z / b) * Geo.Smooth(-6.1f, -5.6f, p.Z / b); },
        };
        string[] bellies = ["Belly1", "Belly2", "Belly3", "Belly4"];
        // One skin over all four bones, so that no gap opens where it bends.
        Rib Round(int i, float u, float k) { float w = Geo.Lerp(Belly[i].Round, Belly[i + 1].Round, u) * k * b; return new(Vector3.Lerp(Middle(i), Middle(i + 1), u), w, w * 0.90f); }
        Hull("belly", Slot.Skin, "Belly1", [Round(0, -0.10f, 0.80f), Round(0, 0.45f, 1.02f), Round(1, 0, 1.01f), Round(1, 0.5f, 1.04f), Round(2, 0, 1), Round(2, 0.5f, 1.04f), Round(3, 0, 1), Round(3, 0.5f, 1.02f), Round(3, 1.02f, 0.62f)], X, 16, 1, [1010, 430, 156, 0],
            Eggs("belly", 1, 4), 0.85f, split: true, bones: bellies);
        for (int i = 0; i < 4; i++)
        {
            Vector3 p = Middle(i), q = Middle(i + 1);
            float r = Belly[i].Round * b, e = Belly[i + 1].Round * b;
            string bone = "Belly" + (i + 1);
            // What is left of the plates she had when she was small. They no longer meet.
            float top = Geo.Lerp(Belly[i].Round, Belly[i + 1].Round, 0.5f);
            Vector3 mid = Vector3.Lerp(p, q, 0.52f);
            float lean = (q.Y + e * 0.9f - p.Y - r * 0.9f) / Vector3.Distance(p, q);
            Rib On(float x, float y, float z, float w, float h) => new(mid + new Vector3(x, y, z) * b, w * b, h * b);
            Dome("belly plate " + (i + 1), bone, On, 0, top * 0.80f, top * 1.085f, top * 0.56f, 0.50f - 0.05f * i, lean, 0.085f, [.. Chips[(i + 1) % 4].Select(c => c * 0.8f)], [150, 64, 26, 0], Battle("belly plate " + (i + 1), mid + Z * 0.5f * b, mid - Z * 0.5f * b, X, top * 0.66f * b, ridges: 3, size: 1.3f), 0.8f, bellies);
        }
        _landmarks["lantern"] = Middle(1) + X * Belly[1].Round * b;
        // Where the eggs come out.
        Vector3 vent = Middle(4), back = Geo.Unit(Middle(4) - Middle(3));
        for (int i = 0; i < 5; i++)
        {
            float a = i * MathF.Tau / 5;
            var off = X * MathF.Sin(a) + Geo.Across(Y, back) * MathF.Cos(a);
            Thorn($"vent {i + 1}", Slot.Chitin, "Belly4", vent + off * 0.20f * b - back * 0.18f * b, vent + off * 0.28f * b + back * 0.14f * b, vent + off * 0.09f * b + back * 0.42f * b, 0.15f * b, 3, 4, [18, 8, 0, 0], 0.8f, Vector3.Cross(off, back), 0.4f);
        }

        // ---------------- three lamps in the gap behind her last dome
        foreach (var (mark, x, y) in new[] { ("", 0f, 2.98f), ("L", 0.80f, 2.70f), ("R", -0.80f, 2.70f) })
        {
            float round = 0.22f * b * _lamp;
            Vector3 way = Geo.Unit(new(x * 0.45f, 1, -0.45f)), root = B(x, y - 0.10f, -1.18f), at = root + way * round * 1.1f;
            _bones.Add("Lamp" + mark, "Body", root, at + way * round);
            Glim("lantern " + mark, "Lamp" + mark, at, way, round, round * 1.5f, [100, 44, 20, 0], 12);
            _landmarks.Remove("lantern " + mark);
        }

        // ---------------- three cocoons, half sunk into the gaps between her plates
        (float X, float Z, float Tall, float Lean)[] pods = [(0.04f, 0.98f, 0.92f, 0.10f), (-0.52f, 0.02f, 0.78f, -0.30f), (0.55f, -0.06f, 0.84f, 0.26f)];
        for (int i = 0; i < 3; i++)
        {
            var (x, z, tall, lean) = pods[i];
            string name = "Cocoon" + (i + 1);
            Vector3 foot = Clay.Touch(plates[z > 0.6f ? 0 : 1], B(x, 2.4f, z), Y, 1.4f * b) - Y * 0.12f * b, up = Geo.Unit(new Vector3(lean, 1, -0.35f)), tip = foot + up * (tall + 0.12f) * b;
            _bones.Add(name, "Body", foot, tip);
            float w = 0.27f * b;
            var silk = new Spun { A = foot, B = tip, Radius = w, Thread = SilkColour, Light = _look.Light, Hot = _look.Hot, Glow = _recipe["glow"], Dirt = _recipe["dirt"] * 0.6f, Seed = Own(name), Bright = p => 0.75f * Geo.Smooth(0.62f, 0.10f, Vector3.Dot(p - foot, up) / (tall * b)) };
            Hull("cocoon " + (i + 1), Slot.Skin, name, [new(foot, w * 0.85f, w * 0.85f), new(Vector3.Lerp(foot, tip, 0.35f), w * 1.08f, w), new(Vector3.Lerp(foot, tip, 0.72f), w * 0.86f, w * 0.82f), new(tip, w * 0.34f, w * 0.34f)], X, 10, 1, [130, 56, 22, 0], silk, 1, split: true);
            Far("cocoon " + (i + 1), [name], [new(foot, w, w), new(Vector3.Lerp(foot, tip, 0.5f), w * 1.05f, w), new(tip, w * 0.3f, w * 0.3f)], X, 4, 10, silk);
            _top = MathF.Max(_top, tip.Y + w * 0.3f);
        }

        // ---------------- six small arms that turn and sort them
        float n = 0.075f * MathF.Sqrt(t) * b;
        foreach (var (mark, s) in Sides)
            for (int i = 0; i < 3; i++)
            {
                float z = new[] { 1.02f, 0.02f, -0.98f }[i], reach = new[] { 0.55f, 0.62f, 0.95f }[i];
                Vector3 root = Clay.Touch(plates[Math.Min(i, 2)], B(s * 1.02f, 2.2f, z), Geo.Unit(new Vector3(s * 0.6f, 1, 0)), 1.6f * b) - Y * 0.08f * b, elbow = root + new Vector3(s * 0.34f, 0.80f, i == 2 ? 0.10f : -0.10f) * b, tip = elbow + new Vector3(-s * reach, 0.02f, new[] { 0.02f, -0.10f, 0.42f }[i]) * b;
                string upper = $"NurseUpper{i + 1}{mark}", lower = $"NurseLower{i + 1}{mark}", name = $"nurse {i + 1} {mark}";
                _bones.Add(upper, "Body", root, elbow);
                _bones.Add(lower, upper, elbow, tip);
                Hull(name, Slot.Chitin, upper, [new(root, n * 1.25f, n * 1.25f), new(Vector3.Lerp(root, elbow, 0.5f), n, n * 1.15f), new(elbow, n * 0.92f, n * 0.92f)], Z, 6, 0, [36, 14, 6, 0], Plated(name, root, elbow, Z, n).With(ridges: 2, size: 0.8f, soft: new(0.12f, 0.10f)), 0.9f, stiff: true);
                Vector3 wrist = Vector3.Lerp(elbow, tip, 0.62f);
                Hull("fore" + name, Slot.Chitin, lower, [new(elbow, n * 0.92f, n * 0.92f), new(Vector3.Lerp(elbow, wrist, 0.4f), n * 0.9f, n), new(wrist, n * 0.58f, n * 0.58f)], Y, 6, 0, [30, 12, 6, 0], Plated("fore" + name, elbow, wrist, Y, n).With(ridges: 2, size: 0.8f, soft: new(0.12f, 0.05f)), 0.9f, stiff: true);
                for (int k = 0; k < 2; k++) { var off = Vector3.Cross(Geo.Unit(tip - elbow), Y) * (k == 0 ? 1 : -1); Thorn($"finger {k + 1} {name}", Slot.Claws, lower, wrist - (tip - wrist) * 0.1f, Vector3.Lerp(wrist, tip, 0.5f) + off * 0.10f * b, tip + off * 0.025f * b - Y * 0.05f * b, n * 0.55f, 2, 4, [10, 4, 0, 0]); }
            }

        // ---------------- six pillars
        (string Row, float Knee, float KneeZ, float Foot, float FootZ)[] rows = [("F", 1.05f, 0.62f, 1.30f, 1.02f), ("M", 1.25f, 0.05f, 1.55f, 0.05f), ("B", 1.05f, -0.55f, 1.35f, -0.95f)];
        foreach (var (mark, s) in Sides)
            for (int i = 0; i < 3; i++)
            {
                var r = rows[i];
                Vector3 joint = Geo.Mirror(hips[i], s), out_ = Geo.Unit(new(s * r.Foot, 0, r.FootZ)), ankle = new(joint.X + s * r.Foot * l, 0.40f * l, joint.Z + r.FootZ * l);
                Stand(r.Row + mark, joint, joint + new Vector3(s * r.Knee, 1.20f, r.KneeZ) * l, ankle, ankle with { Y = -0.01f } + out_ * 0.16f * l, 0.27f * t, 0.225f * t, 1.05f, 3, 1.4f);
            }

        // ---------------- all of it again, for when it is a few pixels high
        Far("front", ["Body"], [R(0, 1.95f, 2.00f, 0.70f, 0.50f), R(0, 2.20f, 1.40f, 1.45f, 0.72f), R(0, 2.30f, 0.45f, 1.72f, 0.95f), R(0, 2.28f, -0.60f, 1.70f, 0.95f), R(0, 1.90f, -1.35f, 0.90f, 0.70f)], X, 8, 58, FarBack(Plated("far front", B(0, 2.4f, 2.0f), B(0, 2.4f, -1.3f), X, 1.7f * b).With(belts: 3, size: 2)), true, bent: true);
        Far("head", ["Head"], [R(0, 2.45f, 1.55f, 1.10f, 0.30f), R(0, 1.95f, 2.10f, 0.90f, 0.42f), R(0, 1.45f, 2.80f, 0.55f, 0.22f), R(0, 1.20f, 3.50f, 0.25f, 0.06f)], X, 6, 28, Plated("far head", B(0, 2, 1.6f), B(0, 1.2f, 3.5f), X, 1.0f * b).With(size: 1.6f));
        Far("belly", ["Belly1", "Belly2", "Belly3", "Belly4"], [.. Enumerable.Range(0, 5).Select(i => new Rib(Middle(i), Belly[i].Round * (i == 4 ? 0.6f : 1.03f) * b, Belly[i].Round * (i == 4 ? 0.6f : 0.94f) * b))], X, 8, 74, Eggs("far belly", 1, 4), true, bent: true);
        (_landmarks["nose"], _landmarks["back"]) = (B(0, 1.45f, 2.95f), B(0, 3.2f, 0.4f));
    }
}

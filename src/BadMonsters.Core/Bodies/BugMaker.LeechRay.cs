using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// A ray that swims through the air. In metres of the finished monster, 5 m from tip to tip. It never stands: the middle of its body is
/// <see cref="Cruises"/> above the ground, with room below for what it carries.
/// </summary>
internal sealed partial class BugMaker
{
    private const float Cruises = 2.2f;

    private void LeechRay()
    {
        const int half = 16;
        float b = _body, t = _thick, l = _long, w = b * MathF.Sqrt(l), span = 2.5f * w;
        _middle = Cruises;
        Vector3 B(float x, float y, float z) => new(x * b, Cruises + y * b, z * b);
        _bones.Add("Body", "Root", B(0, 0, -0.55f), B(0, 0, 0.60f));

        // ---------------- body and wings in one sheet
        static float At((float U, float Z)[] line, float u) { int k = 0; while (k < line.Length - 2 && u > line[k + 1].U) k++; return Geo.Lerp(line[k].Z, line[k + 1].Z, Geo.Smooth(0, 1, Geo.Clamp01((u - line[k].U) / (line[k + 1].U - line[k].U))) * 0.4f + Geo.Clamp01((u - line[k].U) / (line[k + 1].U - line[k].U)) * 0.6f); }
        (float, float)[] front = [(0, 0.86f), (0.06f, 0.90f), (0.13f, 0.96f), (0.24f, 0.80f), (0.42f, 0.60f), (0.62f, 0.30f), (0.80f, -0.10f), (0.93f, -0.48f), (1, -0.80f)];
        (float, float)[] back = [(0, -1.18f), (0.08f, -1.12f), (0.20f, -0.92f), (0.38f, -0.66f), (0.58f, -0.56f), (0.78f, -0.66f), (0.92f, -0.80f), (1, -0.90f)];
        float[] Torn(string mark)
        {
            var random = Rng.For(_recipe.Seed, "ray " + mark);
            int deep = mark == "L" ? 7 : 11;
            return [.. Enumerable.Range(0, half + 1).Select(i => { float u = i / (float)half; return At(back, u) + (u is < 0.1f or > 0.95f ? 0 : (i % 2 == 0 ? -0.05f : 0.045f) + random.Signed() * 0.03f + (i == deep ? 0.17f : 0)); })];
        }
        var sheet = new Mantle { Root = B(0, 0, 0), Span = span, Size = b, Front = [.. Enumerable.Range(0, half + 1).Select(i => At(front, i / (float)half))], Whole = [.. Enumerable.Range(0, half + 1).Select(i => At(back, i / (float)half))], BackLeft = Torn("L"), BackRight = Torn("R") };
        Vector3 On(float x, float v, float side = 0) => side == 0 ? (sheet.At(x, v, 1) + sheet.At(x, v, -1)) / 2 : sheet.At(x, v, side);
        float[] joints = [0.13f, 0.42f, 0.71f, 1];
        foreach (var (mark, s) in Sides) for (int i = 0; i < 3; i++) _bones.Add($"Wing{i + 1}{mark}", i == 0 ? "Body" : $"Wing{i}{mark}", On(s * joints[i], 0.42f), On(s * joints[i + 1], i == 2 ? 0.6f : 0.42f));

        // Two rows of lamps on each side, smaller toward the tips.
        var lamps = new List<(Vector3 At, float Radius, float Across)>();
        foreach (var (_, s) in Sides)
        {
            for (int i = 0; i < 6; i++) { float u = 0.20f + i * 0.125f; lamps.Add((On(s * u, 0.27f, -1), Geo.Lerp(0.078f, 0.036f, i / 5f) * b * _lamp, s * u)); }
            for (int i = 0; i < 5; i++) { float u = 0.255f + i * 0.125f; lamps.Add((On(s * u, 0.62f, -1), Geo.Lerp(0.056f, 0.030f, i / 4f) * b * _lamp, s * u)); }
        }
        string zoned = "mantle";
        _zones[zoned] = ["Body", .. new[] { "L", "R" }.SelectMany(k => new[] { "Wing1" + k, "Wing2" + k, "Wing3" + k })];
        float[] rows = [0, 0.035f, 0.13f, 0.27f, 0.44f, 0.61f, 0.77f, 0.91f, 1];
        foreach (int side in (int[])[1, -1])
        {
            var c = new Cage();
            int zone = c.Zone(zoned), left = c.Chart(side > 0 ? "mantle L" : "under mantle L", side > 0 ? 0.80f : 0.70f), right = c.Chart(side > 0 ? "mantle R" : "under mantle R", side > 0 ? 0.80f : 0.70f);
            int[]? last = null;
            foreach (float v in rows)
            {
                int[] row = [.. Enumerable.Range(-half, 2 * half + 1).Select(i => c.Add(sheet.At(i / (float)half, v, side)))];
                if (last is not null) c.Join(last, row, i => (i < half ? right : left, zone), closed: false);
                last = row;
            }
            _parts.Add(new()
            {
                Name = side > 0 ? "mantle" : "under mantle", Slot = Slot.Chitin, Skin = p => sheet.Side(p, side), Solid = side > 0 ? sheet.Distance : _ => float.MaxValue, Cage = c,
                Finish = new Cloak { Shape = sheet, Above = side > 0, Shell = _look.Shell, Plate = _look.Plate, Soft = _look.Joint, Light = _look.Light, Hot = _look.Hot, Lamps = [.. lamps.Select(q => (q.At, q.Radius))], Glow = _recipe["glow"], Worn = _recipe["worn"], Dirt = _recipe["dirt"] * 0.6f, Seed = Own(side > 0 ? "above" : "below") },
                Budget = side > 0 ? [512, 220, 84, 40] : [512, 200, 74, 34], Finer = 0, Rounds = 0, Relax = 0, SoftWeights = 6,
            });
        }
        // The larger ones stand out from the skin.
        foreach (var (at, radius, across) in lamps)
        {
            float u = MathF.Abs(across);
            if (u > 0.72f) continue;
            string bone = $"Wing{(u < joints[1] ? 1 : u < joints[2] ? 2 : 3)}{(across > 0 ? "L" : "R")}", name = $"lamp {lamps.IndexOf((at, radius, across)) + 1}";
            _parts.Add(Pieces.Eye(name, bone, at, -Y, radius * 0.92f, new Lantern { Middle = at, Axis = Y * radius * 1.6f, Radius = radius * 1.7f, Light = _look.Light, Hot = _look.Hot, Joint = _look.Joint, Glow = _recipe["glow"], Seed = Own(name) }, [16, 8, 0, 0]));
        }
        _landmarks["lantern"] = lamps[0].At;

        // ---------------- plates over its spine, each under the one before it
        for (int i = 5; i >= 0; i--)
        {
            float v = 0.10f + i * 0.135f, wide = new[] { 0.21f, 0.27f, 0.27f, 0.235f, 0.185f, 0.125f }[i];
            Vector3 fore = On(0, v, 1), mid = On(0, v + 0.09f, 1), aft = On(0, v + 0.185f, 1);
            Hull($"plate {i + 1}", Slot.Chitin, "Body", [new(fore - Y * 0.010f * b, wide * 0.80f * b, 0.030f * b), new(mid + Y * 0.012f * b, wide * b, 0.052f * b), new(aft + Y * 0.050f * b, wide * 0.72f * b, 0.030f * b)], X, 8, 1, [72, 30, 12, 0], Plated($"plate {i + 1}", fore, aft, X, wide * b).With(ridges: 5, size: 0.9f), 1, split: true, stiff: true);
            Thorn($"keel {i + 1}", Slot.Horn, "Body", mid + Y * 0.03f * b, mid + new Vector3(0, 0.10f, -0.04f) * b * _spikes, aft + new Vector3(0, 0.05f + 0.10f * _spikes, -0.04f) * b, 0.045f * b, 2, 4, [10, 4, 0, 0], 0.8f, X, 0.5f);
        }

        // ---------------- head: two lobes that steer food in, eyes at the corners, and below the mouth of a leech
        foreach (var (mark, s) in Sides)
        {
            Vector3 root = On(s * 0.115f, 0.03f), bend = root + new Vector3(s * 0.05f, -0.02f, 0.24f) * b * _mouth, tip = root + new Vector3(-s * 0.09f, -0.13f, 0.46f) * b * _mouth;
            _bones.Add("Shear" + mark, "Body", root, tip);
            Thorn("lobe " + mark, Slot.Chitin, "Shear" + mark, root - Z * 0.08f * b, bend, tip, 0.090f * b, 4, 6, [44, 20, 8, 0], 1, new(1, s * 0.4f, 0), 0.40f);
            for (int i = 0; i < 2; i++) Bead($"eye {i + 1} {mark}", "Body", p => sheet.Side(p, 1), On(s * (0.125f + i * 0.022f), 0.11f + i * 0.05f, 1) - Y * 0.05f * b, new(s * 0.5f, 1, 0.3f), (0.032f - i * 0.009f) * _eyes * b, [14, 6, 0, 0]);
        }
        Vector3 mouth = B(0, -0.17f, 0.50f);
        Rib M(float down, float r) => new(mouth - Y * down * b, r * b * _mouth, r * b * _mouth);
        Pipe("sucker", Slot.Skin, "Body", [M(-0.08f, 0.170f), M(0.01f, 0.185f), M(0.07f, 0.165f)], [M(0.07f, 0.128f), M(0.01f, 0.105f), M(-0.05f, 0.050f)], X, 12, [110, 46, 16, 0],
            _ => new Lantern { Middle = mouth + Y * 0.02f * b, Axis = Y * 0.17f * b, Radius = 0.12f * b * _mouth, Light = _look.Light * 0.8f, Hot = _look.Light, Joint = _look.Joint, Glow = _recipe["glow"] * 0.6f, Pink = 0.8f, Seed = Own("sucker") });
        for (int i = 0; i < 9; i++)
        {
            float a = i * MathF.Tau / 9;
            Vector3 way = new(MathF.Sin(a), 0, MathF.Cos(a)), at = mouth - Y * 0.055f * b + way * 0.135f * b * _mouth;
            Thorn($"tooth {i + 1}", Slot.Claws, "Body", at + Y * 0.01f * b, at - way * 0.02f * b - Y * 0.035f * b, at - way * 0.065f * b * _mouth - Y * 0.055f * b, 0.018f * b, 1, 4, [6, 0, 0, 0], 0.7f);
        }

        // ---------------- six clasps, folded under the belly
        (string Row, float Z, float KneeZ, float FootZ)[] clasps = [("F", 0.22f, 0.10f, 0.02f), ("M", -0.08f, -0.02f, -0.04f), ("B", -0.38f, -0.14f, -0.10f)];
        foreach (var (mark, s) in Sides)
            foreach (var (row, z, kneeZ, footZ) in clasps)
            {
                Vector3 joint = B(s * 0.20f, -0.12f, z), knee = joint + new Vector3(s * 0.30f, -0.15f, kneeZ) * l, toe = joint + new Vector3(s * 0.05f, -0.44f, footZ) * l;
                string leg = row + mark;
                _bones.Add("Upper" + leg, "Body", joint, knee);
                _bones.Add("Lower" + leg, "Upper" + leg, knee, toe);
                float k = 0.044f * t;
                Hull("thigh " + leg, Slot.Chitin, "Upper" + leg, [new(joint, k * 0.9f, k), new(Vector3.Lerp(joint, knee, 0.5f), k, k * 1.25f), new(knee, k * 0.75f, k * 0.85f)], Z, 6, 0, [34, 14, 6, 0], Plated("thigh " + leg, joint, knee, Z, k).With(ridges: 2, size: 0.5f, soft: new(0.14f, 0.08f)), 0.9f, stiff: true);
                Thorn("hook " + leg, Slot.Claws, "Lower" + leg, knee, Vector3.Lerp(knee, toe, 0.5f) + X * s * 0.09f * l, toe, k * 0.85f, 4, 4, [24, 10, 6, 0]);
            }

        // ---------------- tail
        Vector3[] path = [.. Enumerable.Range(0, 5).Select(i => B(0, new[] { 0.02f, 0.05f, 0.04f, 0.01f, -0.03f }[i], -1.02f - i * 0.40f * MathF.Sqrt(l)))];
        for (int i = 0; i < 4; i++) _bones.Add("Tail" + (i + 1), i == 0 ? "Body" : "Tail" + i, path[i], path[i + 1]);
        Hull("tail", Slot.Chitin, "Tail1", [new(path[0], 0.090f * b, 0.075f * b), new(path[1], 0.052f * b, 0.050f * b), new(path[2], 0.038f * b, 0.036f * b), new(path[4], 0.012f * b, 0.012f * b)], X, 8, 2, [150, 62, 22, 0], Plated("tail", path[0], path[4], X, 0.05f * b).With(belts: 15, size: 0.6f), 1, split: true, bones: ["Tail1", "Tail2", "Tail3", "Tail4"]);
        Vector3 end = Vector3.Lerp(path[2], path[3], 0.6f);
        Thorn("sting", Slot.Claws, "Tail3", end, end + new Vector3(0, 0.12f, -0.08f) * b * _spikes, end + new Vector3(0, 0.15f, -0.34f) * b * _spikes, 0.036f * b, 3, 4, [20, 10, 4, 0]);
        foreach (var (mark, s) in Sides) Thorn("fluke " + mark, Slot.Chitin, "Tail4", path[4] + Z * 0.06f * b, path[4] + new Vector3(s * 0.14f, 0, -0.10f) * b, path[4] + new Vector3(s * 0.20f, 0.01f, -0.36f) * b, 0.075f * b, 3, 4, [18, 8, 4, 0], 0.9f, X, 0.25f);

        Far("back", ["Body"], [new(On(0, 0.10f, 1) - Y * 0.10f * b, 0.20f * b, 0.12f * b), new(On(0, 0.35f, 1) - Y * 0.08f * b, 0.28f * b, 0.15f * b), new(On(0, 0.92f, 1) - Y * 0.03f * b, 0.12f * b, 0.07f * b)], X, 4, 16, Plated("far back", On(0, 0.1f), On(0, 0.9f), X, 0.27f * b).With(belts: 6), true);
        Far("tail", ["Tail1", "Tail2", "Tail3", "Tail4"], [new(path[0], 0.08f * b, 0.07f * b), new(path[2], 0.045f * b, 0.045f * b), new(path[4] - Z * 0.25f * b, 0.02f * b, 0.02f * b)], X, 3, 12, Plated("far tail", path[0], path[4], X, 0.05f * b), bent: true);
        foreach (var (mark, s) in Sides) Far("clasps " + mark, ["Body"], [new(B(s * 0.24f, -0.20f, 0.30f), 0.06f, 0.05f), new(B(s * 0.36f, -0.36f, -0.06f), 0.05f, 0.09f), new(B(s * 0.24f, -0.24f, -0.50f), 0.05f, 0.05f)], X, 3, 8, Plated("far clasps", B(0, 0, 0.3f), B(0, 0, -0.5f), X, 0.05f));
        _top = 0.95f;
        (_landmarks["nose"], _landmarks["back"]) = (On(0, 0), On(0, 0.4f, 1));
    }
}

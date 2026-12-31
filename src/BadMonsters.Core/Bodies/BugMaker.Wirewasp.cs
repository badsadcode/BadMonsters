using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The wirewasp: black and gold, a waist like a wire, six long legs that end in black needles, a face of fangs and a sting on a hind
/// body that hangs behind it. Not one of the hive: it has no lamp, only an ember in its eyes. Sculpted about twice as large as it is,
/// and as it stands, with its wings laid back and up. How they lie then is in <see cref="ForeRest"/> and <see cref="HindRest"/>, and
/// undoing exactly that spreads them flat to both sides, ready to beat.
/// </summary>
internal sealed partial class BugMaker
{
    /// <summary>Of the wirewasp: shell, plates, joints; the fire is that in its eyes, and its armour is the gold.</summary>
    private static readonly Look Vespine = new(Geo.Rgb(0x2B2420), Geo.Rgb(0x6A5636), Geo.Rgb(0x2C1D14), Geo.Rgb(0xE0451A), Geo.Rgb(0xFF9A3C), Geo.Rgb(0xB87722));

    /// <summary>How the wings lie at rest, counted from straight out: swept back, tipped up behind, raised at the side.</summary>
    internal static readonly (float Back, float Up, float Raised) ForeRest = (1.12f, 0.36f, 0.52f), HindRest = (1.24f, 0.08f, 0.26f);

    private void Wirewasp()
    {
        const float hip = 0.86f;
        float b = _body, t = _thick, l = _long, m = _mouth, k = MathF.Sqrt(_spikes);
        _mudline = 0.34f;
        Vector3 B(float x, float y, float z) => new(x * b, hip * l + (y - hip) * b, z * b);
        Rib R(float x, float y, float z, float w, float h) => new(B(x, y, z), w * b, h * b);
        Vector3 black = Tone(0x17110E), honey = _look.Armour * 0.92f;

        Carapace Gilt(string name, Vector3 a, Vector3 c, Vector3 wide, float half) { var p = Plated(name + "!", a, c, wide, half); return new() { A = p.A, B = p.B, Wide = p.Wide, Half = p.Half, Shell = _look.Armour, Plate = Vector3.Lerp(_look.Armour, new(0.86f, 0.66f, 0.32f), 0.45f), Joint = p.Joint, Light = p.Light, Hot = p.Hot, Worn = p.Worn * 0.7f, Dirt = p.Dirt, Mud = p.Mud, Seed = p.Seed }; }
        // The same features in black and in gold.
        Gilded Coat(string name, Vector3 a, Vector3 c, Vector3 wide, float half, Func<Vector3, float> gold, float ridges = 0, float belts = 0, float size = 0.6f, Vector2 soft = default, Func<Vector3, float>? comb = null) => new()
        {
            Dark = Plated(name, a, c, wide, half).With(ridges, belts, size, soft), Gold = Gilt(name, a, c, wide, half).With(ridges, belts, size, soft), Where = gold, Comb = comb, Seed = Own(name) + 40,
        };

        _bones.Add("Body", "Root", B(0, 1.00f, 0.02f), B(0, 1.02f, 0.34f));
        _bones.Add("Head", "Body", B(0, 1.035f, 0.335f), B(0, 0.86f, 0.60f));

        // ---------------- middle: a narrow barrel, with a plate on its back and one over the root of each wing
        Vector3 front = B(0, 1.02f, 0.34f), rear = B(0, 0.95f, -0.26f);
        float Low(Vector3 p) => (p.Y - B(0, 1.0f, 0).Y) / b;
        var trunk = Hull("trunk", Slot.Skin, "Body", [R(0, 1.015f, 0.31f, 0.085f, 0.090f), R(0, 1.020f, 0.18f, 0.135f, 0.145f), R(0, 1.005f, 0.02f, 0.150f, 0.155f), R(0, 0.975f, -0.13f, 0.112f, 0.115f), R(0, 0.955f, -0.23f, 0.050f, 0.050f)], X, 10, 1, [170, 70, 32, 0],
            Coat("trunk", front, rear, X, 0.15f * b, p => 0.15f + 0.45f * Geo.Smooth(0.03f, 0.09f, MathF.Abs(p.X) / b) * Geo.Smooth(0.08f, -0.02f, MathF.Abs(Low(p) - 0.01f)), belts: 5, size: 0.9f, comb: p => Geo.Smooth(-0.03f, -0.07f, Low(p)) * Geo.Smooth(-0.16f, -0.08f, p.Z / b)), 1, split: true);
        var scute = Hull("scute", Slot.Chitin, "Body", [R(0, 1.115f, 0.27f, 0.075f, 0.030f), R(0, 1.160f, 0.14f, 0.118f, 0.040f), R(0, 1.145f, -0.02f, 0.112f, 0.040f), R(0, 1.080f, -0.16f, 0.050f, 0.028f)], X, 10, 1, [116, 48, 16, 0],
            Coat("scute", B(0, 1.12f, 0.30f), B(0, 1.07f, -0.20f), X, 0.12f * b, p => 0.95f - 0.75f * Geo.Smooth(0.030f, 0.012f, MathF.Abs(MathF.Abs(p.X) / b - 0.050f)) - 0.7f * Geo.Smooth(0.03f, -0.04f, p.Z / b), ridges: 5, size: 0.8f), 1.15f, split: true);
        _landmarks["back"] = Clay.Touch(scute.Skin, B(0, 1.1f, 0.10f), Y, 0.4f * b);

        // ---------------- head: a long mask that hangs down, mostly eyes and fangs
        Vector3 crown = B(0, 1.085f, 0.42f), lip = B(0, 0.855f, 0.60f), face = Geo.Unit(lip - crown), brow = Geo.Unit(Vector3.Cross(face, X));
        if (brow.Z < 0) brow = -brow;
        Hull("neck", Slot.Skin, "Head", [R(0, 1.020f, 0.27f, 0.055f, 0.060f), R(0, 1.025f, 0.41f, 0.060f, 0.065f)], X, 6, 1, [28, 12, 8, 0], Plated("neck", B(0, 1.02f, 0.24f), B(0, 1.03f, 0.44f), X, 0.06f * b).With(size: 0.4f, tender: _ => 1), 0.8f);
        var head = Hull("head", Slot.Chitin, "Head", [new(crown, 0.076f * b, 0.062f * b), new(Vector3.Lerp(crown, lip, 0.30f), 0.112f * b, 0.092f * b), new(Vector3.Lerp(crown, lip, 0.66f), 0.088f * b, 0.080f * b), new(lip, 0.050f * b, 0.050f * b)], X, 10, 1, [150, 60, 20, 0],
            Coat("head", crown - face * 0.06f * b, lip + face * 0.05f * b, X, 0.11f * b, p => { float along = Geo.Along(p, crown, lip), side = MathF.Abs(p.X) / b; return 0.95f - 0.85f * Geo.Smooth(0.30f, 0.14f, along + side * 1.2f) - 0.65f * Geo.Smooth(0.018f, 0.007f, side) - 0.5f * Geo.Smooth(0.82f, 1, along); }, ridges: 4, size: 0.6f), 1.4f, split: true,
            more: c => c.Tube(Vector3.Lerp(crown, lip, 0.25f) + brow * 0.080f * b, Vector3.Lerp(crown, lip, 0.95f) + brow * 0.045f * b, 0.030f * b, 0.034f * b, 0.020f * b, 0.03f * b));
        foreach (var (mark, s) in Sides)
        {
            Vector3 side = X * s, top = Vector3.Lerp(crown, lip, 0.10f) + side * 0.082f * b + brow * 0.018f * b, low = Vector3.Lerp(crown, lip, 0.66f) + side * 0.082f * b + brow * 0.012f * b, middle = (top + low) / 2 + side * 0.012f * b;
            float e = 0.047f * _eyes * b;
            Hull("eye " + mark, Slot.Eyes, "Head", [new(Vector3.Lerp(middle, top, 0.75f), e * 0.62f, e * 0.55f), new(middle, e * 1.02f, e * 0.92f), new(Vector3.Lerp(middle, low, 0.75f), e * 0.62f, e * 0.55f)], brow, 8, 1, [64, 28, 10, 0],
                new Facets { Middle = middle - side * e * 0.3f, Radius = e * 1.6f, Toward = Geo.Unit(face * 0.6f + brow * 0.55f + side * 0.45f), Dark = Tone(0x140A0A), Ember = _look.Light * new Vector3(0.72f, 0.45f, 0.45f), Glow = _recipe["glow"], Seed = Own("eye " + mark) }, 1.6f, split: true);
            _landmarks["eye " + mark] = middle + side * e * 0.9f;

            // Fangs: the outer pair opens, two shorter pairs between them do not.
            Vector3 root = lip + new Vector3(s * 0.052f, 0.030f, -0.010f) * b, bend = root + new Vector3(s * 0.050f, -0.115f, 0.055f) * b * m, tip = root + new Vector3(-s * 0.022f, -0.275f, 0.020f) * b * m;
            _bones.Add("Shear" + mark, "Head", root, Vector3.Lerp(bend, tip, 0.5f));
            _parts.Add(Pieces.Spike("fang " + mark, Slot.Claws, "Shear" + mark, root - (bend - root) * 0.35f, bend, tip, 0.036f * b, 4, 6, [46, 20, 8, 0], new Growth { Root = root, Tip = tip, AtRoot = honey, AtTip = black, Rings = 4, RingDepth = 0.003f, Rough = 0.36f, Seed = Own("fang " + mark) }, 1.3f));
            foreach (var (i, x, z, length, thick) in new[] { (1, 0.020f, 0.030f, 0.175f, 0.021f), (2, 0.044f, -0.035f, 0.135f, 0.019f) })
            {
                Vector3 from = lip + new Vector3(s * x, -0.010f, z) * b;
                Thorn($"tooth {i} {mark}", Slot.Claws, "Head", from + Y * 0.02f * b, from + new Vector3(s * 0.012f, -length * 0.5f, 0.018f) * b * m, from + new Vector3(-s * 0.004f, -length, 0.002f) * b * m, thick * b, 2, 4, [12, 6, 0, 0], color: honey * 0.7f);
            }

            // Feelers: forward, out, and down again in a long arch.
            Vector3[] f = [Vector3.Lerp(crown, lip, 0.42f) + brow * 0.095f * b + side * 0.028f * b, default, default, default];
            f[1] = f[0] + new Vector3(s * 0.085f, 0.105f, 0.190f) * b * k; f[2] = f[1] + new Vector3(s * 0.050f, -0.045f, 0.235f) * b * k; f[3] = f[2] + new Vector3(s * 0.005f, -0.330f, 0.120f) * b * k;
            for (int i = 0; i < 3; i++) _bones.Add($"Feeler{i + 1}{mark}", i == 0 ? "Head" : $"Feeler{i}{mark}", f[i], f[i + 1]);
            Hull("feeler 1 " + mark, Slot.Horn, "Feeler1" + mark, [new(f[0], 0.013f * b, 0.013f * b), new(f[1], 0.0105f * b, 0.0105f * b)], X, 4, 1, [16, 8, 0, 0], new Growth { Root = f[0], Tip = f[1], AtRoot = black, AtTip = honey * 0.6f, Rings = 2, Seed = Own("feeler 1" + mark) }, 0.7f, stiff: true);
            Hull("feeler 2 " + mark, Slot.Horn, "Feeler2" + mark, [new(f[1], 0.0115f * b, 0.0115f * b), new(Vector3.Lerp(f[1], f[2], 0.5f) + Y * 0.020f * b, 0.011f * b, 0.011f * b), new(f[2], 0.0105f * b, 0.0105f * b)], X, 4, 0, [20, 10, 0, 0], new Growth { Root = f[1], Tip = f[2], AtRoot = honey * 0.55f, AtTip = black * 1.4f, Rings = 6, Seed = Own("feeler 2" + mark) }, 0.7f, stiff: true);
            Thorn("feeler 3 " + mark, Slot.Horn, "Feeler3" + mark, f[2], f[2] + new Vector3(s * 0.02f, -0.06f, 0.115f) * b * k, f[3], 0.0125f * b, 4, 4, [22, 10, 0, 0], 0.7f, color: black * 1.4f);

            // Two thorns on each shoulder, the first one long.
            foreach (var (i, x, y, z, high, back, thick) in new[] { (1, 0.066f, 1.165f, 0.105f, 0.285f, -0.150f, 0.036f), (2, 0.052f, 1.135f, 0.225f, 0.150f, -0.045f, 0.027f) })
            {
                Vector3 from = B(s * x, y, z);
                _parts.Add(Pieces.Spike($"spine {i} {mark}", Slot.Horn, "Body", from - Y * 0.04f * b, from + new Vector3(s * 0.050f, high * 0.55f, back * 0.15f) * b * _spikes, from + new Vector3(s * 0.045f, high, back) * b * _spikes, thick * b, 3, 5, i == 1 ? [30, 14, 6, 0] : [20, 8, 0, 0],
                    new Growth { Root = from, Tip = from + new Vector3(0, high, back) * b * _spikes, AtRoot = honey, AtTip = black, Rings = 3, RingDepth = 0.002f, Seed = Own($"spine {i}{mark}") }, 1.1f));
            }
            Hull("shoulder " + mark, Slot.Chitin, "Body", [R(s * 0.120f, 1.040f, 0.245f, 0.040f, 0.024f), R(s * 0.145f, 1.065f, 0.150f, 0.062f, 0.034f), R(s * 0.135f, 1.060f, 0.040f, 0.032f, 0.022f)], Geo.Unit(new(-s * 0.45f, 1, 0)), 8, 1, [48, 20, 8, 0],
                Coat("shoulder " + mark, B(s * 0.12f, 1.04f, 0.28f), B(s * 0.13f, 1.06f, 0.01f), Y, 0.06f * b, p => 0.9f - 0.8f * Geo.Smooth(0.06f, 0.02f, p.Z / b), ridges: 3, size: 0.5f), 1.1f, split: true);
        }

        // ---------------- a waist like a wire, and the hind body: plates that slide into each other, black in front, golden behind
        (float Y, float Z, float Wide)[] rings = [(0.965f, -0.385f, 0.110f), (0.930f, -0.565f, 0.170f), (0.835f, -0.755f, 0.176f), (0.710f, -0.900f, 0.134f), (0.590f, -1.000f, 0.074f)];
        float round = MathF.Sqrt(_lamp);
        Vector3 P(int i) => B(0, rings[i].Y, rings[i].Z);
        Vector3 waist = B(0, 0.955f, -0.20f);
        _bones.Add("Back1", "Body", waist, P(0));
        Hull("waist", Slot.Skin, "Back1", [new(waist, 0.034f * b, 0.034f * b), new(Vector3.Lerp(waist, P(0), 0.40f), 0.019f * b, 0.019f * b), new(P(0) + (P(1) - P(0)) * 0.25f, 0.048f * b, 0.048f * b)], X, 6, 1, [40, 18, 8, 0], Plated("waist", waist, P(0), X, 0.03f * b).With(belts: 3, size: 0.4f), 0.9f);
        for (int i = 0; i < 4; i++)
        {
            string bone = "Back" + (i + 2), name = "ring " + (i + 1);
            Vector3 a = P(i), c = P(i + 1), way = Geo.Unit(c - a), up = Vector3.Cross(X, way);
            if (up.Y < 0) up = -up;
            _bones.Add(bone, "Back" + (i + 1), a, c);
            Rib At(float u, float grow) { float w = Geo.Lerp(rings[i].Wide, rings[i + 1].Wide, u) * grow * round * b; return new(Vector3.Lerp(a, c, u), w, w * 0.90f); }
            float half = MathF.Max(rings[i].Wide, rings[i + 1].Wide) * round * b;
            Hull(name, Slot.Chitin, bone, i == 0 ? [At(0, 0.50f), At(0.24f, 0.88f), At(0.92f, 1.10f), At(1.06f, 0.92f)] : [At(-0.10f, 0.86f), At(0.30f, 0.98f), At(0.92f, 1.10f), At(1.07f, 0.88f)], X, 12, 0, [104, 44, i == 3 ? 14 : 22, 0],
                Coat(name, a, c + way * 0.03f * b, X, half, p =>
                {
                    // The border runs in points, one on each side of the middle.
                    float along = Vector3.Dot(p - a, way) / Vector3.Distance(a, c), side = MathF.Abs(p.X) / half, high = Vector3.Dot(p - a, up) / half;
                    return Geo.Smooth(0.18f, 0.62f, along + 0.22f * MathF.Cos(side * 7)) * (0.35f + 0.65f * Geo.Smooth(-0.75f, -0.30f, high)) - Geo.Smooth(0.94f, 1.02f, along) * 0.6f;
                }, ridges: 7, belts: 1.02f, size: 0.9f, soft: new(i == 0 ? 0.22f : 0.08f, 0), comb: p => Geo.Smooth(-0.35f, -0.60f, Vector3.Dot(p - Vector3.Lerp(a, c, Geo.Along(p, a, c)), up) / half)), 0.95f, split: true);
            // Points at the end of each plate, over the next one.
            foreach (var (mark, s) in Sides)
                foreach (var (j, turn) in new[] { (1, 0.38f), (2, 1.05f) })
                {
                    float w = rings[i + 1].Wide * round * b;
                    Vector3 off = X * s * MathF.Sin(turn) + up * MathF.Cos(turn) * 0.9f, from = Vector3.Lerp(a, c, 0.86f) + off * w * 1.02f;
                    if (i == 3 && j == 2) continue;
                    Thorn($"barb {i + 1}.{j} {mark}", Slot.Horn, bone, from - off * 0.012f * b, from + way * 0.045f * b * _spikes + off * 0.014f * b, from + way * 0.105f * b * _spikes + off * 0.012f * b, 0.024f * b, 1, 4, [6, 0, 0, 0], 0.8f, Vector3.Cross(off, way), 0.6f, honey * 0.8f);
                }
        }

        // ---------------- the sting: a golden sheath, and a long curved needle out of it
        Vector3 end = P(4), down = Geo.Unit(P(4) - P(3)), point = end + new Vector3(0, -0.300f, -0.050f) * b * m;
        _bones.Add("Sting", "Back5", end, point);
        Vector3 inside = end + down * 0.02f * b, collar = end + (down * 0.090f + Y * -0.030f) * b;
        Hull("sheath", Slot.Chitin, "Sting", [new(inside, 0.062f * round * b, 0.058f * round * b), new(Vector3.Lerp(inside, collar, 0.6f), 0.050f * b, 0.048f * b), new(collar, 0.034f * b, 0.033f * b)], X, 8, 0, [44, 18, 8, 0], Coat("sheath", inside, collar, X, 0.05f * b, _ => 0.8f, belts: 2, size: 0.6f), 1.1f, split: true);
        _parts.Add(Pieces.Spike("sting", Slot.Claws, "Sting", collar - down * 0.03f * b, collar + new Vector3(0, -0.085f, -0.075f) * b * m, point, 0.030f * b, 5, 6, [48, 20, 8, 0], new Growth { Root = collar, Tip = point, AtRoot = honey * 1.05f, AtTip = black, Rings = 5, RingDepth = 0.002f, Rough = 0.22f, Seed = Own("sting") }, 1.3f, care: Ends(collar, point)));
        _landmarks["sting"] = point;

        // ---------------- six long legs on needles
        Vector3 claw = black * 1.2f;
        IFinish Leg(string name, Vector3 a, Vector3 c, Vector3 wide, float half) { float way = (c - a).LengthSquared(); return Coat(name, a, c, wide, half, p => { float along = Vector3.Dot(p - a, c - a) / way; return 0.95f - 0.9f * Geo.Smooth(0.20f, 0.06f, along) - 0.8f * Geo.Smooth(0.80f, 0.98f, along); }, ridges: 2, size: 0.45f, soft: new(0.09f, 0.04f)); }
        (string Row, float Z, float Knee, float KneeY, float KneeZ, float Foot, float FootZ)[] rows = [("F", 0.19f, 0.250f, 0.150f, 0.215f, 0.340f, 0.470f), ("M", 0.07f, 0.315f, 0.180f, 0.030f, 0.455f, 0.060f), ("B", -0.05f, 0.260f, 0.215f, -0.250f, 0.380f, -0.520f)];
        foreach (var (mark, s) in Sides)
            foreach (var r in rows)
            {
                string leg = r.Row + mark;
                Vector3 joint = B(s * 0.120f, hip - 0.010f, r.Z), knee = joint + new Vector3(s * r.Knee, r.KneeY, r.KneeZ) * l, ankle = new(joint.X + s * r.Foot * 0.90f * l, 0.255f * l, joint.Z + r.FootZ * 0.90f * l), toe = new(joint.X + s * r.Foot * l, -0.012f, joint.Z + r.FootZ * l);
                Vector3 hold = B(s * 0.075f, 0.955f, r.Z * 0.95f);
                Hull("hip " + leg, Slot.Skin, "Body", [new(hold, 0.048f * t, 0.048f * t), new(Vector3.Lerp(hold, joint, 0.6f), 0.046f * t, 0.048f * t), new(joint, 0.036f * t, 0.036f * t)], Z, 6, 0, [24, 10, 0, 0], Coat("hip " + leg, hold, joint, Z, 0.04f * t, _ => 0.45f, belts: 2, size: 0.4f), 0.8f);
                Stand(leg, joint, knee, ankle, toe, 0.041f * t, 0.036f * t, 0.72f, 2, coat: Leg, claw: claw);
            }

        // ---------------- wings
        foreach (var (mark, s) in Sides)
        {
            Glass("Fore", mark, s, B(s * 0.088f, 1.125f, 0.060f), ForeRest, 1.14f, 0.19f, -0.22f, [0.84f, 0.95f, 1.00f, 1.00f, 0.96f, 0.89f, 0.80f, 0.68f, 0.50f], [44, 20, 12, 8]);
            Glass("Hind", mark, s, B(s * 0.090f, 1.085f, -0.055f), HindRest, 0.82f, 0.16f, -0.32f, [0.82f, 0.95f, 1.00f, 0.99f, 0.93f, 0.86f, 0.78f, 0.66f, 0.48f], [36, 16, 10, 7]);
        }

        // ---------------- all of it again, for when it is a few pixels high
        Far("trunk", ["Body", "Head"], [new(lip - Y * 0.08f * b, 0.030f * b, 0.030f * b), new(Vector3.Lerp(crown, lip, 0.25f), 0.110f * b, 0.090f * b), R(0, 1.06f, 0.16f, 0.150f, 0.170f), R(0, 0.96f, -0.24f, 0.030f, 0.030f)], X, 4, 22, Coat("far trunk", lip, rear, X, 0.15f * b, p => 0.15f + 0.65f * Geo.Smooth(0.38f, 0.50f, p.Z / b)), true, bent: true);
        Far("back", ["Back2", "Back3", "Back4", "Back5"], [R(0, 0.965f, -0.36f, 0.050f, 0.050f), new(P(1), 0.195f * round * b, 0.180f * round * b), new(P(3), 0.140f * round * b, 0.130f * round * b), new(point, 0.012f * b, 0.012f * b)], X, 5, 30, Coat("far back", P(0), P(4), X, 0.18f * b, p => 0.5f + 0.55f * MathF.Sin(Geo.Along(p, P(0), P(4)) * MathF.Tau * 4 - 2.2f)), true, bent: true);
        (_top, _landmarks["nose"]) = (_wasp, lip + brow * 0.05f * b);
    }

    /// <summary>How high the tips of its front wings are at rest, with every slider in the middle.</summary>
    private const float _wasp = 1.70f;

    /// <summary>
    /// A wing of glass. Two bones: the first beats, and the second, on the same spot, lays it back.
    /// </summary>
    private void Glass(string name, string mark, float s, Vector3 root, (float Back, float Up, float Raised) rest, float length, float from, float to, float[] reach, int[] budget)
    {
        const int ribs = 9;
        float wide = length * _body * MathF.Sqrt(_long);
        var random = Rng.For(_recipe.Seed, "edge " + name + mark);
        float[] turns = [.. Enumerable.Range(0, ribs).Select(i => Geo.Lerp(from, to, i / (ribs - 1f)))], far = [.. reach.Select((r, i) => r * wide * (1 + random.Signed() * 0.025f))];
        // Torn in one place, at another on each side.
        far[name == "Fore" ? s > 0 ? 5 : 6 : s > 0 ? 6 : 4] *= 0.91f;
        var lies = Quaternion.CreateFromAxisAngle(Z, rest.Raised) * Quaternion.CreateFromAxisAngle(X, rest.Up) * Quaternion.CreateFromAxisAngle(Y, rest.Back);
        Vector3 Way(Vector3 v) => Vector3.Transform(v, lies) * new Vector3(s, 1, 1);
        var fan = new Fan { Root = root, Out = Way(X), Fore = Way(Z), Up = Way(Y), Turns = turns, Reach = far, Rise = 0.02f, Droop = 0.05f, Pleat = 0.010f, Thick = 0.009f };
        string first = $"{name}Wing1{mark}", second = $"{name}Wing2{mark}", zoned = "wing:" + name + mark;
        _bones.Add(first, "Body", root - X * s * 0.05f * _body, root);
        _bones.Add(second, first, root, root + fan.Out * wide);
        _zones[zoned] = [second];
        var finish = new Pane { Wing = fan, Skin = Tone(0xDA8420), Veins = Tone(0x1E1209), Thick = 0.017f * MathF.Sqrt(length), Worn = _recipe["worn"], Dirt = _recipe["dirt"], Seed = Own(name + mark) };
        Sheets($"{name.ToLowerInvariant()}wing {mark}", Slot.Wings, fan, zoned, 0.03f * wide, [0, 0.30f, 0.62f, 0.85f, 1], budget, budget, finish);
        // The knuckle that it turns on.
        Hull($"knuckle {name.ToLowerInvariant()} {mark}", Slot.Chitin, first, [new(root - X * s * 0.045f * _body - Y * 0.02f * _body, 0.030f * _body, 0.026f * _body), new(root + fan.Out * 0.05f * _body, 0.020f * _body, 0.018f * _body)], fan.Fore, 6, 0, [18, 8, 0, 0], Plated("knuckle " + name + mark, root - X * s * 0.05f, root + fan.Out * 0.05f, fan.Fore, 0.03f * _body).With(size: 0.4f), 0.8f);
        _landmarks[$"{name.ToLowerInvariant()}wing {mark}"] = root + fan.Out * wide * 0.6f;
    }
}

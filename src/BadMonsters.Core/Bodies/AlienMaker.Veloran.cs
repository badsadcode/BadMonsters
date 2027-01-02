using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The veloran, in metres of a sculpture 1.45 metres tall at the back: a barrel on four pillars, a long neck, a blunt gentle head
/// with a crest like two cupped leaves, and four feelers under its chin. What grows on its back is really moss.
/// </summary>
internal sealed partial class AlienMaker
{
    internal const int VeloranTail = 3;

    private void Veloran()
    {
        float b = _body, t = _thick, l = _long, m = _mouthSize, rise = (l - 1) * 0.90f + (b - 1) * 0.35f;
        float reach = _recipe["neck"] * 0.22f, carry = _recipe["carry"] * 0.20f + _recipe["neck"] * 0.10f, trail = MathF.Pow(1.5f, _recipe["tail"]);
        float crest = MathF.Pow(1.4f, _recipe["crest"]), mossy = _recipe["moss"];
        float[] sides = [1, -1];
        Vector3 B(float x, float y, float z) => new(x * b, 1.00f + rise + (y - 1.00f) * b, z * b);
        Vector2 S(float w, float h) => V(w, h) * b;
        Vector3 N(float x, float y, float z) { float with = Geo.Clamp01((z - 0.52f) / 0.66f); return B(x, y + carry * with, z + reach * with); }
        // Its tail: back over the rump, then down. Halfway between how it hangs and how it lies, so that neither stretches the skin far.
        Vector3 Trail(float f) { float u = 1 - f; return B(0, 1.10f, -0.72f) * (u * u) + (B(0, 1.05f, -1.03f) - Z * 0.10f * (trail - 1)) * (2 * u * f) + (B(0, 1.06f, -1.02f) - (Y * 0.60f + Z * 0.30f) * trail * b) * (f * f); }
        Vector3 Trailing(float f) => Geo.Unit(Trail(f + 0.02f) - Trail(f - 0.02f));
        Vector2 Girth(float f) => S(Geo.Lerp(0.150f, 0.022f, MathF.Pow(f, 0.95f)), Geo.Lerp(0.165f, 0.026f, MathF.Pow(f, 0.95f)));
        // Through the middle of its neck, 0 in the chest and 1 behind the skull.
        Vector3 Nape(float f) { float u = 1 - f; return N(0, 1.02f, 0.46f) * (u * u) + N(0, 1.16f, 0.94f) * (2 * u * f) + N(0, 1.60f, 1.17f) * (f * f); }

        // ---------------- trunk
        var k = _clay.Limb("trunk");
        k.Tube(B(0, 0.985f, -0.62f), B(0, 1.010f, 0.00f), S(0.285f, 0.345f), S(0.360f, 0.420f), S(0.370f, 0.425f), X, 0.16f, Y * 0.02f);
        k.Tube(B(0, 1.010f, -0.04f), B(0, 1.025f, 0.46f), S(0.370f, 0.425f), S(0.360f, 0.420f), S(0.300f, 0.385f), X, 0.16f);
        k.Tube(Nape(0.05f), Nape(0.52f), S(0.265f, 0.360f), S(0.220f, 0.275f), S(0.172f, 0.205f), X, 0.16f, Nape(0.285f) - (Nape(0.05f) + Nape(0.52f)) / 2);
        k.Tube(Nape(0.50f), Nape(1.00f), S(0.174f, 0.208f), S(0.150f, 0.170f), S(0.138f, 0.148f), X, 0.10f, Nape(0.75f) - (Nape(0.50f) + Nape(1.00f)) / 2);
        for (int i = 0; i < VeloranTail; i++) k.Tube(Trail(i / (float)VeloranTail), Trail((i + 1f) / VeloranTail), Girth(i / (float)VeloranTail), Girth((i + 0.5f) / VeloranTail), Girth((i + 1f) / VeloranTail), X, i == 0 ? 0.12f : 0.05f);
        foreach (float s in sides)
        {
            // Shoulder blade, haunch, and loose skin down the front of the neck.
            k.Tube(B(s * 0.160f, 1.310f, 0.24f), B(s * 0.285f, 0.950f, 0.40f), S(0.110f, 0.150f), S(0.120f, 0.190f), S(0.110f, 0.190f), X, 0.12f);
            k.Oval(B(s * 0.190f, 0.960f, -0.50f), new Vector3(0.185f, 0.300f, 0.265f) * b, 0.14f);
            k.Tube(Nape(0.10f) + B(s * 0.06f, 0.74f, 0.10f) - B(0, 1, 0), Nape(0.80f) + B(s * 0.03f, 0.885f, 0.08f) - B(0, 1, 0), 0.10f * b, 0.07f * b, 0.04f * b, 0.09f);
        }

        // ---------------- head: smooth and long, rounded off in front like a tortoise's
        const float big = 1.16f, snout = 1.06f;
        Vector3 origin = N(0, 1.650f, 1.28f), ahead = Geo.Unit(new(0, -0.20f, 0.98f)), up = Geo.Unit(new(0, 0.98f, 0.20f));
        Vector3 H(float x, float y, float z) => origin + (X * x + up * y + ahead * z * snout) * big * b;
        k.Oval(H(0, 0.022f, -0.01f), new Vector3(0.126f, 0.122f, 0.180f) * big * b, 0.07f);
        k.Tube(H(0, 0.030f, 0.05f), H(0, -0.018f, 0.405f), S(0.116f, 0.102f) * big, S(0.092f, 0.086f) * big, S(0.064f, 0.072f) * big, X, 0.06f, up * 0.016f * b);
        k.Tube(H(0, -0.120f, -0.02f), H(0, -0.122f, 0.405f), S(0.100f, 0.056f) * big, S(0.084f, 0.052f) * big, S(0.060f, 0.048f) * big, X, 0.045f);
        // The lips, one above the other: without them the mouth would be a deep fold.
        k.Oval(H(0, -0.050f, 0.385f), new Vector3(0.078f, 0.060f, 0.100f) * big * b, 0.035f);
        k.Oval(H(0, -0.128f, 0.370f), new Vector3(0.068f, 0.044f, 0.098f) * big * b, 0.030f);
        foreach (float s in sides)
        {
            k.Oval(H(s * 0.086f, -0.040f, 0.02f), new Vector3(0.056f, 0.088f, 0.110f) * big * b, 0.05f);
            k.Tube(H(s * 0.030f, 0.070f, 0.34f), H(s * 0.088f, 0.082f, 0.10f), 0.016f * big * b, 0.022f * big * b, 0.024f * big * b, 0.04f);
            k.Add(new(H(s * 0.038f, 0.016f, 0.462f), H(s * 0.070f, 0.010f, 0.420f), V(0.015f) * b, V(0.021f) * b, V(0.014f) * b, X, 0.012f, cut: true));
        }

        _bones.Add("Hips", "Root", B(0, 1.02f, -0.60f), B(0, 1.03f, -0.20f));
        _bones.Add("Spine", "Hips", B(0, 1.03f, -0.20f), B(0, 1.04f, 0.14f));
        _bones.Add("Chest", "Spine", B(0, 1.04f, 0.14f), Nape(0.04f));
        _bones.Add("Neck", "Chest", Nape(0.08f), Nape(0.52f));
        _bones.Add("Neck2", "Neck", Nape(0.52f), Nape(0.95f));
        _bones.Add("Head", "Neck2", Nape(0.97f), H(0, 0, 0.42f));
        _bones.Add("Jaw", "Head", H(0, -0.075f, -0.04f), H(0, -0.125f, 0.36f));
        for (int i = 0; i < VeloranTail; i++) _bones.Add($"Tail{i + 1}", i == 0 ? "Hips" : $"Tail{i}", Trail(i == 0 ? 0.06f : i / (float)VeloranTail), Trail((i + 1f) / VeloranTail));
        int tail = Zone("tail", ["Hips", .. Enumerable.Range(1, VeloranTail).Select(i => $"Tail{i}")]), hips = Zone("hips", "Hips"), waist = Zone("waist", "Hips", "Spine"), chest = Zone("chest", "Spine", "Chest"), collar = Zone("collar", "Chest", "Neck"), neck = Zone("neck", "Neck", "Neck2"), nape = Zone("nape", "Neck2", "Head"), head = Zone("head", "Head"), jaw = Zone("jaw", "Jaw"), chin = Zone("chin", "Head", "Jaw");

        // Rings from the tail to the skull, 12 points each; 0 looks up, 3 to the left, 6 down.
        var c = _cage;
        float[] links = [0.985f, 0.90f, 0.76f, 0.58f, 0.38f, 0.20f];
        int on = links.Length;
        (Vector3 At, Vector3 Up)[] spots =
        [
            (B(0, 1.030f, -0.760f), Geo.Unit(new(0, 1, -0.35f))), (B(0, 1.000f, -0.560f), Y), (B(0, 1.000f, -0.330f), Y), (B(0, 1.005f, -0.110f), Y), (B(0, 1.010f, 0.080f), Y), (B(0, 1.015f, 0.255f), Y), (B(0, 1.020f, 0.420f), Geo.Unit(new(0, 1, -0.10f))),
            .. ((float[])[0.20f, 0.38f, 0.55f, 0.72f, 0.88f]).Select(f => (Nape(f), Geo.Across(Y, Geo.Unit(Nape(f + 0.02f) - Nape(f - 0.02f))))), (H(0, 0.0f, -0.055f), Geo.Unit(new(0, 1, -0.12f))),
        ];
        int[][] rows = [.. links.Select(f => { var u = Geo.Across(Geo.Unit(new(0, 0.35f, -1)), Trailing(f)); return c.Ring(Trail(f), u, X, Pieces.Around(12), k.Distance, 0.9f * b); }), .. spots.Select(p => c.Ring(p.At, p.Up, X, Pieces.Around(12), k.Distance, 1.2f * b))];
        int back = c.Chart("back", 0.85f), belly = c.Chart("belly", 0.75f), whip = c.Chart("tail", 0.8f), lash = c.Chart("under the tail", 0.6f), ruff = c.Chart("neck", 1.0f), throat = c.Chart("throat", 0.9f), face = c.Chart("face", 1.8f, true), under = c.Chart("lower jaw", 1.4f, true), mouth = c.Chart("mouth", 0.9f);
        bool Up(int i) => i is < 3 or >= 9;
        Shell(rows, [(on + 1, 4), (on + 1, 8), (on + 6, 4), (on + 6, 8)], (r, i) => r < on ? Up(i) ? whip : lash : r < on + 7 ? Up(i) ? back : belly : r < on + 11 ? Up(i) ? ruff : throat : Up(i) ? face : under, 0,
            (r, _) => (r - on) switch { < 0 => tail, < 2 => hips, < 4 => waist, < 6 => chest, < 8 => collar, < 10 => neck, < 11 => nape, _ => head });
        Pieces.Close(c, [.. Enumerable.Range(0, 12).Select(i => rows[0][(i + 3) % 12])], whip, tail);

        // ---------------- mouth: closed, and a little amused
        float gape = 0.006f * m;
        float Slit(float z) => Geo.Lerp(-0.074f, -0.086f, Geo.Smooth(0, 0.42f, z));
        Vector3 Lip(int i, float off)
        {
            var (x, z) = (i % 6 is 0 ? 6 : i % 6 == 3 ? 3 : i % 6 is 1 or 5 ? 1 : 2) switch { 6 => (0f, i == 0 ? 0.474f : 0.452f), 1 => (0.052f, 0.395f), 2 => (0.088f, 0.240f), _ => (0.128f, 0.075f) };
            float side = i is > 0 and < 6 ? 1 : i is > 6 ? -1 : 0, way = i is 3 or 9 ? 0 : Up(i) ? 1 : -1;
            return H(side * x, Slit(z) + way * (gape * (0.5f + z * 1.3f) + off), z);
        }
        int[] rim = [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Lip(i, 0.011f), 10)))];
        var last = rows[^1];
        Vector3[] from = [.. last.Select(i => c.Points[i])];
        foreach (float f in (float[])[0.34f, 0.64f, 0.88f, 1])
        {
            int[] ring = f == 1 ? rim : [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Vector3.Lerp(from[i], c.Points[rim[i]], f) + (i is 3 or 9 ? default : up * (Up(i) ? 0.050f : -0.045f) * MathF.Min(1, (1 - f) * 3) * b), 12)))];
            float at = f;
            c.Join(last, ring, i => Up(i) ? (face, head) : (under, i is 3 or 8 && at < 0.5f ? chin : jaw));
            last = ring;
        }
        var gap = new Lump(H(0, -0.078f, 0.05f), H(0, -0.088f, 0.62f), V(0.112f, 0.005f) * big * b, V(0.125f, gape) * big * b, V(0.135f, gape * 1.5f) * big * b, X, 0.008f);
        _clay.Carve(gap);
        Pocket(rim, [0.12f, 0.5f, 1], (i, d) =>
        {
            var p = Lip(i, 0) - origin;
            float x = Vector3.Dot(p, X) / b / big, y = Vector3.Dot(p, up) / b / big, z = Vector3.Dot(p, ahead) / b / big / snout;
            return H(x * Geo.Lerp(0.88f, 0.55f, d), Geo.Lerp(y, Slit(0.07f) + MathF.Sign(y - Slit(z)) * 0.008f, d), Geo.Lerp(z - 0.02f, 0.05f + z * 0.12f, d));
        }, 2, 4, mouth, i => Up(i) ? head : jaw, head);
        _inside = p => Geo.Smooth(0.007f, 0.000f, gap.Distance(p)) * Geo.Smooth(0.45f * big * snout * b, 0.38f * big * snout * b, Vector3.Dot(p - origin, ahead));
        foreach (float s in sides) Eye("eye " + (s > 0 ? "L" : "R"), "Head", H(0, 0.040f, 0.125f), Geo.Unit(X * s * 0.93f + up * 0.10f + ahead * 0.28f), 0.0345f * _eyes * b, 0.5f * b, 0.35f, brow: 0.6f);

        // ---------------- legs like tree trunks, with nails as large as a fist
        var nails = Rng.For(_recipe.Seed, "nails");
        Vector3[][] fores = [[], []], hinds = [[], []];
        void Nails(string name, string bone, Vector3 at, float wide, float s, string mark)
        {
            for (int i = 0; i < 5; i++)
            {
                float turn = (i - 2) * 31 + s * 9, size = (i is 0 or 4 ? 0.84f : 1) * nails.Range(0.94f, 1.07f) * MathF.Sqrt(_spikes) * t;
                Vector3 way = Geo.Unit(Turned(Z, turn) - Y * 0.10f), middle = at with { Y = 0.045f * size } + Turned(Z, turn) * wide * 0.90f;
                // Flat where it stands.
                _hard.Add(Pieces.Pebble($"{name} nail {i + 1} {mark}", Slot.Claws, bone, middle, way, Y, new Vector3(0.066f, 0.088f, 0.080f) * size, 6, [28, 12, 5, 0], new Growth { Root = middle - way * 0.05f * size, Tip = middle + way * 0.07f * size, AtRoot = Claws * 0.72f, AtTip = Claws * 1.25f, Rings = 3, Rough = 0.55f, RingDepth = 0.003f, Seed = _seed + (uint)(i + name.Length * 11 + mark[0]) }, 0.9f, p => 0.003f - p.Y));
            }
        }
        for (int side = 0; side < 2; side++)
        {
            float s = sides[side];
            string mark = s > 0 ? "L" : "R";
            Vector3 shoulder = B(s * 0.245f, 0.960f, 0.400f), elbow = new(shoulder.X + s * 0.030f * l, shoulder.Y * 0.620f, shoulder.Z - 0.070f * l), wrist = new(elbow.X + s * 0.005f, 0.245f * l, elbow.Z + 0.085f * l), paw = new(wrist.X, 0.070f, wrist.Z + 0.020f);
            fores[side] = [shoulder, elbow, wrist, paw];
            Grow(new() { Name = "arm" + mark, Bones = ["UpperArm" + mark, "LowerArm" + mark, "Hand" + mark], Parent = "Chest", Joints = fores[side], Wide = X, Sizes = [V(0.175f, 0.250f) * t * b, V(0.158f, 0.175f) * t, V(0.132f, 0.138f) * t, V(0.160f, 0.160f) * t], Rows = [2, 3, 1], End = End.Foot, Foot = V(0.178f, 0.178f) * t, Instep = 0.115f, Muscle = 0.35f, Melt = 0.15f }, Hole(rows, on + 6, s > 0 ? 4 : 8));
            Nails("arm", "Hand" + mark, paw, 0.160f * t, s, mark);
            Vector3 hip = B(s * 0.225f, 0.960f, -0.545f), knee = new(hip.X + s * 0.045f * l, hip.Y * 0.620f, hip.Z + 0.130f * l), heel = new(knee.X + s * 0.005f, 0.285f * l, knee.Z - 0.180f * l), toe = new(heel.X, 0.070f, heel.Z + 0.060f);
            hinds[side] = [hip, knee, heel, toe];
            Grow(new() { Name = "leg" + mark, Bones = ["UpperLeg" + mark, "LowerLeg" + mark, "Foot" + mark], Parent = "Hips", Joints = hinds[side], Wide = X, Sizes = [V(0.180f, 0.290f) * t * b, V(0.162f, 0.200f) * t, V(0.122f, 0.140f) * t, V(0.152f, 0.152f) * t], Rows = [2, 3, 1], End = End.Foot, Foot = V(0.170f, 0.172f) * t, Instep = 0.115f, Muscle = 0.35f, Melt = 0.15f }, Hole(rows, on + 1, s > 0 ? 4 : 8));
            Nails("leg", "Foot" + mark, toe, 0.153f * t, s, mark);
        }

        // ---------------- crest: two cupped leaves that sweep back from its temples
        foreach (float s in sides)
        {
            string mark = s > 0 ? "L" : "R";
            Vector3 C(float x, float y, float z) => H(s * x, y, z);
            Vector3 start = C(0.070f, 0.030f, -0.045f);
            Vector3 Far(float x, float y, float z) => start + (C(x, y, z) - start) * crest;
            var leaf = new Frond
            {
                Curve = [start, Far(0.180f, 0.165f, -0.200f), Far(0.450f, 0.215f, -0.560f), Far(0.610f, -0.090f, -0.900f)],
                WideRoot = new(s * 0.20f, -0.95f, -0.12f), WideTip = new(s * 0.45f, -0.70f, 0.30f), Half = f => 0.245f * crest * b * MathF.Pow(MathF.Max(0, 1 - f), 0.62f) * (0.80f + 0.70f * f), Cup = 0.42f, Hollow = -s, Thick = 0.024f * b, Rim = 0.0065f * b, Rib = 0.013f * b,
            };
            _bones.Add("Crest" + mark, "Head", start, leaf.At(0.75f, 0));
            _hard.Add(leaf.Part("crest " + mark, Slot.Horn, "Crest" + mark, 10, [500, 200, 80, 26], new Lobed { Shape = leaf, Color = Colours.Shell, Edge = Colours.ShellTip, Dark = Colours.Skin.Back, Light = Colours.Light, Hot = Colours.Hot, Glow = _recipe["glow"], Seed = _seed + (s > 0 ? 40u : 41u) }, 1.15f));
        }

        // ---------------- four feelers under its chin, each with a light at its end
        float hang = MathF.Pow(1.6f, _recipe["feelers"]) * b;
        foreach (float s in sides) for (int i = 0; i < 2; i++)
        {
            string mark = s > 0 ? "L" : "R", name = $"Feeler{i + 1}{mark}_";
            var root = Clay.Touch(k.Distance, H(s * (0.060f - 0.012f * i), -0.090f, 0.200f + 0.110f * i), -up, 0.4f * b) + up * 0.022f * b;
            float deep = (i == 0 ? 0.40f : 0.46f) * (s > 0 ? 1 : 0.93f) * hang;
            Vector3 knot = root - Y * deep * 0.33f + ahead * 0.010f * b, middle = root - Y * deep * 0.67f + ahead * 0.008f * b, end = root - Y * deep - ahead * 0.004f * b;
            _bones.Add(name + "1", "Jaw", root, knot);
            _bones.Add(name + "2", name + "1", knot, middle);
            _bones.Add(name + "3", name + "2", middle, end);
            var flesh = Vector3.Lerp(Colours.Skin.Flush, Colours.Skin.Belly, 0.45f);
            Wick Finish(uint n) => new() { Root = root, End = end, Color = flesh, Light = Colours.Light, Hot = Colours.Hot, Glow = _recipe["glow"], From = 0.80f, Seed = _seed + n };
            _hard.Add(Pieces.Rod($"feeler {i + 1} {mark}", Slot.Skin, name + "1", root, knot + Y * 0.004f, 0.0120f * b, 0.0080f * b, [14, 6, 0, 0], Finish(50), 0.7f));
            _hard.Add(Pieces.Rod($"middle of feeler {i + 1} {mark}", Slot.Skin, name + "2", knot + Y * 0.004f, middle + Y * 0.004f, 0.0088f * b, 0.0072f * b, [12, 6, 0, 0], Finish(53), 0.7f));
            _hard.Add(Pieces.Rod($"end of feeler {i + 1} {mark}", Slot.Skin, name + "3", middle + Y * 0.008f, end + Y * 0.03f * b, 0.0078f * b, 0.0062f * b, [12, 6, 0, 0], Finish(51), 0.7f));
            _hard.Add(Pieces.Pebble($"light of feeler {i + 1} {mark}", Slot.Skin, name + "3", end, -Y, Z, new Vector3(0.0155f, 0.0155f, 0.040f) * b, 6, [30, 12, 4, 0], Finish(52), 1.2f));
        }

        // ---------------- skin
        foreach (var legs in (Vector3[][][])[fores, hinds]) foreach (var j in legs)
        {
            Mark(MarkKind.Fold, j[1], j[2], 0.26f * t, 0.9f);
            Mark(MarkKind.Fold, j[2], j[3], 0.24f * t, 1);
        }
        Mark(MarkKind.Fold, Nape(0.15f), Nape(0.7f), 0.40f * b, 0.6f);
        // Its face has the colour of the crest.
        Mark(MarkKind.Flush, H(0, 0.07f, -0.10f), H(0, 0.02f, 0.45f), 0.20f * b, 1);
        Mark(MarkKind.Flush, H(0, 0.10f, -0.15f), Nape(0.86f) + Y * 0.10f, 0.15f * b, 0.7f);
        for (int i = 0; i < 12; i++) Mark(MarkKind.Tender, c.Points[rim[i]], c.Points[rim[(i + 1) % 12]], 0.055f * b, 1);
        _grain.AddRange([(B(0, 1.02f, 0.50f), B(0, 1.02f, -0.75f), 0.42f * b), (Nape(0.1f), Nape(0.55f), 0.28f * b), (Nape(0.55f), Nape(1), 0.19f * b), (H(0, 0, -0.05f), H(0, 0, 0.42f), 0.15f * b), (Trail(0.1f), Trail(0.5f), 0.14f * b), (Trail(0.5f), Trail(1), 0.10f * b)]);

        // Lights down both sides of its neck: a row of slanted drops, largest in the middle, and a broken row above it.
        var shine = new List<Shine>();
        var lights = Rng.For(_recipe.Seed, "lights");
        (Vector3 Foot, Vector3 Out) On(Vector3 middle, Vector3 along, float turn)
        {
            var way = Vector3.Transform(Geo.Across(Y, along), Quaternion.CreateFromAxisAngle(along, -turn * MathF.PI / 180));
            var foot = Clay.Touch(k.Distance, middle, way, 0.9f * b);
            return (foot, Geo.Unit(Clay.Slope(k.Distance, foot, 0.03f)));
        }
        foreach (float s in sides)
        {
            void Drop(float f, float turn, float tall, float wide, float strength)
            {
                var along = Geo.Unit(Nape(f + 0.02f) - Nape(f - 0.02f));
                turn += lights.Range(-5f, 5f); tall *= lights.Range(0.65f, 1.25f) * b; wide *= lights.Range(0.8f, 1.15f);
                Vector3 a = On(Nape(f), along, s * (turn - 1)).Foot, z = On(Nape(f) - along * tall * 0.35f, along, s * (turn + 1)).Foot, way = Geo.Unit(z - a + Geo.Across(-Y, along) * 0.03f);
                shine.Add(new(a - way * tall / 2, a + way * tall / 2, wide * b, strength));
            }
            for (int i = 0; i < 13; i++) { float f = 0.06f + i * 0.072f + lights.Range(-0.012f, 0.012f), mid = MathF.Sin((i + 0.6f) / 13.2f * MathF.PI); Drop(f, 86 - 10 * f, 0.016f + 0.066f * mid, 0.012f + 0.012f * mid, 1); }
            for (int i = 0; i < 9; i++) { float f = 0.10f + i * 0.088f; Drop(f, 64 - 6 * f, 0.010f + 0.018f * lights.Value(), 0.0085f + 0.004f * lights.Value(), 0.85f); }
            for (int i = 0; i < 5; i++) Drop(0.02f + i * 0.07f, 104 + 4 * i, 0.008f, 0.0085f, 0.7f);
        }
        float High(Vector3 p) => Geo.Smooth(0.46f, 0.20f, MathF.Abs(p.X) / b) * Geo.Smooth(-0.86f, -0.62f, p.Z / b) * (1 - Geo.Smooth(0.62f, 1.00f, (p.Z / b - reach * 0.5f)));
        _finish = new Furrowed
        {
            Palette = Colours.Skin, Marks = [.. _marks], Limbs = [.. _grain], Inside = _inside, Seed = _seed, Rough = _recipe["rough"], Pattern = _recipe["pattern"], Wet = _recipe["wet"], Dirt = _recipe["dirt"], Shines = shine, Light = Colours.Light, Hot = Colours.Hot, Glow = _recipe["glow"],
            Moss = p => p.Y < B(0, 1.12f, 0).Y ? 0 : High(p) * Geo.Smooth(1.10f, 1.30f, (p.Y - rise - 1) / b + 1) * 0.92f * MathF.Min(1.5f, mossy),
        };

        // ---------------- small plates from its nape to its tail, and tufts of the moss between them
        var ridge = Rng.For(_recipe.Seed, "ridge");
        for (int i = 0; i < 21; i++)
        {
            float f = i / 20f, size = (0.120f + 0.065f * MathF.Sin(MathF.Pow(f, 0.8f) * MathF.PI)) * _spikes * ridge.Range(0.82f, 1.15f) * b;
            Vector3 middle, along;
            string bone;
            if (i < 5) { float n = 0.86f - i * 0.17f; (middle, along, bone) = (Nape(n), Geo.Unit(Nape(n + 0.02f) - Nape(n - 0.02f)), n > 0.52f ? "Neck2" : n > 0.1f ? "Neck" : "Chest"); }
            else if (i < 16) { float z = 0.40f - (i - 5) * 0.106f; (middle, along, bone) = (B(0, 1.02f, z), Z, z > 0.14f ? "Chest" : z > -0.20f ? "Spine" : "Hips"); }
            else { float n = 0.10f + (i - 16) * 0.16f; (middle, along, bone) = (Trail(n), -Trailing(n), $"Tail{Math.Min(VeloranTail, 1 + (int)(n * VeloranTail))}"); size *= 1 - 0.45f * n; }
            Vector3 foot, out_;
            if (i < 16) (foot, out_) = On(middle, along, i % 2 == 0 ? 3 : -3);
            else { var way = Geo.Across(new Vector3(0, 0.35f, -1), along); foot = Clay.Touch(k.Distance, middle, way, 0.6f * b); out_ = way; }
            Vector3 tip = foot + Geo.Unit(out_ * 0.85f - along) * size, root = foot - out_ * 0.035f * b;
            _hard.Add(Pieces.Spike($"plate {i + 1}", Slot.Horn, bone, root, foot + out_ * size * 0.55f + along * size * 0.10f, tip, 0.062f * MathF.Sqrt(size / b / 0.13f) * b, 3, 4, [20, 10, 5, 0], new Growth { Root = foot - out_ * 0.02f * b, Tip = tip, AtRoot = Vector3.Lerp(Colours.ShellTip, Colours.Skin.Back, 0.45f), AtTip = Colours.ShellTip * 1.12f, Rings = 4, Rough = 0.5f, Seed = _seed + 60 + (uint)i, RingDepth = 0.004f }, 1, along, 0.30f));
        }
        // All of them are always there, or the places in the texture would move: without moss they stay under the skin.
        for (int i = 0; i < 26; i++)
        {
            float z = ridge.Range(-0.66f, 0.60f), turn = (i % 2 == 0 ? 1 : -1) * ridge.Range(9f, 40f), size = ridge.Range(0.055f, 0.095f) * Math.Clamp(MathF.Sqrt(mossy), 0.15f, 1.3f) * b;
            var (foot, out_) = z < 0.45f ? On(B(0, 1.02f, z), Z, turn) : On(Nape((z - 0.40f) * 1.6f), Geo.Unit(Nape(0.3f) - Nape(0.2f)), turn);
            if (mossy < 0.05f) foot -= out_ * 0.05f * b;
            string bone = z > 0.52f ? "Neck" : z > 0.14f ? "Chest" : z > -0.20f ? "Spine" : "Hips";
            Vector3 way = Geo.Unit(out_ * 0.55f - Z * ridge.Range(0.2f, 0.9f) - Y * 0.15f + X * ridge.Signed() * 0.35f), tip = foot + way * size;
            _hard.Add(Pieces.Spike($"moss {i + 1}", Slot.Skin, bone, foot - out_ * 0.02f * b, foot + out_ * size * 0.30f + way * size * 0.3f, tip, 0.034f * b, 2, 4, [8, 4, 0, 0], Growing(Colours.Skin.Spot * 0.70f, Colours.Skin.Spot * 1.30f, 0, 0.95f)(foot, tip, _seed + 90 + (uint)i), 0.8f, Geo.Unit(Vector3.Cross(way, out_)), 0.45f));
        }

        _care = p => 1 + 1.7f * (1 - Geo.Smooth(0.28f, 0.50f, Vector3.Distance(p, H(0, -0.03f, 0.18f)) / b));
        _budget = [2500, 1060, 390, 120];
        (_landmarks["nose"], _landmarks["back"]) = (H(0, 0.02f, 0.47f), B(0, 1.43f, 0));
    }
}

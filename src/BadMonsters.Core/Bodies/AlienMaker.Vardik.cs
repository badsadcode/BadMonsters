using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The vardik, in metres of a sculpture 1.4 metres tall at the back: a long low lizard on four bent legs, the head of an eagle on a
/// thick neck, and spines from its brow to the tip of its tail. Those of the mane and the back have bones, so that it can raise them.
/// </summary>
internal sealed partial class AlienMaker
{
    /// <summary>Bones of its tail, rows of spines on head and neck with one bone in the middle and one at each side, and groups along the back.</summary>
    internal const int VardikTail = 6, Mane = 5, Ridge = 8;
    private Vector3 Claws => _recipe.Colour("claws", Tint(Geo.Rgb(_recipe.Take == "veloran" ? 0x775746 : 0x2B2624)));

    private void Vardik()
    {
        float b = _body, t = _thick, l = _long, m = _mouthSize, rise = (l - 1) * 0.95f + (b - 1) * 0.35f;
        float reach = _recipe["neck"] * 0.16f, carry = _recipe["carry"] * 0.20f + 0.07f, trail = 2.15f * MathF.Pow(1.35f, _recipe["tail"]);
        float quills = MathF.Pow(1.5f, _recipe["quills"]) * MathF.Sqrt(_spikes), raised = _recipe["raised"] * 0.35f;
        float[] sides = [1, -1];
        Vector3 B(float x, float y, float z) => new(x * b, 1.06f + rise + (y - 1.06f) * b, z * b);
        Vector2 S(float w, float h) => V(w, h) * b;
        // A place on its neck: the further ahead, the more it goes with the head.
        Vector3 N(float x, float y, float z) { float with = Geo.Clamp01((z - 0.50f) / 0.62f); return B(x, y + carry * with, z + reach * with); }
        // 0 is where the tail leaves the rump, 1 its tip: down at first, then carried just over the ground.
        Vector3 Trail(float f) => B(0, 1.01f - 1.20f * f + 0.76f * f * f, -0.95f) - Z * f * trail * b;
        Vector3 Trailing(float f) => Geo.Unit(Trail(f + 0.02f) - Trail(f - 0.02f));
        Vector2 Girth(float f) => S(Geo.Lerp(0.190f, 0.030f, MathF.Pow(f, 0.72f)), Geo.Lerp(0.205f, 0.032f, MathF.Pow(f, 0.72f)));

        // ---------------- trunk
        var k = _clay.Limb("trunk");
        k.Tube(B(0, 1.000f, -0.93f), B(0, 1.065f, -0.28f), S(0.200f, 0.215f), S(0.265f, 0.285f), S(0.255f, 0.275f), X, 0.12f, Y * 0.03f);
        k.Tube(B(0, 1.060f, -0.34f), B(0, 1.080f, 0.46f), S(0.255f, 0.275f), S(0.285f, 0.305f), S(0.285f, 0.325f), X, 0.14f);
        k.Oval(B(0, 1.110f, 0.40f), new Vector3(0.285f, 0.335f, 0.330f) * b, 0.20f);
        k.Tube(N(0, 1.130f, 0.52f), N(0, 1.385f, 1.13f), S(0.260f, 0.315f), S(0.212f, 0.242f), S(0.165f, 0.182f), X, 0.16f, Y * 0.02f);
        for (int i = 0; i < VardikTail; i++) k.Tube(Trail(i / (float)VardikTail), Trail((i + 1f) / VardikTail), Girth(i / (float)VardikTail), Girth((i + 0.5f) / VardikTail), Girth((i + 1f) / VardikTail), X, i == 0 ? 0.10f : 0.035f);
        foreach (float s in sides)
        {
            k.Tube(B(s * 0.120f, 1.340f, 0.30f), B(s * 0.255f, 1.020f, 0.45f), S(0.090f, 0.120f), S(0.110f, 0.160f), S(0.110f, 0.150f), X, 0.10f, X * s * 0.030f * b);
            k.Oval(B(s * 0.170f, 1.000f, -0.74f), new Vector3(0.150f, 0.230f, 0.235f) * b, 0.12f);
            // Loose skin under the neck.
            k.Tube(N(s * 0.060f, 0.930f, 0.68f), N(s * 0.045f, 1.255f, 1.16f), 0.095f * b, 0.080f * b, 0.050f * b, 0.09f);
        }

        // ---------------- head: deep and short, with the beak of a bird of prey
        const float big = 1.22f, snout = 0.90f;
        Vector3 origin = N(0, 1.430f, 1.25f), ahead = Geo.Unit(new(0, -0.17f, 0.985f)), up = Geo.Unit(new(0, 0.985f, 0.17f));
        Vector3 H(float x, float y, float z) => origin + (X * x + up * y + ahead * z * snout) * big * b;
        k.Oval(H(0, 0.030f, 0.00f), new Vector3(0.140f, 0.128f, 0.185f) * big * b, 0.06f);
        k.Tube(H(0, 0.032f, 0.07f), H(0, -0.005f, 0.42f), S(0.122f, 0.102f) * big, S(0.094f, 0.088f) * big, S(0.060f, 0.066f) * big, X, 0.05f);
        k.Tube(H(0, -0.135f, -0.02f), H(0, -0.145f, 0.415f), S(0.112f, 0.052f) * big, S(0.086f, 0.046f) * big, S(0.050f, 0.038f) * big, X, 0.014f);
        foreach (float s in sides)
        {
            k.Oval(H(s * 0.098f, -0.045f, 0.01f), new Vector3(0.062f, 0.095f, 0.105f) * big * b, 0.04f);
            // From the brow to the nose, and a nostril behind the beak.
            k.Tube(H(s * 0.036f, 0.066f, 0.33f), H(s * 0.096f, 0.078f, 0.11f), 0.016f * big * b, 0.024f * big * b, 0.022f * big * b, 0.03f);
            k.Add(new(H(s * 0.050f, 0.040f, 0.365f), H(s * 0.072f, 0.034f, 0.340f), V(0.013f) * b, V(0.015f) * b, V(0.011f) * b, X, 0.010f, cut: true));
        }

        _bones.Add("Hips", "Root", B(0, 1.05f, -0.78f), B(0, 1.07f, -0.34f));
        _bones.Add("Spine", "Hips", B(0, 1.07f, -0.34f), B(0, 1.09f, 0.04f));
        _bones.Add("Chest", "Spine", B(0, 1.09f, 0.04f), B(0, 1.14f, 0.52f));
        _bones.Add("Neck", "Chest", N(0, 1.16f, 0.60f), N(0, 1.34f, 1.05f));
        _bones.Add("Head", "Neck", N(0, 1.37f, 1.12f), H(0, 0, 0.42f));
        _bones.Add("Jaw", "Head", H(0, -0.080f, -0.05f), H(0, -0.140f, 0.38f));
        for (int i = 0; i < VardikTail; i++) _bones.Add($"Tail{i + 1}", i == 0 ? "Hips" : $"Tail{i}", Trail(i == 0 ? 0.03f : i / (float)VardikTail), Trail((i + 1f) / VardikTail));
        int tail = Zone("tail", ["Hips", .. Enumerable.Range(1, VardikTail).Select(i => $"Tail{i}")]), hips = Zone("hips", "Hips"), waist = Zone("waist", "Hips", "Spine"), chest = Zone("chest", "Spine", "Chest"), collar = Zone("collar", "Chest", "Neck"), neck = Zone("neck", "Neck", "Head"), head = Zone("head", "Head"), jaw = Zone("jaw", "Jaw"), chin = Zone("chin", "Head", "Jaw");

        // Rings from the tail to the skull, 12 points each; 0 looks up, 3 to the left, 6 down.
        var c = _cage;
        float[] links = [0.97f, 0.85f, 0.72f, 0.59f, 0.46f, 0.33f, 0.20f, 0.08f];
        int on = links.Length;
        (float Y, float Z, float Lean)[] spots =
        [
            (1.010f, -0.920f, -0.15f), (1.020f, -0.770f, 0), (1.045f, -0.520f, 0), (1.065f, -0.290f, 0), (1.075f, -0.050f, 0), (1.085f, 0.190f, 0), (1.095f, 0.390f, -0.02f),
            (1.120f, 0.580f, -0.15f), (1.175f, 0.710f, -0.26f), (1.235f, 0.840f, -0.28f), (1.300f, 0.960f, -0.22f), (1.355f, 1.080f, -0.05f), (1.410f, 1.200f, 0.12f),
        ];
        int[][] rows = [.. links.Select(f => c.Ring(Trail(f), Geo.Unit(Vector3.Cross(X, Trailing(f))) is var u && u.Y < 0 ? -u : u, X, Pieces.Around(12), k.Distance, 1.2f * b)), .. spots.Select(p => c.Ring(N(0, p.Y, p.Z), new(0, MathF.Cos(p.Lean), MathF.Sin(p.Lean)), X, Pieces.Around(12), k.Distance, 1.2f * b))];
        int back = c.Chart("back", 0.85f), belly = c.Chart("belly", 0.8f), whip = c.Chart("tail", 0.8f), lash = c.Chart("under the tail", 0.6f), ruff = c.Chart("neck", 1.0f), throat = c.Chart("throat", 1.0f), face = c.Chart("face", 1.9f, true), under = c.Chart("lower jaw", 1.6f, true), mouth = c.Chart("mouth", 1.0f);
        bool Up(int i) => i is < 3 or >= 9;
        Shell(rows, [(on + 1, 4), (on + 1, 8), (on + 6, 4), (on + 6, 8)], (r, i) => r < on ? Up(i) ? whip : lash : r < on + 7 ? Up(i) ? back : belly : r < on + 11 ? Up(i) ? ruff : throat : Up(i) ? face : under, 0,
            (r, _) => (r - on) switch { < 0 => tail, < 2 => hips, < 4 => waist, < 7 => chest, < 8 => collar, < 11 => neck, _ => head });
        Pieces.Close(c, [.. Enumerable.Range(0, 12).Select(i => rows[0][(i + 3) % 12])], whip, tail);

        // ---------------- mouth: a slit back to under its eyes
        float gape = 0.022f * m;
        float Slit(float z) => Geo.Lerp(-0.092f, -0.080f, z / 0.45f);
        Vector3 Lip(int i, float off)
        {
            var (x, z) = (i % 6 is 0 ? 6 : i % 6 == 3 ? 3 : i % 6 is 1 or 5 ? 1 : 2) switch { 6 => (0f, i == 0 ? 0.476f : 0.452f), 1 => (0.052f, 0.400f), 2 => (0.096f, 0.235f), _ => (0.146f, 0.040f) };
            float side = i is > 0 and < 6 ? 1 : i is > 6 ? -1 : 0, way = i is 3 or 9 ? 0 : Up(i) ? 1 : -1;
            return H(side * x, Slit(z) + way * (gape * (0.40f + z * 1.6f) + off), z);
        }
        int[] rim = [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Lip(i, 0.006f), 10)))];
        var last = rows[^1];
        Vector3[] from = [.. last.Select(i => c.Points[i])];
        foreach (float f in (float[])[0.36f, 0.70f, 1])
        {
            int[] ring = f == 1 ? rim : [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Vector3.Lerp(from[i], c.Points[rim[i]], f) + (i is 3 or 9 ? default : up * (Up(i) ? 0.050f : -0.045f) * b), 12)))];
            float at = f;
            c.Join(last, ring, i => Up(i) ? (face, head) : (under, i is 3 or 8 && at < 0.5f ? chin : jaw));
            last = ring;
        }
        var gap = new Lump(H(0, -0.090f, 0.02f), H(0, -0.078f, 0.62f), V(0.118f, 0.012f) * big * b, V(0.130f, gape) * big * b, V(0.140f, gape * 1.8f) * big * b, X, 0.010f);
        _clay.Carve(gap);
        Pocket(rim, [0.12f, 0.5f, 1], (i, d) =>
        {
            var p = Lip(i, 0) - origin;
            float x = Vector3.Dot(p, X) / b / big, y = Vector3.Dot(p, up) / b / big, z = Vector3.Dot(p, ahead) / b / big / snout;
            return H(x * Geo.Lerp(0.88f, 0.55f, d), Geo.Lerp(y, Slit(0.05f) + MathF.Sign(y - Slit(z)) * 0.010f, d), Geo.Lerp(z - 0.02f, 0.02f + z * 0.12f, d));
        }, 2, 4, mouth, i => Up(i) ? head : jaw, head);
        _inside = p => Geo.Smooth(0.011f, 0.002f, gap.Distance(p)) * Geo.Smooth(0.45f * big * snout * b, 0.38f * big * snout * b, Vector3.Dot(p - origin, ahead));

        // ---------------- teeth and beak
        var Fang = Growing(Bone * 0.50f, Bone * 0.98f, 0, 0.35f);
        var random = Rng.For(_recipe.Seed, "teeth");
        Vector3 Rooted(float s, float z, float y, float way)
        {
            for (int behind = 0; behind < 8; behind++)
                for (int n = 0; n < 30; n++)
                {
                    var middle = H(0, y + way * n * 0.003f, z - behind * 0.012f);
                    if (_clay.Distance(middle) > -0.008f * b) continue;
                    var edge = Clay.Touch(_clay.Distance, middle, X * s, 0.4f * b);
                    var foot = edge - X * s * 0.018f * b;
                    if (MathF.Abs(edge.X) > 0.026f * b && _clay.Distance(foot) < -0.008f * b) return foot + up * way * 0.006f * b;
                }
            return H(s * 0.05f, y, z - 0.1f);
        }
        foreach (float s in sides)
        {
            string mark = s > 0 ? "L" : "R";
            void Row(string name, string bone, float[] sizes, float first, float way)
            {
                for (int i = 0; i < sizes.Length; i++)
                {
                    float z = first - i * 0.042f, size = sizes[i] * _spikes * random.Range(0.85f, 1.2f), out_ = random.Range(0.002f, 0.014f);
                    var foot = Rooted(s, z, Slit(z), -way);
                    Spike($"{name}tooth {i + 1} {mark}", Slot.Teeth, bone, foot, foot + up * way * 0.034f * size * b + X * s * out_ * b, foot + up * way * 0.068f * size * b + X * s * out_ * 0.6f * b - ahead * 0.012f * size * b, 0.0145f * MathF.Sqrt(size) * b, 2, 4, [10, 4, 0, 0], Fang, 1.3f);
                }
            }
            Row("", "Head", [1.30f, 0.80f, 1.10f, 0.70f, 0.90f, 0.65f], 0.330f, -1);
            Row("lower ", "Jaw", [1.45f, 0.80f, 1.15f, 0.75f, 0.90f], 0.320f, 1);
            Eye("eye " + mark, "Head", H(0, 0.044f, 0.135f), Geo.Unit(X * s * 0.88f + up * 0.20f + ahead * 0.42f), 0.0300f * _eyes * b, 0.5f * b, 0.35f, brow: 0.85f);
        }
        // The beak lies over the end of its nose and hooks down past the lower jaw.
        var Horned = Growing(Claws, Vector3.Lerp(Claws, Vector3.One, 0.22f), 4, 0.30f);
        float hook = MathF.Pow(_spikes, 0.35f);
        Vector3 bridge = H(0, 0.000f, 0.365f), point = H(0, -0.142f * hook, 0.478f);
        _hard.Add(Pieces.Spike("beak", Slot.Horn, "Head", bridge, H(0, 0.056f, 0.522f), point, 0.068f * big * b, 6, 8, [100, 48, 22, 8], Horned(bridge, point, _seed + 3), 1.5f, X, 1.02f));
        Vector3 under_ = H(0, -0.148f, 0.335f), lower = H(0, -0.122f, 0.446f);
        _hard.Add(Pieces.Spike("lower beak", Slot.Horn, "Jaw", under_, H(0, -0.176f, 0.425f), lower, 0.054f * big * b, 4, 6, [40, 20, 10, 0], Horned(under_, lower, _seed + 4), 1.3f, X, 0.70f));

        // ---------------- legs
        Vector3[][] fores = [[], []], hinds = [[], []];
        for (int side = 0; side < 2; side++)
        {
            float s = sides[side];
            string mark = s > 0 ? "L" : "R";
            Vector3 shoulder = B(s * 0.235f, 1.050f, 0.440f), elbow = new(shoulder.X + s * 0.190f * l, shoulder.Y * 0.640f, shoulder.Z - 0.170f * l), wrist = new(elbow.X + s * 0.020f, 0.225f * l, elbow.Z + 0.290f * l), paw = new(wrist.X + s * 0.01f, 0.050f, wrist.Z + 0.120f);
            fores[side] = [shoulder, elbow, wrist, paw];
            Grow(new() { Name = "arm" + mark, Bones = ["UpperArm" + mark, "LowerArm" + mark, "Hand" + mark], Parent = "Chest", Joints = fores[side], Wide = X, Sizes = [V(0.165f, 0.235f) * t * b, V(0.142f, 0.158f) * t, V(0.108f, 0.112f) * t, V(0.122f, 0.105f) * t], Rows = [2, 3, 1], End = End.Foot, Foot = V(0.140f, 0.140f) * t, Instep = 0.100f, Muscle = 0.55f, Melt = 0.13f }, Hole(rows, on + 6, s > 0 ? 4 : 8));
            Spread("arm", "Hand" + mark, paw with { Y = 0 }, V(0.185f, 0.165f) * t, 0.160f, s, mark, random, 1.62f, 0.72f);
            Vector3 hip = B(s * 0.190f, 1.010f, -0.765f), knee = new(hip.X + s * 0.185f * l, hip.Y * 0.680f, hip.Z + 0.210f * l), heel = new(knee.X + s * 0.030f, 0.315f * l, knee.Z - 0.370f * l), toe = new(heel.X + s * 0.01f, 0.050f, heel.Z + 0.150f);
            hinds[side] = [hip, knee, heel, toe];
            Grow(new() { Name = "leg" + mark, Bones = ["UpperLeg" + mark, "LowerLeg" + mark, "Foot" + mark], Parent = "Hips", Joints = hinds[side], Wide = X, Sizes = [V(0.160f, 0.265f) * t * b, V(0.136f, 0.168f) * t, V(0.098f, 0.112f) * t, V(0.115f, 0.102f) * t], Rows = [3, 3, 1], End = End.Foot, Foot = V(0.130f, 0.140f) * t, Instep = 0.100f, Muscle = 0.55f, Melt = 0.13f }, Hole(rows, on + 1, s > 0 ? 4 : 8));
            Spread("leg", "Foot" + mark, toe with { Y = 0 }, V(0.170f, 0.165f) * t, 0.140f, s, mark, random, 1.52f, 0.72f);
        }

        // ---------------- skin
        foreach (var legs in (Vector3[][][])[fores, hinds]) foreach (var j in legs)
        {
            Mark(MarkKind.Fold, j[1], j[2], 0.22f * t, 0.8f);
            Mark(MarkKind.Fold, j[2], j[3], 0.20f * t, 0.9f);
            // Hands and feet are dark.
            Mark(MarkKind.Flush, j[2], j[3] + Z * 0.25f, 0.34f * t, 0.75f);
        }
        Mark(MarkKind.Fold, N(0, 1.00f, 0.72f), N(0, 1.18f, 1.02f), 0.36f * b, 0.9f);
        for (int i = 0; i < 12; i++) Mark(MarkKind.Tender, c.Points[rim[i]], c.Points[rim[(i + 1) % 12]], 0.026f * b, 0.8f);
        _grain.AddRange([(B(0, 1.10f, 0.50f), B(0, 1.05f, -0.9f), 0.32f * b), (N(0, 1.14f, 0.55f), H(0, 0, 0.0f), 0.24f * b), (H(0, 0, 0), H(0, 0, 0.42f), 0.16f * b), (Trail(0), Trail(1), 0.16f * b)]);
        Vector3 cheek = H(0, -0.075f, 0.16f);
        var skin = new Scales
        {
            Palette = Colours.Skin, Marks = [.. _marks], Limbs = [.. _grain], Inside = _inside, Seed = _seed, Rough = _recipe["rough"], Pattern = _recipe["pattern"], Wet = _recipe["wet"], Dirt = _recipe["dirt"],
            // Cheeks and chin are pale up to its eyes.
            Plain = p => Geo.Smooth(0.30f, 0.20f, Vector3.Distance(p, cheek) / b) * Geo.Smooth(0.07f, 0.01f, Vector3.Dot(p - origin, up) / b),
        };
        _finish = skin;
        _hard.AddRange(_toes.Select(toe => toe()));

        // ---------------- spines
        var loose = Rng.For(_recipe.Seed, "quills");
        int count = 0;
        // Out of the skin at an angle around the spine, 0 above and 90 to its left, and back along the body.
        (Vector3 Foot, Vector3 Out) On(Vector3 middle, Vector3 along, float turn)
        {
            var high = Geo.Across(Y, along);
            var way = Turned2(high, along, turn);
            var foot = Clay.Touch(k.Distance, middle, way, 0.9f * b);
            return (foot, Geo.Unit(Clay.Slope(k.Distance, foot, 0.03f)));
        }
        void Blade(string bone, Vector3 foot, Vector3 out_, Vector3 behind, float length, float broad, int[] budget)
        {
            length *= quills * loose.Range(0.78f, 1.18f) * b;
            broad *= MathF.Pow(quills, 0.35f) * b;
            float stands = 0.66f + raised + loose.Range(-0.08f, 0.08f);
            Vector3 way = Geo.Unit(out_ * stands + behind), side = Geo.Unit(Vector3.Cross(way, out_));
            // Bent back a little, like a sabre.
            Vector3 root = foot - out_ * 0.060f * b - way * 0.02f * b, tip = foot + way * length, middle = Vector3.Lerp(foot, tip, 0.5f) + Geo.Across(out_, way) * length * 0.10f;
            _hard.Add(Pieces.Spike($"spine {++count}", Slot.Horn, bone, root, middle, tip, broad, 3, 4, budget, new Quill { Root = root, Tip = tip, Bright = Colours.Shell, Dark = Colours.ShellTip, Seed = _seed + (uint)count }, 0.95f, side, 0.42f));
        }
        void Hinge(string bone, string parent, Vector3 foot, Vector3 out_, Vector3 behind) => _bones.Add(bone, parent, foot - out_ * 0.02f * b, foot + Geo.Unit(out_ * 0.45f + behind) * 0.30f * b);

        // The mane: five rows from its brow to its shoulders, the longest behind the skull.
        (Vector3 Middle, Vector3 Along, string Parent, float Long, float Broad)[] mane =
        [
            (H(0, 0.02f, 0.045f), ahead, "Head", 0.34f, 0.034f), (H(0, 0.01f, -0.085f), ahead, "Head", 0.66f, 0.046f), (N(0, 1.375f, 1.090f), Geo.Unit(N(0, 1.38f, 1.12f) - N(0, 1.27f, 0.90f)), "Neck", 0.78f, 0.052f),
            (N(0, 1.290f, 0.930f), Geo.Unit(N(0, 1.38f, 1.12f) - N(0, 1.20f, 0.76f)), "Neck", 0.72f, 0.052f), (N(0, 1.200f, 0.750f), Geo.Unit(N(0, 1.32f, 1.0f) - N(0, 1.12f, 0.58f)), "Neck", 0.60f, 0.048f),
        ];
        for (int i = 0; i < Mane; i++)
        {
            var (middle, along, parent, length, broad) = mane[i];
            foreach (int side in (int[])[0, 1, -1])
            {
                string bone = $"Quill{i + 1}{(side == 0 ? "" : side > 0 ? "L" : "R")}";
                // Every second row sits in the gaps of the one before.
                float shift = i % 2 * 11;
                float[] turns = side == 0 ? i % 2 == 0 ? [-24, 0, 24] : [-13, 13] : [(44 - shift * 0.5f) * side, (68 - shift * 0.5f) * side, (94 - shift * 0.5f) * side];
                var (hinge, lifts) = On(middle, along, side * 66);
                Hinge(bone, parent, hinge, lifts, -along);
                foreach (float turn in turns)
                {
                    float beside = MathF.Abs(turn) / 90;
                    var (foot, out_) = On(middle + along * loose.Range(-0.02f, 0.02f) * b, along, turn + loose.Range(-4f, 4f));
                    Blade(bone, foot, out_, Geo.Unit(-along - Y * 0.20f * beside), length * Geo.Lerp(1, 0.52f, beside), broad * Geo.Lerp(1, 0.78f, beside), [24, 12, 6, side == 0 ? 2 : 0]);
                }
            }
        }
        // Along the back in threes, shorter and shorter.
        string[] holds = ["Chest", "Chest", "Spine", "Spine", "Hips", "Hips", "Hips", "Hips"];
        for (int i = 0; i < Ridge; i++)
        {
            float z = 0.49f - i * 0.185f, length = Geo.Lerp(0.52f, 0.36f, i / 7f);
            string bone = $"Quill{Mane + 1 + i}";
            var (hinge, lifts) = On(B(0, 1.08f, z), Z, 0);
            Hinge(bone, holds[i], hinge, lifts, -Z);
            foreach (float turn in (float[])[0, 26, -26])
            {
                var (foot, out_) = On(B(0, 1.06f, z - MathF.Abs(turn) * 0.0010f), Z, turn);
                Blade(bone, foot, out_, -Z, length * (turn == 0 ? 1 : 0.66f), turn == 0 ? 0.044f : 0.034f, [20, 10, 6, turn == 0 ? 2 : 0]);
            }
        }
        // And down the tail, which carries them as they are.
        for (int i = 0; i < 13; i++)
        {
            float f = (i + 0.4f) / 13, length = Geo.Lerp(0.34f, 0.26f, f);
            int bone = Math.Min(VardikTail, 1 + (int)(f * VardikTail));
            foreach (float turn in i % 2 == 0 && i < 10 ? (float[])[24, -24] : [0])
            {
                var (foot, out_) = On(Trail(f), -Trailing(f), turn);
                Blade($"Tail{bone}", foot, out_, Trailing(f), length * (turn == 0 ? 1 : 0.8f), 0.034f - 0.010f * f, [16, 8, 4, 0]);
            }
        }
        // A beard behind its jaw.
        foreach (float s in sides) for (int i = 0; i < 4; i++)
        {
            var (foot, out_) = On(H(0, -0.01f, -0.03f - 0.035f * i), ahead, s * (118 + 13 * i));
            Blade("Head", foot, out_, Geo.Unit(-ahead * 0.7f - up * 0.9f), 0.20f - 0.018f * i, 0.020f, [10, 6, 0, 0]);
        }

        _care = p => 1 + 1.9f * (1 - Geo.Smooth(0.28f, 0.50f, Vector3.Distance(p, H(0, -0.05f, 0.18f)) / b));
        _budget = [2250, 960, 350, 110];
        (_landmarks["nose"], _landmarks["back"]) = (H(0, 0.02f, 0.47f), B(0, 1.45f, 0));

        static Vector3 Turned2(Vector3 high, Vector3 along, float degrees) => Vector3.Transform(high, Quaternion.CreateFromAxisAngle(along, -degrees * MathF.PI / 180));
    }

    /// <summary>The three kinds of vardik, and everything between two of them.</summary>
    private Look Kinds(Look red)
    {
        float coat = Math.Clamp(_recipe["coat"], -2, 2), much = MathF.Abs(coat);
        if (much == 0) return red;
        Look other = coat < 0
            ? new(new(Geo.Rgb(0x35332B), Geo.Rgb(0x8F8568), Geo.Rgb(0xB0A47F), red.Skin.Flush, red.Skin.Crease, Geo.Rgb(0xD9A01E)), Geo.Rgb(0xE0A91F), Geo.Rgb(0x3A2C12), red.Light, red.Hot)
            : new(new(Geo.Rgb(0x38434F), Geo.Rgb(0x8B9090), Geo.Rgb(0xA9ABA4), red.Skin.Flush, red.Skin.Crease, Geo.Rgb(0x7E9DBB)), Geo.Rgb(0x8FAECB), Geo.Rgb(0x27313D), red.Light, red.Hot);
        Vector3 Mix(Vector3 a, Vector3 z) => Vector3.Clamp(Vector3.Lerp(a, z, much), new(0.01f), new(0.97f));
        var (s, o) = (red.Skin, other.Skin);
        return red with { Skin = new(Mix(s.Back, o.Back), Mix(s.Side, o.Side), Mix(s.Belly, o.Belly), s.Flush, s.Crease, Mix(s.Spot, o.Spot)), Shell = Mix(red.Shell, other.Shell), ShellTip = Mix(red.ShellTip, other.ShellTip) };
    }
}

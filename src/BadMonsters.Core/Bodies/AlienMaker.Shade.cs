using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The hound of the shade herd, in metres of a sculpture about 1.5 metres tall at the back: a back like a bow, a deep chest over no
/// waist at all, long thin legs, and a head that hangs lower than its shoulders.
/// </summary>
internal sealed partial class AlienMaker
{
    private void Shade()
    {
        // No two of a herd are alike. Seed 1 is the design itself.
        var own = Rng.For(_recipe.Seed, "herd");
        float Vary(float by) { float v = own.Signed() * by; return _recipe.Seed == 1 ? 0 : v; }
        float arch = 0.050f + (_recipe["arch"] + Vary(0.95f)) * 0.085f, waist = MathF.Pow(1.22f, _recipe["waist"] + Vary(0.95f)), ribbed = MathF.Pow(2.2f, _recipe["ribs"] + Vary(0.76f)), reach = (_recipe["neck"] + Vary(0.95f)) * 0.14f, carry = (_recipe["carry"] + Vary(0.95f)) * 0.17f;
        float mane = MathF.Pow(1.7f, _recipe["mane"] + Vary(1.14f)), strands = MathF.Pow(1.7f, _recipe["tuft"] + Vary(0.7f)), trail = 1.30f * MathF.Pow(1.4f, _recipe["tail"] + Vary(0.25f));
        // Some have lost half an ear, and not to an accident.
        float whole = MathF.Pow(1.6f, _recipe["ears"] + Vary(0.76f)), left = Vary(1) > 0.55f ? 0.5f : 1, right = Vary(1) > 0.7f ? 0.55f : 1;

        float b = _body, t = _thick, l = _long, m = _mouthSize, rise = (l - 1) * 1.00f + (b - 1) * 0.35f;
        float[] sides = [1, -1];
        Vector3 B(float x, float y, float z) => new(x * b, 1.15f + rise + (y + arch * MathF.Exp(-MathF.Pow((z + 0.02f) / 0.42f, 2)) - 1.15f) * b, z * b);
        Vector2 S(float w, float h) => V(w, h) * b;
        // A place on its neck: the further ahead, the more it goes with the head.
        Vector3 N(float x, float y, float z) { float with = Geo.Clamp01((z - 0.48f) / 0.56f); return B(x, y + carry * with, z + reach * with); }
        // 0 is where the tail leaves the rump, 1 where it frays.
        Vector3 Trail(float f) => B(0, 1.12f - 0.72f * f + 0.34f * f * f, -0.86f) - Z * f * trail * b;
        Vector3 Trailing(float f) => Geo.Unit(Trail(f + 0.02f) - Trail(f - 0.02f));
        Vector2 Girth(float f) => S(Geo.Lerp(0.078f, 0.024f, MathF.Pow(f, 0.62f)), Geo.Lerp(0.090f, 0.024f, MathF.Pow(f, 0.62f)));

        // ---------------- trunk
        var k = _clay.Limb("trunk");
        k.Tube(B(0, 1.110f, -0.80f), B(0, 1.205f, -0.30f), S(0.120f, 0.140f), S(0.140f, 0.150f), S(0.128f * waist, 0.140f * waist), X, 0.10f, Y * 0.02f);
        k.Tube(B(0, 1.205f, -0.34f), B(0, 1.210f, 0.10f), S(0.126f * waist, 0.140f * waist), S(0.158f, 0.190f), S(0.190f, 0.255f), X, 0.14f);
        k.Tube(B(0, 1.205f, 0.06f), B(0, 1.175f, 0.50f), S(0.185f, 0.250f), S(0.200f, 0.275f), S(0.155f, 0.205f), X, 0.14f);
        k.Tube(B(0, 1.40f, 0.34f), B(0, 1.27f, -0.55f), S(0.070f, 0.075f), S(0.062f, 0.075f), S(0.060f, 0.060f), X, 0.12f, Y * 0.055f * b);
        k.Tube(N(0, 1.240f, 0.48f), N(0, 1.120f, 1.02f), S(0.140f, 0.180f), S(0.098f, 0.120f), S(0.080f, 0.088f), X, 0.12f, Y * 0.035f);
        for (int i = 0; i < ShadeTail; i++) k.Tube(Trail(i / (float)ShadeTail), Trail((i + 1f) / ShadeTail), Girth(i / (float)ShadeTail), Girth((i + 0.5f) / ShadeTail), Girth((i + 1f) / ShadeTail), X, i == 0 ? 0.10f : 0.03f);
        foreach (float s in sides)
        {
            // Shoulder blade, hip bone, haunch, and the two cords under its neck.
            k.Tube(B(s * 0.085f, 1.455f, 0.27f), B(s * 0.185f, 1.13f, 0.44f), S(0.042f, 0.070f), S(0.056f, 0.110f), S(0.062f, 0.095f), X, 0.06f, X * s * 0.030f * b);
            k.Tube(B(s * 0.060f, 1.235f, -0.52f), B(s * 0.135f, 1.150f, -0.74f), 0.034f * b, 0.042f * b, 0.040f * b, 0.05f);
            k.Oval(B(s * 0.115f, 1.060f, -0.66f), new Vector3(0.090f, 0.165f, 0.150f) * b, 0.09f);
            k.Tube(B(s * 0.070f, 1.00f, 0.60f), N(s * 0.045f, 1.03f, 0.98f), 0.036f * b, 0.034f * b, 0.026f * b, 0.05f);
            // Ribs: from the spine back and down.
            for (int i = 0; i < 7; i++)
            {
                float z = 0.36f - i * 0.082f, low = 0.985f + 0.030f * MathF.Max(0, i - 2);
                var top = Clay.Touch(k.Distance, B(0, 1.34f, z), X * s, 0.6f * b);
                var side = Clay.Touch(k.Distance, B(0, 1.17f, z - 0.045f), X * s, 0.6f * b);
                var foot = Clay.Touch(k.Distance, B(0, low + 0.05f, z - 0.055f), X * s, 0.6f * b);
                float r = 0.0135f * b, out_ = (0.0050f * ribbed - 0.0045f) * b;
                k.Tube(top + X * s * (out_ - r), side + X * s * (out_ - r), r * 0.7f, r, r, 0.016f);
                k.Tube(side + X * s * (out_ - r), foot + X * s * (out_ - r), r, r, r * 0.6f, 0.016f);
            }
        }

        // ---------------- head: a long skull with a hook for a nose
        const float big = 1.16f, snout = 1.20f;
        Vector3 origin = N(0, 1.065f, 1.10f), ahead = Geo.Unit(new(0, -0.36f, 0.933f)), up = Geo.Unit(new(0, 0.933f, 0.36f));
        Vector3 H(float x, float y, float z) => origin + (X * x + up * y + ahead * z * snout) * big * b;
        k.Oval(H(0, 0.030f, 0.01f), new Vector3(0.104f, 0.100f, 0.165f) * big * b, 0.06f);
        k.Tube(H(0, 0.040f, 0.08f), H(0, -0.012f, 0.415f), S(0.088f, 0.078f) * big, S(0.064f, 0.060f) * big, S(0.050f, 0.048f) * big, X, 0.05f);
        k.Oval(H(0, 0.018f, 0.428f), new Vector3(0.040f, 0.036f, 0.036f) * big * b, 0.025f);
        k.Tube(H(0, -0.112f, -0.01f), H(0, -0.190f, 0.415f), S(0.080f, 0.036f) * big, S(0.062f, 0.036f) * big, S(0.044f, 0.032f) * big, X, 0.012f);
        foreach (float s in sides)
        {
            // Jaw muscle, cheekbone, the ridge from brow to nose, and a nostril.
            k.Oval(H(s * 0.074f, -0.040f, 0.02f), new Vector3(0.042f, 0.070f, 0.080f) * big * b, 0.03f);
            k.Tube(H(s * 0.108f, -0.014f, 0.02f), H(s * 0.060f, -0.030f, 0.23f), 0.018f * big * b, 0.021f * big * b, 0.014f * big * b, 0.02f);
            k.Tube(H(s * 0.030f, 0.050f, 0.37f), H(s * 0.082f, 0.100f, 0.10f), 0.014f * big * b, 0.021f * big * b, 0.024f * big * b, 0.015f);
            k.Add(new(H(s * 0.030f, 0.030f, 0.445f), H(s * 0.046f, 0.022f, 0.425f), V(0.010f) * b, V(0.011f) * b, V(0.008f) * b, X, 0.008f, cut: true));
        }

        _bones.Add("Hips", "Root", B(0, 1.13f, -0.66f), B(0, 1.20f, -0.32f));
        _bones.Add("Spine", "Hips", B(0, 1.20f, -0.32f), B(0, 1.22f, 0.04f));
        _bones.Add("Chest", "Spine", B(0, 1.22f, 0.04f), B(0, 1.20f, 0.48f));
        _bones.Add("Neck", "Chest", N(0, 1.20f, 0.56f), N(0, 1.10f, 0.98f));
        _bones.Add("Head", "Neck", N(0, 1.10f, 1.00f), H(0, 0, 0.42f));
        _bones.Add("Jaw", "Head", H(0, -0.070f, -0.03f), H(0, -0.130f, 0.40f));
        for (int i = 0; i < ShadeTail; i++) _bones.Add($"Tail{i + 1}", i == 0 ? "Hips" : $"Tail{i}", Trail(i == 0 ? 0.02f : i / (float)ShadeTail), Trail((i + 1f) / ShadeTail));
        int tail = Zone("tail", ["Hips", .. Enumerable.Range(1, ShadeTail).Select(i => $"Tail{i}")]), hips = Zone("hips", "Hips"), loin = Zone("waist", "Hips", "Spine"), chest = Zone("chest", "Spine", "Chest"), collar = Zone("collar", "Chest", "Neck"), neck = Zone("neck", "Neck", "Head"), head = Zone("head", "Head"), jaw = Zone("jaw", "Jaw"), chin = Zone("chin", "Head", "Jaw");

        // Rings from the tail to the skull, 12 points each; 0 looks up, 3 to the left, 6 down.
        var c = _cage;
        float[] links = [0.97f, 0.84f, 0.70f, 0.55f, 0.40f, 0.25f, 0.11f];
        int on = links.Length;
        (float Y, float Z, float Lean)[] spots =
        [
            (1.100f, -0.845f, -0.3f), (1.110f, -0.765f, -0.15f), (1.120f, -0.645f, 0), (1.160f, -0.500f, 0), (1.200f, -0.300f, 0), (1.215f, -0.080f, 0), (1.215f, 0.160f, 0), (1.200f, 0.355f, 0),
            (1.205f, 0.530f, 0.02f), (1.205f, 0.650f, 0.10f), (1.175f, 0.780f, 0.20f), (1.140f, 0.900f, 0.28f), (1.100f, 1.010f, 0.34f), (1.070f, 1.110f, 0.36f),
        ];
        int[][] rows = [.. links.Select(f => c.Ring(Trail(f), Geo.Unit(Vector3.Cross(X, Trailing(f))) is var u && u.Y < 0 ? -u : u, X, Pieces.Around(12), k.Distance, 1.0f * b)), .. spots.Select(p => c.Ring(N(0, p.Y, p.Z), new(0, MathF.Cos(p.Lean), MathF.Sin(p.Lean)), X, Pieces.Around(12), k.Distance, 1.0f * b))];
        int back = c.Chart("back", 0.9f), belly = c.Chart("belly", 0.8f), whip = c.Chart("tail", 0.7f), lash = c.Chart("under the tail", 0.6f), ruff = c.Chart("neck", 1.0f), throat = c.Chart("throat", 0.9f), face = c.Chart("face", 1.9f, true), under = c.Chart("lower jaw", 1.6f, true), mouth = c.Chart("mouth", 1.0f);
        bool Up(int i) => i is < 3 or >= 9;
        Shell(rows, [(on + 2, 4), (on + 2, 8), (on + 7, 4), (on + 7, 8)], (r, i) => r < on ? Up(i) ? whip : lash : r < on + 8 ? Up(i) ? back : belly : r < on + 11 ? Up(i) ? ruff : throat : Up(i) ? face : under, 0,
            (r, _) => (r - on) switch { < 0 => tail, < 3 => hips, < 5 => loin, < 8 => chest, < 9 => collar, < 11 => neck, _ => head });
        Pieces.Close(c, [.. Enumerable.Range(0, 12).Select(i => rows[0][(i + 3) % 12])], whip, tail);

        // ---------------- mouth: a slit back to under its eyes
        float gape = 0.040f * m;
        float Slit(float z) => Geo.Lerp(-0.084f, -0.078f, z / 0.45f);
        Vector3 Lip(int i, float off)
        {
            var (x, z) = (i % 6 is 0 ? 6 : i % 6 == 3 ? 3 : i % 6 is 1 or 5 ? 1 : 2) switch { 6 => (0f, i == 0 ? 0.478f : 0.474f), 1 => (0.046f, 0.446f), 2 => (0.066f, 0.285f), _ => (0.110f, 0.060f) };
            float side = i is > 0 and < 6 ? 1 : i is > 6 ? -1 : 0, way = i is 3 or 9 ? 0 : Up(i) ? 1 : -1;
            return H(side * x, Slit(z) + way * (gape * (0.35f + z * (Up(i) ? 1.5f : 3.0f)) + off), z);
        }
        int[] rim = [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Lip(i, 0.006f), 10)))];
        var last = rows[^1];
        Vector3[] from = [.. last.Select(i => c.Points[i])];
        foreach (float f in (float[])[0.36f, 0.70f, 1])
        {
            int[] ring = f == 1 ? rim : [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Vector3.Lerp(from[i], c.Points[rim[i]], f) + (i is 3 or 9 ? default : up * (Up(i) ? 0.040f : -0.035f) * b), 12)))];
            float at = f;
            c.Join(last, ring, i => Up(i) ? (face, head) : (under, i is 3 or 8 && at < 0.5f ? chin : jaw));
            last = ring;
        }
        var gap = new Lump(H(0, -0.081f, 0.04f), H(0, -0.105f, 0.62f), V(0.095f, 0.012f) * big * b, V(0.110f, gape) * big * b, V(0.120f, gape * 2.1f) * big * b, X, 0.010f);
        _clay.Carve(gap);
        Pocket(rim, [0.12f, 0.5f, 1], (i, d) =>
        {
            var p = Lip(i, 0) - origin;
            float x = Vector3.Dot(p, X) / b / big, y = Vector3.Dot(p, up) / b / big, z = Vector3.Dot(p, ahead) / b / big / snout;
            return H(x * Geo.Lerp(0.88f, 0.55f, d), Geo.Lerp(y, Slit(0.05f) + MathF.Sign(y - Slit(z)) * 0.009f, d), Geo.Lerp(z - 0.02f, 0.03f + z * 0.12f, d));
        }, 2, 4, mouth, i => Up(i) ? head : jaw, head);
        _inside = p => Geo.Smooth(0.011f, 0.002f, gap.Distance(p)) * Geo.Smooth(0.50f * big * snout * b, 0.44f * big * snout * b, Vector3.Dot(p - origin, ahead));

        // ---------------- teeth: needles, each from its own side of the slit
        var Fang = Growing(Bone * 0.45f, Bone * 0.95f, 0, 0.35f);
        var random = Rng.For(_recipe.Seed, "teeth");
        // Goes up or down from the slit until there is a gum, and out to its edge. Further back if there is none.
        Vector3 Rooted(float s, float z, float y, float way)
        {
            for (int behind = 0; behind < 8; behind++)
                for (int n = 0; n < 30; n++)
                {
                    var middle = H(0, y + way * n * 0.003f, z - behind * 0.012f);
                    if (_clay.Distance(middle) > -0.007f * b) continue;
                    var edge = Clay.Touch(_clay.Distance, middle, X * s, 0.4f * b);
                    var foot = edge - X * s * 0.014f * b;
                    if (MathF.Abs(edge.X) > 0.020f * b && _clay.Distance(foot) < -0.007f * b) return foot + up * way * 0.005f * b;
                }
            return H(s * 0.04f, y, z - 0.1f);
        }
        foreach (float s in sides)
        {
            string mark = s > 0 ? "L" : "R";
            void Row(string name, string bone, float[] sizes, float first, float way)
            {
                for (int i = 0; i < sizes.Length; i++)
                {
                    float z = first - i * 0.040f, size = sizes[i] * _spikes * random.Range(0.85f, 1.2f), out_ = random.Range(0.002f, 0.014f);
                    var foot = Rooted(s, z, Slit(z), -way);
                    Spike($"{name}tooth {i + 1} {mark}", Slot.Teeth, bone, foot, foot + up * way * 0.036f * size * b + X * s * out_ * b + ahead * 0.006f * size * b, foot + up * way * 0.074f * size * b + X * s * out_ * 0.6f * b - ahead * 0.012f * size * b, 0.0120f * MathF.Sqrt(size) * b, 2, 4, [10, 4, 0, 0], Fang, 1.3f);
                }
            }
            Row("", "Head", [0.75f, 1.60f, 0.85f, 1.30f, 0.75f, 1.05f, 0.65f], 0.345f, -1);
            Row("lower ", "Jaw", [0.95f, 1.75f, 0.80f, 1.20f, 0.75f, 0.90f], 0.318f, 1);
            Eye("eye " + mark, "Head", H(0, 0.036f, 0.158f), Geo.Unit(X * s * 0.84f + up * 0.24f + ahead * 0.48f), 0.0230f * _eyes * b, 0.4f * b, 0.35f, brow: 0.75f);
        }

        // ---------------- skin, before anything that wears it
        Legs(out var hinds, out var fores);
        void Legs(out Vector3[][] hind, out Vector3[][] fore)
        {
            (hind, fore) = ([[], []], [[], []]);
            for (int side = 0; side < 2; side++)
            {
                float s = sides[side];
                string mark = s > 0 ? "L" : "R";
                Vector3 shoulder = B(s * 0.175f, 1.130f, 0.415f), elbow = new(shoulder.X + s * 0.100f, shoulder.Y * 0.665f, shoulder.Z - 0.190f * l), wrist = new(elbow.X + s * 0.035f, 0.225f * l, elbow.Z + 0.200f * l), paw = new(wrist.X + s * 0.01f, 0.045f, wrist.Z + 0.125f);
                fore[side] = [shoulder, elbow, wrist, paw];
                Grow(new() { Name = "arm" + mark, Bones = ["UpperArm" + mark, "LowerArm" + mark, "Hand" + mark], Parent = "Chest", Joints = fore[side], Wide = X, Sizes = [V(0.092f, 0.140f) * t * b, V(0.066f, 0.078f) * t, V(0.056f, 0.060f) * t, V(0.072f, 0.062f) * t], Rows = [2, 3, 1], End = End.Foot, Foot = V(0.080f, 0.092f) * t, Instep = 0.075f, Muscle = 0.62f, Melt = 0.11f }, Hole(rows, on + 7, s > 0 ? 4 : 8));
                Spread("arm", "Hand" + mark, paw with { Y = 0 }, V(0.092f, 0.110f) * t, 0.140f, s, mark, random);
                Vector3 hip = B(s * 0.125f, 1.090f, -0.655f), knee = new(hip.X + s * 0.110f, hip.Y * 0.690f, hip.Z + 0.235f * l), heel = new(knee.X + s * 0.020f, 0.345f * l, knee.Z - 0.400f * l), toe = new(heel.X + s * 0.01f, 0.045f, heel.Z + 0.150f);
                hind[side] = [hip, knee, heel, toe];
                Grow(new() { Name = "leg" + mark, Bones = ["UpperLeg" + mark, "LowerLeg" + mark, "Foot" + mark], Parent = "Hips", Joints = hind[side], Wide = X, Sizes = [V(0.088f, 0.170f) * t * b, V(0.066f, 0.088f) * t, V(0.046f, 0.058f) * t, V(0.066f, 0.060f) * t], Rows = [3, 3, 2], End = End.Foot, Foot = V(0.072f, 0.092f) * t, Instep = 0.075f, Muscle = 0.62f, Melt = 0.11f }, Hole(rows, on + 2, s > 0 ? 4 : 8));
                Spread("leg", "Foot" + mark, toe with { Y = 0 }, V(0.084f, 0.110f) * t, 0.122f, s, mark, random);
                // Knobs where there is only skin over the joint, and the cord behind its heel.
                _clay["arm" + mark].Ball(elbow - Z * 0.030f, 0.050f * t, 0.05f).Ball(wrist + Z * 0.012f, 0.052f * t, 0.04f);
                _clay["leg" + mark].Ball(knee + Z * 0.030f, 0.056f * t, 0.05f).Tube(Vector3.Lerp(knee, heel, 0.40f) - Z * 0.045f * t, heel - Z * 0.040f * t + Y * 0.015f, 0.014f * t, 0.016f * t, 0.026f * t, 0.03f);
            }
        }
        foreach (var legs in (Vector3[][][])[fores, hinds]) foreach (var j in legs)
        {
            Mark(MarkKind.Fold, j[1], j[2], 0.13f * t, 0.8f);
            Mark(MarkKind.Fold, j[2], j[3], 0.11f * t, 0.9f);
            Mark(MarkKind.Flush, j[2], j[3] + Z * 0.16f, 0.20f * t, 0.75f);
            Mark(MarkKind.Raw, Vector3.Lerp(j[0], j[1], 0.45f), Vector3.Lerp(j[1], j[2], 0.35f), 0.08f * t, 0.30f);
        }
        _grain.AddRange([(B(0, 1.30f, 0.45f), B(0, 1.22f, -0.75f), 0.26f * b), (N(0, 1.20f, 0.5f), H(0, 0, -0.05f), 0.19f * b), (H(0, -0.02f, 0), H(0, -0.03f, 0.42f), 0.13f * b), (Trail(0), Trail(1), 0.10f * b)]);
        for (int i = 0; i < 12; i++) Mark(MarkKind.Tender, c.Points[rim[i]], c.Points[rim[(i + 1) % 12]], 0.026f * b, 0.9f);
        Mark(MarkKind.Flush, H(0, -0.05f, 0.44f), H(0, -0.05f, 0.05f), 0.15f * b, 0.65f);
        Mark(MarkKind.Flush, B(0, 1.45f, 0.40f), B(0, 1.28f, -0.60f), 0.13f * b, 0.7f);
        Mark(MarkKind.Flush, N(0, 1.28f, 0.60f), N(0, 1.20f, 0.98f), 0.12f * b, 0.6f);
        // Somebody has fought back. On every one of them somewhere else.
        var fights = Rng.For(_recipe.Seed, "fights");
        for (int i = 0; i < 5; i++)
        {
            float s = sides[i % 2], z = fights.Range(-0.60f, 0.42f), y = fights.Range(1.08f, 1.32f);
            Vector3 hurt = Clay.Touch(k.Distance, B(0, y, z), X * s, 0.6f * b);
            Mark(MarkKind.Raw, hurt, hurt + new Vector3(0, fights.Range(-0.16f, 0.02f), fights.Range(-0.14f, 0.14f)) * b, fights.Range(0.05f, 0.09f) * b, 0.8f);
        }
        var skin = new Starved { Palette = Colours.Skin, Marks = [.. _marks], Grain = [.. _grain], Inside = _inside, Seed = _seed, Rough = _recipe["rough"], Raw = _recipe["raw"], Wet = _recipe["wet"], Dirt = _recipe["dirt"] };
        _finish = skin;
        _hard.AddRange(_toes.Select(toe => toe()));

        // ---------------- a row of hooks from its skull to its tail
        for (int i = 0; i < Hooks; i++)
        {
            float f = i / (Hooks - 1f), z = Geo.Lerp(0.95f, -0.84f, f), high = (0.070f + 0.125f * MathF.Pow(MathF.Max(0, MathF.Sin(MathF.PI * MathF.Pow(f, 0.85f))), 0.8f)) * (i % 2 == 0 ? 1 : 0.78f) * random.Range(0.90f, 1.12f) * mane * MathF.Sqrt(_spikes);
            Vector3 foot = Clay.Touch(k.Distance, N(0, 1.15f, z), Y, 1.0f * b), out_ = Geo.Unit(Clay.Slope(k.Distance, foot, 0.04f)) with { X = 0 };
            string bone = z > 0.58f ? "Neck" : z > 0.06f ? "Chest" : z > -0.32f ? "Spine" : "Hips";
            _hard.Add(Pieces.Spike($"hook {i + 1}", Slot.Horn, bone, foot - out_ * 0.030f * b, foot + (out_ * 0.72f - Z * 0.12f) * high * b, foot + (out_ * 0.98f - Z * 0.92f) * high * b, (0.024f + 0.25f * high) * b, 3, 4, [18, 10, 6, 0],
                Growing(Colours.Shell, Colours.ShellTip, 2, 0.5f)(foot, foot + (out_ - Z * 0.9f) * high * b, _seed + (uint)i), 1.1f, Z, 0.34f));
        }

        // ---------------- loose ends: everything here wears the skin of the body
        Vector3 end = Trail(1), wake = Trailing(1);
        for (int i = 0; i < 7; i++)
        {
            // Two behind each other, so that it is frayed and not a fan.
            float turn = (i - 3) * 0.30f, length = (i % 2 == 0 ? 0.48f : 0.66f) * strands * random.Range(0.85f, 1.2f) * b;
            Vector3 start = Trail(0.84f + 0.03f * (i % 4)) - wake * 0.03f * b, way = Geo.Unit(wake + X * MathF.Sin(turn) * 0.55f + Y * (MathF.Cos(turn * 2.2f) * 0.30f - 0.10f));
            Shred($"strand {i + 1}", $"Tail{ShadeTail}", start, start + way * length * 0.5f, start + Geo.Unit(way - Y * 0.35f) * length, 0.056f, X, [20, 10, 6, 4], 3, 0.45f);
        }
        foreach (float s in sides)
        {
            string mark = s > 0 ? "L" : "R";
            int side = s > 0 ? 0 : 1;
            Vector3 elbow = fores[side][1], heel = hinds[side][2];
            for (int i = 0; i < 2; i++) { Vector3 at = elbow + new Vector3(0, -0.02f - i * 0.09f, -0.055f * t); Shred($"elbow shred {i + 1} {mark}", "LowerArm" + mark, at + Z * 0.025f, at - Z * 0.035f, at + new Vector3(s * 0.01f, 0.01f - i * 0.03f, -0.085f + i * 0.02f), 0.024f, Y, [8, 4, 0, 0]); }
            Vector3 spur = heel - Z * 0.045f * t;
            Shred($"heel shred {mark}", "Foot" + mark, spur + Z * 0.03f, spur - Z * 0.03f + Y * 0.01f, spur + new Vector3(0, 0.045f, -0.085f), 0.024f, Y, [8, 4, 0, 0]);
            // A fringe behind its jaw.
            for (int i = 0; i < 3; i++)
            {
                Vector3 at = OnSkin(H(s * 0.12f, 0.010f - i * 0.055f, -0.06f), "trunk"), way = Geo.Unit(X * s * 0.45f - ahead - up * (0.10f + 0.22f * i));
                Shred($"cheek shred {i + 1} {mark}", "Head", at - way * 0.025f * b, at + way * 0.055f * b, at + way * (0.120f - 0.018f * i) * b, 0.022f, up, [10, 4, 0, 0]);
            }
            // Ears like those of a bat, laid back. They have bones: one sees on them what it thinks.
            float length = 0.315f * whole * (s > 0 ? left : right) * b;
            Vector3 root = Clay.Settle(k.Distance, H(s * 0.078f, 0.110f, -0.055f), 12), aim = Geo.Unit(X * s * 0.46f + up * 0.50f - ahead * 0.95f), flat = Geo.Across(X * 0.55f + ahead * s * 0.75f, aim);
            _bones.Add("Ear" + mark, "Head", root, root + aim * length);
            _hard.Add(Pieces.Spike("ear " + mark, Slot.Skin, "Ear" + mark, root - aim * 0.030f * b, root + aim * length * 0.52f + up * 0.020f * b, root + aim * length, 0.082f * b * MathF.Sqrt(whole), 4, 6, [40, 20, 10, 4], skin, 1.3f, flat, 0.26f));
        }
        // And under its chin.
        for (int i = 0; i < 3; i++)
        {
            Vector3 at = Clay.Touch(k.Distance, H((i - 1) * 0.022f, -0.13f, 0.315f - (i == 1 ? 0 : 0.03f)), -up, 0.3f * b);
            Shred($"chin shred {i + 1}", "Jaw", at + up * 0.02f * b, at - up * 0.045f * b, at + ((i - 1) * 0.02f * X - up * (i == 1 ? 0.125f : 0.085f) + ahead * 0.030f) * b, 0.020f, X, [12, 6, 0, 0]);
        }

        _care = p => 1 + 2.0f * (1 - Geo.Smooth(0.24f, 0.42f, Vector3.Distance(p, H(0, -0.05f, 0.20f)) / b));
        _budget = [2300, 980, 360, 110];
        (_landmarks["nose"], _landmarks["back"]) = (H(0, 0.02f, 0.46f), B(0, 1.5f, 0));
    }

    /// <summary>Long toes, spread wide, each with a hook.</summary>
    /// <param name="foot">Half the width and half the length of the foot they stand on.</param>
    private void Spread(string name, string bone, Vector3 end, Vector2 foot, float claw, float s, string mark, Rng random, float fine = 1, float shorter = 1)
    {
        float t = _thick * fine;
        var limb = _clay[name + mark];
        for (int i = 0; i < 4; i++)
        {
            int i_ = i;
            float off = i - 1.5f, turn = off * 21 + s * 5, len = claw * _spikes * random.Range(0.88f, 1.15f) * (i is 1 or 2 ? 1 : 0.85f), longer = (i is 1 or 2 ? 1.15f : 0.9f) * shorter;
            Vector3 way = Turned(Z, turn), root = end + new Vector3(off * 0.44f * foot.X, 0.062f * t, foot.Y * 0.35f), knuckle = root + way * 0.095f * longer * t + Y * 0.010f * t, toe = knuckle + way * 0.070f * longer * t - Y * 0.040f * t;
            // Too thin for the cage of the leg, so each is a piece of its own. Its root lies in the paw.
            limb.Ball(root, 0.040f * t, 0.03f);
            _toes.Add(() => Pieces.Spike($"{name} toe {i_ + 1} {mark}", Slot.Skin, bone, root - way * 0.01f, knuckle + Y * 0.030f * t, toe + way * 0.030f * t, 0.041f * t, 3, 5, [22, 12, 6, 0], _finish!, 0.9f));
            Spike($"{name} claw {i + 1} {mark}", Slot.Claws, bone, toe - way * 0.035f * t + Y * 0.008f * t, toe + way * len * 0.55f + Y * (0.020f + len * 0.16f), (toe + way * len) with { Y = 0.006f }, 0.025f * t, 3, 4, [14, 8, 4, 0], _recipe.Take == "vardik" ? Growing(Claws, Vector3.Lerp(Claws, Vector3.One, 0.22f), 3, 0.3f) : Growing(Colours.Shell * 0.8f, Colours.ShellTip, 3, 0.4f), 1);
        }
    }

    /// <summary>A strip of torn skin.</summary>
    private void Shred(string name, string bone, Vector3 at, Vector3 middle, Vector3 tip, float broad, Vector3 across, int[] budget, int cuts = 2, float thin = 0.36f)
        => _hard.Add(Pieces.Spike(name, Slot.Skin, bone, at, middle, tip, broad * _body, cuts, 4, budget, Growing(Colours.Skin.Back * 0.9f, Colours.Shell, 0, 0.8f)(at, tip, _seed + (uint)(name.Length * 5 + name[^1])), 0.9f, across, thin));

    /// <summary>Every one of a herd has its own shade of it: brown, slate, dark blue, nearly black or nearly white. Seed 1 is the design.</summary>
    private Look Coat(Look look)
    {
        if (_recipe.Seed == 1) return look;
        var own = Rng.For(_recipe.Seed, "coat");
        Vector3[] tones = [Geo.Rgb(0x6E5C4C), Geo.Rgb(0x4E5C60), Geo.Rgb(0x4A5264), Geo.Rgb(0x352F30), Geo.Rgb(0x908A84)];
        var tone = tones[(int)(own.Range(0, tones.Length - 0.001f))];
        float much = own.Range(0.45f, 0.85f), side = Seen(look.Skin.Side);
        // Light places stay lighter than dark ones.
        Vector3 Own(Vector3 c) => Vector3.Clamp(Vector3.Lerp(c, tone * (Seen(c) / side), much), Vector3.Zero, Vector3.One);
        var s = look.Skin;
        return look with { Skin = new(Own(s.Back), Own(s.Side), Own(s.Belly), s.Flush, s.Crease, Own(s.Spot)) };
    }

    /// <summary>Bones of the tail of a shade, and hooks on its back.</summary>
    internal const int ShadeTail = 5, Hooks = 15;
    private readonly List<Func<Part>> _toes = [];
}

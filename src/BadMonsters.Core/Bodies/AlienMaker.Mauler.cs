using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// What used to be a bear, in metres of a sculpture about 1.9 metres tall at the hump. It is never the same on both sides: the left
/// shoulder carries a growth with eyes and an arm, the right flank is open down to the ribs.
/// </summary>
internal sealed partial class AlienMaker
{
    private void Mauler()
    {
        bool machine = _recipe.Take.EndsWith(Beast.Machine);
        bool war = _recipe.Take.EndsWith(Beast.War), plain = !machine && !war;
        float b = _body, t = _thick, l = _long, m = _mouthSize, g = _growing, rise = (l - 1) * 0.95f + (b - 1) * 0.45f;
        Vector3 B(float x, float y, float z) => new(x * b, 1.10f + rise + (y - 1.10f) * b, z * b);
        Vector2 S(float w, float h) => V(w, h) * b;
        // How it carries its head. At 0 all of these change nothing.
        float Way_(string key, float usual) => _recipe[key] + (war ? usual : 0);
        float reach = Way_("neck", -1.25f) * 0.21f, carry = Way_("carry", -0.35f) * 0.20f, nape = MathF.Pow(1.30f, Way_("nape", 0.9f)), muzzle = MathF.Pow(1.30f, Way_("muzzle", -0.45f)), hump = Way_("hump", -0.75f), slope = Math.Clamp(Way_("slope", 1), 0, 2), heavy = MathF.Pow(1.16f, Way_("front", 0.45f)), light = MathF.Pow(heavy, -0.7f);
        // A place on its neck: the further ahead, the more it goes with the head.
        Vector3 N(float x, float y, float z) { float with = Geo.Clamp01((z - 0.42f) / 0.58f); return B(x, y + carry * with, z + reach * with); }

        // ---------------- trunk: low rump, deep chest, a hump above everything, a head that hangs in front of it
        var k = _clay.Limb("trunk");
        k.Tube(B(0, 1.06f, -0.80f), B(0, 1.08f, -0.30f), S(0.25f, 0.27f) * light, S(0.35f, 0.35f) * light, S(0.34f, 0.34f), X, 0.1f);
        k.Tube(B(0, 1.08f, -0.35f), B(0, 1.13f, 0.42f), S(0.34f, 0.34f), S(0.40f, 0.41f) * heavy, S(0.39f, 0.45f) * heavy, X, 0.16f, Y * -0.02f);
        k.Oval(B(0, 1.55f + (hump > 0 ? 0.05f : 0.17f) * hump, 0.30f), new Vector3(0.24f, 0.26f, 0.44f) * b * MathF.Pow(1.10f, hump), 0.22f);
        // One long back from the crown of its head to its rump, that fills the dips before and behind the hump.
        if (slope > 0)
        {
            float high = 0.17f * MathF.Min(0, hump) + 0.05f * MathF.Max(0, hump);
            k.Tube(B(0, 1.14f + 0.24f * slope + high, 0.34f), B(0, 1.02f + 0.06f * slope, -0.72f), S(0.32f, 0.34f), S(0.33f, 0.34f), S(0.25f, 0.29f), X, 0.16f, Y * 0.03f * slope);
            k.Tube(B(0, 1.14f + 0.22f * slope + high, 0.36f), N(0, 1.16f + 0.05f * slope, 0.98f), S(0.30f, 0.33f), S(0.27f, 0.28f), S(0.18f, 0.18f), X, 0.14f);
        }
        k.Tube(N(0, 1.24f, 0.45f), N(0, 1.22f, 1.02f), S(0.33f, 0.38f) * MathF.Sqrt(nape), S(0.25f, 0.30f) * nape, S(0.18f, 0.20f) * nape, X, 0.14f);
        k.Tube(B(0, 1.06f, -0.98f), B(0, 0.98f, -1.17f), 0.085f * b, 0.07f * b, 0.045f * b, 0.06f);
        foreach (float s in (float[])[1, -1])
        {
            // Shoulder blade, haunch, and the muscle that hangs under the neck.
            k.Tube(B(s * 0.12f, 1.62f, 0.26f), B(s * 0.33f, 1.10f, 0.42f), S(0.09f, 0.13f) * heavy, S(0.11f, 0.19f) * heavy, S(0.10f, 0.16f) * heavy, X, 0.10f, X * s * 0.05f * b);
            k.Oval(B(s * 0.20f, 1.08f, -0.68f), new Vector3(0.19f, 0.29f, 0.27f) * b * light, 0.12f);
            k.Tube(N(s * 0.10f, 0.86f, 0.62f), N(s * 0.09f, 1.03f, 1.02f), 0.13f * b * nape, 0.12f * b * nape, 0.07f * b * nape, 0.09f);
        }

        // ---------------- head
        Vector3 origin = N(0, 1.21f, 1.12f), ahead = Geo.Unit(new(0, -0.26f, 0.966f)), up = Geo.Unit(new(0, 0.966f, 0.26f));
        float big_ = war ? 1.38f : 1.20f;
        Vector3 H(float x, float y, float z) => origin + (X * x + up * y + ahead * Snout(z)) * big_ * b;
        float Snout(float z) => muzzle == 1 || z < 0.10f ? z : 0.10f + (z - 0.10f) * muzzle;
        k.Oval(H(0, 0.02f, -0.01f), new Vector3(0.175f, 0.160f, 0.200f) * big_ * b, 0.07f);
        k.Tube(H(0, 0.010f, 0.08f), H(0, -0.020f, 0.41f), S(0.125f, 0.105f) * big_, S(0.090f, 0.076f) * big_, S(0.066f, 0.056f) * big_, X, 0.05f);
        k.Oval(H(0, 0.012f, 0.455f), new Vector3(0.042f, 0.032f, 0.030f) * big_ * b, 0.015f);
        k.Tube(H(0, -0.140f, -0.02f), H(0, -0.138f, 0.39f), S(0.120f, 0.056f) * big_, S(0.086f, 0.046f) * big_, S(0.052f, 0.032f) * big_, X, 0.014f);
        foreach (float s in (float[])[1, -1])
        {
            k.Oval(H(s * 0.125f, -0.045f, 0.01f), new Vector3(0.075f, 0.105f, 0.120f) * big_ * b, 0.04f);
            // Brow, and the ridge of a snarl from the eye down to the nose.
            k.Tube(H(s * 0.030f, 0.105f, 0.17f), H(s * 0.120f, 0.100f, 0.07f), 0.022f * big_ * b, 0.034f * big_ * b, 0.026f * big_ * b, 0.03f);
            k.Tube(H(s * 0.030f, 0.045f, 0.36f), H(s * 0.075f, 0.030f, 0.17f), 0.014f * big_ * b, 0.022f * big_ * b, 0.018f * big_ * b, 0.02f);
        }

        // ---------------- the growth on its left shoulder, larger than one would like
        if (plain) foreach (var (x, y, z, r) in new[] { (0.30f, 1.44f, 0.52f, 0.150f), (0.22f, 1.60f, 0.46f, 0.115f), (0.36f, 1.27f, 0.62f, 0.115f), (0.24f, 1.44f, 0.72f, 0.100f), (0.40f, 1.42f, 0.36f, 0.085f), (0.12f, 1.66f, 0.62f, 0.070f) })
            k.Ball(B(x, y, z), r * g * b, 0.05f);
        // ---------------- the right flank: a hole, and what is left of the ribs over it
        if (!war) k.Cut(B(-0.44f, 1.24f, -0.02f), B(-0.42f, 0.90f, 0.02f), S(0.10f, 0.20f), S(0.13f, 0.25f), S(0.09f, 0.16f), X, 0.05f);
        var ribs = new List<Lump>();
        for (int i = 0; i < (war ? 0 : 5); i++)
        {
            float z = -0.21f + i * 0.105f, low = i == 1 ? 1.02f : i == 4 ? 0.95f : 0.80f;
            ribs.Add(new(B(-0.27f, 1.40f, z - 0.05f), B(-0.30f, low, z + 0.05f), V(0.024f) * b, V(0.027f) * b, V(i == 1 ? 0.010f : 0.021f) * b, X, 0.012f, X * -0.115f * b));
            k.Add(ribs[^1]);
        }

        _bones.Add("Hips", "Root", B(0, 1.06f, -0.78f), B(0, 1.10f, -0.38f));
        _bones.Add("Spine", "Hips", B(0, 1.10f, -0.38f), B(0, 1.14f, 0.05f));
        _bones.Add("Chest", "Spine", B(0, 1.14f, 0.05f), B(0, 1.24f, 0.50f));
        _bones.Add("Neck", "Chest", N(0, 1.26f, 0.60f), N(0, 1.23f, 1.00f));
        _bones.Add("Head", "Neck", N(0, 1.23f, 1.00f), H(0, 0, 0.42f));
        _bones.Add("Jaw", "Head", H(0, -0.080f, -0.05f), H(0, -0.130f, 0.36f));
        foreach (float s in (float[])[1, -1]) _bones.Add("Jaw" + (s > 0 ? "L" : "R"), "Jaw", H(s * 0.040f, -0.115f, 0.00f), H(s * 0.045f, -0.135f, 0.38f));
        _bones.Add("Tail", "Hips", B(0, 1.06f, -1.02f), B(0, 0.98f, -1.17f));
        int tail = Zone("tail", "Hips", "Tail"), hips = Zone("hips", "Hips"), waist = Zone("waist", "Hips", "Spine"), chest = Zone("chest", "Spine", "Chest"), collar = Zone("collar", "Chest", "Neck"), neck = Zone("neck", "Neck", "Head"), head = Zone("head", "Head");
        int jawL = Zone("jawL", "JawL"), jawR = Zone("jawR", "JawR"), chinL = Zone("chinL", "Head", "JawL"), chinR = Zone("chinR", "Head", "JawR");

        // Rings from the tail to the skull, 12 points each; 0 looks up, 3 to the left, 6 down.
        var c = _cage;
        (float Y, float Z, float Lean)[] spots =
        [
            (1.00f, -1.155f, -0.4f), (1.055f, -1.05f, -0.2f), (1.06f, -0.93f, 0), (1.06f, -0.72f, 0), (1.07f, -0.50f, 0), (1.08f, -0.26f, 0), (1.10f, -0.02f, 0), (1.14f, 0.20f, 0),
            (1.17f, 0.40f, 0), (1.21f, 0.60f, 0), (1.22f, 0.76f, 0.02f), (1.22f, 0.90f, 0.10f), (1.22f, 1.01f, 0.18f), (1.21f, 1.12f, 0.26f), (1.19f, 1.215f, 0.26f),
        ];
        int[][] rows = [.. spots.Select(p => c.Ring(N(0, p.Y, p.Z), new(0, MathF.Cos(p.Lean), MathF.Sin(p.Lean)), X, Pieces.Around(12), k.Distance, 1.2f * b))];
        int back = c.Chart("back"), belly = c.Chart("belly", 0.8f), ruff = c.Chart("neck", 1.1f), throatChart = c.Chart("throat", 1), face = c.Chart("face", 1.9f, true), under = c.Chart("lower jaw", 1.6f, true), inside = c.Chart("mouth", 1.0f);
        bool Up(int i) => i is < 3 or >= 9;
        Shell(rows, [(3, 4), (3, 8), (8, 4), (8, 8), .. !plain ? Array.Empty<(int, int)>() : [(10, 3)]], (r, i) => r < 9 ? Up(i) ? back : belly : r < 12 ? Up(i) ? ruff : throatChart : Up(i) ? face : under, 0,
            (r, _) => r < 2 ? tail : r < 4 ? hips : r < 6 ? waist : r < 9 ? chest : r < 11 ? collar : r < 13 ? neck : head);
        Pieces.Close(c, [.. Enumerable.Range(0, 12).Select(i => rows[0][(i + 3) % 12])], back, tail);

        // ---------------- mouth: slit back to the ears
        float gape = 0.034f * m;
        float Slit(float z) => Geo.Lerp(-0.095f, -0.082f, z / 0.45f);
        Vector3 Lip(int i, float off)
        {
            var (x, z) = (i % 6 is 0 ? 6 : i % 6 == 3 ? 3 : i % 6 is 1 or 5 ? 1 : 2) switch { 6 => (0f, i == 0 ? 0.470f : 0.425f), 1 => (0.062f, 0.385f), 2 => (0.108f, 0.225f), _ => (0.170f, 0.030f) };
            float side = i is > 0 and < 6 ? 1 : i is > 6 ? -1 : 0, way = i is 3 or 9 ? 0 : Up(i) ? 1 : -1;
            return H(side * x, Slit(z) + way * (gape * (0.45f + z * 1.4f) + off), z);
        }
        int[] rim = [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Lip(i, 0.006f), 10)))];
        var last = rows[^1];
        Vector3[] from = [.. last.Select(i => c.Points[i])];
        foreach (float f in (float[])[0.36f, 0.70f, 1])
        {
            int[] ring = f == 1 ? rim : [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Vector3.Lerp(from[i], c.Points[rim[i]], f) + (i is 3 or 9 ? default : up * (Up(i) ? 0.045f : -0.04f) * b), 12)))];
            float at = f;
            c.Join(last, ring, i => Up(i) ? (face, head) : (under, i is 3 or 8 && at < 0.5f ? i < 6 ? chinL : chinR : i < 6 ? jawL : jawR));
            last = ring;
        }
        var gap = new Lump(H(0, -0.092f, 0.02f), H(0, -0.082f, 0.62f), V(0.135f, 0.014f) * big_ * b, V(0.140f, gape) * big_ * b, V(0.150f, gape * 1.7f) * big_ * b, X, 0.010f);
        _clay.Carve(gap);
        // The notch in the chin, where the lower jaw comes apart.
        if (!war) _clay.Carve(new(H(0, -0.190f, 0.20f), H(0, -0.120f, 0.46f), V(0.004f, 0.012f) * b, V(0.007f, 0.030f) * b, V(0.012f, 0.050f) * b, X, 0.012f));
        Pocket(rim, [0.12f, 0.5f, 1], (i, d) =>
        {
            var p = Lip(i, 0) - origin;
            float x = Vector3.Dot(p, X) / b, y = Vector3.Dot(p, up) / b, z = Vector3.Dot(p, ahead) / b;
            return H(x * Geo.Lerp(0.88f, 0.55f, d), Geo.Lerp(y, Slit(0.05f) + MathF.Sign(y - Slit(z)) * 0.010f, d), Geo.Lerp(z - 0.02f, 0.02f + z * 0.12f, d));
        }, 2, 4, inside, i => Up(i) ? head : i < 6 ? jawL : jawR, head);
        _inside = p => Geo.Smooth(0.012f, 0.002f, gap.Distance(p)) * Geo.Smooth(0.47f * b, 0.40f * b, Vector3.Dot(p - origin, ahead));

        // ---------------- teeth: too many, and no two alike
        var Fang = Growing(Bone * 0.5f, Bone * 0.95f, 0, 0.3f);
        var random = Rng.For(_recipe.Seed, "teeth");
        // Goes up or down from the slit until there is a gum, and out to its edge. Further back if there is none.
        Vector3 Rooted(float s, float z, float y, float way)
        {
            for (int back = 0; back < 8; back++)
                for (int n = 0; n < 30; n++)
                {
                    var middle = H(0, y + way * n * 0.003f, z - back * 0.012f);
                    if (_clay.Distance(middle) > -0.008f * b) continue;
                    var edge = Clay.Touch(_clay.Distance, middle, X * s, 0.4f * b);
                    var foot = edge - X * s * 0.016f * b;
                    if (MathF.Abs(edge.X) > 0.026f * b && _clay.Distance(foot) < -0.008f * b) return foot + up * way * 0.006f * b;
                }
            return H(s * 0.05f, y, z - 0.1f);
        }
        foreach (float s in (float[])[1, -1])
        {
            string mark = s > 0 ? "L" : "R";
            float[] upper = [0.55f, 1.70f, 0.70f, 1.05f, 0.80f, 1.15f, 0.70f], lower = [0.60f, 1.85f, 0.75f, 0.95f, 1.10f, 0.70f];
            for (int i = 0; i < upper.Length; i++)
            {
                float z = 0.350f - i * 0.034f, big = upper[i] * _spikes * random.Range(0.85f, 1.2f), out_ = random.Range(-0.004f, 0.014f);
                // A sabre goes down outside of the lower jaw.
                bool sabre = war && i == 1;
                if (sabre) (big, out_) = (3.0f * MathF.Pow(1.4f, _recipe["fangs"]) * _spikes, 0.030f);
                var foot = Rooted(s, z, Slit(z), 1);
                Spike($"tooth {i + 1} {mark}", Slot.Teeth, "Head", foot, foot - up * 0.034f * big * b + X * s * out_ * b, foot - up * 0.068f * big * b + X * s * out_ * 0.6f * b - ahead * 0.012f * big * b, 0.0145f * MathF.Sqrt(big) * b, sabre ? 4 : 2, sabre ? 5 : 4, sabre ? [28, 14, 6, 4] : [10, 4, 0, 0], Fang, 1.4f);
            }
            for (int i = 0; i < lower.Length; i++)
            {
                float z = 0.330f - i * 0.036f, big = (war ? 0.8f : 1) * lower[i] * _spikes * random.Range(0.85f, 1.2f), out_ = random.Range(0.000f, 0.018f);
                var foot = Rooted(s, z, Slit(z), -1);
                Spike($"lower tooth {i + 1} {mark}", Slot.Teeth, "Jaw" + mark, foot, foot + up * 0.032f * big * b + X * s * out_ * b, foot + up * 0.064f * big * b + X * s * out_ * 0.7f * b, 0.0140f * MathF.Sqrt(big) * b, 2, 4, [10, 4, 0, 0], Fang, 1.4f);
            }
            if (!machine || s > 0) Eye("eye " + mark, "Head", H(0, 0.050f, 0.120f), Geo.Unit(X * s * 0.80f + up * 0.16f + ahead * 0.62f), 0.0260f * _eyes * b, 0.4f * b, 0.35f);
        }
        // The other thing looks where it wants.
        if (plain) foreach (var (n, x, y, z, r) in new[] { (1, 0.85f, 0.25f, 0.55f, 0.046f), (2, 0.55f, 0.95f, 0.15f, 0.034f), (3, 0.95f, -0.35f, 0.15f, 0.030f), (4, 0.25f, 0.55f, 0.95f, 0.027f), (5, 0.75f, 0.45f, -0.60f, 0.024f) })
            Eye("eye of the growth " + n, "Chest", B(0.27f, 1.44f, 0.54f), new(x, y, z), r * _eyes * MathF.Sqrt(g) * b, 0.55f * b, 0.25f);

        // ---------------- the spine, grown out of the hump
        float[] heights = [0.50f, 0.95f, 1.35f, 1.20f, 0.85f, 0.70f, 0.45f, 0.35f], leans = [0.02f, -0.03f, 0.03f, -0.05f, 0.05f, -0.02f, 0.03f, -0.02f];
        for (int i = 0; i < (war ? 0 : machine ? 5 : 8); i++)
        {
            float z = 0.70f - i * 0.185f, big = _spikes * heights[i], lean = leans[i];
            var foot = Clay.Touch(k.Distance, B(0, 1.2f, z), Y, 1.5f * b);
            _hard.Add(Pieces.Spike($"spine {i + 1}", Slot.Horn, z > 0.55f ? "Neck" : z > 0 ? "Chest" : z > -0.4f ? "Spine" : "Hips", foot - Y * 0.05f * b, foot + new Vector3(lean * 0.5f, 0.15f, -0.01f) * big * b, foot + new Vector3(lean, 0.25f, -0.15f) * big * b, 0.055f * MathF.Sqrt(big) * b, 3, 5, [24, 12, 6, 2],
                Growing(Tint(Geo.Rgb(0x7A4A38)), Bone, 3, 0.5f)(foot, foot + Y * 0.25f * big * b, _seed + (uint)i), 1, Z, 0.55f));
            if (i is > 0 and < 5) Mark(MarkKind.Raw, foot + Z * 0.05f * b, foot - Z * 0.05f * b, 0.105f * big / _spikes * b, 1);
        }

        // ---------------- legs
        var paws = new List<Vector3>();
        foreach (float s in (float[])[1, -1])
        {
            string mark = s > 0 ? "L" : "R";
            Vector3 shoulder = B(s * 0.27f, 1.08f, 0.40f), elbow = new(shoulder.X + s * 0.085f, shoulder.Y * 0.615f, shoulder.Z - 0.15f * l), wrist = new(elbow.X + s * 0.01f, 0.215f * l, elbow.Z + 0.13f * l), paw = new(wrist.X, 0.05f, wrist.Z + 0.11f);
            if (machine && s < 0) Stump("arm", "UpperArm", "Chest", shoulder, elbow, wrist, paw, [V(0.175f, 0.235f) * t * b, V(0.148f, 0.175f) * t], 8); else
            Leg("arm", ["UpperArm" + mark, "LowerArm" + mark, "Hand" + mark], "Chest", [shoulder, elbow, wrist, paw], [V(0.175f, 0.235f) * t * b * heavy, V(0.140f, 0.155f) * t * heavy, V(0.112f, 0.118f) * t * heavy, V(0.120f, 0.120f) * t * heavy], V(0.150f, 0.185f) * t, 8, 0.165f, [3, 3, 1]);
            Vector3 hip = B(s * 0.23f, 1.02f, -0.66f), knee = new(hip.X + s * 0.085f, hip.Y * 0.60f, hip.Z + 0.20f * l), heel = new(knee.X + s * 0.005f, 0.175f * l, knee.Z - 0.30f * l), toe = new(heel.X, 0.05f, heel.Z + 0.14f);
            if (machine && s > 0) Stump("leg", "UpperLeg", "Hips", hip, knee, heel, toe, [V(0.170f, 0.250f) * t * b, V(0.140f, 0.180f) * t], 3); else
            Leg("leg", ["UpperLeg" + mark, "LowerLeg" + mark, "Foot" + mark], "Hips", [hip, knee, heel, toe], [V(0.170f, 0.250f) * t * b * light, V(0.130f, 0.155f) * t * light, V(0.092f, 0.105f) * t * light, V(0.105f, 0.110f) * t * light], V(0.132f, 0.205f) * t, 3, 0.105f, [3, 3, 1]);

            // Cut off above the joint. The rest is steel.
            void Stump(string name, string bone, string parent, Vector3 from, Vector3 joint, Vector3 ankle, Vector3 sole, Vector2[] sizes, int row)
            {
                Grow(new() { Name = name + mark, Bones = [bone + mark], Parent = parent, Joints = [from, Vector3.Lerp(from, joint, 0.74f)], Wide = X, Sizes = sizes, Rows = [3], End = End.Point, Muscle = 0.35f, Melt = 0.15f }, Hole(rows, row, s > 0 ? 4 : 8));
                (_landmarks[name + "Joint"], _landmarks[name + "Ankle"], _landmarks[name + "Sole"]) = (joint, ankle, sole);
                Mark(MarkKind.Raw, Vector3.Lerp(from, joint, 0.52f), Vector3.Lerp(from, joint, 0.8f), 0.29f * t);
            }
            void Leg(string name, string[] bones, string parent, Vector3[] joints, Vector2[] sizes, Vector2 foot, int row, float claw, int[] between)
            {
                Grow(new() { Name = name + mark, Bones = bones, Parent = parent, Joints = joints, Wide = X, Sizes = sizes, Rows = between, End = End.Foot, Foot = foot, Muscle = 0.35f, Melt = 0.15f }, Hole(rows, row, s > 0 ? 4 : 8));
                var limb = _clay[name + mark];
                var end = joints[^1] with { Y = 0 };
                paws.Add(end);
                for (int i = 0; i < 5; i++)
                {
                    // Five toes in a shallow arc, the claws long and used.
                    float x = (i - 2) * 0.235f * foot.X * 2 * 0.86f, ahead_ = foot.Y * (0.80f - 0.09f * (i - 2) * (i - 2)), turn = (i - 2) * 9 + s * 4, len = claw * _spikes * random.Range(0.85f, 1.15f);
                    Vector3 toe_ = end + new Vector3(x, 0.052f * t, ahead_), way = Turned(Z, turn);
                    limb.Oval(toe_, new Vector3(0.037f, 0.050f, 0.060f) * t, 0.022f);
                    Spike($"{name} claw {i + 1} {mark}", Slot.Claws, bones[2], toe_ + way * 0.030f * t + Y * 0.012f, toe_ + way * (0.050f * t + len * 0.55f) + Y * (0.030f + len * 0.20f), (toe_ + way * (0.045f * t + len)) with { Y = 0.008f }, 0.021f * t, 3, 4, [16, 8, 4, 0], Chitin(4), 1);
                }
            }
            _landmarks["elbow " + mark] = elbow;
        }

        // ---------------- a third arm that belongs to the growth. It never got any larger
        Vector3[] vestige = [];
        if (plain)
        {
            Vector3 bud = B(0.30f, 1.16f, 0.76f);
            vestige = [bud, bud + new Vector3(0.13f, -0.15f, 0.09f) * g, bud + new Vector3(0.14f, -0.34f, 0.18f) * g, bud + new Vector3(0.10f, -0.42f, 0.27f) * g];
            Grow(new() { Name = "vestige", Bones = ["Vestige1", "Vestige2", "Vestige3"], Parent = "Chest", Joints = vestige, Sizes = [V(0.066f) * g, V(0.042f) * g, V(0.031f) * g, V(0.036f, 0.028f) * g], Rows = [1, 1, 1], End = End.Point, Muscle = 0.6f, Melt = 0.06f }, Hole(rows, 10, 3));
            Vector3 grab = Geo.Unit(vestige[3] - vestige[2]);
            for (int i = 0; i < 3; i++)
            {
                Vector3 foot = vestige[3] + X * (i - 1) * 0.022f * g, way = Turned(grab, (i - 1) * 24);
                Spike($"little claw {i + 1}", Slot.Claws, "Vestige3", foot, foot + way * 0.075f * g + Y * 0.012f, foot + way * 0.105f * g * _spikes - Y * 0.055f * g, 0.0135f * g, 3, 4, [16, 8, 0, 0], Chitin(3), 1);
            }
        }

        // ---------------- where the hair lies, where there is none, where there is no skin either
        foreach (var p in paws) _grain.Add((p + new Vector3(0, 0.22f, -0.10f), p + new Vector3(0, 0.02f, 0.16f), 0.20f * t));
        _grain.AddRange([(N(0, 1.15f, 0.95f), B(0, 1.15f, 0.30f), 0.45f * b), (B(0, 1.25f, 0.30f), B(0, 1.10f, -0.50f), 0.55f * b), (B(0, 1.10f, -0.50f), B(0, 0.75f, -1.10f), 0.45f * b), (H(0, 0, 0.45f), H(0, 0.06f, -0.12f), 0.20f * b)]);
        Mark(MarkKind.Tender, H(0, 0.012f, 0.470f), H(0, -0.010f, 0.470f), 0.062f * b);
        foreach (var (i, amount) in Enumerable.Range(0, 12).Select(i => (i, i is 3 or 9 ? 1f : 0.9f))) { Vector3 p = c.Points[rim[i]], q = c.Points[rim[(i + 1) % 12]]; Mark(MarkKind.Tender, p, q, 0.040f * b, amount); }
        Mark(MarkKind.Flush, H(0, -0.15f, 0.40f), H(0, -0.18f, 0.02f), 0.17f * b, 0.9f);
        Mark(MarkKind.Flush, N(0, 0.85f, 0.95f), B(0, 0.70f, 0.60f), 0.20f * b, 0.6f);
        if (!war) foreach (float s in (float[])[1, -1]) Mark(MarkKind.Raw, c.Points[rim[s > 0 ? 3 : 9]], H(s * 0.165f, -0.055f, -0.09f), 0.050f * b, 1);
        // Bare bone on one cheek.
        if (!war) Mark(MarkKind.Raw, H(-0.10f, 0.02f, 0.27f), H(-0.17f, 0.01f, 0.08f), 0.075f * b, 1);
        if (!war) Mark(MarkKind.Raw, B(-0.36f, 1.30f, -0.02f), B(-0.40f, 0.92f, 0.03f), 0.33f * b, 1);
        if (!war) Mark(MarkKind.Raw, B(0.36f, 1.20f, -0.55f), B(0.34f, 1.05f, -0.72f), 0.10f * b, 1);
        if (plain) foreach (var (p, q) in new[] { (B(0.30f, 1.44f, 0.52f), B(0.24f, 1.55f, 0.52f)), (B(0.36f, 1.27f, 0.62f), B(0.24f, 1.44f, 0.72f)) }) { Mark(MarkKind.Tender, p, q, 0.30f * g * b, 1); Mark(MarkKind.Vein, p, q, 0.34f * g * b, 1); }
        if (plain) { Mark(MarkKind.Tender, vestige[0], vestige[2], 0.16f * g); Mark(MarkKind.Tender, vestige[2], vestige[3], 0.13f * g); Mark(MarkKind.Vein, vestige[0], vestige[2], 0.12f * g); }
        if (plain) foreach (var (x, y, z, r) in new[] { (0.75f, 0.6f, 0.35f, 0.022f), (0.95f, 0.05f, -0.20f, 0.018f), (0.45f, 0.85f, 0.55f, 0.016f), (0.90f, -0.15f, 0.55f, 0.020f), (0.80f, 0.55f, -0.15f, 0.015f), (0.35f, 0.9f, -0.25f, 0.018f), (0.98f, 0.22f, 0.12f, 0.013f) })
        {
            var p = Clay.Touch(k.Distance, B(0.27f, 1.42f, 0.54f), new(x, y, z), 0.6f * b);
            Mark(MarkKind.Glow, p, p, r * MathF.Sqrt(g) * b, 0.8f);
        }

        Vector3 lump = B(0.28f, 1.42f, 0.55f);
        _bonesOpen = p =>
        {
            float d = 1;
            foreach (var r in ribs) d = MathF.Min(d, r.Distance(p));
            return Geo.Smooth(0.013f * b, 0.004f * b, d) * _recipe["wounds"];
        };
        if (war) Harness(k, B, N, H, up, ahead);
        if (machine) Machine(k, B, H, up, ahead);
        _finish = Coat(_marks, _grain, war ? _ => -0.30f : p => (Vector3.Distance(p, lump) < 0.6f * b ? 0.14f * Geo.Smooth(0.6f * b, 0.3f * b, Vector3.Distance(p, lump)) : 0) - 0.02f);

        Tufts(k, B, H, paws);
        _care = p => 1 + 2.2f * (1 - Geo.Smooth(0.26f, 0.48f, Vector3.Distance(p, H(0, -0.04f, 0.20f)) / b)) + 0.5f * (1 - Geo.Smooth(0.2f, 0.5f, Vector3.Distance(p, lump) / b));
        _budget = war ? [2900, 1300, 520, 200] : machine ? [2960, 1340, 530, 200] : [3600, 1620, 620, 220];
        (_landmarks["nose"], _landmarks["back"]) = (H(0, 0.01f, 0.48f), B(0, 1.6f, -0.1f));
    }

    private Func<Vector3, float> _bonesOpen = _ => 0;
    private IFinish? _finish;
    private Func<Vector3, bool> _covered = _ => false;

    private Pelt Coat(IReadOnlyList<Mark> marks, IReadOnlyList<(Vector3, Vector3, float)> grain, Func<Vector3, float> thin)
    {
        var p = Colours.Skin;
        return new()
        {
            Palette = new(Tint(p.Back), Tint(p.Side), Tint(p.Belly), p.Flush, Tint(p.Crease), Tint(p.Spot)), Bone = Bone, Light = Lit(Colours.Light), Hot = Lit(Colours.Hot), Marks = marks, Grain = grain, Thin = thin, Inside = _inside, Bones = _bonesOpen, Covered = _covered, Seed = _seed,
            Depth = _recipe["rough"], Bare = _recipe["bare"], Wounds = _recipe["wounds"], Wet = _recipe["wet"], Dirt = _recipe["dirt"], Glow = _recipe["glow"],
        };
    }

    /// <summary>Long hair where it breaks the outline: ruff, elbows, belly, haunches, and two ears.</summary>
    private void Tufts(Limb k, Func<float, float, float, Vector3> B, Func<float, float, float, Vector3> H, List<Vector3> paws)
    {
        float b = _body;
        var random = Rng.For(_recipe.Seed, "tufts");
        int n = 0;
        void Tuft(string bone, Vector3 root, Vector3 way, float length, float wide, Vector3 across, string? limb = null)
        {
            length *= _shag * random.Range(0.8f, 1.2f); wide *= random.Range(1.2f, 1.5f);
            way = Geo.Unit(way);
            var skin = OnSkin(root, limb);
            var out_ = Geo.Unit(Clay.Slope(_clay.Distance, skin, 0.03f));
            Vector3 foot = skin - out_ * 0.03f - way * 0.03f, middle = skin + way * length * 0.5f + out_ * length * 0.06f, tip = skin + way * length - out_ * length * 0.02f - Y * length * 0.12f;
            _hard.Add(Pieces.Spike($"tuft {++n}", Slot.Hair, bone, foot, middle, tip, wide, 2, 4, [14, 6, 0, 0], new Pelt { Palette = ((Pelt)_finish!).Palette with { Belly = ((Pelt)_finish!).Palette.Side }, Bone = Bone, Marks = [], Grain = [(foot, tip, 1)], Bare = 0, Seed = _seed + (uint)n, Depth = _recipe["rough"] * 0.8f, Wet = _recipe["wet"], Dirt = _recipe["dirt"] }, 0.8f, across, 0.34f));
        }
        foreach (float s in (float[])[1, -1])
        {
            string mark = s > 0 ? "L" : "R";
            for (int i = 0; i < 3; i++) Tuft("Head", H(s * 0.19f, 0.02f - i * 0.075f, -0.06f), new Vector3(s * 0.55f, -0.25f - i * 0.20f, -0.9f), 0.17f * b, 0.050f * b, Y);
            for (int i = 0; i < 3; i++) Tuft("Chest", B(s * (0.20f - i * 0.05f), 0.78f - i * 0.02f, 0.78f - i * 0.17f), new Vector3(s * 0.15f, -0.8f, -0.8f), 0.16f * b, 0.075f * b, X);
            Vector3 elbow = _landmarks["elbow " + mark];
            if (!_landmarks.ContainsKey("armJoint") || s > 0) for (int i = 0; i < 2; i++) Tuft("LowerArm" + mark, elbow + new Vector3(0, 0.02f - i * 0.13f, -0.15f), new Vector3(0, -0.6f, -0.8f), 0.11f, 0.050f, X, "arm" + mark);
            for (int i = 0; i < 2; i++) Tuft("Spine", B(s * 0.18f, 0.74f, 0.05f - i * 0.30f), new Vector3(s * 0.1f, -0.5f, -1), 0.17f * b, 0.075f * b, X);
            Tuft("Hips", B(s * 0.33f, 0.98f, -0.95f), new Vector3(s * 0.15f, -0.85f, -0.7f), 0.20f * b, 0.075f * b, X);
            Tuft("Hips", B(s * 0.24f, 0.78f, -0.98f), new Vector3(s * 0.05f, -0.95f, -0.5f), 0.19f * b, 0.070f * b, X);
            if (s < 0 || _recipe.Take.EndsWith(Beast.War)) for (int i = 0; i < 3; i++) Tuft("Chest", B(s * (0.24f + i * 0.05f), 1.55f - i * 0.16f, 0.56f - i * 0.04f), new Vector3(s * 0.35f, -0.35f, -0.9f), 0.20f * b, 0.075f * b, Y);
            // Ears. Somebody has bitten a piece out of the left one.
            Vector3 ear = H(s * 0.115f, 0.125f, -0.045f), aim = X * s * 0.5f + Y * 0.85f - Z * 0.20f;
            float tall = _recipe.Take.EndsWith(Beast.War) ? 0.125f : s > 0 ? 0.070f : 0.105f;
            _hard.Add(Pieces.Spike("ear " + mark, Slot.Skin, "Head", ear - aim * 0.02f * b, ear + aim * tall * 0.6f * b, ear + aim * tall * b + X * s * 0.012f * b, 0.078f * b, 3, 6, [26, 12, 6, 0], _finish!, 1.4f, X * 0.8f + Z * s * 0.6f, 0.38f));
        }
        for (int i = 0; i < 2; i++) Tuft("Tail", B(0, 1.02f, -1.13f), new Vector3((i - 0.5f) * 0.6f, -0.8f, -0.6f), 0.15f * b, 0.055f * b, X);
    }
}

using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The slim one, in metres of a sculpture about two and a half metres tall: legs like a bird's, a waist like a wasp's, shell in rows
/// like a lobster's, and a tail longer than the rest of it that ends in three blades.
/// </summary>
internal sealed partial class AlienMaker
{
    private void Lasher()
    {
        float b = _body, t = _thick, l = _long, m = _mouthSize, hipY = 1.30f, hipZ = -0.24f;
        Vector3 B(float x, float y, float z) => new(x * b, hipY * l + (y - hipY) * b, hipZ + (z - hipZ) * b);
        Vector2 S(float w, float h) => V(w, h) * b;

        // ---------------- trunk: small hips, hardly a waist, a deep narrow chest, a neck that comes out in front
        var k = _clay.Limb("trunk");
        k.Tube(B(0, 1.25f, -0.44f), B(0, 1.40f, -0.16f), S(0.100f, 0.105f), S(0.145f, 0.130f), S(0.098f, 0.095f), X, 0.05f);
        k.Tube(B(0, 1.40f, -0.16f), B(0, 1.70f, -0.09f), S(0.095f, 0.090f), S(0.074f, 0.072f), S(0.115f, 0.115f), X, 0.05f, Z * -0.02f);
        k.Tube(B(0, 1.70f, -0.08f), B(0, 2.13f, 0.19f), S(0.115f, 0.120f), S(0.178f, 0.200f), S(0.125f, 0.120f), X, 0.07f, new Vector3(0, 0.02f, -0.03f) * b);
        k.Tube(B(0, 2.10f, 0.17f), B(0, 2.42f, 0.52f), S(0.100f, 0.105f), S(0.056f, 0.064f), S(0.066f, 0.072f), X, 0.06f, new Vector3(0, -0.05f, 0.04f) * b);
        // Keel of the breast, and shoulder blades that carry the arms.
        k.Tube(B(0, 1.66f, 0.03f), B(0, 2.04f, 0.33f), 0.025f * b, 0.050f * b, 0.030f * b, 0.05f, new Vector3(0, -0.02f, 0.05f) * b);
        foreach (float s in (float[])[1, -1])
        {
            k.Tube(B(s * 0.06f, 2.16f, 0.14f), B(s * 0.19f, 2.09f, 0.13f), S(0.050f, 0.045f), S(0.062f, 0.058f), S(0.055f, 0.055f), Z, 0.05f);
            // Four ribs of shell on each flank.
            for (int i = 0; i < 4; i++)
            {
                float f = i / 3f;
                Vector3 spine = B(s * 0.05f, Geo.Lerp(1.80f, 2.08f, f), Geo.Lerp(-0.17f, 0.00f, f)), front = B(s * 0.05f, Geo.Lerp(1.68f, 1.96f, f), Geo.Lerp(0.05f, 0.30f, f));
                k.Tube(spine, front, 0.018f * b, 0.027f * b, 0.014f * b, 0.022f, X * s * (0.115f + 0.03f * MathF.Sin(f * MathF.PI)) * b);
            }
            k.Tube(B(s * 0.03f, 2.16f, 0.25f), B(s * 0.045f, 2.40f, 0.50f), 0.028f * b, 0.022f * b, 0.018f * b, 0.02f, new Vector3(s * 0.025f, -0.03f, 0.03f) * b);
        }
        // ---------------- head: a wedge, seen from above and from the side
        Vector3 origin = B(0, 2.45f, 0.60f), ahead = Geo.Unit(new(0, -0.34f, 0.94f)), up = Geo.Unit(new(0, 0.94f, 0.34f));
        Vector3 H(float x, float y, float z) => origin + (X * x + up * y + ahead * z) * b;
        k.Oval(H(0, 0.005f, 0.02f), new Vector3(0.090f, 0.100f, 0.150f) * b, 0.05f);
        k.Tube(H(0, 0.015f, 0.08f), H(0, -0.030f, 0.46f), S(0.088f, 0.080f), S(0.062f, 0.058f), S(0.028f, 0.030f), X, 0.04f);
        k.Tube(H(0, 0.075f, -0.02f), H(0, 0.000f, 0.44f), 0.022f * b, 0.026f * b, 0.012f * b, 0.02f, up * 0.015f * b);
        k.Tube(H(0, -0.105f, 0.00f), H(0, -0.120f, 0.42f), S(0.068f, 0.040f), S(0.052f, 0.032f), S(0.022f, 0.020f), X, 0.012f);
        foreach (float s in (float[])[1, -1])
        {
            // Brow that runs into the crest, cheek bone, hinge of the jaw.
            k.Tube(H(s * 0.035f, 0.035f, 0.31f), H(s * 0.075f, 0.085f, -0.06f), 0.014f * b, 0.030f * b, 0.040f * b, 0.02f, new Vector3(s * 0.022f, 0.012f, 0) * b);
            k.Tube(H(s * 0.050f, -0.025f, 0.27f), H(s * 0.090f, -0.030f, 0.00f), 0.012f * b, 0.022f * b, 0.030f * b, 0.02f, X * s * 0.015f * b);
            k.Ball(H(s * 0.074f, -0.085f, 0.02f), 0.040f * b, 0.03f);
        }

        _bones.Add("Hips", "Root", B(0, 1.28f, -0.28f), B(0, 1.44f, -0.15f));
        _bones.Add("Spine", "Hips", B(0, 1.44f, -0.15f), B(0, 1.74f, -0.05f));
        _bones.Add("Chest", "Spine", B(0, 1.74f, -0.05f), B(0, 2.12f, 0.18f));
        _bones.Add("Neck", "Chest", B(0, 2.14f, 0.22f), B(0, 2.29f, 0.38f));
        _bones.Add("Neck2", "Neck", B(0, 2.29f, 0.38f), B(0, 2.43f, 0.55f));
        _bones.Add("Head", "Neck2", B(0, 2.43f, 0.55f), H(0, 0, 0.40f));
        _bones.Add("Jaw", "Head", H(0, -0.080f, 0.03f), H(0, -0.115f, 0.42f));
        int hips = Zone("hips", "Hips", "Spine"), waist = Zone("waist", "Hips", "Spine", "Chest"), chest = Zone("chest", "Spine", "Chest"), collar = Zone("collar", "Chest", "Neck"), neck = Zone("neck", "Neck", "Neck2", "Head"), head = Zone("head", "Head"), jaw = Zone("jaw", "Jaw"), chin = Zone("chin", "Head", "Jaw");

        // Rings from the root of the tail to the back of the skull, 12 points each; 0 on the back, 3 to the left, 6 on the belly.
        var c = _cage;
        (float Y, float Z, float Lean)[] spots =
        [
            (1.245f, -0.45f, 0.45f), (1.28f, -0.36f, 0.50f), (1.32f, -0.26f, 0.65f), (1.40f, -0.17f, 1.05f), (1.52f, -0.13f, 1.35f), (1.66f, -0.10f, 1.25f), (1.80f, -0.02f, 1.05f),
            (1.92f, 0.05f, 1.02f), (2.02f, 0.115f, 1.00f), (2.10f, 0.17f, 0.92f), (2.17f, 0.24f, 0.85f), (2.28f, 0.37f, 0.85f), (2.38f, 0.48f, 0.75f), (2.445f, 0.57f, 0.20f), (2.440f, 0.64f, -0.15f),
        ];
        int[][] rows = [.. spots.Select(p => c.Ring(B(0, p.Y, p.Z), new(0, MathF.Cos(p.Lean), -MathF.Sin(p.Lean)), X, Pieces.Around(12), k.Distance, 0.42f * b))];
        int back = c.Chart("back"), belly = c.Chart("belly", 0.9f), nape = c.Chart("neck", 1.1f), throatChart = c.Chart("throat", 1), face = c.Chart("face", 1.9f, true), under = c.Chart("lower jaw", 1.6f, true), inside = c.Chart("mouth", 1.0f);
        bool Up(int i) => i is < 3 or >= 9;
        Shell(rows, [(2, 4), (2, 8), (8, 3), (8, 9)], (r, i) => r < 10 ? Up(i) ? back : belly : r < 12 ? Up(i) ? nape : throatChart : Up(i) ? face : under, 0,
            (r, _) => r < 3 ? hips : r < 6 ? waist : r < 9 ? chest : r < 11 ? collar : r < 13 ? neck : head);

        // ---------------- mouth: the last ring slides forward over the snout and under the jaw until it meets at the lips
        float gape = 0.020f * m;
        // Height of the slit, and where the lips are: front, two on the way, corner.
        float Slit(float z) => Geo.Lerp(-0.072f, -0.078f, z / 0.45f);
        Vector3 Lip(int i, float off)
        {
            var (x, z) = (i % 6 is 0 ? 6 : i % 6 == 3 ? 3 : i % 6 is 1 or 5 ? 1 : 2) switch { 6 => (0f, i == 0 ? 0.475f : 0.440f), 1 => (0.034f, 0.40f), 2 => (0.066f, 0.26f), _ => (0.085f, 0.115f) };
            float side = i is > 0 and < 6 ? 1 : i is > 6 ? -1 : 0, way = i is 3 or 9 ? 0 : Up(i) ? 1 : -1;
            return H(side * x, Slit(z) + way * (gape * (0.35f + z * 1.6f) + off), z);
        }
        int[] rim = [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Lip(i, 0.006f), 10)))];
        var last = rows[^1];
        Vector3[] from = [.. last.Select(i => c.Points[i])];
        foreach (float f in (float[])[0.36f, 0.70f, 1])
        {
            int[] ring = f == 1 ? rim : [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Vector3.Lerp(from[i], c.Points[rim[i]], f) + (i is 3 or 9 ? default : up * (Up(i) ? 0.03f : -0.03f) * b), 12)))];
            float at = f;
            c.Join(last, ring, i => Up(i) ? (face, head) : (under, i is 3 or 8 && at < 0.5f ? chin : jaw));
            last = ring;
        }
        var gap = new Lump(H(0, -0.072f, 0.10f), H(0, -0.080f, 0.60f), V(0.062f, 0.010f) * b, V(0.080f, gape * 1.0f) * b, V(0.10f, gape * 1.9f) * b, X, 0.008f);
        _clay.Carve(gap);
        Pocket(rim, [0.12f, 0.5f, 1], (i, d) =>
        {
            var p = Lip(i, 0) - origin;
            float x = Vector3.Dot(p, X) / b, y = Vector3.Dot(p, up) / b, z = Vector3.Dot(p, ahead) / b;
            return H(x * Geo.Lerp(0.85f, 0.5f, d), Geo.Lerp(y, Slit(0.1f) + MathF.Sign(y - Slit(z)) * 0.006f, d), Geo.Lerp(z - 0.02f, 0.10f + z * 0.12f, d));
        }, 2, 4, inside, i => Up(i) ? head : jaw, head);
        _inside = p => Geo.Smooth(0.010f, 0.002f, gap.Distance(p)) * Geo.Smooth(0.48f * b, 0.42f * b, Vector3.Dot(p - origin, ahead));
        _throat = p => _inside(p) * Geo.Smooth(0.30f * b, 0.14f * b, Vector3.Dot(p - origin, ahead));

        var Fang = Growing(Bone * 0.55f, Bone, 0, 0.25f);
        // The lips rise towards the front, so every root looks for its own gum.
        Vector3 Rooted(Vector3 foot, Vector3 way) { for (int n = 0; n < 24 && _clay.Distance(foot) > -0.008f * b; n++) foot += way * 0.003f * b; return foot; }
        // Needles, longest in front, those below between those above.
        foreach (float s in (float[])[1, -1])
        {
            string mark = s > 0 ? "L" : "R";
            for (int i = 0; i < 6; i++)
            {
                float z = 0.340f - i * 0.040f, x = Geo.Lerp(0.066f, 0.019f, MathF.Pow(MathF.Max(0, z - 0.12f) / 0.33f, 1.4f)), big = (i == 1 ? 1.35f : 1 - i * 0.10f) * _spikes;
                var foot = Rooted(H(s * x * 0.62f, Slit(z) + gape * (0.35f + z * 1.6f) + 0.006f, z), up);
                Spike($"tooth {i + 1} {mark}", Slot.Teeth, "Head", foot, foot - up * 0.03f * big * b + X * s * 0.004f, foot - up * 0.066f * big * b - ahead * 0.016f * b, 0.0115f * b, 2, 4, [10, 4, 0, 0], Fang, 1.4f);
                if (i == 5) continue;
                // The chin is shorter than the snout.
                z -= 0.066f; x = Geo.Lerp(0.058f, 0.015f, MathF.Pow(MathF.Max(0, z - 0.12f) / 0.33f, 1.4f));
                foot = Rooted(H(s * x * 0.62f, Slit(z) - gape * (0.35f + z * 1.6f) - 0.006f, z), -up);
                Spike($"lower tooth {i + 1} {mark}", Slot.Teeth, "Jaw", foot, foot + up * 0.025f * big * b, foot + up * 0.054f * big * b - ahead * 0.012f * b, 0.0100f * b, 2, 4, [10, 4, 0, 0], Fang, 1.4f);
            }
            // Mandibles that lie along the cheeks and spread when it means it.
            Vector3 hinge = H(s * 0.092f, -0.070f, 0.06f), bend = H(s * (0.165f + 0.02f * m), -0.115f, 0.30f), tip = H(s * 0.040f, -0.150f, 0.40f + 0.12f * _spikes);
            _bones.Add("Mandible" + mark, "Head", hinge, H(s * 0.12f, -0.12f, 0.45f));
            Blade("mandible " + mark, "Mandible" + mark, hinge, bend, tip, 0.036f * b, up, 0.55f, 5, 6, [48, 24, 12, 4], 5);
            // The crest: two long blades swept back in a V, a short one under each.
            Vector3 root = H(s * 0.045f, 0.030f, 0.13f);
            Blade("crest " + mark, "Head", root, root + new Vector3(s * 0.08f, 0.19f, -0.34f) * b * _spikes, root + new Vector3(s * 0.21f, 0.15f, -0.82f) * b * _spikes, 0.078f * b, new(0, 0.9f, 0.4f), 0.30f, 5, 6, [48, 24, 14, 8], 9);
            root = H(s * 0.055f, -0.010f, 0.06f);
            Blade("lower crest " + mark, "Head", root, root + new Vector3(s * 0.09f, 0.05f, -0.18f) * b * _spikes, root + new Vector3(s * 0.15f, -0.01f, -0.42f) * b * _spikes, 0.048f * b, new(0, 0.9f, 0.4f), 0.40f, 3, 6, [28, 14, 8, 0], 6);
            // Three eyes in a slanted row, the front one the largest.
            for (int i = 0; i < 3; i++)
                Eye($"eye {i + 1} {mark}", "Head", H(0, 0.012f + i * 0.016f, 0.235f - i * 0.090f), Geo.Unit(X * s * 0.92f + up * 0.20f + ahead * (0.42f - i * 0.12f)), (0.0290f - i * 0.0070f) * _eyes * b, 0.25f * b, 0.45f + i * 0.40f, skull: true);
        }

        // ---------------- tail, a ring of shell at every joint
        Vector3 tailRoot = B(0, 1.255f, -0.42f);
        (float Y, float Z)[] run = [(0, 0), (-0.10f, -0.27f), (-0.26f, -0.53f), (-0.44f, -0.80f), (-0.58f, -1.09f), (-0.62f, -1.41f), (-0.56f, -1.72f), (-0.44f, -2.01f), (-0.28f, -2.28f)];
        Vector3[] joints = [.. run.Select(p => tailRoot + new Vector3(0, p.Y, p.Z) * l)];
        float[] girth = [0.100f, 0.084f, 0.072f, 0.062f, 0.053f, 0.045f, 0.038f, 0.032f, 0.030f];
        Grow(new()
        {
            Name = "tail", Bones = [.. Enumerable.Range(1, 8).Select(i => "Tail" + i)], Parent = "Hips", Joints = joints, Sizes = [.. girth.Select(g => V(g, g * 1.08f) * t)], Rows = [2, 2, 2, 2, 1, 1, 1, 1], End = End.Point, Melt = 0.06f, Density = 0.9f,
        }, rows[0]);
        var tail = _clay["tail"];
        for (int i = 0; i < 8; i++) for (int j = 0; j < 2; j++)
        {
            // Every stretch flares toward its end and starts thin again.
            float f = i + j * 0.5f;
            Vector3 On(float q) { int n = Math.Min((int)q, 7); return Vector3.Lerp(joints[n], joints[n + 1], q - n); }
            float R(float q) { int n = Math.Min((int)q, 7); return Geo.Lerp(girth[n], girth[n + 1], q - n) * t; }
            if (f > 0) tail.Tube(On(f + 0.10f), On(f + 0.46f), V(R(f) * 0.9f), V(R(f + 0.25f) * 1.02f), V(R(f + 0.46f) * 1.17f), X, 0.010f, default, 0.008f);
        }
        Vector3 end = joints[^1], out_ = Geo.Unit(end - joints[^2]);
        for (int i = 0; i < 3; i++)
        {
            // One blade above, two below.
            float a = i * MathF.Tau / 3;
            Vector3 lift = Geo.Across(Y, out_), spoke = lift * MathF.Cos(a) + X * MathF.Sin(a), foot = end + spoke * 0.020f * t - out_ * 0.03f, point = end + out_ * 0.44f * _spikes + spoke * 0.012f;
            _bones.Add("Prong" + (i + 1), "Tail8", foot, point);
            Blade($"tail blade {i + 1}", "Prong" + (i + 1), foot, end + out_ * 0.17f * _spikes + spoke * 0.15f * _spikes, point, 0.040f * t, Vector3.Cross(spoke, out_), 0.42f, 5, 6, [48, 24, 12, 6], 7);
        }

        // ---------------- arms and legs
        var plates = new List<(Vector3 A, Vector3 B, Vector3 Out)>();
        foreach (float s in (float[])[1, -1])
        {
            string mark = s > 0 ? "L" : "R";
            Vector3 shoulder = B(s * 0.185f, 2.075f, 0.135f), elbow = shoulder + new Vector3(s * 0.17f, -0.42f, -0.12f) * l, wrist = elbow + new Vector3(s * 0.00f, -0.27f, 0.46f) * l, palm = wrist + new Vector3(-s * 0.015f, -0.075f, 0.085f) * l;
            Grow(new()
            {
                Name = "arm" + mark, Bones = ["UpperArm" + mark, "LowerArm" + mark, "Hand" + mark], Parent = "Chest", Joints = [shoulder, elbow, wrist, palm], Wide = Z,
                Sizes = [V(0.074f, 0.068f) * t, V(0.044f, 0.042f) * t, V(0.033f, 0.029f) * t, V(0.040f, 0.030f) * t], Rows = [3, 4, 1], End = End.Point, Muscle = 0.8f, Melt = 0.06f,
            }, Hole(rows, 8, s > 0 ? 3 : 9));
            var arm = _clay["arm" + mark];
            Vector3 fore = Geo.Unit(wrist - elbow), down = Geo.Unit(palm - wrist);
            // A cap on the shoulder, and a forearm that widens into a guard with an edge.
            arm.Oval(shoulder + new Vector3(s * 0.025f, 0.025f, 0), new Vector3(0.070f, 0.066f, 0.085f) * t, 0.02f);
            arm.Tube(Vector3.Lerp(elbow, wrist, 0.04f) + X * s * 0.012f, Vector3.Lerp(elbow, wrist, 0.86f) + X * s * 0.008f, V(0.036f, 0.040f) * t, V(0.056f, 0.050f) * t, V(0.036f, 0.034f) * t, Z, 0.012f);
            Vector3 blade = Vector3.Lerp(elbow, wrist, 0.16f) - Geo.Across(Y, fore) * 0.03f * t + X * s * 0.02f;
            Vector3 behind = Geo.Unit(Geo.Across(-Y, fore) * 0.5f - fore + X * s * 0.25f);
            Blade("elbow blade " + mark, "LowerArm" + mark, blade, blade + behind * 0.14f * _spikes, blade + behind * 0.25f * _spikes + Y * 0.09f * _spikes, 0.040f * t, fore, 0.36f, 4, 6, [36, 18, 10, 4], 6);
            // Three long fingers and a thumb, two stiff pieces each, jointed like the legs of a crab.
            Vector3 across = Geo.Across(X * s, down), flat = Vector3.Cross(down, across) * s;
            if (flat.Y < 0) flat = -flat;
            for (int i = 0; i < 4; i++)
            {
                bool thumb = i == 3;
                float fan = thumb ? -1.25f : (i - 1) * 0.30f + 0.05f, len = (thumb ? 0.78f : i == 1 ? 1.08f : 1) * l;
                Vector3 aim = Geo.Unit(down * MathF.Cos(fan) + across * MathF.Sin(fan) + flat * 0.22f), foot = palm + across * (thumb ? -0.030f : (i - 1) * 0.027f) * t - down * (thumb ? 0.035f : 0.004f);
                Vector3 knuckle = foot + aim * 0.125f * len, curl = Geo.Unit(aim - flat * 0.95f), point = knuckle + curl * (0.055f + 0.100f * _spikes) * len;
                string n = $"{(thumb ? "Thumb" : "Finger" + (i + 1))}", name = thumb ? "thumb" : "finger " + (i + 1);
                _bones.Add(n + "A" + mark, "Hand" + mark, foot, knuckle);
                _bones.Add(n + "B" + mark, n + "A" + mark, knuckle, point);
                Rod($"{name} {mark}", n + "A" + mark, foot - aim * 0.012f, knuckle, 0.0185f * t, 0.0165f * t, [24, 12, 6, 0]);
                Spike($"{name} claw {mark}", Slot.Claws, n + "B" + mark, knuckle - curl * 0.010f + flat * 0.002f, Vector3.Lerp(knuckle, point, 0.5f) + (flat * 0.022f + curl * 0.012f) * len, point, 0.0175f * t, 3, 5, [22, 12, 6, 4], Chitin(4), 1);
            }

            Vector3 hip = B(s * 0.115f, 1.31f, -0.24f), knee = new(hip.X + s * 0.085f, 0.95f * l, hip.Z + 0.36f * l), hock = new(knee.X + s * 0.020f, 0.44f * l, knee.Z - 0.46f * l), toe = new(hock.X + s * 0.005f, 0.045f, hock.Z + 0.17f * l);
            Grow(new()
            {
                Name = "leg" + mark, Bones = ["UpperLeg" + mark, "LowerLeg" + mark, "Foot" + mark], Parent = "Hips", Joints = [hip, knee, hock, toe], Wide = X,
                Sizes = [V(0.092f, 0.118f) * t, V(0.054f, 0.058f) * t, V(0.032f, 0.037f) * t, V(0.046f, 0.040f) * t], Rows = [3, 4, 3], End = End.Foot, Foot = V(0.052f, 0.075f) * t, Muscle = 0.95f, Melt = 0.06f,
            }, Hole(rows, 2, s > 0 ? 4 : 8));
            var leg = _clay["leg" + mark];
            leg.Tube(Vector3.Lerp(knee, hock, 0.02f) + Z * 0.012f, Vector3.Lerp(knee, hock, 0.55f), V(0.045f, 0.045f) * t, V(0.058f, 0.066f) * t, V(0.034f, 0.036f) * t, X, 0.02f, new Vector3(0, -0.010f, -0.020f));
            leg.Oval(knee + new Vector3(s * 0.004f, 0.010f, 0.020f), new Vector3(0.050f, 0.060f, 0.045f) * t, 0.015f);
            Vector3 spur = hock + new Vector3(0, 0.015f, -0.025f);
            Blade("heel spur " + mark, "Foot" + mark, spur, spur + new Vector3(0, 0.05f, -0.09f) * _spikes, spur + new Vector3(0, 0.17f, -0.13f) * _spikes, 0.027f * t, Y, 0.5f, 3, 6, [24, 12, 8, 0], 4);
            for (int i = 0; i < 3; i++)
            {
                // Two toes in front, one behind.
                float turn = i == 2 ? 180 : (i - 0.5f) * 44 + s * 6, len = i == 2 ? 0.6f : 1;
                Vector3 C(float z, float y) => toe with { Y = 0 } + Turned(new(0, y, z * len), turn);
                Spike($"toe {i + 1} {mark}", Slot.Claws, "Foot" + mark, C(0.030f * t, 0.046f), C(0.11f * t, 0.098f), C(0.10f * t + 0.12f * _spikes, 0.006f), 0.031f * t, 4, 6, [32, 16, 8, 4], Chitin(5), 1);
            }
            Mark(MarkKind.Fold, knee - Z * 0.05f, hock, 0.08f * t, 0.5f);
            Vector3 side = X * s;
            plates.AddRange([(shoulder, elbow, Geo.Unit(side - Z * 0.3f)), (elbow, wrist, Geo.Unit(side + Y)), (wrist, palm, Y), (hip, knee, Geo.Unit(side + Y * 0.6f + Z * 0.5f)), (knee, hock, Geo.Unit(Z + side * 0.4f)), (hock, toe, Z)]);
            // Light between the ribs, and along the tail.
            for (int i = 0; i < 3; i++) { float f = (i + 0.5f) / 3; Vector3 P(float q) => OnSkin(B(s * 0.24f, Geo.Lerp(1.77f, 2.05f, f) - q * 0.05f, Geo.Lerp(-0.07f, 0.10f, f) + q * 0.07f), "trunk"); Mark(MarkKind.Glow, P(-0.5f), P(0.7f), 0.013f * b); }
            for (int i = 1; i < 8; i++) { var p = OnSkin(joints[i] + new Vector3(s * 0.12f, 0, 0), "tail"); Mark(MarkKind.Glow, p, p, (0.013f - i * 0.0007f) * t); }
        }

        Mark(MarkKind.Glimmer, B(0, 1.55f, 0.02f), B(0, 1.72f, 0.08f), 0.16f * b, 0.8f);
        Mark(MarkKind.Glimmer, B(0, 2.14f, 0.33f), B(0, 2.34f, 0.52f), 0.09f * b, 0.7f);
        for (int i = 0; i < 12; i++) { Vector3 p = c.Points[rim[i]], q = c.Points[rim[(i + 1) % 12]]; Mark(MarkKind.Flush, p, q, 0.022f * b, 0.8f); }
        // Shell on everything that looks up or back, and around the outside of the limbs, open at the joints. The head is shell but for the lips and the eyes.
        Vector3[] sockets = [.. _landmarks.Where(p => p.Key.StartsWith("eye")).Select(p => p.Value)];
        (Vector3 A, Vector3 B, Vector3 Out) Plated(Vector3 p)
        {
            var best = plates[0];
            foreach (var q in plates) if (Geo.ToSegment(p, q.A, q.B) < Geo.ToSegment(p, best.A, best.B)) best = q;
            return best;
        }
        Limb[] limbs = [_clay["armL"], _clay["armR"], _clay["legL"], _clay["legR"]];
        bool OnLimb(Vector3 p) { float body = MathF.Min(k.Distance(p), tail.Distance(p)); return limbs.Any(l => l.Distance(p) < body - 0.004f); }
        bool OnHead(Vector3 p) => Vector3.Dot(p - origin, ahead) > -0.10f * b && p.Y > origin.Y - 0.35f * b;
        _shell = p =>
        {
            var way = Outward(p);
            if (OnHead(p))
            {
                float z = Vector3.Dot(p - origin, ahead) / b, y = Vector3.Dot(p - origin, up) / b, socket = 1;
                for (int i = 0; i < sockets.Length; i++) { float r = i % 3 == 0 ? 0.046f : i % 3 == 1 ? 0.036f : 0.026f; socket = MathF.Min(socket, Geo.Smooth(r * 0.85f, r * 1.15f, Vector3.Distance(p, sockets[i]) / b)); }
                return socket * (Geo.Smooth(-0.054f, -0.036f, y) * Geo.Smooth(-0.10f, -0.04f, z) + Geo.Smooth(-0.105f, -0.118f, y) * Geo.Smooth(0.04f, 0.10f, z));
            }
            float ragged = Noise.Value(p * 9, _seed + 71) * 0.16f;
            if (OnLimb(p))
            {
                var q = Plated(p);
                float along = Vector3.Dot(p - q.A, q.B - q.A) / (q.B - q.A).LengthSquared();
                return Geo.Smooth(-0.05f, 0.25f, Vector3.Dot(way, q.Out) + ragged - 0.9f * MathF.Max(0, MathF.Abs(along - 0.5f) - 0.36f) * 5);
            }
            if (p.Z < tailRoot.Z) return Geo.Smooth(-0.45f, -0.15f, way.Y + ragged);
            // Never in the folds beside the keel, where outward is hard to tell.
            if (p.Y < B(0, 2.08f, 0).Y && Vector3.Dot(p - B(0, 1.66f, 0.03f), Geo.Unit(new(0, -0.30f, 0.38f))) > -0.09f * b) return 0;
            return MathF.Abs(p.X) > 0.24f * b ? 0 : Geo.Smooth(0.0f, 0.30f, Vector3.Dot(way, Geo.Unit(new(0, 0.6f, -0.8f))) + ragged);
        };
        _belts = _ => true;
        // Rows counted along the spine, out into the tail, and down each limb.
        _growth = p =>
        {
            if (OnLimb(p)) { var q = Plated(p); return new(Vector3.Dot(p - q.A, Geo.Unit(q.B - q.A)) / 0.115f, 0); }
            return p.Z < tailRoot.Z ? new((tailRoot.Z - p.Z) / 0.105f, 0) : new((2.4f * b + hipY * (l - b) - p.Y + (0.4f - p.Z) * 0.6f - MathF.Abs(p.X) * 0.45f) / (0.125f * b), 0);
        };
        _care = p => 1 + 2.0f * (1 - Geo.Smooth(0.25f, 0.45f, Vector3.Distance(p, H(0, -0.03f, 0.22f)) / b));
        _budget = [3900, 1700, 640, 230];
        (_landmarks["nose"], _landmarks["back"]) = (H(0, 0, 0.47f), B(0, 2.1f, 0));
    }

    /// <summary>A spike hammered flat.</summary>
    /// <param name="wide">The direction in which it is wide.</param>
    /// <param name="thin">How thick it is, as a part of its width.</param>
    private void Blade(string name, string bone, Vector3 root, Vector3 middle, Vector3 tip, float radius, Vector3 wide, float thin, int rows, int sides, int[] budget, float rings)
        => _hard.Add(Pieces.Spike(name, Slot.Chitin, bone, root, middle, tip, radius, rows, sides, budget, Chitin(rings)(root, tip, _seed + (uint)(name.Length * 7 + name[^1])), 1, wide, thin));

    /// <summary>A stiff piece between two joints, a little thicker at both.</summary>
    private void Rod(string name, string bone, Vector3 a, Vector3 b, float start, float end, int[] budget)
        => _hard.Add(Pieces.Rod(name, Slot.Chitin, bone, a, b, start, end, budget, Chitin(2)(a, b, _seed + (uint)(name.Length * 7 + name[^1])), 1));
}

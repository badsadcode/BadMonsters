using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The hollow stalker, in metres of a sculpture a little over two metres tall, modelled upright with hanging arms. That is not how
/// one meets it: it waits on all fours, see AlienMoves.Hollow.cs.
/// </summary>
internal sealed partial class AlienMaker
{
    private void Hollow()
    {
        var own = Rng.For(_recipe.Seed, "hollow");
        float Vary(float by) { float v = own.Signed() * by; return _recipe.Seed == 1 ? 0 : v; }
        float waist = MathF.Pow(1.25f, _recipe["waist"] + Vary(0.5f)), ribbed = MathF.Pow(2.2f, _recipe["ribs"] + Vary(0.5f)), far = MathF.Pow(1.20f, _recipe["reach"] + Vary(0.3f)), grasp = MathF.Pow(1.35f, _recipe["hands"] + Vary(0.3f));
        float neckLong = (_recipe["neck"] + Vary(0.5f)) * 0.10f, big = 1.06f * MathF.Pow(1.18f, _recipe["skull"] + Vary(0.3f)), mane = MathF.Pow(1.7f, _recipe["mane"] + Vary(0.5f)) * MathF.Sqrt(_spikes), ragged = MathF.Pow(1.7f, _recipe["rags"] + Vary(0.5f));
        float b = _body, t = _thick, l = _long, m = _mouthSize, hipY = 1.06f;
        float[] sides = [1, -1];
        Vector3 B(float x, float y, float z) => new(x * b, hipY * l + (y - hipY) * b, z * b);
        Vector2 S(float w, float h) => V(w, h) * b;

        // ---------------- trunk: hips of bone, no belly, a cage of ribs, and a back that has never been straight
        var k = _clay.Limb("trunk");
        k.Tube(B(0, 1.03f, -0.07f), B(0, 1.19f, -0.01f), S(0.105f, 0.085f), S(0.128f, 0.098f), S(0.100f, 0.080f), X, 0.05f);
        k.Tube(B(0, 1.18f, -0.01f), B(0, 1.46f, -0.02f), S(0.098f, 0.080f), S(0.082f, 0.064f) * waist, S(0.125f, 0.100f), X, 0.08f);
        k.Tube(B(0, 1.43f, -0.01f), B(0, 1.82f, 0.08f), S(0.122f, 0.112f), S(0.182f, 0.152f), S(0.155f, 0.118f), X, 0.09f, Z * -0.02f);
        // The hump its mane grows on, and the spine below that, which one can count.
        k.Tube(B(0, 1.60f, -0.11f), B(0, 1.88f, 0.08f), S(0.090f, 0.050f), S(0.110f, 0.066f), S(0.085f, 0.060f), X, 0.09f, new Vector3(0, 0.03f, -0.03f) * b);
        for (int i = 0; i < 7; i++) { var at = Clay.Touch(k.Distance, B(0, 1.14f + i * 0.064f, 0), -Z, 0.4f * b); k.Ball(at + Z * 0.008f * b, 0.019f * b, 0.018f); }
        Vector3 Neck(float y, float z) => B(0, y, z) + new Vector3(0, 0.35f, 0.94f) * neckLong * Geo.Clamp01((z - 0.14f) / 0.26f) * b;
        k.Tube(Neck(1.83f, 0.10f), Neck(1.930f, 0.40f), S(0.088f, 0.085f), S(0.058f, 0.066f), S(0.060f, 0.068f), X, 0.07f, Y * -0.025f * b);
        foreach (float s in sides)
        {
            // Shoulder blade, collar bone, the yoke between neck and arm, and a flat breast.
            k.Tube(B(s * 0.070f, 1.845f, 0.02f), B(s * 0.210f, 1.815f, 0.07f), S(0.062f, 0.058f), S(0.062f, 0.060f), S(0.066f, 0.062f), Z, 0.06f);
            k.Tube(B(s * 0.085f, 1.83f, -0.06f), B(s * 0.120f, 1.62f, -0.10f), S(0.050f, 0.026f), S(0.046f, 0.026f), S(0.018f, 0.016f), X, 0.03f);
            k.Tube(B(s * 0.020f, 1.775f, 0.215f), B(s * 0.185f, 1.845f, 0.110f), 0.016f * b, 0.014f * b, 0.018f * b, 0.02f, new Vector3(0, 0.010f, 0.020f) * b);
            k.Oval(B(s * 0.080f, 1.715f, 0.155f), new Vector3(0.078f, 0.060f, 0.040f) * b, 0.05f);
            // Cords from its collar to its jaw, and the blades of its hips.
            k.Tube(B(s * 0.035f, 1.79f, 0.20f), Neck(1.905f, 0.37f) + X * s * 0.045f * b, 0.019f * b, 0.016f * b, 0.016f * b, 0.02f);
            k.Tube(B(s * 0.045f, 1.215f, -0.080f), B(s * 0.112f, 1.165f, 0.060f), 0.022f * b, 0.027f * b, 0.022f * b, 0.03f, new Vector3(s * 0.045f, 0.02f, 0) * b);
            // Ribs, from the spine around the side and down to the front.
            for (int i = 0; i < 7; i++)
            {
                float y = 1.765f - i * 0.050f, drop = 0.050f + 0.010f * i;
                Vector3 On(float turn, float high) => Clay.Touch(k.Distance, B(0, high, Geo.Lerp(-0.01f, 0.06f, (high - 1.4f) / 0.4f)), new(s * MathF.Sin(turn), 0, MathF.Cos(turn)), 0.6f * b);
                float r = 0.0135f * b, out_ = (0.0085f * ribbed - 0.0045f) * b;
                Vector3[] run = [On(2.65f, y + 0.02f), On(1.95f, y - drop * 0.3f), On(1.25f, y - drop * 0.9f), On(0.55f, y - drop * 1.25f)];
                for (int j = 0; j < 3; j++) { Vector3 Off(Vector3 p) => p + Geo.Unit(p with { Y = 0 }) * (out_ - r); k.Tube(Off(run[j]), Off(run[j + 1]), r * (j == 0 ? 0.7f : 1), r, r * (j == 2 ? 0.55f : 1), 0.014f); }
            }
        }

        // ---------------- head: a bald skull, and a jaw that hangs by its skin
        float drop_ = 0.155f * m;
        Vector3 origin = Neck(1.965f, 0.455f), ahead = Geo.Unit(new(0, -0.20f, 0.98f)), up = Geo.Unit(new(0, 0.98f, 0.20f));
        Vector3 H(float x, float y, float z) => origin + (X * x + up * y + ahead * z) * big * b;
        k.Oval(H(0, 0.068f, -0.015f), new Vector3(0.122f, 0.132f, 0.168f) * big * b, 0.05f);
        k.Tube(H(0, 0.020f, 0.062f), H(0, -0.066f, 0.098f), S(0.092f, 0.078f) * big, S(0.082f, 0.056f) * big, S(0.064f, 0.034f) * big, X, 0.03f);
        // The jaw runs down to a point.
        Vector3 hinge = H(0, -0.095f, 0.005f), chinAt = H(0, -0.115f - drop_, 0.118f);
        k.Tube(Vector3.Lerp(hinge, chinAt, 0.05f) - up * 0.030f * b, chinAt, S(0.072f, 0.030f) * big, S(0.058f, 0.032f) * big, S(0.032f, 0.028f) * big, X, 0.014f);
        foreach (float s in sides)
        {
            // Brow, cheekbone, temple, and the strap of skin that still holds the jaw.
            k.Tube(H(s * 0.018f, 0.052f, 0.150f), H(s * 0.100f, 0.062f, 0.085f), 0.018f * big * b, 0.022f * big * b, 0.018f * big * b, 0.025f);
            k.Tube(H(s * 0.105f, 0.000f, 0.030f), H(s * 0.046f, -0.040f, 0.130f), 0.017f * big * b, 0.022f * big * b, 0.014f * big * b, 0.022f, X * s * 0.012f * b);
            k.Tube(H(s * 0.092f, 0.000f, 0.010f), Vector3.Lerp(hinge, chinAt, 0.30f) + X * s * 0.062f * big * b, 0.020f * big * b, 0.013f * big * b, 0.018f * big * b, 0.018f);
            k.Tube(H(s * 0.080f, 0.020f, -0.060f), Vector3.Lerp(hinge, chinAt, 0.12f) + X * s * 0.064f * big * b, 0.018f * big * b, 0.014f * big * b, 0.018f * big * b, 0.02f);
            // Where the nose was.
            Vector3 bridge = Clay.Touch(k.Distance, H(s * 0.006f, 0.022f, 0.05f), ahead, 0.3f * b), nostril = Clay.Touch(k.Distance, H(s * 0.017f, -0.026f, 0.05f), ahead, 0.3f * b);
            k.Add(new(bridge, nostril, V(0.007f) * big * b, V(0.013f) * big * b, V(0.015f) * big * b, X, 0.006f, cut: true));
            // And where its eyes are, far back.
            Vector3 socket = Clay.Touch(k.Distance, H(s * 0.046f, 0.022f, 0.04f), ahead + X * s * 0.35f, 0.3f * b);
            k.Oval(socket, new Vector3(0.033f, 0.029f, 0.034f) * big * b, 0.012f, null, cut: true);
        }

        _bones.Add("Hips", "Root", B(0, 1.06f, -0.02f), B(0, 1.22f, -0.01f));
        _bones.Add("Spine", "Hips", B(0, 1.22f, -0.01f), B(0, 1.48f, -0.01f));
        _bones.Add("Chest", "Spine", B(0, 1.48f, -0.01f), B(0, 1.82f, 0.08f));
        _bones.Add("Neck", "Chest", Neck(1.83f, 0.12f), Neck(1.93f, 0.38f));
        _bones.Add("Head", "Neck", Neck(1.935f, 0.385f), H(0, 0.02f, 0.16f));
        _bones.Add("Jaw", "Head", H(0, -0.085f, -0.005f), chinAt);
        int hips = Zone("hips", "Hips"), loin = Zone("waist", "Hips", "Spine", "Chest"), chest = Zone("chest", "Spine", "Chest"), collar = Zone("collar", "Chest", "Neck"), neck = Zone("neck", "Neck", "Head"), head = Zone("head", "Head"), jaw = Zone("jaw", "Jaw"), chin = Zone("chin", "Head", "Jaw");

        // Rings from the seat to the skull, 12 points each; 0 on the back, 3 to the left, 6 in front.
        var c = _cage;
        (float Y, float Z, float Lean)[] spots =
        [
            (1.000f, -0.105f, 0.35f), (1.030f, -0.065f, 0.50f), (1.080f, -0.025f, 0.85f), (1.160f, -0.010f, 1.35f), (1.290f, -0.015f, 1.57f), (1.420f, -0.018f, 1.57f), (1.540f, -0.005f, 1.50f), (1.650f, 0.015f, 1.40f),
            (1.730f, 0.035f, 1.25f), (1.800f, 0.070f, 1.05f), (1.850f, 0.130f, 0.75f), (1.885f, 0.220f, 0.45f), (1.915f, 0.315f, 0.25f), (1.945f, 0.400f, 0.05f), (1.975f, 0.470f, -0.20f),
        ];
        int[][] rows = [.. spots.Select(p => c.Ring(Neck(p.Y, p.Z), new(0, MathF.Cos(p.Lean), -MathF.Sin(p.Lean)), X, Pieces.Around(12), k.Distance, 0.50f * b))];
        int back = c.Chart("back", 0.95f), belly = c.Chart("front", 0.95f), nape = c.Chart("neck", 1.0f), throat = c.Chart("throat", 0.9f), face = c.Chart("face", 1.7f, true), under = c.Chart("lower jaw", 1.5f, true), mouth = c.Chart("mouth", 1.0f);
        bool Up(int i) => i is < 3 or >= 9;
        Shell(rows, [(2, 4), (2, 8), (8, 3), (8, 9)], (r, i) => r < 10 ? Up(i) ? back : belly : r < 13 ? Up(i) ? nape : throat : Up(i) ? face : under, 0,
            (r, _) => r < 3 ? hips : r < 6 ? loin : r < 9 ? chest : r < 11 ? collar : r < 12 ? neck : head);
        Pieces.Close(c, [.. Enumerable.Range(0, 12).Select(i => rows[0][(i + 3) % 12])], belly, hips);

        // ---------------- mouth
        // Height of the edge of its upper and its lower jaw.
        float High(float z) => Geo.Lerp(-0.098f, -0.104f, z / 0.14f);
        float Low(float z) => Geo.Lerp(-0.112f, -0.095f - drop_ / big, Geo.Clamp01((z - 0.01f) / 0.12f));
        Vector3 Lip(int i, float off)
        {
            bool top = Up(i);
            var (x, z) = (i % 6 is 0 ? 6 : i % 6 == 3 ? 3 : i % 6 is 1 or 5 ? 1 : 2) switch { 6 => (0f, top ? 0.152f : 0.140f), 1 => (top ? 0.040f : 0.022f, top ? 0.142f : 0.125f), 2 => (top ? 0.064f : 0.045f, top ? 0.095f : 0.075f), _ => (0.074f, 0.022f) };
            float side = i is > 0 and < 6 ? 1 : i is > 6 ? -1 : 0;
            return H(side * x, i is 3 or 9 ? -0.104f : top ? High(z) + off : Low(z) - off, z);
        }
        int[] rim = [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Lip(i, 0.006f), 10)))];
        static float at_(float f) => 0.4f + 0.6f * Geo.Smooth(0.3f, 0.75f, f);
        var last = rows[^1];
        Vector3[] from = [.. last.Select(i => c.Points[i])];
        foreach (float f in (float[])[0.27f, 0.52f, 0.77f, 1])
        {
            int[] ring = f == 1 ? rim : [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Vector3.Lerp(from[i], c.Points[rim[i]], f) + (i is 3 or 9 ? default : Up(i) ? (up * 0.03f + ahead * 0.05f) * b : up * -0.050f * b * at_(f)), 14)))];
            float at = f;
            c.Join(last, ring, i => Up(i) ? (face, head) : (under, i is 3 or 8 && at < 0.6f ? chin : jaw));
            last = ring;
        }
        var gap = new Lump(H(0, -0.106f, 0.018f), H(0, -0.106f - drop_ * 0.66f / big, 0.190f), V(0.085f, 0.007f) * big * b, V(0.095f * big, drop_ * 0.24f) * b, V(0.110f * big, drop_ * 0.60f) * b, X, 0.010f);
        _clay.Carve(gap);
        Pocket(rim, [0.14f, 0.5f, 1], (i, d) =>
        {
            var p = Lip(i, 0) - origin;
            float x = Vector3.Dot(p, X) / b / big, y = Vector3.Dot(p, up) / b / big, z = Vector3.Dot(p, ahead) / b / big;
            return H(x * Geo.Lerp(0.86f, 0.55f, d), Geo.Lerp(y, -0.106f + MathF.Sign(y + 0.106f) * 0.010f, d), Geo.Lerp(z - 0.014f, 0.006f + z * 0.10f, d));
        }, 2, 4, mouth, i => Up(i) ? head : jaw, head);
        _inside = p => Geo.Smooth(0.011f, 0.002f, gap.Distance(p)) * Geo.Smooth(0.165f * big * b, 0.140f * big * b, Vector3.Dot(p - origin, ahead));

        // ---------------- teeth: long and few, and no two alike
        var Fang = Growing(Bone * 0.42f, Bone * 0.95f, 0, 0.35f);
        var random = Rng.For(_recipe.Seed, "teeth");
        Vector3 Rooted(Vector3 foot, Vector3 way) { for (int n = 0; n < 30 && _clay.Distance(foot) > -0.006f * b; n++) foot += way * 0.003f * b; return foot; }
        foreach (float s in sides)
        {
            string mark = s > 0 ? "L" : "R";
            void Row(string name, string bone, float[] sizes, bool top)
            {
                float way = top ? -1 : 1;
                for (int i = 0; i < sizes.Length; i++)
                {
                    // Around the front of the jaw and back along its side.
                    float f = (i + 0.5f) / sizes.Length, size = sizes[i] * _spikes * random.Range(0.85f, 1.2f);
                    float x = (top ? 0.064f : 0.040f) * MathF.Sin(MathF.Min(1, f * 1.5f) * MathF.PI / 2), z = (top ? 0.132f : 0.117f) - (top ? 0.085f : 0.065f) * f * f;
                    var foot = Rooted(H(s * x * 0.90f, top ? High(z) : Low(z), z - 0.006f), up * -way);
                    Spike($"{name}tooth {i + 1} {mark}", Slot.Teeth, bone, foot, foot + (up * way * 0.030f * size + X * s * 0.004f + ahead * 0.006f) * b, foot + (up * way * 0.064f * size + ahead * random.Range(-0.008f, 0.004f)) * b, 0.0105f * MathF.Sqrt(size) * b, 2, 4, [10, 4, 0, 0], Fang, 1.3f);
                }
            }
            Row("", "Head", [0.75f, 1.15f, 0.65f, 1.0f, 0.6f, 0.75f], true);
            Row("lower ", "Jaw", [1.0f, 1.25f, 0.7f, 0.9f, 0.55f], false);
            Eye("eye " + mark, "Head", H(s * 0.030f, 0.018f, 0.020f), Geo.Unit(X * s * 0.36f + ahead * 0.92f), 0.0180f * _eyes * b, 0.4f * b, 0.1f, brow: 0.8f);
        }

        // ---------------- arms that reach the ground without much bending, and legs that can fold up under its chin
        var (arms, legs) = (new Vector3[2][], new Vector3[2][]);
        List<Func<Part>> fingers = [];
        for (int side = 0; side < 2; side++)
        {
            float s = sides[side], reach = l * far;
            string mark = s > 0 ? "L" : "R";
            Vector3 shoulder = B(s * 0.235f, 1.795f, 0.075f), elbow = shoulder + new Vector3(s * 0.130f, -0.475f, -0.115f) * reach, wrist = elbow + new Vector3(s * 0.025f, -0.485f, 0.190f) * reach, palm = wrist + new Vector3(-s * 0.010f, -0.115f, 0.035f) * grasp;
            arms[side] = [shoulder, elbow, wrist, palm];
            Grow(new()
            {
                Name = "arm" + mark, Bones = ["UpperArm" + mark, "LowerArm" + mark, "Hand" + mark], Parent = "Chest", Joints = arms[side], Wide = Z,
                Sizes = [V(0.078f, 0.072f) * t, V(0.050f, 0.046f) * t, V(0.036f, 0.032f) * t, V(0.034f, 0.046f) * t], Rows = [3, 4, 1], End = End.Point, Muscle = 0.75f, Melt = 0.07f,
            }, Hole(rows, 8, s > 0 ? 3 : 9));
            var arm = _clay["arm" + mark];
            arm.Oval(shoulder + new Vector3(s * 0.016f, 0.004f, 0), new Vector3(0.072f, 0.080f, 0.080f) * t, 0.03f);
            // The elbow is a knob, and the forearm is thick below it.
            arm.Ball(elbow - Z * 0.022f * t, 0.044f * t, 0.03f);
            arm.Tube(Vector3.Lerp(elbow, wrist, 0.06f), Vector3.Lerp(elbow, wrist, 0.62f), V(0.044f) * t, V(0.058f, 0.050f) * t, V(0.036f) * t, Z, 0.03f);

            Fingers(wrist, palm, s, mark, grasp, t, fingers);

            Vector3 hip = B(s * 0.110f, 1.065f, -0.015f), knee = new(hip.X + s * 0.050f, 0.600f * l, hip.Z + 0.115f * l), heel = new(knee.X + s * 0.005f, 0.165f * l, knee.Z - 0.185f * l), toe = new(heel.X + s * 0.005f, 0.045f, heel.Z + 0.130f);
            legs[side] = [hip, knee, heel, toe];
            Grow(new()
            {
                Name = "leg" + mark, Bones = ["UpperLeg" + mark, "LowerLeg" + mark, "Foot" + mark], Parent = "Hips", Joints = legs[side], Wide = X,
                Sizes = [V(0.082f, 0.098f) * t, V(0.058f, 0.062f) * t, V(0.040f, 0.046f) * t, V(0.056f, 0.050f) * t], Rows = [3, 4, 1], End = End.Foot, Foot = V(0.066f, 0.095f) * t, Instep = 0.070f, Muscle = 0.75f, Melt = 0.07f,
            }, Hole(rows, 2, s > 0 ? 4 : 8));
            Spread("leg", "Foot" + mark, toe with { Y = 0 }, V(0.084f, 0.105f) * t, 0.090f, s, mark, random);
            _clay["leg" + mark].Oval(knee + Z * 0.020f * t, new Vector3(0.050f, 0.060f, 0.046f) * t, 0.03f).Tube(Vector3.Lerp(knee, heel, 0.08f) - Z * 0.026f * t, Vector3.Lerp(knee, heel, 0.55f) - Z * 0.020f * t, 0.040f * t, 0.046f * t, 0.026f * t, 0.03f).Ball(new Vector3(heel.X, 0.050f, heel.Z - 0.020f), 0.042f * t, 0.05f);
        }

        // ---------------- skin, before anything that wears it
        for (int side = 0; side < 2; side++)
        {
            float s = sides[side];
            foreach (var j in (Vector3[][])[arms[side], legs[side]])
            {
                Mark(MarkKind.Fold, j[1], j[2], 0.11f * t, 0.8f);
                Mark(MarkKind.Fold, j[2], j[3], 0.08f * t, 0.8f);
                Mark(MarkKind.Flush, Vector3.Lerp(j[1], j[2], 0.55f), j[3], 0.13f * t, 0.45f);
                Mark(MarkKind.Flush, j[3], j[3] + (j[3] - j[2]) * 1.4f, 0.17f * t, 0.75f);
            }
            Mark(MarkKind.Raw, Vector3.Lerp(arms[side][0], arms[side][1], 0.5f), Vector3.Lerp(arms[side][1], arms[side][2], 0.3f), 0.07f * t, 0.35f);
            // Eaten through: under the ribs, at the shoulder blade, on the outside of a thigh.
            Mark(MarkKind.Hole, B(s * 0.15f, 1.52f, 0.02f), B(s * 0.10f, 1.34f, 0.04f), 0.115f * b, side == 0 ? 1 : 0.8f);
            Mark(MarkKind.Hole, B(s * 0.12f, 1.76f, -0.10f), B(s * 0.15f, 1.64f, -0.08f), 0.085f * b, side == 0 ? 0.7f : 1);
            Mark(MarkKind.Hole, Vector3.Lerp(legs[side][0], legs[side][1], 0.25f) + X * s * 0.06f, Vector3.Lerp(legs[side][0], legs[side][1], 0.55f) + X * s * 0.05f, 0.080f * b, 0.75f);
            Mark(MarkKind.Raw, B(s * 0.15f, 1.56f, 0.03f), B(s * 0.09f, 1.30f, 0.05f), 0.13f * b, 0.55f);
        }
        _grain.AddRange([(B(0, 1.10f, 0), B(0, 1.80f, 0.06f), 0.20f * b), (Neck(1.83f, 0.10f), H(0, 0, -0.08f), 0.11f * b), (Vector3.Lerp(hinge, chinAt, 0.1f), chinAt, 0.07f * b)]);
        for (int i = 0; i < 12; i++) Mark(MarkKind.Tender, c.Points[rim[i]], c.Points[rim[(i + 1) % 12]], 0.020f * b, 0.9f);
        // Blood from the cheeks down.
        Mark(MarkKind.Flush, H(0, -0.085f, 0.150f), H(0, -0.085f, 0.050f), 0.060f * big * b, 0.8f);
        Mark(MarkKind.Flush, Vector3.Lerp(hinge, chinAt, 0.3f), chinAt - up * 0.10f * b, 0.085f * big * b, 1);
        var skin = new Starved { Palette = Colours.Skin, Marks = [.. _marks], Grain = [.. _grain], Inside = _inside, Seed = _seed, Rough = _recipe["rough"] * 0.8f, Raw = _recipe["raw"], Wet = _recipe["wet"], Dirt = _recipe["dirt"], Dark = Used, Holes = _recipe["holes"] };
        // Pale where it is skull, dark where it touches the world.
        float Used(Vector3 p)
        {
            float most = 0;
            foreach (var j in (Vector3[][])[.. arms, .. legs]) { float f = Geo.Along(p, j[1], j[3]); most = MathF.Max(most, Geo.Smooth(0.1f, 0.9f, f) * (1 - Geo.Smooth(0.10f, 0.20f, Vector3.Distance(p, j[1]) < Vector3.Distance(p, j[3]) ? Geo.ToSegment(p, j[1], j[3]) : 0))); }
            return most;
        }
        _finish = skin;
        _hard.AddRange(_toes.Select(toe => toe()));
        _hard.AddRange(fingers.Select(f => f()));

        // ---------------- mane: three rows of bent spines over neck and shoulders, one further down
        for (int i = 0; i < 24; i++)
        {
            int row = i % 3 - 1;
            float f = i / 23f, out_ = row * Geo.Lerp(0.045f, 0.060f, MathF.Sin(f * MathF.PI)) * (f > 0.85f ? 0 : 1), high = (0.105f + 0.190f * MathF.Pow(MathF.Max(0, MathF.Sin(MathF.PI * (0.10f + f * 0.88f))), 0.8f)) * random.Range(0.75f, 1.2f) * mane * (row == 0 ? 1.12f : 0.9f);
            // From the back of its head along neck and hump down to the loin.
            Vector3 inner = f < 0.35f ? Neck(Geo.Lerp(1.930f, 1.840f, f / 0.35f), Geo.Lerp(0.30f, 0.11f, f / 0.35f)) : B(0, Geo.Lerp(1.82f, 1.30f, (f - 0.35f) / 0.65f), Geo.Lerp(0.06f, -0.01f, (f - 0.35f) / 0.65f));
            float lean = Geo.Lerp(0.15f, 1.50f, Geo.Clamp01(f / 0.55f));
            Vector3 foot = Clay.Touch(k.Distance, inner + X * out_ * b, Geo.Unit(new Vector3(row * 0.25f, MathF.Cos(lean), -MathF.Sin(lean))), 0.5f * b), grow = Geo.Unit(Clay.Slope(k.Distance, foot, 0.03f));
            string bone = f < 0.30f ? "Neck" : f < 0.80f ? "Chest" : "Spine";
            // Out of the back first, then down along it.
            Vector3 trail = Geo.Unit(Geo.Lerp(0.5f, 1, f) * -Y - Z * 0.8f + X * (row * 0.3f + random.Signed() * 0.25f)), tip = foot + (grow * 0.62f + trail * 0.75f) * high * b;
            _hard.Add(Pieces.Spike($"spine {i + 1}", Slot.Horn, bone, foot - grow * 0.022f * b, foot + (grow * 0.56f + trail * 0.20f) * high * b, tip, (0.014f + 0.060f * high) * b, 4, 4, [20, 10, 4, 0], Growing(Colours.Shell, Colours.ShellTip, 2, 0.5f)(foot, tip, _seed + (uint)i), 1.0f));
        }

        // ---------------- what hangs off it
        // Two pieces on two bones, so that it can swing. Modelled as it hangs when the arms and the body are upright.
        var colour = Growing(Colours.Skin.Flush * 0.60f, Colours.Skin.Flush * 0.24f, 0, 0.45f);
        void Torn(string name, string bone, Vector3 at, Vector3 middle, Vector3 tip, float broad, Vector3 wide, int[] budget, int cuts, float thin) => _hard.Add(Pieces.Spike(name, Slot.Skin, bone, at, middle, tip, broad * b, cuts, 4, budget, colour(at, tip, _seed + (uint)name.Length), 0.9f, wide, thin));
        void Rag(int i, string parent, Vector3 from_, float length, float broad, Vector3 wide)
        {
            length *= ragged * b;
            Vector3 middle = from_ - Y * length * 0.45f, end = from_ - Y * length + X * random.Signed() * 0.02f;
            _bones.Add($"Rag{i}_1", parent, from_, middle);
            _bones.Add($"Rag{i}_2", $"Rag{i}_1", middle, end);
            _hard.Add(Pieces.Rod($"rag {i}", Slot.Skin, $"Rag{i}_1", from_ + Y * 0.02f * b, middle, broad * b, broad * 0.60f * b, [18, 8, 0, 0], colour(from_, end, _seed + (uint)i), 0.8f));
            _hard.Add(Pieces.Spike($"end of rag {i}", Slot.Skin, $"Rag{i}_2", middle + Y * 0.012f * b, Vector3.Lerp(middle, end, 0.5f), end, broad * 0.64f * b, 2, 4, [12, 6, 0, 0], colour(from_, end, _seed + (uint)i), 0.8f, wide, 0.6f));
        }
        Vector3 Under(Vector3 at, Vector3 way) => Clay.Touch(k.Distance, at, Geo.Unit(way), 0.5f * b);
        Rag(1, "Chest", Under(B(0.05f, 1.56f, 0.02f), new(0.3f, 0, 1)), 0.34f, 0.0150f, X);
        Rag(2, "Chest", Under(B(-0.06f, 1.62f, 0.02f), new(-0.4f, 0, 1)), 0.25f, 0.0130f, X);
        Rag(3, "Hips", Under(B(0.02f, 1.10f, 0), new(0.25f, 0, 1)), 0.38f, 0.0170f, X);
        Rag(4, "Hips", Under(B(-0.03f, 1.10f, 0), new(-0.55f, 0, 1)), 0.28f, 0.0140f, X);
        for (int side = 0; side < 2; side++)
        {
            string mark = side == 0 ? "L" : "R";
            Vector3 at = Vector3.Lerp(arms[side][1], arms[side][2], side == 0 ? 0.22f : 0.42f) - Z * 0.030f * t;
            Rag(5 + side, "LowerArm" + mark, at, side == 0 ? 0.24f : 0.30f, 0.0130f, Z);
            // Strings of skin between its jaws, and behind them.
            float s = sides[side];
            Vector3 cheek = H(s * 0.080f, -0.062f, 0.062f);
            Torn($"cheek shred {mark}", "Head", cheek + up * 0.02f * b, cheek - up * 0.05f * b + X * s * 0.004f, cheek - up * (side == 0 ? 0.135f : 0.100f) * ragged * b - ahead * 0.015f * b, 0.011f, ahead, [10, 4, 0, 0], 2, 0.5f);
            Vector3 gill = OnSkin(H(s * 0.12f, -0.030f, -0.035f), "trunk");
            Torn($"jaw shred {mark}", "Head", gill + up * 0.02f * b, gill - up * 0.06f * b - ahead * 0.02f * b, gill - (up * 0.13f + ahead * 0.07f) * ragged * b, 0.015f, ahead, [10, 4, 0, 0], 2, 0.36f);
        }
        // Its chin ends in a hook of skin and bone.
        Vector3 back_ = chinAt - ahead * 0.012f * b;
        _hard.Add(Pieces.Spike("chin hook", Slot.Skin, "Jaw", back_ + up * 0.032f * b, back_ - up * 0.035f * b + ahead * 0.008f * b, back_ - up * 0.105f * MathF.Sqrt(ragged) * b + ahead * 0.022f * b, 0.034f * big * b, 3, 5, [20, 10, 4, 0], skin, 1, X, 0.75f));

        _care = p => 1 + 2.0f * (1 - Geo.Smooth(0.20f, 0.34f, Vector3.Distance(p, H(0, -0.06f, 0.07f)) / b));
        _budget = [2500, 1060, 400, 130];
        (_landmarks["nose"], _landmarks["back"]) = (H(0, 0, 0.16f), B(0, 1.9f, 0));
    }

    /// <summary>A hand that ends in four long fingers and a thumb, two bones each, and each with a claw from its last knuckle on.</summary>
    /// <param name="made">Gets the fingers. They wear the skin of the body, so they are made when that is finished.</param>
    private void Fingers(Vector3 wrist, Vector3 palm, float s, string mark, float grasp, float t, List<Func<Part>> made)
    {
        Vector3 down = Geo.Unit(palm - wrist), across = Geo.Across(X * s, down), top = Vector3.Cross(down, across) * s;
        if (top.Z < 0) top = -top;
        for (int i = 0; i < 5; i++)
        {
            // Four fingers, and a thumb that stands off on the inside.
            bool thumb = i == 4;
            float fan = thumb ? -1.05f : (i - 1.4f) * 0.23f, len = (thumb ? 0.74f : i switch { 1 => 1.08f, 2 => 1.04f, 3 => 0.90f, _ => 1 }) * grasp, r = (thumb ? 0.0205f : 0.0195f) * t;
            Vector3 aim = Geo.Unit(down * MathF.Cos(fan) + across * MathF.Sin(fan) + top * 0.30f), foot = palm + across * (thumb ? -0.030f : (i - 1.5f) * 0.024f) * t - down * (thumb ? 0.070f * grasp : 0.010f);
            Vector3 knuckle = foot + aim * 0.125f * len, curl = Geo.Unit(aim - top * 0.75f), point = knuckle + curl * (0.115f + 0.070f * _spikes) * len;
            string n = thumb ? "Thumb" : "Finger" + (i + 1), name = thumb ? "thumb" : "finger " + (i + 1);
            _clay["arm" + mark].Ball(foot, r * 1.05f, 0.025f);
            _bones.Add(n + "A" + mark, "Hand" + mark, foot, knuckle);
            _bones.Add(n + "B" + mark, n + "A" + mark, knuckle, point);
            made.Add(() => Pieces.Rod($"{name} {mark}", Slot.Skin, n + "A" + mark, foot - aim * 0.016f, knuckle, r, r * 1.12f, [24, 12, 6, 0], _finish!, 0.9f));
            // From the last knuckle on the finger is its own claw.
            Spike($"{name} claw {mark}", Slot.Claws, n + "B" + mark, knuckle - curl * 0.012f, Vector3.Lerp(knuckle, point, 0.5f) + top * 0.022f * len, point, r * 1.06f, 3, 5, [22, 12, 6, 4], Growing(Colours.Skin.Side * 0.75f, Colours.Shell * 0.8f, 3, 0.45f), 1);
            Mark(MarkKind.Fold, knuckle, foot, 0.035f * t, 0.5f);
        }
    }

    /// <summary>Strips of skin that hang off the stalker, two bones each.</summary>
    internal const int Rags = 6;
}

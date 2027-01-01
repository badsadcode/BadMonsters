using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The fungal siren, in metres of a sculpture two and a half metres tall. A thin upright body, and what has grown out of it: caps on
/// the skull, shelves over chest, back, hips and arms. The fungus is what one sees; the body only carries it.
/// </summary>
internal sealed partial class AlienMaker
{
    /// <summary>Long strings of slime on the rim of its cap, two bones each.</summary>
    internal const int Threads = 3;

    private void Siren()
    {
        var own = Rng.For(_recipe.Seed, "siren");
        float Vary(float by) { float v = own.Signed() * by; return _recipe.Seed == 1 ? 0 : v; }
        float waist = MathF.Pow(1.25f, _recipe["waist"] + Vary(0.5f)), far = MathF.Pow(1.18f, _recipe["reach"] + Vary(0.3f)), grasp = 0.95f * MathF.Pow(1.35f, _recipe["hands"] + Vary(0.3f)), neckLong = (_recipe["neck"] + Vary(0.4f)) * 0.08f;
        float capSize = MathF.Pow(1.4f, _recipe["cap"] + Vary(0.45f)), dome = 0.30f * MathF.Pow(2.2f, _recipe["dome"] + Vary(0.5f)), frill = MathF.Pow(1.9f, _recipe["frill"] + Vary(0.4f)), mantle = MathF.Pow(1.35f, _recipe["mantle"] + Vary(0.4f)), skirt = MathF.Pow(1.35f, _recipe["skirt"] + Vary(0.4f)), strings = MathF.Pow(1.9f, _recipe["threads"] + Vary(0.5f));
        const float big = 0.84f, hipY = 1.24f;
        float b = _body, t = _thick, l = _long, m = _mouthSize;
        float[] sides = [1, -1];
        Vector3 B(float x, float y, float z) => new(x * b, hipY * l + (y - hipY) * b, z * b);
        Vector2 S(float w, float h) => V(w, h) * b;

        // ---------------- trunk: narrow, upright, its ribs just showing
        var k = _clay.Limb("trunk");
        k.Tube(B(0, 1.205f, -0.040f), B(0, 1.370f, -0.010f), S(0.112f, 0.086f), S(0.146f, 0.104f), S(0.108f, 0.084f), X, 0.05f);
        k.Tube(B(0, 1.360f, -0.010f), B(0, 1.640f, -0.005f), S(0.110f, 0.084f), S(0.083f, 0.068f) * waist, S(0.118f, 0.092f), X, 0.08f);
        k.Tube(B(0, 1.610f, -0.005f), B(0, 1.930f, 0.000f), S(0.114f, 0.092f), S(0.156f, 0.116f), S(0.095f, 0.070f), X, 0.09f);
        for (int i = 0; i < 8; i++) { var at = Clay.Touch(k.Distance, B(0, 1.34f + i * 0.066f, 0), -Z, 0.4f * b); k.Ball(at + Z * 0.010f * b, 0.016f * b, 0.018f); }
        Vector3 Neck(float y, float z) => B(0, y, z) + new Vector3(0, 0.95f, 0.30f) * neckLong * Geo.Clamp01((y - 1.96f) / 0.19f) * b;
        k.Tube(Neck(1.920f, -0.005f), Neck(2.165f, 0.075f), S(0.066f, 0.060f), S(0.045f, 0.050f), S(0.050f, 0.054f), X, 0.06f, Z * -0.012f * b);
        foreach (float s in sides)
        {
            k.Tube(B(s * 0.050f, 1.930f, -0.010f), B(s * 0.180f, 1.895f, -0.005f), S(0.048f, 0.048f), S(0.046f, 0.046f), S(0.052f, 0.052f), Z, 0.06f);
            k.Tube(B(s * 0.070f, 1.905f, -0.070f), B(s * 0.100f, 1.720f, -0.095f), S(0.044f, 0.022f), S(0.040f, 0.022f), S(0.016f, 0.014f), X, 0.03f);
            k.Tube(B(s * 0.018f, 1.895f, 0.078f), B(s * 0.170f, 1.925f, 0.020f), 0.013f * b, 0.012f * b, 0.015f * b, 0.02f, new Vector3(0, 0.008f, 0.018f) * b);
            k.Tube(B(s * 0.026f, 1.900f, 0.068f), Neck(2.130f, 0.050f) + X * s * 0.040f * b, 0.014f * b, 0.013f * b, 0.014f * b, 0.02f);
            k.Tube(B(s * 0.050f, 1.395f, -0.070f), B(s * 0.128f, 1.345f, 0.045f), 0.020f * b, 0.024f * b, 0.020f * b, 0.03f, new Vector3(s * 0.045f, 0.02f, 0) * b);
            for (int i = 0; i < 5; i++)
            {
                float y = 1.815f - i * 0.046f, drop = 0.040f + 0.010f * i;
                Vector3 On(float turn, float high) => Clay.Touch(k.Distance, B(0, high, 0), new(s * MathF.Sin(turn), 0, MathF.Cos(turn)), 0.6f * b);
                float r = 0.0115f * b;
                Vector3[] run = [On(2.5f, y + 0.02f), On(1.7f, y - drop * 0.4f), On(0.7f, y - drop * 1.2f)];
                for (int j = 0; j < 2; j++) { Vector3 Off(Vector3 p) => p + Geo.Unit(p with { Y = 0 }) * (0.0035f * b - r); k.Tube(Off(run[j]), Off(run[j + 1]), r * (j == 0 ? 0.7f : 1), r, r * (j == 1 ? 0.55f : 1), 0.014f); }
            }
        }

        // ---------------- head: a long face that the cap has eaten into, and a mouth that is always open
        float drop_ = 0.120f * m;
        Vector3 origin = Neck(2.215f, 0.105f), ahead = Geo.Unit(new(0, -0.14f, 0.99f)), up = Geo.Unit(new(0, 0.99f, 0.14f));
        Vector3 H(float x, float y, float z) => origin + (X * x + up * y + ahead * z) * big * b;
        k.Oval(H(0, 0.068f, -0.030f), new Vector3(0.112f, 0.130f, 0.145f) * big * b, 0.05f);
        k.Tube(H(0, 0.020f, 0.045f), H(0, -0.072f, 0.082f), S(0.084f, 0.078f) * big, S(0.073f, 0.054f) * big, S(0.056f, 0.033f) * big, X, 0.03f);
        Vector3 hinge = H(0, -0.098f, -0.008f), chinAt = H(0, -0.116f - drop_, 0.098f);
        k.Tube(Vector3.Lerp(hinge, chinAt, 0.05f) - up * 0.028f * b, chinAt, S(0.064f, 0.029f) * big, S(0.051f, 0.030f) * big, S(0.028f, 0.027f) * big, X, 0.014f);
        foreach (float s in sides)
        {
            k.Tube(H(s * 0.018f, 0.050f, 0.122f), H(s * 0.092f, 0.058f, 0.062f), 0.015f * big * b, 0.018f * big * b, 0.015f * big * b, 0.025f);
            k.Tube(H(s * 0.098f, -0.004f, 0.012f), H(s * 0.042f, -0.046f, 0.110f), 0.016f * big * b, 0.020f * big * b, 0.013f * big * b, 0.022f, X * s * 0.010f * b);
            k.Tube(H(s * 0.084f, -0.004f, -0.006f), Vector3.Lerp(hinge, chinAt, 0.32f) + X * s * 0.053f * big * b, 0.020f * big * b, 0.014f * big * b, 0.017f * big * b, 0.018f);
            k.Tube(H(s * 0.074f, 0.016f, -0.070f), Vector3.Lerp(hinge, chinAt, 0.12f) + X * s * 0.058f * big * b, 0.018f * big * b, 0.014f * big * b, 0.018f * big * b, 0.02f);
            Vector3 bridge = Clay.Touch(k.Distance, H(s * 0.006f, 0.014f, 0.03f), ahead, 0.3f * b), nostril = Clay.Touch(k.Distance, H(s * 0.014f, -0.034f, 0.03f), ahead, 0.3f * b);
            k.Add(new(bridge, nostril, V(0.006f) * big * b, V(0.011f) * big * b, V(0.012f) * big * b, X, 0.006f, cut: true));
            Vector3 socket = Clay.Touch(k.Distance, H(s * 0.043f, 0.018f, 0.02f), ahead + X * s * 0.35f, 0.3f * b);
            k.Oval(socket, new Vector3(0.032f, 0.030f, 0.032f) * big * b, 0.012f, null, cut: true);
        }

        _bones.Add("Hips", "Root", B(0, 1.24f, -0.02f), B(0, 1.40f, -0.01f));
        _bones.Add("Spine", "Hips", B(0, 1.40f, -0.01f), B(0, 1.64f, -0.005f));
        _bones.Add("Chest", "Spine", B(0, 1.64f, -0.005f), B(0, 1.93f, 0));
        _bones.Add("Neck", "Chest", Neck(1.945f, 0.005f), Neck(2.150f, 0.070f));
        _bones.Add("Head", "Neck", Neck(2.155f, 0.072f), H(0, 0.02f, 0.14f));
        _bones.Add("Jaw", "Head", H(0, -0.088f, -0.012f), chinAt);
        int hips = Zone("hips", "Hips"), loin = Zone("waist", "Hips", "Spine", "Chest"), chest = Zone("chest", "Spine", "Chest"), collar = Zone("collar", "Chest", "Neck"), neck = Zone("neck", "Neck", "Head"), head = Zone("head", "Head"), jaw = Zone("jaw", "Jaw"), chin = Zone("chin", "Head", "Jaw");

        // Rings from the seat to the skull, 12 points each; 0 on the back, 3 to the left, 6 in front.
        var c = _cage;
        (float Y, float Z, float Lean)[] spots =
        [
            (1.180f, -0.085f, 0.35f), (1.210f, -0.055f, 0.50f), (1.260f, -0.025f, 0.85f), (1.345f, -0.012f, 1.35f), (1.460f, -0.010f, 1.57f), (1.585f, -0.006f, 1.57f), (1.700f, -0.004f, 1.57f), (1.795f, -0.002f, 1.57f),
            (1.870f, 0.000f, 1.55f), (1.935f, 0.002f, 1.50f), (1.985f, 0.012f, 1.35f), (2.050f, 0.034f, 1.20f), (2.110f, 0.056f, 1.02f), (2.160f, 0.085f, 0.62f), (2.205f, 0.125f, 0.02f),
        ];
        int[][] rows = [.. spots.Select(p => c.Ring(Neck(p.Y, p.Z), new(0, MathF.Cos(p.Lean), -MathF.Sin(p.Lean)), X, Pieces.Around(12), k.Distance, 0.50f * b))];
        int back = c.Chart("back", 0.95f), belly = c.Chart("front", 0.95f), nape = c.Chart("neck", 1.0f), throat = c.Chart("throat", 0.9f), face = c.Chart("face", 1.7f, true), under = c.Chart("lower jaw", 1.5f, true), mouth = c.Chart("mouth", 1.0f);
        bool Up(int i) => i is < 3 or >= 9;
        Shell(rows, [(2, 4), (2, 8), (8, 3), (8, 9)], (r, i) => r < 10 ? Up(i) ? back : belly : r < 13 ? Up(i) ? nape : throat : Up(i) ? face : under, 0,
            (r, _) => r < 3 ? hips : r < 6 ? loin : r < 9 ? chest : r < 11 ? collar : r < 12 ? neck : head);
        Pieces.Close(c, [.. Enumerable.Range(0, 12).Select(i => rows[0][(i + 3) % 12])], belly, hips);

        // ---------------- mouth
        float High(float z) => Geo.Lerp(-0.100f, -0.108f, z / 0.12f);
        float Low(float z) => Geo.Lerp(-0.114f, -0.096f - drop_, Geo.Clamp01((z - 0.005f) / 0.10f));
        Vector3 Lip(int i, float off)
        {
            bool top = Up(i);
            var (x, z) = (i % 6 is 0 ? 6 : i % 6 == 3 ? 3 : i % 6 is 1 or 5 ? 1 : 2) switch { 6 => (0f, top ? 0.128f : 0.116f), 1 => (top ? 0.035f : 0.019f, top ? 0.118f : 0.103f), 2 => (top ? 0.055f : 0.039f, top ? 0.078f : 0.060f), _ => (0.064f, 0.010f) };
            float side = i is > 0 and < 6 ? 1 : i is > 6 ? -1 : 0;
            return H(side * x, i is 3 or 9 ? -0.106f : top ? High(z) + off : Low(z) - off, z);
        }
        int[] rim = [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Lip(i, 0.006f), 10)))];
        var last = rows[^1];
        Vector3[] from = [.. last.Select(i => c.Points[i])];
        foreach (float f in (float[])[0.27f, 0.52f, 0.77f, 1])
        {
            int[] ring = f == 1 ? rim : [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Vector3.Lerp(from[i], c.Points[rim[i]], f) + (i is 3 or 9 ? default : Up(i) ? (up * 0.03f + ahead * 0.05f) * b : up * -0.040f * b * (0.4f + 0.6f * Geo.Smooth(0.3f, 0.75f, f))), 14)))];
            float at = f;
            c.Join(last, ring, i => Up(i) ? (face, head) : (under, i is 3 or 8 && at < 0.6f ? chin : jaw));
            last = ring;
        }
        var gap = new Lump(H(0, -0.108f, 0.005f), H(0, -0.108f - drop_ * 0.66f, 0.165f), V(0.073f, 0.007f) * big * b, V(0.080f, drop_ * 0.24f) * big * b, V(0.092f, drop_ * 0.60f) * big * b, X, 0.010f);
        _clay.Carve(gap);
        Pocket(rim, [0.14f, 0.5f, 1], (i, d) =>
        {
            var p = Lip(i, 0) - origin;
            float x = Vector3.Dot(p, X) / b / big, y = Vector3.Dot(p, up) / b / big, z = Vector3.Dot(p, ahead) / b / big;
            return H(x * Geo.Lerp(0.86f, 0.55f, d), Geo.Lerp(y, -0.108f + MathF.Sign(y + 0.108f) * 0.010f, d), Geo.Lerp(z - 0.014f, -0.004f + z * 0.10f, d));
        }, 2, 4, mouth, i => Up(i) ? head : jaw, head);
        _inside = p => Geo.Smooth(0.011f, 0.002f, gap.Distance(p)) * Geo.Smooth(0.142f * big * b, 0.118f * big * b, Vector3.Dot(p - origin, ahead));

        var Fang = Growing(Bone * 0.42f, Bone * 0.95f, 0, 0.35f);
        var random = Rng.For(_recipe.Seed, "teeth");
        Vector3 Rooted(Vector3 foot, Vector3 way) { for (int n = 0; n < 30 && _clay.Distance(foot) > -0.006f * b; n++) foot += way * 0.003f * b; return foot; }
        foreach (float s in sides)
        {
            string mark = s > 0 ? "L" : "R";
            void Row(string name, string bone, int count, bool top)
            {
                float way = top ? -1 : 1;
                for (int i = 0; i < count; i++)
                {
                    float f = (i + 0.5f) / count, size = _spikes * random.Range(0.6f, 1.1f);
                    float x = (top ? 0.055f : 0.035f) * MathF.Sin(MathF.Min(1, f * 1.5f) * MathF.PI / 2), z = (top ? 0.108f : 0.095f) - (top ? 0.070f : 0.055f) * f * f;
                    var foot = Rooted(H(s * x * 0.90f, top ? High(z) : Low(z), z - 0.006f), up * -way);
                    Spike($"{name}tooth {i + 1} {mark}", Slot.Teeth, bone, foot, foot + (up * way * 0.020f * size + ahead * 0.003f) * b, foot + up * way * 0.042f * size * b, 0.0075f * MathF.Sqrt(size) * b, 2, 4, [8, 4, 0, 0], Fang, 1.3f);
                }
            }
            Row("", "Head", 4, true);
            Row("lower ", "Jaw", 3, false);
            Eye("eye " + mark, "Head", H(s * 0.029f, 0.014f, 0.005f), Geo.Unit(X * s * 0.36f + ahead * 0.92f), 0.0155f * _eyes * b, 0.4f * b, 0.1f, brow: 0.6f);
        }

        // ---------------- arms and legs
        var (arms, legs) = (new Vector3[2][], new Vector3[2][]);
        List<Func<Part>> fingers = [];
        for (int side = 0; side < 2; side++)
        {
            float s = sides[side], reach = l * far;
            string mark = s > 0 ? "L" : "R";
            Vector3 shoulder = B(s * 0.205f, 1.880f, -0.005f), elbow = shoulder + new Vector3(s * 0.165f, -0.385f, -0.055f) * reach, wrist = elbow + new Vector3(s * 0.085f, -0.405f, 0.110f) * reach, palm = wrist + new Vector3(s * 0.012f, -0.100f, 0.030f) * grasp;
            arms[side] = [shoulder, elbow, wrist, palm];
            Grow(new()
            {
                Name = "arm" + mark, Bones = ["UpperArm" + mark, "LowerArm" + mark, "Hand" + mark], Parent = "Chest", Joints = arms[side], Wide = Z,
                Sizes = [V(0.056f, 0.052f) * t, V(0.038f, 0.036f) * t, V(0.028f, 0.025f) * t, V(0.028f, 0.038f) * t], Rows = [3, 4, 1], End = End.Point, Muscle = 0.45f, Melt = 0.07f,
            }, Hole(rows, 8, s > 0 ? 3 : 9));
            _clay["arm" + mark].Oval(shoulder + new Vector3(s * 0.008f, 0.002f, 0), new Vector3(0.056f, 0.062f, 0.060f) * t, 0.03f).Ball(elbow - Z * 0.014f * t, 0.034f * t, 0.03f)
                .Tube(Vector3.Lerp(elbow, wrist, 0.05f), Vector3.Lerp(elbow, wrist, 0.60f), V(0.036f) * t, V(0.043f, 0.038f) * t, V(0.028f) * t, Z, 0.03f);
            Fingers(wrist, palm, s, mark, grasp, 0.85f * t, fingers);

            Vector3 hip = B(s * 0.098f, 1.245f, -0.010f), knee = new(hip.X + s * 0.030f, 0.690f * l, hip.Z + 0.065f * l), heel = new(knee.X + s * 0.010f, 0.170f * l, knee.Z - 0.120f * l), toe = new(heel.X + s * 0.012f, 0.045f, heel.Z + 0.125f);
            legs[side] = [hip, knee, heel, toe];
            Grow(new()
            {
                Name = "leg" + mark, Bones = ["UpperLeg" + mark, "LowerLeg" + mark, "Foot" + mark], Parent = "Hips", Joints = legs[side], Wide = X,
                Sizes = [V(0.082f, 0.096f) * t, V(0.050f, 0.055f) * t, V(0.033f, 0.038f) * t, V(0.048f, 0.044f) * t], Rows = [3, 4, 1], End = End.Foot, Foot = V(0.044f, 0.082f) * t, Instep = 0.052f, Muscle = 0.45f, Melt = 0.07f,
            }, Hole(rows, 2, s > 0 ? 4 : 8));
            Spread("leg", "Foot" + mark, toe with { Y = 0 }, V(0.062f, 0.090f) * t, 0.040f, s, mark, random, 0.70f);
            _clay["leg" + mark].Oval(knee + Z * 0.014f * t, new Vector3(0.042f, 0.052f, 0.038f) * t, 0.03f).Tube(Vector3.Lerp(knee, heel, 0.06f) - Z * 0.018f * t, Vector3.Lerp(knee, heel, 0.55f) - Z * 0.016f * t, 0.034f * t, 0.042f * t, 0.024f * t, 0.03f).Ball(new Vector3(heel.X, 0.050f, heel.Z - 0.015f), 0.036f * t, 0.05f);
        }

        // ---------------- skin: pale and damp, dark and red toward the hands, and mould wherever something grows out of it
        foreach (var j in (Vector3[][])[.. arms, .. legs])
        {
            Mark(MarkKind.Fold, j[1], j[2], 0.085f * t, 0.6f);
            Mark(MarkKind.Fold, j[2], j[3], 0.065f * t, 0.6f);
            Mark(MarkKind.Flush, Vector3.Lerp(j[1], j[2], 0.6f), j[3], 0.10f * t, 0.45f);
            Mark(MarkKind.Flush, j[3], j[3] + (j[3] - j[2]) * 1.6f, 0.17f * t, 1.0f);
        }
        _grain.AddRange([(B(0, 1.25f, 0), B(0, 1.90f, 0), 0.16f * b), (Neck(1.93f, 0), H(0, 0, -0.05f), 0.08f * b), (Vector3.Lerp(hinge, chinAt, 0.1f), chinAt, 0.06f * b)]);
        for (int i = 0; i < 12; i++) Mark(MarkKind.Tender, c.Points[rim[i]], c.Points[rim[(i + 1) % 12]], 0.016f * b, 0.9f);
        Mark(MarkKind.Flush, H(0, -0.09f, 0.125f), H(0, -0.09f, 0.040f), 0.050f * big * b, 0.7f);
        Mark(MarkKind.Flush, Vector3.Lerp(hinge, chinAt, 0.3f), chinAt - up * 0.08f * b, 0.060f * big * b, 0.8f);
        Vector3 brow_ = H(0, 0.075f, 0.02f);
        var skin = new Starved { Palette = Colours.Skin, Marks = [.. _marks], Grain = [.. _grain], Inside = _inside, Seed = _seed, Rough = _recipe["rough"] * 0.55f, Raw = _recipe["raw"], Wet = _recipe["wet"], Dirt = _recipe["dirt"], Dark = Mouldy };
        // Dark under the cap, under the shelves, and where roots run below the skin.
        float Mouldy(Vector3 p)
        {
            float root = 1 - MathF.Abs(Noise.Fractal(p * 7 + Noise.Vector(p * 11, _seed + 41) * 0.25f, _seed + 40, 3)) * 5.5f, mould = _recipe["mould"];
            float grown = MathF.Max(Geo.Smooth(0.36f * b, 0.10f * b, Vector3.Distance(p, B(0, 1.28f, 0))), Geo.Smooth(0.32f * b, 0.12f * b, Vector3.Distance(p, B(0, 1.84f, 0))));
            return Geo.Clamp01(Geo.Smooth(0.24f * b, 0.08f * b, Vector3.Distance(p, brow_)) * 0.45f + (grown * 0.45f + 0.15f) * mould * Geo.Smooth(0.0f, 0.9f, root + 0.35f) * 1.6f);
        }
        _finish = skin;
        _hard.AddRange(_toes.Select(toe => toe()));
        _hard.AddRange(fingers.Select(f => f()));

        // ---------------- fungus
        var grown_ = Rng.For(_recipe.Seed, "fungus");
        int count = 0;
        // Each with two skins, because one sees them from below as often as from above.
        Shelf Grown(string name, string bone, Vector3 root, Vector3 way, Vector3 above, float size, float half, int segments, float[] parts, float arch, float wave, int waves, float thick, float torn, int[] top, int[] bottom, float density = 0.8f, float curl = 0.06f, float lobes = 0)
        {
            way = Geo.Unit(way); above = Geo.Across(above, way);
            bool whole = half > 3.1f;
            float[] turns = [.. Enumerable.Range(0, segments + 1).Select(i => whole ? -MathF.PI + i * MathF.Tau / segments : Geo.Lerp(-half, half, i / (float)segments))];
            float lobed = grown_.Value() * MathF.Tau;
            float[] reach = [.. turns.Select((a, i) => size * ((whole ? 1 : 0.62f + 0.38f * MathF.Cos(a)) + lobes * (MathF.Sin(2 * a + lobed) * 0.5f + MathF.Sin(3 * a + 2.1f * lobed)) + (i % 2 == 0 ? torn : -torn) + grown_.Signed() * torn * 0.9f))];
            if (whole) reach[^1] = reach[0];
            uint seed = _seed + 97u * (uint)++count;
            var shelf = new Shelf { Root = root, Out = way, Up = above, Turns = turns, Reach = reach, Dome = arch, Curl = curl, Wave = wave * frill, Waves = waves, Phase = grown_.Value() * MathF.Tau, Thick = thick * b };
            foreach (int side in (int[])[1, -1])
            {
                var cage = new Cage();
                string part = side > 0 ? name : "gills of " + name;
                int chart = cage.Chart(part, density * (side > 0 ? 1 : 0.9f)), zone = cage.Zone("bone:" + bone);
                int[]? before = null;
                foreach (float at in parts)
                {
                    int[] ring = [.. Enumerable.Range(0, whole ? segments : segments + 1).Select(i => cage.Add(shelf.At(turns[i], at, side)))];
                    if (before is null && whole) Pieces.Close(cage, ring, chart, zone);
                    if (before is not null) { cage.Join(before, ring, _ => (chart, zone), closed: whole); if (whole) cage.Cut(before[0], ring[0]); }
                    before = ring;
                }
                _hard.Add(new()
                {
                    Name = part, Slot = Slot.Chitin, Skin = p => shelf.One(p, side), Solid = side > 0 ? shelf.Distance : _ => float.MaxValue, Cage = cage,
                    Finish = new Fungus { Shape = shelf, Above = side > 0, Cap = Colours.Shell, Edge = Colours.ShellTip, Gills = Gills, Light = Colours.Light, Hot = Colours.Hot, Glow = _recipe["glow"], Deep = _recipe["gills"], Wet = _recipe["wet"], Dirt = _recipe["dirt"], Seed = seed },
                    Budget = side > 0 ? top : bottom, Finer = 0, Rounds = 0, Relax = 0, SoftWeights = 0,
                    // A round rim is worth more than a round middle.
                    Care = p => { var (turn, far, _) = shelf.Place(p); return 1 + 5 * Geo.Smooth(0.85f, 0.97f, far / shelf.Edge(turn)); },
                });
            }
            for (int i = 0; i < segments; i++) for (float at = 0; at <= 1; at += 0.25f) _top = MathF.Max(_top, shelf.At(turns[i], at, 1).Y);
            return shelf;
        }
        float[] few = [0.05f, 0.58f, 1];
        int[] small = [30, 12, 4, 0], below = [20, 8, 0, 0];
        void Bracket(string name, string bone, Vector3 root, Vector3 way, Vector3 above, float size, float half = 1.9f, float torn = 0.045f) => Grown(name, bone, root, way, above, size * 1.1f, half, 7, few, 0.16f, 0.10f, 3, 0.018f, torn, small, below);

        // Caps: a wide one that hangs over the face, a young one on top of it, and lobes below it on three sides.
        Vector3 crown = H(0, 0.118f, -0.020f), tilt = Geo.Unit(new(0.15f, 1, 0.16f));
        _bones.Add("Cap", "Head", H(0, 0.10f, -0.03f), crown + tilt * 0.16f * b);
        var wide = Grown("cap", "Cap", crown, Z, tilt, 0.415f * capSize * b, MathF.PI, 22, [0.10f, 0.38f, 0.64f, 0.84f, 1], dome, 0.210f, 3, 0.032f, 0.025f, [176, 84, 36, 16], [150, 66, 26, 12], 1.0f, 0.10f, 0.20f);
        Vector3 on = wide.At(2.6f, 0.16f, 0.4f);
        Grown("young cap", "Cap", on + tilt * 0.030f * b, Z, Geo.Unit(tilt + new Vector3(-0.15f, 0, -0.18f)), 0.165f * capSize * b, MathF.PI, 14, [0.12f, 0.50f, 0.80f, 1], dome * 1.25f, 0.20f, 3, 0.024f, 0.03f, [70, 32, 14, 6], [50, 20, 0, 0], 0.9f, 0.16f, 0.12f);
        Grown("left lobe", "Head", H(0.060f, 0.080f, -0.060f), new(0.90f, -0.50f, -0.12f), new(0.45f, 0.9f, 0), 0.330f * capSize * b, 1.45f, 10, [0.05f, 0.45f, 0.78f, 1], 0.24f, 0.22f, 3, 0.024f, 0.04f, [56, 26, 8, 0], [44, 18, 0, 0], 0.9f, 0.12f, 0.10f);
        Grown("right lobe", "Head", H(-0.060f, 0.060f, -0.060f), new(-0.92f, -0.28f, -0.25f), new(-0.30f, 0.95f, 0), 0.300f * capSize * b, 1.40f, 9, [0.05f, 0.45f, 0.78f, 1], 0.22f, 0.22f, 3, 0.024f, 0.04f, [50, 24, 8, 0], [40, 16, 0, 0], 0.9f, 0.12f, 0.10f);
        Grown("rear lobe", "Head", H(0, 0.010f, -0.095f), new(0.10f, -0.50f, -0.90f), new(0, 0.90f, -0.45f), 0.290f * capSize * b, 1.50f, 10, [0.05f, 0.45f, 0.78f, 1], 0.22f, 0.18f, 4, 0.024f, 0.04f, [56, 26, 8, 0], [40, 16, 0, 0], 0.9f, 0.12f, 0.10f);

        // Shelves over its chest like a bodice, each row under the one above it.
        Vector3 At(float x, float y, float turn) => Clay.Touch(k.Distance, B(x, y, 0), new(MathF.Sin(turn), 0, MathF.Cos(turn)), 0.5f * b);
        void Hanging(string name, string bone, Vector3 root, float turn, float fall, float size, float half = 1.9f, float torn = 0.045f)
        {
            Vector3 away = new(MathF.Sin(turn), 0, MathF.Cos(turn));
            Bracket(name, bone, root, away * (1 - fall) - Y * fall, away * fall + Y * (1 - fall), size * b, half, torn);
        }
        Hanging("breast plate", "Chest", At(0, 1.765f, 0), 0, 0.84f, 0.185f * mantle);
        foreach (float s in sides)
        {
            string mark = s > 0 ? "L" : "R";
            Hanging("side plate " + mark, "Chest", At(s * 0.060f, 1.815f, s * 0.75f), s * 0.75f, 0.83f, 0.190f * mantle);
            Hanging("collar " + mark, "Chest", At(s * 0.045f, 1.900f, s * 0.35f), s * 0.35f, 0.78f, 0.170f * mantle);
            // From the shoulder over the upper arm.
            Hanging("shoulder shelf " + mark, "Chest", B(s * 0.170f, 1.958f, -0.010f), s * 1.70f, 0.42f, 0.235f * mantle, 1.9f);
        }
        Hanging("rear collar", "Chest", At(0, 1.915f, MathF.PI), MathF.PI, 0.62f, 0.220f * mantle, 1.9f);

        // A belt of them, and a skirt below that swings.
        for (int i = 0; i < 7; i++)
        {
            float turn = i switch { 0 => 0, 1 => 0.85f, 2 => -0.85f, 3 => 1.75f, 4 => -1.75f, 5 => 2.65f, _ => -2.65f };
            Hanging($"belt {i + 1}", "Hips", At(0, 1.352f + (i % 2 == 0 ? 0.014f : -0.006f), turn), turn, 0.76f, (i == 0 ? 0.200f : 0.185f) * skirt, 1.9f);
        }
        void Panel(string name, string parent, Vector3 a, Vector3 middle, Vector3 end, float turn, float size, bool two = false)
        {
            _bones.Add(name + "1", parent, a, middle);
            _bones.Add(name + "2", name + "1", middle, end);
            Hanging(name + " shelf 1", name + "1", a, turn, 0.80f, size * (two ? 1.25f : 1.05f) * skirt, 1.85f, 0.06f);
            if (!two) Hanging(name + " shelf 2", name + "1", Vector3.Lerp(a, middle, 0.78f), turn, 0.82f, size * skirt, 1.8f, 0.07f);
            Hanging(name + " shelf 3", name + "2", Vector3.Lerp(middle, end, two ? 0.02f : 0.35f), turn, 0.86f, size * (two ? 1.2f : 0.95f) * skirt, 1.75f, 0.08f);
            for (int i = 0; i < (two ? 2 : 3); i++)
            {
                Vector3 off = new Vector3(MathF.Cos(turn), 0, -MathF.Sin(turn)) * (i - (two ? 0.5f : 1)) * 0.075f * b, foot = Vector3.Lerp(middle, end, 0.45f) + off;
                Strip($"{name} strip {i + 1}", name + "2", foot, foot + off * 0.4f - Y * new[] { 0.46f, 0.60f, 0.37f }[i] * skirt * b, 0.034f, new(MathF.Cos(turn), 0, -MathF.Sin(turn)));
            }
        }
        void Strip(string name, string bone, Vector3 at, Vector3 tip, float broad, Vector3 flat) => _hard.Add(Pieces.Spike(name, Slot.Skin, bone, at, Vector3.Lerp(at, tip, 0.5f), tip, broad * b, 2, 4, [10, 4, 0, 0], Slime(at, tip, _seed + (uint)(name.Length * 5 + name[^1])), 0.8f, flat, 0.34f));
        Vector3 Slime_(float f) => Vector3.Lerp(Colours.Shell, Colours.Skin.Flush, 0.5f) * f;
        IFinish Slime(Vector3 at, Vector3 tip, uint seed) => Growing(Slime_(0.75f), Slime_(0.42f), 0, Geo.Lerp(0.7f, 0.25f, _recipe["wet"]))(at, tip, seed);
        Panel("SkirtF", "Hips", B(0, 1.290f, 0.100f), B(0, 1.060f, 0.125f), B(0, 0.800f, 0.130f), 0, 0.215f);
        Panel("SkirtB", "Hips", B(0, 1.290f, -0.125f), B(0, 1.060f, -0.170f), B(0, 0.800f, -0.185f), MathF.PI, 0.235f);
        for (int side = 0; side < 2; side++)
        {
            float s = sides[side];
            string mark = s > 0 ? "L" : "R";
            Vector3 hip = legs[side][0], knee = legs[side][1];
            Vector3 Thigh(float f) => Vector3.Lerp(hip, knee, f) + X * s * Geo.Lerp(0.080f, 0.050f, f) * t;
            Panel("Skirt" + mark, "UpperLeg" + mark, Thigh(0.06f), Thigh(0.45f), Thigh(0.88f), s * 1.45f, 0.205f, true);

            // A train from its shoulder blade, like a wing that never was one.
            Vector3 blade = At(s * 0.085f, 1.840f, MathF.PI - s * 0.45f), mid = blade + new Vector3(s * 0.085f, -0.270f, -0.105f) * b, end = mid + new Vector3(s * 0.070f, -0.320f, -0.050f) * b;
            _bones.Add("Cape1" + mark, "Chest", blade, mid);
            _bones.Add("Cape2" + mark, "Cape1" + mark, mid, end);
            _hard.Add(Pieces.Rod("stem " + mark, Slot.Skin, "Cape1" + mark, blade + Z * 0.02f * b, mid, 0.030f * b, 0.024f * b, [18, 8, 0, 0], Slime(blade, end, _seed + 5), 0.7f));
            for (int i = 0; i < 3; i++)
            {
                float f = i / 2f;
                Vector3 root = f < 0.5f ? Vector3.Lerp(blade, mid, f * 2) : Vector3.Lerp(mid, end, f * 2 - 1);
                Hanging($"train {i + 1} {mark}", (i < 1 ? "Cape1" : "Cape2") + mark, root, MathF.PI - s * (0.50f + 0.14f * i), 0.56f + 0.07f * i, new[] { 0.290f, 0.330f, 0.280f }[i] * mantle, 1.9f, 0.06f);
            }
            for (int i = 0; i < 2; i++) Strip($"train strip {i + 1} {mark}", "Cape2" + mark, end + X * (i - 0.5f) * 0.07f * b, end + new Vector3((i - 0.5f) * 0.10f, i == 0 ? -0.48f : -0.36f, -0.05f) * mantle * b, 0.032f, X);
            // And on its arms, where a sleeve would be.
            Vector3 lower = Vector3.Lerp(arms[side][1], arms[side][2], 0.30f);
            Hanging("sleeve " + mark, "LowerArm" + mark, lower - Z * 0.020f * t, MathF.PI - s * 0.65f, 0.66f, 0.200f * mantle, 1.8f, 0.07f);
        }

        // ---------------- slime from the rim of its cap, and roots for hair
        for (int i = 0; i < 9; i++)
        {
            float turn = -MathF.PI + (i + 0.5f + grown_.Signed() * 0.3f) * MathF.Tau / 9;
            Vector3 at = wide.At(turn, 0.96f), tip = at - Y * grown_.Range(0.05f, 0.13f) * strings * b;
            _hard.Add(Pieces.Spike($"drip {i + 1}", Slot.Skin, "Cap", at + Y * 0.006f * b, Vector3.Lerp(at, tip, 0.5f), tip, 0.0085f * b, 2, 4, [8, 4, 0, 0], Slime(at, tip, _seed + (uint)i), 0.8f));
        }
        for (int i = 0; i < Threads; i++)
        {
            Vector3 a = wide.At(i switch { 0 => 0.95f, 1 => -1.15f, _ => -2.55f }, 0.95f), mid = a - Y * new[] { 0.20f, 0.16f, 0.22f }[i] * strings * b, end = mid - Y * new[] { 0.24f, 0.17f, 0.25f }[i] * strings * b;
            string n = $"Thread{i + 1}_";
            _bones.Add(n + "1", "Cap", a, mid);
            _bones.Add(n + "2", n + "1", mid, end);
            _hard.Add(Pieces.Rod($"thread {i + 1}", Slot.Skin, n + "1", a + Y * 0.008f * b, mid, 0.0095f * b, 0.0060f * b, [14, 6, 0, 0], Slime(a, end, _seed + 20), 0.7f));
            _hard.Add(Pieces.Spike($"end of thread {i + 1}", Slot.Skin, n + "2", mid + Y * 0.006f * b, Vector3.Lerp(mid, end, 0.5f), end, 0.0068f * b, 2, 4, [8, 4, 0, 0], Slime(a, end, _seed + 21), 0.7f));
        }
        for (int i = 0; i < 6; i++)
        {
            float s = i % 2 == 0 ? 1 : -1, f = i / 2 / 2f;
            Vector3 at = H(s * Geo.Lerp(0.092f, 0.050f, f), 0.045f, Geo.Lerp(0.010f, -0.130f, f)), tip = at + new Vector3(s * 0.045f, -Geo.Lerp(0.235f, 0.34f, f) * MathF.Sqrt(strings), Geo.Lerp(0.03f, -0.085f, f)) * b;
            Strip($"root {i / 2 + 1} {(s > 0 ? "L" : "R")}", "Head", at, tip, 0.021f, Geo.Unit(new(1 - f, 0, f)));
        }

        // ---------------- spore sacs that shine through the dusk
        foreach (var (name, bone, at, way, radius) in (ReadOnlySpan<(string, string, Vector3, Vector3, float)>)
        [
            ("sac 1", "Chest", At(0.015f, 1.905f, 0.2f), new(0.1f, 0.3f, 1), 0.021f), ("sac 2", "Chest", At(-0.030f, 1.890f, -0.5f), new(-0.4f, 0.2f, 1), 0.015f), ("sac 3", "Chest", B(0.155f, 1.950f, 0.020f), new(0.3f, 1, 0.4f), 0.024f),
            ("sac 4", "Chest", B(-0.170f, 1.945f, -0.010f), new(-0.3f, 1, 0.2f), 0.019f), ("sac 5", "Hips", At(0.04f, 1.385f, 1.3f), new(1, 0.3f, 0.3f), 0.022f), ("sac 6", "Hips", At(-0.04f, 1.390f, -0.9f), new(-0.8f, 0.3f, 0.6f), 0.017f),
        ])
        {
            var look = Geo.Unit(way);
            _hard.Add(Pieces.Eye(name, bone, at, look, radius * b, new Lantern { Middle = at, Axis = look * radius * 1.6f * b, Radius = radius * 1.7f * b, Light = Colours.Light, Hot = Colours.Hot, Joint = Colours.Shell, Glow = _recipe["glow"], Seed = _seed + (uint)name[^1] }, [14, 6, 0, 0]));
        }

        _care = p => 1 + 1.8f * (1 - Geo.Smooth(0.15f, 0.28f, Vector3.Distance(p, H(0, -0.06f, 0.06f)) / b));
        _budget = [1900, 820, 320, 110];
        (_landmarks["nose"], _landmarks["back"]) = (H(0, 0, 0.13f), B(0, 1.7f, 0));
    }

    private Vector3 Gills => _recipe.Colour("gills", Tint(Geo.Rgb(0xA9787A)));
}

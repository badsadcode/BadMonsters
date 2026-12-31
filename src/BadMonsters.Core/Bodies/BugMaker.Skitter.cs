using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>Part ground beetle, part earwig, as large as a wolf. In metres of a sculpture 1.3 m tall.</summary>
internal sealed partial class BugMaker
{
    private void Skitter()
    {
        const float hip = 0.47f;
        float fat = _fed, b = _body, t = _thick, l = _long, m = _mouth;
        Vector3 B(float x, float y, float z) => new(x * b, hip * l + (y - hip) * b, z * b);
        Rib R(float x, float y, float z, float w, float h) => new(B(x, y, z), w * b, h * b);

        _bones.Add("Body", "Root", B(0, 0.48f, -0.10f), B(0, 0.50f, 0.50f));
        _bones.Add("Abdomen", "Body", B(0, 0.50f, -0.12f), B(0, 0.48f, -0.90f));
        _bones.Add("Head", "Body", B(0, 0.47f, 0.50f), B(0, 0.45f, 0.88f));

        // ---------------- trunk: soft and dark below, plates above that lie over each other like tiles
        Vector3[] hips = [.. ((float[])[0.36f, 0.10f, -0.14f]).Select(z => B(0.20f, 0.44f, z))];
        Hull("breast", Slot.Skin, "Body", [R(0, 0.47f, -0.16f, 0.20f, 0.10f), R(0, 0.46f, 0.10f, 0.23f, 0.125f), R(0, 0.47f, 0.44f, 0.15f, 0.085f)], X, 8, 1, [150, 64, 20, 0],
            Plated("breast", B(0, 0.46f, -0.2f), B(0, 0.46f, 0.5f), X, 0.23f * b).With(belts: 3, tender: p => Geo.Smooth(0.07f, 0.17f, MathF.Abs(p.X) / b) * 0.9f), 0.8f, split: true, more: k => { foreach (var h in hips) foreach (var (_, s) in Sides) k.Ball(Geo.Mirror(h, s), 0.075f * t, 0.05f); });
        var cases = new Dictionary<string, Func<Vector3, float>>();
        var shield = Hull("shield", Slot.Chitin, "Body", [R(0, 0.575f, -0.17f, 0.30f, 0.040f), R(0, 0.600f, 0.06f, 0.355f, 0.062f), R(0, 0.575f, 0.32f, 0.315f, 0.055f), R(0, 0.530f, 0.52f, 0.185f, 0.040f)], X, 12, 1, [270, 104, 34, 0],
            Plated("shield", B(0, 0.58f, -0.22f), B(0, 0.54f, 0.57f), X, 0.36f * b).With(ridges: 5), 1.2f, split: true, more: k =>
            {
                // A keel, and corners drawn back over the wing cases.
                k.Tube(B(0, 0.625f, -0.16f), B(0, 0.575f, 0.48f), 0.030f * b, 0.040f * b, 0.022f * b, 0.05f * b);
                foreach (var (_, s) in Sides) k.Tube(B(s * 0.27f, 0.575f, 0.16f), B(s * 0.36f, 0.555f, -0.25f), new Vector2(0.075f, 0.036f) * b, new Vector2(0.070f, 0.034f) * b, new Vector2(0.022f, 0.016f) * b, X, 0.05f * b);
            });
        // A full belly grows up and to the sides, and pushes the wing cases apart.
        Rib Belly(float y, float z, float w, float h, float more) => R(0, y + 0.05f * fat * more, z, w * (1 + 0.36f * fat * more), h * (1 + 0.46f * fat * more));
        Hull("abdomen", Slot.Skin, "Abdomen", [Belly(0.49f, -0.14f, 0.20f, 0.11f, 0.5f), Belly(0.485f, -0.38f, 0.29f, 0.145f, 1), Belly(0.485f, -0.68f, 0.235f, 0.125f, 1), Belly(0.50f, -0.92f, 0.105f, 0.080f, 0.5f)], X, 12, 1, [200, 76, 26, 0],
            Stretched("abdomen", Plated("abdomen", B(0, 0.49f, -0.12f), B(0, 0.49f, -1.0f), X, 0.29f * b).With(belts: 7, tender: p => Geo.Smooth(0.12f, 0.24f, MathF.Abs(p.X) / b) * 0.8f,
                lit: p => Geo.Smooth(0.54f, 0.61f, (p.Y - hip * l) / b + hip) * Geo.Smooth(0.27f, 0.12f, MathF.Abs(p.X) / b) * Geo.Smooth(0.94f, 0.80f, -p.Z / b) * 0.8f), B(0, 0.6f, -0.10f), B(0, 0.6f, -0.98f), 0.30f * b, p => Geo.Smooth(0.40f, 0.56f, (p.Y - hip * l) / b + hip) * (0.75f + 0.25f * MathF.Cos(p.Z / b * 48))), 0.9f, split: true);
        foreach (var (mark, s) in Sides)
        {
            // The left one lies over the right one.
            float over = s > 0 ? 0.012f : 0;
            Vector3 root = B(s * (0.12f + 0.08f * fat), 0.62f + 0.03f * fat, -0.10f), tilt = Geo.Unit(new(1, -(0.34f + 0.42f * fat) * s, 0));
            _bones.Add("Case" + mark, "Abdomen", root, B(s * 0.13f, 0.57f, -0.95f));
            Rib C(float x, float y, float z, float w, float h) => R(s * (x + (0.10f - 0.10f * z) * fat), y + over + 0.075f * fat * Geo.Smooth(-0.05f, -0.40f, z) * Geo.Smooth(-1.3f, -0.6f, z), z, w * (1 - 0.06f * fat), h);
            cases[mark] = Hull("wing case " + mark, Slot.Chitin, "Case" + mark, [C(0.140f, 0.595f, -0.09f, 0.150f, 0.030f), C(0.180f, 0.630f, -0.34f, 0.205f, 0.045f), C(0.165f, 0.600f, -0.68f, 0.180f, 0.040f), C(0.100f, 0.535f, -0.98f, 0.085f, 0.022f)], tilt, 12, 1, [180, 70, 28, 0],
                Plated("wing case " + mark, B(s * 0.15f, 0.61f, -0.06f), B(s * 0.12f, 0.55f, -1.02f), tilt, 0.21f * b).With(ridges: 9), 1.25f, split: true).Skin;
            _landmarks["wing case " + mark] = B(s * (0.18f + 0.13f * fat), 0.67f + 0.075f * fat, -0.34f);
        }

        // ---------------- head and shears
        var head = Hull("head", Slot.Chitin, "Head", [R(0, 0.485f, 0.50f, 0.120f, 0.075f), R(0, 0.485f, 0.66f, 0.172f, 0.078f), R(0, 0.465f, 0.80f, 0.130f, 0.060f), R(0, 0.450f, 0.89f, 0.060f, 0.036f)], X, 12, 1, [210, 80, 28, 0],
            Plated("head", B(0, 0.48f, 0.44f), B(0, 0.45f, 0.93f), X, 0.175f * b).With(ridges: 3, size: 0.7f, soft: new(0.16f, 0)), 1.5f, split: true, more: k =>
            {
                k.Tube(B(0, 0.545f, 0.56f), B(0, 0.490f, 0.88f), 0.026f * b, 0.030f * b, 0.014f * b, 0.03f * b);
                foreach (var (_, s) in Sides) { k.Ball(B(s * 0.125f, 0.455f, 0.80f), 0.055f * b, 0.03f * b); k.Tube(B(s * 0.075f, 0.545f, 0.60f), B(s * 0.135f, 0.515f, 0.78f), 0.022f * b, 0.030f * b, 0.014f * b, 0.02f * b); }
            });
        foreach (var (mark, s) in Sides)
        {
            Vector3 root = B(s * 0.125f, 0.450f, 0.81f), bend = root + new Vector3(s * 0.40f, 0.015f, 0.19f) * b * m, tip = root + new Vector3(-s * 0.105f, -0.03f, 0.47f) * b * m;
            // Straight ahead rather than to its tip, which may lie across the middle: a jaw opens away from the line of the head.
            _bones.Add("Shear" + mark, "Head", root, root + new Vector3(s * 0.03f * b, 0, 0.47f * b * m));
            _parts.Add(Pieces.Spike("shear " + mark, Slot.Claws, "Shear" + mark, root - new Vector3(s * 0.02f, 0, 0.02f) * b, bend, tip, 0.062f * b, 6, 6, [100, 44, 16, 0], (Plated("shear " + mark, root, tip, X, 0.2f * b)).With(belts: 5, size: 0.35f), 1.6f, X, 0.52f, Ends(root, tip)));
            // Teeth on the inner edge.
            Vector3 On(float q) => Vector3.Lerp(Vector3.Lerp(root, bend, q), Vector3.Lerp(bend, tip, q), q);
            for (int i = 0; i < 3; i++)
            {
                float q = 0.42f + i * 0.17f;
                Vector3 way = Geo.Unit(On(q + 0.05f) - On(q - 0.05f)), inner = Geo.Unit(Vector3.Cross(way, Y) * -s);
                if (inner.X * s > 0) inner = -inner;
                Thorn($"tooth {i + 1} {mark}", Slot.Claws, "Shear" + mark, On(q) + inner * 0.012f * b, On(q) + inner * 0.045f * b + way * 0.012f * b, On(q) + inner * (0.082f - i * 0.012f) * b * m + way * 0.03f * b, 0.022f * b, 1, 4, [6, 0, 0, 0]);
            }
            for (int i = 0; i < 2; i++) Bead($"eye {i + 1} {mark}", "Head", head.Skin, B(s * 0.06f, 0.49f, 0.76f - i * 0.075f), new(s * (0.75f + i * 0.2f), 0.42f, 0.60f - i * 0.5f), (0.026f - i * 0.007f) * _eyes * b, [18, 8, i == 0 ? 4 : 0, 0]);
            Vector3 feeler = B(s * 0.07f, 0.525f, 0.80f);
            var far = feeler + new Vector3(s * 0.40f, 0.12f, 0.10f) * b * MathF.Sqrt(_spikes);
            _bones.Add("Feeler" + mark, "Head", feeler, far);
            Thorn("feeler " + mark, Slot.Horn, "Feeler" + mark, feeler, feeler + new Vector3(s * 0.16f, 0.27f, 0.22f) * b * MathF.Sqrt(_spikes), far, 0.013f * b, 4, 4, [26, 10, 0, 0], 0.8f);
        }

        if (_eaten)
        {
            Scrap("scrap 1", "Body", shield.Skin, B(0.13f, 0.55f, 0.16f), new(0.3f, 1, 0), new(0.5f, 0, -1), 0.120f * b, 0.24f * b, 0.018f * b, 0);
            Scrap("scrap 2", "Body", shield.Skin, B(-0.16f, 0.54f, 0.00f), new(-0.4f, 1, 0), new(-0.7f, 0, -1), 0.090f * b, 0.17f * b, 0.016f * b, 1);
            Scrap("scrap 3", "CaseL", cases["L"], B(0.30f, 0.62f, -0.52f), new(0.6f, 1, 0), new(-0.3f, 0, -1), 0.075f * b, 0.14f * b, 0.014f * b, 2);
            Silken("silk 1", "Body", shield.Skin, B(-0.20f, 0.55f, 0.30f), new(-0.4f, 1, 0), B(0.22f, 0.55f, 0.02f), new(0.5f, 1, 0), -0.035f * b, 0.007f * b);
            Silken("silk 2", "Body", shield.Skin, B(0.05f, 0.55f, 0.38f), Y, B(-0.24f, 0.55f, -0.10f), new(-0.5f, 1, 0), -0.030f * b, 0.006f * b);
            Silken("silk 3", "CaseR", cases["R"], B(-0.36f, 0.62f, -0.40f), new(-1, 0.1f, 0), B(-0.60f, 0.30f, -0.46f), default, 0, 0.007f * b);
            Silken("silk 4", "Head", head.Skin, B(0.09f, 0.46f, 0.72f), new(1, -0.6f, 0), B(0.16f, 0.37f, 0.70f), default, 0, 0.006f * b);
        }

        if (_armoured) SkitterArmour(shield.Skin, cases, head.Skin, B);

        // ---------------- the stalk rises from the end of the body and bends forward over the back
        Vector3[] stalk = [B(0, 0.51f, -0.93f), B(0, 0.71f, -1.06f), B(0, 0.95f, -1.05f), B(0, 1.13f, -0.91f), B(0, 1.205f, -0.70f)];
        float[] girth = [0.066f, 0.054f, 0.046f, 0.041f, 0.044f];
        for (int i = 0; i < 4; i++)
        {
            string name = "Stalk" + (i + 1);
            Vector3 p = stalk[i], q = stalk[i + 1];
            _bones.Add(name, i == 0 ? "Abdomen" : "Stalk" + i, p, q);
            float g = girth[i] * b, e = girth[i + 1] * b;
            Hull("stalk " + (i + 1), Slot.Chitin, name, [new(p, g * 0.72f, g * 0.72f), new(Vector3.Lerp(p, q, 0.55f), g * 0.82f, g * 0.88f), new(Vector3.Lerp(p, q, 0.93f), e * 1.28f, e * 1.28f)], X, 6, 0, [40, 18, 8, 0],
                Plated(name, p, q, X, g).With(size: 0.45f, soft: new(0.24f, 0)), 1.1f, open: true);
        }
        Vector3 hang = stalk[4], down = Geo.Unit(new(0, -0.20f, 0.98f)), middle = hang + down * 0.235f * b * MathF.Sqrt(_lamp);
        float round = 0.150f * b * _lamp, half = 0.215f * b * _lamp;
        _bones.Add("Lamp", "Stalk4", hang, middle + down * half);
        Hull("lantern", Slot.Skin, "Lamp", [new(middle - down * half * 0.80f, round * 0.42f, round * 0.42f), new(middle - down * half * 0.30f, round * 0.92f, round * 0.92f), new(middle + down * half * 0.25f, round, round), new(middle + down * half * 0.80f, round * 0.52f, round * 0.52f)], X, 8, 1, [160, 64, 26, 0],
            new Lantern { Middle = middle, Axis = -down * half * 1.12f, Radius = round, Light = _look.Light, Hot = _look.Hot, Joint = _look.Joint, Glow = _recipe["glow"], Pink = Heart, Seed = Own("lantern") }, 1.3f, split: true);
        for (int i = 0; i < 4; i++)
        {
            // Dry leaves of shell that hold it.
            float a = (i + 0.5f) * MathF.Tau / 4;
            var spoke = X * MathF.Cos(a) + Vector3.Cross(down, X) * MathF.Sin(a);
            Thorn($"clasp {i + 1}", Slot.Chitin, "Lamp", hang + spoke * 0.022f * b, middle - down * half * 0.75f + spoke * round * 1.05f, middle - down * half * 0.05f + spoke * round * 1.10f, 0.044f * b, 2, 4, [14, 6, 0, 0], 1, Vector3.Cross(spoke, down), 0.4f);
        }
        _landmarks["lantern"] = middle + X * round;
        _top = middle.Y + round;

        // ---------------- legs: up to a knee above the back, and down again to a point
        (string Name, float Knee, float KneeZ, float Foot, float FootZ)[] rows = [("F", 0.33f, 0.17f, 0.52f, 0.40f), ("M", 0.39f, 0.02f, 0.74f, 0.03f), ("B", 0.33f, -0.18f, 0.55f, -0.52f)];
        foreach (var (mark, s) in Sides)
            for (int i = 0; i < 3; i++)
            {
                var (row, kneeX, kneeZ, footX, footZ) = rows[i];
                t = Leg(i);
                Vector3 root = Geo.Mirror(hips[i], s), knee = root + new Vector3(s * kneeX, 0.40f, kneeZ) * l, ankle = new(root.X + s * footX * l, 0.135f, root.Z + footZ * l), toe = ankle with { Y = -0.010f } + Geo.Unit(new(s * footX, 0, footZ)) * 0.075f * l;
                string leg = row + mark;
                _bones.Add("Upper" + leg, "Body", root, knee);
                _bones.Add("Lower" + leg, "Upper" + leg, knee, ankle);
                _bones.Add("Foot" + leg, "Lower" + leg, ankle, toe);
                Vector3 across = Geo.Unit(Vector3.Cross(knee - root, ankle - knee)), out_ = Geo.Unit(Vector3.Cross(across, knee - root));
                if (out_.Y < 0) out_ = -out_;
                var thigh = Hull("thigh " + leg, Slot.Chitin, "Upper" + leg, [new(root, 0.036f * t, 0.044f * t), new(Vector3.Lerp(root, knee, 0.45f) + out_ * 0.012f * t, 0.042f * t, 0.070f * t), new(Vector3.Lerp(root, knee, 0.97f), 0.034f * t, 0.044f * t)], across, 6, 1, [62, 26, 10, 0],
                    Plated("thigh " + leg, root, knee, across, 0.045f * t).With(ridges: 2, size: 0.45f, soft: new(0.13f, 0.07f)), 1.1f, stiff: true);
                if (_armoured) Scale("thigh scale " + leg, "Upper" + leg, thigh.Skin, Vector3.Lerp(root, knee, 0.50f), out_, Geo.Unit(knee - root), 0.047f * t, 0.30f * l, 0.018f * t);
                Hull("shin " + leg, Slot.Chitin, "Lower" + leg, [new(knee, 0.030f * t, 0.036f * t), new(Vector3.Lerp(knee, ankle, 0.22f), 0.034f * t, 0.046f * t), new(ankle, 0.015f * t, 0.018f * t)], across, 6, 1, [52, 24, 10, 0],
                    Plated("shin " + leg, knee, ankle, across, 0.035f * t).With(ridges: 2, size: 0.40f, soft: new(0.10f, 0.05f)), 1.0f, stiff: true);
                Thorn("toe " + leg, Slot.Claws, "Foot" + leg, ankle + new Vector3(0, 0.012f, 0), Vector3.Lerp(ankle, toe, 0.55f) + Geo.Unit(new(s * footX, 0, footZ)) * 0.012f, toe, 0.021f * t, 2, 4, [14, 8, 4, 0], 0.9f);
                // Thorns down the back of the shin.
                Vector3 shin = Geo.Unit(ankle - knee), back = Geo.Across(new(s, 0.6f, 0), shin);
                for (int k = 0; k < 2; k++)
                {
                    var at = Vector3.Lerp(knee, ankle, 0.30f + k * 0.26f);
                    Thorn($"thorn {k + 1} {leg}", Slot.Horn, "Lower" + leg, at + back * 0.020f * t, at + back * 0.055f * t + shin * 0.012f, at + back * (0.030f + 0.055f * _spikes) * t + shin * 0.055f, 0.015f * t, 1, 4, [6, 0, 0, 0], 0.8f);
                }
                Far("leg " + leg, ["Upper" + leg, "Lower" + leg], [new(root, 0.052f * t, 0.056f * t), new(knee, 0.052f * t, 0.056f * t), new(toe, 0.008f, 0.008f)], across, 3, 8, Plated("far leg", root, knee, across, 0.04f * t).With(size: 0.4f), bent: true);
                if (i == 1) _landmarks["knee " + mark] = knee;
            }

        // ---------------- all of it again, for when it is a few pixels high
        Far("back", ["Body", "Abdomen"], [R(0, 0.500f, 0.52f, 0.17f, 0.050f), R(0, 0.545f, 0.08f, 0.36f, 0.115f), R(0, 0.550f + 0.03f * fat, -0.36f, 0.37f + 0.05f * fat, 0.130f + 0.05f * fat), R(0, 0.510f, -1.00f, 0.10f + 0.05f * fat, 0.060f)], X, 4, 20, Stretched("far back", FarBack(Plated("far back", B(0, 0.55f, 0.5f), B(0, 0.55f, -1.0f), X, 0.37f * b).With(ridges: 5)), B(0, 0.6f, 0), B(0, 0.6f, -1.0f), 0.3f * b, p => Geo.Smooth(-0.12f, -0.18f, p.Z / b) * Geo.Smooth(0.20f, 0.12f, MathF.Abs(p.X) / b)), true);
        Far("head", ["Head"], [R(0, 0.470f, 0.90f, 0.090f, 0.040f), R(0, 0.485f, 0.70f, 0.170f, 0.075f), R(0, 0.485f, 0.48f, 0.110f, 0.060f)], X, 4, 10, Plated("far head", B(0, 0.48f, 0.9f), B(0, 0.48f, 0.5f), X, 0.17f * b), true);
        foreach (var (mark, s) in Sides)
        {
            var root = B(s * 0.125f, 0.450f, 0.80f);
            Far("shear " + mark, ["Shear" + mark], [new(root, 0.05f * b, 0.03f * b), new(root + new Vector3(s * 0.150f, 0, 0.21f) * b * m, 0.045f * b, 0.03f * b), new(root + new Vector3(-s * 0.105f, -0.03f, 0.47f) * b * m, 0.006f, 0.006f)], X, 3, 5, Plated("far shear", root, root + Z * 0.4f, X, 0.1f * b));
        }
        Far("stalk", ["Stalk1", "Stalk2", "Stalk3", "Stalk4"], [new(stalk[0], 0.070f * b, 0.070f * b), new(stalk[2], 0.058f * b, 0.058f * b), new(stalk[4], 0.050f * b, 0.050f * b)], X, 3, 8, Plated("far stalk", stalk[0], stalk[4], X, 0.05f * b));
        Far("lantern", ["Lamp"], [new(middle - down * half, round * 0.35f, round * 0.35f), new(middle - down * half * 0.4f, round * 1.05f, round * 1.05f), new(middle + down * half * 0.4f, round * 1.05f, round * 1.05f), new(middle + down * half, round * 0.35f, round * 0.35f)], X, 6, 16, new Lantern { Middle = middle, Axis = -down * half * 1.12f, Radius = round, Light = _look.Light, Hot = _look.Hot, Joint = _look.Joint, Glow = _recipe["glow"], Pink = Heart, Seed = Own("lantern") }, true);
        (_landmarks["nose"], _landmarks["back"]) = (B(0, 0.46f, 0.92f), B(0, 0.66f, 0.06f));
    }
}

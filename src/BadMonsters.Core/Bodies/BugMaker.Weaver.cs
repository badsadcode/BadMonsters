using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>The nurse: thin as a harvestman, with a narrow chest that stands up, two arms that end in needles, and the silk she carries.</summary>
internal sealed partial class BugMaker
{
    private Vector3 SilkColour => _recipe.Colour("silk", Tone(0xC7B38F));

    private void Weaver()
    {
        const float hip = 0.74f;
        float b = _body, t = _thick, l = _long;
        Vector3 B(float x, float y, float z) => new(x * b, hip * l + (y - hip) * b, z * b);
        Rib R(float x, float y, float z, float w, float h) => new(B(x, y, z), w * b, h * b);
        _bones.Add("Body", "Root", B(0, 0.76f, -0.10f), B(0, 0.80f, 0.20f));
        _bones.Add("Chest", "Body", B(0, 0.82f, 0.14f), B(0, 1.34f, 0.34f));
        _bones.Add("Head", "Chest", B(0, 1.38f, 0.34f), B(0, 1.36f, 0.58f));

        Hull("trunk", Slot.Chitin, "Body", [R(0, 0.80f, -0.24f, 0.085f, 0.075f), R(0, 0.765f, -0.06f, 0.150f, 0.125f), R(0, 0.780f, 0.14f, 0.140f, 0.125f), R(0, 0.830f, 0.26f, 0.080f, 0.080f)], X, 10, 1, [150, 64, 24, 0],
            Plated("trunk", B(0, 0.78f, -0.3f), B(0, 0.8f, 0.32f), X, 0.15f * b).With(belts: 4, size: 0.7f), 1, split: true);
        // Narrow plates up the front, like fingers laid over each other.
        var chest = Hull("chest", Slot.Chitin, "Chest", [R(0, 0.80f, 0.15f, 0.080f, 0.075f), R(0, 0.98f, 0.21f, 0.088f, 0.078f), R(0, 1.18f, 0.29f, 0.128f, 0.100f), R(0, 1.33f, 0.335f, 0.070f, 0.065f)], X, 10, 1, [150, 64, 24, 0],
            Plated("chest", B(0, 0.78f, 0.13f), B(0, 1.4f, 0.36f), X, 0.12f * b).With(belts: 6, size: 0.8f, tender: p => Geo.Smooth(0.05f, 0.09f, MathF.Abs(p.X) / b) * Geo.Smooth(1.15f, 1.0f, (p.Y - hip * l) / b + hip) * 0.6f), 1, split: true);
        var head = Hull("head", Slot.Chitin, "Head", [R(0, 1.500f, 0.300f, 0.080f, 0.050f), R(0, 1.485f, 0.360f, 0.150f, 0.075f), R(0, 1.420f, 0.435f, 0.115f, 0.070f), R(0, 1.310f, 0.500f, 0.040f, 0.035f)], X, 10, 1, [150, 64, 22, 0],
            Plated("head", B(0, 1.52f, 0.28f), B(0, 1.29f, 0.51f), X, 0.085f * b).With(ridges: 3, size: 0.5f), 1.6f, split: true);
        // A veil of thin plates that lie back from her face.
        for (int i = 0; i < 5; i++)
        {
            float a = (i - 2) * 0.55f, x = MathF.Sin(a), y = MathF.Cos(a);
            Vector3 root = B(x * 0.095f, 1.485f + y * 0.040f, 0.33f), tip = root + new Vector3(x * 0.24f, 0.10f + y * 0.14f, -0.30f) * b * MathF.Sqrt(_spikes);
            Thorn($"veil {i + 1}", Slot.Horn, "Head", root - new Vector3(0, 0, -0.03f) * b, root + new Vector3(x * 0.10f, y * 0.13f, -0.09f) * b * MathF.Sqrt(_spikes), tip, 0.058f * b, 3, 4, [18, 8, 4, 0], 0.9f, new(y, -x, 0), 0.25f);
        }
        foreach (var (mark, s) in Sides)
        {
            for (int i = 0; i < 3; i++) Bead($"eye {i + 1} {mark}", "Head", head.Skin, B(s * (0.085f - i * 0.028f), 1.475f - i * 0.040f, 0.37f + i * 0.030f), new(s * (0.8f - i * 0.25f), 0.25f, 0.9f), (0.030f - i * 0.008f) * _eyes * b, [12, i == 0 ? 6 : 0, 0, 0]);
            Vector3 lip = B(s * 0.028f, 1.325f, 0.49f);
            Thorn("palp " + mark, Slot.Claws, "Head", lip, lip + new Vector3(s * 0.05f, -0.07f, 0.05f) * b * _mouth, lip + new Vector3(-s * 0.010f, -0.17f, 0.045f) * b * _mouth, 0.020f * b, 2, 4, [10, 4, 0, 0]);

            // ---------------- arms: longer than they have any right to be
            float a = 0.030f * MathF.Sqrt(t) * b;
            Vector3 shoulder = B(s * 0.120f, 1.21f, 0.30f), elbow = shoulder + new Vector3(s * 0.30f, 0.11f, 0.13f) * l, wrist = elbow + new Vector3(-s * 0.10f, -0.30f, 0.40f) * l;
            _bones.Add("UpperArm" + mark, "Chest", shoulder, elbow);
            _bones.Add("LowerArm" + mark, "UpperArm" + mark, elbow, wrist);
            var hand = wrist + Geo.Unit(new Vector3(-s * 0.35f, -0.35f, 0.9f)) * 0.07f * l;
            _bones.Add("Hand" + mark, "LowerArm" + mark, wrist, hand);
            Hull("upper arm " + mark, Slot.Chitin, "UpperArm" + mark, [new(shoulder, a * 1.35f, a * 1.35f), new(Vector3.Lerp(shoulder, elbow, 0.5f), a, a * 1.1f), new(elbow, a * 0.95f, a * 0.95f)], Y, 6, 0, [40, 18, 8, 0], Plated("upper arm " + mark, shoulder, elbow, Y, a).With(ridges: 2, size: 0.35f, soft: new(0.12f, 0.08f)), 0.9f, stiff: true);
            Hull("lower arm " + mark, Slot.Chitin, "LowerArm" + mark, [new(elbow, a * 0.95f, a * 0.95f), new(Vector3.Lerp(elbow, wrist, 0.3f), a * 0.98f, a * 1.2f), new(wrist, a * 0.62f, a * 0.62f)], X, 6, 0, [40, 18, 8, 0], Plated("lower arm " + mark, elbow, wrist, X, a).With(ridges: 2, size: 0.35f, soft: new(0.08f, 0.06f)), 0.9f, stiff: true);
            Hull("palm " + mark, Slot.Chitin, "Hand" + mark, [new(wrist, a * 0.7f, a * 0.7f), new(hand, a * 1.0f, a * 0.8f)], X, 6, 0, [24, 10, 0, 0], Plated("palm " + mark, wrist, hand, X, a).With(size: 0.3f), 0.8f);
            for (int i = 0; i < 3; i++)
            {
                Vector3 way = Geo.Unit(hand - wrist), side = Geo.Across(X, way), up = Vector3.Cross(way, side), off = side * (i == 0 ? 0 : i == 1 ? 1 : -1) * 0.6f + up * (i == 0 ? -0.6f : 0.45f);
                Vector3 root = hand + off * a * 0.7f, tip = hand + way * 0.29f * l + off * 0.035f * l;
                _bones.Add($"Finger{i + 1}{mark}", "Hand" + mark, root, tip);
                Thorn($"needle {i + 1} {mark}", Slot.Claws, $"Finger{i + 1}{mark}", root - way * 0.02f * l, root + way * 0.10f * l + off * 0.085f * l, tip, a * 0.50f, 3, 4, [20, 8, 4, 0], 1);
            }
            Far("arm " + mark, ["UpperArm" + mark, "LowerArm" + mark], [new(shoulder, a * 1.4f, a * 1.4f), new(elbow, a * 1.4f, a * 1.4f), new(wrist + (wrist - elbow) * 0.45f, a * 0.3f, a * 0.3f)], X, 3, 8, Plated("far arm", shoulder, elbow, X, a), bent: true);

            // ---------------- legs of a harvestman
            (string Row, float Z, float Knee, float KneeZ, float Foot, float FootZ)[] rows = [("F", 0.12f, 0.34f, 0.24f, 0.62f, 0.62f), ("M", 0.00f, 0.44f, 0.00f, 0.86f, 0.00f), ("B", -0.12f, 0.34f, -0.26f, 0.62f, -0.66f)];
            foreach (var r in rows)
            {
                Vector3 joint = B(s * 0.105f, 0.755f, r.Z), out_ = Geo.Unit(new(s * r.Foot, 0, r.FootZ)), ankle = new(joint.X + s * r.Foot * l, 0.13f * l, joint.Z + r.FootZ * l);
                Stand(r.Row + mark, joint, joint + new Vector3(s * r.Knee, 0.46f, r.KneeZ) * l, ankle, ankle with { Y = -0.012f } + out_ * 0.05f * l, 0.034f * t, 0.027f * t, 0.85f, 1, 0.35f);
            }
        }

        // ---------------- the sack: a cocoon that has nobody in it yet
        float round = 0.255f * b * _lamp;
        Vector3 neck = B(0, 0.85f, -0.22f), way2 = Geo.Unit(new(0, 0.58f, -1)), middle = neck + way2 * round * 1.55f, end = middle + way2 * round * 1.65f;
        _bones.Add("Sack", "Body", neck, end);
        var silk = new Spun { A = neck, B = end, Radius = round, Thread = SilkColour, Light = _look.Light, Hot = _look.Hot, Glow = _recipe["glow"], Dirt = _recipe["dirt"] * 0.4f, Seed = Own("sack"), Bright = p => 0.68f * Geo.Smooth(1.45f, 0.10f, Vector3.Distance(p, middle - Y * round * 0.7f) / round) + 0.12f };
        var sack = Hull("sack", Slot.Skin, "Sack", [new(neck, round * 0.26f, round * 0.26f), new(neck + way2 * round * 0.70f, round * 0.74f, round * 0.74f), new(middle, round, round), new(middle + way2 * round * 0.85f, round * 0.78f, round * 0.78f), new(end, round * 0.20f, round * 0.20f)], X, 12, 1, [340, 140, 46, 0], silk, 1.1f, split: true);
        _landmarks["lantern"] = middle + X * round;
        // Clasps that hold it, and the spinnerets at its end.
        for (int i = 0; i < 4; i++)
        {
            float a = i * MathF.Tau / 4 + MathF.PI / 4;
            var spoke = X * MathF.Cos(a) + Vector3.Cross(way2, X) * MathF.Sin(a);
            Thorn($"clasp {i + 1}", Slot.Chitin, "Sack", neck + spoke * round * 0.2f, neck + way2 * round * 0.55f + spoke * round * 0.95f, neck + way2 * round * 1.45f + spoke * round * 1.07f, 0.042f * b, 3, 4, [18, 8, 0, 0], 0.9f, Vector3.Cross(spoke, way2), 0.45f);
        }
        for (int i = 0; i < 3; i++) { float a = i * MathF.Tau / 3; var off = X * MathF.Sin(a) + Y * MathF.Cos(a); Thorn($"spinneret {i + 1}", Slot.Horn, "Sack", end + off * 0.02f * b - way2 * 0.03f * b, end + off * 0.05f * b + way2 * 0.05f * b, end + off * 0.03f * b + way2 * 0.15f * b, 0.026f * b, 2, 4, [10, 4, 0, 0], 0.8f); }
        Silken("silk 1", "Sack", sack.Skin, middle + new Vector3(0.12f, 0, 0) * b, new(1, 0.2f, 0), B(0.34f, 0.52f, -0.55f), default, 0.02f * b, 0.008f * b);
        Silken("silk 2", "Sack", sack.Skin, middle + new Vector3(-0.10f, 0, -0.1f) * b, new(-1, -0.3f, 0), B(-0.25f, 0.42f, -0.74f), default, 0.02f * b, 0.007f * b);
        Silken("silk 3", "Sack", sack.Skin, end - way2 * 0.1f * b, new(0, -1, -0.3f), end + new Vector3(0.05f, -0.55f, -0.10f) * b, default, 0.02f * b, 0.007f * b);

        Far("body", ["Body", "Chest"], [R(0, 0.80f, -0.26f, 0.09f, 0.08f), R(0, 0.80f, 0.12f, 0.16f, 0.15f), R(0, 1.16f, 0.30f, 0.14f, 0.12f), R(0, 1.40f, 0.36f, 0.07f, 0.07f)], X, 4, 24, Plated("far body", B(0, 0.8f, -0.2f), B(0, 1.4f, 0.4f), X, 0.15f * b), bent: true);
        Far("head", ["Head"], [R(0, 1.60f, 0.12f, 0.15f, 0.05f), R(0, 1.49f, 0.35f, 0.17f, 0.09f), R(0, 1.29f, 0.51f, 0.03f, 0.03f)], X, 4, 14, Plated("far head", B(0, 1.4f, 0.3f), B(0, 1.4f, 0.7f), X, 0.1f * b));
        Far("sack", ["Sack"], [new(neck, round * 0.3f, round * 0.3f), new(neck + way2 * round * 0.9f, round, round), new(middle + way2 * round * 0.6f, round, round), new(end, round * 0.2f, round * 0.2f)], X, 6, 34, silk, split: true);
        _top = B(0, 1.68f, 0).Y;
        (_landmarks["nose"], _landmarks["back"]) = (B(0, 1.32f, 0.52f), Clay.Touch(chest.Skin, B(0, 1.18f, 0.28f), -Z, 0.4f * b));
    }
}

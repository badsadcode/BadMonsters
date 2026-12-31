using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>Mite and burrower: what comes out of the dead, and what comes out of the ground.</summary>
internal sealed partial class BugMaker
{
    /// <summary>A tick with a spark on its back. In a sculpture three times as large as it is.</summary>
    private void Mite()
    {
        const float hip = 0.25f;
        float b = _body, t = _thick, l = _long, m = _mouth;
        _mudline = 0.22f;
        Vector3 B(float x, float y, float z) => new(x * b, hip * l + (y - hip) * b, z * b);
        Rib R(float x, float y, float z, float w, float h) => new(B(x, y, z), w * b, h * b);
        _bones.Add("Body", "Root", B(0, 0.27f, 0.02f), B(0, 0.27f, 0.24f));
        _bones.Add("Abdomen", "Body", B(0, 0.29f, 0.04f), B(0, 0.32f, -0.60f));
        _bones.Add("Head", "Body", B(0, 0.25f, 0.24f), B(0, 0.21f, 0.42f));

        Hull("breast", Slot.Chitin, "Body", [R(0, 0.265f, -0.08f, 0.17f, 0.085f), R(0, 0.275f, 0.08f, 0.21f, 0.110f), R(0, 0.265f, 0.25f, 0.12f, 0.075f)], X, 8, 1, [110, 44, 16, 0],
            Plated("breast", B(0, 0.27f, -0.12f), B(0, 0.27f, 0.32f), X, 0.21f * b).With(belts: 3, size: 0.6f), 1, split: true);
        // A bag that has room for ten times its own blood: folds below, one hard shield above.
        Hull("bag", Slot.Skin, "Abdomen", [R(0, 0.300f, 0.06f, 0.17f, 0.115f), R(0, 0.325f, -0.14f, 0.29f, 0.190f), R(0, 0.325f, -0.40f, 0.31f, 0.200f), R(0, 0.310f, -0.62f, 0.16f, 0.110f)], X, 12, 1, [230, 88, 30, 0],
            Plated("bag", B(0, 0.32f, 0.10f), B(0, 0.32f, -0.72f), X, 0.31f * b).With(belts: 9, size: 0.7f, tender: p => Geo.Smooth(0.38f, 0.30f, (p.Y - hip * l) / b + hip) * 0.85f), 1, split: true);
        var shield = Hull("shield", Slot.Chitin, "Abdomen", [R(0, 0.390f, 0.12f, 0.130f, 0.035f), R(0, 0.475f, -0.08f, 0.225f, 0.050f), R(0, 0.500f, -0.30f, 0.235f, 0.050f), R(0, 0.455f, -0.52f, 0.130f, 0.035f)], X, 12, 1, [200, 78, 26, 0],
            Plated("shield", B(0, 0.45f, 0.16f), B(0, 0.45f, -0.60f), X, 0.24f * b).With(ridges: 5, size: 0.8f), 1.2f, split: true, more: k => k.Tube(B(0, 0.45f, 0.10f), B(0, 0.53f, -0.10f), 0.03f * b, 0.04f * b, 0.03f * b, 0.04f * b));

        float round = 0.082f * b * _lamp;
        Vector3 spark = B(0, 0.535f, -0.24f) + Y * round * 0.8f;
        _bones.Add("Spark", "Abdomen", B(0, 0.52f, -0.24f), spark + Y * round);
        Glim("lantern", "Spark", spark, new(0, 1, -0.2f), round, round * 1.15f, [90, 40, 18, 0], 16);
        for (int i = 0; i < 5; i++)
        {
            float a = i * MathF.Tau / 5 + 0.3f;
            Vector3 off = new(MathF.Sin(a), 0, MathF.Cos(a));
            Thorn($"clasp {i + 1}", Slot.Horn, "Spark", spark - Y * round * 1.2f + off * round * 0.7f, spark - Y * round * 0.5f + off * round * 1.35f, spark + Y * round * 0.45f + off * round * 1.02f, 0.026f * b, 2, 4, [10, 4, 0, 0], 0.9f);
        }
        _top = spark.Y + round * 1.2f;

        var head = Hull("head", Slot.Chitin, "Head", [R(0, 0.262f, 0.22f, 0.085f, 0.060f), R(0, 0.250f, 0.32f, 0.098f, 0.058f), R(0, 0.225f, 0.42f, 0.050f, 0.036f)], X, 8, 1, [90, 38, 14, 0], Plated("head", B(0, 0.25f, 0.18f), B(0, 0.22f, 0.45f), X, 0.1f * b).With(ridges: 3, size: 0.5f), 1.4f, split: true);
        foreach (var (mark, s) in Sides)
        {
            Vector3 root = B(s * 0.055f, 0.222f, 0.40f), bend = root + new Vector3(s * 0.17f, 0.01f, 0.10f) * b * m, tip = root + new Vector3(-s * 0.035f, -0.045f, 0.23f) * b * m;
            _bones.Add("Shear" + mark, "Head", root, root + new Vector3(s * 0.02f, -0.02f, 0.22f) * b * m);
            Thorn("shear " + mark, Slot.Claws, "Shear" + mark, root - Z * 0.02f * b, bend, tip, 0.034f * b, 4, 5, [44, 18, 8, 0], 1.3f);
            Bead("eye " + mark, "Head", head.Skin, B(s * 0.045f, 0.26f, 0.34f), new(s * 0.8f, 0.55f, 0.4f), 0.018f * _eyes * b, [12, 6, 0, 0]);
            (string Row, float Z, float Knee, float KneeZ, float Foot, float FootZ)[] rows = [("F", 0.17f, 0.20f, 0.13f, 0.34f, 0.26f), ("M", 0.05f, 0.24f, 0.01f, 0.42f, 0.01f), ("B", -0.07f, 0.20f, -0.12f, 0.34f, -0.26f)];
            foreach (var r in rows)
            {
                Vector3 joint = B(s * 0.15f, 0.245f, r.Z), out_ = Geo.Unit(new(s * r.Foot, 0, r.FootZ)), knee = joint + new Vector3(s * r.Knee, 0.17f, r.KneeZ) * l, ankle = new(joint.X + s * r.Foot * l, 0.070f * l, joint.Z + r.FootZ * l);
                Stand(r.Row + mark, joint, knee, ankle, ankle with { Y = -0.004f } + out_ * 0.05f * l, 0.034f * t, 0.027f * t, 0.72f, 1, 0.3f);
            }
        }
        Far("body", ["Abdomen"], [R(0, 0.27f, 0.36f, 0.09f, 0.05f), R(0, 0.32f, 0.04f, 0.22f, 0.13f), R(0, 0.36f, -0.30f, 0.32f, 0.20f), R(0, 0.32f, -0.70f, 0.08f, 0.06f)], X, 4, 20, Plated("far body", B(0, 0.4f, 0.4f), B(0, 0.4f, -0.7f), X, 0.3f * b).With(ridges: 3), true, bent: true);
        (_landmarks["nose"], _landmarks["back"]) = (B(0, 0.22f, 0.44f), Clay.Touch(shield.Skin, B(0, 0.4f, -0.45f), Y, 0.4f * b));
    }

    // ---------------------------------------------------------------- burrower

    internal const int Drills = 8;
    /// <summary>The rings of its body behind the legs: where each begins, its height, and half its width.</summary>
    private static readonly (float Z, float Y, float Wide)[] Rings = [(-0.22f, 0.56f, 0.420f), (-0.62f, 0.54f, 0.400f), (-1.00f, 0.50f, 0.345f), (-1.34f, 0.44f, 0.270f), (-1.64f, 0.38f, 0.180f)];

    private void Burrower()
    {
        const float hip = 0.46f;
        float b = _body, t = _thick, l = _long, m = _mouth;
        Vector3 B(float x, float y, float z) => new(x * b, hip * l + (y - hip) * b, z * b);
        Rib R(float x, float y, float z, float w, float h) => new(B(x, y, z), w * b, h * b);
        _bones.Add("Body", "Root", B(0, 0.56f, -0.10f), B(0, 0.56f, 0.55f));
        _bones.Add("Head", "Body", B(0, 0.56f, 0.52f), B(0, 0.52f, 1.30f));

        var trunk = Hull("trunk", Slot.Skin, "Body", [R(0, 0.55f, -0.25f, 0.37f, 0.29f), R(0, 0.56f, 0.10f, 0.42f, 0.31f), R(0, 0.55f, 0.50f, 0.34f, 0.27f)], X, 12, 1, [190, 84, 30, 0],
            Plated("trunk", B(0, 0.56f, -0.4f), B(0, 0.56f, 0.7f), X, 0.42f * b).With(belts: 5, size: 1.1f, tender: p => Geo.Smooth(0.50f, 0.42f, (p.Y - hip * l) / b + hip) * 0.8f), 0.8f, split: true);

        // ---------------- hind body: rings that slide into each other, each under the one before it
        for (int i = 0; i < 4; i++)
        {
            var (p, q) = (Rings[i], Rings[i + 1]);
            string bone = "Back" + (i + 1);
            _bones.Add(bone, i == 0 ? "Body" : "Back" + i, B(0, p.Y, p.Z), B(0, q.Y, q.Z));
            Rib At(float u, float k) => R(0, Geo.Lerp(p.Y, q.Y, u), Geo.Lerp(p.Z, q.Z, u), Geo.Lerp(p.Wide, q.Wide, u) * k, Geo.Lerp(p.Wide, q.Wide, u) * k * 0.78f);
            var name = "ring " + (i + 1);
            Hull(name, Slot.Chitin, bone, [At(-0.10f, 0.86f), At(0.30f, 0.98f), At(0.92f, 1.10f), At(1.05f, 0.90f)], X, 12, 0, [118, 52, 22, 0],
                Plated(name, B(0, p.Y, p.Z), B(0, q.Y, q.Z - 0.06f), X, p.Wide * b).With(ridges: 7, belts: 1.02f, size: 1.0f, soft: new(0.10f, 0), tender: v => Geo.Smooth(-0.25f, -0.60f, (v.Y - (hip * l + (p.Y - hip) * b)) / (p.Wide * b)) * 0.9f), 0.85f, split: true);
            // Hooks on both sides that hold it in its tunnel.
            foreach (var (mark, s) in Sides)
            {
                Vector3 root = B(s * p.Wide * 0.95f, p.Y - 0.02f, Geo.Lerp(p.Z, q.Z, 0.6f));
                Thorn($"hook {i + 1} {mark}", Slot.Claws, bone, root - X * s * 0.03f * b, root + new Vector3(s * 0.10f, 0.01f, -0.04f) * b * _spikes, root + new Vector3(s * 0.12f, -0.02f, -0.19f) * b * _spikes, 0.045f * b, 2, 4, [14, 6, 0, 0], 0.9f);
            }
        }
        Vector3 end = B(0, Rings[4].Y, Rings[4].Z);
        Thorn("tail", Slot.Claws, "Back4", end + Z * 0.08f * b, end + new Vector3(0, 0.02f, -0.16f) * b, end + new Vector3(0, 0.12f, -0.36f) * b, 0.130f * b, 3, 8, [44, 20, 10, 0], 0.9f);

        // ---------------- drill: eight plates that wind around each other, and what they hide
        Vector3 mouth = B(0, 0.55f, 0.66f), axis = Geo.Unit(new Vector3(0, -0.05f, 1));
        Hull("collar", Slot.Chitin, "Head", [R(0, 0.555f, 0.48f, 0.345f, 0.275f), R(0, 0.550f, 0.62f, 0.350f, 0.290f), R(0, 0.550f, 0.74f, 0.285f, 0.245f)], X, 12, 0, [130, 58, 22, 0], Plated("collar", B(0, 0.55f, 0.45f), B(0, 0.55f, 0.82f), X, 0.35f * b).With(belts: 3, size: 0.9f, soft: new(0.2f, 0)), 0.9f, split: true);
        Hull("gullet", Slot.Skin, "Head", [R(0, 0.55f, 0.72f, 0.205f, 0.180f), R(0, 0.545f, 0.86f, 0.165f, 0.150f), R(0, 0.54f, 0.98f, 0.080f, 0.075f)], X, 8, 0, [54, 24, 0, 0],
            new Lantern { Middle = B(0, 0.54f, 0.92f), Axis = -Z * 0.30f * b, Radius = 0.17f * b, Light = _look.Light, Hot = _look.Hot, Joint = _look.Joint, Glow = _recipe["glow"], Pink = 0.7f, Seed = Own("gullet") }, 0.9f, open: true, split: true);
        for (int i = 0; i < Drills; i++)
        {
            float a = i * MathF.Tau / Drills, turn = a + 1.35f;
            Vector3 Ring(float angle, float far) => new Vector3(MathF.Sin(angle), MathF.Cos(angle) * 0.86f, 0) * far * b;
            Vector3 root = mouth + Ring(a, 0.285f), tip = mouth + Ring(turn, 0.030f) + axis * 0.92f * b * m, bend = mouth + Ring(a + 0.55f, 0.35f) + axis * 0.42f * b * m;
            string name = "Drill" + (i + 1);
            _bones.Add(name, "Head", root, tip);
            var flat = Vector3.Cross(Geo.Unit(tip - root), Geo.Unit(Ring(a + 0.35f, 1)));
            _parts.Add(Pieces.Spike("drill " + (i + 1), Slot.Claws, name, root - axis * 0.10f * b, bend, tip, 0.165f * b, 5, 6, [76, 34, 12, 0], Plated("drill " + (i + 1), root, tip, flat, 0.16f * b).With(belts: 7, size: 1.1f), 1.0f, flat, 0.40f, Ends(root, tip)));
        }

        // ---------------- three lamps on its shoulders, and the hood that lies over them
        float glim = 0.085f * b * _lamp;
        foreach (var (mark, x) in new[] { ("", 0f), ("L", 0.17f), ("R", -0.17f) })
        {
            Vector3 root = Clay.Touch(trunk.Skin, B(x, 0.60f, 0.16f), Y, 0.6f * b), at = root + Y * glim * 0.55f;
            _bones.Add("Lamp" + mark, "Body", root, at + Y * glim);
            Glim("lantern " + mark, "Lamp" + mark, at, new(x, 1, 0.3f), glim, glim * 1.2f, [66, 30, 14, 0], 0);
        }
        _bones.Add("Hood", "Body", B(0, 0.86f, -0.22f), B(0, 0.90f, 0.62f));
        var hood = Hull("hood", Slot.Chitin, "Hood", [R(0, 0.855f, -0.24f, 0.30f, 0.055f), R(0, 0.945f, 0.02f, 0.41f, 0.110f), R(0, 0.950f, 0.30f, 0.41f, 0.115f), R(0, 0.845f, 0.60f, 0.27f, 0.070f)], X, 12, 1, [290, 120, 40, 0],
            Battle("hood", B(0, 0.9f, -0.3f), B(0, 0.9f, 0.68f), X, 0.41f * b, ridges: 5, size: 1.1f), 1.1f, split: true, more: k => { foreach (var (_, s) in Sides) { k.Tube(B(s * 0.36f, 0.90f, 0.35f), B(s * 0.30f, 0.80f, 0.64f), 0.07f * b, 0.08f * b, 0.05f * b, 0.06f * b); k.Tube(B(s * 0.37f, 0.83f, 0.42f), B(s * 0.37f, 0.83f, -0.12f), 0.07f * b, 0.085f * b, 0.07f * b, 0.06f * b); } });
        _top = B(0, 1.075f, 0).Y;

        // ---------------- legs: spades in front, short pillars behind
        (string Row, float Z, float Knee, float KneeY, float KneeZ, float Foot, float FootZ, float Thick)[] rows = [("F", 0.38f, 0.36f, 0.22f, 0.24f, 0.46f, 0.52f, 1.45f), ("M", 0.08f, 0.36f, 0.30f, 0.00f, 0.52f, 0.00f, 1), ("B", -0.18f, 0.32f, 0.28f, -0.20f, 0.44f, -0.40f, 1)];
        foreach (var (mark, s) in Sides)
            foreach (var r in rows)
            {
                Vector3 joint = B(s * 0.34f, 0.46f, r.Z), out_ = Geo.Unit(new(s * r.Foot, 0, r.FootZ)), ankle = new(joint.X + s * r.Foot * l, 0.15f * l, joint.Z + r.FootZ * l);
                Stand(r.Row + mark, joint, joint + new Vector3(s * r.Knee, r.KneeY, r.KneeZ) * l, ankle, ankle with { Y = -0.005f } + out_ * 0.10f * l, 0.085f * t * r.Thick, 0.074f * t * r.Thick, 0.95f, r.Row == "F" ? 1 : 2, 0.7f);
                if (r.Row != "F") continue;
                for (int i = 0; i < 3; i++)
                {
                    Vector3 way = Geo.Unit(out_ + Vector3.Cross(Y, out_) * (i - 1) * 0.75f);
                    Thorn($"spade {i + 1} {mark}", Slot.Claws, "FootF" + mark, ankle + way * 0.02f * l, ankle + way * 0.16f * l + Y * 0.05f * l, ankle with { Y = 0.012f } + way * 0.31f * l, 0.062f * t, 3, 4, [18, 8, 0, 0], 1, Vector3.Cross(Y, way), 0.45f);
                }
            }

        Far("back", ["Body", "Back1", "Back2", "Back3", "Back4"], [R(0, 0.60f, 0.62f, 0.34f, 0.28f), R(0, 0.68f, 0.20f, 0.42f, 0.38f), R(0, 0.57f, -0.35f, 0.42f, 0.36f), R(0, 0.50f, -1.00f, 0.36f, 0.27f), R(0, 0.40f, -1.60f, 0.18f, 0.15f), R(0, 0.45f, -1.95f, 0.03f, 0.03f)], X, 6, 56, FarBack(Plated("far back", B(0, 0.6f, 0.6f), B(0, 0.5f, -1.9f), X, 0.42f * b).With(belts: 7, size: 1.4f)), bent: true);
        Far("drill", ["Head"], [new(mouth, 0.33f * b, 0.29f * b), new(mouth + axis * 0.34f * b * m, 0.24f * b, 0.21f * b), new(mouth + axis * 0.92f * b * m, 0.02f * b, 0.02f * b)], X, 6, 24, Plated("far drill", mouth, mouth + axis * 0.8f * b, X, 0.33f * b).With(ridges: 5));
        (_landmarks["nose"], _landmarks["back"]) = (mouth + axis * 0.7f * b * m, Clay.Touch(hood.Skin, B(0, 0.9f, 0.1f), Y, 0.5f * b));
    }
}

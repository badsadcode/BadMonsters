using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>A stalk that carries one large lamp in a ring of hollow horns. Below, only what it needs: thin legs, a small mouth, and a bellows that blows the horns.</summary>
internal sealed partial class BugMaker
{
    internal const int Horns = 8;

    private void Choir()
    {
        const float hip = 0.66f;
        float b = _body, t = _thick, l = _long;
        Vector3 B(float x, float y, float z) => new(x * b, hip * l + (y - hip) * b, z * b);
        Rib R(float x, float y, float z, float w, float h) => new(B(x, y, z), w * b, h * b);
        _bones.Add("Body", "Root", B(0, 0.70f, -0.12f), B(0, 0.72f, 0.18f));
        _bones.Add("Head", "Body", B(0, 0.70f, 0.17f), B(0, 0.62f, 0.46f));
        _bones.Add("Abdomen", "Body", B(0, 0.72f, -0.16f), B(0, 0.62f, -0.66f));

        Hull("trunk", Slot.Chitin, "Body", [R(0, 0.70f, -0.22f, 0.110f, 0.095f), R(0, 0.715f, -0.05f, 0.185f, 0.155f), R(0, 0.715f, 0.11f, 0.165f, 0.140f), R(0, 0.690f, 0.24f, 0.090f, 0.085f)], X, 12, 1, [170, 72, 26, 0],
            Plated("trunk", B(0, 0.7f, -0.28f), B(0, 0.7f, 0.3f), X, 0.18f * b).With(ridges: 5, size: 0.8f), 1, split: true);
        // The bellows: folds that open and close with every note.
        Hull("bellows", Slot.Skin, "Abdomen", [R(0, 0.715f, -0.14f, 0.095f, 0.090f), R(0, 0.705f, -0.30f, 0.165f, 0.155f), R(0, 0.665f, -0.50f, 0.155f, 0.145f), R(0, 0.610f, -0.68f, 0.050f, 0.050f)], X, 12, 1, [190, 78, 28, 0],
            Plated("bellows", B(0, 0.72f, -0.10f), B(0, 0.6f, -0.74f), X, 0.165f * b).With(belts: 8, size: 0.8f, tender: p => 0.75f * Geo.Smooth(0.72f, 0.64f, (p.Y - hip * l) / b + hip), lit: p => 0.22f * Geo.Smooth(0.09f, 0.02f, MathF.Abs(p.X) / b) * Geo.Smooth(0.66f, 0.56f, (p.Y - hip * l) / b + hip)), 1, split: true);
        var head = Hull("head", Slot.Chitin, "Head", [R(0, 0.715f, 0.17f, 0.070f, 0.065f), R(0, 0.700f, 0.27f, 0.095f, 0.080f), R(0, 0.655f, 0.37f, 0.060f, 0.050f), R(0, 0.620f, 0.43f, 0.028f, 0.026f)], X, 8, 1, [100, 42, 14, 0], Plated("head", B(0, 0.71f, 0.14f), B(0, 0.61f, 0.46f), X, 0.09f * b).With(ridges: 3, size: 0.5f), 1.4f, split: true);

        // ---------------- the stalk, slightly bent, in rings that grow narrower
        Vector3[] path = [B(0, 0.78f, -0.02f), B(0, 1.12f, -0.09f), B(0, 1.46f, -0.08f), B(0, 1.78f, -0.02f), B(0, 2.02f, 0.02f)];
        for (int i = 0; i < 4; i++) _bones.Add("Stalk" + (i + 1), i == 0 ? "Body" : "Stalk" + i, path[i], path[i + 1]);
        float r0 = b * MathF.Sqrt(t);
        var stalk = Hull("stalk", Slot.Chitin, "Stalk1", [new(path[0] - Y * 0.04f * b, 0.125f * r0, 0.115f * r0), new(path[1], 0.080f * r0, 0.078f * r0), new(path[2], 0.066f * r0, 0.064f * r0), new(path[3], 0.070f * r0, 0.068f * r0), new(path[4], 0.120f * r0, 0.115f * r0)], X, 10, 2, [300, 124, 40, 0],
            Plated("stalk", path[0], path[4], X, 0.09f * r0).With(belts: 13, size: 0.8f, tender: p => 0.8f * Geo.Smooth(0.02f, 0.05f, p.Z / b - MathF.Abs(p.X) / b * 0.4f)), 1, split: true, bones: ["Stalk1", "Stalk2", "Stalk3", "Stalk4"]);
        for (int i = 0; i < 5; i++)
        {
            float q = 0.16f + i * 0.17f;
            int k = Math.Min(3, (int)(q * 4));
            Vector3 root = Clay.Touch(stalk.Skin, Vector3.Lerp(path[k], path[k + 1], q * 4 - k), -Z, 0.3f * b);
            Thorn($"back thorn {i + 1}", Slot.Horn, "Stalk" + (k + 1), root + Z * 0.02f * b, root + new Vector3(0, 0.05f, -0.06f) * b * _spikes, root + new Vector3(0, 0.15f, -0.085f) * b * _spikes, 0.034f * b, 2, 4, [12, 6, 0, 0], 0.8f, X, 0.6f);
        }

        // ---------------- lamp and horns
        float round = 0.235f * b * _lamp;
        Vector3 crown = path[4], lamp = crown + Y * (round * 1.02f + 0.02f * b);
        for (int i = 0; i < Horns; i++)
        {
            float a = (i + 0.5f) * MathF.Tau / Horns, tall = i % 2 == 0 ? 1 : 0.80f, out0 = MathF.Max(0.10f * b, round * 0.42f), far = (0.27f + 0.10f * tall) * b + round;
            Vector3 way = new(MathF.Sin(a), 0, MathF.Cos(a)), side = Vector3.Cross(Y, way);
            Vector3 p0 = crown + way * out0 - Y * 0.08f * b, p3 = crown + way * far + Y * (0.30f * tall + 0.02f) * b, p1 = crown + way * (round * 1.02f + 0.05f * b) - Y * 0.06f * b, p2 = p3 - (way * 0.85f + Y * 0.75f) * 0.12f * b;
            Vector3 On(float q) => Vector3.Lerp(Vector3.Lerp(Vector3.Lerp(p0, p1, q), Vector3.Lerp(p1, p2, q), q), Vector3.Lerp(Vector3.Lerp(p1, p2, q), Vector3.Lerp(p2, p3, q), q), q);
            float w = 0.052f * b * MathF.Sqrt(_spikes);
            Rib H(float q, float k) => new(On(q), w * k, w * k);
            _bones.Add("Horn" + (i + 1), "Stalk4", p0, p3);
            string name = "horn " + (i + 1);
            Pipe(name, Slot.Horn, "Horn" + (i + 1), [H(0, 0.62f), H(0.38f, 0.78f), H(0.74f, 1.12f), H(1, 2.05f)], [H(1, 1.62f), H(0.84f, 0.95f), H(0.62f, 0.50f)], side, 8, [92, 40, 14, 0],
                _ => new Growth { Root = p0, Tip = p3, AtRoot = Tone(0x1D3B3C), AtTip = Tone(0xB9A67C), Rings = 11, Rough = 0.42f, Seed = Own(name) }, 0.9f);
        }
        // After the horns: how far they open tells the stalk how wide it is where it meets the ground, and for that they have to follow it at once.
        _bones.Add("Lamp", "Stalk4", crown, lamp + Y * round);
        Glim("lantern", "Lamp", lamp, Y, round, round * 1.12f, [220, 92, 34, 0], 36);

        foreach (var (mark, s) in Sides)
        {
            Bead("eye 1 " + mark, "Head", head.Skin, B(s * 0.05f, 0.72f, 0.29f), new(s * 0.8f, 0.5f, 0.4f), 0.020f * _eyes * b, [12, 6, 0, 0]);
            Vector3 jaw = B(s * 0.030f, 0.630f, 0.40f);
            _bones.Add("Shear" + mark, "Head", jaw, jaw + new Vector3(s * 0.02f, -0.06f, 0.15f) * b * _mouth);
            Thorn("shear " + mark, Slot.Claws, "Shear" + mark, jaw - Z * 0.02f * b, jaw + new Vector3(s * 0.085f, -0.02f, 0.07f) * b * _mouth, jaw + new Vector3(-s * 0.018f, -0.09f, 0.16f) * b * _mouth, 0.024f * b, 3, 4, [22, 10, 0, 0], 1.1f);
            (string Row, float Z, float Knee, float KneeZ, float Foot, float FootZ)[] rows = [("F", 0.10f, 0.40f, 0.30f, 0.66f, 0.62f), ("M", -0.01f, 0.50f, 0.02f, 0.92f, 0.02f), ("B", -0.12f, 0.40f, -0.28f, 0.66f, -0.62f)];
            foreach (var r in rows)
            {
                Vector3 joint = B(s * 0.135f, 0.69f, r.Z), out_ = Geo.Unit(new(s * r.Foot, 0, r.FootZ)), ankle = new(joint.X + s * r.Foot * l, 0.14f * l, joint.Z + r.FootZ * l);
                Stand(r.Row + mark, joint, joint + new Vector3(s * r.Knee, 0.36f, r.KneeZ) * l, ankle, ankle with { Y = -0.012f } + out_ * 0.06f * l, 0.043f * t, 0.034f * t, 0.85f, 2, 0.4f);
            }
        }

        Far("body", ["Body", "Abdomen"], [R(0, 0.66f, 0.42f, 0.05f, 0.05f), R(0, 0.71f, 0.06f, 0.19f, 0.16f), R(0, 0.70f, -0.34f, 0.18f, 0.17f), R(0, 0.60f, -0.70f, 0.04f, 0.04f)], X, 4, 18, Plated("far body", B(0, 0.7f, 0.4f), B(0, 0.6f, -0.7f), X, 0.18f * b).With(belts: 5), bent: true);
        Far("stalk", ["Stalk1", "Stalk2", "Stalk3", "Stalk4"], [new(path[0], 0.13f * r0, 0.13f * r0), new(path[2], 0.085f * r0, 0.085f * r0), new(path[4], 0.13f * r0, 0.13f * r0)], X, 4, 16, Plated("far stalk", path[0], path[4], X, 0.09f * r0).With(belts: 9), bent: true);
        Far("horns", ["Stalk4"], [new(crown - Y * 0.08f * b, 0.12f * b, 0.12f * b), new(crown + Y * 0.10f * b, round * 1.05f + 0.10f * b, round * 1.05f + 0.10f * b), new(crown + Y * 0.24f * b, round + 0.33f * b, round + 0.33f * b)], X, 6, 24, new Growth { Root = crown, Tip = crown + Y * 0.24f * b, AtRoot = Tone(0x1D3B3C), AtTip = Tone(0x8E8261), Rings = 5, Rough = 0.42f, Seed = Own("far horns") });
        _top = B(0, 2.52f, 0).Y;
        (_landmarks["nose"], _landmarks["back"]) = (B(0, 0.62f, 0.45f), path[2]);
    }
}

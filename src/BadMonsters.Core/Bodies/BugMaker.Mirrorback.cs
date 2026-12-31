using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>A crab as flat as a table behind two shields that it carries on its arms. All that is hard points forward: from the side there are soft gills and lamps.</summary>
internal sealed partial class BugMaker
{
    private void Mirrorback()
    {
        const float hip = 0.62f;
        float b = _body, t = _thick, l = _long, m = _mouth;
        Vector3 B(float x, float y, float z) => new(x * b, hip * l + (y - hip) * b, z * b);
        Rib R(float x, float y, float z, float w, float h) => new(B(x, y, z), w * b, h * b);
        _bones.Add("Body", "Root", B(0, 0.74f, -0.15f), B(0, 0.74f, 0.55f));
        _bones.Add("Head", "Body", B(0, 0.72f, 0.58f), B(0, 0.70f, 0.92f));
        Mirror Glass(string name, Vector3 middle, Vector3 high, Func<Vector3, float> edge) => new() { Middle = middle, High = high, Shell = _look.Shell, Plate = _look.Plate, Edge = p => Geo.Clamp01(edge(p)), Worn = _recipe["worn"], Dirt = _recipe["dirt"], Seed = Own(name) };

        // ---------------- body: soft below and at the sides, one polished shell above
        Hull("belly", Slot.Skin, "Body", [R(0, 0.70f, -0.70f, 0.52f, 0.14f), R(0, 0.68f, -0.20f, 0.86f, 0.19f), R(0, 0.69f, 0.35f, 0.78f, 0.17f), R(0, 0.71f, 0.68f, 0.42f, 0.13f)], X, 12, 1, [200, 88, 32, 0],
            Plated("belly", B(0, 0.7f, -0.8f), B(0, 0.7f, 0.8f), X, 0.9f * b).With(belts: 8, size: 1.3f, tender: p => Geo.Smooth(0.50f, 0.72f, MathF.Abs(p.X) / b), lit: p => 0.45f * Geo.Smooth(0.70f, 0.82f, MathF.Abs(p.X) / b) * (0.5f + 0.5f * MathF.Cos(p.Z / b * 34))), 0.8f, split: true);
        var back = Hull("back", Slot.Chitin, "Body", [R(0, 0.800f, -0.86f, 0.50f, 0.055f), R(0, 0.860f, -0.52f, 0.96f, 0.105f), R(0, 0.895f, 0.00f, 1.14f, 0.130f), R(0, 0.870f, 0.45f, 0.98f, 0.110f), R(0, 0.815f, 0.76f, 0.58f, 0.060f)], X, 14 + 2, 1, [420, 180, 60, 0],
            Glass("back", B(0, 0.9f, -0.05f), Z * 0.85f * b, p => new Vector2(p.X / b / 1.16f, (p.Z / b + 0.05f) / 0.90f).Length()), 1, split: true, more: k => { foreach (var (_, s) in Sides) k.Tube(B(s * 0.45f, 0.95f, 0.55f), B(s * 0.62f, 0.93f, -0.55f), 0.13f * b, 0.17f * b, 0.09f * b, 0.12f * b); });
        // Teeth along its edge.
        foreach (var (mark, s) in Sides)
            for (int i = 0; i < 4; i++)
            {
                float a = -0.75f + i * 0.44f;
                Vector3 way = new(s * MathF.Cos(a), 0, MathF.Sin(a) * 0.8f), root = B(s * MathF.Cos(a) * 1.06f, 0.86f, MathF.Sin(a) * 0.80f - 0.03f);
                Thorn($"rim {i + 1} {mark}", Slot.Claws, "Body", root - way * 0.05f * b, root + way * 0.10f * b * _spikes, root + (way * 0.17f + new Vector3(0, 0.03f, 0.07f)) * b * _spikes, 0.075f * b, 2, 4, [12, 6, 0, 0], 0.8f, Vector3.Cross(Y, way), 0.5f);
            }

        // ---------------- head: small, low, with eyes on stalks that look over the shields
        var head = Hull("head", Slot.Chitin, "Head", [R(0, 0.735f, 0.60f, 0.20f, 0.095f), R(0, 0.730f, 0.76f, 0.215f, 0.100f), R(0, 0.700f, 0.92f, 0.120f, 0.060f)], X, 10, 1, [140, 60, 22, 0], Plated("head", B(0, 0.74f, 0.55f), B(0, 0.7f, 0.98f), X, 0.2f * b).With(ridges: 3, size: 0.8f), 1.3f, split: true);
        foreach (var (mark, s) in Sides)
        {
            Vector3 root = B(s * 0.10f, 0.80f, 0.74f), eye = root + new Vector3(s * 0.07f, 0.30f, 0.07f) * b * MathF.Sqrt(_eyes);
            _bones.Add("Feeler" + mark, "Head", root, eye);
            Thorn("stalk " + mark, Slot.Chitin, "Feeler" + mark, root - Y * 0.03f * b, root + new Vector3(s * 0.05f, 0.14f, 0) * b, eye + Y * 0.02f * b, 0.034f * b, 3, 5, [28, 12, 0, 0]);
            _parts.Add(Pieces.Eye("eye " + mark, "Feeler" + mark, eye, Geo.Unit(new Vector3(s * 0.2f, 0.2f, 1)), 0.046f * b * _eyes, new Lantern { Middle = eye, Axis = -Z * 0.075f * b * _eyes, Radius = 0.09f * b * _eyes, Light = _look.Light, Hot = _look.Hot, Joint = _look.Joint, Glow = _recipe["glow"], Seed = Own("eye " + mark) }, [26, 12, 8, 0]));
            Vector3 jaw = B(s * 0.08f, 0.66f, 0.88f), tip = jaw + new Vector3(-s * 0.04f, -0.07f, 0.24f) * b * m;
            _bones.Add("Shear" + mark, "Head", jaw, jaw + new Vector3(s * 0.02f, -0.05f, 0.22f) * b * m);
            Thorn("shear " + mark, Slot.Claws, "Shear" + mark, jaw - Z * 0.03f * b, jaw + new Vector3(s * 0.13f, -0.03f, 0.11f) * b * m, tip, 0.045f * b, 3, 5, [34, 14, 0, 0], 1.1f);

            // ---------------- arms, and on each a shield as tall as a door
            float a = 0.115f * t;
            Vector3 shoulder = B(s * 0.66f, 0.74f, 0.52f), elbow = shoulder + new Vector3(s * 0.38f, 0.20f, 0.26f) * b, wrist = shoulder + new Vector3(-s * 0.02f, 0.10f, 0.66f) * b;
            Vector3 middle = B(s * 0.60f, 0.98f, 1.24f), face = Geo.Unit(new Vector3(s * 0.26f, 0.05f, 1)), wide = Geo.Unit(Vector3.Cross(Y, face)), high = Vector3.Cross(face, wide);
            _bones.Add("UpperArm" + mark, "Body", shoulder, elbow);
            _bones.Add("LowerArm" + mark, "UpperArm" + mark, elbow, wrist);
            _bones.Add("Shield" + mark, "LowerArm" + mark, wrist, middle + face * 0.1f * b);
            Hull("upper arm " + mark, Slot.Chitin, "UpperArm" + mark, [new(shoulder, a, a * 1.1f), new(Vector3.Lerp(shoulder, elbow, 0.5f), a * 1.1f, a * 1.25f), new(elbow, a * 0.95f, a * 0.95f)], Y, 8, 0, [62, 28, 12, 0], Plated("upper arm " + mark, shoulder, elbow, Y, a).With(ridges: 3, size: 0.7f, soft: new(0.14f, 0.08f)), 0.8f, stiff: true);
            Hull("lower arm " + mark, Slot.Chitin, "LowerArm" + mark, [new(elbow, a * 0.95f, a * 0.95f), new(Vector3.Lerp(elbow, wrist, 0.4f), a * 1.15f, a * 1.15f), new(wrist + face * 0.10f * b, a * 1.1f, a * 1.1f)], Y, 8, 0, [62, 28, 12, 0], Plated("lower arm " + mark, elbow, wrist, Y, a).With(ridges: 3, size: 0.7f, soft: new(0.14f, 0)), 0.8f, stiff: true);
            // From its foot to its top: half as wide, and how far it bends back.
            (float High, float Wide, float Back)[] cut = [(-0.86f, 0.17f, 0.10f), (-0.62f, 0.42f, 0.045f), (-0.18f, 0.585f, 0), (0.30f, 0.600f, 0.01f), (0.68f, 0.44f, 0.075f), (0.92f, 0.16f, 0.17f)];
            Rib At((float High, float Wide, float Back) c) => new(middle + (high * c.High - face * c.Back) * b, c.Wide * b, 0.060f * b);
            float Rim(Vector3 p) { var d = (p - middle) / b; return new Vector2(Vector3.Dot(d, wide) / 0.62f, (Vector3.Dot(d, high) - 0.03f) / 0.95f).Length(); }
            var plate = Hull("shield " + mark, Slot.Claws, "Shield" + mark, [.. cut.Select(At)], wide, 12, 1, [360, 150, 58, 0], Glass("shield " + mark, middle, high * 0.9f * b, Rim), 1.15f, split: true, more: k =>
            {
                // A keel that turns blows aside, thicker where the arm holds it.
                k.Tube(middle + (-high * 0.55f + face * 0.02f) * b, middle + (high * 0.62f + face * 0.01f) * b, 0.055f * b, 0.115f * b, 0.050f * b, 0.12f * b);
                k.Ball(middle - face * 0.05f * b - high * 0.10f * b, 0.15f * b, 0.08f * b);
            });
            _landmarks["shield " + mark] = Clay.Touch(plate.Skin, middle, face, 0.5f * b);
            for (int i = 0; i < 3; i++) { Vector3 at = At(cut[i + 2]).At + wide * s * cut[i + 2].Wide * b * 0.96f; Thorn($"spike {i + 1} {mark}", Slot.Horn, "Shield" + mark, at - wide * s * 0.04f * b, at + wide * s * 0.08f * b * _spikes, at + (wide * s * 0.15f + face * 0.05f + high * 0.06f) * b * _spikes, 0.05f * b, 2, 4, [10, 4, 0, 0], 0.8f); }
            Far("shield " + mark, ["Shield" + mark], [new(At(cut[0]).At, 0.15f * b, 0.05f * b), new(At(cut[2]).At, 0.62f * b, 0.09f * b), new(At(cut[3]).At, 0.62f * b, 0.09f * b), new(At(cut[5]).At, 0.13f * b, 0.05f * b)], wide, 4, 20, Glass("shield " + mark, middle, high * 0.9f * b, Rim), true, bent: true);

            // ---------------- legs, low and wide
            (string Row, float X, float Z, float Knee, float KneeZ, float Foot, float FootZ)[] rows = [("F", 0.74f, 0.28f, 0.34f, 0.18f, 0.52f, 0.34f), ("M", 0.82f, -0.08f, 0.42f, 0.00f, 0.66f, 0.00f), ("B", 0.74f, -0.44f, 0.36f, -0.22f, 0.54f, -0.44f)];
            foreach (var r in rows)
            {
                Vector3 joint = B(s * r.X, 0.66f, r.Z), out_ = Geo.Unit(new(s * r.Foot, 0, r.FootZ)), ankle = new(joint.X + s * r.Foot * l, 0.17f * l, joint.Z + r.FootZ * l);
                Stand(r.Row + mark, joint, joint + new Vector3(s * r.Knee, 0.34f, r.KneeZ) * l, ankle, ankle with { Y = -0.005f } + out_ * 0.09f * l, 0.100f * t, 0.084f * t, 0.95f, 2, 0.7f);
            }
        }

        // ---------------- three lamps under the rear of the shell: whoever sees them stands where it is weak
        foreach (var (mark, x, z, size) in new[] { ("", 0f, -0.86f, 1f), ("L", 0.44f, -0.76f, 0.86f), ("R", -0.44f, -0.76f, 0.86f) })
        {
            float round = 0.125f * b * _lamp * size;
            Vector3 way = Geo.Unit(new(x, 0.25f, -1)), root = B(x, 0.77f, z), at = root + way * round * 0.8f;
            _bones.Add("Lamp" + mark, "Body", root, at + way * round);
            Glim("lantern " + mark, "Lamp" + mark, at, way, round, round * 1.35f, [84, 38, 18, 0], 12);
        }
        Far("body", ["Body"], [R(0, 0.79f, 0.90f, 0.28f, 0.08f), R(0, 0.82f, 0.40f, 1.00f, 0.17f), R(0, 0.83f, -0.35f, 1.08f, 0.17f), R(0, 0.78f, -0.88f, 0.40f, 0.07f)], X, 6, 40, Glass("far body", B(0, 0.9f, -0.05f), Z * 0.85f * b, p => new Vector2(p.X / b / 1.16f, (p.Z / b + 0.05f) / 0.90f).Length()), true, bent: true);
        _top = B(0, 1.92f, 0).Y;
        (_landmarks["nose"], _landmarks["back"]) = (B(0, 0.70f, 0.96f), Clay.Touch(back.Skin, B(0, 0.85f, -0.1f), Y, 0.6f * b));
    }
}

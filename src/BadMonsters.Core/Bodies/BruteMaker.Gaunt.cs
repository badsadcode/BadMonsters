using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>What was a person once: skin over bones, and a mouth that has torn its own cheeks. Limbs come from the brute, the rest from here.</summary>
internal sealed partial class BruteMaker
{
    private Digit[] HumanToes(Half h)
    {
        var m = _m;
        // The three in the middle first, then the big one and the little one.
        (float Across, float Back, float Long, float Thick)[] five = [(-0.52f, 0, 1.0f, 0.95f), (0.02f, -0.006f, 0.94f, 0.92f), (0.55f, -0.018f, 0.84f, 0.88f), (-1.18f, -0.012f, 1.06f, 1.38f), (1.08f, -0.042f, 0.72f, 0.84f)];
        return [.. five.Select(t =>
        {
            float r = m.FootR * 0.205f * t.Thick, length = m.Toes * t.Long;
            var root = h.Ball + new Vector3(h.S * t.Across * m.FootR * 0.66f, r * 0.95f - 0.055f, t.Back);
            var way = Geo.Unit(new Vector3(h.S * (t.Across * 0.30f + 0.05f), 0, 1));
            var joint = root + way * length * 0.5f + Y * r * 0.75f;
            return new Digit(root, joint, joint + way * length * 0.5f - Y * r * 0.85f, Y, r);
        })];
    }

    private void SculptGauntTrunk()
    {
        var m = _m;
        Vector3 hips = At(m.Hips), waist = At(m.Waist), ribs = At(m.Ribs), chest = At(m.Shoulders);
        float w = m.RibSize.X, d = m.RibSize.Y, thin = m.WaistSize.X / 0.12f;
        var t = _clay.Limb("trunk");
        t.Tube(hips - Y * 0.03f, waist, m.HipSize, V(m.HipSize.X * 0.80f, m.HipSize.Y * 0.86f), m.WaistSize, X, 0.05f);
        t.Tube(waist, ribs, m.WaistSize, Vector2.Lerp(m.WaistSize, m.RibSize, 0.58f), m.RibSize * 0.95f, X, 0.07f);
        t.Tube(ribs, chest, m.RibSize * 0.95f, V(w * 0.93f, d * 0.93f), V(m.ShoulderOut * 0.60f, d * 0.66f), X, 0.07f);
        var nape = H(0, -0.30f, -0.42f);
        t.Tube(Vector3.Lerp(chest, nape, 0.05f), nape, V(m.NeckRadius * 1.25f, m.NeckRadius * 1.05f), V(m.NeckRadius * 0.88f, m.NeckRadius * 0.92f), V(m.NeckRadius * 1.02f, m.NeckRadius * 1.0f), X, 0.05f);
        // The ribs are laid on this, so it is measured before anything else sits there.
        var plain = new Clay();
        var hull = plain.Limb("barrel");
        hull.Tube(waist, ribs, m.WaistSize, Vector2.Lerp(m.WaistSize, m.RibSize, 0.58f), m.RibSize * 0.95f, X, 0.07f);
        hull.Tube(ribs, chest, m.RibSize * 0.95f, V(w * 0.93f, d * 0.93f), V(m.ShoulderOut * 0.60f, d * 0.66f), X, 0.07f);
        Func<Vector3, float> barrel = plain.Distance;
        // From shoulder to shoulder, behind the ribs.
        t.Tube(_halves[1].Shoulder * new Vector3(0.94f, 1, 1), _halves[0].Shoulder * new Vector3(0.94f, 1, 1), new Vector2(m.UpperR * 0.88f), V(d * 0.62f, m.UpperR * 1.0f), new Vector2(m.UpperR * 0.88f), Z, 0.05f);
        // The belly has gone in under the ribs.
        t.Cut(Vector3.Lerp(hips, waist, 0.45f) + Z * (m.HipSize.Y + 0.06f), Vector3.Lerp(waist, ribs, 0.75f) + Z * (d + 0.045f), V(0.08f, 0.05f), V(0.10f, 0.072f) * thin, V(0.05f, 0.05f), X, 0.07f);
        // Breastbone and windpipe.
        float front = ribs.Z + d;
        t.Tube(new(0, chest.Y + 0.01f, chest.Z + d * 0.70f), new(0, ribs.Y + 0.01f, front - 0.004f), V(0.026f, 0.014f), V(0.022f, 0.014f), V(0.016f, 0.012f), X, 0.03f);
        t.Tube(new(0, chest.Y + 0.06f, chest.Z + d * 0.42f), H(0, -0.80f, 0.0f), V(0.018f, 0.018f), V(0.021f, 0.024f), V(0.024f, 0.024f), X, 0.022f);

        foreach (var h in _halves)
        {
            float s = h.S;
            Vector3 Side(float x, float y, float z) => new(s * x, y, z);
            // Seven ribs. The lower ones end farther from the middle, which makes the arch below the breastbone.
            for (int i = 0; i < 7; i++)
            {
                // Each lies on the barrel of the chest, sinks toward the side and rises a little in front.
                float f = i / 6f, y = ribs.Y - 0.125f + f * 0.32f, end = Geo.Lerp(38, 80, Geo.Smooth(0, 0.55f, f));
                Vector3 On(float degrees)
                {
                    var a = Round(degrees);
                    float u = Geo.Clamp01((degrees + 82) / (end + 82)), high = y + 0.065f - 0.10f * u + 0.03f * u * u * u;
                    var middle = Vector3.Lerp(ribs, chest, Geo.Clamp01((high - ribs.Y) / (chest.Y - ribs.Y))) with { Y = high };
                    return Clay.Touch(barrel, middle, new(s * a.X, 0, a.Y), 0.4f) - new Vector3(s * a.X, 0, a.Y) * 0.003f;
                }
                const int pieces = 5;
                for (int j = 0; j < pieces; j++)
                {
                    float from = Geo.Lerp(-82, end, j / (float)pieces), to = Geo.Lerp(-82, end, (j + 1f) / pieces);
                    t.Tube(On(from), On(to), 0.0125f, 0.0135f, 0.0125f, 0.012f);
                }
            }
            // Collarbone, and the pit above it.
            Vector3 notch = Side(0.028f, chest.Y + 0.035f, chest.Z + d * 0.72f), tip = h.Shoulder + new Vector3(-s * m.UpperR * 0.15f, m.UpperR * 0.62f, m.UpperR * 0.2f);
            t.Tube(notch, tip, V(0.021f, 0.021f), V(0.0165f, 0.0165f), V(0.022f, 0.020f), Y, 0.02f, new(0, 0.004f, 0.028f));
            t.Oval(Vector3.Lerp(notch, tip, 0.42f) + new Vector3(0, 0.055f, -0.045f), new(0.062f, 0.045f, 0.040f), 0.035f, cut: true);
            // What is left of the chest muscle.
            t.Tube(Side(0.055f, chest.Y - 0.10f, chest.Z + d * 0.78f), Vector3.Lerp(h.Shoulder, h.Elbow, 0.10f) + Z * m.UpperR * 0.45f, V(0.05f, 0.018f), V(0.048f, 0.026f), V(0.03f, 0.024f), Y, 0.03f);
            // Tendons from behind the ear to the breastbone, and from the skull to the shoulder.
            t.Tube(H(s * 0.56f, -0.32f, -0.22f), notch + new Vector3(-s * 0.006f, 0.012f, 0), V(0.021f, 0.02f), V(0.023f, 0.021f), V(0.012f, 0.012f), Z, 0.016f, new(s * 0.004f, 0, 0.012f));
            t.Tube(H(s * 0.34f, -0.36f, -0.52f), Vector3.Lerp(chest, h.Shoulder, 0.70f) + new Vector3(0, m.UpperR * 0.42f, -0.02f), V(0.020f, 0.018f), V(0.024f, 0.020f), V(0.026f, 0.018f), Z, 0.026f, new(-s * 0.045f, -0.045f, -0.01f));
            // Shoulder blade: its inner edge and the ridge across it.
            Vector3 low = Side(0.095f, chest.Y - 0.245f, ribs.Z - d * 0.86f), high = Side(0.085f, chest.Y - 0.02f, chest.Z - d * 0.62f);
            t.Tube(low, high, V(0.020f, 0.016f), V(0.044f, 0.020f), V(0.022f, 0.018f), X, 0.05f, new(s * 0.022f, 0, 0.0f));
            t.Tube(high + Y * -0.035f, h.Shoulder + new Vector3(0, 0.02f, -m.UpperR * 0.7f), 0.013f, 0.016f, 0.018f, 0.03f, new(0, 0.01f, -0.012f));
            // Fills the pit behind the arm.
            t.Oval(Vector3.Lerp(chest, h.Shoulder, 0.68f) + new Vector3(0, -0.075f, -d * 0.42f), new(0.062f, 0.085f, 0.045f), 0.05f);
            // From the blade under the arm, and along the spine.
            t.Tube(Side(w * 0.62f, ribs.Y - 0.05f, ribs.Z - d * 0.45f), Vector3.Lerp(h.Shoulder, h.Elbow, 0.12f) - Z * m.UpperR * 0.35f, V(0.03f, 0.012f), V(0.042f, 0.022f), V(0.03f, 0.026f), Y, 0.05f);
            t.Tube(hips + Side(0.040f, 0, -m.HipSize.Y * 0.80f), ribs + Side(0.036f, 0.06f, -d * 0.90f), V(0.026f, 0.022f), V(0.024f, 0.022f), V(0.022f, 0.016f), X, 0.022f, new(0, 0, 0.012f));
            // Hip bones push the skin out in front, and what was a seat hangs behind.
            Vector3 crest = hips + Side(m.HipSize.X * 0.92f, 0.085f, 0.0f), point = hips + Side(m.HipSize.X * 0.62f, 0.015f, m.HipSize.Y * 0.86f);
            t.Tube(crest + new Vector3(-s * 0.012f, -0.01f, -0.045f), point, 0.016f, 0.026f, 0.021f, 0.045f, new(s * 0.016f, 0.018f, 0));
            t.Tube(point, hips + Side(0.035f, -0.115f, m.HipSize.Y * 0.62f), 0.018f, 0.020f, 0.022f, 0.035f);
            t.Oval(hips + Side(m.HipSize.X * 0.42f, -0.085f, -m.HipSize.Y * 0.62f), new(m.HipSize.X * 0.40f, 0.098f, m.HipSize.Y * 0.55f), 0.022f);
        }
        // Every knob of the spine shows.
        for (int i = 0; i < 17; i++)
        {
            float f = i / 16f;
            Vector3 a = hips - Z * m.HipSize.Y * 0.88f, b = waist - Z * m.WaistSize.Y * 0.98f, c = ribs - Z * d * 0.99f, e = chest - Z * d * 0.72f, n = Vector3.Lerp(e, nape - Z * m.NeckRadius * 0.9f, 0.55f);
            var at = f < 0.22f ? Vector3.Lerp(a, b, f / 0.22f) : f < 0.46f ? Vector3.Lerp(b, c, (f - 0.22f) / 0.24f) : f < 0.78f ? Vector3.Lerp(c, e, (f - 0.46f) / 0.32f) : Vector3.Lerp(e, n, (f - 0.78f) / 0.22f);
            t.Oval(at - Z * 0.004f, new(0.0155f, 0.0185f, 0.022f), 0.017f);
        }
    }

    // ---------------------------------------------------------------- head

    private float MouthY => -0.74f;

    /// <summary>The open mouth is a ring: up is the upper lip, down the lower one, and they meet in the corners at -1 and 1.</summary>
    private Vector3 OpenLips(float f, float up, float outward)
    {
        var m = _m;
        float turn = f * 1.25f, w = m.SnoutWidth, high = m.Gape * MathF.Sqrt(MathF.Max(0, 1 - f * f)), side = MathF.Sign(up);
        // The jaw hangs back as it opens.
        float back = Geo.Smooth(0.4f, -0.4f, side * MathF.Min(1, high / m.Gape)) * 0.17f;
        return H(MathF.Sin(turn) / MathF.Sin(1.25f) * (w + outward * 0.5f), MouthY + side * high + up * (0.35f + 0.65f * high / m.Gape), 0.36f + MathF.Cos(turn) * 0.44f - back + outward);
    }

    private void SculptGauntHead()
    {
        var m = _m;
        float k = m.HeadSize, soft = 0.055f * k / 0.18f, w = m.SnoutWidth, jaw = m.JawWidth, chin = MouthY - m.Gape - 0.15f;
        var h = _clay.Limb("head", H(0, -0.2f, -0.5f), k * 0.5f, k * 1.2f, 0.035f, 0.010f);
        Vector3 Size(float x, float y, float z) => new Vector3(x, y, z) * k;
        Vector2 R(float a, float b) => V(a * k, b * k);
        var x = Vector3.Transform(X, _tilt);
        // A skull that looks too large, now that the face has shrunk.
        h.Oval(H(0, 0.22f, -0.12f), Size(0.68f, 0.70f, 0.84f), soft, _tilt);
        h.Oval(H(0, 0.36f, 0.32f), Size(0.54f, 0.44f, 0.44f), soft, _tilt);
        // Upper jaw, under the nose.
        h.Tube(H(0, -0.05f, 0.18f), H(0, MouthY + m.Gape + 0.14f, 0.52f), R(0.48f, 0.40f), R(0.40f, 0.30f), R(w * 0.86f, 0.18f), x, soft);
        // The nose is short and turned up.
        h.Tube(H(0, 0.16f, 0.72f), H(0, -0.13f, 0.90f), R(0.085f, 0.07f), R(0.09f, 0.08f), R(0.115f, 0.09f), x, soft * 0.5f, H(0, -0.01f, -0.035f) - _head);
        h.Ball(H(0, -0.12f, 0.91f), 0.105f * k, soft * 0.4f);
        foreach (float s in (float[])[1, -1])
        {
            h.Ball(H(s * 0.115f, -0.17f, 0.83f), 0.085f * k, soft * 0.35f);
            // Brow, temple, cheekbone.
            h.Tube(H(s * 0.06f, 0.30f, 0.76f), H(s * 0.56f, 0.24f, 0.40f), R(0.075f, 0.075f), R(0.105f, 0.10f) * (0.7f + 0.35f * m.Brow), R(0.09f, 0.09f), Y, soft * 0.5f, H(s * 0.05f, 0.05f, 0.08f) - _head);
            h.Oval(H(s * 0.68f, 0.26f, 0.14f), Size(0.10f, 0.22f, 0.22f), soft, _tilt, cut: true);
            h.Tube(H(s * 0.64f, -0.10f, 0.0f), H(s * 0.27f, -0.18f, 0.66f), R(0.085f, 0.08f), R(0.125f, 0.10f), R(0.08f, 0.07f), Y, soft * 0.5f, H(s * 0.10f, 0.02f, 0.08f) - _head);
            // The lower jaw hangs from its hinge, far too low.
            Vector3 hinge = H(s * 0.58f, -0.26f, -0.06f), corner = H(s * jaw * 0.74f, chin + 0.36f, 0.04f), tip = H(s * 0.055f, chin + 0.02f, 0.58f);
            h.Tube(hinge, corner, R(0.085f, 0.11f), R(0.060f, 0.105f), R(0.062f, 0.085f), x, soft * 0.7f, H(-s * 0.02f, 0, -0.03f) - _head);
            h.Tube(corner, tip, R(0.060f, 0.075f), R(0.052f, 0.066f), R(0.066f, 0.072f), Y, soft * 0.6f, H(s * 0.055f, 0, 0) - _head);
            // Cords of flesh span the torn cheek from the cheekbone to the jaw.
            for (int i = 0; i < 4; i++)
            {
                float f = i / 3f;
                h.Tube(H(s * Geo.Lerp(0.56f, 0.34f, f), -0.20f - 0.10f * f, Geo.Lerp(0.16f, 0.60f, f)), H(s * Geo.Lerp(jaw * 0.68f, 0.30f, f), chin + 0.32f - 0.10f * f, Geo.Lerp(0.12f, 0.46f, f)), 0.050f * k, 0.036f * k, 0.050f * k, 0.018f * k, H(-s * 0.05f, 0, -0.03f) - _head);
            }
            // A stump of an ear.
            h.Oval(H(s * 0.70f, -0.02f, -0.16f), Size(0.055f, 0.17f, 0.10f), soft * 0.4f, _tilt * Quaternion.CreateFromAxisAngle(X, -0.25f));
            h.Oval(H(s * 0.76f, -0.02f, -0.12f), Size(0.045f, 0.10f, 0.055f), soft * 0.25f, _tilt * Quaternion.CreateFromAxisAngle(X, -0.25f), cut: true);
        }
        // The wall of the cheeks behind the cords, chin and floor of the mouth.
        h.Tube(H(0, -0.30f, 0.10f), H(0, chin + 0.24f, 0.10f), R(0.44f, 0.38f), R(0.30f, 0.34f), R(jaw * 0.50f, 0.26f), x, soft);
        h.Oval(H(0, chin + 0.02f, 0.58f), Size(0.105f, 0.085f, 0.085f), soft * 0.6f);
        // Lips: thin, stretched, all the way around.
        const int steps = 8;
        foreach (float side in (float[])[1, -1])
            for (int i = 0; i < steps; i++)
            {
                float a = -1 + 2f * i / steps, b = a + 2f / steps;
                h.Tube(Lips(a, side * 0.075f, -0.02f), Lips(b, side * 0.075f, -0.02f), 0.072f * k, 0.074f * k, 0.072f * k, 0.035f * k);
            }
        foreach (float s in (float[])[1, -1])
        {
            var eye = EyeAt(s);
            var look = EyeLook(s);
            Vector3 across = Geo.Unit(Vector3.Cross(Y, look));
            h.Cut(eye - look * EyeR * 0.2f, eye + look * EyeR * 1.6f, new Vector2(EyeR * 1.0f), V(EyeR * 1.12f, EyeR * 0.95f), V(EyeR * 1.45f, EyeR * 1.15f), across, 0.09f * k);
            foreach (float v in (float[])[1, -1])
            {
                float lift = v > 0 ? 0.74f : -0.78f;
                h.Tube(eye - across * EyeR * 1.02f + look * EyeR * 0.45f, eye + across * EyeR * 1.02f + look * EyeR * 0.45f, new Vector2(EyeR * 0.22f), V(EyeR * 0.34f, EyeR * 0.27f), new Vector2(EyeR * 0.22f), look, EyeR * 0.45f, Y * EyeR * lift + look * EyeR * 0.62f);
            }
        }
        foreach (float s in (float[])[1, -1]) h.Ball(EyeAt(s), EyeR, 0.004f);
        // A deep throat behind the ring of the lips.
        float g = m.Gape * 0.94f;
        _clay.Carve(_mouth = new(H(0, MouthY + 0.05f, -0.16f), H(0, MouthY, 0.86f), R(w * 0.55f, g * 0.45f), R(w * 0.86f, g * 0.95f), R(w * 0.80f, g * 0.95f), x, 0.03f * k, default, 0.16f * k));
    }

    // ---------------------------------------------------------------- skin, teeth, hair

    private static readonly Palette Pale = new(Geo.Rgb(0x5E4C44), Geo.Rgb(0x705A50), Geo.Rgb(0x7E695D), Geo.Rgb(0x613631), Geo.Rgb(0x341F1C), Geo.Rgb(0x553D36));

    private Hide MakePale()
    {
        var m = _m;
        float k = m.HeadSize;
        var marks = new List<Mark>();
        void Mark(MarkKind kind, Vector3 a, Vector3 b, float radius, float amount = 1) => marks.Add(new(kind, a, b, radius, amount));
        Vector3 chest = At(m.Shoulders), ribs = At(m.Ribs), waist = At(m.Waist), hips = At(m.Hips);
        float chin = MouthY - m.Gape - 0.15f;
        for (int i = 0; i < 6; i++)
            foreach (float side in (float[])[1, -1])
            {
                float a = -1 + i / 3f, b = a + 1 / 3f;
                Mark(MarkKind.Raw, Lips(a, side * 0.03f), Lips(b, side * 0.03f), k * (side > 0 ? 0.13f : 0.115f), 0.85f);
            }
        Mark(MarkKind.Flush, H(0, -0.13f, 0.98f), H(0, -0.05f, 0.92f), k * 0.24f, 0.4f);
        Mark(MarkKind.Fold, H(0, 0.24f, 0.86f), H(0, 0.24f, 2), k * 0.42f, 0.35f);
        foreach (var h in _halves)
        {
            float s = h.S;
            Vector3 Skin(Vector3 p) => Clay.Settle(_clay.Distance, p, 8);
            // The torn cheek.
            Mark(MarkKind.Raw, Skin(H(s * 0.52f, -0.36f, 0.34f)), Skin(H(s * 0.44f, chin + 0.42f, 0.32f)), k * 0.42f);
            Mark(MarkKind.Hole, Skin(H(s * 0.055f, -0.21f, 0.95f)), Skin(H(s * 0.085f, -0.17f, 0.96f)), k * 0.036f);
            Mark(MarkKind.Hole, Skin(H(s * 0.76f, -0.04f, -0.10f)), Skin(H(s * 0.76f, 0.02f, -0.12f)), k * 0.045f);
            var eye = EyeAt(s);
            Mark(MarkKind.Tender, eye, eye, EyeR * 2.0f, 0.8f);
            Mark(MarkKind.Flush, eye, eye, EyeR * 2.6f, 0.45f);
            Mark(MarkKind.Fold, eye - Y * EyeR * 1.3f + EyeLook(s) * EyeR * 0.6f, eye - Y, EyeR * 2.2f, 0.35f);
            // Sinew, everywhere between the bones.
            Mark(MarkKind.Sinew, h.Shoulder, h.Elbow, m.UpperR * 1.7f, 0.8f);
            Mark(MarkKind.Sinew, h.Elbow, h.Wrist, m.ForeR * 1.7f, 1.0f);
            Mark(MarkKind.Sinew, h.Wrist, h.Fingers[1].Root, m.PalmR * 1.25f, 0.7f);
            Mark(MarkKind.Sinew, h.Hip, h.Knee, m.ThighR * 1.8f, 0.9f);
            Mark(MarkKind.Sinew, h.Knee, h.Ankle, m.CalfR * 1.8f, 1.0f);
            Mark(MarkKind.Sinew, h.Ankle, h.Ball, m.FootR * 1.05f, 0.6f);
            Mark(MarkKind.Sinew, H(s * 0.5f, -0.5f, -0.2f), chest + new Vector3(s * 0.05f, 0, 0.05f), m.NeckRadius * 1.9f, 0.7f);
            Mark(MarkKind.Sinew, chest + new Vector3(s * 0.03f, -0.06f, 0.08f), h.Shoulder, 0.11f, 0.6f);
            Mark(MarkKind.Sinew, ribs + new Vector3(s * 0.13f, -0.08f, 0.05f), hips + new Vector3(s * 0.05f, -0.02f, 0.11f), 0.12f, 0.7f);
            Mark(MarkKind.Sinew, h.Shoulder + new Vector3(0, -0.02f, -0.06f), waist + new Vector3(s * 0.05f, -0.05f, -0.08f), 0.13f, 0.7f);
            // Blood under thin skin, wherever a bone lies close.
            Mark(MarkKind.Flush, h.Elbow - Z * m.ElbowR, h.Elbow - Z * m.ElbowR, m.ElbowR * 1.5f, 0.42f);
            Mark(MarkKind.Flush, h.Knee + Z * m.KneeR, h.Knee + Z * m.KneeR, m.KneeR * 1.3f, 0.36f);
            Mark(MarkKind.Flush, h.Shoulder + new Vector3(s, 1, 0.4f) * m.UpperR * 0.5f, h.Shoulder + new Vector3(s, 0, 0) * m.UpperR, m.UpperR * 0.9f, 0.4f);
            Mark(MarkKind.Flush, h.Wrist, h.Palm, m.PalmR * 0.9f, 0.4f);
            Mark(MarkKind.Fold, h.Elbow, h.Wrist, m.ElbowR * 1.7f, 0.6f);
            Mark(MarkKind.Fold, h.Knee, h.Ankle, m.KneeR * 1.5f, 0.6f);
            Mark(MarkKind.Fold, h.Ankle + Y * 0.02f, h.Knee, m.AnkleR * 1.9f, 0.6f);
            Mark(MarkKind.Vein, h.Elbow, h.Palm, m.ForeR * 1.7f, 0.9f);
            Mark(MarkKind.Vein, h.Shoulder, h.Elbow, m.UpperR * 1.4f, 0.6f);
            Mark(MarkKind.Vein, h.Hip, h.Knee, m.ThighR * 1.4f, 0.6f);
            Mark(MarkKind.Vein, h.Knee, h.Ball, m.CalfR * 1.6f, 0.9f);
            Mark(MarkKind.Vein, H(s * 0.55f, 0.35f, 0.2f), H(s * 0.35f, 0.75f, 0.0f), k * 0.4f, 0.7f);
            Mark(MarkKind.Raw, Skin(Vector3.Lerp(h.Hip, h.Knee, 0.45f) + new Vector3(s * 0.05f, 0, 0.09f)), Skin(Vector3.Lerp(h.Hip, h.Knee, 0.62f) + new Vector3(s * 0.05f, 0, 0.09f)), 0.016f, s < 0 ? 0.8f : 0);
            foreach (var d in h.Fingers.Append(h.Thumb))
            {
                Mark(MarkKind.Flush, d.Root + d.Top * d.Radius, d.Root + d.Top * d.Radius, d.Radius * 2.2f, 0.7f);
                Mark(MarkKind.Flush, d.Joint, d.Tip, d.Radius * 1.9f, 0.75f);
                Mark(MarkKind.Fold, d.Joint, d.Tip, d.Radius * 1.6f, 0.4f);
            }
            foreach (var d in h.Toes) Mark(MarkKind.Flush, d.Joint, d.Tip, d.Radius * 1.9f, 0.7f);
        }
        // Along the spine, and the wound under the collarbone.
        Mark(MarkKind.Flush, hips - Z * m.HipSize.Y, ribs - Z * m.RibSize.Y, 0.05f, 0.55f);
        Mark(MarkKind.Flush, ribs - Z * m.RibSize.Y, chest - Z * m.RibSize.Y * 0.8f, 0.05f, 0.65f);
        Mark(MarkKind.Raw, Clay.Settle(_clay.Distance, chest + new Vector3(-0.15f, -0.055f, 0.16f), 8), Clay.Settle(_clay.Distance, chest + new Vector3(-0.085f, -0.13f, 0.16f), 8), 0.021f);
        var random = Rng.For(_recipe.Seed, "scars");
        int wounds = (int)MathF.Round(_recipe["scars"] * 8);
        for (int i = 0; i < wounds; i++)
        {
            var h = _halves[random.Index(2)];
            Vector3 at = random.Index(4) switch
            {
                0 => ribs + new Vector3(random.Signed() * 0.15f, random.Signed() * 0.2f, m.RibSize.Y),
                1 => ribs + new Vector3(random.Signed() * 0.15f, random.Signed() * 0.2f, -m.RibSize.Y),
                2 => Vector3.Lerp(h.Shoulder, h.Wrist, random.Value()) + new Vector3(h.S, 0, random.Signed()) * m.UpperR,
                _ => Vector3.Lerp(h.Hip, h.Ankle, random.Value()) + new Vector3(h.S * random.Value(), 0, random.Signed()) * m.ThighR,
            };
            at = Clay.Settle(_clay.Distance, at, 8);
            var way = Geo.Across(new(random.Signed(), random.Signed(), random.Signed() * 0.4f), Geo.Unit(Clay.Slope(_clay.Distance, at, 0.01f))) * random.Range(0.012f, 0.05f);
            Mark(random.Value() < 0.6f ? MarkKind.Raw : MarkKind.Scar, Clay.Settle(_clay.Distance, at - way), Clay.Settle(_clay.Distance, at + way), random.Range(0.007f, 0.012f), 0.9f);
        }
        var p = Pale;
        float rough = _recipe["rough"], size = MathF.Pow(_recipe[Body.Height] / _recipe.Design.Height, -0.35f);
        return new()
        {
            Palette = new(Tint(p.Back), Tint(p.Side), Tint(p.Belly), Tint(p.Flush), Tint(p.Crease), Tint(p.Spot)),
            Marks = marks, Mouth = q => Geo.Smooth(0.016f, 0.004f, _mouth.Distance(q)), Seed = _seed,
            Cell = 0.020f * size, Cracks = rough * 0.045f, Folds = rough * 0.38f, Lumps = 0.62f, Warts = _recipe["warts"], Dirt = _recipe["dirt"], Gloss = 1.6f, Blotch = _recipe["blotch"], Veins = 2.4f,
        };
    }

    private IEnumerable<Part> GauntPieces()
    {
        var m = _m;
        float k = m.HeadSize;
        foreach (var h in _halves)
        {
            yield return EyeBall(h);
            for (int i = 0; i <= h.Fingers.Length; i++)
            {
                bool thumb = i == h.Fingers.Length;
                yield return Talon(thumb ? "claw of thumb " + h.Mark : $"claw {i + 1} {h.Mark}", thumb ? "ThumbB" + h.Mark : $"Finger{i + 1}B{h.Mark}", thumb ? h.Thumb : h.Fingers[i], m.Claw);
            }
            for (int i = 0; i < h.Toes.Length; i++) yield return Talon($"toe claw {i + 1} {h.Mark}", "Toes" + h.Mark, h.Toes[i], m.Claw * 0.55f);
        }
        if (m.Hair > 0) foreach (var strand in Strands()) yield return strand;
        var teeth = Rng.For(_recipe.Seed, "teeth");
        foreach (float s in (float[])[1, -1])
            for (int i = 0; i < 4; i++)
            {
                float f = s * (0.10f + i * 0.20f), big = (i == 2 ? 1.25f : i == 3 ? 0.8f : 1) * m.Teeth * (0.75f + 0.5f * teeth.Value()), low = big * (0.8f + 0.3f * teeth.Value());
                string side = s > 0 ? "L" : "R";
                yield return Spike($"upper tooth {i + 1} {side}", Slot.Teeth, "Head", Lips(f, 0.10f, -0.13f), Lips(f, -0.0f, -0.11f) - Y * k * 0.07f * big, Lips(f, 0.01f, -0.12f) - Y * k * 0.17f * big, k * 0.050f, 2, 4, [8, 4, 0, 0], Growing(Root, Bone, 0, 0.3f), 1.5f);
                yield return Spike($"lower tooth {i + 1} {side}", Slot.Teeth, "Jaw", Lips(f, -0.10f, -0.13f), Lips(f, -0.01f, -0.11f) + Y * k * 0.06f * low, Lips(f, -0.01f, -0.12f) + Y * k * 0.15f * low, k * 0.046f, 2, 4, [8, 4, 0, 0], Growing(Root, Bone, 0, 0.3f), 1.5f);
            }
    }

    // ---------------------------------------------------------------- hair

    /// <summary>What hair is left hangs on three short chains of bones: behind, left and right.</summary>
    private const int Locks = 3;

    private Vector3 LockRoot(int i) => H(i == 0 ? 0 : i == 1 ? 0.42f : -0.42f, 0.80f, i == 0 ? -0.62f : -0.32f);

    private void HairBones()
    {
        for (int i = 0; i < Locks; i++)
        {
            // The first piece lies on the skull, the second one hangs.
            Vector3 root = LockRoot(i), off = H(i == 0 ? 0 : i == 1 ? 0.84f : -0.84f, -0.10f, i == 0 ? -1.06f : -0.55f);
            _bones.Add($"Hair{i + 1}A", "Head", root, off);
            _bones.Add($"Hair{i + 1}B", $"Hair{i + 1}A", off, off - Y * _m.HeadSize * 1.7f * _m.Hair);
        }
    }

    /// <summary>One thin strand with three sides, along the skull and then down.</summary>
    private IEnumerable<Part> Strands()
    {
        var m = _m;
        float k = m.HeadSize;
        var random = Rng.For(1, "hair");
        const int count = 21;
        for (int i = 0; i < count; i++)
        {
            int lane = i % Locks;
            // Where it grows, and the side of the skull it falls down on.
            float turn = (lane == 0 ? 180 : lane == 1 ? 118 : -118) + random.Signed() * (lane == 0 ? 34 : 30), up = random.Range(0.15f, 0.85f), length = m.Hair * k * random.Range(1.4f, 2.7f), thick = k * random.Range(0.011f, 0.017f), wild = random.Range(0.02f, 0.16f), drift = random.Signed();
            var side = new Vector3(MathF.Sin(turn * MathF.PI / 180), 0, MathF.Cos(turn * MathF.PI / 180));
            Vector3 On(float high, float off) { var p = Clay.Touch(_clay["head"].Distance, H(0, high, -0.1f), side, k * 1.6f); return p + side * k * off; }
            Vector3 root = On(up, -0.02f), over = On(MathF.Max(up - 0.55f, -0.15f), 0.03f + wild), low = over + side * k * wild * 0.6f - Y * length * 0.45f + new Vector3(drift, 0, 0.3f) * k * 0.06f, tip = over + side * k * (wild * 0.5f + 0.02f) - Y * length + new Vector3(-drift, 0, 0.5f) * k * 0.14f;
            Vector3[] line = [root, Vector3.Lerp(root, over, 0.55f) + side * k * wild * 0.5f, over, low, tip];
            var c = new Cage();
            int chart = c.Chart($"hair {i + 1}", 0.6f), zone = c.Zone($"hair{lane + 1}");
            var ways = Pieces.Around(4);
            int[]? last = null;
            for (int j = 0; j < line.Length; j++)
            {
                var way = Geo.Unit(line[Math.Min(j + 1, line.Length - 1)] - line[Math.Max(j - 1, 0)]);
                Vector3 a = Geo.Across(side, way), b = Vector3.Cross(way, a);
                float r = thick * (j == line.Length - 1 ? 0.35f : 1);
                int[] ring = [.. ways.Select(w => c.Add(line[j] + (a * w.X + b * w.Y) * r))];
                if (last is not null) { c.Join(last, ring, _ => (chart, zone)); c.Cut(last[0], ring[0]); }
                last = ring;
            }
            float Skin(Vector3 p) => Enumerable.Range(0, line.Length - 1).Min(j => Geo.ToSegment(p, line[j], line[j + 1])) - thick * 0.7f;
            yield return new() { Name = $"hair {i + 1}", Slot = Slot.Hair, Skin = Skin, Cage = c, Finish = new Growth { Root = root, Tip = tip, AtRoot = Tint(Geo.Rgb(0x74614F)), AtTip = Tint(Geo.Rgb(0x94806C)), Rough = 0.5f, Seed = _seed + (uint)i }, Budget = [16, 0, 0, 0], Finer = 0, Rounds = 0, Relax = 0, SoftWeights = 1 };
        }
    }
}

using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>Bones, fat and muscles. Muscles run from where they start to where they pull, as in an anatomy book, only fatter.</summary>
internal sealed partial class BruteMaker
{
    private static Vector2 V(float a, float b) => new(a, b);
    private static readonly Vector3 X = Vector3.UnitX, Y = Vector3.UnitY, Z = Vector3.UnitZ;
    /// <summary>How softly muscles melt into each other: slack bodies have no creases.</summary>
    private float Soft => Geo.Lerp(0.14f, 0.045f, Geo.Clamp01(_m.Cut)) * _m.Fine;
    /// <summary>How far they stand out.</summary>
    private float Swell => Geo.Lerp(0.82f, 1.08f, _m.Cut);

    private Vector3 BellyFront(float up) => _m.BellyAt + new Vector3(0, up, _m.WaistSize.Y * (0.85f + 0.25f * _m.Belly));

    private void SculptTrunk()
    {
        var m = _m;
        Vector3 hips = At(m.Hips), waist = At(m.Waist), ribs = At(m.Ribs), chest = At(m.Shoulders), neck = At(m.Neck);
        var t = _clay.Limb("trunk");
        t.Tube(hips - Y * 0.04f, waist, m.HipSize, Vector2.Lerp(m.HipSize, m.WaistSize, 0.6f), m.WaistSize, X, 0.1f);
        t.Tube(waist, ribs, m.WaistSize, Vector2.Lerp(m.WaistSize, m.RibSize, 0.65f), m.RibSize, X, 0.16f);
        var top = V(m.ShoulderOut * 0.74f, m.RibSize.Y * 0.70f);
        t.Tube(ribs, chest, m.RibSize, Vector2.Lerp(m.RibSize, top, 0.35f), top, X, 0.16f);
        // The neck goes into the skull from below or behind.
        t.Tube(Vector3.Lerp(chest, neck, 0.2f), H(0, -0.05f, -0.35f), V(m.NeckRadius * 1.45f, m.NeckRadius * 1.25f), V(m.NeckRadius * 1.05f, m.NeckRadius), V(m.HeadSize * 0.72f, m.HeadSize * 0.78f), X, 0.14f);
        if (m.Belly > 0.02f)
        {
            float b = m.Belly;
            t.Oval(m.BellyAt, new(m.WaistSize.X * (0.70f + 0.26f * b), 0.26f + 0.19f * b, m.WaistSize.Y * (0.80f + 0.28f * b)), 0.14f);
            float rolls = Geo.Smooth(0.45f, 0.95f, m.Fat);
            if (rolls > 0.05f)
            {
                float f = m.Fat * rolls;
                // A roll that hangs over the hips, and one over each flank.
                t.Tube(m.BellyAt + new Vector3(-0.33f * f, -0.27f, 0.10f), m.BellyAt + new Vector3(0.33f * f, -0.27f, 0.10f), V(0.13f, 0.13f) * rolls, V(0.17f, 0.15f) * rolls, V(0.13f, 0.13f) * rolls, Y, 0.07f, Z * 0.26f * f);
                foreach (float s in (float[])[1, -1])
                {
                    t.Tube(waist + new Vector3(s * m.WaistSize.X * 0.72f, 0.03f, -0.22f), waist + new Vector3(s * m.WaistSize.X * 0.78f, -0.05f, 0.2f), 0.12f * rolls, 0.17f * rolls, 0.1f * rolls, 0.06f, X * s * 0.1f);
                    t.Tube(ribs + new Vector3(s * m.RibSize.X * 0.72f, -0.08f, -0.2f), ribs + new Vector3(s * m.RibSize.X * 0.7f, -0.1f, 0.16f), 0.10f * rolls, 0.14f * rolls, 0.09f * rolls, 0.06f, X * s * 0.08f);
                }
            }
        }
        if (m.Hump > 0.02f) t.Oval(chest + new Vector3(0, 0.10f, -0.20f), new Vector3(0.42f, 0.23f, 0.30f) * MathF.Pow(m.Hump, 0.4f), 0.16f, Quaternion.CreateFromAxisAngle(X, 0.35f));

        // From shoulder to shoulder, so that the arms hang on something.
        t.Tube(_halves[1].Shoulder * new Vector3(0.9f, 1, 1), _halves[0].Shoulder * new Vector3(0.9f, 1, 1), V(m.UpperR * 0.86f, m.UpperR * 0.80f), V(m.RibSize.Y * 0.62f, m.UpperR * 1.05f), V(m.UpperR * 0.86f, m.UpperR * 0.80f), Z, 0.12f, Y * 0.03f);

        float soft = Soft, big = Swell, scale = m.RibSize.X / 0.55f, front = ribs.Z + m.RibSize.Y;
        foreach (var h in _halves)
        {
            float s = h.S;
            Vector3 Side(float x, float y, float z) => new(s * x, y, z);
            // Chest: from the breastbone to the upper arm.
            var breast = Side(0.13f * scale, m.Shoulders.X - 0.21f, chest.Z + m.RibSize.Y * 0.62f + 0.02f);
            t.Tube(breast, Vector3.Lerp(h.Shoulder, h.Elbow, 0.1f) + Z * m.UpperR * 0.55f, V(0.18f, 0.10f) * scale * big, V(0.20f, 0.13f) * scale * big, V(0.10f, 0.09f) * big, Y, soft * 0.8f);
            if (m.Fat > 0.6f) t.Oval(breast + Side(0.12f, -0.09f, 0.03f), new Vector3(0.21f, 0.15f, 0.12f) * m.Fat, 0.07f);
            // Neck to shoulder, in two strands.
            var nape = Vector3.Lerp(chest, H(0, m.Nape * 0.6f, -0.45f), 0.72f);
            t.Tube(nape + new Vector3(s * m.NeckRadius * 0.45f, 0, -m.NeckRadius * 0.25f), Vector3.Lerp(chest, h.Shoulder, 0.86f) + Y * m.UpperR * 0.22f, V(m.NeckRadius * 0.62f, m.NeckRadius * 0.6f), V(0.17f, 0.15f) * big * scale, V(m.UpperR * 0.72f, m.UpperR * 0.62f), Z, soft);
            t.Tube(At(m.Ribs) + Side(0.05f, 0.02f, -m.RibSize.Y * 0.8f), h.Shoulder + new Vector3(0, 0.02f, -m.UpperR * 0.6f), V(0.12f, 0.07f) * scale, V(0.20f, 0.09f) * scale * big, V(0.1f, 0.08f), Y, soft);
            // The broad muscle from the small of the back to the armpit.
            t.Tube(At(m.Waist) + Side(m.WaistSize.X * 0.45f, 0, -m.WaistSize.Y * 0.62f), Vector3.Lerp(h.Shoulder, h.Elbow, 0.12f) + new Vector3(-s * 0.10f, -0.08f, -m.UpperR * 0.35f), V(0.10f, 0.05f), V(0.21f, 0.10f) * scale * big, V(0.12f, 0.09f), Y, soft, new Vector3(s * 0.05f, 0, -0.02f));
            // Along the spine.
            t.Tube(hips + Side(0.09f, 0.0f, -m.HipSize.Y * 0.82f), ribs + Side(0.10f * scale, 0.05f, -m.RibSize.Y * 0.86f), V(0.07f, 0.06f), V(0.085f, 0.07f) * big, V(0.08f, 0.05f), X, soft * 0.8f);
            // Seat.
            t.Oval(hips + Side(m.HipSize.X * 0.52f, -0.09f, -m.HipSize.Y * 0.50f), new Vector3(m.HipSize.X * 0.52f, 0.20f, m.HipSize.Y * 0.62f), soft);
            // Hip bone to ribs.
            t.Tube(hips + Side(m.HipSize.X * 0.84f, 0.06f, 0.02f), Vector3.Lerp(waist, ribs, 0.6f) + Side(m.WaistSize.X * 0.86f, 0, 0.04f), V(0.12f, 0.06f), V(0.13f, 0.075f) * big, V(0.1f, 0.05f), Z, soft);
            if (m.Cut > 0.45f && m.Fat < 0.6f)
            {
                float lean = Geo.Smooth(0.45f, 1, m.Cut);
                // Belly muscles in blocks.
                for (int i = 0; i < 3; i++)
                {
                    var at = Vector3.Lerp(Vector3.Lerp(hips, waist, 0.7f), ribs, i * 0.36f);
                    float deep = Geo.Lerp(m.WaistSize.Y, m.RibSize.Y, i * 0.3f) + m.Belly * 0.06f;
                    t.Oval(at + Side(m.WaistSize.X * 0.24f, 0, deep * 0.91f), new(m.WaistSize.X * 0.22f, 0.085f, 0.04f + 0.018f * lean), 0.03f);
                }
                // Ribs under the skin of a hungry one.
                if (m.Cut > 0.85f)
                    for (int i = 0; i < 5; i++)
                    {
                        float y = m.Ribs.X - 0.17f + i * 0.082f, w = m.RibSize.X * (0.93f + i * 0.03f);
                        t.Tube(new(s * w * 0.62f, y + 0.07f, ribs.Z - m.RibSize.Y * 0.72f), new(s * w * 0.50f, y - 0.05f, ribs.Z + m.RibSize.Y * 0.84f), V(0.024f, 0.022f), V(0.027f, 0.026f), V(0.022f, 0.02f), Y, 0.022f, X * s * w * 0.37f);
                    }
            }
        }
        // Knobs of the spine.
        if (m.Cut > 0.85f)
            for (int i = 0; i < 9; i++)
            {
                float f = i / 8f;
                var at = f < 0.35f ? Vector3.Lerp(hips - Z * m.HipSize.Y * 0.98f, waist - Z * m.WaistSize.Y * 1.02f, f / 0.35f) : f < 0.75f ? Vector3.Lerp(waist - Z * m.WaistSize.Y * 1.02f, ribs - Z * m.RibSize.Y * 1.04f, (f - 0.35f) / 0.4f) : Vector3.Lerp(ribs - Z * m.RibSize.Y * 1.04f, chest + new Vector3(0, 0.22f, -0.32f), (f - 0.75f) / 0.25f);
                t.Oval(at - Z * 0.02f, new(0.04f, 0.042f, 0.06f + 0.02f * f), 0.045f);
            }
    }

    private void SculptArm(Half h)
    {
        var m = _m;
        float s = h.S, soft = Soft * 0.75f, big = Swell, u = m.UpperR, f = m.ForeR;
        var a = _clay.Limb("arm" + h.Mark, h.Shoulder, u * 1.15f, u * 2.3f, 0.13f * m.Fine, 0.012f * m.Fine);
        Vector3 up = Geo.Unit(h.Elbow - h.Shoulder), down = Geo.Unit(h.Wrist - h.Elbow);
        var (front, side) = h.Frame(up);
        Vector3 On(float t) => Vector3.Lerp(h.Shoulder, h.Elbow, t);
        Vector3 Low(float t) => Vector3.Lerp(h.Elbow, h.Wrist, t);
        a.Tube(h.Shoulder, h.Elbow, V(u * 0.8f, u * 0.8f), V(u * 0.72f, u * 0.66f), V(m.ElbowR * 0.86f, m.ElbowR * 0.86f), front, 0.05f * m.Fine);
        // Shoulder cap in three parts, then the two heads in front and the three behind.
        a.Tube(On(-0.12f) + side * u * 0.12f, On(0.52f) + side * u * 0.42f, V(u * 0.66f, u * 0.62f), V(u * 0.68f, u * 0.62f) * big, V(u * 0.22f, u * 0.2f), front, soft);
        a.Tube(On(-0.08f) + front * u * 0.42f, On(0.44f) + side * u * 0.3f + front * u * 0.3f, u * 0.5f, u * 0.52f * big, u * 0.2f, soft * 0.8f);
        a.Tube(On(-0.08f) - front * u * 0.42f, On(0.44f) + side * u * 0.3f - front * u * 0.3f, u * 0.5f, u * 0.52f * big, u * 0.2f, soft * 0.8f);
        a.Tube(On(0.22f) + front * u * 0.32f, On(0.98f) + front * m.ElbowR * 0.4f, V(u * 0.4f, u * 0.4f), V(u * 0.56f, u * 0.6f) * big, V(u * 0.24f, u * 0.26f), side, soft, front * u * 0.14f);
        a.Tube(On(0.16f) - front * u * 0.36f, On(0.96f) - front * m.ElbowR * 0.42f, V(u * 0.45f, u * 0.4f), V(u * 0.62f, u * 0.54f) * big, V(u * 0.3f, u * 0.26f), side, soft, -front * u * 0.14f);
        if (m.Fat > 0.6f) a.Oval(On(0.55f) - front * u * 0.35f - side * u * 0.2f, new Vector3(u * 0.85f, 0.2f, u * 0.85f), 0.08f);
        // Elbow.
        a.Ball(h.Elbow, m.ElbowR * 0.92f, 0.05f * m.Fine);
        a.Ball(h.Elbow - Geo.Across(Z, down) * m.ElbowR * 0.62f + up * 0.02f, m.ElbowR * 0.48f, 0.04f * m.Fine);
        var (ahead, outer) = h.Frame(down);
        a.Tube(h.Elbow, h.Wrist, V(m.ElbowR * 0.85f, m.ElbowR * 0.85f), V(f * 0.72f, f * 0.66f), V(m.WristR * 0.98f, m.WristR * 0.74f), ahead, 0.05f * m.Fine);
        // Forearm: a heavy strand on the thumb side that starts above the elbow, one outside, one inside.
        a.Tube(On(0.80f) + side * m.ElbowR * 0.55f + front * m.ElbowR * 0.25f, Low(0.72f) + ahead * m.WristR * 0.5f + outer * m.WristR * 0.2f, f * 0.26f, f * 0.56f * big, f * 0.24f, soft * 0.8f, (ahead + outer) * f * 0.22f);
        a.Tube(Low(0.0f) + outer * f * 0.28f - ahead * f * 0.2f, Low(0.78f) + outer * m.WristR * 0.35f - ahead * m.WristR * 0.3f, f * 0.3f, f * 0.56f * big, f * 0.22f, soft * 0.8f, (outer - ahead * 0.6f) * f * 0.2f);
        a.Tube(Low(0.02f) - outer * f * 0.28f, Low(0.74f) - outer * m.WristR * 0.35f, f * 0.3f, f * 0.58f * big, f * 0.22f, soft * 0.8f, -outer * f * 0.16f);
        a.Tube(Low(0.9f), h.Wrist + down * 0.03f, V(m.WristR * 1.0f, m.WristR * 0.76f), V(m.WristR * 1.06f, m.WristR * 0.82f), V(m.WristR, m.WristR * 0.76f), ahead, 0.04f * m.Fine);

        // Hand: a thick mitten, a pad under the thumb, knuckles.
        Vector3 hand = Geo.Unit(h.Palm - h.Wrist);
        var (thumbward, back) = h.Frame(hand);
        float p = m.PalmR, thick = p * 0.46f;
        a.Tube(h.Wrist + hand * m.Hand * 0.12f, h.Palm - hand * thick * 0.35f, V(m.WristR * 0.95f, m.WristR * 0.72f), V(p * 0.92f, thick * 1.06f), V(p * 0.98f, thick * 0.92f), thumbward, 0.05f * m.Fine);
        a.Tube(h.Wrist + hand * m.Hand * 0.25f + thumbward * p * 0.4f - back * thick * 0.3f, h.Thumb.Root, V(p * 0.3f, thick * 0.6f), V(p * 0.4f, thick * 0.75f), V(m.FingerR * 1.15f, m.FingerR * 1.15f), thumbward, 0.05f * m.Fine);
        a.Tube(h.Wrist + hand * m.Hand * 0.3f - thumbward * p * 0.5f - back * thick * 0.4f, h.Palm - thumbward * p * 0.6f - back * thick * 0.35f, p * 0.2f, p * 0.27f, p * 0.2f, 0.04f * m.Fine);
        foreach (var d in h.Fingers) a.Ball(d.Root + back * thick * 0.34f, m.FingerR * 1.12f, 0.04f * m.Fine);
        for (int i = 0; i < h.Fingers.Length; i++) SculptDigit($"finger{i + 1}{h.Mark}", h.Fingers[i], 0.035f * m.Fine);
        SculptDigit("thumb" + h.Mark, h.Thumb, 0.05f * m.Fine);
    }

    private void SculptDigit(string name, Digit d, float root)
    {
        float r = d.Radius;
        var l = _clay.Limb(name, d.Root, r * 0.8f, r * 2.4f, root, 0.004f);
        Vector3 across = Vector3.Cross(d.Top, Geo.Unit(d.Tip - d.Joint));
        l.Tube(d.Root - (d.Joint - d.Root) * 0.1f, d.Joint, V(r * 1.08f, r * 1.05f), V(r * 0.96f, r * 0.94f), V(r * 0.98f, r * 0.95f), across, 0.02f);
        l.Ball(d.Joint + d.Top * r * 0.16f, r * 0.96f, 0.02f);
        l.Tube(d.Joint, d.Tip, V(r * 0.96f, r * 0.94f), V(r * 0.95f, r * 0.9f), V(r * 0.80f, r * 0.72f), across, 0.02f);
        // The pad below.
        l.Ball(Vector3.Lerp(d.Joint, d.Tip, 0.72f) - d.Top * r * 0.22f, r * 0.78f, 0.02f);
    }

    private void SculptLeg(Half h)
    {
        var m = _m;
        float s = h.S, soft = Soft * 0.8f, big = Swell, r = m.ThighR, c = m.CalfR;
        var l = _clay.Limb("leg" + h.Mark, h.Hip, r * 1.05f, r * 2.3f, 0.2f * m.Fine, 0.012f * m.Fine);
        Vector3 up = Geo.Unit(h.Knee - h.Hip), down = Geo.Unit(h.Ankle - h.Knee);
        var (front, side) = h.Frame(up);
        var (ahead, outer) = h.Frame(down);
        Vector3 On(float t) => Vector3.Lerp(h.Hip, h.Knee, t);
        Vector3 Low(float t) => Vector3.Lerp(h.Knee, h.Ankle, t);
        l.Tube(h.Hip, h.Knee, V(r * 0.92f, r * 0.92f), V(r * 0.86f, r * 0.82f), V(m.KneeR * 0.9f, m.KneeR * 0.9f), side, 0.05f * m.Fine);
        // Thigh: outer and inner front, the one between them, two behind, one inside.
        l.Tube(On(0.02f) + side * r * 0.42f + front * r * 0.2f, On(0.95f) + side * m.KneeR * 0.42f + front * m.KneeR * 0.3f, r * 0.4f, r * 0.56f * big, r * 0.26f, soft, side * r * 0.1f);
        l.Tube(On(0.0f) + front * r * 0.42f, On(0.94f) + front * m.KneeR * 0.5f, r * 0.4f, r * 0.5f * big, r * 0.22f, soft, front * r * 0.14f);
        l.Tube(On(0.35f) - side * r * 0.25f + front * r * 0.32f, On(1.0f) - side * m.KneeR * 0.45f + front * m.KneeR * 0.3f, r * 0.3f, r * 0.46f * big, r * 0.28f, soft);
        l.Tube(On(0.0f) - front * r * 0.45f + side * r * 0.15f, On(1.0f) - front * m.KneeR * 0.45f + side * m.KneeR * 0.5f, r * 0.45f, r * 0.52f * big, r * 0.2f, soft, -front * r * 0.1f);
        l.Tube(On(0.0f) - front * r * 0.4f - side * r * 0.25f, On(1.0f) - front * m.KneeR * 0.45f - side * m.KneeR * 0.5f, r * 0.45f, r * 0.5f * big, r * 0.2f, soft, -front * r * 0.1f);
        l.Tube(On(-0.05f) - side * r * 0.35f, On(0.6f) - side * r * 0.35f, r * 0.42f, r * 0.45f, r * 0.2f, soft);
        // Knee cap and the fat below it.
        l.Ball(h.Knee, m.KneeR * 0.92f, 0.05f * m.Fine);
        l.Oval(h.Knee + ahead * m.KneeR * 0.62f + Y * 0.01f, new Vector3(m.KneeR * 0.52f, m.KneeR * 0.62f, m.KneeR * 0.42f), 0.04f * m.Fine);
        // Shin and calves.
        l.Tube(h.Knee, h.Ankle, V(m.KneeR * 0.84f, m.KneeR * 0.84f), V(c * 0.76f, c * 0.76f), V(m.AnkleR * 0.92f, m.AnkleR), outer, 0.05f * m.Fine);
        l.Tube(Low(0.05f) + ahead * m.KneeR * 0.5f, Low(0.92f) + ahead * m.AnkleR * 0.4f, c * 0.34f, c * 0.42f, m.AnkleR * 0.45f, soft * 0.7f);
        l.Tube(Low(0.02f) - ahead * c * 0.35f + outer * c * 0.32f, Low(0.66f) - ahead * m.AnkleR * 0.55f + outer * m.AnkleR * 0.1f, c * 0.36f, c * 0.62f * big, c * 0.26f, soft * 0.8f, -ahead * c * 0.2f);
        l.Tube(Low(0.04f) - ahead * c * 0.35f - outer * c * 0.32f, Low(0.72f) - ahead * m.AnkleR * 0.55f - outer * m.AnkleR * 0.1f, c * 0.36f, c * 0.66f * big, c * 0.26f, soft * 0.8f, -ahead * c * 0.22f);
        if (m.Fat > 0.6f)
        {
            // Rings of fat above the knee and the foot.
            l.Oval(On(0.80f) - side * m.KneeR * 0.3f, new Vector3(m.KneeR * 1.12f, 0.13f, m.KneeR * 1.22f), 0.10f);
            l.Oval(h.Ankle + Y * 0.10f - Z * m.AnkleR * 0.1f, new Vector3(m.AnkleR * 1.18f, 0.10f, m.AnkleR * 1.2f), 0.08f);
        }

        var foot = _clay.Limb("foot" + h.Mark, h.Ankle, 0.2f, 0.5f, 0.07f, 0.02f);
        float w = m.FootR;
        if (m.OnToes)
        {
            // A heel in the air: the long bone of the foot stands almost upright.
            foot.Ball(h.Ankle - Z * m.AnkleR * 0.3f, m.AnkleR * 1.22f, 0.04f * m.Fine);
            foot.Tube(h.Ankle, h.Ball + Y * 0.05f, V(m.AnkleR * 1.0f, m.AnkleR * 1.15f), V(m.AnkleR * 0.9f, m.AnkleR * 0.95f), V(w * 0.8f, w * 0.52f), X, 0.05f * m.Fine);
            foot.Tube(h.Ankle + new Vector3(0, 0.02f, -m.AnkleR * 0.9f), h.Sole + new Vector3(0, 0.03f, -0.045f), m.AnkleR * 0.45f, m.AnkleR * 0.36f, m.AnkleR * 0.5f, 0.03f * m.Fine);
            foot.Oval(h.Sole + new Vector3(0, -0.06f, 0.02f), new(w * 0.72f, 0.07f, 0.10f), 0.05f * m.Fine);
        }
        else
        {
            foot.Tube(h.Ankle, h.Ball + Y * 0.02f, V(m.AnkleR * 0.98f, m.AnkleR * 0.95f), V(w * 0.82f, 0.10f * m.Fine), V(w * 0.95f, 0.072f * m.Fine), X, 0.07f * m.Fine);
            foot.Oval(new(h.Ankle.X, 0.075f * m.Fine, h.Ankle.Z - 0.045f), new(m.AnkleR * 1.02f, 0.10f * m.Fine, m.AnkleR * 1.12f), 0.07f * m.Fine);
            foreach (float e in (float[])[1, -1]) foot.Ball(h.Ankle + new Vector3(e * m.AnkleR * 0.72f, 0.02f, 0.01f), m.AnkleR * 0.42f, 0.04f * m.Fine);
        }
        foot.Oval(h.Ball - Y * 0.01f, new(w * 0.98f, 0.075f * m.Fine, 0.10f * m.Fine), 0.05f * m.Fine);
        for (int i = 0; i < h.Toes.Length; i++) SculptDigit($"toe{i + 1}{h.Mark}", h.Toes[i], 0.045f * m.Fine);
    }

    // ---------------------------------------------------------------- head

    private Vector3 EyeAt(float s) => (_m.Gaunt ? H(s * 0.31f, 0.12f, 0.62f) : H(s * 0.36f, 0.10f, 0.66f)) - EyeLook(s) * EyeR * 0.38f * Sunken;
    /// <summary>What the sliders for the eyes say, kept where a face can still have it. At 0 both are the design itself.</summary>
    private float Sunken => Math.Clamp(_recipe["sockets"], -0.7f, 2);
    private float Anger => Math.Clamp(_recipe["angry"], -1.2f, 1.5f);
    /// <summary>The slant of the lids: at 0.16 the inner corner is a little lower.</summary>
    private float Slant => 0.16f + 0.24f * Anger;
    private float UpperLid => 0.52f - 0.20f * Anger;

    /// <summary>A pit for each eye with two lids in it.</summary>
    private void SculptEye(Limb h, float s, float k)
    {
        Vector3 eye = EyeAt(s), look = EyeLook(s), across = Geo.Unit(Vector3.Cross(Y, look));
        float out_ = 1.6f + 0.8f * MathF.Max(0, Sunken), wide = 1 + 0.12f * MathF.Max(0, Sunken);
        h.Cut(eye - look * EyeR * 0.2f, eye + look * EyeR * out_, new Vector2(EyeR * 1.0f), V(EyeR * 1.12f, EyeR * 0.95f) * wide, V(EyeR * 1.45f, EyeR * 1.15f) * wide, across, 0.09f * k);
        foreach (float v in (float[])[1, -1])
        {
            float lift = v > 0 ? 0.74f - 0.20f * Anger : -0.78f;
            // Its outer end goes up as far as its inner end goes down.
            var tilt = across * EyeR * 1.02f + Y * EyeR * (Slant - 0.16f) * s;
            h.Tube(eye - tilt + look * EyeR * 0.45f, eye + tilt + look * EyeR * 0.45f, new Vector2(EyeR * 0.22f), V(EyeR * 0.34f, EyeR * 0.27f), new Vector2(EyeR * 0.22f), look, EyeR * 0.45f, Y * EyeR * lift + look * EyeR * 0.62f);
        }
    }
    private float EyeR => _m.EyeSize * _m.HeadSize * 1.25f;
    /// <summary>The line between the lips, from corner to corner: f goes from -1 to 1.</summary>
    private Vector3 Lips(float f, float up = 0, float outward = 0)
    {
        if (_m.Gaunt) return OpenLips(f, up, outward);
        float w = _m.SnoutWidth, turn = f * 1.02f;
        return H(MathF.Sin(turn) * (w * 0.98f + outward), -0.46f + up + 0.10f * f * f, 0.38f + MathF.Cos(turn) * (0.52f + _m.Snout + outward));
    }

    private Lump _mouth = null!;

    private void SculptHead()
    {
        var m = _m;
        float k = m.HeadSize, soft = Geo.Lerp(0.09f, 0.04f, m.Cut) * k / 0.27f, wide = m.SnoutWidth, snout = m.Snout;
        var h = _clay.Limb("head", H(0, -0.1f, -0.7f), k * 0.55f, k * 1.5f, 0.13f, 0.02f);
        Vector3 Size(float x, float y, float z) => new Vector3(x, y, z) * k;
        Vector2 R(float a, float b) => V(a * k, b * k);
        h.Oval(H(0, 0.28f, -0.12f), Size(0.70f, 0.62f, 0.86f), 0.05f, _tilt);
        // Upper jaw and its bridge up to the brow.
        h.Tube(H(0, -0.10f, 0.1f), H(0, -0.18f, 0.50f + snout), R(0.62f, 0.44f), R(wide * 1.12f, 0.36f), R(wide * 0.92f, 0.24f), Vector3.Transform(X, _tilt), soft * 1.3f);
        h.Tube(H(0, 0.24f, 0.50f), H(0, 0.02f, 0.72f + snout * 1.0f), R(0.26f, 0.20f), R(0.19f, 0.18f), R(0.22f, 0.16f), X, soft);
        // The front of the muzzle, from the nose down to the lip.
        h.Tube(H(-wide * 0.40f, -0.19f, 0.64f + snout), H(wide * 0.40f, -0.19f, 0.64f + snout), R(0.15f, 0.14f), R(0.17f, 0.15f), R(0.15f, 0.14f), Y, soft, H(0, 0, 0.11f) - _head);
        foreach (float s in (float[])[1, -1])
        {
            // Brow, cheekbone, chewing muscle, lower jaw.
            h.Tube(H(s * 0.05f, 0.30f - 0.07f * Anger, 0.76f + 0.04f * Anger), H(s * 0.66f, 0.26f + 0.05f * Anger, 0.34f), R(0.13f, 0.13f), R(0.20f, 0.18f) * (0.7f + 0.35f * m.Brow + 0.12f * MathF.Max(0, Anger)), R(0.15f, 0.15f), Y, soft * 0.8f, H(s * 0.1f, 0.05f, 0.12f) - _head);
            h.Tube(H(s * 0.68f, -0.02f, 0.08f), H(s * 0.34f, -0.08f, 0.66f + snout * 0.3f), R(0.17f, 0.14f), R(0.17f, 0.15f), R(0.12f, 0.12f), Y, soft * 0.8f, H(s * 0.10f, 0, 0.08f) - _head);
            h.Tube(H(s * 0.62f, 0.05f, 0.0f), H(s * m.JawWidth * 0.86f, -0.64f * m.JawDepth, 0.18f), R(0.2f, 0.16f), R(0.26f, 0.22f), R(0.20f, 0.18f), Z, soft);
            h.Tube(H(s * m.JawWidth * 0.84f, -0.58f * m.JawDepth, 0.06f), H(s * wide * 0.46f, -0.80f * m.JawDepth, 0.66f + snout), R(0.21f, 0.22f), R(0.19f, 0.20f), R(0.17f, 0.18f), Y, soft, H(s * 0.08f, 0, 0.0f) - _head);
            if (m.Fat > 0.6f) h.Oval(H(s * 0.62f, -0.75f * m.JawDepth, 0.10f), Size(0.36f, 0.42f, 0.44f) * m.Fat, 0.05f);
            // Nostrils.
            h.Ball(H(s * 0.17f, 0.0f, 0.80f + snout), 0.13f * k, soft * 0.5f);
        }
        // Chin, floor of the mouth.
        h.Oval(H(0, -0.78f * m.JawDepth, 0.56f + snout), Size(wide * 0.74f, 0.22f, 0.30f), soft);
        h.Oval(H(0, -0.72f * m.JawDepth, 0.25f), Size(m.JawWidth * 0.8f, 0.24f, 0.55f), soft);
        // Lips follow the line of the mouth.
        const int steps = 8;
        for (int i = 0; i < steps; i++)
        {
            float a = -1 + 2f * i / steps, b = a + 2f / steps, fa = 1 - 0.45f * a * a, fb = 1 - 0.45f * b * b;
            h.Tube(Lips(a, 0.125f, -0.03f), Lips(b, 0.125f, -0.03f), 0.105f * k * fa, 0.108f * k * (fa + fb) / 2, 0.105f * k * fb, 0.05f * k);
            h.Tube(Lips(a, -0.125f, -0.05f), Lips(b, -0.125f, -0.05f), 0.115f * k * fa, 0.118f * k * (fa + fb) / 2, 0.115f * k * fb, 0.05f * k);
        }
        // Eyes lie deep, between two lids.
        foreach (float s in (float[])[1, -1])
        {
            SculptEye(h, s, k);
        }
        foreach (float s in (float[])[1, -1]) h.Ball(EyeAt(s), EyeR, 0.004f);
        // The mouth is open a little, or there would be nothing to open later.
        _clay.Carve(_mouth = new(Lips(0, 0, -0.50f - snout * 0.35f), Lips(0, 0, 0.12f), R(wide * 0.74f, 0.085f), R(wide * 0.86f, 0.08f), R(wide * 0.70f, 0.045f), X, 0.03f * k, default, 0.2f * k));
    }

    private Vector3 EyeLook(float s) => Geo.Unit(Vector3.Transform(new Vector3(s * (_m.Gaunt ? 0.22f : 0.42f), 0.02f, 1), _tilt));
}

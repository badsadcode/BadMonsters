using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The coarse box model. The trunk is a tube of 12 sides; each arm grows out of a hole of 2 x 2 quads, the legs share the
/// trunk's lower rim, and the head goes on from the upper one. Point 0 of a ring looks forward, 3 to the left (+X), 6 back.
/// </summary>
internal sealed partial class BruteMaker
{
    private readonly Cage _cage = new();

    private static Vector2 Round(float degrees) => new(MathF.Cos(degrees * MathF.PI / 180), MathF.Sin(degrees * MathF.PI / 180));
    private static readonly Vector2[] Twelve = [.. Enumerable.Range(0, 12).Select(i => Round(i * 30))];

    private Part Skin()
    {
        var c = _cage;
        var m = _m;
        int front = c.Chart("trunk front", 1, true), rear = c.Chart("trunk back", 1, true), face = c.Chart("face", 1.5f, true), skull = c.Chart("back of head", 1), mouth = c.Chart("mouth", 0.8f), chin = c.Chart("lower jaw", 1.35f, true);
        int trunk = c.Zone("trunk"), neckZone = c.Zone("neck"), head = c.Zone("head"), jaw = c.Zone("jaw"), throatZone = m.Gaunt ? c.Zone("throat") : neckZone, collar = m.Gaunt ? c.Zone("collar") : trunk;
        bool Front(int i) => i is >= 9 or < 3;
        Func<Vector3, float> body = _clay["trunk"].Distance, skullClay = _clay["head"].Distance;
        float upper(Vector3 p) => MathF.Min(body(p), skullClay(p));

        // ---------------- trunk, from the crotch to the neck
        Vector3 chest = At(m.Shoulders), axis = new(0, MathF.Cos(m.Lean), MathF.Sin(m.Lean)), ahead = new(0, -MathF.Sin(m.Lean), MathF.Cos(m.Lean));
        Vector3 hips = At(m.Hips), waist = At(m.Waist);
        float reach = 1.4f, u = m.UpperR;
        int[] RingAt(Vector3 middle, float lean, Func<Vector3, float> skin, Func<int, Vector3>? shift = null)
            => c.Ring(middle, new(0, -MathF.Sin(lean), MathF.Cos(lean)), X, Twelve, skin, reach, shift);
        float crotch = m.Hips.X - m.ThighR * 0.95f;
        // The lowest ring is high on the hips and low between the legs.
        var rings = new List<int[]>
        {
            RingAt(hips, 0, body, i => Y * (Geo.Lerp(crotch - hips.Y + 0.06f, 0.10f, MathF.Pow(MathF.Abs(Twelve[i].Y), 1.2f)))),
            RingAt(Vector3.Lerp(hips, waist, 0.55f), m.Lean * 0.1f, body),
            RingAt(waist, m.Lean * 0.3f, body),
        };
        var low = chest - axis * u * 1.15f;
        rings.Add(RingAt(Vector3.Lerp(waist, low, 0.52f), m.Lean * 0.65f, body));
        rings.Add(RingAt(low, m.Lean, body));
        rings.Add(RingAt(chest, m.Lean, body));
        rings.Add(RingAt(chest + axis * u * 0.80f, m.Lean, body));
        var nape = H(0, m.Nape, -0.55f);
        var throat = H(0, -0.85f * m.JawDepth, 0.0f);
        float neckLean = MathF.Atan2(m.Head.Y - m.Shoulders.Y, MathF.Max(m.Head.X - m.Shoulders.X, 0.02f)) * 0.8f;
        rings.Add(RingAt(Vector3.Lerp(chest + axis * u * 0.9f, (nape + throat) / 2, 0.45f), Geo.Lerp(m.Lean, neckLean, 0.6f), upper));
        if (m.Gaunt) rings.Add(RingAt(Vector3.Lerp(chest + axis * u * 0.9f, (nape + throat) / 2, 0.85f), neckLean * 0.7f, upper));
        for (int r = 0; r + 1 < rings.Count; r++)
        {
            bool arm = r is 4 or 5;
            int row = r;
            c.Join(rings[r], rings[r + 1], i => arm && i is 2 or 3 or 8 or 9 && arm ? null : (Front(i) ? front : rear, !m.Gaunt || row < 6 ? trunk : row == 6 ? collar : throatZone));
        }

        // ---------------- head
        float hs = m.HeadSize, sn = m.Snout;
        // In front the rings follow the face, behind they squeeze together above the neck.
        int[] HeadRing(float y, float row)
        {
            var ways = Twelve;
            return c.Ring(H(0, y, 0.22f + sn * 0.3f), Vector3.Transform(Z, _tilt), X, ways, skullClay, hs * (2.2f + sn),
                i => { float b = (1 - ways[i].X) / 2; b = b * b; return Vector3.Transform(Y, _tilt) * ((Geo.Lerp(m.Nape, 0.72f, row / 6f) - y) * b * hs); });
        }
        float jd = m.JawDepth;
        int[] h1 = HeadRing(-0.80f * jd, 1), h2 = HeadRing(m.Gaunt ? MouthY - m.Gape * 0.75f : -0.58f, 2), h3 = HeadRing(m.Gaunt ? MouthY + m.Gape * 0.75f : -0.33f, 3), h4 = HeadRing(-0.16f, 4), eyesLow = HeadRing(0.00f, 4.4f), eyesHigh = HeadRing(0.18f, 4.8f), h5 = HeadRing(0.36f, 5.3f), h6 = HeadRing(0.62f, 6);
        // The corners of the lips lie on the line of the mouth.
        for (int i = 0; i < 5; i++)
        {
            int k = (10 + i) % 12;
            float f = (i - 2) / 2f;
            c.Points[h3[k]] = Clay.Touch(skullClay, Lips(f * 0.96f, 0.15f, -0.25f), Lips(f * 0.96f, 0.15f, 0.2f) - Lips(f * 0.96f, 0.15f, -0.25f), hs);
            c.Points[h2[k]] = Clay.Touch(skullClay, Lips(f * 0.96f, -0.15f, -0.25f), Lips(f * 0.96f, -0.15f, 0.2f) - Lips(f * 0.96f, -0.15f, -0.25f), hs);
        }
        var h0 = new int[12];
        for (int i = 0; i < 12; i++) h0[i] = c.Add(Vector3.Lerp(c.Points[rings[^1][i]], c.Points[h1[i]], 0.55f));
        int HeadChart(int i) => i is >= 8 or < 4 ? face : skull;
        bool Chin(int i) => i is >= 9 or < 3;
        c.Join(rings[^1], h0, i => (Chin(i) ? chin : HeadChart(i), throatZone));
        c.Join(h0, h1, i => (Chin(i) ? chin : HeadChart(i), Chin(i) ? jaw : throatZone));
        c.Join(h1, h2, i => (Chin(i) ? chin : HeadChart(i), Chin(i) ? jaw : head));
        c.Join(h2, h3, i => i is 10 or 11 or 0 or 1 ? null : (HeadChart(i), head));
        c.Join(h3, h4, i => (HeadChart(i), head));
        c.Join(h4, eyesLow, i => (HeadChart(i), head));
        c.Join(eyesLow, eyesHigh, i => i is 1 or 10 ? null : (HeadChart(i), head));
        foreach (int p in (int[])[eyesLow[1], eyesLow[2], eyesHigh[1], eyesHigh[2], eyesLow[10], eyesLow[11], eyesHigh[10], eyesHigh[11]]) c.Points[p] = Eyelid(c.Points[p]);
        c.Join(eyesHigh, h5, i => (HeadChart(i), head));
        c.Join(h5, h6, i => (HeadChart(i), head));
        // Crown: 3 x 3 quads.
        Vector3 Crown(float x, float z) => Clay.Touch(skullClay, H(x * 0.5f, 0.3f, z * 0.5f - 0.1f), Vector3.Transform(Y, _tilt), hs * 1.5f);
        int fl = c.Add(Crown(0.36f, 0.36f)), fr = c.Add(Crown(-0.36f, 0.36f)), bl = c.Add(Crown(0.36f, -0.36f)), br = c.Add(Crown(-0.36f, -0.36f));
        void Top(int a, int b, int d, int e, int chart) => c.Face(a, b, d, e, chart, head);
        // Corners of the square are the points 1.5 steps from the front: 11 and 2 in front, 5 and 8 behind.
        Top(h6[11], h6[0], fl, fr, face); Top(h6[0], h6[1], h6[2], fl, face); Top(h6[2], h6[3], bl, fl, face); Top(fr, fl, bl, br, face);
        Top(h6[10], h6[11], fr, h6[9], face); Top(h6[9], fr, br, h6[8], face);
        Top(h6[3], h6[4], h6[5], bl, skull); Top(bl, h6[5], h6[6], br, skull); Top(br, h6[6], h6[7], h6[8], skull);

        // ---------------- mouth: a pocket that goes in between the lips
        int[] rim = [h3[10], h3[11], h3[0], h3[1], h3[2], h2[2], h2[1], h2[0], h2[11], h2[10]];
        int[] Pocket(float deep, float gap) => [.. Enumerable.Range(0, 10).Select(i =>
        {
            bool top = i < 5;
            float f = (top ? i - 2 : 7 - i) / 2f;
            return c.Add(Vector3.Lerp(Lips(f * 0.92f, top ? gap : -gap), Lips(f * 0.3f, top ? gap : -gap, -0.42f - sn * 0.3f), deep));
        })];
        int[] in1 = Pocket(0.15f, 0.06f), in2 = Pocket(0.55f, 0.07f), in3 = Pocket(0.95f, 0.05f);
        (int, int)? Inside(int i) => (mouth, i is >= 5 and <= 8 ? jaw : head);
        c.Join(rim, in1, Inside);
        c.Join(in1, in2, Inside);
        c.Join(in2, in3, Inside);
        for (int i = 0; i < 4; i++) c.Face(in3[i], in3[i + 1], in3[8 - i], in3[9 - i], mouth, head);

        // ---------------- limbs
        int middle = c.Add(Clay.Settle(body, new(0, crotch - 0.02f, hips.Z)));
        foreach (var h in _halves)
        {
            int L(int i) => h.S > 0 ? i : (12 - i) % 12;
            int[] hole = [rings[6][L(2)], rings[6][L(3)], rings[6][L(4)], rings[5][L(4)], rings[4][L(4)], rings[4][L(3)], rings[4][L(2)], rings[5][L(2)]];
            MakeArm(h, hole);
            MakeLeg(h, [.. Enumerable.Range(0, 7).Select(i => rings[0][L(i)]), middle]);
        }
        c.Tidy();
        return new()
        {
            Name = "body", Slot = Slot.Skin, Skin = _clay.Distance, Cage = c, Finish = m.Gaunt ? MakePale() : MakeHide(), Budget = m.Gaunt ? [4800, 2150, 940, 420] : [5200, 2400, 950, 300], Rounds = 12, Relax = 0.45f, SoftWeights = 7, Care = Care, Pull = Pull, Rim = Eyelid,
        };
    }

    /// <summary>The closest place on the edge of the eyelids, which lies on the eyeball itself.</summary>
    private Vector3 Eyelid(Vector3 p)
    {
        float s = p.X >= 0 ? 1 : -1;
        Vector3 eye = EyeAt(s), look = EyeLook(s), side = Geo.Across(X, look), up = Vector3.Cross(look, side), q = p - eye;
        // Undoes the slant first, so that a point which is on the edge already stays where it is.
        float across = Vector3.Dot(q, side) / EyeR, high = Vector3.Dot(q, up) / EyeR - across * s * Slant;
        float turn = MathF.Atan2(high / (high > 0 ? UpperLid : 0.56f), across / 0.86f), x = MathF.Cos(turn) * 0.86f, y = MathF.Sin(turn) * (turn > 0 ? UpperLid : 0.56f);
        // An angry slant: the inner corner is lower.
        y += x * s * Slant;
        return eye + Geo.Unit(look * MathF.Sqrt(MathF.Max(0.05f, 1 - x * x - y * y)) + side * x + up * y) * EyeR * 1.015f;
    }

    private float Pull(Vector3 p)
    {
        float face = 1 - Geo.Smooth(0.7f, 1.8f, Vector3.Distance(p, H(0, -0.15f, 0.6f + _m.Snout * 0.5f)) / _m.HeadSize), eyes = 0;
        foreach (var h in _halves) eyes = MathF.Max(eyes, 1 - Geo.Smooth(0.9f, 2.6f, Vector3.Distance(p, EyeAt(h.S)) / EyeR));
        return 1 + face * 0.8f + eyes * 2.2f;
    }

    /// <summary>Faces are looked at, joints bend, feet are down in the grass.</summary>
    private float Care(Vector3 p)
    {
        float care = 1 + 2.2f * (1 - Geo.Smooth(0.8f, 1.7f, Vector3.Distance(p, H(0, -0.1f, 0.5f)) / _m.HeadSize));
        foreach (var h in _halves)
        {
            float bend = MathF.Min(MathF.Min(Vector3.Distance(p, h.Elbow) / _m.ElbowR, Vector3.Distance(p, h.Knee) / _m.KneeR), Vector3.Distance(p, h.Shoulder) / _m.UpperR);
            care += 0.8f * (1 - Geo.Smooth(0.9f, 1.8f, bend));
            if (Vector3.Distance(p, h.Palm) < _m.Finger * 1.6f) care += 0.5f;
        }
        foreach (var h in _halves) care += 5 * (1 - Geo.Smooth(1.0f, 1.9f, Vector3.Distance(p, EyeAt(h.S)) / EyeR));
        return p.Y < 0.12f ? care * 0.6f : care;
    }

    private void MakeArm(Half h, int[] hole)
    {
        var c = _cage;
        var m = _m;
        string s = h.Mark;
        int arm = c.Chart("arm " + s), back = c.Chart("back of hand " + s, 1.1f), palm = c.Chart("palm " + s, 0.9f);
        int armZone = c.Zone("arm" + s), handZone = c.Zone("hand" + s);
        // Points of the hole: front above, top, behind above, behind, behind below, below, front below, front.
        Vector2[] around = [.. Enumerable.Range(1, 8).Select(i => Round(i * 45))];
        Vector2[] flat = [new(1, 0.62f), new(0.33f, 0.75f), new(-0.33f, 0.75f), new(-1, 0.62f), new(-1, -0.62f), new(-0.33f, -0.75f), new(0.33f, -0.75f), new(1, -0.62f)];
        Func<Vector3, float> skin = _clay["arm" + s].Distance;
        Vector3 up = Geo.Unit(h.Elbow - h.Shoulder), down = Geo.Unit(h.Wrist - h.Elbow), hand = Geo.Unit(h.Palm - h.Wrist);
        int[] RingAt(Vector3 at, Vector3 way, float square, float from)
        {
            var (front, side) = h.Frame(way);
            return c.Ring(at, front, side, [.. around.Zip(flat, (a, b) => Vector2.Lerp(a, b, square))], skin, from);
        }
        float far = m.UpperR * 2.4f;
        var rings = new List<int[]> { hole };
        foreach (float t in (float[])[0.34f, 0.60f, 0.84f]) rings.Add(RingAt(Vector3.Lerp(h.Shoulder, h.Elbow, t), up, 0, far));
        rings.Add(RingAt(h.Elbow, Geo.Unit(up + down), 0, far));
        foreach (float t in (float[])[0.18f, 0.42f, 0.70f, 0.96f]) rings.Add(RingAt(Vector3.Lerp(h.Elbow, h.Wrist, t), down, t * 0.5f, far));
        for (int r = 0; r + 1 < rings.Count; r++) { c.Join(rings[r], rings[r + 1], _ => (arm, armZone)); c.Cut(rings[r][5], rings[r + 1][5]); }

        int[] root = RingAt(Vector3.Lerp(h.Wrist, h.Palm, 0.30f), hand, 0.8f, m.PalmR * 2), mid = RingAt(Vector3.Lerp(h.Wrist, h.Palm, 0.66f), hand, 1, m.PalmR * 2), knuckles = RingAt(h.Palm - hand * 0.012f, hand, 1, m.PalmR * 2);
        (int, int)? Glove(int i) => (i is <= 2 or 7 ? back : palm, handZone);
        c.Join(rings[^1], root, Glove);
        c.Join(root, mid, i => i == 7 ? null : Glove(i));
        c.Join(mid, knuckles, i => i == 3 && h.Fingers.Length > Fingers ? null : Glove(i));
        int[][] ends = [[0, 1, 6, 7], [1, 2, 5, 6], [2, 3, 4, 5]];
        for (int i = 0; i < Fingers; i++)
        {
            var d = h.Fingers[i];
            var across = h.Frame(hand).Front;
            MakeDigit(d, [.. ends[i].Select(k => knuckles[k])], [new(1, 1), new(-1, 1), new(-1, -1), new(1, -1)], across, $"finger{i + 1}{s}", $"finger{i + 1}{s}", q => q is 0 or 3 ? back : palm, back);
        }
        if (h.Fingers.Length > Fingers) MakeDigit(h.Fingers[3], [mid[3], mid[4], knuckles[4], knuckles[3]], [new(-1, 1), new(-1, -1), new(1, -1), new(1, 1)], h.Frame(hand).Front, "finger4" + s, "finger4" + s, q => q is 0 or 3 ? back : palm, back);
        MakeDigit(h.Thumb, [root[7], root[0], mid[0], mid[7]], [new(-1, -1), new(-1, 1), new(1, 1), new(1, -1)], hand, "thumb" + s, "thumb" + s, q => q is 0 or 1 ? back : palm, back);
    }

    /// <summary>A finger or toe from four points that are there already.</summary>
    /// <param name="ways">Where each of the four lies: across, and up toward the nail.</param>
    private void MakeDigit(Digit d, int[] start, Vector2[] ways, Vector3 across, string clay, string zone, Func<int, int> chart, int tip)
    {
        var c = _cage;
        int z = c.Zone(zone);
        Func<Vector3, float> skin = _clay[clay].Distance;
        Vector3 first = Geo.Unit(d.Joint - d.Root), second = Geo.Unit(d.Tip - d.Joint);
        var last = start;
        foreach (var (at, way) in new[] { (Vector3.Lerp(d.Root, d.Joint, 0.5f), first), (d.Joint, Geo.Unit(first + second)), (Vector3.Lerp(d.Joint, d.Tip, 0.55f), second), (d.Tip + second * d.Radius * 0.35f, second) })
        {
            Vector3 side = Geo.Across(across, way), top = Vector3.Cross(side, way);
            if (Vector3.Dot(top, d.Top) < 0) top = -top;
            var ring = c.Ring(at, side, top, ways, skin, d.Radius * 3);
            c.Join(last, ring, q => (chart(q), z));
            last = ring;
        }
        c.Face(last[0], last[1], last[2], last[3], tip, z);
    }

    private void MakeLeg(Half h, int[] rim)
    {
        var c = _cage;
        var m = _m;
        string s = h.Mark;
        int leg = c.Chart("leg " + s), top = c.Chart("foot " + s), sole = c.Chart("sole " + s, 0.6f);
        int legZone = c.Zone("leg" + s), footZone = c.Zone("foot" + s), toeZone = c.Zone("toes" + s);
        Vector2[] around = [.. Enumerable.Range(0, 8).Select(i => Round(i * 45 - 22.5f))];
        float skin(Vector3 p) => MathF.Min(_clay["leg" + s].Distance(p), _clay["foot" + s].Distance(p));
        Vector3 up = Geo.Unit(h.Knee - h.Hip), down = Geo.Unit(h.Ankle - h.Knee), last = m.OnToes ? Geo.Unit(h.Sole - h.Ankle) : -Y;
        int[] RingAt(Vector3 at, Vector3 way, float from)
        {
            var (front, side) = h.Frame(way);
            return c.Ring(at, front, side, around, skin, from);
        }
        float far = m.ThighR * 1.7f;
        var rings = new List<int[]> { rim };
        foreach (float t in (float[])[0.36f, 0.60f, 0.84f]) rings.Add(RingAt(Vector3.Lerp(h.Hip, h.Knee, t), up, far));
        rings.Add(RingAt(h.Knee, Geo.Unit(up + down), far));
        foreach (float t in m.OnToes ? (float[])[0.2f, 0.5f, 0.82f] : [0.2f, 0.45f, 0.78f]) rings.Add(RingAt(Vector3.Lerp(h.Knee, h.Ankle, t), down, m.CalfR * 2.2f));
        if (m.OnToes) rings.Add(RingAt(h.Ankle, Geo.Unit(down + last), m.AnkleR * 3));
        if (m.OnToes) rings.Add(RingAt(Vector3.Lerp(h.Ankle, h.Sole, 0.55f), last, m.AnkleR * 3));

        // Where the leg becomes the foot, the front half of the ring lies on the instep and the back half around the heel.
        float w = m.FootR, z0 = m.OnToes ? h.Sole.Z + 0.03f : h.Ankle.Z + m.AnkleR * 1.05f;
        float[] line = [-0.33f, 0.33f, 1];
        Vector3 Instep(float across, bool above, float z, float wide) =>
            Clay.Touch(skin, new(h.Ankle.X + h.S * across * wide * 0.72f, 0.06f, z), above ? new Vector3(h.S * across * 0.6f, 1, 0) : new Vector3(h.S * across * 0.25f, -1, 0), 0.5f);
        int[] ankle = new int[8], ground = new int[8];
        for (int i = 0; i < 8; i++)
        {
            bool ahead = i is 7 or 0 or 1 or 2;
            float across = i == 7 ? -1 : i < 3 ? line[i] : 0;
            var way = new Vector3(h.S * around[i].Y, 0, around[i].X);
            var heel = m.OnToes ? h.Sole : h.Ankle;
            ankle[i] = c.Add(ahead ? Instep(across, true, z0, m.OnToes ? w * 0.85f : w * 0.8f) : Clay.Touch(skin, new(heel.X, m.OnToes ? 0.10f : 0.13f, heel.Z), way, 0.6f));
            ground[i] = c.Add(ahead ? Instep(across, false, z0 + 0.01f, w * 0.8f) : Clay.Touch(skin, new(heel.X, 0.03f, heel.Z), way, 0.6f));
        }
        rings.Add(ankle);
        for (int r = 0; r + 1 < rings.Count; r++) { c.Join(rings[r], rings[r + 1], _ => (leg, legZone)); c.Cut(rings[r][7], rings[r + 1][7]); }
        c.Join(ankle, ground, i => i is 7 or 0 or 1 ? null : (top, footZone));
        c.Cut(ankle[4], ground[4]);
        int under = c.Add(new(h.Sole.X, 0, h.Sole.Z));
        c.Face(ground[7], ground[0], ground[1], under, sole, footZone); c.Face(ground[1], ground[2], ground[3], under, sole, footZone);
        c.Face(ground[3], ground[4], ground[5], under, sole, footZone); c.Face(ground[5], ground[6], ground[7], under, sole, footZone);

        int[] box = [ankle[7], ankle[0], ankle[1], ankle[2], ground[2], ground[1], ground[0], ground[7]];
        var ball = Enumerable.Range(0, 8).Select(i => c.Add(Instep(i < 4 ? (i - 1.5f) / 1.5f : (5.5f - i) / 1.5f, i < 4, h.Ball.Z + 0.015f, w * 1.05f))).ToArray();
        bool five = h.Toes.Length > Toes;
        c.Join(box, ball, i => five && i is (3 or 7) ? null : (i is >= 4 and <= 6 ? sole : top, footZone));
        // Toe roots, from the inner side outward: above left to right, then below.
        for (int i = 0; i < Toes; i++)
            MakeDigit(h.Toes[i], [ball[i], ball[i + 1], ball[6 - i], ball[7 - i]], [new(-1, 1), new(1, 1), new(1, -1), new(-1, -1)], X * h.S, $"toe{i + 1}{s}", "toes" + s, q => q is 0 or 3 ? top : sole, top);
        if (!five) return;
        // The big toe grows out of the inner edge of the foot and the little one out of the outer edge.
        MakeDigit(h.Toes[3], [box[7], box[0], ball[0], ball[7]], [new(-1, -1), new(-1, 1), new(1, 1), new(1, -1)], X * h.S, "toe4" + s, "toes" + s, q => q == 3 ? sole : top, top);
        MakeDigit(h.Toes[4], [box[3], box[4], ball[4], ball[3]], [new(1, 1), new(1, -1), new(-1, -1), new(-1, 1)], X * h.S, "toe5" + s, "toes" + s, q => q == 1 ? sole : top, top);
    }
}

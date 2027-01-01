using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>The old ones, in metres of a sculpture about three metres tall.</summary>
internal sealed partial class AlienMaker
{
    /// <summary>The joints of a tentacle that sets out one way and bends more and more to another.</summary>
    private static Vector3[] Curl(Vector3 at, Vector3 way, Vector3 toward, float length, int bones, float first = 0.1f, float more = 0.35f)
    {
        var joints = new Vector3[bones + 1];
        joints[0] = at;
        var d = Geo.Unit(way);
        for (int i = 0; i < bones; i++) { joints[i + 1] = joints[i] + d * length / bones; d = Geo.Unit(d + toward * (first + more * i)); }
        return joints;
    }

    private void Tentacle(string name, string bone, string parent, Vector3[] joints, float thick, float end, int[] hole, Vector3 under, float muscle = 0.5f, float melt = 0.12f, int rows = 1)
    {
        int n = joints.Length;
        Grow(new()
        {
            Name = name, Bones = [.. Enumerable.Range(1, n - 1).Select(i => $"{bone}{i}")], Parent = parent, Joints = joints,
            Sizes = [.. Enumerable.Range(0, n).Select(i => V(Geo.Lerp(thick, end, MathF.Pow(i / (n - 1f), 0.75f))))], Rows = [.. Enumerable.Repeat(rows, n - 1)], End = End.Point, Melt = melt, Muscle = muscle, Suckers = under, Density = 0.9f,
        }, hole);
    }

    // ---------------------------------------------------------------- dreamer

    private void Dreamer()
    {
        float b = _body, t = _thick, l = _long, m = _mouthSize, rise = (l - 1) * 1.0f + (b - 1) * 0.6f;
        Vector3 B(float x, float y, float z) => new(x * b, 1.30f + rise + (y - 1.30f) * b, z * b);
        Vector3 S(float x, float y, float z) => new Vector3(x, y, z) * b;
        Quaternion Tip(float degrees) => Quaternion.CreateFromAxisAngle(X, degrees * MathF.PI / 180);

        var k = _clay.Limb("trunk");
        // A gut that hangs, a barrel of ribs, a hump, and a head that is too large for its neck.
        k.Oval(B(0, 1.12f, -0.04f), S(0.42f, 0.30f, 0.36f), 0.1f);
        k.Oval(B(0, 1.40f, 0.12f), S(0.50f, 0.42f, 0.46f), 0.16f);
        k.Oval(B(0, 1.92f, 0.00f), S(0.58f, 0.46f, 0.44f), 0.20f);
        k.Oval(B(0, 2.20f, -0.16f), S(0.50f, 0.30f, 0.36f), 0.16f);
        k.Tube(B(0, 2.15f, 0.02f), B(0, 2.52f, 0.52f), V(0.36f, 0.32f) * b, V(0.31f, 0.28f) * b, V(0.30f, 0.27f) * b, X, 0.16f);
        k.Oval(B(0, 2.84f, 0.52f), S(0.33f, 0.36f, 0.38f), 0.12f);
        k.Oval(B(0, 2.76f, 0.16f), S(0.29f, 0.29f, 0.42f), 0.16f, Tip(-14));
        k.Oval(B(0, 2.52f, 0.78f), S(0.30f, 0.27f, 0.30f), 0.14f);
        foreach (float s in (float[])[1, -1])
        {
            // Trapezius, breast, flank and the groove along the spine.
            k.Tube(B(s * 0.14f, 2.52f, 0.28f), B(s * 0.52f, 2.18f, -0.06f), 0.13f * b, 0.17f * b, 0.12f * b, 0.09f);
            k.Tube(B(s * 0.10f, 1.86f, 0.36f), B(s * 0.50f, 2.06f, 0.20f), V(0.15f, 0.10f) * b, V(0.22f, 0.13f) * b, V(0.12f) * b, Y, 0.07f);
            k.Tube(B(s * 0.52f, 2.02f, -0.18f), B(s * 0.30f, 1.36f, -0.26f), 0.12f * b, 0.18f * b, 0.08f * b, 0.09f, X * s * 0.08f);
            for (int i = 0; i < 4; i++) k.Tube(B(s * 0.54f, 1.86f - i * 0.12f, -0.12f), B(s * 0.24f, 1.72f - i * 0.12f, 0.36f), 0.045f * b, 0.062f * b, 0.03f * b, 0.03f, X * s * 0.16f * b);
            // Brow, cheek, and the lobes of the mantle.
            k.Tube(B(s * 0.06f, 2.74f, 1.00f), B(s * 0.36f, 2.70f, 0.56f), 0.045f * b, 0.075f * b, 0.05f * b, 0.05f, new Vector3(s * 0.11f, 0.05f, 0.03f) * b);
            k.Tube(B(s * 0.20f, 2.36f, 0.90f), B(s * 0.30f, 2.44f, 0.52f), 0.09f * b, 0.13f * b, 0.08f * b, 0.07f, X * s * 0.05f);
            k.Tube(B(s * 0.10f, 3.00f, 0.72f), B(s * 0.13f, 2.72f, -0.12f), 0.06f * b, 0.13f * b, 0.07f * b, 0.07f, new Vector3(s * 0.07f, 0.07f, 0) * b);
        }
        for (int i = 0; i < 6; i++) k.Ball(B(0, 2.42f - i * 0.20f, -0.44f - 0.10f * MathF.Sin(i * 0.55f) + i * 0.035f), (0.075f - i * 0.005f) * b, 0.06f);

        _bones.Add("Hips", "Root", B(0, 1.12f, 0), B(0, 1.50f, 0.04f));
        _bones.Add("Chest", "Hips", B(0, 1.50f, 0.04f), B(0, 2.18f, 0.02f));
        _bones.Add("Head", "Chest", B(0, 2.38f, 0.26f), B(0, 2.60f, 0.80f));
        int trunk = Zone("trunk", "Hips", "Chest", "Head"), face = Zone("face", "Head");

        // Rings up the back and over the head to the face, 18 points each; 0 runs along the spine, 9 along the belly.
        var c = _cage;
        (float Y, float Z, float Lean)[] spots = [(0.98f, -0.02f, -90), (1.12f, 0, -90), (1.27f, 0.03f, -90), (1.44f, 0.06f, -90), (1.62f, 0.04f, -90), (1.80f, 0, -90), (1.96f, -0.02f, -88), (2.12f, 0, -80), (2.28f, 0.10f, -65), (2.44f, 0.24f, -45), (2.56f, 0.40f, -25), (2.60f, 0.56f, -12), (2.58f, 0.70f, 0), (2.52f, 0.82f, 12), (2.46f, 0.92f, 20), (2.41f, 1.00f, 26)];
        int[][] rows = [.. spots.Select(p => { float a = p.Lean * MathF.PI / 180; return c.Ring(B(0, p.Y, p.Z), new(0, MathF.Cos(a), MathF.Sin(a)), X, Pieces.Around(18), k.Distance, 1.5f * b); })];
        int back = c.Chart("back"), front = c.Chart("front"), headTop = c.Chart("head", 1.3f), headUnder = c.Chart("chin"), under = c.Chart("crotch", 0.7f);
        (int, int)[] holes = [(2, 5), (2, 13), (7, 4), (7, 14), (5, 2), (5, 16), (11, 5), (11, 9), (11, 13), (14, 3), (14, 6), (14, 9), (14, 12), (14, 15)];
        Shell(rows, holes, (r, i) => r >= 9 ? i is < 6 or >= 12 ? headTop : headUnder : i is < 5 or >= 13 ? back : front, trunk);
        Pieces.Lid(c, rows[0], 4, 5, p => Clay.Touch(k.Distance, p with { Y = B(0, 1.2f, 0).Y }, -Y, 1.2f), under, trunk);

        // ---------------- a beak behind the tentacles
        Vector3 way = Geo.Unit(new(0, -0.42f, 0.9f)), up = Geo.Across(Y, way), mouth = Clay.Touch(k.Distance, B(0, 2.52f, 0.78f), way, b);
        float gape = 0.135f * m * b;
        Vector3 Spoke(int i) { var a = Pieces.Round(i * 20f); return up * a.X + X * a.Y; }
        int[] lip = [.. Enumerable.Range(0, 18).Select(i => c.Add(Clay.Touch(k.Distance, mouth - way * 0.3f * b + Spoke(i) * gape * 1.2f, way, b)))];
        c.Join(rows[^1], lip, i => (i is < 6 or >= 12 ? headTop : headUnder, face));
        var throat = new Lump(mouth - way * 0.42f * b, mouth + way * 0.3f, V(gape * 0.8f), V(gape), V(gape * 1.05f), X, 0.04f);
        _clay.Carve(throat);
        Pocket(lip, [0.15f, 0.6f, 1], (i, d) => mouth + Spoke(i) * gape * Geo.Lerp(1, 0.75f, d) - way * Geo.Lerp(0.01f, 0.32f, d) * b, 4, 5, c.Chart("mouth", 0.7f), _ => face, face);
        _inside = p => Geo.Smooth(0.03f, 0.008f, throat.Distance(p)) * Geo.Smooth(0.04f, -0.04f, Vector3.Dot(p - mouth, way));
        _throat = p => _inside(p) * Geo.Smooth(-0.05f, -0.25f * b, Vector3.Dot(p - mouth, way)) * 0.8f;
        for (int i = 0; i < 4; i++)
        {
            float a = i * MathF.PI / 2;
            Vector3 spoke = up * MathF.Cos(a) + X * MathF.Sin(a), foot = mouth + spoke * gape * 1.08f - way * 0.03f;
            Spike($"beak {i + 1}", Slot.Teeth, "Head", foot, foot + (way * 0.12f + spoke * 0.03f) * _spikes, foot + (way * 0.18f - spoke * 0.12f) * _spikes, 0.06f * m * b, 3, 6, [28, 14, 6, 0], Chitin(4), 1);
        }

        // ---------------- the face: five tentacles around the mouth, three longer ones from the cheeks and the chin
        foreach (var (name, row, column, long_, thick) in new[] { ("Beard1", 14, 3, 0.95f, 0.095f), ("Beard2", 14, 6, 1.10f, 0.105f), ("Beard3", 14, 9, 0.95f, 0.095f), ("Beard4", 14, 12, 1.10f, 0.105f), ("Beard5", 14, 15, 0.95f, 0.095f), ("Beard6", 11, 5, 1.45f, 0.135f), ("Beard7", 11, 9, 1.20f, 0.125f), ("Beard8", 11, 13, 1.45f, 0.135f) })
        {
            var hole = Hole(rows, row, column);
            var middle = hole.Aggregate(Vector3.Zero, (sum, h) => sum + c.Points[h]) / 8;
            var off = Outward(middle);
            float side = off.X;
            Vector3 at = middle - off * 0.06f * b, set = Geo.Unit(off * new Vector3(0.55f, 0.5f, 0.6f) + new Vector3(0, -0.45f, row == 14 ? 0.40f : 0.30f));
            var joints = Curl(at, set, new Vector3(-side * 0.35f, -1, -0.12f), long_ * _feelers * b, 4, 0.50f, 0.15f);
            // The tips curl out again.
            joints[4] = joints[3] + Geo.Unit(joints[4] - joints[3] + new Vector3(side * 0.10f, 0.02f, 0.10f)) * Vector3.Distance(joints[3], joints[4]);
            Tentacle(name.ToLowerInvariant(), name + "_", "Head", joints, thick * t * b, 0.026f * t, hole, -Z, 0.3f, 0.08f, 2);
        }

        foreach (float s in (float[])[1, -1])
        {
            string mark = s > 0 ? "L" : "R";
            // ---------------- arms that reach to the knees
            Vector3 shoulder = B(s * 0.48f, 2.10f, 0.02f);
            // Not longer than what keeps the claws off the ground.
            float a = MathF.Min(l, (shoulder.Y - 0.22f) / 1.80f);
            Vector3 elbow = shoulder + new Vector3(s * 0.46f, -0.62f, -0.12f) * a, wrist = elbow + new Vector3(s * 0.02f, -0.50f, 0.42f) * a, palm = wrist + new Vector3(-s * 0.03f, -0.20f, 0.12f) * a;
            Grow(new()
            {
                Name = "arm" + mark, Bones = ["UpperArm" + mark, "LowerArm" + mark, "Hand" + mark], Parent = "Chest", Joints = [shoulder, elbow, wrist, palm], Wide = Z,
                Sizes = [V(0.29f, 0.28f) * t * b, V(0.185f, 0.175f) * t, V(0.135f, 0.125f) * t, V(0.15f, 0.10f) * t], Rows = [3, 4, 1], End = End.Point, Muscle = 1, Melt = 0.17f,
            }, Hole(rows, 7, s > 0 ? 4 : 14));
            var arm = _clay["arm" + mark];
            arm.Ball(shoulder + new Vector3(s * 0.12f, 0.02f, 0), 0.27f * t * b, 0.14f);
            arm.Tube(Vector3.Lerp(elbow, wrist, 0.05f), Vector3.Lerp(elbow, wrist, 0.85f), V(0.13f) * t, V(0.205f, 0.19f) * t, V(0.13f) * t, Z, 0.07f, new Vector3(s * 0.03f, 0, -0.03f));
            Vector3 hand = Geo.Unit(palm - wrist), broad = Geo.Across(Z, hand);
            for (int i = 0; i < 4; i++)
            {
                float f = (i - 1.5f) / 1.5f;
                Vector3 foot = palm + broad * f * 0.115f * t - hand * 0.02f, away = hand + broad * f * 0.28f;
                Spike($"finger {i + 1} {mark}", Slot.Claws, "Hand" + mark, foot, foot + (away * 0.24f + new Vector3(s * 0.05f, 0, 0)) * _spikes, foot + (away * 0.44f + new Vector3(-s * 0.09f, 0, 0.03f)) * _spikes, 0.062f * t, 4, 6, [40, 20, 8, 0], Chitin(5), 1);
            }
            Mark(MarkKind.Fold, elbow, wrist, 0.28f * t, 0.9f); Mark(MarkKind.Fold, wrist, elbow, 0.20f * t, 0.9f); Mark(MarkKind.Vein, shoulder, wrist, 0.34f * t, 0.9f);
            _landmarks["elbow " + mark] = elbow;

            // ---------------- short legs like pillars, folded
            Vector3 hip = B(s * 0.27f, 1.10f, 0.02f), knee = new(hip.X + s * 0.20f, 0.72f * l + (b - 1) * 0.2f, hip.Z + 0.36f * l), hock = new(knee.X, 0.34f * l, knee.Z - 0.44f * l), toe = new(hock.X + s * 0.02f, 0.05f, hock.Z + 0.20f * l);
            Grow(new()
            {
                Name = "leg" + mark, Bones = ["UpperLeg" + mark, "LowerLeg" + mark, "Foot" + mark], Parent = "Hips", Joints = [hip, knee, hock, toe],
                Sizes = [V(0.31f, 0.33f) * t * b, V(0.22f, 0.225f) * t, V(0.155f, 0.16f) * t, V(0.22f) * t], Rows = [2, 3, 1], End = End.Foot, Foot = V(0.24f, 0.30f) * t, Muscle = 0.9f, Melt = 0.15f,
            }, Hole(rows, 2, s > 0 ? 5 : 13));
            for (int i = 0; i < 3; i++)
            {
                Vector3 C(float z, float y) => toe with { Y = 0 } + Turned(new(0, y, z), (i - 1) * 30 + s * 8);
                Spike($"toe claw {i + 1} {mark}", Slot.Claws, "Foot" + mark, C(0.20f * t, 0.10f), C(0.34f * t, 0.15f), C(0.28f * t + 0.20f * _spikes, 0.012f), 0.075f * t, 3, 6, [28, 14, 6, 0], Chitin(4), 1);
            }
            Mark(MarkKind.Fold, knee, hock, 0.30f * t, 0.9f); Mark(MarkKind.Fold, hock, knee, 0.24f * t, 0.9f);

            // ---------------- wings that never grew
            Vector3 root = B(s * 0.24f, 1.92f, -0.30f);
            Vector3[] wing = [root, root + new Vector3(s * 0.34f, 0.60f, -0.34f) * l, root + new Vector3(s * 0.90f, 0.56f, -0.52f) * l, root + new Vector3(s * 1.22f, -0.02f, -0.50f) * l];
            Grow(new()
            {
                Name = "wing" + mark, Bones = ["Wing1" + mark, "Wing2" + mark, "Wing3" + mark], Parent = "Chest", Joints = wing, Wide = new Vector3(s * 0.7f, -0.7f, 0),
                Sizes = [V(0.16f, 0.12f) * b, V(0.34f, 0.060f) * b, V(0.40f, 0.036f) * b, V(0.06f, 0.020f) * b], Rows = [2, 2, 2], End = End.Point, Melt = 0.12f,
            }, Hole(rows, 5, s > 0 ? 2 : 16));
            var skin = _clay["wing" + mark];
            // Its fingers, with thin skin that hangs between them.
            for (int i = 0; i < 3; i++)
            {
                Vector3 from = Vector3.Lerp(wing[1], wing[2], i * 0.42f), to = Vector3.Lerp(root + new Vector3(s * 0.28f, -0.34f, -0.30f) * l, wing[3], i * 0.42f);
                skin.Tube(from, to, V(0.050f) * b, V(0.038f) * b, V(0.016f) * b, X, 0.03f, new Vector3(0, 0, -0.05f));
                Vector3 edge = Geo.Unit(new(s * 0.7f, -0.7f, 0)) * (i == 1 ? -0.32f : -0.30f) * -b, nail = Vector3.Lerp(wing[1], wing[2], 0.1f + i * 0.42f) + edge, down = Geo.Unit(new(-s * (0.25f - i * 0.22f), -1, -0.05f)) * _spikes * b;
                Spike($"wing bone {i + 1} {mark}", Slot.Chitin, "Wing2" + mark, nail - down * 0.05f, nail + down * 0.12f, nail + down * 0.27f + X * s * 0.04f, 0.040f * b, 3, 5, [20, 10, 6, 0], Chitin(4), 1);
                Mark(MarkKind.Vein, from, to, 0.18f * b, 0.8f);
            }
            Spike("wing claw " + mark, Slot.Claws, "Wing2" + mark, wing[1] - Y * 0.02f, wing[1] + new Vector3(s * 0.02f, 0.14f, 0.04f) * _spikes, wing[1] + new Vector3(s * 0.08f, 0.24f, 0.14f) * _spikes, 0.055f * b, 3, 6, [28, 14, 6, 0], Chitin(4), 1);

            // Three eyes on each side, the first one large.
            Eye("eye 1 " + mark, "Head", B(0, 2.56f, 0.72f), new(s * 0.80f, 0.16f, 0.56f), 0.098f * _eyes * b, 1.2f * b, brow: 0);
            Eye("eye 2 " + mark, "Head", B(0, 2.60f, 0.56f), new(s * 0.95f, 0.16f, 0.30f), 0.050f * _eyes * b, 1.2f * b, brow: 0);
            Eye("eye 3 " + mark, "Head", B(0, 2.68f, 0.72f), new(s * 0.52f, 0.50f, 0.60f), 0.036f * _eyes * b, 1.2f * b, brow: 0);
        }
        for (int i = 0; i < 4; i++) Mark(MarkKind.Fold, B(0, 1.22f + i * 0.12f, 0.5f), B(0, 1.62f + i * 0.1f, 0.5f), 0.42f * b, 0.45f);
        Mark(MarkKind.Vein, B(0, 3.0f, 0.55f), B(0, 2.75f, -0.05f), 0.5f * b, 1);
        Mark(MarkKind.Glimmer, B(0, 3.05f, 0.40f), B(0, 2.80f, 0.0f), 0.34f * b, 0.45f);
        _care = p => 1 + 1.3f * (1 - Geo.Smooth(0.5f, 1.3f, Vector3.Distance(p, mouth) / (0.6f * b)));
        _budget = [4950, 2250, 850, 270];
        (_landmarks["nose"], _landmarks["back"]) = (B(0, 2.8f, 0.9f), B(0, 2.0f, -0.5f));
    }

    // ---------------------------------------------------------------- brood

    private void Brood()
    {
        float b = _body, t = _thick, l = _long, m = _mouthSize;
        Vector3 B(float x, float y, float z) => new Vector3(x, y, z) * b;

        var k = _clay.Limb("trunk");
        k.Oval(B(0, 0.42f, -0.12f), B(1.12f, 0.52f, 1.22f), 0.1f);
        k.Oval(B(0.05f, 1.02f, -0.10f), B(0.86f, 0.60f, 0.88f), 0.22f);
        k.Oval(B(-0.06f, 1.62f, 0.10f), B(0.60f, 0.52f, 0.58f), 0.20f);
        k.Oval(B(0.06f, 2.08f, 0.34f), B(0.40f, 0.36f, 0.40f), 0.18f);
        // Bubbles of flesh. The same for every seed, so that a painting keeps fitting.
        var boil = new Rng(5);
        for (int i = 0; i < 34; i++)
        {
            float y = 0.22f + 1.85f * (i + 0.5f) / 34, a = i * 137.5f + boil.Signed() * 14, r = 0.15f + 0.16f * boil.Value();
            var p = Clay.Touch(k.Distance, B(0, y, 0.28f * Geo.Smooth(1.2f, 2.1f, y)), Turned(Z, a), 2.2f * b);
            k.Ball(p - Turned(Z, a) * r * 0.55f * b, r * b, 0.13f);
        }
        for (int i = 0; i < 5; i++) { float a = 40 + i * 77; k.Tube(B(0, 1.9f, 0.2f) + Turned(Z, a) * 0.3f * b, Turned(new(0, 0.35f, 1.0f), a + 34) * b, 0.10f * b, 0.15f * b, 0.09f * b, 0.09f, Turned(Z, a + 17) * 0.25f * b); }

        _bones.Add("Body", "Root", B(0, 0.45f, -0.08f), B(0, 1.05f, -0.05f));
        _bones.Add("Heap", "Body", B(0, 1.05f, -0.05f), B(0, 1.65f, 0.12f));
        _bones.Add("Top", "Heap", B(0, 1.65f, 0.12f), B(0.05f, 2.3f, 0.36f));
        int trunk = Zone("trunk", "Body", "Heap", "Top");

        var c = _cage;
        float[] heights = [0.10f, 0.26f, 0.44f, 0.64f, 0.84f, 1.03f, 1.22f, 1.41f, 1.60f, 1.79f, 1.98f, 2.16f];
        int[][] rows = [.. heights.Select(h => c.Ring(B(0, h, Geo.Lerp(-0.08f, 0.32f, Geo.Smooth(0.8f, 2.1f, h))), Z, X, Pieces.Around(20), k.Distance, 2.2f * b))];
        int[] sides = [c.Chart("front"), c.Chart("left"), c.Chart("back"), c.Chart("right")];
        int cap = c.Chart("top"), belly = c.Chart("belly", 0.5f);
        (int, int)[] holes = [(2, 3), (2, 7), (2, 13), (2, 17), (6, 0), (5, 5), (5, 10), (5, 15), (9, 7), (9, 4), (9, 16), (9, 12)];
        Shell(rows, holes, (r, i) => r >= 10 ? cap : sides[i is >= 17 or < 3 ? 0 : i < 8 ? 1 : i < 12 ? 2 : 3], trunk);
        Pieces.Lid(c, rows[^1], 4, 6, p => Clay.Touch(k.Distance, p with { Y = B(0, 1.9f, 0).Y }, Y, 1.4f * b), cap, trunk);
        Pieces.Lid(c, rows[0], 4, 6, p => p with { Y = 0.004f }, belly, trunk);

        Vector3 Middle(int row, int column) => Hole(rows, row, column).Aggregate(Vector3.Zero, (sum, h) => sum + c.Points[h]) / 8;
        // ---------------- mouths, none where a mouth belongs
        foreach (var (name, row, column, size, tilt) in new[] { ("Maw1", 6, 0, 0.30f, new Vector3(0.10f, 0.02f, 0)), ("Maw2", 5, 5, 0.20f, new Vector3(0, 0.25f, 0.2f)), ("Maw3", 9, 12, 0.15f, new Vector3(0, 0.35f, 0)) })
        {
            var at = Middle(row, column);
            // Straight away from the middle: the skin itself, with all its lumps, faces anywhere.
            var off = Geo.Unit(Turned(Z, column * 18) + tilt);
            float lip = size * m * b;
            Maw(name.ToLowerInvariant(), name, row == 9 ? "Top" : "Heap", at - off * 0.14f * b, at + off * 0.24f * b, lip, V(lip * 1.35f), Hole(rows, row, column), 2, 0.16f, lip * 1.15f);
        }

        // ---------------- four limbs that it puts out to pull itself along
        foreach (var (mark, column, x, z) in new[] { ("FL", 3, 1f, 1f), ("BL", 7, 1f, -1f), ("FR", 17, -1f, 1f), ("BR", 13, -1f, -1f) })
        {
            var hole = Hole(rows, 2, column);
            var off = Geo.Unit(Middle(2, column) with { Y = 0 });
            float reach = z > 0 ? 1.0f : 0.8f;
            Vector3 root = Middle(2, column) - off * 0.18f * b, elbow = (root + (off * 0.62f + new Vector3(0, 0, z * 0.10f)) * l * reach) with { Y = 0.98f * l }, wrist = new(root.X + (off.X * 0.95f) * l * reach, 0.20f * l, root.Z + (off.Z * 0.95f + 0.16f * z) * l * reach), pad = new(wrist.X + off.X * 0.06f, 0.05f, wrist.Z + off.Z * 0.06f);
            Grow(new()
            {
                Name = "limb" + mark, Bones = ["UpperLimb" + mark, "LowerLimb" + mark, "Pad" + mark], Parent = "Body", Joints = [root, elbow, wrist, pad],
                Sizes = [V(0.29f) * t * b, V(0.215f) * t, V(0.18f) * t, V(0.21f) * t], Rows = [2, 3, 1], End = End.Foot, Foot = V(0.26f) * t, Muscle = 0.6f, Melt = 0.18f,
            }, hole);
            // Toes that are only drops.
            for (int i = 0; i < 4; i++) _clay["limb" + mark].Oval(pad with { Y = 0.06f } + Turned(off, (i - 1.5f) * 34) * 0.27f * t, new(0.095f * t, 0.075f, 0.095f * t), 0.05f);
            Mark(MarkKind.Fold, elbow, wrist, 0.32f * t, 0.8f);
            _landmarks["elbow " + mark] = elbow;
        }

        // ---------------- tentacles
        foreach (var (name, row, column, long_, thick, lean) in new[] { ("ArmA", 9, 4, 2.10f, 0.155f, 0.9f), ("ArmB", 9, 16, 1.90f, 0.150f, 0.7f), ("ArmC", 5, 15, 2.20f, 0.190f, 0.5f), ("ArmD", 5, 10, 2.00f, 0.185f, 0.7f), ("ArmE", 9, 7, 1.60f, 0.135f, 1.3f) })
        {
            var hole = Hole(rows, row, column);
            Vector3 at = Middle(row, column), off = Turned(new(0, 0.3f, 1), column * 18), flat = Turned(Z, column * 18);
            var joints = Curl(at - off * 0.12f * b, off + Y * lean, flat * 0.5f - Y * 0.8f + new Vector3(0, 0, 0.35f), long_ * _feelers * b, 5, 0.05f, 0.25f);
            Tentacle(name.ToLowerInvariant(), name + "_", row == 9 ? "Top" : "Heap", joints, thick * t * b, 0.026f * t, hole, -Y, 0.5f, 0.12f);
        }

        // ---------------- eyes wherever there was room
        int n = 0;
        foreach (var (a, y, r) in new[] { (28f, 1.62f, 0.115f), (-20f, 1.80f, 0.085f), (6f, 2.12f, 0.070f), (-46f, 1.30f, 0.130f), (38f, 0.98f, 0.080f), (-30f, 0.82f, 0.095f), (12f, 0.66f, 0.070f), (-12f, 0.56f, 0.050f), (66f, 1.45f, 0.070f), (-72f, 1.62f, 0.060f), (56f, 0.66f, 0.060f), (118f, 1.40f, 0.095f), (-122f, 1.05f, 0.080f), (160f, 1.62f, 0.075f), (-160f, 1.42f, 0.055f), (152f, 0.72f, 0.090f), (-98f, 1.42f, 0.050f) })
            Eye($"eye {++n}", y > 1.75f ? "Top" : y > 1.1f ? "Heap" : "Body", B(0, y, Geo.Lerp(-0.08f, 0.32f, Geo.Smooth(0.8f, 2.1f, y))), Turned(new(0, 0.12f, 1), a), r * _eyes * b, 2.2f * b);
        Mark(MarkKind.Vein, B(0, 0.4f, 0), B(0, 1.9f, 0.2f), 1.6f * b, 0.8f);
        Mark(MarkKind.Glimmer, B(0.3f, 0.5f, 0.7f), B(-0.5f, 0.6f, -0.6f), 0.8f * b, 0.35f);
        _care = p => 1 + 0.8f * Geo.Smooth(0.2f, 0.9f, p.Z / b);
        _budget = [5000, 2300, 870, 270];
        (_landmarks["nose"], _landmarks["back"]) = (B(0, 0.9f, 1.0f), B(0, 1.0f, -1.0f));
    }

    // ---------------------------------------------------------------- thicket

    private void Thicket()
    {
        float b = _body, t = _thick, l = _long, m = _mouthSize, rise = (l - 1) * 0.95f + (b - 1) * 0.4f;
        Vector3 B(float x, float y, float z) => new(x * b, 1.20f + rise + (y - 1.20f) * 1.40f * b, z * b);
        Vector3 S(float x, float y, float z) => new Vector3(x, y, z) * b;

        var k = _clay.Limb("trunk");
        k.Oval(B(0, 1.12f, 0), S(0.60f, 0.42f, 0.60f), 0.1f);
        k.Tube(B(0, 1.05f, 0), B(0, 2.10f, 0), V(0.50f) * b, V(0.33f) * b, V(0.40f) * b, X, 0.2f);
        k.Oval(B(0, 2.14f, 0), S(0.50f, 0.16f, 0.50f), 0.16f);
        // Cords as thick as roots that wind up around it.
        for (int i = 0; i < 8; i++)
        {
            float a = i * 45 + 14 * MathF.Sin(i * 2.4f), thick = 0.085f + 0.030f * MathF.Sin(i * 1.7f);
            Vector3 low = Turned(new(0, 0.86f, 0.44f), a), mid = Turned(new(0, 1.50f, 0.36f), a + 42), high = Turned(new(0, 2.16f, 0.44f), a + 84);
            k.Tube(B(low.X, low.Y, low.Z), B(mid.X, mid.Y, mid.Z), thick * 1.3f * b, thick * 1.2f * b, thick * b, 0.045f, Turned(Z, a + 21) * 0.05f * b);
            k.Tube(B(mid.X, mid.Y, mid.Z), B(high.X, high.Y, high.Z), thick * b, thick * 1.1f * b, thick * 1.35f * b, 0.045f, Turned(Z, a + 63) * 0.05f * b);
            _grain.Add((B(low.X, low.Y, low.Z), B(mid.X, mid.Y, mid.Z), 0.2f * b)); _grain.Add((B(mid.X, mid.Y, mid.Z), B(high.X, high.Y, high.Z), 0.2f * b));
        }

        _bones.Add("Body", "Root", B(0, 1.05f, 0), B(0, 1.60f, 0));
        _bones.Add("Crown", "Body", B(0, 1.60f, 0), B(0, 2.25f, 0));
        int trunk = Zone("trunk", "Body", "Crown");

        var c = _cage;
        float[] heights = [0.78f, 0.92f, 1.08f, 1.24f, 1.38f, 1.54f, 1.70f, 1.86f, 2.03f, 2.20f];
        int[][] rows = [.. heights.Select(h => c.Ring(B(0, h, 0), Z, X, Pieces.Around(24), k.Distance, 1.6f * b))];
        int[] thirds = [c.Chart("front", 1.1f), c.Chart("left"), c.Chart("right")];
        int crown = c.Chart("crown"), belly = c.Chart("belly", 0.7f);
        (int, int)[] holes = [(2, 3), (2, 9), (2, 15), (2, 21), (5, 0), (5, 8), (5, 16), (8, 2), (8, 6), (8, 10), (8, 14), (8, 18), (8, 22)];
        Shell(rows, holes, (r, i) => thirds[i is >= 20 or < 4 ? 0 : i < 12 ? 1 : 2], trunk);
        Pieces.Lid(c, rows[^1], 6, 6, p => Clay.Touch(k.Distance, p with { Y = B(0, 2.0f, 0).Y }, Y, 1.2f * b), crown, trunk);
        Pieces.Lid(c, rows[0], 6, 6, p => Clay.Touch(k.Distance, p with { Y = B(0, 1.2f, 0).Y }, -Y, 1.2f * b), belly, trunk);

        Vector3 Middle(int row, int column) => Hole(rows, row, column).Aggregate(Vector3.Zero, (sum, h) => sum + c.Points[h]) / 8;
        foreach (var (name, column, size) in new[] { ("Maw1", 0, 0.20f), ("Maw2", 8, 0.145f), ("Maw3", 16, 0.165f) })
        {
            var at = Middle(5, column);
            var off = Geo.Unit(at with { Y = 0 } - new Vector3(0, 0.05f, 0));
            float lip = size * m * b;
            Maw(name.ToLowerInvariant(), name, "Body", at - off * 0.12f * b, at + off * 0.13f * b, lip, V(lip * 1.25f), Hole(rows, 5, column), 2, 0.12f, lip * 1.2f);
        }

        // ---------------- legs like a goat's, if a goat were a tree
        foreach (var (mark, angle, column) in new[] { ("FL", 45f, 3), ("BL", 135f, 9), ("BR", -135f, 15), ("FR", -45f, 21) })
        {
            Vector3 L(float x, float y, float z) => Turned(new(x, y, z), angle);
            Vector3 hip = L(0, B(0, 1.08f, 0).Y, 0.36f * b), knee = L(0, 0.98f * l + (b - 1) * 0.3f, 0.52f * b + 0.42f * l), ankle = L(0, 0.34f * l, 0.52f * b + 0.36f * l), sole = L(0, 0.05f, 0.52f * b + 0.46f * l);
            Grow(new()
            {
                Name = "leg" + mark, Bones = ["UpperLeg" + mark, "LowerLeg" + mark, "Foot" + mark], Parent = "Body", Joints = [hip, knee, ankle, sole], Wide = Turned(X, angle),
                Sizes = [V(0.28f, 0.27f) * t * b, V(0.195f, 0.20f) * t, V(0.125f, 0.13f) * t, V(0.17f) * t], Rows = [2, 3, 1], End = End.Foot, Foot = V(0.19f) * t, Split = true, Muscle = 1, Melt = 0.16f,
            }, Hole(rows, 2, column));
            foreach (int side in (int[])[1, -1])
            {
                // Two halves of a hoof.
                Vector3 H(float x, float y, float z) => sole with { Y = 0 } + L(x, y, z);
                Spike($"hoof {(side > 0 ? 1 : 2)} {mark}", Slot.Claws, "Foot" + mark, H(side * 0.07f * t, 0.16f, 0.02f * t), H(side * 0.10f * t, 0.12f, 0.20f * t), H(side * 0.055f * t, 0.012f, 0.24f * t + 0.10f * _spikes), 0.115f * t, 3, 6, [30, 16, 8, 0], Chitin(6), 1);
            }
            Mark(MarkKind.Fold, knee, ankle, 0.28f * t, 0.7f); Mark(MarkKind.Fold, ankle, knee, 0.20f * t, 0.8f);
            _landmarks["knee " + mark] = knee;
        }

        // ---------------- branches
        int which = 0;
        foreach (var (column, long_, lean, out_) in new[] { (2, 2.30f, 1.5f, 0.6f), (6, 2.60f, 0.8f, 0.9f), (10, 2.00f, 2.2f, 0.4f), (14, 2.45f, 1.0f, 0.8f), (18, 2.10f, 1.8f, 0.5f), (22, 2.65f, 0.9f, 0.9f) })
        {
            string name = $"Branch{(char)('A' + which)}";
            var hole = Hole(rows, 8, column);
            Vector3 at = Middle(8, column), flat = Geo.Unit(at with { Y = 0 }), turn = Turned(flat, which % 2 == 0 ? 75 : -75);
            var joints = Curl(at - flat * 0.10f * b, flat * out_ + Y * lean, flat * 0.7f + turn * 0.6f - Y * 0.45f, long_ * _feelers * b, 5, 0.04f, 0.30f);
            joints[5] = joints[4] + Geo.Unit(joints[5] - joints[4] + Y * 0.8f) * Vector3.Distance(joints[4], joints[5]);
            Tentacle(name.ToLowerInvariant(), name + "_", "Crown", joints, 0.165f * t * b, 0.024f * t, hole, -Y, 0.9f, 0.13f);
            // Thorns, thinner toward the tip.
            for (int i = 1; i < 4; i++)
            {
                Vector3 p = Vector3.Lerp(joints[i], joints[i + 1], 0.35f), grow = Geo.Unit(joints[i + 1] - joints[i]), off = Geo.Across(Y + flat * 0.3f, grow);
                float r = Geo.Lerp(0.165f, 0.024f, MathF.Pow((i + 0.35f) / 5, 0.75f)) * t, big = _spikes * (1 - i * 0.2f);
                Spike($"thorn {name[^1]}{i}", Slot.Chitin, $"{name}_{i + 1}", p + off * r * 0.6f, p + off * (r + 0.09f * big), p + off * (r + 0.15f * big) + grow * 0.13f * big, 0.045f * t, 2, 5, [14, 8, 0, 0], Chitin(3), 1);
            }
            which++;
        }

        // Small eyes in the cracks, more of them the longer one looks.
        int n = 0;
        foreach (var (a, y, r) in new[] { (26f, 1.72f, 0.040f), (-28f, 1.62f, 0.052f), (34f, 1.40f, 0.034f), (-24f, 1.30f, 0.030f), (10f, 1.95f, 0.034f), (76f, 1.55f, 0.044f), (-80f, 1.70f, 0.036f), (158f, 1.62f, 0.048f), (-164f, 1.50f, 0.034f) })
            Eye($"eye {++n}", y > 1.6f ? "Crown" : "Body", B(0, y, 0), Turned(new(0, 0.05f, 1), a), r * _eyes * b, 1.5f * b);
        Mark(MarkKind.Vein, B(0, 1.0f, 0), B(0, 2.1f, 0), 0.9f * b, 0.6f);
        Mark(MarkKind.Glimmer, B(0, 0.85f, 0), B(0, 1.15f, 0), 0.62f * b, 0.5f);
        _budget = [5000, 2300, 870, 270];
        (_landmarks["nose"], _landmarks["back"]) = (B(0, 1.9f, 0.45f), B(0, 1.8f, -0.45f));
    }
}

using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>The three of them, in metres of a sculpture about three metres tall.</summary>
internal sealed partial class AlienMaker
{
    private static Vector3 Turned(Vector3 v, float degrees) => Vector3.Transform(v, Quaternion.CreateFromAxisAngle(Y, degrees * MathF.PI / 180));

    // ---------------------------------------------------------------- tripod

    private void Tripod()
    {
        float b = _body, t = _thick, rise = (_long - 1) * 1.9f + (b - 1) * 0.5f;
        Vector3 B(float x, float y, float z) => new(x * b, 2.25f + rise + (y - 2.25f) * b, z * b);
        Vector3 S(float x, float y, float z) => new Vector3(x, y, z) * b;

        var k = _clay.Limb("trunk");
        k.Oval(B(0, 2.18f, 0), S(0.66f, 0.62f, 0.66f), 0.1f);
        k.Oval(B(0, 2.55f, 0), S(0.90f, 0.40f, 0.90f), 0.16f);
        k.Oval(B(0, 1.72f, 0.02f), S(0.46f, 0.46f, 0.48f), 0.18f);
        // Three heavy ridges run from the crown down to the hips, three buttresses hold the belly.
        foreach (float a in (float[])[60, 180, 300])
        {
            Vector3 T(float x, float y, float z) => Turned(B(x, y, z), a);
            k.Tube(T(0, 2.92f, 0.10f), T(0, 2.52f, 0.92f), V(0.16f, 0.12f) * b, V(0.25f, 0.17f) * b, V(0.30f, 0.20f) * b, Turned(X, a), 0.09f, Y * 0.12f * b);
            k.Tube(T(0, 1.42f, 0.20f), T(0, 2.15f, 0.66f), 0.10f * b, 0.16f * b, 0.24f * b, 0.08f, Turned(Z, a) * 0.05f);
        }
        k.Oval(B(0, 2.93f, 0), S(0.30f, 0.12f, 0.30f), 0.10f);
        // Brow over each pair of eyes, and a hollow under it.
        foreach (float a in (float[])[0, 120, 240])
        {
            Vector3 T(float x, float y, float z) => Turned(B(x, y, z), a);
            k.Tube(T(-0.42f, 2.64f, 0.72f), T(0.42f, 2.64f, 0.72f), V(0.09f, 0.08f) * b, V(0.12f, 0.11f) * b, V(0.09f, 0.08f) * b, Y, 0.06f, Turned(Z, a) * 0.17f * b);
        }

        _bones.Add("Body", "Root", B(0, 1.75f, 0), B(0, 2.45f, 0));
        _bones.Add("Crown", "Body", B(0, 2.45f, 0), B(0, 2.95f, 0));
        int trunk = Zone("trunk", "Body", "Crown");

        // Rings from the belly to the crown, 18 points each; 0 looks forward, 9 back.
        var c = _cage;
        float[] heights = [1.36f, 1.52f, 1.68f, 1.84f, 1.98f, 2.16f, 2.34f, 2.56f, 2.74f, 2.87f];
        int[][] rows = [.. heights.Select(h => c.Ring(B(0, h, 0), Z, X, Pieces.Around(18), k.Distance, 1.6f * b))];
        int[] thirds = [c.Chart("front", 1.2f), c.Chart("left", 1), c.Chart("right", 1)];
        int crown = c.Chart("crown"), belly = c.Chart("belly", 0.8f);
        int Third(int i) => thirds[i is >= 15 or < 3 ? 0 : i < 9 ? 1 : 2];
        (int, int)[] holes = [(2, 0), (5, 3), (5, 9), (5, 15), (2, 3), (2, 15)];
        Shell(rows, holes, (r, i) => r >= 7 ? crown : Third(i), trunk);
        Pieces.Lid(c, rows[^1], 4, 5, p => Clay.Touch(k.Distance, p with { Y = B(0, 2.5f, 0).Y }, Y, 1.2f), crown, trunk);
        Pieces.Lid(c, rows[0], 4, 5, p => Clay.Touch(k.Distance, p with { Y = B(0, 1.8f, 0).Y }, -Y, 1.2f), belly, trunk);

        // ---------------- snout: a tube with a round mouth
        float m = _mouthSize;
        Vector3 root = B(0, 1.68f, 0.34f), lips = B(0, 1.50f, 0.98f) + new Vector3(0, 0, (m - 1) * 0.2f), way = Geo.Unit(lips - root), up = Geo.Across(Y, way);
        float lip = 0.23f * m * b;
        Grow(new()
        {
            Name = "snout", Bones = ["Snout"], Parent = "Body", Joints = [root, lips], Sizes = [V(0.33f * b), V(lip * 1.42f)], Rows = [3], End = End.Open, Melt = 0.16f, Density = 1.3f,
        }, Hole(rows, 2, 0));
        // Thick lips, and the throat carved out behind them.
        for (int i = 0; i < 9; i++)
        {
            float a = i * MathF.Tau / 9, z = (i + 1) * MathF.Tau / 9;
            Vector3 L(float q) => lips - way * 0.02f + (X * MathF.Sin(q) + up * MathF.Cos(q)) * lip * 1.12f;
            _clay["snout"].Tube(L(a), L(z), lip * 0.36f, lip * 0.44f, lip * 0.36f, 0.04f);
        }
        var throat = new Lump(lips - way * 0.55f * b, lips + way * 0.4f, V(lip * 0.7f), V(lip * 0.84f), V(lip * 0.95f), X, 0.05f);
        _clay.Carve(throat);
        int inside = c.Chart("mouth", 0.8f), throatZone = Zone("throat", "Snout");
        var open = _open;
        Vector3[] rim = [.. open.Select(i => c.Points[i])];
        foreach (var (i, p) in open.Zip(rim)) { var off = p - lips; off = Geo.Across(off, way); c.Points[i] = lips + way * lip * 0.30f + off * lip * 1.15f; }
        Vector3[] spokes = [.. rim.Select(p => Geo.Across(p - lips, way))];
        Pocket(open, [0.1f, 0.5f, 1], (i, d) => lips + way * (lip * 0.1f - d * 0.42f * b) + spokes[i] * lip * Geo.Lerp(0.86f, 0.66f, d), 2, 2, inside, _ => throatZone, throatZone);
        _inside = p => Geo.Smooth(0.03f, 0.008f, throat.Distance(p)) * Geo.Smooth(lip * 0.35f, -lip * 0.25f, Vector3.Dot(p - lips, way));
        _throat = p => _inside(p) * Geo.Smooth(-0.05f, -0.30f * b, Vector3.Dot(p - lips, way));
        // Teeth all around that point inward, and three hooks outside that pull things in.
        for (int i = 0; i < 9; i++)
        {
            float a = (i + 0.5f) * MathF.Tau / 9;
            var spoke = X * MathF.Sin(a) + up * MathF.Cos(a);
            Spike($"tooth {i + 1}", Slot.Teeth, "Snout", lips + spoke * lip * 0.96f - way * 0.02f, lips + spoke * lip * 0.75f + way * 0.05f, lips + spoke * lip * (0.75f - 0.42f * _spikes) - way * 0.01f, 0.034f * m, 2, 4, [8, 4, 0, 0], Tooth(), 1.4f);
        }
        for (int i = 0; i < 3; i++)
        {
            float a = i * MathF.Tau / 3 + MathF.PI;
            Vector3 spoke = X * MathF.Sin(a) + up * MathF.Cos(a), hinge = lips + spoke * lip * 1.45f - way * 0.10f;
            string bone = "Hook" + "ABC"[i];
            Vector3 bow = hinge + spoke * 0.20f * _spikes + way * 0.24f * _spikes, tip = lips + spoke * lip * 0.85f + way * 0.50f * _spikes;
            _bones.Add(bone, "Snout", hinge, tip);
            Spike($"hook {i + 1}", Slot.Chitin, bone, hinge - way * 0.04f, bow, tip, 0.075f * m, 4, 6, [44, 22, 10, 0], Chitin(6), 1.2f);
        }

        // ---------------- legs
        foreach (var (mark, angle, column) in new[] { ("L", 60f, 3), ("R", -60f, 15), ("B", 180f, 9) })
        {
            Vector3 L(float x, float y, float z) => Turned(new(x, y, z), angle);
            float l = _long, hipY = B(0, 2.16f, 0).Y, kneeY = 2.56f * l + (b - 1) * 0.3f;
            Vector3 hip = L(0, hipY, 0.50f * b), knee = L(0, kneeY + 0.22f, 0.72f * b + 0.70f * l), ankle = L(0, 0.55f * l, 0.72f * b + 1.02f * l), sole = L(0, 0.05f, 0.72f * b + 1.06f * l);
            Grow(new()
            {
                Name = "leg" + mark, Bones = ["UpperLeg" + mark, "LowerLeg" + mark, "Foot" + mark], Parent = "Body", Joints = [hip, knee, ankle, sole], Wide = Turned(X, angle),
                Sizes = [V(0.33f, 0.36f) * t * b, V(0.25f, 0.26f) * t, V(0.145f, 0.155f) * t, V(0.23f) * t], Rows = [3, 5, 1], End = End.Foot, Foot = V(0.29f) * t, Split = true, Muscle = 0.9f, Melt = 0.18f,
            }, Hole(rows, 5, column));
            var leg = _clay["leg" + mark];
            // The knee is a boss, the shin has a keel.
            leg.Ball(knee + L(0, 0.04f, 0.05f), 0.25f * t, 0.09f);
            leg.Tube(Vector3.Lerp(knee, ankle, 0.15f) + L(0, 0, 0.15f * t), Vector3.Lerp(knee, ankle, 0.9f) + L(0, 0, 0.10f * t), 0.06f * t, 0.10f * t, 0.05f * t, 0.05f);
            Spike("knee spur " + mark, Slot.Chitin, "LowerLeg" + mark, knee + L(0, 0.08f, 0.10f * t), knee + L(0, 0.34f * _spikes, 0.30f * t), knee + L(0, 0.62f * _spikes, 0.26f * t), 0.12f * t, 4, 6, [44, 22, 10, 6], Chitin(9), 1);
            for (int i = -1; i <= 1; i++)
            {
                float turn = i * 48;
                Vector3 C(float z, float y) => sole with { Y = 0 } + Turned(new(0, y, z), angle + turn);
                Spike($"claw {i + 2} {mark}", Slot.Claws, "Foot" + mark, C(0.20f * t, 0.10f), C(0.36f * t, 0.15f), C(0.29f * t + 0.24f * _spikes, 0.012f), 0.085f * t, 3, 6, [28, 14, 6, 0], Chitin(4), 1);
            }
            Mark(MarkKind.Fold, knee - L(0, 0.05f, 0.1f), ankle, 0.34f * t, 0.9f);
            Mark(MarkKind.Fold, ankle, knee, 0.26f * t, 0.9f);
            Mark(MarkKind.Plate, knee + L(0, 0.05f, 0.18f), Vector3.Lerp(knee, ankle, 0.8f) + L(0, 0, 0.16f), 0.20f * t, 1);
            Mark(MarkKind.Glimmer, Vector3.Lerp(hip, knee, 0.4f), Vector3.Lerp(knee, ankle, 0.5f), 0.3f * t, 0.5f);
            for (int i = 0; i < 4; i++) { var at = Vector3.Lerp(knee, ankle, 0.22f + i * 0.17f); foreach (float s in (float[])[1, -1]) { var p = OnSkin(at + Turned(X, angle) * s * 0.3f * t); Mark(MarkKind.Glow, p, p + Vector3.Normalize(ankle - knee) * 0.05f, (0.045f - i * 0.006f) * t); } }
            _landmarks["knee " + mark] = knee + L(0, 0, 0.2f);
        }

        // ---------------- two feelers that hand food to the mouth
        foreach (float s in (float[])[1, -1])
        {
            string mark = s > 0 ? "L" : "R";
            float l = _long;
            Vector3 at = B(s * 0.36f, 1.66f, 0.22f);
            Vector3[] joints = [at, at + new Vector3(s * 0.26f, -0.20f, 0.30f) * l, at + new Vector3(s * 0.34f, -0.56f, 0.52f) * l, at + new Vector3(s * 0.26f, -0.86f, 0.76f) * l, at + new Vector3(s * 0.10f, -0.92f, 1.02f) * l];
            Grow(new()
            {
                Name = "feeler" + mark, Bones = [.. Enumerable.Range(1, 4).Select(i => $"Feeler{i}{mark}")], Parent = "Body", Joints = joints,
                Sizes = [V(0.16f) * t, V(0.105f) * t, V(0.085f) * t, V(0.075f) * t, V(0.055f) * t], Rows = [1, 1, 1, 1], End = End.Point, Melt = 0.12f, Muscle = 0.5f,
            }, Hole(rows, 2, s > 0 ? 3 : 15));
            var tip = joints[^1];
            Spike("feeler claw " + mark, Slot.Claws, "Feeler4" + mark, tip - Z * 0.02f, tip + new Vector3(-s * 0.02f, 0.10f, 0.16f) * _spikes, tip + new Vector3(-s * 0.08f, -0.02f, 0.32f) * _spikes, 0.055f * t, 3, 6, [30, 14, 6, 0], Chitin(4), 1);
            Mark(MarkKind.Fold, joints[1], joints[2], 0.2f, 0.7f); Mark(MarkKind.Fold, joints[2], joints[3], 0.2f, 0.7f);
        }

        // ---------------- eyes all around
        foreach (float a in (float[])[0, 120, 240]) for (int i = 0; i < 2; i++)
        {
            float turn = a + (i == 0 ? 17 : -17), r = 0.15f * _eyes * b;
            Eye($"eye {(int)a / 120 + 1} {"LR"[i]}", "Body", Turned(B(0, 2.38f, 0), 0), Turned(new(0, -0.10f, 1), turn), r, 1.5f * b);
        }
        // Spines on the crown, in threes.
        foreach (float a in (float[])[60, 180, 300]) for (int i = 0; i < 2; i++)
        {
            Vector3 T(float y, float z) => Turned(B(0, y, z), a);
            float big = (i == 0 ? 1 : 0.7f) * _spikes;
            Vector3 foot = T(2.92f - i * 0.10f, 0.34f + i * 0.30f), lean = Turned(new(0, 0.34f, 0.10f), a) * big;
            Spike($"spine {(int)a} {i}", Slot.Chitin, "Crown", foot, foot + lean, foot + lean * 1.7f + Turned(Z, a) * 0.10f * big, 0.085f * b, 3, 6, [30, 16, 8, 4], Chitin(7), 1);
        }
        foreach (float a in (float[])[0, 120, 240])
        {
            // Slits that breathe light, one pair between each two ridges.
            for (int i = -1; i <= 1; i++) { float turn = a + i * 17; Vector3 p = OnSkin(Turned(B(0, 3.0f, 0.36f + 0.06f * MathF.Abs(i)), turn)), q = OnSkin(Turned(B(0, 2.88f, 0.72f - 0.10f * MathF.Abs(i)), turn)); Mark(MarkKind.Glow, p, q, 0.034f * b); }
        }
        Mark(MarkKind.Glimmer, B(0, 1.45f, 0), B(0, 1.85f, 0), 0.62f * b, 0.8f);
        Mark(MarkKind.Fold, B(0, 1.72f, 0.42f), lips, 0.40f * b, 0.8f);
        _shell = p => Geo.Smooth(2.44f, 2.62f, (p.Y - rise - 2.25f) / b + 2.25f + Noise.Value(p * 5, _seed + 71) * 0.05f) * Geo.Smooth(1.15f * b, 0.95f * b, new Vector2(p.X, p.Z).Length());
        _growth = p => new(new Vector2(p.X, p.Z).Length() / (0.17f * b), MathF.Atan2(p.X, p.Z) / MathF.Tau * 14);
        _care = p => 1 + 1.5f * (1 - Geo.Smooth(0.5f, 1.2f, Vector3.Distance(p, lips) / (0.5f * b)));
        _budget = [4700, 2150, 800, 260];
        (_landmarks["nose"], _landmarks["back"]) = (lips + up * lip * 1.4f, B(0, 2.5f, -0.9f));
    }

    // ---------------------------------------------------------------- gaper

    private void Gaper()
    {
        float b = _body, t = _thick, l = _long, m = _mouthSize, rise = (l - 1) * 1.25f + (b - 1) * 0.55f;
        Vector3 B(float x, float y, float z) => new(x * b, 1.70f + rise + (y - 1.70f) * b, z * b);
        Vector2 S(float w, float h) => V(w, h) * b;

        var k = _clay.Limb("trunk");
        // Spine: rump, waist, a barrel of ribs, and the two halves of the mouth in front.
        k.Tube(B(0, 1.12f, -1.00f), B(0, 1.42f, -0.35f), S(0.34f, 0.30f), S(0.40f, 0.38f), S(0.44f, 0.46f), X, 0.1f, Y * 0.05f);
        k.Tube(B(0, 1.42f, -0.35f), B(0, 1.72f, 0.35f), S(0.44f, 0.46f), S(0.56f, 0.58f), S(0.66f, 0.64f), X, 0.2f, Y * 0.08f);
        k.Oval(B(0, 2.12f, 0.25f), new Vector3(0.62f, 0.32f, 0.52f) * b, 0.2f);
        k.Tube(B(0, 1.12f, -0.95f), B(0, 0.98f, -1.62f), S(0.28f, 0.26f), S(0.20f, 0.18f), S(0.10f, 0.09f), X, 0.12f);
        k.Tube(B(0, 0.98f, -1.62f), B(0, 1.06f, -2.15f), S(0.10f, 0.09f), S(0.075f, 0.07f), S(0.04f, 0.04f), X, 0.06f);
        float tall = 0.66f * Geo.Lerp(1, m, 0.6f) * b, slit = 0.145f * m * b;
        Vector3 mid = B(0, 1.62f, 0.90f);
        foreach (float s in (float[])[1, -1])
        {
            k.Oval(mid + new Vector3(s * 0.31f * b, 0.02f, 0), new Vector3(0.31f * b, tall * 1.10f, 0.44f * b), 0.10f);
            // The lip, thick and bowed from top to bottom, and the muscle that closes it.
            k.Tube(mid + new Vector3(s * 0.05f * b, tall * 0.98f, 0.22f * b), mid + new Vector3(s * 0.05f * b, -tall * 0.98f, 0.12f * b), V(0.09f) * b, V(0.13f, 0.12f) * b, V(0.09f) * b, X, 0.07f, new Vector3(s * (slit + 0.08f * b), 0, 0.27f * b));
            foreach (float y in (float[])[0.62f, 0.30f, 0.0f, -0.32f, -0.62f])
            {
                float w = MathF.Sqrt(1 - y * y * 0.75f);
                k.Tube(mid + new Vector3(s * 0.56f * w * b, y * tall * 0.75f + 0.08f, -0.55f * b), mid + new Vector3(s * 0.27f * b, y * tall * 1.10f, 0.36f * b), 0.09f * b, 0.135f * b, 0.055f * b, 0.035f, X * s * 0.17f * w * b);
            }
        }

        _bones.Add("Hips", "Root", B(0, 1.12f, -0.95f), B(0, 1.42f, -0.35f));
        _bones.Add("Chest", "Hips", B(0, 1.42f, -0.35f), B(0, 1.75f, 0.55f));
        _bones.Add("Tail1", "Hips", B(0, 1.12f, -1.05f), B(0, 0.98f, -1.62f));
        _bones.Add("Tail2", "Tail1", B(0, 0.98f, -1.62f), B(0, 1.06f, -2.15f));
        foreach (float s in (float[])[1, -1]) _bones.Add("Jaw" + (s > 0 ? "L" : "R"), "Chest", mid + new Vector3(s * 0.50f * b, 0, -0.30f * b), mid + new Vector3(s * 0.18f * b, 0, 0.50f * b));
        int trunk = Zone("trunk", "Hips", "Chest"), tail = Zone("tail", "Hips", "Tail1", "Tail2"), jawL = Zone("jawL", "Chest", "JawL"), jawR = Zone("jawR", "Chest", "JawR"), gullet = Zone("gullet", "Chest");

        // Rings from the tip of the tail to the mouth, 12 points each; 0 looks up, 3 to the left, 6 down.
        var c = _cage;
        (float Y, float Z, float Lean)[] spots = [(1.055f, -2.10f, 0.1f), (0.98f, -1.72f, 0), (1.02f, -1.36f, -0.2f), (1.13f, -1.12f, -0.3f), (1.20f, -0.88f, -0.42f), (1.31f, -0.62f, -0.42f), (1.46f, -0.30f, -0.42f), (1.60f, 0.02f, -0.35f), (1.70f, 0.28f, -0.2f), (1.70f, 0.54f, -0.05f), (1.66f, 0.80f, 0)];
        int[][] rows = [.. spots.Select(p => c.Ring(B(0, p.Y, p.Z), new(0, MathF.Cos(p.Lean), MathF.Sin(p.Lean)), X, Pieces.Around(12), k.Distance, 1.5f * b))];
        int back = c.Chart("back"), under = c.Chart("belly", 0.8f), tailChart = c.Chart("tail", 0.8f), faceL = c.Chart("mouth left", 1.3f, true), faceR = c.Chart("mouth right", 1.3f, true), inside = c.Chart("throat", 0.8f);
        (int, int)[] holes = [(8, 3), (8, 9), (4, 4), (4, 8)];
        Shell(rows, holes, (r, i) => r < 2 ? tailChart : i is < 3 or >= 9 ? back : under, trunk);
        for (int q = 0; q < c.Quads.Count; q++) if (c.Quads[q].Chart == tailChart) c.Quads[q] = c.Quads[q] with { Zone = tail };
        c.Cut(rows[0][6], rows[1][6]); c.Cut(rows[1][6], rows[2][6]);
        Pieces.Close(c, [.. Enumerable.Range(0, 12).Select(i => rows[0][(i + 6) % 12])], tailChart, tail);

        // The front of the two halves, a ring half way, and the edge of the lips.
        Vector3 Edge(int i, float wide, float high) { var a = Pieces.Round(i * 30); return mid + new Vector3(a.Y * wide, a.X * high, 0); }
        Vector3 Front(Vector3 p) => Clay.Touch(k.Distance, p, Z, 1.6f * b);
        int[] half = [.. Enumerable.Range(0, 12).Select(i => c.Add(Front(Edge(i, 0.42f * b, tall * 0.98f))))];
        int[] rim = [.. Enumerable.Range(0, 12).Select(i => c.Add(Front(Edge(i, slit + 0.05f * b, tall * 0.86f)) - Z * 0.02f))];
        (int, int)? Face(int i) => i < 6 ? (faceL, jawL) : (faceR, jawR);
        c.Join(rows[^1], half, Face);
        c.Join(half, rim, Face);
        var gap = new Lump(mid + new Vector3(0, -tall * 0.80f, 0.18f * b), mid + new Vector3(0, tall * 0.80f, 0.18f * b), V(slit * 0.45f, 0.40f * b), V(slit * 1.25f, 0.62f * b), V(slit * 0.45f, 0.40f * b), X, 0.05f, default, 0.05f);
        _clay.Carve(gap);
        Pocket(rim, [0.12f, 0.45f, 1], (i, d) => Edge(i, slit * Geo.Lerp(1.0f, 0.8f, d), tall * Geo.Lerp(0.80f, 0.55f, d)) + Z * Geo.Lerp(0.40f, -0.36f, d) * b, 2, 4, inside, i => i < 6 ? jawL : jawR, gullet);
        float lipsZ = mid.Z + 0.42f * b;
        _inside = p => Geo.Smooth(0.03f, 0.008f, gap.Distance(p)) * Geo.Smooth(lipsZ + 0.10f * b, lipsZ - 0.08f * b, p.Z);
        _throat = p => _inside(p) * Geo.Smooth(lipsZ - 0.12f * b, lipsZ - 0.45f * b, p.Z);

        // Teeth of both halves reach between each other.
        var teeth = Rng.For(_recipe.Seed, "teeth");
        foreach (float s in (float[])[1, -1]) for (int i = 0; i < 7; i++)
        {
            float f = -0.84f + (i + (s > 0 ? 0.25f : 0.75f)) * 0.24f, w = MathF.Sqrt(MathF.Max(0.02f, 1 - f * f)), big = _spikes * (0.55f + 0.6f * w) * (0.85f + 0.3f * teeth.Value());
            var foot = Front(mid + new Vector3(s * (slit * w + 0.055f * b), f * tall * 0.86f, 0)) - Z * 0.075f * b;
            Spike($"tooth {i + 1} {(s > 0 ? "L" : "R")}", Slot.Teeth, "Jaw" + (s > 0 ? "L" : "R"), foot, foot + new Vector3(-s * 0.10f, 0.01f, 0.11f) * big, foot + new Vector3(-s * 0.30f, -0.02f, 0.13f) * big, 0.048f * (0.6f + 0.4f * big), 3, 5, [20, 10, 4, 0], Tooth(), 1.3f);
        }

        // ---------------- arms and legs
        foreach (float s in (float[])[1, -1])
        {
            string mark = s > 0 ? "L" : "R";
            Vector3 shoulder = B(s * 0.50f, 1.80f, 0.26f), elbow = new(shoulder.X + s * 0.46f * l, 0.30f + 0.92f * l + (rise - 1.25f * (l - 1)) * 0.5f, shoulder.Z - 0.10f), wrist = new(elbow.X + s * 0.02f, 0.36f * l, elbow.Z + 0.46f * l), fist = new(wrist.X - s * 0.02f, 0.05f, wrist.Z + 0.14f);
            Grow(new()
            {
                Name = "arm" + mark, Bones = ["UpperArm" + mark, "LowerArm" + mark, "Hand" + mark], Parent = "Chest", Joints = [shoulder, elbow, wrist, fist], Wide = Z,
                Sizes = [V(0.33f, 0.31f) * t * b, V(0.215f, 0.205f) * t, V(0.20f, 0.19f) * t, V(0.23f) * t], Rows = [3, 4, 1], End = End.Foot, Foot = V(0.26f, 0.28f) * t, Muscle = 1, Melt = 0.17f,
            }, Hole(rows, 8, s > 0 ? 3 : 9));
            var arm = _clay["arm" + mark];
            // Forearms thicker than the upper arms, with a guard of shell outside.
            arm.Tube(Vector3.Lerp(elbow, wrist, 0.05f) + X * s * 0.05f, Vector3.Lerp(elbow, wrist, 0.9f) + X * s * 0.04f, V(0.15f) * t, V(0.27f, 0.25f) * t, V(0.17f) * t, Z, 0.07f, new Vector3(s * 0.04f, 0, -0.04f));
            arm.Ball(elbow + new Vector3(s * 0.04f, 0.02f, -0.12f * t), 0.13f * t, 0.07f);
            Vector3 blade = Vector3.Lerp(elbow, wrist, 0.10f) + new Vector3(s * 0.10f, 0.06f, -0.16f) * t;
            Spike("elbow blade " + mark, Slot.Chitin, "LowerArm" + mark, blade, blade + new Vector3(s * 0.08f, 0.16f, -0.22f) * _spikes, blade + new Vector3(s * 0.10f, 0.46f, -0.34f) * _spikes, 0.12f * t, 4, 6, [44, 22, 10, 6], Chitin(8), 1);
            for (int i = 0; i < 3; i++)
            {
                float turn = (i - 1) * 32 + s * 6, len = 0.40f * _spikes * (i == 1 ? 1.1f : 1);
                Vector3 C(float z, float y) => fist with { Y = 0 } + Turned(new(0, y, z), turn);
                Spike($"claw {i + 1} {mark}", Slot.Claws, "Hand" + mark, C(0.16f * t, 0.15f * t), C(0.30f * t + len * 0.45f, 0.24f * t), C(0.20f * t + len, 0.012f), 0.095f * t, 4, 6, [44, 22, 10, 0], Chitin(5), 1);
            }
            Mark(MarkKind.Plate, Vector3.Lerp(elbow, wrist, 0.1f) + X * s * 0.24f * t, Vector3.Lerp(elbow, wrist, 0.8f) + X * s * 0.22f * t, 0.24f * t);
            Mark(MarkKind.Plate, shoulder + new Vector3(s * 0.10f, 0.22f, 0), shoulder + new Vector3(s * 0.30f, 0.02f, -0.02f), 0.28f * t);
            Mark(MarkKind.Fold, elbow, wrist, 0.32f * t, 0.9f); Mark(MarkKind.Fold, wrist, elbow, 0.30f * t, 0.8f);
            Mark(MarkKind.Vein, shoulder, elbow, 0.4f * t, 0.8f);
            _landmarks["elbow " + mark] = elbow - Z * 0.2f;

            Vector3 hip = B(s * 0.24f, 1.10f, -0.86f), knee = new(hip.X + s * 0.24f, 0.72f * l, hip.Z + 0.34f * l), hock = new(knee.X + s * 0.01f, 0.36f * l, knee.Z - 0.44f * l), toe = new(hock.X, 0.05f, hock.Z + 0.12f * l);
            Grow(new()
            {
                Name = "leg" + mark, Bones = ["UpperLeg" + mark, "LowerLeg" + mark, "Foot" + mark], Parent = "Hips", Joints = [hip, knee, hock, toe], Wide = X,
                Sizes = [V(0.25f, 0.28f) * t * b, V(0.155f, 0.165f) * t, V(0.10f, 0.105f) * t, V(0.15f) * t], Rows = [2, 3, 1], End = End.Foot, Foot = V(0.17f, 0.20f) * t, Muscle = 0.9f, Melt = 0.13f,
            }, Hole(rows, 4, s > 0 ? 4 : 8));
            for (int i = 0; i < 2; i++)
            {
                Vector3 C(float z, float y) => toe with { Y = 0 } + Turned(new(0, y, z), (i - 0.5f) * 44 + s * 8);
                Spike($"toe claw {i + 1} {mark}", Slot.Claws, "Foot" + mark, C(0.12f * t, 0.09f), C(0.24f * t, 0.13f), C(0.18f * t + 0.18f * _spikes, 0.012f), 0.062f * t, 3, 6, [28, 14, 6, 0], Chitin(4), 1);
            }
            Mark(MarkKind.Fold, knee, hock, 0.24f * t, 0.9f); Mark(MarkKind.Fold, hock, knee, 0.18f * t, 0.9f);

            // Slits in the flank that light up when it breathes.
            for (int i = 0; i < 4; i++)
            {
                float z = -0.16f - i * 0.17f, y = 1.60f - i * 0.09f;
                Mark(MarkKind.Glow, OnSkin(B(s * 0.7f, y + 0.12f, z - 0.03f), "trunk"), OnSkin(B(s * 0.7f, y - 0.16f, z + 0.04f), "trunk"), (0.036f - i * 0.003f) * b);
            }
            // A row of eyes on each side of the mouth, where a face would never have them.
            foreach (var (n, y, r) in new[] { (1, 0.95f, 0.055f), (2, 0.50f, 0.080f), (3, 0.08f, 0.062f), (4, -0.30f, 0.046f) })
                Eye($"eye {n} {mark}", "Jaw" + mark, mid + new Vector3(s * 0.20f * b, 0.05f, -0.10f * b), new(s * (0.62f - 0.10f * MathF.Abs(y)), y * 0.8f, 0.80f), r * _eyes * b, 1.2f * b);
        }

        // Blades along the back.
        for (int i = 0; i < 6; i++)
        {
            float f = i / 5f, z = Geo.Lerp(0.42f, -1.05f, f), big = _spikes * (0.55f + 0.75f * MathF.Sin(MathF.PI * (0.25f + 0.6f * f)));
            var foot = Clay.Touch(k.Distance, B(0, 1.3f, z), Y, 2 * b);
            Spike($"blade {i + 1}", Slot.Chitin, z > -0.35f ? "Chest" : "Hips", foot - Y * 0.04f, foot + new Vector3(0, 0.20f, -0.05f) * big, foot + new Vector3(0, 0.34f, -0.30f) * big, 0.095f * b, 3, 6, [30, 16, 8, 4], Chitin(6), 1);
        }
        var sting = B(0, 1.06f, -2.13f);
        Spike("tail blade", Slot.Chitin, "Tail2", sting + Z * 0.16f, sting + new Vector3(0, 0.02f, -0.22f) * _spikes, sting + new Vector3(0, 0.22f, -0.46f) * _spikes, 0.085f * b, 3, 6, [30, 14, 6, 0], Chitin(6), 1);

        for (int i = 0; i < 12; i++) { Vector3 p = c.Points[rim[i]], q = c.Points[rim[(i + 1) % 12]]; Mark(MarkKind.Flush, p, q, 0.17f * b, 0.8f); Mark(MarkKind.Tender, p, q, 0.13f * b, 0.8f); }
        Mark(MarkKind.Vein, mid + new Vector3(-0.4f, 0.4f, 0.4f) * b, mid + new Vector3(0.4f, -0.3f, 0.4f) * b, 0.75f * b, 0.7f);
        Mark(MarkKind.Glimmer, B(0, 1.05f, 0.25f), B(0, 0.95f, -0.45f), 0.55f * b, 0.7f);
        _shell = p => Geo.Smooth(0.30f, 0.62f, Outward(p).Y * 0.9f + Noise.Value(p * 4, _seed + 71) * 0.22f) * Geo.Smooth(0.55f * b, 0.30f * b, MathF.Abs(p.X)) * Geo.Smooth(1.0f, 1.25f, p.Y - rise) * Geo.Smooth(mid.Z + 0.1f, mid.Z - 0.2f, p.Z);
        _growth = p => new((mid.Z - p.Z) / (0.20f * b), p.X / (0.36f * b) + 0.5f);
        _care = p => 1 + 1.6f * (1 - Geo.Smooth(0.6f, 1.2f, MathF.Abs(p.X) / (0.45f * b))) * Geo.Smooth(mid.Z, mid.Z + 0.3f * b, p.Z);
        _budget = [4500, 2100, 800, 260];
        (_landmarks["nose"], _landmarks["back"]) = (Front(mid + X * 0.25f * b), B(0, 2.3f, 0.1f));
    }

    // ---------------------------------------------------------------- drifter

    private void Drifter()
    {
        float b = _body, t = _thick, l = _long, m = _mouthSize, rise = (l - 1) * 1.6f + (b - 1) * 0.5f;
        Vector3 B(float x, float y, float z) => new(x * b, 2.20f + rise + (y - 2.20f) * b, z * b);
        Vector3 S(float x, float y, float z) => new Vector3(x, y, z) * b;

        var k = _clay.Limb("trunk");
        // A helmet that hangs over a soft bag.
        k.Oval(B(0, 2.38f, -0.10f), S(0.84f, 0.40f, 1.16f), 0.1f);
        k.Oval(B(0, 2.26f, -0.06f), S(0.98f, 0.15f, 1.24f), 0.14f);
        k.Tube(B(0, 2.74f, 0.55f), B(0, 2.56f, -1.10f), V(0.14f, 0.10f) * b, V(0.22f, 0.16f) * b, V(0.10f, 0.09f) * b, X, 0.10f, Y * 0.10f * b);
        foreach (float s in (float[])[1, -1])
        {
            k.Tube(B(s * 0.30f, 2.66f, 0.55f), B(s * 0.42f, 2.46f, -0.95f), 0.07f * b, 0.12f * b, 0.06f * b, 0.07f, new Vector3(s * 0.16f, 0.06f, 0) * b);
            // Cheeks between the helmet and the bag.
            k.Tube(B(s * 0.12f, 2.02f, 0.62f), B(s * 0.56f, 2.02f, 0.05f), 0.12f * b, 0.17f * b, 0.12f * b, 0.08f, new Vector3(s * 0.12f, 0, 0.12f) * b);
        }
        k.Oval(B(0, 1.90f, -0.02f), S(0.58f, 0.50f, 0.68f), 0.13f);
        k.Oval(B(0, 1.58f, 0.04f), S(0.36f, 0.34f, 0.40f), 0.16f);

        _bones.Add("Body", "Root", B(0, 2.25f, 0), B(0, 2.65f, 0));
        _bones.Add("Bag", "Body", B(0, 2.15f, 0), B(0, 1.45f, 0.02f));
        int trunk = Zone("trunk", "Body", "Bag");

        var c = _cage;
        float[] heights = [1.34f, 1.48f, 1.64f, 1.80f, 1.95f, 2.10f, 2.19f, 2.28f, 2.38f, 2.54f, 2.68f];
        int[][] rows = [.. heights.Select(h => c.Ring(B(0, h, -0.04f), Z, X, Pieces.Around(20), k.Distance, 1.9f * b))];
        int helmet = c.Chart("helmet"), rimChart = c.Chart("under the helmet", 0.8f), front = c.Chart("bag front", 1.1f), rear = c.Chart("bag back", 0.9f), inside = c.Chart("mouth", 0.7f);
        (int, int)[] holes = [(7, 5), (7, 15), (2, 2), (2, 18), (2, 5), (2, 15), (2, 8), (2, 12)];
        Shell(rows, holes, (r, i) => r >= 6 ? helmet : r == 5 ? rimChart : i is >= 15 or < 5 ? front : rear, trunk);
        c.Cut(rows[5][10], rows[6][10]);
        Pieces.Lid(c, rows[^1], 4, 6, p => Clay.Touch(k.Distance, p with { Y = B(0, 2.4f, 0).Y }, Y, 1.4f), helmet, trunk);

        // ---------------- a beak below, hidden among the feelers
        Vector3 beak = Clay.Touch(k.Distance, B(0, 1.6f, 0.04f), -Y, 1.2f);
        float gape = 0.17f * m * b;
        var throat = new Lump(beak + Y * 0.45f * b, beak - Y * 0.3f, V(gape * 0.8f), V(gape), V(gape * 1.05f), X, 0.05f);
        int bag = Zone("bag", "Bag");
        Vector3 Spoke(int i, int n) { var a = Pieces.Round(i * 360f / n); return new(a.Y, 0, a.X); }
        int[] lip = [.. Enumerable.Range(0, 20).Select(i => c.Add(Clay.Touch(k.Distance, beak + Y * 0.3f * b + Spoke(i, 20) * gape * 1.25f, -Y, 1)))];
        c.Join(rows[0], lip, i => (i is >= 15 or < 5 ? front : rear, bag));
        _clay.Carve(throat);
        Pocket(lip, [0.15f, 0.6f, 1], (i, d) => beak + Spoke(i, 20) * gape * Geo.Lerp(1, 0.75f, d) + Y * Geo.Lerp(0.02f, 0.36f, d) * b, 4, 6, inside, _ => bag, bag);
        _inside = p => Geo.Smooth(0.03f, 0.008f, throat.Distance(p)) * Geo.Smooth(beak.Y - 0.02f, beak.Y + 0.06f, p.Y);
        _throat = p => _inside(p) * Geo.Smooth(beak.Y + 0.05f, beak.Y + 0.25f, p.Y);
        for (int i = 0; i < 4; i++)
        {
            Vector3 spoke = Turned(Z, 45 + i * 90), foot = beak + spoke * gape * 1.12f + Y * 0.04f;
            Spike($"beak {i + 1}", Slot.Teeth, "Bag", foot, foot + (spoke * 0.05f - Y * 0.18f) * _spikes, foot + (-spoke * 0.10f - Y * 0.32f) * _spikes, 0.07f * m * b, 3, 6, [28, 14, 6, 0], Chitin(4), 1);
        }

        // ---------------- fins
        foreach (float s in (float[])[1, -1])
        {
            string mark = s > 0 ? "L" : "R";
            Vector3 root = B(s * 0.72f, 2.30f, -0.05f);
            Vector3[] fin = [root, root + new Vector3(s * 0.62f, 0.17f, -0.05f) * l, root + new Vector3(s * 1.24f, 0.26f, -0.25f) * l, root + new Vector3(s * 1.80f, 0.20f, -0.66f) * l];
            Grow(new()
            {
                Name = "fin" + mark, Bones = ["Fin1" + mark, "Fin2" + mark, "Fin3" + mark], Parent = "Body", Joints = fin, Wide = Z,
                Sizes = [V(0.56f, 0.13f) * b, V(0.54f, 0.08f) * b, V(0.36f, 0.052f) * b, V(0.07f, 0.025f) * b], Rows = [2, 2, 2], End = End.Point, Melt = 0.14f,
            }, Hole(rows, 7, s > 0 ? 5 : 15));
            // Rays that stiffen it, like fingers in a glove.
            for (int i = 0; i < 4; i++)
            {
                float z = 0.36f - i * 0.23f;
                _clay["fin" + mark].Tube(fin[0] + new Vector3(0, 0.03f, z * 0.95f) * b, Vector3.Lerp(fin[2], fin[3], 0.35f + 0.1f * i) + new Vector3(0, 0.01f, z * 0.42f) * b, 0.07f * b, 0.045f * b, 0.018f * b, 0.04f, Y * 0.06f);
                Mark(MarkKind.Glimmer, fin[0] + Z * z * b, Vector3.Lerp(fin[2], fin[3], 0.4f) + Z * z * 0.45f * b, 0.20f * b, 0.55f);
            }
            for (int i = 0; i < 5; i++) { var p = OnSkin(Vector3.Lerp(fin[1], fin[3], i / 5f) + new Vector3(0, 0.1f, Geo.Lerp(0.30f, 0.10f, i / 5f) * b)); Mark(MarkKind.Glow, p, p, (0.040f - i * 0.004f) * b); }
            _landmarks["fin " + mark] = fin[2];

            // ---------------- two strong arms, and two feelers on each side that trail behind
            Vector3 arm = B(s * 0.30f, 1.66f, 0.32f);
            Vector3[] reach = [arm, arm + new Vector3(s * 0.40f, -0.24f, 0.26f) * l, arm + new Vector3(s * 0.58f, -0.50f, 0.66f) * l, arm + new Vector3(s * 0.42f, -0.52f, 1.10f) * l, arm + new Vector3(s * 0.18f, -0.80f, 1.36f) * l];
            Grow(new()
            {
                Name = "arm" + mark, Bones = [.. Enumerable.Range(1, 4).Select(i => $"Arm{i}{mark}")], Parent = "Bag", Joints = reach,
                Sizes = [V(0.18f) * t, V(0.135f) * t, V(0.105f) * t, V(0.115f) * t, V(0.105f) * t], Rows = [2, 2, 2, 1], End = End.Point, Muscle = 0.8f, Melt = 0.12f,
            }, Hole(rows, 2, s > 0 ? 2 : 18));
            for (int i = 0; i < 3; i++)
            {
                Vector3 tip = reach[^1], way = Geo.Unit(reach[^1] - reach[^2]), off = i == 0 ? new(0, 0.07f, 0) : new(i == 1 ? 0.06f : -0.06f, -0.04f, 0);
                string bone = $"Claw{i + 1}{mark}";
                Vector3 foot = tip + off * t - way * 0.02f, end = tip + way * 0.44f * _spikes + off * 0.4f;
                _bones.Add(bone, "Arm4" + mark, foot, end);
                Spike($"arm claw {i + 1} {mark}", Slot.Claws, bone, foot, tip + way * 0.22f * _spikes + off * 3.6f, end, 0.058f * t, 4, 6, [40, 20, 8, 0], Chitin(5), 1);
            }
            for (int i = 1; i < 4; i++) Mark(MarkKind.Fold, reach[i], reach[i + 1], 0.22f * t, 0.6f);
            for (int i = 0; i < 6; i++) { var p = Vector3.Lerp(reach[1], reach[3], i / 6f); p = OnSkin(p + new Vector3(s * 0.2f, 0.02f, 0.1f) * t); Mark(MarkKind.Glow, p, p, 0.028f * t); }
            foreach (int which in (int[])[1, 2])
            {
                Vector3 at = which == 1 ? B(s * 0.36f, 1.66f, 0.0f) : B(s * 0.24f, 1.66f, -0.30f);
                float outward = which == 1 ? 0.42f : 0.18f, behind = which == 1 ? -0.55f : -0.85f, ground = at.Y - (which == 1 ? 0.55f : 0.28f) * l;
                Vector3 P(float o, float y, float z) => at + new Vector3(s * outward * o, -ground * y, behind * z);
                Grow(new()
                {
                    Name = $"feeler{which}{mark}", Bones = [.. Enumerable.Range(1, 5).Select(i => $"Feeler{which}{i}{mark}")], Parent = "Bag", Joints = [at, P(0.8f, 0.20f, 0.35f), P(1.0f, 0.46f, 0.5f), P(0.70f, 0.74f, 0.72f), P(0.75f, 0.98f, 1.10f), P(1.25f, 0.99f, 1.75f)],
                    Sizes = [V(0.13f) * t, V(0.085f) * t, V(0.064f) * t, V(0.048f) * t, V(0.034f) * t, V(0.016f) * t], Rows = [1, 1, 1, 1, 1], End = End.Point, Melt = 0.11f, Density = 0.8f,
                }, Hole(rows, 2, which == 1 ? (s > 0 ? 5 : 15) : s > 0 ? 8 : 12));
            }
        }

        // A row of eyes in the shadow of the helmet.
        for (int i = 0; i < 5; i++)
        {
            float turn = (i - 2) * 21;
            Eye($"eye {i + 1}", "Body", B(0, 2.08f, 0), Turned(new(0, -0.02f, 1), turn), (i == 2 ? 0.090f : i is 1 or 3 ? 0.075f : 0.055f) * _eyes * b, 1.5f * b);
        }
        for (int i = 0; i < 5; i++)
        {
            float z = 0.45f - i * 0.36f, big = _spikes * (1 - MathF.Abs(i - 1.5f) * 0.16f);
            var foot = Clay.Touch(k.Distance, B(0, 2.3f, z), Y, 1.5f * b);
            Spike($"crest {i + 1}", Slot.Chitin, "Body", foot - Y * 0.03f, foot + new Vector3(0, 0.14f, -0.06f) * big, foot + new Vector3(0, 0.22f, -0.30f) * big, 0.075f * b, 3, 6, [28, 14, 8, 4], Chitin(6), 1);
        }
        for (int i = 0; i < 14; i++)
        {
            // Lamps along the brim.
            float a = (i + 0.5f) * 360f / 14;
            if (MathF.Abs(MathF.Sin(a * MathF.PI / 180)) > 0.93f) continue;
            var p = Clay.Touch(k.Distance, B(0, 2.25f, -0.06f), Turned(Z, a), 2 * b);
            Mark(MarkKind.Glow, p - Turned(X, a) * 0.05f * b, p + Turned(X, a) * 0.05f * b, 0.032f * b);
        }
        Mark(MarkKind.Glimmer, B(0, 1.95f, 0), B(0, 1.45f, 0), 0.85f * b);
        _shell = p => Geo.Smooth(2.27f, 2.33f, (p.Y - rise - 2.20f) / b + 2.20f + Noise.Value(p * 6, _seed + 71) * 0.03f) * Geo.Smooth(1.06f * b, 0.86f * b, MathF.Abs(p.X));
        _growth = p => { float x = p.X, z = 1.5f * b - p.Z; return new(MathF.Sqrt(x * x + z * z) / (0.30f * b), MathF.Atan2(x, z) / MathF.PI * 11 + 0.5f); };
        _budget = [4600, 2150, 820, 260];
        (_landmarks["nose"], _landmarks["back"]) = (B(0, 2.1f, 0.75f), B(0, 2.8f, -0.3f));
    }
}

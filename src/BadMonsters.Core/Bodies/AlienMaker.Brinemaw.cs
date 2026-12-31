using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The one from the coast, in metres of a sculpture 1.7 metres tall at its back and six long: all of its front is a mouth, the front
/// legs do the work on land, the tail does it in the water.
/// </summary>
internal sealed partial class AlienMaker
{
    /// <summary>How far the water stands up on it when it floats, in metres of the sculpture above its feet.</summary>
    internal const float Afloat = 0.80f;

    private void Brinemaw()
    {
        float b = _body, t = _thick, l = _long, rise = (l - 1) * 0.72f + (b - 1) * 0.55f;
        Vector3 B(float x, float y, float z) => new(x * b, 1.02f + rise + (y - 1.02f) * b, z * b);
        Vector2 S(float w, float h) => V(w, h) * b;
        float[] sides = [1, -1];

        // ---------------- trunk: one long arch from the tail over the shoulders into the head, without a neck to speak of
        var k = _clay.Limb("trunk");
        k.Tube(B(0, 0.84f, -1.30f), B(0, 0.97f, -0.32f), S(0.29f, 0.32f), S(0.43f, 0.45f), S(0.52f, 0.54f), X, 0.12f, Y * 0.03f * b);
        k.Tube(B(0, 0.98f, -0.40f), B(0, 1.07f, 0.56f), S(0.50f, 0.52f), S(0.57f, 0.60f), S(0.54f, 0.56f), X, 0.16f, Y * 0.05f * b);
        k.Oval(B(0, 1.28f, 0.12f), new Vector3(0.40f, 0.41f, 0.80f) * b, 0.25f);
        k.Tube(B(0, 1.07f, 0.50f), B(0, 1.07f, 1.32f), S(0.54f, 0.56f), S(0.51f, 0.50f), S(0.45f, 0.40f), X, 0.16f);
        k.Tube(B(0, 0.66f, 0.85f), B(0, 0.70f, -0.55f), S(0.30f, 0.20f), S(0.38f, 0.26f), S(0.26f, 0.20f), X, 0.14f);

        // ---------------- head. The size of the mouth is the size of all that is around it
        float big = b * MathF.Pow(_mouthSize, 0.8f) * 1.14f;
        Vector3 origin = B(0, 1.05f, 1.24f), ahead = Geo.Unit(new(0, -0.12f, 0.99f)), up = Geo.Unit(new(0, 0.99f, 0.12f));
        Vector3 H(float x, float y, float z) => origin + (X * x + up * y + ahead * z) * big;
        Vector2 HS(float w, float h) => V(w, h) * big;
        // The mouth is a ring that takes up all of the front and looks a little down. Angle 0 is its top, a quarter its left corner.
        Vector3 ring = H(0, -0.10f, 0.62f), front = Geo.Unit(ahead * 0.95f - up * 0.30f), crown = Geo.Across(up, front);
        // How far its corners run back along the sides of the head: 0 is a round mouth, 1 one that ends under the eyes.
        float corners = MathF.Max(0, (_recipe.Take.EndsWith(Deep.Wide) ? 1 : 0) + 0.6f * _recipe["corners"]), split = MathF.Min(1, corners);
        Vector3 Lips(float turn, float r = 1, float z = 0)
        {
            float sin = MathF.Sin(turn), cos = MathF.Cos(turn), side = MathF.Abs(sin), back = side * side;
            // Seen from above it follows the head, seen from the side it narrows toward the corner.
            float x = sin * (side > 0.001f ? MathF.Pow(side, -0.35f * split) : 1) * (0.40f + 0.06f * split) * r, y = cos * MathF.Pow(MathF.Max(0.001f, MathF.Abs(cos)), 0.35f * split) * (cos > 0 ? 0.34f : 0.46f) * r;
            var out_ = Geo.Unit(front * (1 - 0.9f * split * back) + X * MathF.Sign(sin) * 0.9f * split * back);
            return ring + (X * x + crown * y - ahead * 0.36f * corners * back + out_ * z) * big;
        }
        k.Tube(H(0, -0.05f, -0.10f), H(0, -0.09f, 0.52f), HS(0.45f, 0.44f), HS(0.49f, 0.48f), HS(0.43f, 0.43f), X, 0.12f);
        k.Tube(H(0, 0.20f, -0.10f), H(0, 0.23f, 0.62f), HS(0.40f, 0.21f), HS(0.38f, 0.19f), HS(0.27f, 0.11f), X, 0.08f, up * 0.03f * big);
        k.Tube(H(0, -0.32f, -0.30f), H(0, -0.44f, 0.36f), HS(0.38f, 0.20f), HS(0.38f, 0.17f), HS(0.32f, 0.12f), X, 0.10f);
        k.Oval(H(0, -0.33f, -0.20f), new Vector3(0.38f, 0.20f, 0.45f) * big, 0.12f);
        float[] turns = [.. Enumerable.Range(0, 16).Select(i => i * MathF.Tau / 16)];
        for (int i = 0; i < 16; i++)
        {
            float thick = 0.062f - 0.010f * MathF.Cos(turns[i]);
            k.Tube(Lips(turns[i]), Lips(turns[(i + 1) % 16]), thick * big, thick * big, thick * big, 0.035f * big);
        }
        foreach (float s in sides)
        {
            k.Oval(H(s * 0.40f, -0.14f, 0.08f), new Vector3(0.12f, 0.27f, 0.24f) * big, 0.07f);
            // A heavy brow over the eye, a fold under it, and the nostril.
            k.Tube(H(s * 0.26f, 0.37f, 0.50f), H(s * 0.46f, 0.23f, 0.06f), 0.040f * big, 0.075f * big, 0.050f * big, 0.05f);
            k.Tube(H(s * 0.40f, 0.10f, 0.40f), H(s * 0.49f, 0.06f, 0.05f), 0.030f * big, 0.050f * big, 0.035f * big, 0.05f);
            k.Ball(H(s * 0.13f, 0.32f, 0.63f), 0.055f * big, 0.04f * big);
            Mark(MarkKind.Hole, H(s * 0.14f, 0.36f, 0.68f), H(s * 0.17f, 0.36f, 0.65f), 0.042f * big);
            // Three holes that it breathes water through, and lumps of what has grown around them.
            foreach (var (y, z, size) in new[] { (1.16f, 0.98f, 0.95f), (1.00f, 0.80f, 1.15f), (1.24f, 0.70f, 0.80f) })
            {
                var at = Clay.Touch(k.Distance, B(0, y, z), new(s, 0.05f, 0), 1.2f * b);
                k.Oval(at + new Vector3(-s * 0.01f, -0.09f, -0.07f) * size * b, new Vector3(0.05f, 0.08f, 0.07f) * size * b, 0.05f);
                k.Oval(at + new Vector3(-s * 0.005f, 0.08f, 0.09f) * size * b, new Vector3(0.05f, 0.09f, 0.06f) * size * b, 0.05f);
                k.Oval(at + new Vector3(s * 0.03f, 0, 0) * b, new Vector3(0.09f, 0.095f, 0.050f) * size * b, 0.03f, Quaternion.CreateFromAxisAngle(X, 0.35f), cut: true);
                Mark(MarkKind.Hole, at - Y * 0.03f * size * b, at + Y * 0.03f * size * b, 0.085f * size * b);
                Mark(MarkKind.Plate, at + new Vector3(0, -0.14f, -0.08f) * size * b, at + new Vector3(0, 0.10f, 0.10f) * size * b, 0.20f * size * b, 0.9f);
            }
        }

        _bones.Add("Hips", "Root", B(0, 0.90f, -1.10f), B(0, 0.98f, -0.52f));
        _bones.Add("Spine", "Hips", B(0, 0.98f, -0.52f), B(0, 1.04f, 0.02f));
        _bones.Add("Chest", "Spine", B(0, 1.04f, 0.02f), B(0, 1.07f, 0.66f));
        _bones.Add("Neck", "Chest", B(0, 1.07f, 0.66f), B(0, 1.06f, 1.20f));
        _bones.Add("Head", "Neck", B(0, 1.06f, 1.20f), H(0, 0.20f, 0.72f));
        _bones.Add("Jaw", "Head", H(0, -0.14f, 0.02f), Lips(MathF.PI));
        int rump = Zone("rump", "Hips"), waist = Zone("waist", "Hips", "Spine"), middle = Zone("middle", "Spine", "Chest"), chest = Zone("chest", "Chest", "Neck"), nape = Zone("nape", "Chest", "Neck", "Head"), head = Zone("head", "Head"), jaw = Zone("jaw", "Jaw"), chin = Zone("chin", "Neck", "Head", "Jaw");

        // Rings from the root of the tail to the skull, 12 points each; 0 on the back, 3 to the left, 6 on the belly.
        var c = _cage;
        (float Y, float Z)[] spots = [(0.85f, -1.24f), (0.88f, -1.09f), (0.91f, -0.92f), (0.94f, -0.74f), (0.96f, -0.54f), (0.99f, -0.30f), (1.02f, -0.06f), (1.05f, 0.16f), (1.07f, 0.36f), (1.07f, 0.56f), (1.07f, 0.76f), (1.06f, 0.95f), (1.05f, 1.12f), (1.05f, 1.27f)];
        int[][] rows = [.. spots.Select(p => c.Ring(B(0, p.Y, p.Z), Y, X, Pieces.Around(12), k.Distance, 1.3f * b))];
        int back = c.Chart("back"), belly = c.Chart("belly", 0.8f), ruff = c.Chart("neck", 1.1f), gullet = c.Chart("throat", 0.9f), face = c.Chart("face", 1.6f, true), under = c.Chart("lower jaw", 1.4f, true), inside = c.Chart("mouth", 0.9f);
        bool Up(int i) => i is < 3 or >= 9;
        Shell(rows, [(3, 4), (3, 8), (8, 3), (8, 9)], (r, i) => r < 9 ? Up(i) ? back : belly : r < 12 ? Up(i) ? ruff : gullet : Up(i) ? face : under, 0,
            (r, _) => r < 3 ? rump : r < 6 ? waist : r < 8 ? middle : r < 10 ? chest : nape);

        // ---------------- mouth: the last ring slides forward over the snout and under the jaw until it meets at the lips
        float[] around = [.. Enumerable.Range(0, 12).Select(i => i * MathF.Tau / 12)];
        int[] rim = [.. around.Select(a => c.Add(Clay.Settle(k.Distance, Lips(a, 0.97f, 0.09f), 10)))];
        var last = rows[^1];
        Vector3[] from = [.. last.Select(i => c.Points[i])];
        foreach (float f in (float[])[0.36f, 0.72f, 1])
        {
            int[] next = f == 1 ? rim : [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Vector3.Lerp(from[i], Lips(around[i], 1.16f, 0.02f), f / 0.9f), 12)))];
            float at = f;
            c.Join(last, next, i => Up(i) ? (face, head) : (under, at < 0.5f || i is 3 or 8 ? chin : jaw));
            last = next;
        }
        var gape = new Lump(H(0, -0.10f, -0.12f), ring + front * 0.42f * big, HS(0.23f, 0.21f), HS(0.31f, 0.34f), HS(0.36f, 0.385f), X, 0.03f * big);
        // What opens the cheeks: a wedge across the whole head, thin at the corners.
        var wedge = new Lump(ring - ahead * (0.36f * corners - 0.02f) * big, ring + (front * 0.42f - crown * 0.09f) * big, HS(0.60f, 0.012f), HS(0.60f, 0.33f), HS(0.60f, 0.36f), X, 0.025f * big);
        if (corners > 0.05f) _clay.Carve(wedge);
        var throat = new Lump(H(0, -0.10f, -0.62f), H(0, -0.10f, 0.05f), HS(0.12f, 0.11f), HS(0.19f, 0.17f), HS(0.24f, 0.22f), X, 0.06f * big);
        _clay.Carve(gape);
        _clay.Carve(throat);
        var end_ = H(0, -0.10f, -0.56f);
        Pocket(rim, [0.06f, 0.24f, 0.50f, 0.78f, 1], (i, d) =>
        {
            var p = Vector3.Lerp(Lips(around[i], 0.80f, 0), end_ + (X * MathF.Sin(around[i]) * 0.11f + up * MathF.Cos(around[i]) * 0.10f) * big, d);
            return p + (p - Vector3.Lerp(ring, end_, d)) * 0.25f * MathF.Sin(d * MathF.PI);
        }, 2, 4, inside, i => Up(i) ? head : jaw, head);
        float Cavity(Vector3 p) => MathF.Min(gape.Distance(p), throat.Distance(p));
        // Of the wedge only what lies behind the lips is inside.
        float Cheek(Vector3 p) => corners > 0.05f ? wedge.Distance(p) + 0.2f * big * Geo.Smooth(0.32f, 0.39f, MathF.Abs(p.X) / big) : float.MaxValue;
        _inside = p => Geo.Smooth(0.035f, 0.008f, MathF.Min(Cavity(p), Cheek(p)) / big) * Geo.Smooth(0.13f, 0.07f, Vector3.Dot(p - ring, front) / big);

        // ---------------- teeth: needles all around, that lean inward so that nothing gets out again
        var random = Rng.For(_recipe.Seed, "teeth");
        var Needle = Growing(Vector3.Lerp(Gum, Bone, 0.25f), Bone, 0, 0.28f);
        void Teeth(bool top, int count, float reach, float[] lengths)
        {
            for (int i = 0; i < count; i++)
            {
                float a = Geo.Lerp(-reach, reach, i / (count - 1f)) + random.Range(-0.03f, 0.03f), far = lengths[Math.Min(i, count - 1 - i) % lengths.Length] * _spikes * random.Range(0.88f, 1.12f), turn = top ? a : MathF.PI - a;
                // Out of the gum on the inside of the lip, toward the middle and a little out of the mouth.
                Vector3 foot = Lips(turn, 0.86f, -0.005f), way = Geo.Unit(Lips(turn, 0.3f, 0) - foot);
                var root = foot - way * 0.02f * big;
                if (split > 0)
                {
                    // The lips of a mouth with corners are not where the ring says, so these look for the gum behind the lip and sink into it.
                    var gum = Clay.Settle(_clay.Distance, Lips(turn, top ? 0.84f : 0.80f, top ? -0.03f : -0.11f), 10);
                    foot = Vector3.Lerp(foot, gum, split);
                    root = Vector3.Lerp(root, gum - Geo.Unit(Clay.Slope(_clay.Distance, gum, 0.01f)) * (top ? 0.045f : 0.025f) * big, split);
                }
                // Toward the corners they stand upright, and are only as long as there is room.
                way = Geo.Unit(Vector3.Lerp(way, crown * (top ? -1 : 1), 0.85f * split * MathF.Abs(MathF.Sin(turn))));
                far *= Geo.Lerp(1, MathF.Min(1, 0.25f + 1.1f * MathF.Pow(MathF.Abs(MathF.Cos(turn)), 1.35f)), split);
                Spike($"{(top ? "" : "lower ")}tooth {i + 1}", Slot.Teeth, top ? "Head" : "Jaw", root, foot + (way * 0.55f + front * 0.22f) * far * big, foot + (way + front * 0.14f) * far * big, 0.024f * MathF.Pow(far / 0.15f, 0.6f) * big, 4, 5, [22, 8, 3, 0], Needle, 1.5f);
            }
        }
        Teeth(true, 15, Geo.Lerp(1.62f, 1.28f, split), [0.09f, 0.13f, 0.10f, 0.17f, 0.12f, 0.23f, 0.14f, 0.18f]);
        Teeth(false, 14, Geo.Lerp(1.42f, 1.24f, split), [0.10f, 0.15f, 0.11f, 0.20f, 0.12f, 0.17f, 0.13f]);

        foreach (float s in sides) Eye("eye " + (s > 0 ? "L" : "R"), "Head", H(0, 0.17f, 0.26f), Geo.Unit(X * s * 0.92f + up * 0.10f + ahead * 0.36f), 0.056f * _eyes * big, 0.9f * big, 0.45f);

        // ---------------- tail: higher than wide, because it swims with it
        Vector3 root = B(0, 0.82f, -1.28f);
        (float Y, float Z)[] run = [(0.82f, 0), (0.69f, -0.40f), (0.545f, -0.80f), (0.405f, -1.22f), (0.285f, -1.68f), (0.215f, -2.16f), (0.205f, -2.62f)];
        Vector3[] joints = [.. run.Select((p, i) => root with { Y = Geo.Lerp(root.Y, p.Y, MathF.Min(1, i / 3f)) } + Z * p.Z)];
        Vector2[] girth = [S(0.285f, 0.315f), V(0.245f, 0.290f) * t, V(0.195f, 0.250f) * t, V(0.145f, 0.205f) * t, V(0.100f, 0.160f) * t, V(0.060f, 0.110f) * t, V(0.022f, 0.045f) * t];
        Grow(new() { Name = "tail", Bones = [.. Enumerable.Range(1, 6).Select(i => "Tail" + i)], Parent = "Hips", Joints = joints, Sizes = girth, Rows = [2, 2, 2, 2, 2, 1], End = End.Point, Melt = 0.12f }, rows[0]);
        var tail = _clay["tail"];

        // ---------------- the sail: hooks that lean back and grow into each other at the root
        float fin = MathF.Pow(1.5f, _recipe["fin"]) * (0.7f + 0.3f * _spikes);
        var look = Colours;
        void Hook(string name, string bone, Vector3 foot, Vector3 out_, float high, float wide, int[] budget)
        {
            Vector3 deep = foot - out_ * 0.07f * b, mid = foot + out_ * high * 0.85f + Z * high * 0.12f, tip = foot + out_ * high * 0.95f - Z * high * 1.05f;
            _hard.Add(Pieces.Spike(name, Slot.Horn, bone, deep, mid, tip, wide, 4, 6, budget, new Hooked { Root = deep, Middle = mid, Tip = tip, Wide = wide, Skin = Tint(look.Shell), Dark = Tint(look.Skin.Crease * 1.6f), Horn = Tint(look.ShellTip), Wet = _recipe["wet"], Seed = _seed + (uint)(name.Length * 7 + name[^1]) }, 0.9f, Z, 0.17f));
        }
        float[] heights = [0.17f, 0.32f, 0.46f, 0.54f, 0.53f, 0.47f, 0.39f, 0.32f, 0.26f];
        for (int i = 0; i < heights.Length; i++)
        {
            float z = 0.94f - i * 0.250f;
            var foot = Clay.Touch(k.Distance, B(0, 1.0f, z), Y, 1.6f * b);
            Hook($"sail {i + 1}", z > 0.66f ? "Neck" : z > 0.02f ? "Chest" : z > -0.52f ? "Spine" : "Hips", foot, Geo.Unit(Outward(foot) with { X = 0 }), heights[i] * fin * b, (0.11f + 0.28f * heights[i]) * b, [26, 18, 8, 3]);
        }
        for (int i = 0; i < 9; i++)
        {
            float f = 0.35f + i * 0.60f;
            int n = Math.Min((int)f, 5);
            var on = Vector3.Lerp(joints[n], joints[n + 1], f - n);
            float size = Geo.Lerp(0.24f, 0.15f, i / 8f) + (i > 5 ? 0.06f : 0);
            var foot = Clay.Touch(tail.Distance, on, Y, 0.8f);
            Hook($"tail hook {i + 1}", "Tail" + (n + 1), foot, Geo.Unit(new(0, 1, 0.15f)), size * fin, 0.145f - i * 0.006f, [20, 12, 6, 2]);
        }

        // ---------------- legs with webbed feet
        var Claw = Growing(Tint(Geo.Rgb(0x2E2620)), Geo.Rgb(0xB9A27C), 4, 0.38f);
        var Finger = Growing(Tint(Geo.Rgb(0x55402F)), Tint(Geo.Rgb(0x33291F)), 5, 0.45f);
        var limbs = new List<(Vector3 A, Vector3 B, float Radius)>();
        foreach (float s in sides)
        {
            string mark = s > 0 ? "L" : "R";
            Vector3 shoulder = B(s * 0.42f, 1.08f, 0.38f), elbow = new(shoulder.X + s * 0.36f * l, shoulder.Y * 0.70f, shoulder.Z - 0.22f * l), wrist = new(elbow.X + s * 0.05f * l, 0.25f * l, elbow.Z + 0.30f * l), paw = new(wrist.X + s * 0.015f, 0.05f, wrist.Z + 0.17f);
            Leg("arm", ["UpperArm" + mark, "LowerArm" + mark, "Hand" + mark], "Chest", [shoulder, elbow, wrist, paw], [V(0.245f, 0.285f) * t * b, V(0.190f, 0.200f) * t, V(0.145f, 0.150f) * t, V(0.155f, 0.140f) * t], V(0.255f, 0.265f) * t, 8, s > 0 ? 3 : 9, 1);
            Vector3 hip = B(s * 0.30f, 0.88f, -0.78f), knee = new(hip.X + s * 0.27f * l, hip.Y * 0.66f, hip.Z + 0.26f * l), heel = new(knee.X + s * 0.03f * l, 0.20f * l, knee.Z - 0.30f * l), toe = new(heel.X + s * 0.01f, 0.05f, heel.Z + 0.13f);
            Leg("leg", ["UpperLeg" + mark, "LowerLeg" + mark, "Foot" + mark], "Hips", [hip, knee, heel, toe], [V(0.200f, 0.250f) * t * b, V(0.145f, 0.160f) * t, V(0.105f, 0.112f) * t, V(0.115f, 0.110f) * t], V(0.185f, 0.190f) * t, 3, s > 0 ? 4 : 8, 0.75f);

            void Leg(string name, string[] bones, string parent, Vector3[] at, Vector2[] sizes, Vector2 foot, int row, int column, float size)
            {
                Grow(new() { Name = name + mark, Bones = bones, Parent = parent, Joints = at, Wide = X, Sizes = sizes, Rows = [3, 3, 1], End = End.Foot, Foot = foot, Muscle = 0.30f, Melt = 0.15f }, Hole(rows, row, column));
                for (int i = 0; i < 3; i++) limbs.Add((at[i], at[i + 1], MathF.Max(sizes[i].X, sizes[i].Y)));
                var limb = _clay[name + mark];
                var end = at[^1] with { Y = 0 };
                Vector3? before = null;
                for (int i = 0; i < 5; i++)
                {
                    // Fingers in a fan, with skin between them that reaches almost to the claws.
                    float turn = (i - 2) * 25 + s * 8, far = (0.33f - 0.014f * (i - 2) * (i - 2)) * size * t, len = 0.17f * size * _spikes * random.Range(0.85f, 1.15f);
                    Vector3 way = Turned(Z, turn), knuckle = end + way * 0.10f + Y * 0.095f * size * t, point = end + way * (0.07f + far) + Y * 0.045f * size * t;
                    limb.Tube(knuckle, point, 0.074f * size * t, 0.062f * size * t, 0.045f * size * t, 0.03f);
                    Spike($"{name} finger {i + 1} {mark}", Slot.Skin, bones[2], end + way * foot.Y * 0.30f + Y * 0.10f * size * t, Vector3.Lerp(knuckle, point, 0.55f) + Y * 0.035f * size * t, point + way * 0.06f * size - Y * 0.012f, 0.098f * size * t, 4, 6, [26, 10, 0, 0], Finger, 1);
                    if (before is { } other) limb.Tube((end + other) / 2, Vector3.Lerp(other, point, 0.5f) * 0.94f + end * 0.06f, V(0.09f, 0.040f) * size * t, V(0.09f, 0.032f) * size * t, V(0.07f, 0.024f) * size * t, Geo.Unit(point - other), 0.035f);
                    before = point;
                    Spike($"{name} claw {i + 1} {mark}", Slot.Claws, bones[2], point - way * 0.05f, point + way * len * 0.55f + Y * len * 0.25f, (point + way * len) with { Y = 0.008f }, 0.034f * size * t, 3, 5, [18, 8, 4, 0], Claw, 1);
                }
            }
        }

        // ---------------- whiskers: two on each side of the mouth, one under the chin
        float w = _feelers * big;
        foreach (float s in sides)
        {
            string mark = s > 0 ? "L" : "R";
            // Out of the skin beside the lip, then down, and out again at the tip.
            void Hang(int n, string bone, float turn, float back, float out_, float down, float fore, int bones, float radius)
            {
                var foot = OnSkin(Lips(turn * s, 1.25f, -back), "trunk");
                Vector3 off = Geo.Unit(Outward(foot)), start = foot - off * radius * 0.7f;
                Whisker($"Feeler{n}{mark}", bone, [.. Enumerable.Range(0, bones + 1).Select(i =>
                {
                    float f = i / (float)bones, bend = MathF.Sin(f * MathF.PI * 0.55f), curl = f * f * f;
                    return start + (off * (0.55f * bend) * out_ + X * s * (0.35f * bend + 0.30f * curl) * out_ - Y * down * MathF.Pow(f, 1.5f) + ahead * fore * (bend * 0.4f + curl * 0.6f)) * w;
                })], radius * big);
            }
            Hang(1, "Head", 1.02f, 0.02f, 0.40f, 0.72f, 0.34f, 4, 0.036f);
            Hang(2, "Head", 1.62f, 0.10f, 0.32f, 0.62f, 0.12f, 3, 0.040f);
            Hang(3, "Head", 1.85f, 0.38f, 0.34f, 0.46f, -0.10f, 3, 0.036f);
            Hang(4, "Jaw", 2.55f, 0.03f, 0.14f, 0.24f, 0.16f, 2, 0.028f);
        }

        // ---------------- skin
        for (int i = 0; i < 12; i++)
        {
            float a = around[i], n = around[(i + 1) % 12];
            Mark(MarkKind.Tender, Lips(a, 0.98f, 0.03f), Lips(n, 0.98f, 0.03f), 0.095f * big, 0.9f);
            Mark(MarkKind.Flush, Lips(a), Lips(n), 0.17f * big, 0.45f);
        }
        foreach (float s in sides) { Mark(MarkKind.Plate, B(s * 0.45f, 1.42f, 0.10f), B(s * 0.40f, 1.45f, -0.25f), 0.17f * b, 0.7f); Mark(MarkKind.Plate, H(s * 0.24f, 0.42f, 0.20f), H(s * 0.34f, 0.34f, -0.05f), 0.13f * big, 0.65f); }
        Limb[] four = [_clay["armL"], _clay["armR"], _clay["legL"], _clay["legR"]];
        _finish = Hide([.. _marks], p => { float trunk = k.Distance(p); return Geo.Smooth(-0.02f, 0.10f, trunk - four.Min(f => f.Distance(p))); }, limbs, p => Geo.Smooth(0.42f, -0.20f, Vector3.Dot(p - origin, ahead) / big));
        _care = p => 1 + 1.8f * (1 - Geo.Smooth(0.45f, 0.85f, Vector3.Distance(p, H(0, -0.08f, 0.45f)) / big));
        _budget = [2700, 1200, 440, 190];
        _afloat = Afloat + rise;
        (_landmarks["nose"], _landmarks["back"]) = (H(0, 0.16f, 0.86f), B(0, 1.6f, -0.1f));
    }

    private float? _afloat;

    private Brinehide Hide(IReadOnlyList<Mark> marks, Func<Vector3, float> limb, IReadOnlyList<(Vector3, Vector3, float)> limbs, Func<Vector3, float> deep)
    {
        var p = Colours.Skin;
        return new()
        {
            Palette = new(Tint(p.Back), Tint(p.Side), Tint(p.Belly), p.Flush, Tint(p.Crease), Tint(p.Spot)), Leather = Tint(Geo.Rgb(0x64463A)), Shell = Geo.Rgb(0xB8AD92), Marks = marks, Limbs = limbs, Limb = limb, Inside = _inside, Deep = deep, Seed = _seed,
            Rough = _recipe["rough"], Weed = _recipe["weed"], Crust = _recipe["crust"], Wet = _recipe["wet"], Dirt = _recipe["dirt"],
        };
    }

    /// <summary>A long thin feeler that bends over several bones, as a piece of its own that starts inside the skin.</summary>
    private void Whisker(string name, string parent, Vector3[] joints, float radius)
    {
        int n = joints.Length - 1;
        string[] bones = [.. Enumerable.Range(1, n).Select(i => $"{name}_{i}")];
        for (int i = 0; i < n; i++) _bones.Add(bones[i], i == 0 ? parent : bones[i - 1], joints[i], joints[i + 1]);
        _zones[name] = bones;
        float R(float at) => radius * Geo.Lerp(1, 0.24f, MathF.Pow(at / n, 0.8f));
        var clay = new Clay();
        var limb = clay.Limb("whisker");
        // The skin follows a smooth line through the joints. Straight pieces with corners look like the leg of an insect.
        Vector3 On(float at)
        {
            int k = Math.Clamp((int)at, 0, n - 1);
            Vector3 a = joints[Math.Max(k - 1, 0)], b = joints[k], c = joints[k + 1], d = joints[Math.Min(k + 2, n)];
            float f = at - k;
            return 0.5f * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - a - 3 * c + d) * f * f * f);
        }
        for (int i = 0; i < n * 4; i++) limb.Tube(On(i / 4f), On((i + 1) / 4f), R(i / 4f), R((i + 0.5f) / 4), R((i + 1) / 4f), 0.004f);
        var c = new Cage();
        int chart = c.Chart(name, 1), zone = c.Zone(name);
        var side = Geo.Across(Z, Geo.Unit(joints[1] - joints[0]));
        int[]? last = null;
        for (int i = 0; i <= n * 2; i++)
        {
            float at = i / 2f;
            var way = Geo.Unit(On(MathF.Min(at + 0.1f, n)) - On(MathF.Max(at - 0.1f, 0)));
            side = Geo.Across(side, way);
            var ring = c.Ring(On(at), side, Vector3.Cross(way, side), Pieces.Around(6), clay.Distance, radius * 2.5f);
            if (last is not null) { c.Join(last, ring, _ => (chart, zone)); c.Cut(last[0], ring[0]); }
            last = ring;
        }
        Pieces.Close(c, last!, chart, zone);
        var skin = Colours.Skin;
        _hard.Add(new() { Name = name, Slot = Slot.Skin, Skin = clay.Distance, Cage = c, Budget = [n * 18, n * 8, n * 3, 0], Finer = 1, Rounds = 3, Relax = 0.2f, SoftWeights = 2, Finish = Growing(Vector3.Lerp(Tint(skin.Flush), Tint(skin.Side), 0.62f), Vector3.Lerp(Tint(skin.Belly), Tint(skin.Side), 0.35f), n * 5, 0.4f)(joints[0], joints[^1], _seed + (uint)name.Length) });
    }
}

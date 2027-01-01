using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The one that grew its own armour, in metres of a sculpture 1.7 metres tall: a back like a hill, front legs like pillars, a low
/// head behind a horn, and six rings of slabs that lie over each other from the neck to the rump.
/// </summary>
internal sealed partial class AlienMaker
{
    internal const int Rings = 6;
    /// <summary>Bones, and slabs, of a long tail.</summary>
    internal const int TailBones = 5;
    private Ironstone Rock(string name, Func<Vector3, float> edge, Vector3 along) => new()
    {
        Stone = Colours.Shell, Dark = Colours.Skin.Crease * 1.7f, Pale = Colours.ShellTip, Edge = edge, Along = Geo.Unit(along), Seed = _seed + (uint)(name.Length * 11 + name[^1] * 5 + name[0]),
        Rough = _recipe["rough"], Rust = _recipe["rust"], Dirt = _recipe["dirt"], Wet = _recipe["wet"],
    };

    private void Ironback()
    {
        float b = _body, t = _thick, l = _long, m = _mouthSize, rise = 0.05f + (l - 1) * 0.95f + (b - 1) * 0.45f;
        float carry = _recipe["carry"] * 0.16f - 0.22f, wide = MathF.Pow(1.14f, _recipe["plates"]), ragged = MathF.Pow(1.7f, _recipe["ragged"]), raised = MathF.Pow(1.8f, _recipe["raised"]), long_ = 0.88f * MathF.Pow(1.5f, _recipe["horn"]);
        float[] sides = [1, -1];
        Vector3 B(float x, float y, float z) => new(x * b, 1.06f + rise + (y - 1.06f) * b, z * b);
        Vector2 S(float w, float h) => V(w, h) * b;
        // A place on its neck: the further ahead, the more it goes with the head.
        Vector3 N(float x, float y, float z) => B(x, y + carry * Geo.Clamp01((z - 0.42f) / 0.56f), z);

        // The long tail: sinks at first, then carries its tip off the ground. 0 is where it leaves the rump, 1 its tip.
        bool tailed = _recipe.Take.EndsWith(Iron.Longtail);
        float trail = tailed ? 3.05f * MathF.Pow(1.35f, _recipe["tail"]) : 0;
        Vector3 Trail(float f) => B(0, 0.97f - 1.10f * f + 0.80f * f * f, -0.95f - f * trail);
        Vector3 Trailing(float f) => Geo.Unit(Trail(f + 0.02f) - Trail(f - 0.02f));
        Vector2 Girth(float f) => S(Geo.Lerp(0.235f, 0.068f, MathF.Pow(f, 0.80f)), Geo.Lerp(0.245f, 0.066f, MathF.Pow(f, 0.80f)));

        // ---------------- trunk: one long hill, highest behind the shoulders
        var k = _clay.Limb("trunk");
        k.Tube(B(0, 0.95f, -0.92f), B(0, 1.08f, -0.25f), S(0.25f, 0.27f), S(0.38f, 0.35f), S(0.42f, 0.38f), X, 0.12f, Y * 0.04f);
        k.Tube(B(0, 1.07f, -0.35f), B(0, 1.14f, 0.46f), S(0.42f, 0.39f), S(0.48f, 0.46f), S(0.46f, 0.46f), X, 0.16f);
        k.Oval(B(0, 1.40f, 0.20f), new Vector3(0.34f, 0.40f, 0.54f) * b, 0.26f);
        k.Tube(N(0, 1.13f, 0.46f), N(0, 1.03f, 0.94f), S(0.42f, 0.44f), S(0.36f, 0.37f), S(0.25f, 0.25f), X, 0.16f, Y * 0.03f);
        if (tailed) for (int i = 0; i < TailBones; i++) k.Tube(Trail(i / (float)TailBones), Trail((i + 1f) / TailBones), Girth(i / (float)TailBones), Girth((i + 0.5f) / TailBones), Girth((i + 1f) / TailBones), X, i == 0 ? 0.10f : 0.04f);
        else k.Tube(B(0, 0.97f, -0.95f), B(0, 0.72f, -1.98f), S(0.23f, 0.24f), S(0.17f, 0.15f), S(0.055f, 0.045f), X, 0.10f);
        // No dip behind the head: its neck goes straight up into the hill.
        k.Tube(N(0, 1.16f, 0.92f), B(0, 1.42f, 0.42f), S(0.19f, 0.17f), S(0.28f, 0.27f), S(0.33f, 0.34f), X, 0.16f);
        foreach (float s in sides)
        {
            k.Tube(B(s * 0.16f, 1.52f, 0.28f), B(s * 0.38f, 1.06f, 0.42f), S(0.12f, 0.17f), S(0.15f, 0.22f), S(0.13f, 0.20f), X, 0.12f, X * s * 0.05f * b);
            k.Oval(B(s * 0.24f, 1.02f, -0.76f), new Vector3(0.21f, 0.30f, 0.29f) * b, 0.14f);
            // Loose skin under the neck.
            k.Tube(N(s * 0.09f, 0.74f, 0.62f), N(s * 0.08f, 0.86f, 0.90f), 0.15f * b, 0.13f * b, 0.08f * b, 0.10f);
        }

        // ---------------- head: a wedge, with a beak above and a heavy chin below
        const float big = 1.50f, snout = 0.94f;
        Vector3 origin = N(0, 0.98f, 1.02f), ahead = Geo.Unit(new(0, -0.30f, 0.954f)), up = Geo.Unit(new(0, 0.954f, 0.30f));
        Vector3 H(float x, float y, float z) => origin + (X * x + up * y + ahead * z * snout) * big * b;
        k.Oval(H(0, 0.035f, 0.02f), new Vector3(0.175f, 0.155f, 0.200f) * big * b, 0.07f);
        k.Tube(H(0, 0.030f, 0.08f), H(0, -0.005f, 0.43f), S(0.140f, 0.112f) * big, S(0.108f, 0.092f) * big, S(0.070f, 0.070f) * big, X, 0.05f);
        // The hump that carries the horn, and the hook of the beak below it.
        k.Oval(H(0, 0.060f, 0.360f), new Vector3(0.078f, 0.066f, 0.105f) * big * b, 0.05f);
        k.Tube(H(0, 0.005f, 0.450f), H(0, -0.072f, 0.475f), 0.050f * big * b, 0.042f * big * b, 0.028f * big * b, 0.03f);
        k.Tube(H(0, -0.150f, -0.02f), H(0, -0.148f, 0.425f), S(0.128f, 0.064f) * big, S(0.102f, 0.056f) * big, S(0.070f, 0.046f) * big, X, 0.014f);
        foreach (float s in sides)
        {
            k.Oval(H(s * 0.125f, -0.050f, 0.02f), new Vector3(0.080f, 0.115f, 0.125f) * big * b, 0.04f);
            k.Tube(H(s * 0.050f, 0.070f, 0.33f), H(s * 0.105f, 0.045f, 0.14f), 0.020f * big * b, 0.030f * big * b, 0.024f * big * b, 0.03f);
        }

        _bones.Add("Hips", "Root", B(0, 1.06f, -0.78f), B(0, 1.10f, -0.38f));
        _bones.Add("Spine", "Hips", B(0, 1.10f, -0.38f), B(0, 1.14f, 0.05f));
        _bones.Add("Chest", "Spine", B(0, 1.14f, 0.05f), B(0, 1.20f, 0.50f));
        _bones.Add("Neck", "Chest", N(0, 1.16f, 0.60f), N(0, 1.06f, 0.88f));
        _bones.Add("Head", "Neck", N(0, 1.06f, 0.90f), H(0, 0, 0.42f));
        _bones.Add("Jaw", "Head", H(0, -0.085f, -0.05f), H(0, -0.145f, 0.36f));
        if (tailed) for (int i = 0; i < TailBones; i++) _bones.Add($"Tail{i + 1}", i == 0 ? "Hips" : $"Tail{i}", Trail(i == 0 ? 0.03f : i / (float)TailBones), Trail((i + 1f) / TailBones));
        else _bones.Add("Tail", "Hips", B(0, 0.98f, -1.04f), B(0, 0.72f, -1.98f));
        int tail = Zone("tail", ["Hips", .. tailed ? Enumerable.Range(1, TailBones).Select(i => $"Tail{i}") : ["Tail"]]), hips = Zone("hips", "Hips"), waist = Zone("waist", "Hips", "Spine"), chest = Zone("chest", "Spine", "Chest"), collar = Zone("collar", "Chest", "Neck"), neck = Zone("neck", "Neck", "Head"), head = Zone("head", "Head"), jaw = Zone("jaw", "Jaw"), chin = Zone("chin", "Head", "Jaw");

        // Rings from the tail to the skull, 12 points each; 0 looks up, 3 to the left, 6 down.
        var c = _cage;
        (float Y, float Z, float Lean)[] spots =
        [
            (0.73f, -1.93f, -0.3f), (0.84f, -1.50f, -0.3f), (0.96f, -1.10f, -0.2f), (1.02f, -0.79f, 0), (1.04f, -0.50f, 0), (1.06f, -0.26f, 0), (1.08f, -0.02f, 0), (1.10f, 0.20f, 0),
            (1.11f, 0.40f, 0), (1.10f, 0.60f, 0.02f), (1.08f, 0.70f, 0.08f), (1.05f, 0.80f, 0.16f), (1.03f, 0.89f, 0.24f), (1.00f, 0.99f, 0.30f), (0.97f, 1.09f, 0.30f),
        ];
        // Rings of a long tail come before the others, which are counted from `on`.
        float[] links = tailed ? [0.96f, 0.83f, 0.70f, 0.56f, 0.42f, 0.28f, 0.13f] : [];
        int on = Math.Max(0, links.Length - 2);
        int[][] rows = [.. links.Select(f => c.Ring(Trail(f), Geo.Unit(Vector3.Cross(X, Trailing(f))) is var u && u.Y < 0 ? -u : u, X, Pieces.Around(12), k.Distance, 1.3f * b)), .. spots.Skip(tailed ? 2 : 0).Select(p => c.Ring(N(0, p.Y, p.Z), new(0, MathF.Cos(p.Lean), MathF.Sin(p.Lean)), X, Pieces.Around(12), k.Distance, 1.3f * b))];
        int back = c.Chart("back", 0.7f), belly = c.Chart("belly", 0.8f), ruff = c.Chart("neck", 0.9f), throat = c.Chart("throat", 1), face = c.Chart("face", 1.9f, true), under = c.Chart("lower jaw", 1.6f, true), mouth = c.Chart("mouth", 1.0f);
        bool Up(int i) => i is < 3 or >= 9;
        Shell(rows, [(on + 3, 4), (on + 3, 8), (on + 8, 4), (on + 8, 8)], (r, i) => r < on + 9 ? Up(i) ? back : belly : r < on + 12 ? Up(i) ? ruff : throat : Up(i) ? face : under, 0,
            (r, _) => (r - on) switch { < 2 => tail, < 4 => hips, < 6 => waist, < 9 => chest, < 11 => collar, < 13 => neck, _ => head });
        Pieces.Close(c, [.. Enumerable.Range(0, 12).Select(i => rows[0][(i + 3) % 12])], back, tail);

        // ---------------- mouth: a slit that opens toward the front
        float gape = 0.034f * m;
        float Slit(float z) => Geo.Lerp(-0.098f, -0.086f, z / 0.45f);
        Vector3 Lip(int i, float off)
        {
            var (x, z) = (i % 6 is 0 ? 6 : i % 6 == 3 ? 3 : i % 6 is 1 or 5 ? 1 : 2) switch { 6 => (0f, i == 0 ? 0.488f : 0.455f), 1 => (0.066f, 0.395f), 2 => (0.116f, 0.235f), _ => (0.176f, 0.035f) };
            float side = i is > 0 and < 6 ? 1 : i is > 6 ? -1 : 0, way = i is 3 or 9 ? 0 : Up(i) ? 1 : -1;
            return H(side * x, Slit(z) + way * (gape * (0.40f + z * 1.6f) + off), z);
        }
        int[] rim = [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Lip(i, 0.006f), 10)))];
        var last = rows[^1];
        Vector3[] from = [.. last.Select(i => c.Points[i])];
        foreach (float f in (float[])[0.36f, 0.70f, 1])
        {
            int[] ring = f == 1 ? rim : [.. Enumerable.Range(0, 12).Select(i => c.Add(Clay.Settle(k.Distance, Vector3.Lerp(from[i], c.Points[rim[i]], f) + (i is 3 or 9 ? default : up * (Up(i) ? 0.055f : -0.05f) * b), 12)))];
            float at = f;
            c.Join(last, ring, i => Up(i) ? (face, head) : (under, i is 3 or 8 && at < 0.5f ? chin : jaw));
            last = ring;
        }
        var gap = new Lump(H(0, -0.094f, 0.02f), H(0, -0.084f, 0.62f), V(0.140f, 0.013f) * big * b, V(0.150f, gape) * big * b, V(0.160f, gape * 1.8f) * big * b, X, 0.010f);
        _clay.Carve(gap);
        Pocket(rim, [0.12f, 0.5f, 1], (i, d) =>
        {
            var p = Lip(i, 0) - origin;
            float x = Vector3.Dot(p, X) / b / big, y = Vector3.Dot(p, up) / b / big, z = Vector3.Dot(p, ahead) / b / big / snout;
            return H(x * Geo.Lerp(0.88f, 0.55f, d), Geo.Lerp(y, Slit(0.05f) + MathF.Sign(y - Slit(z)) * 0.010f, d), Geo.Lerp(z - 0.02f, 0.02f + z * 0.12f, d));
        }, 2, 4, mouth, i => Up(i) ? head : jaw, head);
        _inside = p => Geo.Smooth(0.012f, 0.002f, gap.Distance(p)) * Geo.Smooth(0.43f * big * snout * b, 0.34f * big * snout * b, Vector3.Dot(p - origin, ahead));

        // ---------------- teeth like splinters
        var Fang = Growing(Bone * 0.42f, Bone * 0.86f, 0, 0.42f);
        var random = Rng.For(_recipe.Seed, "teeth");
        Vector3 Rooted(float s, float z, float y, float way)
        {
            for (int behind = 0; behind < 8; behind++)
                for (int n = 0; n < 30; n++)
                {
                    var middle = H(0, y + way * n * 0.003f, z - behind * 0.012f);
                    if (_clay.Distance(middle) > -0.008f * b) continue;
                    var edge = Clay.Touch(_clay.Distance, middle, X * s, 0.45f * b);
                    var foot = edge - X * s * 0.020f * b;
                    if (MathF.Abs(edge.X) > 0.030f * b && _clay.Distance(foot) < -0.008f * b) return foot + up * way * 0.006f * b;
                }
            return H(s * 0.05f, y, z - 0.1f);
        }
        foreach (float s in sides)
        {
            string mark = s > 0 ? "L" : "R";
            void Row(string name, string bone, float[] sizes, float first, float way)
            {
                for (int i = 0; i < sizes.Length; i++)
                {
                    float z = first - i * 0.040f, size = sizes[i] * _spikes * random.Range(0.85f, 1.2f), out_ = random.Range(0.004f, 0.022f);
                    var foot = Rooted(s, z, Slit(z), -way);
                    Spike($"{name}tooth {i + 1} {mark}", Slot.Teeth, bone, foot, foot + up * way * 0.040f * size * b + X * s * out_ * b, foot + up * way * 0.082f * size * b + X * s * out_ * 0.8f * b, 0.0175f * MathF.Sqrt(size) * b, 2, 4, [10, 4, 0, 0], Fang, 1.3f);
                }
            }
            Row("", "Head", [0.75f, 1.25f, 0.80f, 1.10f, 0.70f, 0.90f], 0.360f, -1);
            Row("lower ", "Jaw", [0.95f, 1.55f, 0.85f, 1.30f, 0.80f, 1.05f], 0.325f, 1);
            Eye("eye " + mark, "Head", H(0, 0.055f, 0.135f), Geo.Unit(X * s * 0.86f + up * 0.20f + ahead * 0.46f), 0.0350f * _eyes * b, 0.5f * b, 0.35f, brow: 0.8f);
        }

        // ---------------- horns: one to argue with, one behind it, and points on cheeks and chin
        var Horned = Growing(Tint(Geo.Rgb(0x4A4038)), Tint(Geo.Rgb(0x9A8A72)), 7, 0.6f);
        var nose = Clay.Touch(k.Distance, H(0, 0.02f, 0.325f), Geo.Unit(up + ahead * 0.10f), 0.5f * b);
        Spike("horn", Slot.Horn, "Head", nose - up * 0.13f * b - ahead * 0.075f * b, nose + (ahead * 0.27f + up * 0.22f) * long_ * b, nose + (ahead * 0.10f + up * 0.62f) * long_ * b, 0.112f * MathF.Sqrt(long_) * b, 6, 8, [90, 44, 20, 8], Horned, 1.2f);
        var bridge = Clay.Touch(k.Distance, H(0, 0.02f, 0.180f), up, 0.5f * b);
        Spike("horn 2", Slot.Horn, "Head", bridge - up * 0.04f * b, bridge + (ahead * 0.05f + up * 0.10f) * _spikes * b, bridge + (up * 0.20f - ahead * 0.02f) * _spikes * b, 0.058f * b, 3, 6, [28, 14, 6, 0], Horned, 1.2f);

        // ---------------- slabs
        // What the back is once the tops of the front legs are part of it.
        var over = new Clay();
        var hill = over.Limb("hill");
        foreach (float s in sides) hill.Tube(B(s * 0.35f, 1.12f, 0.45f), B(s * 0.54f, 0.88f, 0.33f), S(0.20f, 0.26f) * t, S(0.20f, 0.25f) * t, S(0.17f, 0.21f) * t, X, 0.05f);
        float Hill(Vector3 p) => Clay.Melt(k.Distance(p), hill.Distance(p), 0.14f * b);
        var chips = Rng.For(_recipe.Seed, "slabs");
        Part Plate(string name, string bone, Slab slab, int columns, int rows_, int[] budget)
        {
            var part = slab.Make(name, bone, columns, rows_, budget, Rock(name, p => slab.Place(p).Rim, slab.Along), 0.9f);
            _hard.Add(part);
            return part;
        }
        void Thorn(string name, string bone, Slab slab, float u, float v, float high, float radius, Vector3 way)
        {
            Vector3 foot = slab.At(u, v, true), out_ = Geo.Unit(Clay.Slope(slab.Skin, foot, 0.04f)), tip = foot + (out_ * 0.74f + way * 0.92f) * high * _spikes * b;
            _hard.Add(Pieces.Spike(name, Slot.Horn, bone, foot - out_ * 0.10f * b - way * 0.03f * b, foot + (out_ * 0.46f + way * 0.30f) * high * _spikes * b, tip, radius * b, 3, 4, [24, 14, 8, 0], Rock(name, p => Vector3.Distance(p, tip) < high * 0.35f * b ? -0.012f : -0.03f, tip - foot), 1.1f, way, 0.30f));
        }
        (float Z, float Y, float Dip, float Long, string Bone, float Thorn)[] rings =
        [
            (0.82f, 1.08f, 0.08f, 0.30f, "Neck", 0.22f), (0.74f, 1.10f, 0.04f, 0.54f, "Chest", 0.27f), (0.40f, 1.12f, 0, 0.56f, "Chest", 0.34f),
            (0.00f, 1.10f, -0.05f, 0.46f, "Spine", 0.34f), (-0.34f, 1.05f, -0.10f, 0.44f, "Hips", 0.29f), (-0.68f, 1.00f, -0.16f, 0.42f, "Hips", 0.23f),
        ];
        // How far down the ones at the sides reach, in degrees, and their free edges from top to bottom: points with bays between them, no two alike.
        float[] reach = [90, 77, 97, 92, 98, 102];
        float[][] broken =
        [
            [0, -0.03f, 0.10f, -0.03f, 0.13f, -0.02f, 0.10f], [0.02f, -0.05f, 0.17f, -0.05f, 0.15f, -0.05f, -0.03f], [-0.02f, 0.13f, -0.06f, 0.05f, 0.24f, -0.05f, 0.12f],
            [0.02f, -0.04f, 0.18f, -0.05f, 0.06f, 0.17f, -0.02f], [-0.02f, 0.11f, -0.05f, 0.17f, -0.05f, 0.04f, 0.16f], [0.02f, -0.04f, 0.14f, -0.04f, 0.15f, -0.04f, 0.13f],
        ];
        for (int i = 0; i < Rings; i++)
        {
            var (z, y, dip, length, parent, thorn) = rings[i];
            Vector3 along = Geo.Unit(new(0, dip, -1)), high = Geo.Unit(new(0, 1, dip)), start = N(0, y, z);
            float far = length * b * MathF.Sqrt(wide);
            foreach (int side in (int[])[0, 1, -1])
            {
                string mark = side == 0 ? "" : side > 0 ? "L" : "R", bone = $"Plate{i + 1}{mark}", name = side == 0 ? $"slab {i + 1}" : $"{(side > 0 ? "left" : "right")} slab {i + 1}";
                // A tooth in the middle of a slab on the spine; the ones at the sides are longest below.
                float Chip(float usual) => usual * chips.Range(0.75f, 1.3f) * ragged * b;
                Slab slab;
                if (side == 0)
                    slab = new()
                    {
                        Skin = Hill, From = start, Along = along, Up = high, Side = X, Length = far, Thick = 0.034f * b, Low = (i == 0 ? -0.026f : 0.030f) * b, High = (0.078f * raised + 0.012f) * b, Ridge = 0.034f * b, Curl = 0.75f,
                        Rows = [(-34 * wide, 34 * wide), (-42 * wide, 42 * wide), (-39 * wide, 39 * wide), (-26 * wide, 26 * wide)], Teeth = [Chip(-0.06f), Chip(0.10f), Chip(-0.06f), Chip(0.20f), Chip(-0.06f), Chip(0.10f), Chip(-0.06f)],
                    };
                else
                {
                    float low = reach[i];
                    slab = new()
                    {
                        // Its line starts a little lower, so that it hangs back and down.
                        Skin = Hill, From = start + Z * 0.05f * b, Along = Geo.Unit(along - Y * 0.10f), Up = high, Side = X * side, Length = far, Thick = 0.034f * b, Low = (i == 0 ? -0.026f : 0.008f) * b, High = (0.066f * raised + 0.008f) * b, Ridge = 0.030f * b, Curl = 0.38f, Flare = (i == 1 ? 0.012f : i == 0 ? 0.03f : 0.075f) * raised * b,
                        Rows = [(20, low * 0.80f), (19, low * 0.98f), (20, low * 0.94f * MathF.Sqrt(wide)), (28, low * 1.06f * MathF.Sqrt(wide))], Teeth = [.. broken[i].Select(Chip)],
                    };
                }
                Vector3 hinge = slab.At(0, 0.15f, false), tip = slab.At(0, 1, true);
                _bones.Add(bone, parent, hinge, tip);
                Plate(name, bone, slab, 6, 3, side == 0 ? [66, 36, 18, 10] : [68, 36, 18, 10]);
                if (side == 0) Thorn($"thorn {i + 1}", bone, slab, 0, 0.60f, thorn, 0.55f * thorn + 0.03f, along);
                // Two more rows beside the spine.
                else if (i > 0) Thorn($"{(side > 0 ? "left" : "right")} thorn {i + 1}", bone, slab, -0.66f, 0.62f, thorn * 0.78f, 0.45f * thorn + 0.01f, along);
                if (side == 0) _landmarks[name] = slab.At(0, 0.6f, true);
            }
        }
        // A collar of points between its skull and the first ring.
        foreach (int side in (int[])[0, 1, -1])
        {
            float Chip(float usual) => usual * chips.Range(0.8f, 1.25f) * ragged * b;
            var collar_ = new Slab
            {
                Skin = Hill, From = N(0, 1.02f, 0.99f), Along = Geo.Unit(new(0, 0.16f, -1)), Up = Geo.Unit(new(0, 1, 0.16f)), Side = side == 0 ? X : X * side, Length = (side == 0 ? 0.24f : 0.27f) * b * MathF.Sqrt(wide),
                Thick = 0.028f * b, Low = -0.026f * b, High = 0.050f * raised * b, Ridge = 0.022f * b, Curl = side == 0 ? 0.7f : 0.45f, Flare = side == 0 ? 0 : 0.03f * raised * b,
                Rows = side == 0 ? [(-36, 36), (-44 * wide, 44 * wide), (-34, 34)] : [(24, 80), (24, 90), (30, 92)], Teeth = side == 0 ? [Chip(0.05f), Chip(-0.03f), Chip(0.15f), Chip(-0.03f), Chip(0.05f)] : [Chip(-0.02f), Chip(0.13f), Chip(-0.03f), Chip(0.10f), Chip(0.15f)],
            };
            Plate(side == 0 ? "collar slab" : (side > 0 ? "left" : "right") + " collar slab", "Neck", collar_, 4, 2, [34, 20, 10, 4]);
            if (side == 0) Thorn("collar thorn", "Neck", collar_, 0, 0.66f, 0.15f, 0.10f, collar_.Along);
        }
        // What is left runs down over the rump like shingles.
        foreach (int side in (int[])[0, 1, -1])
        {
            float Chip(float usual) => usual * chips.Range(0.8f, 1.25f) * ragged * b;
            var shingle = new Slab
            {
                Skin = Hill, From = B(0, 0.98f, -0.96f), Along = Geo.Unit(new(0, -0.22f, -1)), Up = Geo.Unit(new(0, 1, -0.22f)), Side = side == 0 ? X : X * side, Length = (side == 0 ? 0.36f : 0.32f) * b * MathF.Sqrt(wide),
                Thick = 0.030f * b, Low = -0.010f * b, High = 0.045f * raised * b, Ridge = 0.026f * b, Curl = side == 0 ? 0.6f : 0.3f, Flare = side == 0 ? 0 : 0.05f * raised * b,
                Rows = side == 0 ? [(-40, 40), (-52 * wide, 52 * wide), (-40, 40)] : [(26, 88), (26, 104), (34, 108)], Teeth = side == 0 ? [Chip(0.07f), Chip(-0.02f), Chip(0.16f), Chip(-0.02f), Chip(0.07f)] : [Chip(-0.02f), Chip(0.11f), Chip(-0.03f), Chip(0.16f), Chip(0.03f)],
            };
            Plate(side == 0 ? "rump slab" : (side > 0 ? "left" : "right") + " rump slab", "Hips", shingle, 4, 2, [34, 20, 12, 6]);
            if (side == 0) Thorn("rump thorn", "Hips", shingle, 0, 0.66f, 0.19f, 0.11f, shingle.Along);
        }
        // And on to the tip of its tail.
        for (int i = 0; i < (tailed ? TailBones : 2); i++)
        {
            float Chip(float usual) => usual * chips.Range(0.8f, 1.25f) * ragged * b * (tailed ? 1.25f - 0.17f * i : 1);
            // A long one has a slab for each bone, each starting under the one before it.
            float from_ = (i + 0.05f) / TailBones, size = 1 - 0.13f * i;
            var sheath = new Slab
            {
                Skin = k.Distance, From = tailed ? Trail(from_) : B(0, 0.91f - i * 0.09f, -1.20f - i * 0.33f), Along = tailed ? Trailing(from_ + 0.1f) : Geo.Unit(new(0, -0.24f, -1)), Up = tailed ? Geo.Unit(Trailing(from_ + 0.1f) is var w ? new Vector3(0, -w.Z, w.Y) : Y) : Geo.Unit(new(0, 1, -0.24f)), Side = X,
                Length = tailed ? trail / TailBones * 0.94f * b * MathF.Sqrt(wide) : (0.40f - i * 0.02f) * b * MathF.Sqrt(wide),
                Thick = 0.028f * b, Low = -0.010f * b, High = (tailed ? 0.056f * size : 0.040f - i * 0.008f) * raised * b, Ridge = (tailed ? 0.026f * size : 0.026f) * b, Curl = 0.45f,
                Rows = [(-96, 96), (-104, 104), (-88, 88)], Teeth = [Chip(0.10f), Chip(-0.03f), Chip(0.08f), Chip(-0.02f), Chip(0.16f), Chip(-0.02f), Chip(0.08f), Chip(-0.03f), Chip(0.10f)],
            };
            Plate($"tail slab {i + 1}", tailed ? $"Tail{i + 1}" : "Tail", sheath, 8, 2, tailed ? [44, 24, 12, 6] : [48, 26, 14, 6]);
            Thorn($"tail thorn {i + 1}", tailed ? $"Tail{i + 1}" : "Tail", sheath, 0, 0.66f, tailed ? 0.33f * size : 0.17f - i * 0.03f, tailed ? 0.125f * size : 0.095f - i * 0.015f, sheath.Along);
        }
        // A mask from the horns back over its skull, with points like a crown.
        var mask = new Slab
        {
            Skin = k.Distance, From = H(0, -0.01f, 0.225f), Along = -ahead, Up = up, Side = X, Length = 0.29f * big * b, Thick = 0.030f * b, Low = -0.024f * b, High = 0.050f * b, Ridge = 0.024f * b, Curl = 0.5f,
            Rows = [(-40, 40), (-33, 33), (-54, 54), (-64 * wide, 64 * wide)], Teeth = [0.17f * ragged * b, -0.04f * b, 0.12f * ragged * b, -0.03f * b, 0.12f * ragged * b, -0.04f * b, 0.17f * ragged * b],
        };
        Plate("mask", "Head", mask, 6, 4, [84, 46, 30, 14]);
        foreach (float s in sides)
        {
            string mark = s > 0 ? "L" : "R", side = s > 0 ? "left" : "right";
            // Hangs down and back from under the mask, in long splinters.
            Vector3 hang = Geo.Unit(-up * 0.80f - ahead * 0.60f);
            // On a plain shape, or it would follow the jaw and bend in under it.
            var temple = new Clay().Limb("temple").Tube(H(0, 0.10f, 0.19f), H(0, 0.10f, 0.19f) + hang * 0.60f * big * b, S(0.196f, 0.17f) * big, S(0.204f, 0.17f) * big, S(0.180f, 0.17f) * big, X, 0);
            var cheek = new Slab
            {
                Skin = temple.Distance, From = H(0, 0.040f, 0.145f), Along = hang, Up = X * s, Side = Geo.Unit(Vector3.Cross(hang, X)), Length = 0.19f * big * b, Thick = 0.026f * b, Low = -0.040f * b, High = 0.022f * b, Ridge = 0.020f * b, Curl = 0.30f,
                Rows = [(-30, 30), (-44, 44), (-40, 40)], Teeth = [0.08f * ragged * b, -0.05f * b, 0.17f * ragged * b, -0.05f * b, 0.11f * ragged * b],
            };
            Plate(side + " cheek", "Head", cheek, 4, 2, [32, 16, 8, 0]);
        }

        // ---------------- legs
        void Spread(string name, string bone, Vector3 end, Vector2 foot, float claw, float s, string mark)
        {
            var limb = _clay[name + mark];
            for (int i = 0; i < 4; i++)
            {
                float x = (i - 1.5f) * 0.52f * foot.X, turn = (i - 1.5f) * 17 + s * 6, len = claw * _spikes * random.Range(0.85f, 1.15f) * (i is 1 or 2 ? 1 : 0.85f);
                Vector3 way = Turned(Z, turn), toe = end + new Vector3(x, 0.075f * t, foot.Y * (0.80f - 0.10f * (i - 1.5f) * (i - 1.5f)));
                limb.Oval(toe, new Vector3(0.062f, 0.074f, 0.092f) * t, 0.03f);
                Spike($"{name} claw {i + 1} {mark}", Slot.Claws, bone, toe + way * 0.045f * t + Y * 0.012f, toe + way * (0.080f * t + len * 0.55f) + Y * (0.035f + len * 0.10f), (toe + way * (0.07f * t + len)) with { Y = 0.008f }, 0.040f * t, 3, 5, [18, 10, 4, 0], Horned, 1);
            }
        }
        foreach (float s in sides)
        {
            string mark = s > 0 ? "L" : "R", side = s > 0 ? "left" : "right";
            Vector3 shoulder = B(s * 0.35f, 1.08f, 0.45f), elbow = new(shoulder.X + s * 0.27f * l, shoulder.Y * 0.63f, shoulder.Z - 0.17f * l), wrist = new(elbow.X + s * 0.13f * l, 0.25f * l, elbow.Z + 0.56f * l), paw = new(wrist.X + s * 0.02f, 0.05f, wrist.Z + 0.17f);
            Vector2[] arm = [V(0.215f, 0.280f) * t * b, V(0.200f, 0.208f) * t, V(0.172f, 0.172f) * t, V(0.180f, 0.165f) * t];
            Grow(new() { Name = "arm" + mark, Bones = ["UpperArm" + mark, "LowerArm" + mark, "Hand" + mark], Parent = "Chest", Joints = [shoulder, elbow, wrist, paw], Wide = X, Sizes = arm, Rows = [3, 3, 1], End = End.Foot, Foot = V(0.250f, 0.255f) * t, Muscle = 0.32f, Melt = 0.15f }, Hole(rows, on + 8, s > 0 ? 4 : 8));
            Spread("arm", "Hand" + mark, paw with { Y = 0 }, V(0.250f, 0.255f) * t, 0.165f, s, mark);
            Vector3 hip = B(s * 0.28f, 1.00f, -0.78f), knee = new(hip.X + s * 0.26f * l, hip.Y * 0.68f, hip.Z + 0.13f * l), heel = new(knee.X + s * 0.13f * l, 0.30f * l, knee.Z - 0.46f * l), toe = new(heel.X + s * 0.02f, 0.05f, heel.Z + 0.20f);
            Vector2[] leg = [V(0.205f, 0.280f) * t * b, V(0.170f, 0.192f) * t, V(0.155f, 0.160f) * t, V(0.168f, 0.158f) * t];
            Grow(new() { Name = "leg" + mark, Bones = ["UpperLeg" + mark, "LowerLeg" + mark, "Foot" + mark], Parent = "Hips", Joints = [hip, knee, heel, toe], Wide = X, Sizes = leg, Rows = [3, 3, 1], End = End.Foot, Foot = V(0.205f, 0.220f) * t, Muscle = 0.32f, Melt = 0.15f }, Hole(rows, on + 3, s > 0 ? 4 : 8));
            Spread("leg", "Foot" + mark, toe with { Y = 0 }, V(0.205f, 0.220f) * t, 0.125f, s, mark);

            // Slabs on the forearm and the thigh. They lie on a plain shape, or they would follow every muscle.
            var fore = new Clay().Limb("fore").Tube(Vector3.Lerp(elbow, wrist, -0.6f), Vector3.Lerp(elbow, wrist, 1.2f), arm[1] * 1.02f, (arm[1] + arm[2]) * 0.52f, arm[2] * 1.02f, X, 0);
            Vector3 down = Geo.Unit(wrist - elbow), front = Geo.Across(X * s * 0.85f + Z * 0.55f, down);
            float shin = Vector3.Distance(elbow, wrist);
            var guard = new Slab { Skin = fore.Distance, From = elbow - down * 0.06f, Along = down, Up = front, Side = Vector3.Cross(down, front), Length = shin * 0.72f, Thick = 0.028f * b, Low = -0.022f * b, High = 0.040f * b, Ridge = 0.024f * b, Rows = [(-38 * wide, 38 * wide), (-58 * wide, 58 * wide), (-46 * wide, 46 * wide)], Teeth = [-0.05f * ragged * b, 0.02f * b, -0.03f * ragged * b, 0.09f * ragged * b, -0.05f * ragged * b] };
            Plate(side + " arm slab", "LowerArm" + mark, guard, 4, 2, [36, 20, 14, 6]);
            _landmarks["elbow " + mark] = elbow;
        }

        // ---------------- shreds of dead skin that hang from belly, throat and chin
        int shreds = 0;
        void Shred(string bone, Vector3 on, float length, float broad, Vector3 across)
        {
            length *= chips.Range(0.75f, 1.35f);
            Vector3 foot = Clay.Touch(k.Distance, on, -Y, 0.9f * b), tip = foot + new Vector3(chips.Range(-0.2f, 0.2f) * length, -length, chips.Range(-0.25f, 0.1f) * length);
            _hard.Add(Pieces.Spike($"shred {++shreds}", Slot.Skin, bone, foot + Y * 0.035f * b, Vector3.Lerp(foot, tip, 0.5f), tip, broad * b, 2, 4, [10, 4, 0, 0], Growing(Colours.Skin.Side * 0.75f, Colours.Skin.Crease * 1.5f, 0, 0.85f)(foot, tip, _seed + (uint)shreds), 0.9f, across, 0.35f));
        }
        foreach (float s in sides)
        {
            for (int i = 0; i < 4; i++) Shred(i < 2 ? "Chest" : "Spine", B(s * (0.26f - 0.02f * i), 1.0f, 0.16f - i * 0.17f), 0.15f * b, 0.060f, Z);
            for (int i = 0; i < 2; i++) Shred(i == 0 ? "Neck" : "Chest", N(s * 0.12f, 0.95f, 0.92f - i * 0.22f), 0.14f * b, 0.055f, Z);
            Shred("Jaw", H(s * 0.055f, -0.13f, 0.20f), 0.10f * b, 0.034f, Z);
        }
        Shred("Jaw", H(0, -0.13f, 0.29f), 0.13f * b, 0.036f, X);

        // ---------------- skin
        for (int i = 0; i < 12; i++) Mark(MarkKind.Tender, c.Points[rim[i]], c.Points[rim[(i + 1) % 12]], 0.040f * b, 0.8f);
        foreach (float s in sides) { Vector3 elbow = _landmarks["elbow " + (s > 0 ? "L" : "R")]; Mark(MarkKind.Fold, elbow - Y * 0.1f, elbow + Y * 0.1f, 0.28f * t); }
        _grain.Add((B(0, 1.10f, 0.45f), B(0, 1.0f, -1.0f), 0.48f * b));
        _grain.Add((N(0, 1.10f, 0.5f), H(0, 0, 0.4f), 0.32f * b));
        _finish = new Thickhide { Palette = Colours.Skin, Marks = [.. _marks], Limbs = [.. _grain], Inside = _inside, Seed = _seed, Rough = _recipe["rough"], Rust = _recipe["rust"], Wet = _recipe["wet"], Dirt = _recipe["dirt"] };
        // Under the slabs nobody sees it.
        _care = p => 1 + 1.6f * (1 - Geo.Smooth(0.30f, 0.60f, Vector3.Distance(p, H(0, -0.05f, 0.22f)) / b)) - 0.5f * Geo.Smooth(1.15f, 1.45f, (p.Y - rise) / b) * Geo.Smooth(1.0f, 0.8f, p.Z / b);
        _budget = [2560, 1130, 420, 160];
        (_landmarks["nose"], _landmarks["back"]) = (H(0, 0.02f, 0.47f), B(0, 1.6f, -0.1f));
    }
}

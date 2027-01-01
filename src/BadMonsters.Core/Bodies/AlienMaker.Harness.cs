using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>What the war bear wears: steel over neck, shoulders and legs, leather that holds it, and a chain with skulls.</summary>
internal sealed partial class AlienMaker
{
    private Vector3 RuneLight => _recipe.Colour("runes", Lit(Geo.Rgb(0x1C8CFF)));

    /// <param name="k">Its trunk and head.</param>
    private void Harness(Limb k, Func<float, float, float, Vector3> B, Func<float, float, float, Vector3> N, Func<float, float, float, Vector3> H, Vector3 up, Vector3 ahead)
    {
        float b = _body, t = _thick, plates = MathF.Pow(1.20f, _recipe["plates"]), wide = MathF.Sqrt(plates), g = MathF.Pow(_growing, 0.6f);
        Vector3 signs = RuneLight, hot = _recipe.Colours.ContainsKey("runes") ? Vector3.Lerp(signs, Vector3.One, 0.5f) : Lit(Geo.Rgb(0x6CCBFF)), dark = Geo.Rgb(0x8C9196), brown = Geo.Rgb(0x35211A);
        var look = new Steel { Shape = _ => 1, Color = dark, Light = signs, Hot = hot, Glow = _recipe["glow"] * _recipe["runes"], Rust = _recipe["rust"], Dirt = _recipe["dirt"], Edge = 0.012f };
        var shop = new Workshop(_bones, _zones, _hard, look, _seed);
        float Trunk(Vector3 p) => k.Distance(p);
        float Skin(Vector3 p) => _clay.Distance(p);
        // A raised rim, bumps (a dent would count as a groove, and those fill with dirt), and signs cut into the middle.
        Func<Steel, Steel> Worn(Vector3 middle, Vector3 side, Vector3 down, float size, int which) => s =>
        {
            float Sign(Vector3 p) => which < 0 ? 0 : Signs(new Vector2(Vector3.Dot(p - middle, side), Vector3.Dot(p - middle, down)) / size, _seed + (uint)which) * Geo.Smooth(-0.022f * b, -0.034f * b, s.Shape(p));
            return s with { Fire = p => Sign(p) * (0.62f + 0.25f * Noise.Value(p * 9, _seed + 91)), Groove = p => Sign(p) * 0.004f - 0.0055f * b * Geo.Smooth(-0.030f * b, -0.022f * b, s.Shape(p)) - 0.004f * Geo.Smooth(0.10f, 0.70f, Noise.Fractal(p * 13, _seed + 90, 2)) };
        };

        // ---------------- neck and hump: four plates like a fan, a spike on each
        (float Z0, float Z1, string Bone, float Lift, float Half)[] fan = [(0.02f, 0.27f, "Chest", 0.016f, 50), (0.21f, 0.47f, "Chest", 0.024f, 54), (0.41f, 0.67f, "Chest", 0.032f, 56), (0.62f, 0.86f, "Neck", 0.030f, 50)];
        for (int i = 0; i < fan.Length; i++)
        {
            var (z0, z1, bone, lift, half) = fan[i];
            Vector3 from = N(0, 1.22f, z0), to = N(0, 1.22f, z1) with { Y = from.Y }, along = to - from;
            float length = along.Length(), a = half * wide;
            // Its front edge stands off a little more than its back.
            float Over(Vector3 p) => Trunk(p) - (lift + 0.022f * Geo.Clamp01(Vector3.Dot(p - from, along) / (length * length))) * b;
            var top = Clay.Touch(Over, (from + to) / 2, Y, 1.2f * b);
            shop.Hammered($"neck plate {i + 1}", bone, Over, from, along, Y, X, [(0, -a, a), (length * 0.55f, -a * 1.05f, a * 1.05f), (length, -a * 0.86f, a * 0.86f)], 6, 0.022f * b, [48, 24, 12, 6], Worn(top + X * 0.13f * b, Geo.Unit(along), -Y, 0.16f * b, i == 1 ? 3 : -1));
            float big = (i switch { 0 => 0.45f, 1 => 0.6f, 2 => 0.7f, _ => 0.55f }) * _spikes;
            _hard.Add(Pieces.Spike($"neck spike {i + 1}", Slot.Steel, bone, top - Y * 0.02f * b, top + new Vector3(0, 0.11f, 0.01f) * big * b, top + new Vector3(0, 0.20f, -0.05f) * big * b, 0.060f * MathF.Sqrt(big) * b, 2, 4, [14, 8, 4, 2], look with { Shape = _ => 1, Seed = _seed + 40 + (uint)i }, 1, Z, 0.5f));
        }

        foreach (float s in (float[])[1, -1])
        {
            string mark = s > 0 ? "L" : "R", side = s > 0 ? "left" : "right";
            Vector3 shoulder = _bones.Bones[_bones["UpperArm" + mark]].Joint, elbow = _bones.Bones[_bones["LowerArm" + mark]].Joint, wrist = _bones.Bones[_bones["Hand" + mark]].Joint;
            Vector3 hip = _bones.Bones[_bones["UpperLeg" + mark]].Joint, knee = _bones.Bones[_bones["LowerLeg" + mark]].Joint, heel = _bones.Bones[_bones["Foot" + mark]].Joint;
            var out_ = X * s;

            // ---------------- shoulder: one large plate and two below it that go with the arm
            Vector3 middle = B(s * 0.12f, 1.24f, 0.36f);
            // It lies on a smooth shape around the shoulder instead of on every muscle.
            float size = b * g, heavy = MathF.Max(1, Vector3.Dot(Clay.Touch(Skin, middle, out_, 1.0f * b) - middle, out_) / (0.36f * size));
            var egg = new Vector3(0.385f * heavy, 0.50f, 0.43f) * size;
            float Egg(Vector3 p) { var d = p - middle; float k0 = (d / egg).Length(), k1 = (d / (egg * egg)).Length(); return k1 < 1e-5f ? -egg.X : k0 * (k0 - 1) / k1; }
            float half = 58 * wide;
            shop.Hammered($"{side} shoulder plate", "Chest", Egg, middle + Y * 0.36f * size, -Y, out_, Z, [(0, -half * 0.55f, half * 0.55f), (0.12f * size, -half * 0.95f, half * 0.95f), (0.30f * size, -half * 1.05f, half * 1.05f), (0.44f * size, -half * 0.80f, half * 0.80f)], 4, 0.026f * b, [56, 28, 16, 8], Worn(middle + Y * 0.12f * size, Z, -Y, 0.26f * size, s > 0 ? 0 : 5), 1.3f);
            Vector3 down = Geo.Unit(elbow - shoulder);
            float upper = Vector3.Distance(shoulder, elbow);
            // On a shape without an end at the shoulder, or the upper plate would bend over that end.
            var above = new Clay().Limb("arm").Tube(shoulder - down * 0.5f * upper, elbow + down * 0.1f * upper, V(0.215f, 0.255f) * t * b, V(0.205f, 0.235f) * t * b, V(0.165f, 0.180f) * t, X, 0);
            for (int i = 0; i < 2; i++)
            {
                float at = i * 0.21f + 0.26f;
                Vector3 from = Vector3.Lerp(shoulder, elbow, at);
                float lift = (0.030f - i * 0.012f) * t;
                float Arm(Vector3 p) => above.Distance(p) - lift - 0.030f * t * Geo.Clamp01(Vector3.Dot(p - from, down) / (0.34f * upper));
                float a = (66 - i * 10) * wide;
                shop.Hammered($"{side} arm plate {i + 1}", "UpperArm" + mark, Arm, from, down, out_, Z, [(0, -a, a), (0.17f * upper, -a, a), (0.34f * upper, -a * 0.78f, a * 0.78f)], 5, 0.021f * b, [44, 22, 10, 0], Worn(from + down * 0.18f * upper + out_ * 0.2f, Z, down, 0.13f, i == 0 && s > 0 ? 1 : -1));
            }

            // ---------------- front of the legs
            void Guard(string name, string bone, Func<Vector3, float> limb, Vector3 from, Vector3 to, float start, float end, float a, int sign, int[] budget)
            {
                Vector3 way = Geo.Unit(to - from), first = Vector3.Lerp(from, to, start), front = Geo.Unit(Geo.Across(Z, way) + out_ * 0.55f);
                float length = Vector3.Distance(from, to) * (end - start) * MathF.Min(1.1f, wide);
                // Folded along its middle, so that it has a ridge.
                float Field(Vector3 p) { var d = Geo.Unit(p - first - way * Vector3.Dot(p - first, way)); return limb(p) - (0.034f + 0.030f * MathF.Pow(MathF.Max(0, Vector3.Dot(d, Geo.Across(front, way))), 6)) * t; }
                a *= wide;
                shop.Hammered(name, bone, Field, first, way, front, out_, [(0, -a * 0.9f, a * 0.9f), (length * 0.5f, -a, a), (length, -a * 0.8f, a * 0.8f)], 6, 0.018f * b, budget, Worn(first + way * length * 0.5f + front * 0.12f, Geo.Across(out_, way), way, 0.15f, sign));
                // The strap goes over the plate in front and lies on the leg behind.
                float limit = MathF.Cos(MathF.Min(170, a + 12) * MathF.PI / 180), inner = MathF.Cos(a * 0.92f * MathF.PI / 180);
                float Over(Vector3 p) { var d = p - first; float on = Geo.Smooth(limit, inner, Vector3.Dot(Geo.Unit(d - way * Vector3.Dot(d, way)), front)); return Geo.Lerp(limb(p) - 0.008f, Field(p) - 0.018f * b, on); }
                shop.Strap(name + " strap", [bone], Over, first + way * length * 0.52f, way, 0.028f * t, 0, brown, 12, [48, 24, 10, 0]);
            }
            Guard($"{side} bracer", "LowerArm" + mark, _clay["arm" + mark].Distance, elbow, wrist, 0.10f, 0.86f, 74, s > 0 ? 2 : 6, [44, 24, 12, 6]);
            // The shin alone: on the whole leg the plate would run out onto the foot, and into the ground when it bends.
            var shin = new Clay().Limb("shin").Tube(Vector3.Lerp(knee, heel, -0.1f), heel, V(0.132f, 0.158f) * t, V(0.115f, 0.132f) * t, V(0.098f, 0.108f) * t, X, 0);
            Guard($"{side} greave", "LowerLeg" + mark, shin.Distance, knee, heel, 0.02f, 0.62f, 70, -1, [36, 20, 10, 0]);
            Vector3 thigh = B(s * 0.10f, 1.12f, -0.66f);
            float over = 0.022f * b, ham = 40 * wide;
            shop.Hammered($"{side} thigh plate", "UpperLeg" + mark, p => Skin(p) - over, thigh, Geo.Unit(knee - hip), out_, Z, [(0.10f * b, -ham * 0.7f, ham * 0.7f), (0.24f * b, -ham, ham), (0.42f * b, -ham * 0.8f, ham * 0.8f)], 4, 0.018f * b, [40, 22, 12, 6], Worn(thigh + new Vector3(0, -0.24f, 0) * b, Z, -Y, 0.18f * b, s > 0 ? 4 : 7));

            // ---------------- leather
            shop.Strap($"{side} arm strap", ["UpperArm" + mark], _clay["arm" + mark].Distance, Vector3.Lerp(shoulder, elbow, 0.86f), elbow - shoulder, 0.030f * t, 0.016f * t, brown, 10, [36, 18, 8, 0]);
        }
        // Around its breast behind the front legs, and around the neck. The first carries the shoulder plates.
        shop.Strap("girth", ["Spine", "Chest"], Trunk, B(0, 1.12f, 0.02f), new Vector3(0, 0.05f, 1), 0.045f * b, 0.014f * b, brown, 12, [60, 30, 14, 0], 10);
        shop.Strap("collar", ["Chest", "Neck"], Trunk, N(0, 1.18f, 0.66f), new Vector3(0, -0.38f, 1), 0.040f * b, 0.020f * b, brown, 12, [60, 30, 14, 0], 10);

        // ---------------- a chain with three skulls, on the neck: on the chest it would come out of the head when that goes down
        Vector3 hook = Clay.Touch(Trunk, N(0, 1.10f, 0.72f), new Vector3(0, -0.75f, 0.66f), 0.9f * b) + new Vector3(0, -0.01f, 0.05f) * b;
        Vector3[] hangs = [hook, hook + new Vector3(0, -0.12f, 0.015f), hook + new Vector3(0, -0.235f, 0.02f), hook + new Vector3(0, -0.35f, 0.02f)];
        for (int i = 0; i < 3; i++) _bones.Add($"Loose{i + 1}", i == 0 ? "Neck" : $"Loose{i}", hangs[i], hangs[i + 1]);
        Vector3 Hang(float q) { float u = q * 3; int i = Math.Min(2, (int)u); return Vector3.Lerp(hangs[i], hangs[i + 1], u - i); }
        shop.Chain("chain", ["Loose1", "Loose2", "Loose3"], q => Hang(q * 0.80f), 0.016f, [36, 18, 0, 0], 5, 2);
        foreach (float s in (float[])[1, -1])
        {
            Vector3 start = Clay.Touch(Trunk, N(0, 1.16f, 0.68f), new Vector3(s * 1, -0.10f, 0.25f), 0.9f * b) + X * s * 0.022f;
            var low = hangs[1];
            Vector3 On(float q) { var p = Vector3.Lerp(start, low, q) - Y * 0.09f * MathF.Sin(q * MathF.PI); float d = Trunk(p); return d < 0.030f ? p + Geo.Unit(Clay.Slope(Trunk, p, 0.03f)) * (0.030f - d) : p; }
            shop.Chain(s > 0 ? "chain, left" : "chain, right", ["Neck", "Loose1"], On, 0.016f, [48, 24, 0, 0], 7, 8);
            var place = On(0.60f);
            shop.Skull(s > 0 ? "skull, left" : "skull, right", "Loose1", place - Y * 0.075f + Z * 0.02f, Geo.Unit(new Vector3(s * 0.45f, -0.1f, 1)), 0.080f, Geo.Rgb(0xB59A66), [60, 28, 10, 0]);
        }
        shop.Skull("skull", "Loose3", hangs[3], Z, 0.098f, Geo.Rgb(0xC9B283), [72, 34, 14, 6]);

        _covered = shop.Covers;

        // ---------------- short hair on the bridge of its nose, and scars that healed badly
        Mark(MarkKind.Tender, H(0, 0.060f, 0.40f), H(0, 0.070f, 0.28f), 0.045f * b, 0.7f);
        foreach (int i in (int[])[0, 1, 2]) Mark(MarkKind.Raw, B(-0.40f, 1.24f - i * 0.03f, -0.22f - i * 0.085f), B(-0.42f, 1.00f - i * 0.03f, -0.15f - i * 0.085f), 0.022f * b, 1);
        Mark(MarkKind.Raw, H(0.09f, 0.12f, 0.16f), H(0.15f, -0.02f, 0.10f), 0.016f * b, 1);
    }

    /// <summary>Signs that nobody can read any more, a few strokes each. 1 on a stroke.</summary>
    /// <param name="p">-1 to 1 over the plate.</param>
    private static float Signs(Vector2 p, uint seed)
    {
        const float cell = 0.50f;
        float most = 0;
        int cx = (int)MathF.Floor(p.X / cell + 0.5f), cy = (int)MathF.Floor(p.Y / (cell * 1.5f) + 0.5f);
        if (Math.Abs(cx) > 2 || Math.Abs(cy) > 1) return 0;
        var random = new Random((int)(seed * 7919 + (uint)(cx + 8) * 131 + (uint)(cy + 8) * 17));
        if (random.NextDouble() < 0.50) return 0;
        var q = p - new Vector2(cx * cell + ((float)random.NextDouble() - 0.5f) * 0.12f, cy * cell * 1.5f + ((float)random.NextDouble() - 0.5f) * 0.16f);
        float skew = ((float)random.NextDouble() - 0.5f) * 0.7f;
        q = new(q.X * MathF.Cos(skew) - q.Y * MathF.Sin(skew), q.X * MathF.Sin(skew) + q.Y * MathF.Cos(skew));
        for (int i = 0; i < 3; i++)
        {
            // One upright, the others lean against it, as if cut with a chisel.
            float x = i == 0 ? 0 : ((float)random.NextDouble() - 0.5f) * 0.10f, y = i == 0 ? 0 : ((float)random.NextDouble() - 0.5f) * 0.30f, turn = i == 0 ? ((float)random.NextDouble() - 0.5f) * 0.3f : (random.Next(2) * 2 - 1) * (0.6f + (float)random.NextDouble() * 0.5f), half = i == 0 ? 0.24f : 0.12f;
            var way = new Vector2(MathF.Sin(turn), MathF.Cos(turn));
            var d = q - new Vector2(x, y);
            float along = Math.Clamp(Vector2.Dot(d, way), -half, half), far = (d - way * along).Length(), thin = 0.024f * (1 - 0.75f * MathF.Abs(along) / half);
            most = MathF.Max(most, Geo.Smooth(thin * 1.5f, thin * 0.6f, far));
        }
        return most;
    }
}

using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// A living fuel tank: a beetle as wide as a small car, whose charred back has cracked over what burns inside. It breathes fire
/// through a muzzle and lets off heat through two chimneys. In metres of a sculpture 2 m tall.
/// </summary>
internal sealed partial class BugMaker
{
    /// <summary>Burnt shell for a piece between two points.</summary>
    private Cinder Charred(string name, Vector3 a, Vector3 b, Vector3 wide, float half) => new()
    {
        A = a, B = b, Wide = Geo.Across(wide, Geo.Unit(b - a)), Half = half, Shell = _look.Shell, Rust = _look.Plate, Joint = _look.Joint, Light = _look.Light, Hot = _look.Hot,
        Glow = _recipe["glow"], Worn = Geo.Clamp01(_recipe["worn"] + _wear * MathF.Min(1, _recipe["worn"] * 2)), Dirt = Geo.Clamp01(_recipe["dirt"] + _mud * MathF.Min(1, _recipe["dirt"] * 2)), Seed = Own(name),
    };

    /// <summary>A pipe that is open at its end: up the outside, over the rim, and down into it.</summary>
    /// <param name="ribs">The outside from its start to its rim.</param>
    /// <param name="hole">The inside from the rim down.</param>
    private void Pipe(string name, Slot slot, string bone, Rib[] ribs, Rib[] hole, Vector3 wide, int sides, int[] budget, Cinder finish, float density = 1) =>
        Pipe(name, slot, bone, ribs, hole, wide, sides, budget, fire => finish with { Fire = fire }, density);

    /// <param name="finish">Made for where it burns inside.</param>
    private void Pipe(string name, Slot slot, string bone, Rib[] ribs, Rib[] hole, Vector3 wide, int sides, int[] budget, Func<Func<Vector3, float>, IFinish> finish, float density = 1)
    {
        Clay outside = new(), inside = new();
        Limb o = outside.Limb("pipe"), h = inside.Limb("hole");
        void Lay(Limb l, Rib p, Rib q, float blend) { Vector2 a = new(p.Wide, p.High), b = new(q.Wide, q.High); l.Tube(p.At, q.At, a, (a + b) / 2, b, wide, blend); }
        for (int i = 0; i + 1 < ribs.Length; i++) Lay(o, ribs[i], ribs[i + 1], i == 0 ? 0 : ribs[i].High * 0.3f);
        for (int i = 0; i + 1 < hole.Length; i++) Lay(h, hole[i], hole[i + 1], 0);
        Vector3 rim = ribs[^1].At, end = Geo.Unit(rim - ribs[^2].At);
        float Skin(Vector3 p) => MathF.Max(MathF.Max(outside.Distance(p), Vector3.Dot(p - rim, end)), -inside.Distance(p));
        var c = new Cage();
        int outer = c.Chart(name, density), inner = c.Chart("inside of " + name, density * 0.7f), zone = c.Zone("bone:" + bone);
        int[]? last = null;
        void Put(Rib[] row, int i, Clay clay, int chart)
        {
            var way = Geo.Unit((i + 1 < row.Length ? Geo.Unit(row[i + 1].At - row[i].At) : default) + (i > 0 ? Geo.Unit(row[i].At - row[i - 1].At) : default));
            var side = Geo.Across(wide, way);
            // Always the same way round, also on the way back down.
            var ring = c.Ring(row[i].At, chart == inner ? -Vector3.Cross(way, side) : Vector3.Cross(way, side), side, Pieces.Around(sides), clay.Distance, MathF.Max(row[i].Wide, row[i].High) * 2.6f);
            if (last is not null) { c.Join(last, ring, _ => (chart, zone)); c.Cut(last[0], ring[0]); }
            last = ring;
        }
        for (int i = 0; i < ribs.Length; i++) Put(ribs, i, outside, outer);
        for (int i = 0; i < hole.Length; i++) Put(hole, i, inside, inner);
        Pieces.Close(c, last!, inner, zone);
        float round = ribs[^1].Wide;
        _parts.Add(new() { Name = name, Slot = slot, Skin = Skin, Cage = c, Finish = finish(p => Geo.Smooth(0.10f * round, -0.02f * round, inside.Distance(p)) * Geo.Smooth(0.02f * round, -0.70f * round, Vector3.Dot(p - rim, end))), Budget = budget, Finer = 1, Rounds = 2, Relax = 0.15f, SoftWeights = 0, Care = p => 1 + 5 * Geo.Smooth(round * 1.0f, round * 0.3f, MathF.Abs(Vector3.Dot(p - rim, end))) });
    }

    private void Scorcher()
    {
        const float hip = 0.74f;
        float fat = _fed, b = _body, t = _thick, l = _long, m = _mouth, full = MathF.Sqrt(_lamp) * (1 + 0.04f * fat);
        Vector3 B(float x, float y, float z) => new(x * b, hip * l + (y - hip) * b, z * b);
        Rib R(float x, float y, float z, float w, float h) => new(B(x, y, z), w * b, h * b);

        _bones.Add("Body", "Root", B(0, 0.86f, 0.10f), B(0, 0.92f, 0.80f));
        _bones.Add("Abdomen", "Body", B(0, 0.94f, 0.10f), B(0, 0.90f, -1.10f));
        _bones.Add("Belly", "Abdomen", B(0, 0.84f, -0.46f), B(0, 0.80f, -1.10f));
        _bones.Add("Head", "Body", B(0, 0.94f, 0.96f), B(0, 0.95f, 1.36f));

        // ---------------- a tank of fire, soft below, that swells between the plates
        Vector3[] hips = [.. ((float[])[0.62f, 0.20f, -0.22f]).Select(z => B(0.52f, hip, z))];
        Hull("breast", Slot.Skin, "Body", [R(0, 0.73f, -0.05f, 0.58f, 0.38f), R(0, 0.70f, 0.45f, 0.65f, 0.43f), R(0, 0.80f, 0.94f, 0.42f, 0.30f)], X, 10, 1, [200, 84, 28, 0],
            Charred("breast", B(0, 0.8f, -0.1f), B(0, 0.85f, 1.0f), X, 0.55f * b) with { Tender = p => Geo.Smooth(0.60f, 0.35f, MathF.Abs(p.X) / b) * 0.9f, Heat = p => 0.38f }, 0.8f, split: true, more: k => { foreach (var h in hips) foreach (var (_, s) in Sides) k.Ball(Geo.Mirror(h, s), 0.15f * t, 0.08f); });
        float Up(Vector3 p) => (p.Y - hip * l) / b + hip;
        var belly = Hull("belly", Slot.Skin, "Belly", [R(0, 0.80f, 0.10f, 0.58f * full, 0.38f * full), R(0, 0.74f + 0.10f * fat, -0.30f, 0.84f * full, 0.51f * full), R(0, 0.74f + 0.10f * fat, -0.76f, 0.80f * full, 0.49f * full), R(0, 0.82f + 0.04f * fat, -1.08f, 0.44f * full, 0.32f * full)], X, 14, 1, [380, 160, 60, 0],
            Stretched("belly", Charred("belly", B(0, 0.84f, 0.15f), B(0, 0.84f, -1.25f), X, 0.84f * b) with { Grain = 0.24f, Tender = p => Geo.Smooth(0.86f, 0.62f, Up(p)) * 0.85f, Heat = p => Geo.Lerp(0.46f, 0.84f, Geo.Smooth(0.80f, 1.05f, Up(p))) }, B(0, 1.0f, 0.15f), B(0, 1.0f, -1.25f), 0.55f * b, p => Geo.Smooth(0.95f, 1.12f, Up(p)) * 0.8f), 1.0f, split: true);

        // ---------------- a back of thick plates with gaps between them
        var shield = Hull("shield", Slot.Chitin, "Body", [R(0, 1.12f, 0.08f, 0.74f, 0.140f), R(0, 1.15f, 0.36f, 0.84f, 0.210f), R(0, 1.10f, 0.72f, 0.70f, 0.190f), R(0, 1.03f, 1.02f, 0.42f, 0.120f)], X, 14, 1, [340, 140, 46, 0],
            Charred("shield", B(0, 1.15f, 0.02f), B(0, 1.05f, 1.08f), X, 0.85f * b) with { Heat = _ => 0.17f }, 1.2f, split: true, more: k =>
            {
                foreach (var (_, s) in Sides)
                {
                    k.Tube(B(s * 0.34f, 1.22f, 0.50f), B(s * 0.37f, 1.40f, 0.42f), 0.17f * b, 0.15f * b, 0.13f * b, 0.09f * b);
                    k.Tube(B(s * 0.62f, 1.12f, 0.62f), B(s * 0.90f, 1.02f, 0.18f), new Vector2(0.13f, 0.08f) * b, new Vector2(0.13f, 0.08f) * b, new Vector2(0.07f, 0.05f) * b, X, 0.06f * b);
                }
                k.Tube(B(0, 1.27f, 0.10f), B(0, 1.17f, 0.90f), 0.07f * b, 0.09f * b, 0.05f * b, 0.09f * b);
            });
        var plates = new Dictionary<string, Func<Vector3, float>>();
        foreach (var (mark, s) in Sides)
        {
            _bones.Add("Shell" + mark, "Abdomen", B(s * 0.16f, 1.20f, 0.06f), B(s * 0.24f, 1.10f, -1.20f));
            for (int i = 0; i < 3; i++)
            {
                // Pushed to the sides, up, and away from each other.
                float z = 0.02f - i * (0.425f + 0.055f * fat) - 0.05f * fat, w = new[] { 0.430f, 0.445f, 0.370f }[i], x = w + 0.012f + 0.15f * fat, y = new[] { 1.175f, 1.180f, 1.075f }[i] + 0.10f * fat, down = new[] { -0.01f, -0.045f, -0.19f }[i];
                var tilt = Geo.Unit(new(1, -(0.50f + 0.18f * fat) * s, 0));
                Rib C(float dx, float dy, float dz, float ww, float h) => R(s * (x + dx), y + dy, z + dz, ww, h);
                plates[mark + i] = Hull($"plate {i + 1} {mark}", Slot.Chitin, "Shell" + mark, [C(0, 0, -0.02f, w * 0.92f, 0.065f), C(0.01f, 0.040f + down * 0.35f, -0.19f, w, 0.105f), C(0, 0.035f + down, -0.365f, w * 0.90f, 0.060f)], tilt, 12, 1, [150, 62, 24, 0],
                    Charred($"plate {i + 1} {mark}", B(s * x, y, z + 0.02f), B(s * x, y + down, z - 0.40f), tilt, w * b) with { Heat = _ => 0.16f }, 1.15f, split: true).Skin;
            }
            _landmarks["plate " + mark] = B(s * 0.38f, 1.24f, -0.59f);
        }

        // ---------------- head: a low wedge around a muzzle
        var head = Hull("head", Slot.Chitin, "Head", [R(0, 0.94f, 0.96f, 0.32f, 0.20f), R(0, 0.96f, 1.14f, 0.42f, 0.215f), R(0, 0.95f, 1.33f, 0.29f, 0.180f)], X, 12, 1, [240, 100, 34, 0],
            Charred("head", B(0, 0.95f, 0.88f), B(0, 0.95f, 1.45f), X, 0.36f * b) with { Grain = 0.14f, Size = 0.7f, Soft = new(0.16f, 0), Heat = _ => 0.14f }, 1.5f, split: true, more: k =>
            {
                foreach (var (_, s) in Sides) { k.Tube(B(s * 0.15f, 1.15f, 1.02f), B(s * 0.33f, 1.07f, 1.33f), 0.055f * b, 0.075f * b, 0.040f * b, 0.05f * b); k.Ball(B(s * 0.27f, 0.85f, 1.28f), 0.11f * b, 0.05f * b); }
            });
        float g = MathF.Sqrt(m);
        Vector3 root = B(0, 0.95f, 1.30f), muzzle = root + Z * 0.46f * b * g;
        Rib S(float along, float w, float h) => new(Vector3.Lerp(root, muzzle, along), w * b * m, h * b * m);
        _bones.Add("Snout", "Head", root, muzzle);
        Pipe("snout", Slot.Chitin, "Snout", [S(0, 0.200f, 0.175f), S(0.36f, 0.165f, 0.150f), S(0.74f, 0.180f, 0.165f), S(1, 0.225f, 0.205f)], [S(1, 0.168f, 0.150f), S(0.84f, 0.132f, 0.118f), S(0.66f, 0.108f, 0.097f), S(0.56f, 0.060f, 0.054f)], X, 12, [260, 110, 44, 0],
            Charred("snout", root, muzzle, X, 0.2f * b * m) with { Grain = 0.12f, Size = 0.6f, Worn = 0.9f * _recipe["worn"], Heat = p => 0.12f + 0.22f * Geo.Smooth(0.75f, 0.1f, Geo.Along(p, root, muzzle)) }, 1.5f);
        foreach (var (mark, s) in Sides)
        {
            Vector3 jaw = B(s * 0.28f, 0.85f, 1.30f), tip = jaw + new Vector3(-s * 0.03f, 0.02f, 0.54f) * b * g;
            _bones.Add("Shear" + mark, "Head", jaw, jaw + new Vector3(s * 0.02f, 0, 0.54f) * b * g);
            _parts.Add(Pieces.Spike("shear " + mark, Slot.Claws, "Shear" + mark, jaw - Z * 0.03f * b, jaw + new Vector3(s * 0.26f, -0.03f, 0.30f) * b * g, tip, 0.088f * b, 5, 6, [70, 32, 12, 0], Charred("shear " + mark, jaw, tip, X, 0.2f * b) with { Grain = 0.10f, Size = 0.4f, Heat = p => 0.20f * Geo.Smooth(0.4f, 0.1f, Geo.Along(p, jaw, tip)) }, 1.5f, X, 0.7f, Ends(jaw, tip)));
            for (int i = 0; i < 3; i++) Bead($"eye {i + 1} {mark}", "Head", head.Skin, B(s * 0.21f, 0.96f, 1.28f - i * 0.09f), new(s * (0.80f + i * 0.2f), 0.30f + i * 0.12f, 0.55f - i * 0.40f), (0.034f - i * 0.007f) * _eyes * b, [18, 8, i == 0 ? 4 : 0, 0]);

            // ---------------- chimneys
            float tall = MathF.Sqrt(_spikes);
            Vector3 foot = B(s * 0.35f, 1.33f, 0.47f), lean = new(s * 0.17f, 0.62f, -0.50f), bent = new(0, 0.05f, 0.09f);
            Rib H(float q, float r) => new(foot + (lean * q + bent * 4 * q * (1 - q)) * b * tall, r * b, r * b);
            _bones.Add("Horn" + mark, "Body", foot, H(1, 0).At);
            var (low, top) = (H(0, 0).At, H(1, 0).At);
            Pipe("chimney " + mark, Slot.Horn, "Horn" + mark, [H(0, 0.170f), H(0.33f, 0.125f), H(0.68f, 0.100f), H(1, 0.128f)], [H(1, 0.090f), H(0.85f, 0.066f), H(0.64f, 0.035f)], X, 8, [120, 52, 20, 0],
                Charred("chimney " + mark, low, top, X, 0.12f * b) with { Grain = 0.13f, Size = 0.6f, Heat = p => 0.34f * Geo.Smooth(0.55f, 0.05f, Geo.Along(p, low, top)) }, 1.2f);
            _landmarks["chimney " + mark] = Vector3.Lerp(low, top, 0.5f) + X * s * 0.1f * b;
            _top = MathF.Max(top.Y + 0.128f * b * MathF.Abs(Geo.Unit(lean).Z), B(0, 1.40f, 0).Y);
        }

        if (_eaten)
        {
            Scrap("scrap 1", "Body", shield.Skin, B(0.10f, 1.05f, 0.66f), new(0.2f, 1, 0.2f), new(0.4f, 0, -1), 0.23f * b, 0.42f * b, 0.030f * b, 0);
            Scrap("scrap 2", "Body", shield.Skin, B(-0.58f, 1.00f, 0.48f), new(-0.5f, 1, 0), new(-0.5f, 0, -1), 0.17f * b, 0.33f * b, 0.028f * b, 1);
            Scrap("scrap 3", "ShellL", plates["L1"], B(0.62f, 1.15f, -0.66f), new(0.6f, 1, 0), new(0.3f, 0, -1), 0.15f * b, 0.27f * b, 0.026f * b, 2);
            Silken("silk 1", "Body", shield.Skin, B(-0.40f, 1.05f, 0.74f), new(-0.4f, 1, 0.2f), B(0.55f, 1.05f, 0.30f), new(0.5f, 1, 0), -0.05f * b, 0.012f * b);
            Silken("silk 2", "ShellR", plates["R0"], B(-0.80f, 1.10f, -0.22f), new(-1, 0.3f, 0), B(-1.18f, 0.55f, -0.26f), default, 0.02f * b, 0.014f * b);
            Silken("silk 3", "ShellL", plates["L2"], B(0.70f, 1.05f, -1.12f), new(1, 0.2f, 0), B(0.98f, 0.50f, -1.20f), default, 0.02f * b, 0.012f * b);
        }

        if (_armoured) ScorcherArmour(shield.Skin, plates, head.Skin, B);

        // ---------------- legs like short pillars, knees above the back
        (string Name, float Knee, float KneeZ, float Foot, float FootZ)[] rows = [("F", 0.43f, 0.26f, 0.56f, 0.46f), ("M", 0.52f, 0.00f, 0.66f, -0.02f), ("B", 0.43f, -0.30f, 0.56f, -0.62f)];
        float f = MathF.Sqrt(t);
        foreach (var (mark, s) in Sides)
            for (int i = 0; i < 3; i++)
            {
                var (row, kneeX, kneeZ, footX, footZ) = rows[i];
                t = Leg(i);
                Vector3 joint = Geo.Mirror(hips[i], s), out_ = Geo.Unit(new(s * footX, 0, footZ)), knee = joint + new Vector3(s * kneeX, 0.62f, kneeZ) * l, ankle = new Vector3(joint.X, 0, joint.Z) + new Vector3(s * footX, 0, footZ) * l + Y * 0.17f * f, toe = ankle with { Y = 0 } + out_ * 0.13f * f;
                string leg = row + mark;
                _bones.Add("Upper" + leg, "Body", joint, knee);
                _bones.Add("Lower" + leg, "Upper" + leg, knee, ankle);
                _bones.Add("Foot" + leg, "Lower" + leg, ankle, toe);
                Vector3 across = Geo.Unit(Vector3.Cross(knee - joint, ankle - knee)), up = Geo.Unit(Vector3.Cross(across, knee - joint)), shin = Geo.Unit(ankle - knee), outer = Geo.Unit(Vector3.Cross(across, shin));
                if (up.Y < 0) up = -up;
                if (Vector3.Dot(outer, out_) < 0) outer = -outer;
                var thigh = Hull("thigh " + leg, Slot.Chitin, "Upper" + leg, [new(joint, 0.100f * t, 0.120f * t), new(Vector3.Lerp(joint, knee, 0.45f) + up * 0.03f * t, 0.125f * t, 0.190f * t), new(Vector3.Lerp(joint, knee, 0.97f), 0.092f * t, 0.115f * t)], across, 8, 1, [92, 40, 16, 0],
                    Charred("thigh " + leg, joint, knee, across, 0.10f * t) with { Grain = 0.17f, Size = 0.7f, Soft = new(0.14f, 0.07f), Heat = p => 0.20f }, 1.0f, stiff: true);
                if (_armoured) Scale("thigh scale " + leg, "Upper" + leg, thigh.Skin, Vector3.Lerp(joint, knee, 0.50f), up, Geo.Unit(knee - joint), 0.150f * t, 0.62f * l, 0.040f * t);
                Hull("shin " + leg, Slot.Chitin, "Lower" + leg, [new(knee, 0.082f * t, 0.096f * t), new(Vector3.Lerp(knee, ankle, 0.27f) + outer * 0.02f * t, 0.108f * t, 0.142f * t), new(Vector3.Lerp(knee, ankle, 0.75f), 0.074f * t, 0.088f * t), new(ankle, 0.088f * t, 0.098f * t)], across, 8, 0, [80, 36, 18, 0],
                    Charred("shin " + leg, knee, ankle, across, 0.08f * t) with { Grain = 0.15f, Size = 0.6f, Soft = new(0.10f, 0), Heat = p => 0.22f * Geo.Smooth(0.7f, 0.2f, Geo.Along(p, knee, ankle)) }, 1.0f, stiff: true);
                for (int k = 0; k < 2; k++)
                {
                    // Two blunt hooves, so that so much weight stands on something.
                    var way = Geo.Unit((out_ + across * (k == 0 ? 0.55f : -0.55f)) with { Y = 0 });
                    Thorn($"hoof {k + 1} {leg}", Slot.Claws, "Foot" + leg, ankle + Y * 0.02f * f, ankle with { Y = 0.075f * f } + way * 0.11f * f, ankle with { Y = 0.005f } + way * 0.20f * f, 0.088f * f, 2, 5, [22, 12, 6, 0], 0.9f);
                }
                Vector3 spur = Vector3.Lerp(knee, ankle, 0.10f) + outer * 0.085f * t;
                Thorn("spur " + leg, Slot.Horn, "Lower" + leg, spur, spur + outer * 0.06f * t - shin * 0.05f * _spikes, spur + outer * 0.07f * t - shin * 0.17f * _spikes, 0.055f * t, 2, 5, [14, 8, 0, 0], 0.8f);
                Far("leg " + leg, ["Upper" + leg, "Lower" + leg], [new(joint, 0.13f * t, 0.16f * t), new(knee, 0.125f * t, 0.15f * t), new(toe, 0.06f * f, 0.06f * f)], across, 3, 8, Charred("far leg", joint, knee, across, 0.1f * t) with { Heat = _ => 0.05f }, bent: true);
                if (i == 1) _landmarks["knee " + mark] = knee;
            }

        // ---------------- all of it again, for when it is a few pixels high
        Func<Vector3, float> gaps = p =>
        {
            float x = MathF.Abs(p.X) / b, z = p.Z / b, row = (0.02f - z) / 0.425f;
            return z > 0.05f || Up(p) < 0.95f ? 0 : MathF.Max(Geo.Smooth(0.10f + 0.14f * fat, 0.05f + 0.12f * fat, x), Geo.Smooth(0.13f, 0.06f, MathF.Abs(row - MathF.Round(row))));
        };
        Far("back", ["Body", "Abdomen"], [R(0, 0.98f, 1.06f, 0.40f, 0.17f), R(0, 0.98f, 0.40f, 0.86f, 0.42f), R(0, 0.90f + 0.08f * fat, -0.40f, 0.88f + 0.16f * fat, 0.44f + 0.10f * fat), R(0, 0.86f + 0.04f * fat, -1.22f, 0.42f + 0.12f * fat, 0.28f + 0.08f * fat), R(0, 0.84f, -1.34f, 0.10f, 0.07f)], X, 6, 46, FarBack(Charred("far back", B(0, 1, 1), B(0, 0.9f, -1.2f), X, 0.75f * b) with { Heat = _ => 0.12f, Fire = gaps }), bent: true);
        Far("belly", ["Belly"], [R(0, 0.74f, 0.08f, 0.46f, 0.30f), R(0, 0.68f, -0.50f, 0.74f, 0.46f), R(0, 0.76f, -1.12f, 0.30f, 0.24f)], X, 5, 18, Charred("far belly", B(0, 0.8f, 0.1f), B(0, 0.8f, -1.2f), X, 0.7f * b) with { Heat = _ => 0.6f }, bent: true);
        Far("head", ["Head", "Snout"], [R(0, 0.95f, 0.94f, 0.32f, 0.20f), R(0, 0.96f, 1.20f, 0.40f, 0.21f), S(0.9f, 0.18f, 0.17f)], X, 4, 12, Charred("far head", B(0, 0.95f, 0.9f), muzzle, X, 0.3f * b) with { Heat = _ => 0.05f, Fire = p => Geo.Smooth(muzzle.Z - 0.16f * b, muzzle.Z - 0.08f * b, p.Z) }, true);
        Far("muzzle", ["Snout"], [S(0.86f, 0.19f, 0.18f), S(1.0f, 0.20f, 0.19f), S(1.12f, 0.05f, 0.05f)], X, 4, 12, Charred("far muzzle", root, muzzle, X, 0.2f * b) with { Fire = _ => 1 }, true);
        foreach (var (mark, s) in Sides)
        {
            Vector3 low = _bones.Bones[_bones["Horn" + mark]].Joint, top = _bones.Bones[_bones["Horn" + mark]].End;
            Far("chimney " + mark, ["Horn" + mark], [new(low, 0.15f * b, 0.15f * b), new(top, 0.10f * b, 0.10f * b), new(top + Geo.Unit(top - low) * 0.02f * b, 0.03f * b, 0.03f * b)], X, 3, 8, Charred("far chimney", low, top, X, 0.1f * b) with { Heat = _ => 0, Fire = p => Geo.Smooth(0.84f, 0.95f, Geo.Along(p, low, top)) });
        }
        (_landmarks["nose"], _landmarks["back"]) = (B(0, 1.10f, 1.30f), B(0, 1.34f, 0.36f));
    }
}

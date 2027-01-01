using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The lantern moth: a small, dense body in fluff, a hind body that is one long lamp with a sting under its end, and four broad
/// ragged wings, each with an eye that glows. In metres of the finished monster. It never stands: the middle of its body is
/// <see cref="Hangs"/> above the ground, so that it can beat its wings there without touching it.
/// </summary>
internal sealed partial class BugMaker
{
    private const float Hangs = 1.30f;
    /// <summary>From the tip of its lowest leg to its highest feeler.</summary>
    private const float MothTall = 0.90f;
    private float? _middle;

    private void Moth()
    {
        float b = _body, t = _thick, l = _long;
        Vector3 B(float x, float y, float z) => new(x * b, Hangs + y * b, z * b);
        Rib R(float x, float y, float z, float w, float h) => new(B(x, y, z), w * b, h * b);
        _middle = Hangs;
        bool bat = _recipe.Take.EndsWith(Bug.Batwing);

        _bones.Add("Body", "Root", B(0, 0, 0.06f), B(0, 0.02f, 0.48f));
        _bones.Add("Head", "Body", B(0, 0.02f, 0.47f), B(0, -0.01f, 0.76f));

        // ---------------- a dense body in fluff
        Vector3 wine = Fluffy;
        Pelt Fluff(string name, IReadOnlyList<(Vector3, Vector3, float)> grain, float dark = 1, Vector3? back = null) => new()
        {
            Palette = new(back ?? wine * 0.80f * dark, wine * 0.72f * dark, wine * 0.50f * dark, wine, wine * 0.34f, wine * 0.8f), Bone = new(0.6f, 0.55f, 0.45f), Marks = [], Grain = grain, Bare = 0, Wounds = 0, Wet = 0.12f,
            Dirt = 0, Depth = 0.55f, Seed = Own(name),
        };
        (Vector3, Vector3, float)[] lies = [(B(0, 0, 0.55f), B(0, -0.05f, -0.30f), 0.4f * b)];
        var trunk = Hull("trunk", Slot.Hair, "Body", [R(0, 0.010f, 0.50f, 0.130f, 0.125f), R(0, 0.030f, 0.34f, 0.205f, 0.195f), R(0, 0.020f, 0.12f, 0.220f, 0.205f), R(0, -0.010f, -0.08f, 0.165f, 0.155f)], X, 12, 1, [250, 96, 30, 0],
            Fluff("trunk", lies), 1.2f, split: true, more: k => { foreach (var (_, s) in Sides) k.Tube(B(s * 0.12f, 0.12f, 0.33f), B(s * 0.12f, 0.10f, -0.02f), 0.085f * b, 0.09f * b, 0.075f * b, 0.06f * b); });
        int tuft = 0;
        void Tuft(string bone, Vector3 root, Vector3 way, float length, float wide, Vector3 across, float dark = 1, int[]? budget = null)
        {
            // Scales lie where these would grow.
            if (_armoured && MathF.Abs(root.X) < 0.075f * b && root.Y > Hangs) return;
            way = Geo.Unit(way);
            Vector3 tip = root + way * length * b;
            string name = $"tuft {++tuft}";
            _parts.Add(Pieces.Spike(name, Slot.Hair, bone, root - way * 0.04f * b, root + way * length * 0.45f * b + Y * 0.02f * b, tip, wide * b, 2, 4, budget ?? [12, 6, 0, 0], Fluff(name, [(root, tip, 1)], dark), 0.8f, across, 0.40f));
        }
        // A ruff around the neck, and a skirt over the root of the lamp.
        for (int i = 0; i < 11; i++)
        {
            float a = (i - 5) * 0.50f, x = MathF.Sin(a), y = MathF.Cos(a);
            Tuft("Body", B(x * 0.150f, 0.025f + y * 0.145f, 0.43f), new(x * 0.95f, y * 0.95f, 0.35f - (i % 2) * 0.75f), 0.150f + (i % 2) * 0.05f, 0.088f, new(y, -x, 0), 1.25f);
        }
        for (int i = 0; i < 7; i++)
        {
            float a = (i - 3) * 0.62f, x = MathF.Sin(a), y = MathF.Cos(a);
            Tuft("Body", B(x * 0.150f, -0.005f + y * 0.140f, -0.06f), new(x * 0.40f, y * 0.32f + 0.05f, -1), 0.22f, 0.092f, new(y, -x, 0), 0.9f);
        }
        // Rows on its back and sides, each over the root of the next.
        for (int i = 0; i < 10; i++)
        {
            int row = i < 5 ? 0 : 1;
            float a = (i % 5 - 2) * 0.62f + row * 0.15f, x = MathF.Sin(a), y = MathF.Cos(a);
            Tuft("Body", B(x * 0.195f, 0.020f + y * 0.185f, 0.27f - row * 0.17f), new(x * 0.55f, y * 0.42f, -1), 0.21f, 0.098f, new(y, -x, 0), 1.0f + (i * 7 % 3) * 0.12f, [9, 4, 0, 0]);
        }

        // ---------------- head: small, of the same shell as the rest of the hive
        var head = Hull("head", Slot.Chitin, "Head", [R(0, 0.015f, 0.48f, 0.085f, 0.080f), R(0, 0.010f, 0.59f, 0.120f, 0.098f), R(0, -0.015f, 0.69f, 0.082f, 0.070f), R(0, -0.040f, 0.75f, 0.040f, 0.036f)], X, 10, 1, [130, 52, 18, 0],
            Plated("head", B(0, 0.01f, 0.46f), B(0, -0.04f, 0.79f), X, 0.12f * b).With(ridges: 3, size: 0.5f, soft: new(0.22f, 0)), 1.5f, split: true, more: k => { foreach (var (_, s) in Sides) k.Ball(B(s * 0.085f, 0.015f, 0.640f), 0.045f * b, 0.03f * b); });
        foreach (var (mark, s) in Sides)
        {
            Bead("eye 1 " + mark, "Head", head.Skin, B(s * 0.05f, 0.015f, 0.64f), new(s * 0.9f, 0.18f, 0.55f), 0.029f * _eyes * b, [18, 8, 4, 0]);
            Bead("eye 2 " + mark, "Head", head.Skin, B(s * 0.03f, 0.02f, 0.62f), new(s * 0.45f, 0.95f, 0.35f), 0.017f * _eyes * b, [10, 0, 0, 0]);
            Vector3 lip = B(s * 0.030f, -0.060f, 0.745f);
            Thorn("palp " + mark, Slot.Claws, "Head", lip, lip + new Vector3(s * 0.035f, -0.03f, 0.05f) * b * _mouth * (bat ? 1.5f : 1), lip + new Vector3(-s * 0.012f, -0.13f, 0.035f) * b * _mouth * (bat ? 1.6f : 1), 0.020f * b, 2, 4, [10, 4, 0, 0]);

            // ---------------- feelers like combs
            float f = MathF.Sqrt(_spikes);
            Vector3 root = B(s * 0.050f, 0.085f, 0.620f), bend = root + new Vector3(s * 0.16f, 0.20f, 0.12f) * b * f, tip = root + new Vector3(s * 0.40f, 0.215f, 0.30f) * b * f;
            _bones.Add("Feeler" + mark, "Head", root, tip);
            Vector3 On(float q) => Vector3.Lerp(Vector3.Lerp(root, bend, q), Vector3.Lerp(bend, tip, q), q);
            Thorn("feeler " + mark, Slot.Horn, "Feeler" + mark, root, bend, tip, 0.014f * b, 4, 4, [22, 0, 0, 0], 0.8f);
            var plane = Geo.Unit(Vector3.Cross(tip - root, bend - root));
            // From farther away the comb is one leaf.
            Thorn("comb " + mark, Slot.Horn, "Feeler" + mark, root, bend, tip, 0.062f * b, 3, 4, [0, 12, 6, 0], 0.5f, plane, 0.10f);
            for (int i = 0; i < 7; i++) foreach (int side in (int[])[1, -1])
            {
                float q = 0.20f + i * 0.115f;
                Vector3 way = Geo.Unit(On(q + 0.04f) - On(q - 0.04f)), at = On(q), to = at + Geo.Unit(plane * side + way * 0.45f - Y * 0.15f) * (0.105f - MathF.Abs(i - 2.5f) * 0.013f) * b * f;
                Thorn($"tooth {i + 1}{(side > 0 ? "a" : "b")} {mark}", Slot.Horn, "Feeler" + mark, at, Vector3.Lerp(at, to, 0.5f) - Y * 0.004f, to, 0.0085f * b, 1, 3, [4, 0, 0, 0], 0.45f);
            }
        }

        // ---------------- the lamp: three pieces that bend, as one light in dark rings
        float g = _lamp;
        Vector3 A = B(0, -0.010f, -0.055f), E = B(0, -0.110f, -1.060f);
        Rib L(float q, float r) => new(Vector3.Lerp(A, E, q), r * g * b, r * g * b * 0.96f);
        var axis = (A - E) / 2;
        var light = new Ringed
        {
            Lamp = new() { Middle = (A + E) / 2, Axis = axis * 1.5f, Radius = 0.17f * g * b, Light = _look.Light, Hot = _look.Hot, Joint = _look.Joint, Glow = _recipe["glow"], Pink = Heart, Seed = Own("lantern") },
            Tight = 1 / (1 + 0.8f * _fed), A = A, B = E, Dark = Tone(0x24141E), Worn = _recipe["worn"], Seed = Own("rings"),
        };
        Rib[][] cells = [[L(0.00f, 0.125f), L(0.17f, 0.172f), L(0.34f, 0.168f)], [L(0.33f, 0.166f), L(0.50f, 0.186f), L(0.67f, 0.160f)], [L(0.66f, 0.158f), L(0.82f, 0.150f), L(0.97f, 0.082f)]];
        for (int i = 0; i < 3; i++)
        {
            _bones.Add("Lamp" + (i + 1), i == 0 ? "Body" : "Lamp" + i, cells[i][0].At, i < 2 ? cells[i + 1][0].At : E);
            Hull("lantern " + (i + 1), Slot.Skin, "Lamp" + (i + 1), cells[i], X, 10, 1, [112, 48, 18, 0], light, 1.15f, split: true, open: true);
        }
        _landmarks["lantern"] = cells[1][1].At + X * cells[1][1].Wide;

        // ---------------- the sting, black, under the end of the lamp
        Vector3 bulb = Vector3.Lerp(A, E, 0.90f) - Y * 0.085f * g * b, point = bulb + new Vector3(0, -0.20f, -0.185f) * b * _mouth;
        _bones.Add("Sting", "Lamp3", bulb, point);
        var black = Tone(0x120C12);
        _parts.Add(Pieces.Spike("sting", Slot.Claws, "Sting", bulb + new Vector3(0, 0.05f, 0.02f) * b, bulb + new Vector3(0, -0.07f, -0.17f) * b * _mouth, point, 0.052f * b, 5, 6, [48, 22, 10, 0], new Growth { Root = bulb, Tip = point, AtRoot = black * 1.6f, AtTip = black, Rings = 5, Rough = 0.16f, Seed = Own("sting") }, 1.2f, care: Ends(bulb, point)));
        foreach (var (mark, s) in Sides) Thorn("hook " + mark, Slot.Claws, "Lamp3", bulb + new Vector3(s * 0.05f * b, 0.05f * b, 0), bulb + new Vector3(s * 0.085f, -0.03f, -0.04f) * b, bulb + new Vector3(s * 0.050f, -0.10f, -0.09f) * b, 0.024f * b, 2, 4, [10, 0, 0, 0], color: black);
        _landmarks["sting"] = point;

        // ---------------- six short legs that only dangle
        (string Name, float Z, float Out, float KneeZ, float FootZ)[] rows = [("F", 0.36f, 0.17f, 0.13f, 0.02f), ("M", 0.19f, 0.19f, 0.01f, -0.09f), ("B", 0.02f, 0.16f, -0.13f, -0.21f)];
        foreach (var (mark, s) in Sides)
            foreach (var (row, z, wide, kneeZ, footZ) in rows)
            {
                t = Leg(row == "F" ? 0 : 1);
                string leg = row + mark;
                Vector3 hip = B(s * 0.095f, -0.125f, z), knee = hip + new Vector3(s * wide, -0.075f, kneeZ) * l, toe = hip + new Vector3(s * wide * 0.72f, -0.325f, footZ) * l;
                _bones.Add("Upper" + leg, "Body", hip, knee);
                _bones.Add("Lower" + leg, "Upper" + leg, knee, toe);
                var across = Geo.Unit(Vector3.Cross(knee - hip, toe - knee));
                Hull("thigh " + leg, Slot.Chitin, "Upper" + leg, [new(hip, 0.024f * t, 0.030f * t), new(Vector3.Lerp(hip, knee, 0.5f), 0.026f * t, 0.036f * t), new(knee, 0.018f * t, 0.022f * t)], across, 6, 0, [32, 12, 6, 0],
                    Plated("thigh " + leg, hip, knee, across, 0.028f * t).With(ridges: 2, size: 0.35f, soft: new(0.15f, 0.08f)), 0.9f, stiff: true);
                Thorn("shin " + leg, Slot.Chitin, "Lower" + leg, knee, Vector3.Lerp(knee, toe, 0.5f) + new Vector3(s * 0.035f, 0, 0) * l, toe, 0.021f * t, 3, 4, [16, 8, 6, 0], 0.8f);
            }

        // ---------------- wings
        foreach (var (mark, s) in Sides)
        {
            if (bat) { BatWing(mark, s, B(s * 0.120f, 0.120f, 0.300f), B(s * 0.110f, 0.060f, 0.040f)); continue; }
            Wing("Fore", mark, s, B(s * 0.120f, 0.130f, 0.300f), 0.42f, -0.62f, [1.36f, 1.50f, 1.53f, 1.46f, 1.35f, 1.24f, 1.12f, 0.97f, 0.76f], 0.20f, 0.16f, 0.64f, 3.1f, 0.104f);
            Wing("Hind", mark, s, B(s * 0.110f, 0.085f, 0.060f), -0.16f, -1.46f, [0.95f, 1.08f, 1.12f, 1.11f, 1.14f, 1.10f, 0.98f, 0.94f, 0.70f], 0.10f, 0.17f, 0.60f, 3.6f, 0.087f);
        }

        if (_eaten)
        {
            Scrap("scrap 1", "Body", trunk.Skin, B(0.03f, 0.03f, 0.17f), new(0.25f, 1, 0), new(0.35f, 0, -1), 0.105f * b, 0.20f * b, 0.016f * b, 0);
            Silken("silk 1", "Body", trunk.Skin, B(-0.08f, 0.02f, 0.30f), new(-0.5f, 1, 0), B(0.08f, 0.01f, 0.02f), new(0.6f, 1, 0), -0.03f * b, 0.006f * b);
            Silken("silk 2", "Body", trunk.Skin, B(0.10f, -0.02f, 0.06f), new(1, -0.4f, 0), B(0.24f, -0.52f, -0.06f), default, 0.02f * b, 0.006f * b);
            Silken("silk 3", "Body", trunk.Skin, B(-0.10f, -0.02f, 0.22f), new(-1, -0.4f, 0), B(-0.20f, -0.44f, 0.16f), default, 0.02f * b, 0.005f * b);
        }

        if (_armoured) MothArmour(trunk.Skin, head.Skin, cells, B);

        // ---------------- all of it again, for when it is a few pixels high
        Far("trunk", ["Body", "Head"], [R(0, -0.03f, 0.76f, 0.050f, 0.045f), R(0, 0.02f, 0.46f, 0.190f, 0.165f), R(0, 0.02f, 0.20f, 0.300f, 0.245f), R(0, -0.01f, -0.10f, 0.170f, 0.160f)], X, 4, 24, Fluff("far trunk", lies, 1, _armoured ? Vector3.Lerp(wine, _look.Armour, 0.7f) : null), bent: true);
        Far("lantern", ["Lamp1", "Lamp2", "Lamp3"], [new(A, 0.12f * g * b, 0.12f * g * b), new(Vector3.Lerp(A, E, 0.33f), 0.19f * g * b, 0.19f * g * b), new(Vector3.Lerp(A, E, 0.67f), 0.185f * g * b, 0.185f * g * b), new(E, 0.05f * g * b, 0.05f * g * b)], X, 5, 30, light, bent: true);
        _top = MothTall;
        (_landmarks["nose"], _landmarks["back"]) = (B(0, -0.03f, 0.79f), B(0, 0.22f, 0.15f));
    }

    private Vector3 Fluffy => _recipe.Colour("fluff", Tone(0x57293D));
    private Vector3 Winged => _recipe.Colour("wings", Tone(Bug.Kind(_recipe.Take) == "wirewasp" ? 0xDA8420 : _recipe.Take.EndsWith(Bug.Batwing) ? 0x8A3F2C : 0xB85C33));
    private Vector3 Tone(int rgb) => AlienMaker.Tinted(Geo.Rgb(rgb), _hue, _recipe["vivid"], _dark);

    /// <summary>One wing on two bones: an upper and a lower side that meet at the edge.</summary>
    /// <param name="from">Turn of its front edge and of its back edge, in radians forward from straight out.</param>
    /// <param name="reach">How far out the edge is, at even steps between them.</param>
    /// <param name="eye">Where its eye sits: how far out, and at which of those steps.</param>
    private void Wing(string name, string mark, float s, Vector3 root, float from, float to, float[] reach, float rise, float droop, float eye, float step, float size)
    {
        const int ribs = 17;
        float b = _body, wide = b * MathF.Sqrt(_long);
        var random = Rng.For(_recipe.Seed, "edge " + name + mark);
        float[] turns = new float[ribs], far = new float[ribs];
        // Where it is torn deep: other places on each wing.
        int[] torn = name == "Fore" ? s > 0 ? [9, 13] : [3, 11] : s > 0 ? [3, 11] : [5, 13];
        for (int i = 0; i < ribs; i++)
        {
            float q = i / (ribs - 1f), at = q * (reach.Length - 1);
            int k = Math.Min((int)at, reach.Length - 2);
            turns[i] = Geo.Lerp(from, to, q);
            far[i] = Geo.Lerp(reach[k], reach[k + 1], at - k) * wide * (i % 2 == 0 ? 1 + random.Signed() * 0.035f : 0.945f + random.Signed() * 0.035f);
            if (torn.Contains(i)) far[i] *= 0.80f + random.Signed() * 0.07f;
        }
        var fan = new Fan { Root = root, Out = X * s, Fore = Z, Up = Y, Turns = turns, Reach = far, Rise = rise, Droop = droop };
        float middle = Geo.Lerp(from, to, step / (reach.Length - 1));
        Vector3 On(float turn, float off) => root + (X * s * MathF.Cos(turn) + Z * MathF.Sin(turn)) * off + Y * fan.Lies(turn, off);
        float spine = Geo.Lerp(from, to, 0.30f), length = fan.Edge(spine);
        string w = name + "Wing";
        _bones.Add($"{w}1{mark}", "Body", root, On(spine, length * 0.48f));
        _bones.Add($"{w}2{mark}", $"{w}1{mark}", On(spine, length * 0.48f), On(spine, length));
        string zoned = "wing:" + name + mark;
        _zones[zoned] = [$"{w}1{mark}", $"{w}2{mark}"];

        var spot = On(middle, fan.Edge(middle) * eye);
        _landmarks[$"{name.ToLowerInvariant()}wing eye {mark}"] = spot;
        var finish = new Membrane { Wing = fan, Color = Winged, Veins = Tone(0xF2B86B), Fluff = Fluffy, Light = _look.Light, Hot = _look.Hot, Eye = spot, Size = size * wide * MathF.Sqrt(_eyes), Glow = _recipe["glow"], Worn = _recipe["worn"], Dirt = _recipe["dirt"] * 0.5f, Seed = Own(name + mark) };
        Sheets(name.ToLowerInvariant() + "wing " + mark, Slot.Chitin, fan, zoned, 0.07f * wide, [0, 0.20f, 0.42f, 0.62f, 0.82f, 1], [104, 48, 18, 8], [96, 44, 18, 6], finish);
    }

    /// <summary>The upper and the lower side of a wing, which meet at its edge.</summary>
    /// <param name="start">How far from its root it begins, in metres.</param>
    /// <param name="rows">Where its rows of points are, from 0 there to 1 at the edge.</param>
    private void Sheets(string name, Slot slot, Fan fan, string zoned, float start, float[] rows, int[] above, int[] below, IFinish finish)
    {
        foreach (int side in (int[])[1, -1])
        {
            var c = new Cage();
            int zone = c.Zone(zoned);
            int chart = c.Chart((side > 0 ? "" : "under ") + name, side > 0 ? 0.62f : 0.46f);
            int[]? last = null;
            foreach (float part in rows)
            {
                int[] row = [.. Enumerable.Range(0, fan.Turns.Length).Select(i => c.Add(fan.At(i, part, start, side)))];
                if (last is not null) c.Join(last, row, _ => (chart, zone), closed: false);
                last = row;
            }
            _parts.Add(new()
            {
                // What one sees through shades nothing.
                Name = c.Charts[0].Name, Slot = slot, Skin = p => fan.Side(p, side), Solid = side > 0 && slot != Slot.Wings ? fan.Distance : _ => float.MaxValue, Cage = c, Finish = finish,
                Budget = side > 0 ? above : below, Finer = 0, Rounds = 0, Relax = 0, SoftWeights = 2,
            });
        }
    }

    /// <summary>
    /// The wing of a bat, one on each side. It keeps the bones of two moth wings: the front pair carries arm and hand, the back pair
    /// the skin between the last finger and the body. So it moves by the same movements, and folds a little when it is swept back.
    /// </summary>
    private void BatWing(string mark, float s, Vector3 root, Vector3 hind)
    {
        const int fingers = 4, between = 3, inner = 5, rows = 5;
        float b = _body, w = b * MathF.Sqrt(_long);
        var random = Rng.For(_recipe.Seed, "edge bat" + mark);
        Vector2 P(float x, float z) => new Vector2(x, z) * w;
        Vector2 elbow = P(0.36f, -0.13f), wrist = P(0.62f, 0.27f), side = P(0.015f, -0.44f);
        (Vector2 Over, Vector2 Tip)[] hand = [(P(1.12f, 0.46f), P(1.49f, 0.02f)), (P(1.12f, 0.14f), P(1.36f, -0.52f)), (P(0.88f, -0.08f), P(1.00f, -0.88f)), (P(0.62f, -0.22f), P(0.55f, -0.98f))];
        // Deepest in the middle between two tips, and torn deep in one place of each wing.
        Vector2 Hollow(Vector2 a, Vector2 c, float t, Vector2 to, float deep) => Vector2.Lerp(Vector2.Lerp(a, c, t), to, MathF.Sin(t * MathF.PI) * deep * (1 + random.Signed() * 0.35f));
        int torn = s > 0 ? 4 : 8;
        var ribs = new List<(Vector2, Vector2, Vector2)>();
        for (int i = 0; i < (fingers - 1) * between; i++)
        {
            int k = i / between;
            float t = i % between / (float)between;
            var edge = t == 0 ? hand[k].Tip : Hollow(hand[k].Tip, hand[k + 1].Tip, t, wrist, i == torn ? 0.42f : 0.20f);
            ribs.Add((wrist, Vector2.Lerp(hand[k].Over, hand[k + 1].Over, t) * (t == 0 ? 1 : 0.985f), edge));
        }
        for (int i = 0; i <= inner; i++)
        {
            float t = i / (float)inner;
            var from = Vector2.Lerp(wrist, default, t) - P(0, 0.05f) * MathF.Sin(t * MathF.PI);
            var edge = i == 0 ? hand[^1].Tip : i == inner ? side : Hollow(hand[^1].Tip, side, t, from, 0.24f);
            ribs.Add((from, i == 0 ? hand[^1].Over : (from + edge) / 2, edge));
        }
        var bones = new List<(Vector2, Vector2, float)> { (default, elbow, 0.030f * w), (elbow, wrist, 0.026f * w) };
        foreach (var (over, tip) in hand)
        {
            Vector2 On(float t) => Vector2.Lerp(Vector2.Lerp(wrist, over, t), Vector2.Lerp(over, tip, t), t);
            for (int i = 0; i < 6; i++) bones.Add((On(i / 6f), On((i + 1) / 6f), Geo.Lerp(0.022f, 0.009f, i / 5f) * w));
        }
        var sail = new Sail { Root = root, Out = X * s, Fore = Z, Up = Y, Ribs = [.. ribs], Bones = [.. bones], Rise = 0.20f, Droop = 0.17f, Sag = 0.055f * w, Size = w };
        Vector3 Up(Vector2 q) => root + X * s * q.X + Z * q.Y + Y * sail.Lies(q);
        _bones.Add("ForeWing1" + mark, "Body", root, Up(wrist));
        _bones.Add("ForeWing2" + mark, "ForeWing1" + mark, Up(wrist), Up(P(1.36f, -0.10f)));
        _bones.Add("HindWing1" + mark, "Body", hind, Up(P(0.36f, -0.52f)));
        _bones.Add("HindWing2" + mark, "HindWing1" + mark, Up(P(0.36f, -0.52f)), Up(hand[^1].Tip));
        string far = "wing:hand" + mark, near = "wing:arm" + mark;
        (_zones[far], _zones[near]) = (["ForeWing1" + mark, "ForeWing2" + mark], ["ForeWing1" + mark, "ForeWing2" + mark, "HindWing1" + mark, "HindWing2" + mark]);

        var finish = new Leather { Wing = sail, Skin = Fluffy, Thin = Winged, Bone = Tone(0x3A2A33), Light = _look.Light, Hot = _look.Hot, Glow = _recipe["glow"], Worn = _recipe["worn"], Dirt = _recipe["dirt"] * 0.6f, Seed = Own("bat" + mark) };
        foreach (int up in (int[])[1, -1])
        {
            var c = new Cage();
            int hands = c.Zone(far), arms = c.Zone(near), last = (fingers - 1) * between - 1;
            int chart = c.Chart($"{(up > 0 ? "" : "under ")}batwing {mark}", up > 0 ? 0.62f : 0.46f);
            int[]? before = null;
            for (int j = 0; j <= rows; j++)
            {
                float part = new[] { 0.015f, 0.26f, 0.46f, 0.66f, 0.85f, 1 }[j];
                int[] row = [.. Enumerable.Range(0, ribs.Count).Select(i => c.Add(sail.At(i, i > last + 1 && j == 0 ? 0 : part, up)))];
                if (before is not null) c.Join(before, row, i => (chart, i < last ? hands : arms), closed: false);
                before = row;
            }
            _parts.Add(new()
            {
                Name = c.Charts[0].Name, Slot = Slot.Chitin, Skin = p => sail.Side(p, up), Solid = up > 0 ? sail.Distance : _ => float.MaxValue, Cage = c, Finish = finish,
                Budget = up > 0 ? [138, 62, 24, 12] : [126, 54, 22, 10], Finer = 0, Rounds = 0, Relax = 0, SoftWeights = 3,
            });
        }

        // The arm, a hook on its wrist, and a claw at the end of each finger.
        Vector3 a = root, e = Up(elbow) + Y * 0.012f * w, h = Up(wrist) + Y * 0.010f * w;
        float t0 = _thick * b;
        Hull("wing arm " + mark, Slot.Chitin, "ForeWing1" + mark, [new(a, 0.040f * t0, 0.042f * t0), new(Vector3.Lerp(a, e, 0.45f), 0.046f * t0, 0.050f * t0), new(e, 0.030f * t0, 0.032f * t0)], Z, 6, 0, [36, 14, 0, 0], Plated("wing arm " + mark, a, e, Z, 0.045f * t0).With(ridges: 2, size: 0.45f, soft: new(0.12f, 0.10f)), 1, stiff: true);
        Hull("wing forearm " + mark, Slot.Chitin, "ForeWing1" + mark, [new(e, 0.030f * t0, 0.034f * t0), new(Vector3.Lerp(e, h, 0.35f), 0.034f * t0, 0.038f * t0), new(h, 0.024f * t0, 0.028f * t0)], X, 6, 0, [36, 14, 0, 0], Plated("wing forearm " + mark, e, h, X, 0.035f * t0).With(ridges: 2, size: 0.45f, soft: new(0.10f, 0.10f)), 1, stiff: true);
        var black = Tone(0x120C12);
        float hook = MathF.Sqrt(_spikes) * w;
        Thorn("wrist claw " + mark, Slot.Claws, "ForeWing1" + mark, h - Z * 0.01f * w, h + new Vector3(s * 0.02f, 0.10f, 0.15f) * hook, h + new Vector3(s * 0.085f, -0.03f, 0.25f) * hook, 0.030f * w, 4, 5, [34, 14, 6, 0], color: black * 1.5f);
        Thorn("wrist thorn " + mark, Slot.Claws, "ForeWing1" + mark, h, h + new Vector3(-s * 0.05f, 0.06f, 0.06f) * hook, h + new Vector3(-s * 0.10f, 0.05f, 0.13f) * hook, 0.020f * w, 2, 4, [12, 0, 0, 0], color: black * 1.5f);
        for (int i = 0; i < fingers; i++)
        {
            var (over, tip) = hand[i];
            var way2 = Vector2.Normalize(tip - over);
            Vector3 at = Up(tip), way = X * s * way2.X + Z * way2.Y;
            Thorn($"finger claw {i + 1} {mark}", Slot.Claws, i == fingers - 1 ? "HindWing2" + mark : "ForeWing2" + mark, at - way * 0.03f * w, at + way * 0.04f * hook, at + (way * 0.095f - Y * 0.045f) * hook, 0.013f * w, 2, 4, [10, 4, 0, 0], color: black * 1.5f);
        }
        _landmarks["wrist " + mark] = h;
    }
}

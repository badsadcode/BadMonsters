using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>What nest and cocoon are made of besides the pieces of the bugs: walls that follow several bones, and threads between two of them.</summary>
internal sealed partial class BugMaker
{
    private float Wet => Geo.Clamp01(_recipe["wet"] + 0.45f * _fed);

    /// <summary>A wall of rings around a middle, open below, that may follow several bones.</summary>
    /// <param name="rings">Each ring as the points from which and the ways in which its corners look for the clay.</param>
    /// <param name="sheets">In how many pieces its texture is cut, side by side.</param>
    private Part Wall(string name, string[] bones, Clay clay, (Vector3 At, Vector3 Way)[][] rings, float from, int sheets, int[] budget, IFinish finish, float density, int soft, bool closed = true)
    {
        var c = new Cage();
        _zones[name] = bones;
        int zone = c.Zone(name), sides = rings[0].Length;
        int[] charts = [.. Enumerable.Range(1, sheets).Select(i => c.Chart(sheets == 1 ? name : $"{name}, side {i}", density))];
        int[]? last = null;
        foreach (var ring in rings)
        {
            int[] now = [.. ring.Select(r => c.Add(Clay.Touch(clay.Distance, r.At, r.Way, from)))];
            if (last is not null) { c.Join(last, now, i => (charts[i * sheets / sides], zone)); if (sheets == 1) c.Cut(last[0], now[0]); }
            last = now;
        }
        if (closed) Pieces.Close(c, last!, sheets == 1 ? charts[0] : c.Chart("top of " + name, density), zone);
        // What stands on the ground ends exactly there.
        var part = new Part { Name = name, Slot = Slot.Skin, Skin = clay.Distance, Cage = c, Finish = finish, Budget = budget, Finer = 1, Rounds = 4, Relax = 0.25f, SoftWeights = soft, Rim = p => p };
        _parts.Add(part);
        return part;
    }

    /// <summary>A thread that hangs between two bones and follows both. It is wide where it sticks to something.</summary>
    private void Thread(string name, string boneA, Vector3 a, string boneB, Vector3 b, float sag, float radius, int[] budget, IFinish finish, float flareA = 2.6f, float flareB = 2.6f)
    {
        const int rows = 7;
        Vector3 On(float t) => Vector3.Lerp(a, b, t) - Vector3.UnitY * sag * 4 * t * (1 - t);
        float Wide(float t) => radius * (1 + (flareA - 1) * MathF.Pow(1 - t, 7) + (flareB - 1) * MathF.Pow(t, 7));
        var clay = new Clay();
        var l = clay.Limb("thread");
        for (int i = 0; i < rows; i++) { float s = i / (float)rows, e = (i + 1f) / rows; l.Tube(On(s), On(e), Wide(s), Wide((s + e) / 2), Wide(e), 0); }
        var c = new Cage();
        _zones[name] = [boneA, boneB];
        int chart = c.Chart(name, 0.6f), zone = c.Zone(name);
        var across = Geo.Across(MathF.Abs(Geo.Unit(b - a).Y) < 0.8f ? Y : X, Geo.Unit(b - a));
        int[]? last = null;
        for (int i = 0; i <= rows; i++)
        {
            float t = i / (float)rows;
            var way = Geo.Unit(On(MathF.Min(1, t + 0.05f)) - On(MathF.Max(0, t - 0.05f)));
            var side = Geo.Across(across, way);
            var ring = c.Ring(On(t), side, Vector3.Cross(way, side), Pieces.Around(4), clay.Distance, Wide(t) * 2.5f);
            if (last is not null) { c.Join(last, ring, _ => (chart, zone)); c.Cut(last[0], ring[0]); }
            last = ring;
        }
        _parts.Add(new() { Name = name, Slot = Slot.Skin, Skin = clay.Distance, Cage = c, Finish = finish, Budget = budget, Finer = 1, Rounds = 1, Relax = 0.1f, SoftWeights = 16, Rim = p => p });
    }

    /// <summary>A lamp or a sac of brood: an egg of veined skin.</summary>
    private void Egg(string name, string bone, Vector3 at, Vector3 way, float radius, float half, int[] budget, float density = 0.9f)
    {
        way = Geo.Unit(way);
        var hot = Vector3.Lerp(_look.Hot, new(1.0f, 0.70f, 0.62f), 0.6f * MathF.Min(1, _fed));
        Hull(name, Slot.Skin, bone, [new(at - way * half * 0.54f, radius * 0.76f, radius * 0.76f), new(at - way * half * 0.22f, radius * 0.95f, radius * 0.95f), new(at + way * half * 0.22f, radius * 0.96f, radius * 0.96f), new(at + way * half * 0.54f, radius * 0.76f, radius * 0.76f)], MathF.Abs(way.X) < 0.8f ? X : Z, 8, 0, budget,
            new Lantern { Middle = at, Axis = -way * half * 1.25f, Radius = radius, Light = _look.Light, Hot = hot, Joint = _look.Joint, Glow = _recipe["glow"] * (1 + 0.2f * _fed), Seed = Own(name) }, density, split: true);
    }

    // ---------------------------------------------------------------- nest

    /// <summary>The towers of a nest: where they stand, how high they reach and how thick they are. A unit is 4 m.</summary>
    internal static readonly (float X, float Z, float High, float Thick)[] Towers =
    [
        (0.02f, -0.12f, 2.34f, 0.235f), (0.46f, 0.02f, 1.78f, 0.185f), (-0.47f, -0.04f, 1.98f, 0.195f), (0.24f, -0.60f, 1.52f, 0.165f), (-0.36f, -0.62f, 1.32f, 0.155f),
        (0.88f, -0.24f, 1.16f, 0.140f), (-0.92f, -0.30f, 1.00f, 0.135f), (0.70f, 0.52f, 0.78f, 0.115f), (-0.68f, 0.50f, 0.90f, 0.120f),
    ];
    /// <summary>Its openings: the way each looks, how high it is, how wide. The first is the gate.</summary>
    internal static readonly (float Angle, float High, float Wide)[] Gates = [(0, 0.39f, 0.29f), (62, 0.27f, 0.15f), (-70, 0.31f, 0.16f), (128, 0.29f, 0.17f), (-142, 0.26f, 0.15f)];

    private Crust Crusty(string name, float grain = 1) => new()
    {
        Grain = grain, Rock = Vector3.Lerp(_look.Joint * new Vector3(0.95f, 0.98f, 0.98f), new Vector3(0.17f, 0.13f, 0.17f) * (1 - 0.45f * _dark), 0.5f), Earth = AlienMaker.Tinted(new(0.33f, 0.255f, 0.225f), _hue, 0, _dark), Scrap = _look.Plate, Light = _look.Light, Hot = _look.Hot,
        Glow = _recipe["glow"], Cracks = _recipe["worn"], Wet = Wet, Dirt = _recipe["dirt"], Seed = Own(name),
    };

    private void Nest()
    {
        float fat = 1 + 0.16f * _fed, t = _thick * fat, l = _long, b = _body * (1 + 0.05f * _fed), m = _mouth, lamp = _lamp * (1 + 0.28f * _fed), thread = _spikes * (1 + 0.5f * _fed);
        var random = Rng.For(_recipe.Seed, "nest");
        _bones.Add("Body", "Root", default, new(0, 0.5f, 0));

        // ---------------- a mound of whatever they could chew
        float rim = 1.60f * b, dome = 0.66f * MathF.Sqrt(b) * fat;
        var clay = new Clay();
        var heap = clay.Limb("mound");
        // Steep in the middle, and it runs out over the ground.
        (float High, float Wide)[] slope = [(0.17f, 1.0f), (0.44f, 0.80f), (0.76f, 0.60f), (1.0f, 0.40f)];
        foreach (var (high, wide) in slope) heap.Oval(default, new(wide * rim, high * dome, wide * rim), 0.10f);
        foreach (float angle in (float[])[33, 95, 112, 163, 183, 201, -30, -47, -100, -119])
        {
            // Between the openings, not in front of them.
            float a = (angle + random.Signed() * 4) * MathF.PI / 180, far = rim * Geo.Lerp(0.98f, 1.14f, random.Value()), s = Geo.Lerp(0.085f, 0.14f, random.Value()) * b;
            Vector3 way = new(MathF.Sin(a), 0, MathF.Cos(a));
            // Buttresses that run down from the towers.
            heap.Tube(way * rim * 0.40f + Y * dome * 0.62f, way * far - Y * 0.03f, s * 1.4f, s * 1.25f, s * 0.75f, 0.09f, -Y * 0.09f);
        }
        var feet = new Vector3[Towers.Length];
        for (int i = 0; i < Towers.Length; i++)
        {
            var w = Towers[i];
            feet[i] = new((w.X + random.Signed() * 0.03f) * b, 0, (w.Z + random.Signed() * 0.03f) * b);
            feet[i].Y = Clay.Touch(clay.Distance, feet[i] with { Y = 0 }, Y, 2).Y;
            // It climbs up every tower a little.
            heap.Tube(feet[i] - Y * 0.15f, feet[i] + Y * 0.16f, w.Thick * t * 1.9f, w.Thick * t * 1.4f, w.Thick * t * 0.9f, 0.13f);
        }
        const int around = 32;
        (Vector3, Vector3)[] Dome(float degrees) => [.. Enumerable.Range(0, around).Select(i => { float a = i * MathF.Tau / around, e = degrees * MathF.PI / 180; return (Vector3.Zero, new Vector3(MathF.Sin(a) * MathF.Cos(e), MathF.Sin(e), MathF.Cos(a) * MathF.Cos(e))); })];
        // Where each opening breathes, the rock around it is lit from inside.
        var gates = Gates.Select(g => { float a = g.Angle * MathF.PI / 180; return (Way: new Vector3(MathF.Sin(a), 0, MathF.Cos(a)), g.High, Wide: g.Wide * m * (1 + 0.08f * _fed)); }).ToArray();
        var sills = gates.Select(g => Clay.Touch(clay.Distance, Y * g.High * dome / 0.64f, g.Way, rim * 1.6f)).ToArray();
        float Near(Vector3 p) => gates.Select((g, i) => Geo.Smooth(g.Wide * 2.6f, g.Wide * 1.2f, Vector3.Distance(p, sills[i]))).Max();
        Wall("mound", ["Body"], clay, [.. ((float[])[0, 4, 9, 15, 22, 31, 42, 57, 75]).Select(Dome)], rim * 1.6f, 4, [1200, 560, 250, 70], Crusty("mound") with { Heat = p => 0.04f + 0.16f * _fed + 0.42f * Near(p), Mud = 0.14f }, 1, 0);

        // ---------------- openings that breathe light
        for (int i = 0; i < gates.Length; i++)
        {
            var g = gates[i];
            float r = g.Wide, tall = i == 0 ? 0.84f : 1;
            Vector3 lip = sills[i] + g.Way * r * 1.45f + Y * r * 0.34f, back = lip - g.Way * r * 2.5f - Y * r * 0.45f, side = Vector3.Cross(Y, g.Way);
            _bones.Add($"Mouth{i + 1}", "Body", lip - g.Way * r * 0.5f, lip);
            Rib Lip(float along, float size) => new(lip + g.Way * r * along + Y * r * 0.10f * along, r * size, r * size * tall);
            Pipe($"mouth {i + 1}", Slot.Skin, $"Mouth{i + 1}", [new(back, r * 1.15f, r * 1.15f * tall), Lip(-0.85f, 1.34f), Lip(-0.25f, 1.16f), Lip(0.08f, 1.20f), Lip(0.20f, 1.02f)], [Lip(0.12f, 0.86f), Lip(-0.20f, 0.74f), Lip(-0.58f, 0.60f)], side, i == 0 ? 16 : 12,
                i == 0 ? [300, 130, 54, 24] : [150, 62, 26, 0], fire => Crusty("mouth") with { Fire = p => MathF.Max(fire(p), Geo.Smooth(r * 0.95f, r * 0.55f, Vector3.Distance(p, lip - g.Way * r * 0.40f)) * 0.95f), Heat = _ => 0.30f, Mud = 0.08f }, 1);
        }

        // ---------------- chimneys, each grown together from pipes, each with a lamp
        var tips = new Vector3[Towers.Length];
        var axes = new Func<float, Vector3>[Towers.Length];
        for (int i = 0; i < Towers.Length; i++)
        {
            var w = Towers[i];
            float r = w.Thick * t, high = MathF.Max(feet[i].Y + 0.25f, feet[i].Y + (w.High * (1 + random.Signed() * 0.03f) - 0.55f) * l);
            Vector3 foot = feet[i] - Y * 0.10f, lean = new(w.X * 0.10f + random.Signed() * 0.05f, 0, w.Z * 0.10f + random.Signed() * 0.05f), bow = new Vector3(random.Signed(), 0, random.Signed()) * 0.07f * high;
            Vector3 On(float u) => Vector3.Lerp(foot, new Vector3(foot.X, high, foot.Z) + lean, u) + bow * MathF.Sin(u * 5.2f) * u;
            axes[i] = On;
            tips[i] = On(1);
            for (int k = 0; k < 3; k++) _bones.Add($"Tower{i + 1}_{k + 1}", k == 0 ? "Body" : $"Tower{i + 1}_{k}", On(k / 3f), On((k + 1) / 3f));
            _bones.Add($"Light{i + 1}", $"Tower{i + 1}_3", tips[i], tips[i] + Y * r);
            var tower = new Clay();
            var limb = tower.Limb("tower");
            float Thick(float u) => r * (1.12f - 0.62f * u + 0.16f * Geo.Smooth(0.86f, 1, u));
            for (int k = 0; k < 6; k++) { float s = k / 6f, e = (k + 1) / 6f; limb.Tube(On(s), On(e), Thick(s), Thick((s + e) / 2), Thick(e), r * 0.2f); }
            // Smaller pipes stand against it and end sooner; some still glow inside.
            var holes = new List<(Vector3 At, float Radius)>();
            int pipes = i < 5 ? 4 : 3;
            for (int k = 0; k < pipes; k++)
            {
                float a = (k + 0.5f * random.Value()) * MathF.Tau / pipes, ends = Geo.Lerp(0.38f, 0.82f, random.Value()), pr = r * Geo.Lerp(0.36f, 0.48f, random.Value());
                Vector3 off = new(MathF.Sin(a), 0, MathF.Cos(a));
                Vector3 At(float u) => On(u) + off * (Thick(u) + pr * 0.10f);
                for (int s = 0; s < 3; s++) limb.Tube(At(ends * s / 3f), At(ends * (s + 1) / 3f), pr, pr, s == 2 ? pr * 0.92f : pr, r * 0.10f);
                holes.Add((At(ends) + Y * pr * 0.75f + off * pr * 0.2f, pr * 0.72f));
            }
            for (int k = 0; k < 3; k++) { float u = Geo.Lerp(0.25f, 0.8f, random.Value()), a = random.Value() * MathF.Tau; limb.Ball(On(u) + new Vector3(MathF.Sin(a), 0, MathF.Cos(a)) * Thick(u) * 0.7f, r * 0.42f, r * 0.3f); }
            (Vector3, Vector3)[] Ring(float u, float shrink) => [.. Enumerable.Range(0, 14).Select(k => { float a = k * MathF.Tau / 14; return (On(MathF.Min(u, 1)) + Y * shrink, new Vector3(MathF.Sin(a), 0, MathF.Cos(a))); })];
            Vector3 tip = tips[i];
            Wall($"tower {i + 1}", [$"Tower{i + 1}_1", $"Tower{i + 1}_2", $"Tower{i + 1}_3"], tower, [.. ((float[])[0.02f, 0.13f, 0.25f, 0.37f, 0.49f, 0.61f, 0.72f, 0.82f, 0.91f, 1]).Select(u => Ring(u, 0)), Ring(1, Thick(1) * 0.7f)], r * 3.4f, 2, i < 3 ? [220, 100, 42, 18] : i < 5 ? [186, 84, 34, 14] : [140, 62, 26, 10],
                Crusty($"tower {i + 1}") with { Holes = [.. holes], Heat = p => 0.03f + 0.18f * _fed + 0.50f * Geo.Smooth(r * 3.0f, r * 0.8f, Vector3.Distance(p, tip)), Mud = 0 }, 1, 3);
            float glow = r * 0.66f * lamp + 0.018f;
            var up = Geo.Unit(On(1) - On(0.8f));
            Egg($"lamp {i + 1}", $"Light{i + 1}", tip + up * glow * 1.05f, up, glow, glow * 1.55f, i < 5 ? [128, 58, 26, 10] : [96, 42, 20, 8], 1.0f);
            // Measured as if it had not eaten: a fed nest grows past its height instead of being made smaller to fit.
            _top = MathF.Max(_top, (tip + up * glow * 2.4f / (1 + 0.28f * _fed)).Y - dome * (1 - 1 / fat));
        }

        // ---------------- slime between the towers
        (int A, float Ua, int B, float Ub, float Sag)[] ropes = [(0, 0.66f, 1, 0.80f, 0.16f), (0, 0.80f, 2, 0.84f, 0.13f), (0, 0.50f, 3, 0.82f, 0.14f), (2, 0.60f, 4, 0.86f, 0.17f), (1, 0.62f, 5, 0.84f, 0.12f), (2, 0.50f, 6, 0.88f, 0.12f), (1, 0.42f, 7, 0.80f, 0.15f), (2, 0.40f, 8, 0.84f, 0.14f), (1, 0.55f, 2, 0.48f, 0.24f), (3, 0.62f, 4, 0.66f, 0.13f), (0, 0.38f, 1, 0.50f, 0.10f)];
        for (int i = 0; i < ropes.Length; i++)
        {
            var (a, ua, k, ub, sag) = ropes[i];
            string Bone(int tower, float u) => $"Tower{tower + 1}_{Math.Min(3, (int)(u * 3) + 1)}";
            Thread($"slime {i + 1}", Bone(a, ua), axes[a](ua), Bone(k, ub), axes[k](ub), sag * (1 + random.Signed() * 0.25f) * (1 + 0.3f * _fed), 0.0190f * thread, [52, 20, 0, 0],
                new Strand { Color = Vector3.Lerp(_look.Joint * 2.0f, _look.Light, 0.75f), Rough = 0.14f, Glow = 0.34f * _recipe["glow"] * (1 + _fed), Size = 0.06f, Seed = Own("slime") + (uint)i }, 6, 6);
        }

        // ---------------- shells of their dead, built in, and the brood
        (float Angle, float Up, float Turn, float Size)[] shells = [(28, 0.33f, 0.5f, 0.21f), (-34, 0.30f, -0.7f, 0.19f), (95, 0.36f, 0.9f, 0.20f), (-108, 0.32f, 0.3f, 0.23f), (178, 0.34f, -0.5f, 0.21f)];
        for (int i = 0; i < shells.Length; i++)
        {
            var s = shells[i];
            float a = s.Angle * MathF.PI / 180, size = s.Size * MathF.Sqrt(b);
            var out_ = Geo.Unit(new Vector3(MathF.Sin(a), 0.62f, MathF.Cos(a)));
            var at = Clay.Touch(clay.Distance, default, out_ with { Y = s.Up * 1.6f }, rim * 1.6f);
            var normal = Geo.Unit(Clay.Slope(clay.Distance, at, 0.05f));
            var along = Vector3.Transform(Geo.Across(Y, normal), Quaternion.CreateFromAxisAngle(normal, s.Turn));
            var wide = Vector3.Cross(normal, along);
            at += normal * size * 0.02f;
            Rib R(float u, float w) => new(at + along * size * u - normal * size * 0.16f * u * u, size * w, size * w * 0.30f);
            Hull($"shell {i + 1}", Slot.Chitin, "Body", [R(-0.75f, 0.42f), R(-0.1f, 0.62f), R(0.75f, 0.30f)], wide, 8, 1, [64, 28, 0, 0], Plated($"shell {i + 1}", at - along * size, at + along * size, wide, size * 0.62f).With(ridges: 4, size: 0.35f), 0.9f);
        }
        (float Angle, float Up)[] sacs = [(20, 0.55f), (-22, 0.62f), (100, 0.75f), (-95, 0.45f), (160, 0.55f), (-165, 0.70f)];
        for (int i = 0; i < sacs.Length; i++)
        {
            float a = sacs[i].Angle * MathF.PI / 180, r = (0.045f + 0.075f * MathF.Max(0, _fed)) * lamp;
            var at = Clay.Touch(clay.Distance, default, new(MathF.Sin(a), sacs[i].Up, MathF.Cos(a)), rim * 1.6f);
            var normal = Geo.Unit(Clay.Slope(clay.Distance, at, 0.05f));
            Egg($"brood {i + 1}", "Body", at - normal * r * 0.2f, normal, r, r * 1.1f, [30, 14, 0, 0], 0.8f);
        }
        _landmarks["gate"] = sills[0];
        _landmarks["top"] = tips[0];
    }

    // ---------------------------------------------------------------- cocoon

    private void Cocoon()
    {
        float t = _thick, l = _long, b = _body, thread = _spikes, fed = _fed;
        Vector3 P(float x, float y, float z) => new(x * t, y * l, z * t);
        _bones.Add("Body", "Root", default, P(0, 0.42f, 0));
        _bones.Add("Pod1", "Body", P(0, 0.42f, 0), P(0, 0.92f, 0));
        _bones.Add("Pod2", "Pod1", P(0, 0.92f, 0), P(0, 1.42f, 0));
        _bones.Add("Pod3", "Pod2", P(0, 1.42f, 0), P(0, 1.84f, 0));
        _bones.Add("Tip", "Pod3", P(0, 1.84f, 0), P(0, 2.20f, 0));
        // What the trooper pushes against the silk with.
        _bones.Add("KneeL", "Pod1", P(0.10f, 0.66f, 0.04f), P(0.13f, 0.66f, 0.30f));
        _bones.Add("KneeR", "Pod1", P(-0.10f, 0.74f, 0.04f), P(-0.13f, 0.74f, 0.30f));
        _bones.Add("ElbowL", "Pod2", P(0.16f, 1.12f, 0), P(0.40f, 1.10f, 0.05f));
        _bones.Add("ElbowR", "Pod2", P(-0.16f, 1.12f, 0), P(-0.40f, 1.10f, 0.05f));
        _bones.Add("Palm", "Pod2", P(0, 1.28f, 0.05f), P(0, 1.28f, 0.32f));
        _bones.Add("Face", "Pod3", P(0, 1.63f, 0), P(0, 1.63f, 0.24f));

        // ---------------- somebody is in there
        var body = new Clay();
        var man = body.Limb("trooper");
        man.Oval(P(0.012f, 1.635f, 0.045f), new Vector3(0.128f * t, 0.150f * l, 0.150f * t), 0.02f).Tube(P(0, 1.50f, 0.01f), P(0, 1.56f, 0.02f), 0.07f, 0.07f, 0.07f, 0.01f);
        man.Tube(P(0, 1.40f, 0), P(0, 1.00f, 0), new Vector2(0.205f, 0.125f) * t, new Vector2(0.165f, 0.115f) * t, new Vector2(0.150f, 0.115f) * t, X, 0.03f);
        foreach (var (_, s) in Sides)
        {
            Vector3 knee = s > 0 ? P(0.115f, 0.66f, 0.17f) : P(-0.115f, 0.74f, 0.18f), hand = s > 0 ? P(-0.05f, 1.31f, 0.18f) : P(0.09f, 1.20f, 0.19f), elbow = P(s * 0.315f, 1.10f, 0.05f);
            man.Oval(P(s * 0.245f, 1.42f, 0), new Vector3(0.090f, 0.085f, 0.090f) * t, 0.02f);
            man.Tube(P(s * 0.255f, 1.38f, 0), elbow, 0.062f * t, 0.060f * t, 0.052f * t, 0.01f).Tube(elbow, hand, 0.052f * t, 0.050f * t, 0.040f * t, 0.01f).Ball(hand, 0.055f * t, 0.01f);
            man.Tube(P(s * 0.095f, 0.99f, 0.01f), knee, 0.098f * t, 0.088f * t, 0.072f * t, 0.01f).Tube(knee, P(s * 0.12f, 0.17f, 0.0f), 0.070f * t, 0.066f * t, 0.055f * t, 0.01f).Tube(P(s * 0.12f, 0.14f, -0.02f), P(s * 0.14f, 0.12f, 0.12f), 0.055f * t, 0.055f * t, 0.05f * t, 0.01f);
        }

        // ---------------- silk, wound tight around them
        var clay = new Clay();
        var pod = clay.Limb("pod");
        float puff = 1 + 0.08f * fed, skirt = b * (1 + 0.1f * fed);
        (float Y, float W, float D)[] rows = [(-0.12f, 0.50f * skirt, 0.47f * skirt), (0.02f, 0.40f * skirt, 0.37f * skirt), (0.14f, 0.285f * puff, 0.255f * puff), (0.38f, 0.265f * puff, 0.230f * puff), (0.85f, 0.315f, 0.245f), (1.10f, 0.335f, 0.240f), (1.38f, 0.318f, 0.222f), (1.58f, 0.232f, 0.205f), (1.80f, 0.140f, 0.145f), (1.93f, 0.062f, 0.070f), (2.08f, 0.034f, 0.036f), (2.17f, 0.026f, 0.026f)];
        for (int i = 0; i + 1 < rows.Length; i++) { var (p, q) = (rows[i], rows[i + 1]); Vector2 a = new Vector2(p.W, p.D) * t, c = new Vector2(q.W, q.D) * t; pod.Tube(P(0, p.Y, 0), P(0, q.Y, 0), a, (a + c) / 2, c, X, 0.05f); }
        pod.Oval(P(0.012f, 1.64f, 0.050f), new Vector3(0.150f * t, 0.180f * l, 0.168f * t), 0.06f);
        foreach (var (_, s) in Sides)
        {
            pod.Ball(P(s * 0.315f, 1.10f, 0.05f), 0.074f * t, 0.09f).Ball(P(s * 0.258f, 1.41f, 0), 0.108f * t, 0.07f);
            pod.Ball(s > 0 ? P(0.115f, 0.66f, 0.18f) : P(-0.115f, 0.74f, 0.19f), 0.090f * t, 0.08f);
        }
        pod.Ball(P(0.01f, 1.26f, 0.19f), 0.070f * t, 0.09f);
        // The young push it out from inside where it stands on the ground.
        (float Angle, float Up, float Size)[] young = [(16, 0.13f, 1.0f), (-38, 0.17f, 0.85f), (74, 0.15f, 0.9f), (-105, 0.13f, 0.95f), (160, 0.16f, 0.9f)];
        const int around = 28;
        (Vector3, Vector3)[] Ring(float y) => [.. Enumerable.Range(0, around).Select(i => { float a = (i + 0.5f) * MathF.Tau / around - MathF.PI / 2; return (P(0, y, 0), new Vector3(MathF.Sin(a), 0, MathF.Cos(a))); })];
        var random = Rng.For(_recipe.Seed, "silk");
        Vector3 visor = P(0.012f, 1.645f, 0.19f);
        var silk = new Silk
        {
            Inside = body.Distance, Tall = 2.2f * l, Visor = visor, VisorSize = new Vector2(0.088f, 0.036f) * t * MathF.Sqrt(_mouth), Clear = Geo.Clamp01(0.5f + 0.5f * (_mouth - 1)),
            Thread = AlienMaker.Tinted(Geo.Rgb(0xC7B38F), _hue, _recipe["vivid"], _dark), Light = _look.Light, Hot = _look.Hot, Climb = (0.55f + 0.85f * fed) * l, Glow = _recipe["glow"], Loose = _recipe["worn"], Wet = Wet, Dirt = _recipe["dirt"], Seed = Own("silk"),
        };
        Wall("pod", ["Body", "Pod1", "Pod2", "Pod3", "Tip", "KneeL", "KneeR", "ElbowL", "ElbowR", "Palm", "Face"], clay, [.. ((float[])[0, 0.07f, 0.17f, 0.30f, 0.45f, 0.60f, 0.74f, 0.88f, 1.02f, 1.15f, 1.28f, 1.41f, 1.53f, 1.65f, 1.77f, 1.88f, 1.98f, 2.08f, 2.18f]).Select(Ring)], 1.3f * MathF.Max(t, b * t), 2, [1500, 660, 225, 84], silk, 1, 5);
        _top = 2.23f * l;

        for (int i = 0; i < young.Length; i++)
        {
            float a = young[i].Angle * MathF.PI / 180, r = 0.088f * young[i].Size * _lamp * (1 + 0.55f * MathF.Max(0, fed));
            Vector3 way = new(MathF.Sin(a), 0.45f, MathF.Cos(a)), at = Clay.Touch(clay.Distance, P(0, young[i].Up + 0.05f * fed, 0), way with { Y = 0 }, 1.5f * MathF.Max(t, b * t));
            at.Y = MathF.Max(at.Y, r * 0.9f);
            _bones.Add($"Sac{i + 1}", "Body", at - way * r * 0.6f, at + way * r);
            Egg($"sac {i + 1}", $"Sac{i + 1}", at + Geo.Unit(way) * r * 0.1f, way, r, r * 1.15f, [70, 32, 14, 0], 1.0f);
        }

        // ---------------- pulled threads down to the ground
        (float Angle, float Up, float Out, float Thick)[] ropes = [(33, 0.30f, 0.66f, 1.7f), (52, 1.40f, 1.02f, 0.8f), (75, 0.24f, 0.72f, 2.0f), (96, 0.78f, 0.86f, 1.0f), (112, 1.08f, 1.11f, 0.8f), (131, 0.26f, 0.68f, 1.8f), (148, 1.84f, 1.02f, 0.9f), (172, 0.70f, 0.80f, 1.1f), (-168, 1.42f, 0.98f, 0.8f), (-146, 0.25f, 0.70f, 1.9f), (-128, 1.02f, 0.92f, 0.9f), (-104, 1.80f, 1.04f, 0.8f), (-88, 0.28f, 0.70f, 1.8f), (-66, 1.12f, 0.96f, 0.8f), (-47, 0.72f, 0.80f, 1.1f), (-24, 0.27f, 0.66f, 1.8f), (6, 0.22f, 0.64f, 1.7f)];
        for (int i = 0; i < ropes.Length; i++)
        {
            var o = ropes[i];
            float a = (o.Angle + random.Signed() * 5) * MathF.PI / 180, r = 0.0078f * o.Thick * thread;
            var way = new Vector3(MathF.Sin(a), 0, MathF.Cos(a));
            var top = Clay.Touch(clay.Distance, P(0, o.Up, 0), way, 1.3f * MathF.Max(t, b * t)) - way * 0.035f;
            var down = way * o.Out * MathF.Max(1, b) * MathF.Max(1, t * 0.9f + 0.1f) with { } + Y * r * 2.2f;
            Thread($"thread {i + 1}", o.Up < 0.42f ? "Body" : o.Up < 0.92f ? "Pod1" : o.Up < 1.42f ? "Pod2" : "Pod3", top, "Root", down, o.Up < 0.5f ? 0.05f : 0.10f * o.Up, r, [34, 14, o.Up < 0.5f ? 0 : 6, 0], new Strand { Color = silk.Thread * 1.06f, Rough = 0.55f - 0.3f * Wet, Size = 0.03f, Seed = Own("thread") + (uint)i }, 3.4f, 1.8f);
        }
        _landmarks["visor"] = visor;
        _landmarks["top"] = P(0, 2.17f, 0);
    }
}

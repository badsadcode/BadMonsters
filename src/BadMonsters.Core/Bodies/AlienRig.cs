using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// One pose of an alien as named pulls, all 0 in the pose it is modelled in. Angles in radians, lengths in metres of the sculpture.
/// <para>X, Y, Z, Pitch, Yaw, Roll: the whole body. Pitch leans forward, yaw turns to its left, roll lifts its left side.</para>
/// <para>Name.p, Name.y, Name.r: pitch, yaw and roll of a bone, or of every bone of a chain.</para>
/// <para>leg.X, leg.Y, leg.Z: a foot, counted from where it stands; leg.p, leg.y, leg.r turn it; leg.Free at 1 carries it with the body.</para>
/// <para>Opener.Open: spreads jaws, hooks or claws. Limp: 1 lets all chains hang like ropes.</para>
/// <para>Name.Size: for a bone that can swell, how much larger it is than modelled; -1 is nothing.</para>
/// A star in a name stands for both sides and mirrors what has to be mirrored.
/// </summary>
internal readonly struct Stance(IReadOnlyDictionary<string, int> names, float[] values)
{
    public float[] Values => values;
    public ref float this[string name] => ref values[names[name]];
    public bool Has(string name) => names.ContainsKey(name);
    public Stance Copy() => new(names, (float[])values.Clone());
    /// <summary>Adds to a pull, or with a star to both sides.</summary>
    public void Add(string name, float value) { foreach (var (n, v) in Sides(name, value)) this[n] += v; }

    public static IEnumerable<(string Name, float Value)> Sides(string name, float value) =>
        name.Contains('*') ? [(name.Replace('*', 'L'), value), (name.Replace('*', 'R'), name.EndsWith(".X") || name.EndsWith(".y") || name.EndsWith(".r") ? -value : value)] : [(name, value)];
}

/// <summary>
/// Turns stances into bones for any number of legs. Tails, fins and feelers are chains: they aim for their pose, but as things with
/// weight that hang on something that moves, so they come late, swing on, trail in the wind and lie down on the ground.
/// </summary>
internal sealed class AlienRig
{
    /// <summary>A limb that stands on the ground: two bones and a foot.</summary>
    private sealed record Leg(string Name, int Root, int Middle, int Foot, Reach Reach);
    /// <param name="Beat">How often a second it would swing by itself: stiff things quickly, ropes slowly.</param>
    /// <param name="Drag">How much the air holds it back.</param>
    /// <param name="Fastest">The fastest any part of it turns, in radians a second.</param>
    /// <param name="Slack">How much of its stiffness it can lose: a rope all, a wing with bones in it little.</param>
    /// <param name="Calm">How soon it stops swinging: at 1 it does not swing past where it aims.</param>
    /// <param name="Hangs">Whether it wants to hang straight down, however the body is turned, instead of keeping its shape.</param>
    /// <param name="Low">Whether it lies on the ground from the start, with its bones there too. Then no joint sinks lower than it was built, and its skin is not asked.</param>
    public sealed record Chain(string Name, string[] Bones, float Beat, float Drag, float Fastest = 20, float Slack = 1, float Calm = 0.55f, bool Hangs = false, bool Low = false);

    private readonly Skeleton _skeleton;
    private readonly IReadOnlyList<Bone> _bones;
    private readonly float _scale;
    private readonly Vertex[] _skin;
    private readonly Leg[] _legs;
    private readonly (int[] Bones, float[] Thick, Vector3[][][] Skin, Chain Chain)[] _chains;
    private static readonly Vector3[] Sides = [.. from x in new[] { -1, 0, 1 } from y in new[] { -1, 0, 1 } from z in new[] { -1, 0, 1 } where x != 0 || y != 0 || z != 0 select Vector3.Normalize(new(x, y, z))];
    private readonly int[] _inChain, _part;
    private readonly Dictionary<int, (string Group, Vector3 Axis)> _openers = [];
    private readonly Dictionary<string, int> _names = [];
    private readonly int[] _swells;
    /// <summary>Single parts have other sizes than sculpted, so more has to give way than the movements were written for.</summary>
    private readonly bool _resized;

    public int Mover { get; }
    public IReadOnlyList<string> Legs { get; }

    public AlienRig(Sculpture body, Level skin, string mover, (string Name, string[] Bones)[] legs, Chain[] chains, (string Name, string[] Bones)[] openers, string[]? swells = null)
    {
        (_skeleton, _bones, _scale, _skin) = (body.Skeleton, body.Skeleton.Bones, body.Scale, skin.Vertices);
        _resized = body.Modelled is not null;
        Mover = _skeleton[mover];
        Legs = [.. legs.Select(l => l.Name)];
        foreach (string n in new[] { "X", "Y", "Z", "Pitch", "Yaw", "Roll", "Limp" }) Name(n);
        foreach (var b in _bones) Turning(b.Name);
        _swells = [.. (swells ?? []).Select(b => _skeleton[b])];
        foreach (int b in _swells) Name(_bones[b].Name + ".Size");
        _legs = [.. legs.Select(l =>
        {
            foreach (string n in new[] { ".X", ".Y", ".Z", ".Free" }) Name(l.Name + n);
            Turning(l.Name);
            int[] b = [.. l.Bones.Select(n => _skeleton[n])];
            return new Leg(l.Name, b[0], b[1], b[2], new(_bones[b[0]].Joint, _bones[b[1]].Joint, _bones[b[2]].Joint));
        })];
        _inChain = new int[_bones.Count];
        Array.Fill(_inChain, -1);
        for (int i = 0; i < chains.Length; i++) { Turning(chains[i].Name); foreach (string b in chains[i].Bones) _inChain[_skeleton[b]] = i; }
        foreach (var (name, group) in openers)
        {
            Name(name + ".Open");
            foreach (string n in group)
            {
                // Away from the line of the bone it sits on.
                var (b, parent) = (_bones[_skeleton[n]], _bones[_bones[_skeleton[n]].Parent]);
                var out_ = Geo.Across(b.End - parent.Joint, Geo.Unit(parent.End - parent.Joint));
                _openers[_skeleton[n]] = (name + ".Open", Geo.Unit(Vector3.Cross(b.End - b.Joint, out_)));
            }
        }
        var main = _skin.Select(v => { var w = v.Weights; float m = MathF.Max(MathF.Max(w.X, w.Y), MathF.Max(w.Z, w.W)); return (int)(m == w.X ? v.Bone0 : m == w.Y ? v.Bone1 : m == w.Z ? v.Bone2 : v.Bone3); }).ToArray();
        _chains = [.. chains.Select(c =>
        {
            int[] b = [.. c.Bones.Select(n => _skeleton[n])];
            // The points of each bone that stick out farthest, with everything that hangs on the last one, at thirteen widths from shut to open.
            return (b, b.Select(i => _skin.Where((_, v) => main[v] == i).Select(v => Geo.ToSegment(v.Position / _scale, _bones[i].Joint, _bones[i].End)).DefaultIfEmpty(0.03f).Average()).ToArray(), Enumerable.Range(0, 13).Select(open => b.Select((i, k) =>
            {
                var all = _skin.Where((_, v) => main[v] == i || k == b.Length - 1 && _bones[main[v]].Parent == i).Select(v => Opened(v.Position / _scale, (int)v.Bone0, (open - 1) * 0.1f) - _bones[i].Joint).ToArray();
                return all.Length == 0 ? [] : Sides.Select(d => all.MaxBy(v => Vector3.Dot(v, d))).Distinct().ToArray();
            }).ToArray()).ToArray(), c);
        })];
        // What each point belongs to when it meets the ground: 0 the body, then the feet, -1 what looks after itself, -2 and less the
        // rest of a leg, which only meets the ground when the body carries it.
        _part = [.. main.Select(b =>
        {
            int foot = Array.FindIndex(_legs, l => IsOn(b, l.Foot)), leg = -1;
            // What is bolted to a leg goes where that goes.
            for (int at = b; at >= 0 && leg < 0; at = _bones[at].Parent) { int here = at; leg = Array.FindIndex(_legs, l => l.Root == here || l.Middle == here); }
            return foot >= 0 ? foot + 1 : leg >= 0 ? -2 - leg : Hangs(b) ? -1 : 0;
        })];

        Vector3 Opened(Vector3 at, int bone, float open) => _openers.TryGetValue(bone, out var o) ? _bones[bone].Joint + Vector3.Transform(at - _bones[bone].Joint, Quaternion.CreateFromAxisAngle(o.Axis, open)) : at;
        void Name(string n) => _names[n] = _names.Count;
        void Turning(string n) { foreach (string a in new[] { ".p", ".y", ".r" }) Name(n + a); }
        // Fingers belong to their hand.
        bool IsOn(int b, int on) { for (; b >= 0; b = _bones[b].Parent) if (b == on) return true; return false; }
        bool Hangs(int b) { for (; b >= 0; b = _bones[b].Parent) if (_inChain[b] >= 0) return true; return false; }
    }

    public Stance Rest => new(_names, new float[_names.Count]);
    public int Channel(string name) => _names[name];
    public int Foot(string leg) => _legs.First(l => l.Name == leg).Foot;
    public Vector3 FootAt(string leg) => _bones[Foot(leg)].Joint;
    public Vector3 Joint(string bone) => _bones[_skeleton[bone]].Joint;
    public Vector3 End(string bone) => _bones[_skeleton[bone]].End;
    public float Reach(string leg) => _legs.First(l => l.Name == leg).Reach.Length;

    private static Quaternion Turn(float pitch, float yaw, float roll) => BruteRig.Turn(pitch, yaw, roll);

    /// <summary>Solves a whole movement. The stances are changed where the body has to give way.</summary>
    /// <param name="grounded">Also keeps the body out of the ground.</param>
    /// <param name="lying">It goes down in this movement, so its legs may leave their places.</param>
    /// <param name="travel">Metres per second the ground passes, as wind for whatever trails.</param>
    /// <param name="step">Seconds between two stances.</param>
    /// <param name="digs">It goes through the ground, so nothing is kept out of it.</param>
    public Frame[] Solve(Stance[] stances, bool loop, bool grounded, Vector3 travel, float step, bool lying, bool digs = false)
    {
        if (digs) return Swung();
        var drop = BruteRig.Soften([.. stances.Select(TooFar)], loop);
        for (int i = 0; i < stances.Length; i++) stances[i]["Y"] -= drop[i];
        if (_resized) { var rise = BruteRig.Soften([.. stances.Select(TooNear)], loop); for (int i = 0; i < stances.Length; i++) stances[i]["Y"] += rise[i]; }
        if (ChinFirst) Chin();
        foreach (var s in stances) Lift(s, grounded || _resized, lying);
        // Feet that hold their place matter more than a belly that touches the ground.
        if (_resized && !lying) foreach (var s in stances) s["Y"] -= TooFar(s);
        if (ChinUp) Chin();
        return Swung();

        // Twice, because a neck does not go up in a straight line.
        void Chin()
        {
            for (int again = 0; again < 2; again++)
            {
                var raise = BruteRig.Soften([.. stances.Select(ChinTooLow)], loop);
                for (int i = 0; i < stances.Length; i++) stances[i]["Neck.p"] -= raise[i];
            }
        }

        Frame[] Swung()
        {
            var frames = stances.Select(Pose).ToArray();
            Swing(stances, frames, loop, travel, step, digs);
            Pistons.Aim(_skeleton, frames, Mover);
            for (int i = 1; i < frames.Length; i++) for (int b = 0; b < frames[i].Turns.Length; b++)
                if (Quaternion.Dot(frames[i - 1].Turns[b], frames[i].Turns[b]) < 0) frames[i].Turns[b] = Quaternion.Negate(frames[i].Turns[b]);
            return frames;
        }
    }

    /// <summary>For an animal whose head hangs lower than its shoulders: the neck keeps the chin out of the ground.</summary>
    public bool ChinUp { get; init; }
    /// <summary>And gives way before the body does, which a head on a long neck would lift off the ground.</summary>
    public bool ChinFirst { get; init; }

    /// <summary>How far the neck has to turn up until head and jaw are out of the ground.</summary>
    private float ChinTooLow(Stance s)
    {
        var pose = Pose(s);
        var posed = new Posed(_skeleton, pose with { Shift = pose.Shift * _scale }, Mover, _scale);
        var matrices = posed.Matrices();
        int neck = _skeleton["Neck"], head = _skeleton["Head"], jaw = _skeleton["Jaw"];
        float most = 0;
        foreach (var v in _skin)
        {
            if (v.Bone0 != head && v.Bone0 != jaw) continue;
            var at = Posed.Skin(v, matrices) / _scale - posed.Joints[neck] / _scale;
            float deep = 0.006f - Posed.Skin(v, matrices).Y / _scale;
            if (deep > 0) most = MathF.Max(most, deep / MathF.Max(0.3f, new Vector2(at.X, at.Z).Length()));
        }
        return most;
    }

    private Vector3 BodyAt(Stance s) => _bones[Mover].Joint + new Vector3(s["X"], s["Y"], s["Z"]);
    private static Quaternion BodyTurn(Stance s) => Turn(s["Pitch"], s["Yaw"], s["Roll"]);

    private (Vector3 At, Quaternion Turn) FootOf(Stance s, Leg leg)
    {
        string n = leg.Name;
        Vector3 rest = _bones[leg.Foot].Joint, off = new(s[n + ".X"], s[n + ".Y"], s[n + ".Z"]);
        var turn = Turn(s[n + ".p"], s[n + ".y"], s[n + ".r"]);
        float free = s[n + ".Free"];
        if (free <= 0) return (rest + off, turn);
        var body = BodyTurn(s);
        return (Vector3.Lerp(rest + off, BodyAt(s) + Vector3.Transform(rest + off - _bones[Mover].Joint, body), free), Quaternion.Slerp(turn, body * turn, free));
    }

    /// <summary>By how much the body has to come down for all feet to reach their places.</summary>
    private float TooFar(Stance s)
    {
        float need = 0;
        var posed = new Posed(_skeleton, Pose(s), Mover);
        foreach (var leg in _legs)
        {
            if (s[leg.Name + ".Free"] > 0.5f) continue;
            Vector3 hip = posed.Joints[leg.Root], foot = FootOf(s, leg).At;
            float reach = leg.Reach.Length * 0.985f, flat = new Vector2(hip.X - foot.X, hip.Z - foot.Z).Length();
            need = MathF.Max(need, hip.Y - foot.Y - MathF.Sqrt(MathF.Max(0, reach * reach - flat * flat)));
        }
        return need;
    }

    private float TooNear(Stance s)
    {
        var posed = new Posed(_skeleton, Pose(s), Mover);
        return _legs.Where(l => s[l.Name + ".Free"] <= 0.5f).Select(l => l.Reach.TooNear(posed.Joints[l.Root], FootOf(s, l).At)).DefaultIfEmpty(0).Max();
    }

    /// <summary>Pushes feet and a sinking body out of the ground, each for itself.</summary>
    private void Lift(Stance s, bool grounded, bool lying)
    {
        int parts = _legs.Length + 1;
        float[] lifted = new float[parts], low = new float[parts];
        for (int round = 0; round < 24; round++)
        {
            var pose = Pose(s);
            var matrices = new Posed(_skeleton, pose with { Shift = pose.Shift * _scale }, Mover, _scale).Matrices();
            Array.Fill(low, float.MaxValue);
            for (int i = 0; i < _skin.Length; i++)
            {
                int part = _part[i];
                if (part <= -2 && s[_legs[-2 - part].Name + ".Free"] > 0.5f || part <= -2 && _resized && _bones[(int)_skin[i].Bone0].Parent != _legs[-2 - part].Root) part = 0;
                // The lower half of a leg that lies down is lifted by its foot.
                else if (part <= -2 && _resized && lying) part = -1 - part;
                if (part >= 0) low[part] = MathF.Min(low[part], Posed.Skin(_skin[i], matrices).Y / _scale);
            }
            float moved = 0;
            for (int part = grounded ? 0 : 1; part < parts; part++)
            {
                if (low[part] == float.MaxValue) continue;
                float before = lifted[part], change = (lifted[part] = MathF.Max(0, before - low[part] - 0.003f)) - before;
                moved = MathF.Max(moved, MathF.Abs(change));
                if (part == 0) { s["Y"] += change; continue; }
                // A foot that is carried is moved in the body's own directions.
                string leg = _legs[part - 1].Name;
                var up = Vector3.Lerp(Vector3.UnitY, Vector3.Transform(Vector3.UnitY, Quaternion.Conjugate(BodyTurn(s))), s[leg + ".Free"]) * change;
                s[leg + ".X"] += up.X; s[leg + ".Y"] += up.Y; s[leg + ".Z"] += up.Z;
            }
            if (moved < 0.001f) break;
        }
    }

    /// <summary>The bones for one stance, with the shift in metres of the sculpture and chains exactly where they aim.</summary>
    private Frame Pose(Stance s)
    {
        int n = _bones.Count;
        var (world, local, at, wanted) = (new Quaternion[n], new Quaternion[n], new Vector3[n], new Quaternion?[n]);
        var values = s.Values;
        for (int i = 0; i < n; i++)
        {
            int parent = _bones[i].Parent;
            if (parent < 0) { (world[i], local[i], at[i]) = (Quaternion.Identity, Quaternion.Identity, _bones[i].Joint); continue; }
            at[i] = i == Mover ? BodyAt(s) : at[parent] + Vector3.Transform(_bones[i].Joint - _bones[parent].Joint, world[parent]);
            foreach (var leg in _legs) if (leg.Root == i)
            {
                var (foot, turn) = FootOf(s, leg);
                var (a, b) = leg.Reach.Solve(at[i], foot, world[parent]);
                (wanted[i], wanted[leg.Middle], wanted[leg.Foot]) = (a, b, turn);
            }
            if (wanted[i] is { } want) local[i] = Quaternion.Normalize(Quaternion.Conjugate(world[parent]) * want);
            else
            {
                int c = _names[_bones[i].Name + ".p"];
                var turn = Turn(values[c], values[c + 1], values[c + 2]);
                if (_inChain[i] >= 0) { c = _names[_chains[_inChain[i]].Chain.Name + ".p"]; turn *= Turn(values[c], values[c + 1], values[c + 2]); }
                if (_openers.TryGetValue(i, out var o)) turn *= Quaternion.CreateFromAxisAngle(o.Axis, s[o.Group]);
                if (i == Mover) turn = BodyTurn(s) * turn;
                local[i] = Quaternion.Normalize(turn);
            }
            world[i] = Quaternion.Normalize(world[parent] * local[i]);
        }
        float[]? sizes = null;
        if (_swells.Length > 0)
        {
            sizes = new float[n];
            Array.Fill(sizes, 1);
            // Never quite nothing: normals need a size to point from.
            foreach (int b in _swells) sizes[b] = MathF.Max(0.02f, 1 + s[_bones[b].Name + ".Size"]);
        }
        return new(BodyAt(s) - _bones[Mover].Joint, local) { Sizes = sizes };
    }

    /// <summary>The way it wants to point, but no farther round than it can get.</summary>
    private static Vector3 Toward(Quaternion last, Vector3 rest, Vector3 to, float most)
    {
        var from = Vector3.Transform(rest, last);
        float angle = MathF.Acos(Math.Clamp(Vector3.Dot(Geo.Unit(from), Geo.Unit(to)), -1, 1));
        return angle <= most ? to : Geo.Unit(Vector3.Lerp(Geo.Unit(from), Geo.Unit(to), most / angle)) * to.Length();
    }

    /// <summary>Turns something on by the shortest way until what pointed one way points the other.</summary>
    private static Quaternion Bend(Quaternion turn, Vector3 from, Vector3 to)
    {
        from = Geo.Unit(from);
        float same = Vector3.Dot(from, to);
        return same < -0.999f ? turn : Quaternion.Normalize(Quaternion.Normalize(new Quaternion(Vector3.Cross(from, to), 1 + same)) * turn);
    }

    /// <summary>Lets the chains swing: the end of each bone is a weight on a spring that pulls it to where the pose wants it.</summary>
    private void Swing(Stance[] stances, Frame[] frames, bool loop, Vector3 travel, float step, bool digs)
    {
        if (_chains.Length == 0) return;
        const int parts = 6;
        int n = frames.Length;
        var posed = frames.Select(f => new Posed(_skeleton, f, Mover)).ToArray();
        var aims = frames.Select(f => (Quaternion[])f.Turns.Clone()).ToArray();
        float h = step / parts;
        foreach (var (bones, thick, skin, chain) in _chains)
        {
            int m = bones.Length, root = _bones[bones[0]].Parent;
            Vector3[] at = new Vector3[m], pace = new Vector3[m], aimed = new Vector3[m];
            var last = new Quaternion[m];
            bool started = false;
            var length = bones.Select(b => Vector3.Distance(_bones[b].Joint, _bones[b].End)).ToArray();
            // Straight down, or where there is no room for that, down as far as the ground and ahead of the body from there.
            Vector3 Plumb(Vector3 joint, int k, Quaternion body)
            {
                float down = Geo.Clamp01((joint.Y - thick[m - 1] - 0.01f) / length[k..].Sum());
                return Geo.Unit(Vector3.Transform(Vector3.UnitZ, body) with { Y = 0 }) * MathF.Sqrt(1 - down * down) - Vector3.UnitY * down;
            }
            Quaternion Down(Quaternion q, Vector3 joint, int k, Quaternion body) => chain.Hangs ? Bend(q, Vector3.Transform(_bones[bones[k]].End - _bones[bones[k]].Joint, q), Plumb(joint, k, body)) : q;
            if (chain.Hangs)
            {
                var from = posed[0].Joints[bones[0]];
                for (int k = 0; k < m; k++) { from += Plumb(from, k, posed[0].Turns[root]) * length[k]; at[k] = aimed[k] = from; }
            }
            else for (int k = 0; k < m; k++) at[k] = aimed[k] = posed[0].Joints[bones[k]] + Vector3.Transform(_bones[bones[k]].End - _bones[bones[k]].Joint, posed[0].Turns[bones[k]]);
            // A loop runs until it has forgotten how it began.
            int rounds = loop ? Math.Max(3, (int)MathF.Ceiling(6 / (n * step))) : 1;
            for (int i = 0; i < n * rounds; i++)
            {
                int now = i % n, before = i == 0 ? (loop ? n - 1 : 0) : (i - 1) % n;
                var turns = new Quaternion[m];
                int child = bones[^1] + 1;
                float open = child < _bones.Count && _openers.TryGetValue(child, out var opener) ? stances[now][opener.Group] : 0;
                var shape = skin[Math.Clamp((int)MathF.Round(open * 10) + 1, 0, 12)];
                for (int part = 1; part <= parts; part++)
                {
                    float u = part / (float)parts, limp = Geo.Lerp(stances[before]["Limp"], stances[now]["Limp"], u) * chain.Slack;
                    float beat = chain.Beat * MathF.Tau * (1 - 0.88f * limp), hold = beat * beat, damp = 2 * chain.Calm * beat;
                    var turn = Quaternion.Slerp(posed[before].Turns[root], posed[now].Turns[root], u);
                    var body = turn;
                    var joint = Vector3.Lerp(posed[before].Joints[root], posed[now].Joints[root], u) + Vector3.Transform(_bones[bones[0]].Joint - _bones[root].Joint, turn);
                    for (int k = 0; k < m; k++)
                    {
                        var rest = _bones[bones[k]].End - _bones[bones[k]].Joint;
                        var want = Down(Quaternion.Normalize(turn * Quaternion.Slerp(aims[before][bones[k]], aims[now][bones[k]], u)), joint, k, body);
                        var aim = joint + Vector3.Transform(rest, want);
                        var push = (aim - at[k]) * hold + ((aim - aimed[k]) / h - pace[k]) * damp - (pace[k] + travel) * chain.Drag - Vector3.UnitY * 9.8f * limp;
                        aimed[k] = aim;
                        pace[k] += push * h;
                        var next = at[k] + pace[k] * h;
                        next = joint + Geo.Unit(next - joint) * length[k];
                        if (started) next = joint + Toward(last[k], rest, next - joint, (chain.Fastest - 0.55f * chain.Fastest * limp) * h);
                        // Bent from the pose it wants; where it hangs the other way round, carried on from the moment before so that it cannot flip.
                        float same = Vector3.Dot(Geo.Unit(aim - joint), Geo.Unit(next - joint));
                        Quaternion Bent(Vector3 to) => Quaternion.Slerp(started ? Bend(last[k], Vector3.Transform(rest, last[k]), to) : want, Bend(want, aim - joint, to), started ? Geo.Smooth(-0.98f, 0.5f, same) * 0.15f : 1);
                        turn = Bent(Geo.Unit(next - joint));
                        bool touches = false;
                        for (int again = digs ? 4 : 0; again < 4; again++)
                        {
                            float low = MathF.Min(0, next.Y - (chain.Low ? _bones[bones[k]].End.Y : thick[Math.Min(k + 1, m - 1)]));
                            if (!chain.Low) foreach (var v in shape[k]) low = MathF.Min(low, joint.Y + Vector3.Transform(v, turn).Y);
                            if (low > -0.002f) break;
                            touches = true;
                            // Lies on the ground: as far down as it goes, and the rest of the length sideways.
                            float y = Math.Clamp(next.Y - low - joint.Y, -length[k], length[k]);
                            var flat = Geo.Unit((next - joint) with { Y = 0 } + Vector3.Transform(rest, last[k]) with { Y = 0 } * 0.6f);
                            next = joint + flat * MathF.Sqrt(MathF.Max(0, length[k] * length[k] - y * y)) + Vector3.UnitY * y;
                            turn = Bent(Geo.Unit(next - joint));
                        }
                        if (chain.Hangs && started && touches)
                        {
                            // The body can push it aside, but not at once.
                            next = joint + Toward(last[k], rest, next - joint, chain.Fastest * 5.5f * h);
                            turn = Bent(Geo.Unit(next - joint));
                        }
                        last[k] = turn;
                        pace[k] = Vector3.Clamp((next - at[k]) / h, new(-20), new(20)) * (touches ? 0.6f : 1);
                        at[k] = next;
                        turns[k] = turn;
                        joint += Vector3.Transform(rest, turn);
                        if (k + 1 < m) joint += Vector3.Transform(_bones[bones[k + 1]].Joint - _bones[bones[k]].End, turn);
                    }
                    started = true;
                }
                if (i < n * (rounds - 1)) continue;
                var parent = posed[now].Turns[root];
                for (int k = 0; k < m; k++) { frames[now].Turns[bones[k]] = Quaternion.Normalize(Quaternion.Conjugate(parent) * turns[k]); parent = turns[k]; }
            }
        }
    }
}

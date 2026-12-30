using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// What an animator can pull at. Angles in radians, lengths in metres of the sculpture. Pitch leans forward, yaw turns to the
/// monster's left, roll lifts its left side.
/// </summary>
internal enum Pull
{
    HipsX, HipsY, HipsZ, HipsPitch, HipsYaw, HipsRoll, SpinePitch, SpineYaw, SpineRoll, ChestPitch, ChestYaw, ChestRoll,
    NeckPitch, NeckYaw, NeckRoll, HeadPitch, HeadYaw, HeadRoll,
    /// <summary>1 keeps the head level whatever the body does; the angles of the head then count from the world.</summary>
    Steady,
    Jaw,
    // From here on once for each side, left first.
    Shrug, Forward,
    /// <summary>The upper arm: forward, outward, forward again for an arm that is spread, and around itself, which turns the elbow outward.</summary>
    Swing, Spread, Sweep, Twist,
    Elbow, Wrist, Curl,
    /// <summary>1 lets the arm hang from the world, 0 carries it with the chest.</summary>
    Hang,
    /// <summary>1 puts the knuckles at HandX (outward), HandY and HandZ, whatever the angles say.</summary>
    Hold, HandX, HandY, HandZ, HandPitch,
    /// <summary>1 lays the knuckles on the body instead: HandX, HandY and HandZ are then a place on the body at rest, and move with the chest.</summary>
    Touch,
    /// <summary>Lifts the whole arm by this height at the hand.</summary>
    Raise,
    /// <summary>The ball of the foot, counted from where it stands at rest. FootX goes outward.</summary>
    FootX, FootY, FootZ, FootPitch, FootYaw, FootRoll, ToePitch, KneeOut,
    Count,
}

/// <summary>One set of pulls.</summary>
internal readonly struct Pulls(float[] values)
{
    public const int Side = (int)Pull.Count - (int)Pull.Shrug, Size = (int)Pull.Count + Side;
    public static int At(Pull p, int side) => (int)p + side * Side;
    public float[] Values => values;
    public ref float this[Pull p] => ref values[(int)p];
    public ref float this[Pull p, int side] => ref values[At(p, side)];
    public Pulls Copy() => new((float[])values.Clone());
}

/// <summary>Turns pulls into bones: solves legs and arms, and keeps the body on top of the ground and within reach of its feet.</summary>
internal sealed class BruteRig
{
    private static readonly string[] Marks = ["L", "R"];
    private readonly Skeleton _bones;
    private readonly float _scale;
    private readonly Vertex[] _skin;
    /// <summary>What each point belongs to when it meets the ground: 0 body, 1 and 2 feet, 3 and 4 arms, -1 whatever hangs between them.</summary>
    private readonly int[] _part;
    private readonly Limb[] _legs, _arms;
    private readonly bool _open;
    private readonly string[] _fingers;
    private readonly HairSwing? _hair;
    private readonly int _hips, _spine, _chest, _neck, _head, _jaw;

    private sealed record Limb(int Root, int Middle, int End, int Tip, Reach Reach, Vector3 ToTip);

    public Skeleton Skeleton => _bones;
    public int Mover => _hips;
    /// <summary>Length of a stretched leg.</summary>
    public float Leg => _legs[0].Reach.Length;
    public float HipHeight => _bones.Bones[_legs[0].Root].Joint.Y;
    public Vector3 Ball => _bones.Bones[_legs[0].Tip].Joint;
    public Vector3 Knuckles => _bones.Bones[_arms[0].Tip].Joint;
    /// <summary>How far down the knuckles of a hanging arm come, as a part of the height of the shoulder.</summary>
    public float ArmReach => _resized ? MathF.Min(Hangs(_arms[0]), Hangs(_arms[1])) : Hangs(_arms[0]);
    private float Hangs(Limb arm) => (arm.Reach.Length + arm.ToTip.Length()) / _bones.Bones[arm.Root].Joint.Y;
    /// <summary>Single parts have other sizes than sculpted, so more has to give way than the movements were written for.</summary>
    private readonly bool _resized;
    private readonly bool[] _calf;
    /// <summary>The front of the body at rest, at a distance from the middle and a height. Follows every slider.</summary>
    public float Front(float x, float y) => _skin.Where((v, i) => _part[i] == 0 && v.Bone0 != _head && v.Bone0 != _jaw && MathF.Abs(v.Position.X / _scale - x) < 0.12f && MathF.Abs(v.Position.Y / _scale - y) < 0.12f).Select(v => v.Position.Z / _scale).DefaultIfEmpty(_bones.Bones[_chest].Joint.Z).Max();
    public Vector3 Joint(string bone) => _bones.Bones[_bones[bone]].Joint;
    public int Toe(int side) => _legs[side].Tip;
    public int Knuckle(int side) => _arms[side].Tip;

    public BruteRig(Sculpture body, Level skin)
    {
        (_bones, _scale, _skin) = (body.Skeleton, body.Scale, skin.Vertices);
        _resized = body.Modelled is not null;
        (_hips, _spine, _chest, _neck, _head, _jaw) = (_bones["Hips"], _bones["Spine"], _bones["Chest"], _bones["Neck"], _bones["Head"], _bones["Jaw"]);
        _legs = [.. Marks.Select(s => Make("UpperLeg" + s, "LowerLeg" + s, "Foot" + s, "Toes" + s))];
        _arms = [.. Marks.Select(s => Make("UpperArm" + s, "LowerArm" + s, "Hand" + s, "Finger2A" + s))];
        _open = _bones.Bones.Any(b => b.Name == "Finger4AL");
        _fingers = _open ? ["Finger1", "Finger2", "Finger3", "Finger4", "Thumb"] : ["Finger1", "Finger2", "Finger3", "Thumb"];
        if (_bones.Bones.Any(b => b.Name.StartsWith("Hair"))) _hair = new(_bones, _hips);
        var part = _bones.Bones.Select(b =>
        {
            int side = b.Name[^1] == 'R' ? 1 : 0;
            if (b.Name.StartsWith("Hair")) return -1;
            return b.Name[..^1] switch { "Foot" or "Toes" => 1 + side, "UpperArm" or "Shoulder" => -1, "LowerArm" or "Hand" or "ThumbA" or "ThumbB" => 3 + side, var n when n.StartsWith("Finger") => 3 + side, _ => 0 };
        }).ToArray();
        _part = [.. _skin.Select(Main)];
        _calf = [.. _skin.Select(v => _bones.Bones[(int)v.Bone0].Name.StartsWith("LowerLeg"))];

        Limb Make(string root, string middle, string end, string tip)
        {
            int a = _bones[root], b = _bones[middle], c = _bones[end], d = _bones[tip];
            Vector3 p = _bones.Bones[a].Joint, q = _bones.Bones[b].Joint, r = _bones.Bones[c].Joint;
            return new(a, b, c, d, new(p, q, r), _bones.Bones[d].Joint - r);
        }
        int Main(Vertex v)
        {
            var w = v.Weights;
            float m = MathF.Max(MathF.Max(w.X, w.Y), MathF.Max(w.Z, w.W));
            return part[m == w.X ? v.Bone0 : m == w.Y ? v.Bone1 : m == w.Z ? v.Bone2 : v.Bone3];
        }
    }

    public static Quaternion Turn(float pitch, float yaw = 0, float roll = 0) =>
        Quaternion.CreateFromAxisAngle(Vector3.UnitY, yaw) * Quaternion.CreateFromAxisAngle(Vector3.UnitX, pitch) * Quaternion.CreateFromAxisAngle(Vector3.UnitZ, roll);

    /// <summary>Solves a whole movement. The pulls are changed where the body has to give way.</summary>
    /// <param name="grounded">Also pushes a falling body out of the ground.</param>
    public Frame[] Solve(Pulls[] pulls, bool loop, bool grounded, Vector3 travel)
    {
        // Legs that would be too short bring the hips down, softly and a little ahead of time.
        var drop = Soften([.. pulls.Select(TooFar)], loop);
        for (int i = 0; i < pulls.Length; i++) pulls[i][Pull.HipsY] -= drop[i];
        if (_resized) { var rise = Soften([.. pulls.Select(TooNear)], loop); for (int i = 0; i < pulls.Length; i++) pulls[i][Pull.HipsY] += rise[i]; }
        foreach (var p in pulls) Lift(p, grounded);
        // Feet that hold their place matter more than a belly that touches the ground.
        if (_resized && !grounded) foreach (var p in pulls) p[Pull.HipsY] -= TooFar(p);
        var frames = pulls.Select(Pose).ToArray();
        _hair?.Swing(frames, loop, travel);
        // Neighbours keep to the same half of the sphere, or a plain interpolation would go the long way.
        for (int i = 1; i < frames.Length; i++) for (int b = 0; b < frames[i].Turns.Length; b++)
            if (Quaternion.Dot(frames[i - 1].Turns[b], frames[i].Turns[b]) < 0) frames[i].Turns[b] = Quaternion.Negate(frames[i].Turns[b]);
        return frames;
    }

    internal static float[] Soften(float[] need, bool loop)
    {
        const int reach = 4;
        int n = need.Length;
        float Of(float[] v, int i) => v[loop ? (i % n + n) % n : Math.Clamp(i, 0, n - 1)];
        var wide = new float[n];
        for (int i = 0; i < n; i++) for (int k = -reach; k <= reach; k++) wide[i] = MathF.Max(wide[i], Of(need, i + k));
        for (int round = 0; round < 2; round++)
        {
            var next = new float[n];
            for (int i = 0; i < n; i++) for (int k = -reach / 2; k <= reach / 2; k++) next[i] += Of(wide, i + k) / (reach + 1);
            wide = next;
        }
        return wide;
    }

    private Vector3 BallAt(Pulls p, int side)
    {
        float s = side == 0 ? 1 : -1;
        return _bones.Bones[_legs[side].Tip].Joint + new Vector3(p[Pull.FootX, side] * s, p[Pull.FootY, side], p[Pull.FootZ, side]);
    }
    private static Quaternion FootTurn(Pulls p, int side, Pull pitch = Pull.FootPitch) => Turn(0, p[Pull.FootYaw, side] * (side == 0 ? 1 : -1), p[Pull.FootRoll, side]) * Turn(p[pitch, side]);

    private float TooFar(Pulls p)
    {
        float need = 0;
        var hips = HipsAt(p);
        for (int side = 0; side < 2; side++)
        {
            var leg = _legs[side];
            var hip = hips + Vector3.Transform(_bones.Bones[leg.Root].Joint - _bones.Bones[_hips].Joint, HipsTurn(p));
            var ankle = BallAt(p, side) - Vector3.Transform(leg.ToTip, FootTurn(p, side));
            float reach = leg.Reach.Length * 0.985f, flat = new Vector2(hip.X - ankle.X, hip.Z - ankle.Z).Length();
            need = MathF.Max(need, hip.Y - ankle.Y - MathF.Sqrt(MathF.Max(0, reach * reach - flat * flat)));
        }
        if (p[Pull.Hold, 0] < 1 && p[Pull.Hold, 1] < 1) return need;
        // The same for arms that carry.
        var posed = new Posed(_bones, Pose(p), _hips);
        for (int side = 0; side < 2; side++)
        {
            if (p[Pull.Hold, side] < 1 || p[Pull.HandY, side] > BruteMoves.HandFloor + 0.001f) continue;
            var arm = _arms[side];
            Vector3 shoulder = posed.Joints[arm.Root], wrist = Wrist(p, side);
            float reach = arm.Reach.Length * 0.985f, flat = new Vector2(shoulder.X - wrist.X, shoulder.Z - wrist.Z).Length();
            need = MathF.Max(need, shoulder.Y - wrist.Y - MathF.Sqrt(MathF.Max(0, reach * reach - flat * flat)));
        }
        return need;
    }

    private float TooNear(Pulls p)
    {
        float need = 0;
        for (int side = 0; side < 2; side++)
        {
            var leg = _legs[side];
            need = MathF.Max(need, leg.Reach.TooNear(HipsAt(p) + Vector3.Transform(_bones.Bones[leg.Root].Joint - _bones.Bones[_hips].Joint, HipsTurn(p)), BallAt(p, side) - Vector3.Transform(leg.ToTip, FootTurn(p, side))));
        }
        return need;
    }

    /// <summary>Open hands lie flat on the ground, fists stand on their knuckles.</summary>
    private Quaternion Palm(Pulls p, int side) => _open ? Turn(p[Pull.HandPitch, side], side == 0 ? 0.25f : -0.25f) * Turn(0, side == 0 ? -1.5f : 1.5f) : Turn(p[Pull.HandPitch, side], side == 0 ? -0.9f : 0.9f);
    /// <summary>Where the wrist has to be for knuckles that are held.</summary>
    private Vector3 Wrist(Pulls p, int side) => new Vector3(p[Pull.HandX, side] * (side == 0 ? 1 : -1), p[Pull.HandY, side], p[Pull.HandZ, side]) - Vector3.Transform(_arms[side].ToTip, Palm(p, side));

    private Vector3 HipsAt(Pulls p) => _bones.Bones[_hips].Joint + new Vector3(p[Pull.HipsX], p[Pull.HipsY], p[Pull.HipsZ]);
    private static Quaternion HipsTurn(Pulls p) => Turn(p[Pull.HipsPitch], p[Pull.HipsYaw], p[Pull.HipsRoll]);

    /// <summary>
    /// Pushes feet, arms and a fallen body out of the ground, each for itself. What was pushed too far, because something else
    /// has moved since, settles again, but never below where the animator put it.
    /// </summary>
    private void Lift(Pulls p, bool grounded)
    {
        Span<float> lifted = stackalloc float[5], low = stackalloc float[5];
        for (int round = 0; round < 10; round++)
        {
            float moved = 0;
            var matrices = new Posed(_bones, Scaled(Pose(p)), _hips, _scale).Matrices();
            low.Fill(float.MaxValue);
            for (int i = 0; i < _skin.Length; i++)
            {
                int part = _part[i];
                // A thick calf cannot be lifted off the foot it stands on.
                if (_resized && !grounded && _calf[i]) continue;
                if (part >= 0) low[part] = MathF.Min(low[part], Posed.Skin(_skin[i], matrices).Y / _scale);
            }
            for (int part = grounded || _resized ? 0 : 1; part < 5; part++)
            {
                float before = lifted[part], change = (lifted[part] = MathF.Max(0, before - low[part] - 0.003f)) - before;
                moved = MathF.Max(moved, MathF.Abs(change));
                if (part == 0) p[Pull.HipsY] += change;
                else if (part < 3) p[Pull.FootY, part - 1] += change;
                else { p[Pull.HandY, part - 3] += change; p[Pull.Raise, part - 3] += change * (1 - p[Pull.Hold, part - 3]); }
            }
            if (moved < 0.001f) break;
        }
    }

    private static Quaternion Across(Vector3 from, Vector3 to)
    {
        (from, to) = (Geo.Unit(from), Geo.Unit(to));
        return Quaternion.Normalize(new(Vector3.Cross(from, to), 1 + Vector3.Dot(from, to)));
    }

    private Frame Scaled(Frame f) => f with { Shift = f.Shift * _scale };

    /// <summary>The bones for one set of pulls, with the shift in metres of the sculpture.</summary>
    private Frame Pose(Pulls p)
    {
        var bones = _bones.Bones;
        var world = new Quaternion[bones.Count];
        var at = new Vector3[bones.Count];
        var local = new Quaternion[bones.Count];
        Array.Fill(local, Quaternion.Identity);
        (world[0], at[0]) = (Quaternion.Identity, bones[0].Joint);

        void Put(int bone, Quaternion turn, bool inWorld = false)
        {
            int parent = bones[bone].Parent;
            local[bone] = Quaternion.Normalize(inWorld ? Quaternion.Conjugate(world[parent]) * turn : turn);
            world[bone] = Quaternion.Normalize(world[parent] * local[bone]);
            at[bone] = bone == _hips ? HipsAt(p) : at[parent] + Vector3.Transform(bones[bone].Joint - bones[parent].Joint, world[parent]);
        }

        Put(_hips, HipsTurn(p));
        Put(_spine, Turn(p[Pull.SpinePitch], p[Pull.SpineYaw], p[Pull.SpineRoll]));
        Put(_chest, Turn(p[Pull.ChestPitch], p[Pull.ChestYaw], p[Pull.ChestRoll]));
        var look = Turn(p[Pull.HeadPitch], p[Pull.HeadYaw], p[Pull.HeadRoll]);
        var neck = Turn(p[Pull.NeckPitch], p[Pull.NeckYaw], p[Pull.NeckRoll]);
        float steady = p[Pull.Steady];
        Put(_neck, Quaternion.Slerp(world[_chest] * neck, look * neck, steady * (_open ? 0.92f : 0.5f)), true);
        Put(_head, Quaternion.Slerp(world[_neck] * look, look, steady), true);
        Put(_jaw, Turn(p[Pull.Jaw]));

        for (int side = 0; side < 2; side++)
        {
            float s = side == 0 ? 1 : -1;
            string mark = Marks[side];
            Put(_bones["Shoulder" + mark], Turn(0, -p[Pull.Forward, side] * s, p[Pull.Shrug, side] * s));
            var arm = _arms[side];
            var carry = Quaternion.Slerp(world[_chest], Quaternion.Identity, p[Pull.Hang, side]);
            var upper = carry * Turn(-p[Pull.Swing, side], -p[Pull.Sweep, side] * s, p[Pull.Spread, side] * s) * Turn(0, p[Pull.Twist, side] * s);
            var lower = upper * Turn(-p[Pull.Elbow, side]);
            var hand = lower * Turn(-p[Pull.Wrist, side]);
            at[arm.Root] = at[bones[arm.Root].Parent] + Vector3.Transform(bones[arm.Root].Joint - bones[bones[arm.Root].Parent].Joint, world[bones[arm.Root].Parent]);
            float hold = p[Pull.Hold, side];
            if (hold > 0.001f)
            {
                var palm = Palm(p, side);
                var (a, b) = arm.Reach.Solve(at[arm.Root], Wrist(p, side), Turn(0, p[Pull.HipsYaw] - (_open ? 0.75f * s : 0)));
                (upper, lower, hand) = (Quaternion.Slerp(upper, a, hold), Quaternion.Slerp(lower, b, hold), Quaternion.Slerp(hand, palm, hold));
            }
            float touch = p[Pull.Touch, side];
            if (touch > 0.001f)
            {
                var place = at[_chest] + Vector3.Transform(new Vector3(p[Pull.HandX, side] * s, p[Pull.HandY, side], p[Pull.HandZ, side]) - bones[_chest].Joint, world[_chest]);
                // Fingers point to the other side and a little up, the back of the hand looks away from the body.
                var palm = world[_chest] * Turn(-MathF.PI / 2) * Across(arm.ToTip, new(-0.92f * s, 0.05f, 0.30f));
                var (a, b) = arm.Reach.Solve(at[arm.Root], place - Vector3.Transform(arm.ToTip, palm), world[_chest] * Turn(0, -0.9f * s));
                (upper, lower, hand) = (Quaternion.Slerp(upper, a, touch), Quaternion.Slerp(lower, b, touch), Quaternion.Slerp(hand, palm, touch));
            }
            if (p[Pull.Raise, side] > 0)
            {
                // Lifts the whole arm around the shoulder by a height at the hand.
                var way = Vector3.Transform(bones[arm.Middle].Joint - bones[arm.Root].Joint, upper) + Vector3.Transform(bones[arm.End].Joint - bones[arm.Middle].Joint, lower);
                var flat = Geo.Unit(way with { Y = 0 });
                var up = Quaternion.CreateFromAxisAngle(Vector3.Cross(flat, Vector3.UnitY), MathF.Min(1.6f, p[Pull.Raise, side] / MathF.Max(0.3f, way.Length())));
                (upper, lower, hand) = (up * upper, up * lower, up * hand);
            }
            Put(arm.Root, upper, true);
            Put(arm.Middle, lower, true);
            Put(arm.End, hand, true);
            float curl = p[Pull.Curl, side];
            foreach (string finger in _fingers)
            {
                float c = finger == "Thumb" ? curl * 0.45f : curl;
                Put(_bones[finger + "A" + mark], Turn(0, 0, -c * 0.8f * s));
                Put(_bones[finger + "B" + mark], Turn(0, 0, -c * s));
            }

            var leg = _legs[side];
            at[leg.Root] = at[_hips] + Vector3.Transform(bones[leg.Root].Joint - bones[_hips].Joint, world[_hips]);
            var foot = FootTurn(p, side);
            var (thigh, shin) = leg.Reach.Solve(at[leg.Root], BallAt(p, side) - Vector3.Transform(leg.ToTip, foot), HipsTurn(p) * Turn(0, p[Pull.KneeOut, side] * s));
            Put(leg.Root, thigh, true);
            Put(leg.Middle, shin, true);
            Put(leg.End, foot, true);
            Put(leg.Tip, FootTurn(p, side, Pull.ToePitch), true);
        }
        return new(new(p[Pull.HipsX], p[Pull.HipsY], p[Pull.HipsZ]), local);
    }
}

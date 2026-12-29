using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>Sculpts one brute from its measures: joints here, muscles in .Clay, the cage in .Cage, skin and teeth in .Dress.</summary>
internal sealed partial class BruteMaker
{
    private const int Fingers = 3, Toes = 3;

    /// <summary>A finger or toe: root, middle joint and tip, and the direction its nail looks.</summary>
    private readonly record struct Digit(Vector3 Root, Vector3 Joint, Vector3 Tip, Vector3 Top, float Radius);

    /// <summary>Everything on one side. S is 1 on the left (+X) and -1 on the right.</summary>
    private sealed class Half
    {
        public float S;
        public string Mark = "L";
        public Vector3 Shoulder, Elbow, Wrist, Palm, Hip, Knee, Ankle, Sole, Ball;
        public Digit[] Fingers = [], Toes = [];
        public Digit Thumb;
        /// <summary>Forward and outward, seen from a limb that points along <paramref name="way"/>.</summary>
        public (Vector3 Front, Vector3 Out) Frame(Vector3 way)
        {
            var front = Geo.Across(Vector3.UnitZ, way);
            return (front, Vector3.Cross(way, front) * -S);
        }
    }

    private readonly Recipe _recipe;
    private readonly BruteShape _m;
    private readonly Half[] _halves;
    private readonly Vector3 _head;
    private readonly Quaternion _tilt;
    private readonly Clay _clay = new() { Floor = 0 };
    private readonly Skeleton _bones = new();
    private readonly uint _seed;

    public BruteMaker(Recipe recipe, BruteShape measures)
    {
        (_recipe, _m) = (recipe, measures);
        _seed = (uint)Rng.For(recipe.Seed, "skin").Next();
        _head = At(_m.Head);
        _tilt = Quaternion.CreateFromAxisAngle(Vector3.UnitX, _m.HeadTilt);
        _halves = [MakeHalf(1), MakeHalf(-1)];
    }

    /// <summary>A point in the middle plane from its height and depth.</summary>
    private static Vector3 At(Vector2 heightAndDepth, float x = 0) => new(x, heightAndDepth.X, heightAndDepth.Y);
    /// <summary>A point of the head: 1 is half the height of the skull, the middle of the skull is 0, Z looks forward.</summary>
    private Vector3 H(float x, float y, float z) => _head + Vector3.Transform(new Vector3(x, y, z) * _m.HeadSize, _tilt);

    private Half MakeHalf(float s)
    {
        var m = _m;
        var h = new Half { S = s, Mark = s > 0 ? "L" : "R", Shoulder = At(m.Shoulders, s * m.ShoulderOut) };
        Vector3 Way(float side, float front) => new(s * MathF.Sin(side) * MathF.Cos(front), -MathF.Cos(side) * MathF.Cos(front), MathF.Sin(front));
        Vector3 upper = Way(m.ArmOut, m.ArmForward - m.ElbowBend * 0.4f), fore = Way(m.ArmOut * 0.15f, m.ArmForward + m.ElbowBend * 0.75f), hand = Geo.Unit(Vector3.Lerp(fore, new(0, -1, 0), 0.45f));
        h.Elbow = h.Shoulder + upper * m.Upper;
        h.Wrist = h.Elbow + fore * m.Fore;
        h.Palm = h.Wrist + hand * m.Hand;
        var (front, outward) = h.Frame(hand);
        h.Fingers = [.. Enumerable.Range(0, Fingers).Select(i =>
        {
            float across = 1 - i;
            var root = h.Palm + front * (across * m.PalmR * 0.64f) - hand * (MathF.Abs(across - 0.2f) * 0.03f);
            // Hanging hands are half closed.
            Vector3 first = Geo.Unit(hand + front * (across * 0.10f) - outward * 0.22f), second = Geo.Unit(hand * 0.8f - outward * 0.75f + front * across * 0.03f);
            float length = m.Finger * (i == 1 ? 1.06f : i == 2 ? 0.9f : 1);
            var joint = root + first * length * 0.52f;
            return new Digit(root, joint, joint + second * length * 0.48f, Geo.Across(outward, second), m.FingerR * (i == 2 ? 0.92f : 1));
        })];
        {
            var root = h.Wrist + hand * m.Hand * 0.42f + front * m.PalmR * 0.72f - outward * m.PalmR * 0.12f;
            Vector3 first = Geo.Unit(front * 0.85f + hand * 0.75f - outward * 0.35f), second = Geo.Unit(front * 0.25f + hand - outward * 0.4f);
            var joint = root + first * m.Finger * 0.42f;
            h.Thumb = new(root, joint, joint + second * m.Finger * 0.42f, Geo.Across(outward + front, second), m.FingerR * 1.12f);
        }
        if (m.Gaunt)
        {
            // The little finger grows out of the edge of the hand, as the thumb does on the other side.
            var root = h.Wrist + hand * m.Hand * 0.80f - front * m.PalmR * 1.18f;
            Vector3 first = Geo.Unit(hand - front * 0.26f - outward * 0.24f), second = Geo.Unit(hand * 0.8f - outward * 0.75f - front * 0.08f);
            var joint = root + first * m.Finger * 0.40f;
            h.Fingers = [.. h.Fingers, new(root, joint, joint + second * m.Finger * 0.36f, Geo.Across(outward, second), m.FingerR * 0.86f)];
        }
        h.Hip = At(m.Hips with { X = m.Hips.X - 0.05f }, s * m.HipOut);
        h.Knee = At(m.Knee, s * m.KneeOut);
        h.Ankle = At(m.Ankle, s * m.FootOut);
        // Where the leg ends and the foot begins: the ankle, or just behind the ball for a foot on its toes.
        h.Sole = m.OnToes ? new(h.Ankle.X + s * 0.005f, 0.115f, m.Ball - 0.12f) : h.Ankle;
        h.Ball = new(h.Ankle.X + s * 0.02f, 0.06f, m.Ball);
        h.Toes = [.. Enumerable.Range(0, Toes).Select(i =>
        {
            float across = i - 1, r = m.FootR * 0.36f * (i == 0 ? 1.12f : 1), length = m.Toes * (i == 2 ? 0.85f : 1);
            var root = h.Ball + new Vector3(s * across * m.FootR * 0.66f, r * 0.55f - 0.05f, -MathF.Max(0, across) * 0.03f);
            var way = Geo.Unit(new Vector3(s * (across * 0.24f + 0.08f), 0, 1));
            var joint = root + way * length * 0.5f + Vector3.UnitY * r * 0.35f;
            return new Digit(root, joint, joint + way * length * 0.5f - Vector3.UnitY * r * 0.55f, Vector3.UnitY, r);
        })];
        if (m.Gaunt) h.Toes = HumanToes(h);
        return h;
    }

    public Sculpture Make()
    {
        MakeBones();
        if (_m.Gaunt) SculptGauntTrunk(); else SculptTrunk();
        foreach (var h in _halves) { SculptArm(h); SculptLeg(h); }
        if (_m.Gaunt) SculptGauntHead(); else SculptHead();
        var zones = Zones();
        var parts = new List<Part> { Skin() };
        parts.AddRange(Hard());
        return new()
        {
            Skeleton = _bones, Parts = parts, Zones = zones, Distances = [14, 32, 70, 400],
            Scale = _recipe[Body.Height] / Stands,
            Landmarks = Landmarks(),
        };
    }

    /// <summary>How tall the sculpture stands, so that the height slider can be in metres.</summary>
    private float Stands => _m.Gaunt ? _head.Y + _m.HeadSize * 0.92f : MathF.Max(_head.Y + _m.HeadSize, _m.Shoulders.X + 0.36f + 0.2f * _m.Hump);

    private void MakeBones()
    {
        var m = _m;
        _bones.Add("Root", null, default, new(0, 0.1f, 0));
        _bones.Add("Hips", "Root", At(m.Hips), At(Vector2.Lerp(m.Hips, m.Waist, 0.6f)));
        _bones.Add("Spine", "Hips", At(Vector2.Lerp(m.Hips, m.Waist, 0.6f)), At(m.Ribs));
        _bones.Add("Chest", "Spine", At(m.Ribs), At(m.Shoulders));
        _bones.Add("Neck", "Chest", At(Vector2.Lerp(m.Shoulders, m.Neck, 0.6f)), H(0, -0.1f, -0.5f));
        _bones.Add("Head", "Neck", H(0, -0.1f, -0.5f), H(0, 0.3f, 0.7f));
        _bones.Add("Jaw", "Head", H(0, -0.32f, -0.05f), H(0, -0.8f, 0.9f + m.Snout * 0.5f));
        if (m.Hair > 0) HairBones();
        foreach (var h in _halves)
        {
            string s = h.Mark;
            _bones.Add("Shoulder" + s, "Chest", Vector3.Lerp(At(m.Shoulders), h.Shoulder, 0.25f), h.Shoulder);
            _bones.Add("UpperArm" + s, "Shoulder" + s, h.Shoulder, h.Elbow);
            _bones.Add("LowerArm" + s, "UpperArm" + s, h.Elbow, h.Wrist);
            _bones.Add("Hand" + s, "LowerArm" + s, h.Wrist, h.Palm);
            for (int i = 0; i < h.Fingers.Length; i++) Two($"Finger{i + 1}", h.Fingers[i]);
            Two("Thumb", h.Thumb);
            _bones.Add("UpperLeg" + s, "Hips", h.Hip, h.Knee);
            _bones.Add("LowerLeg" + s, "UpperLeg" + s, h.Knee, h.Ankle);
            _bones.Add("Foot" + s, "LowerLeg" + s, h.Ankle, h.Ball);
            _bones.Add("Toes" + s, "Foot" + s, h.Ball, h.Toes[1].Tip);
            void Two(string name, Digit d) { _bones.Add(name + "A" + s, "Hand" + s, d.Root, d.Joint); _bones.Add(name + "B" + s, name + "A" + s, d.Joint, d.Tip); }
        }
    }

    private Dictionary<string, string[]> Zones()
    {
        int fingers = _halves[0].Fingers.Length;
        var zones = new Dictionary<string, string[]>
        {
            ["trunk"] = ["Hips", "Spine", "Chest", "ShoulderL", "ShoulderR"], ["neck"] = ["Chest", "Neck", "Head"], ["collar"] = ["Chest", "ShoulderL", "ShoulderR", "Neck"], ["throat"] = ["Neck", "Head"], ["head"] = ["Head"], ["jaw"] = ["Jaw"],
        };
        foreach (string s in new[] { "L", "R" })
        {
            zones["arm" + s] = ["Shoulder" + s, "UpperArm" + s, "LowerArm" + s, "Hand" + s];
            zones["hand" + s] = ["Hand" + s];
            for (int i = 1; i <= fingers; i++) zones[$"finger{i}{s}"] = [$"Finger{i}A{s}", $"Finger{i}B{s}"];
            zones["thumb" + s] = ["ThumbA" + s, "ThumbB" + s];
            zones["leg" + s] = ["UpperLeg" + s, "LowerLeg" + s, "Foot" + s];
            zones["foot" + s] = ["Foot" + s];
            zones["toes" + s] = ["Toes" + s];
        }
        for (int i = 1; i <= Locks && _m.Hair > 0; i++) zones[$"hair{i}"] = ["Head", $"Hair{i}A", $"Hair{i}B"];
        // Hard pieces hang on one bone each.
        foreach (string b in new[] { "Head", "Jaw" }) zones["bone:" + b] = [b];
        foreach (string s in new[] { "L", "R" })
        {
            for (int i = 1; i <= fingers; i++) zones[$"bone:Finger{i}B{s}"] = [$"Finger{i}B{s}"];
            zones["bone:ThumbB" + s] = ["ThumbB" + s];
            zones["bone:Toes" + s] = ["Toes" + s];
        }
        return zones;
    }

    private Dictionary<string, Vector3> Landmarks()
    {
        var marks = new Dictionary<string, Vector3> { ["eye L"] = EyeAt(1), ["eye R"] = EyeAt(-1), ["nose"] = H(0, 0, 1 + _m.Snout * 0.9f), ["navel"] = BellyFront(-0.05f), ["chest"] = At(_m.Shoulders) + new Vector3(0, -0.2f, _m.RibSize.Y), ["back"] = At(_m.Ribs) - Vector3.UnitZ * _m.RibSize.Y };
        foreach (var h in _halves) { marks["elbow " + h.Mark] = h.Elbow - Vector3.UnitZ * _m.ElbowR; marks["knee " + h.Mark] = h.Knee + Vector3.UnitZ * _m.KneeR; marks["back of hand " + h.Mark] = Vector3.Lerp(h.Wrist, h.Palm, 0.6f) + Vector3.UnitX * h.S * 0.1f; }
        return marks;
    }
}

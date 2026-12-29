using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>Lets hair hang and lag behind: every lock is a pendulum of two pieces that the head drags along. Works on finished frames.</summary>
internal sealed class HairSwing
{
    private const float Pull = 9.8f, Drag = 5f, Floor = 0.10f, Fastest = 11f, Widest = 2.1f, Lifts = 0.55f;
    private const int Steps = 6;

    private readonly Skeleton _bones;
    private readonly int _hips, _head;
    private readonly List<(int A, int B, float Upper, float Lower)> _locks = [];
    /// <summary>Balls that keep hair out of the skull and the neck: a bone, a place counted from its joint, a radius.</summary>
    private readonly List<(int Bone, Vector3 Place, float Radius)> _balls = [];

    public HairSwing(Skeleton bones, int hips)
    {
        (_bones, _hips, _head) = (bones, hips, bones["Head"]);
        var all = bones.Bones;
        for (int i = 1; all.Any(b => b.Name == $"Hair{i}A"); i++)
        {
            int a = bones[$"Hair{i}A"], b = bones[$"Hair{i}B"];
            _locks.Add((a, b, (all[b].Joint - all[a].Joint).Length(), (all[b].End - all[b].Joint).Length()));
        }
        // The locks leave the skull at its sides, so it lies between those places.
        var aside = _locks.Select(l => all[l.B].Joint).MaxBy(p => p.X);
        float wide = aside.X;
        _balls.Add((_head, new Vector3(0, aside.Y + wide * 0.32f, aside.Z + wide * 0.50f) - all[_head].Joint, wide * 0.84f));
        int neck = bones["Neck"], chest = bones["Chest"];
        _balls.Add((neck, Vector3.Zero, wide * 0.55f));
        _balls.Add((chest, (all[neck].Joint - all[chest].Joint) * 0.45f, wide * 1.35f));
    }

    /// <param name="travel">How fast the game carries the monster, which hair feels as wind.</param>
    public void Swing(Frame[] frames, bool loop, Vector3 travel)
    {
        int n = frames.Length;
        var posed = frames.Select(f => new Posed(_bones, f, _hips)).ToArray();
        float h = 1f / 30 / Steps;
        foreach (var (a, b, upperLong, lowerLong) in _locks)
        {
            Vector3 p = posed[0].Joints[b], q = p - Vector3.UnitY * lowerLong, vp = default, vq = default, wayP = Geo.Unit(p - posed[0].Joints[a]), wayQ = -Vector3.UnitY;
            int parent = _bones.Bones[a].Parent;
            Vector3 rest = Geo.Unit(_bones.Bones[b].Joint - _bones.Bones[a].Joint), restQ = Geo.Unit(_bones.Bones[b].End - _bones.Bones[b].Joint);
            // A loop goes round until it has forgotten how it began; anything else begins at rest.
            int rounds = loop ? 4 : 2;
            for (int round = 0; round < rounds; round++)
                for (int i = 0; i < n; i++)
                {
                    bool settle = !loop && round == 0;
                    int now = settle ? 0 : i, before = settle ? 0 : loop ? (i + n - 1) % n : Math.Max(0, i - 1);
                    for (int k = 1; k <= Steps; k++)
                    {
                        float u = k / (float)Steps;
                        Vector3 root = Vector3.Lerp(posed[before].Joints[a], posed[now].Joints[a], u), oldP = p, oldQ = q;
                        vp += (-Vector3.UnitY * Pull - (vp + travel) * Drag) * h;
                        vq += (-Vector3.UnitY * Pull - (vq + travel) * Drag) * h;
                        p = root + Geo.Unit(p + vp * h - root) * upperLong;
                        q = p + Geo.Unit(q + vq * h - p) * lowerLong;
                        foreach (var (bone, place, radius) in _balls)
                        {
                            var middle = Vector3.Lerp(At(posed[before], bone, place), At(posed[now], bone, place), u);
                            p = Out(p, middle, radius); q = Out(q, middle, radius);
                        }
                        p.Y = MathF.Max(p.Y, Floor); q.Y = MathF.Max(q.Y, Floor);
                        // Thin hair, but not a whip: it turns no faster and no farther back than looks well.
                        var turned = Quaternion.Slerp(posed[before].Turns[parent], posed[now].Turns[parent], u);
                        wayP = Toward(Vector3.Transform(rest, turned), Toward(wayP, Geo.Unit(p - root), Fastest * h), Lifts);
                        p = root + wayP * upperLong;
                        wayQ = Toward(Vector3.Transform(restQ, turned), Toward(wayQ, Geo.Unit(q - p), Fastest * 1.4f * h), Widest);
                        // Whatever the limits say, not through the ground.
                        if (p.Y + wayQ.Y * lowerLong < Floor) wayQ = Geo.Unit(wayQ with { Y = Math.Clamp((Floor - p.Y) / lowerLong, -1, 0.9f) });
                        q = p + wayQ * lowerLong;
                        (vp, vq) = ((p - oldP) / h, (q - oldQ) / h);
                    }
                    if (round < rounds - 1) continue;
                    var turn = posed[i].Turns[parent];
                    var local = Between(rest, Geo.Unit(Vector3.Transform(p - posed[i].Joints[a], Quaternion.Conjugate(turn))));
                    frames[i].Turns[a] = local;
                    var upper = Quaternion.Normalize(turn * local);
                    frames[i].Turns[b] = Between(restQ, Geo.Unit(Vector3.Transform(q - p, Quaternion.Conjugate(upper))));
                }
        }

        static Vector3 At(Posed pose, int bone, Vector3 place) => pose.Joints[bone] + Vector3.Transform(place, pose.Turns[bone]);
        static Vector3 Out(Vector3 p, Vector3 middle, float radius) => Vector3.Distance(p, middle) < radius ? middle + Geo.Unit(p - middle) * radius : p;
    }

    /// <summary>From one direction toward another, but not by more than an angle.</summary>
    private static Vector3 Toward(Vector3 from, Vector3 to, float most)
    {
        float angle = MathF.Acos(Math.Clamp(Vector3.Dot(from, to), -1, 1));
        return angle <= most ? to : Geo.Unit(Vector3.Transform(from, Quaternion.CreateFromAxisAngle(Geo.Unit(Vector3.Cross(from, to) + new Vector3(1e-6f, 0, 0)), most)));
    }

    private static Quaternion Between(Vector3 from, Vector3 to)
    {
        float along = Vector3.Dot(from, to);
        return along < -0.9999f ? Quaternion.CreateFromAxisAngle(Vector3.UnitX, MathF.PI) : Quaternion.Normalize(new(Vector3.Cross(from, to), 1 + along));
    }
}

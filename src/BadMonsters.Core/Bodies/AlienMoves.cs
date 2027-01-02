using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// How aliens move. This file: what all of them share. Each has a file of its own, because a thing on three legs, one on two big
/// arms and one that flies have little in common. Times are for the designed height; twice as tall is slower by the square root of two.
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>One way of going about on legs. Lengths in metres of the sculpture.</summary>
    /// <param name="Cycle">Seconds from one step of a leg to its next.</param>
    /// <param name="Stand">The part of it that a foot stands.</param>
    /// <param name="Step">How far the body travels over a standing foot.</param>
    /// <param name="Lands">When each leg lands, as part of the cycle, in the order of the legs. NaN for one that does not walk.</param>
    /// <param name="Body">What the body does meanwhile.</param>
    private sealed record Gait(float Cycle, float Stand, float Step, float Lift, float[] Lands, Action<float, Stance> Body)
    {
        public float Heading { get; init; }
        /// <summary>How far a foot tips while it is in the air.</summary>
        public float Tip { get; init; } = 0.35f;
    }

    private readonly AlienRig _rig;
    private readonly string _take;
    /// <summary>Partly made of steel, with a saw that turns.</summary>
    private readonly bool _machine;
    /// <summary>With a jaw in one piece.</summary>
    private readonly bool _whole;
    /// <summary>With a long tail of many bones that swings by itself.</summary>
    private readonly bool _trailing;
    private readonly float _scale, _slow;
    /// <summary>Short legs take shorter steps.</summary>
    private float _stride = 1;
    /// <summary>A body on longer legs has farther to go to lie down.</summary>
    private readonly float _higher = 1;
    /// <summary>How much thicker than sculpted its limbs are, from 0 to 1.</summary>
    private readonly float _stout;
    private readonly Stance _ready;

    public AlienMoves(Recipe recipe, Sculpture body, Level skin)
    {
        (_take, _scale) = (Bug.Kind(recipe.Take), body.Scale);
        _whole = recipe.Take.EndsWith(Beast.War);
        _machine = recipe.Take.EndsWith(Beast.Machine);
        _trailing = recipe.Take.EndsWith(Iron.Longtail);
        if (_take == "veloran") _stout = MathF.Max(0, recipe["bulk"]);
        _slow = MathF.Sqrt(recipe[Core.Body.Height] / recipe.Design.Height);
        string[] Row(string name, int count, string side = "") => [.. Enumerable.Range(1, count).Select(i => $"{name}{i}{side}")];
        string[] sides = ["L", "R"];
        _rig = _take switch
        {
            "gaper" => new(body, skin, "Hips", [.. sides.Select(s => ("arm" + s, new[] { "UpperArm" + s, "LowerArm" + s, "Hand" + s })), .. sides.Select(s => ("leg" + s, new[] { "UpperLeg" + s, "LowerLeg" + s, "Foot" + s }))],
                [new("tail", Row("Tail", 2), 2.0f, 0.4f)], [("Mouth", ["JawL", "JawR"])]),
            "lasher" => new(body, skin, "Hips", [.. sides.Select(s => ("arm" + s, new[] { "UpperArm" + s, "LowerArm" + s, "Hand" + s })), .. sides.Select(s => ("leg" + s, new[] { "UpperLeg" + s, "LowerLeg" + s, "Foot" + s }))],
                [new("tail", Row("Tail", 8), 4.5f, 0.6f, 24, Calm: 1.25f)], [("Mouth", ["MandibleL", "MandibleR"]), ("Fork", Row("Prong", 3)), .. sides.Select(s => ("Claws" + s, (string[])["Finger1A" + s, "Finger2A" + s, "Finger3A" + s, "ThumbA" + s]))]),
            "mauler" => new(body, skin, "Hips", [.. sides.Select(s => ("arm" + s, new[] { "UpperArm" + s, "LowerArm" + s, "Hand" + s })), .. sides.Select(s => ("leg" + s, new[] { "UpperLeg" + s, "LowerLeg" + s, "Foot" + s }))],
                [recipe.Take.EndsWith(Beast.War) ? new("vestige", Row("Loose", 3), 1.8f, 0.4f, 9, 0.35f, 0.7f, Hangs: true) : _machine ? new("vestige", Row("Loose", 3), 2.0f, 0.5f, 13, 0.9f, 0.7f) : new("vestige", Row("Vestige", 3), 2.4f, 0.5f)], [("Split", ["JawL", "JawR"])]),
            "brinemaw" => new(body, skin, "Hips", [.. sides.Select(s => ("arm" + s, new[] { "UpperArm" + s, "LowerArm" + s, "Hand" + s })), .. sides.Select(s => ("leg" + s, new[] { "UpperLeg" + s, "LowerLeg" + s, "Foot" + s }))],
                [new("tail", Row("Tail", 6), 2.6f, 0.3f, 14, 0.8f, 1.1f), .. sides.SelectMany(s => new[] { 4, 3, 3, 2 }.Select((n, i) => new AlienRig.Chain($"feeler{i + 1}{s}", Row($"Feeler{i + 1}{s}_", n), 1.6f + 0.5f * i, 0.7f, 15, 0.9f, 0.6f)))], []),
            "ironback" => new(body, skin, "Hips", [.. sides.Select(s => ("arm" + s, new[] { "UpperArm" + s, "LowerArm" + s, "Hand" + s })), .. sides.Select(s => ("leg" + s, new[] { "UpperLeg" + s, "LowerLeg" + s, "Foot" + s }))],
                _trailing ? [new("Tail", Row("Tail", AlienMaker.TailBones), 3.0f, 0.35f, 8, 0.7f, 1.15f)] : [], [("Slabs", [.. Enumerable.Range(1, AlienMaker.Rings).SelectMany(i => new[] { "", "L", "R" }.Select(s => $"Plate{i}{s}"))])]),
            "shade" => new(body, skin, "Hips", [.. sides.Select(s => ("arm" + s, new[] { "UpperArm" + s, "LowerArm" + s, "Hand" + s })), .. sides.Select(s => ("leg" + s, new[] { "UpperLeg" + s, "LowerLeg" + s, "Foot" + s }))],
                [new("Tail", Row("Tail", AlienMaker.ShadeTail), 3.0f, 0.45f, 16, 0.70f, 1.1f)], []) { ChinUp = true },
            "veloran" => new(body, skin, "Hips", [.. sides.Select(s => ("arm" + s, new[] { "UpperArm" + s, "LowerArm" + s, "Hand" + s })), .. sides.Select(s => ("leg" + s, new[] { "UpperLeg" + s, "LowerLeg" + s, "Foot" + s }))],
                [new("Tail", Row("Tail", AlienMaker.VeloranTail), 2.2f, 0.35f, 9, 0.7f, 0.8f), .. sides.SelectMany(s => new[] { 1, 2 }.Select(i => new AlienRig.Chain($"feeler{i}{s}", Row($"Feeler{i}{s}_", 3), 1.7f + 0.15f * i, 0.55f, 11, 0.6f, 0.55f, Hangs: true)))], []) { ChinUp = true, ChinFirst = true },
            "vardik" => new(body, skin, "Hips", [.. sides.Select(s => ("arm" + s, new[] { "UpperArm" + s, "LowerArm" + s, "Hand" + s })), .. sides.Select(s => ("leg" + s, new[] { "UpperLeg" + s, "LowerLeg" + s, "Foot" + s }))],
                [new("Tail", Row("Tail", AlienMaker.VardikTail), 3.0f, 0.35f, 12, 0.75f, 1.05f)], [("Quills", [.. Row("Quill", AlienMaker.Mane + AlienMaker.Ridge), .. sides.SelectMany(s => Row("Quill", AlienMaker.Mane, s))])]) { ChinUp = true },
            "hollow" => new(body, skin, "Hips", [.. sides.Select(s => ("arm" + s, new[] { "UpperArm" + s, "LowerArm" + s, "Hand" + s })), .. sides.Select(s => ("leg" + s, new[] { "UpperLeg" + s, "LowerLeg" + s, "Foot" + s }))],
                [.. Enumerable.Range(1, AlienMaker.Rags).Select(i => new AlienRig.Chain("rag" + i, [$"Rag{i}_1", $"Rag{i}_2"], 1.7f, 0.5f, 11, 0.5f, 0.6f, Hangs: true))], [.. sides.Select(s => ("Claws" + s, (string[])["Finger1A" + s, "Finger2A" + s, "Finger3A" + s, "Finger4A" + s, "ThumbA" + s]))]),
            "siren" => new(body, skin, "Hips", [.. sides.Select(s => ("arm" + s, new[] { "UpperArm" + s, "LowerArm" + s, "Hand" + s })), .. sides.Select(s => ("leg" + s, new[] { "UpperLeg" + s, "LowerLeg" + s, "Foot" + s }))],
                [
                    new("cap", ["Cap"], 4.2f, 0.25f, 12, 0.7f, 0.45f), .. sides.Select(s => new AlienRig.Chain("cape" + s, Row("Cape", 2, s), 2.0f, 0.6f, 12, 0.6f, 0.7f)), .. new[] { "F", "B", "L", "R" }.Select(s => new AlienRig.Chain("skirt" + s, Row("Skirt" + s, 2), 2.2f, 0.5f, 13, 0.7f, 0.75f)),
                    .. Enumerable.Range(1, AlienMaker.Threads).Select(i => new AlienRig.Chain("thread" + i, Row($"Thread{i}_", 2), 1.8f, 0.5f, 12, 0.5f, 0.6f, Hangs: true)),
                ], [.. sides.Select(s => ("Claws" + s, (string[])["Finger1A" + s, "Finger2A" + s, "Finger3A" + s, "Finger4A" + s, "ThumbA" + s]))]),
            "skitter" => new(body, skin, "Body", [.. Six.Select(l => ("leg" + l, new[] { "Upper" + l, "Lower" + l, "Foot" + l }))],
                [new("stalk", Row("Stalk", 4), 6.0f, 0.4f, 20, 0.95f, 1.1f)], [("Shears", ["ShearL", "ShearR"])]),
            "slinger" => new(body, skin, "Body", [.. Six.Select(l => ("leg" + l, new[] { "Upper" + l, "Lower" + l, "Foot" + l }))],
                [new("tail", Row("Tail", 6), 4.4f, 0.4f, 20, 0.95f, 1.15f)], [("Shears", ["ShearL", "ShearR"]), ("Cup", Row("Petal", 5)), .. Six.Select(l => ("Hooks" + l, new[] { "Hooks" + l }))], ["Glob"]),
            "scorcher" => new(body, skin, "Body", [.. Six.Select(l => ("leg" + l, new[] { "Upper" + l, "Lower" + l, "Foot" + l }))], [], [("Shears", ["ShearL", "ShearR"])], ["Belly"]),
            "brute" => new(body, skin, "Body", [.. Six.Select(l => ("leg" + l, new[] { "Upper" + l, "Lower" + l, "Foot" + l }))],
                [.. new[] { "", "L", "R" }.Select(s => new AlienRig.Chain("lantern" + s, ["Lamp" + s], 3.6f, 0.2f, 14, 0.9f, 0.35f))], [("Shears", ["ShearL", "ShearR"])]),
            "moth" => new(body, skin, "Body", [],
                [.. sides.SelectMany(s => new AlienRig.Chain[] { new("fore" + s, Row("ForeWing", 2, s), 9f, 0.10f, 30, 0.80f, 1), new("hind" + s, Row("HindWing", 2, s), 9f, 0.10f, 30, 0.80f, 1), new("feeler" + s, ["Feeler" + s], 7f, 0.4f, 20, 0.9f, 0.5f) }),
                    .. sides.SelectMany(s => new[] { "F", "M", "B" }.Select(r => new AlienRig.Chain("leg" + r + s, ["Upper" + r + s, "Lower" + r + s], 3.6f, 0.35f, 20, 0.9f, 0.45f))), new("lamp", Row("Lamp", 3), 5.0f, 0.2f, 20, 0.85f, 0.8f)], []),
            "mite" => new(body, skin, "Body", [.. Six.Select(l => ("leg" + l, new[] { "Upper" + l, "Lower" + l, "Foot" + l }))], [], [("Shears", ["ShearL", "ShearR"])], ["Abdomen"]),
            "burrower" => new(body, skin, "Body", [.. Six.Select(l => ("leg" + l, new[] { "Upper" + l, "Lower" + l, "Foot" + l }))],
                [new("back", Row("Back", 4), 4.2f, 0.3f, 14, 0.95f, 1.1f)], [("Drill", Row("Drill", BugMaker.Drills))]),
            "weaver" => new(body, skin, "Body", [.. Six.Select(l => ("leg" + l, new[] { "Upper" + l, "Lower" + l, "Foot" + l }))],
                [new("sack", ["Sack"], 2.6f, 0.2f, 12, 0.8f, 0.6f)], [.. sides.Select(s => ("Needles" + s, Row("Finger", 3, s)))]),
            "mirrorback" => new(body, skin, "Body", [.. Six.Select(l => ("leg" + l, new[] { "Upper" + l, "Lower" + l, "Foot" + l }))], [], [("Shears", ["ShearL", "ShearR"])]),
            "choir" => new(body, skin, "Body", [.. Six.Select(l => ("leg" + l, new[] { "Upper" + l, "Lower" + l, "Foot" + l }))],
                [new("stalk", Row("Stalk", 4), 3.6f, 0.2f, 14, 0.55f, 0.85f)], [("Horns", Row("Horn", BugMaker.Horns)), ("Shears", ["ShearL", "ShearR"])], ["Lamp"]),
            "broodmother" => new(body, skin, "Body", [.. Six.Select(l => ("leg" + l, new[] { "Upper" + l, "Lower" + l, "Foot" + l }))],
                [new("belly", Row("Belly", 4), 1.6f, 0.3f, 8, 0.6f, 1.2f, Low: true), .. new[] { "", "L", "R" }.Select(s => new AlienRig.Chain("lantern" + s, ["Lamp" + s], 3.0f, 0.2f, 14, 0.9f, 0.35f))], [("Shears", ["ShearL", "ShearR"])], [.. Row("Belly", 4)]),
            "leechray" => new(body, skin, "Body", [],
                [.. sides.Select(s => new AlienRig.Chain("wing" + s, Row("Wing", 3, s), 6f, 0.10f, 20, 0.6f, 1)), .. sides.SelectMany(s => new[] { "F", "M", "B" }.Select(r => new AlienRig.Chain("leg" + r + s, ["Upper" + r + s, "Lower" + r + s], 3.4f, 0.3f, 16, 0.8f, 0.5f))), new("tail", Row("Tail", 4), 2.2f, 0.5f, 14, 0.8f, 0.5f)], [("Shears", ["ShearL", "ShearR"])]),
            "wirewasp" => new(body, skin, "Body", [.. Six.Select(l => ("leg" + l, new[] { "Upper" + l, "Lower" + l, "Foot" + l }))],
                [new("back", Row("Back", 5), 8.0f, 0.12f, 20, 0.95f, 1.05f), .. sides.Select(s => new AlienRig.Chain("feeler" + s, Row("Feeler", 3, s), 6f, 0.3f, 22, 0.9f, 0.6f))], [("Shears", ["ShearL", "ShearR"])]),
            "nest" => new(body, skin, "Body", [], [], [], ["Body", .. Row("Mouth", BugMaker.Gates.Length), .. Row("Light", BugMaker.Towers.Length)]),
            "cocoon" => new(body, skin, "Body", [], [], [], ["Body", .. Row("Pod", 3), "Tip", "KneeL", "KneeR", "ElbowL", "ElbowR", "Palm", "Face", .. Row("Sac", 5)]),
            "drifter" => new(body, skin, "Body", [],
                [.. sides.SelectMany(s => new AlienRig.Chain[] { new("fin" + s, Row("Fin", 3, s), 3.2f, 0.8f), new("arm" + s, Row("Arm", 4, s), 3.0f, 0.5f), new("near" + s, Row("Feeler1", 5, s), 0.95f, 1.3f), new("far" + s, Row("Feeler2", 5, s), 0.80f, 1.3f) })],
                [.. sides.Select(s => ("Claws" + s, Row("Claw", 3, s)))]),
            "dreamer" => new(body, skin, "Hips", [.. sides.Select(s => ("leg" + s, new[] { "UpperLeg" + s, "LowerLeg" + s, "Foot" + s }))],
                [.. Enumerable.Range(1, 8).Select(i => new AlienRig.Chain("beard" + i, Row($"Beard{i}_", 4), i > 5 ? 1.5f : 1.8f, 0.8f, 13)), .. sides.Select(s => new AlienRig.Chain("wing" + s, Row("Wing", 3, s), 2.4f, 0.7f, 20, 0.35f))], []),
            "brood" => new(body, skin, "Body", [.. Corners.Select(c => ("limb" + c.Name, new[] { "UpperLimb" + c.Name, "LowerLimb" + c.Name, "Pad" + c.Name }))],
                [.. Arms.Select(a => new AlienRig.Chain(a.Name, Row($"A{a.Name[1..]}_", 5), 1.6f, 1.0f, 11))], []),
            "thicket" => new(body, skin, "Body", [.. Corners.Select(c => ("leg" + c.Name, new[] { "UpperLeg" + c.Name, "LowerLeg" + c.Name, "Foot" + c.Name }))],
                [.. Branches.Select(a => new AlienRig.Chain(a.Name, Row($"B{a.Name[1..]}_", 5), 1.6f, 1.0f, 13))], []),
            _ => new(body, skin, "Body", [.. new[] { "L", "R", "B" }.Select(s => ("leg" + s, new[] { "UpperLeg" + s, "LowerLeg" + s, "Foot" + s }))],
                [.. sides.Select(s => new AlienRig.Chain("feeler" + s, Row("Feeler", 4, s), 2.2f, 0.5f))], [("Mouth", ["HookA", "HookB", "HookC"])]),
        };
        _ready = _rig.Rest;
        // How much longer the legs are than sculpted, and how much higher they carry the body.
        float longer = body.Modelled is null || _rig.Legs.Count == 0 ? 1 : _rig.Reach(_rig.Legs[^1]) / Modelled(body.Modelled, _rig, _rig.Legs[^1]);
        if (body.Modelled is { } before && _rig.Legs.Count > 0) _higher = body.Skeleton.Bones[_rig.Mover].Joint.Y / MathF.Max(0.01f, before.Skeleton.Bones[_rig.Mover].Joint.Y);
        if (_take is "dreamer" or "brood" or "thicket") _stride = MathF.Min(1, _rig.Reach(_rig.Legs[0]) / longer / (_take switch { "dreamer" => 1.14f, "brood" => 1.72f, _ => 1.23f }));
        if (_take == "lasher")
        {
            (_ready["armL.Free"], _ready["armR.Free"]) = (1, 1);
            _stride = MathF.Min(1, _rig.Reach("legL") / longer / LasherLeg);
        }
        if (_take == "mauler") _stride = MathF.Min(1, _rig.Reach("legL") / longer / MaulerLeg);
        if (_take == "ironback") (_stride, _room) = (MathF.Min(1, _rig.Reach("legL") / longer / IronbackLeg), ChinRoom(body, skin));
        if (_take == "shade") _stride = MathF.Min(1, _rig.Reach("legL") / longer / ShadeLeg);
        if (_take == "veloran") _stride = MathF.Min(1, _rig.Reach("legL") / longer / VeloranLeg);
        if (_take == "vardik") _stride = MathF.Min(1, _rig.Reach("legL") / longer / VardikLeg);
        if (_take == "hollow")
        {
            _stride = MathF.Min(1, _rig.Reach("legL") / longer / HollowLeg);
            Crouch(body, skin);
        }
        if (_take == "siren")
        {
            _stride = MathF.Min(1, _rig.Reach("legL") / longer / SirenLeg);
            _ready.Add("arm*.Free", 1);
        }
        if (_take == "skitter") _stride = MathF.Min(1, _rig.Reach("legML") / longer / 1.345f);
        if (_take == "slinger") _stride = MathF.Min(1, _rig.Reach("legML") / longer / SlingerLeg);
        if (_take == "scorcher") _stride = MathF.Min(1, _rig.Reach("legML") / longer / ScorcherLeg);
        if (_take == "brute") _stride = MathF.Min(1, _rig.Reach("legML") / longer / BruteBugLeg);
        if (KinLeg.TryGetValue(_take, out float kin)) _stride = MathF.Min(1, _rig.Reach("legML") / longer / kin);
        _stride *= longer;
        // Modelled with its mouth wide open, which is not how it goes about.
        if (_take == "brinemaw")
        {
            (_ready["Jaw.p"], _stride) = (-0.30f, _stride * MathF.Min(1, _rig.Reach("legL") / longer / BrinemawLeg));
            uint belly = (uint)body.Skeleton["Spine"];
            _higher = skin.Vertices.Where(v => v.Bone0 == belly).Min(v => v.Position.Y) / _scale / BrinemawBelly;
        }
        if (_take == "veloran") (_ready["Jaw.p"], _ready["Tail1.p"], _ready["Tail2.p"], _ready["Tail3.p"]) = (-0.03f, -0.10f, -0.16f, -0.12f);
        if (_take == "gaper") _ready["Y"] = -0.10f;
        if (_take == "dreamer") _ready["Y"] = -0.04f;
    }

    private static float Modelled(Sculpture body, AlienRig rig, string leg)
    {
        var bones = body.Skeleton.Bones;
        int foot = rig.Foot(leg), lower = bones[foot].Parent, upper = bones[lower].Parent;
        return Vector3.Distance(bones[upper].Joint, bones[lower].Joint) + Vector3.Distance(bones[lower].Joint, bones[foot].Joint);
    }

    public Moves All() => new(_take switch { "gaper" => GaperMoves(), "lasher" => LasherMoves(), "mauler" => _machine ? MachineMoves() : MaulerMoves(), "ironback" => IronbackMoves(), "shade" => ShadeMoves(), "hollow" => HollowMoves(), "siren" => SirenMoves(), "vardik" => VardikMoves(), "veloran" => VeloranMoves(), "skitter" => SkitterMoves(), "slinger" => SlingerMoves(), "scorcher" => ScorcherMoves(), "brute" => BruteBugMoves(), "moth" => MothMoves(), "mite" => MiteMoves(), "burrower" => BurrowerMoves(), "weaver" => WeaverMoves(), "mirrorback" => MirrorbackMoves(), "choir" => ChoirMoves(), "leechray" => LeechRayMoves(), "broodmother" => BroodmotherMoves(), "wirewasp" => WirewaspMoves(), "brinemaw" => BrinemawMoves(), "drifter" => DrifterMoves(), "nest" => NestMoves(), "cocoon" => CocoonMoves(), "dreamer" => DreamerMoves(), "brood" => BroodMoves(), "thicket" => ThicketMoves(), _ => TripodMoves() });

    // ---------------------------------------------------------------- from stances to clips

    private Clip Make(string name, bool loop, float seconds, Vector3 travel, float? contact, Func<float, Stance> at, Func<float, Stance, IEnumerable<int>> planted, bool grounded, Vector3 wind = default, bool digs = false)
    {
        int count = Math.Max(2, (int)MathF.Round(seconds * _slow * 30) + (loop ? 0 : 1));
        float Time(int i) => i / (float)(loop ? count : count - 1);
        var stances = Enumerable.Range(0, count).Select(i => at(Time(i))).ToArray();
        bool swims = _take == "brinemaw" && Waterborne.Contains(name), shore = _take == "brinemaw" && name is "Launch" or "Ashore" or "Ambush";
        if (_higher != 1 && !swims && !shore && _take is not ("lasher" or "mauler" or "ironback" or "shade" or "hollow" or "siren" or "vardik" or "veloran") && !(_take == "slinger" && _stride < 1)) foreach (var s in stances) if (s["Y"] < 0) s["Y"] *= _higher;
        if (_take == "lasher") foreach (var s in stances) FitLasher(s);
        if (_take == "mauler") foreach (var s in stances) FitMauler(s);
        if (_take == "ironback") foreach (var s in stances) FitIronback(s);
        if (_take == "hollow") foreach (var s in stances) FitHollow(s);
        if (_take == "veloran") foreach (var s in stances) FitVeloran(s);
        if (_take == "vardik") foreach (var s in stances) FitVardik(s);
        if (_take == "siren") foreach (var s in stances) FitSiren(s);
        if (_take == "shade") foreach (var s in stances) FitShade(s);
        if (_take == "brinemaw" && !swims) foreach (var s in stances) FitBrinemaw(s);
        if (_machine) for (int i = 0; i < count; i++) stances[i]["Saw.p"] += Spin(name, Time(i), seconds);
        if (_take == "slinger" && _stride < 1) foreach (var s in stances) FitSlinger(s);
        // A belly that hangs so low, or a shovel, would go through the ground with short legs.
        bool lying = grounded;
        if (_take == "brinemaw" && !swims || _take is "scorcher" or "brute" or "burrower" or "mirrorback" or "broodmother" or "ironback" or "hollow" or "vardik" or "veloran" or "siren" && name is not "Fall") grounded = true;
        int[][] down = [.. stances.Select((s, i) => planted(Time(i), s).ToArray())];
        var frames = _rig.Solve(stances, loop, grounded, travel + wind, seconds / (loop ? count : count - 1), lying, digs || swims).Select(f => f with { Shift = f.Shift * _scale }).ToArray();
        return new(name, loop, seconds * _slow, travel.Length() * _scale / _slow, contact * _slow, _rig.Mover, frames, down) { Heading = travel == default ? 0 : MathF.Round(MathF.Atan2(travel.X, travel.Z) * 180 / MathF.PI) is var way && way <= -180 ? 180 : way, Digs = digs, Swims = swims };
    }

    /// <summary>A wave that is highest at 0, in turns.</summary>
    private static float Wave(float turns) => MathF.Cos(turns * MathF.Tau);
    private static float Part(float v) => v - MathF.Floor(v);
    /// <summary>There between two times, softly in and out.</summary>
    private static float Within(float t, float from, float to, float soft = 0.2f) => Geo.Smooth(from, from + soft, t) * (1 - Geo.Smooth(to - soft, to, t));

    /// <summary>Feet that stand still in a movement on the spot: all that are on the ground and not carried.</summary>
    private IEnumerable<int> Standing(Stance s) => _rig.Legs.Where(l => s[l + ".Y"] < _ready[l + ".Y"] + 0.001f && s[l + ".Free"] < 0.001f).Select(_rig.Foot);

    /// <summary>A loop on the spot.</summary>
    private Clip Stay(string name, float seconds, Action<float, Stance> body, bool grounded = false) =>
        Make(name, true, seconds, default, null, t => { var s = _ready.Copy(); body(t, s); return s; }, (_, s) => Standing(s), grounded);

    /// <summary>Travels without feet.</summary>
    private Clip Glide(string name, float seconds, float speed, float heading, Action<float, Stance> body)
    {
        float a = heading * MathF.PI / 180;
        return Make(name, true, seconds, new Vector3(MathF.Sin(a), 0, MathF.Cos(a)) * speed, null, t => { var s = _ready.Copy(); body(t, s); return s; }, (_, _) => [], false);
    }

    private Clip Go(string name, Gait g)
    {
        g = g with { Step = g.Step * _stride, Lift = g.Lift * _stride };
        float a = g.Heading * MathF.PI / 180, speed = g.Step / (g.Stand * g.Cycle);
        var way = new Vector3(MathF.Sin(a), 0, MathF.Cos(a));
        return Make(name, true, g.Cycle, way * speed, null, t =>
        {
            var s = _ready.Copy();
            g.Body(t, s);
            for (int i = 0; i < _rig.Legs.Count; i++)
            {
                if (float.IsNaN(g.Lands[i])) continue;
                string leg = _rig.Legs[i];
                var (along, u) = BruteMoves.Path(Part(t - g.Lands[i]), g.Stand, g.Step);
                s[leg + ".X"] += way.X * along; s[leg + ".Z"] += way.Z * along;
                if (u <= 0) continue;
                s[leg + ".Y"] += MathF.Pow(MathF.Sin(MathF.Pow(u, 0.85f) * MathF.PI), 1.3f) * g.Lift;
                float tip = MathF.Sin(MathF.Min(1, u * 1.3f) * MathF.PI) * g.Tip;
                s[leg + ".p"] += tip * way.Z; s[leg + ".r"] -= tip * way.X;
            }
            return s;
        }, (t, _) => _rig.Legs.Where((_, i) => Part(t - g.Lands[i]) < g.Stand).Select(_rig.Foot), false);
    }

    /// <summary>Turns on the spot in steps, over feet that stand.</summary>
    /// <param name="side">1 to its left, -1 to its right.</param>
    private Clip Turning(string name, float side, float cycle, float stand, float angle, float lift, float[] lands, Action<float, Stance> body)
    {
        var clip = Make(name, true, cycle, default, null, t =>
        {
            var s = _ready.Copy();
            body(t, s);
            for (int i = 0; i < _rig.Legs.Count; i++)
            {
                if (float.IsNaN(lands[i])) continue;
                string leg = _rig.Legs[i];
                var (turned, u) = BruteMoves.Path(Part(t - lands[i]), stand, angle);
                turned *= side;
                var at = _rig.FootAt(leg) + new Vector3(_ready[leg + ".X"], 0, _ready[leg + ".Z"]);
                s[leg + ".X"] += at.X * MathF.Cos(turned) + at.Z * MathF.Sin(turned) - at.X;
                s[leg + ".Z"] += at.Z * MathF.Cos(turned) - at.X * MathF.Sin(turned) - at.Z;
                s[leg + ".y"] += turned;
                if (u > 0) s[leg + ".Y"] += MathF.Pow(MathF.Sin(u * MathF.PI), 1.3f) * lift;
            }
            return s;
        }, (t, _) => _rig.Legs.Where((_, i) => Part(t - lands[i]) < stand).Select(_rig.Foot), false);
        return clip with { Turn = side * angle / (stand * clip.Duration) * 180 / MathF.PI };
    }

    /// <summary>A movement that happens once, as keys counted from the pose it waits in.</summary>
    /// <param name="pace">Seconds for one second of the score.</param>
    /// <param name="unit">Metres for one metre of the score.</param>
    private sealed class Score(AlienMoves moves, float pace = 1, float unit = 1)
    {
        private readonly Keys _keys = new(moves._ready.Values);
        /// <summary>At a time, some pulls reach a value. A star means both sides.</summary>
        public Score At(float time, params (string Pull, float Value)[] pulls)
        {
            foreach (var (name, value) in pulls) foreach (var (n, v) in Stance.Sides(name, value))
                _keys.Set(moves._rig.Channel(n), time * pace, moves._ready[n] + v * (unit != 1 && IsLength(n) ? unit : 1));
            return this;
        }
        /// <summary>A foot steps to a place: up in the middle, down at the end.</summary>
        public Score Step(string leg, float from, float to, float x, float z, float lift, float fromX = 0, float fromZ = 0)
        {
            _x.TryAdd(leg, fromX);
            _z.TryAdd(leg, fromZ);
            At(from, (leg + ".Y", 0), (leg + ".X", _x.GetValueOrDefault(leg)), (leg + ".Z", _z.GetValueOrDefault(leg)));
            At((from + to) / 2, (leg + ".Y", lift));
            (_x[leg], _z[leg]) = (x, z);
            return At(to, (leg + ".Y", 0), (leg + ".X", x), (leg + ".Z", z));
        }
        private static bool IsLength(string pull) => pull is "X" or "Y" or "Z" || pull.EndsWith(".X") || pull.EndsWith(".Y") || pull.EndsWith(".Z");
        private readonly Dictionary<string, float> _x = [], _z = [];
        /// <summary>Everything that has moved is back.</summary>
        public Score Home(float time) { _keys.Home(time * pace); return this; }
        public float[] Values(float time) => _keys.At(time);
    }

    /// <param name="extra">Changes the stance afterwards, for what trembles or swings on top of the keys. Times in seconds.</param>
    private Clip Once(string name, float seconds, float? contact, Score score, Action<float, Stance>? extra = null, bool grounded = true, bool digs = false) =>
        Make(name, false, seconds, default, contact, t => { var s = _ready.Copy(); score.Values(t * seconds).CopyTo(s.Values, 0); extra?.Invoke(t * seconds, s); return s; }, (_, s) => Standing(s), grounded, digs: digs);
}

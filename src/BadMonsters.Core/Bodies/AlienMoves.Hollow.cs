using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// Waits on all fours and goes on them; everything here is counted from that crouch. It stands up for two reasons: to be seen, and
/// to come down on somebody. It holds still for longer than anything alive would, and then it is quick.
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>What the poses below are made for: length of a leg.</summary>
    private const float HollowLeg = 0.953f, HollowArm = 1.027f;
    /// <summary>How much shorter its steps are because of its arms.</summary>
    private float _arms = 1;

    /// <summary>The pose it waits in, counted from the one it is modelled in, which is upright.</summary>
    private static readonly (string, float)[] Crouched =
    [
        ("Y", -0.60f), ("Z", -0.06f), ("Pitch", 0.76f), ("Spine.p", 0.08f), ("Chest.p", 0.02f), ("Neck.p", -0.36f), ("Head.p", -0.34f), ("Jaw.p", -0.15f),
        ("arm*.Z", 0.74f), ("arm*.X", 0.06f), ("arm*.p", -0.82f), ("leg*.X", 0.11f), ("leg*.y", 0.32f),
    ];

    /// <summary>Goes down on its hands. How high they stand is measured, because fingers come in many lengths.</summary>
    private void Crouch(Sculpture body, Level skin)
    {
        foreach (var (pull, value) in Crouched) _ready.Add(pull, value);
        // Short arms would drag the chest down to where the hands are, and the knees into the ground with it.
        float missing = MathF.Max(0, HollowArm - _rig.Reach("armL"));
        foreach (string arm in (string[])["armL", "armR"]) _ready[arm + ".Z"] -= 1.2f * missing;
        _arms = MathF.Min(1, (1 - 1.7f * missing / HollowArm) / _stride);
        _stride *= _arms;
        foreach (string arm in (string[])["armL", "armR"])
        {
            int hand = _rig.Foot(arm);
            var turn = BruteRig.Turn(_ready[arm + ".p"], _ready[arm + ".y"], _ready[arm + ".r"]);
            bool IsHand(int b) { for (; b >= 0; b = body.Skeleton.Bones[b].Parent) if (b == hand) return true; return false; }
            float low = skin.Vertices.Where(v => IsHand((int)v.Bone0)).Min(v => Vector3.Transform(v.Position / _scale - _rig.FootAt(arm), turn).Y);
            _ready[arm + ".Y"] = 0.004f - low - _rig.FootAt(arm).Y;
        }
    }

    /// <summary>Lets a low body stay above the ground on other legs.</summary>
    private void FitHollow(Stance s) { if (s["Y"] < 0) s["Y"] *= _stride / _arms * (_stride / _arms); }

    /// <summary>A pose counted from the upright one instead of the crouch.</summary>
    private (string, float)[] Up(params (string Pull, float Value)[] pulls) => [.. pulls.Select(p => (p.Pull, p.Value - _ready[p.Pull.Replace('*', 'L')]))];
    /// <summary>On two legs, hands hanging at its knees.</summary>
    private (string, float)[] Tall => Up(("Y", -0.03f), ("Z", 0), ("Pitch", 0.06f), ("Spine.p", 0.06f), ("Chest.p", 0.08f), ("Neck.p", 0.02f), ("Head.p", -0.06f), ("arm*.Free", 1), ("arm*.X", 0.05f), ("arm*.Y", 0.02f), ("arm*.Z", 0.04f), ("arm*.p", 0));
    private static void Put(Stance s, (string, float)[] pose) { foreach (var (n, v) in pose) s.Add(n, v); }

    private (string, Func<Clip>)[] HollowMoves() =>
    [
        ("Idle", () => Stay("Idle", 4.0f, Lurk)),
        // Cocks its head, slowly. Then at once to the other side.
        ("Idle2", () => Stay("Idle2", 6.0f, (t, s) =>
        {
            Lurk(Part(t * 2), s);
            float slow = Within(t, 0.06f, 0.52f, 0.20f), quick = Within(t, 0.50f, 0.92f, 0.035f);
            s["Head.r"] += 0.42f * slow - 0.48f * quick; s["Neck.y"] += 0.16f * slow - 0.20f * quick; s["Head.y"] += 0.12f * slow - 0.16f * quick; s["Neck.r"] += 0.12f * slow - 0.14f * quick; s["Jaw.p"] -= 0.12f * slow - 0.10f * quick;
            s["ClawsR.Open"] += 0.14f * MathF.Max(0, Wave(t * 12)) * slow;
        })),
        // Comes up halfway on its legs, hands hanging, smells the air, and sinks back.
        ("Idle3", () => Once("Idle3", 5.0f, null, new Score(this)
            .At(0.3f, ("Y", -0.04f)).At(0.5f, ("arm*.Free", 0)).At(1.3f, Up(("Y", -0.30f), ("Z", -0.05f), ("Pitch", 0.48f), ("Spine.p", 0.10f), ("Neck.p", -0.30f), ("Head.p", -0.34f), ("arm*.Free", 1), ("arm*.X", 0), ("arm*.Y", 0.10f), ("arm*.Z", 0.10f), ("arm*.p", 0.15f)))
            .At(1.9f, ("Neck.y", 0.45f), ("Head.y", 0.30f), ("Chest.y", 0.10f)).At(2.5f, ("Neck.y", 0.45f), ("Head.y", 0.30f)).At(2.75f, ("Neck.y", -0.40f), ("Head.y", -0.32f), ("Chest.y", -0.10f)).At(3.3f, [("Neck.y", -0.40f), ("Head.y", -0.32f), .. Up(("Y", -0.31f), ("Pitch", 0.48f))]).Home(4.8f))),
        ("Walk", () => Go("Walk", Prowl(1.20f, 0.66f, 0.66f, 0.15f))),
        // Scuttles, in diagonal pairs, with its chest near the ground.
        ("Run", () => Go("Run", new(0.50f, 0.42f, 0.88f, 0.20f, [0, 0.5f, 0.53f, 0.03f], (t, s) =>
        {
            Creep(t, s, 0.8f); Gather(s, 0.20f); s["Y"] += 0.13f + 0.03f * Wave(2 * t - 0.70f); s["Pitch"] += 0.16f; s["Neck.p"] -= 0.08f; s["Spine.y"] += 0.09f * Wave(t - 0.1f); s["Jaw.p"] += 0.12f; s["Head.p"] -= 0.05f;
        }) { Tip = 0.6f })),
        ("Sprint", () => Go("Sprint", Hunt([0.50f, 0.61f, 0, 0.09f]))),
        ("Sprint2", () => Go("Sprint2", Hunt(Staggered))),
        // Throws itself from its hands to its feet and off them again.
        ("SprintLeap", () => Leaping("SprintLeap", new(0.74f, 0.15f, 0.66f, 0.30f, -0.16f, 0.06f, 0.13f, 0.16f), (b, s) =>
        {
            s["Y"] += 0.14f - 0.05f * b.Press; s["Pitch"] += 0.16f * b.Nose - 0.04f * b.Press + 0.06f; s["Spine.p"] += 0.24f * b.Press - 0.16f * b.Stretch; s["Chest.p"] += 0.12f * b.Press - 0.12f * b.Stretch;
            s["Neck.p"] -= 0.12f * b.Nose + 0.16f * b.Press - 0.10f * b.Stretch; s["Head.p"] -= 0.05f * b.Nose; s["Jaw.p"] += 0.10f + 0.26f * b.Stretch; s["Chest.r"] += 0.06f * b.Lean; s["Roll"] += 0.03f * Wave(b.Time - 0.28f);
            s["ClawsL.Open"] += 0.25f * b.Stretch; s["ClawsR.Open"] += 0.25f * b.Stretch;
        })),
        ("Sneak", () => Go("Sneak", Prowl(2.2f, 0.74f, 0.54f, 0.17f) with { Body = (t, s) => { Creep(t, s, 0.8f); Gather(s, 0.10f); Advance(s, 0.16f); s["Y"] -= 0.01f; s["Pitch"] += 0.10f; s["Neck.p"] -= 0.02f; s["Head.p"] -= 0.06f; s["Jaw.p"] -= 0.20f; } })),
        ("WalkBack", () => Go("WalkBack", Prowl(1.25f, 0.68f, 0.50f, 0.14f) with { Heading = 180, Lands = [0, 0.5f, 0.25f, 0.75f] })),
        ("WalkLeft", () => Go("WalkLeft", Prowl(1.05f, 0.64f, 0.36f, 0.14f) with { Heading = 90 })),
        ("WalkRight", () => Go("WalkRight", Prowl(1.05f, 0.64f, 0.36f, 0.14f) with { Heading = -90, Lands = [0.75f, 0.25f, 0.5f, 0] })),
        ("TurnLeft", () => Turning("TurnLeft", 1, 0.95f, 0.60f, 0.46f, 0.14f, [0, 0.5f, 0.5f, 0], (t, s) => { Creep(t, s, 0.5f); s["Neck.y"] += 0.30f; s["Head.y"] += 0.16f; s["Chest.y"] += 0.10f; })),
        ("TurnRight", () => Turning("TurnRight", -1, 0.95f, 0.60f, 0.46f, 0.14f, [0.5f, 0, 0, 0.5f], (t, s) => { Creep(t + 0.5f, s, 0.5f); s["Neck.y"] -= 0.30f; s["Head.y"] -= 0.16f; s["Chest.y"] -= 0.10f; })),
        // On two legs.
        ("StandUp", () => Once("StandUp", 1.9f, null, new Score(this).At(0.25f, ("Y", -0.04f), ("Neck.p", 0.12f)).At(0.45f, ("arm*.Free", 0), ("arm*.p", 0)).At(1.10f, [.. Up(("Y", -0.14f), ("Pitch", 0.30f), ("Spine.p", 0.20f), ("Chest.p", 0.20f), ("Neck.p", 0.20f), ("arm*.Free", 1))]).At(1.9f, Tall))),
        ("Standing", () => Stay("Standing", 4.4f, (t, s) => { Put(s, Tall); Sway(t, s); })),
        ("WalkTall", () => Go("WalkTall", new(1.25f, 0.62f, 0.66f, 0.13f, [No, No, 0, 0.5f], (t, s) =>
        {
            Put(s, Tall); Put(s, Up(("leg*.X", 0.02f), ("leg*.y", 0.12f)));
            float left = Wave(t - 0.30f), ahead = Wave(t);
            s["Y"] += -0.045f + 0.020f * Wave(2 * t - 0.60f); s["X"] += 0.035f * left; s["Roll"] -= 0.05f * left; s["Yaw"] -= 0.10f * ahead; s["Pitch"] += 0.07f; s["Chest.y"] += 0.17f * ahead; s["Chest.r"] += 0.06f * left; s["Neck.y"] -= 0.06f * ahead; s["Neck.r"] -= 0.05f * left; s["Head.p"] += 0.03f * Wave(2 * t + 0.1f);
            s["armL.Z"] -= 0.15f * ahead; s["armR.Z"] += 0.15f * ahead; s["armL.p"] += 0.16f * Wave(t - 0.1f); s["armR.p"] -= 0.16f * Wave(t - 0.1f); s["Jaw.p"] += 0.03f * Wave(2 * t);
        }) { Tip = 0.5f })),
        ("GetDown", () => Once("GetDown", 1.2f, null, new Score(this).At(0, Tall).At(0.55f, Up(("Y", -0.38f), ("Pitch", 0.72f), ("Neck.p", -0.35f), ("arm*.Free", 1), ("arm*.Z", 0.10f), ("arm*.Y", 0.15f), ("arm*.p", -0.6f))).At(0.85f, ("Y", -0.05f), ("arm*.Free", 0), ("arm*.X", 0), ("arm*.Y", 0), ("arm*.Z", 0), ("arm*.p", 0)).Home(1.2f))),
        ("Notice", () => Once("Notice", 1.5f, null, new Score(this)
            .At(0.10f, ("Neck.p", -0.22f), ("Head.p", 0.16f), ("Y", 0.02f), ("Jaw.p", -0.14f)).At(0.62f, ("Neck.p", -0.24f), ("Head.p", 0.18f), ("Head.r", 0), ("Jaw.p", -0.16f)).At(0.70f, ("Head.r", 0.50f), ("Neck.r", 0.12f))
            .At(1.08f, ("Head.r", 0.50f), ("Neck.r", 0.12f), ("Y", -0.03f)).Home(1.5f))),
        // Gets up, taller than one thought, and lets its jaw fall.
        ("Roar", () => Once("Roar", 3.2f, 0.80f, new Score(this)
            .At(0.20f, ("Y", -0.04f), ("Neck.p", 0.15f), ("arm*.Free", 0)).At(0.80f, [.. Up(("Y", -0.02f), ("Z", 0), ("Pitch", -0.06f), ("Spine.p", -0.06f), ("Chest.p", -0.14f), ("Neck.p", -0.10f), ("Head.p", -0.20f), ("Jaw.p", 0.38f), ("arm*.Free", 1), ("arm*.X", 0.42f), ("arm*.Y", 0.26f), ("arm*.Z", 0.04f), ("arm*.p", -0.35f), ("arm*.r", 0.35f)), ("Claws*.Open", 0.35f)])
            .At(2.30f, [.. Up(("Y", -0.04f), ("Pitch", 0.06f), ("Spine.p", 0), ("Chest.p", 0), ("Neck.p", 0.02f), ("Head.p", -0.16f), ("Jaw.p", 0.34f), ("arm*.X", 0.40f), ("arm*.Y", 0.24f), ("arm*.Z", 0.10f)), ("Claws*.Open", 0.30f)]).At(2.85f, ("Y", -0.04f), ("arm*.Free", 0), ("arm*.X", 0), ("arm*.Y", 0), ("arm*.Z", 0), ("arm*.p", 0), ("arm*.r", 0), ("Claws*.Open", 0)).Home(3.2f),
            (t, s) => { float on = Within(t, 0.78f, 2.35f, 0.15f); s["Head.r"] += MathF.Sin(t * 41) * 0.07f * on; s["Neck.y"] += MathF.Sin(t * 5.2f) * 0.14f * on; s["Jaw.p"] += MathF.Sin(t * 47) * 0.05f * on; })),
        // Chest down, one hand forward, and nothing but the head moves.
        ("Threaten", () => Stay("Threaten", 2.4f, (t, s) =>
        {
            float shake = MathF.Sin(t * MathF.Tau * 30), rock = Wave(t);
            s["Y"] -= 0.02f; s["Pitch"] += 0.08f; s["X"] += 0.05f * rock; s["Chest.r"] += 0.07f * rock; s["Neck.y"] -= 0.06f * rock; s["Neck.p"] += 0.02f; s["Head.p"] -= 0.04f; s["Head.r"] += 0.22f * Wave(t - 0.12f) + 0.012f * shake; s["Jaw.p"] += 0.34f + 0.05f * Wave(t * 3) + 0.012f * shake;
        })),
        // Rakes from the right, and again from the left.
        ("Attack", () => Once("Attack", 1.35f, 0.36f, new Score(this)
            .At(0.20f, ("Chest.y", -0.26f), ("Z", -0.06f), ("Pitch", -0.16f), ("Y", 0.04f), ("Neck.y", 0.20f), ("Jaw.p", 0.30f), ("armR.X", -0.20f), ("armR.Y", 0.72f), ("armR.Z", -0.22f), ("armR.p", 0.1f), ("ClawsR.Open", 0.30f))
            .At(0.36f, ("Chest.y", 0.10f), ("Z", 0.14f), ("Pitch", -0.10f), ("Neck.y", 0), ("Jaw.p", 0.42f), ("armR.X", 0.10f), ("armR.Y", 0.58f), ("armR.Z", 0.36f), ("armR.p", 0.1f)).At(0.48f, ("Chest.y", 0.28f), ("armR.X", 0.42f), ("armR.Y", 0.22f), ("armR.Z", 0.20f), ("armR.p", 0.6f), ("ClawsR.Open", 0))
            .At(0.60f, ("armR.X", 0.10f), ("armR.Y", 0), ("armR.Z", 0.06f), ("armR.p", 0), ("armL.X", 0), ("armL.Y", 0), ("armL.Z", 0), ("armL.p", 0), ("Chest.y", 0.24f))
            .At(0.72f, ("Chest.y", 0.16f), ("Pitch", -0.16f), ("armL.X", 0.20f), ("armL.Y", 0.72f), ("armL.Z", -0.16f), ("armL.p", 0.1f), ("ClawsL.Open", 0.30f), ("Neck.y", -0.15f)).At(0.85f, ("Chest.y", -0.12f), ("Pitch", -0.10f), ("Z", 0.16f), ("armL.X", -0.10f), ("armL.Y", 0.56f), ("armL.Z", 0.38f), ("Neck.y", 0), ("Jaw.p", 0.42f))
            .At(0.96f, ("Chest.y", -0.28f), ("armL.X", -0.40f), ("armL.Y", 0.20f), ("armL.Z", 0.18f), ("armL.p", 0.6f), ("ClawsL.Open", 0)).At(1.14f, ("armL.X", 0), ("armL.Y", 0), ("armL.Z", 0), ("armL.p", 0), ("armR.X", 0.10f), ("armR.Z", 0.06f), ("Y", -0.02f)).At(1.15f, ("armR.Y", 0)).At(1.24f, ("armR.Y", 0.07f)).Home(1.35f))),
        // From standing still to teeth in less than half a second.
        ("Attack2", () => Once("Attack2", 1.25f, 0.40f, new Score(this)
            .At(0.24f, ("Z", -0.20f), ("Y", -0.03f), ("Pitch", -0.06f), ("Spine.p", 0.12f), ("Neck.p", -0.18f), ("Head.p", 0.12f), ("Jaw.p", 0.10f)).At(0.35f, ("Jaw.p", 0.55f)).At(0.40f, ("Z", 0.34f * _arms), ("Y", 0.08f), ("Pitch", 0.06f), ("Spine.p", -0.10f), ("Chest.p", -0.06f), ("Neck.p", 0.26f), ("Head.p", -0.34f), ("Jaw.p", 0.50f)).At(0.47f, ("Jaw.p", -0.30f), ("Head.p", -0.16f))
            .At(0.84f, ("Z", 0.18f), ("Y", 0), ("Neck.p", 0.12f), ("Jaw.p", -0.28f)).Home(1.25f),
            (t, s) => { float on = Within(t, 0.47f, 0.88f, 0.08f); s["Neck.y"] += MathF.Sin((t - 0.47f) * 29) * 0.20f * on; s["Head.r"] += MathF.Sin((t - 0.50f) * 29) * 0.36f * on; })),
        // Stands up over somebody and comes down with both hands.
        ("Attack3", () => Once("Attack3", 1.9f, 0.87f, new Score(this)
            .At(0.16f, ("Y", -0.04f), ("arm*.Free", 0)).At(0.62f, [.. Up(("Y", -0.02f), ("Z", -0.06f), ("Pitch", -0.14f), ("Spine.p", -0.10f), ("Chest.p", -0.16f), ("Neck.p", 0.12f), ("Head.p", 0.02f), ("Jaw.p", 0.30f), ("arm*.Free", 1), ("arm*.X", 0.10f), ("arm*.Y", 1.28f), ("arm*.Z", 0.30f), ("arm*.p", -2.3f)), ("Claws*.Open", 0.30f)])
            .At(0.72f, Up(("Pitch", -0.08f), ("arm*.Y", 1.24f), ("arm*.Z", 0.44f))).At(0.87f, [("Y", -0.02f), ("Z", 0.08f), ("Pitch", 0.02f), ("Spine.p", 0.10f), ("Neck.p", -0.05f), ("Head.p", 0), ("Jaw.p", 0.25f), ("arm*.Free", 0), ("arm*.X", -0.05f), ("arm*.Y", 0), ("arm*.Z", 0.10f), ("arm*.p", 0)])
            .At(0.97f, ("Y", -0.06f), ("Claws*.Open", 0)).At(1.30f, ("arm*.X", -0.05f), ("arm*.Z", 0.10f), ("arm*.Y", 0), ("Y", -0.02f)).At(1.42f, ("armL.Z", 0.05f), ("armL.Y", 0.09f), ("armL.X", -0.02f)).At(1.54f, ("armL.Z", 0), ("armL.Y", 0), ("armL.X", 0), ("armR.Z", 0.10f), ("armR.X", 0.05f), ("armR.Y", 0)).At(1.66f, ("armR.Z", 0.05f), ("armR.X", 0.02f), ("armR.Y", 0.09f)).Home(1.9f))),
        // Springs, hands first. The game carries it over the distance.
        ("Pounce", () => Once("Pounce", 1.6f, 0.72f, new Score(this)
            .At(0.34f, [("Y", -0.05f), ("Z", -0.20f), ("Spine.p", 0.12f), ("Neck.p", -0.06f), ("Jaw.p", 0.05f), .. Four4(0, 0)]).At(0.47f, [("Y", 0.20f), ("Z", 0.20f), ("Pitch", -0.20f), ("Spine.p", -0.16f), ("Jaw.p", 0.30f), .. Four4(0, 0), ("arm*.Z", 0), ("leg*.Z", 0), ("leg*.p", 0), ("arm*.p", 0)])
            .At(0.61f, [("Y", 0.50f), ("Z", 0.20f), ("Pitch", -0.16f), ("Spine.p", -0.14f), ("Neck.p", 0.10f), ("Head.p", -0.06f), ("Jaw.p", 0.50f), ("leg*.Free", 1), ("leg*.Y", 0.05f), ("leg*.Z", -0.28f), ("leg*.p", 0.7f), .. Up(("arm*.Free", 1), ("arm*.X", 0.06f), ("arm*.Y", 0.72f), ("arm*.Z", 0.60f), ("arm*.p", -1.8f)), ("Claws*.Open", 0.40f)])
            .At(0.76f, [("Y", 0.10f), ("Z", 0.12f), ("Pitch", 0), ("Spine.p", 0.06f), ("Jaw.p", 0.20f), ("arm*.Free", 0), ("arm*.X", 0), ("arm*.Y", 0), ("arm*.Z", 0.18f), ("arm*.p", 0), ("leg*.Free", 0.4f), ("leg*.Y", 0.12f), ("leg*.Z", -0.06f), ("leg*.p", 0.2f)])
            .At(0.90f, [("Y", -0.05f), ("Z", 0.10f), ("Neck.p", 0), ("Claws*.Open", 0), .. Four4(0, 0), ("leg*.Z", 0), ("leg*.p", 0)]).At(1.08f, ("arm*.Z", 0.18f), ("arm*.Y", 0)).At(1.19f, ("armL.Z", 0.09f), ("armL.Y", 0.10f), ("armR.Z", 0.18f), ("armR.Y", 0)).At(1.30f, ("armL.Z", 0), ("armL.Y", 0), ("armR.Z", 0.09f), ("armR.Y", 0.10f)).At(1.42f, ("armR.Z", 0), ("armR.Y", 0)).Home(1.6f))),
        // One of you is missing. It goes backward and has somebody's leg in its right hand.
        ("Drag", () => Go("Drag", new(1.25f, 0.68f, 0.36f, 0.13f, [0, No, 0.30f, 0.80f], (t, s) =>
        {
            float jerk = MathF.Max(0, Wave(2 * t - 0.2f));
            Creep(t, s, 0.5f); s["Y"] += 0.04f; s["Pitch"] -= 0.16f; s["Z"] -= 0.04f * jerk; s["Chest.y"] -= 0.14f; s["Chest.r"] += 0.08f; s["Neck.y"] += 0.10f + 0.10f * Wave(t); s["Neck.p"] += 0.05f; s["Head.p"] += 0.10f;
            s["armL.Z"] -= 0.12f; Put(s, Up(("armR.Z", 0.62f - 0.05f * jerk), ("armR.Y", -0.36f + 0.03f * jerk), ("armR.p", -0.45f))); s["armR.X"] += 0.05f; s["ClawsR.Open"] -= 0.30f;
        }) { Heading = 180, Tip = 0.4f })),
        ("Eat", () => Stay("Eat", 2.4f, (t, s) =>
        {
            // Both hands on it, pulls with its teeth, and looks up once.
            float pull = 0.5f - 0.5f * Wave(t * 3), up = Within(t, 0.68f, 0.95f, 0.08f), down = (1 - up) * _stride;
            s["Y"] -= 0.02f; s["Pitch"] += 0.12f * down; s["Spine.p"] += 0.06f * down; s["Neck.p"] += (0.34f - 0.16f * pull) * down - 0.06f * up; s["Head.p"] += (0.30f - 0.26f * pull) * down; s["Head.r"] += 0.24f * Wave(t * 3 + 0.1f) * (1 - up) + 0.30f * up; s["Neck.y"] += 0.10f * Wave(t); s["Jaw.p"] += -0.16f + 0.24f * MathF.Max(0, Wave(t * 6 + 0.3f)) * (1 - 0.7f * up);
            s["armL.X"] -= 0.08f; s["armR.X"] += 0.08f; s["armL.Z"] -= 0.10f; s["armR.Z"] -= 0.10f;
        })),
        // Hands and feet in turn up a wall in front of it. The game lifts it.
        ("Climb", () => Scale2("Climb", 0.90f, 0.62f, 0.50f)),
        ("Hit", () => Once("Hit", 0.75f, null, new Score(this).At(0.08f, ("Z", -0.13f), ("Pitch", -0.10f), ("Neck.p", 0.24f), ("Head.p", 0.20f), ("Jaw.p", 0.30f), ("Y", 0.02f)).At(0.22f, ("Z", -0.15f), ("Pitch", 0.02f), ("Neck.p", -0.14f), ("Head.p", -0.08f), ("Jaw.p", 0.05f), ("Y", -0.04f)).Home(0.75f))),
        ("HitBack", () => Once("HitBack", 0.75f, null, new Score(this).At(0.08f, ("Z", 0.12f), ("Pitch", 0.08f), ("Chest.p", -0.10f), ("Neck.p", -0.26f), ("Head.p", -0.10f), ("Jaw.p", 0.40f)).At(0.22f, ("Z", 0.13f), ("Neck.p", 0.02f), ("Head.p", 0.06f), ("Jaw.p", 0.15f), ("Y", -0.04f)).Home(0.75f))),
        ("HitLeft", () => SideH("HitLeft", 1)), ("HitRight", () => SideH("HitRight", -1)),
        ("Stagger", () => Once("Stagger", 1.8f, null, new Score(this)
            .At(0.14f, ("Z", -0.16f), ("Pitch", -0.12f), ("Neck.p", -0.16f), ("Jaw.p", 0.42f), ("Chest.y", -0.12f)).Step("armR", 0.12f, 0.36f, -0.10f, -0.20f, 0.20f).Step("legL", 0.22f, 0.44f, 0.08f, -0.14f, 0.12f)
            .At(0.46f, ("Z", -0.17f), ("X", -0.09f), ("Y", -0.05f), ("Neck.p", 0.16f), ("Neck.y", 0.26f), ("Chest.r", 0.14f), ("Chest.y", 0.12f), ("Jaw.p", 0.05f)).At(0.86f, ("X", 0.09f), ("Chest.r", -0.14f), ("Chest.y", -0.10f), ("Neck.y", -0.28f), ("Head.r", 0.25f), ("Jaw.p", 0.15f))
            .Step("legL", 0.98f, 1.20f, 0, 0, 0.11f).Step("armR", 1.16f, 1.44f, 0, 0, 0.15f).At(1.26f, ("X", 0), ("Chest.r", 0), ("Chest.y", 0), ("Neck.y", 0.06f), ("Z", -0.04f)).Home(1.8f))),
        ("Jump", () => Once("Jump", 0.62f, 0.36f, new Score(this).At(0.24f, [("Y", -0.06f), ("Spine.p", 0.12f), ("Neck.p", -0.04f), .. Four4(0, 0), ("arm*.X", 0), ("arm*.Z", 0), ("arm*.p", 0), ("leg*.X", 0), ("leg*.Z", 0)]).At(0.38f, [("Y", 0.24f), ("Pitch", -0.20f), ("Spine.p", -0.10f), ("arm*.Free", 0.8f), ("leg*.Free", 0), ("leg*.X", 0), ("leg*.Z", 0), ("leg*.p", 0)]).At(0.62f, [.. AirH, ("Y", 0.15f), ("Spine.p", 0), ("Neck.p", 0)]))),
        ("Fall", () => Make("Fall", true, 0.8f, default, null, t =>
        {
            var s = _ready.Copy();
            Put(s, AirH);
            s["Y"] += 0.15f; s["Pitch"] += 0.03f * Wave(t); s["Jaw.p"] += 0.20f;
            for (int i = 0; i < 4; i++) { s[_rig.Legs[i] + ".Z"] += 0.08f * Wave(t + i * 0.25f); s[_rig.Legs[i] + ".Y"] += 0.05f * Wave(t + i * 0.25f + 0.25f); }
            return s;
        }, (_, _) => [], false, new(0, -5, 0))),
        ("Land", () => Once("Land", 0.95f, 0.08f, new Score(this).At(0, [.. AirH, ("Y", 0.15f), ("Jaw.p", 0.20f)]).At(0.09f, [.. Four4(0, 0), ("arm*.X", 0), ("arm*.Z", 0), ("leg*.X", 0), ("leg*.Z", 0), ("leg*.p", 0), ("arm*.p", 0), ("Claws*.Open", 0), ("Y", 0.16f)]).At(0.24f, ("Y", -0.09f), ("Pitch", 0.10f), ("Neck.p", -0.08f), ("Jaw.p", 0.25f)).Home(0.95f))),
        ("LieDown", () => Once("LieDown", 2.2f, null, new Score(this).At(0.25f, ("arm*.Free", 0), ("arm*.X", 0), ("arm*.Z", 0), ("leg*.X", 0), ("leg*.Z", 0)).At(0.5f, ("arm*.Free", 0.01f), ("leg*.Free", 0.01f)).At(1.4f, [.. Coiled.Where(c => c.Item1 is not ("Y" or "Neck.y")), ("Y", -0.06f)]).At(2.2f, Coiled))),
        ("Sleep", () => Stay("Sleep", 5.0f, (t, s) => { Put(s, Coiled); float air = 0.5f - 0.5f * Wave(t); s["Y"] += 0.010f * air; s["Chest.p"] -= 0.025f * air; s["Neck.p"] += 0.02f * air; s["ClawsR.Open"] += 0.25f * Within(t, 0.60f, 0.70f, 0.03f); }, true)),
        ("WakeUp", () => Once("WakeUp", 1.4f, null, new Score(this).At(0, Coiled).At(0.12f, ("Neck.p", -0.10f), ("Head.p", 0), ("Head.r", 0.35f)).At(0.60f, ("Neck.p", -0.10f), ("Head.r", 0.35f)).At(0.95f, [("Y", -0.02f), ("arm*.Free", 0.01f), ("leg*.Free", 0.01f), .. Coiled.Where(c => c.Item1.EndsWith(".X") || c.Item1.EndsWith(".Z")).Select(c => (c.Item1, 0f))]).Home(1.4f))),
        // Tries to get up once more, and its arms will not have it.
        ("Death", () => Once("Death", 3.0f, null, new Score(this)
            .At(0.20f, ("Pitch", -0.14f), ("Neck.p", -0.28f), ("Head.p", -0.10f), ("Jaw.p", 0.55f), ("Limp", 0)).At(0.60f, ("Pitch", 0.16f), ("Y", -0.06f), ("Neck.p", 0.10f), ("Head.p", 0.10f), ("Jaw.p", 0.15f), ("arm*.Free", 0.01f), ("leg*.Free", 0.02f), ("arm*.X", 0), ("arm*.Z", 0), ("leg*.X", 0), ("leg*.Z", 0), ("leg*.p", 0), ("arm*.p", 0))
            .At(1.20f, ("Pitch", -0.02f), ("Y", -0.02f), ("Neck.p", -0.20f), ("Neck.y", 0.15f), ("Jaw.p", 0.30f)).At(1.36f, ("Pitch", 0), ("Y", -0.03f), ("Limp", 0.2f), ("arm*.Z", 0), ("leg*.X", 0), ("leg*.Z", 0))
            .At(1.80f, [.. Flat, ("Limp", 0.8f)]).At(1.94f, ("Y", -0.07f), ("Head.r", 0.10f)).At(2.10f, [.. Flat, ("Limp", 1)]).At(2.9f, ("Jaw.p", 0.02f)))),
        // Thrown on its side.
        ("Death2", () => Once("Death2", 2.6f, null, new Score(this)
            .At(0.16f, [("Chest.y", -0.06f), ("Neck.y", 0.26f), ("Jaw.p", 0.50f), ("Roll", 0.04f), ("arm*.X", 0), ("arm*.Z", 0), ("leg*.X", 0), ("leg*.Z", 0), ("Limp", 0), .. Four4(0, 0)]).At(0.56f, [("Roll", -0.36f), ("X", 0.16f), ("Y", 0.27f), ("armR.Free", 0.6f), ("legR.Free", 0.02f), ("armR.Y", 0.25f), ("legR.Y", 0.08f), ("armL.Free", 0.55f), ("legL.Free", 0.02f)]).At(0.68f, ("arm*.Free", 0.9f), ("leg*.Free", 0.9f))
            .At(0.94f, [("Roll", -1.30f), ("X", 0.30f), ("Chest.y", 0), ("Neck.y", 0), ("arm*.Free", 1), ("leg*.Free", 1), ("leg*.X", 0), ("leg*.Y", 0.10f), ("leg*.Z", 0.06f), .. Up(("Y", -1.16f), ("Pitch", 0.16f), ("armR.X", 0), ("armR.Y", 0.30f), ("armR.Z", 0.50f), ("armR.p", -0.4f), ("armL.X", -0.10f), ("armL.Y", 1.50f), ("armL.Z", 1.20f), ("armL.p", -2.2f)), ("Limp", 0.7f)])
            .At(1.07f, ("Roll", -1.20f), ("Neck.r", 0.10f)).At(1.22f, ("Roll", -1.28f), ("Limp", 1), ("Jaw.p", 0.20f), ("Neck.r", -0.10f))
            // Closes like a hand.
            .At(1.6f, [("leg*.Z", 0.06f), ("leg*.Y", 0.12f), ("legR.X", 0.16f), ("Claws*.Open", 0), .. Up(("Pitch", 0.10f))]).At(2.5f, [("Spine.p", 0.25f), ("Chest.p", 0.20f), ("Neck.p", 0.40f), ("leg*.Z", 0.30f), ("leg*.Y", 0.34f), ("legR.X", 0.20f), ("Claws*.Open", -0.35f), ("Jaw.p", 0), .. Up(("Pitch", 0.16f), ("armR.X", 0.30f), ("armR.Y", 0.36f), ("armR.Z", 0.56f))]))),
    ];

    /// <summary>Folded up in a corner: knees, hands, and the skull on top of them.</summary>
    private static readonly (string, float)[] Coiled = [("Y", -0.10f), ("Z", -0.02f), ("Pitch", 0.12f), ("Spine.p", 0.12f), ("Chest.p", 0.10f), ("Neck.p", 0.42f), ("Neck.y", 0.20f), ("Head.p", 0.22f), ("Head.r", 0.15f), ("Jaw.p", -0.25f), ("arm*.Free", 0.01f), ("arm*.X", -0.05f), ("arm*.Z", -0.34f), ("leg*.Free", 0.01f), ("leg*.X", 0), ("leg*.Z", 0)];
    /// <summary>Fallen forward over its own knees, one cheek on the ground.</summary>
    private static readonly (string, float)[] Flat = [("Y", -0.09f), ("Z", -0.02f), ("Pitch", 0.64f), ("Spine.p", -0.04f), ("Chest.p", -0.04f), ("Neck.p", -0.40f), ("Neck.y", 0.30f), ("Head.p", -0.05f), ("Head.y", 0.45f), ("Head.r", 0.20f), ("Jaw.p", 0.10f), ("arm*.X", 0.16f), ("arm*.Z", 0.16f), ("arm*.p", -0.35f), ("leg*.X", 0.14f), ("leg*.Z", 0.16f)];
    private (string, float)[] AirH => [("leg*.Free", 1), ("leg*.X", 0.04f), ("leg*.Y", 0.06f), ("leg*.Z", -0.06f), ("leg*.p", 0.5f), ("Pitch", -0.16f), .. Up(("arm*.Free", 1), ("arm*.X", 0.16f), ("arm*.Y", 0.42f), ("arm*.Z", 0.40f), ("arm*.p", -1.1f)), ("Claws*.Open", 0.30f)];

    /// <summary>Hardly breathes. Now and then something in it twitches.</summary>
    private static void Lurk(float t, Stance s)
    {
        float air = MathF.Sin(t * MathF.Tau), twitch = Within(t, 0.62f, 0.68f, 0.025f);
        s["Y"] += 0.006f * air; s["Chest.p"] -= 0.014f * air; s["Spine.p"] += 0.010f * air; s["Neck.p"] += 0.012f * air; s["Head.p"] += 0.014f * MathF.Sin(t * MathF.Tau - 0.7f); s["Jaw.p"] += 0.03f * MathF.Sin(t * MathF.Tau - 0.5f); s["X"] += 0.010f * MathF.Sin(t * MathF.Tau + 1);
        s["Head.r"] += 0.14f * twitch; s["Neck.y"] += 0.03f * MathF.Sin(t * MathF.Tau + 0.6f) - 0.05f * twitch;
    }

    private static void Sway(float t, Stance s)
    {
        float air = MathF.Sin(t * MathF.Tau);
        s["Y"] += 0.008f * air - 0.01f; s["Chest.p"] -= 0.020f * air; s["X"] += 0.020f * Wave(t); s["Roll"] -= 0.02f * Wave(t); s["Chest.r"] += 0.03f * Wave(t - 0.1f); s["Neck.r"] += 0.05f * Wave(t - 0.25f); s["Head.r"] += 0.10f * Wave(t - 0.3f); s["Jaw.p"] += 0.04f * MathF.Sin(t * MathF.Tau - 0.5f);
        foreach (string a in (string[])["L", "R"]) { s["arm" + a + ".Z"] += 0.02f * Wave(t - 0.3f); s["Claws" + a + ".Open"] += 0.06f * MathF.Sin(t * MathF.Tau * 2 + (a == "L" ? 0 : 2)); }
    }

    /// <summary>Hands nearer to its feet than where it waits, to have room for a stride.</summary>
    private void Gather(Stance s, float by) { by *= _arms * _arms; s["armL.Z"] -= by; s["armR.Z"] -= by; }

    /// <summary>Feet further ahead under it: at the end of a stride a low body has its knees on the ground otherwise.</summary>
    private static void Advance(Stance s, float by) { s["legL.Z"] += by; s["legR.Z"] += by; }

    /// <summary>The chest sinks between its arms from side to side; the skull stays where it is.</summary>
    private static void Creep(float t, Stance s, float big)
    {
        float left = Wave(t - 0.33f), ahead = Wave(t - 0.05f);
        s["X"] += 0.035f * left * big; s["Chest.r"] += 0.11f * left * big; s["Roll"] -= 0.05f * Wave(t - 0.10f) * big; s["Yaw"] -= 0.07f * ahead * big; s["Spine.y"] += 0.05f * Wave(t - 0.15f) * big; s["Chest.y"] += 0.11f * ahead * big; s["Neck.y"] -= 0.09f * ahead * big; s["Neck.r"] -= 0.11f * left * big;
        s["Y"] += 0.015f * Wave(2 * t - 0.66f) * big; s["Neck.p"] += 0.02f * Wave(2 * t - 0.5f) * big; s["Head.p"] -= 0.02f * Wave(2 * t - 0.4f) * big;
    }

    private Gait Prowl(float cycle, float stand, float step, float lift) => new(cycle, stand, step, lift, [0, 0.5f, 0.75f, 0.25f], (t, s) => { Creep(t, s, 1); Gather(s, 0.14f); s["Y"] += 0.04f; }) { Tip = 0.5f };

    /// <summary>A gallop on hands: folded when the feet reach past them, stretched in flight.</summary>
    private Gait Hunt(float[] lands) => new(0.50f, 0.25f, 0.82f, 0.20f, lands, (t, s) =>
    {
        float fold = Wave(t - 0.02f), front = Wave(t - 0.68f);
        Gather(s, 0.32f); Advance(s, 0.13f); s["Pitch"] += 0.10f - 0.10f * fold + 0.05f * front; s["Spine.p"] += 0.20f * fold; s["Chest.p"] += 0.12f * fold - 0.03f * front; s["Neck.p"] -= 0.11f * fold + 0.03f * front + 0.06f; s["Head.p"] -= 0.05f * fold + 0.02f; s["Chest.r"] += 0.05f * Wave(t - 0.7f);
        s["Y"] += 0.27f * _arms + 0.050f * Wave(2 * t - 0.80f); s["Z"] += 0.05f * Wave(t - 0.2f); s["Jaw.p"] += 0.22f - 0.10f * front;
    }) { Tip = 0.45f };

    /// <param name="step">How far it gets with one reach.</param>
    private Clip Scale2(string name, float cycle, float stand, float step)
    {
        step *= _stride;
        float[] lands = [0, 0.5f, 0.53f, 0.03f];
        var clip = Make(name, true, cycle, default, null, t =>
        {
            var s = _ready.Copy();
            float left = Wave(t - 0.3f);
            Put(s, Up(("Y", -0.05f), ("Z", 0), ("Pitch", 0.02f), ("Spine.p", 0), ("Chest.p", -0.05f), ("Neck.p", -0.35f), ("Head.p", -0.30f)));
            s["Roll"] += 0.10f * left; s["Chest.y"] += 0.12f * left; s["Chest.r"] += 0.08f * left; s["X"] += 0.03f * left; s["Neck.r"] -= 0.14f * left;
            for (int i = 0; i < 4; i++)
            {
                string limb = _rig.Legs[i];
                var (along, u) = BruteMoves.Path(Part(t - lands[i]), stand, step);
                float off = u > 0 ? MathF.Sin(u * MathF.PI) * 0.14f : 0, side = i % 2 == 0 ? 1 : -1;
                foreach (string pull in (string[])[".X", ".Y", ".Z", ".p", ".y"]) s[limb + pull] = 0;
                s[limb + ".Free"] = 1;
                s[limb + ".Y"] = along + (i < 2 ? 1.12f : 0.42f); s[limb + ".Z"] = (i < 2 ? 0.34f : 0.46f) - off; s[limb + ".p"] = i < 2 ? -2.5f : -1.15f; s[limb + ".X"] = side * (i < 2 ? 0.05f : 0.16f);
            }
            return s;
        }, (_, _) => [], false);
        return clip with { Climb = step / (stand * cycle) * _scale / _slow };
    }

    private Clip SideH(string name, float side) => Once(name, 0.75f, null, new Score(this)
        .At(0.08f, ("X", -0.11f * side), ("Chest.r", 0.14f * side), ("Chest.y", -0.08f * side), ("Neck.y", 0.28f * side), ("Head.r", 0.25f * side), ("Jaw.p", 0.32f)).At(0.22f, ("X", -0.12f * side), ("Chest.r", -0.04f * side), ("Chest.y", 0), ("Neck.y", -0.14f * side), ("Head.r", 0), ("Jaw.p", 0.05f), ("Y", -0.04f)).Home(0.75f));
}

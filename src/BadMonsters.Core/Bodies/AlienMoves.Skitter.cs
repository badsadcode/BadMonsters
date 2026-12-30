using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// Six legs, three of which always step together: front and back of one side with the middle one of the other. In a run it leaves
/// the ground between two steps. It is nervous: it moves in starts and never holds quite still.
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>Three that step together, then the other three.</summary>
    private static readonly string[] Six = ["FL", "MR", "BL", "FR", "ML", "BR"];
    /// <summary>The back leg of each three is a little ahead of the others.</summary>
    private static readonly float[] Tripods = [0.03f, 0, 0.97f, 0.53f, 0.5f, 0.47f];

    /// <summary>All feet away from the middle, or toward it if less than 0, as a part of how far out they stand; the front ones may go higher and farther ahead.</summary>
    private (string, float)[] Feet(float by, float y = 0, float free = 0, float frontY = 0, float frontZ = 0) =>
        [.. _rig.Legs.SelectMany(l => { var at = _rig.FootAt(l); return new[] { (l + ".X", at.X * by), (l + ".Z", (at.Z - 0.1f) * by + (l[3] == 'F' ? frontZ : 0)), (l + ".Y", y + (l[3] == 'F' ? frontY : 0)), (l + ".Free", free) }; })];

    private static void Nerves(float t, Stance s, int breaths = 2)
    {
        // Whole numbers of waves, so that the loop closes.
        s["Y"] += 0.010f * MathF.Sin(t * MathF.Tau * breaths);
        s["Abdomen.p"] += 0.030f * MathF.Sin(t * MathF.Tau * breaths * 2);
        s["Shears.Open"] += 0.10f + 0.06f * MathF.Sin(t * MathF.Tau * breaths + 1);
        s["Head.p"] += 0.03f * MathF.Sin(t * MathF.Tau * breaths - 0.7f);
        s["FeelerL.y"] += 0.16f * MathF.Sin(t * MathF.Tau * breaths * 3); s["FeelerL.p"] += 0.14f * MathF.Sin(t * MathF.Tau * breaths * 2 + 1);
        s["FeelerR.y"] += 0.16f * MathF.Sin(t * MathF.Tau * breaths * 2 + 2); s["FeelerR.p"] += 0.14f * MathF.Sin(t * MathF.Tau * breaths * 3);
    }

    /// <summary>Up and down on one foot at a moment of a loop, back in the same place.</summary>
    private static void Tap(float t, Stance s, string leg, float at, float wide, float lift)
    {
        float u = (t - at) / wide;
        if (u is > 0 and < 1) s[leg + ".Y"] += lift * MathF.Pow(MathF.Sin(u * MathF.PI), 1.3f);
    }

    /// <param name="bob">How far it goes up and down with each three legs.</param>
    private static Gait Scuttle(float cycle, float stand, float step, float lift, float bob, float low, Action<float, Stance>? more = null) => new(cycle, stand, step, lift, Tripods, (t, s) =>
    {
        s["Y"] += low - bob * Wave(2 * (t - stand / 2)); s["Pitch"] += bob * 0.5f * MathF.Sin(2 * (t - stand / 2) * MathF.Tau);
        s["Roll"] += bob * 0.5f * Wave(t - stand / 2); s["Yaw"] += 0.035f * MathF.Sin(t * MathF.Tau); s["Head.y"] -= 0.05f * MathF.Sin(t * MathF.Tau);
        s["Abdomen.y"] += 0.05f * MathF.Sin(t * MathF.Tau + 0.8f); s["Shears.Open"] += 0.12f;
        s["FeelerL.y"] += 0.10f * MathF.Sin(t * MathF.Tau); s["FeelerR.y"] += 0.10f * MathF.Sin(t * MathF.Tau + 2);
        more?.Invoke(t, s);
    }) { Tip = 0.2f };

    private (string, Func<Clip>)[] SkitterMoves()
    {
        (string, float)[] air = [.. Feet(-0.12f, 0.16f, 1), ("Pitch", -0.10f), ("Shears.Open", 0.5f), ("stalk.p", 0.05f)];
        (string, float)[] down = [("Y", -0.27f), ("Z", 0), ("Pitch", 0), ("Head.p", 0.12f), ("Shears.Open", 0), ("stalk.p", 0.16f), ("Feeler*.p", -0.3f)];
        // How far it can bow before its shears are in the ground: less with short legs or long shears.
        var tip = _rig.End("ShearL");
        float bow = Math.Clamp((tip.Y - 0.05f) / (0.27f * (tip.Z - _rig.Joint("Body").Z)), 0.2f, 1);
        return
        [
            ("Idle", () => Stay("Idle", 3.2f, (t, s) =>
            {
                Nerves(t, s, 3);
                float look = Within(t, 0.10f, 0.34f, 0.04f) - Within(t, 0.55f, 0.72f, 0.04f);
                s["Head.y"] += 0.22f * look; s["Yaw"] += 0.04f * look; s["stalk.r"] += 0.03f * MathF.Sin(t * MathF.Tau);
                Tap(t, s, "legFL", 0.40f, 0.07f, 0.07f); Tap(t, s, "legFL", 0.48f, 0.07f, 0.05f); Tap(t, s, "legMR", 0.76f, 0.08f, 0.06f);
            })),
            // Looks round with its whole body, in jerks.
            ("Idle2", () => Stay("Idle2", 4.6f, (t, s) =>
            {
                Nerves(t, s, 4);
                float a = Within(t, 0.06f, 0.36f, 0.04f), b = Within(t, 0.50f, 0.82f, 0.04f), up = Within(t, 0.18f, 0.36f, 0.05f) + Within(t, 0.62f, 0.82f, 0.05f);
                s["Yaw"] += 0.17f * (a - b); s["Head.y"] += 0.30f * (a - b); s["Pitch"] -= 0.13f * up; s["Y"] += 0.05f * up; s["Head.p"] -= 0.10f * up; s["Shears.Open"] += 0.35f * up;
                s["Roll"] += 0.05f * (a - b); Tap(t, s, "legBR", 0.42f, 0.06f, 0.07f); Tap(t, s, "legBL", 0.88f, 0.06f, 0.07f);
            })),
            // Whets its shears on each other, and a shiver runs through its wing cases.
            ("Idle3", () => Stay("Idle3", 3.6f, (t, s) =>
            {
                Nerves(t, s, 3);
                float whet = Within(t, 0.06f, 0.48f, 0.08f), shake = Within(t, 0.58f, 0.86f, 0.08f);
                s["Head.p"] += 0.22f * whet; s["Shears.Open"] += (0.14f + 0.20f * MathF.Sin(t * MathF.Tau * 13)) * whet; s["Head.r"] += 0.10f * whet * MathF.Sin(t * MathF.Tau * 4);
                s.Add("Case*.p", 0.07f * shake); s.Add("Case*.y", (-0.10f - 0.06f * MathF.Sin(t * MathF.Tau * 24)) * shake); s["Roll"] += 0.02f * shake * MathF.Sin(t * MathF.Tau * 16); s["Y"] -= 0.04f * shake;
            })),
            ("Walk", () => Go("Walk", Scuttle(0.56f, 0.60f, 0.62f, 0.14f, 0.014f, -0.01f))),
            ("Run", () => Go("Run", Scuttle(0.334f, 0.295f, 1.03f, 0.20f, 0.045f, -0.05f, (t, s) => { s["Pitch"] += 0.05f; s["Head.p"] -= 0.08f; s["Shears.Open"] += 0.22f; s["stalk.p"] += 0.05f; s.Add("Feeler*.p", -0.35f); }))),
            ("Sprint", () => Go("Sprint", Scuttle(0.30f, 0.27f, 1.06f, 0.22f, 0.050f, -0.06f, (t, s) => { s["Pitch"] += 0.04f; s["Head.p"] -= 0.17f; s["Shears.Open"] += 0.45f; s["stalk.p"] += 0.08f; s.Add("Feeler*.p", -0.5f); }))),
            ("Sneak", () => Go("Sneak", Scuttle(1.3f, 0.68f, 0.55f, 0.11f, 0.008f, -0.14f, (t, s) => { s["Head.y"] += 0.16f * Wave(t); s["stalk.p"] += 0.10f; s["Shears.Open"] -= 0.06f; }))),
            ("WalkBack", () => Go("WalkBack", Scuttle(0.60f, 0.60f, 0.55f, 0.14f, 0.014f, -0.02f, (_, s) => { s["Shears.Open"] += 0.25f; s["Head.p"] -= 0.08f; }) with { Heading = 180 })),
            ("WalkLeft", () => Go("WalkLeft", Scuttle(0.52f, 0.60f, 0.46f, 0.14f, 0.014f, -0.02f, (_, s) => s["Roll"] -= 0.04f) with { Heading = 90 })),
            ("WalkRight", () => Go("WalkRight", Scuttle(0.52f, 0.60f, 0.46f, 0.14f, 0.014f, -0.02f, (_, s) => s["Roll"] += 0.04f) with { Heading = -90 })),
            // Home with somebody between its shears: the head held up, the load pulls it down at every step.
            ("Drag", () => Go("Drag", Scuttle(0.62f, 0.62f, 0.66f, 0.15f, 0.022f, -0.03f, (t, s) =>
            {
                s["Pitch"] -= 0.06f; s["Head.p"] += -0.10f + 0.07f * Wave(2 * t); s["Head.y"] += 0.08f * MathF.Sin(t * MathF.Tau); s["Shears.Open"] += 0.20f; s["Yaw"] += 0.03f * MathF.Sin(t * MathF.Tau); s["stalk.p"] -= 0.05f;
            }))),
            ("TurnLeft", () => Turning("TurnLeft", 1, 0.46f, 0.60f, 0.62f, 0.13f, Tripods, (t, s) => { s["Head.y"] += 0.28f; s["Abdomen.y"] -= 0.12f; s["Shears.Open"] += 0.15f; s["Y"] -= 0.02f + 0.012f * Wave(2 * t); })),
            ("TurnRight", () => Turning("TurnRight", -1, 0.46f, 0.60f, 0.62f, 0.13f, Tripods, (t, s) => { s["Head.y"] -= 0.28f; s["Abdomen.y"] += 0.12f; s["Shears.Open"] += 0.15f; s["Y"] -= 0.02f + 0.012f * Wave(2 * t); })),
            ("Notice", () => Once("Notice", 0.95f, null, new Score(this)
                .At(0.10f, ("Y", -0.06f), ("Head.y", 0.30f), ("Shears.Open", 0.05f), ("Feeler*.p", 0.2f)).At(0.24f, ("Y", 0.12f), ("Pitch", -0.22f), ("Head.y", 0), ("Head.p", -0.10f), ("Shears.Open", 0.65f), ("stalk.p", -0.10f), ("Feeler*.p", -0.5f))
                .At(0.60f, ("Y", 0.10f), ("Pitch", -0.18f), ("Head.p", -0.06f), ("Shears.Open", 0.50f), ("stalk.p", 0.03f)).Home(0.95f))),
            // Rears up, spreads shears and wing cases so that the light under them shows, and shrieks.
            ("Roar", () => Once("Roar", 1.9f, 0.45f, new Score(this)
                .At(0.28f, ("Y", -0.13f), ("Z", -0.06f), ("Pitch", 0.10f), ("Shears.Open", 0), ("Case*.p", 0), ("Case*.y", 0), ("stalk.p", 0.10f))
                .At(0.52f, ("Y", 0.16f), ("Z", -0.05f), ("Pitch", -0.36f), ("Head.p", 0.10f), ("Shears.Open", 0.95f), ("Case*.p", 0.42f), ("Case*.y", -0.62f), ("stalk.p", -0.09f), ("Abdomen.p", 0.28f))
                .At(1.40f, ("Y", 0.13f), ("Z", -0.05f), ("Pitch", -0.31f), ("Head.p", 0.06f), ("Shears.Open", 0.85f), ("Case*.p", 0.38f), ("Case*.y", -0.55f), ("stalk.p", -0.05f), ("Abdomen.p", 0.24f)).Home(1.9f), (t, s) =>
                { float on = Within(t, 0.45f, 1.5f); s["Head.r"] += 0.07f * MathF.Sin(t * 50) * on; s["Shears.Open"] += 0.08f * MathF.Sin(t * 62) * on; s.Add("Case*.y", 0.07f * MathF.Sin(t * 90) * on); s["Yaw"] += 0.05f * MathF.Sin(t * 9) * on; })),
            // Snaps at the air, a start forward and back again.
            ("Threaten", () => Once("Threaten", 1.8f, null, new Score(this)
                .At(0.25f, ("Pitch", -0.20f), ("Y", 0.05f), ("Shears.Open", 0.85f), ("Case*.p", 0.20f), ("Case*.y", -0.30f), ("stalk.p", -0.06f)).At(0.52f, ("Z", 0.20f), ("Pitch", -0.08f), ("Y", -0.02f)).At(0.58f, ("Shears.Open", -0.10f))
                .At(0.80f, ("Z", 0), ("Pitch", -0.18f), ("Shears.Open", 0.85f), ("Yaw", 0.14f)).At(1.05f, ("Z", 0.20f), ("X", 0.04f), ("Pitch", -0.05f), ("Yaw", -0.06f)).At(1.10f, ("Shears.Open", -0.10f)).At(1.38f, ("Z", -0.04f), ("X", 0), ("Shears.Open", 0.5f), ("Case*.p", 0.12f), ("Case*.y", -0.18f)).Home(1.8f),
                (t, s) => { float on = Within(t, 0.15f, 1.6f); s.Add("Case*.y", 0.05f * MathF.Sin(t * 85) * on); s.Add("Feeler*.y", 0.12f * MathF.Sin(t * 40) * on); })),
            // A bite: back, forward over its feet, and the shears close.
            ("Attack", () => Once("Attack", 0.78f, 0.30f, new Score(this)
                .At(0.15f, ("Z", -0.20f), ("Y", -0.05f), ("Pitch", -0.13f), ("Shears.Open", 0.90f), ("Head.p", 0), ("stalk.p", 0.05f)).At(0.28f, ("Z", 0.36f), ("Y", -0.03f), ("Pitch", 0.02f), ("Shears.Open", 0.95f), ("Head.p", -0.12f), ("stalk.p", -0.08f))
                .At(0.34f, ("Shears.Open", -0.12f)).At(0.46f, ("Z", 0.26f), ("Pitch", -0.07f), ("Shears.Open", -0.10f), ("Head.p", 0.10f)).Home(0.78f))),
            // Bites, holds on and shakes what it has.
            ("Attack2", () => Once("Attack2", 1.35f, 0.32f, new Score(this)
                .At(0.17f, ("Z", -0.22f), ("Y", -0.08f), ("Pitch", -0.16f), ("Head.r", 0), ("Shears.Open", 0.95f)).At(0.30f, ("Z", 0.36f), ("Pitch", 0.05f), ("Y", -0.05f), ("Head.r", 0.5f), ("Shears.Open", 0.95f)).At(0.36f, ("Shears.Open", 0.05f))
                .At(0.92f, ("Z", 0.10f), ("Pitch", -0.16f), ("Y", 0.02f), ("Head.r", 0.2f), ("Shears.Open", 0)).Home(1.35f),
                (t, s) => { float on = Within(t, 0.36f, 1.0f, 0.12f), w = MathF.Sin((t - 0.36f) * 27); s["Head.y"] += 0.32f * w * on; s["Yaw"] += 0.09f * w * on; s["Roll"] += 0.06f * w * on; })),
            // Hooks with one front leg, then with the other.
            ("Attack3", () => Once("Attack3", 1.05f, 0.30f, new Score(this)
                .At(0.06f, ("legFL.Y", 0), ("legFL.X", 0), ("legFL.Z", 0)).At(0.18f, ("Pitch", -0.26f), ("Y", 0.06f), ("Z", -0.06f), ("Roll", 0.10f), ("legFL.Y", 0.66f), ("legFL.X", -0.05f), ("legFL.Z", 0.25f), ("Shears.Open", 0.55f)).At(0.30f, ("legFL.Y", 0.12f), ("legFL.X", -0.48f), ("legFL.Z", 0.50f), ("Z", 0.14f), ("Yaw", -0.12f))
                .At(0.31f, ("legFR.Y", 0), ("legFR.X", 0), ("legFR.Z", 0)).At(0.46f, ("Roll", -0.10f), ("legFR.Y", 0.66f), ("legFR.X", 0.05f), ("legFR.Z", 0.25f)).At(0.48f, ("legFL.Y", 0.18f), ("legFL.X", -0.10f), ("legFL.Z", 0.16f)).At(0.58f, ("legFR.Y", 0.12f), ("legFR.X", 0.48f), ("legFR.Z", 0.50f), ("Yaw", 0.12f), ("Pitch", -0.16f), ("legFL.Y", 0), ("legFL.X", 0), ("legFL.Z", 0))
                .At(0.76f, ("legFR.Y", 0.18f), ("legFR.X", 0.10f), ("legFR.Z", 0.16f)).At(0.88f, ("legFR.Y", 0), ("legFR.X", 0), ("legFR.Z", 0)).Home(1.05f))),
            // Jumps onto somebody. The game carries it forward while its feet are off the ground.
            ("Leap", () => Once("Leap", 1.15f, 0.58f, new Score(this)
                .At(0.22f, [("Y", -0.22f), ("Z", -0.14f), ("Pitch", -0.05f), ("Shears.Open", 0.2f), ("stalk.p", 0.08f), .. Feet(0)]).At(0.32f, [("Y", 0.10f), ("Z", 0.12f), ("Pitch", -0.25f), .. Feet(0)])
                .At(0.45f, [("Y", 0.50f), ("Z", 0.10f), ("Pitch", -0.20f), ("Shears.Open", 0.95f), .. Feet(-0.05f, 0.14f, 1, 0.22f, 0.22f)]).At(0.58f, [("Y", 0.26f), ("Pitch", 0.12f), ("Shears.Open", 0.90f), .. Feet(0.05f, 0.06f, 1, 0.10f, 0.20f)])
                .At(0.64f, ("Shears.Open", -0.12f)).At(0.70f, [("Y", -0.02f), ("Z", 0.04f), ("Pitch", 0.06f), .. Feet(0)]).At(0.82f, ("Y", -0.20f), ("Pitch", 0.02f)).Home(1.15f))),
            ("Eat", () => Stay("Eat", 1.6f, (t, s) =>
            {
                s["Y"] -= 0.13f * bow; s["Pitch"] += 0.06f * bow; s["Head.p"] += (0.10f + 0.07f * Wave(t * 4)) * bow; s["Head.y"] += 0.16f * MathF.Sin(t * MathF.Tau); s["Shears.Open"] += 0.24f + 0.26f * MathF.Sin(t * MathF.Tau * 4);
                s["Abdomen.p"] += 0.05f * MathF.Sin(t * MathF.Tau * 2); s["stalk.p"] -= 0.05f; s.Add("Feeler*.p", -0.3f + 0.1f * MathF.Sin(t * MathF.Tau * 3)); s["Head.r"] += 0.08f * Wave(t * 2);
            })),
            ("Hit", () => Once("Hit", 0.55f, null, new Score(this).At(0.06f, ("Z", -0.17f), ("Pitch", -0.17f), ("Head.p", 0.25f), ("Shears.Open", 0.5f)).At(0.18f, ("Z", -0.20f), ("Pitch", 0.03f), ("Y", -0.12f), ("Shears.Open", 0.7f)).Home(0.55f))),
            ("HitBack", () => Once("HitBack", 0.55f, null, new Score(this).At(0.06f, ("Z", 0.17f), ("Pitch", 0.15f), ("Head.p", -0.30f), ("Shears.Open", 0.5f)).At(0.18f, ("Z", 0.20f), ("Pitch", -0.02f), ("Y", -0.12f), ("Shears.Open", 0.7f)).Home(0.55f))),
            ("HitLeft", () => SideSix("HitLeft", 1)), ("HitRight", () => SideSix("HitRight", -1)),
            ("Stagger", () => Once("Stagger", 1.3f, null, new Score(this)
                .At(0.10f, ("Z", -0.20f), ("Pitch", -0.24f), ("Y", 0.02f), ("Roll", 0.08f), ("Head.p", 0.2f), ("Shears.Open", 0.7f)).Step("legBL", 0.10f, 0.24f, 0.05f, -0.26f, 0.14f).Step("legBR", 0.18f, 0.32f, -0.05f, -0.26f, 0.14f).Step("legML", 0.26f, 0.40f, 0.02f, -0.20f, 0.12f)
                .At(0.36f, ("Z", -0.28f), ("X", 0.10f), ("Pitch", 0.05f), ("Y", -0.18f), ("Roll", -0.12f), ("Head.y", 0.3f)).At(0.62f, ("X", -0.08f), ("Z", -0.22f), ("Y", -0.15f), ("Roll", 0.08f), ("Head.y", -0.3f))
                .Step("legBL", 0.70f, 0.84f, 0, 0, 0.12f).Step("legML", 0.80f, 0.94f, 0, 0, 0.12f).Step("legBR", 0.90f, 1.04f, 0, 0, 0.12f).At(0.95f, ("X", 0.02f), ("Z", -0.05f), ("Y", -0.06f)).Home(1.3f))),
            ("Jump", () => Once("Jump", 0.5f, 0.26f, new Score(this).At(0.17f, [("Y", -0.24f), ("Pitch", 0), ("stalk.p", 0.08f), .. Feet(0)]).At(0.28f, [("Y", 0.24f), ("Pitch", -0.12f), .. Feet(0)]).At(0.50f, [.. air, ("Y", 0.10f)]))),
            ("Fall", () => Make("Fall", true, 0.8f, default, null, t =>
            {
                var s = _ready.Copy();
                foreach (var (n, v) in air) s.Add(n, v);
                s["Y"] += 0.10f; s["Roll"] += 0.05f * Wave(t); s["Pitch"] += 0.05f * Wave(t + 0.25f); s.Add("Case*.y", -0.35f - 0.06f * MathF.Sin(t * MathF.Tau * 5)); s.Add("Case*.p", 0.22f);
                for (int i = 0; i < 6; i++) { s[_rig.Legs[i] + ".Y"] += 0.07f * Wave(t * 2 + i / 6f); s[_rig.Legs[i] + ".Z"] += 0.06f * Wave(t * 2 + i / 6f + 0.25f); }
                return s;
            }, (_, _) => [], false, new(0, -5, 0))),
            ("Land", () => Once("Land", 0.6f, 0.07f, new Score(this).At(0, [.. air, ("Y", 0.10f), ("Case*.y", -0.35f), ("Case*.p", 0.22f)]).At(0.07f, [.. Feet(0), ("Y", 0.04f)]).At(0.18f, ("Y", -0.24f), ("Pitch", 0.04f), ("Shears.Open", 0.6f)).At(0.36f, ("Y", -0.05f)).Home(0.6f))),
            ("LieDown", () => Once("LieDown", 1.5f, null, new Score(this).At(0.5f, ("Y", -0.15f), ("Pitch", -0.08f), ("Yaw", 0.06f)).At(1.0f, ("Y", -0.27f), ("Pitch", 0.02f), ("Yaw", 0)).At(1.5f, down))),
            ("Sleep", () => Stay("Sleep", 4.0f, (t, s) => { foreach (var (n, v) in down) s.Add(n, v); float air_ = 0.5f - 0.5f * Wave(t); s["Y"] += 0.012f * air_; s["Abdomen.p"] += 0.04f * air_; s["stalk.p"] += 0.02f * air_; s.Add("Feeler*.y", 0.05f * MathF.Sin(t * MathF.Tau * 3)); }, true)),
            ("WakeUp", () => Once("WakeUp", 0.9f, null, new Score(this).At(0, down).At(0.18f, ("Head.p", -0.15f), ("Shears.Open", 0.5f), ("Y", -0.25f)).At(0.40f, ("Y", 0.08f), ("Pitch", -0.10f), ("Head.y", 0.25f), ("stalk.p", -0.06f)).At(0.62f, ("Head.y", -0.2f), ("Y", 0.02f)).Home(0.9f))),
            // Runs into the ground: the front gives way, then all legs draw in, one after the other.
            ("Death", () => Once("Death", 1.9f, null, new Score(this)
                .At(0.12f, [("Pitch", -0.18f), ("Y", 0.08f), ("Shears.Open", 0.9f), ("Limp", 0), ("Roll", 0), .. Feet(0)]).At(0.36f, [("Pitch", 0.20f), ("Y", -0.20f), ("Z", 0.12f), ("Roll", 0.12f), ("Head.p", -0.2f), ("Limp", 0.3f), .. Feet(0.10f, 0, 0.02f)])
                .At(0.52f, ("Y", -0.22f), ("Pitch", 0.03f), ("Limp", 0.6f)).At(0.64f, ("Y", -0.27f), ("Pitch", 0.05f), ("Roll", 0.06f), ("Limp", 0.9f), ("legFR.X", 0), ("legFR.Z", 0.05f), ("legML.X", 0), ("legML.Z", 0))
                .At(0.80f, [.. Feet(0.10f, 0, 0.02f)]).At(1.25f, ("legFR.X", 0.36f), ("legFR.Z", -0.18f), ("legML.X", -0.45f), ("legBL.X", -0.28f), ("legBL.Z", 0.25f), ("Shears.Open", 0.25f)).At(1.60f, ("legFL.X", -0.36f), ("legFL.Z", -0.22f), ("legMR.X", 0.45f), ("legBR.X", 0.25f), ("legBR.Z", 0.25f), ("Limp", 1), ("Head.p", 0.05f), ("Head.r", 0.2f)).At(1.9f, ("Shears.Open", 0.15f)))),
            // Thrown onto its back, and the legs fold over its belly like those of a dead spider.
            ("Death2", () => Once("Death2", 2.4f, null, new Score(this)
                .At(0.10f, [("Roll", 0.12f), ("Y", 0.08f), ("Pitch", 0), ("stalk.p", 0), ("Shears.Open", 0.9f), ("Limp", 0), .. Feet(0)]).At(0.28f, [("Roll", 0.85f), ("X", -0.18f), ("Y", 0.22f), .. Feet(0, 0, 0.6f)]).At(0.50f, [("Roll", 2.2f), ("X", -0.32f), ("Y", 0.02f), .. Feet(0.05f, 0.05f, 1), ("Limp", 0.7f)])
                .At(0.62f, ("stalk.p", -0.30f)).At(0.68f, ("Roll", 3.05f), ("Y", -0.20f), ("Limp", 1)).At(0.82f, ("Roll", 3.26f)).At(0.96f, ("Roll", 3.10f)).At(1.05f, [.. Feet(-0.15f, -0.20f, 1)]).At(1.95f, [.. Feet(-0.62f, -0.42f, 1), ("Shears.Open", 0.2f)]).At(2.1f, [.. Feet(-0.50f, -0.42f, 1)]).At(2.4f, [.. Feet(-0.60f, -0.42f, 1)]),
                (t, s) => { float on = Within(t, 0.6f, 1.9f, 0.3f); for (int i = 0; i < 6; i++) { s[_rig.Legs[i] + ".Y"] += 0.10f * on * MathF.Sin(t * 23 + i * 1.9f); s[_rig.Legs[i] + ".Z"] += 0.08f * on * MathF.Sin(t * 19 + i * 2.6f); } })),
        ];
    }

    private Clip SideSix(string name, float side) => Once(name, 0.55f, null, new Score(this)
        .At(0.06f, ("X", -0.16f * side), ("Roll", 0.16f * side), ("Head.y", 0.35f * side), ("Shears.Open", 0.5f)).At(0.18f, ("X", -0.18f * side), ("Roll", -0.05f * side), ("Y", -0.12f), ("Head.y", -0.2f * side), ("Shears.Open", 0.7f)).Home(0.55f));
}

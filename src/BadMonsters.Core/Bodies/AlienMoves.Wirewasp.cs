using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The wirewasp walks and flies. On the ground it is one of the six-legged kind, quick and never quite still. In the air its body is
/// <see cref="High"/> above where it stands, its legs hang, and its wings beat below everything else it does. TakeOff leads from the
/// one to the other and Touchdown back, so a game plays one of them between a movement on the ground and one in the air.
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>How much higher than standing it flies, in metres of the sculpture: about 0.8 m on the finished one.</summary>
    private const float High = 1.50f;
    /// <summary>How far it is from flying to standing: 0 in the air, 1 on its feet. Free for the same reason as <see cref="Held"/>.</summary>
    private const string Landed = "Root.y";

    /// <summary>Wings unfolded from its back to both sides, 1 flat out.</summary>
    private static (string, float)[] Unfold(float by)
    {
        var (f, h) = (BugMaker.ForeRest, BugMaker.HindRest);
        return [("ForeWing2*.y", -f.Back * by), ("ForeWing2*.p", -f.Up * by), ("ForeWing2*.r", -f.Raised * by), ("HindWing2*.y", -h.Back * by), ("HindWing2*.p", -h.Up * by), ("HindWing2*.r", -h.Raised * by)];
    }

    /// <summary>One moment of the beat: four pictures for each, faster than one could follow.</summary>
    private static void Buzz(float beat, Stance s, float stroke)
    {
        s.Add("ForeWing1*.r", stroke * (Wave(beat) + 0.12f)); s.Add("HindWing1*.r", stroke * (0.90f * Wave(beat - 0.06f) + 0.05f));
        s.Add("ForeWing1*.p", stroke * 0.40f * Wave(beat - 0.25f)); s.Add("HindWing1*.p", stroke * 0.30f * Wave(beat - 0.31f));
    }

    /// <summary>What it adds to be in the air.</summary>
    private void OnWing(Stance s, float beat, float stroke = 0.72f)
    {
        float up = 1 - Geo.Clamp01(s[Landed]), hang = Geo.Smooth(0, 0.35f, up);
        s["Y"] += High * up;
        Pull(s, Unfold(1), hang);
        Buzz(beat, s, stroke * hang * (1 - Geo.Clamp01(s[Held])));
        s["back.p"] -= 0.09f * hang;
        foreach (var leg in _rig.Legs)
        {
            var at = _rig.FootAt(leg);
            // Front legs are carried ahead, the others trail.
            s[leg + ".X"] -= at.X * 0.42f * hang; s[leg + ".Z"] -= (at.Z * 0.30f + (leg[3] == 'F' ? 0.02f : 0.16f)) * hang; s[leg + ".Y"] += (leg[3] == 'F' ? 0.24f : 0.12f) * hang; s[leg + ".p"] += 0.45f * hang;
            s[leg + ".Free"] = MathF.Max(s[leg + ".Free"], hang);
        }
    }

    private (string, Func<Clip>)[] WirewaspMoves()
    {
        // Feelers search, the hind body pumps, wings twitch.
        static void Nervous(float t, Stance s)
        {
            float a = t * MathF.Tau;
            s["feelerL.p"] += 0.07f * MathF.Sin(a * 3); s["feelerR.p"] += 0.07f * MathF.Sin(a * 2 + 1.3f); s["Feeler1L.y"] += 0.16f * MathF.Sin(a * 2); s["Feeler1R.y"] += 0.16f * MathF.Sin(a * 3 + 2);
            s["back.p"] += 0.018f * MathF.Sin(a * 4); s["Shears.Open"] += 0.08f + 0.06f * MathF.Sin(a * 3); s["Y"] += 0.006f * MathF.Sin(a * 2);
        }
        var m = new Manner(0.86f, 0.80f, 0.60f, Nervous)
        {
            Walk = (0.62f, 0.62f, 0.62f, 0.20f, 0.022f, -0.03f), Run = (0.38f, 0.46f, 0.96f, 0.26f, 0.045f, -0.06f), Sprint = (0.34f, 0.42f, 1.15f, 0.24f, 0.05f, -0.08f), Tips = 0.9f, Wide = 0.16f, Tip = 0.55f,
            Going = (t, s, haste) => { float a = t * MathF.Tau; s["Head.y"] -= 0.03f * MathF.Sin(a); s["back.y"] += 0.035f * haste * MathF.Sin(a + 0.8f); s["back.p"] -= 0.015f * haste * Wave(2 * t); s.Add("feeler*.p", -0.06f * haste); Pull(s, Unfold(1), 0.05f * haste); },
            Open = [.. Unfold(0.75f), ("ForeWing1*.r", 0.35f), ("Head.p", -0.22f), ("Shears.Open", 0.75f), ("back.p", -0.10f), ("feeler*.p", -0.22f)], Shut = [("Head.p", 0.18f), ("back.p", -0.07f), ("feeler*.p", 0.18f), ("ForeWing1*.r", -0.10f)],
            Dead = [.. Unfold(0.40f), ("ForeWing1*.r", -0.38f), ("HindWing1*.r", -0.15f), ("Head.p", 0.25f), ("Shears.Open", 0.5f)],
        };
        const float hz = 7.5f;

        // A loop in the air. Times are its own, not counted in paces, so that the wings keep theirs.
        Clip Air(string name, float seconds, float speed, float heading, Action<float, Stance> body, float stroke = 0.72f)
        {
            void All(float t, Stance s)
            {
                Nervous(t, s);
                body(t, s);
                OnWing(s, t * MathF.Round(seconds * hz), stroke);
            }
            return speed == 0 ? Stay(name, seconds, All) : Glide(name, seconds, speed / _scale * _slow, heading, All);
        }
        // Drifts about as something does that weighs nothing.
        static void Drift(float t, Stance s, float much) { float a = t * MathF.Tau; s["X"] += 0.10f * much * MathF.Sin(a); s["Y"] += 0.07f * much * MathF.Sin(a * 2 + 0.6f); s["Z"] += 0.06f * much * MathF.Sin(a + 1.3f); s["Roll"] -= 0.08f * much * Wave(t); s["Yaw"] += 0.05f * much * MathF.Sin(a * 2); s["back.y"] += 0.03f * much * MathF.Sin(a + 0.9f); }
        // A movement that happens once and begins or ends in the air.
        Clip Winged(string name, float seconds, float? contact, Score score, Action<float, Stance>? extra = null) => Once(name, seconds, contact, score, (t, s) => { extra?.Invoke(t, s); OnWing(s, t * MathF.Round(seconds * hz) / seconds); });
        Score Air2() => new(this, 1, m.Unit);
        Clip Veer(string name, float side) => Air(name, 1.2f, 0, 0, (t, s) => { s["Roll"] -= side * 0.34f; s["Pitch"] += 0.04f; s["Head.y"] += side * 0.25f; s["back.y"] -= side * 0.09f; s["Y"] += 0.04f * MathF.Sin(t * MathF.Tau); }) with { Turn = side * 150 / _slow };

        return KinMoves(m,
        [
            // Draws its feelers through its front legs, one after the other.
            ("Idle2", () => Be(m, "Idle2", 5.0f, (t, s) =>
            {
                foreach (var (f, side, from) in new[] { ("L", 1, 0.06f), ("R", -1, 0.52f) })
                {
                    float on = Within(t, from, from + 0.40f, 0.09f), rub = MathF.Sin(t * MathF.Tau * 10);
                    s[$"legF{f}.Y"] += (0.62f + 0.07f * rub) * on; s[$"legF{f}.X"] -= side * 0.30f * on; s[$"legF{f}.Z"] += (0.02f + 0.08f * rub) * on; s[$"legF{f}.p"] += 0.9f * on;
                    s[$"feeler{f}.p"] += (0.22f + 0.05f * rub) * on; s["Head.p"] += 0.14f * on; s["Head.r"] -= side * 0.16f * on; s["Y"] -= 0.05f * on;
                }
            })),
            // Its wings run hot for a moment, and it stays where it is.
            ("Idle3", () => Be(m, "Idle3", 4.0f, (t, s) => { float on = Within(t, 0.12f, 0.46f, 0.08f) + Within(t, 0.62f, 0.84f, 0.07f); Pull(s, Unfold(0.42f), on); Buzz(t * 24, s, 0.30f * on); s["Y"] += 0.06f * on; s["Pitch"] -= 0.03f * on; s["back.p"] -= 0.05f * on; })),
            // Rears, swings its hind body forward under itself and stabs.
            ("Attack", () => Act(m, "Attack", 1.3f, 0.56f, Kin(m)
                .At(0.30f, [("Z", -0.24f), ("Y", -0.06f), ("Pitch", -0.12f), ("back.p", 0.06f), .. Unfold(0.5f), ("ForeWing1*.r", 0.3f)]).At(0.46f, [("Y", 0.24f), ("Z", -0.10f), ("Pitch", -0.46f), ("back.p", -0.16f), ("Head.p", 0.35f), .. Unfold(0.8f), ("ForeWing1*.r", 0.5f)])
                .At(0.56f, ("Z", 0.26f), ("Y", 0.22f), ("Pitch", -0.72f), ("back.p", -0.27f), ("Sting.p", -0.12f)).At(0.68f, ("Z", 0.24f), ("Pitch", -0.68f), ("back.p", -0.27f)).At(0.92f, [("Z", 0.05f), ("Y", 0.06f), ("Pitch", -0.16f), ("back.p", -0.10f), ("Sting.p", 0), ("Head.p", 0.1f), .. Unfold(0.3f), ("ForeWing1*.r", 0.1f)]).Home(1.3f))),
            // Jumps at somebody with its fangs.
            ("Attack2", () => Act(m, "Attack2", 1.05f, 0.42f, Kin(m)
                .At(0.24f, ("Z", -0.28f), ("Y", -0.16f), ("Pitch", -0.05f), ("Head.p", -0.35f), ("Shears.Open", 1.0f)).At(0.42f, ("Z", 0.52f), ("Y", -0.04f), ("Pitch", 0.10f), ("Head.p", 0.10f), ("Shears.Open", 0.7f)).At(0.48f, ("Shears.Open", -0.05f), ("Head.p", 0.32f)).At(0.66f, ("Z", 0.38f), ("Head.p", 0.05f), ("Yaw", 0.10f)).Home(1.05f))),
            // Stabs with both front legs, one after the other.
            ("Attack3", () => Act(m, "Attack3", 1.4f, 0.44f, Kin(m)
                .At(0.24f, ("Z", -0.12f), ("Y", 0.08f), ("Pitch", -0.26f), ("legFL.Y", 0.95f), ("legFL.Z", 0.10f), ("legFL.X", -0.10f), ("legFR.Y", 0.75f), ("legFR.Z", 0), ("Shears.Open", 0.6f)).At(0.44f, ("Z", 0.22f), ("Pitch", -0.06f), ("legFL.Y", 0.30f), ("legFL.Z", 0.62f), ("legFL.X", -0.22f), ("legFR.Y", 1.0f), ("legFR.Z", 0.10f))
                .At(0.70f, ("Z", 0.26f), ("legFL.Y", 0.55f), ("legFL.Z", 0.20f), ("legFR.Y", 0.28f), ("legFR.Z", 0.64f), ("legFR.X", 0.22f), ("Yaw", 0.08f)).At(0.92f, ("legFR.Y", 0.40f), ("legFR.Z", 0.25f), ("legFL.Y", 0.10f), ("legFL.Z", 0), ("Yaw", 0)).Home(1.4f))),

            // ---------------- from the ground into the air and back
            ("TakeOff", () => Winged("TakeOff", 1.1f, 0.40f, Air2().At(0, (Landed, 1)).At(0.12f, (Landed, 1), ("Y", 0)).At(0.34f, ("Y", -0.26f), ("Pitch", -0.10f), (Landed, 1), ("Head.p", -0.1f)).At(0.46f, ("Y", 0.02f), (Landed, 0.72f), ("Pitch", -0.24f)).At(0.84f, (Landed, 0), ("Y", 0.10f), ("Pitch", -0.08f), ("Head.p", 0)).At(1.1f, ("Y", 0), ("Pitch", 0), (Landed, 0)),
                (t, s) => { float on = Within(t, 0.06f, 0.44f, 0.12f); Pull(s, Unfold(1), on * Geo.Smooth(0.72f, 1, s[Landed])); Buzz(t * 8 / 1.1f, s, 0.45f * on * Geo.Smooth(0.72f, 1, s[Landed])); })),
            ("Touchdown", () => Winged("Touchdown", 1.1f, 0.56f, Air2().At(0, (Landed, 0)).At(0.26f, (Landed, 0.35f), ("Pitch", -0.16f)).At(0.56f, (Landed, 1), ("Pitch", -0.05f), ("Y", 0.02f)).At(0.70f, ("Y", -0.20f), ("Pitch", 0.03f), (Landed, 1)).At(1.1f, ("Y", 0), ("Pitch", 0), (Landed, 1)))),

            // ---------------- in the air
            ("Hover", () => Air("Hover", 2.4f, 0, 0, (t, s) => { Drift(t, s, 1); s["Head.y"] += 0.10f * MathF.Sin(t * MathF.Tau); })),
            // Darts from side to side, so that nobody can aim.
            ("Weave", () => Air("Weave", 2.4f, 0, 0, (t, s) =>
            {
                float a = t * MathF.Tau, x = MathF.Sin(a * 2) + 0.35f * MathF.Sin(a * 5 + 1);
                s["X"] += 0.62f * x; s["Y"] += 0.26f * MathF.Sin(a * 3 + 0.5f); s["Z"] += 0.24f * MathF.Sin(a + 0.4f); s["Roll"] -= 0.42f * Wave(2 * t - 0.03f); s["Pitch"] += 0.10f * MathF.Sin(a * 3); s["back.y"] -= 0.06f * Wave(2 * t - 0.1f); s["Shears.Open"] += 0.3f;
            }, 0.80f)),
            ("Fly", () => Air("Fly", 0.8f, 4.0f, 0, (t, s) => { s["Pitch"] += 0.16f; s["Y"] += 0.05f * MathF.Sin(t * MathF.Tau); s["Roll"] += 0.06f * Wave(t); s["back.p"] += 0.03f; s.Add("feeler*.p", -0.08f); })),
            ("FlyFast", () => Air("FlyFast", 0.8f, 9.0f, 0, (t, s) => { s["Pitch"] += 0.42f; s["Head.p"] -= 0.25f; s["Y"] += 0.04f * MathF.Sin(t * MathF.Tau); s["Roll"] += 0.07f * Wave(t); s["back.p"] += 0.09f; s.Add("feeler*.p", -0.20f); foreach (var l in _rig.Legs) { s[l + ".Y"] += 0.10f; s[l + ".Z"] -= 0.14f; s[l + ".p"] += 0.3f; } }, 0.80f)),
            ("FlyBack", () => Air("FlyBack", 0.8f, 2.6f, 180, (t, s) => { s["Pitch"] -= 0.26f; s["Head.p"] += 0.18f; s["Y"] += 0.04f * MathF.Sin(t * MathF.Tau); })),
            ("FlyLeft", () => Air("FlyLeft", 0.8f, 3.2f, 90, (t, s) => { s["Roll"] -= 0.32f; s["back.y"] += 0.05f; s["Y"] += 0.04f * MathF.Sin(t * MathF.Tau); })),
            ("FlyRight", () => Air("FlyRight", 0.8f, 3.2f, -90, (t, s) => { s["Roll"] += 0.32f; s["back.y"] -= 0.05f; s["Y"] += 0.04f * MathF.Sin(t * MathF.Tau); })),
            ("VeerLeft", () => Veer("VeerLeft", 1)), ("VeerRight", () => Veer("VeerRight", -1)),
            // Grabs with its legs and stings.
            ("FlySting", () => Winged("FlySting", 1.2f, 0.48f, Air2().At(0.24f, ("Z", -0.30f), ("Y", 0.22f), ("Pitch", 0.10f), ("back.p", 0.05f)).At(0.42f, ("Z", 0.48f), ("Y", 0.10f), ("Pitch", -0.66f), ("back.p", -0.12f), ("Head.p", 0.40f), ("Shears.Open", 0.6f)).At(0.50f, ("Z", 0.62f), ("Pitch", -0.85f), ("back.p", -0.20f), ("Sting.p", -0.12f)).At(0.62f, ("Z", 0.58f), ("back.p", -0.20f)).At(0.86f, ("Z", 0.12f), ("Y", 0.12f), ("Pitch", -0.16f), ("back.p", -0.06f), ("Sting.p", 0), ("Head.p", 0.05f)).Home(1.2f))),
            // Rises, folds up, falls on somebody and throws the sting ahead in the last moment.
            ("FlyDive", () => Winged("FlyDive", 1.9f, 0.90f, Air2().At(0.36f, ("Y", 0.62f), ("Z", -0.50f), ("Pitch", -0.30f), (Held, 0)).At(0.56f, [("Y", 0.66f), ("Z", -0.32f), ("Pitch", 0.80f), (Held, 1), .. Unfold(-0.55f), ("back.p", 0.10f)]).At(0.76f, [("Y", 0.16f), ("Z", 0.45f), ("Pitch", 0.55f), .. Unfold(-0.55f)])
                .At(0.90f, [("Y", -0.22f), ("Z", 0.95f), ("Pitch", -0.80f), (Held, 0.2f), ("back.p", -0.20f), ("Sting.p", -0.12f), ("Head.p", 0.35f), .. Unfold(0)]).At(1.04f, ("Y", -0.18f), ("Z", 1.00f), ("back.p", -0.20f), (Held, 0)).At(1.36f, ("Y", 0.20f), ("Z", 0.55f), ("Pitch", -0.28f), ("back.p", -0.08f), ("Sting.p", 0), ("Head.p", 0.05f)).Home(1.9f))),
            ("FlyHit", () => Winged("FlyHit", 0.8f, null, Air2().At(0.08f, ("Z", -0.36f), ("Pitch", -0.45f), ("Roll", 0.22f), ("Y", 0.05f), ("Head.p", 0.2f), ("back.p", -0.10f)).At(0.28f, ("Z", -0.46f), ("Y", -0.22f), ("Pitch", 0.14f), ("Roll", -0.10f)).Home(0.8f))),
            // The wings stop, it spins down and comes to lie on its belly.
            ("FlyDeath", () => Winged("FlyDeath", 2.4f, 0.92f, Air2().At(0.14f, ("Z", -0.25f), ("Pitch", -0.55f), (Held, 1), (Landed, 0), ("Roll", 0.2f), ("ForeWing1*.r", 0.5f), ("HindWing1*.r", 0.35f), ("Limp", 0.2f)).At(0.50f, (Landed, 0.30f), ("Yaw", 0.9f), ("Roll", 0.5f), ("Pitch", 0.15f), ("Limp", 0.6f)).At(0.90f, [(Landed, 1), ("Y", -0.42f), ("Yaw", 1.7f), ("Roll", 0.14f), ("Pitch", 0.16f), .. Paws(m, 0.20f, 0.02f, 1), ("ForeWing1*.r", 0.20f), ("HindWing1*.r", 0.1f), .. Unfold(0.75f)])
                .At(1.04f, ("Y", -0.32f), ("Pitch", 0.02f)).At(1.24f, [("Y", -0.46f), ("Roll", -0.05f), ("Yaw", 1.85f), ("Pitch", 0.04f), ("Limp", 1), ("Head.p", 0.25f), .. Paws(m, 0.28f, 0.01f, 1), ("ForeWing1*.r", 0.02f), ("HindWing1*.r", 0), ("Shears.Open", 0.5f)]).At(1.8f, [.. Unfold(0.62f)]))),
        ]);
    }
}

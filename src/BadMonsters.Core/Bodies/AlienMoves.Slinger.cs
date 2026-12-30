using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// Six stilts under a small body that sways, and a tail that never stops balancing its glob. Everything it does is slow and careful,
/// except the throw. The glob swells before it flies, is gone at the contact, and grows again.
/// </summary>
internal sealed partial class AlienMoves
{
    private const float SlingerLeg = 3.13f;
    private static readonly string[] FirstThree = ["legFL", "legMR", "legBL"], OtherThree = ["legFR", "legML", "legBR"];

    /// <summary>With short legs it cannot sink or lean as far before a shin is too long for the room it has. Lying down it does not matter.</summary>
    private void FitSlinger(Stance s)
    {
        float less = 1 - 2.2f * (1 - _stride), y = s["Y"];
        if (y < 0) s["Y"] = y * Geo.Lerp(less, _stride, Geo.Smooth(-1.30f, -1.55f, y));
        s["X"] *= less; s["Z"] *= less; s["Pitch"] *= Geo.Lerp(1, less, 0.5f);
    }

    /// <summary>Breathes, sways, and keeps the glob level.</summary>
    private static void Poise(float t, Stance s, int breaths = 1)
    {
        float turn = t * MathF.Tau;
        s["Y"] += 0.022f * MathF.Sin(turn * breaths); s["X"] += 0.018f * MathF.Sin(turn); s["Roll"] += 0.012f * MathF.Sin(turn + 0.6f);
        s["Abdomen.p"] += 0.035f * MathF.Sin(turn * breaths * 2); s["Head.p"] += 0.05f * MathF.Sin(turn * breaths - 0.7f); s["Shears.Open"] += 0.06f + 0.06f * MathF.Sin(turn * breaths * 2 + 1);
        s["tail.p"] += 0.012f * MathF.Sin(turn * breaths + 1.2f); s["tail.r"] += 0.014f * MathF.Sin(turn + 2);
        s["Glob.Size"] += 0.05f * MathF.Sin(turn * breaths * 2); s["Cup.Open"] += 0.05f * MathF.Sin(turn * breaths * 2 - 0.5f);
        s["FeelerL.p"] += 0.12f * MathF.Sin(turn * breaths * 3); s["FeelerL.y"] += 0.09f * MathF.Sin(turn * breaths * 2 + 1);
        s["FeelerR.p"] += 0.12f * MathF.Sin(turn * breaths * 3 + 2.4f); s["FeelerR.y"] += 0.09f * MathF.Sin(turn * breaths * 2 + 3);
    }

    /// <param name="bob">How far it goes up and down with each three legs.</param>
    private static Gait Stilts(float cycle, float stand, float step, float lift, float bob, float low, Action<float, Stance>? more = null) => new(cycle, stand, step, lift, Tripods, (t, s) =>
    {
        float turn = t * MathF.Tau, twice = 2 * (t - stand / 2);
        s["Y"] += low - bob * Wave(twice); s["Pitch"] += bob * 0.5f * MathF.Sin(twice * MathF.Tau); s["X"] += 0.030f * MathF.Sin(turn); s["Roll"] += 0.030f * Wave(t - stand / 2); s["Yaw"] += 0.030f * MathF.Sin(turn);
        s["Head.y"] -= 0.05f * MathF.Sin(turn); s["Head.p"] += 0.05f * Wave(twice + 0.2f); s["Abdomen.y"] += 0.05f * MathF.Sin(turn + 0.8f); s["Shears.Open"] += 0.08f;
        s["tail.p"] += bob * 0.22f * Wave(twice - 0.15f); s["tail.r"] -= 0.012f * Wave(t - stand / 2);
        s["Glob.Size"] += 0.03f * Wave(twice); s["Cup.Open"] += 0.05f * Wave(twice + 0.3f); s.Add("Feeler*.p", 0.10f * MathF.Sin(twice * MathF.Tau + 1));
        // Hooks open while a foot is in the air, and close as it lands.
        for (int i = 0; i < 6; i++) { float u = (Part(t - Tripods[i]) - stand) / (1 - stand); if (u > 0) s["Hooks" + Six[i] + ".Open"] += 0.75f * MathF.Sin(MathF.Pow(u, 1.4f) * MathF.PI); }
        more?.Invoke(t, s);
    }) { Tip = 0.25f };

    /// <summary>All feet get a grip: hooks up, and down into the ground, three feet after the other three.</summary>
    private static Score Grip(Score score, float from)
    {
        for (int i = 0; i < 6; i++)
        {
            float at = from + (i < 3 ? 0 : 0.16f) + i % 3 * 0.03f;
            string foot = "leg" + Six[i], hooks = "Hooks" + Six[i] + ".Open";
            score.At(at, (foot + ".Y", 0), (hooks, 0)).At(at + 0.10f, (foot + ".Y", 0.13f), (hooks, 0.80f)).At(at + 0.19f, (foot + ".Y", 0), (hooks, 0.55f)).At(at + 0.25f, (hooks, 0));
        }
        return score;
    }

    /// <summary>Some legs step out from the body, or back when it is 0.</summary>
    private Score StepOut(Score score, string[] legs, float from, float seconds, float by, float lift, float before = 0)
    {
        for (int i = 0; i < legs.Length; i++)
        {
            var at = _rig.FootAt(legs[i]);
            float start = from + i * seconds * 0.22f;
            score.Step(legs[i], start, start + seconds, at.X * by, (at.Z - 0.1f) * by, lift, at.X * before, (at.Z - 0.1f) * before);
        }
        return score;
    }

    private (string, Func<Clip>)[] SlingerMoves()
    {
        const float wide = 0.66f;
        (string, float)[] rest = [("Y", -1.62f), ("Pitch", 0.02f), ("Head.p", 0.10f), ("Shears.Open", -0.05f), ("tail.p", 0.03f), ("Glob.Size", -0.12f), ("Cup.Open", -0.12f), ("Feeler*.p", -0.75f)];
        (string, float)[] down = [.. rest, .. Feet(wide)];
        (string, float)[] air = [.. Feet(-0.06f, 0.18f, 1), ("Pitch", -0.06f), ("Shears.Open", 0.4f), ("tail.p", 0.04f)];
        // A throw: the cup lets go when the tail is fastest, and the glob is nothing from one frame to the next. The game puts a flying one there.
        Score Loose(Score score, float at) => score.At(at - 0.12f, ("Cup.Open", 0.14f)).At(at - 0.02f, ("Glob.Size", 0.32f)).At(at, ("Cup.Open", 0.34f)).At(at + 0.012f, ("Glob.Size", -0.98f));
        return
        [
            ("Idle", () => Stay("Idle", 4.2f, (t, s) =>
            {
                Poise(t, s, 2);
                float look = Within(t, 0.08f, 0.40f, 0.10f) - Within(t, 0.55f, 0.85f, 0.10f);
                s["Head.y"] += 0.22f * look; s["Yaw"] += 0.03f * look; Tap(t, s, "legFR", 0.44f, 0.10f, 0.16f);
            })),
            // The glob swells, a shiver goes through the cup, and it settles again.
            ("Idle2", () => Stay("Idle2", 5.0f, (t, s) =>
            {
                Poise(t, s, 2);
                float full = Within(t, 0.10f, 0.72f, 0.26f), shake = Within(t, 0.42f, 0.66f, 0.08f);
                s["Glob.Size"] += 0.20f * full; s["Cup.Open"] += 0.14f * full + 0.05f * shake * MathF.Sin(t * MathF.Tau * 40); s["tail.p"] -= 0.035f * full; s["Y"] -= 0.10f * full; s["tail.r"] += 0.010f * shake * MathF.Sin(t * MathF.Tau * 20); s["Head.p"] -= 0.16f * full;
            })),
            // Draws a front leg through its fangs to clean it.
            ("Idle3", () => Stay("Idle3", 4.6f, (t, s) =>
            {
                Poise(t, s, 2);
                float on = Within(t, 0.08f, 0.78f, 0.14f), rub = MathF.Sin(t * MathF.Tau * 5) * Within(t, 0.22f, 0.66f, 0.08f);
                s["legFL.X"] -= 0.52f * on; s["legFL.Y"] += (1.10f + 0.16f * rub) * on; s["legFL.Z"] += (0.32f + 0.10f * rub) * on; s["legFL.p"] -= 0.7f * on;
                s["Y"] -= 0.12f * on; s["Roll"] -= 0.05f * on; s["Head.y"] += 0.16f * on; s["Head.p"] += (0.10f + 0.06f * rub) * on; s["Shears.Open"] += (0.12f + 0.12f * rub) * on;
            })),
            ("Walk", () => Go("Walk", Stilts(0.96f, 0.62f, 0.98f, 0.34f, 0.030f, -0.05f))),
            ("Run", () => Go("Run", Stilts(0.54f, 0.44f, 1.48f, 0.50f, 0.075f, -0.16f, (t, s) => { s["Pitch"] += 0.07f; s["Head.p"] -= 0.08f; s["tail.p"] += 0.02f; s["Shears.Open"] += 0.12f; s.Add("Feeler*.p", -0.2f); }))),
            ("Sprint", () => Go("Sprint", Stilts(0.47f, 0.40f, 1.56f, 0.54f, 0.090f, -0.20f, (t, s) => { s["Pitch"] += 0.10f; s["Head.p"] -= 0.12f; s["tail.p"] += 0.03f; s["Shears.Open"] += 0.30f; s.Add("Feeler*.p", -0.35f); }))),
            // Low between its knees, one leg after the other.
            ("Sneak", () => Go("Sneak", Stilts(2.0f, 0.70f, 0.66f, 0.40f, 0.014f, -0.36f, (t, s) => { s["Head.y"] += 0.15f * Wave(t); s["tail.p"] += 0.03f; s["Glob.Size"] -= 0.10f; s["Cup.Open"] -= 0.12f; foreach (var (n, v) in Feet(0.42f)) s.Add(n, v); }))),
            ("WalkBack", () => Go("WalkBack", Stilts(0.94f, 0.62f, 0.82f, 0.32f, 0.030f, -0.06f, (_, s) => { s["Shears.Open"] += 0.2f; s["Pitch"] -= 0.04f; }) with { Heading = 180 })),
            ("WalkLeft", () => Go("WalkLeft", Stilts(0.90f, 0.62f, 0.66f, 0.32f, 0.026f, -0.06f, (_, s) => s["Roll"] -= 0.04f) with { Heading = 90 })),
            ("WalkRight", () => Go("WalkRight", Stilts(0.90f, 0.62f, 0.66f, 0.32f, 0.026f, -0.06f, (_, s) => s["Roll"] += 0.04f) with { Heading = -90 })),
            // Somebody hangs from its fangs: it goes low, and the load swings.
            ("Drag", () => Go("Drag", Stilts(1.0f, 0.66f, 0.84f, 0.36f, 0.040f, -0.40f, (t, s) =>
            {
                s["Pitch"] += 0.26f; s["Head.p"] += 0.20f + 0.08f * Wave(2 * t); s["Head.y"] += 0.10f * MathF.Sin(t * MathF.Tau); s["Shears.Open"] -= 0.05f; s["tail.p"] -= 0.05f;
                foreach (var (n, v) in Feet(0.36f)) s.Add(n, v);
            }))),
            ("TurnLeft", () => Turning("TurnLeft", 1, 0.86f, 0.62f, 0.55f, 0.32f, Tripods, (t, s) => { s["Head.y"] += 0.25f; s["Abdomen.y"] -= 0.10f; s["Y"] -= 0.05f + 0.02f * Wave(2 * t); s["tail.r"] += 0.012f; })),
            ("TurnRight", () => Turning("TurnRight", -1, 0.86f, 0.62f, 0.55f, 0.32f, Tripods, (t, s) => { s["Head.y"] -= 0.25f; s["Abdomen.y"] += 0.10f; s["Y"] -= 0.05f + 0.02f * Wave(2 * t); s["tail.r"] -= 0.012f; })),
            ("Notice", () => Once("Notice", 1.3f, null, new Score(this)
                .At(0.14f, ("Y", -0.10f), ("Head.y", 0.28f), ("Shears.Open", 0)).At(0.40f, ("Y", 0.09f), ("Pitch", -0.10f), ("Head.y", 0), ("Head.p", -0.18f), ("Shears.Open", 0.45f), ("tail.p", -0.05f), ("Glob.Size", 0.15f), ("Cup.Open", 0.12f), ("Feeler*.p", -0.5f))
                .At(0.90f, ("Y", 0.07f), ("Pitch", -0.08f), ("Head.p", -0.14f), ("Shears.Open", 0.35f), ("tail.p", -0.03f)).Home(1.3f))),
            // Rears up as high as it can, opens the cup and lets the glob flare over its head.
            ("Roar", () => Once("Roar", 2.5f, 0.75f, new Score(this)
                .At(0.45f, ("Y", -0.34f), ("Pitch", 0.10f), ("Head.p", 0.12f), ("Shears.Open", -0.05f), ("tail.p", 0.05f), ("Cup.Open", -0.15f), ("Glob.Size", -0.15f))
                .At(0.80f, ("Y", 0.10f), ("Z", -0.12f), ("Pitch", -0.30f), ("Head.p", -0.12f), ("Shears.Open", 0.75f), ("tail.p", -0.07f), ("Cup.Open", 0.50f), ("Glob.Size", 0.34f), ("Feeler*.p", -0.8f), ("Abdomen.p", 0.15f))
                .At(1.75f, ("Y", 0.06f), ("Z", -0.12f), ("Pitch", -0.26f), ("Head.p", -0.06f), ("Shears.Open", 0.65f), ("tail.p", -0.06f), ("Cup.Open", 0.42f), ("Glob.Size", 0.28f)).Home(2.5f),
                (t, s) => { float on = Within(t, 0.70f, 1.9f); s["Head.r"] += 0.07f * MathF.Sin(t * 44) * on; s["Shears.Open"] += 0.08f * MathF.Sin(t * 60) * on; s["Glob.Size"] += 0.05f * MathF.Sin(t * 31) * on; s["tail.r"] += 0.05f * MathF.Sin(t * 8) * on; })),
            // The tail sways like a snake, and a front leg stabs the ground: no farther.
            ("Threaten", () => Once("Threaten", 2.6f, null, new Score(this)
                .At(0.30f, ("Y", -0.20f), ("Pitch", 0.05f), ("Head.p", -0.12f), ("Shears.Open", 0.55f), ("Cup.Open", 0.25f), ("Glob.Size", 0.18f), ("legFL.Y", 0), ("legFL.Z", 0)).At(0.62f, ("legFL.Y", 0.75f), ("legFL.Z", 0.34f)).At(0.78f, ("legFL.Y", 0), ("legFL.Z", 0.22f), ("Pitch", 0.09f)).At(1.05f, ("legFL.Y", 0), ("legFL.Z", 0.22f)).At(1.30f, ("legFL.Y", 0.70f), ("legFL.Z", 0.34f), ("Pitch", 0.03f)).At(1.46f, ("legFL.Y", 0), ("legFL.Z", 0.22f), ("Pitch", 0.09f))
                .At(1.80f, ("legFL.Y", 0), ("legFL.Z", 0.22f)).At(1.98f, ("legFL.Y", 0.22f), ("legFL.Z", 0.10f)).At(2.14f, ("legFL.Y", 0), ("legFL.Z", 0), ("Y", -0.16f), ("Cup.Open", 0.20f), ("Glob.Size", 0.14f), ("Shears.Open", 0.45f)).Home(2.6f),
                (t, s) => { float on = Within(t, 0.1f, 2.3f, 0.4f); s["tail.r"] += 0.075f * MathF.Sin(t * 5.4f) * on; s["Head.y"] -= 0.12f * MathF.Sin(t * 5.4f) * on; s["Shears.Open"] += 0.12f * MathF.Sin(t * 26) * on; })),
            // Its throw: digs its hooks in and sinks, the tail draws back while the glob swells, then the whip.
            ("Throw", () => Once("Throw", 2.5f, 0.96f, Loose(Grip(new Score(this), 0.04f)
                .At(0.30f, ("Y", -0.20f), ("Pitch", -0.05f), ("Head.p", 0.05f), ("tail.p", -0.05f)).At(0.74f, ("Y", -0.30f), ("Z", -0.14f), ("Pitch", -0.17f), ("Head.p", 0.12f), ("Shears.Open", 0.30f), ("tail.p", -0.16f), ("Glob.Size", 0.30f)), 0.96f)
                .At(0.98f, ("Y", 0.04f), ("Z", 0.12f), ("Pitch", 0.13f), ("Head.p", -0.12f), ("Shears.Open", 0.50f), ("tail.p", 0.07f)).At(1.16f, ("tail.p", 0.08f), ("Pitch", 0.13f), ("Cup.Open", 0.30f)).At(1.45f, ("Glob.Size", -0.94f), ("Y", -0.10f), ("Z", 0.04f), ("Pitch", 0.03f), ("tail.p", -0.02f), ("Cup.Open", -0.18f))
                .At(2.15f, ("Glob.Size", 0.10f), ("Cup.Open", 0.08f)).Home(2.5f))),
            // High over a wall: from deep down, nearly straight up.
            ("ThrowHigh", () => Once("ThrowHigh", 2.7f, 1.02f, Loose(Grip(new Score(this), 0.08f)
                .At(0.40f, ("Y", -0.26f), ("Pitch", 0.02f), ("tail.p", 0.03f)).At(0.80f, ("Y", -0.35f), ("Z", -0.08f), ("Pitch", -0.16f), ("Head.p", -0.10f), ("Shears.Open", 0.15f), ("tail.p", -0.13f), ("Glob.Size", 0.32f)), 1.02f)
                .At(1.05f, ("Y", 0.10f), ("Z", -0.04f), ("Pitch", -0.24f), ("Head.p", -0.22f), ("Shears.Open", 0.50f), ("tail.p", 0.035f)).At(1.25f, ("tail.p", 0.06f), ("Cup.Open", 0.36f)).At(1.60f, ("Glob.Size", -0.94f), ("Y", -0.12f), ("Z", 0), ("Pitch", -0.04f), ("tail.p", -0.02f), ("Cup.Open", -0.18f))
                .At(2.35f, ("Glob.Size", 0.10f), ("Cup.Open", 0.08f)).Home(2.7f))),
            // Stabs with a front leg like with a spear.
            ("Attack", () => Once("Attack", 1.15f, 0.50f, new Score(this)
                .At(0.06f, ("legFL.X", 0), ("legFL.Y", 0), ("legFL.Z", 0), ("legFL.p", 0)).At(0.32f, ("Y", -0.06f), ("Z", -0.14f), ("Pitch", -0.16f), ("Yaw", 0.08f), ("Shears.Open", 0.4f), ("legFL.X", -0.25f), ("legFL.Y", 1.45f), ("legFL.Z", 0.20f), ("legFL.p", -0.9f))
                .At(0.50f, ("Z", 0.20f), ("Y", -0.20f), ("Pitch", 0.08f), ("Yaw", -0.08f), ("legFL.X", -0.55f), ("legFL.Y", 0.55f), ("legFL.Z", 1.02f), ("legFL.p", -1.0f)).At(0.60f, ("legFL.Y", 0.50f), ("legFL.Z", 1.00f)).At(0.86f, ("legFL.X", -0.12f), ("legFL.Y", 0.45f), ("legFL.Z", 0.25f), ("legFL.p", -0.3f), ("Pitch", 0)).At(1.02f, ("legFL.X", 0), ("legFL.Y", 0), ("legFL.Z", 0), ("legFL.p", 0)).Home(1.15f))),
            // Both front legs come down like hooks.
            ("Attack2", () => Once("Attack2", 1.55f, 0.68f, new Score(this)
                .At(0.08f, ("legF*.X", 0), ("legF*.Y", 0), ("legF*.Z", 0), ("legF*.p", 0)).At(0.46f, ("Y", 0.02f), ("Z", -0.22f), ("Pitch", -0.32f), ("Head.p", 0.10f), ("Shears.Open", 0.65f), ("legF*.X", 0.05f), ("legF*.Y", 1.75f), ("legF*.Z", 0.35f), ("legF*.p", -1.1f), ("tail.p", 0.03f))
                .At(0.68f, ("Y", -0.30f), ("Z", 0.18f), ("Pitch", 0.14f), ("legF*.X", -0.45f), ("legF*.Y", 0.40f), ("legF*.Z", 0.78f), ("legF*.p", -0.6f), ("tail.p", -0.04f)).At(0.80f, ("legF*.Y", 0.34f), ("legF*.Z", 0.72f), ("Shears.Open", 0.1f)).At(1.15f, ("Pitch", 0), ("Y", -0.12f), ("legF*.X", -0.05f), ("legF*.Y", 0.40f), ("legF*.Z", 0.16f), ("legF*.p", -0.2f)).At(1.34f, ("legF*.X", 0), ("legF*.Y", 0), ("legF*.Z", 0), ("legF*.p", 0)).Home(1.55f))),
            // Too close to throw: brings the cup down on whoever stands before it, and the glob bursts.
            ("Attack3", () => Once("Attack3", 2.1f, 0.74f, new Score(this)
                .At(0.40f, ("Y", -0.20f), ("Z", -0.20f), ("Pitch", -0.18f), ("tail.p", -0.13f), ("Glob.Size", 0.18f), ("Cup.Open", 0), ("Shears.Open", 0.4f)).At(0.70f, ("Y", -0.26f), ("Z", 0.10f), ("Pitch", 0.34f), ("Head.p", 0.15f), ("tail.p", 0.135f), ("Cup.Open", 0.35f), ("Glob.Size", 0.18f)).At(0.80f, ("Glob.Size", -0.80f), ("Cup.Open", 0.55f)).At(0.96f, ("tail.p", 0.145f), ("Pitch", 0.34f), ("Y", -0.26f))
                .At(1.35f, ("Y", -0.18f), ("Z", 0), ("Pitch", 0), ("Head.p", -0.05f), ("tail.p", -0.03f), ("Glob.Size", -0.75f), ("Cup.Open", -0.12f)).At(1.85f, ("Glob.Size", 0.06f)).Home(2.1f))),
            // Lowers itself between its knees.
            ("Eat", () => Stay("Eat", 2.4f, (t, s) =>
            {
                foreach (var (n, v) in Feet(0.50f)) s.Add(n, v);
                s["Y"] -= 1.26f; s["Pitch"] += 0.16f; s["Head.p"] += 0.22f + 0.08f * Wave(t * 4); s["Head.y"] += 0.14f * MathF.Sin(t * MathF.Tau); s["Shears.Open"] += 0.15f + 0.24f * MathF.Sin(t * MathF.Tau * 4);
                s["Abdomen.p"] += 0.05f * MathF.Sin(t * MathF.Tau * 2); s["tail.p"] -= 0.02f; s["Glob.Size"] += 0.04f * MathF.Sin(t * MathF.Tau * 2); s.Add("Feeler*.p", -0.45f + 0.12f * MathF.Sin(t * MathF.Tau * 3));
            })),
            ("Hit", () => Once("Hit", 0.75f, null, new Score(this).At(0.08f, ("Z", -0.24f), ("Pitch", -0.15f), ("Head.p", 0.25f), ("Shears.Open", 0.5f), ("Glob.Size", 0.12f)).At(0.26f, ("Z", -0.24f), ("Pitch", 0.05f), ("Y", -0.20f), ("Shears.Open", 0.6f), ("Glob.Size", -0.10f)).Home(0.75f))),
            ("HitBack", () => Once("HitBack", 0.75f, null, new Score(this).At(0.08f, ("Z", 0.24f), ("Pitch", 0.14f), ("Head.p", -0.28f), ("Shears.Open", 0.5f), ("Glob.Size", 0.12f)).At(0.26f, ("Z", 0.24f), ("Pitch", -0.04f), ("Y", -0.20f), ("Shears.Open", 0.6f), ("Glob.Size", -0.10f)).Home(0.75f))),
            ("HitLeft", () => SideStilts("HitLeft", 1)), ("HitRight", () => SideStilts("HitRight", -1)),
            // Nearly falls off its stilts, and catches itself.
            ("Stagger", () => Once("Stagger", 1.9f, null, new Score(this)
                .At(0.14f, ("X", -0.20f), ("Z", -0.18f), ("Pitch", -0.14f), ("Roll", 0.16f), ("Head.p", 0.2f), ("Shears.Open", 0.6f), ("Glob.Size", -0.15f)).Step("legMR", 0.10f, 0.36f, -0.42f, -0.10f, 0.35f).Step("legBR", 0.24f, 0.50f, -0.32f, -0.30f, 0.35f).Step("legBL", 0.42f, 0.66f, -0.10f, -0.32f, 0.35f)
                .At(0.52f, ("X", -0.26f), ("Z", -0.24f), ("Pitch", 0.08f), ("Roll", -0.12f), ("Y", -0.42f), ("Head.y", 0.3f)).At(0.95f, ("X", 0.06f), ("Z", -0.12f), ("Pitch", 0.02f), ("Roll", 0.07f), ("Y", -0.26f), ("Head.y", -0.25f))
                .Step("legMR", 0.92f, 1.18f, 0, 0, 0.30f).Step("legBR", 1.12f, 1.38f, 0, 0, 0.30f).Step("legBL", 1.32f, 1.58f, 0, 0, 0.30f).At(1.40f, ("X", 0.02f), ("Z", -0.03f), ("Roll", 0), ("Y", -0.10f), ("Head.y", 0)).Home(1.9f))),
            ("Jump", () => Once("Jump", 0.75f, 0.42f, new Score(this).At(0.28f, [("Y", -0.35f), ("Pitch", 0), ("tail.p", 0.05f), .. Feet(0)]).At(0.44f, [("Y", 0.10f), ("Pitch", -0.06f), .. Feet(0)]).At(0.75f, [.. air, ("Y", 0.20f)]))),
            ("Fall", () => Make("Fall", true, 1.2f, default, null, t =>
            {
                var s = _ready.Copy();
                foreach (var (n, v) in air) s.Add(n, v);
                s["Y"] += 0.20f; s["Roll"] += 0.05f * Wave(t); s["Pitch"] += 0.04f * Wave(t + 0.25f); s["Glob.Size"] += 0.05f * Wave(t * 2);
                for (int i = 0; i < 6; i++) { s[_rig.Legs[i] + ".Y"] += 0.12f * Wave(t * 2 + i / 6f); s[_rig.Legs[i] + ".Z"] += 0.10f * Wave(t * 2 + i / 6f + 0.25f); }
                return s;
            }, (_, _) => [], false, new(0, -5, 0))),
            ("Land", () => Once("Land", 1.0f, 0.08f, new Score(this).At(0, [.. air, ("Y", 0.20f)]).At(0.08f, [.. Feet(0), ("Y", 0.02f)]).At(0.30f, ("Y", -0.33f), ("Pitch", 0.05f), ("Shears.Open", 0.5f), ("Glob.Size", -0.12f)).At(0.62f, ("Y", -0.10f), ("Glob.Size", 0.08f)).Home(1.0f))),
            // Sets its feet farther out, three by three, and lets itself down between them.
            ("LieDown", () => Once("LieDown", 2.6f, null, StepOut(StepOut(new Score(this), FirstThree, 0.05f, 0.42f, wide, 0.30f), OtherThree, 0.60f, 0.42f, wide, 0.30f).At(1.2f, ("Y", -0.45f), ("Pitch", 0.03f)).At(2.4f, rest).At(2.6f, rest))),
            ("Sleep", () => Stay("Sleep", 5.0f, (t, s) => { foreach (var (n, v) in down) s.Add(n, v); float breath = 0.5f - 0.5f * Wave(t); s["Y"] += 0.020f * breath; s["Abdomen.p"] += 0.03f * breath; s["Glob.Size"] += 0.06f * breath; s["Cup.Open"] += 0.05f * breath; s["tail.p"] += 0.008f * breath; }, true)),
            ("WakeUp", () => Once("WakeUp", 2.2f, null, StepOut(StepOut(new Score(this).At(0, down).At(0.30f, ("Head.p", -0.12f), ("Shears.Open", 0.3f), ("Y", -1.58f)).At(1.05f, ("Y", -0.35f), ("Pitch", -0.05f), ("Head.y", 0.2f), ("Glob.Size", 0.10f)), FirstThree, 0.95f, 0.36f, 0, 0.30f, wide), OtherThree, 1.45f, 0.36f, 0, 0.30f, wide).At(1.6f, ("Head.y", -0.15f), ("Y", -0.05f)).Home(2.2f))),
            // Its knees give way, one side first; the glob runs out over the ground.
            ("Death", () => Once("Death", 2.9f, null, new Score(this)
                .At(0.18f, [("Pitch", -0.18f), ("Y", 0.04f), ("Roll", 0), ("Shears.Open", 0.7f), ("Limp", 0), ("tail.p", -0.05f), ("Glob.Size", 0.15f), ("Cup.Open", 0.1f), .. Feet(0, 0, 0.02f)]).At(0.60f, [("Roll", -0.24f), ("Pitch", 0.10f), ("Y", -0.60f), ("X", 0.10f), .. Feet(0.16f, 0, 0.02f)])
                .At(1.05f, [("Y", -1.55f), ("Roll", -0.10f), ("Pitch", 0.12f), ("Limp", 0.35f), ("Head.p", -0.1f), .. Feet(0.52f, 0, 0.02f)]).At(1.18f, ("Y", -1.52f), ("Roll", 0.05f)).At(1.35f, ("Y", -1.64f), ("Limp", 0.85f), ("Glob.Size", -0.10f)).At(2.0f, ("Glob.Size", -0.62f), ("Cup.Open", 0.40f), ("Limp", 1))
                .At(2.3f, [("Shears.Open", 0.1f), ("Head.p", 0.05f), ("Head.r", 0.2f), .. Feet(0.62f, 0, 0.02f)]).At(2.9f, ("Glob.Size", -0.72f)))),
            // Thrown onto its back, and the legs fold over it like those of a dead spider.
            ("Death2", () => Once("Death2", 3.1f, null, new Score(this)
                .At(0.18f, [("Roll", 0.10f), ("X", -0.10f), ("Y", 0.05f), ("Pitch", -0.05f), ("Shears.Open", 0.7f), ("Limp", 0), ("Glob.Size", 0.15f), ("Cup.Open", 0.1f), .. Feet(0)]).At(0.50f, [("Roll", 0.85f), ("X", -0.40f), ("Y", 0.10f), .. Feet(-0.05f, 0.10f, 1)]).At(0.82f, [("Roll", 2.1f), ("X", -0.75f), ("Y", -0.65f), ("Limp", 0.6f), .. Feet(-0.05f, 0.10f, 1)])
                .At(1.06f, ("Roll", 3.02f), ("Y", -1.70f), ("Limp", 0.95f)).At(1.20f, ("Roll", 3.22f), ("Glob.Size", 0)).At(1.36f, ("Roll", 3.12f)).At(1.50f, [.. Feet(-0.15f, 0.10f, 1)]).At(1.9f, ("Glob.Size", -0.65f), ("Cup.Open", 0.40f), ("Limp", 1)).At(2.5f, [.. Feet(-1.60f, 0.50f, 1), ("Shears.Open", 0.1f)]).At(2.7f, [.. Feet(-1.45f, 0.44f, 1)]).At(3.1f, [.. Feet(-1.55f, 0.50f, 1), ("Glob.Size", -0.74f)]),
                (t, s) => { float on = Within(t, 1.1f, 2.5f, 0.35f), fold = Geo.Smooth(1.5f, 2.5f, t); for (int i = 0; i < 6; i++) { s[_rig.Legs[i] + ".X"] += Astray[i].X * fold; s[_rig.Legs[i] + ".Y"] += Astray[i].Y * fold; s[_rig.Legs[i] + ".Z"] += Astray[i].Z * fold; s[_rig.Legs[i] + ".Y"] += 0.10f * on * MathF.Sin(t * 17 + i * 1.9f); s[_rig.Legs[i] + ".Z"] += 0.10f * on * MathF.Sin(t * 14 + i * 2.6f); } })),
        ];
    }

    /// <summary>No two dead legs lie alike.</summary>
    private static readonly Vector3[] Astray = [new(0.30f, 0.10f, 0.28f), new(-0.22f, 0.24f, 0.34f), new(0.42f, 0.05f, -0.18f), new(-0.40f, 0.18f, -0.10f), new(0.10f, -0.06f, -0.38f), new(-0.16f, 0.22f, 0.20f)];

    private Clip SideStilts(string name, float side) => Once(name, 0.8f, null, new Score(this)
        .At(0.09f, ("X", -0.24f * side), ("Roll", 0.13f * side), ("Head.y", 0.35f * side), ("Shears.Open", 0.5f), ("Glob.Size", 0.12f)).At(0.28f, ("X", -0.24f * side), ("Roll", -0.05f * side), ("Y", -0.22f), ("Head.y", -0.2f * side), ("Shears.Open", 0.6f), ("Glob.Size", -0.10f)).Home(0.8f));
}

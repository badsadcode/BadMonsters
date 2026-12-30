namespace BadMonsters.Core.Bodies;

/// <summary>
/// A tank on six short pillars. It is heavy: everything starts slowly and rolls on. The fire in its belly breathes with it, and
/// swells before it breathes out; then the plates of its back lift to let the heat off. When it dies, that fire gets out.
/// </summary>
internal sealed partial class AlienMoves
{
    private const float ScorcherLeg = 1.98f;

    /// <summary>The belly fills and empties, the plates of the back ride on it, the chimneys twitch.</summary>
    private static void Smoulder(float t, Stance s, int breaths = 2)
    {
        float turn = t * MathF.Tau, breath = MathF.Sin(turn * breaths);
        s["Y"] += 0.014f * breath; s["Belly.Size"] += 0.022f * breath; Vent(s, 0.03f + 0.03f * MathF.Sin(turn * breaths - 0.5f));
        s["Head.p"] += 0.035f * MathF.Sin(turn * breaths - 0.7f); s["Shears.Open"] += 0.08f + 0.05f * MathF.Sin(turn * breaths + 1);
        s["HornL.p"] += 0.025f * MathF.Sin(turn * breaths + 0.6f); s["HornR.p"] += 0.025f * MathF.Sin(turn * breaths + 1.4f);
    }

    /// <summary>Lifts the plates of the back off the fire: 0 shut, 1 as far as they go.</summary>
    private static void Vent(Stance s, float by) { s.Add("Shell*.p", 0.34f * by); s.Add("Shell*.y", -0.40f * by); s.Add("Shell*.r", 0.42f * by); }
    private static (string, float)[] Vents(float by) => [("Shell*.p", 0.34f * by), ("Shell*.y", -0.40f * by), ("Shell*.r", 0.42f * by)];

    /// <param name="bob">How far it goes up and down with each three legs.</param>
    private static Gait Trundle(float cycle, float stand, float step, float lift, float bob, float low, Action<float, Stance>? more = null) => new(cycle, stand, step, lift, Tripods, (t, s) =>
    {
        float turn = t * MathF.Tau, twice = 2 * (t - stand / 2);
        s["Y"] += low - bob * Wave(twice); s["Pitch"] += bob * 0.45f * MathF.Sin(twice * MathF.Tau); s["Roll"] += (0.012f + bob * 0.8f) * Wave(t - stand / 2); s["X"] += 0.020f * MathF.Sin(turn); s["Yaw"] += 0.030f * MathF.Sin(turn);
        s["Head.y"] -= 0.05f * MathF.Sin(turn); s["Head.p"] += 0.04f * Wave(twice + 0.2f); s["Abdomen.y"] += 0.04f * MathF.Sin(turn + 0.8f); s["Abdomen.p"] += bob * 0.7f * Wave(twice - 0.15f); s["Shears.Open"] += 0.08f;
        // The tank slaps against its plates at every step.
        s["Belly.Size"] += bob * 0.5f * Wave(twice - 0.1f); Vent(s, 0.04f + bob * 0.9f * (1 + Wave(twice - 0.2f))); s.Add("Horn*.p", 0.03f * Wave(twice - 0.25f));
        more?.Invoke(t, s);
    }) { Tip = 0.2f };

    /// <summary>What the fire does to it while it streams out: pushed back, shaking, sinking in as the tank empties and fills.</summary>
    private static void Stream(float seconds, Stance s, float on)
    {
        s["Z"] += 0.012f * MathF.Sin(seconds * 46) * on; s["Head.r"] += 0.025f * MathF.Sin(seconds * 53) * on; s["Snout.p"] += 0.025f * MathF.Sin(seconds * 61) * on; s["Belly.Size"] += 0.022f * MathF.Sin(seconds * 38) * on; s.Add("Horn*.p", 0.04f * MathF.Sin(seconds * 42) * on);
    }

    private (string, Func<Clip>)[] ScorcherMoves()
    {
        (string, float)[] rest = [("Y", -0.23f), ("Pitch", 0.01f), ("Head.p", 0.14f), ("Shears.Open", -0.05f), ("Belly.Size", -0.04f)];
        (string, float)[] down = [.. rest, .. Feet(0.30f)];
        (string, float)[] air = [.. Feet(-0.06f, 0.14f, 1), ("Pitch", -0.06f), ("Shears.Open", 0.4f), .. Vents(0.35f)];
        // Braced to breathe: low, feet wide, muzzle ahead.
        (string, float)[] brace = [("Y", -0.11f), ("Z", -0.05f), ("Pitch", -0.03f), ("Head.p", 0.03f), ("Shears.Open", 0.55f), ("Belly.Size", 0.03f), ("Horn*.p", -0.10f), .. Vents(0.75f)];
        return
        [
            ("Idle", () => Stay("Idle", 3.8f, (t, s) =>
            {
                Smoulder(t, s);
                float look = Within(t, 0.08f, 0.38f, 0.09f) - Within(t, 0.55f, 0.85f, 0.09f);
                s["Head.y"] += 0.20f * look; s["Yaw"] += 0.025f * look; Tap(t, s, "legFL", 0.42f, 0.09f, 0.09f);
            })),
            // Lets off heat: the back opens, the chimneys shake, it settles with a sigh.
            ("Idle2", () => Stay("Idle2", 5.0f, (t, s) =>
            {
                Smoulder(t, s, 3);
                float full = Within(t, 0.08f, 0.40f, 0.18f), off = Within(t, 0.32f, 0.78f, 0.12f), shake = Within(t, 0.34f, 0.66f, 0.08f);
                s["Belly.Size"] += 0.06f * full; s["Y"] += 0.05f * full - 0.05f * off; s["Pitch"] -= 0.05f * off; Vent(s, 0.95f * off + 0.05f * shake * MathF.Sin(t * MathF.Tau * 50)); s["Head.p"] += 0.14f * off;
                s.Add("Horn*.p", 0.05f * shake * MathF.Sin(t * MathF.Tau * 55)); s.Add("Horn*.r", 0.03f * shake * MathF.Sin(t * MathF.Tau * 45));
            })),
            // Coughs, and scrapes the soot off its muzzle with a front leg.
            ("Idle3", () => Stay("Idle3", 4.4f, (t, s) =>
            {
                Smoulder(t, s);
                foreach (float at in (float[])[0.08f, 0.19f]) { float cough = Geo.Smooth(at, at + 0.02f, t) * Geo.Smooth(at + 0.09f, at + 0.03f, t); s["Head.p"] += 0.20f * cough; s["Z"] -= 0.05f * cough; s["Belly.Size"] -= 0.05f * cough; s["Shears.Open"] += 0.4f * cough; }
                float on = Within(t, 0.34f, 0.86f, 0.11f), rub = MathF.Sin(t * MathF.Tau * 5) * Within(t, 0.46f, 0.76f, 0.07f);
                s["legFL.X"] -= 0.62f * on; s["legFL.Y"] += (0.62f + 0.09f * rub) * on; s["legFL.Z"] += (0.28f + 0.10f * rub) * on; s["legFL.p"] -= 0.6f * on;
                s["Roll"] -= 0.04f * on; s["Head.y"] += 0.24f * on; s["Head.p"] += (0.10f + 0.05f * rub) * on; s["Head.r"] += 0.12f * on;
            })),
            ("Walk", () => Go("Walk", Trundle(0.82f, 0.62f, 0.82f, 0.20f, 0.020f, -0.02f))),
            ("Run", () => Go("Run", Trundle(0.42f, 0.42f, 1.22f, 0.28f, 0.050f, -0.05f, (t, s) => { s["Pitch"] += 0.03f; s["Head.p"] -= 0.05f; s["Shears.Open"] += 0.15f; s.Add("Horn*.p", -0.08f); }))),
            ("Sprint", () => Go("Sprint", Trundle(0.37f, 0.38f, 1.26f, 0.30f, 0.058f, -0.06f, (t, s) => { s["Pitch"] += 0.05f; s["Head.p"] += 0.02f; s["Shears.Open"] += 0.35f; Vent(s, 0.25f); s.Add("Horn*.p", -0.14f); }))),
            ("Sneak", () => Go("Sneak", Trundle(1.7f, 0.70f, 0.60f, 0.16f, 0.010f, -0.12f, (t, s) => { s["Head.y"] += 0.15f * Wave(t); s["Shears.Open"] -= 0.06f; s["Belly.Size"] -= 0.03f; }))),
            ("WalkBack", () => Go("WalkBack", Trundle(0.84f, 0.62f, 0.72f, 0.20f, 0.020f, -0.03f, (_, s) => { s["Shears.Open"] += 0.2f; s["Pitch"] -= 0.02f; }) with { Heading = 180 })),
            ("WalkLeft", () => Go("WalkLeft", Trundle(0.80f, 0.62f, 0.54f, 0.20f, 0.018f, -0.03f, (_, s) => s["Roll"] -= 0.03f) with { Heading = 90 })),
            ("WalkRight", () => Go("WalkRight", Trundle(0.80f, 0.62f, 0.54f, 0.20f, 0.018f, -0.03f, (_, s) => s["Roll"] += 0.03f) with { Heading = -90 })),
            // Somebody between its hooks: held low before the muzzle, pulled along in jolts.
            ("Drag", () => Go("Drag", Trundle(0.90f, 0.64f, 0.86f, 0.22f, 0.028f, -0.06f, (t, s) =>
            {
                s["Pitch"] += 0.02f; s["Head.p"] += 0.16f + 0.07f * Wave(2 * t); s["Head.y"] += 0.09f * MathF.Sin(t * MathF.Tau); s["Shears.Open"] += 0.10f; s["Yaw"] += 0.02f * MathF.Sin(t * MathF.Tau);
            }))),
            ("TurnLeft", () => Turning("TurnLeft", 1, 0.74f, 0.62f, 0.52f, 0.19f, Tripods, (t, s) => { s["Head.y"] += 0.24f; s["Abdomen.y"] -= 0.08f; s["Y"] -= 0.03f + 0.014f * Wave(2 * t); Vent(s, 0.05f); })),
            ("TurnRight", () => Turning("TurnRight", -1, 0.74f, 0.62f, 0.52f, 0.19f, Tripods, (t, s) => { s["Head.y"] -= 0.24f; s["Abdomen.y"] += 0.08f; s["Y"] -= 0.03f + 0.014f * Wave(2 * t); Vent(s, 0.05f); })),
            ("Notice", () => Once("Notice", 1.2f, null, new Score(this)
                .At(0.14f, ("Y", -0.07f), ("Head.y", 0.26f), ("Shears.Open", 0)).At(0.36f, [("Y", 0.09f), ("Pitch", -0.13f), ("Head.y", 0), ("Head.p", -0.08f), ("Shears.Open", 0.55f), ("Belly.Size", 0.05f), ("Horn*.p", 0.12f), .. Vents(0.4f)])
                .At(0.80f, [("Y", 0.07f), ("Pitch", -0.10f), ("Head.p", -0.05f), ("Shears.Open", 0.45f), .. Vents(0.3f)]).Home(1.2f))),
            // Rears up, throws its back open and burns out of every gap.
            ("Roar", () => Once("Roar", 2.4f, 0.66f, new Score(this)
                .At(0.42f, [("Y", -0.17f), ("Z", -0.08f), ("Pitch", 0.05f), ("Head.p", 0.12f), ("Shears.Open", -0.05f), ("Belly.Size", 0.09f), .. Vents(0)])
                .At(0.72f, [("Y", 0.13f), ("Z", -0.10f), ("Pitch", -0.30f), ("Head.p", 0.02f), ("Shears.Open", 0.85f), ("Belly.Size", 0.11f), ("Horn*.p", 0.16f), ("Abdomen.p", 0.12f), .. Vents(1.25f)])
                .At(1.65f, [("Y", 0.10f), ("Z", -0.10f), ("Pitch", -0.26f), ("Head.p", 0.03f), ("Shears.Open", 0.75f), ("Belly.Size", 0.04f), .. Vents(1.1f)]).Home(2.4f),
                (t, s) => { float on = Within(t, 0.62f, 1.8f); Stream(t, s, on); s["Yaw"] += 0.05f * MathF.Sin(t * 7) * on; s["Shears.Open"] += 0.07f * MathF.Sin(t * 58) * on; })),
            // Paws the ground like a bull, and lets a flame show.
            ("Threaten", () => Once("Threaten", 2.3f, null, new Score(this)
                .At(0.26f, [("Y", -0.09f), ("Pitch", 0.05f), ("Head.p", 0.10f), ("Shears.Open", 0.45f), ("legFR.Y", 0), ("legFR.Z", 0), .. Vents(0.45f)]).At(0.48f, ("legFR.Y", 0.26f), ("legFR.Z", 0.24f)).At(0.62f, ("legFR.Y", 0.05f), ("legFR.Z", 0.22f)).At(0.84f, ("legFR.Y", 0.05f), ("legFR.Z", -0.26f)).At(1.02f, ("legFR.Y", 0.26f), ("legFR.Z", 0.20f)).At(1.14f, ("legFR.Y", 0.05f), ("legFR.Z", 0.22f)).At(1.36f, ("legFR.Y", 0.05f), ("legFR.Z", -0.26f)).At(1.54f, ("legFR.Y", 0.12f), ("legFR.Z", -0.08f)).At(1.66f, ("legFR.Y", 0), ("legFR.Z", 0), ("Pitch", 0.03f), ("Head.p", 0.10f))
                .At(1.80f, [("Head.p", -0.10f), ("Z", 0.12f), ("Shears.Open", 0.75f), ("Belly.Size", -0.03f), .. Vents(0.7f)]).Home(2.3f), (t, s) => { float on = Within(t, 0.1f, 2.0f, 0.3f); s["Head.y"] += 0.10f * MathF.Sin(t * 6) * on; s.Add("Horn*.p", 0.03f * MathF.Sin(t * 40) * on); })),
            // One burst of flame: draws in, and out it comes at the contact.
            ("Attack", () => Once("Attack", 1.25f, 0.46f, new Score(this)
                .At(0.34f, [("Z", -0.17f), ("Y", -0.05f), ("Pitch", -0.11f), ("Head.p", -0.02f), ("Shears.Open", 0.15f), ("Belly.Size", 0.11f), ("Horn*.p", 0.10f), .. Vents(0.15f)]).At(0.47f, [("Z", 0.16f), ("Y", -0.09f), ("Pitch", 0.03f), ("Head.p", 0.02f), ("Shears.Open", 0.80f), ("Belly.Size", 0.02f), ("Horn*.p", -0.12f), .. Vents(0.9f)])
                .At(0.80f, [("Z", 0.04f), ("Y", -0.08f), ("Pitch", 0), ("Shears.Open", 0.60f), ("Belly.Size", -0.05f), .. Vents(0.7f)]).Home(1.25f), (t, s) => Stream(t, s, Within(t, 0.44f, 0.90f, 0.08f)))),
            // Rams with its head, and the hooks close.
            ("Attack2", () => Once("Attack2", 1.1f, 0.44f, new Score(this)
                .At(0.26f, ("Z", -0.28f), ("Y", -0.08f), ("Pitch", 0.02f), ("Head.p", 0.16f), ("Shears.Open", 0.70f)).At(0.44f, ("Z", 0.42f), ("Y", -0.06f), ("Pitch", -0.02f), ("Head.p", 0.02f), ("Shears.Open", 0.80f)).At(0.50f, ("Shears.Open", -0.08f)).At(0.62f, ("Z", 0.34f), ("Pitch", -0.14f), ("Y", 0.02f), ("Head.p", -0.20f)).Home(1.1f))),
            // Rears up and comes down on both front feet.
            ("Attack3", () => Once("Attack3", 1.5f, 0.70f, new Score(this)
                .At(0.08f, ("legF*.X", 0), ("legF*.Y", 0), ("legF*.Z", 0), ("legF*.p", 0)).At(0.46f, [("Y", 0.10f), ("Z", -0.20f), ("Pitch", -0.36f), ("Head.p", 0.12f), ("Shears.Open", 0.6f), ("Belly.Size", 0.05f), ("legF*.X", -0.05f), ("legF*.Y", 0.95f), ("legF*.Z", 0.20f), ("legF*.p", -0.5f), .. Vents(0.4f)])
                .At(0.70f, ("Y", -0.13f), ("Z", 0.10f), ("Pitch", 0.05f), ("Head.p", 0.05f), ("legF*.X", -0.05f), ("legF*.Y", 0), ("legF*.Z", 0.22f), ("legF*.p", 0)).At(0.78f, Vents(0.9f)).At(1.02f, ("legF*.Y", 0), ("legF*.X", -0.05f), ("legF*.Z", 0.22f), ("Y", -0.07f)).At(1.16f, ("legF*.Y", 0.11f)).At(1.30f, ("legF*.X", 0), ("legF*.Y", 0), ("legF*.Z", 0)).Home(1.5f))),
            // Its breath in three parts: draws in and braces, breathes as long as the game wants, and burns out.
            ("FireStart", () => Once("FireStart", 0.9f, 0.80f, new Score(this)
                .At(0.50f, [("Y", -0.03f), ("Z", -0.15f), ("Pitch", -0.13f), ("Head.p", -0.03f), ("Shears.Open", 0.10f), ("Belly.Size", 0.12f), ("Horn*.p", 0.10f), .. Vents(0.10f)]).At(0.9f, brace), (t, s) => Stream(t, s, Geo.Smooth(0.72f, 0.90f, t) * 0.8f))),
            ("Fire", () => Stay("Fire", 1.7f, (t, s) =>
            {
                foreach (var (n, v) in brace) foreach (var (m, w) in Stance.Sides(n, v)) s[m] += w;
                // From side to side over whatever stands before it.
                float sweep = MathF.Sin(t * MathF.Tau);
                s["Head.y"] += 0.26f * sweep; s["Yaw"] += 0.07f * sweep; s["Snout.y"] += 0.10f * MathF.Sin(t * MathF.Tau + 0.3f); s["Head.p"] += 0.03f * Wave(t * 2); s["Y"] += 0.010f * Wave(t * 2);
                // Whole numbers of shakes, so that the loop closes.
                float Shake(int times) => MathF.Sin(t * MathF.Tau * times);
                s["Z"] += 0.010f * Shake(12); s["Head.r"] += 0.022f * Shake(14); s["Snout.p"] += 0.022f * Shake(16); s["Belly.Size"] += 0.020f * Shake(10); s.Add("Horn*.p", 0.035f * Shake(11)); Vent(s, 0.06f * Shake(13));
            })),
            ("FireEnd", () => Once("FireEnd", 1.1f, null, new Score(this).At(0, brace).At(0.22f, [("Head.p", 0.16f), ("Shears.Open", 0.25f), ("Belly.Size", -0.08f), ("Z", 0.02f), .. Vents(0.6f)]).At(0.60f, [("Y", -0.05f), ("Head.p", 0.08f), ("Belly.Size", -0.03f), .. Vents(0.25f)]).Home(1.1f), (t, s) => Stream(t, s, Geo.Smooth(0.20f, 0, t) * 0.8f))),
            ("Eat", () => Stay("Eat", 2.0f, (t, s) =>
            {
                s["Y"] -= 0.10f; s["Pitch"] += 0.06f; s["Head.p"] += 0.16f + 0.06f * Wave(t * 4); s["Head.y"] += 0.12f * MathF.Sin(t * MathF.Tau); s["Shears.Open"] += 0.22f + 0.24f * MathF.Sin(t * MathF.Tau * 4); s["Head.r"] += 0.07f * Wave(t * 2);
                s["Belly.Size"] += 0.025f * MathF.Sin(t * MathF.Tau * 2); Vent(s, 0.06f + 0.05f * MathF.Sin(t * MathF.Tau * 2 - 0.6f));
            })),
            ("Hit", () => Once("Hit", 0.65f, null, new Score(this).At(0.07f, [("Z", -0.15f), ("Pitch", -0.10f), ("Head.p", 0.20f), ("Shears.Open", 0.5f), .. Vents(0.5f)]).At(0.22f, ("Z", -0.16f), ("Pitch", 0.03f), ("Y", -0.10f), ("Shears.Open", 0.6f)).Home(0.65f))),
            ("HitBack", () => Once("HitBack", 0.65f, null, new Score(this).At(0.07f, [("Z", 0.15f), ("Pitch", 0.08f), ("Head.p", -0.16f), ("Shears.Open", 0.5f), .. Vents(0.5f)]).At(0.22f, ("Z", 0.16f), ("Pitch", -0.02f), ("Y", -0.10f), ("Shears.Open", 0.6f)).Home(0.65f))),
            ("HitLeft", () => SideTank("HitLeft", 1)), ("HitRight", () => SideTank("HitRight", -1)),
            // Its fire goes out for a moment, and it nearly falls over its own feet.
            ("Stagger", () => Once("Stagger", 1.8f, null, new Score(this)
                .At(0.13f, [("Z", -0.17f), ("X", -0.08f), ("Pitch", -0.15f), ("Roll", 0.09f), ("Head.p", 0.2f), ("Shears.Open", 0.6f), ("Belly.Size", 0.06f), .. Vents(0.9f)]).Step("legBL", 0.10f, 0.32f, 0.04f, -0.26f, 0.18f).Step("legBR", 0.22f, 0.44f, -0.10f, -0.26f, 0.18f).Step("legMR", 0.36f, 0.58f, -0.18f, -0.12f, 0.18f)
                .At(0.52f, ("Z", -0.24f), ("X", -0.14f), ("Pitch", 0.05f), ("Y", -0.17f), ("Roll", -0.07f), ("Head.y", 0.28f), ("Belly.Size", -0.05f)).At(0.90f, [("X", 0.05f), ("Z", -0.16f), ("Y", -0.13f), ("Roll", 0.05f), ("Head.y", -0.25f), .. Vents(0.3f)])
                .Step("legBL", 0.92f, 1.14f, 0, 0, 0.16f).Step("legMR", 1.08f, 1.30f, 0, 0, 0.16f).Step("legBR", 1.24f, 1.46f, 0, 0, 0.16f).At(1.32f, ("X", 0.02f), ("Z", -0.04f), ("Y", -0.05f), ("Roll", 0), ("Head.y", 0)).Home(1.8f))),
            ("Jump", () => Once("Jump", 0.7f, 0.40f, new Score(this).At(0.27f, [("Y", -0.19f), ("Pitch", 0), .. Feet(0), .. Vents(0)]).At(0.42f, [("Y", 0.14f), ("Pitch", -0.08f), .. Feet(0)]).At(0.70f, [.. air, ("Y", 0.10f)]))),
            ("Fall", () => Make("Fall", true, 1.0f, default, null, t =>
            {
                var s = _ready.Copy();
                foreach (var (n, v) in air) s.Add(n, v);
                s["Y"] += 0.10f; s["Roll"] += 0.05f * Wave(t); s["Pitch"] += 0.04f * Wave(t + 0.25f); s["Belly.Size"] += 0.03f * Wave(t * 2); Vent(s, 0.08f * MathF.Sin(t * MathF.Tau * 5));
                for (int i = 0; i < 6; i++) { s[_rig.Legs[i] + ".Y"] += 0.08f * Wave(t * 2 + i / 6f); s[_rig.Legs[i] + ".Z"] += 0.07f * Wave(t * 2 + i / 6f + 0.25f); }
                return s;
            }, (_, _) => [], false, new(0, -5, 0))),
            ("Land", () => Once("Land", 0.9f, 0.08f, new Score(this).At(0, [.. air, ("Y", 0.10f)]).At(0.08f, [.. Feet(0), ("Y", 0.02f)]).At(0.24f, [("Y", -0.20f), ("Pitch", 0.03f), ("Shears.Open", 0.5f), ("Belly.Size", 0.05f), .. Vents(0.8f)]).At(0.54f, ("Y", -0.06f), ("Belly.Size", -0.03f)).Home(0.9f))),
            ("LieDown", () => Once("LieDown", 2.0f, null, StepOut(StepOut(new Score(this), FirstThree, 0.05f, 0.34f, 0.30f, 0.16f), OtherThree, 0.50f, 0.34f, 0.30f, 0.16f).At(0.9f, ("Y", -0.08f), ("Pitch", 0.03f)).At(1.75f, rest).At(2.0f, rest))),
            ("Sleep", () => Stay("Sleep", 4.6f, (t, s) => { foreach (var (n, v) in down) s.Add(n, v); float breath = 0.5f - 0.5f * Wave(t); s["Y"] += 0.014f * breath; s["Belly.Size"] += 0.05f * breath; Vent(s, 0.16f * (0.5f - 0.5f * Wave(t - 0.08f))); s["Head.p"] -= 0.03f * breath; s.Add("Horn*.p", 0.03f * breath); }, true)),
            ("WakeUp", () => Once("WakeUp", 1.7f, null, StepOut(StepOut(new Score(this).At(0, down).At(0.24f, [("Head.p", -0.08f), ("Shears.Open", 0.4f), ("Y", -0.19f), ("Belly.Size", 0.06f), .. Vents(0.6f)]).At(0.72f, [("Y", 0.05f), ("Pitch", -0.05f), ("Head.y", 0.2f), .. Vents(0.1f)]), FirstThree, 0.70f, 0.28f, 0, 0.16f, 0.30f), OtherThree, 1.05f, 0.28f, 0, 0.16f, 0.30f).At(1.15f, ("Head.y", -0.15f), ("Y", 0)).Home(1.7f))),
            // The tank can hold it no longer: it swells in three beats, bursts at the contact, and what is left drops, burnt out, with its back torn open.
            ("Death", () => Once("Death", 2.8f, 1.02f, new Score(this)
                .At(0.14f, [("Pitch", -0.10f), ("Y", 0.02f), ("Roll", 0), ("Head.p", 0.15f), ("Head.r", 0), ("Shears.Open", 0.7f), ("Belly.Size", 0.10f), .. Vents(0.5f), .. Feet(0, 0, 0.02f)]).At(0.30f, [("Belly.Size", 0.05f), ("Y", -0.05f), ("Roll", 0.05f), .. Vents(0.4f)]).At(0.46f, [("Belly.Size", 0.17f), ("Y", 0.02f), .. Vents(0.8f)]).At(0.62f, [("Belly.Size", 0.11f), ("Y", -0.04f), ("Roll", -0.05f), .. Vents(0.7f)])
                .At(1.00f, [("Belly.Size", 0.32f), ("Y", 0.13f), ("Roll", 0), ("Pitch", -0.12f), ("Head.p", -0.15f), ("Shears.Open", 0.95f), .. Vents(1.2f), .. Feet(0, 0, 0.02f)])
                .At(1.07f, [("Belly.Size", -0.45f), .. Vents(2.4f)]).At(1.20f, [("Y", 0.30f), ("Pitch", 0.10f), ("Roll", 0.12f), .. Vents(2.7f), .. Feet(0.24f, 0.22f, 1)]).At(1.44f, [("Y", -0.12f), ("Pitch", 0.06f), ("Roll", 0.05f), .. Feet(0.34f, 0.05f, 1)])
                .At(1.56f, [("Y", -0.20f), ("Pitch", 0.02f), ("Head.p", 0.22f), .. Feet(0.40f, 0.03f, 1), .. Vents(2.0f)]).At(1.66f, ("Y", -0.16f)).At(1.80f, [("Y", -0.22f), ("Roll", 0.03f), .. Vents(2.2f)]).At(2.3f, [("Shears.Open", 0.15f), ("Head.r", 0.18f), ("Belly.Size", -0.55f), .. Vents(1.7f)]).At(2.8f, [("Belly.Size", -0.60f), .. Vents(1.6f)]),
                (t, s) => { float on = Geo.Smooth(0.10f, 0.95f, t) * Geo.Smooth(1.04f, 1.00f, t), fall = Geo.Smooth(1.05f, 1.5f, t); Stream(t, s, on * 1.3f); s["Roll"] += 0.03f * MathF.Sin(t * 31) * on; for (int i = 0; i < 6; i++) { s[_rig.Legs[i] + ".X"] += Astray[i].X * 0.5f * fall; s[_rig.Legs[i] + ".Z"] += Astray[i].Z * 0.8f * fall; } })),
            // Bursts on one side, and the blast throws it onto its back, where its chimneys break under it.
            ("Death2", () => Once("Death2", 3.0f, 0.62f, new Score(this)
                .At(0.16f, [("Pitch", 0.05f), ("Y", -0.10f), ("Roll", -0.10f), ("X", 0), ("Head.p", 0.15f), ("Shears.Open", 0.7f), ("Belly.Size", 0.10f), .. Vents(0.5f), .. Feet(0)]).At(0.60f, [("Belly.Size", 0.30f), ("Roll", -0.06f), ("Y", 0.02f), ("Pitch", 0), .. Vents(1.1f), .. Feet(0)])
                .At(0.68f, [("Belly.Size", -0.40f), .. Vents(1.6f)]).At(0.86f, [("Roll", 0.95f), ("X", -0.30f), ("Y", 0.50f), .. Feet(0.05f, 0.10f, 1)]).At(1.12f, [("Roll", 2.25f), ("X", -0.62f), ("Y", 0.40f), .. Vents(0.8f)]).At(1.34f, [("Roll", 2.98f), ("Y", -0.10f), ("Horn*.p", 0), .. Vents(0.3f)]).At(1.50f, ("Roll", 3.26f), ("Y", -0.36f), ("Horn*.p", -0.95f)).At(1.66f, [("Roll", 3.08f), ("Y", -0.40f), ("Horn*.p", -1.0f), .. Vents(0.2f), .. Feet(0.05f, 0.05f, 1)])
                .At(2.45f, [.. Feet(-0.62f, 0.22f, 1), ("Shears.Open", 0.1f), ("Belly.Size", -0.55f)]).At(2.65f, [.. Feet(-0.54f, 0.20f, 1)]).At(3.0f, [.. Feet(-0.60f, 0.22f, 1), ("Belly.Size", -0.60f)]),
                (t, s) => { float on = Within(t, 1.1f, 2.5f, 0.35f), fold = Geo.Smooth(1.5f, 2.5f, t), before = Geo.Smooth(0.1f, 0.5f, t) * Geo.Smooth(0.64f, 0.60f, t); Stream(t, s, before); for (int i = 0; i < 6; i++) { s[_rig.Legs[i] + ".X"] += Astray[i].X * 0.6f * fold; s[_rig.Legs[i] + ".Y"] += Astray[i].Y * 0.8f * fold; s[_rig.Legs[i] + ".Z"] += Astray[i].Z * 0.6f * fold; s[_rig.Legs[i] + ".Y"] += 0.07f * on * MathF.Sin(t * 17 + i * 1.9f); s[_rig.Legs[i] + ".Z"] += 0.07f * on * MathF.Sin(t * 14 + i * 2.6f); } })),
        ];
    }

    private Clip SideTank(string name, float side) => Once(name, 0.7f, null, new Score(this)
        .At(0.08f, [("X", -0.13f * side), ("Roll", 0.09f * side), ("Head.y", 0.28f * side), ("Shears.Open", 0.5f), .. Vents(0.5f)]).At(0.24f, ("X", -0.14f * side), ("Roll", -0.03f * side), ("Y", -0.10f), ("Head.y", -0.15f * side), ("Shears.Open", 0.6f)).Home(0.7f));
}

namespace BadMonsters.Core.Bodies;

/// <summary>
/// Tons on six pillars. Nothing about it is quick, except what it has already set in motion: it leans into a run and the plates
/// clap on its back at every step. It works with the shovel: digs under, throws up, sweeps aside. Shot at, it ducks behind it.
/// </summary>
internal sealed partial class AlienMoves
{
    private const float BruteBugLeg = 2.54f;

    /// <summary>The plates lift off each other, from the front to the rear: 0 as they lie, 1 wide open.</summary>
    private static void Plates(Stance s, float by) { s["Plate1.p"] += 0.10f * by; s["Plate2.p"] += 0.16f * by; s["Plate3.p"] += 0.22f * by; s["Plate4.p"] += 0.30f * by; }
    private static (string, float)[] Plates(float by) => [("Plate1.p", 0.10f * by), ("Plate2.p", 0.16f * by), ("Plate3.p", 0.22f * by), ("Plate4.p", 0.30f * by)];

    /// <summary>A breath goes through its plates like a wave.</summary>
    private static void Rumble(float t, Stance s, int breaths = 2)
    {
        float turn = t * MathF.Tau * breaths;
        s["Y"] += 0.022f * MathF.Sin(turn); s["Head.p"] += 0.025f * MathF.Sin(turn - 0.8f); s["Abdomen.p"] += 0.015f * MathF.Sin(turn - 1.2f); s["Shears.Open"] += 0.06f + 0.05f * MathF.Sin(turn + 1);
        for (int i = 1; i <= 4; i++) s[$"Plate{i}.p"] += 0.022f * (1 + MathF.Sin(turn - i * 0.5f));
    }

    /// <param name="bob">How far it goes up and down with each three legs.</param>
    private static Gait Lumber(float cycle, float stand, float step, float lift, float bob, float low, Action<float, Stance>? more = null) => new(cycle, stand, step, lift, Tripods, (t, s) =>
    {
        float turn = t * MathF.Tau, twice = 2 * (t - stand / 2);
        s["Y"] += low - bob * Wave(twice); s["Pitch"] += bob * 0.40f * MathF.Sin(twice * MathF.Tau); s["Roll"] += (0.015f + bob * 0.45f) * Wave(t - stand / 2); s["X"] += 0.045f * MathF.Sin(turn); s["Yaw"] += 0.025f * MathF.Sin(turn);
        s["Head.y"] -= 0.04f * MathF.Sin(turn); s["Head.p"] += 0.03f * Wave(twice + 0.2f); s["Abdomen.y"] += 0.035f * MathF.Sin(turn + 0.8f); s["Abdomen.p"] += bob * 0.35f * Wave(twice - 0.15f); s["Shears.Open"] += 0.06f;
        // The plates come down after the body does.
        for (int i = 1; i <= 4; i++) s[$"Plate{i}.p"] += (0.012f + bob * 0.42f) * (1 + Wave(twice - 0.18f - i * 0.05f));
        more?.Invoke(t, s);
    }) { Tip = 0.15f };

    private (string, Func<Clip>)[] BruteBugMoves()
    {
        (string, float)[] rest = [("Y", -0.50f), ("Pitch", 0.01f), ("Head.p", -0.30f), ("Shears.Open", -0.05f)];
        (string, float)[] down = [.. rest, .. Feet(0.24f)];
        (string, float)[] air = [.. Feet(-0.06f, 0.18f, 1), ("Pitch", -0.05f), ("Shears.Open", 0.4f), .. Plates(0.7f)];
        // Behind its shovel: low, blade in the ground, plates shut.
        (string, float)[] wall = [("Y", -0.30f), ("Z", -0.12f), ("Pitch", 0.03f), ("Head.p", 0.10f), ("Shears.Open", -0.08f), ("Abdomen.p", 0.03f), .. Plates(-0.12f)];
        // What an effort shakes.
        static void Strain(float t, Stance s, float on) { s["Head.r"] += 0.018f * MathF.Sin(t * 44) * on; s["Y"] += 0.008f * MathF.Sin(t * 51) * on; for (int i = 1; i <= 4; i++) s[$"Plate{i}.p"] += 0.03f * MathF.Sin(t * 47 + i * 1.7f) * on; }
        return
        [
            ("Idle", () => Stay("Idle", 4.4f, (t, s) =>
            {
                Rumble(t, s);
                float look = Within(t, 0.08f, 0.40f, 0.12f) - Within(t, 0.55f, 0.88f, 0.12f);
                s["Head.y"] += 0.16f * look; s["Yaw"] += 0.02f * look; s["Roll"] += 0.012f * look;
            })),
            // Shakes itself: dirt and bullets fall out from between the plates.
            ("Idle2", () => Stay("Idle2", 4.6f, (t, s) =>
            {
                Rumble(t, s);
                float on = Within(t, 0.24f, 0.62f, 0.10f), shake = MathF.Sin(t * MathF.Tau * 18) * on;
                s["Y"] -= 0.08f * on; s["Roll"] += 0.045f * shake; s["Head.y"] -= 0.08f * shake; s["Abdomen.y"] += 0.07f * MathF.Sin(t * MathF.Tau * 18 - 1) * on; Plates(s, 0.55f * on);
                for (int i = 1; i <= 4; i++) s[$"Plate{i}.r"] += 0.05f * MathF.Sin(t * MathF.Tau * 18 - i * 0.6f) * on;
            })),
            // Digs its shovel in, and turns over what it finds.
            ("Idle3", () => Stay("Idle3", 5.2f, (t, s) =>
            {
                Rumble(t, s);
                float dig = Within(t, 0.12f, 0.48f, 0.10f), toss = Within(t, 0.42f, 0.66f, 0.09f), push = Within(t, 0.24f, 0.46f, 0.09f);
                s["Y"] -= 0.20f * dig; s["Head.p"] += 0.14f * dig - 0.22f * toss; s["Pitch"] += 0.05f * dig - 0.05f * toss; s["Z"] += 0.22f * push - 0.08f * dig; s["Head.r"] += 0.12f * toss; s["Shears.Open"] += 0.3f * toss; Plates(s, 0.35f * push);
            })),
            ("Walk", () => Go("Walk", Lumber(1.16f, 0.64f, 1.04f, 0.24f, 0.028f, -0.03f))),
            ("Run", () => Go("Run", Lumber(0.60f, 0.45f, 1.46f, 0.32f, 0.060f, -0.08f, (t, s) => { s["Pitch"] += 0.03f; s["Head.p"] += 0.02f; s["Shears.Open"] += 0.1f; }))),
            // The charge: blade down over the ground, all of its weight behind it.
            ("Sprint", () => Go("Sprint", Lumber(0.52f, 0.41f, 1.52f, 0.34f, 0.070f, -0.14f, (t, s) => { s["Pitch"] += 0.05f; s["Head.p"] += 0.13f; s["Shears.Open"] += 0.3f; Plates(s, 0.15f); s["Abdomen.p"] -= 0.03f; }))),
            ("Sneak", () => Go("Sneak", Lumber(2.2f, 0.72f, 0.72f, 0.20f, 0.014f, -0.20f, (t, s) => { s["Head.y"] += 0.10f * Wave(t); s["Shears.Open"] -= 0.05f; }))),
            ("WalkBack", () => Go("WalkBack", Lumber(1.18f, 0.64f, 0.88f, 0.24f, 0.026f, -0.05f, (_, s) => { s["Shears.Open"] += 0.15f; s["Head.p"] += 0.05f; }) with { Heading = 180 })),
            ("WalkLeft", () => Go("WalkLeft", Lumber(1.10f, 0.64f, 0.66f, 0.24f, 0.024f, -0.05f, (_, s) => s["Roll"] -= 0.025f) with { Heading = 90 })),
            ("WalkRight", () => Go("WalkRight", Lumber(1.10f, 0.64f, 0.66f, 0.24f, 0.024f, -0.05f, (_, s) => s["Roll"] += 0.025f) with { Heading = -90 })),
            // Pushes something heavy along before its blade, in heaves.
            ("Drag", () => Go("Drag", Lumber(1.24f, 0.66f, 0.98f, 0.24f, 0.036f, -0.16f, (t, s) =>
            {
                s["Pitch"] += 0.03f; s["Head.p"] += 0.16f + 0.04f * Wave(2 * t); s["Z"] += 0.05f * Wave(2 * t + 0.2f); s["Head.r"] += 0.05f * MathF.Sin(t * MathF.Tau); s["Shears.Open"] += 0.05f; Plates(s, 0.14f * (1 + Wave(2 * t)));
            }))),
            ("TurnLeft", () => Turning("TurnLeft", 1, 1.05f, 0.64f, 0.42f, 0.22f, Tripods, (t, s) => { s["Head.y"] += 0.20f; s["Abdomen.y"] -= 0.06f; s["Y"] -= 0.05f + 0.020f * Wave(2 * t); Plates(s, 0.08f * (1 + Wave(2 * t - 0.2f))); })),
            ("TurnRight", () => Turning("TurnRight", -1, 1.05f, 0.64f, 0.42f, 0.22f, Tripods, (t, s) => { s["Head.y"] -= 0.20f; s["Abdomen.y"] += 0.06f; s["Y"] -= 0.05f + 0.020f * Wave(2 * t); Plates(s, 0.08f * (1 + Wave(2 * t - 0.2f))); })),
            ("Notice", () => Once("Notice", 1.6f, null, new Score(this)
                .At(0.22f, ("Y", -0.09f), ("Head.y", 0.22f), ("Head.p", 0.06f), ("Shears.Open", 0)).At(0.55f, [("Y", 0.10f), ("Pitch", -0.08f), ("Head.y", 0), ("Head.p", -0.16f), ("Shears.Open", 0.5f), .. Plates(0.5f)])
                .At(1.05f, [("Y", 0.08f), ("Pitch", -0.06f), ("Head.p", -0.12f), ("Shears.Open", 0.4f), .. Plates(0.35f)]).Home(1.6f))),
            // Heaves its front up, opens every plate and drops all of it with a crash.
            ("Roar", () => Once("Roar", 3.0f, 0.90f, new Score(this)
                .At(0.50f, [("Y", -0.24f), ("Z", -0.12f), ("Pitch", 0.04f), ("Head.p", 0.12f), ("Shears.Open", -0.05f), .. Plates(-0.1f)])
                .At(0.95f, [("Y", 0.14f), ("Z", -0.14f), ("Pitch", -0.22f), ("Head.p", -0.20f), ("Shears.Open", 0.85f), ("Abdomen.p", 0.08f), .. Plates(1.35f)])
                .At(1.95f, [("Y", 0.11f), ("Z", -0.14f), ("Pitch", -0.19f), ("Head.p", -0.16f), ("Shears.Open", 0.75f), .. Plates(1.2f)])
                .At(2.18f, [("Y", -0.22f), ("Z", 0), ("Pitch", 0.05f), ("Head.p", 0.10f), ("Shears.Open", 0.1f), .. Plates(-0.12f)]).At(2.42f, Plates(0.25f)).Home(3.0f),
                (t, s) => { float on = Within(t, 0.85f, 2.1f); Strain(t, s, on); s["Head.y"] += 0.10f * MathF.Sin(t * 6) * on; s["Shears.Open"] += 0.07f * MathF.Sin(t * 55) * on; })),
            // Slams its shovel on the ground, twice.
            ("Threaten", () => Once("Threaten", 2.6f, null, new Score(this)
                .At(0.38f, [("Y", 0.04f), ("Pitch", -0.08f), ("Head.p", -0.30f), ("Shears.Open", 0.5f), .. Plates(0.5f)]).At(0.56f, [("Y", -0.26f), ("Pitch", 0.07f), ("Head.p", 0.24f), .. Plates(-0.1f)]).At(0.68f, [("Y", -0.20f), ("Head.p", 0.14f), .. Plates(0.45f)])
                .At(1.10f, [("Y", 0.06f), ("Pitch", -0.09f), ("Head.p", -0.32f), .. Plates(0.6f)]).At(1.28f, [("Y", -0.27f), ("Pitch", 0.07f), ("Head.p", 0.25f), .. Plates(-0.1f)]).At(1.40f, [("Y", -0.20f), ("Head.p", 0.14f), .. Plates(0.5f)]).At(1.80f, [("Y", -0.14f), ("Head.p", 0.12f), ("Shears.Open", 0.6f), .. Plates(0.1f)]).Home(2.6f), (t, s) => s["Head.y"] += 0.10f * MathF.Sin(t * 9) * Within(t, 1.45f, 2.4f, 0.25f))),
            // Digs under and throws up: whatever stood there flies.
            ("Attack", () => Once("Attack", 1.7f, 0.70f, new Score(this)
                .At(0.40f, [("Z", -0.32f), ("Y", -0.24f), ("Pitch", 0.05f), ("Head.p", 0.22f), ("Shears.Open", 0.2f), .. Plates(0)]).At(0.62f, [("Z", 0.34f), ("Y", -0.27f), ("Pitch", 0.05f), ("Head.p", 0.20f)])
                .At(0.80f, [("Z", 0.40f), ("Y", 0.12f), ("Pitch", -0.20f), ("Head.p", -0.55f), ("Shears.Open", 0.7f), .. Plates(0.9f)]).At(1.02f, [("Z", 0.30f), ("Y", 0.08f), ("Pitch", -0.15f), ("Head.p", -0.45f), .. Plates(0.5f)]).Home(1.7f))),
            // Rams.
            ("Attack2", () => Once("Attack2", 1.5f, 0.60f, new Score(this)
                .At(0.38f, [("Z", -0.42f), ("Y", -0.16f), ("Pitch", 0.02f), ("Head.p", 0.10f), .. Plates(0.1f)]).At(0.60f, [("Z", 0.55f), ("Y", -0.14f), ("Pitch", 0.04f), ("Head.p", 0.10f), ("Shears.Open", 0.4f), .. Plates(-0.1f)])
                .At(0.70f, [("Z", 0.46f), ("Y", -0.10f), ("Pitch", 0.08f), ("Head.p", 0.02f), ("Abdomen.p", 0.10f), .. Plates(1.0f)]).At(0.94f, [("Z", 0.36f), ("Pitch", 0), ("Abdomen.p", 0), .. Plates(0.1f)]).Home(1.5f))),
            // Rears up and comes down with both front legs.
            ("Attack3", () => Once("Attack3", 2.0f, 0.96f, new Score(this)
                .At(0.10f, ("legF*.X", 0), ("legF*.Y", 0), ("legF*.Z", 0), ("legF*.p", 0)).At(0.68f, [("Y", 0.10f), ("Z", -0.30f), ("Pitch", -0.42f), ("Head.p", -0.05f), ("Shears.Open", 0.6f), ("legF*.X", -0.05f), ("legF*.Y", 1.45f), ("legF*.Z", 0.30f), ("legF*.p", -0.4f), .. Plates(0.7f)])
                .At(0.96f, [("Y", -0.24f), ("Z", 0.12f), ("Pitch", 0.06f), ("Head.p", 0.05f), ("legF*.X", -0.05f), ("legF*.Y", 0), ("legF*.Z", 0.28f), ("legF*.p", 0), .. Plates(-0.1f)]).At(1.08f, Plates(0.9f)).At(1.40f, [("legF*.Y", 0), ("legF*.X", -0.05f), ("legF*.Z", 0.28f), ("Y", -0.12f), .. Plates(0.1f)]).At(1.56f, ("legF*.Y", 0.14f)).At(1.74f, ("legF*.X", 0), ("legF*.Y", 0), ("legF*.Z", 0)).Home(2.0f))),
            // Sweeps the blade from its right to its left.
            ("Attack4", () => Once("Attack4", 1.6f, 0.66f, new Score(this)
                .At(0.40f, ("Yaw", -0.20f), ("Head.y", -0.42f), ("Head.r", 0.10f), ("Y", -0.18f), ("Head.p", 0.10f), ("Z", -0.05f), ("Roll", 0.03f)).At(0.66f, [("Yaw", 0.05f), ("Head.y", 0.08f), ("Head.r", 0), ("Z", 0.12f), ("Y", -0.20f), ("Head.p", 0.09f), .. Plates(0.2f)])
                .At(0.82f, [("Yaw", 0.20f), ("Head.y", 0.45f), ("Head.r", -0.12f), ("Roll", -0.04f), ("Head.p", -0.05f), .. Plates(0.5f)]).At(1.02f, [("Yaw", 0.17f), ("Head.y", 0.38f), .. Plates(0.1f)]).Home(1.6f))),
            // Ducks behind its shovel and holds.
            ("BlockStart", () => Once("BlockStart", 0.6f, 0.36f, new Score(this).At(0.14f, ("Y", 0.03f), ("Head.p", -0.08f)).At(0.36f, wall).At(0.6f, wall))),
            ("Block", () => Stay("Block", 2.4f, (t, s) =>
            {
                foreach (var (n, v) in wall) foreach (var (m, w) in Stance.Sides(n, v)) s[m] += w;
                float breath = 0.5f - 0.5f * Wave(t * 2);
                s["Y"] += 0.010f * breath; Plates(s, 0.05f * breath); s["Head.y"] += 0.03f * MathF.Sin(t * MathF.Tau);
            })),
            ("BlockHit", () => Once("BlockHit", 0.5f, null, new Score(this).At(0, wall).At(0.06f, [("Z", -0.24f), ("Pitch", 0.01f), .. Plates(0.30f)]).At(0.18f, Plates(-0.1f)).At(0.5f, wall))),
            ("BlockEnd", () => Once("BlockEnd", 0.9f, null, new Score(this).At(0, wall).At(0.35f, [("Y", -0.06f), ("Head.p", -0.06f), ("Pitch", 0), .. Plates(0.3f)]).Home(0.9f))),
            ("Eat", () => Stay("Eat", 2.6f, (t, s) =>
            {
                s["Y"] -= 0.20f; s["Pitch"] += 0.04f; s["Head.p"] += 0.06f + 0.05f * Wave(t * 3); s["Head.y"] += 0.08f * MathF.Sin(t * MathF.Tau); s["Shears.Open"] += 0.25f + 0.28f * MathF.Sin(t * MathF.Tau * 5); s["Head.r"] += 0.05f * Wave(t * 2);
                for (int i = 1; i <= 4; i++) s[$"Plate{i}.p"] += 0.025f * (1 + MathF.Sin(t * MathF.Tau * 2 - i * 0.5f));
            })),
            // It takes more than a hit to move it: the plates jump, the body hardly does.
            ("Hit", () => Once("Hit", 0.7f, null, new Score(this).At(0.07f, [("Z", -0.09f), ("Pitch", -0.04f), ("Head.p", 0.12f), ("Shears.Open", 0.4f), .. Plates(0.7f)]).At(0.22f, [("Z", -0.10f), ("Pitch", 0.02f), ("Y", -0.10f), .. Plates(0)]).Home(0.7f))),
            ("HitBack", () => Once("HitBack", 0.7f, null, new Score(this).At(0.07f, [("Z", 0.09f), ("Pitch", 0.04f), ("Head.p", -0.10f), ("Abdomen.p", 0.06f), .. Plates(0.8f)]).At(0.22f, [("Z", 0.10f), ("Pitch", -0.01f), ("Y", -0.10f), ("Abdomen.p", 0), .. Plates(0)]).Home(0.7f))),
            ("HitLeft", () => SidePlates("HitLeft", 1)), ("HitRight", () => SidePlates("HitRight", -1)),
            // Its front legs give way, the shovel ploughs into the ground, and it needs a while to get up again.
            ("Stagger", () => Once("Stagger", 2.6f, null, new Score(this)
                .At(0.14f, [("Z", -0.16f), ("Pitch", -0.12f), ("Roll", 0.06f), ("Head.p", -0.15f), ("Shears.Open", 0.7f), .. Plates(1.2f)]).Step("legBL", 0.12f, 0.40f, 0.04f, -0.24f, 0.18f).Step("legBR", 0.30f, 0.58f, -0.06f, -0.24f, 0.18f)
                .At(0.62f, [("Z", -0.10f), ("Pitch", 0.12f), ("Y", -0.36f), ("Roll", -0.05f), ("Head.p", 0.10f), ("Head.r", -0.12f), .. Plates(0.2f)]).At(0.76f, Plates(0.7f)).At(1.10f, [("Pitch", 0.12f), ("Y", -0.38f), ("Roll", -0.06f), ("Head.y", 0.18f), .. Plates(0.1f)]).At(1.50f, ("Pitch", 0.11f), ("Y", -0.36f), ("Roll", 0.03f), ("Head.y", -0.18f), ("Head.r", 0.06f), ("Shears.Open", 0.2f))
                .At(1.95f, [("Pitch", -0.03f), ("Y", -0.06f), ("Z", -0.12f), ("Head.p", -0.05f), ("Roll", 0), .. Plates(0.4f)]).Step("legBL", 1.80f, 2.08f, 0, 0, 0.16f).Step("legBR", 2.05f, 2.33f, 0, 0, 0.16f).Home(2.6f), (t, s) => Strain(t, s, Within(t, 0.7f, 1.9f, 0.3f) * 0.6f))),
            ("Jump", () => Once("Jump", 0.9f, 0.55f, new Score(this).At(0.38f, [("Y", -0.34f), ("Pitch", 0), .. Feet(0), .. Plates(-0.1f)]).At(0.57f, [("Y", 0.14f), ("Pitch", -0.06f), .. Feet(0)]).At(0.9f, [.. air, ("Y", 0.10f)]))),
            ("Fall", () => Make("Fall", true, 1.2f, default, null, t =>
            {
                var s = _ready.Copy();
                foreach (var (n, v) in air) foreach (var (m, w) in Stance.Sides(n, v)) s[m] += w;
                s["Y"] += 0.10f; s["Roll"] += 0.05f * Wave(t); s["Pitch"] += 0.03f * Wave(t + 0.25f);
                for (int i = 1; i <= 4; i++) s[$"Plate{i}.p"] += 0.05f * MathF.Sin(t * MathF.Tau * 4 - i * 0.8f);
                for (int i = 0; i < 6; i++) { s[_rig.Legs[i] + ".Y"] += 0.09f * Wave(t * 2 + i / 6f); s[_rig.Legs[i] + ".Z"] += 0.08f * Wave(t * 2 + i / 6f + 0.25f); }
                return s;
            }, (_, _) => [], false, new(0, -5, 0))),
            ("Land", () => Once("Land", 1.3f, 0.09f, new Score(this).At(0, [.. air, ("Y", 0.10f)]).At(0.09f, [.. Feet(0), ("Y", 0.02f)]).At(0.30f, [("Y", -0.40f), ("Pitch", 0.03f), ("Head.p", 0.08f), ("Shears.Open", 0.5f), .. Plates(-0.12f)]).At(0.42f, Plates(0.9f)).At(0.80f, [("Y", -0.10f), .. Plates(0.1f)]).Home(1.3f))),
            ("LieDown", () => Once("LieDown", 2.6f, null, StepOut(StepOut(new Score(this), FirstThree, 0.05f, 0.44f, 0.24f, 0.18f), OtherThree, 0.62f, 0.44f, 0.24f, 0.18f).At(1.15f, ("Y", -0.12f), ("Pitch", 0.03f)).At(2.15f, rest).At(2.25f, Plates(0.25f)).At(2.6f, [.. rest, .. Plates(0)]))),
            ("Sleep", () => Stay("Sleep", 6.0f, (t, s) => { foreach (var (n, v) in down) foreach (var (m, w) in Stance.Sides(n, v)) s[m] += w; float breath = 0.5f - 0.5f * Wave(t); s["Y"] += 0.02f * breath; for (int i = 1; i <= 4; i++) s[$"Plate{i}.p"] += 0.035f * (0.5f - 0.5f * Wave(t - i * 0.03f)); }, true)),
            ("WakeUp", () => Once("WakeUp", 2.4f, null, StepOut(StepOut(new Score(this).At(0, down).At(0.36f, [("Head.p", -0.06f), ("Shears.Open", 0.4f), ("Y", -0.42f), .. Plates(0.8f)]).At(1.05f, [("Y", 0.04f), ("Pitch", -0.04f), ("Head.y", 0.18f), .. Plates(0.1f)]), FirstThree, 1.02f, 0.38f, 0, 0.18f, 0.24f), OtherThree, 1.50f, 0.38f, 0, 0.18f, 0.24f).At(1.65f, ("Head.y", -0.14f), ("Y", 0)).Home(2.4f))),
            // Goes down like a building: the front first, then all of it, and the plates fall shut one after the other.
            ("Death", () => Once("Death", 3.4f, 1.62f, new Score(this)
                .At(0.22f, [("Pitch", -0.12f), ("Y", 0.04f), ("Roll", 0), ("Head.p", -0.25f), ("Head.r", 0), ("Shears.Open", 0.8f), .. Plates(1.2f), .. Feet(0, 0, 0)]).At(0.80f, [("Pitch", 0.13f), ("Y", -0.30f), ("Roll", 0.05f), ("Head.p", 0.10f), .. Plates(0.3f)]).At(1.20f, [("Pitch", 0.09f), ("Y", -0.20f), ("Roll", -0.06f), ("Head.p", -0.05f), .. Plates(0.5f), .. Feet(0, 0, 0)])
                .At(1.62f, [("Pitch", 0.02f), ("Y", -0.52f), ("Roll", 0.03f), ("Head.p", -0.30f), .. Plates(-0.1f), .. Feet(0.30f, 0.03f, 1)]).At(1.76f, [("Y", -0.47f), .. Plates(1.1f)]).At(1.95f, [("Y", -0.52f), .. Feet(0.42f, 0.03f, 1)]).At(2.05f, ("Plate1.p", -0.01f), ("Plate2.p", 0.10f)).At(2.25f, ("Plate2.p", -0.02f), ("Plate3.p", 0.12f)).At(2.50f, ("Plate3.p", -0.02f), ("Plate4.p", 0.16f)).At(2.75f, ("Plate4.p", -0.04f), ("Shears.Open", 0.2f), ("Head.r", 0.10f)).At(3.4f, ("Shears.Open", 0.1f), ("Head.r", 0.12f)),
                (t, s) => { Strain(t, s, Within(t, 0.3f, 1.5f, 0.3f)); float fall = Geo.Smooth(1.3f, 1.9f, t); for (int i = 0; i < 6; i++) { s[_rig.Legs[i] + ".X"] += Astray[i].X * 0.4f * fall; s[_rig.Legs[i] + ".Z"] += Astray[i].Z * 0.8f * fall; } })),
            // One side gives way: it tips over, rocks, and stays on its edge like a boat on the beach.
            ("Death2", () => Once("Death2", 3.6f, 1.10f, new Score(this)
                .At(0.20f, [("Roll", -0.10f), ("X", 0.05f), ("Y", 0.03f), ("Head.p", -0.15f), ("Shears.Open", 0.7f), .. Plates(1.0f), .. Feet(0)]).At(0.70f, [("Roll", 0.12f), ("X", -0.10f), ("Y", -0.12f), .. Plates(0.4f), .. Feet(0)])
                .At(1.10f, [("Roll", 0.32f), ("X", -0.32f), ("Y", -0.50f), ("Pitch", 0.0f), ("Head.r", -0.30f), ("Head.p", -0.25f), .. Feet(-0.05f, 0.10f, 1)]).At(1.28f, [("Roll", 0.25f), ("Y", -0.47f), .. Plates(1.0f)]).At(1.60f, [("Roll", 0.34f), ("Y", -0.48f), .. Plates(0.2f)]).At(1.95f, [("Roll", 0.30f), .. Plates(0)]).At(2.8f, [.. Feet(-0.30f, 0.10f, 1), ("Shears.Open", 0.15f), ("Head.r", -0.34f), ("Head.p", -0.22f)]).At(3.6f, [.. Feet(-0.34f, 0.08f, 1)]),
                (t, s) => { Strain(t, s, Within(t, 0.2f, 1.1f, 0.3f)); float on = Within(t, 1.2f, 2.8f, 0.4f), fold = Geo.Smooth(1.4f, 2.8f, t); for (int i = 0; i < 6; i++) { s[_rig.Legs[i] + ".Y"] += Astray[i].Y * 0.6f * fold + 0.08f * on * MathF.Sin(t * 13 + i * 1.9f); s[_rig.Legs[i] + ".Z"] += Astray[i].Z * 0.6f * fold + 0.08f * on * MathF.Sin(t * 11 + i * 2.6f); } })),
        ];
    }

    private Clip SidePlates(string name, float side) => Once(name, 0.75f, null, new Score(this)
        .At(0.08f, [("X", -0.09f * side), ("Roll", 0.05f * side), ("Head.y", 0.20f * side), ("Shears.Open", 0.4f), .. Plates(0.6f)]).At(0.24f, [("X", -0.10f * side), ("Roll", -0.02f * side), ("Y", -0.10f), ("Head.y", -0.10f * side), .. Plates(0)]).Home(0.75f));
}

namespace BadMonsters.Core.Bodies;

/// <summary>
/// A colossus that does not hurry, because nothing has ever outlived it. It leans over the leg that stands, arms swing like loads,
/// and the tentacles on its face have a life of their own. When it rests it squats like the little idols people carve of it.
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>Tentacles of the face apart and forward, so that the beak shows. Less than 0 draws them in.</summary>
    private static (string, float)[] Spread(float by, params (string, float)[] more) =>
        [.. Enumerable.Range(1, 8).SelectMany(i => new[] { ($"beard{i}.p", -by), ($"beard{i}.r", by * 0.7f * (i is 1 or 2 or 6 ? 1 : i is 4 or 5 or 8 ? -1 : 0)) }), .. more];
    /// <summary>Both legs: carried or not, and how high.</summary>
    private static (string, float)[] Two(float free, float y) => [("leg*.Free", free), ("leg*.Y", y)];
    private static readonly (string, float)[] Placed2 = [("leg*.X", 0), ("leg*.Z", 0), ("leg*.p", 0)];

    private (string, Func<Clip>)[] DreamerMoves() =>
    [
        ("Idle", () => Stay("Idle", 5.0f, (t, s) => Dream(t, s))),
        ("Idle2", () => Stay("Idle2", 7.0f, (t, s) =>
        {
            // Looks over the land to one side, then the other.
            Dream(t, s);
            float look = Within(t, 0.05f, 0.48f, 0.12f) - Within(t, 0.52f, 0.95f, 0.12f);
            s["Head.y"] += look * 0.50f; s["Chest.y"] += look * 0.22f; s["Head.p"] -= MathF.Abs(look) * 0.10f; s["X"] += look * 0.05f; s["Chest.r"] += look * 0.03f;
        })),
        // Tastes something on its hand.
        ("Idle3", () => Stay("Idle3", 6.0f, (t, s) =>
        {
            Dream(t, s);
            float on = Within(t, 0.08f, 0.92f, 0.18f);
            s["UpperArmL.p"] -= 0.95f * on; s["UpperArmL.y"] -= 0.35f * on; s["LowerArmL.p"] -= 1.05f * on; s["LowerArmL.y"] -= 0.55f * on; s["HandL.p"] += 0.30f * on;
            s["Head.p"] += 0.18f * on; s["Head.y"] += 0.18f * on; s["Chest.y"] -= 0.06f * on;
            foreach (int i in new[] { 1, 2, 6 }) s[$"beard{i}.p"] -= (0.16f + 0.10f * Wave(t * 5 + i * 0.3f)) * on;
        })),
        ("Walk", () => Go("Walk", Tread(2.3f, 0.62f, 1.00f, 0.28f, 1))),
        ("Run", () => Go("Run", Tread(1.45f, 0.50f, 1.20f, 0.36f, 1.4f) with { Body = (t, s) => { Heavy(t, s, 0.50f, 1.4f); s["Pitch"] += 0.14f; s["Head.p"] -= 0.18f; s["Y"] -= 0.05f; s.Add("LowerArm*.p", -0.45f); s.Add("beard6.p", 0.05f); s.Add("wing*.r", 0.10f); } })),
        ("Sprint", () => Go("Sprint", Tread(1.12f, 0.44f, 1.30f, 0.42f, 1.8f) with { Body = (t, s) => { Heavy(t, s, 0.44f, 1.8f); s["Pitch"] += 0.26f; s["Head.p"] -= 0.32f; s["Y"] -= 0.08f; s.Add("LowerArm*.p", -0.60f); s.Add("wing*.r", 0.18f); } })),
        ("Sneak", () => Go("Sneak", Tread(3.2f, 0.68f, 0.84f, 0.24f, 0.7f) with { Body = (t, s) => { Heavy(t, s, 0.68f, 0.7f); s["Y"] -= 0.20f; s["Pitch"] += 0.16f; s["Head.p"] -= 0.22f; s["Head.y"] += 0.22f * Wave(t); s.Add("UpperArm*.p", -0.45f); s.Add("LowerArm*.p", -0.35f); s.Add("wing*.r", -0.12f); } })),
        ("WalkBack", () => Go("WalkBack", Tread(2.4f, 0.64f, 0.74f, 0.24f, 0.8f) with { Heading = 180 })),
        ("WalkLeft", () => Go("WalkLeft", Tread(2.2f, 0.62f, 0.50f, 0.22f, 0.6f) with { Heading = 90 })),
        ("WalkRight", () => Go("WalkRight", Tread(2.2f, 0.62f, 0.50f, 0.22f, 0.6f) with { Heading = -90, Lands = [0.5f, 0] })),
        ("TurnLeft", () => Turning("TurnLeft", 1, 2.0f, 0.62f, 0.55f, 0.22f, [0, 0.5f], (t, s) => { Heavy(t, s, 0.62f, 0.6f); s["Head.y"] += 0.35f; s["Chest.y"] += 0.15f; })),
        ("TurnRight", () => Turning("TurnRight", -1, 2.0f, 0.62f, 0.55f, 0.22f, [0.5f, 0], (t, s) => { Heavy(t + 0.5f, s, 0.62f, 0.6f); s["Head.y"] -= 0.35f; s["Chest.y"] -= 0.15f; })),
        ("Notice", () => Once("Notice", 2.4f, null, new Score(this)
            .At(0.35f, ("Head.p", -0.25f), ("Chest.p", -0.10f), ("wing*.r", 0.10f)).At(0.80f, Spread(0.14f, ("Head.p", -0.15f), ("Head.y", 0.15f), ("Chest.p", -0.12f), ("wing*.r", 0.16f), ("UpperArm*.r", 0.18f)))
            .At(1.50f, Spread(0.06f, ("Head.p", 0.08f), ("Head.y", -0.08f), ("Chest.p", 0.10f), ("Z", 0.06f))).Home(2.4f))),
        ("Roar", () => Once("Roar", 3.8f, 1.05f, new Score(this)
            .At(0.70f, Spread(-0.06f, ("Y", -0.16f), ("Pitch", 0.10f), ("Chest.p", 0.18f), ("Head.p", 0.28f), ("UpperArm*.p", -0.30f), ("UpperArm*.r", -0.05f), ("LowerArm*.p", -0.50f), ("wing*.r", -0.18f)))
            .At(1.15f, Spread(0.34f, ("Y", 0), ("Pitch", -0.08f), ("Chest.p", -0.20f), ("Head.p", -0.32f), ("UpperArm*.p", 0.30f), ("UpperArm*.r", 0.70f), ("LowerArm*.p", -0.25f), ("wing*.r", 0.30f)))
            .At(2.80f, Spread(0.30f, ("Y", 0), ("Pitch", -0.06f), ("Chest.p", -0.16f), ("Head.p", -0.26f), ("UpperArm*.p", 0.25f), ("UpperArm*.r", 0.62f), ("LowerArm*.p", -0.25f), ("wing*.r", 0.26f))).Home(3.8f), (t, s) =>
            {
                float on = Within(t, 1.05f, 2.95f);
                s["Head.y"] += MathF.Sin(t * 4) * 0.22f * on; s["Head.r"] += MathF.Sin(t * 30) * 0.025f * on;
                for (int i = 1; i <= 8; i++) s[$"beard{i}.p"] += MathF.Sin(t * 17 + i * 1.3f) * 0.06f * on;
            })),
        // Makes itself as large as it is.
        ("Threaten", () => Once("Threaten", 3.6f, null, new Score(this)
            .At(0.60f, Spread(0.20f, ("Chest.p", -0.12f), ("Head.p", 0.05f), ("UpperArm*.r", 0.75f), ("UpperArm*.p", -0.25f), ("LowerArm*.p", -0.70f), ("wing*.r", 0.32f), ("X", -0.12f)))
            .Step("legL", 0.55f, 1.10f, 0.08f, 0.18f, 0.40f).At(1.14f, ("Y", -0.12f), ("X", 0.06f), ("Chest.p", 0.10f), ("wing*.r", 0.15f)).At(1.60f, Spread(0.28f, ("Y", 0), ("X", 0.02f), ("Z", 0.06f), ("Chest.p", 0.02f), ("Head.p", -0.12f), ("UpperArm*.r", 0.85f), ("wing*.r", 0.35f)))
            .At(2.50f, Spread(0.24f, ("X", -0.08f), ("UpperArm*.r", 0.75f), ("UpperArm*.p", -0.25f), ("LowerArm*.p", -0.60f), ("wing*.r", 0.30f))).Step("legL", 2.55f, 2.95f, 0, 0, 0.16f).Home(3.6f), (t, s) => { s["Head.y"] += MathF.Sin(t * 3.4f) * 0.12f * Within(t, 0.8f, 2.8f); })),
        // One claw across, from high on its right.
        ("Attack", () => Once("Attack", 2.2f, 0.92f, new Score(this)
            .At(0.62f, ("Chest.y", -0.42f), ("Chest.p", -0.10f), ("X", -0.06f), ("UpperArmR.p", -1.75f), ("UpperArmR.r", -0.75f), ("LowerArmR.p", -0.85f), ("HandR.p", 0.3f), ("UpperArmL.p", 0.30f), ("Head.y", 0.30f), ("wing*.r", 0.15f))
            .At(0.76f, ("Chest.y", -0.46f), ("UpperArmR.p", -1.85f)).At(0.94f, ("Chest.y", 0.28f), ("Chest.p", 0.24f), ("Pitch", 0.08f), ("Y", -0.10f), ("Z", 0.10f), ("UpperArmR.p", -1.05f), ("UpperArmR.r", 0.05f), ("UpperArmR.y", 0.35f), ("LowerArmR.p", -0.10f), ("HandR.p", -0.2f), ("Head.y", -0.15f))
            .At(1.16f, ("Chest.y", 0.55f), ("Chest.p", 0.30f), ("UpperArmR.p", -0.55f), ("UpperArmR.y", 0.80f), ("LowerArmR.p", -0.35f), ("UpperArmL.p", 0.10f)).At(1.50f, ("Chest.y", 0.40f), ("Chest.p", 0.18f), ("UpperArmR.p", -0.35f), ("Y", -0.06f)).Home(2.2f))),
        // Both fists from above.
        ("Attack2", () => Once("Attack2", 2.7f, 1.15f, new Score(this)
            .At(0.75f, Spread(0.16f, ("Chest.p", -0.28f), ("Pitch", -0.06f), ("Y", 0), ("UpperArm*.p", -2.45f), ("UpperArm*.r", 0.10f), ("LowerArm*.p", -0.75f), ("Head.p", 0.10f), ("wing*.r", 0.30f)))
            .At(0.94f, ("Chest.p", -0.32f), ("UpperArm*.p", -2.55f)).At(1.15f, Spread(0.05f, ("Chest.p", 0.45f), ("Pitch", 0.20f), ("Y", -0.28f), ("Z", 0.08f), ("UpperArm*.p", -1.05f), ("UpperArm*.r", -0.05f), ("LowerArm*.p", -0.10f), ("Head.p", -0.35f), ("wing*.r", -0.10f)))
            .At(1.28f, ("Chest.p", 0.40f), ("UpperArm*.p", -1.00f)).At(1.70f, ("Chest.p", 0.34f), ("Pitch", 0.16f), ("Y", -0.22f), ("UpperArm*.p", -0.75f), ("LowerArm*.p", -0.25f)).Home(2.7f))),
        // Leans down and lashes out with everything on its face.
        ("Attack3", () => Once("Attack3", 2.1f, 0.85f, new Score(this)
            .At(0.55f, Spread(-0.10f, ("Chest.p", -0.22f), ("Head.p", -0.22f), ("Z", -0.10f), ("UpperArm*.p", 0.30f), ("UpperArm*.r", 0.25f)))
            .At(0.72f, ("Head.p", -0.26f)).At(0.86f, Spread(0.40f, ("Chest.p", 0.42f), ("Head.p", 0.12f), ("Pitch", 0.16f), ("Y", -0.16f), ("Z", 0.12f), ("UpperArm*.p", 0.55f), ("UpperArm*.r", 0.35f)))
            .At(1.10f, Spread(0.12f, ("Chest.p", 0.40f), ("Head.p", 0.18f))).At(1.45f, ("Chest.p", 0.20f), ("Head.p", 0.05f), ("Y", -0.08f)).Home(2.1f))),
        // Takes somebody with both hands and lifts them to its face.
        ("Grab", () => Once("Grab", 4.2f, 0.95f, new Score(this)
            .At(0.55f, ("UpperArm*.p", -0.55f), ("UpperArm*.r", 0.45f), ("LowerArm*.p", -0.30f), ("Chest.p", 0.05f)).At(0.95f, Spread(0.05f, ("Y", -0.38f), ("Pitch", 0.26f), ("Chest.p", 0.42f), ("Head.p", -0.35f), ("UpperArm*.p", -1.10f), ("UpperArm*.r", -0.12f), ("UpperArm*.y", -0.25f), ("LowerArm*.p", -0.10f), ("LowerArm*.y", -0.25f)))
            .At(1.25f, ("Y", -0.38f), ("Chest.p", 0.42f), ("Pitch", 0.26f)).At(2.00f, Spread(0.30f, ("Y", 0), ("Pitch", 0), ("Chest.p", -0.08f), ("Head.p", 0.12f), ("UpperArm*.p", -1.15f), ("UpperArm*.r", -0.10f), ("UpperArm*.y", -0.20f), ("LowerArm*.p", -1.05f), ("LowerArm*.y", -0.30f)))
            .At(2.35f, Spread(0.02f, ("Head.p", 0.30f), ("Chest.p", 0.02f))).At(3.20f, Spread(0.04f, ("Head.p", 0.26f), ("UpperArm*.p", -1.10f), ("LowerArm*.p", -1.05f), ("UpperArm*.y", -0.20f), ("LowerArm*.y", -0.30f))).Home(4.2f),
            (t, s) => { float on = Within(t, 2.2f, 3.4f); s["Head.y"] += MathF.Sin(t * 11) * 0.10f * on; s["Head.r"] += MathF.Sin(t * 11 + 1) * 0.07f * on; for (int i = 1; i <= 8; i++) s[$"beard{i}.p"] += MathF.Sin(t * 13 + i) * 0.09f * on; })),
        // Calls. Somewhere people have bad dreams.
        ("Summon", () => Stay("Summon", 4.0f, (t, s) =>
        {
            Dream(t, s);
            float swell = 0.5f - 0.5f * Wave(t);
            s["Chest.p"] -= 0.14f + 0.05f * swell; s["Head.p"] -= 0.22f + 0.08f * swell; s.Add("UpperArm*.r", 0.90f + 0.12f * swell); s.Add("UpperArm*.p", -0.45f); s.Add("LowerArm*.p", -0.95f - 0.10f * swell); s.Add("Hand*.p", -0.30f); s.Add("wing*.r", 0.22f + 0.08f * swell);
            foreach (var (n, v) in Spread(0.17f + 0.07f * swell)) s.Add(n, v);
            for (int i = 1; i <= 8; i++) Writhe(s, $"Beard{i}_", 0, 4, t * 2 + i * 0.29f, 0.09f);
        })),
        // Bends down and pushes something behind the tentacles.
        ("Eat", () => Stay("Eat", 3.0f, (t, s) =>
        {
            s["Y"] -= 0.34f; s["Pitch"] += 0.20f; s["Chest.p"] += 0.26f + 0.04f * Wave(t * 2); s["Head.p"] += -0.02f + 0.07f * Wave(t * 2 - 0.1f);
            for (int i = 0; i < 2; i++) { string a = "LR"[i].ToString(); float m = i == 0 ? 1 : -1, up = 0.5f + 0.5f * Wave(t + i * 0.5f); s["UpperArm" + a + ".p"] -= 0.75f + 0.25f * up; s["UpperArm" + a + ".y"] -= m * 0.30f * up; s["LowerArm" + a + ".p"] -= 0.15f + 1.0f * up; s["LowerArm" + a + ".y"] -= m * 0.40f * up; s["Chest.r"] += m * 0.03f * up; }
            for (int i = 1; i <= 8; i++) Writhe(s, $"Beard{i}_", 0, 4, t * 3 + i * 0.29f, 0.10f);
        })),
        ("Hit", () => Once("Hit", 1.3f, null, new Score(this).At(0.12f, Spread(0.10f, ("Chest.p", -0.18f), ("Head.p", -0.12f), ("Z", -0.05f), ("UpperArm*.p", -0.20f))).At(0.36f, ("Chest.p", 0.10f), ("Head.p", 0.16f), ("Z", -0.08f), ("Y", -0.08f), ("UpperArm*.p", 0.05f)).Home(1.3f))),
        ("HitBack", () => Once("HitBack", 1.3f, null, new Score(this).At(0.12f, ("Chest.p", 0.18f), ("Head.p", -0.25f), ("Z", 0.05f), ("UpperArm*.p", 0.25f), ("wing*.r", 0.15f)).At(0.36f, ("Chest.p", 0.08f), ("Head.p", 0.10f), ("Z", 0.08f), ("Y", -0.08f)).Home(1.3f))),
        ("HitLeft", () => Side2("HitLeft", 1)), ("HitRight", () => Side2("HitRight", -1)),
        ("Stagger", () => Once("Stagger", 3.0f, null, new Score(this)
            .At(0.25f, Spread(0.14f, ("Z", -0.12f), ("Pitch", -0.06f), ("Chest.p", -0.22f), ("Head.p", -0.15f), ("X", -0.10f), ("UpperArm*.r", 0.50f), ("UpperArm*.p", -0.30f))).Step("legL", 0.20f, 0.65f, 0.05f, -0.42f, 0.22f)
            .At(0.80f, ("Z", -0.24f), ("X", 0.10f), ("Y", -0.18f), ("Chest.p", 0.18f), ("Chest.r", 0.12f), ("Head.p", 0.20f), ("UpperArm*.r", 0.20f), ("UpperArm*.p", -0.10f)).Step("legR", 1.05f, 1.45f, -0.08f, -0.30f, 0.18f)
            .At(1.60f, ("Z", -0.32f), ("X", -0.05f), ("Y", -0.15f), ("Chest.p", 0.14f), ("Chest.r", -0.10f), ("Head.p", 0.05f)).Step("legL", 1.75f, 2.10f, 0, 0, 0.16f).Step("legR", 2.25f, 2.60f, 0, 0, 0.16f).At(2.30f, ("Z", -0.05f), ("X", 0.06f)).Home(3.0f))),
        ("Jump", () => Once("Jump", 1.15f, 0.72f, new Score(this).At(0.52f, [("Y", -0.36f), ("Pitch", 0.22f), ("Chest.p", 0.12f), ("UpperArm*.p", 0.55f), ("wing*.r", -0.15f), .. Two(0, 0)]).At(0.74f, [("Y", 0.08f), ("Pitch", 0), ("Chest.p", -0.10f), ("UpperArm*.p", -0.50f), ("wing*.r", 0.25f), .. Two(0, 0), .. Placed2]).At(1.15f, [.. Air2, ("Y", 0.10f), ("Pitch", 0.05f), ("Chest.p", 0)]))),
        ("Fall", () => Make("Fall", true, 1.2f, default, null, t =>
        {
            var s = _ready.Copy();
            foreach (var (n, v) in Air2) s.Add(n, v);
            s["Y"] += 0.10f; s["Pitch"] += 0.05f + 0.04f * Wave(t); s["UpperArmL.r"] += 0.15f * Wave(t * 2); s["UpperArmR.r"] -= 0.15f * Wave(t * 2 + 0.4f); s.Add("wing*.r", 0.14f * Wave(t * 2));
            s["legL.Z"] += 0.10f * Wave(t); s["legR.Z"] -= 0.10f * Wave(t);
            return s;
        }, (_, _) => [], false, new(0, -5, 0))),
        ("Land", () => Once("Land", 1.7f, 0.10f, new Score(this).At(0, [.. Air2, ("Y", 0.10f), ("Pitch", 0.05f)]).At(0.10f, [.. Two(0, 0), .. Placed2, ("Y", 0)]).At(0.36f, ("Y", -0.42f), ("Pitch", 0.26f), ("Chest.p", 0.20f), ("Head.p", -0.10f), ("UpperArm*.p", -0.35f), ("UpperArm*.r", 0.25f), ("wing*.r", -0.10f)).At(0.85f, ("Y", -0.22f), ("Pitch", 0.10f), ("Chest.p", 0.08f)).Home(1.7f))),
        // Squats, hands on its knees.
        ("LieDown", () => Once("LieDown", 3.4f, null, new Score(this).At(1.2f, ("Y", -0.25f), ("Pitch", 0.20f), ("Head.p", 0.05f), ("UpperArm*.p", -0.35f)).At(3.4f, Idol))),
        ("Sleep", () => Stay("Sleep", 6.5f, (t, s) =>
        {
            foreach (var (n, v) in Idol) s.Add(n, v);
            float air = 0.5f - 0.5f * Wave(t);
            s["Chest.p"] -= 0.05f * air; s["Head.p"] -= 0.04f * air; s.Add("UpperArm*.p", 0.05f * air); s.Add("wing*.r", 0.06f * air);
            for (int i = 1; i <= 8; i++) Writhe(s, $"Beard{i}_", 0, 4, t + i * 0.29f, 0.05f);
        }, true)),
        ("WakeUp", () => Once("WakeUp", 3.2f, null, new Score(this).At(0, Idol).At(0.70f, Spread(0.18f, ("Head.p", -0.20f), ("Chest.p", 0.05f), ("wing*.r", 0.15f))).At(1.30f, Spread(0.05f, ("Y", -0.45f), ("Pitch", 0.30f), ("Chest.p", 0.15f), ("Head.p", -0.20f), ("UpperArm*.p", -0.40f))).At(2.30f, ("Y", 0), ("Pitch", 0), ("Chest.p", -0.08f), ("UpperArm*.p", 0.10f)).Home(3.2f))),
        // Its legs give way, it stays on its knees for a moment, and falls on its face.
        ("Death", () => Once("Death", 4.4f, null, new Score(this)
            .At(0.40f, [.. Spread(0.28f, ("Chest.p", -0.25f), ("Head.p", -0.35f), ("UpperArm*.r", 0.45f), ("Limp", 0), ("Y", 0)), .. Two(0, 0), .. Placed2])
            .At(1.10f, [("Y", -0.42f), ("Z", -0.05f), ("Pitch", 0.16f), ("Chest.p", 0.18f), ("Head.p", 0.25f), ("UpperArm*.r", 0.10f), ("UpperArm*.p", -0.15f), ("Limp", 0.5f), ("leg*.Free", 0.02f), ("leg*.Z", 0)])
            .At(1.60f, ("Y", -0.45f), ("Pitch", 0.20f), ("Chest.p", 0.24f), ("X", 0.04f), ("Z", 0), ("leg*.Free", 0.05f), ("leg*.Z", -0.10f), ("leg*.p", 0.2f))
            .At(2.45f, ("Y", -0.62f), ("Z", 0.35f), ("Pitch", 1.30f), ("Chest.p", 0.02f), ("Head.p", -0.45f), ("Limp", 1), ("leg*.Free", 0.8f), ("leg*.Z", -0.42f), ("leg*.Y", -0.05f), ("leg*.p", 0.9f), ("UpperArm*.r", 0.55f), ("UpperArm*.p", 0.10f), ("LowerArm*.p", 0.15f))
            .At(2.62f, ("Pitch", 1.24f)).At(2.85f, ("Pitch", 1.34f), ("Head.p", -0.35f), ("UpperArm*.r", 0.80f), ("UpperArm*.p", 0.32f), ("LowerArm*.p", 0.40f), ("leg*.Free", 1), ("leg*.Y", -0.12f), ("leg*.Z", -0.50f)).At(3.6f, ("Head.r", 0.15f), ("Head.p", -0.30f)))),
        // Over backward like a tower.
        ("Death2", () => Once("Death2", 4.2f, null, new Score(this)
            .At(0.35f, [.. Spread(0.30f, ("Chest.p", -0.15f), ("Head.p", -0.25f), ("Y", 0), ("Pitch", 0), ("Limp", 0)), .. Two(0, 0), .. Placed2]).At(1.00f, Spread(0.15f, ("Pitch", -0.16f), ("Z", -0.12f), ("UpperArm*.p", -0.95f), ("UpperArm*.r", 0.35f), ("leg*.Free", 0.02f), ("leg*.Y", 0)))
            .At(1.95f, ("Pitch", -1.40f), ("Z", -0.95f), ("Y", -0.50f), ("leg*.Free", 0.95f), ("leg*.Y", 0.10f), ("leg*.Z", 0.10f), ("leg*.p", -0.3f), ("Head.p", 0.15f), ("UpperArm*.p", -1.20f), ("UpperArm*.r", 0.60f), ("Limp", 0.8f))
            .At(2.12f, ("Pitch", -1.30f)).At(2.35f, ("Pitch", -1.42f), ("UpperArm*.p", -0.30f), ("UpperArm*.r", 0.95f), ("leg*.Free", 1), ("Limp", 1), ("leg*.Y", 0.05f)).At(3.1f, ("Head.y", 0.35f), ("Head.p", 0.05f), ("UpperArm*.p", 0.10f), ("UpperArm*.r", 1.00f)))),
    ];

    private static (string, float)[] Air2 => [.. Two(1, 0.14f), ("leg*.Z", -0.05f), ("leg*.p", 0.45f), ("UpperArm*.r", 0.70f), ("UpperArm*.p", -0.35f), ("LowerArm*.p", -0.35f), ("wing*.r", 0.25f)];
    private static (string, float)[] Idol => [("Y", -0.70f), ("Z", -0.10f), ("Pitch", 0.22f), ("Chest.p", 0.16f), ("Head.p", 0.10f), ("UpperArm*.p", -0.75f), ("UpperArm*.r", 0.05f), ("LowerArm*.p", -0.20f), ("wing*.r", -0.20f)];

    /// <summary>Breath like a tide, and tentacles that never agree.</summary>
    private static void Dream(float t, Stance s)
    {
        float air = MathF.Sin(t * MathF.Tau);
        s["Y"] += 0.012f * air - 0.012f; s["Chest.p"] -= 0.035f * air; s["Head.p"] += 0.03f * MathF.Sin(t * MathF.Tau - 0.9f); s.Add("UpperArm*.r", 0.03f * air); s.Add("UpperArm*.p", 0.02f * MathF.Sin(t * MathF.Tau - 0.6f)); s.Add("wing*.r", 0.05f * MathF.Sin(t * MathF.Tau - 0.5f));
        for (int i = 1; i <= 8; i++) Writhe(s, $"Beard{i}_", 0, 4, t * (i % 3 == 0 ? 1 : 2) + i * 0.29f, 0.10f);
    }

    /// <summary>The left foot lands at 0. The body goes over to the leg that stands, the shoulders turn against the hips.</summary>
    private static void Heavy(float t, Stance s, float stand, float big)
    {
        float over = Wave(t - stand / 2), swing = Wave(t);
        s["X"] += 0.11f * over; s["Roll"] -= 0.035f * over * big; s["Chest.r"] += 0.050f * over * big; s["Yaw"] -= 0.06f * swing * big; s["Chest.y"] += 0.11f * swing * big; s["Head.y"] -= 0.04f * swing * big;
        s["Y"] += -0.05f + 0.022f * Wave(2 * (t - stand / 2)) * big; s["Pitch"] += 0.03f; s["Chest.p"] += 0.025f * Wave(2 * t - 0.15f) * big; s["Head.p"] -= 0.03f * Wave(2 * t - 0.3f) * big;
        s["UpperArmL.p"] += 0.17f * swing * big; s["UpperArmR.p"] -= 0.17f * swing * big; s["LowerArmL.p"] -= 0.10f - 0.08f * Wave(t - 0.12f) * big; s["LowerArmR.p"] -= 0.10f + 0.08f * Wave(t - 0.12f) * big;
        for (int i = 1; i <= 8; i++) Writhe(s, $"Beard{i}_", 0, 4, t + i * 0.29f, 0.08f);
    }

    private static Gait Tread(float cycle, float stand, float step, float lift, float big) => new(cycle, stand, step, lift, [0, 0.5f], (t, s) => Heavy(t, s, stand, big)) { Tip = 0.45f };

    private Clip Side2(string name, float side) => Once(name, 1.3f, null, new Score(this)
        .At(0.12f, ("X", -0.05f * side), ("Chest.r", 0.14f * side), ("Head.r", 0.14f * side), ("Head.y", 0.20f * side), ("UpperArm*.r", 0.20f)).At(0.36f, ("X", -0.08f * side), ("Chest.r", -0.05f * side), ("Head.r", -0.08f * side), ("Y", -0.08f), ("UpperArm*.r", 0.05f)).Home(1.3f));
}

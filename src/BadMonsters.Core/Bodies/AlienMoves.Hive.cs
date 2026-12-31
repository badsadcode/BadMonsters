namespace BadMonsters.Core.Bodies;

/// <summary>What does not walk is moved by its breath: openings and lamps that swell, towers that sway, silk that somebody pushes from inside.</summary>
internal sealed partial class AlienMoves
{
    private IEnumerable<(string, Func<Clip>)> NestMoves()
    {
        int towers = BugMaker.Towers.Length, gates = BugMaker.Gates.Length;
        // Outward from the middle; the one in the middle falls backward.
        (float X, float Z) Out(int i) { var t = BugMaker.Towers[i]; float l = MathF.Max(0.01f, MathF.Sqrt(t.X * t.X + t.Z * t.Z)); return i == 0 ? (0.25f, -0.97f) : (t.X / l, t.Z / l); }
        void Lean(Stance s, int i, int piece, float angle) { var (x, z) = Out(i); s[$"Tower{i + 1}_{piece}.p"] += angle * z; s[$"Tower{i + 1}_{piece}.r"] -= angle * x; }
        void Lights(Stance s, Func<int, float> size) { for (int i = 0; i < towers; i++) s[$"Light{i + 1}.Size"] += size(i); }
        void Mouths(Stance s, Func<int, float> size) { for (int i = 0; i < gates; i++) s[$"Mouth{i + 1}.Size"] += size(i); }
        void Sway(Stance s, Func<int, float> angle) { for (int i = 0; i < towers; i++) for (int k = 1; k <= 3; k++) Lean(s, i, k, angle(i)); }
        float Turns(float t, float times) => MathF.Sin(t * MathF.Tau * times);
        // A shudder that dies away, each tower in its own time.
        void Shake(Stance s, float t, float hard) => Sway(s, i => hard * MathF.Sin(t * (31 + i * 2.3f) + i * 1.7f) * (1 - 0.05f * i));

        return
        [
            // Everything breathes in one slow wave: first the openings, then the lamps, the high ones last.
            ("Idle", () => Stay("Idle", 5.0f, (t, s) => { Mouths(s, i => 0.055f * Turns(t - i * 0.07f, 1)); Lights(s, i => 0.075f * Turns(t - 0.22f + i * 0.02f, 1)); Sway(s, i => 0.006f * Turns(t + i * 0.13f, 1)); s["Body.Size"] += 0.006f * Turns(t, 1); })),
            ("Idle2", () => Stay("Idle2", 6.0f, (t, s) => { Mouths(s, i => 0.05f * Turns(t + i * 0.37f, 2)); Lights(s, i => 0.14f * MathF.Pow(0.5f + 0.5f * Turns(t - i * 0.11f, 1), 6) - 0.02f); Sway(s, i => 0.010f * Turns(t + i * 0.29f, 1)); })),
            // The hive knows that somebody is near: every lamp flutters.
            ("Alarm", () => Stay("Alarm", 1.2f, (t, s) => { Mouths(s, i => 0.10f + 0.07f * Turns(t + i * 0.2f, 2)); Lights(s, i => 0.08f + 0.13f * Turns(t + i * 0.31f, 3)); Sway(s, i => 0.008f * Turns(t + i * 0.23f, 3)); })),
            // The gate gapes and something is pushed out.
            ("Spawn", () => Once("Spawn", 2.4f, 1.05f, new Score(this)
                .At(0.45f, ("Mouth1.Size", -0.18f), ("Body.Size", 0.02f)).At(0.95f, ("Mouth1.Size", 0.10f)).At(1.10f, ("Mouth1.Size", 0.25f), ("Body.Size", -0.015f)).At(1.45f, ("Mouth1.Size", 0.20f)).At(1.80f, ("Mouth1.Size", -0.06f)).Home(2.4f),
                (t, s) => { Shake(s, t, 0.007f * Within(t, 0.5f, 1.6f)); Lights(s, i => 0.16f * Within(t, 0.75f + i * 0.02f, 1.8f, 0.25f)); }, grounded: false)),
            // Swallows: a lump goes from the gate through the mound and up into the lamps.
            ("Feed", () => Once("Feed", 3.4f, 0.55f, new Score(this).At(0.30f, ("Mouth1.Size", 0.24f)).At(0.60f, ("Mouth1.Size", -0.30f)).At(1.1f, ("Mouth1.Size", 0.05f), ("Body.Size", 0.035f)).At(1.9f, ("Body.Size", 0.01f)).Home(3.4f),
                (t, s) => { for (int i = 1; i < gates; i++) s[$"Mouth{i + 1}.Size"] += 0.16f * Within(t, 0.9f + i * 0.1f, 1.6f + i * 0.1f); Lights(s, i => 0.30f * Within(t, 1.45f + 0.10f * (towers - i), 2.5f + 0.06f * (towers - i), 0.3f)); Sway(s, i => 0.012f * Within(t, 1.2f, 2.4f, 0.4f) * MathF.Sin(t * 9 + i)); }, grounded: false)),
            ("Hit", () => Once("Hit", 0.9f, null, new Score(this).At(0.08f, ("Body.Size", -0.02f)).Home(0.9f), (t, s) => { float on = MathF.Exp(-t * 4.5f) * Geo.Smooth(0, 0.05f, t) * Geo.Smooth(0.9f, 0.7f, t); Shake(s, t, 0.020f * on); Lights(s, i => -0.28f * on); Mouths(s, _ => -0.22f * on); }, grounded: false)),
            // Pushed up out of the ground, mound first, and the lamps light up last.
            ("Grow", () => Once("Grow", 5.0f, null, new Score(this).At(0, ("Body.Size", -0.97f)).At(1.2f, ("Body.Size", -0.62f)).At(1.5f, ("Body.Size", -0.60f)).At(3.0f, ("Body.Size", -0.14f)).At(3.3f, ("Body.Size", -0.13f)).At(4.4f, ("Body.Size", 0.03f)).At(5.0f, ("Body.Size", 0)),
                (t, s) => { Shake(s, t, 0.010f * Within(t, 0.1f, 4.4f, 0.4f)); Lights(s, i => -0.9f * (1 - Geo.Smooth(3.0f + 0.12f * i, 3.9f + 0.12f * i, t))); Mouths(s, i => -0.5f * (1 - Geo.Smooth(2.4f + 0.2f * i, 3.4f + 0.2f * i, t))); })),
            // Its lamps go out one by one, then the towers lose their hold and topple outward over the mound.
            ("Death", () => Once("Death", 5.2f, null, new Score(this).At(0.15f, ("Body.Size", 0)).At(0.35f, ("Body.Size", 0.04f)).At(1.0f, ("Body.Size", 0)).At(3.6f, ("Body.Size", -0.05f)).At(5.2f, ("Body.Size", -0.09f)), (t, s) =>
            {
                Shake(s, t, 0.018f * Within(t, 0.05f, 2.4f, 0.3f));
                Lights(s, i => 0.35f * Within(t, 0.1f, 0.9f, 0.3f) * (1 - Geo.Smooth(0.4f, 0.9f, t)) - 0.62f * Geo.Smooth(0.9f + 0.17f * i, 1.4f + 0.17f * i, t));
                Mouths(s, i => 0.25f * Within(t, 0.1f, 1.0f, 0.3f) - 0.34f * Geo.Smooth(1.2f, 3.8f, t));
                for (int i = 0; i < towers; i++)
                {
                    // Slowly at first, then faster, and it settles after it has hit the ground.
                    float begin = 1.15f + (i * 5 % towers) * 0.17f, u = Geo.Clamp01((t - begin) / 1.35f), fall = u * u * (1 + 0.06f * MathF.Sin(MathF.PI * Geo.Clamp01((t - begin - 1.35f) / 0.5f)));
                    var tower = BugMaker.Towers[i];
                    float far = MathF.Sqrt(tower.X * tower.X + tower.Z * tower.Z), flat = i == 0 ? 0.62f : Geo.Lerp(0.95f, 1.20f, Geo.Clamp01(far));
                    Lean(s, i, 1, flat * fall); Lean(s, i, 2, 0.30f * fall); Lean(s, i, 3, 0.20f * fall);
                }
            })),
        ];
    }

    private IEnumerable<(string, Func<Clip>)> CocoonMoves()
    {
        float Turns(float t, float times) => MathF.Sin(t * MathF.Tau * times);
        void Young(Stance s, float t, float by, float times) { for (int i = 1; i <= 5; i++) s[$"Sac{i}.Size"] += by * Turns(t + i * 0.23f, times); }
        // Breath of somebody who is still alive: the chest, then the face.
        void Breath(Stance s, float t, float by, float times) { s["Pod2.Size"] += by * Turns(t, times); s["Pod3.Size"] -= by * 0.8f * Turns(t, times); s["Face.Size"] += by * 1.5f * Turns(t - 0.1f, times); }
        return
        [
            ("Idle", () => Stay("Idle", 4.0f, (t, s) => { Breath(s, t, 0.012f, 1); Young(s, t, 0.06f, 1); s["Pod1.r"] += 0.008f * Turns(t, 1); s["Pod2.p"] += 0.008f * Turns(t + 0.2f, 1); })),
            // Once in a while a hand tries the silk.
            ("Idle2", () => Stay("Idle2", 5.0f, (t, s) => { Breath(s, t, 0.012f, 2); Young(s, t, 0.06f, 2); s["Palm.Size"] += 0.42f * Within(t, 0.30f, 0.62f, 0.10f); s["Palm.y"] += 0.12f * Turns(t, 2) * Within(t, 0.28f, 0.66f, 0.1f); s["Face.y"] += 0.14f * Turns(t, 1); s["Pod2.p"] += 0.03f * Within(t, 0.30f, 0.62f, 0.10f); })),
            // Fights: elbows, knees and hands push out one after the other, and the whole pod jerks on its threads.
            ("Struggle", () => Stay("Struggle", 1.8f, (t, s) =>
            {
                float Push(float at) => MathF.Pow(MathF.Max(0, MathF.Cos((t - at) * MathF.Tau)), 3);
                s["ElbowL.Size"] += 0.34f * Push(0.05f); s["ElbowR.Size"] += 0.34f * Push(0.48f); s["KneeL.Size"] += 0.38f * Push(0.30f); s["KneeR.Size"] += 0.38f * Push(0.78f); s["Palm.Size"] += 0.40f * Push(0.62f);
                s["Pod1.y"] += 0.05f * Turns(t, 1); s["Pod2.y"] += 0.10f * Turns(t + 0.05f, 1); s["Pod1.r"] += 0.045f * Turns(t + 0.2f, 1); s["Pod2.r"] += 0.05f * Turns(t + 0.25f, 2); s["Pod2.p"] += 0.05f * Turns(t + 0.4f, 2); s["Pod3.y"] += 0.16f * Turns(t + 0.6f, 2); s["Pod3.p"] += 0.05f * Turns(t, 2); Young(s, t, 0.05f, 2);
            })),
            // The young drink: they swell in turns and the pod is drawn in a little with every gulp.
            ("Feed", () => Stay("Feed", 2.4f, (t, s) => { Young(s, t, 0.17f, 3); s["Pod1.Size"] -= 0.012f + 0.012f * Turns(t, 3); s["Pod2.Size"] += 0.008f * Turns(t - 0.1f, 3); s["Pod1.r"] += 0.012f * Turns(t, 1); s["Face.p"] += 0.05f * Turns(t, 1); })),
            ("Hit", () => Once("Hit", 0.7f, null, new Score(this).At(0.06f, ("Pod1.p", -0.07f), ("Pod2.p", -0.09f), ("Pod3.p", -0.06f), ("Pod2.Size", -0.03f)).At(0.20f, ("Pod1.p", 0.05f), ("Pod2.p", 0.06f), ("Pod3.p", 0.07f), ("Pod2.Size", 0.02f)).At(0.38f, ("Pod1.p", -0.02f), ("Pod2.p", -0.03f), ("Pod3.p", -0.03f)).Home(0.7f), (t, s) => Young(s, t, -0.2f * Within(t, 0, 0.7f, 0.1f), 2))),
            // Cut open: it bursts at the front, whoever is in it falls out, and the empty silk sinks back. The trooper is up to the game from the moment that counts.
            ("Open", () => Once("Open", 1.9f, 0.42f, new Score(this)
                .At(0.22f, ("Pod1.Size", 0.03f), ("Pod2.Size", 0.05f), ("Pod2.p", -0.06f), ("Palm.Size", 0.35f), ("ElbowL.Size", 0.2f), ("ElbowR.Size", 0.2f)).At(0.42f, ("Pod2.Size", 0.10f), ("Palm.Size", 0.55f), ("Pod3.p", 0), ("Pod1.p", 0))
                .At(0.80f, ("Pod1.Size", -0.18f), ("Pod2.Size", -0.22f), ("Palm.Size", -0.7f), ("ElbowL.Size", -0.6f), ("ElbowR.Size", -0.6f), ("KneeL.Size", -0.5f), ("KneeR.Size", -0.5f), ("Face.Size", -0.7f), ("Pod1.p", -0.16f), ("Pod2.p", -0.30f), ("Pod3.p", -0.45f))
                .At(1.35f, ("Pod1.Size", -0.36f), ("Pod2.Size", -0.30f), ("Pod1.p", -0.42f), ("Pod2.p", -0.62f), ("Pod3.p", -0.75f), ("Pod2.r", 0.12f)).At(1.9f, ("Pod1.Size", -0.42f), ("Pod2.Size", -0.34f), ("Pod1.p", -0.46f), ("Pod2.p", -0.72f), ("Pod3.p", -0.82f), ("Pod2.r", 0.16f)))),
            // Spun around somebody from the ground up.
            ("Grow", () => Once("Grow", 3.2f, null, new Score(this).At(0, ("Body.Size", -0.97f), ("Pod1.y", -2.4f), ("Pod2.y", -1.2f)).At(1.6f, ("Body.Size", -0.30f), ("Pod1.y", -0.9f), ("Pod2.y", -0.5f)).At(2.6f, ("Body.Size", 0.03f), ("Pod1.y", 0.05f), ("Pod2.y", 0.03f)).At(3.2f, ("Body.Size", 0), ("Pod1.y", 0), ("Pod2.y", 0)), (t, s) => { for (int i = 1; i <= 5; i++) s[$"Sac{i}.Size"] -= 0.8f * (1 - Geo.Smooth(2.0f + i * 0.12f, 2.6f + i * 0.12f, t)); })),
            // Nothing is left to eat: it shrivels, sags and the lights go out.
            ("Death", () => Once("Death", 3.0f, null, new Score(this).At(0.3f, ("Pod1.Size", 0.03f), ("Pod2.Size", 0.03f), ("Pod1.r", 0), ("Pod2.r", 0), ("Pod3.r", 0)).At(1.5f, ("Pod1.Size", -0.16f), ("Pod2.Size", -0.14f), ("Pod1.r", 0.14f), ("Pod2.r", 0.22f), ("Pod3.r", 0.34f), ("Pod2.p", 0.10f), ("Face.Size", -0.3f))
                .At(3.0f, ("Pod1.Size", -0.27f), ("Pod2.Size", -0.24f), ("Pod3.Size", -0.15f), ("Pod1.r", 0.24f), ("Pod2.r", 0.42f), ("Pod3.r", 0.62f), ("Pod2.p", 0.18f), ("Pod3.p", 0.2f), ("ElbowL.Size", -0.5f), ("ElbowR.Size", -0.5f), ("KneeL.Size", -0.4f), ("KneeR.Size", -0.4f), ("Palm.Size", -0.6f), ("Face.Size", -0.5f)),
                (t, s) => { for (int i = 1; i <= 5; i++) s[$"Sac{i}.Size"] += 0.12f * Within(t, 0.1f, 0.8f) - 0.72f * Geo.Smooth(0.7f + i * 0.2f, 1.5f + i * 0.2f, t); })),
        ];
    }
}

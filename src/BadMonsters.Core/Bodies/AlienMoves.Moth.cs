using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// It is always in the air, and its wings never stop unless it glides, dives or dies. Fore and hind wings beat together, the hind
/// ones a little late; the body sinks while they rise. Lamp, legs and feelers only follow. Its feet never touch the ground, so
/// nothing can slide.
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>The root does not turn, so its pull is free to say how still the wings are held: 0 they beat, 1 they do not.</summary>
    private const string Held = "Root.p";

    /// <summary>One moment of the beat.</summary>
    /// <param name="beat">Beats since the start. At a whole number the wings are highest.</param>
    private static void WingBeat(float beat, Stance s, float stroke, float lift = 0.07f)
    {
        stroke *= 1 - Geo.Clamp01(s[Held]);
        s.Add("ForeWing1*.r", stroke * (Wave(beat) + 0.10f)); s.Add("ForeWing2*.r", stroke * 0.55f * Wave(beat - 0.15f));
        s.Add("HindWing1*.r", stroke * (0.86f * Wave(beat - 0.05f) + 0.06f)); s.Add("HindWing2*.r", stroke * 0.45f * Wave(beat - 0.20f));
        // On the way down the front edges dip.
        s.Add("ForeWing1*.p", stroke * 0.42f * Wave(beat - 0.25f)); s.Add("HindWing1*.p", stroke * 0.25f * Wave(beat - 0.30f));
        s["Y"] -= lift * stroke * Wave(beat - 0.22f); s["Pitch"] += 0.05f * stroke * Wave(beat - 0.10f);
        s["Lamp1.p"] += 0.07f * stroke * Wave(beat - 0.30f);
        s.Add("UpperF*.r", 0.05f * stroke * Wave(beat)); s.Add("UpperB*.r", 0.05f * stroke * Wave(beat - 0.2f));
    }

    /// <summary>What it does besides, on the spot: drifts about, feels ahead, lets its lamp sway.</summary>
    private static void Flutter(float t, Stance s, int beats, float stroke = 0.62f, float drift = 1)
    {
        WingBeat(t * beats, s, stroke);
        s["X"] += 0.09f * drift * MathF.Sin(t * MathF.Tau); s["Y"] += 0.05f * drift * MathF.Sin(t * MathF.Tau * 2 + 0.5f); s["Z"] += 0.05f * drift * MathF.Sin(t * MathF.Tau + 1.2f);
        s["Roll"] -= 0.05f * drift * Wave(t); s["Lamp2.p"] += 0.05f * MathF.Sin(t * MathF.Tau * 2); s["Lamp1.y"] += 0.06f * drift * MathF.Sin(t * MathF.Tau + 0.8f);
        s["FeelerL.p"] += 0.10f * MathF.Sin(t * MathF.Tau * 3); s["FeelerR.p"] += 0.10f * MathF.Sin(t * MathF.Tau * 2 + 1);
    }

    /// <summary>Legs drawn up against the body and back, as in fast flight.</summary>
    private static void Tuck(Stance s, float much) { foreach (string row in (string[])["F", "M", "B"]) { s.Add($"Upper{row}*.p", 0.55f * much); s.Add($"Lower{row}*.p", 0.75f * much); } }

    private static (string, float)[] Six5(float upper, float lower, float spread = 0) =>
        [.. new[] { "F", "M", "B" }.SelectMany(r => new[] { ($"Upper{r}*.p", upper), ($"Lower{r}*.p", lower), ($"Upper{r}*.r", spread) })];

    private static (string, float)[] Curl(float each) => [("Lamp1.p", each * 0.8f), ("Lamp2.p", each), ("Lamp3.p", each * 1.1f)];

    private (string, Func<Clip>)[] MothMoves()
    {
        // Wings swept back along the body; hanging from above in a fall; spread flat.
        (string, float)[] swept = [("ForeWing1*.y", 0.75f), ("ForeWing1*.r", -0.05f), ("ForeWing2*.y", 0.12f), ("HindWing1*.y", 0.15f), ("HindWing1*.r", -0.08f)];
        (string, float)[] sinking = [(Held, 1), ("Pitch", -0.10f), ("ForeWing1*.r", 0.62f), ("ForeWing2*.r", 0.22f), ("HindWing1*.r", 0.50f), ("HindWing2*.r", 0.18f), .. Six5(-0.10f, 0.25f, 0.30f), .. Curl(0.10f)];
        // Sits on its legs, wings laid back like a roof over its lamp.
        (string, float)[] sits = [(Held, 1), ("Y", -0.93f), ("Pitch", 0), ("ForeWing1*.y", 0.72f), ("ForeWing1*.r", -0.24f), ("ForeWing2*.r", -0.10f), ("HindWing1*.y", 0.10f), ("HindWing1*.r", -0.26f), .. Six5(0, 0, 0.35f), .. Curl(0.05f), ("Feeler*.p", 0.20f)];
        return
        [
            ("Idle", () => Stay("Idle", 3.0f, (t, s) => Flutter(t, s, 9))),
            // Looks to both sides.
            ("Idle2", () => Stay("Idle2", 5.0f, (t, s) =>
            {
                Flutter(t, s, 15);
                float look = Within(t, 0.05f, 0.46f, 0.08f) - Within(t, 0.52f, 0.93f, 0.08f);
                s["Yaw"] += look * 0.50f; s["Head.y"] += look * 0.30f; s["Roll"] -= look * 0.16f; s["X"] += look * 0.12f; s["Lamp1.y"] += look * 0.18f; s["Head.p"] += MathF.Abs(look) * 0.12f;
            })),
            // Draws a feeler through its front legs.
            ("Idle3", () => Stay("Idle3", 4.0f, (t, s) =>
            {
                Flutter(t, s, 12, 0.58f, 0.6f);
                foreach (var (f, from) in new[] { ("L", 0.06f), ("R", 0.50f) })
                {
                    float on = Within(t, from, from + 0.40f, 0.08f), rub = MathF.Sin(t * MathF.Tau * 10);
                    s[$"Feeler{f}.p"] += on * (0.75f + 0.10f * rub); s[$"UpperF{f}.p"] -= on * (0.95f + 0.12f * rub); s[$"LowerF{f}.p"] -= on * (0.55f - 0.15f * rub); s["Head.p"] += on * 0.18f; s["Head.r"] += on * (f == "L" ? -0.14f : 0.14f);
                }
            })),
            ("Walk", () => Glide("Walk", 0.96f, 3.2f, 0, (t, s) => { WingBeat(t * 3, s, 0.62f); s["Pitch"] += 0.10f; s["Roll"] += 0.04f * Wave(t); s["Lamp1.y"] += 0.05f * MathF.Sin(t * MathF.Tau); Tuck(s, 0.25f); })),
            ("Run", () => Glide("Run", 0.96f, 9.5f, 0, (t, s) => { WingBeat(t * 4, s, 0.72f, 0.06f); s["Pitch"] += 0.26f; s.Add("ForeWing1*.y", 0.14f); s["Roll"] += 0.05f * Wave(t); s["Lamp1.p"] += 0.10f; s["Lamp1.y"] += 0.05f * MathF.Sin(t * MathF.Tau); Tuck(s, 0.9f); s.Add("Feeler*.p", -0.30f); })),
            ("Sprint", () => Glide("Sprint", 0.60f, 12.5f, 0, (t, s) => { WingBeat(t * 3, s, 0.78f, 0.05f); s["Pitch"] += 0.36f; s.Add("ForeWing1*.y", 0.26f); s["Lamp1.p"] += 0.18f; s["Lamp1.y"] += 0.04f * MathF.Sin(t * MathF.Tau); Tuck(s, 1.1f); s.Add("Feeler*.p", -0.45f); })),
            // Low and quiet, with small beats.
            ("Sneak", () => Glide("Sneak", 1.6f, 1.6f, 0, (t, s) => { WingBeat(t * 5, s, 0.36f); s["Y"] -= 0.34f; s["Pitch"] += 0.08f; s.Add("ForeWing1*.r", 0.26f); s.Add("HindWing1*.r", 0.22f); s["Roll"] += 0.04f * Wave(t); s["Lamp1.p"] += 0.10f; Tuck(s, 0.5f); })),
            // Wings held out: it sinks a little and tips from side to side on the air.
            ("Glide", () => Glide("Glide", 2.4f, 7.5f, 0, (t, s) =>
            {
                s["Pitch"] += 0.06f + 0.02f * Wave(t * 2); s["Roll"] += 0.10f * Wave(t); s["Yaw"] += 0.04f * MathF.Sin(t * MathF.Tau); s["Y"] += 0.03f * MathF.Sin(t * MathF.Tau * 2);
                s.Add("ForeWing1*.r", 0.02f + 0.03f * Wave(t * 2)); s.Add("ForeWing2*.r", 0.12f + 0.035f * Wave(t * 6)); s.Add("HindWing1*.r", 0.05f + 0.02f * Wave(t * 2 - 0.1f)); s.Add("HindWing2*.r", 0.05f + 0.03f * Wave(t * 6 - 0.2f));
                s["ForeWing2L.p"] += 0.10f * Wave(t); s["ForeWing2R.p"] -= 0.10f * Wave(t); s["Lamp1.y"] -= 0.05f * Wave(t - 0.2f); Tuck(s, 0.9f); s.Add("Feeler*.p", -0.25f);
            })),
            ("WalkBack", () => Glide("WalkBack", 0.96f, 2.4f, 180, (t, s) => { WingBeat(t * 3, s, 0.66f); s["Pitch"] -= 0.24f; s["Lamp1.p"] -= 0.08f; })),
            ("WalkLeft", () => Glide("WalkLeft", 0.96f, 2.8f, 90, (t, s) => { WingBeat(t * 3, s, 0.62f); s["Roll"] -= 0.24f; s["Lamp1.y"] += 0.08f; })),
            ("WalkRight", () => Glide("WalkRight", 0.96f, 2.8f, -90, (t, s) => { WingBeat(t * 3, s, 0.62f); s["Roll"] += 0.24f; s["Lamp1.y"] -= 0.08f; })),
            // Somebody hangs in its legs: it works hard, and is pulled down between two beats.
            ("Drag", () => Glide("Drag", 1.44f, 2.6f, 0, (t, s) =>
            {
                WingBeat(t * 6, s, 0.86f, 0.13f); s["Y"] += 0.35f; s["Pitch"] -= 0.12f - 0.05f * Wave(t); s["Roll"] += 0.09f * MathF.Sin(t * MathF.Tau); s["Head.p"] += 0.25f;
                foreach (string row in (string[])["F", "M", "B"]) { float ahead = row == "F" ? 0.55f : row == "M" ? 0.05f : -0.40f; s.Add($"Upper{row}*.p", ahead); s.Add($"Upper{row}*.r", 0.15f); s.Add($"Lower{row}*.r", -0.75f); }
                foreach (var (n, v) in Curl(-0.16f)) s.Add(n, v);
            })),
            ("TurnLeft", () => Stay("TurnLeft", 1.2f, (t, s) => Veer(t, s, 1)) with { Turn = 110 / _slow }),
            ("TurnRight", () => Stay("TurnRight", 1.2f, (t, s) => Veer(t, s, -1)) with { Turn = -110 / _slow }),
            ("Notice", () => Fly("Notice", 1.6f, 5, null, new Score(this)
                .At(0.18f, [("Y", 0.22f), ("Z", -0.12f), ("Pitch", -0.30f), ("Feeler*.p", -0.45f), .. Six5(-0.15f, 0, 0.35f)]).At(0.60f, ("Y", 0.26f), ("Yaw", 0.14f), ("Pitch", -0.16f), ("Head.y", 0.15f))
                .At(1.05f, [("Y", 0.08f), ("Z", 0.10f), ("Pitch", 0.12f), ("Yaw", -0.08f), ("Head.y", -0.10f), ("Feeler*.p", 0.10f), .. Six5(0, 0, 0)]).Home(1.6f))),
            // Rears up, spreads all four wings so that their eyes stare, and shivers.
            ("Roar", () => Fly("Roar", 2.6f, 8, 0.70f, new Score(this)
                .At(0.40f, [("Y", -0.10f), ("Pitch", 0.22f), .. Curl(0.08f)]).At(0.70f, [("Y", 0.34f), ("Pitch", -0.95f), (Held, 1), ("ForeWing1*.r", 0.02f), ("ForeWing1*.y", -0.22f), ("ForeWing2*.r", 0.06f), ("HindWing1*.r", 0.04f), ("HindWing1*.y", -0.10f), ("Head.p", 0.60f), .. Six5(-0.30f, -0.1f, 0.65f), .. Curl(-0.16f), ("Feeler*.p", -0.35f)])
                .At(1.90f, ("Y", 0.20f), ("Pitch", -0.90f), (Held, 0.85f), ("ForeWing1*.r", 0.02f), ("Head.p", 0.55f)).Home(2.6f), (t, s) =>
                {
                    float on = Within(t, 0.62f, 2.0f);
                    s.Add("ForeWing1*.r", MathF.Sin(t * 40) * 0.045f * on); s.Add("ForeWing2*.r", MathF.Sin(t * 40 - 0.8f) * 0.06f * on); s.Add("HindWing1*.r", MathF.Sin(t * 40 - 0.5f) * 0.05f * on); s["Lamp3.p"] += MathF.Sin(t * 26) * 0.10f * on; s["Yaw"] += MathF.Sin(t * 5) * 0.10f * on;
                })),
            // The sting shows, and it sways from side to side in front of somebody.
            ("Threaten", () => Fly("Threaten", 2.8f, 9, null, new Score(this)
                .At(0.40f, [("Pitch", -0.50f), ("Head.p", 0.35f), .. Curl(-0.34f), .. Six5(-0.2f, 0, 0.45f)]).At(2.20f, [("Pitch", -0.48f), ("Head.p", 0.35f), .. Curl(-0.32f), .. Six5(-0.2f, 0, 0.45f)]).Home(2.8f), (t, s) =>
                {
                    float on = Within(t, 0.3f, 2.4f, 0.35f), weave = MathF.Sin((t - 0.3f) * MathF.Tau * 0.95f);
                    s["X"] += weave * 0.30f * on; s["Roll"] -= weave * 0.24f * on; s["Yaw"] -= weave * 0.10f * on; s["Lamp3.p"] -= MathF.Max(0, MathF.Sin(t * 12)) * 0.22f * on;
                })),
            // Swings its lamp forward under itself and stings.
            ("Attack", () => Fly("Attack", 1.4f, 5, 0.52f, new Score(this)
                .At(0.30f, [("Z", -0.22f), ("Y", 0.20f), ("Pitch", 0.16f), .. Curl(0.20f)]).At(0.50f, [("Z", 0.52f), ("Y", 0.12f), ("Pitch", -0.85f), ("Head.p", 0.55f), .. Curl(-0.55f), ("Sting.p", -0.25f), .. Six5(-0.35f, 0, 0.45f), ("ForeWing1*.r", 0.25f)])
                .At(0.62f, [("Z", 0.56f), ("Pitch", -0.78f), .. Curl(-0.60f)]).At(0.92f, [("Z", 0.15f), ("Y", 0.10f), ("Pitch", -0.20f), ("Head.p", 0.15f), .. Curl(-0.10f), ("Sting.p", 0), .. Six5(0, 0, 0.10f), ("ForeWing1*.r", 0)]).Home(1.4f))),
            // Beats somebody with both wings.
            ("Attack2", () => Fly("Attack2", 1.3f, 4, 0.50f, new Score(this)
                .At(0.30f, [(Held, 1), ("Z", -0.12f), ("Y", 0.18f), ("Pitch", -0.62f), ("ForeWing1*.r", 0.85f), ("ForeWing2*.r", 0.30f), ("HindWing1*.r", 0.60f), .. Six5(-0.2f, 0, 0.3f)]).At(0.50f, ("Z", 0.42f), ("Y", 0.02f), ("Pitch", -0.30f), ("ForeWing1*.r", -0.80f), ("ForeWing2*.r", -0.35f), ("ForeWing1*.y", -0.35f), ("HindWing1*.r", -0.60f))
                .At(0.72f, (Held, 0.7f), ("Z", 0.25f), ("ForeWing1*.r", 0.15f), ("ForeWing2*.r", 0.1f), ("ForeWing1*.y", 0), ("HindWing1*.r", 0.1f)).Home(1.3f))),
            // Grabs with all six legs, stings twice.
            ("Attack3", () => Fly("Attack3", 2.2f, 8, 0.58f, new Score(this)
                .At(0.34f, [("Y", 0.30f), ("Z", -0.05f), ("Pitch", -0.40f), .. Six5(-0.30f, 0, 0.75f), .. Curl(0.12f)]).At(0.58f, [("Y", -0.10f), ("Z", 0.55f), ("Pitch", -0.70f), ("Head.p", 0.40f), .. Curl(0.05f)]).At(0.72f, [.. Six5(-0.55f, -0.25f, -0.10f)])
                .At(0.86f, [.. Curl(-0.60f)]).At(1.05f, [.. Curl(-0.25f)]).At(1.24f, [.. Curl(-0.62f), ("Y", 0.02f)]).At(1.50f, [("Z", 0.35f), ("Pitch", -0.45f), .. Curl(-0.15f), .. Six5(0, 0, 0.5f)]).Home(2.2f))),
            // Rises, folds its wings back, drops like a stone, and swings its sting ahead in the last moment.
            ("Dive", () => Fly("Dive", 2.6f, 9, 1.08f, new Score(this)
                .At(0.42f, [("Y", 0.55f), ("Z", -0.45f), ("Pitch", -0.40f), (Held, 0), .. Curl(0.08f)]).At(0.68f, [("Y", 0.62f), ("Z", -0.25f), ("Pitch", 0.75f), (Held, 1), .. swept, .. Six5(0.55f, 0.6f), ("Feeler*.p", -0.45f), .. Curl(0.10f)])
                .At(0.92f, [("Y", 0.22f), ("Z", 0.55f), ("Pitch", 0.55f), .. swept, .. Six5(0.45f, 0.6f)]).At(1.08f, [("Y", -0.10f), ("Z", 1.05f), ("Pitch", -0.60f), ("Head.p", 0.35f), .. Curl(-0.52f), ("Sting.p", -0.25f), ("ForeWing1*.y", 0.10f), ("ForeWing2*.y", 0), ("ForeWing1*.r", 0.55f), ("HindWing1*.r", 0.45f), .. Six5(-0.2f, 0, 0.5f), ("Feeler*.p", 0)])
                .At(1.24f, [("Y", -0.08f), ("Z", 1.10f), .. Curl(-0.56f), ("ForeWing1*.r", 0.15f), ("HindWing1*.r", 0.1f), (Held, 0.6f)]).At(1.60f, [("Y", 0.25f), ("Z", 0.70f), ("Pitch", -0.35f), ("Head.p", 0.15f), (Held, 0), ("ForeWing1*.r", 0), .. Curl(-0.12f), ("Sting.p", 0)]).Home(2.6f))),
            // Hangs over something and drinks.
            ("Eat", () => Stay("Eat", 3.0f, (t, s) =>
            {
                Flutter(t, s, 9, 0.50f, 0.3f);
                float sip = 0.5f - 0.5f * Wave(t * 4);
                s["Y"] -= 0.42f; s["Pitch"] += 0.38f; s["Head.p"] += 0.40f + 0.14f * sip; s.Add("ForeWing1*.r", 0.28f); s.Add("HindWing1*.r", 0.24f); s["Lamp1.p"] += 0.14f; s["Lamp2.p"] += 0.05f * sip; s.Add("Feeler*.p", 0.20f * sip);
                foreach (string row in (string[])["F", "M", "B"]) s.Add($"Upper{row}*.r", 0.25f);
            })),
            ("Hit", () => Fly("Hit", 0.9f, 3, null, new Score(this).At(0.09f, [("Z", -0.34f), ("Pitch", -0.38f), ("ForeWing1*.r", 0.30f), .. Six5(-0.3f, 0, 0.3f)]).At(0.30f, [("Z", -0.44f), ("Y", -0.20f), ("Pitch", 0.12f), ("ForeWing1*.r", 0), .. Curl(-0.10f)]).Home(0.9f))),
            ("HitBack", () => Fly("HitBack", 0.9f, 3, null, new Score(this).At(0.09f, [("Z", 0.34f), ("Pitch", 0.40f), ("ForeWing1*.r", 0.25f), .. Curl(0.20f)]).At(0.30f, [("Z", 0.44f), ("Y", -0.20f), ("Pitch", -0.12f), ("ForeWing1*.r", 0), .. Curl(-0.05f)]).Home(0.9f))),
            ("HitLeft", () => Knock("HitLeft", 1)), ("HitRight", () => Knock("HitRight", -1)),
            // Loses the air, tumbles, catches itself just above the ground.
            ("Stagger", () => Fly("Stagger", 2.2f, 7, null, new Score(this)
                .At(0.16f, [("Z", -0.45f), ("Pitch", -0.50f), (Held, 0.8f), ("ForeWing1*.r", 0.45f), .. Six5(-0.3f, 0, 0.4f)]).At(0.55f, ("Z", -0.60f), ("Y", -0.45f), ("Roll", 0.60f), ("Yaw", 0.40f), ("Pitch", 0.20f), ("ForeWing1L.r", 0.60f), ("ForeWing1R.r", 0.10f), ("X", -0.25f))
                .At(0.95f, ("Y", -0.50f), ("Roll", -0.45f), ("Yaw", -0.20f), ("X", 0.20f), (Held, 0), ("ForeWing1*.r", 0.05f)).At(1.45f, [("Y", 0.06f), ("Roll", 0.16f), ("X", 0), ("Yaw", 0.05f), ("Pitch", -0.08f), ("Z", -0.20f), .. Six5(0, 0, 0)]).Home(2.2f))),
            // One great beat upward.
            ("Jump", () => Fly("Jump", 0.9f, 2, 0.45f, new Score(this).At(0.28f, (Held, 1), ("Y", -0.22f), ("Pitch", 0.05f), ("ForeWing1*.r", 0.85f), ("ForeWing2*.r", 0.28f), ("HindWing1*.r", 0.70f)).At(0.50f, [("Y", 0.40f), ("Pitch", -0.22f), ("ForeWing1*.r", -0.70f), ("ForeWing2*.r", -0.30f), ("HindWing1*.r", -0.55f), .. Six5(0.3f, 0.3f)]).At(0.90f, [("Y", 0), .. sinking]))),
            ("Fall", () => Make("Fall", true, 1.2f, default, null, t =>
            {
                var s = _ready.Copy();
                foreach (var (n, v) in sinking) s.Add(n, v);
                s["Roll"] += 0.16f * Wave(t); s["Pitch"] += 0.10f * MathF.Sin(t * MathF.Tau); s["Yaw"] += 0.06f * MathF.Sin(t * MathF.Tau);
                s["ForeWing1L.r"] += 0.12f * Wave(t - 0.2f); s["ForeWing1R.r"] += 0.12f * Wave(t - 0.1f); s.Add("ForeWing2*.r", 0.12f * Wave(t * 6)); s.Add("HindWing2*.r", 0.12f * Wave(t * 6 - 0.3f)); s["Lamp2.p"] += 0.10f * Wave(t * 2);
                return s;
            }, (_, _) => [], false, new(0, -5, 0))),
            ("Land", () => Fly("Land", 1.2f, 4, 0.16f, new Score(this).At(0, [("Y", 0), .. sinking]).At(0.18f, ("Y", -0.32f), ("ForeWing1*.r", -0.45f), ("ForeWing2*.r", -0.15f), ("HindWing1*.r", -0.35f), ("Pitch", -0.10f)).At(0.48f, [(Held, 0), ("Y", 0.12f), ("Pitch", -0.05f), ("ForeWing1*.r", 0), ("ForeWing2*.r", 0), ("HindWing1*.r", 0), ("HindWing2*.r", 0), .. Six5(0, 0, 0)]).Home(1.2f))),
            ("LieDown", () => Fly("LieDown", 2.6f, 5, null, new Score(this).At(0.8f, [(Held, 0.2f), ("Y", -0.45f), .. Six5(0, 0, 0.35f)]).At(1.35f, (Held, 0.75f), ("Y", -0.90f), ("ForeWing1*.r", 0.35f), ("HindWing1*.r", 0.25f)).At(1.65f, (Held, 1), ("Y", -0.93f), ("ForeWing1*.r", 0.35f), ("HindWing1*.r", 0.25f)).At(2.6f, sits))),
            ("Sleep", () => Stay("Sleep", 4.8f, (t, s) => { foreach (var (n, v) in sits) s.Add(n, v); float air = 0.5f - 0.5f * Wave(t); s["Y"] += 0.015f * air; s.Add("ForeWing1*.r", 0.05f * air); s.Add("HindWing1*.r", 0.03f * air); s["Lamp2.p"] += 0.05f * air; s.Add("Feeler*.p", 0.04f * MathF.Sin(t * MathF.Tau * 2)); }, true)),
            ("WakeUp", () => Fly("WakeUp", 2.0f, 5, null, new Score(this).At(0, sits).At(0.35f, ("ForeWing1*.y", 0), ("ForeWing1*.r", 0.70f), ("ForeWing2*.r", 0.15f), ("HindWing1*.y", 0), ("HindWing1*.r", 0.55f), ("Y", -0.96f), ("Feeler*.p", -0.2f)).At(0.60f, ("ForeWing1*.r", -0.35f), ("ForeWing2*.r", -0.15f), ("HindWing1*.r", -0.30f), ("Y", -0.62f), ("Pitch", -0.20f)).At(0.95f, (Held, 0.4f), ("ForeWing1*.r", 0.20f), ("ForeWing2*.r", 0), ("HindWing1*.r", 0.15f), ("Y", -0.25f)).At(1.35f, [(Held, 0), ("Y", 0.08f), ("ForeWing1*.r", 0), ("HindWing1*.r", 0), ("Pitch", 0.04f), .. Six5(0, 0, 0), .. Curl(0)]).Home(2.0f))),
            // The wings stop in mid-air. It spins down like a leaf and lies with one wing up.
            ("Death", () => Fly("Death", 3.0f, 9, null, new Score(this)
                .At(0.22f, [("Y", 0.25f), ("Pitch", -0.70f), (Held, 1), ("Limp", 0), ("Roll", 0), ("Yaw", 0), ("ForeWing1*.r", 0.50f), ("HindWing1*.r", 0.40f), .. Curl(-0.30f), .. Six5(-0.4f, 0, 0.4f)]).At(0.60f, ("Y", 0.05f), ("Roll", 0.45f), ("Yaw", 0.9f), ("Pitch", 0.10f), ("ForeWing1*.r", 0.55f), ("Limp", 0.35f))
                .At(1.05f, ("Y", -1.02f), ("Roll", 0.30f), ("Yaw", 2.0f), ("Pitch", 0.30f), ("Limp", 0.7f), ("ForeWing1*.r", 0.35f)).At(1.22f, ("Y", -0.94f), ("Roll", 0.10f), ("Pitch", 0.05f)).At(1.48f, [("Y", -1.09f), ("Roll", 0.16f), ("Yaw", 2.2f), ("Pitch", 0.04f), ("Limp", 1), ("ForeWing1*.r", 0), ("HindWing1*.r", 0), .. Curl(0), .. Six5(0, 0, 0.6f)])
                .At(1.9f, ("ForeWing1L.r", 0.22f)).At(2.3f, ("ForeWing1L.r", 0)))),
            // Shot out of the air: thrown back over, and down on its side.
            ("Death2", () => Fly("Death2", 2.6f, 8, null, new Score(this)
                .At(0.10f, [("Z", -0.45f), ("Pitch", -0.70f), ("Y", 0.10f), (Held, 1), ("Limp", 0.2f), ("ForeWing1*.r", -0.35f), .. Six5(-0.5f, -0.2f, 0.4f), .. Curl(-0.35f)]).At(0.50f, ("Z", -1.10f), ("Y", -0.70f), ("Pitch", -0.95f), ("Roll", -0.50f), ("Limp", 0.6f), ("ForeWing1*.r", 0))
                .At(0.74f, ("Y", -1.02f), ("Pitch", -0.45f), ("Roll", -0.42f), ("Z", -1.30f), ("HindWing1*.r", 0.25f)).At(0.90f, ("Y", -0.93f), ("Pitch", -0.20f), ("Z", -1.42f)).At(1.18f, [("Y", -1.08f), ("Pitch", 0), ("Roll", -0.24f), ("Yaw", -0.35f), ("Z", -1.50f), ("Limp", 1), ("HindWing1*.r", 0.16f), ("HindWing2*.r", 0.10f), .. Curl(0), .. Six5(0, 0, 0.3f)]))),
        ];
    }

    /// <summary>Leans into a turn; the outer wing beats harder.</summary>
    private static void Veer(float t, Stance s, float side)
    {
        WingBeat(t * 4, s, 0.60f);
        s["Roll"] -= side * 0.30f; s["Head.y"] += side * 0.22f; s["Lamp1.y"] -= side * 0.20f;
        string outer = side > 0 ? "R" : "L";
        s[$"ForeWing1{outer}.r"] -= side * 0.14f * Wave(t * 4); s[$"HindWing1{outer}.r"] -= side * 0.10f * Wave(t * 4 - 0.05f);
    }

    /// <summary>A movement in the air, with the wings beating on below the keys. A whole number of beats, so that it joins the idle at both ends.</summary>
    private Clip Fly(string name, float seconds, int beats, float? contact, Score score, Action<float, Stance>? extra = null) =>
        Once(name, seconds, contact, score, (t, s) => { extra?.Invoke(t, s); WingBeat(t / seconds * beats, s, 0.62f); });

    private Clip Knock(string name, float side) => Fly(name, 0.9f, 3, null, new Score(this)
        .At(0.09f, [("X", -0.34f * side), ("Roll", 0.42f * side), ("ForeWing1*.r", 0.25f), .. Six5(0, 0, 0.3f)]).At(0.30f, ("X", -0.44f * side), ("Y", -0.20f), ("Roll", -0.18f * side), ("Yaw", 0.20f * side), ("ForeWing1*.r", 0)).Home(0.9f));
}

namespace BadMonsters.Core.Bodies;

/// <summary>It swims through the air: a slow wave runs from its body out into the tips of its wings. Nothing about it is quick, only the drop.</summary>
internal sealed partial class AlienMoves
{
    /// <summary>One moment of the stroke. At a whole number of beats the wings are highest.</summary>
    private static void Row(float beat, Stance s, float stroke, float heave = 0.10f)
    {
        stroke *= 1 - Geo.Clamp01(s[Held]);
        s.Add("Wing1*.r", stroke * (Wave(beat) + 0.12f)); s.Add("Wing2*.r", stroke * 0.85f * Wave(beat - 0.13f)); s.Add("Wing3*.r", stroke * 0.95f * Wave(beat - 0.28f));
        s.Add("Wing1*.p", stroke * 0.22f * Wave(beat - 0.25f)); s.Add("Wing3*.p", stroke * 0.30f * Wave(beat - 0.45f));
        s["Y"] -= heave * stroke / 0.4f * Wave(beat - 0.20f); s["Pitch"] += 0.05f * stroke / 0.4f * Wave(beat - 0.08f); s["Tail1.p"] += 0.06f * Wave(beat - 0.35f); s["Tail3.p"] += 0.06f * Wave(beat - 0.55f);
        s.Add("Shear*.p", 0.05f * Wave(beat - 0.1f));
    }
    /// <summary>All six clasps: inward around something, or outward.</summary>
    private static (string, float)[] Clasp(float upper, float lower) => [.. new[] { "F", "M", "B" }.SelectMany(r => new[] { ($"Upper{r}*.r", upper), ($"Lower{r}*.r", lower) })];
    private static (string, float)[] Spread(float one, float two, float three, float back = 0) => [("Wing1*.r", one), ("Wing2*.r", two), ("Wing3*.r", three), ("Wing1*.y", back)];

    private (string, Func<Clip>)[] LeechRayMoves()
    {
        const float down = -1.96f;
        Clip Swim(string name, float seconds, int beats, float? contact, Score score, Action<float, Stance>? extra = null) => Once(name, seconds, contact, score, (t, s) => { extra?.Invoke(t, s); Row(t / seconds * beats, s, 0.38f); });
        static void Hover(float t, Stance s, int beats, float stroke = 0.36f) { Row(t * beats, s, stroke); s["X"] += 0.10f * MathF.Sin(t * MathF.Tau); s["Z"] += 0.08f * MathF.Sin(t * MathF.Tau + 1.2f); s["Roll"] -= 0.05f * Wave(t); s["Tail1.y"] += 0.10f * MathF.Sin(t * MathF.Tau + 0.8f); }
        Clip Push(string name, float side) => Swim(name, 1.4f, 1, null, new Score(this).At(0.12f, ("X", -0.40f * side), ("Roll", 0.30f * side), ("Tail1.y", 0.3f * side)).At(0.45f, ("X", -0.52f * side), ("Y", -0.22f), ("Roll", -0.14f * side), ("Yaw", 0.12f * side)).Home(1.4f));
        static void Lean(float t, Stance s, float side) { Row(t, s, 0.36f); s["Roll"] -= side * 0.32f; s["Tail1.y"] -= side * 0.22f; s["Tail2.y"] -= side * 0.12f; }
        (string, float)[] sinking = [(Held, 1), ("Pitch", -0.06f), .. Spread(0.30f, 0.25f, 0.25f), .. Clasp(0.20f, 0.2f)];
        (string, float)[] lies = [(Held, 1), ("Y", down), ("Pitch", 0), ("Roll", 0), .. Spread(-0.02f, 0.02f, 0.10f), .. Clasp(0.95f, 0.70f), ("Tail1.p", 0)];
        (string, float)[] dead = [("Y", down - 0.02f), ("Pitch", 0), .. Spread(-0.04f, 0.03f, 0.12f), .. Clasp(0.95f, 0.75f)];
        void Load(Stance s) { foreach (var (n, v) in Clasp(-0.05f, 0.30f)) s.Add(n, v); }
        return
        [
            ("Idle", () => Stay("Idle", 4.8f, (t, s) => Hover(t, s, 3))),
            // Tips to one side and to the other, and shows its lamps.
            ("Idle2", () => Stay("Idle2", 6.4f, (t, s) => { Hover(t, s, 4); float look = Within(t, 0.06f, 0.46f, 0.12f) - Within(t, 0.54f, 0.94f, 0.12f); s["Roll"] += 0.34f * look; s["Yaw"] += 0.16f * look; s["Tail1.y"] += 0.20f * look; })),
            // Opens and closes its clasps, one pair after another.
            ("Idle3", () => Stay("Idle3", 4.8f, (t, s) => { Hover(t, s, 3); float k = 0; foreach (string r in (string[])["F", "M", "B"]) { float on = Within(t, 0.12f + k, 0.52f + k, 0.10f); s.Add($"Upper{r}*.r", 0.55f * on); s.Add($"Lower{r}*.r", 0.35f * on * MathF.Sin(t * MathF.Tau * 5)); k += 0.14f; } })),
            ("Walk", () => Glide("Walk", 1.5f, 2.4f, 0, (t, s) => { Row(t, s, 0.40f); s["Pitch"] += 0.04f; })),
            ("Run", () => Glide("Run", 1.1f, 6.5f, 0, (t, s) => { Row(t, s, 0.50f, 0.13f); s["Pitch"] += 0.10f; s.Add("Wing1*.y", 0.08f); s.Add("Wing3*.y", 0.10f); foreach (var (n, v) in Clasp(-0.15f, -0.15f)) s.Add(n, v); })),
            ("Sprint", () => Glide("Sprint", 0.9f, 9.0f, 0, (t, s) => { Row(t, s, 0.56f, 0.13f); s["Pitch"] += 0.15f; s.Add("Wing1*.y", 0.14f); s.Add("Wing3*.y", 0.18f); foreach (var (n, v) in Clasp(-0.20f, -0.20f)) s.Add(n, v); })),
            ("Sneak", () => Glide("Sneak", 2.4f, 1.3f, 0, (t, s) => { Row(t, s, 0.20f, 0.05f); s["Y"] -= 0.75f; s["Pitch"] += 0.03f; s["Roll"] += 0.04f * Wave(t); })),
            // Wings held out, tips up. It rocks a little.
            ("Glide", () => Glide("Glide", 3.6f, 5.5f, 0, (t, s) => { foreach (var (n, v) in Spread(0.06f + 0.03f * Wave(t * 2), 0.06f + 0.03f * Wave(t * 2 - 0.1f), 0.16f + 0.05f * Wave(t * 3))) s.Add(n, v); s["Roll"] += 0.10f * Wave(t); s["Yaw"] += 0.03f * MathF.Sin(t * MathF.Tau); s["Pitch"] += 0.04f + 0.02f * Wave(t * 2); s["Y"] += 0.05f * MathF.Sin(t * MathF.Tau * 2); s["Tail1.y"] -= 0.08f * Wave(t - 0.2f); })),
            ("WalkBack", () => Glide("WalkBack", 1.6f, 1.6f, 180, (t, s) => { Row(t, s, 0.40f); s["Pitch"] -= 0.14f; })),
            ("WalkLeft", () => Glide("WalkLeft", 1.6f, 1.9f, 90, (t, s) => { Row(t, s, 0.38f); s["Roll"] -= 0.18f; s["Tail1.y"] += 0.10f; })),
            ("WalkRight", () => Glide("WalkRight", 1.6f, 1.9f, -90, (t, s) => { Row(t, s, 0.38f); s["Roll"] += 0.18f; s["Tail1.y"] -= 0.10f; })),
            ("Drag", () => Glide("Drag", 1.3f, 2.0f, 0, (t, s) => { Row(t, s, 0.56f, 0.18f); s["Pitch"] -= 0.06f; s["Roll"] += 0.06f * MathF.Sin(t * MathF.Tau); Load(s); })),
            // With skitters in its clasps. The game hangs them there.
            ("Carry", () => Glide("Carry", 1.3f, 4.0f, 0, (t, s) => { Row(t, s, 0.52f, 0.14f); s["Pitch"] += 0.04f; Load(s); s["Tail1.p"] += 0.08f; })),
            ("TurnLeft", () => Stay("TurnLeft", 1.8f, (t, s) => Lean(t, s, 1)) with { Turn = 60 / _slow }), ("TurnRight", () => Stay("TurnRight", 1.8f, (t, s) => Lean(t, s, -1)) with { Turn = -60 / _slow }),
            ("Notice", () => Swim("Notice", 2.2f, 1, null, new Score(this).At(0.35f, ("Y", 0.20f), ("Z", -0.15f), ("Pitch", -0.20f), ("Shears.Open", 0.4f)).At(1.1f, ("Y", 0.14f), ("Yaw", 0.10f), ("Pitch", -0.08f)).At(1.6f, ("Yaw", -0.05f), ("Pitch", 0.04f), ("Shears.Open", 0)).Home(2.2f))),
            // Rears up and shows all its lamps and its mouth.
            ("Roar", () => Swim("Roar", 3.2f, 2, 0.90f, new Score(this).At(0.45f, ("Y", -0.12f), ("Pitch", 0.14f)).At(0.90f, [("Y", 0.30f), ("Pitch", -0.95f), (Held, 0.9f), .. Spread(0.10f, 0.05f, 0.10f, -0.10f), .. Clasp(0.70f, 0.30f), ("Shears.Open", 0.7f), ("Tail1.p", -0.25f)]).At(2.20f, ("Y", 0.22f), ("Pitch", -0.85f), (Held, 0.8f)).Home(3.2f),
                (t, s) => { float on = Within(t, 0.8f, 2.3f); s.Add("Wing2*.r", 0.03f * MathF.Sin(t * 26) * on); s.Add("Wing3*.r", 0.06f * MathF.Sin(t * 26 - 0.9f) * on); })),
            ("Threaten", () => Swim("Threaten", 3.0f, 2, null, new Score(this).At(0.5f, [("Y", -0.35f), ("Pitch", -0.35f), .. Clasp(0.60f, 0.20f), ("Shears.Open", 0.5f)]).At(2.2f, ("Y", -0.35f), ("Pitch", -0.32f)).Home(3.0f), (t, s) => { float on = Within(t, 0.4f, 2.4f, 0.4f), weave = MathF.Sin((t - 0.4f) * MathF.Tau * 0.75f); s["Roll"] += 0.20f * weave * on; s["X"] -= 0.25f * weave * on; s["Tail2.y"] += 0.30f * weave * on; })),
            // Comes down over somebody and strikes with its mouth.
            ("Attack", () => Swim("Attack", 2.2f, 1, 0.86f, new Score(this).At(0.45f, ("Y", 0.30f), ("Z", -0.30f), ("Pitch", -0.30f), ("Shears.Open", 0.6f)).At(0.86f, [("Y", -0.95f), ("Z", 0.60f), ("Pitch", 0.50f), .. Spread(0.35f, 0.20f, 0.10f), (Held, 0.6f), .. Clasp(0.40f, 0.1f)]).At(1.05f, ("Y", -0.92f), ("Z", 0.65f), ("Pitch", 0.35f), ("Shears.Open", 0)).At(1.55f, [("Y", -0.20f), ("Z", 0.25f), ("Pitch", -0.20f), (Held, 0), .. Spread(0, 0, 0), .. Clasp(0, 0)]).Home(2.2f))),
            // A slap with one wing.
            ("Attack2", () => Swim("Attack2", 1.9f, 1, 0.70f, new Score(this).At(0.40f, ("Roll", 0.35f), (Held, 1), ("Wing1L.r", 0.40f), ("Wing2L.r", 0.30f), ("Yaw", -0.15f)).At(0.72f, ("Y", -0.50f), ("Z", 0.20f), ("Roll", -0.40f), ("Wing1L.r", -0.45f), ("Wing2L.r", -0.35f), ("Wing3L.r", -0.25f), ("Yaw", 0.25f)).At(1.05f, ("Roll", -0.15f), ("Y", -0.25f), ("Wing1L.r", 0), ("Wing2L.r", 0), ("Wing3L.r", 0), (Held, 0.3f)).Home(1.9f))),
            // The sting of its tail, over its own back.
            ("Attack3", () => Swim("Attack3", 1.9f, 1, 0.72f, new Score(this).At(0.42f, ("Pitch", 0.20f), ("Y", -0.10f), ("Tail1.p", 0.30f), ("Tail2.p", 0.30f)).At(0.72f, ("Pitch", 0.55f), ("Y", -0.45f), ("Z", 0.30f), ("Tail1.p", -0.70f), ("Tail2.p", -0.70f), ("Tail3.p", -0.60f), ("Tail4.p", -0.40f)).At(0.95f, ("Tail1.p", -0.60f), ("Tail2.p", -0.55f)).Home(1.9f))),
            // Sinks onto something, closes its clasps and rises with it.
            ("Grab", () => Swim("Grab", 3.0f, 2, 1.20f, new Score(this).At(0.70f, [("Y", -0.70f), .. Clasp(0.70f, 0.30f)]).At(1.20f, [("Y", -1.05f), .. Clasp(0.60f, 0.35f)]).At(1.45f, [("Y", -1.02f), .. Clasp(-0.05f, 0.30f)]).At(2.30f, [("Y", 0.10f), ("Pitch", -0.05f), .. Clasp(-0.05f, 0.30f)]).At(3.0f, [("Y", 0), ("Pitch", 0), .. Clasp(-0.05f, 0.30f)]))),
            // Lets go of all it carries, and shoots up, so much lighter.
            ("Drop", () => Swim("Drop", 2.4f, 1, 0.55f, new Score(this).At(0, Clasp(-0.05f, 0.30f)).At(0.40f, [("Y", -0.28f), ("Pitch", 0.05f), .. Clasp(-0.10f, 0.35f)]).At(0.62f, [("Y", -0.20f), .. Clasp(0.85f, 0.40f)]).At(1.10f, [("Y", 0.38f), ("Pitch", -0.12f), .. Clasp(0.70f, 0.30f)]).Home(2.4f))),
            ("Dive", () => Swim("Dive", 3.4f, 2, 1.40f, new Score(this).At(0.55f, ("Y", 0.45f), ("Z", -0.35f), ("Pitch", -0.35f), (Held, 0)).At(0.95f, [("Y", 0.30f), ("Pitch", 0.65f), (Held, 1), .. Spread(0.10f, -0.05f, -0.10f, 0.35f), .. Clasp(-0.2f, -0.2f)]).At(1.40f, [("Y", -1.00f), ("Z", 1.0f), ("Pitch", 0.10f), .. Spread(0.32f, 0.22f, 0.20f), .. Clasp(0.5f, 0.2f)]).At(2.0f, [("Y", -0.30f), ("Z", 0.8f), ("Pitch", -0.40f), .. Spread(0, 0, 0), (Held, 0)]).Home(3.4f))),
            // Settles over somebody and sucks. The wings close like a tent.
            ("Eat", () => Stay("Eat", 3.6f, (t, s) => { s["Y"] -= 1.10f; float gulp = 0.5f - 0.5f * Wave(t * 4); foreach (var (n, v) in Spread(-0.10f, -0.20f, -0.12f)) s.Add(n, v + 0.03f * Wave(t * 2)); s["Pitch"] += 0.14f + 0.05f * gulp; s["Shears.Open"] -= 0.10f * gulp; s["Y"] -= 0.04f * gulp; foreach (var (n, v) in Clasp(0.35f, 0.25f)) s.Add(n, v); s["Tail1.y"] += 0.12f * MathF.Sin(t * MathF.Tau); })),
            ("Hit", () => Swim("Hit", 1.3f, 1, null, new Score(this).At(0.12f, ("Z", -0.35f), ("Pitch", -0.28f), ("Wing2*.r", 0.15f)).At(0.42f, ("Z", -0.45f), ("Y", -0.20f), ("Pitch", 0.08f), ("Wing2*.r", 0)).Home(1.3f))),
            ("HitBack", () => Swim("HitBack", 1.3f, 1, null, new Score(this).At(0.12f, ("Z", 0.35f), ("Pitch", 0.28f), ("Tail1.p", 0.3f)).At(0.42f, ("Z", 0.45f), ("Y", -0.20f), ("Pitch", -0.08f), ("Tail1.p", 0)).Home(1.3f))),
            ("HitLeft", () => Push("HitLeft", 1)), ("HitRight", () => Push("HitRight", -1)),
            ("Stagger", () => Swim("Stagger", 3.0f, 2, null, new Score(this).At(0.20f, ("Z", -0.40f), ("Pitch", -0.35f), (Held, 0.8f), ("Wing1*.r", 0.25f)).At(0.75f, ("Y", -0.80f), ("Z", -0.55f), ("Roll", 0.50f), ("Yaw", 0.25f), ("Pitch", 0.12f), ("X", -0.25f)).At(1.35f, ("Y", -0.85f), ("Roll", -0.35f), ("Yaw", -0.15f), ("X", 0.20f), (Held, 0), ("Wing1*.r", 0)).At(2.1f, ("Y", 0.05f), ("Roll", 0.10f), ("Pitch", -0.06f), ("X", 0), ("Z", -0.15f)).Home(3.0f))),
            ("Jump", () => Swim("Jump", 1.4f, 1, 0.70f, new Score(this).At(0.45f, [(Held, 1), ("Y", -0.25f), .. Spread(0.50f, 0.30f, 0.20f)]).At(0.80f, [("Y", 0.45f), ("Pitch", -0.20f), .. Spread(-0.40f, -0.25f, -0.15f)]).At(1.40f, [("Y", 0), .. sinking]))),
            ("Fall", () => Make("Fall", true, 1.8f, default, null, t => { var s = _ready.Copy(); foreach (var (n, v) in sinking) s.Add(n, v); s["Roll"] += 0.14f * Wave(t); s["Pitch"] += 0.07f * MathF.Sin(t * MathF.Tau); s.Add("Wing3*.r", 0.08f * Wave(t * 5)); s.Add("Wing2*.r", 0.04f * Wave(t * 5 + 0.2f)); s["Tail1.p"] -= 0.15f; return s; }, (_, _) => [], false, new(0, -4, 0))),
            ("Land", () => Swim("Land", 1.8f, 1, 0.22f, new Score(this).At(0, [("Y", 0), .. sinking]).At(0.28f, [("Y", -0.35f), ("Pitch", -0.10f), .. Spread(-0.30f, -0.20f, -0.10f)]).At(0.80f, [(Held, 0), ("Y", 0.12f), ("Pitch", 0), .. Spread(0, 0, 0), .. Clasp(0, 0)]).Home(1.8f))),
            ("LieDown", () => Swim("LieDown", 3.4f, 2, null, new Score(this).At(1.4f, [(Held, 0.2f), ("Y", -1.35f), .. Clasp(0.60f, 0.4f)]).At(2.1f, [(Held, 0.9f), ("Y", down + 0.12f), .. Spread(0.10f, 0.08f, 0.12f), .. Clasp(0.95f, 0.70f)]).At(3.4f, lies))),
            ("Sleep", () => Stay("Sleep", 6.0f, (t, s) => { foreach (var (n, v) in lies) s.Add(n, v); float air = 0.5f - 0.5f * Wave(t); s["Y"] += 0.025f * air; s.Add("Wing2*.r", 0.025f * air); s["Tail2.y"] += 0.08f * MathF.Sin(t * MathF.Tau); }, true)),
            ("WakeUp", () => Swim("WakeUp", 2.8f, 2, null, new Score(this).At(0, lies).At(0.50f, [("Y", down + 0.05f), .. Spread(0.45f, 0.28f, 0.20f)]).At(0.90f, [("Y", -1.35f), ("Pitch", -0.12f), .. Spread(-0.30f, -0.22f, -0.12f), .. Clasp(0.4f, 0.4f)]).At(1.40f, [("Y", -0.70f), (Held, 0.4f), .. Spread(0.15f, 0.05f, 0)]).At(2.0f, [("Y", 0.08f), (Held, 0), ("Pitch", 0.03f), .. Spread(0, 0, 0), .. Clasp(0, 0)]).Home(2.8f))),
            // Its wings fold up over it, and it comes down like a wet sail.
            ("Death", () => Swim("Death", 3.6f, 2, 1.55f, new Score(this).At(0.30f, [("Y", 0.20f), ("Pitch", -0.45f), (Held, 1), ("Limp", 0), ("Roll", 0), .. Spread(0.30f, 0.25f, 0.20f), .. Clasp(0.6f, 0.4f)]).At(0.90f, [("Y", -0.45f), ("Pitch", 0.18f), ("Roll", 0.28f), ("Yaw", 0.35f), ("Limp", 0.2f), .. Spread(0.55f, 0.40f, 0.35f)]).At(1.55f, ("Y", down), ("Roll", 0.08f), ("Yaw", 0.65f), ("Pitch", 0.05f), ("Limp", 0.4f))
                .At(1.72f, ("Y", down + 0.10f), ("Roll", 0)).At(2.05f, dead).At(3.0f, ("Limp", 0.6f)))),
            // One wing gives out: it goes over it and slides down sideways.
            ("Death2", () => Swim("Death2", 3.4f, 2, 1.40f, new Score(this).At(0.18f, [("X", -0.30f), ("Roll", 0.35f), (Held, 1), ("Limp", 0), .. Spread(0.15f, 0.10f, 0.10f), .. Clasp(0.6f, 0.4f)]).At(0.80f, ("X", -0.80f), ("Y", -0.80f), ("Roll", 0.55f), ("Yaw", -0.30f), ("Limp", 0.2f), ("Wing1R.r", -0.35f), ("Wing2R.r", -0.30f)).At(1.40f, ("X", -1.30f), ("Y", down + 0.45f), ("Roll", 0.06f), ("Yaw", -0.55f), ("Wing1R.r", -0.36f), ("Wing2R.r", -0.32f), ("Wing3R.r", -0.35f), ("Wing1L.r", 0.25f))
                .At(1.75f, [("X", -1.45f), ("Roll", 0), ("Limp", 0.4f), .. dead]).At(2.6f, ("Limp", 0.6f)))),
        ];
    }
}

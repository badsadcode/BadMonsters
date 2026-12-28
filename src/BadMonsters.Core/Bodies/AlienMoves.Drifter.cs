using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// It swims through the air. Each beat of the fins lifts it a little and it sinks again; everything below only follows. Speeds are
/// those at which its feelers were made to trail; there are no feet that could slide.
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>Hangs in the air.</summary>
    /// <param name="beats">Strokes of the fins in one loop.</param>
    private static void Hover(float t, Stance s, int beats, float stroke)
    {
        float up = Wave(t * beats);
        for (int i = 0; i < 2; i++)
        {
            string f = "LR"[i].ToString(); float m = i == 0 ? 1 : -1;
            // The root leads and the tip comes later; on the way down the front edge dips.
            s[$"Fin1{f}.r"] += m * stroke * (up + 0.15f); s[$"Fin2{f}.r"] += m * stroke * 0.8f * Wave(t * beats - 0.10f); s[$"Fin3{f}.r"] += m * stroke * 0.8f * Wave(t * beats - 0.20f);
            s[$"Fin1{f}.p"] += stroke * 0.35f * Wave(t * beats - 0.25f);
            s[$"arm{f}.p"] += 0.03f * Wave(t + i * 0.3f); s[$"near{f}.p"] += 0.05f * Wave(t + i * 0.4f); s[$"far{f}.p"] += 0.05f * Wave(t + 0.3f + i * 0.4f); s[$"near{f}.r"] += 0.04f * Wave(t + 0.15f + i * 0.5f);
            s[$"Claws{f}.Open"] += 0.08f + 0.08f * Wave(t + i * 0.37f);
        }
        s["Y"] -= 0.35f * stroke * Wave(t * beats - 0.22f); s["Bag.p"] += 0.03f * Wave(t * beats - 0.4f);
    }

    private (string, Func<Clip>)[] DrifterMoves() =>
    [
        ("Idle", () => Stay("Idle", 4.8f, (t, s) => { Hover(t, s, 3, 0.16f); s["X"] += 0.06f * MathF.Sin(t * MathF.Tau); s["Roll"] += 0.02f * Wave(t); })),
        ("Idle2", () => Stay("Idle2", 6.4f, (t, s) =>
        {
            Hover(t, s, 4, 0.16f);
            float look = Within(t, 0.05f, 0.48f, 0.1f) - Within(t, 0.52f, 0.95f, 0.1f);
            s["Yaw"] += look * 0.55f; s["Roll"] -= look * 0.10f; s["Pitch"] += MathF.Abs(look) * 0.08f; s["armL.p"] -= MathF.Max(0, look) * 0.12f; s["armR.p"] -= MathF.Max(0, -look) * 0.12f;
        })),
        // Rubs its claws and opens and closes them.
        ("Idle3", () => Stay("Idle3", 4.8f, (t, s) =>
        {
            Hover(t, s, 3, 0.15f);
            float on = Within(t, 0.08f, 0.92f, 0.15f);
            for (int i = 0; i < 2; i++) { string f = "LR"[i].ToString(); float m = i == 0 ? 1 : -1, w = Wave(t * 4 + i * 0.5f); s[$"Arm1{f}.y"] -= m * 0.30f * on; s[$"arm{f}.p"] -= (0.06f + 0.07f * w) * on; s[$"Claws{f}.Open"] += (0.25f + 0.25f * w) * on; }
            s["Pitch"] += 0.10f * on;
        })),
        ("Walk", () => Glide("Walk", 1.8f, 1.3f, 0, (t, s) => { Hover(t, s, 1, 0.24f); s["Pitch"] += 0.12f + 0.03f * Wave(t - 0.3f); })),
        ("Run", () => Glide("Run", 0.95f, 4.2f, 0, (t, s) => { Hover(t, s, 1, 0.32f); s["Pitch"] += 0.30f + 0.05f * Wave(t - 0.3f); s["armL.p"] += 0.10f; s["armR.p"] += 0.10f; })),
        ("Sprint", () => Glide("Sprint", 0.62f, 8.5f, 0, (t, s) => { Hover(t, s, 1, 0.34f); s["Pitch"] += 0.46f + 0.05f * Wave(t - 0.3f); s.Add("arm*.p", 0.16f); s.Add("Fin1*.y", -0.20f); s["Y"] -= 0.10f; })),
        ("Sneak", () => Glide("Sneak", 3.2f, 0.7f, 0, (t, s) => { Hover(t, s, 1, 0.10f); s["Y"] -= 0.20f; s["Pitch"] += 0.16f; s.Add("arm*.p", -0.06f); s.Add("Fin1*.r", -0.12f); s["Roll"] += 0.03f * Wave(t); })),
        ("WalkBack", () => Glide("WalkBack", 1.8f, 1.0f, 180, (t, s) => { Hover(t, s, 1, 0.24f); s["Pitch"] -= 0.12f; s.Add("arm*.p", -0.05f); })),
        ("WalkLeft", () => Glide("WalkLeft", 1.8f, 1.2f, 90, (t, s) => { Hover(t, s, 1, 0.22f); s["Roll"] -= 0.16f; })),
        ("WalkRight", () => Glide("WalkRight", 1.8f, 1.2f, -90, (t, s) => { Hover(t, s, 1, 0.22f); s["Roll"] += 0.16f; })),
        ("TurnLeft", () => Stay("TurnLeft", 1.8f, (t, s) => Bank(t, s, 1)) with { Turn = 70 / _slow }),
        ("TurnRight", () => Stay("TurnRight", 1.8f, (t, s) => Bank(t, s, -1)) with { Turn = -70 / _slow }),
        ("Notice", () => Air5("Notice", 1.9f, null, new Score(this)
            .At(0.20f, ("Y", 0.18f), ("Pitch", -0.16f), ("arm*.p", -0.14f), ("Claws*.Open", 0.5f), ("Fin1*.r", 0.35f)).At(0.55f, ("Y", 0.26f), ("Pitch", -0.08f), ("Fin1*.r", -0.10f), ("Yaw", 0.12f))
            .At(1.15f, ("Y", 0.05f), ("Z", 0.18f), ("Pitch", 0.14f), ("Yaw", -0.08f), ("arm*.p", -0.08f), ("Claws*.Open", 0.25f), ("Fin1*.r", 0.10f)).Home(1.9f))),
        // Spreads everything it has and trembles.
        ("Roar", () => Air5("Roar", 2.8f, 0.75f, new Score(this)
            .At(0.48f, ("Y", -0.30f), ("Pitch", 0.22f), ("arm*.p", 0.10f), ("Arm1*.y", -0.3f), ("Fin1*.r", -0.35f), ("fin*.r", -0.10f), ("near*.r", -0.10f), ("Claws*.Open", -0.05f))
            .At(0.85f, ("Y", 0.40f), ("Pitch", -0.34f), ("arm*.p", -0.22f), ("Arm1*.y", 0.75f), ("Fin1*.r", 0.45f), ("fin*.r", 0.12f), ("near*.r", 0.24f), ("far*.r", 0.16f), ("Claws*.Open", 0.75f))
            .At(2.05f, ("Y", 0.32f), ("Pitch", -0.28f), ("arm*.p", -0.18f), ("Arm1*.y", 0.65f), ("Fin1*.r", 0.35f), ("fin*.r", 0.10f), ("near*.r", 0.20f), ("far*.r", 0.14f), ("Claws*.Open", 0.65f)).Home(2.8f), (t, s) =>
            {
                float on = Within(t, 0.75f, 2.2f);
                s["Roll"] += MathF.Sin(t * 38) * 0.025f * on; s["Bag.p"] += MathF.Sin(t * 30) * 0.05f * on; s.Add("Fin3*.r", MathF.Sin(t * 34) * 0.12f * on); s["Yaw"] += MathF.Sin(t * 5) * 0.15f * on;
            })),
        ("Threaten", () => Air5("Threaten", 3.0f, null, new Score(this)
            .At(0.40f, ("Pitch", -0.12f), ("arm*.p", -0.16f), ("Arm1*.y", 0.45f), ("Claws*.Open", 0.7f), ("Fin1*.r", 0.30f)).At(2.40f, ("Pitch", -0.10f), ("arm*.p", -0.14f), ("Arm1*.y", 0.45f), ("Claws*.Open", 0.7f), ("Fin1*.r", 0.25f)).Home(3.0f), (t, s) =>
            {
                float on = Within(t, 0.3f, 2.6f, 0.35f), weave = MathF.Sin((t - 0.3f) * MathF.Tau * 0.85f);
                s["X"] += weave * 0.28f * on; s["Roll"] -= weave * 0.16f * on; s["Yaw"] -= weave * 0.12f * on;
                for (int i = 0; i < 2; i++) { string f = "LR"[i].ToString(); float snap = MathF.Max(0, MathF.Sin(t * 11 + i * MathF.PI)); s[$"Claws{f}.Open"] -= snap * 0.65f * on; s[$"arm{f}.p"] -= snap * 0.05f * on; }
            })),
        // Both arms shoot out and close.
        ("Attack", () => Air5("Attack", 1.6f, 0.58f, new Score(this)
            .At(0.36f, ("Z", -0.30f), ("Y", 0.15f), ("Pitch", -0.14f), ("Arm1*.p", 0.35f), ("Arm2*.p", -0.50f), ("Arm1*.y", 0.45f), ("Claws*.Open", 0.8f), ("Fin1*.r", 0.40f))
            .At(0.56f, ("Z", 0.65f), ("Y", -0.18f), ("Pitch", 0.26f), ("Arm1*.p", -0.55f), ("Arm2*.p", -0.15f), ("Arm3*.p", -0.05f), ("Arm4*.p", -0.70f), ("Arm1*.y", 0.10f), ("Fin1*.r", -0.40f), ("Claws*.Open", 0.8f)).At(0.64f, ("Claws*.Open", -0.10f), ("Arm1*.y", -0.35f))
            .At(0.95f, ("Z", 0.30f), ("Y", -0.05f), ("Pitch", 0.05f), ("Arm1*.p", 0.15f), ("Arm2*.p", -0.35f), ("Arm4*.p", 0.20f), ("Claws*.Open", -0.05f)).Home(1.6f))),
        ("Attack2", () => Air5("Attack2", 1.5f, 0.56f, new Score(this)
            .At(0.36f, ("Yaw", -0.42f), ("Roll", -0.20f), ("Y", 0.12f), ("Arm1R.p", -0.75f), ("Arm1R.y", -0.95f), ("Arm2R.p", -0.35f), ("ClawsR.Open", 0.6f), ("Fin1*.r", 0.25f))
            .At(0.56f, ("Yaw", 0.10f), ("Z", 0.35f), ("Pitch", 0.16f), ("Arm1R.p", -0.70f), ("Arm1R.y", 0.05f), ("Arm2R.p", -0.10f), ("Arm4R.p", -0.55f))
            .At(0.74f, ("Yaw", 0.45f), ("Roll", 0.16f), ("Y", -0.10f), ("Arm1R.p", -0.20f), ("Arm1R.y", 0.75f), ("Arm2R.p", 0), ("Arm4R.p", 0), ("ClawsR.Open", 0.1f), ("Fin1*.r", -0.15f)).Home(1.5f))),
        // Rises, drops onto somebody and closes everything around them.
        ("Attack3", () => Air5("Attack3", 2.4f, 0.95f, new Score(this)
            .At(0.55f, ("Y", 0.75f), ("Z", 0.10f), ("Pitch", -0.18f), ("near*.r", 0.26f), ("far*.r", 0.20f), ("arm*.p", -0.10f), ("Arm1*.y", 0.7f), ("Claws*.Open", 0.8f), ("Fin1*.r", 0.55f)).At(0.75f, ("Y", 0.72f), ("Z", 0.30f))
            .At(0.95f, ("Y", -0.62f), ("Z", 0.75f), ("Pitch", 0.16f), ("Fin1*.r", 0.30f), ("near*.r", 0.20f), ("far*.r", 0.16f)).At(1.12f, ("near*.r", -0.18f), ("far*.r", -0.16f), ("near*.p", -0.20f), ("far*.p", -0.24f), ("Arm1*.y", -0.35f), ("arm*.p", 0.10f), ("Claws*.Open", -0.05f), ("Fin1*.r", -0.40f), ("Y", -0.55f))
            .At(1.60f, ("Y", -0.45f), ("Z", 0.55f), ("near*.r", -0.15f), ("far*.r", -0.14f), ("near*.p", -0.18f), ("far*.p", -0.22f), ("Arm1*.y", -0.30f), ("Fin1*.r", -0.2f)).Home(2.4f), (t, s) => { float on = Within(t, 1.05f, 1.75f, 0.12f); s["Bag.p"] += MathF.Sin(t * 26) * 0.12f * on; s["Y"] += MathF.Sin(t * 26) * 0.04f * on; })),
        // The long feelers whip forward under the body.
        ("Sting", () => Air5("Sting", 1.8f, 0.72f, new Score(this)
            .At(0.42f, ("Pitch", 0.24f), ("Y", 0.20f), ("Z", -0.15f), ("near*.p", 0.20f), ("far*.p", 0.18f), ("Arm1*.y", 0.6f), ("Fin1*.r", 0.35f)).At(0.70f, ("Pitch", -0.45f), ("Y", 0.35f), ("Z", 0.35f), ("near*.p", -0.42f), ("far*.p", -0.44f), ("near*.r", -0.05f), ("Fin1*.r", -0.30f))
            .At(0.90f, ("near*.p", -0.34f), ("far*.p", -0.36f), ("Pitch", -0.35f)).Home(1.8f))),
        ("Hit", () => Air5("Hit", 1.1f, null, new Score(this).At(0.10f, ("Z", -0.28f), ("Pitch", -0.22f), ("arm*.p", 0.08f), ("Fin1*.r", 0.30f), ("Claws*.Open", 0.4f)).At(0.32f, ("Z", -0.36f), ("Y", -0.14f), ("Pitch", 0.10f), ("Fin1*.r", -0.20f)).Home(1.1f))),
        ("HitBack", () => Air5("HitBack", 1.1f, null, new Score(this).At(0.10f, ("Z", 0.28f), ("Pitch", 0.24f), ("arm*.p", -0.08f), ("Fin1*.r", 0.30f), ("Claws*.Open", 0.4f)).At(0.32f, ("Z", 0.36f), ("Y", -0.14f), ("Pitch", -0.08f), ("Fin1*.r", -0.20f)).Home(1.1f))),
        ("HitLeft", () => Side5("HitLeft", 1)), ("HitRight", () => Side5("HitRight", -1)),
        ("Stagger", () => Air5("Stagger", 2.4f, null, new Score(this)
            .At(0.20f, ("Z", -0.50f), ("Pitch", -0.36f), ("Y", -0.05f), ("Fin1*.r", 0.5f), ("Claws*.Open", 0.6f)).At(0.65f, ("Z", -0.60f), ("Y", -0.40f), ("Pitch", 0.16f), ("Roll", 0.36f), ("X", -0.25f), ("Yaw", 0.3f), ("Fin1*.r", -0.35f))
            .At(1.15f, ("Y", -0.30f), ("Roll", -0.30f), ("X", 0.22f), ("Yaw", -0.18f), ("Fin1*.r", 0.35f), ("Z", -0.45f)).At(1.70f, ("Y", 0.06f), ("Roll", 0.10f), ("X", 0), ("Yaw", 0.05f), ("Pitch", 0.05f), ("Fin1*.r", -0.15f), ("Z", -0.18f)).Home(2.4f))),
        // One strong stroke upward.
        ("Jump", () => Air5("Jump", 1.0f, 0.55f, new Score(this).At(0.35f, ("Y", -0.38f), ("Pitch", 0.06f), ("Fin1*.r", 0.75f), ("fin*.r", 0.10f), ("arm*.p", 0.05f)).At(0.60f, ("Y", 0.30f), ("Pitch", -0.20f), ("Fin1*.r", -0.65f), ("fin*.r", -0.15f), ("near*.r", -0.06f)).At(1.0f, Sink))),
        ("Fall", () => Make("Fall", true, 1.4f, default, null, t =>
        {
            var s = _ready.Copy();
            foreach (var (n, v) in Sink) s.Add(n, v);
            s["Roll"] += 0.08f * Wave(t); s["Pitch"] += 0.05f * Wave(t + 0.25f); s.Add("Fin3*.r", 0.12f * Wave(t * 4)); s.Add("Claws*.Open", 0.1f * Wave(t * 2));
            return s;
        }, (_, _) => [], false, new(0, -4, 0))),
        ("Land", () => Air5("Land", 1.5f, 0.18f, new Score(this).At(0, Sink).At(0.22f, ("Y", -0.35f), ("Pitch", 0.06f), ("Fin1*.r", -0.45f), ("fin*.r", -0.08f)).At(0.55f, ("Y", 0.15f), ("Pitch", -0.05f), ("Fin1*.r", 0.25f), ("fin*.r", 0)).At(0.95f, ("Y", -0.06f), ("Pitch", 0), ("Fin1*.r", -0.06f)).Home(1.5f))),
        // Comes down like a cloth and spreads its feelers around itself.
        ("LieDown", () => Air5("LieDown", 3.0f, null, new Score(this).At(0.8f, ("Y", -0.35f), ("Fin1*.r", 0.30f), ("Pitch", -0.05f)).At(1.9f, ("Y", -0.95f), ("Pitch", 0.02f), ("Fin1*.r", 0.05f), ("near*.r", 0.16f), ("arm*.p", -0.04f)).At(3.0f, Down5))),
        ("Sleep", () => Stay("Sleep", 5.4f, (t, s) => { foreach (var (n, v) in Down5) s.Add(n, v); float air = 0.5f - 0.5f * Wave(t); s["Y"] += 0.04f * air; s.Add("Fin1*.r", 0.05f * air); s["Bag.p"] += 0.02f * air; }, true)),
        ("WakeUp", () => Air5("WakeUp", 2.4f, null, new Score(this).At(0, Down5).At(0.45f, ("Fin1*.r", 0.45f), ("Claws*.Open", 0.5f), ("Y", -1.0f)).At(0.80f, ("Fin1*.r", -0.45f), ("Y", -0.60f), ("Pitch", -0.06f)).At(1.25f, ("Fin1*.r", 0.40f), ("Y", -0.20f)).At(1.65f, ("Fin1*.r", -0.30f), ("Y", 0.12f), ("Pitch", 0.03f)).Home(2.4f))),
        // The fins stop. It turns as it falls, bounces once and everything goes slack.
        ("Death", () => Air5("Death", 3.6f, null, new Score(this)
            .At(0.25f, ("Y", 0.20f), ("Pitch", -0.30f), ("Fin1*.r", 0.6f), ("Claws*.Open", 0.8f), ("Limp", 0), ("Roll", 0)).At(0.70f, ("Y", -0.15f), ("Roll", 0.30f), ("Yaw", 0.4f), ("Pitch", 0.05f), ("Fin1*.r", 0.35f), ("Limp", 0.75f))
            .At(1.15f, ("Y", -1.12f), ("Roll", 0.36f), ("Yaw", 0.95f), ("Pitch", 0.14f), ("Bag.p", 0.15f)).At(1.35f, ("Y", -0.98f), ("Roll", 0.22f), ("Limp", 1)).At(1.60f, ("Y", -1.25f), ("Roll", 0.34f), ("Yaw", 1.05f), ("Bag.p", -0.15f), ("Claws*.Open", 0.2f), ("Fin1*.r", 0)))),
        // Struck out of the air.
        ("Death2", () => Air5("Death2", 3.0f, null, new Score(this)
            .At(0.12f, ("Z", -0.45f), ("Pitch", -0.45f), ("Y", 0.10f), ("Limp", 0.3f), ("Claws*.Open", 0.7f)).At(0.55f, ("Z", -1.10f), ("Y", -0.75f), ("Pitch", -0.75f), ("Roll", -0.20f), ("Limp", 0.9f)).At(0.80f, ("Y", -0.95f), ("Pitch", -0.50f), ("Z", -1.25f)).At(1.00f, ("Y", -0.85f), ("Pitch", -0.30f), ("Roll", -0.35f))
            .At(1.35f, ("Y", -1.25f), ("Pitch", -0.18f), ("Roll", -0.40f), ("Z", -1.30f), ("Limp", 1), ("Bag.p", 0.10f), ("Claws*.Open", 0.15f)))),
    ];

    private static readonly (string, float)[] Sink = [("Y", 0), ("Pitch", 0), ("Fin1*.r", 0.35f), ("fin*.r", 0.10f), ("near*.r", 0.05f), ("arm*.p", 0)],
        Down5 = [("Y", -1.05f), ("Pitch", 0), ("Fin1*.r", -0.18f), ("fin*.r", -0.05f), ("near*.r", 0.14f), ("arm*.p", 0), ("Claws*.Open", 0)];

    /// <summary>Leans into a turn, the outer fin strokes harder.</summary>
    private static void Bank(float t, Stance s, float side) { Hover(t, s, 1, 0.22f); s["Roll"] -= side * 0.16f; s["Bag.r"] += side * 0.05f; s[side > 0 ? "Fin1R.r" : "Fin1L.r"] -= side * 0.10f * Wave(t); s.Add("arm*.p", -0.02f); }

    /// <summary>A movement in the air, with the fins still beating a little below the keys.</summary>
    private Clip Air5(string name, float seconds, float? contact, Score score, Action<float, Stance>? extra = null) => Once(name, seconds, contact, score, (t, s) =>
    {
        // Starts and ends with the beat of the idle, and leaves dead fins alone.
        float alive = 1 - s["Limp"];
        s.Add("Fin2*.r", 0.07f * MathF.Sin(t * MathF.Tau * 0.7f) * alive); s.Add("Fin3*.r", 0.09f * MathF.Sin(t * MathF.Tau * 0.7f - 0.6f) * alive);
        extra?.Invoke(t, s);
    });

    private Clip Side5(string name, float side) => Air5(name, 1.1f, null, new Score(this)
        .At(0.10f, ("X", -0.28f * side), ("Roll", 0.26f * side), ("Fin1*.r", 0.25f), ("Claws*.Open", 0.4f)).At(0.32f, ("X", -0.36f * side), ("Y", -0.14f), ("Roll", -0.12f * side), ("Yaw", 0.15f * side), ("Fin1*.r", -0.20f)).Home(1.1f));
}

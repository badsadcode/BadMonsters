namespace BadMonsters.Core.Bodies;

/// <summary>It hardly fights. It stands where all can see it, and its light and its horns tell them what to do. Its lamp never stops pulsing while it lives.</summary>
internal sealed partial class AlienMoves
{
    private (string, Func<Clip>)[] ChoirMoves()
    {
        // A pulse: quickly up, slowly down.
        static float Pulse(float t) { t -= MathF.Floor(t); return t < 0.18f ? Geo.Smooth(0, 0.18f, t) : Geo.Smooth(1, 0.18f, t); }
        static void Beat(Stance s, float t, float much) { float p = Pulse(t); s["Lamp.Size"] += 0.10f * much * p; s["Horns.Open"] += 0.10f * much * Pulse(t - 0.06f); s["Abdomen.p"] += 0.08f * much * Pulse(t + 0.12f); }
        static void Sway(Stance s, float side, float ahead) { for (int i = 1; i <= 4; i++) { s[$"Stalk{i}.r"] += side * (0.6f + 0.2f * i); s[$"Stalk{i}.p"] += ahead * (0.6f + 0.2f * i); } }
        var m = new Manner(0.66f, 1.15f, 0.62f, (t, s) => { Beat(s, t * 3, 1); Sway(s, 0.018f * MathF.Sin(t * MathF.Tau), 0.012f * MathF.Sin(t * MathF.Tau * 2)); s["Shears.Open"] += 0.10f + 0.08f * MathF.Sin(t * MathF.Tau * 3); })
        {
            Walk = (1.00f, 0.64f, 1.05f, 0.28f, 0.028f, -0.04f), Run = (0.54f, 0.42f, 1.55f, 0.40f, 0.060f, -0.10f), Sprint = (0.48f, 0.38f, 1.65f, 0.42f, 0.07f, -0.13f), Tips = 0.6f, Wide = 0.14f, Tip = 0.60f,
            Going = (t, s, haste) => { Sway(s, 0.020f * haste * MathF.Sin(t * MathF.Tau), 0.035f * (haste - 0.4f) + 0.012f * haste * Wave(2 * t)); s["Horns.Open"] -= 0.05f * haste; },
            Open = [("Stalk1.p", -0.10f), ("Stalk2.p", -0.08f), ("Stalk4.p", 0.12f), ("Horns.Open", 0.42f), ("Lamp.Size", 0.18f), ("Shears.Open", 0.7f)], Shut = [("Stalk1.p", 0.14f), ("Stalk2.p", 0.12f), ("Stalk3.p", 0.12f), ("Horns.Open", -0.22f), ("Lamp.Size", -0.08f)],
            Dead = [("Lamp.Size", -0.42f), ("Horns.Open", 0.55f), ("Stalk1.p", 0.76f), ("Stalk2.p", 0.43f), ("Stalk3.p", 0.10f), ("Head.p", 0.2f)],
        };
        return KinMoves(m,
        [
            // Turns its horns about, listening.
            ("Idle2", () => Be(m, "Idle2", 5.0f, (t, s) => { float look = Within(t, 0.06f, 0.44f, 0.10f) - Within(t, 0.52f, 0.92f, 0.10f); for (int i = 1; i <= 4; i++) s[$"Stalk{i}.y"] += 0.20f * look; Sway(s, -0.05f * look, 0.03f * MathF.Abs(look)); s["Horns.Open"] += 0.16f * MathF.Abs(look); s["Yaw"] += 0.08f * look; })),
            // A quiet tune: one horn after the other.
            ("Idle3", () => Be(m, "Idle3", 4.8f, (t, s) => { float on = Within(t, 0.08f, 0.90f, 0.10f); s["Lamp.Size"] += 0.06f * on * MathF.Sin(t * MathF.Tau * 8); s["Horns.Open"] += 0.14f * on * (0.5f - 0.5f * Wave(t * 8)); s["Abdomen.p"] += 0.14f * on * MathF.Sin(t * MathF.Tau * 8); Sway(s, 0.05f * on * MathF.Sin(t * MathF.Tau * 2), 0); })),
            // Drives the others on. It sways and pulses twice as fast; the game lets it go on as long as it likes.
            ("Sing", () => Be(m, "Sing", 2.4f, (t, s) =>
            {
                float p = Pulse(t * 4);
                s["Lamp.Size"] += 0.10f + 0.20f * p; s["Horns.Open"] += 0.30f + 0.22f * Pulse(t * 4 - 0.08f); s["Abdomen.p"] += 0.20f * Pulse(t * 4 + 0.15f); s["Y"] += (0.10f + 0.05f * p) * m.Unit; s["Stalk4.p"] -= 0.06f * p;
                Sway(s, 0.085f * MathF.Sin(t * MathF.Tau), 0.05f * MathF.Sin(t * MathF.Tau * 2)); s["Shears.Open"] += 0.25f * p;
            })),
            // One long note that carries over the whole field: back, breath in, and out.
            ("Call", () => Act(m, "Call", 3.0f, 0.95f, Kin(m).At(0.70f, [("Y", -0.26f), .. Times(m.Shut, 1.1f), ("Abdomen.p", -0.25f)]).At(0.95f, ("Y", 0.24f), ("Pitch", -0.08f), ("Stalk1.p", -0.10f), ("Stalk2.p", -0.10f), ("Stalk3.p", -0.04f), ("Horns.Open", 0.62f), ("Lamp.Size", 0.38f), ("Abdomen.p", 0.30f), ("Shears.Open", 0.8f))
                .At(2.10f, ("Y", 0.20f), ("Pitch", -0.07f), ("Horns.Open", 0.55f), ("Lamp.Size", 0.26f), ("Abdomen.p", 0.12f)).Home(3.0f), (t, s) => { float on = Within(t, 0.95f, 2.2f, 0.2f); s["Horns.Open"] += 0.05f * MathF.Sin(t * 44) * on; s["Lamp.Size"] += 0.04f * MathF.Sin(t * 30) * on; Sway(s, 0.012f * MathF.Sin(t * 50) * on, 0); })),
            // Its light goes out for a moment. The game darkens the lamp; the others lose their way.
            ("Falter", () => Act(m, "Falter", 2.8f, 0.40f, Kin(m).At(0.14f, ("Lamp.Size", 0.12f), ("Stalk1.p", -0.14f), ("Horns.Open", 0.3f)).At(0.42f, ("Lamp.Size", -0.34f), ("Horns.Open", -0.24f)).At(0.80f, ("Y", -0.34f), ("Stalk1.p", 0.22f), ("Stalk2.p", 0.24f), ("Stalk3.p", 0.22f), ("Stalk4.p", 0.18f), ("Lamp.Size", -0.36f), ("Roll", 0.05f))
                .At(1.50f, ("Y", -0.32f), ("Stalk1.p", 0.20f), ("Stalk2.p", 0.22f), ("Stalk3.p", 0.20f), ("Lamp.Size", -0.34f), ("Roll", -0.04f)).At(1.75f, ("Lamp.Size", -0.10f)).At(1.88f, ("Lamp.Size", -0.30f)).At(2.15f, ("Lamp.Size", 0.10f), ("Y", -0.08f), ("Stalk1.p", 0.02f), ("Stalk2.p", 0.02f), ("Stalk3.p", 0.02f), ("Horns.Open", 0.1f)).Home(2.8f))),
            // Whips its crown down on somebody.
            ("Attack", () => Act(m, "Attack", 1.7f, 0.62f, Kin(m).At(0.36f, ("Y", 0.08f), ("Pitch", -0.10f), ("Stalk1.p", -0.26f), ("Stalk2.p", -0.24f), ("Stalk3.p", -0.18f), ("Horns.Open", -0.10f), ("Lamp.Size", 0.12f)).At(0.64f, ("Y", -0.28f), ("Z", 0.22f), ("Pitch", 0.10f), ("Stalk1.p", 0.48f), ("Stalk2.p", 0.48f), ("Stalk3.p", 0.42f), ("Stalk4.p", 0.30f), ("Horns.Open", 0.25f))
                .At(0.84f, ("Stalk1.p", 0.42f), ("Stalk2.p", 0.42f), ("Stalk3.p", 0.34f), ("Stalk4.p", 0.20f)).Home(1.7f))),
            // Pushes somebody over with a front leg.
            ("Attack2", () => Act(m, "Attack2", 1.2f, 0.46f, Kin(m).At(0.08f, ("legFR.X", 0), ("legFR.Y", 0), ("legFR.Z", 0)).At(0.30f, ("Z", -0.14f), ("Pitch", -0.06f), ("legFR.X", 0.20f), ("legFR.Y", 0.95f), ("legFR.Z", 0.05f)).At(0.46f, ("Z", 0.16f), ("legFR.X", 0.50f), ("legFR.Y", 0.45f), ("legFR.Z", 0.75f)).At(0.64f, ("legFR.X", 0.45f), ("legFR.Y", 0.50f), ("legFR.Z", 0.60f)).At(0.98f, ("legFR.X", 0), ("legFR.Y", 0), ("legFR.Z", 0)).Home(1.2f))),
            // A blast from all its horns at once, low over the ground.
            ("Attack3", () => Act(m, "Attack3", 1.9f, 0.74f, Kin(m).At(0.52f, [("Y", -0.12f), ("Z", -0.18f), ("Stalk1.p", -0.16f), ("Stalk2.p", -0.16f), ("Horns.Open", -0.24f), ("Lamp.Size", -0.10f), ("Abdomen.p", -0.25f)]).At(0.74f, ("Z", 0.10f), ("Stalk1.p", 0.24f), ("Stalk2.p", 0.26f), ("Stalk3.p", 0.26f), ("Horns.Open", 0.55f), ("Lamp.Size", 0.40f), ("Abdomen.p", 0.25f)).At(1.15f, ("Stalk1.p", 0.18f), ("Stalk2.p", 0.20f), ("Horns.Open", 0.40f), ("Lamp.Size", 0.15f)).Home(1.9f), (t, s) => { float on = Within(t, 0.74f, 1.3f, 0.12f); s["Horns.Open"] += 0.05f * MathF.Sin(t * 52) * on; })),
        ]);
    }
}

namespace BadMonsters.Core.Bodies;

/// <summary>Careful, quiet, never in a hurry. Her hands are never still: they draw thread, feel, and wrap.</summary>
internal sealed partial class AlienMoves
{
    private (string, Func<Clip>)[] WeaverMoves()
    {
        // Hands before her chest, passing over each other.
        static void Knit(Stance s, float t, int turns, float on)
        {
            float a = t * MathF.Tau * turns;
            s["UpperArmL.y"] += 0.16f * MathF.Sin(a) * on; s["UpperArmR.y"] += 0.16f * MathF.Sin(a + 0.6f) * on; s["LowerArmL.p"] += 0.24f * MathF.Cos(a) * on; s["LowerArmR.p"] -= 0.24f * MathF.Cos(a + 0.6f) * on;
            s["HandL.p"] += 0.30f * MathF.Sin(a + 1) * on; s["HandR.p"] -= 0.30f * MathF.Sin(a + 1.6f) * on; s["NeedlesL.Open"] += 0.14f * (1 + MathF.Sin(a * 2)) * on; s["NeedlesR.Open"] += 0.14f * (1 + MathF.Cos(a * 2)) * on;
        }
        var m = new Manner(0.74f, 1.1f, 0.66f, (t, s) => { s["Chest.p"] += 0.025f * MathF.Sin(t * MathF.Tau * 2); s["Head.p"] += 0.03f * MathF.Sin(t * MathF.Tau * 2 - 0.8f); s["sack.p"] += 0.03f * MathF.Sin(t * MathF.Tau * 2 - 1.4f); Knit(s, t, 2, 0.35f); })
        {
            Walk = (0.95f, 0.64f, 1.05f, 0.30f, 0.030f, -0.05f), Run = (0.48f, 0.40f, 1.55f, 0.42f, 0.070f, -0.12f), Sprint = (0.42f, 0.35f, 1.65f, 0.45f, 0.08f, -0.16f), Tips = 0.8f, Wide = 0.12f, Tip = 0.75f,
            // The faster she goes, the lower she lays her chest and the closer she holds her arms.
            Going = (t, s, haste) => { s["Chest.p"] += 0.16f * (haste - 0.6f); s["Head.p"] -= 0.13f * (haste - 0.6f); s["Chest.y"] += 0.04f * MathF.Sin(t * MathF.Tau); s["sack.y"] += 0.06f * MathF.Sin(t * MathF.Tau + 1); s["sack.p"] -= 0.05f * haste; s.Add("UpperArm*.p", 0.08f * haste); s.Add("LowerArm*.p", -0.10f * haste); },
            Open = [("Chest.p", -0.28f), ("Head.p", 0.12f), ("UpperArm*.y", 0.55f), ("UpperArm*.r", 0.45f), ("LowerArm*.p", -0.75f), ("Needles*.Open", 0.55f), ("sack.p", -0.10f)], Shut = [("Chest.p", 0.18f), ("UpperArm*.y", -0.25f), ("LowerArm*.p", -0.35f), ("Head.p", 0.12f)],
            Dead = [("Chest.p", 0.75f), ("Head.p", 0.35f), ("UpperArm*.p", 0.55f), ("LowerArm*.p", 0.2f), ("UpperArm*.r", 0.1f), ("Needles*.Open", 0.3f)],
        };
        (string, float)[] reach = [("Chest.p", 0.55f), ("Head.p", -0.30f), ("UpperArm*.p", 0.45f), ("UpperArm*.y", -0.10f), ("LowerArm*.p", -0.40f)];
        return KinMoves(m,
        [
            // Draws thread through her needles.
            ("Idle2", () => Be(m, "Idle2", 4.4f, (t, s) => { float on = Within(t, 0.08f, 0.88f, 0.10f); Knit(s, t, 6, on); s["Head.p"] += 0.24f * on; s["Head.r"] += 0.10f * MathF.Sin(t * MathF.Tau * 2) * on; s["LowerArmL.p"] -= 0.30f * on; s["LowerArmR.p"] -= 0.30f * on; })),
            // Turns to her sack and feels it.
            ("Idle3", () => Be(m, "Idle3", 5.0f, (t, s) => { float on = Within(t, 0.12f, 0.80f, 0.14f); s["Chest.y"] += 0.75f * on; s["Head.y"] += 0.65f * on; s["Yaw"] += 0.10f * on; s["UpperArmL.y"] += 0.85f * on; s["LowerArmL.y"] += 0.35f * on; s["HandL.p"] += 0.35f * on * MathF.Sin(t * MathF.Tau * 7); s["sack.p"] += 0.05f * on * MathF.Sin(t * MathF.Tau * 7 - 0.6f); })),
            // Both arms at once, like two spears.
            ("Attack", () => Act(m, "Attack", 1.2f, 0.42f, Kin(m).At(0.26f, ("Z", -0.12f), ("Chest.p", -0.32f), ("Head.p", 0.15f), ("UpperArm*.p", -0.55f), ("LowerArm*.p", -1.10f), ("Needles*.Open", 0.10f)).At(0.42f, [("Z", 0.26f), ("Y", -0.10f), .. reach, ("Needles*.Open", -0.08f)])
                .At(0.60f, ("Z", 0.20f), ("Chest.p", 0.45f), ("UpperArm*.p", 0.30f)).Home(1.2f))),
            // One long slash from above.
            ("Attack2", () => Act(m, "Attack2", 1.1f, 0.44f, Kin(m).At(0.28f, ("Chest.y", -0.35f), ("Chest.p", -0.15f), ("UpperArmR.p", -1.2f), ("UpperArmR.r", -0.4f), ("LowerArmR.p", -0.7f), ("NeedlesR.Open", 0.5f)).At(0.48f, ("Z", 0.18f), ("Chest.y", 0.45f), ("Chest.p", 0.35f), ("UpperArmR.p", 0.65f), ("UpperArmR.r", 0.1f), ("LowerArmR.p", -0.1f), ("Head.y", -0.25f))
                .At(0.66f, ("Chest.y", 0.38f), ("UpperArmR.p", 0.55f)).Home(1.1f))),
            // A front leg, straight at somebody.
            ("Attack3", () => Act(m, "Attack3", 1.1f, 0.46f, Kin(m).At(0.08f, ("legFL.X", 0), ("legFL.Y", 0), ("legFL.Z", 0)).At(0.30f, ("Z", -0.14f), ("Pitch", -0.12f), ("legFL.X", -0.25f), ("legFL.Y", 0.95f), ("legFL.Z", 0.10f)).At(0.46f, ("Z", 0.16f), ("Pitch", 0.02f), ("legFL.X", -0.50f), ("legFL.Y", 0.45f), ("legFL.Z", 0.75f)).At(0.62f, ("legFL.X", -0.45f), ("legFL.Y", 0.50f), ("legFL.Z", 0.60f)).At(0.92f, ("legFL.X", 0), ("legFL.Y", 0), ("legFL.Z", 0)).Home(1.1f))),
            // Tears a handful of silk from her sack and flings it. The net is up to the game.
            ("Throw", () => Act(m, "Throw", 1.9f, 0.98f, Kin(m).At(0.40f, ("Chest.y", 0.70f), ("Head.y", 0.40f), ("UpperArmL.y", 0.80f), ("LowerArmL.y", 0.35f), ("NeedlesL.Open", 0.5f), ("sack.p", 0.12f)).At(0.58f, ("NeedlesL.Open", -0.05f), ("sack.p", 0.20f)).At(0.80f, ("Chest.y", 0.30f), ("Chest.p", -0.25f), ("UpperArmL.y", 0.60f), ("UpperArmL.p", -0.9f), ("LowerArmL.p", -0.6f), ("sack.p", -0.10f))
                .At(1.00f, ("Chest.y", -0.30f), ("Chest.p", 0.40f), ("Head.y", 0.10f), ("UpperArmL.y", -0.10f), ("UpperArmL.p", 0.35f), ("LowerArmL.p", 0.15f), ("LowerArmL.y", 0), ("NeedlesL.Open", 0.75f), ("Z", 0.15f)).At(1.25f, ("Chest.p", 0.30f), ("UpperArmL.p", 0.25f)).Home(1.9f))),
            // Bends down and takes hold of somebody. Drag goes on from here.
            ("Grab", () => Act(m, "Grab", 1.7f, 0.80f, Kin(m).At(0.45f, ("Y", -0.20f), ("Chest.p", 0.45f), ("UpperArm*.y", 0.40f), ("UpperArm*.p", 0.55f), ("Needles*.Open", 0.65f)).At(0.75f, [("Y", -0.34f), ("Chest.p", 0.80f), ("Head.p", -0.35f), ("UpperArm*.y", 0.15f), ("UpperArm*.p", 0.60f), ("LowerArm*.p", 0.15f)]).At(0.92f, ("Needles*.Open", 0.05f), ("UpperArm*.y", -0.10f)).At(1.25f, ("Y", -0.05f), ("Chest.p", 0.40f), ("UpperArm*.p", 0.35f), ("Head.p", -0.10f)).Home(1.7f))),
            // Goes backward with her load before her, bent over it.
            ("Drag", () => Go("Drag", Tread(m, (1.0f, 0.64f, 0.95f, 0.30f, 0.045f, -0.10f), 0.6f, (t, s) => { s["Chest.p"] += 0.42f + 0.05f * Wave(2 * t); s["Head.p"] -= 0.20f; s.Add("UpperArm*.p", 0.42f); s.Add("UpperArm*.y", -0.08f); s.Add("LowerArm*.p", 0.10f); }) with { Heading = 180 })),
            // Turns something round and round between her hands, bent over it. The game puts it there, and winds the silk.
            ("Wrap", () => Be(m, "Wrap", 2.0f, (t, s) => { s["Y"] -= 0.12f * m.Unit; s["Chest.p"] += 0.55f + 0.04f * MathF.Sin(t * MathF.Tau * 2); s["Head.p"] -= 0.12f; float a = t * MathF.Tau * 2; foreach (var (k, side, off) in new[] { ("L", 1f, 0f), ("R", -1f, MathF.PI) }) { s[$"UpperArm{k}.p"] += 0.35f + 0.38f * MathF.Sin(a + off); s[$"UpperArm{k}.y"] += side * 0.24f * MathF.Cos(a + off); s[$"LowerArm{k}.p"] += 0.22f * MathF.Cos(a + off); s[$"Hand{k}.p"] += 0.35f * MathF.Sin(a + off + 1); } s["sack.p"] += 0.05f * MathF.Sin(a * 2); Tap(t, s, "legFL", 0.10f, 0.20f, 0.08f); Tap(t, s, "legFR", 0.60f, 0.20f, 0.08f); })),
        ]);
    }
}

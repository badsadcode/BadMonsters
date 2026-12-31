namespace BadMonsters.Core.Bodies;

/// <summary>
/// Nothing about her is fast, and nothing about her stops: while the front of her walks and fights, the belly follows as it can, and
/// the small arms on her back go on with their work as if none of it concerned them.
/// </summary>
internal sealed partial class AlienMoves
{
    private (string, Func<Clip>)[] BroodmotherMoves()
    {
        // Each small arm at its own work: whole turns only, so that a loop closes.
        static void Nurse(Stance s, float t, float on, int turns = 2)
        {
            for (int i = 1; i <= 3; i++) foreach (var (k, side) in new[] { ("L", 1f), ("R", -1f) })
            {
                float a = (t * (turns + (i + (side > 0 ? 0 : 1)) % 2) + i * 0.31f + side * 0.11f) * MathF.Tau;
                s[$"NurseUpper{i}{k}.r"] += side * (0.10f + 0.13f * MathF.Sin(a)) * on; s[$"NurseUpper{i}{k}.p"] += 0.16f * MathF.Cos(a) * on; s[$"NurseLower{i}{k}.r"] -= side * 0.24f * MathF.Sin(a + 0.8f) * on; s[$"NurseLower{i}{k}.y"] += 0.20f * MathF.Cos(a + 0.4f) * on;
            }
            for (int i = 1; i <= 3; i++) { s[$"Cocoon{i}.r"] += 0.035f * MathF.Sin((t * turns + i * 0.31f) * MathF.Tau) * on; s[$"Cocoon{i}.y"] += 0.10f * MathF.Sin((t * turns + i * 0.31f) * MathF.Tau + 1) * on; }
        }
        // One part swells and those behind it do not: a size is handed on to all that hangs on it.
        // The first one never does: its joint is high up at her body, so it would push all the others into the ground.
        static void Swell(Stance s, int part, float much) { if (part == 1) return; s[$"Belly{part}.Size"] += much; if (part < 4) s[$"Belly{part + 1}.Size"] -= much / (1 + much); }
        // A lump that runs from her body to the end of her belly, 0 to 1.
        static void Lump(Stance s, float at, float much) { for (int i = 1; i <= 4; i++) Swell(s, i, much * Geo.Smooth(0.30f, 0, MathF.Abs(at * 1.3f - 0.05f - i * 0.25f))); }
        static void Breathe(Stance s, float t, float much) { for (int i = 1; i <= 4; i++) Swell(s, i, much * (0.5f - 0.5f * MathF.Cos((t - i * 0.12f) * MathF.Tau))); }

        var m = new Manner(1.50f, 1.75f, 0.24f, (t, s) => { Nurse(s, t, 1); Breathe(s, t, 0.035f); s["Head.p"] += 0.035f * MathF.Sin(t * MathF.Tau); s["Shears.Open"] += 0.08f + 0.08f * MathF.Sin(t * MathF.Tau * 2); s.Add("Lamp*.p", 0.04f * MathF.Sin(t * MathF.Tau - 1)); })
        {
            Walk = (0.98f, 0.66f, 0.72f, 0.20f, 0.026f, -0.03f), Run = (0.66f, 0.52f, 0.92f, 0.26f, 0.045f, -0.05f), Sprint = (0.58f, 0.48f, 1.00f, 0.28f, 0.05f, -0.06f), Tips = 0.42f, Wide = 0.09f, Tip = 0.16f, Jumps = false,
            Going = (t, s, haste) => { s["Head.y"] += 0.05f * MathF.Sin(t * MathF.Tau); s["Head.p"] += 0.03f * haste * Wave(2 * t); s["belly.y"] += 0.035f * MathF.Sin(t * MathF.Tau - 0.8f); Lump(s, t, 0.045f); },
            Open = [("Shears.Open", 0.85f), ("Head.p", -0.32f), ("NurseUpper1*.r", -0.35f), ("NurseUpper2*.r", -0.35f), ("NurseUpper3*.r", -0.35f)], Shut = [("Shears.Open", -0.05f), ("Head.p", 0.22f), ("NurseUpper1*.r", 0.15f), ("NurseUpper2*.r", 0.15f), ("NurseUpper3*.r", 0.15f)],
            Dead = [("Head.p", 0.30f), ("Shears.Open", 0.40f), ("NurseUpper1*.r", -0.75f), ("NurseUpper2*.r", -0.85f), ("NurseUpper3*.r", -0.70f), ("NurseLower1*.r", 0.5f), ("NurseLower2*.r", 0.5f), ("NurseLower3*.r", 0.5f), ("Belly2.Size", -0.10f)],
        };
        return KinMoves(m,
        [
            // Turns her head back and looks at her belly.
            ("Idle2", () => Be(m, "Idle2", 5.0f, (t, s) => { float on = Within(t, 0.12f, 0.80f, 0.14f); s["Yaw"] += 0.10f * on; s["Head.y"] += 0.60f * on; s["Head.p"] += 0.10f * on; s["belly.y"] -= 0.05f * on; s["Shears.Open"] += 0.12f * on * MathF.Sin(t * MathF.Tau * 5); Lump(s, Geo.Clamp01((t - 0.25f) / 0.5f), 0.08f * on); })),
            // The small arms at full work: the cocoons are turned and pushed about.
            ("Idle3", () => Be(m, "Idle3", 4.4f, (t, s) => { float on = Within(t, 0.08f, 0.88f, 0.10f); Nurse(s, t, 1.3f * on, 6); s["Cocoon1.y"] += 0.5f * on * MathF.Sin(t * MathF.Tau * 2); s["Cocoon2.y"] -= 0.4f * on * MathF.Sin(t * MathF.Tau * 2 + 1); s["Head.p"] += 0.08f * on; })),
            // Lunges as far as her belly lets her and closes her jaws.
            ("Attack", () => Act(m, "Attack", 1.6f, 0.60f, Kin(m).At(0.38f, ("Z", -0.24f), ("Y", -0.06f), ("Pitch", -0.04f), ("Head.p", -0.24f), ("Shears.Open", 1.0f)).At(0.58f, ("Z", 0.50f), ("Y", -0.10f), ("Pitch", 0.02f), ("Head.p", 0.16f), ("Shears.Open", 1.0f)).At(0.65f, ("Shears.Open", -0.10f)).At(0.95f, ("Z", 0.30f), ("Head.p", 0.05f), ("Head.r", 0.12f)).Home(1.6f))),
            // Rears up and comes down with both front legs.
            ("Attack2", () => Act(m, "Attack2", 2.0f, 0.96f, Kin(m).At(0.10f, ("legF*.X", 0), ("legF*.Y", 0), ("legF*.Z", 0)).At(0.66f, ("Y", 0.10f), ("Z", -0.14f), ("Pitch", -0.17f), ("Head.p", -0.15f), ("Shears.Open", 0.8f), ("legF*.X", 0), ("legF*.Y", 0.95f), ("legF*.Z", 0.20f)).At(0.96f, ("Y", -0.18f), ("Z", 0.16f), ("Pitch", 0.04f), ("Head.p", 0.15f), ("legF*.X", 0), ("legF*.Y", 0), ("legF*.Z", 0.38f)).At(1.35f, ("legF*.X", 0), ("legF*.Y", 0.01f), ("legF*.Z", 0.38f), ("Shears.Open", 0.1f)).At(1.60f, ("legF*.X", 0), ("legF*.Y", 0.16f), ("legF*.Z", 0.16f)).At(1.85f, ("legF*.X", 0), ("legF*.Y", 0), ("legF*.Z", 0)).Home(2.0f))),
            // Whoever comes from behind: her belly sweeps over the ground.
            ("Attack3", () => Act(m, "Attack3", 2.2f, 0.95f, Kin(m).At(0.50f, ("Yaw", -0.08f), ("belly.y", -0.16f)).At(1.05f, ("Yaw", 0.12f), ("belly.y", 0.30f), ("Head.y", 0.30f)).At(1.40f, ("belly.y", 0.24f), ("Yaw", 0.09f)).Home(2.2f))),
            // One egg, or a skitter that could not wait. The game puts it where the end of her belly is.
            ("Lay", () => Act(m, "Lay", 3.0f, 2.05f, Kin(m).At(0.35f, ("Y", 0.05f), ("Head.p", -0.12f), ("belly.p", 0)).At(1.60f, ("Y", -0.05f), ("Head.p", 0.14f), ("Shears.Open", 0.30f)).At(2.05f, ("Y", 0.03f), ("Head.p", -0.10f), ("Belly4.p", -0.10f)).At(2.35f, ("Belly4.p", 0.04f), ("Shears.Open", 0)).Home(3.0f), (t, s) => { float at = (t - 0.35f) / 1.75f; if (at is > 0 and < 1.1f) Lump(s, at, 0.17f * Geo.Smooth(0, 0.15f, at) * Geo.Smooth(1.1f, 0.95f, at)); })),
            // The same without stopping: three lumps on their way at every step.
            ("WalkLay", () => Go("WalkLay", Tread(m, (1.10f, 0.68f, 0.64f, 0.18f, 0.022f, -0.05f), 0.7f, (t, s) => { for (int i = 0; i < 2; i++) { float at = t + i * 0.5f; at -= MathF.Floor(at); Lump(s, at, 0.13f * Geo.Smooth(0, 0.15f, at) * Geo.Smooth(1, 0.85f, at)); } s["Belly4.p"] += 0.04f * Wave(2 * t); }))),
            // Calls all she has borne.
            ("Call", () => Act(m, "Call", 3.0f, 0.90f, Kin(m).At(0.55f, [("Y", -0.14f), ("Pitch", 0.03f), .. Times(m.Shut, 1)]).At(0.95f, [("Y", 0.12f), ("Pitch", -0.12f), .. Times(m.Open, 1.15f)]).At(2.15f, [("Y", 0.10f), ("Pitch", -0.11f), .. Times(m.Open, 1.05f)]).Home(3.0f), (t, s) => { float on = Within(t, 0.9f, 2.2f, 0.2f); s["Shears.Open"] += 0.07f * MathF.Sin(t * 36) * on; Breathe(s, t * 2, 0.06f * on); s["Head.y"] += 0.12f * MathF.Sin(t * 4) * on; })),
        ]);
    }
}

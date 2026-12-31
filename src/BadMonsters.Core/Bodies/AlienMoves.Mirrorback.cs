namespace BadMonsters.Core.Bodies;

/// <summary>A wall that walks. It turns with whoever shoots at it, plants its shields and pushes. Everything is slow except the shields.</summary>
internal sealed partial class AlienMoves
{
    private (string, Func<Clip>)[] MirrorbackMoves()
    {
        static void Peek(Stance s, float t) { s["FeelerL.y"] += 0.35f * MathF.Sin(t * MathF.Tau); s["FeelerR.y"] += 0.35f * MathF.Sin(t * MathF.Tau * 2 + 1); s["FeelerL.p"] += 0.15f * MathF.Sin(t * MathF.Tau * 2); }
        var m = new Manner(0.62f, 1.15f, 0.40f, (t, s) => { Peek(s, t); s["Y"] += 0.008f * MathF.Sin(t * MathF.Tau * 2); s.Add("LowerArm*.p", 0.015f * MathF.Sin(t * MathF.Tau * 2 - 0.7f)); s["Shears.Open"] += 0.15f + 0.12f * MathF.Sin(t * MathF.Tau * 4); s.Add("Lamp*.p", 0.05f * MathF.Sin(t * MathF.Tau * 2 - 1)); })
        {
            Walk = (0.95f, 0.64f, 0.95f, 0.24f, 0.030f, -0.03f), Run = (0.52f, 0.46f, 1.35f, 0.32f, 0.060f, -0.05f), Sprint = (0.46f, 0.42f, 1.45f, 0.34f, 0.07f, -0.06f), Tips = 0.40f, Wide = 0.12f, Tip = 0.30f,
            Going = (t, s, haste) => { float a = t * MathF.Tau; s["UpperArmL.p"] += 0.03f * haste * MathF.Sin(a); s["UpperArmR.p"] -= 0.03f * haste * MathF.Sin(a); s.Add("Shield*.p", -0.03f * haste * (1 + 0.6f * Wave(2 * t - 0.2f))); s.Add("Feeler*.p", -0.15f * haste); },
            Open = [("UpperArm*.y", 0.55f), ("Shield*.y", 0.25f), ("Shield*.p", -0.20f), ("Head.p", -0.20f), ("Shears.Open", 0.9f), ("Feeler*.p", -0.3f)], Shut = [("UpperArm*.y", -0.16f), ("Shield*.y", -0.10f), ("Head.p", 0.10f), ("Feeler*.p", 0.8f)],
            Dead = [("UpperArm*.y", 0.50f), ("Shield*.p", -0.75f), ("Shield*.y", 0.2f), ("Feeler*.p", 0.9f), ("Head.p", 0.15f)],
        };
        // Both shields edge to edge, feet of them in the ground, everything else behind.
        (string, float)[] wall = [("Y", -0.18f), ("Pitch", 0), ("UpperArm*.y", -0.17f), ("UpperArm*.p", 0), ("Shield*.y", -0.16f), ("Shield*.p", 0.02f), ("Head.p", 0.12f), ("Feeler*.p", 0.55f)];
        void Behind(Stance s) { foreach (var (n, v) in wall) s.Add(n, v * (n == "Y" ? m.Unit : 1)); }
        return KinMoves(m,
        [
            // Rubs one shield over the other.
            ("Idle2", () => Be(m, "Idle2", 4.6f, (t, s) => { float on = Within(t, 0.14f, 0.78f, 0.12f), rub = MathF.Sin(t * MathF.Tau * 7); s["UpperArmL.y"] -= 0.26f * on; s["ShieldL.r"] += 0.10f * rub * on; s["LowerArmL.p"] -= (0.12f + 0.08f * rub) * on; s["ShieldR.p"] -= 0.08f * on; s["UpperArmR.y"] -= 0.14f * on; s["Head.y"] += 0.15f * on; })),
            // Lets one shield down and looks over it.
            ("Idle3", () => Be(m, "Idle3", 4.4f, (t, s) => { float on = Within(t, 0.16f, 0.72f, 0.14f); s["ShieldR.p"] += 0.05f * on; s["UpperArmR.y"] -= 0.35f * on; s["Roll"] -= 0.05f * on; s["Head.y"] -= 0.35f * on; s["Head.p"] -= 0.15f * on; s.Add("Feeler*.p", -0.25f * on); })),
            // Rams with both shields.
            ("Attack", () => Act(m, "Attack", 1.5f, 0.52f, Kin(m).At(0.32f, [("Z", -0.42f), ("Y", -0.20f), ("UpperArm*.y", -0.14f), ("Shield*.y", -0.10f), ("LowerArm*.p", -0.05f)]).At(0.52f, ("Z", 0.62f), ("Y", -0.10f), ("LowerArm*.p", -0.10f), ("Shield*.p", -0.12f)).At(0.66f, ("Z", 0.50f), ("Shield*.p", -0.35f)).At(0.95f, ("Z", 0.30f), ("Shield*.p", -0.05f)).Home(1.5f))),
            // Strikes outward with the edge of one shield.
            ("Attack2", () => Act(m, "Attack2", 1.4f, 0.56f, Kin(m).At(0.34f, ("Yaw", -0.18f), ("UpperArmL.y", -0.35f), ("ShieldL.y", -0.45f), ("Y", -0.10f)).At(0.60f, ("Yaw", 0.22f), ("UpperArmL.y", 0.85f), ("ShieldL.y", 0.65f), ("Z", 0.15f), ("Roll", -0.03f)).At(0.80f, ("UpperArmL.y", 0.75f), ("ShieldL.y", 0.50f), ("Yaw", 0.18f)).Home(1.4f))),
            // Lifts both and brings them down edge first.
            ("Attack3", () => Act(m, "Attack3", 1.8f, 0.86f, Kin(m).At(0.56f, ("Y", 0.10f), ("Z", -0.16f), ("Pitch", -0.17f), ("UpperArm*.p", -0.75f), ("Shield*.p", -0.35f), ("Shears.Open", 0.8f)).At(0.86f, ("Y", -0.16f), ("Z", 0.25f), ("Pitch", 0.04f), ("UpperArm*.p", 0.10f), ("Shield*.p", 0.45f)).At(1.10f, ("UpperArm*.p", 0.04f), ("Shield*.p", 0.35f)).Home(1.8f))),
            ("BlockStart", () => Act(m, "BlockStart", 0.50f, 0.28f, Kin(m).At(0.28f, wall).At(0.50f, wall))),
            ("Block", () => Be(m, "Block", 2.4f, (t, s) => Behind(s), true)),
            // The way it goes to war: behind its shields, and others behind it.
            ("BlockWalk", () => Go("BlockWalk", Tread(m, (1.25f, 0.68f, 0.72f, 0.18f, 0.014f, 0), 0.4f, (_, s) => { Behind(s); s["Y"] += 0.08f * m.Unit; }))),
            ("BlockHit", () => Act(m, "BlockHit", 0.45f, null, Kin(m).At(0, wall).At(0.06f, ("Z", -0.16f), ("Shield*.p", -0.10f), ("Pitch", -0.02f)).At(0.18f, ("Z", -0.12f), ("Shield*.p", 0.04f)).At(0.45f, [.. wall, ("Z", 0)]))),
            ("BlockEnd", () => Act(m, "BlockEnd", 0.7f, null, Kin(m).At(0, wall).Home(0.7f))),
            // A shield is beaten aside and it stands open.
            ("BlockBreak", () => Act(m, "BlockBreak", 1.9f, 0.10f, Kin(m).At(0, wall).At(0.14f, ("Z", -0.35f), ("Y", 0.05f), ("Pitch", -0.10f), ("UpperArm*.y", 0.80f), ("Shield*.y", 0.45f), ("Shield*.p", -0.35f), ("Head.p", -0.30f), ("Feeler*.p", -0.4f)).At(0.50f, ("Y", -0.22f), ("Pitch", 0.03f), ("UpperArm*.y", 0.65f)).At(1.10f, ("UpperArm*.y", 0.45f), ("Shield*.p", -0.10f)).Home(1.9f), (t, s) => s["Roll"] += 0.03f * MathF.Sin(t * 9) * Within(t, 0.2f, 1.5f))),
        ]);
    }
}

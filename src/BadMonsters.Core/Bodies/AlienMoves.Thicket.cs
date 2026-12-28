namespace BadMonsters.Core.Bodies;

/// <summary>A tree that is not one. It can stand for days like the dead wood around it, and then it walks.</summary>
internal sealed partial class AlienMoves
{
    private (string, Func<Clip>)[] ThicketMoves() =>
    [
        ("Idle", () => Stay("Idle", 4.6f, (t, s) => Sway(t, s, 0.11f))),
        ("Idle2", () => Stay("Idle2", 6.4f, (t, s) =>
        {
            // Turns one mouth after the other to the wind.
            Sway(t, s, 0.10f);
            float look = Within(t, 0.05f, 0.48f, 0.12f) - Within(t, 0.52f, 0.95f, 0.12f);
            s["Yaw"] += look * 0.32f; s["Crown.y"] += look * 0.30f; s["Crown.p"] += MathF.Abs(look) * 0.10f; s["Maw1.p"] -= MathF.Abs(look) * 0.12f;
        })),
        // Paws at the ground.
        ("Idle3", () => Stay("Idle3", 4.0f, (t, s) =>
        {
            Sway(t, s, 0.10f);
            float on = Within(t, 0.10f, 0.90f, 0.15f), paw = Part(t * 4);
            s["X"] -= 0.10f * on; s["Z"] -= 0.08f * on; s["Roll"] += 0.03f * on; s["legFL.Y"] += on * (0.16f + 0.12f * MathF.Sin(paw * MathF.Tau)); s["legFL.Z"] += on * 0.20f * MathF.Cos(paw * MathF.Tau); s["legFL.p"] += on * 0.25f;
        })),
        // Nothing here but an old tree.
        ("Pretend", () => Stay("Pretend", 6.0f, (t, s) => { foreach (var (n, v) in Tree) s.Add(n, v); Writhe(s, Branches, t, 0.012f); s["Crown.r"] += 0.012f * MathF.Sin(t * MathF.Tau); })),
        ("Walk", () => Go("Walk", Hooves(1.7f, 0.68f, 0.86f, 0.30f, InTurn, 1))),
        ("Run", () => Go("Run", Hooves(0.95f, 0.46f, 1.10f, 0.40f, Crosswise, 1.2f) with { Body = (t, s) => { Trot(t, s, 1.2f); s["Pitch"] += 0.10f; s["Y"] += 0.05f * Wave(2 * t - 0.46f) - 0.06f; foreach (var (n, v) in Bows(Branches, -0.03f)) s.Add(n, v); } })),
        ("Sprint", () => Go("Sprint", Hooves(0.74f, 0.36f, 1.25f, 0.46f, [0.50f, 0, 0.08f, 0.58f], 1) with { Body = (t, s) =>
        {
            Trot(t, s, 0.6f);
            s["Pitch"] += 0.14f + 0.12f * Wave(t - 0.72f); s["Crown.p"] -= 0.14f * Wave(t - 0.82f); s["Y"] += 0.07f * Wave(2 * t - 0.4f) - 0.08f;
        } })),
        ("Sneak", () => Go("Sneak", Hooves(2.8f, 0.76f, 0.74f, 0.24f, InTurn, 0.5f) with { Body = (t, s) => { Trot(t, s, 0.5f); s["Y"] -= 0.24f; foreach (var (n, v) in Bows(Branches, -0.07f)) s.Add(n, v); } })),
        ("WalkBack", () => Go("WalkBack", Hooves(1.8f, 0.68f, 0.70f, 0.26f, [0, 0.25f, 0.75f, 0.5f], 0.8f) with { Heading = 180 })),
        ("WalkLeft", () => Go("WalkLeft", Hooves(1.7f, 0.68f, 0.70f, 0.26f, InTurn, 0.8f) with { Heading = 90 })),
        ("WalkRight", () => Go("WalkRight", Hooves(1.7f, 0.68f, 0.70f, 0.26f, [0.5f, 0.25f, 0.75f, 0], 0.8f) with { Heading = -90 })),
        ("TurnLeft", () => Turning("TurnLeft", 1, 1.5f, 0.68f, 0.55f, 0.26f, InTurn, (t, s) => { Trot(t, s, 0.7f); s["Crown.y"] += 0.22f; })),
        ("TurnRight", () => Turning("TurnRight", -1, 1.5f, 0.68f, 0.55f, 0.26f, [0.5f, 0.25f, 0.75f, 0], (t, s) => { Trot(t + 0.5f, s, 0.7f); s["Crown.y"] -= 0.22f; })),
        ("Notice", () => Once("Notice", 2.0f, null, new Score(this)
            .At(0.15f, [("Crown.p", -0.06f), .. Bows(Branches, -0.08f)]).At(0.60f, [("Y", 0.04f), ("Crown.p", -0.12f), ("Crown.y", 0.2f), ("Maw1.p", -0.15f), .. Bows(Branches, -0.13f)]).At(1.25f, [("Y", -0.10f), ("Pitch", 0.08f), ("Crown.p", 0.10f), ("Crown.y", -0.1f), .. Bows(Branches, 0.03f)]).Home(2.0f))),
        ("Roar", () => Once("Roar", 3.2f, 0.90f, new Score(this)
            .At(0.58f, [("Y", -0.26f), ("Pitch", 0.10f), ("Crown.p", 0.14f), .. Bows(Branches, -0.12f)]).At(0.98f, [("Y", 0.04f), ("Pitch", -0.12f), ("Crown.p", -0.14f), ("Maw1.p", -0.25f), .. Bows(Branches, 0.12f)])
            .At(2.35f, [("Y", 0.02f), ("Pitch", -0.10f), ("Crown.p", -0.12f), ("Maw1.p", -0.20f), .. Bows(Branches, 0.09f)]).Home(3.2f), (t, s) =>
            {
                float on = Within(t, 0.90f, 2.5f);
                s["Crown.r"] += MathF.Sin(t * 30) * 0.02f * on; s["Yaw"] += MathF.Sin(t * 4.5f) * 0.10f * on; s["Maw1.r"] += MathF.Sin(t * 33) * 0.10f * on; Writhe(s, Branches, t * 2.2f, 0.12f * on);
            })),
        // Rears a little, stamps, stamps again.
        ("Threaten", () => Once("Threaten", 3.0f, null, new Score(this)
            .At(0.40f, [("Pitch", -0.10f), ("X", -0.12f), ("Z", -0.06f), .. Bows(Branches, 0.08f)]).Step("legFL", 0.35f, 0.82f, 0.05f, 0.10f, 0.75f).At(0.86f, ("Pitch", 0.05f), ("Y", -0.10f), ("X", 0)).At(1.15f, [("Pitch", -0.10f), ("X", 0.12f), ("Y", 0), .. Bows(Branches, 0.11f)])
            .Step("legFR", 1.10f, 1.58f, -0.05f, 0.10f, 0.75f).At(1.62f, ("Pitch", 0.05f), ("Y", -0.10f), ("X", 0)).At(2.00f, [("Pitch", 0), ("Y", 0), .. Bows(Branches, 0.10f)]).Step("legFL", 2.05f, 2.30f, 0, 0, 0.16f).Step("legFR", 2.35f, 2.60f, 0, 0, 0.16f).Home(3.0f), (t, s) => Writhe(s, Branches, t * 1.4f, 0.09f * Within(t, 0.3f, 2.8f)))),
        // Two branches come down in front.
        ("Attack", () => Once("Attack", 1.9f, 0.80f, new Score(this)
            .At(0.52f, [("Pitch", -0.16f), ("Crown.p", -0.18f), ("Z", -0.12f), .. Bow(Branches[0], -0.16f), .. Bow(Branches[5], -0.16f)]).At(0.64f, ("Crown.p", -0.21f))
            .At(0.82f, [("Pitch", 0.24f), ("Crown.p", 0.26f), ("Y", -0.14f), ("Z", 0.16f), .. Bow(Branches[0], 0.32f), .. Bow(Branches[5], 0.32f), .. Bow(Branches[1], -0.08f), .. Bow(Branches[4], -0.08f)])
            .At(1.15f, [("Pitch", 0.18f), ("Crown.p", 0.20f), ("Y", -0.10f), .. Bow(Branches[0], 0.24f), .. Bow(Branches[5], 0.24f)]).Home(1.9f))),
        // The crown goes around like a whip.
        ("Attack2", () => Once("Attack2", 2.0f, 0.90f, new Score(this)
            .At(0.55f, [("Yaw", 0.30f), ("Crown.y", 0.45f), ("Y", -0.10f), .. Bows(Branches, 0.05f), .. Branches.Select(a => (a.Name + ".y", 0.10f))]).At(0.68f, ("Crown.y", 0.50f))
            .At(0.96f, [("Yaw", -0.30f), ("Crown.y", -0.55f), ("Pitch", 0.08f), .. Bows(Branches, 0.17f), .. Branches.Select(a => (a.Name + ".y", 0.20f))]).At(1.20f, [("Crown.y", -0.60f), .. Bows(Branches, 0.12f), .. Branches.Select(a => (a.Name + ".y", -0.20f))]).At(1.55f, [("Yaw", -0.10f), ("Crown.y", -0.2f), .. Branches.Select(a => (a.Name + ".y", 0))]).Home(2.0f))),
        // Rears and comes down with both hooves.
        ("Attack3", () => Once("Attack3", 2.4f, 1.06f, new Score(this)
            .At(0.32f, [("Y", -0.22f), ("Pitch", 0.06f), .. Feet("leg", 0, 0), .. Apart("leg", 0)]).At(0.80f, [("Y", 0.10f), ("Z", -0.25f), ("Pitch", -0.50f), ("Crown.p", 0.10f), ("legF*.Y", 1.20f), ("legF*.Z", 0.15f), ("legF*.X", -0.08f), ("legF*.p", 0.5f), .. Bows(Branches, -0.05f)])
            .At(0.94f, ("Pitch", -0.53f), ("legF*.Y", 1.28f), ("legF*.Z", 0.25f)).At(1.07f, ("legF*.Y", 0), ("legF*.Z", 0.35f), ("legF*.X", -0.05f), ("legF*.p", 0)).At(1.14f, [("Y", -0.26f), ("Z", 0.18f), ("Pitch", 0.16f), ("Crown.p", 0.15f), .. Bows(Branches, 0.10f)])
            .At(1.50f, ("Y", -0.14f), ("Pitch", 0.08f), ("legF*.Y", 0), ("legF*.Z", 0.35f), ("legF*.X", -0.05f)).Step("legFL", 1.55f, 1.82f, 0, 0, 0.18f, -0.05f, 0.35f).Step("legFR", 1.85f, 2.12f, 0, 0, 0.18f, 0.05f, 0.35f).Home(2.4f))),
        // All branches close around whoever stands in front, and hand them to the mouth.
        ("Grab", () => Once("Grab", 3.4f, 0.85f, new Score(this)
            .At(0.50f, [("Crown.p", -0.12f), ("Pitch", -0.06f), .. Bows(Branches, 0.08f)]).At(0.88f, [("Pitch", 0.22f), ("Crown.p", 0.30f), ("Y", -0.20f), ("Z", 0.12f), .. Bow(Branches[0], 0.30f), .. Bow(Branches[5], 0.30f), ("branchA.y", -0.10f), ("branchF.y", 0.10f), ("branchB.y", -0.20f), ("branchE.y", 0.20f), .. Bow(Branches[1], 0.10f), .. Bow(Branches[4], 0.10f)])
            .At(1.60f, [("Pitch", 0.06f), ("Crown.p", 0.24f), ("Y", -0.08f), ("Z", 0), ("Maw1.p", -0.25f), .. Bow(Branches[0], 0.42f), .. Bow(Branches[5], 0.42f)]).At(2.50f, [("Pitch", 0.06f), ("Crown.p", 0.22f), ("Maw1.p", -0.2f), ("branchA.y", -0.10f), ("branchF.y", 0.10f), ("branchB.y", -0.18f), ("branchE.y", 0.18f), .. Bow(Branches[0], 0.40f), .. Bow(Branches[5], 0.40f)]).Home(3.4f),
            (t, s) => { float on = Within(t, 1.5f, 2.7f); s["Maw1.p"] += MathF.Sin(t * 19) * 0.16f * on; s["Crown.y"] += MathF.Sin(t * 9) * 0.05f * on; })),
        // Drinks from the ground with its branches.
        ("Eat", () => Stay("Eat", 2.8f, (t, s) =>
        {
            Sway(t, s, 0.05f);
            s["Y"] -= 0.36f; s["Pitch"] += 0.12f; s["Crown.p"] += 0.14f; s["Maw1.p"] += 0.14f * Wave(t * 3);
            for (int i = 0; i < 6; i++) foreach (var (n, v) in Bow(Branches[i], i is 0 or 5 ? 0.26f + 0.12f * Wave(t + i * 0.1f) : 0.02f)) s[n] += v;
        }, true)),
        ("Hit", () => Once("Hit", 1.1f, null, new Score(this).At(0.10f, ("Z", -0.10f), ("Pitch", -0.12f), ("Crown.p", -0.14f)).At(0.28f, ("Z", -0.12f), ("Y", -0.10f), ("Crown.p", 0.12f)).Home(1.1f))),
        ("HitBack", () => Once("HitBack", 1.1f, null, new Score(this).At(0.10f, ("Z", 0.10f), ("Pitch", 0.12f), ("Crown.p", 0.14f)).At(0.28f, ("Z", 0.12f), ("Y", -0.10f), ("Crown.p", -0.12f)).Home(1.1f))),
        ("HitLeft", () => SideT("HitLeft", 1)), ("HitRight", () => SideT("HitRight", -1)),
        ("Stagger", () => Once("Stagger", 2.5f, null, new Score(this)
            .At(0.20f, [("Z", -0.22f), ("Pitch", -0.18f), ("Crown.p", -0.16f), .. Bows(Branches, 0.06f)]).Step("legBL", 0.16f, 0.48f, 0.05f, -0.36f, 0.22f).Step("legBR", 0.50f, 0.82f, -0.05f, -0.36f, 0.22f)
            .At(0.70f, ("Z", -0.30f), ("X", 0.12f), ("Y", -0.22f), ("Pitch", 0.08f), ("Roll", -0.10f), ("Crown.r", -0.14f)).At(1.20f, ("X", -0.10f), ("Y", -0.20f), ("Roll", 0.10f), ("Crown.r", 0.14f)).Step("legBL", 1.40f, 1.68f, 0, 0, 0.16f).Step("legBR", 1.75f, 2.03f, 0, 0, 0.16f)
            .At(1.75f, ("X", 0), ("Z", -0.12f), ("Y", -0.08f), ("Roll", 0), ("Crown.r", -0.05f)).Home(2.5f))),
        ("Jump", () => Once("Jump", 0.95f, 0.56f, new Score(this).At(0.40f, [("Y", -0.40f), ("Pitch", 0.05f), .. Bows(Branches, 0.05f), .. Feet("leg", 0, 0)]).At(0.58f, [("Y", 0.12f), ("Pitch", -0.05f), .. Feet("leg", 0, 0), .. Apart("leg", 0)]).At(0.95f, [.. AirT, ("Y", 0.10f), ("Pitch", 0)]))),
        ("Fall", () => Make("Fall", true, 1.1f, default, null, t =>
        {
            var s = _ready.Copy();
            foreach (var (n, v) in AirT) s.Add(n, v);
            s["Y"] += 0.10f; s["Pitch"] += 0.04f * Wave(t); s["Roll"] += 0.04f * Wave(t + 0.25f);
            for (int i = 0; i < 4; i++) { s[_rig.Legs[i] + ".Z"] += 0.12f * Wave(t + i * 0.25f); s[_rig.Legs[i] + ".Y"] += 0.08f * Wave(t + i * 0.25f + 0.25f); }
            return s;
        }, (_, _) => [], false, new(0, -5, 0))),
        ("Land", () => Once("Land", 1.4f, 0.10f, new Score(this).At(0, [.. AirT, ("Y", 0.10f)]).At(0.10f, [.. Feet("leg", 0, 0), .. Apart("leg", 0), ("Y", 0)]).At(0.32f, [("Y", -0.44f), ("Pitch", 0.06f), ("Crown.p", 0.10f), .. Bows(Branches, 0.10f)]).At(0.70f, ("Y", -0.16f), ("Pitch", 0), ("Crown.p", 0)).Home(1.4f))),
        ("LieDown", () => Once("LieDown", 2.8f, null, new Score(this).At(0.9f, ("Y", -0.26f), ("Pitch", 0.05f)).At(2.0f, [("Y", -0.52f), ("Pitch", 0), .. Bows(Branches, -0.02f)]).At(2.8f, Stump))),
        ("Sleep", () => Stay("Sleep", 5.6f, (t, s) => { foreach (var (n, v) in Stump) s.Add(n, v); float air = 0.5f - 0.5f * Wave(t); s["Y"] += 0.03f * air; s["Crown.p"] -= 0.03f * air; s["Maw1.p"] -= 0.06f * air; Writhe(s, Branches, t, 0.03f); }, true)),
        ("WakeUp", () => Once("WakeUp", 2.4f, null, new Score(this).At(0, Stump).At(0.45f, [("Crown.p", -0.08f), .. Bows(Branches, 0.08f)]).At(1.10f, ("Y", -0.38f), ("Pitch", 0.06f)).At(1.75f, [("Y", 0.02f), ("Pitch", -0.03f), .. Bows(Branches, 0.04f)]).Home(2.4f))),
        // Felled.
        ("Death", () => Once("Death", 3.8f, null, new Score(this)
            .At(0.35f, [("Pitch", -0.12f), ("Crown.p", -0.12f), ("Maw1.p", -0.3f), ("Limp", 0), .. Bows(Branches, -0.12f), .. Feet("leg", 0, 0), .. Apart("leg", 0)])
            .At(1.05f, [("Roll", -0.16f), ("Pitch", 0.02f), ("X", 0.10f), ("Y", -0.05f), ("legFR.Free", 0.05f), ("legBR.Free", 0.05f), ("legFL.Free", 0.02f), ("legBL.Free", 0.02f), .. Apart("leg", 0)])
            .At(2.00f, [("Roll", -1.45f), ("X", 0.95f), ("Y", -0.42f), ("Limp", 0.7f), .. Feet("leg", 1, 0), .. Bows(Branches, 0.04f)]).At(2.18f, ("Roll", -1.34f)).At(2.40f, ("Roll", -1.46f), ("Limp", 1)).At(3.1f, ("legFR.Y", 0.25f), ("legBR.Y", 0.18f), ("legFR.X", 0.20f), ("legBR.X", 0.18f)))),
        // The legs fold outward, the trunk stays up, the crown goes limp.
        ("Death2", () => Once("Death2", 3.4f, null, new Score(this)
            .At(0.30f, [("Y", 0.02f), ("Crown.p", -0.14f), ("Limp", 0), .. Bows(Branches, 0.10f), .. Feet("leg", 0.002f, 0), .. Apart("leg", 0)]).At(1.00f, [("Y", -0.52f), ("Pitch", 0.10f), ("Roll", 0.06f), ("Limp", 0.6f), .. Apart("leg", 0.14f), .. Feet("leg", 0.02f, 0)]).At(1.18f, ("Y", -0.46f))
            .At(1.45f, ("Y", -0.60f), ("Pitch", 0.20f), ("Roll", 0.10f), ("Crown.p", 0.25f), ("Limp", 1)).At(2.4f, ("Crown.p", 0.32f), ("Crown.r", 0.12f), ("Maw1.p", 0.12f)))),
    ];

    // Not fields: those would be made before the tentacles they are about.
    private static (string, float)[] AirT => [.. Feet("leg", 1, 0.16f), .. Apart("leg", -0.06f), .. Bows(Branches, -0.05f)];
    private static (string, float)[] Stump => [("Y", -0.58f), ("Crown.p", 0.03f), .. Bows(Branches, -0.07f)];
    private static (string, float)[] Tree => [("Y", 0), .. Bows(Branches, -0.02f)];

    private static void Sway(float t, Stance s, float size)
    {
        float a = t * MathF.Tau;
        s["Y"] += 0.015f * MathF.Sin(a) - 0.02f; s["Crown.p"] += 0.035f * MathF.Sin(a - 0.6f); s["Crown.r"] += 0.035f * MathF.Cos(a - 0.6f); s["X"] += 0.02f * MathF.Cos(a); s["Maw1.p"] += 0.06f * MathF.Sin(a * 2); s["Maw2.y"] += 0.07f * MathF.Sin(a * 2 + 2); s["Maw3.y"] += 0.07f * MathF.Sin(a * 3 + 1);
        Writhe(s, Branches, t, size);
    }

    private static void Trot(float t, Stance s, float big)
    {
        s["Y"] += -0.06f + 0.022f * Wave(2 * t - 0.6f) * big; s["X"] += 0.05f * Wave(t - 0.18f) * big; s["Roll"] -= 0.035f * Wave(t - 0.18f) * big; s["Pitch"] += 0.02f * Wave(2 * t - 0.1f) * big; s["Yaw"] -= 0.05f * Wave(t) * big;
        s["Crown.r"] += 0.06f * Wave(t - 0.30f) * big; s["Crown.p"] += 0.04f * Wave(2 * t - 0.3f) * big; s["Crown.y"] += 0.06f * Wave(t - 0.05f) * big;
        Writhe(s, Branches, t, 0.08f);
    }

    private static Gait Hooves(float cycle, float stand, float step, float lift, float[] lands, float big) => new(cycle, stand, step, lift, lands, (t, s) => Trot(t, s, big)) { Tip = 0.45f };

    private Clip SideT(string name, float side) => Once(name, 1.1f, null, new Score(this)
        .At(0.10f, ("X", -0.10f * side), ("Roll", 0.10f * side), ("Crown.r", 0.14f * side)).At(0.28f, ("X", -0.12f * side), ("Y", -0.10f), ("Crown.r", -0.12f * side)).Home(1.1f));
}

namespace BadMonsters.Core.Bodies;

/// <summary>
/// A heap that has put out four limbs for as long as it needs them. The belly drags, the upper part slops about on the lower one,
/// always late, and every mouth and arm does as it pleases.
/// </summary>
internal sealed partial class AlienMoves
{
    private (string, Func<Clip>)[] BroodMoves() =>
    [
        ("Idle", () => Stay("Idle", 4.4f, (t, s) => Boil(t, s, 1), true)),
        ("Idle2", () => Stay("Idle2", 6.0f, (t, s) =>
        {
            // Leans to look, first here, then there. All eyes at once.
            Boil(t, s, 1);
            float look = Within(t, 0.05f, 0.48f, 0.12f) - Within(t, 0.52f, 0.95f, 0.12f);
            s["Top.y"] += look * 0.55f; s["Heap.y"] += look * 0.25f; s["Heap.p"] += MathF.Abs(look) * 0.12f; s["Top.p"] += MathF.Abs(look) * 0.15f; s["Heap.r"] -= look * 0.08f;
        }, true)),
        // Its mouths argue.
        ("Idle3", () => Stay("Idle3", 4.0f, (t, s) =>
        {
            Boil(t, s, 1);
            float on = Within(t, 0.05f, 0.95f, 0.15f);
            s["Maw1.p"] += 0.22f * MathF.Sin(t * MathF.Tau * 6) * on; s["Maw2.r"] += 0.26f * MathF.Sin(t * MathF.Tau * 7 + 1) * on; s["Maw3.p"] += 0.26f * MathF.Sin(t * MathF.Tau * 8 + 2) * on;
            s["Heap.y"] += 0.10f * MathF.Sin(t * MathF.Tau * 3) * on; s["Top.r"] += 0.10f * MathF.Sin(t * MathF.Tau * 3 + 1) * on;
        }, true)),
        ("Walk", () => Go("Walk", Haul(1.9f, 0.70f, 0.56f, 0.22f, InTurn, 1))),
        ("Run", () => Go("Run", Haul(1.05f, 0.52f, 0.64f, 0.28f, Crosswise, 1.4f))),
        // Throws itself forward, front limbs together, then the back ones.
        ("Sprint", () => Go("Sprint", Haul(0.80f, 0.42f, 0.70f, 0.34f, [0.50f, 0, 0.07f, 0.57f], 1.2f) with { Body = (t, s) =>
        {
            Slop(t, s, 0.8f);
            float front = Wave(t - 0.74f);
            s["Pitch"] += 0.10f * front; s["Y"] += 0.12f + 0.05f * Wave(2 * t - 0.4f); s["Heap.p"] -= 0.18f * Wave(t - 0.86f); s["Top.p"] -= 0.22f * Wave(t - 0.94f); s["Heap.p"] += 0.12f;
            foreach (var (n, v) in Bows(Arms, 0.05f)) s.Add(n, v);
        } })),
        ("Sneak", () => Go("Sneak", Haul(2.8f, 0.76f, 0.48f, 0.14f, InTurn, 0.7f) with { Body = (t, s) => { Slop(t, s, 0.7f); s["Y"] -= 0.04f; s["Heap.p"] += 0.16f; s["Top.p"] += 0.18f; foreach (var (n, v) in Bows(Arms, 0.09f)) s.Add(n, v); } })),
        ("WalkBack", () => Go("WalkBack", Haul(2.0f, 0.70f, 0.46f, 0.20f, [0, 0.25f, 0.75f, 0.5f], 0.9f) with { Heading = 180 })),
        ("WalkLeft", () => Go("WalkLeft", Haul(1.9f, 0.70f, 0.42f, 0.20f, InTurn, 0.9f) with { Heading = 90 })),
        ("WalkRight", () => Go("WalkRight", Haul(1.9f, 0.70f, 0.42f, 0.20f, [0.5f, 0.25f, 0.75f, 0], 0.9f) with { Heading = -90 })),
        ("TurnLeft", () => Turning("TurnLeft", 1, 1.6f, 0.70f, 0.42f, 0.20f, InTurn, (t, s) => { Slop(t, s, 0.8f); s["Heap.y"] += 0.12f; s["Top.y"] += 0.25f; })),
        ("TurnRight", () => Turning("TurnRight", -1, 1.6f, 0.70f, 0.42f, 0.20f, [0.5f, 0.25f, 0.75f, 0], (t, s) => { Slop(t + 0.5f, s, 0.8f); s["Heap.y"] -= 0.12f; s["Top.y"] -= 0.25f; })),
        ("Notice", () => Once("Notice", 1.8f, null, new Score(this)
            .At(0.20f, [("Heap.p", -0.10f), ("Top.p", -0.25f), .. Bows(Arms, -0.10f)]).At(0.55f, [("Y", 0.12f), ("Heap.p", -0.14f), ("Top.p", -0.20f), ("Maw1.p", -0.2f), .. Bows(Arms, -0.14f)]).At(1.10f, [("Y", 0.05f), ("Heap.p", 0.14f), ("Top.p", 0.20f), .. Bows(Arms, 0.02f)]).Home(1.8f))),
        // All mouths at once.
        ("Roar", () => Once("Roar", 3.0f, 0.80f, new Score(this)
            .At(0.52f, [("Y", 0), ("Heap.p", 0.18f), ("Top.p", 0.25f), ("Maw1.p", 0.2f), .. Bows(Arms, 0.12f)]).At(0.90f, [("Y", 0.20f), ("Heap.p", -0.20f), ("Top.p", -0.30f), ("Maw1.p", -0.32f), ("Maw3.p", 0.25f), .. Bows(Arms, -0.17f)])
            .At(2.20f, [("Y", 0.16f), ("Heap.p", -0.16f), ("Top.p", -0.25f), ("Maw1.p", -0.26f), ("Maw3.p", 0.2f), .. Bows(Arms, -0.14f)]).Home(3.0f), (t, s) =>
            {
                float on = Within(t, 0.80f, 2.35f);
                s["Heap.r"] += MathF.Sin(t * 31) * 0.03f * on; s["Top.r"] += MathF.Sin(t * 31 - 1) * 0.06f * on; s["Heap.y"] += MathF.Sin(t * 5) * 0.14f * on; s["Maw1.y"] += MathF.Sin(t * 37) * 0.07f * on; s["Maw2.y"] += MathF.Sin(t * 35) * 0.12f * on;
                Writhe(s, Arms, t * 1.6f, 0.10f * on);
            })),
        // Beats the ground with its limbs and swells.
        ("Threaten", () => Once("Threaten", 3.0f, null, new Score(this)
            .At(0.40f, [("Y", 0.16f), ("Heap.p", -0.12f), ("Top.p", -0.15f), .. Bows(Arms, -0.14f)]).Step("limbFL", 0.35f, 0.75f, 0.08f, 0.12f, 0.45f).At(0.80f, ("Y", 0.06f), ("Heap.r", -0.10f), ("Heap.p", 0.05f)).At(1.10f, ("Y", 0.16f), ("Heap.r", 0.06f), ("Heap.p", -0.10f))
            .Step("limbFR", 1.05f, 1.45f, -0.08f, 0.12f, 0.45f).At(1.50f, ("Y", 0.06f), ("Heap.r", 0.10f), ("Heap.p", 0.05f)).At(2.00f, [("Y", 0.18f), ("Heap.r", 0), ("Heap.p", -0.15f), ("Maw1.p", -0.2f), .. Bows(Arms, -0.10f)])
            .Step("limbFL", 2.05f, 2.30f, 0, 0, 0.14f).Step("limbFR", 2.35f, 2.60f, 0, 0, 0.14f).Home(3.0f), (t, s) => Writhe(s, Arms, t * 1.2f, 0.08f * Within(t, 0.2f, 2.7f)))),
        // The front mouth first, the rest of it after.
        ("Attack", () => Once("Attack", 1.7f, 0.66f, new Score(this)
            .At(0.42f, [("Z", -0.26f), ("Y", 0.06f), ("Heap.p", -0.24f), ("Top.p", -0.15f), ("Maw1.p", -0.30f), .. Bows(Arms, -0.10f)]).At(0.54f, ("Heap.p", -0.27f)).At(0.67f, [("Z", 0.34f), ("Y", 0.06f), ("Pitch", 0.10f), ("Heap.p", 0.34f), ("Top.p", 0.20f), ("Maw1.p", 0.05f), .. Bows(Arms, 0.06f)])
            .At(0.76f, ("Maw1.p", -0.25f)).At(1.08f, ("Z", 0.20f), ("Heap.p", 0.24f), ("Pitch", 0.05f), ("Top.p", 0.10f), ("Maw1.p", -0.05f)).Home(1.7f),
            (t, s) => { float on = Within(t, 0.68f, 1.15f, 0.1f); s["Heap.y"] += MathF.Sin((t - 0.68f) * 26) * 0.16f * on; s["Maw1.y"] += MathF.Sin((t - 0.70f) * 26) * 0.22f * on; })),
        // Two arms from above.
        ("Attack2", () => Once("Attack2", 1.8f, 0.74f, new Score(this)
            .At(0.48f, [("Heap.p", -0.18f), ("Top.p", -0.25f), ("Z", -0.10f), ("Y", 0.08f), ("armA.p", -0.22f), ("armA.r", 0.16f), ("armA.y", -0.10f), ("armB.p", -0.22f), ("armB.r", -0.16f), ("armB.y", 0.10f)])
            .At(0.60f, ("armA.p", -0.26f), ("armB.p", -0.26f)).At(0.76f, ("Heap.p", 0.30f), ("Top.p", 0.35f), ("Z", 0.16f), ("armA.p", 0.36f), ("armA.r", 0.06f), ("armA.y", -0.16f), ("armB.p", 0.36f), ("armB.r", -0.06f), ("armB.y", 0.16f))
            .At(1.10f, ("Heap.p", 0.22f), ("Top.p", 0.20f), ("armA.p", 0.24f), ("armB.p", 0.24f)).Home(1.8f))),
        // Turns, and everything that hangs on it comes along.
        ("Attack3", () => Once("Attack3", 2.0f, 0.86f, new Score(this)
            .At(0.52f, [("Heap.y", 0.40f), ("Yaw", 0.14f), ("Top.y", 0.30f), ("Y", 0.08f), ("Heap.r", 0.08f), .. Arms.Select(a => (a.Name + ".y", 0.10f)), .. Bows(Arms, 0.04f)])
            .At(0.66f, ("Heap.y", 0.44f)).At(0.92f, [("Heap.y", -0.50f), ("Yaw", -0.18f), ("Top.y", -0.35f), ("Heap.r", -0.10f), .. Arms.Select(a => (a.Name + ".y", 0.22f)), .. Bows(Arms, 0.12f)])
            .At(1.15f, [("Heap.y", -0.56f), .. Arms.Select(a => (a.Name + ".y", -0.20f))]).At(1.50f, [("Heap.y", -0.20f), ("Yaw", -0.06f), .. Arms.Select(a => (a.Name + ".y", -0.04f))]).Home(2.0f))),
        // Rises and comes down on top of somebody.
        ("Engulf", () => Once("Engulf", 3.4f, 1.10f, new Score(this)
            .At(0.35f, [("Y", 0), ("Heap.p", 0.12f), .. Feet("limb", 0, 0), .. Apart("limb", 0)]).At(0.85f, [("Y", 0.42f), ("Z", 0.05f), ("Pitch", -0.42f), ("Heap.p", -0.20f), ("Top.p", -0.15f), ("limbF*.Y", 1.10f), ("limbF*.Z", 0.25f), ("limbF*.X", 0.05f), ("limbF*.p", -0.6f), .. Bows(Arms, -0.12f)])
            .At(0.98f, ("Pitch", -0.45f), ("Y", 0.44f), ("limbF*.Y", 1.15f)).At(1.12f, [("Y", 0.02f), ("Z", 0.35f), ("Pitch", 0.10f), ("Heap.p", 0.24f), ("Top.p", 0.30f), ("limbF*.Y", 0), ("limbF*.Z", 0.35f), ("limbF*.X", 0.08f), ("limbF*.p", 0), .. Bows(Arms, 0.16f)])
            .At(2.30f, [("Y", 0.02f), ("Z", 0.30f), ("Pitch", 0.06f), ("Heap.p", 0.20f), ("Top.p", 0.24f), ("limbF*.Y", 0), ("limbF*.Z", 0.35f), ("limbF*.X", 0.08f), .. Bows(Arms, 0.14f)])
            .Step("limbFL", 2.40f, 2.70f, 0, 0, 0.14f, 0.08f, 0.35f).Step("limbFR", 2.75f, 3.05f, 0, 0, 0.14f, -0.08f, 0.35f).Home(3.4f),
            (t, s) => { float on = Within(t, 1.15f, 2.4f); s["Heap.r"] += MathF.Sin(t * 9) * 0.10f * on; s["Heap.y"] += MathF.Sin(t * 9 + 1.2f) * 0.10f * on; s["Top.r"] += MathF.Sin(t * 9 - 0.8f) * 0.14f * on; })),
        ("Eat", () => Stay("Eat", 2.4f, (t, s) =>
        {
            Boil(t, s, 1);
            float gulp = 0.5f + 0.5f * Wave(t * 2);
            s["Heap.p"] += 0.26f + 0.08f * gulp; s["Top.p"] += 0.12f; s["Maw1.p"] += 0.30f - 0.40f * gulp; s["Heap.r"] += 0.06f * Wave(t); s["armA.p"] += 0.10f + 0.10f * Wave(t); s["armB.p"] += 0.10f - 0.10f * Wave(t); s["armA.y"] -= 0.10f; s["armB.y"] += 0.10f;
        }, true)),
        ("Hit", () => Once("Hit", 1.1f, null, new Score(this).At(0.10f, [("Z", -0.12f), ("Heap.p", -0.20f), ("Top.p", -0.10f), .. Bows(Arms, 0.08f)]).At(0.28f, ("Z", -0.14f), ("Heap.p", 0.08f), ("Top.p", -0.25f)).At(0.50f, ("Heap.p", -0.06f), ("Top.p", 0.14f)).Home(1.1f))),
        ("HitBack", () => Once("HitBack", 1.1f, null, new Score(this).At(0.10f, [("Z", 0.12f), ("Heap.p", 0.20f), ("Top.p", 0.10f), .. Bows(Arms, 0.08f)]).At(0.28f, ("Z", 0.14f), ("Heap.p", -0.08f), ("Top.p", 0.25f)).At(0.50f, ("Heap.p", 0.06f), ("Top.p", -0.14f)).Home(1.1f))),
        ("HitLeft", () => SideB("HitLeft", 1)), ("HitRight", () => SideB("HitRight", -1)),
        ("Stagger", () => Once("Stagger", 2.4f, null, new Score(this)
            .At(0.20f, [("Z", -0.20f), ("Heap.p", -0.30f), ("Top.p", -0.20f), ("Y", 0.08f), .. Bows(Arms, -0.08f)]).Step("limbBL", 0.18f, 0.50f, 0.05f, -0.28f, 0.16f).Step("limbBR", 0.45f, 0.78f, -0.05f, -0.28f, 0.16f)
            .At(0.65f, ("Z", -0.28f), ("X", 0.10f), ("Heap.p", 0.15f), ("Heap.r", -0.18f), ("Top.p", -0.10f), ("Top.r", -0.20f)).At(1.15f, ("X", -0.08f), ("Heap.r", 0.16f), ("Top.r", 0.22f), ("Heap.p", 0.05f)).Step("limbBL", 1.35f, 1.62f, 0, 0, 0.12f).Step("limbBR", 1.70f, 1.98f, 0, 0, 0.12f)
            .At(1.65f, ("X", 0.02f), ("Z", -0.12f), ("Heap.r", -0.06f), ("Top.r", -0.10f)).Home(2.4f))),
        ("Jump", () => Once("Jump", 0.95f, 0.56f, new Score(this).At(0.40f, [("Y", 0), ("Heap.p", 0.14f), ("Top.p", 0.20f), .. Bows(Arms, 0.10f), .. Feet("limb", 0, 0)]).At(0.58f, [("Y", 0.34f), ("Heap.p", -0.10f), ("Top.p", -0.10f), .. Feet("limb", 0, 0), .. Apart("limb", 0)]).At(0.95f, [.. AirB, ("Y", 0.30f), ("Heap.p", 0), ("Top.p", 0)]))),
        ("Fall", () => Make("Fall", true, 1.1f, default, null, t =>
        {
            var s = _ready.Copy();
            foreach (var (n, v) in AirB) s.Add(n, v);
            s["Y"] += 0.30f; s["Heap.r"] += 0.06f * Wave(t); s["Top.r"] += 0.08f * Wave(t - 0.2f); s["Pitch"] += 0.04f * Wave(t + 0.2f);
            for (int i = 0; i < 4; i++) s[_rig.Legs[i] + ".Y"] += 0.08f * Wave(t * 2 + i * 0.25f);
            return s;
        }, (_, _) => [], false, new(0, -5, 0))),
        ("Land", () => Once("Land", 1.5f, 0.10f, new Score(this).At(0, [.. AirB, ("Y", 0.30f)]).At(0.10f, [.. Feet("limb", 0, 0), .. Apart("limb", 0), ("Y", 0.12f)]).At(0.24f, [("Y", 0), ("Heap.p", 0.20f), ("Top.p", 0.25f), .. Bows(Arms, 0.12f)]).At(0.50f, ("Heap.p", -0.10f), ("Top.p", -0.14f)).At(0.80f, ("Heap.p", 0.05f), ("Top.p", 0.07f)).Home(1.5f))),
        // Draws its limbs in as far as they go and sags.
        ("LieDown", () => Once("LieDown", 2.8f, null, new Score(this).At(0.8f, ("Y", 0.06f), ("Heap.p", -0.06f)).At(2.0f, [("Y", 0), ("Heap.p", 0.14f), ("Top.p", 0.30f), .. Bows(Arms, 0.10f)]).At(2.8f, Sag))),
        ("Sleep", () => Stay("Sleep", 5.4f, (t, s) =>
        {
            foreach (var (n, v) in Sag) s.Add(n, v);
            float air = 0.5f - 0.5f * Wave(t);
            s["Heap.p"] -= 0.05f * air; s["Top.p"] -= 0.06f * air; s["Heap.r"] += 0.03f * MathF.Sin(t * MathF.Tau); s["Maw1.p"] -= 0.06f * air;
            Writhe(s, Arms, t, 0.03f);
        }, true)),
        ("WakeUp", () => Once("WakeUp", 2.2f, null, new Score(this).At(0, Sag).At(0.50f, [("Heap.p", 0.05f), ("Top.p", -0.10f), .. Bows(Arms, -0.04f)]).At(1.20f, [("Y", 0.14f), ("Heap.p", -0.14f), ("Top.p", -0.16f), .. Bows(Arms, -0.12f)]).Home(2.2f))),
        // Collapses into itself. One arm after the other forgets to hold on.
        ("Death", () => Once("Death", 3.4f, null, new Score(this)
            .At(0.35f, [("Y", 0.22f), ("Heap.p", -0.24f), ("Top.p", -0.30f), ("Maw1.p", -0.30f), ("Limp", 0), .. Bows(Arms, -0.16f), .. Feet("limb", 0.002f, 0), .. Apart("limb", 0)])
            .At(1.00f, [("Y", 0), ("Heap.p", 0.28f), ("Top.p", 0.40f), ("Heap.r", -0.10f), ("Limp", 0.6f), .. Bows(Arms, 0.12f), .. Apart("limb", 0.10f), .. Feet("limb", 0.02f, 0)]).At(1.20f, ("Heap.p", 0.18f), ("Top.p", 0.28f)).At(1.50f, [("Heap.p", 0.36f), ("Top.p", 0.50f), ("Heap.r", -0.16f), ("Limp", 1), .. Bows(Arms, 0.16f)])
            .At(2.4f, ("Top.r", -0.25f), ("Maw1.p", 0.15f), ("Heap.p", 0.40f)), (t, s) => { float on = Within(t, 1.6f, 3.2f, 0.4f); s["Heap.y"] += MathF.Sin(t * 13) * 0.025f * on; })),
        // Slides over to one side.
        ("Death2", () => Once("Death2", 3.2f, null, new Score(this)
            .At(0.25f, [("Heap.r", 0.16f), ("Top.r", 0.20f), ("Y", 0.10f), ("Limp", 0), .. Bows(Arms, -0.10f), .. Feet("limb", 0, 0), .. Apart("limb", 0)])
            .At(1.05f, [("X", 0.24f), ("Y", 0.08f), ("Roll", -0.26f), ("Heap.r", -0.34f), ("Top.r", -0.40f), ("Limp", 0.7f), ("limbFR.Free", 0.5f), ("limbBR.Free", 0.5f), .. Bows(Arms, 0.10f)]).At(1.25f, ("Heap.r", -0.24f), ("Top.r", -0.28f)).At(1.55f, ("Heap.r", -0.40f), ("Top.r", -0.50f), ("Roll", -0.24f), ("Limp", 1))
            .At(2.4f, ("Top.p", 0.25f), ("Maw2.r", 0.2f)))),
    ];

    // Not fields: those would be made before the tentacles they are about.
    private static (string, float)[] AirB => [.. Feet("limb", 1, 0.10f), .. Apart("limb", -0.06f), .. Bows(Arms, 0.06f)];
    private static (string, float)[] Sag => [("Y", 0), ("Heap.p", 0.22f), ("Top.p", 0.42f), ("Heap.r", 0.06f), ("Top.r", 0.16f), .. Bows(Arms, 0.15f)];

    private static void Boil(float t, Stance s, float turns)
    {
        float a = t * turns * MathF.Tau;
        s["Y"] += 0.05f + 0.03f * MathF.Sin(a); s["Heap.p"] -= 0.035f * MathF.Sin(a - 0.5f); s["Heap.r"] += 0.045f * MathF.Sin(a + 1.2f); s["Top.p"] -= 0.06f * MathF.Sin(a - 1.1f); s["Top.r"] += 0.08f * MathF.Sin(a + 0.6f);
        s["Maw1.p"] += 0.09f * MathF.Sin(a * 2); s["Maw2.y"] += 0.12f * MathF.Sin(a * 2 + 2); s["Maw3.y"] += 0.12f * MathF.Sin(a * 3 + 1);
        Writhe(s, Arms, t * turns, 0.13f);
    }

    private static void Slop(float t, Stance s, float big)
    {
        // The front left limb lands at 0.
        s["Y"] += 0.10f + 0.03f * Wave(2 * t - 0.6f) * big; s["X"] += 0.06f * Wave(t - 0.30f) * big; s["Yaw"] -= 0.06f * Wave(t - 0.05f) * big; s["Roll"] += 0.035f * Wave(t - 0.70f) * big; s["Pitch"] += 0.03f * Wave(2 * t - 0.1f) * big;
        s["Heap.r"] -= 0.09f * Wave(t - 0.42f) * big; s["Heap.p"] += 0.06f + 0.06f * Wave(2 * t - 0.2f) * big; s["Top.r"] -= 0.12f * Wave(t - 0.54f) * big; s["Top.p"] += 0.07f * Wave(2 * t - 0.36f) * big; s["Heap.y"] += 0.07f * Wave(t - 0.1f) * big;
        s["Maw1.p"] += 0.10f * Wave(2 * t);
        Writhe(s, Arms, t, 0.10f);
    }

    private static Gait Haul(float cycle, float stand, float step, float lift, float[] lands, float big) => new(cycle, stand, step, lift, lands, (t, s) => Slop(t, s, big)) { Tip = 0.3f };

    private Clip SideB(string name, float side) => Once(name, 1.1f, null, new Score(this)
        .At(0.10f, ("X", -0.10f * side), ("Heap.r", 0.20f * side), ("Top.r", 0.10f * side)).At(0.28f, ("X", -0.12f * side), ("Heap.r", -0.08f * side), ("Top.r", 0.28f * side)).At(0.50f, ("Heap.r", 0.06f * side), ("Top.r", -0.16f * side)).Home(1.1f));
}

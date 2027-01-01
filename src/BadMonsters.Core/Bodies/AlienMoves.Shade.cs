namespace BadMonsters.Core.Bodies;

/// <summary>
/// Moves like something that has not eaten for a long time and is not tired yet: the head hangs and stays still, the shoulder
/// blades go up and down over it, and the back does the running. It bites and is gone; the others do the rest.
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>What the poses below are made for: length of a hind leg.</summary>
    private const float ShadeLeg = 0.985f;

    /// <summary>Lets a low body stay above the ground on other legs, and lays its ears back whenever it opens its mouth wide.</summary>
    private void FitShade(Stance s)
    {
        if (s["Y"] < 0) s["Y"] *= _stride * _stride;
        float back = Geo.Smooth(0.15f, 0.55f, s["Jaw.p"]) * 0.45f * (1 - s["Limp"]);
        s["EarL.p"] -= back; s["EarR.p"] -= back;
    }

    private (string, Func<Clip>)[] ShadeMoves() =>
    [
        ("Idle", () => Stay("Idle", 3.6f, Pant)),
        // Listens: first one ear, then the head, then nothing of it moves at all.
        ("Idle2", () => Stay("Idle2", 6.0f, (t, s) =>
        {
            Pant(Part(t * 2), s);
            float left = Within(t, 0.06f, 0.46f, 0.07f), right = Within(t, 0.53f, 0.94f, 0.07f), look = Within(t, 0.11f, 0.47f, 0.08f) - Within(t, 0.58f, 0.95f, 0.08f);
            s["EarL.y"] += 0.5f * left; s["EarR.y"] -= 0.5f * right; s["EarL.p"] += 0.35f * left; s["EarR.p"] += 0.35f * right;
            s["Neck.y"] += look * 0.40f; s["Head.y"] += look * 0.32f; s["Neck.p"] -= 0.30f * MathF.Abs(look); s["Head.p"] += 0.16f * MathF.Abs(look); s["Head.r"] += 0.16f * look; s["Chest.y"] += 0.07f * look; s["Jaw.p"] -= 0.06f * MathF.Abs(look);
        })),
        // A shiver from the skull to the last strand of its tail.
        ("Idle3", () => Stay("Idle3", 5.0f, (t, s) =>
        {
            Pant(t, s);
            float fast = t * MathF.Tau * 24;
            string[] chain = ["Head", "Neck", "Chest", "Spine", "Tail1", "Tail2", "Tail3"];
            for (int i = 0; i < chain.Length; i++) s[chain[i] + (i < 4 ? ".r" : ".y")] += (i switch { 0 => 0.34f, 1 => 0.16f, 2 or 3 => 0.07f, _ => 0.16f }) * MathF.Sin(fast - i * 0.8f) * Within(t, 0.22f + i * 0.025f, 0.52f + i * 0.030f, 0.09f);
            float on = Within(t, 0.22f, 0.66f, 0.10f);
            s["Y"] -= 0.06f * on; s["Neck.p"] += 0.10f * on; s["EarL.p"] -= 0.4f * on; s["EarR.p"] -= 0.4f * on;
        })),
        ("Walk", () => Go("Walk", Slouch(1.20f, 0.66f, 0.78f, 0.15f))),
        // Diagonal pairs, for hours.
        ("Trot", () => Go("Trot", new(0.62f, 0.46f, 0.84f, 0.20f, [0, 0.5f, 0.53f, 0.03f], (t, s) =>
        {
            Slink(t, s, 0.6f); s["Y"] += -0.03f + 0.035f * Wave(2 * t - 0.72f); s["Neck.p"] += 0.05f + 0.03f * Wave(2 * t - 0.3f); s["Jaw.p"] += 0.10f; Trails(s, t, 0.05f, -0.05f);
        }) { Tip = 0.6f })),
        ("Run", () => Go("Run", Course(0.60f, 0.32f, 1.00f, 0.25f, 0.85f))),
        ("Sprint", () => Go("Sprint", Course(0.44f, 0.25f, 0.92f, 0.26f, 1.25f))),
        ("Sprint2", () => Go("Sprint2", Course(0.44f, 0.25f, 0.92f, 0.26f, 1.25f) with { Lands = Staggered })),
        // Folds up to half its length and flies out of it.
        ("SprintLeap", () => Leaping("SprintLeap", new(0.70f, 0.14f, 0.70f, 0.28f, -0.02f, 0.05f, 0.15f, 0.15f), (b, s) =>
        {
            s["Y"] -= 0.03f * b.Press; s["Pitch"] += 0.17f * b.Nose - 0.06f * b.Press - 0.02f; s["Spine.p"] += 0.30f * b.Press - 0.15f * b.Stretch; s["Chest.p"] += 0.18f * b.Press - 0.10f * b.Stretch;
            s["Neck.p"] -= 0.15f * b.Nose + 0.21f * b.Press - 0.06f * b.Stretch; s["Head.p"] -= 0.06f * b.Nose + 0.04f * b.Press; s["Jaw.p"] += 0.12f + 0.24f * b.Stretch;
            s["Chest.r"] += 0.06f * b.Lean; s["Roll"] += 0.03f * Wave(b.Time - 0.28f); s["Neck.y"] += 0.04f * b.Lean; s["EarL.p"] -= 0.35f; s["EarR.p"] -= 0.35f; Trails(s, b.Time, 0.07f, -0.06f - 0.05f * b.Stretch);
        })),
        ("Sneak", () => Go("Sneak", Slouch(1.9f, 0.72f, 0.66f, 0.13f) with { Body = (t, s) => { Slink(t, s, 0.7f); s["Y"] -= 0.20f; s["Chest.p"] += 0.05f; s["Neck.p"] += 0.10f; s["Head.p"] -= 0.14f; s["EarL.p"] -= 0.3f; s["EarR.p"] -= 0.3f; Trails(s, t, 0.03f, 0.03f); } })),
        // Goes around what it hunts and does not take its eyes off it. Left: the prey is on its left.
        ("CircleLeft", () => Go("CircleLeft", Circling(1))), ("CircleRight", () => Go("CircleRight", Circling(-1))),
        ("WalkBack", () => Go("WalkBack", Slouch(1.25f, 0.68f, 0.54f, 0.14f) with { Heading = 180, Lands = [0, 0.5f, 0.25f, 0.75f] })),
        ("WalkLeft", () => Go("WalkLeft", Slouch(1.05f, 0.64f, 0.36f, 0.14f) with { Heading = 90 })),
        ("WalkRight", () => Go("WalkRight", Slouch(1.05f, 0.64f, 0.36f, 0.14f) with { Heading = -90, Lands = [0.75f, 0.25f, 0.5f, 0] })),
        ("TurnLeft", () => Turning("TurnLeft", 1, 0.95f, 0.60f, 0.50f, 0.14f, [0, 0.5f, 0.5f, 0], (t, s) => { Slink(t, s, 0.5f); s["Neck.y"] += 0.34f; s["Head.y"] += 0.14f; s["Chest.y"] += 0.10f; s["Spine.y"] += 0.08f; })),
        ("TurnRight", () => Turning("TurnRight", -1, 0.95f, 0.60f, 0.50f, 0.14f, [0.5f, 0, 0, 0.5f], (t, s) => { Slink(t + 0.5f, s, 0.5f); s["Neck.y"] -= 0.34f; s["Head.y"] -= 0.14f; s["Chest.y"] -= 0.10f; s["Spine.y"] -= 0.08f; })),
        ("Notice", () => Once("Notice", 1.4f, null, new Score(this)
            .At(0.10f, ("Neck.p", -0.35f), ("Head.p", 0.10f), ("Y", 0.02f), ("EarL.p", 0.5f), ("EarR.p", 0.5f)).At(0.50f, ("Neck.p", -0.42f), ("Head.p", 0.20f), ("Head.r", 0.22f), ("Jaw.p", -0.04f))
            .At(0.85f, ("Neck.p", 0.12f), ("Head.p", -0.12f), ("Head.r", 0), ("Y", -0.14f), ("Jaw.p", 0.16f), ("EarL.p", -0.2f), ("EarR.p", -0.2f)).Home(1.4f))),
        // The others answer.
        ("Howl", () => Once("Howl", 3.6f, 0.95f, new Score(this)
            .At(0.50f, ("Y", -0.10f), ("Z", -0.06f), ("Neck.p", 0.22f), ("Head.p", 0.18f), ("Jaw.p", -0.04f))
            .At(0.95f, ("Y", 0), ("Z", -0.06f), ("Pitch", -0.12f), ("Chest.p", -0.12f), ("Neck.p", -0.52f), ("Head.p", -0.42f), ("Jaw.p", 0.40f), ("EarL.p", -0.3f), ("EarR.p", -0.3f))
            .At(2.70f, ("Y", 0), ("Z", -0.06f), ("Pitch", -0.13f), ("Chest.p", -0.13f), ("Neck.p", -0.58f), ("Head.p", -0.48f), ("Jaw.p", 0.30f)).Home(3.6f),
            (t, s) => { float on = Within(t, 0.95f, 2.8f, 0.3f); s["Head.r"] += 0.05f * MathF.Sin(t * 5) * on; s["Jaw.p"] += 0.02f * MathF.Sin(t * 42) * on; s["Neck.y"] += 0.10f * MathF.Sin(t * 2.6f) * on; s["Chest.p"] += 0.008f * MathF.Sin(t * 42) * on; })),
        // Until it is sure that one has seen its teeth.
        ("Threaten", () => Stay("Threaten", 2.4f, (t, s) =>
        {
            float shake = MathF.Sin(t * MathF.Tau * 22), slow = MathF.Sin(t * MathF.Tau);
            s["Y"] -= 0.16f; s["Z"] -= 0.06f; s["Pitch"] += 0.04f; s["Spine.p"] += 0.10f; s["Chest.p"] += 0.05f; s["Neck.p"] += 0.12f + 0.03f * slow; s["Head.p"] -= 0.20f; s["Neck.y"] += 0.16f * slow; s["Head.r"] += 0.06f * MathF.Sin(t * MathF.Tau + 0.8f); s["X"] += 0.03f * MathF.Sin(t * MathF.Tau + 0.5f);
            s["Jaw.p"] += 0.30f + 0.012f * shake + 0.06f * MathF.Sin(t * MathF.Tau * 2); s["Chest.p"] += 0.004f * shake; Trails(s, t, 0.05f, -0.12f); s["EarL.p"] -= 0.25f; s["EarR.p"] -= 0.25f;
        })),
        // In, teeth, a shake, and out again.
        ("Attack", () => Once("Attack", 1.35f, 0.42f, new Score(this)
            .At(0.24f, ("Z", -0.24f), ("Y", -0.16f), ("Spine.p", 0.14f), ("Neck.p", -0.16f), ("Head.p", 0.08f), ("Jaw.p", 0.25f)).Step("armR", 0.20f, 0.40f, 0, 0.36f, 0.18f)
            .At(0.36f, ("Jaw.p", 0.72f)).At(0.42f, ("Z", 0.40f), ("Y", -0.13f), ("Spine.p", -0.06f), ("Neck.p", 0.10f), ("Head.p", -0.26f), ("Jaw.p", 0.68f)).At(0.49f, ("Jaw.p", -0.10f), ("Head.p", -0.08f))
            .At(0.86f, ("Z", 0.20f), ("Y", -0.14f), ("Neck.p", 0.06f), ("Jaw.p", -0.06f)).Step("armR", 0.90f, 1.12f, 0, 0, 0.13f).Home(1.35f),
            (t, s) => { float on = Within(t, 0.49f, 0.92f, 0.08f); s["Neck.y"] += MathF.Sin((t - 0.49f) * 27) * 0.26f * on; s["Head.r"] += MathF.Sin((t - 0.52f) * 27) * 0.32f * on; s["Chest.r"] += MathF.Sin((t - 0.56f) * 27) * 0.05f * on; })),
        // Two snaps, one to each side. Not meant to hold, only to keep one turning.
        ("Attack2", () => Once("Attack2", 1.15f, 0.30f, new Score(this)
            .At(0.18f, ("Z", -0.08f), ("Y", -0.10f), ("Neck.y", -0.20f), ("Jaw.p", 0.55f)).At(0.30f, ("Z", 0.16f), ("Neck.y", 0.36f), ("Chest.y", 0.10f), ("Neck.p", 0.02f), ("Head.p", -0.16f), ("Head.r", 0.25f), ("Jaw.p", 0.60f)).At(0.37f, ("Jaw.p", -0.10f))
            .At(0.54f, ("Z", 0.02f), ("Neck.y", 0.10f), ("Jaw.p", 0.50f), ("Head.r", 0)).At(0.66f, ("Z", 0.18f), ("Neck.y", -0.36f), ("Chest.y", -0.10f), ("Head.p", -0.16f), ("Head.r", -0.25f), ("Jaw.p", 0.60f)).At(0.73f, ("Jaw.p", -0.10f)).At(0.88f, ("Z", 0.06f), ("Neck.y", -0.10f), ("Jaw.p", 0.08f)).Home(1.15f))),
        // Hooks, from above and inward.
        ("Attack3", () => Once("Attack3", 1.25f, 0.46f, new Score(this)
            .At(0.28f, ("Chest.y", -0.18f), ("Z", -0.12f), ("Pitch", -0.08f), ("X", 0.08f), ("Neck.y", 0.14f), ("Jaw.p", 0.30f), ("armR.X", -0.14f), ("armR.Y", 0.74f), ("armR.Z", 0.16f), ("armR.p", -0.7f))
            .At(0.46f, ("Chest.y", 0.10f), ("Z", 0.16f), ("Pitch", 0.02f), ("Neck.y", 0), ("Jaw.p", 0.45f), ("armR.X", 0.08f), ("armR.Y", 0.46f), ("armR.Z", 0.66f), ("armR.p", -0.8f))
            .At(0.60f, ("Chest.y", 0.16f), ("armR.X", 0.28f), ("armR.Y", 0.10f), ("armR.Z", 0.46f), ("armR.p", 0.1f), ("Y", -0.10f)).At(0.84f, ("armR.X", 0.14f), ("armR.Y", 0.14f), ("armR.Z", 0.22f), ("armR.p", 0), ("Chest.y", 0.05f), ("Jaw.p", 0.10f)).At(1.05f, ("armR.X", 0), ("armR.Y", 0), ("armR.Z", 0)).Home(1.25f))),
        // The game carries it over the distance.
        ("Pounce", () => Once("Pounce", 1.55f, 0.74f, new Score(this)
            .At(0.34f, [("Y", -0.32f), ("Z", -0.24f), ("Spine.p", 0.18f), ("Neck.p", 0.02f), ("Head.p", -0.10f), ("Jaw.p", 0.10f), .. Four4(0, 0)]).At(0.47f, [("Y", 0.06f), ("Z", 0.24f), ("Pitch", -0.26f), ("Spine.p", -0.14f), ("Jaw.p", 0.35f), .. Four4(0, 0), .. Placed])
            .At(0.62f, [("Y", 0.40f), ("Z", 0.22f), ("Pitch", -0.08f), ("Spine.p", -0.10f), ("Neck.p", 0.02f), ("Head.p", -0.22f), ("Jaw.p", 0.72f), ("arm*.Free", 1), ("leg*.Free", 1), ("leg*.Y", 0.10f), ("arm*.Z", 0.50f), ("arm*.Y", 0.24f), ("arm*.p", -0.7f), ("leg*.Z", -0.40f), ("leg*.p", 0.7f)])
            .At(0.76f, [("Y", 0), ("Z", 0.12f), ("Pitch", 0.08f), ("Spine.p", 0.10f), ("Jaw.p", 0.15f), ("arm*.Free", 0), ("arm*.Y", 0), ("arm*.Z", 0.28f), ("arm*.p", 0), ("leg*.Free", 0.5f), ("leg*.Y", 0.12f), ("leg*.Z", -0.10f), ("leg*.p", 0.3f)])
            .At(0.90f, [("Y", -0.28f), ("Z", 0.12f), ("Spine.p", 0.06f), ("Neck.p", 0), ("leg*.Free", 0), ("leg*.Y", 0), ("leg*.Z", 0), ("leg*.p", 0)]).At(1.08f, ("arm*.Z", 0.28f), ("arm*.Y", 0), ("Y", -0.14f)).At(1.19f, ("armL.Z", 0.12f), ("armL.Y", 0.12f), ("armR.Z", 0.28f), ("armR.Y", 0)).At(1.30f, ("armL.Z", 0), ("armL.Y", 0), ("armR.Z", 0.12f), ("armR.Y", 0.12f)).At(1.42f, ("armR.Z", 0), ("armR.Y", 0)).Home(1.55f))),
        // Has something between its teeth and takes it along, backward, in jerks.
        ("Drag", () => Go("Drag", Slouch(1.10f, 0.68f, 0.34f, 0.12f) with { Heading = 180, Lands = [0, 0.5f, 0.25f, 0.75f], Body = (t, s) =>
        {
            float jerk = MathF.Max(0, Wave(2 * t - 0.15f));
            s["Y"] -= 0.12f; s["Z"] -= 0.05f + 0.05f * jerk; s["Pitch"] += 0.05f; s["Spine.p"] += 0.08f; s["Chest.p"] += 0.12f; s["Neck.p"] += 0.12f - 0.10f * jerk; s["Head.p"] += 0.12f - 0.16f * jerk; s["Neck.y"] += 0.12f * Wave(t); s["Head.r"] += 0.14f * Wave(t - 0.1f); s["Jaw.p"] -= 0.04f; s["EarL.p"] -= 0.3f; s["EarR.p"] -= 0.3f; Trails(s, t, 0.04f, -0.10f);
        } })),
        ("Eat", () => Stay("Eat", 2.0f, (t, s) =>
        {
            // Tears, looks up for a moment whether another one comes, and tears.
            float pull = 0.5f - 0.5f * Wave(t * 3), up = Within(t, 0.70f, 0.95f, 0.08f);
            s["Y"] -= 0.14f; s["Pitch"] += 0.08f; s["Chest.p"] += 0.16f; s["Neck.p"] += (0.18f - 0.14f * pull) * (1 - up) * _stride; s["Head.p"] += (0.20f - 0.26f * pull) * (1 - up) - 0.10f * up; s["Head.r"] += 0.26f * Wave(t * 3 + 0.1f) * (1 - up); s["Neck.y"] += 0.12f * Wave(t) + 0.22f * up; s["Jaw.p"] += 0.05f + 0.20f * MathF.Max(0, Wave(t * 6 + 0.3f)) * (1 - 0.6f * up);
            s["EarL.p"] += 0.3f * up; s["EarR.p"] += 0.3f * up; Trails(s, t, 0.03f, 0.02f);
        })),
        ("Hit", () => Once("Hit", 0.75f, null, new Score(this).At(0.08f, ("Z", -0.14f), ("Neck.p", 0.24f), ("Head.p", 0.20f), ("Jaw.p", 0.35f), ("Spine.p", 0.10f), ("Y", -0.03f)).At(0.20f, ("Z", -0.17f), ("Neck.p", -0.16f), ("Head.p", -0.08f), ("Jaw.p", 0.05f), ("Y", -0.12f)).Home(0.75f))),
        ("HitBack", () => Once("HitBack", 0.75f, null, new Score(this).At(0.08f, ("Z", 0.13f), ("Pitch", 0.05f), ("Y", -0.06f), ("Neck.p", -0.30f), ("Jaw.p", 0.40f)).At(0.20f, ("Z", 0.15f), ("Neck.p", -0.05f), ("Head.p", 0.06f), ("Jaw.p", 0.25f), ("Y", -0.13f)).Home(0.75f))),
        ("HitLeft", () => SideS("HitLeft", 1)), ("HitRight", () => SideS("HitRight", -1)),
        ("Stagger", () => Once("Stagger", 1.8f, null, new Score(this)
            .At(0.14f, ("Z", -0.17f), ("Pitch", -0.05f), ("Neck.p", -0.25f), ("Jaw.p", 0.45f), ("Chest.y", -0.12f)).Step("armR", 0.12f, 0.36f, -0.10f, -0.26f, 0.16f).Step("legL", 0.22f, 0.44f, 0.10f, -0.18f, 0.12f)
            .At(0.46f, ("Z", -0.19f), ("X", -0.10f), ("Y", -0.24f), ("Neck.p", 0.16f), ("Neck.y", 0.28f), ("Chest.r", 0.12f), ("Chest.y", 0.14f), ("Jaw.p", 0.10f))
            .At(0.86f, ("X", 0.10f), ("Y", -0.22f), ("Chest.r", -0.12f), ("Chest.y", -0.12f), ("Neck.y", -0.30f), ("Head.r", 0.18f), ("Jaw.p", 0.20f)).Step("legL", 0.98f, 1.20f, 0, 0, 0.11f).Step("armR", 1.16f, 1.44f, 0, 0, 0.13f)
            .At(1.26f, ("X", 0), ("Y", -0.09f), ("Chest.r", 0), ("Chest.y", 0), ("Neck.y", 0.08f), ("Z", -0.05f)).Home(1.8f))),
        ("Jump", () => Once("Jump", 0.62f, 0.36f, new Score(this).At(0.24f, [("Y", -0.32f), ("Spine.p", 0.12f), ("Neck.p", 0.02f), .. Four4(0, 0)]).At(0.38f, [("Y", 0.08f), ("Pitch", -0.12f), ("Spine.p", -0.08f), .. Four4(0, 0), .. Placed]).At(0.62f, [.. AirM, ("Y", 0.06f), ("Pitch", 0), ("Spine.p", 0), ("Neck.p", 0)]))),
        ("Fall", () => Make("Fall", true, 0.8f, default, null, t =>
        {
            var s = _ready.Copy();
            foreach (var (n, v) in AirM) s.Add(n, v);
            s["Y"] += 0.06f; s["Pitch"] += 0.03f * Wave(t); s["Jaw.p"] += 0.18f; Trails(s, t, 0.08f, -0.08f);
            for (int i = 0; i < 4; i++) { s[_rig.Legs[i] + ".Z"] += 0.09f * Wave(t + i * 0.25f); s[_rig.Legs[i] + ".Y"] += 0.05f * Wave(t + i * 0.25f + 0.25f); }
            return s;
        }, (_, _) => [], false, new(0, -5, 0))),
        ("Land", () => Once("Land", 0.95f, 0.08f, new Score(this).At(0, [.. AirM, ("Y", 0.06f), ("Jaw.p", 0.18f)]).At(0.09f, [.. Four4(0, 0), .. Placed, ("Y", 0)]).At(0.24f, ("Y", -0.34f), ("Spine.p", 0.10f), ("Neck.p", -0.05f), ("Head.p", 0.04f), ("Jaw.p", 0.25f)).At(0.48f, ("Y", -0.12f), ("Spine.p", 0), ("Neck.p", 0)).Home(0.95f))),
        ("LieDown", () => Once("LieDown", 2.3f, null, new Score(this).At(0.6f, ("Y", -0.30f), ("Spine.p", 0.10f), ("Neck.p", 0.05f), ("arm*.Free", 0.02f), ("leg*.Free", 0.02f), ("arm*.Z", 0), ("arm*.X", 0), ("leg*.Z", 0), ("leg*.X", 0)).At(1.5f, [.. LaidS.Where(l => l.Item1 is not ("Y" or "Neck.p" or "Neck.y")), ("Y", -0.76f), ("Neck.p", -0.50f)]).At(2.3f, LaidS))),
        ("Sleep", () => Stay("Sleep", 4.4f, (t, s) => { foreach (var (n, v) in LaidS) s.Add(n, v); float air = 0.5f - 0.5f * Wave(t); s["Y"] += 0.012f * air; s["Chest.p"] -= 0.02f * air; s["Neck.p"] += 0.02f * air; s["EarL.y"] += 0.5f * Within(t, 0.55f, 0.66f, 0.03f); }, true)),
        ("WakeUp", () => Once("WakeUp", 1.8f, null, new Score(this).At(0, LaidS).At(0.25f, ("Neck.p", -0.35f), ("Neck.y", 0), ("Head.r", 0), ("Head.p", 0.10f), ("EarL.p", 0.4f), ("EarR.p", 0.4f)).At(0.80f, ("Y", -0.60f), ("Jaw.p", 0.05f)).At(0.90f, [.. LaidS.Where(l => l.Item1.Contains("arm") || l.Item1.Contains("leg"))]).Step("armL", 0.92f, 1.10f, 0, 0, 0.09f, 0.10f, 0.16f).Step("legR", 1.00f, 1.18f, 0, 0, 0.09f, 0.10f, 0.14f).Step("armR", 1.14f, 1.32f, 0, 0, 0.09f, 0.10f, 0.16f).Step("legL", 1.22f, 1.40f, 0, 0, 0.09f, 0.10f, 0.14f).At(1.46f, ("Y", -0.06f), ("arm*.Free", 0), ("leg*.Free", 0)).Home(1.8f))),
        // The legs fold one pair after the other.
        ("Death", () => Once("Death", 2.8f, null, new Score(this)
            .At(0.20f, ("Pitch", -0.06f), ("Neck.p", -0.35f), ("Head.p", -0.15f), ("Jaw.p", 0.65f), ("Limp", 0)).At(0.52f, [("Y", -0.20f), ("Pitch", 0.08f), ("Neck.p", 0), ("Jaw.p", 0.30f), ("arm*.Free", 0.02f), ("leg*.Free", 0.02f), ("arm*.X", 0), ("arm*.Z", 0), ("leg*.X", 0), ("leg*.Z", 0), ("leg*.p", 0), ("arm*.p", 0)])
            .At(0.84f, ("Y", -0.32f), ("Pitch", 0.30f), ("Neck.p", -0.25f), ("arm*.X", 0.14f), ("arm*.Z", 0.20f), ("Jaw.p", 0.15f)).At(1.15f, ("Y", -0.34f), ("Pitch", 0.22f), ("Neck.p", -0.35f), ("Neck.y", 0.20f), ("Jaw.p", 0.35f), ("Limp", 0.2f))
            .At(1.58f, ("Y", -0.84f), ("Pitch", 0.04f), ("Roll", 0.10f), ("Neck.p", -0.40f), ("Neck.y", 0.25f), ("Head.r", 0.2f), ("arm*.X", 0.24f), ("arm*.Z", 0.20f), ("leg*.X", 0.20f), ("leg*.Z", 0.12f), ("Jaw.p", 0.20f), ("Limp", 0.7f)).At(1.76f, ("Y", -0.82f), ("Jaw.p", 0.30f)).At(2.0f, ("Y", -0.87f), ("Neck.p", -0.40f), ("Head.p", 0.06f), ("Limp", 1), ("Pitch", -0.02f), ("Roll", 0.16f), ("Chest.p", 0.04f)).At(2.7f, ("Jaw.p", 0.16f), ("Neck.p", -0.38f)))),
        // Thrown on its side.
        ("Death2", () => Once("Death2", 2.6f, null, new Score(this)
            .At(0.16f, [("Chest.y", -0.16f), ("Neck.y", 0.3f), ("Jaw.p", 0.6f), ("Roll", 0.06f), ("Limp", 0), .. Four4(0, 0), .. Placed]).At(0.56f, [("Roll", -0.45f), ("X", 0.24f), ("Y", -0.08f), ("armR.Free", 0.6f), ("legR.Free", 0.6f), ("armR.Y", 0.10f), ("legR.Y", 0.06f)])
            .At(0.94f, [("Roll", -1.42f), ("X", 0.62f), ("Y", -0.91f), ("Chest.y", 0), ("Neck.y", 0), ("Neck.r", 0.15f), .. Four4(1, 0.05f), ("Limp", 0.7f)]).At(1.07f, ("Roll", -1.30f), ("Neck.r", -0.20f)).At(1.22f, ("Roll", -1.42f), ("Limp", 1), ("Jaw.p", 0.25f), ("Neck.r", -0.10f))
            .At(1.5f, ("arm*.Z", 0.10f), ("leg*.Z", 0), ("armR.Y", 0.10f), ("legR.Y", 0.08f)).At(2.3f, ("arm*.Z", 0.05f), ("arm*.p", 0.5f), ("leg*.p", 0.4f), ("leg*.Z", 0.10f), ("Jaw.p", 0.14f), ("Neck.p", 0.12f)))),
    ];

    /// <summary>On its belly like a dog, head on its paws.</summary>
    private static readonly (string, float)[] LaidS = [("Y", -0.87f), ("Z", 0), ("Pitch", 0), ("Spine.p", 0), ("Chest.p", 0.04f), ("Neck.p", -0.48f), ("Neck.y", 0.20f), ("Head.p", 0.28f), ("Head.r", 0.12f), ("Jaw.p", -0.06f), ("arm*.Free", 0.02f), ("arm*.X", 0.10f), ("arm*.Z", 0.16f), ("arm*.p", 0), ("leg*.Free", 0.02f), ("leg*.X", 0.10f), ("leg*.Z", 0.14f), ("leg*.p", 0)];

    /// <summary>The tail: a wave that runs down it, and how far all of it is lifted (below zero) or hangs.</summary>
    private static void Trails(Stance s, float t, float wave, float hangs)
    {
        for (int i = 1; i <= AlienMaker.ShadeTail; i++) { s[$"Tail{i}.p"] += hangs + wave * MathF.Sin(t * MathF.Tau - i * 0.6f); s[$"Tail{i}.y"] += wave * 0.9f * MathF.Sin(t * MathF.Tau - i * 0.7f + 1); }
    }

    /// <summary>Short breath between open teeth.</summary>
    private static void Pant(float t, Stance s)
    {
        float air = MathF.Sin(t * MathF.Tau * 2), slow = MathF.Sin(t * MathF.Tau);
        s["Y"] += 0.008f * air - 0.03f; s["Chest.p"] -= 0.016f * air; s["Spine.p"] += 0.012f * air; s["Neck.p"] += 0.018f * air; s["Head.p"] += 0.015f * MathF.Sin(t * MathF.Tau * 2 - 0.7f); s["Jaw.p"] += 0.10f + 0.045f * MathF.Sin(t * MathF.Tau * 2 - 0.5f); s["X"] += 0.018f * slow; s["Neck.y"] += 0.05f * MathF.Sin(t * MathF.Tau + 0.6f); s["Chest.r"] += 0.015f * slow;
        Trails(s, t, 0.045f, 0.01f);
    }

    /// <summary>The chest sinks between the shoulders with every step, a bend runs along the back, and the head keeps out of it.</summary>
    private static void Slink(float t, Stance s, float big)
    {
        float left = Wave(t - 0.33f), ahead = Wave(t - 0.05f);
        s["X"] += 0.035f * left * big; s["Chest.r"] += 0.085f * left * big; s["Roll"] -= 0.05f * Wave(t - 0.10f) * big; s["Yaw"] -= 0.06f * ahead * big; s["Spine.y"] += 0.05f * Wave(t - 0.15f) * big; s["Chest.y"] += 0.10f * ahead * big; s["Neck.y"] -= 0.10f * ahead * big; s["Neck.r"] -= 0.085f * left * big;
        s["Y"] += 0.018f * Wave(2 * t - 0.66f) * big; s["Chest.p"] += 0.025f * Wave(2 * t - 0.5f) * big; s["Neck.p"] += (0.03f - 0.03f * Wave(2 * t - 0.5f)) * big; s["Head.p"] += 0.02f * Wave(2 * t - 0.25f) * big; s["Jaw.p"] += 0.08f + 0.03f * Wave(2 * t - 0.2f);
    }

    private static Gait Slouch(float cycle, float stand, float step, float lift) => new(cycle, stand, step, lift, [0, 0.5f, 0.75f, 0.25f], (t, s) => { Slink(t, s, 1); s["Y"] -= 0.05f; Trails(s, t, 0.05f, 0.01f); }) { Tip = 0.5f };

    private static Gait Circling(float side) => Slouch(1.15f, 0.66f, 0.62f, 0.15f) with { Body = (t, s) => { Slink(t, s, 0.8f); s["Y"] -= 0.14f; s["Spine.y"] += 0.06f * side; s["Chest.y"] += 0.12f * side; s["Neck.y"] += 0.52f * side; s["Head.y"] += 0.38f * side; s["Head.r"] += 0.08f * side; s["Head.p"] -= 0.05f; s["Jaw.p"] += 0.05f; Trails(s, t, 0.05f, 0); } };

    /// <summary>A gallop that the back does: folded when the hind legs reach past the front ones, stretched in flight.</summary>
    private static Gait Course(float cycle, float stand, float step, float lift, float big) => new(cycle, stand, step, lift, [0.50f, 0.60f, 0, 0.09f], (t, s) =>
    {
        float fold = Wave(t - 0.02f) * big, front = Wave(t - 0.55f - stand / 2) * big;
        s["Pitch"] += -0.15f * fold + 0.05f * front; s["Spine.p"] += 0.23f * fold; s["Chest.p"] += 0.15f * fold - 0.03f * front; s["Neck.p"] -= 0.13f * fold + 0.03f * front - 0.02f; s["Head.p"] -= 0.06f * fold + 0.02f; s["Chest.r"] += 0.04f * Wave(t - 0.7f);
        s["Y"] += -0.06f + 0.060f * Wave(2 * t - 0.80f) * big; s["Z"] += 0.05f * Wave(t - 0.2f) * big; s["Jaw.p"] += 0.18f - 0.10f * front; s["EarL.p"] -= 0.3f; s["EarR.p"] -= 0.3f; Trails(s, t, 0.07f * big, -0.05f); s["Tail1.p"] += 0.12f * fold;
    }) { Tip = 0.75f };

    private Clip SideS(string name, float side) => Once(name, 0.75f, null, new Score(this)
        .At(0.08f, ("X", -0.12f * side), ("Chest.r", 0.10f * side), ("Spine.y", -0.08f * side), ("Neck.y", 0.32f * side), ("Head.r", 0.18f * side), ("Jaw.p", 0.38f), ("Y", -0.03f)).At(0.20f, ("X", -0.14f * side), ("Chest.r", -0.03f * side), ("Spine.y", 0), ("Neck.y", -0.18f * side), ("Head.r", 0), ("Jaw.p", 0.08f), ("Y", -0.12f)).Home(0.75f));
}

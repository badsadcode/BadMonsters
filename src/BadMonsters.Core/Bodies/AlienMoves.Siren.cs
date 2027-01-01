using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// Moves as if the cave were under water: slowly, and everything that grows on it comes after. It would rather be looked at than
/// chase somebody. Hands are carried with the body in all of this, so their pulls are counted from where they hang.
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>What the steps below are made for: length of a leg.</summary>
    private const float SirenLeg = 1.10f;

    /// <summary>Lets a low body stay above the ground on other legs.</summary>
    private void FitSiren(Stance s) { if (s["Y"] < 0) s["Y"] *= _stride; }

    private (string, Func<Clip>)[] SirenMoves() =>
    [
        ("Idle", () => Stay("Idle", 5.0f, Drift)),
        // Listens to one side, and for much longer to the other.
        ("Idle2", () => Stay("Idle2", 7.0f, (t, s) =>
        {
            Drift(t, s);
            float one = Within(t, 0.08f, 0.36f, 0.09f), two = Within(t, 0.42f, 0.92f, 0.10f);
            s["Head.r"] += 0.30f * one - 0.42f * two; s["Neck.r"] += 0.14f * one - 0.18f * two; s["Neck.y"] += 0.20f * one - 0.24f * two; s["Head.y"] += 0.14f * one - 0.20f * two; s["Chest.r"] += 0.05f * one - 0.08f * two; s["Jaw.p"] -= 0.12f * (one + two);
        })),
        // Lifts a hand in front of its face and looks at the fingers, one after the other.
        ("Idle3", () => Once("Idle3", 5.2f, null, new Score(this)
            .At(1.3f, ("armL.X", -0.28f), ("armL.Y", 0.66f), ("armL.Z", 0.44f), ("armL.p", -2.5f), ("Head.p", 0.14f), ("Head.r", 0.16f), ("Neck.y", 0.12f), ("Chest.y", -0.10f)).At(3.6f, ("armL.X", -0.25f), ("armL.Y", 0.70f), ("armL.Z", 0.42f), ("armL.p", -2.6f), ("Head.p", 0.10f), ("Head.r", -0.14f), ("Neck.y", 0.14f), ("Chest.y", -0.12f)).Home(5.0f),
            (t, s) => s["ClawsL.Open"] += MathF.Sin(t * 3.1f) * 0.26f * Within(t, 1.0f, 3.9f, 0.5f))),
        // Calls. Somebody will come.
        ("Sing", () => Stay("Sing", 4.8f, (t, s) =>
        {
            Drift(t, s);
            float breath = 0.5f + 0.5f * Wave(t - 0.3f), trill = MathF.Sin(t * MathF.Tau * 24) * Within(t, 0.30f, 0.80f, 0.12f);
            s["Pitch"] -= 0.04f; s["Spine.p"] -= 0.05f * breath; s["Chest.p"] -= 0.11f * breath; s["Neck.p"] -= 0.12f + 0.05f * breath; s["Head.p"] -= 0.14f + 0.04f * breath; s["Head.r"] += 0.12f * Wave(t); s["Jaw.p"] += 0.05f + 0.16f * breath + 0.025f * trill;
            s.Add("arm*.X", 0.16f + 0.08f * breath); s.Add("arm*.Y", 0.34f + 0.16f * breath); s.Add("arm*.Z", 0.20f); s.Add("arm*.p", -0.75f); s.Add("arm*.r", 0.35f); s.Add("Claws*.Open", 0.10f + 0.12f * breath);
        })),
        // Holds out a hand, and the fingers ask for one to come nearer.
        ("Lure", () => Stay("Lure", 3.6f, (t, s) =>
        {
            Drift(t, s);
            float pull = Within(t, 0.12f, 0.52f, 0.17f), again = Within(t, 0.56f, 0.92f, 0.15f), come = pull + again;
            s["Chest.y"] += 0.16f - 0.06f * come; s["Chest.p"] += 0.07f; s["Head.r"] -= 0.16f; s["Neck.y"] -= 0.10f; s["Neck.p"] += 0.05f; s["Jaw.p"] -= 0.05f - 0.06f * come;
            s["armR.X"] += 0.20f; s["armR.Y"] += 0.52f + 0.05f * come; s["armR.Z"] += 0.58f - 0.13f * come; s["armR.p"] -= 1.75f + 0.45f * come; s["ClawsR.Open"] += 0.14f - 0.52f * come;
            s["armL.X"] -= 0.12f; s["armL.Y"] += 0.20f; s["armL.Z"] += 0.16f; s["armL.p"] -= 0.35f;
        })),
        ("Walk", () => Go("Walk", Stroll(1.35f, 0.63f, 0.66f, 0.10f))),
        ("Run", () => Go("Run", new(0.66f, 0.42f, 0.98f, 0.17f, [No, No, 0, 0.5f], (t, s) =>
        {
            Carry(t, s, 1.1f);
            s["Y"] += -0.05f + 0.030f * Wave(2 * t - 0.72f); s["Pitch"] += 0.25f; s["Chest.p"] += 0.08f; s["Neck.p"] -= 0.10f; s["Head.p"] -= 0.12f; s["Jaw.p"] += 0.08f;
            // Its arms trail behind it like sleeves.
            s.Add("arm*.X", 0.08f); s.Add("arm*.Y", 0.20f); s.Add("arm*.Z", -0.36f); s.Add("arm*.p", 0.75f); s["armL.Z"] -= 0.07f * Wave(t); s["armR.Z"] += 0.07f * Wave(t);
        }) { Tip = 0.75f })),
        // No more singing: hands first.
        ("Sprint", () => Go("Sprint", new(0.52f, 0.32f, 1.00f, 0.22f, [No, No, 0, 0.5f], (t, s) =>
        {
            Carry(t, s, 1.3f);
            s["Y"] += -0.06f + 0.045f * Wave(2 * t - 0.80f); s["Pitch"] += 0.46f; s["Chest.p"] += 0.12f; s["Neck.p"] -= 0.24f; s["Head.p"] -= 0.22f; s["Jaw.p"] += 0.26f + 0.05f * Wave(2 * t);
            s.Add("arm*.X", -0.06f); s.Add("arm*.Y", 0.50f); s.Add("arm*.Z", 0.46f); s.Add("arm*.p", -1.35f); s.Add("Claws*.Open", 0.28f); s["armL.Z"] -= 0.14f * Wave(t); s["armR.Z"] += 0.14f * Wave(t); s["armL.Y"] += 0.07f * Wave(t - 0.2f); s["armR.Y"] -= 0.07f * Wave(t - 0.2f);
        }) { Tip = 0.9f })),
        ("Sneak", () => Go("Sneak", Stroll(2.1f, 0.70f, 0.56f, 0.12f) with { Body = (t, s) =>
        {
            Carry(t, s, 0.8f);
            s["Y"] -= 0.17f; s["Pitch"] += 0.22f; s["Spine.p"] += 0.10f; s["Chest.p"] += 0.10f; s["Neck.p"] -= 0.14f; s["Head.p"] -= 0.16f; s["Jaw.p"] -= 0.15f;
            s.Add("arm*.X", -0.06f); s.Add("arm*.Y", 0.30f); s.Add("arm*.Z", 0.30f); s.Add("arm*.p", -0.9f); s["ClawsL.Open"] += 0.14f * Wave(t); s["ClawsR.Open"] += 0.14f * Wave(t + 0.5f);
        } })),
        ("WalkBack", () => Go("WalkBack", Stroll(1.40f, 0.64f, 0.48f, 0.09f) with { Heading = 180 })),
        ("WalkLeft", () => Go("WalkLeft", Stroll(1.25f, 0.62f, 0.34f, 0.09f) with { Heading = 90 })),
        ("WalkRight", () => Go("WalkRight", Stroll(1.25f, 0.62f, 0.34f, 0.09f) with { Heading = -90, Lands = [No, No, 0.5f, 0] })),
        ("TurnLeft", () => Turning("TurnLeft", 1, 1.05f, 0.60f, 0.52f, 0.09f, [No, No, 0.5f, 0], (t, s) => { Carry(t, s, 0.4f); s["Y"] -= 0.02f; s["Chest.y"] += 0.12f; s["Neck.y"] += 0.18f; s["Head.y"] += 0.12f; })),
        ("TurnRight", () => Turning("TurnRight", -1, 1.05f, 0.60f, 0.52f, 0.09f, [No, No, 0, 0.5f], (t, s) => { Carry(t + 0.5f, s, 0.4f); s["Y"] -= 0.02f; s["Chest.y"] -= 0.12f; s["Neck.y"] -= 0.18f; s["Head.y"] -= 0.12f; })),
        // The head comes round first. The rest has time.
        ("Notice", () => Once("Notice", 1.9f, null, new Score(this)
            .At(0.10f, ("Neck.y", 0.05f), ("Head.p", 0.05f)).At(0.24f, ("Neck.y", 0.38f), ("Head.y", 0.28f), ("Head.r", 0.30f), ("Jaw.p", -0.16f)).At(1.05f, ("Neck.y", 0.36f), ("Head.y", 0.26f), ("Head.r", 0.34f), ("Chest.y", 0.22f), ("armL.Z", 0.10f), ("armR.Y", 0.10f)).Home(1.85f))),
        ("Roar", () => Once("Roar", 2.8f, 0.72f, new Score(this)
            .At(0.42f, ("Y", -0.10f), ("Spine.p", 0.16f), ("Chest.p", 0.20f), ("Neck.p", 0.20f), ("Head.p", 0.16f), ("Jaw.p", -0.18f), ("arm*.X", -0.20f), ("arm*.Y", 0.34f), ("arm*.Z", 0.22f), ("arm*.p", -0.8f), ("arm*.r", 0))
            .At(0.72f, ("Y", 0), ("Pitch", 0.10f), ("Spine.p", -0.08f), ("Chest.p", -0.10f), ("Neck.p", 0.02f), ("Head.p", -0.20f), ("Jaw.p", 0.42f), ("arm*.X", 0.36f), ("arm*.Y", 0.40f), ("arm*.Z", -0.06f), ("arm*.p", -0.5f), ("arm*.r", 0.6f), ("Claws*.Open", 0.34f))
            .At(1.95f, ("Y", -0.03f), ("Pitch", 0.14f), ("Spine.p", -0.04f), ("Chest.p", -0.04f), ("Neck.p", 0.08f), ("Head.p", -0.18f), ("Jaw.p", 0.38f), ("arm*.X", 0.34f), ("arm*.Y", 0.34f), ("arm*.Z", 0), ("arm*.p", -0.4f), ("Claws*.Open", 0.28f)).Home(2.75f),
            (t, s) => { float on = Within(t, 0.68f, 2.05f, 0.14f); s["Head.r"] += MathF.Sin(t * 38) * 0.06f * on; s["Neck.y"] += MathF.Sin(t * 6) * 0.10f * on; s["Jaw.p"] += MathF.Sin(t * 47) * 0.05f * on; })),
        ("Threaten", () => Stay("Threaten", 2.6f, (t, s) =>
        {
            float shake = MathF.Sin(t * MathF.Tau * 26);
            Drift(t, s); s["Y"] -= 0.07f; s["Pitch"] += 0.12f; s["Chest.p"] += 0.05f; s["Neck.p"] += 0.03f; s["Head.p"] -= 0.14f; s["Head.r"] += 0.18f * Wave(t) + 0.010f * shake; s["Jaw.p"] += 0.24f + 0.014f * shake;
            s.Add("arm*.X", 0.18f); s.Add("arm*.Y", 0.30f); s.Add("arm*.Z", 0.22f); s.Add("arm*.p", -0.9f); s.Add("arm*.r", 0.3f); s.Add("Claws*.Open", 0.24f + 0.10f * Wave(2 * t));
        })),
        // Folds up, and then everything opens at once. The cloud goes out at the contact.
        ("Spores", () => Once("Spores", 2.6f, 1.02f, new Score(this)
            .At(0.75f, ("Y", -0.34f), ("Pitch", 0.34f), ("Spine.p", 0.28f), ("Chest.p", 0.24f), ("Neck.p", 0.24f), ("Head.p", 0.20f), ("Jaw.p", -0.20f), ("arm*.X", -0.34f), ("arm*.Y", 0.40f), ("arm*.Z", 0.26f), ("arm*.p", -0.9f), ("arm*.r", 0), ("Cap.p", 0), ("Claws*.Open", -0.20f), ("cape*.p", 0), ("skirtF.p", 0), ("skirtB.p", 0))
            .At(0.88f, ("Y", -0.36f), ("Chest.p", 0.26f)).At(1.06f, ("Y", 0.01f), ("Pitch", -0.08f), ("Spine.p", -0.14f), ("Chest.p", -0.20f), ("Neck.p", -0.14f), ("Head.p", -0.24f), ("Jaw.p", 0.34f), ("arm*.X", 0.44f), ("arm*.Y", 0.86f), ("arm*.Z", 0.02f), ("arm*.p", -1.5f), ("arm*.r", 0.8f), ("Cap.p", -0.20f), ("Claws*.Open", 0.36f), ("cape*.p", 0.55f), ("skirtF.p", -0.40f), ("skirtB.p", 0.40f))
            .At(1.55f, ("Y", -0.02f), ("Pitch", -0.05f), ("Chest.p", -0.14f), ("Head.p", -0.20f), ("arm*.X", 0.42f), ("arm*.Y", 0.74f), ("arm*.p", -1.3f), ("Cap.p", -0.08f), ("cape*.p", 0.20f), ("skirtF.p", -0.10f), ("skirtB.p", 0.10f)).Home(2.5f),
            (t, s) => { float on = Within(t, 1.02f, 1.75f, 0.12f); s["Cap.r"] += MathF.Sin(t * 30) * 0.05f * on; s["Chest.r"] += MathF.Sin(t * 30 + 1) * 0.02f * on; })),
        // Stands in its own cloud and shakes more out of itself.
        ("Spread", () => Stay("Spread", 2.0f, (t, s) =>
        {
            float shake = MathF.Sin(t * MathF.Tau * 10), sway = Wave(t);
            s["Chest.p"] -= 0.12f; s["Neck.p"] -= 0.10f; s["Head.p"] -= 0.14f; s["Jaw.p"] += 0.22f; s["Chest.r"] += 0.05f * sway + 0.016f * shake; s["X"] += 0.03f * sway; s["Roll"] -= 0.025f * sway; s["Cap.r"] += 0.05f * shake; s["Cap.p"] += 0.03f * MathF.Sin(t * MathF.Tau * 10 + 1);
            s.Add("arm*.X", 0.36f); s.Add("arm*.Y", 0.56f + 0.05f * sway); s.Add("arm*.Z", 0.04f); s.Add("arm*.p", -0.9f); s.Add("arm*.r", 0.6f); s.Add("Claws*.Open", 0.22f); s["armL.Y"] += 0.014f * shake; s["armR.Y"] -= 0.014f * shake;
        })),
        // Two slaps with open claws.
        ("Attack", () => Once("Attack", 1.35f, 0.40f, new Score(this)
            .At(0.24f, ("Chest.y", -0.34f), ("Spine.y", -0.12f), ("Z", -0.05f), ("Y", -0.03f), ("Neck.y", 0.28f), ("Jaw.p", 0.15f), ("armR.X", -0.28f), ("armR.Y", 0.78f), ("armR.Z", -0.20f), ("armR.p", -1.2f), ("ClawsR.Open", 0.32f), ("legR.Z", 0), ("legR.Y", 0))
            .At(0.40f, ("Chest.y", 0.14f), ("Spine.y", 0.06f), ("Z", 0.12f), ("Pitch", 0.12f), ("Y", -0.06f), ("Neck.y", -0.06f), ("Jaw.p", 0.34f), ("armR.X", 0.10f), ("armR.Y", 0.66f), ("armR.Z", 0.66f), ("armR.p", -1.4f)).At(0.52f, ("Chest.y", 0.34f), ("Spine.y", 0.12f), ("armR.X", 0.52f), ("armR.Y", 0.42f), ("armR.Z", 0.40f), ("armR.p", -0.9f), ("Neck.y", -0.20f), ("ClawsR.Open", 0.05f), ("armL.X", 0), ("armL.Y", 0), ("armL.Z", 0), ("armL.p", 0))
            .At(0.68f, ("Chest.y", 0.34f), ("armL.X", 0.26f), ("armL.Y", 0.80f), ("armL.Z", -0.14f), ("armL.p", -1.2f), ("ClawsL.Open", 0.32f), ("armR.X", 0.30f), ("armR.Y", 0.20f), ("armR.Z", 0.20f)).At(0.83f, ("Chest.y", -0.12f), ("Spine.y", -0.06f), ("Z", 0.14f), ("Pitch", 0.13f), ("armL.X", -0.10f), ("armL.Y", 0.64f), ("armL.Z", 0.66f), ("armL.p", -1.4f), ("Neck.y", 0.06f))
            .At(0.95f, ("Chest.y", -0.32f), ("armL.X", -0.50f), ("armL.Y", 0.40f), ("armL.Z", 0.40f), ("armL.p", -0.9f), ("ClawsL.Open", 0.05f), ("armR.X", 0), ("armR.Y", 0), ("armR.Z", 0), ("armR.p", 0)).Home(1.35f))),
        // Both arms from above, with all of its weight.
        ("Attack2", () => Once("Attack2", 1.6f, 0.66f, new Score(this)
            .At(0.44f, ("Y", 0.0f), ("Z", -0.05f), ("Pitch", -0.10f), ("Spine.p", -0.12f), ("Chest.p", -0.18f), ("Neck.p", 0.10f), ("Jaw.p", 0.22f), ("arm*.X", -0.10f), ("arm*.Y", 1.34f), ("arm*.Z", 0.10f), ("arm*.p", -2.8f), ("Claws*.Open", 0.34f)).At(0.53f, ("Chest.p", -0.20f), ("arm*.Y", 1.34f), ("arm*.Z", 0.18f), ("arm*.p", -2.7f))
            .At(0.66f, ("Y", -0.12f), ("Z", 0.10f), ("Pitch", 0.28f), ("Spine.p", 0.14f), ("Chest.p", 0.16f), ("Neck.p", -0.12f), ("Head.p", -0.10f), ("Jaw.p", 0.38f), ("arm*.X", -0.16f), ("arm*.Y", 0.56f), ("arm*.Z", 0.62f), ("arm*.p", -1.2f)).At(0.78f, ("Y", -0.18f), ("Pitch", 0.40f), ("arm*.Y", 0.10f), ("arm*.Z", 0.42f), ("arm*.p", -0.5f), ("Claws*.Open", 0)).At(1.02f, ("Y", -0.15f), ("Pitch", 0.34f), ("arm*.Y", 0.08f), ("arm*.Z", 0.30f)).Home(1.6f))),
        // Who has come near enough is taken in both arms. The face is the last thing one sees.
        ("Embrace", () => Once("Embrace", 3.0f, 0.62f, new Score(this)
            .At(0.36f, ("Chest.p", -0.08f), ("Jaw.p", -0.10f), ("arm*.X", 0.34f), ("arm*.Y", 0.60f), ("arm*.Z", 0.34f), ("arm*.p", -1.4f), ("arm*.r", 0.3f), ("Claws*.Open", 0.34f)).At(0.62f, ("Z", 0.14f), ("Y", -0.05f), ("Pitch", 0.14f), ("Chest.p", 0.10f), ("Neck.p", -0.04f), ("Jaw.p", 0.20f), ("arm*.X", -0.16f), ("arm*.Y", 0.56f), ("arm*.Z", 0.58f), ("arm*.p", -1.5f), ("arm*.r", 0), ("Claws*.Open", -0.10f))
            .At(0.98f, ("Z", 0.06f), ("Pitch", 0.08f), ("Chest.p", 0.16f), ("Neck.p", 0.16f), ("Head.p", 0.10f), ("Jaw.p", 0.44f), ("arm*.X", -0.32f), ("arm*.Y", 0.54f), ("arm*.Z", 0.38f), ("arm*.p", -1.5f), ("Claws*.Open", -0.30f)).At(2.25f, ("Z", 0.06f), ("Pitch", 0.10f), ("Chest.p", 0.18f), ("Neck.p", 0.20f), ("Head.p", 0.12f), ("Jaw.p", 0.40f), ("arm*.X", -0.32f), ("arm*.Y", 0.52f), ("arm*.Z", 0.37f), ("arm*.p", -1.5f), ("Claws*.Open", -0.30f)).At(2.5f, ("arm*.X", -0.05f), ("arm*.Y", 0.40f), ("arm*.Z", 0.44f), ("arm*.p", -1.1f), ("Claws*.Open", 0.15f)).Home(3.0f),
            (t, s) => { float on = Within(t, 1.0f, 2.3f, 0.25f); s["Head.r"] += MathF.Sin(t * 5) * 0.10f * on; s["Chest.r"] += MathF.Sin(t * 5 + 0.7f) * 0.05f * on; s["Jaw.p"] += MathF.Sin(t * 13) * 0.06f * on; })),
        ("Eat", () => Stay("Eat", 2.8f, (t, s) =>
        {
            float pull = 0.5f - 0.5f * Wave(t * 3);
            Put(s, Knelt); s["Pitch"] += 0.14f; s["Chest.p"] += 0.10f + 0.03f * pull; s["Neck.p"] += 0.20f - 0.10f * pull; s["Head.p"] += 0.14f - 0.16f * pull; s["Head.r"] += 0.16f * Wave(t * 3 + 0.1f); s["Jaw.p"] += -0.06f + 0.16f * MathF.Max(0, Wave(t * 6)); s["Chest.y"] += 0.06f * Wave(t);
            s.Add("arm*.X", -0.26f); s.Add("arm*.Y", 0.16f + 0.04f * pull); s.Add("arm*.Z", 0.40f); s.Add("arm*.p", -0.8f); s.Add("Claws*.Open", -0.12f);
        }, true)),
        // Sits down under its cap until only a large mushroom is left.
        ("Hide", () => Once("Hide", 2.6f, null, new Score(this).At(0.9f, ("Y", -0.34f), ("Pitch", 0.18f), ("Spine.p", 0.12f), ("Chest.p", 0.10f), ("arm*.X", -0.10f), ("arm*.Y", 0.10f), ("arm*.Z", 0.20f), ("Jaw.p", 0), ("cape*.p", 0)).At(2.2f, [.. Fungal, ("Cap.p", 0)]).At(2.6f, Fungal))),
        ("Hidden", () => Stay("Hidden", 6.0f, (t, s) => { Put(s, Fungal); float air = MathF.Sin(t * MathF.Tau); s["Y"] += 0.006f * air; s["Chest.p"] += 0.012f * air; s["Neck.y"] += 0.16f * Within(t, 0.62f, 0.86f, 0.05f); }, true)),
        // And up, with both hands.
        ("Unfold", () => Once("Unfold", 1.7f, 0.52f, new Score(this).At(0, Fungal).At(0.14f, ("Y", -0.95f), ("Cap.p", 0)).At(0.52f, ("cape*.p", 0), ("Y", -0.06f), ("Z", 0.10f), ("Pitch", 0.20f), ("Spine.p", -0.06f), ("Chest.p", -0.04f), ("Neck.p", -0.10f), ("Head.p", -0.16f), ("Jaw.p", 0.42f), ("arm*.X", 0.02f), ("arm*.Y", 0.72f), ("arm*.Z", 0.58f), ("arm*.p", -1.5f), ("Claws*.Open", 0.36f))
            .At(0.66f, ("arm*.X", -0.18f), ("arm*.Y", 0.50f), ("arm*.Z", 0.56f), ("Claws*.Open", -0.05f)).At(1.05f, ("Y", -0.05f), ("Pitch", 0.14f), ("Jaw.p", 0.25f)).Home(1.7f))),
        ("Hit", () => Once("Hit", 0.85f, null, new Score(this).At(0.09f, ("Z", -0.10f), ("Pitch", -0.10f), ("Chest.p", 0.16f), ("Neck.p", 0.22f), ("Head.p", 0.16f), ("Jaw.p", 0.25f), ("arm*.Z", 0.18f), ("arm*.Y", 0.10f)).At(0.26f, ("Z", -0.11f), ("Y", -0.04f), ("Pitch", 0), ("Chest.p", 0.04f), ("Neck.p", -0.10f), ("Head.p", -0.06f), ("arm*.Z", 0.02f)).Home(0.85f))),
        ("HitBack", () => Once("HitBack", 0.85f, null, new Score(this).At(0.09f, ("Z", 0.10f), ("Pitch", 0.10f), ("Chest.p", -0.18f), ("Neck.p", -0.22f), ("Head.p", -0.16f), ("Jaw.p", 0.35f), ("arm*.Z", -0.16f), ("arm*.X", 0.10f)).At(0.26f, ("Z", 0.11f), ("Y", -0.04f), ("Chest.p", 0.02f), ("Neck.p", 0.06f), ("arm*.Z", 0.05f)).Home(0.85f))),
        ("HitLeft", () => SideF("HitLeft", 1)), ("HitRight", () => SideF("HitRight", -1)),
        ("Stagger", () => Once("Stagger", 2.1f, null, new Score(this)
            .At(0.14f, ("Z", -0.12f), ("Pitch", -0.14f), ("Neck.p", -0.16f), ("Jaw.p", 0.38f), ("Chest.y", -0.18f), ("arm*.X", 0.20f), ("arm*.Y", 0.26f)).Step("legR", 0.10f, 0.34f, -0.04f, -0.26f, 0.09f)
            .At(0.50f, ("Z", -0.17f), ("X", -0.06f), ("Y", -0.08f), ("Pitch", 0.16f), ("Chest.r", 0.14f), ("Chest.y", 0.16f), ("Neck.p", 0.16f), ("Head.r", -0.20f), ("arm*.X", 0.06f), ("arm*.Y", 0.10f), ("arm*.Z", 0.20f)).At(0.95f, ("X", 0.06f), ("Chest.r", -0.12f), ("Chest.y", -0.08f), ("Head.r", 0.22f), ("Jaw.p", 0.10f), ("Pitch", 0.10f))
            .Step("legR", 1.15f, 1.45f, 0, 0, 0.08f).At(1.5f, ("X", 0), ("Z", -0.02f)).Home(2.1f))),
        ("Jump", () => Once("Jump", 0.72f, 0.40f, new Score(this).At(0.28f, ("Y", -0.24f), ("Pitch", 0.20f), ("Spine.p", 0.10f), ("Neck.p", -0.06f), ("arm*.Z", -0.26f), ("arm*.Y", 0.12f), ("arm*.X", 0), ("leg*.Free", 0), ("leg*.Y", 0), ("leg*.Z", 0), ("leg*.p", 0)).At(0.42f, ("Y", 0.06f), ("Pitch", 0.06f), ("arm*.X", 0.22f), ("arm*.Y", 0.50f), ("arm*.Z", 0.16f), ("leg*.Free", 0), ("leg*.Y", 0.02f), ("leg*.p", 0.2f)).At(0.72f, AirS))),
        ("Fall", () => Make("Fall", true, 1.0f, default, null, t =>
        {
            var s = _ready.Copy();
            Put(s, AirS);
            s["Pitch"] += 0.03f * Wave(t); s["armL.Y"] += 0.06f * Wave(t); s["armR.Y"] += 0.06f * Wave(t + 0.3f); s["legL.Z"] += 0.07f * Wave(t); s["legR.Z"] -= 0.07f * Wave(t);
            return s;
        }, (_, _) => [], false, new(0, -4, 0))),
        ("Land", () => Once("Land", 1.1f, 0.08f, new Score(this).At(0, AirS).At(0.09f, ("Y", 0), ("leg*.Free", 0), ("leg*.X", 0), ("leg*.Y", 0), ("leg*.Z", 0), ("leg*.p", 0)).At(0.28f, ("Y", -0.34f), ("Pitch", 0.26f), ("Spine.p", 0.10f), ("Neck.p", -0.12f), ("arm*.X", 0.18f), ("arm*.Y", 0.10f), ("arm*.Z", 0.10f), ("arm*.p", -0.3f), ("arm*.r", 0)).Home(1.1f))),
        // Its knees go first, then the rest, and what is left looks like something that always grew there.
        ("Death", () => Once("Death", 3.6f, null, new Score(this)
            .At(0.22f, ("Pitch", -0.12f), ("Chest.p", -0.14f), ("Neck.p", -0.18f), ("Head.p", -0.18f), ("Jaw.p", 0.44f), ("arm*.X", 0.18f), ("arm*.Y", 0.30f), ("Limp", 0), ("Cap.p", 0)).At(0.70f, ("Y", -0.10f), ("Pitch", 0.06f), ("Chest.p", 0.06f), ("Neck.p", 0.06f), ("Head.p", 0), ("arm*.X", 0), ("arm*.Y", 0.04f), ("leg*.Free", 0.01f), ("leg*.Z", 0), ("leg*.Y", 0), ("leg*.p", 0))
            .At(1.25f, [.. Knelt, ("Pitch", 0.02f), ("Chest.p", 0.05f), ("Neck.p", -0.10f), ("Head.p", -0.10f), ("Jaw.p", 0.20f), ("arm*.X", 0.04f), ("arm*.Y", 0), ("arm*.Z", 0.02f), ("Limp", 0.3f)]).At(1.38f, ("Chest.p", 0.12f)).At(1.90f, [.. Knelt, ("Z", 0), ("Pitch", 0.05f), ("Spine.p", 0), ("Chest.p", 0.06f), ("Neck.p", 0.10f), ("arm*.X", 0.04f), ("arm*.Z", 0.02f), ("arm*.Y", 0), ("arm*.p", 0), ("Limp", 0.5f)])
            // Back onto its heels: the hips go round the knees.
            .At(2.12f, ("Y", -0.615f), ("Z", -0.20f)).At(2.32f, ("Y", -0.69f), ("Z", -0.35f), ("Pitch", 0.12f), ("Spine.p", 0.30f), ("Chest.p", 0.26f)).At(2.55f, [.. Crumpled, ("Limp", 1)]).At(2.72f, ("Chest.p", 0.60f)).At(2.95f, [.. Crumpled]).At(3.5f, ("Jaw.p", 0), ("Neck.r", 0.16f)))),
        // Backward, with open arms.
        ("Death2", () => Once("Death2", 3.0f, null, new Score(this)
            .At(0.16f, ("Chest.p", 0.20f), ("Neck.p", 0.20f), ("Jaw.p", 0.40f), ("Z", -0.06f), ("Limp", 0), ("Pitch", -0.08f), ("arm*.Z", 0.20f), ("arm*.Y", 0.20f), ("leg*.Free", 0.01f), ("leg*.Z", 0), ("leg*.Y", 0), ("leg*.p", 0)).At(0.60f, ("Z", -0.24f), ("Y", -0.12f), ("Pitch", -0.45f), ("Chest.p", -0.05f), ("Neck.p", 0.15f), ("arm*.X", 0.22f), ("arm*.Y", 0.44f), ("arm*.Z", 0.30f), ("leg*.Free", 0.01f), ("leg*.Z", 0), ("leg*.Y", 0), ("leg*.p", -0.1f))
            .At(1.05f, [.. OnBack, ("Limp", 0.7f)]).At(1.16f, ("Pitch", -1.42f), ("Neck.p", 0.64f), ("arm*.Z", 0.10f)).At(1.32f, [.. OnBack, ("Limp", 1)]).At(2.1f, ("Neck.y", 0), ("Jaw.p", 0.20f), ("Claws*.Open", 0)).At(2.9f, ("Neck.y", 0.35f), ("Head.r", 0.15f), ("Jaw.p", 0.05f), ("Claws*.Open", -0.20f)))),
    ];

    /// <summary>On both knees, feet behind it.</summary>
    private static readonly (string, float)[] Knelt = [("Y", -0.60f), ("leg*.Free", 0.01f), ("leg*.Z", -0.46f), ("leg*.Y", -0.10f), ("leg*.p", 2.55f)];
    /// <summary>Sunk back onto its heels and bent over its own knees, so that the cap covers what is left.</summary>
    private static readonly (string, float)[] Crumpled = [("Y", -0.82f), ("skirtR.r", -0.35f), ("Z", -0.45f), ("Pitch", 0.20f), ("Spine.p", 0.84f), ("Chest.p", 0.66f), ("Neck.p", -0.16f), ("Neck.r", 0.12f), ("Head.p", -0.20f), ("arm*.X", -0.04f), ("arm*.Y", -0.12f), ("arm*.Z", 0.76f), ("arm*.p", -1.3f), ("leg*.Free", 0.01f), ("leg*.Z", -0.46f), ("leg*.Y", -0.10f), ("leg*.p", 2.55f)];
    private static readonly (string, float)[] OnBack = [("skirtR.y", 0.5f), ("Y", -1.10f), ("Z", -0.50f), ("Pitch", -1.48f), ("Spine.p", 0.02f), ("Chest.p", 0), ("Neck.p", 0.54f), ("Head.p", 0.32f), ("arm*.X", 0.30f), ("arm*.Y", 0.40f), ("arm*.Z", 0), ("arm*.p", 0), ("leg*.Free", 1), ("leg*.X", 0.08f), ("leg*.Y", 0.04f), ("leg*.Z", 0.10f), ("leg*.p", 0.5f)];
    /// <summary>Knees up, arms around them, head down: a stalk with a cap on it.</summary>
    private static readonly (string, float)[] Fungal = [("Y", -0.92f), ("Z", -0.17f), ("Pitch", 0.20f), ("Spine.p", 0.22f), ("Chest.p", 0.16f), ("Neck.p", -0.14f), ("Head.p", -0.24f), ("cape*.p", -0.35f), ("Jaw.p", -0.30f), ("arm*.X", -0.16f), ("arm*.Y", 0.20f), ("arm*.Z", 0.34f), ("arm*.p", -0.9f), ("Claws*.Open", -0.10f)];
    private static readonly (string, float)[] AirS = [("Y", 0.06f), ("Pitch", 0.10f), ("Spine.p", 0), ("Neck.p", 0.05f), ("arm*.X", 0.32f), ("arm*.Y", 0.66f), ("arm*.Z", 0.06f), ("arm*.p", -0.9f), ("arm*.r", 0.6f), ("leg*.Free", 1), ("leg*.X", 0), ("leg*.Y", 0.12f), ("leg*.Z", -0.10f), ("leg*.p", 0.7f)];

    /// <summary>Breathes, and sways like weed in slow water.</summary>
    private static void Drift(float t, Stance s)
    {
        float air = MathF.Sin(2 * t * MathF.Tau), left = Wave(t);
        s["Y"] += -0.012f + 0.006f * air; s["X"] += 0.026f * left; s["Roll"] -= 0.022f * left; s["Spine.r"] += 0.022f * Wave(t - 0.08f); s["Chest.r"] += 0.035f * Wave(t - 0.14f); s["Chest.p"] -= 0.018f * air; s["Chest.y"] += 0.04f * Wave(t - 0.3f); s["Neck.r"] += 0.05f * Wave(t - 0.24f); s["Head.r"] += 0.06f * Wave(t - 0.32f); s["Head.p"] += 0.02f * MathF.Sin(2 * t * MathF.Tau - 0.8f); s["Jaw.p"] += 0.03f * MathF.Sin(2 * t * MathF.Tau - 0.5f) - 0.05f;
        foreach (string a in (string[])["L", "R"]) { float late = a == "L" ? 0.28f : 0.36f; s["arm" + a + ".Z"] += 0.035f * Wave(t - late) + 0.02f; s["arm" + a + ".Y"] += 0.018f * air; s["arm" + a + ".p"] -= 0.10f + 0.10f * Wave(t - late - 0.08f); s["Claws" + a + ".Open"] += 0.08f * Wave(t - late - 0.15f); }
    }

    /// <summary>What the body does over walking legs: hips that swing wide, a chest that goes against them, a head that stays level.</summary>
    private static void Carry(float t, Stance s, float big)
    {
        float left = Wave(t - 0.30f), ahead = Wave(t);
        s["X"] += 0.032f * left * big; s["Roll"] -= 0.055f * left * big; s["Yaw"] -= 0.10f * ahead * big; s["Spine.r"] += 0.05f * left * big; s["Chest.y"] += 0.17f * ahead * big; s["Chest.r"] += 0.03f * left * big; s["Neck.y"] -= 0.07f * ahead * big; s["Neck.r"] -= 0.02f * left * big; s["Head.p"] += 0.02f * Wave(2 * t + 0.1f) * big;
    }

    private Gait Stroll(float cycle, float stand, float step, float lift) => new(cycle, stand, step, lift, [No, No, 0, 0.5f], (t, s) =>
    {
        Carry(t, s, 1);
        s["Y"] += -0.035f + 0.014f * Wave(2 * t - 0.62f); s["Pitch"] += 0.03f; s["Chest.p"] -= 0.03f; s["Jaw.p"] -= 0.04f - 0.03f * Wave(2 * t);
        // Arms a little away from it, hands bent back, as if it touched something on both sides.
        s.Add("arm*.X", 0.06f); s.Add("arm*.Y", 0.07f); s.Add("arm*.p", -0.35f); s.Add("arm*.r", 0.15f); s["armL.Z"] -= 0.13f * ahead_(t); s["armR.Z"] += 0.13f * ahead_(t); s["armL.p"] += 0.16f * Wave(t - 0.1f); s["armR.p"] -= 0.16f * Wave(t - 0.1f);
        static float ahead_(float t) => Wave(t - 0.04f);
    }) { Tip = 0.55f };

    private Clip SideF(string name, float side) => Once(name, 0.85f, null, new Score(this)
        .At(0.09f, ("X", -0.08f * side), ("Chest.r", 0.16f * side), ("Chest.y", -0.10f * side), ("Neck.r", 0.18f * side), ("Head.r", 0.16f * side), ("Jaw.p", 0.28f), ("arm*.Y", 0.12f)).At(0.27f, ("X", -0.09f * side), ("Y", -0.04f), ("Chest.r", -0.05f * side), ("Chest.y", 0), ("Neck.r", -0.10f * side), ("Head.r", 0), ("Jaw.p", 0.05f)).Home(0.85f));
}

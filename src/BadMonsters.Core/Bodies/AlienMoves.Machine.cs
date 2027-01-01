namespace BadMonsters.Core.Bodies;

/// <summary>What the mauler does otherwise since it has a saw: it strikes from above, so that the blade cuts, and can hold it against something.</summary>
internal sealed partial class AlienMoves
{
    private (string, Func<Clip>)[] MachineMoves()
    {
        (string Name, Func<Clip> Make)[] own =
        [
            ("Attack", () => Once("Attack", 1.6f, 0.60f, new Score(this)
                .At(0.36f, ("Chest.y", -0.16f), ("Yaw", -0.05f), ("X", 0.10f), ("Z", -0.10f), ("Pitch", -0.12f), ("Neck.y", 0.24f), ("Neck.p", -0.05f), ("Jaw.p", 0.25f), ("armR.X", -0.04f), ("armR.Y", 0.74f), ("armR.Z", 0.24f), ("armR.p", -0.9f))
                .At(0.60f, ("Chest.y", 0.10f), ("Z", 0.14f), ("Pitch", 0), ("Neck.y", 0.10f), ("Jaw.p", 0.45f), ("armR.X", 0.10f), ("armR.Y", 0.40f), ("armR.Z", 0.66f), ("armR.p", -0.8f))
                .At(0.76f, ("Chest.y", 0.14f), ("Yaw", 0.04f), ("Y", -0.06f), ("Pitch", 0.04f), ("armR.X", 0.12f), ("armR.Y", 0.16f), ("armR.Z", 0.52f), ("armR.p", -0.3f))
                .At(1.10f, ("Chest.y", 0.06f), ("armR.X", 0.06f), ("armR.Y", 0.12f), ("armR.Z", 0.24f), ("armR.p", 0), ("Jaw.p", 0.10f), ("Y", -0.05f)).At(1.36f, ("armR.X", 0), ("armR.Y", 0), ("armR.Z", 0)).Home(1.6f))),
            // Holds the saw against something and leans into it. It shakes.
            ("Attack4", () => Once("Attack4", 2.6f, 0.62f, new Score(this)
                .At(0.34f, ("Chest.y", -0.14f), ("X", 0.08f), ("Z", -0.12f), ("Pitch", -0.05f), ("Neck.y", 0.20f), ("Jaw.p", 0.15f), ("armR.Y", 0.42f), ("armR.Z", 0.10f), ("armR.p", -0.7f))
                .At(0.62f, ("Chest.y", 0.12f), ("X", 0.05f), ("Z", 0.14f), ("Y", -0.04f), ("Pitch", 0), ("Neck.y", 0.16f), ("Jaw.p", 0.45f), ("armR.Y", 0.42f), ("armR.Z", 0.58f), ("armR.p", -0.9f))
                .At(1.80f, ("Chest.y", 0.20f), ("Z", 0.26f), ("Y", -0.09f), ("Neck.y", 0.08f), ("Jaw.p", 0.55f), ("armR.Y", 0.30f), ("armR.Z", 0.66f), ("armR.p", -0.8f))
                .At(2.14f, ("Chest.y", 0.05f), ("Z", 0.06f), ("Jaw.p", 0.10f), ("armR.Y", 0.12f), ("armR.Z", 0.14f), ("armR.p", 0)).At(2.36f, ("armR.Y", 0), ("armR.Z", 0)).Home(2.6f), (t, s) =>
                {
                    float on = Within(t, 0.58f, 1.95f, 0.10f);
                    s["armR.Y"] += 0.012f * MathF.Sin(t * 71) * on; s["armR.Z"] += 0.010f * MathF.Sin(t * 57) * on; s["Chest.r"] += 0.012f * MathF.Sin(t * 64) * on; s["Head.r"] += 0.03f * MathF.Sin(t * 49) * on;
                })),
        ];
        var usual = MaulerMoves();
        return [.. usual.Select(m => own.FirstOrDefault(o => o.Name == m.Item1) is { Make: not null } o ? o : m), .. own.Where(o => usual.All(m => m.Item1 != o.Name))];
    }

    /// <summary>How far the saw has turned. Always whole turns, so that it ends as it began.</summary>
    private static float Spin(string name, float t, float seconds)
    {
        // Metres are cheap for a saw, but thirty pictures a second cannot show more than about five turns.
        float Burst(float from, float to, float most = 1) => MathF.Round((to - from) * 3.2f * most) * Geo.Smooth(from, to, t * seconds) * MathF.Tau;
        return name switch
        {
            "Idle2" => Burst(3.2f, 5.0f, 0.5f), "Idle3" => Burst(0.6f, 3.4f, 0.8f),
            "Walk" or "WalkBack" or "WalkLeft" or "WalkRight" or "Sneak" => t * MathF.Tau,
            "Run" => t * 2 * MathF.Tau, "Sprint" or "Sprint2" => t * 2 * MathF.Tau, "SprintLeap" => t * 3 * MathF.Tau,
            "Roar" => Burst(0.4f, 2.8f), "Threaten" => Burst(0.6f, 3.4f),
            "Attack" => Burst(0.05f, 1.45f), "Attack4" => Burst(0.10f, 2.40f), "Attack3" => Burst(0.2f, 1.7f), "StandingAttack" => Burst(0.05f, 1.2f), "Leap" => Burst(0.2f, 1.5f),
            "Hit" or "HitBack" or "HitLeft" or "HitRight" => Burst(0, 0.8f, 0.4f),
            "Death" => Burst(0, 2.8f, 0.7f), "Death2" => Burst(0, 2.6f, 0.7f),
            _ => 0,
        };
    }
}

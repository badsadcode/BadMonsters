namespace BadMonsters.Core.Bodies;

/// <summary>
/// What the old ones share: tentacles that are never still, and for two of them four legs, one toward each corner.
/// A tentacle is told by the direction in which it leaves the body, in degrees: 0 ahead, 90 to its left.
/// </summary>
internal sealed partial class AlienMoves
{
    private static readonly (string Name, float Angle)[] Corners = [("FL", 45), ("BL", 135), ("BR", -135), ("FR", -45)];
    private static readonly (string Name, float Angle)[] Arms = [("armA", 72), ("armB", -72), ("armC", -90), ("armD", 180), ("armE", 126)];
    private static readonly (string Name, float Angle)[] Branches = [("branchA", 30), ("branchB", 90), ("branchC", 150), ("branchD", -150), ("branchE", -90), ("branchF", -30)];

    /// <summary>Bends every bone of a tentacle outward and down, or up and inward if less than 0.</summary>
    private static (string, float)[] Bow((string Name, float Angle) a, float by)
    {
        var (sin, cos) = MathF.SinCos(a.Angle * MathF.PI / 180);
        return [(a.Name + ".p", by * cos), (a.Name + ".r", -by * sin)];
    }
    private static (string, float)[] Bows((string, float)[] all, float by) => [.. all.SelectMany(a => Bow(a, by))];

    /// <summary>A wave that runs along a tentacle from its root to its tip.</summary>
    /// <param name="t">In turns; whole numbers fit together.</param>
    private static void Writhe(Stance s, string bone, float angle, int bones, float t, float size)
    {
        var (sin, cos) = MathF.SinCos(angle * MathF.PI / 180);
        for (int i = 0; i < bones; i++)
        {
            string n = $"{bone}{i + 1}";
            float big = size * (0.5f + 0.5f * i / (bones - 1)), up = MathF.Sin((t - i * 0.16f) * MathF.Tau) * big, across = MathF.Cos((t - i * 0.16f) * MathF.Tau) * big * 0.8f;
            s[n + ".p"] += up * cos; s[n + ".r"] -= up * sin; s[n + ".y"] += across;
        }
    }
    private static void Writhe(Stance s, (string Name, float Angle)[] all, float t, float size, float turns = 1)
    {
        for (int i = 0; i < all.Length; i++) Writhe(s, char.ToUpperInvariant(all[i].Name[0]) + all[i].Name[1..] + "_", all[i].Angle, 5, t * turns + i * 0.37f, size * (i % 2 == 0 ? 1 : 0.8f));
    }

    /// <summary>Four feet: carried or not, and how high.</summary>
    private static (string, float)[] Feet(string leg, float free, float y) => [(leg + "F*.Free", free), (leg + "B*.Free", free), (leg + "F*.Y", y), (leg + "B*.Y", y)];
    /// <summary>Four feet away from the middle, or toward it.</summary>
    private static (string, float)[] Apart(string leg, float by) => [(leg + "F*.X", by), (leg + "B*.X", by), (leg + "F*.Z", by), (leg + "B*.Z", -by), (leg + "F*.p", 0), (leg + "B*.p", 0)];
    /// <summary>Lands in turn: back left, front left, back right, front right.</summary>
    private static readonly float[] InTurn = [0, 0.75f, 0.25f, 0.5f], Crosswise = [0, 0.5f, 0, 0.5f];
}

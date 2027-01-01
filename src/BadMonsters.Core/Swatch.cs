using System.Globalization;
using System.Numerics;

namespace BadMonsters.Core;

/// <summary>
/// One colour of a take that can be picked. What is picked comes out as it is: seed and colour sliders only move the colours that
/// nobody has picked.
/// </summary>
/// <param name="Color">The colour it has now, picked or not.</param>
public sealed record Swatch(string Key, string Label, string Help, Vector3 Color)
{
    /// <summary>The colour of its fur, which every body can have. The body itself does not know about it.</summary>
    public const string Fur = "fur";

    public static int Rgb(Vector3 c)
    {
        static int Byte(float v) => (int)MathF.Round(Math.Clamp(v, 0, 1) * 255);
        return Byte(c.X) << 16 | Byte(c.Y) << 8 | Byte(c.Z);
    }

    public static string Text(int rgb) => "#" + rgb.ToString("X6", CultureInfo.InvariantCulture);

    public static int Parse(string text, string what)
    {
        string hex = text.Trim().TrimStart('#');
        return hex.Length == 6 && int.TryParse(hex, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int rgb) ? rgb : throw new FormatException($"{what} needs a colour like #3A5F2A, not '{text}'.");
    }
}

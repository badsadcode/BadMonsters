using System.Numerics;
using BadMonsters.Core;

namespace BadMonsters.Rendering;

/// <summary>Something to draw: a level of a monster, or a plain shape without textures.</summary>
public sealed record Thing(Level Level, Textures? Textures, Matrix4x4 Place, Vector3 Min, Vector3 Max)
{
    /// <summary>What each bone does, or nothing for a thing at rest.</summary>
    public Matrix4x4[]? Bones { get; init; }
    /// <summary>Its strips of hair, if it has any this close.</summary>
    public Level? Fur { get; init; }
    /// <summary>What each bone does as felt by the tips of the fur, which come after it and swing past it.</summary>
    public Matrix4x4[]? Follow { get; init; }
    public float Wind { get; init; }
    /// <summary>Seconds, for the wind.</summary>
    public float Time { get; init; }

    /// <summary>
    /// Where a soft spring that is tied to each bone would be at this moment. Worked out from the poses of the last half second alone,
    /// so that any moment of a movement looks the same however one gets there. The ground that passes below counts too.
    /// </summary>
    private static Matrix4x4[] Trailing(Monster m, Clip clip, float seconds)
    {
        const int steps = 22;
        const float step = 0.025f, pace = 15, swing = 14, calm = 5.4f;
        var sum = new Matrix4x4[m.Sculpture.Skeleton.Bones.Count];
        var now = clip.Travel(seconds);
        float total = 0;
        for (int i = 1; i <= steps; i++) total += Share(i);
        for (int i = 1; i <= steps; i++)
        {
            float then = seconds - i * step;
            if (!clip.Loop) then = MathF.Max(0, then);
            var way = clip.Travel(then);
            var place = Matrix4x4.CreateRotationY(way.Y) * Matrix4x4.CreateTranslation(way.X - now.X, 0, way.Z - now.Z) * Matrix4x4.CreateRotationY(-now.Y);
            var bones = new Posed(m.Sculpture.Skeleton, clip.At(then), clip.Mover, m.Sculpture.Scale).Matrices();
            for (int b = 0; b < sum.Length; b++) sum[b] += bones[b] * place * (Share(i) / total);
        }
        return sum;

        static float Share(int i) => pace * pace / swing * MathF.Exp(-calm * i * step) * MathF.Sin(swing * i * step) * step;
    }

    /// <summary>A monster in the middle of a movement.</summary>
    public static Thing Of(Monster m, int level, Clip clip, float seconds, Vector3 at = default)
    {
        var bones = new Posed(m.Sculpture.Skeleton, clip.At(seconds), clip.Mover, m.Sculpture.Scale).Matrices();
        Vector3 min = new(float.MaxValue), max = new(float.MinValue);
        // The farthest level is enough to know how much room it takes.
        foreach (var v in m.Levels[^1].Vertices) { var p = Posed.Skin(v, bones); (min, max) = (Vector3.Min(min, p), Vector3.Max(max, p)); }
        return Of(m, level, at) with { Bones = bones, Min = min + at, Max = max + at, Time = seconds, Follow = level < m.Fur.Count ? Trailing(m, clip, seconds) : null };
    }
    public static Thing Of(Monster m, int level, Vector3 at = default) => new(m.Levels[Math.Min(level, m.Levels.Count - 1)], m.Textures, Matrix4x4.CreateTranslation(at), m.Bounds.Min + at, m.Bounds.Max + at) { Fur = level < m.Fur.Count ? m.Fur[level] : null, Wind = Core.Fur.Wind(m.Recipe) };
}

public enum ViewMode { Textured, Clay, Wireframe, Checker }

public sealed record View(int Width, int Height, Vector3 Eye, Vector3 Target)
{
    public uint Framebuffer { get; init; }
    public float Angle { get; init; } = 0.5f;
    public ViewMode Mode { get; init; }
    /// <summary>Shows a grid of metres on the ground over which the monster has moved and turned this far, see <see cref="Clip.Travel"/>.</summary>
    public Vector3? Travel { get; init; }
    /// <summary>How light it is: 1 in the day, close to 0 at night, when only what glows can be seen.</summary>
    public float Day { get; init; } = 1;
    public Vector3 Background { get; init; } = new(0.30f, 0.315f, 0.33f);
    public Matrix4x4 Camera => Matrix4x4.CreateLookAt(Eye, Target, Vector3.UnitY);
    public Matrix4x4 Projection => Matrix4x4.CreatePerspectiveFieldOfView(Angle, Width / (float)Math.Max(1, Height), Math.Clamp(Vector3.Distance(Eye, Target) * 0.03f, 0.01f, 0.5f), 400);

    /// <summary>Far enough away to see everything in a box.</summary>
    public static View Of(Vector3 min, Vector3 max, int width, int height, float yaw = 0.6f, float pitch = 0.12f, float room = 1.08f)
    {
        const float angle = 0.5f;
        Vector3 middle = (min + max) / 2, way = new(MathF.Sin(yaw) * MathF.Cos(pitch), MathF.Sin(pitch), MathF.Cos(yaw) * MathF.Cos(pitch));
        Vector3 right = Vector3.Normalize(Vector3.Cross(-way, Vector3.UnitY)), up = Vector3.Cross(right, -way);
        float tall = MathF.Tan(angle / 2), wide = tall * width / height, far = 0;
        for (int i = 0; i < 8; i++)
        {
            var p = new Vector3((i & 1) == 0 ? min.X : max.X, (i & 2) == 0 ? min.Y : max.Y, (i & 4) == 0 ? min.Z : max.Z) - middle;
            far = MathF.Max(far, Vector3.Dot(p, way) + MathF.Max(MathF.Abs(Vector3.Dot(p, right)) / wide, MathF.Abs(Vector3.Dot(p, up)) / tall) * room);
        }
        return new View(width, height, middle + way * far, middle) { Angle = angle };
    }
}

public readonly record struct FrameStats(int Triangles, int DrawCalls);

/// <summary>A plain grey person, 1.8 m tall, to compare sizes with. Not a creature, only a yardstick with shoulders.</summary>
public static class Yardstick
{
    public static Thing At(Vector3 at)
    {
        List<Vertex> vertices = [];
        List<int> indices = [];
        void Pill(Vector3 a, Vector3 b, float ra, float rb, float flat = 1)
        {
            const int sides = 12, rows = 5;
            var axis = Geo.Unit(b - a);
            Vector3 x = Geo.Across(MathF.Abs(axis.X) < 0.8f ? Vector3.UnitX : Vector3.UnitZ, axis), z = Vector3.Cross(x, axis);
            int start = vertices.Count;
            for (int i = 0; i < rows * 2; i++) for (int k = 0; k < sides; k++)
            {
                bool top = i >= rows;
                float up = (top ? i - rows : i - rows + 1) / (rows - 1f) * MathF.PI / 2, turn = k * MathF.Tau / sides, r = top ? rb : ra;
                var n = (x * MathF.Cos(turn) + z * MathF.Sin(turn)) * MathF.Cos(up) + axis * MathF.Sin(up);
                vertices.Add(new() { Position = (top ? b : a) + n * r * new Vector3(1, 1, flat) + at, Normal = n, Tangent = new(x, 1), Weights = Vector4.UnitX });
            }
            for (int i = 0; i + 1 < rows * 2; i++) for (int k = 0; k < sides; k++)
            {
                int p = start + i * sides + k, q = start + i * sides + (k + 1) % sides;
                indices.AddRange([p, q + sides, q, p, p + sides, q + sides]);
            }
        }
        Pill(new(0, 1.66f, 0), new(0, 1.70f, 0), 0.085f, 0.10f);
        Pill(new(0, 1.45f, 0), new(0, 1.58f, 0), 0.055f, 0.05f);
        Pill(new(0, 1.00f, 0), new(0, 1.32f, 0), 0.15f, 0.18f, 0.62f);
        foreach (float s in new[] { 1f, -1f })
        {
            Pill(new(s * 0.20f, 1.40f, 0), new(s * 0.27f, 1.12f, 0), 0.055f, 0.042f);
            Pill(new(s * 0.27f, 1.12f, 0), new(s * 0.28f, 0.84f, 0.05f), 0.042f, 0.034f);
            Pill(new(s * 0.09f, 0.94f, 0), new(s * 0.10f, 0.50f, 0.01f), 0.085f, 0.055f);
            Pill(new(s * 0.10f, 0.50f, 0.01f), new(s * 0.10f, 0.09f, -0.02f), 0.055f, 0.04f);
            Pill(new(s * 0.10f, 0.045f, -0.03f), new(s * 0.11f, 0.04f, 0.15f), 0.045f, 0.04f);
        }
        return new(new([.. vertices], [.. indices], [], 0), null, Matrix4x4.Identity, at + new Vector3(-0.32f, 0, -0.12f), at + new Vector3(0.32f, 1.8f, 0.19f));
    }
}

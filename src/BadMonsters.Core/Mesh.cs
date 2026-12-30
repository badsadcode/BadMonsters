using System.Numerics;

namespace BadMonsters.Core;

/// <summary>Up to four bones that move a point, and how much.</summary>
public readonly record struct Grip(Vector4 Weights, int A, int B, int C, int D)
{
    public int this[int i] => i switch { 0 => A, 1 => B, 2 => C, _ => D };
}

/// <summary>Triangles over points. A point on a texture seam has several places in the texture, so corners name both.</summary>
public sealed class Mesh
{
    public required Vector3[] Points { get; init; }
    public required Vector3[] Normals { get; init; }
    public required Grip[] Grips { get; init; }
    public required Vector2[] Uvs { get; init; }
    /// <summary>Three per triangle: numbers of points.</summary>
    public required int[] Corners { get; init; }
    /// <summary>Three per triangle: numbers of texture places.</summary>
    public required int[] Places { get; init; }
    public int Triangles => Corners.Length / 3;

    /// <summary>
    /// The clay gives the smoothest normals, but deep in a crease its slope may belong to the wall across. There the triangles
    /// around the point decide.
    /// </summary>
    public static void Mend(Vector3[] normals, Vector3[] points, int[] corners)
    {
        var sum = new Vector3[points.Length];
        for (int f = 0; f < corners.Length; f += 3)
            for (int i = 0; i < 3; i++)
            {
                Vector3 p = points[corners[f + i]], a = points[corners[f + (i + 1) % 3]] - p, b = points[corners[f + (i + 2) % 3]] - p;
                sum[corners[f + i]] += Geo.Unit(Vector3.Cross(a, b)) * MathF.Acos(Math.Clamp(Vector3.Dot(Geo.Unit(a), Geo.Unit(b)), -1, 1));
            }
        for (int i = 0; i < normals.Length; i++)
        {
            if (sum[i].LengthSquared() < 1e-8f) continue;
            var own = Geo.Unit(sum[i]);
            normals[i] = Geo.Unit(Vector3.Lerp(own, normals[i], Geo.Smooth(0.1f, 0.6f, Vector3.Dot(own, normals[i]))));
        }
    }
}

/// <summary>A vertex as the graphics card gets it.</summary>
public struct Vertex
{
    public Vector3 Position, Normal;
    public Vector4 Tangent;
    public Vector2 Uv;
    public Vector4 Weights;
    public ushort Bone0, Bone1, Bone2, Bone3;
    /// <summary>Only for fur, and linear: the colour that its picture of pale hair is multiplied with.</summary>
    public Vector3 Color;
    /// <summary>Only for fur: how many metres it can be blown aside here, 0 at the root, and a number from 0 to 1 that tells the strips apart.</summary>
    public Vector2 Sway;
}

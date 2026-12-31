using System.Numerics;

namespace BadMonsters.Core;

/// <summary>What a surface is made of. Each can become a material of its own on export. Wings are the only see-through ones, and always
/// have their own material; they come last, so that everything behind them is drawn before.</summary>
public enum Slot { Skin, Eyes, Teeth, Claws, Horn, Chitin, Hair, Steel, Wings }

/// <summary>The look of one point of a surface. The colour is as in a picture file (sRGB).</summary>
/// <param name="Glow">How much of its colour it sends out by itself, from 0 to 1.</param>
public readonly record struct Texel(Vector3 Color, float Rough, float Glow = 0)
{
    /// <summary>1 on bare metal, 0 on everything that grew.</summary>
    public float Metal { get; init; }
    /// <summary>How much one sees through it, from 0 to 1. Only a part in <see cref="Slot.Wings"/> is drawn that way.</summary>
    public float Clear { get; init; }
}

/// <summary>Fine shape and colour, which only exist in the textures.</summary>
public interface IFinish
{
    /// <summary>How far the surface stands out at a point, in the metres of the sculpture.</summary>
    float Relief(Vector3 p);
    /// <param name="normal">Direction of the skin without the relief.</param>
    /// <param name="open">How much light gets there, from 0 to 1.</param>
    Texel Paint(Vector3 p, Vector3 normal, float relief, float open);
}

/// <summary>Skin, one horn, one tooth: a shape in clay with a cage around it.</summary>
public sealed class Part
{
    public required string Name { get; init; }
    public required Slot Slot { get; init; }
    public required Func<Vector3, float> Skin { get; init; }
    /// <summary>What it takes light from, if that is another shape: one side of something thin does not know that it is thin.</summary>
    public Func<Vector3, float>? Solid { get; init; }
    public required Cage Cage { get; init; }
    public required IFinish Finish { get; init; }
    /// <summary>How often the cage is refined before triangles are taken away again.</summary>
    public int Finer { get; init; } = 2;
    public int Rounds { get; init; } = 14;
    public float Relax { get; init; } = 0.5f;
    /// <summary>Most triangles at each level of detail. 0 leaves the part out.</summary>
    public required int[] Budget { get; init; }
    /// <summary>Where the fine mesh should be finer still: 1 is usual, 2 twice as fine.</summary>
    public Func<Vector3, float>? Pull { get; init; }
    /// <summary>Puts points of open edges in their place, such as eyelids around an eye.</summary>
    public Func<Vector3, Vector3>? Rim { get; init; }
    public int SoftWeights { get; init; } = 5;
    /// <summary>How much the shape matters at a point, 1 if left out.</summary>
    public Func<Vector3, float>? Care { get; init; }
}

/// <summary>A body before it becomes triangles.</summary>
public sealed class Sculpture
{
    public required Skeleton Skeleton { get; init; }
    public required List<Part> Parts { get; init; }
    /// <summary>Which bones may move each zone of the cages.</summary>
    public required Dictionary<string, string[]> Zones { get; init; }
    /// <summary>Metres in the world for a metre in the sculpture.</summary>
    public required float Scale { get; init; }
    /// <summary>Metres at which each level of detail ends, for a monster as large as the sculpture.</summary>
    public required float[] Distances { get; init; }
    /// <summary>Places that a painter would paint something on: used to measure how far sliders move them in the texture.</summary>
    public required Dictionary<string, Vector3> Landmarks { get; init; }
    /// <summary>Whether anything on it sends out light. If not, it needs no texture for that.</summary>
    public bool Glows { get; init; }
    /// <summary>Whether any of it is see-through.</summary>
    public bool Clear => Parts.Any(p => p.Slot == Slot.Wings);
    /// <summary>For something that never stands: how high the middle of its body is, in metres of the sculpture.</summary>
    public float? Middle { get; init; }
    /// <summary>For something that also swims: how far up the water reaches when it floats, in metres of the sculpture above the ground it would stand on.</summary>
    public float? Waterline { get; init; }
    /// <summary>The body as it was sculpted, if the sizes of its parts were changed afterwards.</summary>
    public Sculpture? Modelled { get; init; }

    internal Sculpture With(Skeleton skeleton, float? middle) => new() { Skeleton = skeleton, Parts = Parts, Zones = Zones, Scale = Scale, Distances = Distances, Landmarks = Landmarks, Glows = Glows, Middle = middle, Waterline = Waterline + (skeleton.Bones[1].Joint.Y - Skeleton.Bones[1].Joint.Y), Modelled = this };
}

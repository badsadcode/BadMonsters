using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>
/// The measures of a brute, in metres of a sculpture about three metres tall. Widths and depths are half of the whole.
/// A take is one set of these; sliders change them before anything is sculpted.
/// </summary>
internal sealed record BruteShape
{
    // Trunk: height, how far forward, half width and half depth.
    public Vector2 Hips, Waist, Ribs, Shoulders, Neck;
    public Vector2 HipSize, WaistSize, RibSize;
    /// <summary>How far the upper back leans forward, in radians.</summary>
    public float Lean;
    public float ShoulderOut, NeckRadius, Hump, Belly;
    public Vector3 BellyAt;

    // Head
    public Vector2 Head;
    public float HeadSize, HeadTilt, Nape, Snout, SnoutWidth, Brow, JawWidth, JawDepth, Tusks, Ears, Horns, EyeSize, Teeth;

    // Arms
    public float Upper, Fore, Hand, ArmOut, ArmForward, ElbowBend, UpperR, ElbowR, ForeR, WristR, PalmR, FingerR, Finger;

    // Legs: joints as height and depth; Hock is where the heel is lifted off the ground.
    public Vector2 Knee, Ankle;
    public float HipOut, KneeOut, FootOut, ThighR, KneeR, CalfR, AnkleR, FootR, Ball, Toes, Claw;
    public bool OnToes;

    // Flesh: 0 is slack and soft, 1 is carved.
    public float Cut, Fat;

    /// <summary>A person once: a human skull, four fingers and five toes, and bones where a brute has muscles. Sculpted in BruteMaker.Gaunt.cs.</summary>
    public bool Gaunt;
    /// <summary>How finely limbs melt together: 1 for a brute, less for thinner ones.</summary>
    public float Fine = 1;
    /// <summary>Half the height of the open mouth, in half heads.</summary>
    public float Gape;
    public float Hair;

    public BruteShape Scaled(Func<BruteShape, BruteShape> change) => change(this);

    /// <summary>Shoulders, a hump and arms down to the ground. The head hangs in front, there is no neck.</summary>
    public static readonly BruteShape Hauler = new()
    {
        Hips = new(1.12f, -0.26f), Waist = new(1.42f, -0.20f), Ribs = new(1.78f, -0.02f), Shoulders = new(2.10f, 0.12f), Neck = new(2.22f, 0.46f),
        HipSize = new(0.36f, 0.29f), WaistSize = new(0.41f, 0.35f), RibSize = new(0.60f, 0.47f), Lean = 0.62f,
        ShoulderOut = 0.72f, NeckRadius = 0.30f, Hump = 1f, Belly = 0.35f, BellyAt = new(0, 1.40f, 0.02f),
        Head = new(2.10f, 0.86f), HeadSize = 0.285f, HeadTilt = 0.12f, Nape = 0.25f, Snout = 0.42f, SnoutWidth = 0.60f, Brow = 1f, JawWidth = 0.72f, JawDepth = 1f, Tusks = 1f, Ears = 0.9f, Horns = 0, EyeSize = 0.13f, Teeth = 0.7f,
        Upper = 0.74f, Fore = 0.74f, Hand = 0.25f, ArmOut = 0.40f, ArmForward = 0.10f, ElbowBend = 0.30f, UpperR = 0.215f, ElbowR = 0.15f, ForeR = 0.225f, WristR = 0.14f, PalmR = 0.175f, FingerR = 0.058f, Finger = 0.27f,
        Knee = new(0.62f, 0.04f), Ankle = new(0.17f, -0.16f), HipOut = 0.25f, KneeOut = 0.38f, FootOut = 0.40f, ThighR = 0.25f, KneeR = 0.17f, CalfR = 0.18f, AnkleR = 0.125f, FootR = 0.165f, Ball = 0.12f, Toes = 0.20f, Claw = 0.5f,
        Cut = 0.62f, Fat = 0.2f,
    };

    /// <summary>A mountain of a belly on columns, with a small head sunk between fat shoulders.</summary>
    public static readonly BruteShape Glutton = new()
    {
        Hips = new(1.10f, -0.08f), Waist = new(1.48f, 0.02f), Ribs = new(1.92f, -0.02f), Shoulders = new(2.18f, -0.02f), Neck = new(2.46f, 0.10f),
        HipSize = new(0.50f, 0.40f), WaistSize = new(0.60f, 0.50f), RibSize = new(0.58f, 0.44f), Lean = 0.16f,
        ShoulderOut = 0.66f, NeckRadius = 0.29f, Hump = 0.25f, Belly = 1f, BellyAt = new(0, 1.42f, 0.22f),
        Head = new(2.68f, 0.26f), HeadSize = 0.27f, HeadTilt = 0.05f, Nape = -0.25f, Snout = 0.16f, SnoutWidth = 0.62f, Brow = 0.65f, JawWidth = 0.86f, JawDepth = 1.25f, Tusks = 0.55f, Ears = 1.1f, Horns = 0, EyeSize = 0.125f, Teeth = 1f,
        Upper = 0.62f, Fore = 0.58f, Hand = 0.22f, ArmOut = 0.52f, ArmForward = 0.05f, ElbowBend = 0.34f, UpperR = 0.215f, ElbowR = 0.165f, ForeR = 0.19f, WristR = 0.13f, PalmR = 0.155f, FingerR = 0.056f, Finger = 0.20f,
        Knee = new(0.60f, 0.06f), Ankle = new(0.17f, -0.09f), HipOut = 0.30f, KneeOut = 0.38f, FootOut = 0.41f, ThighR = 0.31f, KneeR = 0.215f, CalfR = 0.215f, AnkleR = 0.165f, FootR = 0.19f, Ball = 0.17f, Toes = 0.15f, Claw = 0.35f,
        Cut = 0.18f, Fat = 1f,
    };

    /// <summary>Tall and starved, on its toes, with a long skull and horns.</summary>
    public static readonly BruteShape Stalker = new()
    {
        Hips = new(1.52f, -0.20f), Waist = new(1.82f, -0.16f), Ribs = new(2.14f, 0.0f), Shoulders = new(2.44f, 0.12f), Neck = new(2.62f, 0.36f),
        HipSize = new(0.26f, 0.21f), WaistSize = new(0.23f, 0.20f), RibSize = new(0.42f, 0.36f), Lean = 0.42f,
        ShoulderOut = 0.55f, NeckRadius = 0.17f, Hump = 0.55f, Belly = 0f, BellyAt = new(0, 1.8f, 0f),
        Head = new(2.80f, 0.66f), HeadSize = 0.225f, HeadTilt = 0.22f, Nape = 0.05f, Snout = 0.95f, SnoutWidth = 0.46f, Brow = 0.8f, JawWidth = 0.60f, JawDepth = 0.8f, Tusks = 0.35f, Ears = 0f, Horns = 1f, EyeSize = 0.13f, Teeth = 1.1f,
        Upper = 0.80f, Fore = 0.86f, Hand = 0.24f, ArmOut = 0.30f, ArmForward = 0.0f, ElbowBend = 0.42f, UpperR = 0.13f, ElbowR = 0.088f, ForeR = 0.125f, WristR = 0.072f, PalmR = 0.115f, FingerR = 0.036f, Finger = 0.34f,
        Knee = new(1.00f, 0.20f), Ankle = new(0.46f, -0.30f), HipOut = 0.19f, KneeOut = 0.29f, FootOut = 0.30f, ThighR = 0.185f, KneeR = 0.105f, CalfR = 0.12f, AnkleR = 0.066f, FootR = 0.115f, Ball = 0.12f, Toes = 0.20f, Claw = 1f, OnToes = true,
        Cut = 1f, Fat = 0f,
    };

    /// <summary>A starved person, stretched: a deep narrow ribcage, no belly at all, and hands that hang at the knees.</summary>
    public static readonly BruteShape Wailer = new()
    {
        Gaunt = true, Fine = 0.55f, Gape = 0.42f, Hair = 1,
        Hips = new(1.90f, -0.02f), Waist = new(2.15f, -0.005f), Ribs = new(2.40f, 0.0f), Shoulders = new(2.64f, -0.03f), Neck = new(2.84f, 0.02f),
        HipSize = new(0.170f, 0.112f), WaistSize = new(0.120f, 0.088f), RibSize = new(0.185f, 0.132f), Lean = 0.08f,
        ShoulderOut = 0.285f, NeckRadius = 0.050f, Hump = 0, Belly = 0, BellyAt = new(0, 2.05f, 0),
        Head = new(3.12f, 0.10f), HeadSize = 0.178f, HeadTilt = 0.04f, Nape = -0.42f, Snout = 0.10f, SnoutWidth = 0.30f, Brow = 0.9f, JawWidth = 0.54f, JawDepth = 1.61f, EyeSize = 0.105f, Teeth = 1f,
        Upper = 0.56f, Fore = 0.55f, Hand = 0.20f, ArmOut = 0.17f, ArmForward = 0.02f, ElbowBend = 0.20f, UpperR = 0.068f, ElbowR = 0.050f, ForeR = 0.055f, WristR = 0.034f, PalmR = 0.070f, FingerR = 0.0185f, Finger = 0.32f,
        Knee = new(1.08f, 0.015f), Ankle = new(0.14f, -0.09f), HipOut = 0.095f, KneeOut = 0.165f, FootOut = 0.215f, ThighR = 0.082f, KneeR = 0.060f, CalfR = 0.062f, AnkleR = 0.040f, FootR = 0.088f, Ball = 0.13f, Toes = 0.13f, Claw = 0.9f,
        Cut = 1f, Fat = 0f,
    };
}

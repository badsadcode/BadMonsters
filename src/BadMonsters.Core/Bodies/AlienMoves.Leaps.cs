namespace BadMonsters.Core.Bodies;

/// <summary>
/// A sprint made of one long leap after the other, for whatever goes on four legs: the front paws catch it, the hind legs are
/// gathered under the belly and throw it off again. The paws land one after the other and not evenly; in pairs it looks like a
/// toy on a spring.
/// </summary>
internal sealed partial class AlienMoves
{
    /// <summary>One kind of leap, in the units of the sculpture.</summary>
    /// <param name="Stand">The part of the cycle that a foot stands.</param>
    /// <param name="High">How high the body flies.</param>
    /// <param name="Arms">How far the front feet are moved from where they stand, and below it the hind ones. What stands with its legs far apart has to gather them, or they are too short and hold it down.</param>
    /// <param name="Tuck">How far the feet are drawn in on top of that while it flies.</param>
    /// <param name="Fold">How far the front feet are pulled up as soon as they leave the ground. The chest rises with the next leap, and short arms that still trail behind would hold it down.</param>
    private sealed record Spring(float Cycle, float Stand, float Step, float High, float Arms, float Legs, float Tuck, float Fold = 0);

    /// <summary>Where in the leap it is.</summary>
    /// <param name="Time">The part of the cycle that is over.</param>
    /// <param name="Nose">1 when it lands, -1 when it leaves the ground, and smoothly between them.</param>
    /// <param name="Press">0 to 1 and back while feet are on the ground.</param>
    /// <param name="Stretch">0 to 1 and back in the air.</param>
    /// <param name="Fall">0 to 1 through the air, 0 on the ground.</param>
    /// <param name="Lean">1 when the weight is on the first front paw, -1 half a leap later.</param>
    private readonly record struct Airtime(float Time, float Nose, float Press, float Stretch, float Fall, float Lean);

    /// <summary>How long a hind leg of the usual gaper is, and of the usual mauler. The others have shorter strides already.</summary>
    private const float GaperLeg = 1.132f, UsualMaulerLeg = 0.992f;

    /// <summary>When each foot lands: left arm, right arm, left leg, right leg.</summary>
    private static readonly float[] LeapLands = [0, 0.13f, 0.22f, 0.35f];

    /// <summary>
    /// When the feet land in a gallop whose front paws are clearly apart: left arm, right arm, left leg, right leg. In the usual
    /// gallops there is a tenth of a stride between them, which at full speed looks like both at once.
    /// </summary>
    private static readonly float[] Staggered = [0.44f, 0.65f, 0, 0.12f];

    private Clip Leaping(string name, Spring leap, Action<Airtime, Stance> body)
    {
        float off = LeapLands[^1] + leap.Stand;
        // On short legs there is less room to go down into the landing, and a shorter way to step.
        float legs = _take switch { "gaper" => _rig.Reach("legL") / GaperLeg, "mauler" => _rig.Reach("legL") / UsualMaulerLeg, _ => 1 }, room = Geo.Clamp01(1 - 2.2f * (1 - MathF.Min(_higher, legs)));
        float step = MathF.Min(1, legs) / (_take == "mauler" ? _stride : 1);
        return Go(name, new(leap.Cycle, leap.Stand, leap.Step * step, 0.12f, LeapLands, (t, s) =>
        {
            bool flies = t > off;
            float u = flies ? (t - off) / (1 - off) : t / off, high = flies ? leap.High * 4 * u * (1 - u) * _stride : 0, half = MathF.Sin(u * MathF.PI);
            float nose = (flies ? -1 : 1) * MathF.Cos(u * MathF.PI);
            var beat = new Airtime(t, nose > 0 ? nose * room : nose, flies ? 0 : half * room, flies ? half : 0, flies ? u : 0, Wave(t - 0.08f));
            s["Y"] += high;
            foreach (string leg in _rig.Legs)
            {
                bool arm = leg.StartsWith("arm"), late = leg.EndsWith('R');
                // The right side lands later, so in the air it is behind. Set back a little more, or both look like one leg from the side.
                s[leg + ".Z"] += ((arm ? leap.Arms : leap.Legs) + (late ? -0.06f : 0.06f)) * _stride;
                // What is off the ground goes up with the rest of it, drawn in a little, no two alike.
                s[leg + ".Y"] += high + leap.Tuck * (arm == late ? 1.3f : 0.7f) * beat.Stretch * _stride;
                if (!arm) continue;
                float left = LeapLands[late ? 1 : 0] + leap.Stand;
                s[leg + ".Y"] += leap.Fold * Geo.Smooth(left, left + 0.14f, t) * (1 - Geo.Smooth(off + 0.05f, 1, t)) * _stride;
            }
            body(beat, s);
        }) { Tip = 0.7f });
    }
}

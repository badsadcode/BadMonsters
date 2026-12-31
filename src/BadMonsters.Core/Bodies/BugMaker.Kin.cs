using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>What the later kinds of the hive share: their colours, and a leg that any of them can stand on.</summary>
internal sealed partial class BugMaker
{
    /// <summary>The burrower: the hive under a layer of earth.</summary>
    private static readonly Look Loam = new(Geo.Rgb(0x2C3F3A), Geo.Rgb(0x7C7A58), Geo.Rgb(0x3A2430), Geo.Rgb(0xFF9424), Geo.Rgb(0xFFC466), Geo.Rgb(0x9E8F68));
    /// <summary>The weaver: bone and old silk.</summary>
    private static readonly Look Pale = new(Geo.Rgb(0xA79D88), Geo.Rgb(0xD2C9B0), Geo.Rgb(0x5C3B47), Geo.Rgb(0xFF9424), Geo.Rgb(0xFFC466), Geo.Rgb(0x9E8F68));
    /// <summary>The mirrorback: almost black.</summary>
    private static readonly Look Jet = new(Geo.Rgb(0x16333B), Geo.Rgb(0x2F6068), Geo.Rgb(0x3A2136), Geo.Rgb(0xFF9424), Geo.Rgb(0xFFC466), Geo.Rgb(0x9E8F68));
    /// <summary>The choir: the hive, but lighter toward its horns.</summary>
    private static readonly Look Reed = new(Geo.Rgb(0x184A4C), Geo.Rgb(0x6C8F78), Geo.Rgb(0x332133), Geo.Rgb(0xFF9424), Geo.Rgb(0xFFC466), Geo.Rgb(0x9E8F68));
    /// <summary>The leech ray: dark as the sky it comes from.</summary>
    private static readonly Look Night = new(Geo.Rgb(0x14323A), Geo.Rgb(0x2C5C62), Geo.Rgb(0x4A2A44), Geo.Rgb(0xFF9424), Geo.Rgb(0xFFC466), Geo.Rgb(0x9E8F68));

    /// <summary>A leg on its three bones: thigh, shin and a pointed toe, and a simple one for far away.</summary>
    /// <param name="leg">Row and side, such as FL.</param>
    /// <param name="thigh">Half as thick as the thigh is where it is thickest.</param>
    /// <param name="cost">How many triangles it gets, 1 for as many as a skitter's leg.</param>
    /// <param name="thorns">How many thorns stand on the back of the shin.</param>
    /// <param name="coat">Another finish than plain shell, for a piece between two points that is so thick.</param>
    /// <param name="claw">Colour of the toe, if it is not that of a thorn.</param>
    private void Stand(string leg, Vector3 joint, Vector3 knee, Vector3 ankle, Vector3 toe, float thigh, float shin, float cost = 1, int thorns = 2, float grain = 0.45f, Func<string, Vector3, Vector3, Vector3, float, IFinish>? coat = null, Vector3? claw = null)
    {
        float s = leg[^1] == 'L' ? 1 : -1;
        int[] Cost(params int[] b) => [.. b.Select(n => (int)(n * cost))];
        _bones.Add("Upper" + leg, "Body", joint, knee);
        _bones.Add("Lower" + leg, "Upper" + leg, knee, ankle);
        _bones.Add("Foot" + leg, "Lower" + leg, ankle, toe);
        Vector3 across = Geo.Unit(Vector3.Cross(knee - joint, ankle - knee)), up = Geo.Unit(Vector3.Cross(across, knee - joint)), down = Geo.Unit(ankle - knee);
        if (up.Y < 0) up = -up;
        Hull("thigh " + leg, Slot.Chitin, "Upper" + leg, [new(joint, thigh * 0.82f, thigh * 0.90f), new(Vector3.Lerp(joint, knee, 0.45f) + up * thigh * 0.15f, thigh * 0.90f, thigh * 1.35f), new(Vector3.Lerp(joint, knee, 0.97f), thigh * 0.72f, thigh * 0.90f)], across, 6, 1, Cost(62, 26, 10, 0),
            coat?.Invoke("thigh " + leg, joint, knee, across, thigh) ?? Plated("thigh " + leg, joint, knee, across, thigh).With(ridges: 2, size: grain, soft: new(0.13f, 0.07f)), 1.0f, stiff: true);
        Hull("shin " + leg, Slot.Chitin, "Lower" + leg, [new(knee, shin * 0.88f, shin), new(Vector3.Lerp(knee, ankle, 0.22f), shin, shin * 1.25f), new(ankle, shin * 0.46f, shin * 0.52f)], across, 6, 1, Cost(52, 24, 10, 0),
            coat?.Invoke("shin " + leg, knee, ankle, across, shin) ?? Plated("shin " + leg, knee, ankle, across, shin).With(ridges: 2, size: grain * 0.9f, soft: new(0.10f, 0.05f)), 0.95f, stiff: true);
        Thorn("toe " + leg, Slot.Claws, "Foot" + leg, ankle - down * shin * 0.35f, Vector3.Lerp(ankle, toe, 0.55f) + (toe - ankle) with { Y = 0 } * 0.12f, toe, shin * 0.62f, 2, 4, Cost(14, 8, 4, 0), 0.9f, color: claw);
        var back = Geo.Across(new(s, 0.6f, 0), down);
        for (int k = 0; k < thorns; k++)
        {
            var at = Vector3.Lerp(knee, ankle, 0.28f + k * 0.22f);
            Thorn($"thorn {k + 1} {leg}", Slot.Horn, "Lower" + leg, at + back * shin * 0.6f, at + back * shin * 1.6f + down * shin * 0.4f, at + back * shin * (0.9f + 1.6f * _spikes) + down * shin * 1.7f, shin * 0.42f, 1, 4, [6, 0, 0, 0], 0.8f);
        }
        Far("leg " + leg, ["Upper" + leg, "Lower" + leg], [new(joint, thigh * 1.25f, thigh * 1.35f), new(knee, thigh * 1.2f, thigh * 1.3f), new(toe, shin * 0.25f, shin * 0.25f)], across, 3, 8, coat?.Invoke("far leg", joint, toe, across, thigh) ?? Plated("far leg", joint, knee, across, thigh).With(size: 0.4f), bent: true);
        if (leg[0] == 'M') _landmarks["knee " + leg[^1]] = knee;
    }

    /// <summary>A lamp of veined skin with a hull for near and a simpler one for far away.</summary>
    private void Glim(string name, string bone, Vector3 at, Vector3 way, float round, float half, int[] budget, int far)
    {
        way = Geo.Unit(way);
        var light = new Lantern { Middle = at, Axis = -way * half * 1.15f, Radius = round, Light = _look.Light, Hot = _look.Hot, Joint = _look.Joint, Glow = _recipe["glow"], Seed = Own(name) };
        var wide = MathF.Abs(way.X) < 0.8f ? X : Z;
        Hull(name, Slot.Skin, bone, [new(at - way * half * 0.78f, round * 0.56f, round * 0.56f), new(at - way * half * 0.28f, round * 0.95f, round * 0.95f), new(at + way * half * 0.28f, round, round), new(at + way * half * 0.78f, round * 0.50f, round * 0.50f)], wide, 8, 0, budget, light, 1.2f, split: true);
        if (far > 0) Far(name, [bone], [new(at - way * half, round * 0.4f, round * 0.4f), new(at - way * half * 0.2f, round * 1.08f, round * 1.08f), new(at + way * half, round * 0.3f, round * 0.3f)], wide, 4, far, light);
        _landmarks[name] = at + wide * round;
    }

    /// <summary>A plate that lies across a back like a saddle: ribs along its arch from the left to the right.</summary>
    private Part Dome(string name, string bone, Func<float, float, float, float, float, Rib> rib, float z, float half, float top, float rim, float deep, float tilt, float thick, float[] chips, int[] budget, IFinish finish, float density = 1, string[]? bones = null)
    {
        Rib[] arch = [.. Enumerable.Range(0, 9).Select(k =>
        {
            float a = (1 - k / 4f) * 1.42f, side = MathF.Sin(a) / MathF.Sin(1.42f), up = MathF.Pow(MathF.Cos(a), 0.80f);
            float reach = deep * Geo.Lerp(0.55f, 1, MathF.Pow(MathF.Cos(a), 0.45f));
            // Broken from behind: its front edge stays where it is.
            return rib(side * half, rim + (top - rim) * up, z + chips[k] * 0.5f, reach - chips[k] * 0.5f, thick * (1 - 0.25f * MathF.Abs(side)));
        })];
        return Hull(name, Slot.Chitin, bone, arch, Geo.Unit(new(0, -tilt, 1)), 8, 1, budget, finish, density, split: true, bones: bones);
    }
}

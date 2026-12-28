using System.Numerics;

namespace BadMonsters.Core;

/// <summary>A bone from its joint to its end. At rest no bone is turned, so animations turn them in the directions of the body.</summary>
public sealed record Bone(string Name, int Parent, Vector3 Joint, Vector3 End);

public sealed class Skeleton
{
    private readonly List<Bone> _bones = [];
    public IReadOnlyList<Bone> Bones => _bones;
    public int Add(string name, string? parent, Vector3 joint, Vector3 end)
    {
        _bones.Add(new(name, parent is null ? -1 : this[parent], joint, end));
        return _bones.Count - 1;
    }
    public int this[string name] { get { int i = _bones.FindIndex(b => b.Name == name); return i >= 0 ? i : throw new KeyNotFoundException($"There is no bone '{name}'."); } }

    /// <summary>
    /// Every point first follows the closest bone of its zone, then the borders are blurred along the skin. So a finger never
    /// pulls at the thigh it hangs beside.
    /// </summary>
    /// <param name="soft">How often the borders are blurred.</param>
    public Grip[] Hold(Cage cage, IReadOnlyDictionary<string, string[]> zones, int soft)
    {
        int n = cage.Points.Count, m = _bones.Count;
        var allowed = new HashSet<int>[n];
        var near = new HashSet<int>[n];
        for (int i = 0; i < n; i++) (allowed[i], near[i]) = ([], []);
        var bones = cage.Zones.Select(z => zones[z].Select(b => this[b]).ToArray()).ToArray();
        foreach (var q in cage.Quads) for (int i = 0; i < 4; i++)
        {
            foreach (int b in bones[q.Zone]) allowed[q[i]].Add(b);
            near[q[i]].Add(q[(i + 1) % 4]);
            near[q[i]].Add(q[(i + 3) % 4]);
        }
        var weights = new float[n * m];
        for (int i = 0; i < n; i++)
            weights[i * m + allowed[i].Order().MinBy(b => Geo.ToSegment(cage.Points[i], _bones[b].Joint, _bones[b].End))] = 1;
        var next = new float[n * m];
        for (int round = 0; round < soft; round++)
        {
            for (int i = 0; i < n; i++) for (int b = 0; b < m; b++)
            {
                float sum = 0;
                foreach (int k in near[i]) sum += weights[k * m + b];
                next[i * m + b] = weights[i * m + b] * 0.4f + sum / near[i].Count * 0.6f;
            }
            (weights, next) = (next, weights);
        }
        var grips = new Grip[n];
        for (int i = 0; i < n; i++)
        {
            var best = Enumerable.Range(0, m).OrderByDescending(b => weights[i * m + b]).ThenBy(b => b).Take(4).ToArray();
            var w = new Vector4(weights[i * m + best[0]], weights[i * m + best[1]], weights[i * m + best[2]], weights[i * m + best[3]]);
            // What hardly pulls is left out.
            for (int k = 0; k < 4; k++) if (w[k] < 0.02f) w[k] = 0;
            for (int k = 0; k < 4; k++) if (w[k] == 0) best[k] = 0;
            w /= w.X + w.Y + w.Z + w.W;
            grips[i] = new(w, best[0], best[1], best[2], best[3]);
        }
        return grips;
    }
}

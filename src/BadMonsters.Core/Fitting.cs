using System.Numerics;

namespace BadMonsters.Core;

/// <summary>Honest numbers about the texture layout: does it overlap, and how well does a painted texture fit after a slider was moved.</summary>
public static class Fitting
{
    /// <param name="Overlap">Share of the used texture that two places on the monster claim.</param>
    /// <param name="Flipped">Share of the skin that lies upside down in the texture.</param>
    /// <param name="Uneven">Largest stretch, compared with what the piece should have, of 95 % of the skin.</param>
    public sealed record Quality(float Overlap, float Flipped, float Uneven);

    public static Quality Check(Monster monster, int size = 1024)
    {
        var owner = new int[size * size];
        int used = 0, twice = 0, number = 0;
        double area = 0, flipped = 0;
        var stretches = new List<(float Stretch, float Area)>();
        for (int c = 0; c < monster.Dense.Count; c++)
        {
            var mesh = monster.Dense[c];
            for (int f = 0; f < mesh.Triangles; f++)
            {
                number++;
                var (stretch, size3, sign) = Stretch(mesh, f, monster.Layout.PerMetre);
                area += size3;
                if (sign > 0) flipped += size3;
                stretches.Add((stretch, size3));
                Vector2 a = mesh.Uvs[mesh.Places[f * 3]], b = mesh.Uvs[mesh.Places[f * 3 + 1]], d = mesh.Uvs[mesh.Places[f * 3 + 2]];
                // A little smaller, so that neighbours do not count.
                var middle = (a + b + d) / 3;
                Baker.Raster(Vector2.Lerp(a, middle, 0.02f), Vector2.Lerp(b, middle, 0.02f), Vector2.Lerp(d, middle, 0.02f), size, (i, _, _) =>
                {
                    if (owner[i] == 0) { owner[i] = number; used++; } else twice++;
                });
            }
        }
        stretches.Sort();
        double sum = 0;
        float uneven = 1;
        foreach (var (s, a) in stretches) { sum += a; uneven = s; if (sum > area * 0.95) break; }
        return new(twice / (float)Math.Max(used, 1), (float)(flipped / area), uneven);
    }

    /// <summary>The parts with the most stretched skin, with their share of all skin.</summary>
    private static string Uneven(Monster monster)
    {
        double all = 0;
        var parts = new List<(string Name, double Area)>();
        for (int c = 0; c < monster.Dense.Count; c++)
        {
            double bad = 0;
            for (int f = 0; f < monster.Dense[c].Triangles; f++) { var (stretch, area, _) = Stretch(monster.Dense[c], f, monster.Layout.PerMetre); all += area; if (stretch > 1.4f) bad += area; }
            parts.Add((monster.Sculpture.Parts[c].Name, bad));
        }
        return string.Join(", ", parts.OrderByDescending(p => p.Area).Take(6).Where(p => p.Area > all * 0.0005).Select(p => $"{p.Name} {p.Area / all:P1}"));
    }

    /// <summary>How many times longer the longest direction is than the shortest, the area of a triangle, and which side is up in the texture.</summary>
    private static (float Stretch, float Area, float Sign) Stretch(Mesh mesh, int f, float perMetre)
    {
        Vector3 p = mesh.Points[mesh.Corners[f * 3]], b = mesh.Points[mesh.Corners[f * 3 + 1]] - p, c = mesh.Points[mesh.Corners[f * 3 + 2]] - p;
        Vector2 u = mesh.Uvs[mesh.Places[f * 3]], s = (mesh.Uvs[mesh.Places[f * 3 + 1]] - u) / perMetre, t = (mesh.Uvs[mesh.Places[f * 3 + 2]] - u) / perMetre;
        float l = MathF.Max(b.Length(), 1e-7f), x = Vector3.Dot(c, b / l), y = MathF.Max((c - b / l * x).Length(), 1e-7f);
        // The map from the flat triangle to the texture and its two scales.
        Vector2 du = s / l, dv = (t - du * x) / y;
        float sum = du.LengthSquared() + dv.LengthSquared(), det = Geo.Cross(du, dv), root = MathF.Sqrt(MathF.Max(0, sum * sum / 4 - det * det));
        return (MathF.Sqrt((sum / 2 + root) / MathF.Max(sum / 2 - root, 1e-9f)), l * y / 2, det);
    }

    /// <summary>
    /// Compares a changed monster with the take it comes from: how much the skin under each texel was stretched, and how far places
    /// like an eye or a knee wandered in the texture.
    /// </summary>
    public static (float Stretched, string Worst, float Wandered) Compare(Monster original, Monster changed)
    {
        Mesh a = original.Dense[0], b = changed.Dense[0];
        var ratios = new List<(float Ratio, float Area)>();
        float scale = 1;
        for (int f = 0; f < a.Triangles; f++)
        {
            // Diagonals may differ, the corners of the quads do not: compare edges.
            for (int i = 0; i < 1; i++)
            {
                int p = a.Corners[f * 3 + i], q = a.Corners[f * 3 + i + 1];
                float before = Vector3.Distance(a.Points[p], a.Points[q]), after = Vector3.Distance(b.Points[p], b.Points[q]) * scale;
                if (before > 1e-5f && after > 1e-5f) ratios.Add((MathF.Max(before / after, after / before), before * before));
            }
        }
        ratios.Sort();
        double all = ratios.Sum(r => (double)r.Area), sum = 0;
        float stretched = 1;
        foreach (var (r, w) in ratios) { sum += w; stretched = r; if (sum > all * 0.9) break; }
        string worst = "";
        float far = 0;
        foreach (var (name, at) in original.Sculpture.Landmarks)
        {
            // The point that lay there first; measured on the body, because in the texture a seam may run between two neighbours.
            var moved = b.Points[Closest(a, at)] - changed.Sculpture.Landmarks[name];
            float d = MathF.Max(0, moved.Length() - Vector3.Distance(a.Points[Closest(a, at)], at)) * 100;
            if (d > far) (far, worst) = (d, name);
        }
        return (stretched, worst, far);
    }

    private static int Closest(Mesh mesh, Vector3 at)
    {
        int best = 0;
        float near = float.MaxValue;
        for (int i = 0; i < mesh.Points.Length; i++) { float d = Vector3.DistanceSquared(mesh.Points[i], at); if (d < near) (near, best) = (d, i); }
        return best;
    }

    public static IEnumerable<string> Report(Recipe recipe)
    {
        var usual = Monster.Make(Recipe.For(recipe.Body, recipe.Take), 0);
        var q = Check(usual);
        yield return $"{recipe.Take}: {q.Overlap:P2} of the texture overlaps, {q.Flipped:P2} of the skin is upside down, 95 % of it is stretched less than {q.Uneven:0.00} : 1.";
        if (Uneven(usual) is { Length: > 0 } uneven) yield return $"  most of what is stretched more than 1.4 : 1 is on: {uneven}";
        yield return "Skin stretched: how much longer or shorter 90 % of the skin has become at most. Wandered: how far on the body the painting of the worst landmark (an eye, a knee, the navel) lies from where it belongs.";
        foreach (var s in recipe.Family.Sculpted(recipe.Take).Where(s => s.Shape && s.Key != Body.Height))
            foreach (float at in new[] { s.Min, s.Min / 2, s.Max / 2, s.Max })
            {
                var r = Recipe.For(recipe.Body, recipe.Take).With(s.Key, at);
                var (stretched, worst, far) = Compare(usual, Monster.Make(r, 0));
                yield return $"  {s.Key,-10} {at,5:0.0}   stretched {stretched:0.00}x   wandered {far,4:0.0} cm ({worst})";
            }
        // All of them at once is harder than each on its own.
        for (int i = 1; i <= 4; i++)
        {
            var random = Rng.For((ulong)i, "fit");
            var r = Recipe.For(recipe.Body, recipe.Take);
            foreach (var s in recipe.Family.Sculpted(recipe.Take).Where(s => s.Shape && s.Key != Body.Height)) r = r.With(s.Key, random.Value() < 0.5f ? s.Min : s.Max);
            var (stretched, worst, far) = Compare(usual, Monster.Make(r, 0));
            yield return $"  all at their ends, mix {i}   stretched {stretched:0.00}x   wandered {far,4:0.0} cm ({worst})";
        }
    }
}

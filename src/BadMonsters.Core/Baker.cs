using System.Numerics;

namespace BadMonsters.Core;

/// <summary>One texture set. Surface: occlusion in red, roughness in green, metal in blue, as glTF has it. Glow: the light it sends out itself.</summary>
public sealed record Textures(Image Color, Image Normal, Image Surface, Image? Glow = null);

/// <summary>
/// Reads the clay itself, with all its fine relief, into pictures. The clay has no resolution, so nothing has to be made of
/// millions of triangles first.
/// </summary>
public static class Baker
{
    public static Textures Bake(Monster monster, int size)
    {
        var parts = monster.Sculpture.Parts;
        Image color = new(size, size), normal = new(size, size), surface = new(size, size);
        var glow = monster.Sculpture.Glows ? new Image(size, size) : null;
        var done = new bool[size * size];
        for (int c = 0; c < parts.Count; c++)
        {
            var (part, dense) = (parts[c], monster.Dense[c]);
            // Shapes made for far away only stand in the same place as the detailed ones. Neither may shade the other.
            Part[] beside = [.. parts.Where(o => o.Budget[0] > 0 == part.Budget[0] > 0)];
            float world(Vector3 p) { float d = float.MaxValue; foreach (var other in beside) d = MathF.Min(d, (other.Solid ?? other.Skin)(p)); return d; }
            var open = new float[dense.Points.Length];
            Parallel.For(0, open.Length, Work.Options, i => open[i] = Openness(world, dense.Points[i], dense.Normals[i]));
            // Where each texel is on the finely divided skin, and how the skin lies there on the simple one.
            var fine = Draw(dense, size);
            var coarse = Frames(monster, c, size);
            var (offset, crease) = Lift(part, dense, fine, size);
            Parallel.For(0, size, Work.Options, y =>
            {
                for (int x = 0; x < size; x++)
                {
                    int texel = y * size + x;
                    if (fine[texel].Face < 0) continue;
                    var (f, wa, wb) = fine[texel];
                    float wc = 1 - wa - wb;
                    int a = dense.Corners[f * 3], b = dense.Corners[f * 3 + 1], d = dense.Corners[f * 3 + 2];
                    var smooth = Geo.Unit(dense.Normals[a] * wa + dense.Normals[b] * wb + dense.Normals[d] * wc);
                    var p = dense.Points[a] * wa + dense.Points[b] * wb + dense.Points[d] * wc + smooth * offset[texel];
                    var bare = Geo.Unit(Clay.Slope(part.Skin, p, 0.005f));
                    // Behind a lid or a lip the clay may face the other way; what is seen there never does.
                    if (Vector3.Dot(bare, smooth) is var facing && facing < 0.3f) bare = Geo.Unit(bare + smooth * (0.6f - facing));
                    // The broad shade comes from the points, that of narrow creases from here.
                    float light = (open[a] * wa + open[b] * wb + open[d] * wc) * Geo.Lerp(0.55f, 1, crease[texel]);

                    float step = 0.0022f, relief = part.Finish.Relief(p);
                    Vector3 s = Geo.Across(MathF.Abs(bare.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitX, bare), t = Vector3.Cross(bare, s);
                    var n = Geo.Unit(bare - s * ((part.Finish.Relief(p + s * step) - relief) / step) - t * ((part.Finish.Relief(p + t * step) - relief) / step));

                    var (frame, tangent) = coarse[texel];
                    if (frame == default) (frame, tangent) = (smooth, default);
                    if (tangent == default) continue;
                    var up = Vector3.Cross(frame, new Vector3(tangent.X, tangent.Y, tangent.Z)) * tangent.W;
                    var local = new Vector3(Vector3.Dot(n, new(tangent.X, tangent.Y, tangent.Z)), Vector3.Dot(n, up), MathF.Max(Vector3.Dot(n, frame), 0.05f));
                    normal.Set(x, y, Geo.Unit(local) * 0.5f + new Vector3(0.5f));
                    var look = part.Finish.Paint(p, bare, relief, light);
                    color.Set(x, y, look.Color, part.Slot == Slot.Wings ? look.Clear : 0);
                    surface.Set(x, y, new(light, look.Rough, look.Metal));
                    glow?.Set(x, y, look.Color * look.Glow);
                    done[texel] = true;
                }
            });
        }
        Spread(done, size, glow is null ? [color, normal, surface] : [color, normal, surface, glow]);
        return new(color, normal, surface, glow);
    }

    /// <summary>
    /// How far the clay is above the finely divided skin at each texel, and how open the closest surroundings are there. Both are
    /// evened out between neighbours: where the clay jumps from a lip to the gum behind it, single texels would flicker.
    /// </summary>
    private static (float[] Offset, float[] Crease) Lift(Part part, Mesh dense, (int Face, float A, float B)[] fine, int size)
    {
        float[] offset = new float[fine.Length], crease = new float[fine.Length];
        bool deep = part.Slot == Slot.Skin;
        Parallel.For(0, fine.Length, Work.Options, i =>
        {
            var (f, wa, wb) = fine[i];
            if (f < 0) return;
            int a = dense.Corners[f * 3], b = dense.Corners[f * 3 + 1], c = dense.Corners[f * 3 + 2];
            var normal = Geo.Unit(dense.Normals[a] * wa + dense.Normals[b] * wb + dense.Normals[c] * (1 - wa - wb));
            var p = dense.Points[a] * wa + dense.Points[b] * wb + dense.Points[c] * (1 - wa - wb);
            var q = deep ? Outermost(part.Skin, p, normal) : Clay.Settle(part.Skin, p, 2, 0.01f);
            offset[i] = Math.Clamp(Vector3.Dot(q - p, normal), -0.04f, 0.03f);
            crease[i] = deep ? Geo.Clamp01(part.Skin(q + normal * 0.022f) / 0.018f) : 1;
        });
        if (!deep) return (offset, crease);
        int reach = Math.Max(1, size / 512);
        float[] Even(float[] from, bool median)
        {
            var to = new float[from.Length];
            Parallel.For(0, size, Work.Options, y =>
            {
                Span<float> near = stackalloc float[25];
                for (int x = 0; x < size; x++)
                {
                    int i = y * size + x, n = 0;
                    if (fine[i].Face < 0) continue;
                    for (int dy = -2; dy <= 2; dy++) for (int dx = -2; dx <= 2; dx++)
                    {
                        int ox = x + dx * reach / 2, oy = y + dy * reach / 2;
                        if (ox >= 0 && oy >= 0 && ox < size && oy < size && fine[oy * size + ox].Face >= 0) near[n++] = from[oy * size + ox];
                    }
                    var all = near[..n];
                    if (median) { all.Sort(); to[i] = all[n / 2]; }
                    else { float sum = 0; foreach (float v in all) sum += v; to[i] = sum / n; }
                }
            });
            return to;
        }
        return (Even(Even(Even(offset, true), true), false), Even(Even(Even(crease, true), false), false));
    }

    /// <summary>
    /// The clay as it is seen from outside. Where a crease is narrower than the mesh can follow, the closest clay may be a wall
    /// hidden behind a lid or a lip; looking inward from a little above never finds that one.
    /// </summary>
    private static Vector3 Outermost(Func<Vector3, float> skin, Vector3 p, Vector3 normal)
    {
        float up = 0.004f;
        while (up < 0.028f && skin(p + normal * (up + 0.004f)) > 0) up += 0.004f;
        float t = up;
        for (int i = 0; i < 12 && t > -0.04f; i++)
        {
            float d = skin(p + normal * t);
            if (MathF.Abs(d) < 0.0004f) return p + normal * t;
            t -= d * 0.85f;
        }
        return Clay.Settle(skin, p + normal * Math.Clamp(t, -0.04f, 0.03f), 2, 0.02f);
    }

    /// <summary>How much of the sky a point sees, from 0 to 1.</summary>
    private static float Openness(Func<Vector3, float> world, Vector3 p, Vector3 normal)
    {
        const int rays = 24;
        float sum = 0, all = 0;
        Vector3 s = Geo.Across(MathF.Abs(normal.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitX, normal), t = Vector3.Cross(normal, s);
        for (int i = 0; i < rays; i++)
        {
            float z = MathF.Sqrt(1 - (i + 0.5f) / rays), r = MathF.Sqrt(1 - z * z), turn = i * 2.39996f;
            var way = normal * z + s * (MathF.Cos(turn) * r) + t * (MathF.Sin(turn) * r);
            float free = 1;
            for (float at = 0.03f; at < 0.6f; at *= 1.75f) free = MathF.Min(free, Geo.Clamp01(world(p + normal * 0.006f + way * at) / (at * 0.4f)) + at * 0.5f);
            sum += MathF.Min(free, 1);
            all++;
        }
        return sum / all;
    }

    private static (int Face, float A, float B)[] Draw(Mesh mesh, int size)
    {
        var hit = new (int, float, float)[size * size];
        Array.Fill(hit, (-1, 0, 0));
        for (int f = 0; f < mesh.Triangles; f++)
            Raster(mesh.Uvs[mesh.Places[f * 3]], mesh.Uvs[mesh.Places[f * 3 + 1]], mesh.Uvs[mesh.Places[f * 3 + 2]], size, (i, a, b) => hit[i] = (f, a, b));
        return hit;
    }

    /// <summary>Normal and tangent of the closest level that has the part, spread a little over the borders that it cuts short.</summary>
    private static (Vector3 Normal, Vector4 Tangent)[] Frames(Monster monster, int part, int size)
    {
        var frames = new (Vector3, Vector4)[size * size];
        var level = monster.Levels[Array.FindIndex(monster.Sculpture.Parts[part].Budget, b => b > 0)];
        for (int f = 0; f < level.Indices.Length; f += 3)
        {
            Vertex a = level.Vertices[level.Indices[f]], b = level.Vertices[level.Indices[f + 1]], c = level.Vertices[level.Indices[f + 2]];
            Raster(a.Uv, b.Uv, c.Uv, size, (i, u, v) =>
            {
                float w = 1 - u - v;
                var n = Geo.Unit(a.Normal * u + b.Normal * v + c.Normal * w);
                var t = a.Tangent * u + b.Tangent * v + c.Tangent * w;
                frames[i] = (n, new(Geo.Across(new(t.X, t.Y, t.Z), n), a.Tangent.W));
            });
        }
        for (int round = 0; round < size / 128; round++)
        {
            var next = ((Vector3, Vector4)[])frames.Clone();
            Parallel.For(1, size - 1, Work.Options, y =>
            {
                for (int x = 1; x < size - 1; x++)
                {
                    int i = y * size + x;
                    if (frames[i].Item1 != default) continue;
                    foreach (int o in (ReadOnlySpan<int>)[i - 1, i + 1, i - size, i + size]) if (frames[o].Item1 != default) { next[i] = frames[o]; break; }
                }
            });
            frames = next;
        }
        return frames;
    }

    internal static void Raster(Vector2 a, Vector2 b, Vector2 c, int size, Action<int, float, float> hit)
    {
        (a, b, c) = (a * size, b * size, c * size);
        float d = Geo.Cross(b - a, c - a);
        if (MathF.Abs(d) < 1e-9f) return;
        int x0 = Math.Max(0, (int)MathF.Min(a.X, MathF.Min(b.X, c.X))), x1 = Math.Min(size - 1, (int)MathF.Max(a.X, MathF.Max(b.X, c.X)));
        int y0 = Math.Max(0, (int)MathF.Min(a.Y, MathF.Min(b.Y, c.Y))), y1 = Math.Min(size - 1, (int)MathF.Max(a.Y, MathF.Max(b.Y, c.Y)));
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
        {
            var p = new Vector2(x + 0.5f, y + 0.5f);
            float wa = Geo.Cross(b - p, c - p) / d, wb = Geo.Cross(c - p, a - p) / d;
            if (wa >= -1e-4f && wb >= -1e-4f && wa + wb <= 1.0001f) hit(y * size + x, wa, wb);
        }
    }

    /// <summary>Colours run on over the edges of the pieces, so that seams do not show from far away.</summary>
    private static void Spread(bool[] done, int size, params Image[] images)
    {
        for (int round = 0; round < size / 64; round++)
        {
            var next = (bool[])done.Clone();
            Parallel.For(0, size, Work.Options, y =>
            {
                for (int x = 0; x < size; x++)
                {
                    int i = y * size + x;
                    if (done[i]) continue;
                    foreach (var (dx, dy) in (ReadOnlySpan<(int, int)>)[(-1, 0), (1, 0), (0, -1), (0, 1), (-1, -1), (1, -1), (-1, 1), (1, 1)])
                    {
                        int ox = x + dx, oy = y + dy;
                        if (ox < 0 || oy < 0 || ox >= size || oy >= size || !done[oy * size + ox]) continue;
                        foreach (var image in images) image.Pixels.AsSpan((oy * size + ox) * 4, 4).CopyTo(image.Pixels.AsSpan(i * 4, 4));
                        next[i] = true;
                        break;
                    }
                }
            });
            next.CopyTo(done, 0);
        }
        foreach (var image in images)
        {
            long r = 0, g = 0, b = 0, n = 0;
            for (int i = 0; i < done.Length; i++) if (done[i]) { r += image.Pixels[i * 4]; g += image.Pixels[i * 4 + 1]; b += image.Pixels[i * 4 + 2]; n++; }
            n = Math.Max(n, 1);
            for (int i = 0; i < done.Length; i++) if (!done[i]) (image.Pixels[i * 4], image.Pixels[i * 4 + 1], image.Pixels[i * 4 + 2], image.Pixels[i * 4 + 3]) = ((byte)(r / n), (byte)(g / n), (byte)(b / n), 255);
        }
    }
}

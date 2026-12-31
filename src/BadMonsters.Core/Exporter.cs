using System.Numerics;
using System.Text.Json.Nodes;

namespace BadMonsters.Core;

/// <summary>Writes a monster for games: metres, +Y up, facing +Z, origin on the ground between the feet.</summary>
public static class Exporter
{
    /// <summary>The model, its recipe, its textures as pictures, and the empty layout to paint on.</summary>
    /// <param name="separate">A material of its own for each slot. The usual is one for all, which costs one draw call, and another for see-through wings if it has any.</param>
    public static IReadOnlyList<string> Write(Monster monster, string folder, bool separate)
    {
        Directory.CreateDirectory(folder);
        string name = monster.Recipe.FileName;
        var files = new List<string>();
        void Save(string file, byte[] bytes) { string path = Path.Combine(folder, file); File.WriteAllBytes(path, bytes); files.Add(path); }
        Save(name + ".glb", ToGlb(monster, separate));
        Save(name + ".monster.json", System.Text.Encoding.UTF8.GetBytes(monster.Recipe.ToJson()));
        if (monster.Textures is { } t)
        {
            Save(name + "_color.png", t.Color.ToPng(monster.Sculpture.Clear));
            Save(name + "_normal.png", t.Normal.ToPng());
            Save(name + "_surface.png", t.Surface.ToPng());
            if (t.Glow is { } glow) Save(name + "_glow.png", glow.ToPng());
        }
        Save(name + "_uv.png", Template(monster, monster.Textures?.Color.Width ?? 2048).ToPng());
        return files;
    }

    public static byte[] ToGlb(Monster monster, bool separate)
    {
        var glb = new Glb();
        string name = monster.Recipe.FileName;
        (int, int, int, int?)? textures = monster.Textures is { } t ? (glb.Texture("color", t.Color.ToPng(monster.Sculpture.Clear)), glb.Texture("normal", t.Normal.ToPng()), glb.Texture("surface", t.Surface.ToPng()), t.Glow is { } glow ? glb.Texture("glow", glow.ToPng()) : null) : null;
        var slots = monster.Levels.SelectMany(l => l.Runs.Select(r => r.Slot)).Distinct().Order().ToArray();
        var materials = separate ? slots.ToDictionary(s => s, s => glb.Material(s.ToString(), textures, s == Slot.Wings)) : [];
        int all = separate ? 0 : glb.Material("Monster", textures), wings = !separate && monster.Sculpture.Clear ? glb.Material("Wings", textures, true) : 0;

        int fur = monster.Fur.Count > 0 ? glb.Fur(glb.Texture("fur", Fur.Picture.ToPng(true)), Fur.Wind(monster.Recipe)) : 0;

        float scale = monster.Sculpture.Scale;
        var bones = monster.Sculpture.Skeleton.Bones;
        var about = new JsonObject { ["recipe"] = JsonNode.Parse(monster.Recipe.ToJson()), ["slots"] = new JsonArray([.. slots.Select(s => (JsonNode)s.ToString())]) };
        // Whatever flies has its origin on the ground below it: this is how high the middle of its body hangs above that.
        if (monster.Sculpture.Middle is { } middle) about["middle"] = MathF.Round(middle * scale, 3);
        // Whatever swims has the same origin there as on land: this is how far above it the water has to be for it to float.
        if (monster.Sculpture.Waterline is { } water) about["waterline"] = MathF.Round(water * scale, 3);
        int root = glb.Node(name, null, extras: about);
        var nodes = new int[bones.Count];
        for (int i = 0; i < nodes.Length; i++)
        {
            var b = bones[i];
            nodes[i] = glb.Node(b.Name, b.Parent < 0 ? root : nodes[b.Parent], (b.Joint - (b.Parent < 0 ? default : bones[b.Parent].Joint)) * scale);
        }
        int skin = glb.Skin("Skeleton", nodes, [.. bones.Select(b => b.Joint * scale)]);
        for (int l = 0; l < monster.Levels.Count; l++)
        {
            var level = monster.Levels[l];
            var primitives = separate ? level.Runs.Select(r => (level.Indices[r.First..(r.First + r.Count)], materials[r.Slot])) : level.Solid < level.Indices.Length ? [(level.Indices[..level.Solid], all), (level.Indices[level.Solid..], wings)] : [(level.Indices, all)];
            glb.Node($"LOD{l}", root, mesh: glb.Mesh($"{name}_LOD{l}", level.Vertices, primitives, l < monster.Fur.Count ? (monster.Fur[l], fur) : null), skin: skin, extras: new JsonObject { ["maxDistance"] = MathF.Round(level.Until, 1) });
        }
        // Bones that change their size in any clip have it written in all, so none stays small when a game breaks one off.
        int[] swelling = [.. Enumerable.Range(0, nodes.Length).Where(b => monster.Clips.Any(c => c.Frames.Any(f => f.Sizes is { } s && s[b] != 1)))];
        foreach (var c in monster.Clips)
        {
            // A loop ends with its first frame again, one frame later.
            Frame[] frames = c.Loop ? [.. c.Frames, c.Frames[0]] : c.Frames;
            var turns = new Quaternion[bones.Count][];
            for (int b = 0; b < turns.Length; b++)
            {
                turns[b] = [.. frames.Select(f => f.Turns[b])];
                for (int i = 1; i < frames.Length; i++) if (Quaternion.Dot(turns[b][i - 1], turns[b][i]) < 0) turns[b][i] = Quaternion.Negate(turns[b][i]);
            }
            var rest = (bones[c.Mover].Joint - bones[bones[c.Mover].Parent].Joint) * scale;
            var extras = new JsonObject { ["loop"] = c.Loop, ["speed"] = MathF.Round(c.Speed, 4) };
            if (c.Contact is { } hit) extras["contact"] = MathF.Round(hit, 3);
            if (c.Speed > 0) extras["heading"] = MathF.Round(c.Heading);
            if (c.Climb > 0) extras["climb"] = MathF.Round(c.Climb, 3);
            if (c.Turn != 0) extras["turn"] = MathF.Round(c.Turn, 2);
            if (c.Digs) extras["digs"] = true;
            if (c.Swims) extras["swims"] = true;
            glb.Animation(c.FileName, [.. frames.Select((_, i) => c.Time(i))], turns.Select((t, b) => (nodes[b], t)), [(nodes[c.Mover], [.. frames.Select(f => rest + f.Shift)])],
                swelling.Select(b => (nodes[b], frames.Select(f => new Vector3(f.Sizes?[b] ?? 1)).ToArray())), extras);
        }
        return glb.Build();
    }

    /// <summary>The empty layout for painting: every piece in its own pale colour, with the edges of the closest level drawn in.</summary>
    public static Image Template(Monster monster, int size)
    {
        var image = new Image(size, size);
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) image.Set(x, y, new(0.13f, 0.14f, 0.15f));
        for (int c = 0; c < monster.Dense.Count; c++)
        {
            var mesh = monster.Dense[c];
            for (int f = 0; f < mesh.Triangles; f++)
            {
                // Light and shade of the body, so that one sees what one paints on.
                float A(int i) => mesh.Normals[mesh.Corners[f * 3 + i]].Y * 0.18f + mesh.Normals[mesh.Corners[f * 3 + i]].Z * 0.10f + 0.62f;
                var tint = monster.Sculpture.Parts[c].Slot switch { Slot.Skin => new Vector3(0.98f, 0.92f, 0.84f), Slot.Eyes => new(0.7f, 0.85f, 1f), _ => new(1f, 0.95f, 0.6f) };
                Baker.Raster(mesh.Uvs[mesh.Places[f * 3]], mesh.Uvs[mesh.Places[f * 3 + 1]], mesh.Uvs[mesh.Places[f * 3 + 2]], size, (i, u, v) => image.Set(i % size, i / size, tint * (A(0) * u + A(1) * v + A(2) * (1 - u - v))));
            }
        }
        var level = monster.Levels[0];
        for (int i = 0; i < level.Indices.Length; i++)
        {
            Vector2 a = level.Vertices[level.Indices[i]].Uv * size, b = level.Vertices[level.Indices[i % 3 == 2 ? i - 2 : i + 1]].Uv * size;
            int steps = (int)Vector2.Distance(a, b) + 1;
            for (int s = 0; s <= steps; s++) { var p = Vector2.Lerp(a, b, s / (float)steps); image.Set(Math.Clamp((int)p.X, 0, size - 1), Math.Clamp((int)p.Y, 0, size - 1), new(0.20f, 0.27f, 0.33f)); }
        }
        return image;
    }
}

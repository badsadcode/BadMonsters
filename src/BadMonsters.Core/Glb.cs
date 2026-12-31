using System.Buffers.Binary;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;

namespace BadMonsters.Core;

/// <summary>Puts together one binary glTF 2.0 file, without extensions.</summary>
internal sealed class Glb
{
    private const int Float = 5126, Byte = 5121, Short = 5123, Int = 5125, VertexData = 34962, IndexData = 34963;
    private readonly MemoryStream _data = new();
    private readonly JsonArray _nodes = [], _meshes = [], _materials = [], _textures = [], _images = [], _accessors = [], _views = [], _roots = [], _skins = [], _animations = [];

    public int Texture(string name, byte[] png)
    {
        _images.Add(new JsonObject { ["name"] = name, ["mimeType"] = "image/png", ["bufferView"] = View(png, null) });
        _textures.Add(new JsonObject { ["sampler"] = 0, ["source"] = _images.Count - 1 });
        return _textures.Count - 1;
    }

    /// <summary>A material, plain grey-brown if there are no textures.</summary>
    /// <param name="clear">See-through as far as the alpha of its colours says.</param>
    public int Material(string name, (int Color, int Normal, int Surface, int? Glow)? textures, bool clear = false)
    {
        static JsonObject At(int i) => new() { ["index"] = i };
        var material = new JsonObject { ["name"] = name };
        if (textures is { } t)
        {
            material["pbrMetallicRoughness"] = new JsonObject { ["baseColorTexture"] = At(t.Color), ["metallicRoughnessTexture"] = At(t.Surface) };
            material["normalTexture"] = At(t.Normal);
            material["occlusionTexture"] = At(t.Surface);
            if (t.Glow is { } glow) (material["emissiveTexture"], material["emissiveFactor"]) = (At(glow), new JsonArray(1, 1, 1));
        }
        else material["pbrMetallicRoughness"] = new JsonObject { ["baseColorFactor"] = new JsonArray(0.4, 0.36, 0.32, 1), ["metallicFactor"] = 0, ["roughnessFactor"] = 0.8 };
        if (clear) material["alphaMode"] = "BLEND";
        _materials.Add(material);
        return _materials.Count - 1;
    }

    /// <summary>Hair that is cut out of its picture, seen from both sides, in the colours of its vertices.</summary>
    public int Fur(int picture, float wind)
    {
        _materials.Add(new JsonObject { ["name"] = "Fur", ["pbrMetallicRoughness"] = new JsonObject { ["baseColorTexture"] = new JsonObject { ["index"] = picture }, ["metallicFactor"] = 0, ["roughnessFactor"] = 0.75 }, ["alphaMode"] = "MASK", ["alphaCutoff"] = 0.4, ["doubleSided"] = true, ["extras"] = new JsonObject { ["wind"] = wind } });
        return _materials.Count - 1;
    }

    /// <summary>One mesh that a skeleton moves, with a primitive for each material.</summary>
    public int Mesh(string name, Vertex[] vertices, IEnumerable<(int[] Indices, int Material)> primitives, (Level Level, int Material)? fur = null)
    {
        var list = new JsonArray();
        Add(vertices, primitives, false);
        if (fur is { } hair) Add(hair.Level.Vertices, [(hair.Level.Indices, hair.Material)], true);
        _meshes.Add(new JsonObject { ["name"] = name, ["primitives"] = list });
        return _meshes.Count - 1;

        void Add(Vertex[] vertices, IEnumerable<(int[] Indices, int Material)> primitives, bool colored)
        {
        int n = vertices.Length, position = Accessor<Vector3>([.. vertices.Select(v => v.Position)], Float, n, "VEC3", VertexData);
        _accessors[position]!["min"] = Numbers(vertices.Select(v => v.Position).Aggregate(Vector3.Min));
        _accessors[position]!["max"] = Numbers(vertices.Select(v => v.Position).Aggregate(Vector3.Max));
        int normal = Accessor<Vector3>([.. vertices.Select(v => v.Normal)], Float, n, "VEC3", VertexData), tangent = Accessor<Vector4>([.. vertices.Select(v => v.Tangent)], Float, n, "VEC4", VertexData);
        int uv = Accessor<Vector2>([.. vertices.Select(v => v.Uv)], Float, n, "VEC2", VertexData);
        int joints = Accessor<uint>([.. vertices.Select(v => (uint)(v.Bone0 | v.Bone1 << 8 | v.Bone2 << 16 | v.Bone3 << 24))], Byte, n, "VEC4", VertexData);
        int weights = Accessor<Vector4>([.. vertices.Select(v => v.Weights)], Float, n, "VEC4", VertexData);
        int? color = colored ? Accessor<Vector3>([.. vertices.Select(v => v.Color)], Float, n, "VEC3", VertexData) : null;
        int? sway = colored ? Accessor<Vector2>([.. vertices.Select(v => v.Sway)], Float, n, "VEC2", VertexData) : null;
        foreach (var (indices, material) in primitives)
        {
            int index = n <= ushort.MaxValue ? Accessor<ushort>([.. indices.Select(i => (ushort)i)], Short, indices.Length, "SCALAR", IndexData) : Accessor<int>(indices, Int, indices.Length, "SCALAR", IndexData);
            var attributes = new JsonObject { ["POSITION"] = position, ["NORMAL"] = normal, ["TANGENT"] = tangent, ["TEXCOORD_0"] = uv, ["JOINTS_0"] = joints, ["WEIGHTS_0"] = weights };
            if (color is { } c) attributes["COLOR_0"] = c;
            if (sway is { } s) attributes["TEXCOORD_1"] = s;
            list.Add(new JsonObject { ["attributes"] = attributes, ["indices"] = index, ["material"] = material });
        }
        }
    }

    /// <summary>The skeleton as a skin. No bone is turned at rest, so undoing one is only a step back.</summary>
    public int Skin(string name, IReadOnlyList<int> nodes, IReadOnlyList<Vector3> joints)
    {
        int inverse = Accessor<Matrix4x4>([.. joints.Select(j => Matrix4x4.CreateTranslation(-j))], Float, joints.Count, "MAT4", null);
        _skins.Add(new JsonObject { ["name"] = name, ["joints"] = new JsonArray([.. nodes.Select(n => (JsonNode)n)]), ["skeleton"] = nodes[0], ["inverseBindMatrices"] = inverse });
        return _skins.Count - 1;
    }

    /// <summary>A movement: when, and for each bone how it is turned, and for some where it is.</summary>
    public void Animation(string name, float[] times, IEnumerable<(int Node, Quaternion[] Turns)> turns, IEnumerable<(int Node, Vector3[] Places)> places, IEnumerable<(int Node, Vector3[] Sizes)> sizes, JsonObject extras)
    {
        int all = Times(times), first = Times([times[0]]);
        JsonArray samplers = [], channels = [];
        foreach (var (node, v) in places) Track(node, "translation", v, "VEC3");
        foreach (var (node, v) in turns) Track(node, "rotation", v, "VEC4");
        foreach (var (node, v) in sizes) Track(node, "scale", v, "VEC3");
        _animations.Add(new JsonObject { ["name"] = name, ["channels"] = channels, ["samplers"] = samplers, ["extras"] = extras });

        int Times(float[] t)
        {
            int a = Accessor(t, Float, t.Length, "SCALAR", null);
            (_accessors[a]!["min"], _accessors[a]!["max"]) = (new JsonArray(t.Min()), new JsonArray(t.Max()));
            return a;
        }
        void Track<T>(int node, string path, T[] v, string type) where T : unmanaged, IEquatable<T>
        {
            // What never moves needs one key only.
            bool still = v.All(x => x.Equals(v[0]));
            samplers.Add(new JsonObject { ["input"] = still ? first : all, ["output"] = Accessor(still ? v[..1] : v, Float, still ? 1 : v.Length, type, null), ["interpolation"] = "LINEAR" });
            channels.Add(new JsonObject { ["sampler"] = samplers.Count - 1, ["target"] = new JsonObject { ["node"] = node, ["path"] = path } });
        }
    }

    public int Node(string name, int? parent, Vector3 at = default, int? mesh = null, int? skin = null, JsonObject? extras = null)
    {
        var node = new JsonObject { ["name"] = name };
        if (mesh is { } m) node["mesh"] = m;
        if (skin is { } s) node["skin"] = s;
        if (at != default) node["translation"] = Numbers(at);
        if (extras is not null) node["extras"] = extras;
        _nodes.Add(node);
        int id = _nodes.Count - 1;
        if (parent is not { } p) { _roots.Add(id); return id; }
        if (_nodes[p]!["children"] is not JsonArray children) _nodes[p]!["children"] = children = [];
        children.Add(id);
        return id;
    }

    public byte[] Build()
    {
        Pad(_data, 0);
        var root = new JsonObject { ["asset"] = new JsonObject { ["version"] = "2.0", ["generator"] = "BadMonsters" }, ["scene"] = 0, ["scenes"] = new JsonArray(new JsonObject { ["nodes"] = _roots }) };
        foreach (var (name, list) in new[] { ("nodes", _nodes), ("meshes", _meshes), ("skins", _skins), ("animations", _animations), ("materials", _materials), ("textures", _textures), ("images", _images), ("accessors", _accessors), ("bufferViews", _views) })
            if (list.Count > 0) root[name] = list;
        if (_textures.Count > 0) root["samplers"] = new JsonArray(new JsonObject { ["magFilter"] = 9729, ["minFilter"] = 9987, ["wrapS"] = 10497, ["wrapT"] = 10497 });
        root["buffers"] = new JsonArray(new JsonObject { ["byteLength"] = _data.Length });

        using var json = new MemoryStream();
        json.Write(Encoding.UTF8.GetBytes(root.ToJsonString()));
        Pad(json, (byte)' ');
        using var file = new MemoryStream();
        Words(0x46546C67, 2, (uint)(28 + json.Length + _data.Length), (uint)json.Length, 0x4E4F534A);
        json.WriteTo(file);
        Words((uint)_data.Length, 0x004E4942);
        _data.WriteTo(file);
        return file.ToArray();

        void Words(params uint[] words)
        {
            var bytes = new byte[words.Length * 4];
            for (int i = 0; i < words.Length; i++) BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(i * 4), words[i]);
            file.Write(bytes);
        }
    }

    private static JsonArray Numbers(Vector3 v) => new(v.X, v.Y, v.Z);

    private int Accessor<T>(T[] values, int component, int count, string type, int? target) where T : unmanaged
    {
        _accessors.Add(new JsonObject { ["bufferView"] = View(MemoryMarshal.AsBytes<T>(values).ToArray(), target), ["componentType"] = component, ["count"] = count, ["type"] = type });
        return _accessors.Count - 1;
    }

    private int View(byte[] bytes, int? target)
    {
        Pad(_data, 0);
        var view = new JsonObject { ["buffer"] = 0, ["byteOffset"] = _data.Length, ["byteLength"] = bytes.Length };
        if (target is { } t) view["target"] = t;
        _data.Write(bytes);
        _views.Add(view);
        return _views.Count - 1;
    }

    private static void Pad(MemoryStream stream, byte with) { while (stream.Length % 4 != 0) stream.WriteByte(with); }
}

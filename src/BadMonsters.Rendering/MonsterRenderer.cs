using System.Numerics;
using BadMonsters.Core;
using Silk.NET.OpenGL;
using CoreImage = BadMonsters.Core.Image;
using Vertex = BadMonsters.Core.Vertex;

namespace BadMonsters.Rendering;

/// <summary>Draws monsters with the look of a plain glTF material, a shadow map and 4x MSAA. Works on GL 3.3 and GLES 3.0.</summary>
public sealed unsafe class MonsterRenderer : IDisposable
{
    private const int ShadowSize = 2048;
    private static readonly Vector3 Sun = Vector3.Normalize(new Vector3(-0.55f, 0.75f, 0.60f));

    private sealed record Gpu(uint Vao, uint Lines, uint[] Buffers, int Count);
    private sealed record Pictures(uint Color, uint Normal, uint Surface, uint Glow);

    private readonly GL _gl;
    private readonly bool _es;
    private readonly uint _things, _depth, _plane, _shadowMap, _shadowTarget;
    private readonly Dictionary<(uint, string), int> _uniforms = [];
    private readonly Dictionary<Level, Gpu> _meshes = [];
    private readonly Dictionary<Textures, Pictures> _pictures = [];
    private readonly Gpu _ground;
    private IReadOnlyList<Thing> _scene = [];
    private uint _hair;
    private uint _msaa, _msaaColor, _msaaDepth;
    private (int, int) _size;

    public MonsterRenderer(Func<string, nint> getProcAddress, bool es)
    {
        _gl = GL.GetApi(getProcAddress);
        _es = es;
        _things = Program(Shaders.Vertex, Shaders.Fragment);
        _depth = Program(Shaders.Vertex, Shaders.Depth);
        _plane = Program(Shaders.Vertex, Shaders.Ground);

        _shadowMap = _gl.GenTexture();
        _gl.BindTexture(TextureTarget.Texture2D, _shadowMap);
        _gl.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.DepthComponent24, ShadowSize, ShadowSize, 0, PixelFormat.DepthComponent, PixelType.UnsignedInt, null);
        Parameter(TextureParameterName.TextureMinFilter, GLEnum.Linear);
        Parameter(TextureParameterName.TextureMagFilter, GLEnum.Linear);
        Parameter(TextureParameterName.TextureWrapS, GLEnum.ClampToEdge);
        Parameter(TextureParameterName.TextureWrapT, GLEnum.ClampToEdge);
        Parameter(TextureParameterName.TextureCompareMode, GLEnum.CompareRefToTexture);
        Parameter(TextureParameterName.TextureCompareFunc, GLEnum.Lequal);
        _shadowTarget = _gl.GenFramebuffer();
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, _shadowTarget);
        _gl.FramebufferTexture2D(FramebufferTarget.Framebuffer, FramebufferAttachment.DepthAttachment, TextureTarget.Texture2D, _shadowMap, 0);
        var none = GLEnum.None;
        _gl.DrawBuffers(1, &none);
        _gl.ReadBuffer(ReadBufferMode.None);
        CheckTarget();

        _ground = Create([.. new[] { new Vector3(-1, 0, 1), new(1, 0, 1), new(1, 0, -1), new(-1, 0, -1) }.Select(p => new Vertex { Position = p, Normal = Vector3.UnitY })], [0, 1, 2, 0, 2, 3]);
    }

    /// <summary>What to draw from now on. What stays keeps its buffers.</summary>
    public void Show(IReadOnlyList<Thing> scene)
    {
        _scene = scene;
        var used = scene.SelectMany(t => new[] { t.Level, t.Fur }).OfType<Level>().ToHashSet();
        foreach (var key in _meshes.Keys.Where(k => !used.Contains(k)).ToList()) { Delete(_meshes[key]); _meshes.Remove(key); }
        var pictures = scene.Select(t => t.Textures).ToHashSet();
        foreach (var key in _pictures.Keys.Where(k => !pictures.Contains(k)).ToList()) { Delete(_pictures[key]); _pictures.Remove(key); }
    }

    public FrameStats Render(View v)
    {
        // Everything a frame needs is uploaded first, because that changes the bindings.
        var draws = new List<(Gpu Mesh, Matrix4x4 Model, Pictures? Pictures, Matrix4x4[]? Bones, Thing? Fur, int Solid)>();
        Vector3 min = new(float.MaxValue), max = new(float.MinValue);
        int triangles = 0;
        foreach (var thing in _scene)
        {
            (min, max) = (Vector3.Min(min, thing.Min), Vector3.Max(max, thing.Max));
            if (!_meshes.TryGetValue(thing.Level, out var mesh)) _meshes[thing.Level] = mesh = Create(thing.Level.Vertices, thing.Level.Indices);
            draws.Add((mesh, thing.Place, thing.Textures is { } t ? Load(t) : null, thing.Bones, null, thing.Level.Solid));
            triangles += mesh.Count / 3;
            if (thing.Fur is not { Indices.Length: > 0 } fur || v.Mode == ViewMode.Checker) continue;
            if (_hair == 0) _hair = Texture(Fur.Picture, true);
            if (!_meshes.TryGetValue(fur, out var hair)) _meshes[fur] = hair = Create(fur.Vertices, fur.Indices);
            draws.Add((hair, thing.Place, thing.Textures is null ? null : draws[^1].Pictures, thing.Bones, thing, hair.Count));
            triangles += hair.Count / 3;
        }
        if (_scene.Count == 0) (min, max) = (default, default);
        var centre = (min + max) / 2;
        float reach = MathF.Max(Vector3.Distance(min, max) / 2 * 1.35f, 0.1f);
        EnsureTarget(v.Width, v.Height);
        Reset();

        var light = Matrix4x4.CreateLookAt(centre + Sun * reach * 3, centre, Vector3.UnitY) * Matrix4x4.CreateOrthographic(reach * 2, reach * 2, 0.01f, reach * 6);
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, _shadowTarget);
        _gl.Viewport(0, 0, ShadowSize, ShadowSize);
        _gl.Clear(ClearBufferMask.DepthBufferBit);
        _gl.UseProgram(_depth);
        Set(_depth, "uViewProjection", light);
        _gl.Disable(EnableCap.CullFace);
        _gl.Enable(EnableCap.PolygonOffsetFill);
        _gl.PolygonOffset(1.5f, 3);
        Bind(0, _hair); Set(_depth, "uColor", 0);
        // What one sees through casts no shadow.
        foreach (var (mesh, model, _, bones, fur, solid) in draws) { Set(_depth, "uFur", fur is null ? 0 : 1); Swing(_depth, fur); Set(_depth, "uModel", model); Pose(_depth, bones); Draw(mesh.Vao, PrimitiveType.Triangles, solid); }
        _gl.Disable(EnableCap.PolygonOffsetFill);
        _gl.Enable(EnableCap.CullFace);

        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, _msaa);
        _gl.Viewport(0, 0, (uint)v.Width, (uint)v.Height);
        float dim = MathF.Pow(v.Day, 1 / 2.2f);
        _gl.ClearColor(v.Background.X * dim, v.Background.Y * dim, v.Background.Z * dim, 1);
        _gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        var projection = v.Camera * v.Projection;
        Bind(4, _shadowMap);
        if (v.Mode != ViewMode.Wireframe)
        {
            Use(_plane);
            Set(_plane, "uBackground", v.Background); Set(_plane, "uCentre", centre with { Y = 0 }); Set(_plane, "uReach", reach * 3);
            Set(_plane, "uGrid", v.Travel is null ? 0 : 1); var way = v.Travel ?? default; Set(_plane, "uTravel", new Vector3(way.X % 1, way.Y, way.Z % 1)); Set(_plane, "uPosed", 0);
            Set(_plane, "uModel", Matrix4x4.CreateScale(MathF.Max(60, reach * 8)) * Matrix4x4.CreateTranslation(0, -0.0005f, 0));
            Draw(_ground.Vao, PrimitiveType.Triangles, _ground.Count);
        }
        Use(_things);
        Set(_things, "uColor", 0); Set(_things, "uNormal", 1); Set(_things, "uSurface", 2); Set(_things, "uGlow", 3);
        foreach (var draw in draws) Show(draw, false);
        // See-through things go over everything else.
        foreach (var draw in draws) if (draw.Solid < draw.Mesh.Count && v.Mode != ViewMode.Wireframe) Show(draw, true);

        void Show((Gpu Mesh, Matrix4x4 Model, Pictures? Pictures, Matrix4x4[]? Bones, Thing? Fur, int Solid) draw, bool last)
        {
            var (mesh, model, pictures, bones, fur, solid) = draw;
            bool clear = last && pictures is not null && v.Mode == ViewMode.Textured;
            Set(_things, "uClear", clear ? 1 : 0);
            if (clear) { _gl.Enable(EnableCap.Blend); _gl.BlendFuncSeparate(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha, BlendingFactor.One, BlendingFactor.OneMinusSrcAlpha); _gl.DepthMask(false); }
            if (pictures is not null) { Bind(0, pictures.Color); Bind(1, pictures.Normal); Bind(2, pictures.Surface); if (pictures.Glow != 0) Bind(3, pictures.Glow); }
            // Cut out as softly as the smoothing of the edges allows.
            if (fur is not null) { Bind(0, _hair); _gl.Disable(EnableCap.CullFace); _gl.Enable(EnableCap.SampleAlphaToCoverage); }
            Set(_things, "uFur", fur is null ? 0 : v.Mode == ViewMode.Textured && pictures is not null ? 1 : 2);
            Set(_things, "uGlows", pictures is { Glow: not 0 } && fur is null ? 1 : 0);
            // 0 textured, 1 one flat colour, 2 shape without textures, 3 checker, 4 textured in grey
            Set(_things, "uMode", v.Mode switch { ViewMode.Wireframe => 1, ViewMode.Checker when mesh.Count > 0 => pictures is null && draws.Count > 1 ? 2 : 3, ViewMode.Clay => pictures is null ? 2 : 4, _ => pictures is null || fur is not null ? 2 : 0 });
            Set(_things, "uTint", v.Mode == ViewMode.Wireframe ? new Vector3(0.93f, 0.72f, 0.36f) : new Vector3(0.20f, 0.19f, 0.18f));
            Set(_things, "uModel", model);
            Pose(_things, bones);
            Swing(_things, fur);
            if (v.Mode == ViewMode.Wireframe) Draw(mesh.Lines, PrimitiveType.Lines, mesh.Count * 2); else if (last) Draw(mesh.Vao, PrimitiveType.Triangles, mesh.Count - solid, solid); else Draw(mesh.Vao, PrimitiveType.Triangles, solid);
            if (clear) { _gl.Disable(EnableCap.Blend); _gl.DepthMask(true); }
            if (fur is not null) { _gl.Enable(EnableCap.CullFace); _gl.Disable(EnableCap.SampleAlphaToCoverage); }
        }

        _gl.BindFramebuffer(FramebufferTarget.ReadFramebuffer, _msaa);
        _gl.BindFramebuffer(FramebufferTarget.DrawFramebuffer, v.Framebuffer);
        _gl.BlitFramebuffer(0, 0, v.Width, v.Height, 0, 0, v.Width, v.Height, ClearBufferMask.ColorBufferBit, BlitFramebufferFilter.Nearest);
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, v.Framebuffer);
        _gl.BindVertexArray(0);
        _gl.UseProgram(0);
        var error = _gl.GetError();
        if (error != GLEnum.NoError) throw new InvalidOperationException($"OpenGL error {error} while drawing.");
        return new(triangles, draws.Count);

        void Use(uint program)
        {
            _gl.UseProgram(program);
            Set(program, "uViewProjection", projection); Set(program, "uLight", light); Set(program, "uSun", Sun); Set(program, "uEye", v.Eye);
            Set(program, "uTexel", reach * 2 / ShadowSize); Set(program, "uShadow", 4); Set(program, "uDay", v.Day);
        }
    }

    // ---------------------------------------------------------------- the API underneath

    private void Draw(uint vao, PrimitiveType kind, int count, int from = 0) { _gl.BindVertexArray(vao); _gl.DrawElements(kind, (uint)count, DrawElementsType.UnsignedInt, (void*)(from * sizeof(int))); }

    // Avalonia shares its context, so nothing about the state can be taken for granted.
    private void Reset()
    {
        foreach (var cap in new[] { EnableCap.ScissorTest, EnableCap.StencilTest, EnableCap.Blend }) _gl.Disable(cap);
        _gl.Enable(EnableCap.DepthTest); _gl.DepthFunc(DepthFunction.Lequal); _gl.DepthMask(true); _gl.ColorMask(true, true, true, true);
        _gl.Enable(EnableCap.CullFace); _gl.CullFace(TriangleFace.Back); _gl.FrontFace(FrontFaceDirection.Ccw);
        for (uint unit = 0; unit < 5; unit++) _gl.BindSampler(unit, 0);
    }

    private Gpu Create(Vertex[] vertices, int[] indices)
    {
        var lines = new int[indices.Length * 2];
        for (int i = 0; i < indices.Length; i++) { lines[i * 2] = indices[i]; lines[i * 2 + 1] = indices[i % 3 == 2 ? i - 2 : i + 1]; }
        uint v = Buffer(BufferTargetARB.ArrayBuffer, vertices), a = Buffer(BufferTargetARB.ElementArrayBuffer, indices), b = Buffer(BufferTargetARB.ElementArrayBuffer, lines);
        return new(Vao(v, a), Vao(v, b), [v, a, b], indices.Length);
    }

    private uint Vao(uint vertices, uint indices)
    {
        uint vao = _gl.GenVertexArray();
        _gl.BindVertexArray(vao);
        _gl.BindBuffer(BufferTargetARB.ArrayBuffer, vertices);
        for (uint i = 0; i < 8; i++) _gl.EnableVertexAttribArray(i);
        uint stride = (uint)sizeof(Vertex);
        _gl.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, stride, (void*)0);
        _gl.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, stride, (void*)12);
        _gl.VertexAttribPointer(2, 4, VertexAttribPointerType.Float, false, stride, (void*)24);
        _gl.VertexAttribPointer(3, 2, VertexAttribPointerType.Float, false, stride, (void*)40);
        _gl.VertexAttribPointer(4, 4, VertexAttribPointerType.Float, false, stride, (void*)48);
        _gl.VertexAttribIPointer(5, 4, VertexAttribIType.UnsignedShort, stride, (void*)64);
        _gl.VertexAttribPointer(6, 3, VertexAttribPointerType.Float, false, stride, (void*)72);
        _gl.VertexAttribPointer(7, 2, VertexAttribPointerType.Float, false, stride, (void*)84);
        _gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, indices);
        _gl.BindVertexArray(0);
        return vao;
    }

    private uint Buffer<T>(BufferTargetARB target, T[] data) where T : unmanaged
    {
        _gl.BindVertexArray(0);
        uint buffer = _gl.GenBuffer();
        _gl.BindBuffer(target, buffer);
        fixed (T* p = data) _gl.BufferData(target, (nuint)(data.Length * sizeof(T)), p, BufferUsageARB.StaticDraw);
        return buffer;
    }

    private Pictures Load(Textures t)
    {
        if (_pictures.TryGetValue(t, out var known)) return known;
        return _pictures[t] = new(Texture(t.Color, true), Texture(t.Normal, false), Texture(t.Surface, false), t.Glow is { } glow ? Texture(glow, true) : 0);
    }

    private void Delete(Pictures p) { _gl.DeleteTexture(p.Color); _gl.DeleteTexture(p.Normal); _gl.DeleteTexture(p.Surface); if (p.Glow != 0) _gl.DeleteTexture(p.Glow); }

    private uint Texture(CoreImage image, bool color)
    {
        uint texture = _gl.GenTexture();
        _gl.ActiveTexture(TextureUnit.Texture0);
        _gl.BindTexture(TextureTarget.Texture2D, texture);
        fixed (byte* p = image.Pixels) _gl.TexImage2D(TextureTarget.Texture2D, 0, color ? InternalFormat.Srgb8Alpha8 : InternalFormat.Rgba8, (uint)image.Width, (uint)image.Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, p);
        _gl.GenerateMipmap(TextureTarget.Texture2D);
        Parameter(TextureParameterName.TextureMinFilter, GLEnum.LinearMipmapLinear);
        Parameter(TextureParameterName.TextureMagFilter, GLEnum.Linear);
        Parameter(TextureParameterName.TextureWrapS, GLEnum.Repeat);
        Parameter(TextureParameterName.TextureWrapT, GLEnum.ClampToEdge);
        _gl.TexParameter(TextureTarget.Texture2D, (TextureParameterName)0x84FE, 8f); // anisotropy, which not every GLES driver knows
        _gl.GetError();
        return texture;
    }

    private void Bind(int unit, uint texture) { _gl.ActiveTexture(TextureUnit.Texture0 + unit); _gl.BindTexture(TextureTarget.Texture2D, texture); }
    private void Parameter(TextureParameterName name, GLEnum value) => _gl.TexParameter(TextureTarget.Texture2D, name, (int)value);

    private void EnsureTarget(int width, int height)
    {
        if (_size == (width, height)) return;
        ReleaseTarget();
        _size = (width, height);
        _msaaColor = Storage(InternalFormat.Rgba8);
        _msaaDepth = Storage(InternalFormat.DepthComponent24);
        _msaa = _gl.GenFramebuffer();
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, _msaa);
        _gl.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0, RenderbufferTarget.Renderbuffer, _msaaColor);
        _gl.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, FramebufferAttachment.DepthAttachment, RenderbufferTarget.Renderbuffer, _msaaDepth);
        CheckTarget();

        uint Storage(InternalFormat format)
        {
            uint buffer = _gl.GenRenderbuffer();
            _gl.BindRenderbuffer(RenderbufferTarget.Renderbuffer, buffer);
            _gl.RenderbufferStorageMultisample(RenderbufferTarget.Renderbuffer, 4, format, (uint)width, (uint)height);
            return buffer;
        }
    }

    private void CheckTarget()
    {
        var status = _gl.CheckFramebufferStatus(FramebufferTarget.Framebuffer);
        if (status != GLEnum.FramebufferComplete) throw new InvalidOperationException($"Framebuffer incomplete: {status}");
    }

    private uint Program(string vertex, string fragment)
    {
        string header = _es ? "#version 300 es\nprecision highp float;\nprecision highp int;\n" : "#version 330 core\n";
        uint program = _gl.CreateProgram();
        foreach (var (type, source) in new[] { (ShaderType.VertexShader, vertex), (ShaderType.FragmentShader, fragment) })
        {
            uint shader = _gl.CreateShader(type);
            _gl.ShaderSource(shader, header + source);
            _gl.CompileShader(shader);
            if (_gl.GetShader(shader, ShaderParameterName.CompileStatus) == 0) throw new InvalidOperationException($"{type}: {_gl.GetShaderInfoLog(shader)}");
            _gl.AttachShader(program, shader);
            _gl.DeleteShader(shader);
        }
        _gl.LinkProgram(program);
        if (_gl.GetProgram(program, ProgramPropertyARB.LinkStatus) == 0) throw new InvalidOperationException(_gl.GetProgramInfoLog(program));
        return program;
    }

    private int At(uint program, string name) => _uniforms.TryGetValue((program, name), out int at) ? at : _uniforms[(program, name)] = _gl.GetUniformLocation(program, name);
    private void Set(uint program, string name, Matrix4x4 value) => _gl.UniformMatrix4(At(program, name), 1, false, (float*)&value);
    private void Pose(uint program, Matrix4x4[]? bones)
    {
        Set(program, "uPosed", bones is null ? 0 : 1);
        if (bones is null) return;
        if (bones.Length > 64) throw new InvalidOperationException("The viewport draws at most 64 bones.");
        fixed (Matrix4x4* p = bones) _gl.UniformMatrix4(At(program, "uBones"), (uint)bones.Length, false, (float*)p);
    }
    private void Swing(uint program, Thing? fur)
    {
        if (fur is null) return;
        Set(program, "uWind", fur.Wind); Set(program, "uTime", fur.Time); Set(program, "uFollows", fur.Follow is null ? 0 : 1);
        if (fur.Follow is { } follow) fixed (Matrix4x4* p = follow) _gl.UniformMatrix4(At(program, "uFollow"), (uint)follow.Length, false, (float*)p);
    }
    private void Set(uint program, string name, Vector3 value) => _gl.Uniform3(At(program, name), value.X, value.Y, value.Z);
    private void Set(uint program, string name, float value) => _gl.Uniform1(At(program, name), value);
    private void Set(uint program, string name, int value) => _gl.Uniform1(At(program, name), value);

    private void Delete(Gpu mesh)
    {
        _gl.DeleteVertexArray(mesh.Vao); _gl.DeleteVertexArray(mesh.Lines);
        foreach (uint buffer in mesh.Buffers) _gl.DeleteBuffer(buffer);
    }

    private void ReleaseTarget()
    {
        if (_msaa == 0) return;
        _gl.DeleteFramebuffer(_msaa); _gl.DeleteRenderbuffer(_msaaColor); _gl.DeleteRenderbuffer(_msaaDepth);
        _msaa = 0;
    }

    public void Dispose()
    {
        foreach (var mesh in _meshes.Values.Append(_ground)) Delete(mesh);
        foreach (var p in _pictures.Values) Delete(p);
        ReleaseTarget();
        _gl.DeleteFramebuffer(_shadowTarget);
        _gl.DeleteTexture(_shadowMap);
        if (_hair != 0) _gl.DeleteTexture(_hair);
        foreach (uint program in new[] { _things, _depth, _plane }) _gl.DeleteProgram(program);
    }
}

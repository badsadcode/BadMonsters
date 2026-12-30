using System.Numerics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.OpenGL;
using Avalonia.OpenGL.Controls;
using Avalonia.Rendering;
using Avalonia.Threading;
using BadMonsters.Core;
using BadMonsters.Rendering;
using Rect = Avalonia.Rect;

namespace BadMonsters.App;

/// <summary>The live picture. It draws when something has changed and otherwise lets the graphics card rest.</summary>
public sealed class MonsterViewport : OpenGlControlBase, ICustomHitTest
{
    private MonsterRenderer? _renderer;
    private Monster? _monster;
    private Textures? _textures;
    private int _shown = -1;
    private Vector3? _travel;
    private bool _upload;
    private float _yaw = 0.6f, _pitch = 0.08f, _distance = 8;
    private Vector3 _target, _framed;
    private Point _last;

    public event Action<string>? Failed;
    public event Action<int>? LevelShown;

    public ViewMode Mode { get; private set; }
    /// <summary>Which level to draw, or -1 for the one a game would show from here.</summary>
    public int Level { get; private set; }
    public bool Person { get; private set; } = true;

    public bool Night { get; private set; }
    /// <summary>The movement shown, or nothing for the pose it is modelled in.</summary>
    public string? Movement { get; private set; }
    public bool Playing { get; private set; } = true;
    private float _pace = 1, _time, _breeze;
    private readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();
    private (Clip Clip, Vector3 Min, Vector3 Max)? _room;

    /// <param name="movement">Empty for none.</param>
    public void Play(string? movement = null, bool? playing = null, float? pace = null)
    {
        if (movement is not null) (Movement, _time) = (movement == "" ? null : movement, 0);
        (Playing, _pace) = (playing ?? Playing, pace ?? _pace);
        _clock.Restart();
        _upload = true;
        RequestNextFrameRendering();
    }

    /// <summary>The monster at this moment. The room it takes stays the same during a movement, or the shadow would flicker.</summary>
    private Thing Now(Monster m, int level)
    {
        float passed = Playing ? (float)_clock.Elapsed.TotalSeconds * _pace : 0;
        _clock.Restart();
        // The wind blows on when a movement starts again.
        _breeze = (_breeze + passed) % 3600;
        if (Movement is null || m.Moves.Find(Movement) is not { } clip) return Thing.Of(m, level) with { Time = _breeze };
        if (_room?.Clip != clip)
        {
            var poses = Enumerable.Range(0, 12).Select(i => Thing.Of(m, level, clip, clip.Duration * i / 11)).ToArray();
            _room = (clip, poses.Select(p => p.Min).Aggregate(Vector3.Min), poses.Select(p => p.Max).Aggregate(Vector3.Max));
        }
        _time += passed;
        // What happens once is shown again after a moment.
        if (!clip.Loop && _time > clip.Duration + 1) _time = 0;
        return Thing.Of(m, level, clip, _time) with { Min = _room.Value.Min, Max = _room.Value.Max, Time = _breeze };
    }

    public MonsterViewport() => Focusable = true;
    public bool HitTest(Point point) => new Rect(Bounds.Size).Contains(point);

    public void Set(ViewMode? mode = null, int? level = null, bool? person = null, bool? night = null)
    {
        (Mode, Level, Person, Night) = (mode ?? Mode, level ?? Level, person ?? Person, night ?? Night);
        _upload = true;
        RequestNextFrameRendering();
    }

    /// <param name="textures">May come from an earlier version of the same take, whose places in the texture are the same.</param>
    public void Show(Monster monster, Textures? textures)
    {
        (_monster, _textures, _upload) = (monster, textures, true);
        var size = monster.Bounds.Max - monster.Bounds.Min;
        // Something of another size gets a new view, small changes leave the camera alone.
        if (_framed == default || size.Length() > _framed.Length() * 1.25f || size.Length() < _framed.Length() * 0.75f) Frame();
        RequestNextFrameRendering();
    }

    public void Frame(float? yaw = null)
    {
        if (_monster is not { } m) return;
        _yaw = yaw ?? _yaw;
        _framed = m.Bounds.Max - m.Bounds.Min;
        var max = Person ? Vector3.Max(m.Bounds.Max, new(m.Bounds.Max.X + 0.95f, 1.8f, 0)) : m.Bounds.Max;
        var view = View.Of(m.Bounds.Min, max, (int)Math.Max(Bounds.Width, 100), (int)Math.Max(Bounds.Height, 100), _yaw, _pitch, 1.1f);
        (_target, _distance) = (view.Target, Vector3.Distance(view.Eye, view.Target));
        RequestNextFrameRendering();
    }

    private Vector3 Way => new(MathF.Sin(_yaw) * MathF.Cos(_pitch), MathF.Sin(_pitch), MathF.Cos(_yaw) * MathF.Cos(_pitch));

    protected override void OnOpenGlInit(GlInterface gl)
    {
        try { _renderer = new MonsterRenderer(gl.GetProcAddress, GlVersion.Type == GlProfileType.OpenGLES); }
        catch (Exception e) { Report(e); }
        _upload = true;
    }

    protected override void OnOpenGlDeinit(GlInterface gl) { _renderer?.Dispose(); _renderer = null; }

    protected override void OnOpenGlRender(GlInterface gl, int framebuffer)
    {
        if (_renderer is null) return;
        double scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
        try
        {
            bool moving = false;
            if (_monster is { } m)
            {
                int level = Level >= 0 ? Level : Math.Max(0, m.Levels.Count(l => l.Until < _distance));
                level = Math.Min(level, m.Levels.Count - 1);
                moving = Playing && (Movement is not null || (level < m.Fur.Count && Fur.Wind(m.Recipe) > 0));
                if (_upload || moving || level != _shown)
                {
                    var scene = new List<Thing> { Now(m, level) with { Textures = _textures } };
                    if (Person) scene.Add(Yardstick.At(new(m.Bounds.Max.X + 0.6f, 0, 0)));
                    _renderer.Show(scene);
                    if (level != _shown) Dispatcher.UIThread.Post(() => LevelShown?.Invoke(level));
                    (_upload, _shown) = (false, level);
                    _travel = m.Moves.Find(Movement)?.Travel(_time);
                }
            }
            _renderer.Render(new View(Math.Max(1, (int)(Bounds.Width * scaling)), Math.Max(1, (int)(Bounds.Height * scaling)), _target + Way * _distance, _target) { Mode = Mode, Day = Night ? 0.05f : 1, Framebuffer = (uint)framebuffer, Travel = _travel });
            if (moving) RequestNextFrameRendering();
        }
        catch (Exception e) { Report(e); _renderer = null; }
    }

    private void Report(Exception e) => Dispatcher.UIThread.Post(() => Failed?.Invoke("The picture cannot be drawn: " + e.Message));

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        // The first real size may come after the first monster.
        if (e.PreviousSize.Width < 1 || e.PreviousSize.Height < 1) Frame(); else RequestNextFrameRendering();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        Focus();
        _last = e.GetPosition(this);
        e.Pointer.Capture(this);
        if (e.ClickCount == 2) Frame();
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        var p = e.GetCurrentPoint(this);
        var delta = p.Position - _last;
        _last = p.Position;
        if (p.Properties.IsLeftButtonPressed)
        {
            _yaw -= (float)delta.X * 0.008f;
            _pitch = Math.Clamp(_pitch + (float)delta.Y * 0.008f, -1.2f, 1.5f);
        }
        else if (p.Properties.IsRightButtonPressed || p.Properties.IsMiddleButtonPressed)
        {
            float scale = _distance * 2 * MathF.Tan(0.25f) / MathF.Max((float)Bounds.Height, 1);
            Vector3 right = new(MathF.Cos(_yaw), 0, -MathF.Sin(_yaw)), up = Vector3.Cross(Way, right);
            _target += (right * (float)-delta.X + up * (float)delta.Y) * scale;
        }
        else return;
        RequestNextFrameRendering();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e) => e.Pointer.Capture(null);

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        _distance = Math.Clamp(_distance * MathF.Pow(0.88f, (float)e.Delta.Y), 0.4f, 300);
        e.Handled = true;
        RequestNextFrameRendering();
    }
}

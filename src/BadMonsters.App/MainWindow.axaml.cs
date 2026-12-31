using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using BadMonsters.Core;
using BadMonsters.Rendering;

namespace BadMonsters.App;

public sealed partial class MainWindow : Window
{
    private readonly EditorSession _session = new();
    private readonly Dictionary<string, Button> _tiles = [];
    /// <summary>What the list shows of each type: its heading and its tiles.</summary>
    private readonly List<(string Body, TextBlock Heading, WrapPanel Tiles)> _types = [];
    private string _shown = "";
    private Core.Image? _paint;
    private bool _updating;

    public MainWindow() : this(null) { }

    public MainWindow(string? file)
    {
        InitializeComponent();
        ListTakes();
        TypeList.SelectionChanged += (_, _) => ShowTypes();
        LeftSide.SizeChanged += (_, e) => TakeScroll.MaxHeight = e.NewSize.Height * 0.42;
        Parameters.Bind(_session);
        _session.RecipeChanged += ShowRecipe;
        _session.MonsterChanged += () => { ShowMonster(); ShowFacts(); };
        _session.TroubleChanged += () => { ShowMovement(); ShowFacts(); };
        _session.Working += m => StatusText.Text = m;
        _session.Failed += m => StatusText.Text = m;
        View.Failed += m => StatusText.Text = m;
        View.LevelShown += _ => ShowFacts();

        NameBox.TextChanged += (_, _) => { if (!_updating) _session.Rename(NameBox.Text?.Trim() ?? ""); };
        SeedBox.ValueChanged += (_, e) => { if (!_updating && e.NewValue is { } v) _session.Edit("seed", r => r with { Seed = (ulong)v }); };
        UndoButton.Click += (_, _) => _session.Undo();
        RedoButton.Click += (_, _) => _session.Redo();
        ShuffleButton.Click += (_, _) => _session.Shuffle();
        SurpriseButton.Click += (_, _) => _session.Surprise();
        OpenButton.Click += async (_, _) => await OpenFile();
        SaveButton.Click += async (_, _) => await SaveFile();
        ExportButton.Click += async (_, _) => await Export();
        PaintButton.Click += async (_, _) => await LoadPaint();
        UnpaintButton.Click += (_, _) => Paint(null);
        LevelList.SelectionChanged += (_, _) => View.Set(level: LevelList.SelectedIndex - 1);
        ModeList.SelectionChanged += (_, _) => View.Set(mode: (ViewMode)ModeList.SelectedIndex);
        MoveList.SelectionChanged += (_, _) => { if (!_updating && MoveList.SelectedItem is string move) { View.Play(move == Still ? "" : move, true); ShowMovement(); } };
        PaceList.SelectionChanged += (_, _) => View.Play(pace: 1f / (1 << PaceList.SelectedIndex));
        PlayButton.Click += (_, _) => TogglePlay();
        PersonBox.IsCheckedChanged += (_, _) => View.Set(person: PersonBox.IsChecked == true);
        NightBox.IsCheckedChanged += (_, _) => View.Set(night: NightBox.IsChecked == true);
        FrontButton.Click += (_, _) => View.Frame(0);
        SideButton.Click += (_, _) => View.Frame(MathF.PI / 2);
        BackButton.Click += (_, _) => View.Frame(MathF.PI);
        KeyDown += OnKey;

        _session.Start();
        if (file is not null) Load(file);
    }

    private const string Still = "None";

    private void TogglePlay() { View.Play(playing: !View.Playing); ShowMovement(); }

    private void ShowMovement()
    {
        PlayButton.Content = View.Playing ? "Pause" : "Play";
        PlayButton.IsEnabled = View.Movement is not null || _session.Monster?.Fur.Count > 0;
        MoveText.Text = _session.Monster?.Moves.Find(View.Movement) is not { } c ? "The pose it is modelled in."
            : $"{c.Duration:F2} s" + (c.Contact is { } moment ? $", the moment that counts at {moment:F2} s" : "") + (c.Turn != 0 ? $", turns {MathF.Abs(c.Turn):F0} degrees a second" : "") + (c.Speed > 0 ? $", {c.Speed:F2} m/s. One square of the ground is a metre." : "");
        TroubleText.Text = _session.Trouble?.FirstOrDefault(t => t.Name == View.Movement).Why is { } why ? $"With these sizes {why}." : "";
        TroubleText.IsVisible = TroubleText.Text != "";
    }

    private async void OnKey(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space && e.Source is MonsterViewport) { TogglePlay(); e.Handled = true; return; }
        if (!e.KeyModifiers.HasFlag(KeyModifiers.Control)) return;
        e.Handled = true;
        switch (e.Key)
        {
            case Key.Z: _session.Undo(); break;
            case Key.Y: _session.Redo(); break;
            case Key.R when e.KeyModifiers.HasFlag(KeyModifiers.Shift): _session.Surprise(); break;
            case Key.R: _session.Shuffle(); break;
            case Key.O: await OpenFile(); break;
            case Key.S: await SaveFile(); break;
            default: e.Handled = false; break;
        }
    }

    private void ListTakes()
    {
        foreach (var body in Body.All)
        {
            var heading = new TextBlock { Text = body.Label, Classes = { "group" }, Margin = new Thickness(3, 6, 0, 3) };
            TakeList.Children.Add(heading);
            var tiles = new WrapPanel();
            foreach (var t in body.Takes)
            {
                var content = new StackPanel();
                // A take without a picture is still listed.
                var picture = new Uri($"avares://BadMonsters/Assets/{body.Id}_{t.Id}.png");
                if (AssetLoader.Exists(picture)) content.Children.Add(new Avalonia.Controls.Image { Source = new Bitmap(AssetLoader.Open(picture)), Width = 84, Height = 105 });
                content.Children.Add(new TextBlock { Text = t.Label, FontSize = t.Label.Length > 15 ? 9.5 : 11, TextWrapping = Avalonia.Media.TextWrapping.Wrap, TextAlignment = Avalonia.Media.TextAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 1) });
                var tile = new Button { Classes = { "tile" }, Content = content, Width = 92 };
                AutomationProperties.SetName(tile, t.Label);
                ToolTip.SetTip(tile, t.About);
                tile.Click += (_, _) => _session.Choose(body, t);
                _tiles[body.Id + "/" + t.Id] = tile;
                tiles.Children.Add(tile);
            }
            TakeList.Children.Add(tiles);
            _types.Add((body.Id, heading, tiles));
        }
        TypeList.ItemsSource = new[] { $"All types ({_tiles.Count})" }.Concat(Body.All.Select(b => $"{b.Label} ({b.Takes.Count})")).ToArray();
        TypeList.SelectedIndex = 0;
    }

    /// <summary>Shows the tiles of the picked type only, or of all.</summary>
    private void ShowTypes()
    {
        for (int i = 0; i < _types.Count; i++)
        {
            _types[i].Tiles.IsVisible = TypeList.SelectedIndex <= 0 || TypeList.SelectedIndex == i + 1;
            _types[i].Heading.IsVisible = TypeList.SelectedIndex <= 0;
        }
        TakeScroll.Offset = default;
    }

    private void ShowRecipe()
    {
        var r = _session.Recipe;
        _updating = true;
        if ((NameBox.Text?.Trim() ?? "") != r.Name) NameBox.Text = r.Name;
        SeedBox.Value = r.Seed;
        _updating = false;
        (UndoButton.IsEnabled, RedoButton.IsEnabled) = (_session.CanUndo, _session.CanRedo);
        foreach (var (id, tile) in _tiles) tile.Classes.Set("chosen", id == r.Body + "/" + r.Take);
        ShowChosen(r.Body, r.Body + "/" + r.Take);
    }

    /// <summary>A monster that comes from a file or from undo may be of a type that is hidden, or be scrolled out of sight.</summary>
    private void ShowChosen(string body, string id)
    {
        if (id == _shown) return;
        _shown = id;
        int type = _types.FindIndex(t => t.Body == body) + 1;
        if (TypeList.SelectedIndex > 0 && TypeList.SelectedIndex != type) TypeList.SelectedIndex = type;
        if (_tiles.TryGetValue(id, out var tile)) Avalonia.Threading.Dispatcher.UIThread.Post(() => tile.BringIntoView(), Avalonia.Threading.DispatcherPriority.Loaded);
    }

    private void ShowMonster()
    {
        if (_session.Monster is not { } m) return;
        var t = _session.Textures;
        string[] moves = [Still, .. m.Moves.Names];
        if (MoveList.ItemsSource is not string[] known || !known.SequenceEqual(moves))
        {
            _updating = true;
            MoveList.ItemsSource = moves;
            // A nest does not run: what this one cannot do becomes standing there.
            int same = Array.IndexOf(moves, View.Movement ?? "Idle");
            MoveList.SelectedIndex = Math.Max(0, same >= 0 ? same : Array.IndexOf(moves, "Idle"));
            _updating = false;
            View.Play(MoveList.SelectedIndex > 0 ? moves[MoveList.SelectedIndex] : "");
        }
        ShowMovement();
        View.Show(m, t is not null && _paint is not null ? t with { Color = _paint } : t);
    }

    private void ShowFacts()
    {
        if (_session.Monster is not { } m) return;
        var size = m.Bounds.Max - m.Bounds.Min;
        Facts.Children.Clear();
        Facts.RowDefinitions.Clear();
        Fact("Triangles", string.Join(" / ", m.Levels.Select(l => l.Triangles)));
        if (m.Fur.Count > 0) Fact("Fur", $"{string.Join(" / ", m.Fur.Select(l => l.Triangles))} more triangles");
        Fact("Used up to", string.Join(" / ", m.Levels.Select(l => $"{l.Until:F0}")) + " m");
        Fact("Size", $"{size.X:F2} wide, {size.Y:F2} high, {size.Z:F2} m long");
        Fact("Bones", m.Sculpture.Skeleton.Bones.Count.ToString());
        Fact("Texture", $"{m.TexelsPerMetre(2048):F0} texels per metre at 2048");
        if (_session.Trouble is { Count: > 0 } trouble) Fact("Movements", $"{trouble.Count} of {m.Moves.Names.Count} no longer hold: {string.Join(", ", trouble.Select(t => t.Name))}");
        if (m.Recipe.Beyond.ToArray() is { Length: > 0 } beyond)
            Fact("Past the ends", string.Join(", ", beyond.Select(s => s.Label)) + (beyond.Any(s => s.Shape && !Proportions.IsPart(s.Key) && s.Key != Body.Height) ? ". A picture painted for the usual shape may not fit any more." : ""));

        void Fact(string name, string value)
        {
            int row = Facts.RowDefinitions.Count;
            Facts.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var a = new TextBlock { Text = name, Classes = { "muted" }, Margin = new Thickness(0, 2) };
            var b = new TextBlock { Text = value, TextWrapping = Avalonia.Media.TextWrapping.Wrap, Margin = new Thickness(0, 2) };
            Grid.SetRow(a, row); Grid.SetRow(b, row); Grid.SetColumn(b, 1);
            Facts.Children.Add(a); Facts.Children.Add(b);
        }
    }

    // ---------------------------------------------------------------- files

    private static readonly FilePickerFileType Json = new("Recipes") { Patterns = ["*.json"] };

    private async Task OpenFile()
    {
        var files = await StorageProvider.OpenFilePickerAsync(new() { Title = "Open", FileTypeFilter = [Json] });
        if (files.FirstOrDefault()?.TryGetLocalPath() is { } path) Load(path);
    }

    private void Load(string path)
    {
        try { _session.Open(Recipe.FromJson(File.ReadAllText(path))); }
        catch (Exception e) when (e is FormatException or IOException or UnauthorizedAccessException) { StatusText.Text = e.Message; }
    }

    private async Task SaveFile()
    {
        var file = await StorageProvider.SaveFilePickerAsync(new() { Title = "Save recipe", SuggestedFileName = _session.Recipe.FileName + ".monster.json", FileTypeChoices = [Json] });
        if (file?.TryGetLocalPath() is not { } path) return;
        try { await File.WriteAllTextAsync(path, _session.Recipe.ToJson()); StatusText.Text = "Saved " + Path.GetFileName(path); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { StatusText.Text = e.Message; }
    }

    private async Task Export()
    {
        ExportMenu.Flyout?.Hide();
        var folders = await StorageProvider.OpenFolderPickerAsync(new() { Title = "Export to" });
        if (folders.FirstOrDefault()?.TryGetLocalPath() is not { } folder) return;
        var recipe = _session.Recipe;
        int size = 1024 << SizeList.SelectedIndex;
        bool separate = SeparateBox.IsChecked == true;
        ExportButton.IsEnabled = false;
        StatusText.Text = "Exporting, this takes a while...";
        try
        {
            var files = await Task.Run(() => Exporter.Write(Monster.Make(recipe, size), folder, separate));
            StatusText.Text = $"Exported {files.Count} files to {folder}";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { StatusText.Text = e.Message; }
        ExportButton.IsEnabled = true;
    }

    private async Task LoadPaint()
    {
        var files = await StorageProvider.OpenFilePickerAsync(new() { Title = "Colour picture", FileTypeFilter = [FilePickerFileTypes.ImageAll] });
        if (files.FirstOrDefault()?.TryGetLocalPath() is not { } path) return;
        try { Paint(Read(path)); StatusText.Text = "Showing " + Path.GetFileName(path); }
        catch (Exception e) { StatusText.Text = "That picture cannot be read: " + e.Message; }
    }

    private void Paint(Core.Image? picture) { _paint = picture; UnpaintButton.IsVisible = picture is not null; ShowMonster(); }

    private static Core.Image Read(string path)
    {
        using var stream = File.OpenRead(path);
        using var bitmap = WriteableBitmap.Decode(stream);
        using var from = bitmap.Lock();
        var image = new Core.Image(from.Size.Width, from.Size.Height);
        for (int y = 0; y < from.Size.Height; y++) Marshal.Copy(from.Address + y * from.RowBytes, image.Pixels, y * from.Size.Width * 4, from.Size.Width * 4);
        if (from.Format == PixelFormat.Bgra8888) for (int i = 0; i < image.Pixels.Length; i += 4) (image.Pixels[i], image.Pixels[i + 2]) = (image.Pixels[i + 2], image.Pixels[i]);
        return image;
    }
}

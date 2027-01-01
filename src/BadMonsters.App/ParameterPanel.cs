using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using BadMonsters.Core;
using Slider = Avalonia.Controls.Slider;

namespace BadMonsters.App;

/// <summary>
/// A row for each slider of the take, made from its description. A click on a label puts it back. No slider has a hard end: whoever
/// lets go of the handle at the end gets a longer slider, and any number can be typed.
/// </summary>
public sealed class ParameterPanel : StackPanel
{
    private sealed record Row(Core.Slider About, Slider Slider, TextBox Value, Button Label);
    private sealed record Paint(Button Box, Button Label, ColorView Picker);

    private readonly Dictionary<string, Row> _rows = [];
    private readonly Dictionary<string, Paint> _paints = [];
    /// <summary>The groups of single parts are many, so they are folded up until somebody opens them.</summary>
    private readonly HashSet<string> _open = [];
    private EditorSession _session = null!;
    private string _take = "";
    private bool _updating;

    public void Bind(EditorSession session) { _session = session; session.RecipeChanged += Update; }

    private void Update()
    {
        var r = _session.Recipe;
        _updating = true;
        if (_take != r.Body + "/" + r.Take) Build(r);
        foreach (var (key, row) in _rows)
        {
            float v = r[key];
            var s = row.About;
            if (v < row.Slider.Minimum) row.Slider.Minimum = v;
            if (v > row.Slider.Maximum) row.Slider.Maximum = v;
            row.Slider.Value = v;
            if (!row.Value.IsFocused) Write(row, v);
            row.Value.Classes.Set("beyond", v < s.Min || v > s.Max);
            row.Label.Opacity = r.Values.ContainsKey(key) ? 1 : 0.75;
            row.Label.IsEnabled = r.Values.ContainsKey(key);
        }
        foreach (var s in r.Family.SwatchesOf(r))
        {
            var (box, label, picker) = _paints[s.Key];
            bool picked = r.Colours.ContainsKey(s.Key);
            var color = Color.FromUInt32(0xFF000000 | (uint)Swatch.Rgb(s.Color));
            box.Background = new SolidColorBrush(color);
            box.Classes.Set("picked", picked);
            // The picker knows a hue even for grey and black; what comes back from the recipe would lose it.
            if (picker.Color != color) picker.Color = color;
            label.Opacity = picked ? 1 : 0.75;
            label.IsEnabled = picked;
        }
        _updating = false;
    }

    private static void Write(Row row, float v) => row.Value.Text = row.About.Key == Body.Height ? v.ToString(v < 1 ? "0.00" : "0.0", CultureInfo.InvariantCulture) + " m" : v.ToString("0.00", CultureInfo.InvariantCulture);

    private void Build(Recipe recipe)
    {
        _take = recipe.Body + "/" + recipe.Take;
        Children.Clear();
        _rows.Clear();
        _paints.Clear();
        var swatches = recipe.Family.SwatchesOf(recipe);
        foreach (var group in recipe.Family.SlidersOf(recipe.Take).GroupBy(s => s.Group))
        {
            var rows = new StackPanel();
            if (Proportions.IsPart(group.First().Key) || Fur.IsPart(group.First()))
            {
                string name = group.Key;
                if (group.Any(s => recipe.Values.ContainsKey(s.Key))) _open.Add(name);
                var fold = new Button { Classes = { "fold" } };
                AutomationProperties.SetName(fold, name);
                void Show() { rows.IsVisible = _open.Contains(name); fold.Content = $"{(rows.IsVisible ? "−" : "+")}  {name} ({group.Count()})"; }
                fold.Click += (_, _) => { if (!_open.Remove(name)) _open.Add(name); Show(); };
                Show();
                Children.Add(fold);
            }
            else Children.Add(new TextBlock { Text = group.Key, Classes = { "group" } });
            Children.Add(rows);
            if (group.Key == "Colour") foreach (var s in swatches.Where(s => s.Key != Swatch.Fur)) rows.Children.Add(Make(s));
            if (group.Key == "Fur") rows.Children.Add(Make(swatches.Single(s => s.Key == Swatch.Fur)));
            foreach (var s in group) rows.Children.Add(Make(s));
        }
    }

    /// <summary>A colour as it is now. A click opens a picker, and the monster follows while one drags in it.</summary>
    private Grid Make(Swatch s)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("96,*") };
        var label = new Button { Content = s.Label, Classes = { "small" }, Padding = new Thickness(0), HorizontalAlignment = HorizontalAlignment.Left };
        ToolTip.SetTip(label, (s.Help == "" ? "" : s.Help + ". ") + "Click to put it back");
        ToolTip.SetShowOnDisabled(label, true);
        label.Click += (_, _) => _session.Edit("", r => r.WithColour(s.Key, null));
        var picker = new ColorView { IsAlphaEnabled = false, IsAlphaVisible = false, IsColorModelVisible = false };
        picker.ColorChanged += (_, e) => { if (!_updating) _session.Edit("colour " + s.Key, r => r.WithColour(s.Key, (int)(e.NewColor.ToUInt32() & 0xFFFFFF))); };
        var box = new Button { Classes = { "swatch" }, Flyout = new Flyout { Content = picker, Placement = PlacementMode.RightEdgeAlignedTop } };
        AutomationProperties.SetName(box, s.Label + " colour");
        ToolTip.SetTip(box, "Click to pick a colour. A picked one stays exactly as it is, the sliders below move the others");
        Grid.SetColumn(box, 1);
        grid.Children.Add(label); grid.Children.Add(box);
        _paints[s.Key] = new(box, label, picker);
        return grid;
    }

    private Grid Make(Core.Slider s)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("96,*,56") };
        var label = new Button { Content = s.Label, Classes = { "small" }, Padding = new Thickness(0), HorizontalAlignment = HorizontalAlignment.Left };
        ToolTip.SetTip(label, (s.Help == "" ? "" : s.Help + ". ") + "Click to put it back");
        ToolTip.SetShowOnDisabled(label, true);
        var slider = new Slider { Minimum = s.Min, Maximum = s.Max, SmallChange = (s.Max - s.Min) / 100, LargeChange = (s.Max - s.Min) / 10 };
        AutomationProperties.SetName(slider, s.Label);
        label.Click += (_, _) =>
        {
            _session.Edit("", r => r.With(s.Key, r.Usual(s.Key)));
            _updating = true;
            (slider.Minimum, slider.Maximum) = (s.Min, s.Max);
            _updating = false;
        };
        ToolTip.SetTip(slider, "Let go at the end and it gets longer");
        slider.ValueChanged += (_, e) => { if (!_updating) Set(s, (float)e.NewValue); };
        slider.AddHandler(PointerReleasedEvent, (_, _) => Lengthen(s, slider), RoutingStrategies.Tunnel | RoutingStrategies.Bubble, true);
        var value = new TextBox { Classes = { "value" }, VerticalAlignment = VerticalAlignment.Center };
        AutomationProperties.SetName(value, s.Label + " value");
        ToolTip.SetTip(value, "Type any number, also past the ends");
        var row = new Row(s, slider, value, label);
        value.GotFocus += (_, _) => value.SelectAll();
        value.LostFocus += (_, _) => Read(row);
        value.KeyDown += (_, e) => { if (e.Key is Key.Enter or Key.Escape) { if (e.Key == Key.Escape) Write(row, _session.Recipe[s.Key]); Read(row); value.SelectAll(); e.Handled = true; } };
        Grid.SetColumn(slider, 1); Grid.SetColumn(value, 2);
        grid.Children.Add(label); grid.Children.Add(slider); grid.Children.Add(value);
        _rows[s.Key] = row;
        return grid;
    }

    private void Set(Core.Slider s, float value) => _session.Edit(s.Key, r => r.With(s.Key, s.Key == Body.Height ? MathF.Max(Recipe.Smallest, value) : value));

    /// <summary>Twice as far on that side. What starts at nothing, like dirt, has no less.</summary>
    private void Lengthen(Core.Slider s, Slider slider)
    {
        _updating = true;
        double range = slider.Maximum - slider.Minimum;
        if (slider.Value >= slider.Maximum - range * 0.002) slider.Maximum += s.Max - s.Usual;
        else if (s.Min < 0 && slider.Value <= slider.Minimum + range * 0.002) slider.Minimum -= s.Usual - s.Min;
        _updating = false;
    }

    private void Read(Row row)
    {
        string text = (row.Value.Text ?? "").Replace("m", "").Replace(',', '.').Trim();
        float now = _session.Recipe[row.About.Key];
        // What is shown is rounded; leaving the box without a change must not change the monster.
        if (float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float v) && float.IsFinite(v) && MathF.Abs(v - now) > 0.006f) Set(row.About, v);
        Write(row, _session.Recipe[row.About.Key]);
    }
}

using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using BadMonsters.Core;
using Slider = Avalonia.Controls.Slider;

namespace BadMonsters.App;

/// <summary>A row for each slider of the body, made from its description. A click on a label puts it back.</summary>
public sealed class ParameterPanel : StackPanel
{
    private readonly Dictionary<string, (Slider Slider, TextBlock Value, Button Label)> _rows = [];
    private EditorSession _session = null!;
    private string _body = "";
    private bool _updating;

    public void Bind(EditorSession session) { _session = session; session.RecipeChanged += Update; }

    private void Update()
    {
        var r = _session.Recipe;
        _updating = true;
        if (_body != r.Body) Build(r.Family);
        foreach (var (key, (slider, value, label)) in _rows)
        {
            slider.Value = r[key];
            value.Text = key == Body.Height ? $"{r[key]:0.0} m" : $"{r[key]:0.00}";
            label.Opacity = r.Values.ContainsKey(key) ? 1 : 0.75;
            label.IsEnabled = r.Values.ContainsKey(key);
        }
        _updating = false;
    }

    private void Build(Body body)
    {
        _body = body.Id;
        Children.Clear();
        _rows.Clear();
        foreach (var group in body.Sliders.GroupBy(s => s.Group))
        {
            Children.Add(new TextBlock { Text = group.Key, Classes = { "group" } });
            foreach (var s in group)
            {
                var row = new Grid { ColumnDefinitions = new ColumnDefinitions("96,*,48") };
                var label = new Button { Content = s.Label, Classes = { "small" }, Padding = new Thickness(0), HorizontalAlignment = HorizontalAlignment.Left };
                ToolTip.SetTip(label, (s.Help == "" ? "" : s.Help + ". ") + "Click to put it back");
                ToolTip.SetShowOnDisabled(label, true);
                label.Click += (_, _) => _session.Edit("", r => r.With(s.Key, r.Usual(s.Key)));
                var slider = new Slider { Minimum = s.Min, Maximum = s.Max, SmallChange = (s.Max - s.Min) / 100, LargeChange = (s.Max - s.Min) / 10 };
                AutomationProperties.SetName(slider, s.Label);
                slider.ValueChanged += (_, e) => { if (!_updating) _session.Edit(s.Key, r => r.With(s.Key, (float)e.NewValue)); };
                var value = new TextBlock { Classes = { "muted" }, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
                Grid.SetColumn(slider, 1); Grid.SetColumn(value, 2);
                row.Children.Add(label); row.Children.Add(slider); row.Children.Add(value);
                Children.Add(row);
                _rows[s.Key] = (slider, value, label);
            }
        }
    }
}

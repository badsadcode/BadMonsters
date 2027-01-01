using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace BadMonsters.Core;

/// <summary>Everything needed to make one monster again, to the last byte.</summary>
public sealed record Recipe
{
    public const string Format = "badmonsters-1";

    public string Name { get; init; } = "";
    public string Body { get; init; } = "brute";
    public string Take { get; init; } = "";
    public ulong Seed { get; init; } = 1;
    /// <summary>Only what differs from the take.</summary>
    public ImmutableSortedDictionary<string, float> Values { get; init; } = ImmutableSortedDictionary.Create<string, float>(StringComparer.Ordinal);

    /// <summary>Only the colours that were picked, as 0xRRGGBB. All others are those of the take, moved by the sliders.</summary>
    public ImmutableSortedDictionary<string, int> Colours { get; init; } = ImmutableSortedDictionary.Create<string, int>(StringComparer.Ordinal);

    public Body Family => Core.Body.Get(Body);
    public Take Design => Family.Take(Take);
    public string FileName => Name != "" ? string.Concat(Name.Select(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' ? c : '_')) : Body + "_" + Take;

    public static Recipe For(string body, string? take = null)
    {
        var b = Core.Body.Get(body);
        return new() { Body = b.Id, Take = b.Take(take ?? b.Takes[0].Id).Id };
    }

    /// <summary>The least height in metres. There is no other end to any slider.</summary>
    public const float Smallest = 0.05f;
    /// <summary>The sliders that are past the ends between which they are known to look right.</summary>
    public IEnumerable<Slider> Beyond => Values.Select(v => (Slider: Family.Slider(Take, v.Key), v.Value)).Where(v => v.Value < v.Slider.Min || v.Value > v.Slider.Max).Select(v => v.Slider);

    public float Usual(string key) => key == Core.Body.Height ? Design.Height : Family.Slider(Take, key).Usual;
    public float this[string key] => Values.TryGetValue(key, out float v) ? v : Usual(key);

    public Recipe With(string key, float value)
    {
        if (!float.IsFinite(value)) throw new FormatException($"{key} needs a number.");
        if (key == Core.Body.Height && value < Smallest) throw new FormatException($"Nothing can be lower than {Smallest} m.");
        value = MathF.Round(value, 3) + 0f;
        return this with { Values = value == MathF.Round(Usual(key), 3) ? Values.Remove(key) : Values.SetItem(key, value) };
    }

    /// <param name="rgb">Nothing gives the colour back to the take and its sliders.</param>
    public Recipe WithColour(string key, int? rgb)
    {
        if (rgb is null) return this with { Colours = Colours.Remove(key) };
        var known = Family.SwatchesOf(this);
        if (known.All(s => s.Key != key)) throw new FormatException($"A {Take} has no colour '{key}'. It has: {string.Join(", ", known.Select(s => s.Key))}.");
        return this with { Colours = Colours.SetItem(key, rgb.Value & 0xFFFFFF) };
    }

    /// <summary>The picked colour, or else the other one.</summary>
    public System.Numerics.Vector3 Colour(string key, System.Numerics.Vector3 otherwise) => Colours.TryGetValue(key, out int rgb) ? Geo.Rgb(rgb) : otherwise;

    public string ToJson()
    {
        var json = new JsonObject { ["format"] = Format };
        if (Name != "") json["name"] = Name;
        (json["body"], json["take"], json["seed"]) = (Body, Take, Seed);
        if (Values.Count > 0) json["values"] = new JsonObject(Values.Select(v => KeyValuePair.Create(v.Key, (JsonNode?)JsonValue.Create(v.Value))));
        if (Colours.Count > 0) json["colours"] = new JsonObject(Colours.Select(c => KeyValuePair.Create(c.Key, (JsonNode?)JsonValue.Create(Swatch.Text(c.Value)))));
        return json.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
    }

    public static Recipe FromJson(string text)
    {
        try
        {
            if (JsonNode.Parse(text) is not JsonObject o || (string?)o["format"] != Format) throw new FormatException($"This is not a {Format} recipe.");
            var r = For((string?)o["body"] ?? "brute", (string?)o["take"]) with { Name = (string?)o["name"] ?? "", Seed = (ulong?)o["seed"] ?? 1 };
            if (o["values"] is JsonObject values) foreach (var (key, value) in values) r = r.With(key, (float?)value ?? throw new FormatException($"{key} needs a number."));
            if (o["colours"] is JsonObject colours) foreach (var (key, value) in colours) r = r.WithColour(key, Swatch.Parse((string?)value ?? "", key));
            return r;
        }
        catch (JsonException e) { throw new FormatException("This is not a recipe: " + e.Message); }
        catch (InvalidOperationException e) { throw new FormatException("The recipe has a value of the wrong kind: " + e.Message); }
    }

    public static float Parse(string text, string what) => float.TryParse(text, CultureInfo.InvariantCulture, out float v) && float.IsFinite(v) ? v : throw new FormatException($"{what} needs a number like 0.5, not '{text}'.");
}

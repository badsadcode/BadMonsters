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

    public Body Family => Core.Body.Get(Body);
    public Take Design => Family.Take(Take);
    public string FileName => Name != "" ? string.Concat(Name.Select(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' ? c : '_')) : Body + "_" + Take;

    public static Recipe For(string body, string? take = null)
    {
        var b = Core.Body.Get(body);
        return new() { Body = b.Id, Take = b.Take(take ?? b.Takes[0].Id).Id };
    }

    public float Usual(string key) => key == Core.Body.Height ? Design.Height : Family.Slider(key).Usual;
    public float this[string key] => Values.TryGetValue(key, out float v) ? v : Usual(key);

    public Recipe With(string key, float value)
    {
        var s = Family.Slider(key);
        if (!float.IsFinite(value) || value < s.Min || value > s.Max) throw new FormatException($"{key} goes from {s.Min} to {s.Max}.");
        value = MathF.Round(value, 3) + 0f;
        return this with { Values = value == MathF.Round(Usual(key), 3) ? Values.Remove(key) : Values.SetItem(key, value) };
    }

    public string ToJson()
    {
        var json = new JsonObject { ["format"] = Format };
        if (Name != "") json["name"] = Name;
        (json["body"], json["take"], json["seed"]) = (Body, Take, Seed);
        if (Values.Count > 0) json["values"] = new JsonObject(Values.Select(v => KeyValuePair.Create(v.Key, (JsonNode?)JsonValue.Create(v.Value))));
        return json.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
    }

    public static Recipe FromJson(string text)
    {
        try
        {
            if (JsonNode.Parse(text) is not JsonObject o || (string?)o["format"] != Format) throw new FormatException($"This is not a {Format} recipe.");
            var r = For((string?)o["body"] ?? "brute", (string?)o["take"]) with { Name = (string?)o["name"] ?? "", Seed = (ulong?)o["seed"] ?? 1 };
            if (o["values"] is JsonObject values) foreach (var (key, value) in values) r = r.With(key, (float?)value ?? throw new FormatException($"{key} needs a number."));
            return r;
        }
        catch (JsonException e) { throw new FormatException("This is not a recipe: " + e.Message); }
        catch (InvalidOperationException e) { throw new FormatException("The recipe has a value of the wrong kind: " + e.Message); }
    }

    public static float Parse(string text, string what) => float.TryParse(text, CultureInfo.InvariantCulture, out float v) && float.IsFinite(v) ? v : throw new FormatException($"{what} needs a number like 0.5, not '{text}'.");
}

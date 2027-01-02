using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using BadMonsters.Cli;
using BadMonsters.Core;
using BadMonsters.Rendering;
using Image = BadMonsters.Core.Image;

CultureInfo.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal;
try { return Commands.Run(args); }
catch (Exception e) when (e is ArgumentException or FormatException or IOException or UnauthorizedAccessException or KeyNotFoundException)
{
    Console.Error.WriteLine(e.Message);
    return 1;
}

namespace BadMonsters.Cli
{
    internal static class Commands
    {
        public static int Run(string[] args)
        {
            if (args.Length == 0 || args[0] is "help" or "--help" or "-h") { Help(); return 0; }
            var words = new List<string>();
            var options = new Dictionary<string, string>();
            for (int i = 1; i < args.Length; i++)
            {
                if (!args[i].StartsWith("--")) { words.Add(args[i]); continue; }
                string key = args[i][2..];
                if (key is "person" or "separate" or "night") options[key] = "yes";
                else options[key] = ++i < args.Length ? args[i] : throw new ArgumentException($"--{key} needs a value.");
            }
            switch (args[0])
            {
                case "list": List(); break;
                case "make": Make(words, options); break;
                case "picture": Picture(words, options); break;
                case "film": Film(words, options); break;
                case "check": Check(words, options); break;
                case "template": Template(words, options); break;
                case "fit": Fit(words, options); break;
                default: throw new ArgumentException($"There is no command '{args[0]}'. Run 'badmonsters help'.");
            }
            if (options.Count > 0) throw new ArgumentException($"Unknown option --{options.Keys.First()}. Run 'badmonsters help'.");
            return 0;
        }

        private static string? Pop(Dictionary<string, string> options, string key) => options.Remove(key, out var value) ? value : null;
        private static int Whole(string? text, int usual) => text is null ? usual : int.TryParse(text, out int v) ? v : throw new FormatException($"'{text}' is not a whole number.");

        private static void Help() => Console.WriteLine("""
            badmonsters list                          every body, take and slider
            badmonsters make <take or recipe.json>    writes a GLB, its recipe, textures and a UV template
            badmonsters picture <takes> --file x.png  a picture, several takes side by side
            badmonsters film <take> --clip walk       a movement as a strip of pictures, on a grid of metres
            badmonsters check <takes>                 length and speed of every movement, sliding feet, skin under the ground
            badmonsters template <take> --file x.png  the empty texture layout, to paint on
            badmonsters fit <take>                    how far each slider moves a painted texture

            Options for a monster
              --seed 7  --name grom  --<slider> value   see 'list', for example --height 5 --fat 0.8
              --colour skin=#3A5F2A,light=#40E0FF       these colours exactly, whatever seed and sliders say

            Options for files
              --out folder  --texture 2048  --separate  (a material for each slot instead of one for all)

            Options for films
              --frames 8  --yaw 60  --size 2400x500  --from 0  --to 1.2  --file x.png  --texture 512

            Options for pictures
              --yaw 30  --pitch 8  --level 0  --mode textured|clay|wireframe|checker  --size 1600x1000
              --person   a 1.8 m person beside it      --night   to see what glows
              --zoom head|hand|foot|chest or the name of a bone
              --views 0,90,180   the same monster from several sides
            """);

        private static void List()
        {
            foreach (var body in Body.All)
            {
                Console.WriteLine($"{body.Id}: {body.Label}");
                foreach (var t in body.Takes) Console.WriteLine($"  {t.Id,-10} {t.About}");
                foreach (var g in body.Sliders.GroupBy(s => s.Group)) { Console.WriteLine($"  {g.Key}"); foreach (var s in g) Console.WriteLine($"    --{s.Key,-10} {s.Min} to {s.Max}, usually {s.Usual}  {s.Help}"); }
                foreach (var t in body.Takes) foreach (var s in body.Own(t.Id)) Console.WriteLine($"  Only {t.Id}: --{s.Key,-10} {s.Min} to {s.Max}, usually {s.Usual}  {s.Help}");
                Console.WriteLine("  Parts, -1 to 1, usually 0");
                foreach (var t in body.Takes) Console.WriteLine($"    {t.Id}: {string.Join(" ", Proportions.Of(body, t.Id).Select(s => "--" + s.Key))}");
                Console.WriteLine("  Colours to pick, for example --colour skin=#3A5F2A");
                foreach (var t in body.Takes) Console.WriteLine($"    {t.Id}: {string.Join(" ", body.SwatchesOf(Recipe.For(body.Id, t.Id)).Select(s => $"{s.Key}={Swatch.Text(Swatch.Rgb(s.Color))}"))}");
                Console.WriteLine("  Fur, for example --fur 0.6 --fur-head -1 --fur-neck-long 1");
                foreach (var t in body.Takes) Console.WriteLine($"    {t.Id}: {string.Join(" ", Fur.Of(body, t.Id).Select(s => "--" + s.Key))}");
            }
        }

        private static Recipe Read(string what, Dictionary<string, string> options)
        {
            var r = File.Exists(what) ? Recipe.FromJson(File.ReadAllText(what)) : Body.All.FirstOrDefault(b => b.Takes.Any(t => t.Id == what)) is { } body ? Recipe.For(body.Id, what)
                : throw new ArgumentException($"There is no take or file '{what}'. Run 'badmonsters list'.");
            if (options.TryGetValue("seed", out var seed)) r = r with { Seed = ulong.TryParse(seed, out ulong n) ? n : throw new FormatException("--seed needs a whole number.") };
            if (options.TryGetValue("name", out var name)) r = r with { Name = name };
            foreach (string pick in (options.GetValueOrDefault("colour") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
                r = pick.Split('=') is [var key, var colour] ? r.WithColour(key.Trim(), Swatch.Parse(colour, "--colour " + key)) : throw new FormatException("--colour needs pairs like skin=#3A5F2A.");
            foreach (var s in r.Family.SlidersOf(r.Take)) if (options.TryGetValue(s.Key, out var v)) r = r.With(s.Key, Recipe.Parse(v, "--" + s.Key));
            return r;
        }

        private static List<Recipe> ReadAll(List<string> words, Dictionary<string, string> options)
        {
            if (words.Count == 0) throw new ArgumentException("This command needs a take or a recipe file.");
            var list = words.Select(w => Read(w, options)).ToList();
            foreach (var key in list.SelectMany(r => r.Family.SlidersOf(r.Take)).Select(s => s.Key).Append("seed").Append("name").Append("colour")) options.Remove(key);
            return list;
        }

        private static Monster MakeOne(Recipe r, int texture)
        {
            var watch = Stopwatch.StartNew();
            var m = Monster.Make(r, 0);
            var shape = watch.Elapsed;
            if (texture > 0) m = m.Painted(texture);
            Console.WriteLine($"{r.FileName}: {string.Join(" / ", m.Levels.Select(l => l.Triangles))} triangles{(m.Fur.Count > 0 ? $" + fur {string.Join(" / ", m.Fur.Select(l => l.Triangles))}" : "")}, {m.Levels[0].Vertices.Length} vertices, {m.Sculpture.Skeleton.Bones.Count} bones, size {m.Bounds.Max.X - m.Bounds.Min.X:0.00} x {m.Bounds.Max.Y:0.00} x {m.Bounds.Max.Z - m.Bounds.Min.Z:0.00} m, layout {m.Layout.Used:P0} used, {m.TexelsPerMetre(Math.Max(texture, 1024)):0} texels/m, {shape.TotalSeconds:0.0} + {(watch.Elapsed - shape).TotalSeconds:0.0} s");
            return m;
        }

        private static void Save(string file, Image image)
        {
            if (Path.GetDirectoryName(Path.GetFullPath(file)) is { } folder) Directory.CreateDirectory(folder);
            File.WriteAllBytes(file, image.ToPng());
        }

        private static void Make(List<string> words, Dictionary<string, string> options)
        {
            string folder = Pop(options, "out") ?? "out";
            int texture = Whole(Pop(options, "texture"), 2048);
            bool separate = options.Remove("separate");
            foreach (var r in ReadAll(words, options)) foreach (var file in Exporter.Write(MakeOne(r, texture), folder, separate)) Console.WriteLine("  " + file);
        }

        private static void Template(List<string> words, Dictionary<string, string> options)
        {
            string file = Pop(options, "file") ?? "template.png";
            int size = Whole(Pop(options, "texture"), 2048);
            Save(file, Exporter.Template(MakeOne(ReadAll(words, options)[0], 0), size));
        }

        private static void Fit(List<string> words, Dictionary<string, string> options)
        {
            var r = ReadAll(words, options)[0];
            foreach (var line in Fitting.Report(r)) Console.WriteLine(line);
        }

        private static void Check(List<string> words, Dictionary<string, string> options)
        {
            string? only = Pop(options, "clip");
            foreach (var r in ReadAll(words, options))
            {
                var m = MakeOne(r, 0);
                foreach (var c in only is null ? m.Clips : [.. only.Split(',').Select(m.Clip)])
                {
                    var q = Motion.Check(m, c);
                    Console.WriteLine($"  {c.FileName,-12} {c.Duration:0.00} s, {c.Frames.Length} frames, {c.Speed:0.00} m/s{(c.Turn != 0 ? $", {c.Turn:0} degrees/s" : "")}{(c.Contact is { } hit ? $", counts at {hit:0.00} s" : "")}, slides {q.Slide * 1000:0.0} mm{(q.Slide > 0.002f ? $" with {q.Slider}" : "")}, {q.Below * 100:0.0} cm under the ground{(q.Below > 0.005f ? $" with {q.Digger}" : "")}, fastest {q.Jumper} {q.Jump:0} degrees a frame");
                    if (c.Name.StartsWith("Death") || c.Name.StartsWith("Sleep")) Console.WriteLine("    lies on " + string.Join(", ", Motion.Rest(m, c).Where(x => !x.Bone.Contains("Finger") && !x.Bone.Contains("Thumb")).Select(x => $"{x.Bone} {x.Height * 100:0}")) + " (cm above the ground)");
                }
            }
        }

        private static void Film(List<string> words, Dictionary<string, string> options)
        {
            string file = Pop(options, "file") ?? "film.png", name = Pop(options, "clip") ?? "walk";
            int count = Whole(Pop(options, "frames"), 8), texture = Whole(Pop(options, "texture"), 512), level = Whole(Pop(options, "level"), 0);
            float yaw = Recipe.Parse(Pop(options, "yaw") ?? "60", "--yaw") * MathF.PI / 180, pitch = Recipe.Parse(Pop(options, "pitch") ?? "8", "--pitch") * MathF.PI / 180;
            var size = (Pop(options, "size") ?? "2400x500").Split('x').Select(int.Parse).ToArray();
            string? from = Pop(options, "from"), to = Pop(options, "to");
            var monsters = ReadAll(words, options).Select(r => MakeOne(r, texture)).ToList();
            using var snapshot = new Snapshot();
            int w = size[0] / count;
            var sheet = new Image(w * count, size[1] * monsters.Count);
            for (int row = 0; row < monsters.Count; row++)
            {
                var m = monsters[row];
                var clip = m.Clip(name);
                float start = from is null ? 0 : Recipe.Parse(from, "--from"), end = to is null ? clip.Duration : Recipe.Parse(to, "--to");
                var times = Enumerable.Range(0, count).Select(i => start + (end - start) * i / (clip.Loop && to is null ? count : Math.Max(1, count - 1f))).ToArray();
                var scenes = times.Select(t => Thing.Of(m, level, clip, t)).ToArray();
                // One camera for the whole strip, so that what moves really moves.
                Vector3 min = scenes.Select(s => s.Min).Aggregate(Vector3.Min) with { Y = 0 }, max = scenes.Select(s => s.Max).Aggregate(Vector3.Max);
                for (int i = 0; i < count; i++) sheet.Paste(snapshot.Take([scenes[i]], View.Of(min, max, w, size[1], yaw, pitch, 1.02f) with { Travel = clip.Travel(times[i]) }).Picture, i * w, row * size[1]);
            }
            Save(file, sheet);
        }

        private static void Picture(List<string> words, Dictionary<string, string> options)
        {
            string file = Pop(options, "file") ?? "picture.png";
            int level = Whole(Pop(options, "level"), 0), texture = Whole(Pop(options, "texture"), 1024);
            float yaw = Recipe.Parse(Pop(options, "yaw") ?? "30", "--yaw"), pitch = Recipe.Parse(Pop(options, "pitch") ?? "6", "--pitch");
            var mode = Enum.Parse<ViewMode>(Pop(options, "mode") ?? "textured", true);
            var size = (Pop(options, "size") ?? "1600x1000").Split('x').Select(int.Parse).ToArray();
            bool person = options.Remove("person"), night = options.Remove("night");
            string? zoom = Pop(options, "zoom");
            var views = Pop(options, "views")?.Split(',').Select(v => Recipe.Parse(v, "--views")).ToArray();
            var monsters = ReadAll(words, options).Select(r => MakeOne(r, texture)).ToList();
            using var snapshot = new Snapshot();
            if (views is not null)
            {
                int w = size[0] / views.Length;
                var sheet = new Image(w * views.Length, size[1] * monsters.Count);
                for (int m = 0; m < monsters.Count; m++) for (int i = 0; i < views.Length; i++) sheet.Paste(One([monsters[m]], views[i], w, size[1]), i * w, m * size[1]);
                Save(file, sheet);
            }
            else Save(file, One(monsters, yaw, size[0], size[1]));

            Image One(List<Monster> which, float turn, int w, int h)
            {
                float yawing = turn * MathF.PI / 180, pitching = pitch * MathF.PI / 180;
                var scene = new List<Thing>();
                float x = 0;
                // Along the picture, whatever the angle; left in the picture comes first.
                Vector3 right = new(MathF.Cos(yawing), 0, -MathF.Sin(yawing));
                foreach (var m in which)
                {
                    float wide = MathF.Abs(right.X) * (m.Bounds.Max.X - m.Bounds.Min.X) + MathF.Abs(right.Z) * (m.Bounds.Max.Z - m.Bounds.Min.Z);
                    scene.Add(Thing.Of(m, level, right * (x + wide / 2)));
                    x += wide + 0.25f;
                }
                if (person) scene.Add(Yardstick.At(right * (x + 0.4f)));
                Vector3 min = scene.Select(t => t.Min).Aggregate(Vector3.Min), max = scene.Select(t => t.Max).Aggregate(Vector3.Max);
                if (zoom is not null)
                {
                    var bones = which[0].Sculpture.Skeleton;
                    var bone = bones.Bones[bones[zoom switch { "head" => "Head", "hand" => "HandL", "foot" => "FootL", "chest" => "Chest", _ => zoom }]];
                    float s = which[0].Sculpture.Scale, r = (zoom == "head" ? 0.42f : zoom == "chest" ? 0.7f : 0.34f) * s;
                    var at = (bone.Joint + bone.End) / 2 * s + scene[0].Place.Translation;
                    (min, max) = (at - new Vector3(r), at + new Vector3(r));
                }
                return snapshot.Take(scene, View.Of(min, max, w, h, yawing, pitching, zoom is null ? 1.05f : 0.8f) with { Mode = mode, Day = night ? 0.05f : 1 }).Picture;
            }
        }
    }
}

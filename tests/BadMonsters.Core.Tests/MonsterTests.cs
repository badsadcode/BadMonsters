using System.Buffers.Binary;
using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json.Nodes;
using BadMonsters.Core;

namespace BadMonsters.Core.Tests;

/// <summary>Promises that games and texture painters rely on. Few and small on purpose: every monster takes a second or two.</summary>
public class MonsterTests
{
    public static TheoryData<string> Takes => ["hauler", "glutton", "stalker", "tripod", "gaper", "drifter", "dreamer", "brood", "thicket", "wailer", "lasher", "mauler", "mauler_biomech", "mauler_war", "brinemaw", "brinemaw_wide", "skitter", "slinger", "scorcher", "skitter_armored", "slinger_armored", "scorcher_armored", "brute", "brute_armored", "moth", "moth_armored", "moth_bat", "skitter_fed", "czerw", "slinger_fed", "scorcher_fed", "brute_fed", "moth_fed", "mite", "burrower", "weaver", "mirrorback", "choir", "leechray", "broodmother", "ironback", "ironback_longtail", "cocoon", "cocoon_fed", "nest", "nest_fed", "shade", "hollow", "siren", "vardik", "veloran"];
    /// <summary>What stands where it grew.</summary>
    public static TheoryData<string> Rooted => ["cocoon", "cocoon_fed", "nest", "nest_fed"];
    public static TheoryData<string> Moving => ["hauler", "glutton", "stalker", "tripod", "gaper", "drifter", "dreamer", "brood", "thicket", "wailer", "lasher", "mauler", "mauler_biomech", "mauler_war", "brinemaw", "brinemaw_wide", "skitter", "slinger", "scorcher", "skitter_armored", "slinger_armored", "scorcher_armored", "brute", "brute_armored", "moth", "moth_armored", "moth_bat", "skitter_fed", "slinger_fed", "scorcher_fed", "brute_fed", "moth_fed", "mite", "burrower", "weaver", "mirrorback", "choir", "leechray", "broodmother", "wirewasp", "ironback", "ironback_longtail", "shade", "hollow", "siren", "vardik", "veloran"];
    private static Recipe Of(string take) => Recipe.For(Body.All.Single(b => b.Takes.Any(t => t.Id == take)).Id, take);
    private static readonly Dictionary<string, Monster> Known = [];
    private static Monster Usual(string take)
    {
        lock (Known) return Known.TryGetValue(take, out var m) ? m : Known[take] = Monster.Make(Of(take), 0);
    }

    [Theory, MemberData(nameof(Takes))]
    public void Is_cheap_and_gets_cheaper(string take)
    {
        var levels = Usual(take).Levels;
        Assert.Equal(4, levels.Count);
        Assert.InRange(levels[0].Triangles, 1000, 6000);
        for (int i = 1; i < 4; i++) { Assert.True(levels[i].Triangles < levels[i - 1].Triangles * 0.55f); Assert.True(levels[i].Until > levels[i - 1].Until); }
        Assert.InRange(Usual(take).Sculpture.Skeleton.Bones.Count, 15, 60);
    }

    [Theory, MemberData(nameof(Takes))]
    public void Stands_on_the_ground_in_the_middle(string take)
    {
        var m = Usual(take);
        // The drifter hangs in the air, just above the ground, and the moths high enough to beat their wings.
        if (take == "drifter" || take.StartsWith("moth")) Assert.InRange(m.Bounds.Min.Y, 0.1f, 1.0f); else if (take == "leechray") Assert.InRange(m.Bounds.Min.Y, 1.0f, 2.0f); else Assert.InRange(m.Bounds.Min.Y, -0.005f, 0.01f);
        // Tentacles go where they like, so where there are such the feet have to do.
        var feet = m.Levels[0].Vertices.Where(v => v.Position.Y < 0.04f * m.Bounds.Max.Y).Select(v => v.Position.X).ToArray();
        float middle = take is "brood" or "thicket" ? (feet.Min() + feet.Max()) / 2 : (m.Bounds.Min.X + m.Bounds.Max.X) / 2;
        // A moth's wings are torn in other places on its left than on its right, and a nest is 12 m across.
        float off = take.StartsWith("moth") ? 0.06f : take.StartsWith("nest") ? 0.1f : 0.03f;
        Assert.InRange(middle, -off, off);
    }

    [Theory, MemberData(nameof(Takes))]
    public void Vertices_are_sound(string take)
    {
        var m = Usual(take);
        int bones = m.Sculpture.Skeleton.Bones.Count;
        foreach (var v in m.Levels.SelectMany(l => l.Vertices))
        {
            Assert.InRange(v.Weights.X + v.Weights.Y + v.Weights.Z + v.Weights.W, 0.999f, 1.001f);
            Assert.True(MathF.Min(MathF.Min(v.Weights.X, v.Weights.Y), MathF.Min(v.Weights.Z, v.Weights.W)) >= 0);
            Assert.True(v.Bone0 < bones && v.Bone1 < bones && v.Bone2 < bones && v.Bone3 < bones);
            Assert.InRange(v.Normal.Length(), 0.999f, 1.001f);
            var t = new Vector3(v.Tangent.X, v.Tangent.Y, v.Tangent.Z);
            Assert.InRange(t.Length(), 0.999f, 1.001f);
            Assert.InRange(Vector3.Dot(t, v.Normal), -0.01f, 0.01f);
            Assert.True(v.Uv.X is >= 0 and <= 1 && v.Uv.Y is >= 0 and <= 1);
        }
    }

    [Theory, MemberData(nameof(Moving))]
    public void Moves_without_sliding_or_sinking(string take)
    {
        var m = Usual(take);
        // The names games ask for first.
        Assert.Empty(new[] { "Idle-loop", "Walk-loop", "Run-loop", "Attack", "Death" }.Except(m.Clips.Select(c => c.FileName)));
        Assert.Equal(m.Clips.Count, m.Clips.Select(c => c.Name).Distinct().Count());
        foreach (var c in m.Clips)
        {
            var q = Motion.Check(m, c);
            // The burrower goes into the ground: that is what those are for.
            if (c.Digs) { Assert.Equal("burrower", take); Assert.True(q.Jump < 75, c.Name); continue; }
            // In the water there is no ground.
            if (c.Swims) { Assert.StartsWith("brinemaw", take); Assert.True(q.Jump < 75, $"{c.Name}: {q.Jumper} jumps {q.Jump:0} degrees"); continue; }
            Assert.True(q.Slide < 0.005f, $"{c.Name}: a foot slides {q.Slide * 100:0.0} cm");
            // The drifter drags its claws and the thicket falls on its branches: those come a little deeper. So does the hair under a dead wailer's head, and a moth's wing when it is shot down.
            Assert.True(q.Below < (take switch { "drifter" => 0.045f, "thicket" => 0.03f, "wailer" when c.Name.StartsWith("Death") => 0.06f, _ when take.StartsWith("moth") && c.Name.StartsWith("Death") => 0.03f, _ => 0.02f }), $"{c.Name}: {q.Below * 100:0.0} cm under the ground");
            Assert.True(q.Jump < 75, $"{c.Name}: {q.Jumper} jumps {q.Jump:0} degrees");
        }
        Assert.True(m.Clip("run").Speed > m.Clip("walk").Speed * 1.5f);
        Assert.NotNull(m.Clip("attack").Contact);
        Assert.Equal((180, 90, -90), (m.Clip("walkback").Heading, m.Clip("walkleft").Heading, m.Clip("walkright").Heading));
        Assert.True(m.Clip("turnleft").Turn > 20 && m.Clip("turnright").Turn < -20);
    }

    [Theory, MemberData(nameof(Rooted))]
    public void What_is_rooted_moves_but_stays(string take)
    {
        var m = Usual(take);
        Assert.Empty(new[] { "Idle-loop", "Feed" + (take.StartsWith("nest") ? "" : "-loop"), "Hit", "Grow", "Death" }.Except(m.Clips.Select(c => c.FileName)));
        Assert.NotNull(m.Clip(take.StartsWith("nest") ? "spawn" : "open").Contact);
        foreach (var c in m.Clips)
        {
            var q = Motion.Check(m, c);
            Assert.Equal(0, c.Speed);
            Assert.True(q.Below < 0.02f, $"{c.Name}: {q.Below * 100:0.0} cm under the ground");
            Assert.True(q.Jump < 75, $"{c.Name}: {q.Jumper} jumps {q.Jump:0} degrees");
        }
    }

    [Fact]
    public void The_worm_goes_through_one_hole()
    {
        var m = Usual("czerw");
        Assert.Empty(new[] { "Idle-loop", "Walk-loop", "Run-loop", "Burrow-loop", "Emerge", "Burst", "Attack", "Swallow", "Dive", "Breach", "Hit", "Death" }.Except(m.Clips.Select(c => c.FileName)));
        float unit = m.Sculpture.Scale;
        var bones = m.Sculpture.Skeleton.Bones;
        foreach (var c in m.Clips)
        {
            var q = Motion.Check(m, c);
            Assert.True(q.Jump < 75, $"{c.Name}: {q.Jumper} jumps {q.Jump:0} degrees");
            Assert.Equal(!c.Name.StartsWith("Walk"), c.Digs);
            // On the ground it is 4 m high and its hide gives a little.
            if (!c.Digs) Assert.True(q.Below < 0.03f, $"{c.Name}: {q.Below * 100:0.0} cm under the ground");
            if (c.Speed > 0 || c.Name is "Dive" or "Breach") continue;
            foreach (var f in c.Frames)
            {
                var matrices = new Posed(m.Sculpture.Skeleton, f, c.Mover, unit).Matrices();
                foreach (var v in m.Levels[2].Vertices)
                {
                    // The ribs reach into the sand around what they grab.
                    if (bones[(int)v.Bone0].Name.StartsWith("Rib")) continue;
                    var p = Posed.Skin(v, matrices) / unit;
                    if (p.Y is < -0.12f and > -0.7f) Assert.True(new Vector2(p.X, p.Z).Length() < 1.7f, $"{c.Name}: {bones[(int)v.Bone0].Name} is in the ground {p.X:0.0}, {p.Z:0.0} from the hole");
                }
            }
        }
        // Steers to the side that the clip says: its front is there first.
        int head = m.Sculpture.Skeleton["Head"];
        float Aside(string name) { var c = m.Clip(name); return c.Frames.Average(f => new Posed(m.Sculpture.Skeleton, f, c.Mover, unit).Joints[head].X); }
        Assert.True(m.Clip("runarcl").Turn > 15 && Aside("runarcl") > unit * 0.5f);
        Assert.True(m.Clip("runarcr").Turn < -15 && Aside("runarcr") < -unit * 0.5f);
        // The mouth is down when the strike counts, and wide open.
        var strike = m.Clip("attack");
        var there = new Posed(m.Sculpture.Skeleton, strike.At(strike.Contact!.Value), strike.Mover, unit);
        Assert.InRange(there.Joints[m.Sculpture.Skeleton["Neck"]].Y, 0, unit * 0.9f);
    }

    [Fact]
    public void The_worm_ends_where_its_next_movement_begins()
    {
        var m = Usual("czerw");
        var bones = m.Sculpture.Skeleton;
        Vector3[] At(Clip c, int frame) => new Posed(bones, c.Frames[frame], c.Mover, m.Sculpture.Scale).Joints;
        var idle = At(m.Clip("idle"), 0);
        foreach (string name in (string[])["Emerge", "Burst", "Attack", "Slam", "Sweep", "Swallow", "Roar", "Listen", "Hit"])
        {
            var end = At(m.Clip(name), m.Clip(name).Frames.Length - 1);
            for (int b = 0; b < end.Length; b++) Assert.True(Vector3.Distance(end[b], idle[b]) < 0.1f * m.Sculpture.Scale, $"{name}: {bones.Bones[b].Name} ends elsewhere");
        }
        // Nothing of it is left to see.
        foreach (string name in (string[])["Dive", "Sink", "Breach", "DeathSink"]) Assert.True(At(m.Clip(name), m.Clip(name).Frames.Length - 1).Skip(1).Max(j => j.Y) < -m.Sculpture.Scale, name);
    }

    [Fact]
    public void A_fed_nest_grows_instead_of_shrinking_to_its_height()
    {
        var (hungry, fed) = (Usual("nest").Bounds, Usual("nest_fed").Bounds);
        Assert.True(fed.Max.Y > hungry.Max.Y && fed.Max.X - fed.Min.X > hungry.Max.X - hungry.Min.X);
    }

    [Theory, MemberData(nameof(Takes))]
    public void Texture_layout_is_paintable(string take)
    {
        var q = Fitting.Check(Usual(take));
        Assert.True(q.Overlap < 0.004f, $"{q.Overlap:P2} overlaps");
        Assert.True(q.Flipped < 0.001f, $"{q.Flipped:P2} is upside down");
        Assert.True(q.Uneven < 1.4f, $"stretched {q.Uneven:0.00} : 1");
    }

    [Fact]
    public void Sliders_and_seeds_keep_the_places_in_the_texture()
    {
        var usual = Usual("stalker");
        var other = Monster.Make(Recipe.For("brute", "stalker").With("fat", 1).With("arms", -1).With("height", 6) with { Seed = 9 }, 0);
        for (int c = 0; c < usual.Dense.Count; c++) Assert.Equal(usual.Dense[c].Uvs, other.Dense[c].Uvs);
        Assert.True(Fitting.Compare(usual, other).Stretched < 1.5f);
    }

    [Theory, InlineData("tripod"), InlineData("gaper"), InlineData("drifter"), InlineData("dreamer"), InlineData("brood"), InlineData("thicket"), InlineData("lasher"), InlineData("mauler"), InlineData("mauler_biomech"), InlineData("mauler_war"), InlineData("brinemaw"), InlineData("brinemaw_wide"), InlineData("skitter"), InlineData("slinger"), InlineData("skitter_armored"), InlineData("slinger_armored"), InlineData("scorcher"), InlineData("scorcher_armored"), InlineData("brute"), InlineData("brute_armored"), InlineData("moth"), InlineData("moth_armored"), InlineData("moth_bat"), InlineData("skitter_fed"), InlineData("slinger_fed"), InlineData("scorcher_fed"), InlineData("brute_fed"), InlineData("moth_fed"), InlineData("mite"), InlineData("burrower"), InlineData("weaver"), InlineData("mirrorback"), InlineData("choir"), InlineData("leechray"), InlineData("broodmother"), InlineData("ironback"), InlineData("ironback_longtail"), InlineData("wirewasp"), InlineData("czerw"), InlineData("cocoon"), InlineData("nest"), InlineData("nest_fed"), InlineData("shade"), InlineData("hollow"), InlineData("siren"), InlineData("vardik"), InlineData("veloran")]
    public void Aliens_keep_the_places_in_the_texture_too(string take)
    {
        var usual = Usual(take);
        var other = Monster.Make(Of(take).With("bulk", 1).With("limbs", -1).With("body", 1).With("mouth", -1).With("spikes", 1) with { Seed = 9 }, 0);
        for (int c = 0; c < usual.Dense.Count; c++) Assert.Equal(usual.Dense[c].Uvs, other.Dense[c].Uvs);
        Assert.True(Fitting.Check(other).Flipped < 0.002f);
    }

    [Fact]
    public void Pistons_stay_together_and_the_saw_turns()
    {
        var m = Usual("mauler_biomech");
        var skeleton = m.Sculpture.Skeleton;
        // Barrel and rod together are 1.21 of the way at least: longer would pull them apart. At half the way both ends have gone as far as they can.
        foreach (var clip in m.Clips)
            foreach (string n in (string[])["1", "2", "3"])
            {
                int barrel = skeleton["Piston" + n], rod = skeleton["Rod" + n];
                float rest = Vector3.Distance(skeleton.Bones[barrel].Joint, skeleton.Bones[rod].Joint);
                foreach (var f in clip.Frames)
                {
                    var p = new Posed(skeleton, f, clip.Mover);
                    var way = p.Joints[rod] - p.Joints[barrel];
                    Assert.True(way.Length() / rest is > 0.48f and < 1.21f || n != "2" && way.Length() / rest is > 0.75f and < 1.29f, $"{clip.Name}: piston {n} is {way.Length() / rest:0.00} of its length");
                    Assert.True(Vector3.Dot(Vector3.Normalize(way), Vector3.Normalize(Vector3.Transform(skeleton.Bones[barrel].End - skeleton.Bones[barrel].Joint, p.Turns[barrel]))) > 0.999f, $"{clip.Name}: piston {n} looks elsewhere");
                }
            }
        int saw = skeleton["Saw"];
        Assert.Contains(m.Clip("attack").Frames, f => MathF.Abs(f.Turns[saw].W) < 0.5f);
        // As in the picture of the metal in a file: some of it is bare, and none on the plain one.
        Assert.Contains(m.Sculpture.Parts, p => p.Slot == Slot.Steel);
        Assert.DoesNotContain(Usual("mauler").Sculpture.Parts, p => p.Slot == Slot.Steel);
    }

    [Fact]
    public void A_flyer_says_how_high_it_flies()
    {
        static string Json(string take) { var glb = Exporter.ToGlb(Usual(take), false); return Encoding.UTF8.GetString(glb, 20, BinaryPrimitives.ReadInt32LittleEndian(glb.AsSpan(12))); }
        Assert.Contains("\"middle\":1.3", Json("moth"));
        Assert.Contains("\"middle\":2.", Json("leechray"));
        Assert.DoesNotContain("\"middle\"", Json("skitter"));
    }

    [Fact]
    public void The_brine_maw_goes_from_land_to_water_and_back()
    {
        var m = Usual("brinemaw");
        var bones = m.Sculpture.Skeleton;
        float unit = m.Sculpture.Scale, water = m.Sculpture.Waterline!.Value * unit;
        Assert.Empty(new[] { "Gallop-loop", "GallopFast-loop", "Float-loop", "Swim-loop", "SwimFast-loop", "Lurk-loop", "Sink", "Rise", "SwimAttack", "DeathRoll", "SwimDeath", "Launch", "Ashore", "Ambush" }.Except(m.Clips.Select(c => c.FileName)));
        Assert.DoesNotContain(m.Clips, c => c.Swims && c.Name is "Idle" or "Walk" or "Launch" or "Ashore" or "Ambush");
        Vector3[] At(string name, bool end) { var c = m.Clip(name); return new Posed(bones, c.Frames[end ? c.Frames.Length - 1 : 0], c.Mover, unit).Joints; }
        // Trunk and legs. Tail and whiskers swing on, a game blends those. Arms and legs hang a little lower where there is no ground.
        int[] firm = [.. Enumerable.Range(0, bones.Bones.Count).Where(b => !bones.Bones[b].Name.StartsWith("Tail") && !bones.Bones[b].Name.StartsWith("Feeler"))];
        void Same(string one, bool oneEnd, string other) { var (a, b) = (At(one, oneEnd), At(other, false)); foreach (int i in firm) Assert.True(Vector3.Distance(a[i], b[i]) < (bones.Bones[i].Name[..^1] is "Hand" or "Foot" or "LowerArm" or "LowerLeg" ? 0.25f : 0.12f) * unit, $"{one} and {other}: {bones.Bones[i].Name} is {Vector3.Distance(a[i], b[i]):0.00} m elsewhere"); }
        Same("launch", false, "idle"); Same("launch", true, "float"); Same("ashore", false, "float"); Same("ashore", true, "idle");
        Same("sink", false, "float"); Same("sink", true, "lurk"); Same("rise", false, "lurk"); Same("rise", true, "float"); Same("ambush", false, "lurk"); Same("ambush", true, "idle");
        Same("swimattack", true, "float"); Same("deathroll", true, "float");
        // Afloat its back is dry and its belly wet. Lurking, only the eyes and the sail look out.
        float eye = m.Sculpture.Landmarks["eye L"].Y * unit - m.Sculpture.Skeleton.Bones[bones["Head"]].Joint.Y * unit;
        Assert.InRange(At("float", false)[bones["Head"]].Y + eye - water, 0.2f, 1);
        Assert.InRange(At("lurk", false)[bones["Head"]].Y + eye - water, -0.1f, 0.25f);
    }

    [Fact]
    public void The_corners_of_the_wide_maw_run_back_along_its_head()
    {
        // The last teeth stand where the corners are.
        static float Last(string take) { var level = Usual(take).Levels[0]; return level.Runs.Where(r => r.Slot == Slot.Teeth).SelectMany(r => level.Indices.Skip(r.First).Take(r.Count)).Min(i => level.Vertices[i].Position.Z); }
        Assert.True(Last("brinemaw_wide") < Last("brinemaw") - 0.15f, $"{Last("brinemaw_wide"):0.00} against {Last("brinemaw"):0.00} m");
    }

    [Theory, InlineData("hauler"), InlineData("wailer"), InlineData("brinemaw"), InlineData("mauler_war"), InlineData("tripod"), InlineData("ironback"), InlineData("shade"), InlineData("hollow"), InlineData("siren"), InlineData("vardik"), InlineData("veloran")]
    public void Eyes_lie_deeper_when_told_to_and_stay_in_the_head(string take)
    {
        static Vector3 Eye(Recipe r) { var body = r.Family.Sculpt(r); return body.Landmarks.First(l => l.Key.StartsWith("eye")).Value; }
        var usual = Eye(Of(take));
        float In(float by) { var p = Eye(Of(take).With("sockets", by)); return new Vector2(p.X, p.Z).Length(); }
        Assert.True(In(1) < In(0) && In(0) < In(-1), $"{In(1):0.000}, {In(0):0.000}, {In(-1):0.000}");
        Assert.True(Vector3.Distance(Eye(Of(take).With("sockets", 1)), usual) < 0.15f);
        Assert.Contains(Of(take).Family.SlidersOf(take), s => s.Key == "angry");
    }

    [Fact]
    public void The_ironback_raises_its_slabs_to_threaten_and_shuts_them_when_braced()
    {
        var m = Usual("ironback");
        var bones = m.Sculpture.Skeleton;
        int[] slabs = [.. Enumerable.Range(0, bones.Bones.Count).Where(b => bones.Bones[b].Name.StartsWith("Plate"))];
        Assert.Equal(18, slabs.Length);
        // How far the slabs turn from how they lie, all added up.
        float Turned(string clip) => m.Clip(clip).Frames.Max(f => slabs.Sum(b => 2 * MathF.Acos(MathF.Min(1, MathF.Abs(f.Turns[b].W)))));
        Assert.True(Turned("threaten") > 2 * Turned("braced"), $"{Turned("threaten"):0.00} against {Turned("braced"):0.00}");
        Assert.Empty(new[] { "ChargeStart", "Charge-loop", "ChargeHit", "ChargeCrash", "Stunned-loop", "Recover", "Brace", "Braced-loop", "BracedHit", "Unbrace" }.Except(m.Clips.Select(c => c.FileName)));
    }

    [Fact]
    public void The_vardik_raises_its_spines_to_warn_and_lays_them_down_to_sneak()
    {
        var m = Usual("vardik");
        var bones = m.Sculpture.Skeleton;
        int[] quills = [.. Enumerable.Range(0, bones.Bones.Count).Where(b => bones.Bones[b].Name.StartsWith("Quill"))];
        Assert.Equal(23, quills.Length);
        // How far the ends of the spines stand from their parents' joints along the way out of the skin, against how they lie at rest: up is more.
        float Up(string clip)
        {
            float sum = 0;
            var frames = m.Clip(clip).Frames;
            foreach (var f in frames)
            {
                var p = new Posed(bones, f, m.Clip(clip).Mover);
                foreach (int b in quills)
                {
                    var bone = bones.Bones[b];
                    var rest = Vector3.Normalize(bone.End - bone.Joint);
                    var parent = bones.Bones[bone.Parent];
                    var along = Vector3.Normalize(parent.End - parent.Joint);
                    var out_ = Vector3.Normalize(rest - along * Vector3.Dot(rest, along));
                    sum += Vector3.Dot(Vector3.Transform(rest, p.Turns[b]), Vector3.Transform(out_, p.Turns[bone.Parent])) - Vector3.Dot(rest, out_);
                }
            }
            return sum / frames.Length / quills.Length;
        }
        float sneak = Up("sneak"), idle = Up("idle"), warn = Up("warn"), threaten = Up("threaten");
        Assert.True(sneak < idle - 0.05f && idle < warn - 0.1f && warn < threaten - 0.05f, $"{sneak:0.00}, {idle:0.00}, {warn:0.00}, {threaten:0.00}");
    }

    [Fact]
    public void The_coat_of_the_vardik_changes_its_colours_and_nothing_else()
    {
        static Recipe Coat(float by) => Of("vardik").With("coat", by);
        static Vector3 Spines(float by) => Coat(by).Family.Swatches(Coat(by)).Single(s => s.Key == "shell").Color;
        Assert.True(Spines(0).X > Spines(0).Z * 2 && Spines(-1).Y > Spines(0).Y * 1.3f && Spines(1).Z > Spines(1).X, $"{Spines(-1)}, {Spines(0)}, {Spines(1)}");
        Vector3[] Shape(float by) => [.. Monster.Make(Coat(by), 0).Levels[0].Vertices.Select(v => v.Position)];
        Assert.Equal(Shape(0), Shape(1));
    }

    [Fact]
    public void The_veloran_reaches_grass_and_leaves_and_fans_its_crest()
    {
        var m = Usual("veloran");
        var bones = m.Sculpture.Skeleton;
        float Scale = m.Sculpture.Scale;
        Vector3 End(Posed p, int b) => p.Joints[b] + Vector3.Transform(bones.Bones[b].End - bones.Bones[b].Joint, p.Turns[b]);
        float[] All(string clip, Func<Posed, float> what) { var c = m.Clip(clip); return [.. c.Frames.Select(f => what(new Posed(bones, f with { Shift = f.Shift / Scale }, c.Mover)))]; }
        float Nose(Posed p) => End(p, bones["Head"]).Y;
        float Wide(Posed p) => End(p, bones["CrestL"]).X - End(p, bones["CrestR"]).X;
        Assert.True(All("graze", Nose).Max() < 0.25f, $"{All("graze", Nose).Max():0.00}");
        Assert.True(All("browse", Nose).Max() > All("idle", Nose).Max() + 0.15f);
        Assert.True(All("threaten", Wide).Average() > All("idle", Wide).Average() * 1.2f, $"{All("threaten", Wide).Average():0.00} against {All("idle", Wide).Average():0.00}");
    }

    [Fact]
    public void A_veloran_without_moss_keeps_its_places_in_the_texture()
    {
        var bare = Monster.Make(Of("veloran").With("moss", 0), 0);
        for (int c = 0; c < bare.Dense.Count; c++) Assert.Equal(Usual("veloran").Dense[c].Uvs, bare.Dense[c].Uvs);
    }

    [Theory, InlineData("ironback", "sprint"), InlineData("ironback_longtail", "sprint"), InlineData("gaper", "sprintleap"), InlineData("mauler", "sprintleap"), InlineData("mauler_biomech", "sprintleap"), InlineData("mauler_war", "sprintleap"), InlineData("brinemaw", "sprintleap"), InlineData("shade", "sprintleap"), InlineData("hollow", "sprintleap"), InlineData("vardik", "sprintleap")]
    public void Some_sprint_in_leaps(string take, string name)
    {
        var m = Usual(take);
        var clip = m.Clip(name);
        float[] high = [.. clip.Frames.Select(f => f.Shift.Y)];
        // No two feet land together.
        int[] feet = [.. clip.Planted.SelectMany(p => p).Distinct()];
        Assert.Equal(4, feet.Select(f => Enumerable.Range(0, high.Length).First(i => clip.Planted[i].Contains(f) && !clip.Planted[(i + high.Length - 1) % high.Length].Contains(f))).Distinct().Count());
        // All feet in the air for about half of it, once, and highest in the middle of that.
        int[] air = [.. Enumerable.Range(0, high.Length).Where(i => clip.Planted[i].Length == 0)];
        Assert.InRange(air.Length / (float)high.Length, 0.40f, 0.60f);
        Assert.Equal(air.Length - 1, air[^1] - air[0]);
        Assert.InRange(Array.IndexOf(high, high.Max()), air[0] + air.Length / 4, air[^1] - air.Length / 4);
        Assert.True(high.Max() - high.Min() > 0.25f * m.Sculpture.Scale, $"{high.Max() - high.Min():0.00} m");
    }

    [Theory, InlineData("shade", "sprint"), InlineData("vardik", "sprint"), InlineData("vardik", "run"), InlineData("veloran", "sprint"), InlineData("veloran", "run"), InlineData("hollow", "sprint"), InlineData("gaper", "sprint"), InlineData("mauler", "sprint"), InlineData("mauler_biomech", "sprint"), InlineData("ironback", "run"), InlineData("brinemaw", "gallop"), InlineData("brinemaw", "gallopfast")]
    public void A_staggered_gallop_sets_its_front_paws_down_apart(string take, string name)
    {
        var m = Usual(take);
        // Which part of the cycle lies between the landings of the two front paws.
        float Between(string clip)
        {
            var c = m.Clip(clip);
            int n = c.Planted.Length;
            int Lands(string hand) { int b = m.Sculpture.Skeleton[hand]; return Enumerable.Range(0, n).First(i => c.Planted[i].Contains(b) && !c.Planted[(i + n - 1) % n].Contains(b)); }
            return (Lands("HandR") - Lands("HandL") + n) % n / (float)n;
        }
        Assert.InRange(Between(name + "2"), 0.15f, 0.27f);
        Assert.True(Between(name) < 0.14f);
        // The same way in the same time, so a game can swap one for the other.
        Assert.Equal(m.Clip(name).Duration, m.Clip(name + "2").Duration);
        Assert.Equal(m.Clip(name).Speed, m.Clip(name + "2").Speed, 0.01f);
    }

    [Fact]
    public void The_hollow_stalker_waits_low_and_rises_to_its_full_height()
    {
        var m = Usual("hollow");
        float Head(string clip, float at) { var c = m.Clip(clip); return new Posed(m.Sculpture.Skeleton, c.Frames[(int)(at * (c.Frames.Length - 1))], c.Mover).Joints[m.Sculpture.Skeleton["Head"]].Y; }
        float low = Head("idle", 0), tall = Head("standing", 0);
        Assert.True(tall > low * 1.5f, $"{low:0.00} to {tall:0.00} m");
        Assert.Equal(low, Head("standup", 0), 0.02f);
        Assert.Equal(tall, Head("standup", 1), 0.03f);
        Assert.Equal(tall, Head("getdown", 0), 0.03f);
        Assert.Equal(low, Head("getdown", 1), 0.02f);
    }

    [Theory, InlineData(3u), InlineData(6u), InlineData(9u)]
    public void Hollow_stalkers_of_other_seeds_keep_their_knees_out_of_the_ground(uint seed)
    {
        var one = Monster.Make(Of("hollow") with { Seed = seed }, 0);
        foreach (string clip in new[] { "run", "sprint", "sprintleap", "jump", "pounce", "death2" }) Assert.True(Motion.Check(one, one.Clip(clip)).Below < 0.02f, clip);
    }

    [Fact]
    public void The_fungal_siren_hides_under_its_cap_and_gets_up_again()
    {
        var m = Usual("siren");
        float Head(string clip, float at) { var c = m.Clip(clip); return new Posed(m.Sculpture.Skeleton, c.Frames[(int)(at * (c.Frames.Length - 1))], c.Mover).Joints[m.Sculpture.Skeleton["Head"]].Y; }
        float tall = Head("idle", 0), low = Head("hidden", 0);
        Assert.True(tall > low * 1.5f, $"{low:0.00} to {tall:0.00} m");
        Assert.Equal(tall, Head("hide", 0), 0.03f);
        Assert.Equal(low, Head("hide", 1), 0.02f);
        Assert.Equal(low, Head("unfold", 0), 0.02f);
        Assert.Equal(tall, Head("unfold", 1), 0.03f);
    }

    [Theory, InlineData(1u), InlineData(4u), InlineData(7u)]
    public void Chest_and_hips_of_the_siren_are_always_grown_over(uint seed)
    {
        // Small shelves on a large body are the least it can wear.
        var r = Of("siren") with { Seed = seed };
        foreach (string key in new[] { "mantle", "skirt" }) r = r.With(key, -1);
        var body = r.With("body", 1).Family.Sculpt(r.With("body", 1));
        var skin = body.Parts.Single(p => p.Name == "body");
        Part[] shelves = [.. body.Parts.Where(p => p.Slot == Slot.Chitin && p.Solid is not null && !p.Name.StartsWith("gills"))];
        Bone chest = body.Skeleton.Bones[body.Skeleton["Chest"]], hips = body.Skeleton.Bones[body.Skeleton["Hips"]];
        foreach (var (at, way) in new[] { (Vector3.Lerp(chest.Joint, chest.End, 0.62f), 1f), (Vector3.Lerp(chest.Joint, chest.End, 0.40f), 1f), (hips.Joint + new Vector3(0, 0.03f, 0), 1f), (hips.Joint, -1f) })
            foreach (float x in new[] { -0.07f, 0, 0.07f })
            {
                // Looks at it from far away. Something that grew there has to be in the way.
                var p = at + new Vector3(x, 0, 2 * way);
                while (p.Z * way > -0.5f && skin.Skin(p) > 0.003f && shelves.All(s => s.Skin(p) > 0.003f || s.Solid!(p) > 0.006f)) p.Z -= way * 0.003f;
                Assert.True(skin.Skin(p) > 0.003f, $"bare at {p}");
            }
    }

    [Theory, InlineData(2u), InlineData(5u), InlineData(8u)]
    public void Every_one_of_the_herd_is_another_animal_and_keeps_its_chin_up(uint seed)
    {
        var (one, design) = (Monster.Make(Of("shade") with { Seed = seed }, 64), Usual("shade"));
        Assert.Equal(design.Sculpture.Skeleton.Bones.Count, one.Sculpture.Skeleton.Bones.Count);
        Assert.NotEqual(design.Sculpture.Landmarks["nose"], one.Sculpture.Landmarks["nose"]);
        foreach (string clip in new[] { "eat", "drag", "threaten", "sprintleap" }) Assert.True(Motion.Check(one, one.Clip(clip)).Below < 0.02f, clip);
    }

    [Fact]
    public void Only_what_glows_has_a_texture_for_it()
    {
        static string Json(Recipe r) { var glb = Exporter.ToGlb(Monster.Make(r, 64), false); return Encoding.UTF8.GetString(glb, 20, BinaryPrimitives.ReadInt32LittleEndian(glb.AsSpan(12))); }
        Assert.Contains("emissiveTexture", Json(Of("gaper")));
        Assert.DoesNotContain("emissive", Json(Of("gaper").With("glow", 0)));
        Assert.DoesNotContain("emissive", Json(Of("hauler")));
    }

    [Fact]
    public void Slinger_lets_go_of_its_acid_when_the_throw_counts()
    {
        var m = Usual("slinger");
        var throwing = m.Clip("throw");
        int glob = m.Sculpture.Skeleton["Glob"];
        float Size(float seconds) => throwing.At(seconds).Sizes![glob];
        Assert.True(Size(throwing.Contact!.Value - 0.05f) > 1.2f);
        Assert.True(Size(throwing.Contact.Value + 0.08f) < 0.1f);
        Assert.Equal(1, Size(throwing.Duration), 0.01f);
        // Nothing else has bones that change their size, and their files stay free of it.
        Assert.Null(Usual("skitter").Clip("attack").Frames[0].Sizes);
    }

    [Theory, InlineData("death"), InlineData("death2")]
    public void Scorcher_bursts_when_it_dies(string clip)
    {
        var m = Usual("scorcher");
        var dying = m.Clip(clip);
        int belly = m.Sculpture.Skeleton["Belly"];
        float Size(float seconds) => dying.At(seconds).Sizes![belly];
        Assert.True(Size(dying.Contact!.Value - 0.05f) > 1.2f);
        Assert.True(Size(dying.Contact.Value + 0.10f) < 0.7f);
        Assert.True(Size(dying.Duration) < 0.5f);
    }

    [Fact]
    public void Same_recipe_makes_the_same_file()
    {
        var r = Recipe.For("brute", "hauler").With("bulk", 0.5f) with { Seed = 7 };
        byte[] a = Exporter.ToGlb(Monster.Make(r, 128), false), b = Exporter.ToGlb(Monster.Make(Recipe.FromJson(r.ToJson()), 128), false);
        Assert.True(a.AsSpan().SequenceEqual(b));
        Assert.False(a.AsSpan().SequenceEqual(Exporter.ToGlb(Monster.Make(r with { Seed = 8 }, 128), false)));
    }

    [Fact]
    public void File_holds_what_games_look_for()
    {
        // Half of the world writes decimals with a comma.
        CultureInfo.CurrentCulture = new CultureInfo("pl-PL");
        var glb = Exporter.ToGlb(Monster.Make(Recipe.For("brute", "glutton"), 64), true);
        int length = BinaryPrimitives.ReadInt32LittleEndian(glb.AsSpan(12));
        var root = JsonNode.Parse(Encoding.UTF8.GetString(glb, 20, length))!;
        var levels = root["nodes"]!.AsArray().Where(n => n!["mesh"] is not null).ToArray();
        Assert.Equal(["LOD0", "LOD1", "LOD2", "LOD3"], levels.Select(n => (string)n!["name"]!));
        Assert.All(levels, n => { Assert.True((double)n!["extras"]!["maxDistance"]! > 1); Assert.Equal(0, (int)n["skin"]!); });
        Assert.Contains("Skin", root["materials"]!.AsArray().Select(m => (string)m!["name"]!));
        Assert.Contains("Teeth", root["materials"]!.AsArray().Select(m => (string)m!["name"]!));
        Assert.Equal(39, root["skins"]![0]!["joints"]!.AsArray().Count);
        var moves = root["animations"]!.AsArray();
        var attack = moves.Single(a => (string)a!["name"]! == "Attack")!;
        Assert.All(moves, a => { Assert.Equal(((string)a!["name"]!).EndsWith("-loop"), (bool)a["extras"]!["loop"]!); Assert.True((double)a["extras"]!["speed"]! >= 0); });
        Assert.True((double)attack["extras"]!["contact"]! > 0);
        Assert.Null(root["extensionsRequired"]);
    }

    [Theory, InlineData("stalker"), InlineData("gaper"), InlineData("mauler"), InlineData("mauler_biomech"), InlineData("brood"), InlineData("skitter"), InlineData("moth")]
    public void Sizes_of_parts_keep_texture_triangles_and_ground(string take)
    {
        var (usual, r) = (Usual(take), Of(take));
        var parts = Proportions.Of(r.Family, take);
        Assert.NotEmpty(parts);
        // The biomech gets the same mix as the plain mauler. A larger saw on this larger arm would reach the ground.
        int n = 0;
        foreach (var p in parts) r = r.With(p.Key, p.Key is "pistons-thick" or "saw-size" ? 0 : n++ % 3 - 1);
        var other = Monster.Make(r, 0);
        for (int l = 0; l < 4; l++)
        {
            Assert.Equal(usual.Levels[l].Indices, other.Levels[l].Indices);
            Assert.Equal(usual.Levels[l].Vertices.Select(v => v.Uv), other.Levels[l].Vertices.Select(v => v.Uv));
        }
        Assert.NotEqual(usual.Bounds.Max, other.Bounds.Max);
        if (take == "moth") Assert.True(other.Bounds.Min.Y > 0.1f); else Assert.InRange(other.Bounds.Min.Y, -0.02f, 0.02f);
        Assert.All(other.Levels[0].Vertices, v => { Assert.InRange(v.Normal.Length(), 0.999f, 1.001f); Assert.InRange(new Vector3(v.Tangent.X, v.Tangent.Y, v.Tangent.Z).Length(), 0.999f, 1.001f); });
        foreach (string clip in (string[])["walk", "run"]) Assert.True(Motion.Check(other, other.Clip(clip)).Slide < 0.02f, clip);
    }

    [Fact]
    public void One_part_changes_and_the_rest_does_not()
    {
        float Of(Monster m, string bone) => Vector3.Distance(m.Sculpture.Skeleton.Bones[m.Sculpture.Skeleton[bone]].Joint, m.Sculpture.Skeleton.Bones[m.Sculpture.Skeleton[bone]].End);
        var (usual, longer) = (Usual("stalker"), Monster.Make(MonsterTests.Of("stalker").With("forearm-long", 1), 0));
        Assert.Equal(1.4f, Of(longer, "LowerArmL") / Of(usual, "LowerArmL"), 0.01f);
        Assert.Equal(1, Of(longer, "HandL") / Of(usual, "HandL"), 0.01f);
        Assert.Equal(1, Of(longer, "LowerLegL") / Of(usual, "LowerLegL"), 0.01f);
    }

    [Fact]
    public void No_slider_has_an_end()
    {
        var r = Of("hauler").With("jaw", 4).With("arms", -5).With("forearm-thick", 6).With("neck-long", -4).With("height", 40);
        Assert.Equal(["Forearms", "Height", "Jaw", "Arm length", "Neck"], r.Beyond.Select(s => s.Label).OrderBy(l => Array.IndexOf(["Forearms", "Height", "Jaw", "Arm length", "Neck"], l)));
        Assert.Equal(r.ToJson(), Recipe.FromJson(r.ToJson()).ToJson());
        Assert.All(Monster.Make(r, 0).Levels[0].Vertices, v => Assert.True(float.IsFinite(v.Position.LengthSquared() + v.Normal.LengthSquared())));
        Assert.Throws<FormatException>(() => r.With("jaw", float.NaN));
        Assert.Throws<FormatException>(() => r.With("height", 0));
    }

    [Fact]
    public void Says_when_movements_no_longer_hold()
    {
        Assert.Empty(Motion.Trouble(Usual("skitter")));
        Assert.NotEmpty(Motion.Trouble(Monster.Make(Of("skitter").With("shears-size", 6), 0)));
    }

    [Theory, InlineData("mauler"), InlineData("hauler"), InlineData("skitter")]
    public void Fur_is_optional_and_leaves_the_body_alone(string take)
    {
        var bald = Usual(take);
        Assert.Empty(bald.Fur);
        var m = Monster.Make(Of(take).With("fur", 1).With("fur-wild", 1), 0);
        Assert.Equal(3, m.Fur.Count);
        Assert.InRange(m.Fur[0].Triangles, 800, 3600);
        for (int i = 1; i < 3; i++) Assert.True(m.Fur[i].Triangles < m.Fur[i - 1].Triangles * 0.55f);
        Assert.Equal(bald.Levels[0].Vertices.Select(v => v.Position), m.Levels[0].Vertices.Select(v => v.Position));
        int bones = m.Sculpture.Skeleton.Bones.Count;
        Assert.All(m.Fur.SelectMany(l => l.Vertices), v =>
        {
            Assert.InRange(v.Weights.X + v.Weights.Y + v.Weights.Z + v.Weights.W, 0.999f, 1.001f);
            Assert.InRange(v.Normal.Length(), 0.999f, 1.001f);
            Assert.True(v.Bone0 < bones && v.Color.X is >= 0 and <= 1 && v.Uv.X is >= 0 and <= 1 && float.IsFinite(v.Position.LengthSquared()));
        });
        // The front of a strip looks away from the skin, or games light it from the wrong side.
        var (at, corners) = (m.Fur[0].Vertices, m.Fur[0].Indices);
        int outward = Enumerable.Range(0, m.Fur[0].Triangles).Count(t => Vector3.Dot(Vector3.Cross(at[corners[t * 3 + 1]].Position - at[corners[t * 3]].Position, at[corners[t * 3 + 2]].Position - at[corners[t * 3]].Position), at[corners[t * 3]].Normal) > 0);
        Assert.True(outward > m.Fur[0].Triangles * 0.95f);
        // Roots stay where they are, tips can sway.
        Assert.All(m.Fur[0].Vertices, v => Assert.Equal(v.Uv.Y > 0.99f, v.Sway.X == 0));
        Assert.All(Monster.Make(m.Recipe.With("fur-soft", 0), 0).Fur[0].Vertices, v => Assert.Equal(0, v.Sway.X));
        Assert.InRange(Monster.Make(m.Recipe.With("fur-dense", 1), 0).Fur[0].Triangles, m.Fur[0].Triangles * 2.5f, m.Fur[0].Triangles * 3.5f);
        Assert.Equal(m.Fur[0].Vertices, Monster.Make(m.Recipe, 0).Fur[0].Vertices);
    }

    [Fact]
    public void Fur_can_be_shaved_off_one_part_and_pushed_past_its_ends()
    {
        int On(Monster m, string bone) => m.Fur[0].Vertices.Count(v => v.Bone0 == m.Sculpture.Skeleton[bone]);
        Assert.True(On(Monster.Make(Of("hauler").With("fur", 1), 0), "Chest") > 40);
        Assert.Equal(0, On(Monster.Make(Of("hauler").With("fur", 1).With("fur-chest", -1), 0), "Chest"));
        var wild = Of("hauler");
        foreach (var s in Fur.Of(wild.Family, "hauler")) wild = wild.With(s.Key, 8);
        Assert.All(Monster.Make(wild, 0).Fur[0].Vertices, v => Assert.True(float.IsFinite(v.Position.LengthSquared() + v.Normal.LengthSquared())));
        foreach (var s in Fur.Of(wild.Family, "hauler")) if (s.Key != "fur") wild = wild.With(s.Key, -8);
        Assert.Empty(Monster.Make(wild, 0).Fur);
    }

    [Fact]
    public void Fur_is_a_material_of_its_own_in_the_file()
    {
        static JsonNode Json(Recipe r) { var glb = Exporter.ToGlb(Monster.Make(r, 64), false); return JsonNode.Parse(Encoding.UTF8.GetString(glb, 20, BinaryPrimitives.ReadInt32LittleEndian(glb.AsSpan(12))))!; }
        var root = Json(Of("mauler").With("fur", 0.5f));
        var fur = root["materials"]!.AsArray().Single(m => (string)m!["name"]! == "Fur")!;
        Assert.Equal("MASK", (string)fur["alphaMode"]!);
        Assert.Equal([2, 2, 2, 1], root["meshes"]!.AsArray().Select(m => m!["primitives"]!.AsArray().Count));
        Assert.NotNull(root["meshes"]![0]!["primitives"]![1]!["attributes"]!["COLOR_0"]);
        Assert.NotNull(root["meshes"]![0]!["primitives"]![1]!["attributes"]!["TEXCOORD_1"]);
        Assert.Null(root["extensionsRequired"]);
        Assert.DoesNotContain("Fur", Json(Of("mauler"))["materials"]!.AsArray().Select(m => (string)m!["name"]!));
    }

    [Fact]
    public void Glass_wings_are_a_material_of_their_own_in_the_file()
    {
        static JsonNode Json(byte[] glb) => JsonNode.Parse(Encoding.UTF8.GetString(glb, 20, BinaryPrimitives.ReadInt32LittleEndian(glb.AsSpan(12))))!;
        var wasp = Usual("wirewasp").Painted(64);
        foreach (bool separate in new[] { false, true })
        {
            var root = Json(Exporter.ToGlb(wasp, separate));
            Assert.Equal("Wings", (string)root["materials"]!.AsArray().Single(m => m!["alphaMode"] is not null)!["name"]!);
            Assert.All(root["meshes"]!.AsArray(), m => Assert.True(m!["primitives"]!.AsArray().Count > 1));
            Assert.Null(root["extensionsRequired"]);
        }
        // They come last at every level, some of them can be seen through, and nothing else can.
        Assert.All(wasp.Levels, l => Assert.InRange(l.Solid, 3, l.Indices.Length - 3));
        var clear = wasp.Textures!.Color.Pixels.Where((_, i) => i % 4 == 3).Count(a => a < 200);
        Assert.InRange(clear, 64 * 64 / 50, 64 * 64 / 2);
        Assert.Single(Json(Exporter.ToGlb(Usual("moth"), false))["materials"]!.AsArray());
    }

    [Fact]
    public void The_wasp_takes_off_and_comes_down_again()
    {
        var m = Usual("wirewasp");
        float High(string clip, bool end) { var c = m.Clip(clip); return c.Frames[end ? ^1 : 0].Shift.Y; }
        float air = High("hover", false);
        Assert.InRange(air, 0.7f, 0.9f);
        Assert.InRange(High("takeoff", false), -0.02f, 0.02f); Assert.InRange(High("takeoff", true), air - 0.1f, air + 0.1f);
        Assert.InRange(High("touchdown", false), air - 0.1f, air + 0.1f); Assert.InRange(High("touchdown", true), -0.02f, 0.02f);
        Assert.InRange(High("flydeath", true), -0.45f, -0.05f);
    }

    public static IEnumerable<object[]> AllTakes => Body.All.SelectMany(b => b.Takes.Select(t => new object[] { b.Id, t.Id }));

    /// <summary>Nobody wants to pick a colour that is nowhere on the monster. Looks at the paint itself, without a texture.</summary>
    [Theory, MemberData(nameof(AllTakes))]
    public void Every_colour_to_pick_is_somewhere_on_it(string body, string take)
    {
        var plain = Recipe.For(body, take);
        var before = Paints(plain);
        var idle = plain.Family.Swatches(plain).Where(s => !before.Zip(Paints(plain.WithColour(s.Key, 0x30FF50))).Any(p => Vector3.Distance(p.First, p.Second) > 0.05f)).Select(s => s.Key);
        Assert.Equal("", string.Join(" ", idle));

        static List<Vector3> Paints(Recipe r)
        {
            var seen = new List<Vector3>();
            foreach (var part in r.Family.Sculpt(r).Parts)
                for (int i = 0; i < part.Cage.Quads.Count; i += 1 + part.Cage.Quads.Count / 200)
                {
                    var q = part.Cage.Quads[i];
                    Vector3 a = part.Cage.Points[q.A], b = part.Cage.Points[q.B], c = part.Cage.Points[q.C], d = part.Cage.Points[q.D], normal = Geo.Unit(Vector3.Cross(c - a, d - b));
                    for (int k = 0; k < 9; k++)
                    {
                        var p = Vector3.Lerp(Vector3.Lerp(a, b, (k % 3 + 0.5f) / 3), Vector3.Lerp(d, c, (k % 3 + 0.5f) / 3), (k / 3 + 0.5f) / 3);
                        seen.Add(part.Finish.Paint(p, normal, part.Finish.Relief(p), 1).Color);
                    }
                }
            return seen;
        }
    }

    [Fact]
    public void Picked_colours_stay_what_they_are()
    {
        var r = Recipe.For("iron", "ironback").WithColour("back", 0x3A5F2A).WithColour("light", 0x40E0FF);
        Assert.Equal(r.ToJson(), Recipe.FromJson(r.ToJson()).ToJson());
        var moved = r.With("hue", 90).With("dark", 0.6f) with { Seed = 9 };
        int Now(Recipe x, string key) => Swatch.Rgb(x.Family.SwatchesOf(x).Single(s => s.Key == key).Color);
        Assert.Equal((0x3A5F2A, 0x40E0FF), (Now(moved, "back"), Now(moved, "light")));
        Assert.NotEqual(Now(r, "belly"), Now(moved, "belly"));
        Assert.Equal(Recipe.For("iron", "ironback").ToJson(), r.WithColour("back", null).WithColour("light", null).ToJson());
        Assert.Throws<FormatException>(() => r.WithColour("wings", 0));
        Assert.Throws<FormatException>(() => Recipe.FromJson(r.ToJson().Replace("#3A5F2A", "green")));
    }
}

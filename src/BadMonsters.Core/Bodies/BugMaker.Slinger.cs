using System.Numerics;

namespace BadMonsters.Core.Bodies;

/// <summary>A harvestman on six stilts with the tail of a scorpion, which ends in a cup of petals around a glob of acid. In metres of a sculpture 3.8 m tall.</summary>
internal sealed partial class BugMaker
{
    private void Slinger()
    {
        const float hip = 1.92f;
        float fat = _fed, b = _body, t = _thick, l = _long, m = _mouth;
        Vector3 B(float x, float y, float z) => new(x * b, hip * l + (y - hip) * b, z * b);
        Rib R(float x, float y, float z, float w, float h) => new(B(x, y, z), w * b, h * b);
        // What drips from the cup lands on whatever is below it.
        Func<Vector3, float> Splashed(float z, float far) => p => Geo.Smooth(far, far * 0.15f, new Vector2(p.X, p.Z - z * b).Length() / b) * 0.62f;

        _bones.Add("Body", "Root", B(0, 1.98f, -0.02f), B(0, 1.99f, 0.42f));
        _bones.Add("Abdomen", "Body", B(0, 2.00f, -0.16f), B(0, 2.02f, -0.62f));
        _bones.Add("Head", "Body", B(0, 1.98f, 0.40f), B(0, 1.90f, 0.80f));

        // ---------------- a small trunk, slung between the legs
        Vector3[] hips = [.. ((float[])[0.30f, 0.06f, -0.18f]).Select(z => B(0.165f, 1.93f, z))];
        Hull("breast", Slot.Skin, "Body", [R(0, 1.95f, -0.24f, 0.13f, 0.085f), R(0, 1.94f, 0.06f, 0.165f, 0.110f), R(0, 1.95f, 0.38f, 0.105f, 0.075f)], X, 8, 1, [150, 70, 24, 0],
            Plated("breast", B(0, 1.95f, -0.28f), B(0, 1.95f, 0.44f), X, 0.17f * b).With(belts: 3, tender: p => Geo.Smooth(0.05f, 0.13f, MathF.Abs(p.X) / b) * 0.9f), 0.9f, split: true, more: k => { foreach (var h in hips) foreach (var (_, s) in Sides) k.Ball(Geo.Mirror(h, s), 0.070f * t, 0.05f); });
        var shield = Hull("shield", Slot.Chitin, "Body", [R(0, 2.045f, -0.20f, 0.200f, 0.045f), R(0, 2.075f, 0.04f, 0.245f, 0.075f), R(0, 2.055f, 0.28f, 0.200f, 0.058f), R(0, 2.010f, 0.46f, 0.105f, 0.036f)], X, 12, 1, [280, 120, 42, 0],
            Plated("shield", B(0, 2.05f, -0.25f), B(0, 2.02f, 0.50f), X, 0.25f * b).With(ridges: 4, bleached: Splashed(0.22f, 0.30f)), 1.3f, split: true, more: k =>
            {
                // A hump with a keel, and a blunt corner over each hip.
                k.Tube(B(0, 2.115f, -0.17f), B(0, 2.075f, 0.36f), 0.034f * b, 0.044f * b, 0.022f * b, 0.05f * b);
                foreach (var h in hips) foreach (var (_, s) in Sides) k.Ball(Geo.Mirror(h, s) + new Vector3(s * 0.035f, 0.115f, 0) * b, 0.052f * b, 0.05f * b);
            });
        var abdomen = Hull("abdomen", Slot.Skin, "Abdomen", [R(0, 1.98f, -0.18f, 0.12f, 0.09f), R(0, 1.965f + 0.02f * fat, -0.36f - 0.03f * fat, 0.205f + 0.105f * fat, 0.145f + 0.085f * fat), R(0, 1.985f + 0.02f * fat, -0.56f - 0.06f * fat, 0.165f + 0.100f * fat, 0.125f + 0.080f * fat), R(0, 2.03f, -0.70f - 0.12f * fat, 0.075f, 0.070f)], X, 10, 1, [180, 80, 30, 0],
            Stretched("abdomen", Plated("abdomen", B(0, 1.98f, -0.14f), B(0, 2.02f, -0.76f), X, 0.21f * b).With(belts: 6, tender: p => Geo.Smooth(0.08f, 0.17f, MathF.Abs(p.X) / b) * 0.8f), B(0, 2.0f, -0.14f), B(0, 2.0f, -0.82f), 0.24f * b, p => Geo.Smooth(1.93f, 2.06f, (p.Y - hip * l) / b + hip)), 1.0f, split: true);
        // The armoured one has scales there instead.
        for (int i = 0; i < 3 && !_armoured; i++)
        {
            // Lies under the one in front, like tiles.
            float z = -0.17f - i * (0.165f + 0.045f * fat) - 0.05f * fat, w = new[] { 0.205f, 0.225f, 0.165f }[i], y = new[] { 2.055f, 2.075f, 2.085f }[i], q = 1 - 0.34f * fat;
            // Rides on what has swollen below it, and no longer reaches the next one.
            if (fat > 0) y = Geo.Lerp(y, (Clay.Touch(abdomen.Skin, B(0, 2.0f, z - 0.08f), Y, 0.6f * b).Y - hip * l) / b + hip - 0.028f, MathF.Min(1, fat));
            Hull($"back plate {i + 1}", Slot.Chitin, "Abdomen", [R(0, y - 0.004f, z, w * 0.86f, 0.036f), R(0, y + 0.012f, z - 0.11f * q, w, 0.046f), R(0, y + 0.018f, z - 0.225f * q, w * 0.90f, 0.018f)], X, 10, 1, [110, 44, 14, 0],
                Plated($"back plate {i + 1}", B(0, y, z + 0.03f), B(0, y + 0.01f, z - 0.25f), X, w * b).With(belts: 1, size: 0.8f, bleached: i == 0 ? Splashed(0.05f, 0.36f) : null), 1.2f, split: true);
        }

        // ---------------- a narrow head with many small eyes, fangs and two feelers it holds like hands
        var head = Hull("head", Slot.Chitin, "Head", [R(0, 1.985f, 0.41f, 0.080f, 0.058f), R(0, 1.975f, 0.53f, 0.112f, 0.066f), R(0, 1.935f, 0.68f, 0.078f, 0.052f), R(0, 1.890f, 0.80f, 0.032f, 0.026f)], X, 12, 1, [220, 96, 34, 0],
            Plated("head", B(0, 1.98f, 0.36f), B(0, 1.89f, 0.83f), X, 0.115f * b).With(ridges: 3, size: 0.6f, soft: new(0.15f, 0)), 1.7f, split: true, more: k =>
            {
                k.Ball(B(0, 2.030f, 0.555f), 0.040f * b, 0.04f * b);
                foreach (var (_, s) in Sides) { k.Ball(B(s * 0.062f, 1.915f, 0.70f), 0.036f * b, 0.025f * b); k.Tube(B(s * 0.050f, 2.025f, 0.47f), B(s * 0.088f, 1.985f, 0.62f), 0.016f * b, 0.022f * b, 0.010f * b, 0.02f * b); }
            });
        foreach (var (mark, s) in Sides)
        {
            Vector3 root = B(s * 0.060f, 1.905f, 0.715f), tip = root + new Vector3(-s * 0.035f, -0.27f, 0.10f) * b * m;
            _bones.Add("Shear" + mark, "Head", root, root + new Vector3(s * 0.010f, -0.10f, 0.25f) * b * m);
            _parts.Add(Pieces.Spike("fang " + mark, Slot.Claws, "Shear" + mark, root - new Vector3(s * 0.01f, -0.01f, 0.02f) * b, root + new Vector3(s * 0.085f, -0.05f, 0.19f) * b * m, tip, 0.038f * b, 5, 6, [60, 28, 10, 0], Plated("fang " + mark, root, tip, X, 0.12f * b).With(belts: 3, size: 0.3f), 1.7f, null, 1, Ends(root, tip)));
            (float X, float Y, float Z, float Size)[] eyes = [(0.55f, 0.75f, 0.35f, 0.021f), (0.95f, 0.30f, 0.20f, 0.016f), (0.30f, 0.95f, 0.10f, 0.013f), (0.80f, 0.55f, -0.30f, 0.012f)];
            for (int i = 0; i < 4; i++) Bead($"eye {i + 1} {mark}", "Head", head.Skin, B(s * 0.03f, 1.97f, new[] { 0.665f, 0.635f, 0.60f, 0.565f }[i]), new(s * eyes[i].X, eyes[i].Y, eyes[i].Z), eyes[i].Size * _eyes * b, [14, 6, i == 0 ? 4 : 0, 0]);
            Vector3 feeler = B(s * 0.072f, 1.945f, 0.62f);
            float reach = b * MathF.Sqrt(_spikes);
            var far = feeler + new Vector3(s * 0.13f, -0.36f, 0.47f) * reach;
            _bones.Add("Feeler" + mark, "Head", feeler, far);
            Thorn("feeler " + mark, Slot.Horn, "Feeler" + mark, feeler, feeler + new Vector3(s * 0.26f, 0.24f, 0.42f) * reach, far, 0.019f * b, 6, 5, [50, 22, 8, 0], 0.9f);
        }

        // ---------------- the tail rises behind it and arches forward over its head
        Vector3[] tail = [B(0, 2.04f, -0.68f), B(0, 2.23f, -0.90f), B(0, 2.53f, -1.03f), B(0, 2.88f, -1.01f), B(0, 3.18f, -0.84f), B(0, 3.38f, -0.57f), B(0, 3.44f, -0.26f)];
        // A longer hind body moves all of it back.
        if (fat > 0) for (int i = 0; i < tail.Length; i++) tail[i] -= Z * 0.12f * fat * b;
        var beads = new Func<Vector3, float>[6];
        float[] girth = [0.096f, 0.088f, 0.080f, 0.074f, 0.068f, 0.062f, 0.070f];
        for (int i = 0; i < 6; i++)
        {
            string name = "Tail" + (i + 1);
            Vector3 p = tail[i], q = tail[i + 1];
            _bones.Add(name, i == 0 ? "Abdomen" : "Tail" + i, p, q);
            float g = girth[i] * b, e = girth[i + 1] * b, near = i / 5f;
            // Beads on a string: each swells toward its end and grips the next.
            beads[i] = Hull("tail " + (i + 1), Slot.Chitin, name, [new(p, g * 0.66f, g * 0.66f), new(Vector3.Lerp(p, q, 0.38f), g * 0.92f, g * 1.00f), new(Vector3.Lerp(p, q, 0.74f), g * 1.08f, g * 1.16f), new(Vector3.Lerp(p, q, 0.95f), e * 0.98f, e * 0.98f)], X, 8, 0, [72, 30, 10, 0],
                Plated(name, p, q, X, g).With(ridges: 3, size: 0.6f, soft: new(0.22f, 0), bleached: i < 3 ? null : x => (0.05f + 0.42f * near) * Geo.Smooth(-0.4f, 0.4f, Geo.Along(x, p, q) - 0.5f + near * 0.5f),
                    lit: x => Geo.Smooth(0.25f, 0.10f, Vector3.Dot(x - p, q - p) / (q - p).LengthSquared()) * 0.50f * Geo.Smooth(0.35f, 1, near)), 1.2f, open: true).Skin;
            if (i is > 0 and < 5 && !_armoured)
            {
                // A row of low thorns on the outside of the bend.
                Vector3 way = Geo.Unit(q - p), outside = Geo.Unit(Vector3.Cross(way, X)), at = Vector3.Lerp(p, q, 0.72f) + outside * g * 0.95f;
                Thorn("tail thorn " + i, Slot.Horn, name, at, at + outside * 0.05f * b * _spikes + way * 0.01f * b, at + (outside * 0.085f * _spikes + way * 0.075f) * b, 0.028f * b, 1, 4, [6, 4, 0, 0], 0.8f);
            }
        }

        if (_eaten)
        {
            Scrap("scrap 1", "Body", shield.Skin, B(0.07f, 2.03f, 0.18f), new(0.35f, 1, 0), new(0.4f, 0, -1), 0.100f * b, 0.20f * b, 0.016f * b, 0);
            Scrap("scrap 2", "Body", shield.Skin, B(-0.11f, 2.02f, 0.02f), new(-0.5f, 1, 0), new(-0.6f, 0, -1), 0.080f * b, 0.15f * b, 0.014f * b, 1);
            Silken("silk 1", "Body", shield.Skin, B(-0.13f, 2.02f, 0.22f), new(-0.6f, 1, 0), B(0.14f, 2.02f, -0.06f), new(0.6f, 1, 0), -0.03f * b, 0.007f * b);
            Silken("silk 2", "Body", shield.Skin, B(0.16f, 2.02f, 0.14f), new(1, 0, 0), B(0.32f, 1.35f, 0.20f), default, 0.02f * b, 0.007f * b);
            Silken("silk 3", "Abdomen", abdomen.Skin, B(-0.12f, 1.98f, -0.45f), new(-1, -0.3f, 0), B(-0.27f, 1.30f, -0.48f), default, 0.02f * b, 0.008f * b);
            Silken("silk 4", "Abdomen", abdomen.Skin, B(0.06f, 1.98f, -0.60f), new(0.7f, -1, 0), B(0.10f, 1.42f, -0.62f), default, 0, 0.006f * b);
        }

        if (_armoured) SlingerArmour(shield.Skin, abdomen.Skin, head.Skin, tail, beads, B);

        // ---------------- the cup, and the acid in it
        Vector3 hang = tail[6], axis = Geo.Unit(new(0, 0.22f, 0.97f)), over = Vector3.Cross(axis, X);
        float ball = 0.215f * b * _lamp, cup = MathF.Pow(_lamp, 0.8f) * b;
        var middle = hang + axis * (0.055f * b + ball * 0.93f);
        var green = (string name, Vector3 at, float r) => new Acid { Middle = at, Radius = r, Light = _look.Light, Hot = _look.Hot, Glow = _recipe["glow"], Pink = Heart, Seed = Own(name) };
        for (int i = 0; i < 5; i++)
        {
            // One below, so that the glob lies in it, and a gap on top through which one sees the light.
            float a = (i + 0.5f) * MathF.Tau / 5 + MathF.PI / 2;
            Vector3 spoke = X * MathF.Cos(a) + over * MathF.Sin(a), side = Vector3.Cross(spoke, axis);
            Vector3 P(float along, float out_) => hang + (axis * along + spoke * out_) * cup;
            string name = "Petal" + (i + 1);
            _bones.Add(name, "Tail6", P(-0.01f, 0.035f), P(0.36f, 0.27f));
            Hull("petal " + (i + 1), Slot.Chitin, name, [new(P(-0.02f, 0.035f), 0.040f * cup, 0.026f * cup), new(P(0.06f, 0.165f), 0.112f * cup, 0.022f * cup), new(P(0.20f, 0.255f), 0.152f * cup, 0.018f * cup), new(P(0.34f, 0.285f), 0.112f * cup, 0.015f * cup), new(P(0.47f, 0.365f), 0.010f * cup, 0.008f * cup)], side, 8, 0, [78, 32, 10, 0],
                Plated(name, P(0, 0.03f), P(0.47f, 0.33f), side, 0.13f * cup).With(ridges: 3, size: 0.45f, soft: new(0.16f, 0), bleached: x => 0.30f + 0.35f * Geo.Smooth(0.2f, 0.45f, Vector3.Dot(x - hang, axis) / cup)), 1.3f, split: true, stiff: true);
        }
        _bones.Add("Glob", "Tail6", middle - axis * ball * 0.93f, middle + axis * ball);
        Hull("glob", Slot.Skin, "Glob", [new(middle - axis * ball * 0.70f, ball * 0.72f, ball * 0.72f), new(middle - axis * ball * 0.22f, ball * 0.98f, ball * 0.98f), new(middle + axis * ball * 0.28f, ball * 0.96f, ball * 0.96f), new(middle + axis * ball * 0.72f, ball * 0.66f, ball * 0.66f)], X, 10, 1, [210, 88, 30, 0], green("glob", middle, ball), 1.2f, split: true, more: k =>
        {
            // Heavy: it sags, and bulges between the petals.
            k.Ball(middle + new Vector3(0, -0.20f, 0.10f) * ball, 0.90f * ball, 0.2f * ball);
            k.Ball(middle + new Vector3(0.30f, 0.38f, 0.30f) * ball, 0.66f * ball, 0.25f * ball);
        });
        for (int i = 0; i < 3; i++)
        {
            // Drops that hang on threads from its lower side.
            Vector3 at = middle + new Vector3(new[] { 0.10f, -0.34f, 0.42f }[i], -0.86f, new[] { 0.42f, 0.10f, -0.05f }[i]) * ball, end = at - Y * new[] { 0.30f, 0.16f, 0.20f }[i] * b;
            float drop = new[] { 0.026f, 0.020f, 0.022f }[i] * b;
            Hull($"drip {i + 1}", Slot.Skin, "Glob", [new(at + Y * 0.05f * b, drop * 0.75f, drop * 0.75f), new(Vector3.Lerp(at, end, 0.5f), drop * 0.26f, drop * 0.26f), new(end + Y * drop * 1.9f, drop * 0.85f, drop * 0.85f), new(end + Y * drop * 0.9f, drop * 0.80f, drop * 0.80f)], X, 6, 0, [34, 14, 0, 0], green("drip", end, drop * 2.2f), 0.9f, open: true);
        }
        _landmarks["glob"] = middle + X * ball;
        _top = MathF.Max(middle.Y + ball * 1.02f, (hang + (axis * 0.48f + over * 0.375f * MathF.Sin(MathF.PI * 0.3f)) * cup).Y);

        // ---------------- stilts: a knee far above the back, a long thin shin, and a heavy foot with hooks, on which it braces for a throw
        (string Name, float Knee, float KneeZ, float Foot, float FootZ)[] rows = [("F", 0.38f, 0.28f, 0.68f, 0.62f), ("M", 0.52f, 0.02f, 0.85f, 0.02f), ("B", 0.40f, -0.26f, 0.70f, -0.62f)];
        // Feet do not get lost on thin legs, nor grow with every bit of thickness.
        float f = MathF.Sqrt(t);
        foreach (var (mark, s) in Sides)
            for (int i = 0; i < 3; i++)
            {
                var (row, kneeX, kneeZ, footX, footZ) = rows[i];
                t = Leg(i);
                Vector3 root = Geo.Mirror(hips[i], s), out_ = Geo.Unit(new(s * footX, 0, footZ)), knee = root + new Vector3(s * kneeX, 0.64f, kneeZ) * l, ankle = new Vector3(root.X, 0, root.Z) + new Vector3(s * footX, 0, footZ) * l + new Vector3(0, 0.30f * f, 0), toe = ankle with { Y = 0.075f * f } + out_ * 0.085f * f;
                string leg = row + mark;
                _bones.Add("Upper" + leg, "Body", root, knee);
                _bones.Add("Lower" + leg, "Upper" + leg, knee, ankle);
                _bones.Add("Foot" + leg, "Lower" + leg, ankle, toe);
                Vector3 across = Geo.Unit(Vector3.Cross(knee - root, ankle - knee)), up = Geo.Unit(Vector3.Cross(across, knee - root)), bow = Geo.Unit(Vector3.Cross(across, ankle - knee));
                if (up.Y < 0) up = -up;
                if (Vector3.Dot(bow, out_) < 0) bow = -bow;
                Vector3 Shin(float q) => Vector3.Lerp(knee, ankle, q) + bow * MathF.Sin(q * MathF.PI) * 0.055f * l;
                var thigh = Hull("thigh " + leg, Slot.Chitin, "Upper" + leg, [new(root, 0.036f * t, 0.044f * t), new(Vector3.Lerp(root, knee, 0.40f) + up * 0.016f, 0.040f * t, 0.064f * t), new(Vector3.Lerp(root, knee, 0.90f), 0.030f * t, 0.036f * t), new(Vector3.Lerp(root, knee, 0.99f), 0.038f * t, 0.044f * t)], across, 6, 1, [64, 26, 8, 0],
                    Plated("thigh " + leg, root, knee, across, 0.045f * t).With(ridges: 2, size: 0.45f, soft: new(0.10f, 0.05f)), 1.0f, stiff: true);
                if (_armoured) Scale("thigh scale " + leg, "Upper" + leg, thigh.Skin, Vector3.Lerp(root, knee, 0.42f), up, Geo.Unit(knee - root), 0.043f * t, 0.42f * l, 0.018f * t);
                Hull("shin " + leg, Slot.Chitin, "Lower" + leg, [new(knee, 0.030f * t, 0.036f * t), new(Shin(0.10f), 0.030f * t, 0.040f * t), new(Shin(0.45f), 0.023f * t, 0.029f * t), new(Shin(0.93f), 0.016f * t, 0.019f * t), new(ankle, 0.021f * t, 0.024f * t)], across, 6, 1, [72, 34, 20, 0],
                    Plated("shin " + leg, knee, ankle, across, 0.032f * t).With(ridges: 2, size: 0.40f, soft: new(0.05f, 0.025f)), 0.8f, stiff: true);
                Vector3 aside = Vector3.Cross(Y, out_);
                Vector3 Foot(float ahead, float over_, float y) => ankle with { Y = y * f } + (out_ * ahead + aside * over_) * f;
                Hull("foot " + leg, Slot.Chitin, "Foot" + leg, [new(ankle + new Vector3(0, 0.02f, 0), 0.028f * f, 0.028f * f), new(Foot(0.020f, 0, 0.215f), 0.040f * f, 0.044f * f), new(Foot(0.055f, 0, 0.125f), 0.074f * f, 0.062f * f), new(Foot(0.095f, 0, 0.065f), 0.066f * f, 0.046f * f)], aside, 8, 0, [52, 22, 8, 0],
                    Plated("foot " + leg, ankle, Foot(0.10f, 0, 0.05f), aside, 0.075f * f).With(ridges: 3, size: 0.5f, soft: new(0.14f, 0)), 1.2f, open: true, stiff: true);
                Thorn("spur " + leg, Slot.Claws, "Foot" + leg, Foot(0.045f, 0, 0.105f), Foot(-0.13f, 0, 0.150f), Foot(-0.165f, 0, -0.004f), 0.034f * f, 4, 5, [20, 10, 0, 0], 0.9f);
                // The three in front move together: up in the air, down into the ground.
                _bones.Add("Hooks" + leg, "Foot" + leg, Foot(0.085f, 0, 0.095f), Foot(0.255f, 0, 0.095f));
                for (int k = 0; k < 3; k++)
                {
                    float turn = (k - 1) * 0.72f, long_ = k == 1 ? 1.12f : 1;
                    Vector3 H(float ahead, float y) => Foot(0.085f + MathF.Cos(turn) * ahead * long_, MathF.Sin(turn) * ahead * long_, y);
                    Thorn($"hook {k + 1} {leg}", Slot.Claws, "Hooks" + leg, H(0.005f, 0.080f), H(0.165f, 0.165f), H(0.200f, -0.004f), 0.040f * f, 5, 5, [26, 12, k == 1 ? 6 : 4, 0], 0.95f);
                }
                Vector3 shin = Geo.Unit(ankle - knee);
                for (int k = 0; k < 2; k++)
                {
                    var at = Shin(0.06f + k * 0.17f);
                    Thorn($"thorn {k + 1} {leg}", Slot.Horn, "Lower" + leg, at + bow * 0.022f * t, at + bow * 0.055f * t + shin * 0.015f, at + bow * (0.030f + 0.060f * _spikes) * t + shin * 0.075f, 0.017f * t, 1, 4, [6, 4, 0, 0], 0.8f);
                }
                Far("leg " + leg, ["Upper" + leg, "Lower" + leg], [new(root, 0.052f * t, 0.056f * t), new(knee, 0.046f * t, 0.050f * t), new(ankle, 0.028f * t, 0.028f * t)], across, 3, 12, Plated("far leg", root, knee, across, 0.04f * t).With(size: 0.4f), bent: true);
                Far("foot " + leg, ["Foot" + leg], [new(ankle, 0.034f * f, 0.034f * f), new(Foot(0.24f, 0, 0), 0.17f * f, 0.010f)], aside, 3, 6, Plated("far foot", ankle, toe, aside, 0.1f * f).With(size: 0.4f));
                if (i == 1) _landmarks["knee " + mark] = knee;
            }

        // ---------------- all of it again, for when it is a few pixels high
        Far("back", ["Body", "Abdomen"], [R(0, 1.975f, 0.46f, 0.10f, 0.050f), R(0, 2.020f, 0.04f, 0.25f, 0.150f), R(0, 2.030f, -0.36f - 0.06f * fat, 0.23f + 0.11f * fat, 0.150f + 0.08f * fat), R(0, 2.050f, -0.72f - 0.12f * fat, 0.08f, 0.070f)], X, 4, 20, Stretched("far back", FarBack(Plated("far back", B(0, 2.0f, 0.46f), B(0, 2.0f, -0.72f), X, 0.25f * b).With(ridges: 4)), B(0, 2.0f, -0.14f), B(0, 2.0f, -0.82f), 0.24f * b, p => Geo.Smooth(-0.20f, -0.26f, p.Z / b) * (0.62f + 0.5f * MathF.Cos((p.Z / b + 0.27f) * 30))), true);
        Far("head", ["Head"], [R(0, 1.880f, 0.82f, 0.030f, 0.030f), R(0, 1.955f, 0.60f, 0.115f, 0.072f), R(0, 1.980f, 0.40f, 0.080f, 0.058f)], X, 4, 10, Plated("far head", B(0, 1.9f, 0.8f), B(0, 1.98f, 0.4f), X, 0.11f * b), true);
        Far("tail", ["Tail1", "Tail2", "Tail3", "Tail4", "Tail5", "Tail6"], [new(tail[0], 0.095f * b, 0.095f * b), new(tail[2], 0.085f * b, 0.085f * b), new(tail[4], 0.075f * b, 0.075f * b), new(tail[6], 0.070f * b, 0.070f * b)], X, 4, 20, Plated("far tail", tail[0], tail[6], X, 0.08f * b));
        Far("cup", ["Tail6"], [new(hang, 0.06f * cup, 0.06f * cup), new(hang + axis * 0.18f * cup, 0.25f * cup, 0.25f * cup), new(hang + axis * 0.40f * cup, 0.33f * cup, 0.33f * cup)], X, 5, 20, Plated("far cup", hang, hang + axis * 0.4f, X, 0.3f * b).With(bleached: _ => 0.5f), true);
        Far("glob", ["Glob"], [new(middle - axis * ball, ball * 0.30f, ball * 0.30f), new(middle - axis * ball * 0.35f, ball * 1.02f, ball * 1.02f), new(middle + axis * ball * 0.45f, ball * 0.98f, ball * 0.98f), new(middle + axis * ball * 1.02f, ball * 0.30f, ball * 0.30f)], X, 6, 30, green("glob", middle, ball), true);
        (_landmarks["nose"], _landmarks["back"]) = (B(0, 1.90f, 0.82f), B(0, 2.13f, 0.06f));
    }
}

namespace BadMonsters.Core.Bodies;

/// <summary>
/// It is at home under the ground, where it swims with its drill turning to and fro. Above, it is heavy and half lost, and feels its
/// way with a face that is closed. When it strikes, everything opens at once: the drill, the hood, and the light below it.
/// </summary>
internal sealed partial class AlienMoves
{
    private (string, Func<Clip>)[] BurrowerMoves()
    {
        const float deep = -4.2f;
        var m = new Manner(0.46f, 1.0f, 0.45f, (t, s) => { s["Head.p"] += 0.03f * MathF.Sin(t * MathF.Tau * 2); s["back.p"] += 0.012f * MathF.Sin(t * MathF.Tau * 2 - 1); s["Drill.Open"] += 0.02f + 0.02f * MathF.Sin(t * MathF.Tau * 2); s["Hood.p"] -= 0.012f * (1 + MathF.Sin(t * MathF.Tau * 2)); })
        {
            Walk = (0.80f, 0.62f, 0.95f, 0.28f, 0.04f, -0.04f), Run = (0.40f, 0.42f, 1.35f, 0.38f, 0.10f, -0.08f), Sprint = (0.34f, 0.38f, 1.45f, 0.40f, 0.11f, -0.10f), Tips = 0.55f, Wide = 0.10f,
            // Its rings go from side to side like a snake's.
            Going = (t, s, haste) => { float wide = 0.045f + 0.025f * haste; for (int i = 1; i <= 4; i++) s[$"Back{i}.y"] += wide * MathF.Sin(t * MathF.Tau - i * 0.9f + 0.6f); s["Head.y"] -= wide * MathF.Sin(t * MathF.Tau); s["Head.r"] += 0.06f * haste * MathF.Sin(t * MathF.Tau); },
            Open = [("Drill.Open", 0.95f), ("Hood.p", -0.95f), ("Head.p", -0.12f), ("back.p", 0.03f)], Shut = [("Drill.Open", -0.02f), ("Head.p", 0.10f)], Dead = [("Drill.Open", 0.35f), ("Hood.p", -0.30f), ("Head.r", 0.15f)],
        };
        void Bore(Stance s, float turn, float on) { s["Head.r"] += 1.1f * MathF.Sin(turn) * on; s["Roll"] += 0.10f * MathF.Sin(turn - 0.7f) * on; }
        (string, float)[] swims = [.. Paws(m, -0.30f, 0.15f, 1)];
        (string, float)[] below = [("Y", deep), ("Z", 0), ("Pitch", 0), ("Drill.Open", 0), ("Hood.p", 0), ("Head.p", 0), ("back.p", 0), .. swims];
        return KinMoves(m,
        [
            // Holds its drill to the ground and listens.
            ("Idle2", () => Be(m, "Idle2", 4.6f, (t, s) => { float on = Within(t, 0.10f, 0.80f, 0.12f); s["Head.p"] += 0.24f * on; s["Pitch"] += 0.05f * on; s["Y"] -= 0.05f * m.Unit * on; s["Head.y"] += 0.12f * on * MathF.Sin(t * MathF.Tau * 2); s["Drill.Open"] += 0.10f * on; })),
            // Shakes earth out of its rings.
            ("Idle3", () => Be(m, "Idle3", 3.8f, (t, s) => { float on = Within(t, 0.24f, 0.68f, 0.10f), a = t * MathF.Tau * 14; s["Roll"] += 0.05f * MathF.Sin(a) * on; for (int i = 1; i <= 4; i++) s[$"Back{i}.r"] += 0.06f * MathF.Sin(a - i * 0.7f) * on; s["Head.r"] += 0.25f * MathF.Sin(a + 0.6f) * on; s["Hood.p"] -= 0.10f * on * (1 + MathF.Sin(a)); })),
            // The hood flies up, the drill bursts open and closes on whoever is in front of it.
            ("Attack", () => Act(m, "Attack", 1.6f, 0.56f, Kin(m).At(0.30f, ("Z", -0.45f), ("Y", -0.16f), ("Pitch", -0.05f), ("Drill.Open", 0), ("Hood.p", -0.30f), ("Head.p", 0.05f)).At(0.48f, ("Z", 0.40f), ("Y", 0.08f), ("Pitch", -0.12f), ("Drill.Open", 1.15f), ("Hood.p", -1.15f), ("Head.p", -0.05f))
                .At(0.60f, ("Z", 0.75f), ("Pitch", 0.02f), ("Drill.Open", 0.12f), ("Hood.p", -1.05f)).At(0.95f, ("Z", 0.40f), ("Drill.Open", 0.10f), ("Hood.p", -0.70f), ("Y", -0.05f)).Home(1.6f), (t, s) => Bore(s, (t - 0.60f) * 16, Within(t, 0.60f, 1.05f, 0.10f)))),
            // Rams with the closed drill, turning it.
            ("Attack2", () => Act(m, "Attack2", 1.5f, 0.50f, Kin(m).At(0.30f, ("Z", -0.55f), ("Y", -0.18f), ("Head.p", 0.04f)).At(0.50f, ("Z", 0.85f), ("Y", -0.08f), ("Pitch", 0.02f), ("Hood.p", -0.45f)).At(0.85f, ("Z", 0.60f), ("Hood.p", -0.35f)).Home(1.5f), (t, s) => Bore(s, t * 17, Within(t, 0.25f, 1.1f, 0.15f)))),
            // Both spades from above.
            ("Attack3", () => Act(m, "Attack3", 1.6f, 0.72f, Kin(m).At(0.08f, ("legF*.X", 0), ("legF*.Y", 0), ("legF*.Z", 0)).At(0.48f, ("Y", 0.12f), ("Z", -0.25f), ("Pitch", -0.38f), ("legF*.X", -0.25f), ("legF*.Y", 1.35f), ("legF*.Z", 0.30f), ("Drill.Open", 0.5f), ("Hood.p", -0.8f), ("back.p", 0.05f))
                .At(0.72f, ("Y", -0.22f), ("Z", 0.25f), ("Pitch", 0.05f), ("legF*.X", -0.25f), ("legF*.Y", 0), ("legF*.Z", 0.50f), ("back.p", 0)).At(1.05f, ("legF*.Y", 0.01f), ("legF*.X", -0.25f), ("legF*.Z", 0.50f), ("Hood.p", -0.4f), ("Drill.Open", 0.1f)).At(1.25f, ("legF*.Y", 0.25f), ("legF*.X", -0.12f), ("legF*.Z", 0.25f)).Home(1.6f))),
            // Under the ground, out of sight, as fast as the others run.
            ("Burrow", () => Make("Burrow", true, 0.9f, new(0, 0, 6.0f), null, t =>
            {
                var s = _ready.Copy();
                foreach (var (n, v) in below) s[n] += v * (n == "Y" || n.EndsWith(".X") || n.EndsWith(".Y") || n.EndsWith(".Z") ? m.Unit : 1);
                Bore(s, t * MathF.Tau * 2, 1); m.Going(t, s, 2.5f);
                for (int i = 0; i < 6; i++) { s[_rig.Legs[i] + ".Z"] += 0.55f * m.Unit * MathF.Sin((t * 2 + i / 6f) * MathF.Tau); s[_rig.Legs[i] + ".X"] += (i < 3 == (i % 2 == 0) ? 0.1f : -0.1f) * m.Unit * Wave(t * 2 + i / 6f); }
                return s;
            }, (_, _) => [], false, digs: true)),
            // Scrapes, bows and is gone. It ends below, where Burrow goes on.
            ("Dig", () => Act(m, "Dig", 2.6f, 0.95f, Kin(m).At(0.30f, [("Y", 0.10f), ("Pitch", -0.12f), ("Head.p", -0.10f), .. Paws(m, 0)]).At(0.80f, [("Y", 0.45f), ("Pitch", 0.55f), ("Z", 0.10f), ("Head.p", 0.35f), ("back.p", 0.05f), .. Paws(m, -0.05f, 0.05f, 0.7f)])
                .At(1.35f, [("Y", -1.35f), ("Pitch", 1.05f), ("Z", 0.55f), ("Head.p", 0.10f), ("back.p", -0.04f), .. swims]).At(2.0f, [("Y", -5.6f), ("Pitch", 1.0f), ("Z", 1.6f), ("back.p", -0.10f)]).At(2.6f, below), (t, s) => { Bore(s, t * 14, Within(t, 0.6f, 2.55f, 0.2f)); for (int i = 0; i < 2; i++) { string l = i == 0 ? "legFL" : "legFR"; s[l + ".Z"] += 0.35f * m.Unit * MathF.Sin(t * 22 + i * MathF.PI) * Within(t, 0.2f, 1.5f, 0.2f); s[l + ".Y"] += 0.01f * m.Unit * Within(t, 0.1f, 2, 0.1f) + 0.25f * m.Unit * MathF.Max(0, MathF.Cos(t * 22 + i * MathF.PI)) * Within(t, 0.2f, 1.5f, 0.2f); } }, digs: true)),
            // Pushes itself out, looks about and stands. It begins where Burrow is.
            ("Emerge", () => Act(m, "Emerge", 2.6f, 0.62f, Kin(m).At(0, below).At(0.35f, ("Y", -4.4f), ("Z", -1.3f), ("Pitch", -1.05f)).At(0.62f, ("Y", -2.7f), ("Z", -0.75f), ("Pitch", -1.10f)).At(1.25f, [("Y", 0.25f), ("Z", -0.10f), ("Pitch", -0.80f), ("back.p", 0.12f), ("Head.p", 0.25f), .. Paws(m, -0.10f, 0.15f, 1)])
                .At(1.75f, [("Y", 0.05f), ("Z", 0), ("Pitch", 0.02f), ("back.p", 0), ("Head.p", 0.10f), ("Hood.p", 0), .. Paws(m, 0)]).At(1.92f, ("Y", -0.22f)).Home(2.6f), (t, s) => Bore(s, t * 14, Within(t, -0.1f, 1.2f, 0.2f) * Geo.Smooth(0, 0.2f, t)), digs: true)),
            // Behind the sandbags: out of the ground with everything open, and down on somebody.
            ("Burst", () => Act(m, "Burst", 2.4f, 0.92f, Kin(m).At(0, below).At(0.22f, ("Y", -4.2f), ("Z", -1.2f), ("Pitch", -1.10f), ("Drill.Open", 0), ("Hood.p", 0)).At(0.60f, [("Y", 1.25f), ("Z", -0.20f), ("Pitch", -1.05f), ("Drill.Open", 1.15f), ("Hood.p", -1.15f), ("Head.p", 0.10f), ("back.p", 0.06f), .. Paws(m, 0.02f, 0.25f, 1)])
                .At(0.92f, [("Y", 0.05f), ("Z", 0.35f), ("Pitch", 0.06f), ("Drill.Open", 0.85f), ("Hood.p", -1.0f), ("back.p", 0), .. Paws(m, 0)]).At(1.00f, ("Drill.Open", 0.05f)).At(1.12f, ("Y", -0.26f), ("Z", 0.30f)).At(1.60f, ("Y", -0.04f), ("Hood.p", -0.6f), ("Drill.Open", 0.1f)).Home(2.4f), digs: true)),
        ]);
    }
}

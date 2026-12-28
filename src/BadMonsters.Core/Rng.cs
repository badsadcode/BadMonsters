namespace BadMonsters.Core;

/// <summary>SplitMix64. Every feature forks its own stream, so a change to one does not reshuffle the others.</summary>
public sealed class Rng(ulong seed)
{
    private ulong _state = seed;

    public static Rng For(ulong seed, string topic)
    {
        ulong hash = 14695981039346656037UL;
        foreach (char c in topic) hash = (hash ^ c) * 1099511628211UL;
        return new Rng(Mix(seed ^ hash));
    }

    public ulong Next() => Mix(_state += 0x9E3779B97F4A7C15UL);
    public float Value() => (Next() >> 40) / (float)(1 << 24);
    public float Range(float min, float max) => min + (max - min) * Value();
    public float Signed() => Value() * 2 - 1;
    public bool Chance(float probability) => Value() < probability;
    public int Index(int count) => (int)(Next() % (ulong)count);

    internal static ulong Mix(ulong z)
    {
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        return z ^ (z >> 31);
    }
}


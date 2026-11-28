using System.Globalization;
using UnityEngine;

// Three cannon upgrades (damage, fire rate, coin magnet): levels, values and prices.
public static class Upgrades
{
    public const int Count = 3;
    public const int Damage = 0, FireRate = 1, CoinMagnet = 2;

    static readonly int[] Levels = new int[Count];

    public static int Level(int i) => Levels[i];

    internal static int[] Snapshot() => (int[])Levels.Clone();

    internal static void Restore(int[] saved)
    {
        for (int i = 0; i < Count; i++)
            Levels[i] = saved != null && i < saved.Length ? Mathf.Max(0, saved[i]) : 0;
    }
    public static int Cost(int i) => Mathf.RoundToInt(100f * Mathf.Pow(1.6f, Levels[i]) / 5f) * 5;

    public static float DamageValue => ValueAt(Damage, Levels[Damage]);
    public static float FireRateValue => ValueAt(FireRate, Levels[FireRate]);
    public static float CoinMult => ValueAt(CoinMagnet, Levels[CoinMagnet]);

    public static float ValueAt(int i, int level)
    {
        switch (i)
        {
            case Damage: return 1f + 0.5f * level;
            case FireRate: return 10f * (1f + 0.2f * level);
            default: return 1f + 0.25f * level;
        }
    }

    public static string Format(int i, float v)
    {
        var inv = CultureInfo.InvariantCulture;
        return i == FireRate ? v.ToString("0.#", inv) + Loc.T("per_sec") : "x" + v.ToString("0.##", inv);
    }

    public static bool TryBuy(int i)
    {
        if (!Progress.TrySpend(Cost(i))) return false;
        Levels[i]++;
        SaveSystem.Save();
        return true;
    }
}

using UnityEngine;

// Meta-progression: coins and three cannon upgrades. In-memory (saves are out of scope).
public static class Meta
{
    public static int Coins;
    public static int Battle = 1;
    public static readonly int[] Level = new int[3];

    public static readonly string[] Names = { "DAMAGE", "FIRE RATE", "COIN MAGNET" };
    public static readonly string[] Descs = { "Bullets hit harder", "More bullets per second", "More coins per ball" };
    public static readonly Color[] Colors = { Art.Hex("FF5E62"), Art.Hex("FFB627"), Art.Hex("37D6A0") };

    public static float Damage => 1f + 0.5f * Level[0];
    public static float FireRate => 10f * (1f + 0.2f * Level[1]);
    public static float CoinMult => 1f + 0.25f * Level[2];

    public static float ValueAt(int i, int lvl)
    {
        switch (i)
        {
            case 0: return 1f + 0.5f * lvl;
            case 1: return 10f * (1f + 0.2f * lvl);
            default: return 1f + 0.25f * lvl;
        }
    }

    public static string Format(int i, float v) => i == 1 ? v.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + "/s" : "x" + v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

    public static int Cost(int i) => Mathf.RoundToInt(100f * Mathf.Pow(1.6f, Level[i]) / 5f) * 5;

    // Each battle the balls get tougher so upgrades stay meaningful.
    public static float HpScale => 1f + 0.22f * (Battle - 1);
}

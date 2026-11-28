// Persistent run progress: the wallet and the next battle number. Saved via SaveSystem.
public static class Progress
{
    public static int Coins { get; private set; }
    public static int Battle { get; private set; } = 1;

    // Each battle the balls get 22% tougher so upgrades stay meaningful.
    public static float HpScale => 1f + 0.22f * (Battle - 1);
    public static int HpBonusPercent => UnityEngine.Mathf.RoundToInt((HpScale - 1f) * 100f);

    public static void AddCoins(int amount) { Coins += amount; SaveSystem.Save(); }

    public static bool TrySpend(int amount)
    {
        if (Coins < amount) return false;
        Coins -= amount;
        SaveSystem.Save();
        return true;
    }

    public static void CompleteBattle() { Battle++; SaveSystem.Save(); }

    internal static void Restore(int coins, int battle)
    {
        Coins = UnityEngine.Mathf.Max(0, coins);
        Battle = UnityEngine.Mathf.Max(1, battle);
    }
}

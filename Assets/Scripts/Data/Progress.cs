// Persistent run progress: the wallet and the next battle number. In-memory (saves are out of scope).
public static class Progress
{
    public static int Coins { get; private set; }
    public static int Battle { get; private set; } = 1;

    // Each battle the balls get 22% tougher so upgrades stay meaningful.
    public static float HpScale => 1f + 0.22f * (Battle - 1);
    public static int HpBonusPercent => UnityEngine.Mathf.RoundToInt((HpScale - 1f) * 100f);

    public static void AddCoins(int amount) => Coins += amount;

    public static bool TrySpend(int amount)
    {
        if (Coins < amount) return false;
        Coins -= amount;
        return true;
    }

    public static void CompleteBattle() => Battle++;
}

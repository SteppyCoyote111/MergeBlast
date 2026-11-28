// Skills bought with coins in the skills shop. A battle-1 win pays ~180 coins,
// so the laser takes ~1 win and the blades ~2 wins (competing with upgrades).
public enum SkillId { Laser = 0, Blades = 1 }

public static class SkillCatalog
{
    public const int Count = 2;

    // TEST: set true to make skills free for device testing
    public static bool TestFree = false;

    static readonly int[] Costs = { 200, 350 };
    static readonly bool[] OwnedFlags = new bool[Count];

    public static bool Owns(SkillId id) => OwnedFlags[(int)id];

    internal static bool[] Snapshot() => (bool[])OwnedFlags.Clone();

    internal static void Restore(bool[] saved)
    {
        for (int i = 0; i < Count; i++)
            OwnedFlags[i] = saved != null && i < saved.Length && saved[i];
    }
    public static int Price(SkillId id) => TestFree ? 0 : Costs[(int)id];

    public static bool TryBuy(SkillId id)
    {
        if (Owns(id) || !Progress.TrySpend(Price(id))) return false;
        OwnedFlags[(int)id] = true;
        SaveSystem.Save();
        return true;
    }
}

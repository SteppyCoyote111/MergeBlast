using UnityEngine;

// Meta-progression: coins and three cannon upgrades. In-memory (saves are out of scope).
public static class Meta
{
    public static int Coins;
    public static int Battle = 1;
    public static readonly int[] Level = new int[3];

    // Stars: 1-3 per won battle (one per heart left), spent on cannon skins.
    public static int Stars;
    public static int Skin;
    // skills bought with coins on the skills screen: 0 laser, 2 blades (slot 1 was the shield, now a battle drop)
    // a battle-1 win pays ~180 coins, so the laser takes ~1 win and the blades ~2 wins (competing with upgrades)
    public static readonly bool[] Skill = new bool[3];
    public static readonly int[] SkillCost = { 200, 0, 350 };
    public static readonly int[] SkillSlots = { 0, 2 };
    // TEST: set true to make skills free for device testing
    public static bool TestFreeSkills = false;
    public static int SkillPrice(int i) => TestFreeSkills ? 0 : SkillCost[i];
    public static readonly bool[] Owned = { true, false, false, false };

    public struct SkinDef
    {
        public Color Body, Barrel, Accent, Bullet, Glow;
        public int Cost, Emblem; // emblem: 0 star, 1 flame, 2 slime, 3 crown
        public SkinDef(Color body, Color barrel, Color accent, Color bullet, Color glow, int cost, int emblem)
        { Body = body; Barrel = barrel; Accent = accent; Bullet = bullet; Glow = glow; Cost = cost; Emblem = emblem; }
    }
    public static readonly SkinDef[] Skins =
    {
        new SkinDef(Art.Hex("2F63F0"), Art.Hex("4F8DFF"), Art.Hex("5B8CFF"), Art.Hex("FFF1B8"), Art.Hex("FFCC4D"), 0, 0), // classic
        new SkinDef(Art.Hex("E8372A"), Art.Hex("FF7A1A"), Art.Hex("FFA02E"), Art.Hex("FFD27A"), Art.Hex("FF6A2A"), 3, 1), // flame
        new SkinDef(Art.Hex("2DB84A"), Art.Hex("4CD964"), Art.Hex("B6F03C"), Art.Hex("D9FFB0"), Art.Hex("4CFF7A"), 6, 2), // toxic
        new SkinDef(Art.Hex("F2A900"), Art.Hex("FFC93C"), Art.Hex("FFD23F"), Color.white, Art.Hex("FFE27A"), 9, 3),        // gold
    };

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

    public static string Format(int i, float v) => i == 1 ? v.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + L.T("per_sec") : "x" + v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

    public static int Cost(int i) => Mathf.RoundToInt(100f * Mathf.Pow(1.6f, Level[i]) / 5f) * 5;

    // Each battle the balls get tougher so upgrades stay meaningful.
    public static float HpScale => 1f + 0.22f * (Battle - 1);
}

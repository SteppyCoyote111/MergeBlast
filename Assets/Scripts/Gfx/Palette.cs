using UnityEngine;

// Every named colour of the game in one place.
public static class Palette
{
    public static readonly Color Navy = Hex("1B1640");
    public static readonly Color Ink = Hex("160F38");
    public static readonly Color Gold = Hex("FFC93C");
    public static readonly Color Green = Hex("2ED47A");
    public static readonly Color Red = Hex("FF4D6D");
    public static readonly Color Blue = Hex("3D8BFF");
    public static readonly Color Purple = Hex("8E5CFF");
    public static readonly Color Disabled = Hex("5B5480");
    public static readonly Color Panel = Hex("2E2470");
    public static readonly Color HeartLost = Hex("4A4270");

    public static readonly Color Laser = Hex("FF4FD8"), LaserGlow = Hex("9B5CFF");
    public static readonly Color Shield = Hex("3FB6FF");
    public static readonly Color Blade = Hex("7FF0FF");
    public static readonly Color Ice = new Color32(0xA8, 0xE6, 0xFF, 0xFF);
    public static readonly Color IceBase = new Color32(0x24, 0x50, 0x7A, 0xFF);

    public static readonly Color[] Upgrade = { Hex("FF5E62"), Hex("FFB627"), Hex("37D6A0") };

    static readonly Color[] ValueColors =
    {
        Hex("4FC3F7"), Hex("37D6A0"), Hex("FFD54F"), Hex("FF9F43"), Hex("FF5E62"),   // 2..32
        Hex("F368E0"), Hex("9B6BFF"), Hex("5F7CFF"), Hex("00D2D3"), Hex("FFC312"),   // 64..1024
    };

    public static Color ForValue(int v) => ValueColors[Mathf.Clamp(BallValues.Tier(v) - 1, 0, ValueColors.Length - 1)];

    public static Color Skill(SkillId id) => id == SkillId.Laser ? Laser : Blade;

    public static Color WithAlpha(Color c, float a) { c.a = a; return c; }

    public static Color Hex(string h)
    {
        Color c;
        ColorUtility.TryParseHtmlString("#" + h, out c);
        return c;
    }
}

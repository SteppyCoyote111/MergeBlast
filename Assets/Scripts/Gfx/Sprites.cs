using UnityEngine;

// All sprites of the game: shapes generated at startup + painted art from Resources/Art.
public static class Sprites
{
    public static Sprite Circle, Ball, Ring, Glow, Shine, Star, Star5, Pixel, Capsule, Coin, Background, Rounded, RoundedSmall;
    public static Sprite Heart, Blade, ShieldDrop;

    public static void Init()
    {
        if (Circle != null) return;
        Circle = SpriteFactory.Make(128, (x, y) => new Color(1, 1, 1, SpriteFactory.Disc(x, y)));
        Ball = SpriteFactory.Make(256, BallShade);
        Ring = SpriteFactory.Make(256, (x, y) =>
        {
            float d = Mathf.Sqrt(x * x + y * y);
            return new Color(1, 1, 1, Mathf.Clamp01((1f - d) * 40f) * Mathf.Clamp01((d - 0.82f) * 40f));
        });
        Glow = SpriteFactory.Make(128, (x, y) => new Color(1, 1, 1, Mathf.Pow(Mathf.Clamp01(1f - Mathf.Sqrt(x * x + y * y)), 2f)));
        Shine = SpriteFactory.Make(64, (x, y) => new Color(1, 1, 1, Mathf.Clamp01((1f - Mathf.Sqrt(x * x + y * y * 2.2f)) * 3f) * 0.9f));
        Star = SpriteFactory.Make(64, (x, y) =>
            new Color(1, 1, 1, Mathf.Clamp01(1f - (Mathf.Abs(x) * Mathf.Abs(y) * 18f + Mathf.Sqrt(x * x + y * y) * 0.9f))));
        Star5 = SpriteFactory.Mask(128, (x, y) => SpriteFactory.Star5Distance(x, y + 0.05f, 0.84f, 0.45f) - 0.07f < 0f);
        Pixel = SpriteFactory.Make(4, (x, y) => Color.white);
        Capsule = SpriteFactory.Make(32, 96, (x, y) =>
        {
            float px = x * 16f, py = y * 48f, cy = Mathf.Clamp(py, -32f, 32f);
            return new Color(1, 1, 1, Mathf.Clamp01(16f - Mathf.Sqrt(px * px + (py - cy) * (py - cy))));
        }, 96);
        Coin = SpriteFactory.Make(128, CoinShade);
        Background = SpriteFactory.VerticalGradient(Palette.Hex("1A1440"), Palette.Hex("3A2A8C"), Palette.Hex("2B1E6B"));
        Rounded = SpriteFactory.Rounded(96, 36);
        RoundedSmall = SpriteFactory.Rounded(48, 16);

        // painted art cut from the reference images
        Heart = Load("heart");
        Blade = Load("blade_world");
        ShieldDrop = Load("skill_shield_c");
    }

    public static Sprite SkillTile(SkillId id) => Load(SkillName(id));
    public static Sprite SkillIcon(SkillId id) => Load(SkillName(id) + "_c");

    static string SkillName(SkillId id) => id == SkillId.Laser ? "skill_laser" : "skill_blades";

    static Sprite Load(string name)
    {
        var s = Resources.Load<Sprite>("Art/" + name);
        return s ? s : Circle;
    }

    // soft shading: lighter top-left, darker rim
    static Color BallShade(float x, float y)
    {
        float shade = Mathf.Clamp01(0.82f + 0.25f * (-x * 0.5f + y * 0.7f));
        float rim = Mathf.SmoothStep(0.80f, 1f, Mathf.Sqrt(x * x + y * y)) * 0.25f;
        float s = shade - rim;
        return new Color(s, s, s, SpriteFactory.Disc(x, y));
    }

    static Color CoinShade(float x, float y)
    {
        float d = Mathf.Sqrt(x * x + y * y);
        Color c = d > 0.78f ? Palette.Hex("E89A12") : d > 0.66f ? Palette.Hex("FFB627") : Palette.Hex("FFD84A");
        if (d < 0.66f && Mathf.Abs(x) < 0.12f && Mathf.Abs(y) < 0.38f) c = Palette.Hex("F0A21A"); // engraved bar
        if (d < 0.6f && x < -0.15f && y > 0.15f) c = Color.Lerp(c, Palette.Hex("FFF3B0"), 0.45f);
        c.a = Mathf.Clamp01((1f - d) * 64f);
        return c;
    }
}

using UnityEngine;
using static Synth;

// The sound effect library, synthesized once at startup.
public static class Sounds
{
    public static AudioClip Shot, Hit, Pop, Merge, Coin, Buy, Hurt, Win, Lose, Click, Whoosh, Zap;

    public static void Init()
    {
        if (Shot != null) return;
        Shot = Render(0.06f, (t, k) => Square(t, Mathf.Lerp(900, 500, k)) * (1 - k) * 0.25f);
        Hit = Render(0.05f, (t, k) => (Noise() * 0.5f + Square(t, 1400)) * (1 - k) * 0.22f);
        Pop = Render(0.16f, (t, k) => Sin(t, Mathf.Lerp(700, 180, k)) * Mathf.Pow(1 - k, 2) * 0.7f);
        Merge = Render(0.35f, (t, k) => (Sin(t, k < 0.4f ? 520 : 780) + 0.5f * Sin(t, k < 0.4f ? 1040 : 1560)) * Mathf.Pow(1 - k, 1.5f) * 0.45f);
        Coin = Render(0.12f, (t, k) => Sin(t, k < 0.35f ? 1320 : 1760) * (1 - k) * 0.35f);
        Buy = Render(0.45f, (t, k) => Sin(t, k < 0.25f ? 660 : k < 0.5f ? 880 : k < 0.75f ? 1100 : 1320) * (1 - k * 0.7f) * 0.4f);
        Hurt = Render(0.4f, (t, k) => (Square(t, Mathf.Lerp(220, 70, k)) * 0.5f + LowNoise(0.2f) * 0.5f) * (1 - k) * 0.6f);
        Win = Render(0.9f, (t, k) => (Sin(t, k < 0.2f ? 523 : k < 0.4f ? 659 : k < 0.6f ? 784 : 1046) + 0.3f * Square(t, k < 0.6f ? 261 : 523)) * (1 - k * 0.8f) * 0.35f);
        Lose = Render(0.9f, (t, k) => Square(t, k < 0.3f ? 392 : k < 0.6f ? 330 : 262) * (1 - k) * 0.25f);
        Click = Render(0.04f, (t, k) => Sin(t, 1800) * (1 - k) * 0.3f);
        Zap = Render(0.4f, (t, k) => (Noise() * 0.55f * (Mathf.Sin(t * 170f) > 0f ? 1f : 0.25f) + Square(t, Mathf.Lerp(1900, 260, k)) * 0.35f) * Mathf.Pow(1 - k, 1.4f) * 0.7f);
        Whoosh = Render(0.3f, (t, k) => LowNoise(0.5f - k * 0.4f) * Mathf.Sin(k * Mathf.PI) * 0.35f);
    }
}

using UnityEngine;

// Pure numbers derived from a ball's 2048 value.
public static class BallValues
{
    public const int MaxMergeValue = 1024;

    public static int Tier(int v) { int n = 0; while (v > 1) { v >>= 1; n++; } return n; }
    public static float Radius(int v) => 0.42f + 0.16f * Tier(v);
    public static float Hp(int v, float hpScale) => Mathf.Max(1f, Mathf.Round(v * 0.35f * hpScale));

    // HP of the ball plus everything it will split into
    public static float FullWork(int v, float hpScale) => v < 2 ? 0f : Hp(v, hpScale) + 2f * FullWork(v / 2, hpScale);
}

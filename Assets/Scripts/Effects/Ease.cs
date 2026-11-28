// Easing curves, t in [0, 1].
public static class Ease
{
    public static float OutBack(float t)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        t -= 1f;
        return 1f + c3 * t * t * t + c1 * t * t;
    }

    public static float OutCubic(float t) { t = 1f - t; return 1f - t * t * t; }
    public static float InCubic(float t) => t * t * t;
}

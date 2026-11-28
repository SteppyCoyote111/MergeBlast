using UnityEngine;

// Global time state: the pause flag and the "normal" time scale (battle-end slow motion, debug speed-up).
public static class GameTime
{
    public static bool Paused { get; private set; }
    public static float Scale { get; private set; } = 1f;

    public static void SetScale(float scale)
    {
        Scale = scale;
        if (!Paused) Time.timeScale = scale;
    }

    public static void SetPaused(bool paused)
    {
        Paused = paused;
        Time.timeScale = paused ? 0f : Scale;
    }

    public static void Reset()
    {
        Paused = false;
        SetScale(1f);
    }
}

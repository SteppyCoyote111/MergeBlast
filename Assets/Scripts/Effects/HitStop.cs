using UnityEngine;

// Freezes the game for a split second on heavy impacts; keeps time stopped while paused.
public class HitStop : MonoBehaviour
{
    float _left;

    public void Trigger(float seconds) => _left = Mathf.Max(_left, seconds);

    void Update()
    {
        if (GameTime.Paused) { Time.timeScale = 0f; return; }
        if (_left <= 0f) return;
        _left -= Time.unscaledDeltaTime;
        Time.timeScale = _left > 0f ? 0.05f : GameTime.Scale;
    }
}

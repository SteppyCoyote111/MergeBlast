using UnityEngine;

// Facade over the effect systems so gameplay code has one entry point for juice.
public static class Fx
{
    static ParticleFx _particles;
    static FloatingTextFx _texts;
    static CameraShake _shake;
    static HitStop _hitStop;

    public static void Init()
    {
        var go = new GameObject("Fx");
        _particles = go.AddComponent<ParticleFx>();
        _texts = go.AddComponent<FloatingTextFx>();
        _shake = go.AddComponent<CameraShake>();
        _hitStop = go.AddComponent<HitStop>();
    }

    public static void Burst(Vector2 pos, Color c, int n, float speed, float size, float life = 0.6f, Sprite sprite = null, float gravity = 10f)
        => _particles.Burst(pos, c, n, speed, size, life, sprite, gravity);

    public static void Ring(Vector2 pos, Color c, float radius, float dur = 0.35f) => _particles.Ring(pos, c, radius, dur);
    public static void Flash(Vector2 pos, Color c, float size, float dur = 0.2f) => _particles.Flash(pos, c, size, dur);
    public static void Text(Vector2 pos, string s, Color c, float scale = 1f, float life = 0.9f) => _texts.Show(pos, s, c, scale, life);
    public static void Shake(float amount) => _shake.Add(amount);
    public static void HitStop(float seconds) => _hitStop.Trigger(seconds);

    public static void Clear()
    {
        _particles.Clear();
        _texts.Clear();
    }
}

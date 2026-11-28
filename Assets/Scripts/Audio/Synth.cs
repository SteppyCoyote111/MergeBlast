using UnityEngine;

// Waveform primitives + rendering of a short mono clip.
public static class Synth
{
    public const int SampleRate = 44100;
    public delegate float Wave(float t, float k); // t = seconds, k = 0..1 progress

    static float _lowPass;

    public static float Sin(float t, float f) => Mathf.Sin(2 * Mathf.PI * f * t);
    public static float Square(float t, float f) => Mathf.Sin(2 * Mathf.PI * f * t) > 0 ? 0.6f : -0.6f;
    public static float Triangle(float f, float t) { float p = f * t; p -= Mathf.Floor(p); return 4f * Mathf.Abs(p - 0.5f) - 1f; }
    public static float Noise() => Random.value * 2f - 1f;
    public static float LowNoise(float a) { _lowPass = Mathf.Lerp(_lowPass, Noise(), Mathf.Clamp01(a)); return _lowPass; }
    public static float Midi(int note) => 440f * Mathf.Pow(2f, (note - 69) / 12f);

    public static AudioClip Render(float duration, Wave wave)
    {
        int n = (int)(SampleRate * duration);
        var data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float attack = Mathf.Clamp01(i / 200f); // avoids clicks
            data[i] = Mathf.Clamp(wave(i / (float)SampleRate, i / (float)n) * attack, -1f, 1f);
        }
        var clip = AudioClip.Create("sfx", n, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}

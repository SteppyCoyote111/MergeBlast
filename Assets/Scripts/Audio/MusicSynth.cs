using UnityEngine;
using static Synth;

// 8-bar chiptune loop (Am F C G x2): bass, arpeggio, kick/snare/hat. Seamless.
public static class MusicSynth
{
    const int Rate = 22050;
    const float Bpm = 124f;
    const int Bars = 8;

    static readonly int[] Roots = { 45, 41, 48, 43, 45, 41, 48, 43 };
    static readonly bool[] Minor = { true, false, false, false, true, false, false, false };
    static readonly int[] Arp = { 0, 1, 2, 1, 0, 1, 2, 3, 0, 1, 2, 1, 3, 2, 1, 2 };

    public static AudioClip Generate()
    {
        float beat = 60f / Bpm, step = beat / 4f;
        int n = (int)(Rate * beat * 4 * Bars);
        var data = new float[n];
        var rng = new System.Random(7);
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)Rate;
            int s = (int)(t / step);
            float ts = t - s * step;
            int bar = (s / 16) % Bars, st = s % 16;
            int root = Roots[bar], ci = Arp[st];
            int interval = ci == 0 ? 0 : ci == 1 ? (Minor[bar] ? 3 : 4) : ci == 2 ? 7 : 12;

            int e = s / 2; float te = t - e * step * 2f;
            float bass = Triangle(Midi(root + (e % 2 == 1 ? 12 : 0)), te) * Mathf.Exp(-te * 5f) * 0.3f * Mathf.Clamp01(te * 400f);
            float lead = Triangle(Midi(root + 24 + interval), ts) * Mathf.Exp(-ts * 16f) * (bar >= 4 ? 0.13f : 0.1f) * Mathf.Clamp01(ts * 400f);

            int q = s / 4; float tq = t - q * beat;
            float kick = q % 2 == 0 ? Mathf.Sin(2f * Mathf.PI * (48f * tq + 4f * (1f - Mathf.Exp(-tq * 30f)))) * Mathf.Exp(-tq * 8f) * 0.45f : 0f;
            float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
            float snare = q % 2 == 1 ? noise * Mathf.Exp(-tq * 22f) * 0.14f : 0f;
            float hat = st % 4 == 2 ? noise * Mathf.Exp(-ts * 70f) * 0.05f : 0f;
            data[i] = Mathf.Clamp((bass + lead + kick + snare + hat) * 0.85f, -1f, 1f);
        }
        var clip = AudioClip.Create("music", n, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}

using UnityEngine;

// Procedurally synthesized sound effects.
public class Sfx : MonoBehaviour
{
    public static Sfx I;
    AudioSource[] _src;
    int _next;
    float _lastHit, _lastShot;

    public AudioClip Shot, Hit, Pop, Merge, Boom, Coin, Buy, Hurt, Win, Lose, Click, Whoosh, Zap;

    const int SR = 44100;

    void Awake()
    {
        I = this;
        _src = new AudioSource[12];
        for (int i = 0; i < _src.Length; i++) { _src[i] = gameObject.AddComponent<AudioSource>(); _src[i].playOnAwake = false; }
        Shot = Gen(0.06f, (t, k) => Sq(t, Mathf.Lerp(900, 500, k)) * (1 - k) * 0.25f);
        Hit = Gen(0.05f, (t, k) => (Noise() * 0.5f + Sq(t, 1400)) * (1 - k) * 0.22f);
        Pop = Gen(0.16f, (t, k) => Sin(t, Mathf.Lerp(700, 180, k)) * Mathf.Pow(1 - k, 2) * 0.7f);
        Merge = Gen(0.35f, (t, k) => (Sin(t, k < 0.4f ? 520 : 780) + 0.5f * Sin(t, k < 0.4f ? 1040 : 1560)) * Mathf.Pow(1 - k, 1.5f) * 0.45f);
        Boom = Gen(0.8f, (t, k) => (LowNoise(0.06f + k * 0.3f) * 1.4f + Sin(t, Mathf.Lerp(120, 40, k)) * 0.8f) * Mathf.Pow(1 - k, 2.2f) * 0.8f);
        Coin = Gen(0.12f, (t, k) => (Sin(t, k < 0.35f ? 1320 : 1760)) * (1 - k) * 0.35f);
        Buy = Gen(0.45f, (t, k) => Sin(t, k < 0.25f ? 660 : k < 0.5f ? 880 : k < 0.75f ? 1100 : 1320) * (1 - k * 0.7f) * 0.4f);
        Hurt = Gen(0.4f, (t, k) => (Sq(t, Mathf.Lerp(220, 70, k)) * 0.5f + LowNoise(0.2f) * 0.5f) * (1 - k) * 0.6f);
        Win = Gen(0.9f, (t, k) => (Sin(t, k < 0.2f ? 523 : k < 0.4f ? 659 : k < 0.6f ? 784 : 1046) + 0.3f * Sq(t, k < 0.6f ? 261 : 523)) * (1 - k * 0.8f) * 0.35f);
        Lose = Gen(0.9f, (t, k) => (Sq(t, k < 0.3f ? 392 : k < 0.6f ? 330 : 262)) * (1 - k) * 0.25f);
        Click = Gen(0.04f, (t, k) => Sin(t, 1800) * (1 - k) * 0.3f);
        _music = gameObject.AddComponent<AudioSource>();
        _music.loop = true; _music.playOnAwake = false; _music.volume = 0f;
        _music.clip = GenMusic(); _music.Play();
        Zap = Gen(0.4f, (t, k) => (Noise() * 0.55f * (Mathf.Sin(t * 170f) > 0f ? 1f : 0.25f) + Sq(t, Mathf.Lerp(1900, 260, k)) * 0.35f) * Mathf.Pow(1 - k, 1.4f) * 0.7f);
        Whoosh = Gen(0.3f, (t, k) => LowNoise(0.5f - k * 0.4f) * Mathf.Sin(k * Mathf.PI) * 0.35f);
    }

    public void Play(AudioClip c, float vol = 1f, float pitch = 1f)
    {
        if (c == null || !L.SoundOn) return;
        var s = _src[_next]; _next = (_next + 1) % _src.Length;
        s.pitch = pitch; s.volume = vol; s.clip = c; s.Play();
    }

    public void PlayShot() { if (Time.unscaledTime - _lastShot < 0.05f) return; _lastShot = Time.unscaledTime; Play(Shot, 0.35f, Random.Range(0.95f, 1.1f)); }
    public void PlayHit() { if (Time.unscaledTime - _lastHit < 0.04f) return; _lastHit = Time.unscaledTime; Play(Hit, 0.6f, Random.Range(0.9f, 1.2f)); }

    AudioSource _music;
    public bool Duck; // quieter music while paused
    void Update()
    {
        float target = L.MusicOn ? (Duck ? 0.07f : 0.22f) : 0f;
        _music.volume = Mathf.MoveTowards(_music.volume, target, Time.unscaledDeltaTime * 0.6f);
    }

    // 8-bar chiptune loop (Am F C G x2): bass, arpeggio, kick/snare/hat. Seamless loop.
    AudioClip GenMusic()
    {
        const int sr = 22050;
        const float bpm = 124f;
        float beat = 60f / bpm, step = beat / 4f;
        const int bars = 8;
        int n = (int)(sr * beat * 4 * bars);
        var d = new float[n];
        int[] roots = { 45, 41, 48, 43, 45, 41, 48, 43 };
        bool[] minor = { true, false, false, false, true, false, false, false };
        int[] arp = { 0, 1, 2, 1, 0, 1, 2, 3, 0, 1, 2, 1, 3, 2, 1, 2 };
        var rng = new System.Random(7);
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)sr;
            int s = (int)(t / step);
            float ts = t - s * step;
            int bar = (s / 16) % bars, st = s % 16;
            int r = roots[bar];
            int third = minor[bar] ? 3 : 4;
            int ci = arp[st];
            int iv = ci == 0 ? 0 : ci == 1 ? third : ci == 2 ? 7 : 12;

            int e = s / 2; float te = t - e * step * 2f;
            float bass = Tri(Midi(r + (e % 2 == 1 ? 12 : 0)), te) * Mathf.Exp(-te * 5f) * 0.3f * Mathf.Clamp01(te * 400f);
            float lead = Tri(Midi(r + 24 + iv), ts) * Mathf.Exp(-ts * 16f) * (bar >= 4 ? 0.13f : 0.1f) * Mathf.Clamp01(ts * 400f);

            int q = s / 4; float tq = t - q * beat;
            float kick = (q % 2 == 0) ? Mathf.Sin(2f * Mathf.PI * (48f * tq + 4f * (1f - Mathf.Exp(-tq * 30f)))) * Mathf.Exp(-tq * 8f) * 0.45f : 0f;
            float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
            float snare = (q % 2 == 1) ? noise * Mathf.Exp(-tq * 22f) * 0.14f : 0f;
            float hat = (st % 4 == 2) ? noise * Mathf.Exp(-ts * 70f) * 0.05f : 0f;
            d[i] = Mathf.Clamp((bass + lead + kick + snare + hat) * 0.85f, -1f, 1f);
        }
        var c = AudioClip.Create("music", n, 1, sr, false);
        c.SetData(d, 0);
        return c;
    }
    static float Midi(int m) => 440f * Mathf.Pow(2f, (m - 69) / 12f);
    static float Tri(float f, float t) { float p = f * t; p -= Mathf.Floor(p); return 4f * Mathf.Abs(p - 0.5f) - 1f; }

    delegate float Wave(float t, float k);
    float _lp;
    float Noise() => Random.value * 2f - 1f;
    float LowNoise(float a) { _lp = Mathf.Lerp(_lp, Noise(), Mathf.Clamp01(a)); return _lp; }
    static float Sin(float t, float f) => Mathf.Sin(2 * Mathf.PI * f * t);
    static float Sq(float t, float f) => Mathf.Sin(2 * Mathf.PI * f * t) > 0 ? 0.6f : -0.6f;

    AudioClip Gen(float dur, Wave w)
    {
        int n = (int)(SR * dur);
        var d = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SR, k = i / (float)n;
            float attack = Mathf.Clamp01(i / 200f);
            d[i] = Mathf.Clamp(w(t, k) * attack, -1f, 1f);
        }
        var c = AudioClip.Create("sfx", n, 1, SR, false);
        c.SetData(d, 0);
        return c;
    }
}

using UnityEngine;

// Plays sound effects through a small pool of AudioSources; rate-limits rapid-fire sounds.
public class Sfx : MonoBehaviour
{
    public static Sfx I { get; private set; }

    AudioSource[] _sources;
    int _next;
    float _lastHit, _lastShot;

    void Awake()
    {
        I = this;
        Sounds.Init();
        _sources = new AudioSource[12];
        for (int i = 0; i < _sources.Length; i++)
        {
            _sources[i] = gameObject.AddComponent<AudioSource>();
            _sources[i].playOnAwake = false;
        }
    }

    public void Play(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (clip == null || !Settings.SoundOn) return;
        var s = _sources[_next];
        _next = (_next + 1) % _sources.Length;
        s.pitch = pitch; s.volume = volume; s.clip = clip;
        s.Play();
    }

    public void PlayShot()
    {
        if (Time.unscaledTime - _lastShot < 0.05f) return;
        _lastShot = Time.unscaledTime;
        Play(Sounds.Shot, 0.35f, Random.Range(0.95f, 1.1f));
    }

    public void PlayHit()
    {
        if (Time.unscaledTime - _lastHit < 0.04f) return;
        _lastHit = Time.unscaledTime;
        Play(Sounds.Hit, 0.6f, Random.Range(0.9f, 1.2f));
    }
}

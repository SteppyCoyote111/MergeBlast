using UnityEngine;

// Background music loop with a fade toward the target volume (quieter while paused).
public class MusicPlayer : MonoBehaviour
{
    public static MusicPlayer I { get; private set; }
    public bool Ducked { get; set; }

    AudioSource _source;

    void Awake()
    {
        I = this;
        _source = gameObject.AddComponent<AudioSource>();
        _source.loop = true;
        _source.playOnAwake = false;
        _source.volume = 0f;
        _source.clip = MusicSynth.Generate();
        _source.Play();
    }

    void Update()
    {
        float target = Settings.MusicOn ? (Ducked ? 0.07f : 0.22f) : 0f;
        _source.volume = Mathf.MoveTowards(_source.volume, target, Time.unscaledDeltaTime * 0.6f);
    }
}

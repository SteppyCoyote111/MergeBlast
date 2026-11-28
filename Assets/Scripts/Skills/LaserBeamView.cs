using UnityEngine;

// The laser's look: a flickering pink beam with a white core, wide glow and a muzzle flare.
public class LaserBeamView
{
    readonly Transform _beam;
    readonly SpriteRenderer _glow, _body, _core, _flare;

    public LaserBeamView(Transform parent)
    {
        _beam = new GameObject("Laser").transform;
        _beam.SetParent(parent, false);
        _glow = WorldSprite.Create("glow", Sprites.Glow, Palette.WithAlpha(Palette.LaserGlow, 0.6f), 60, _beam);
        _body = WorldSprite.Create("beam", Sprites.Pixel, Palette.Laser, 61, _beam);
        _core = WorldSprite.Create("core", Sprites.Pixel, Color.white, 62, _beam);
        _flare = WorldSprite.Create("flare", Sprites.Glow, new Color(1f, 0.55f, 0.95f, 0.85f), 63, parent);
        Show(false);
    }

    public void Show(bool on)
    {
        _beam.gameObject.SetActive(on);
        _flare.gameObject.SetActive(on);
    }

    // k = 0..1 grow-in / thin-out factor
    public void Layout(float x, float bottom, float top, float k)
    {
        float t = Time.time, len = top - bottom;
        float flicker = 1f + 0.2f * Mathf.Sin(t * 70f) + 0.08f * Mathf.Sin(t * 23f);
        _beam.position = new Vector3(x, bottom + len * 0.5f, 0);
        _body.transform.localScale = new Vector3(0.5f * flicker * k, len, 1);
        _core.transform.localScale = new Vector3(0.18f * flicker * k, len, 1);
        _glow.transform.localScale = new Vector3(2.6f * k * (0.9f + 0.1f * flicker), len * 1.25f, 1);
        _body.color = Color.Lerp(Palette.Laser, Palette.LaserGlow, 0.5f + 0.5f * Mathf.Sin(t * 9f));
        _flare.transform.position = new Vector3(x, bottom, 0);
        _flare.transform.localScale = Vector3.one * (1.25f + 0.25f * Mathf.Sin(t * 50f)) * k;
    }
}

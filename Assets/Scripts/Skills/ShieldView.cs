using UnityEngine;

// The shield dome: glow, translucent fill, bright rim and a ripple ring; flashes on impact, blinks before ending.
public class ShieldView
{
    readonly Transform _root;
    readonly SpriteRenderer _glow, _fill, _rim, _ripple;

    public ShieldView(Transform parent)
    {
        var c = Palette.Shield;
        _root = new GameObject("Shield").transform;
        _root.SetParent(parent, false);
        _glow = WorldSprite.Create("glow", Sprites.Glow, Palette.WithAlpha(c, 0.45f), 64, _root);
        _glow.transform.localScale = Vector3.one * 1.7f;
        _fill = WorldSprite.Create("fill", Sprites.Circle, Palette.WithAlpha(c, 0.14f), 65, _root);
        _rim = WorldSprite.Create("ring", Sprites.Ring, c, 66, _root);
        _ripple = WorldSprite.Create("ring2", Sprites.Ring, new Color(1f, 1f, 1f, 0.5f), 67, _root);
        Show(false);
    }

    public void Show(bool on) => _root.gameObject.SetActive(on);

    public void Layout(Vector2 centre, float diameter, bool visible, float impact)
    {
        var c = Palette.Shield;
        float t = Time.time, ripple = Mathf.Repeat(t * 0.8f, 1f);
        _root.position = centre;
        _root.localScale = Vector3.one * diameter;
        _ripple.transform.localScale = Vector3.one * Mathf.Lerp(0.55f, 1f, ripple);
        _ripple.color = new Color(1, 1, 1, visible ? 0.5f * (1f - ripple) : 0f);
        _rim.color = visible ? Color.Lerp(c, Color.white, impact * 5f) : Color.clear;
        _fill.color = Palette.WithAlpha(c, visible ? 0.14f + impact : 0f);
        _glow.color = Palette.WithAlpha(c, visible ? 0.4f + 0.1f * Mathf.Sin(t * 6f) : 0f);
    }
}

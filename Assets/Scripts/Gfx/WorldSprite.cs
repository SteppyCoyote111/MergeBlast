using UnityEngine;

// Creates world-space SpriteRenderers.
public static class WorldSprite
{
    public static SpriteRenderer Create(string name, Sprite sprite, Color color, int order, Transform parent = null)
    {
        var go = new GameObject(name);
        if (parent) go.transform.SetParent(parent, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = order;
        return sr;
    }

    // a sprite with a soft glow child behind it
    public static SpriteRenderer WithGlow(string name, Sprite sprite, Color color, Color glow, float glowScale, int order, Transform parent)
    {
        var sr = Create(name, sprite, color, order, parent);
        var g = Create("glow", Sprites.Glow, glow, order - 1, sr.transform);
        g.transform.localScale = Vector3.one * glowScale;
        return sr;
    }
}

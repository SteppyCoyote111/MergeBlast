using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Code-built uGUI primitives: rects, images, labels and the full-screen dim.
public static class Ui
{
    static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

    public static RectTransform Rect(Transform parent, string name, Vector2 aMin, Vector2 aMax, Vector2 pos, Vector2 size, Vector2? pivot = null)
    {
        var rt = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rt.SetParent(parent, false);
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.pivot = pivot ?? Middle;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    public static RectTransform Center(Transform parent, string name, Vector2 pos, Vector2 size) => Rect(parent, name, Middle, Middle, pos, size);

    public static RectTransform Stretch(Transform parent, string name) => Rect(parent, name, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

    // stretched child inset by `inset` px on every side (negative = outset)
    public static RectTransform Inset(Transform parent, string name, float inset)
        => Rect(parent, name, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-inset * 2, -inset * 2));

    public static RectTransform Anchored(RectTransform rt, Vector2 anchor, Vector2 pos)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
        return rt;
    }

    public static Image Img(RectTransform rt, Sprite s, Color c, bool sliced = false)
    {
        var im = rt.gameObject.AddComponent<Image>();
        im.sprite = s;
        im.color = c;
        im.raycastTarget = false;
        if (sliced) { im.type = Image.Type.Sliced; im.pixelsPerUnitMultiplier = 1f; }
        return im;
    }

    public static Image Img(Transform parent, string name, Sprite s, Color c, Vector2 pos, Vector2 size, bool sliced = false)
        => Img(Center(parent, name, pos, size), s, c, sliced);

    // rounded panel with a drop shadow below it
    public static Image Panel(RectTransform rt, Color face, float shadowDrop = 18f)
    {
        Img(Rect(rt, "sh", Vector2.zero, Vector2.one, new Vector2(0, -shadowDrop), Vector2.zero), Sprites.Rounded, new Color(0, 0, 0, 0.35f), true);
        return Img(Stretch(rt, "face"), Sprites.Rounded, face, true);
    }

    public static TextMeshProUGUI Txt(Transform parent, string text, float size, Color c, Vector2 pos, Vector2 box,
        bool outline = true, TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        var t = Center(parent, "txt", pos, box).gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.color = c;
        t.alignment = align;
        t.fontStyle = FontStyles.Bold;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.enableAutoSizing = true; // Russian labels are longer
        t.fontSizeMax = size;
        t.fontSizeMin = size * 0.5f;
        t.raycastTarget = false;
        if (outline && Fonts.Outlined) t.fontSharedMaterial = Fonts.Outlined;
        return t;
    }

    // full-screen tinted backdrop that swallows touches (and optionally closes on tap)
    public static Image Dim(Transform parent, Color c, Action onTap = null)
    {
        var im = Img(Stretch(parent, "dim"), Sprites.Pixel, c);
        im.raycastTarget = true;
        if (onTap != null)
        {
            var b = im.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => onTap());
        }
        return im;
    }
}

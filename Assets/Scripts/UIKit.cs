using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Code-built uGUI helpers.
public static class UIKit
{
    public static Material Outlined;

    public static RectTransform Rect(Transform parent, string name, Vector2 aMin, Vector2 aMax, Vector2 pos, Vector2 size, Vector2? pivot = null)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = aMin; rt.anchorMax = aMax;
        rt.pivot = pivot ?? new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    public static RectTransform Center(Transform parent, string name, Vector2 pos, Vector2 size)
        => Rect(parent, name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size);

    public static RectTransform Stretch(Transform parent, string name)
        => Rect(parent, name, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

    public static Image Img(RectTransform rt, Sprite s, Color c, bool sliced = false)
    {
        var im = rt.gameObject.AddComponent<Image>();
        im.sprite = s; im.color = c;
        if (sliced) { im.type = Image.Type.Sliced; im.pixelsPerUnitMultiplier = 1f; }
        im.raycastTarget = false;
        return im;
    }

    public static Image Img(Transform parent, string name, Sprite s, Color c, Vector2 pos, Vector2 size, bool sliced = false)
        => Img(Center(parent, name, pos, size), s, c, sliced);

    public static TextMeshProUGUI Txt(Transform parent, string text, float size, Color c, Vector2 pos, Vector2 box, bool outline = true, TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        var rt = Center(parent, "txt", pos, box);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = size; t.color = c; t.alignment = align;
        t.fontStyle = FontStyles.Bold;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.enableAutoSizing = true; t.fontSizeMax = size; t.fontSizeMin = size * 0.5f;
        t.raycastTarget = false;
        if (outline && Outlined) t.fontSharedMaterial = Outlined;
        return t;
    }

    public class Btn
    {
        public RectTransform Root;
        public Image Face, Shadow;
        public TextMeshProUGUI Label;
        public Button Button;
        public Color Color;
        public void SetColor(Color c)
        {
            Color = c; Face.color = c;
            Shadow.color = Color.Lerp(c, Color.black, 0.45f);
        }
    }

    public static Btn Button(Transform parent, string label, Color color, Vector2 pos, Vector2 size, Action onClick, float fontSize = 64)
    {
        var b = new Btn();
        b.Root = Center(parent, "btn_" + label, pos, size);
        // hit area
        var hit = b.Root.gameObject.AddComponent<Image>();
        hit.color = new Color(0, 0, 0, 0);
        var body = Stretch(b.Root, "body");
        b.Shadow = Img(Rect(body, "shadow", Vector2.zero, Vector2.one, new Vector2(0, -14), Vector2.zero), Art.Rounded, Color.black, true);
        b.Face = Img(Stretch(body, "face"), Art.Rounded, color, true);
        var gloss = Img(Rect(b.Face.rectTransform, "gloss", new Vector2(0, 0.55f), new Vector2(1, 1), new Vector2(0, -6), new Vector2(-24, -12)), Art.Rounded, new Color(1, 1, 1, 0.18f), true);
        b.Label = Txt(body, label, fontSize, Color.white, Vector2.zero, size);
        b.Label.rectTransform.anchorMin = Vector2.zero; b.Label.rectTransform.anchorMax = Vector2.one; b.Label.rectTransform.sizeDelta = Vector2.zero;
        b.Button = b.Root.gameObject.AddComponent<UnityEngine.UI.Button>();
        b.Button.transition = Selectable.Transition.None;
        b.Button.targetGraphic = hit;
        b.Button.onClick.AddListener(() => { Sfx.I.Play(Sfx.I.Click, 0.8f); onClick?.Invoke(); });
        var fx = b.Root.gameObject.AddComponent<PressFx>();
        fx.Body = body;
        b.SetColor(color);
        return b;
    }

    public static RectTransform CoinPill(Transform parent, Vector2 pos, out TextMeshProUGUI text, out RectTransform icon, Vector2? anchor = null)
    {
        var a = anchor ?? new Vector2(1, 1);
        var rt = Rect(parent, "coins", a, a, pos, new Vector2(300, 96));
        Img(rt, Art.Rounded, new Color(0, 0, 0, 0.35f), true);
        icon = Img(rt, "icon", Art.Coin, Color.white, new Vector2(-104, 0), new Vector2(92, 92)).rectTransform;
        text = Txt(rt, "0", 56, Color.white, new Vector2(30, 0), new Vector2(210, 90), true, TextAlignmentOptions.Center);
        return rt;
    }
}

// Squash on press, release bounce.
public class PressFx : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public RectTransform Body;
    public bool Pulse;
    float _target = 1f, _s = 1f, _t;
    public void OnPointerDown(PointerEventData e) { _target = 0.9f; }
    public void OnPointerUp(PointerEventData e) { _target = 1f; _s = 0.85f; }
    public void OnPointerExit(PointerEventData e) { _target = 1f; }
    void Update()
    {
        _t += Time.unscaledDeltaTime;
        _s = Mathf.Lerp(_s, _target, 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime));
        float p = Pulse && _target >= 1f ? 1f + 0.04f * Mathf.Sin(_t * 5f) : 1f;
        if (Body) Body.localScale = new Vector3(_s * p, (2f - _s) * 0f + _s * p, 1f);
    }
}

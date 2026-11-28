using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Chunky glossy button with a drop shadow, click sound and squash feedback.
public class UiButton
{
    public RectTransform Root { get; private set; }
    public RectTransform Body { get; private set; }
    public TextMeshProUGUI Label { get; private set; }
    public Button Button { get; private set; }
    public PressFx Press { get; private set; }
    Image _face, _shadow;

    public static UiButton Create(Transform parent, string label, Color color, Vector2 pos, Vector2 size, Action onClick, float fontSize = 64)
    {
        var b = new UiButton { Root = Ui.Center(parent, "btn_" + label, pos, size) };
        var hit = b.Root.gameObject.AddComponent<Image>();
        hit.color = Color.clear;
        b.Body = Ui.Stretch(b.Root, "body");
        b._shadow = Ui.Img(Ui.Rect(b.Body, "shadow", Vector2.zero, Vector2.one, new Vector2(0, -14), Vector2.zero), Sprites.Rounded, Color.black, true);
        b._face = Ui.Img(Ui.Stretch(b.Body, "face"), Sprites.Rounded, color, true);
        Ui.Img(Ui.Rect(b._face.rectTransform, "gloss", new Vector2(0, 0.55f), Vector2.one, new Vector2(0, -6), new Vector2(-24, -12)),
            Sprites.Rounded, new Color(1, 1, 1, 0.18f), true);
        b.Label = Ui.Txt(b.Body, label, fontSize, Color.white, Vector2.zero, size);
        var lr = b.Label.rectTransform;
        lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one; lr.sizeDelta = Vector2.zero;

        b.Button = b.Root.gameObject.AddComponent<Button>();
        b.Button.transition = Selectable.Transition.None;
        b.Button.targetGraphic = hit;
        b.Button.onClick.AddListener(() => { Sfx.I.Play(Sounds.Click, 0.8f); onClick?.Invoke(); });
        b.Press = b.Root.gameObject.AddComponent<PressFx>();
        b.Press.Body = b.Body;
        b.SetColor(color);
        return b;
    }

    // label that follows the language
    public static UiButton Localized(Transform parent, string key, Color color, Vector2 pos, Vector2 size, Action onClick, float fontSize)
    {
        var b = Create(parent, Loc.T(key), color, pos, size, onClick, fontSize);
        Loc.Bind(b.Label, key);
        return b;
    }

    // small square icon button anchored to a screen corner
    public static UiButton Corner(Transform parent, Vector2 anchor, Vector2 pos, Action onClick)
    {
        var b = Create(parent, "", Palette.Purple, Vector2.zero, new Vector2(112, 112), onClick);
        Ui.Anchored(b.Root, anchor, pos);
        return b;
    }

    public void SetColor(Color c)
    {
        _face.color = c;
        _shadow.color = Color.Lerp(c, Color.black, 0.45f);
    }

    // a coin icon left of the label, e.g. for prices
    public Image AddCoinIcon(float x, float size)
    {
        var icon = Ui.Img(Body, "coin", Sprites.Coin, Color.white, new Vector2(x, 0), new Vector2(size, size));
        Label.rectTransform.offsetMin = new Vector2(60, 0);
        return icon;
    }
}

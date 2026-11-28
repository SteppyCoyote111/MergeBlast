using UnityEngine;
using UnityEngine.UI;

// Wave progress bar: a smoothed green fill with a white "ghost" that drains slowly when a merge pushes it back.
public class ProgressBarView
{
    readonly RectTransform _bar, _fill, _ghost;
    readonly Image _fillImage;
    float _shown, _ghostValue;

    public ProgressBarView(RectTransform parent)
    {
        _bar = Ui.Rect(parent, "bar", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -225), new Vector2(900, 44));
        Ui.Img(_bar, Sprites.Rounded, new Color(0, 0, 0, 0.4f), true);
        var inner = Ui.Inset(_bar, "inner", 6f);
        _ghost = Ui.Rect(inner, "ghost", Vector2.zero, new Vector2(0, 1), Vector2.zero, Vector2.zero, new Vector2(0, 0.5f));
        Ui.Img(_ghost, Sprites.RoundedSmall, new Color(1, 1, 1, 0.6f), true);
        _fill = Ui.Rect(inner, "fill", Vector2.zero, new Vector2(0, 1), Vector2.zero, Vector2.zero, new Vector2(0, 0.5f));
        _fillImage = Ui.Img(_fill, Sprites.RoundedSmall, Palette.Green, true);
    }

    public void Reset() { _shown = _ghostValue = 0f; }

    public void Tick(float progress, float dt)
    {
        _shown = Mathf.Lerp(_shown, progress, 1f - Mathf.Exp(-10f * dt));
        _ghostValue = _ghostValue < _shown ? _shown : Mathf.MoveTowards(_ghostValue, _shown, dt * 0.15f);
        _fill.anchorMax = new Vector2(Mathf.Max(0.04f, _shown), 1);
        _ghost.anchorMax = new Vector2(Mathf.Max(0.04f, _ghostValue), 1);
        _fillImage.color = Color.Lerp(_fillImage.color, Palette.Green, dt * 4f);
    }

    // merging pushes the wave back: flash the bar red
    public void FlashSetback()
    {
        _fillImage.color = Palette.Red;
        Tween.Punch(_bar, 0.06f, 0.25f);
    }
}

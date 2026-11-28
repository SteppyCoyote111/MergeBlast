using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Three glossy hearts top-left; losing one greys it out and flashes a red vignette.
public class HeartsView
{
    readonly List<Image> _hearts = new List<Image>();
    readonly Image _vignette;

    public HeartsView(RectTransform parent, Image vignette)
    {
        _vignette = vignette;
        for (int i = 0; i < Lives.Max; i++)
        {
            var h = Ui.Img(Ui.Rect(parent, "heart", new Vector2(0, 1), new Vector2(0, 1), new Vector2(84 + i * 98, -90), new Vector2(92, 92)), Sprites.Heart, Color.white);
            h.preserveAspect = true;
            _hearts.Add(h);
        }
    }

    public void Reset()
    {
        foreach (var h in _hearts) { h.color = Color.white; h.rectTransform.localScale = Vector3.one; }
    }

    public void Show(int alive)
    {
        for (int i = 0; i < _hearts.Count; i++)
        {
            var h = _hearts[i];
            bool on = i < alive;
            if (on && h.color != Color.white)
            {
                h.color = Color.white;
                Tween.Punch(h.rectTransform, 0.8f, 0.45f);
            }
            else if (!on && h.color != Palette.HeartLost)
            {
                h.color = Palette.HeartLost;
                Tween.Punch(h.rectTransform, 0.6f, 0.4f);
                _vignette.color = new Color(1, 0.15f, 0.25f, 0.35f);
            }
        }
    }

    public void FadeVignette(float dt)
    {
        var c = _vignette.color;
        if (c.a <= 0f) return;
        c.a = Mathf.MoveTowards(c.a, 0f, dt * 0.8f);
        _vignette.color = c;
    }
}

using UnityEngine;
using UnityEngine.UI;

// Round HUD badge for an owned skill: radial charge fill, half-transparent until ready, glow + pop when it fires.
public class SkillIndicator
{
    readonly SkillId _id;
    readonly RectTransform _root;
    readonly CanvasGroup _group;
    readonly Image _fill, _ring, _glow;
    readonly CoinFlyer _flyer;
    bool _wasReady;

    public SkillIndicator(RectTransform parent, SkillId id, Vector2 anchor, Vector2 pos, float size, CoinFlyer flyer)
    {
        _id = id;
        _flyer = flyer;
        var c = Palette.Skill(id);
        _root = Ui.Rect(parent, "skill" + id, anchor, anchor, pos, new Vector2(size, size));
        _group = _root.gameObject.AddComponent<CanvasGroup>();
        _glow = Ui.Img(_root, "glow", Sprites.Glow, Palette.WithAlpha(c, 0f), Vector2.zero, Vector2.one * size * 2.1f);
        Ui.Img(_root, "base", Sprites.Circle, new Color(0.08f, 0.05f, 0.22f, 0.75f), Vector2.zero, Vector2.one * size);
        _fill = Ui.Img(_root, "fill", Sprites.Circle, Palette.WithAlpha(c, 0.5f), Vector2.zero, Vector2.one * size);
        _fill.type = Image.Type.Filled;
        _fill.fillMethod = Image.FillMethod.Radial360;
        _fill.fillOrigin = (int)Image.Origin360.Top;
        _fill.fillClockwise = true;
        var icon = Ui.Img(_root, "icon", Sprites.SkillIcon(id), Color.white, Vector2.zero, Vector2.one * size * 0.8f);
        if (id == SkillId.Blades) icon.gameObject.AddComponent<Spin>().Speed = -90f; // the saw turns while it recharges
        _ring = Ui.Img(_root, "ring", Sprites.Ring, c, Vector2.zero, Vector2.one * size);
        _root.gameObject.SetActive(false);
    }

    public void Reset()
    {
        _wasReady = false;
        _group.alpha = 0.5f;
        _root.localScale = Vector3.one;
    }

    public void Tick(bool owned, float charge, bool ready, bool active)
    {
        if (_root.gameObject.activeSelf != owned) _root.gameObject.SetActive(owned);
        if (!owned) return;

        var c = Palette.Skill(_id);
        float t = Time.unscaledTime, dt = Time.unscaledDeltaTime, wave = Mathf.Sin(t * 8f);
        bool lit = ready || active;
        _fill.fillAmount = charge;
        _fill.color = Palette.WithAlpha(c, lit ? 0.9f : 0.45f);
        _group.alpha = Mathf.MoveTowards(_group.alpha, lit ? 1f : 0.5f, dt * 4f);
        _glow.color = Palette.WithAlpha(c, ready ? 0.45f + 0.25f * wave : active ? 0.35f : 0f);
        _ring.color = ready ? Color.Lerp(c, Color.white, 0.5f + 0.5f * wave) : c;
        if (ready) _root.localScale = Vector3.one * (1f + 0.07f * wave);
        else if (!active) _root.localScale = Vector3.Lerp(_root.localScale, Vector3.one, dt * 10f);

        if (ready && !_wasReady)
        {
            Tween.Punch(_root, 0.3f, 0.35f);
            _flyer.SparklesAt(_root, c);
            Sfx.I.Play(Sounds.Buy, 0.6f, 1.7f);
            Haptics.Buzz(20);
        }
        _wasReady = ready;
    }
}

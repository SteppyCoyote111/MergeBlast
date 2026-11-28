using TMPro;
using UnityEngine;

// Coin counter: a dark pill with a coin icon and an animated number.
public class CoinPill
{
    public readonly RectTransform Root, Icon;
    readonly TextMeshProUGUI _text;

    public CoinPill(Transform parent, Vector2 pos, Vector2 anchor)
    {
        Root = Ui.Rect(parent, "coins", anchor, anchor, pos, new Vector2(300, 96));
        Ui.Img(Root, Sprites.Rounded, new Color(0, 0, 0, 0.35f), true);
        Icon = Ui.Img(Root, "icon", Sprites.Coin, Color.white, new Vector2(-104, 0), new Vector2(92, 92)).rectTransform;
        _text = Ui.Txt(Root, "0", 56, Color.white, new Vector2(30, 0), new Vector2(210, 90));
    }

    public void SetVisible(bool on) => Root.gameObject.SetActive(on);
    public void Set(int value) => _text.text = value.ToString();

    public void CountTo(int from, int to, float dur = 0.35f)
        => Tween.Run(dur, k => { if (_text) _text.text = Mathf.RoundToInt(Mathf.Lerp(from, to, k)).ToString(); }, Ease.OutCubic);

    public void Punch(float amount = 0.15f, float dur = 0.2f) => Tween.Punch(Root, amount, dur);
    public void PunchIcon() => Tween.Punch(Icon, 0.35f, 0.2f);
}

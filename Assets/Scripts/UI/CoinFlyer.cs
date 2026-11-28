using System;
using UnityEngine;

// Top UI layer for flying rewards: coins arcing into counters and sparkle bursts.
public class CoinFlyer
{
    readonly RectTransform _layer;
    readonly Camera _cam;

    public CoinFlyer(RectTransform parent, Camera cam)
    {
        _layer = Ui.Stretch(parent, "Fly");
        _cam = cam;
    }

    public Vector2 LocalOf(Transform t) => _layer.InverseTransformPoint(t.position);

    public Vector2 FromWorld(Vector2 world)
    {
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_layer, _cam.WorldToScreenPoint(world), _cam, out local);
        return local;
    }

    // coin follows a random quadratic arc to the (possibly moving) target, then calls arrive
    public void Fly(Vector2 from, RectTransform target, float dur, Action arrive, float size = 64f)
    {
        var rt = Ui.Img(_layer, "flycoin", Sprites.Coin, Color.white, from, new Vector2(size, size)).rectTransform;
        Vector2 ctrl = from + new Vector2(UnityEngine.Random.Range(-250f, 250f), UnityEngine.Random.Range(-120f, 220f));
        Tween.Run(dur, k =>
        {
            if (!rt) return;
            Vector2 to = LocalOf(target);
            rt.anchoredPosition = Vector2.Lerp(Vector2.Lerp(from, ctrl, k), Vector2.Lerp(ctrl, to, k), k);
            rt.localScale = Vector3.one * (k < 0.15f ? Ease.OutBack(k / 0.15f) : Mathf.Lerp(1f, 0.7f, k));
        }, Ease.InCubic, () => { if (rt) UnityEngine.Object.Destroy(rt.gameObject); arrive?.Invoke(); });
    }

    public void Sparkles(Vector2 at, Color c)
    {
        for (int k = 0; k < 10; k++)
        {
            var rt = Ui.Img(_layer, "spark", Sprites.Star, c, at, new Vector2(60, 60)).rectTransform;
            Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(120f, 260f);
            Tween.Run(0.55f, q =>
            {
                if (!rt) return;
                rt.anchoredPosition = at + dir * Ease.OutCubic(q);
                rt.localScale = Vector3.one * (1 - q);
                rt.localRotation = Quaternion.Euler(0, 0, q * 360f);
            }, null, () => { if (rt) UnityEngine.Object.Destroy(rt.gameObject); });
        }
    }

public void SparklesAt(Transform t, Color c) => Sparkles(LocalOf(t), c);

    // the layer is created early (screens need it) but must draw above every screen
    public void BringToFront() => _layer.SetAsLastSibling();
}

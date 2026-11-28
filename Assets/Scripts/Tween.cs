using System;
using System.Collections;
using UnityEngine;

// Tiny coroutine-based tweening (unscaled time unless stated).
public class Tween : MonoBehaviour
{
    static Tween _i;
    static Tween I
    {
        get
        {
            if (_i == null)
            {
                var go = new GameObject("Tween");
                DontDestroyOnLoad(go);
                _i = go.AddComponent<Tween>();
            }
            return _i;
        }
    }

    public static float OutBack(float t) { const float c1 = 1.70158f, c3 = c1 + 1f; t -= 1f; return 1f + c3 * t * t * t + c1 * t * t; }
    public static float OutCubic(float t) { t = 1f - t; return 1f - t * t * t; }
    public static float InCubic(float t) => t * t * t;
    public static float InOut(float t) => t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
    public static float OutElastic(float t)
    {
        if (t <= 0f) return 0f; if (t >= 1f) return 1f;
        return Mathf.Pow(2f, -10f * t) * Mathf.Sin((t * 10f - 0.75f) * (2f * Mathf.PI / 3f)) + 1f;
    }

    public static Coroutine Run(float dur, Action<float> step, Func<float, float> ease = null, Action done = null, float delay = 0f, bool scaled = false)
        => I.StartCoroutine(I.Co(dur, step, ease, done, delay, scaled));

    public static Coroutine Delay(float t, Action a, bool scaled = false) => I.StartCoroutine(I.CoDelay(t, a, scaled));

    public static void Stop(Coroutine c) { if (c != null && _i != null) _i.StopCoroutine(c); }

    IEnumerator Co(float dur, Action<float> step, Func<float, float> ease, Action done, float delay, bool scaled)
    {
        if (delay > 0f) { if (scaled) yield return new WaitForSeconds(delay); else yield return new WaitForSecondsRealtime(delay); }
        float t = 0f;
        while (t < dur)
        {
            float k = t / dur;
            try { step(ease != null ? ease(k) : k); } catch (MissingReferenceException) { yield break; }
            yield return null;
            t += scaled ? Time.deltaTime : Time.unscaledDeltaTime;
        }
        try { step(ease != null ? ease(1f) : 1f); done?.Invoke(); } catch (MissingReferenceException) { }
    }

    IEnumerator CoDelay(float t, Action a, bool scaled)
    {
        if (scaled) yield return new WaitForSeconds(t); else yield return new WaitForSecondsRealtime(t);
        try { a(); } catch (MissingReferenceException) { }
    }

    // Helpers
    public static Coroutine Punch(Transform tr, float amount = 0.2f, float dur = 0.3f)
    {
        if (!tr) return null;
        Vector3 b = Vector3.one;
        return Run(dur, k => { if (tr) tr.localScale = b * (1f + amount * Mathf.Sin(k * Mathf.PI) * (1f - k * 0.5f)); });
    }

    public static Coroutine PopIn(Transform tr, float dur = 0.4f, float delay = 0f)
    {
        if (!tr) return null;
        tr.localScale = Vector3.zero;
        return Run(dur, k => { if (tr) tr.localScale = Vector3.one * k; }, OutBack, null, delay);
    }

    public static Coroutine Fade(CanvasGroup g, float to, float dur = 0.25f, Action done = null)
    {
        float from = g.alpha;
        return Run(dur, k => { if (g) g.alpha = Mathf.Lerp(from, to, k); }, OutCubic, done);
    }
}

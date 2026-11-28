using System;
using System.Collections;
using UnityEngine;

// Tiny coroutine-based tweening (unscaled time unless stated).
public class Tween : MonoBehaviour
{
    static Tween _runner;
    static Tween Runner
    {
        get
        {
            if (_runner == null)
            {
                var go = new GameObject("Tween");
                DontDestroyOnLoad(go);
                _runner = go.AddComponent<Tween>();
            }
            return _runner;
        }
    }

    public static Coroutine Run(float dur, Action<float> step, Func<float, float> ease = null, Action done = null, float delay = 0f, bool scaled = false)
        => Runner.StartCoroutine(Runner.Animate(dur, step, ease, done, delay, scaled));

    public static Coroutine Delay(float t, Action action) => Runner.StartCoroutine(Runner.Wait(t, action));

    public static Coroutine Punch(Transform tr, float amount = 0.2f, float dur = 0.3f)
    {
        if (!tr) return null;
        return Run(dur, k => { if (tr) tr.localScale = Vector3.one * (1f + amount * Mathf.Sin(k * Mathf.PI) * (1f - k * 0.5f)); });
    }

    public static Coroutine PopIn(Transform tr, float dur = 0.4f, float delay = 0f)
    {
        if (!tr) return null;
        tr.localScale = Vector3.zero;
        return Run(dur, k => { if (tr) tr.localScale = Vector3.one * k; }, Ease.OutBack, null, delay);
    }

    public static Coroutine Fade(CanvasGroup g, float to, float dur = 0.25f, Action done = null)
    {
        float from = g.alpha;
        return Run(dur, k => { if (g) g.alpha = Mathf.Lerp(from, to, k); }, Ease.OutCubic, done);
    }

    IEnumerator Animate(float dur, Action<float> step, Func<float, float> ease, Action done, float delay, bool scaled)
    {
        if (delay > 0f)
        {
            if (scaled) yield return new WaitForSeconds(delay);
            else yield return new WaitForSecondsRealtime(delay);
        }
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

    IEnumerator Wait(float t, Action action)
    {
        yield return new WaitForSecondsRealtime(t);
        try { action(); } catch (MissingReferenceException) { }
    }
}

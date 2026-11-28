using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Lightweight pooled sprite particles, shockwave rings, floating text, screen shake, hit-stop.
public class Fx : MonoBehaviour
{
    public static Fx I;

    class P { public SpriteRenderer sr; public Vector2 v; public float life, max, size, grav, spin; public Color c; public bool shrink; }
    class FT { public TextMeshPro t; public float life, max; public Vector3 start; public float scale; }

    readonly List<P> _live = new List<P>();
    readonly Stack<P> _pool = new Stack<P>();
    readonly List<FT> _texts = new List<FT>();
    readonly Stack<TextMeshPro> _textPool = new Stack<TextMeshPro>();

    Camera _cam;
    Vector3 _camBase;
    float _shake, _shakeMax;
    float _hitStop;
    public static Material TextMat;

    void Awake()
    {
        I = this;
        _cam = Camera.main;
        _camBase = _cam.transform.position;
        TextMat = Resources.Load<Material>("TextOutlined");
    }

    P Get()
    {
        P p;
        if (_pool.Count > 0) { p = _pool.Pop(); p.sr.gameObject.SetActive(true); }
        else { p = new P(); p.sr = Art.SR("p", Art.Circle, Color.white, 50, transform); }
        _live.Add(p);
        return p;
    }

    public void Burst(Vector2 pos, Color c, int n, float speed, float size, float life = 0.6f, Sprite s = null, float grav = 10f)
    {
        for (int i = 0; i < n; i++)
        {
            var p = Get();
            p.sr.sprite = s ?? Art.Circle;
            float a = Random.value * Mathf.PI * 2f;
            float sp = speed * Random.Range(0.35f, 1f);
            p.v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * sp;
            p.sr.transform.position = pos + p.v.normalized * Random.Range(0f, 0.2f);
            p.max = p.life = life * Random.Range(0.6f, 1.2f);
            p.size = size * Random.Range(0.6f, 1.3f);
            p.grav = grav;
            p.spin = Random.Range(-360f, 360f);
            p.c = c;
            p.shrink = true;
            p.sr.sortingOrder = 50;
        }
    }

    public void Ring(Vector2 pos, Color c, float radius, float dur = 0.35f)
    {
        var p = Get();
        p.sr.sprite = Art.Ring;
        p.sr.transform.position = pos;
        p.v = Vector2.zero; p.grav = 0; p.spin = 0;
        p.max = p.life = dur;
        p.size = -radius * 2f; // negative => grows
        p.c = c;
        p.sr.sortingOrder = 49;
    }

    public void Flash(Vector2 pos, Color c, float size, float dur = 0.2f)
    {
        var p = Get();
        p.sr.sprite = Art.Glow;
        p.sr.transform.position = pos;
        p.v = Vector2.zero; p.grav = 0; p.spin = 0;
        p.max = p.life = dur;
        p.size = size;
        p.c = c;
        p.shrink = false;
        p.sr.sortingOrder = 48;
    }

    public void Text(Vector2 pos, string s, Color c, float scale = 1f, float life = 0.9f)
    {
        TextMeshPro t;
        if (_textPool.Count > 0) { t = _textPool.Pop(); t.gameObject.SetActive(true); }
        else
        {
            var go = new GameObject("ft");
            go.transform.SetParent(transform, false);
            t = go.AddComponent<TextMeshPro>();
            t.alignment = TextAlignmentOptions.Center;
            t.fontStyle = FontStyles.Bold;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            if (TextMat) t.fontSharedMaterial = TextMat;
            t.GetComponent<MeshRenderer>().sortingOrder = 80;
        }
        t.text = s;
        t.color = c;
        t.fontSize = 6f;
        t.transform.position = pos;
        _texts.Add(new FT { t = t, life = life, max = life, start = pos, scale = scale });
    }

    public void Shake(float amount) { _shake = Mathf.Max(_shake, amount); _shakeMax = Mathf.Max(_shakeMax, amount); }

    public void HitStop(float t) { _hitStop = Mathf.Max(_hitStop, t); }

    public void Clear()
    {
        for (int i = _live.Count - 1; i >= 0; i--) { _live[i].sr.gameObject.SetActive(false); _pool.Push(_live[i]); }
        _live.Clear();
        foreach (var f in _texts) { f.t.gameObject.SetActive(false); _textPool.Push(f.t); }
        _texts.Clear();
    }

    void Update()
    {
        if (Game.Paused) { Time.timeScale = 0f; return; }
        // hit-stop
        if (_hitStop > 0f)
        {
            _hitStop -= Time.unscaledDeltaTime;
            Time.timeScale = _hitStop > 0f ? 0.05f : Game.TimeScaleTarget;
        }

        float dt = Time.deltaTime;
        for (int i = _live.Count - 1; i >= 0; i--)
        {
            var p = _live[i];
            p.life -= dt;
            if (p.life <= 0f)
            {
                p.sr.gameObject.SetActive(false);
                _live.RemoveAt(i);
                _pool.Push(p);
                continue;
            }
            float k = 1f - p.life / p.max;
            p.v.y -= p.grav * dt;
            p.v *= 1f - 2f * dt;
            var tr = p.sr.transform;
            tr.position += (Vector3)(p.v * dt);
            tr.Rotate(0, 0, p.spin * dt);
            float s;
            Color c = p.c;
            if (p.size < 0f) { s = -p.size * Tween.OutCubic(k); c.a *= 1f - k; }
            else if (!p.shrink) { s = p.size * (0.6f + 0.4f * k); c.a *= 1f - k; }
            else { s = p.size * (1f - k * k); }
            tr.localScale = Vector3.one * s;
            p.sr.color = c;
        }

        for (int i = _texts.Count - 1; i >= 0; i--)
        {
            var f = _texts[i];
            f.life -= Time.unscaledDeltaTime;
            if (f.life <= 0f)
            {
                f.t.gameObject.SetActive(false);
                _texts.RemoveAt(i);
                _textPool.Push(f.t);
                continue;
            }
            float k = 1f - f.life / f.max;
            f.t.transform.position = f.start + Vector3.up * (Tween.OutCubic(Mathf.Min(1f, k * 1.5f)) * 1.2f);
            float pop = k < 0.2f ? Tween.OutBack(k / 0.2f) : 1f;
            f.t.transform.localScale = Vector3.one * f.scale * pop;
            var c = f.t.color; c.a = k > 0.7f ? 1f - (k - 0.7f) / 0.3f : 1f; f.t.color = c;
        }

        // screen shake
        if (_shake > 0.001f)
        {
            _shake = Mathf.MoveTowards(_shake, 0f, Time.unscaledDeltaTime * Mathf.Max(1.5f, _shakeMax * 3f));
            _cam.transform.position = _camBase + (Vector3)(Random.insideUnitCircle * _shake);
        }
        else
        {
            _shakeMax = 0f;
            _cam.transform.position = _camBase;
        }
    }
}

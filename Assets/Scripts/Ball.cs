using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class Ball
{
    public int Value;          // 2,4,8...
    public float Hp, MaxHp;
    public float R;
    public Vector2 Pos, Vel;
    public float MergeCd;      // can't merge while > 0
    public bool IsSlow;        // ice ball: when broken, slows every ball on screen
    public float Slow;         // > 0 while this ball is slowed down
    public bool Super;         // born from a merge: breaking it gives the cannon a turbo burst
    public bool Alive = true;
    public bool Decor;         // attract-mode ball on start screen

    public static readonly Color SlowColor = new Color32(0xA8, 0xE6, 0xFF, 0xFF);
    static readonly Color SlowBase = new Color32(0x24, 0x50, 0x7A, 0xFF);

    public GameObject Go;
    Transform _body;
    SpriteRenderer _base, _core, _shine, _ring, _glow;
    SpriteRenderer[] _sparks;
    TextMeshPro _label;
    float _flash, _squash, _punch, _t;
    static int _order;

    public static float RadiusFor(int v) => 0.42f + 0.16f * Art.Log2(v);
    public static float HpFor(int v, float hpScale) => Mathf.Max(1f, Mathf.Round(v * 0.35f * hpScale));

    public Ball(int value, Transform parent, bool ice = false)
    {
        IsSlow = ice;
        Go = new GameObject(ice ? "Ice" : "Ball");
        Go.transform.SetParent(parent, false);
        var sg = Go.AddComponent<SortingGroup>();
        sg.sortingOrder = 10 + (_order++ % 500);

        _body = new GameObject("body").transform;
        _body.SetParent(Go.transform, false);
        _glow = Art.SR("glow", Art.Glow, new Color(1, 1, 1, 0), 0, _body);
        _glow.transform.localScale = Vector3.one * 1.9f;
        _base = Art.SR("base", Art.Ball, Color.white, 1, _body);
        _core = Art.SR("core", Art.Circle, Color.white, 2, _body);
        _ring = Art.SR("ring", Art.Ring, Art.Gold, 4, _body);
        _ring.transform.localScale = Vector3.one * 1.08f;
        _shine = Art.SR("shine", Art.Shine, new Color(1, 1, 1, 0.55f), 5, _body);
        _shine.transform.localPosition = new Vector3(-0.2f, 0.24f, 0);
        _shine.transform.localScale = new Vector3(0.32f, 0.22f, 1);
        _shine.transform.localRotation = Quaternion.Euler(0, 0, 35);

        if (ice)
        {
            _sparks = new SpriteRenderer[3];
            for (int i = 0; i < 3; i++) _sparks[i] = Art.SR("spark", Art.Star, Color.white, 6, _body);
        }

        var lg = new GameObject("label");
        lg.transform.SetParent(Go.transform, false);
        _label = lg.AddComponent<TextMeshPro>();
        _label.alignment = TextAlignmentOptions.Center;
        _label.fontStyle = FontStyles.Bold;
        _label.textWrappingMode = TextWrappingModes.NoWrap;
        _label.color = Color.white;
        if (Fx.TextMat) _label.fontSharedMaterial = Fx.TextMat;
        _label.GetComponent<MeshRenderer>().sortingOrder = 8;

        SetValue(value, 1f);
    }

    public void SetValue(int v, float hpScale)
    {
        Value = v;
        R = RadiusFor(v);
        MaxHp = Hp = HpFor(v, hpScale);
        _label.text = v.ToString();
        _label.fontSize = v >= 1000 ? 4.2f : v >= 100 ? 5.2f : 6.4f;
        Go.transform.localScale = Vector3.one * (R * 2f);
        _label.transform.localScale = Vector3.one * 0.5f;
        _label.rectTransform.sizeDelta = new Vector2(4, 2);
        RefreshLook();
    }

    Color CoreColor => IsSlow ? SlowColor : Art.ForValue(Value);
    Color BaseColor => IsSlow ? SlowBase : Color.Lerp(Art.ForValue(Value), Art.Navy, 0.45f);

    public void RefreshLook()
    {
        _ring.enabled = Super || IsSlow;
        _ring.color = IsSlow ? SlowColor : Art.Gold;
    }

    public void OnHit() { _flash = 0.07f; _punch = 1f; }
    public void OnBounce() { _squash = 1f; }

    public void Tick(float dt)
    {
        _t += dt;
        if (_flash > 0) _flash -= dt;
        _squash = Mathf.MoveTowards(_squash, 0, dt * 5f);
        _punch = Mathf.MoveTowards(_punch, 0, dt * 9f);

        Go.transform.position = new Vector3(Pos.x, Pos.y, 0);
        float sq = Mathf.Sin(_squash * Mathf.PI) * 0.18f * _squash;
        float pu = _punch * 0.08f;
        _body.localScale = new Vector3(1f + sq + pu, 1f - sq + pu, 1f);
        _body.localPosition = new Vector3(0, -sq * 0.5f, 0);

        float frac = Mathf.Clamp01(Hp / MaxHp);
        _core.transform.localScale = Vector3.one * Mathf.Lerp(0.35f, 0.86f, Mathf.Sqrt(frac));
        _core.color = _flash > 0 ? Color.white : CoreColor;
        _base.color = _flash > 0 ? Color.white : BaseColor;
        if (Slow > 0 && !IsSlow && _flash <= 0) // frosted while slowed
        {
            _base.color = Color.Lerp(_base.color, SlowColor, 0.7f);
            _core.color = Color.Lerp(_core.color, SlowColor, 0.4f);
        }

        if (IsSlow)
        {
            // calm icy pulse + slowly orbiting snowflakes
            float fl = 0.5f + 0.5f * Mathf.Sin(_t * 3f);
            _glow.color = new Color(0.65f, 0.9f, 1f, 0.35f + 0.2f * fl);
            for (int i = 0; i < _sparks.Length; i++)
            {
                float a = (_t * 90f + i * 120f) * Mathf.Deg2Rad;
                var st = _sparks[i].transform;
                st.localPosition = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0) * 0.52f;
                st.localScale = Vector3.one * (0.2f + 0.1f * fl);
                st.localRotation = Quaternion.Euler(0, 0, _t * 120f);
            }
        }
        else if (Slow > 0) _glow.color = new Color(0.65f, 0.9f, 1f, 0.45f + 0.1f * Mathf.Sin(_t * 4f));
        else if (Super) _glow.color = new Color(1f, 0.8f, 0.25f, 0.28f + 0.1f * Mathf.Sin(_t * 5f));
        else _glow.color = new Color(1, 1, 1, 0);
        if (_ring.enabled) _ring.transform.localRotation = Quaternion.Euler(0, 0, _t * (IsSlow ? -120f : 60f));
    }

    public void Destroy()
    {
        Alive = false;
        if (Go) Object.Destroy(Go);
    }
}

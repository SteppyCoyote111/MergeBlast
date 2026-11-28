using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

// Renders a ball: shaded base, HP core, number label, gold/ice ring, glow, hit flash and squash.
public class BallView
{
    static int _order;

    readonly GameObject _go;
    readonly Transform _body;
    readonly SpriteRenderer _base, _core, _ring, _glow;
    readonly SpriteRenderer[] _snowflakes;
    readonly TextMeshPro _label;
    float _flash, _squash, _punch, _t;

    public BallView(Transform parent, bool ice)
    {
        _go = new GameObject(ice ? "Ice" : "Ball");
        _go.transform.SetParent(parent, false);
        _go.AddComponent<SortingGroup>().sortingOrder = 10 + (_order++ % 500);

        _body = new GameObject("body").transform;
        _body.SetParent(_go.transform, false);
        _glow = WorldSprite.Create("glow", Sprites.Glow, Color.clear, 0, _body);
        _glow.transform.localScale = Vector3.one * 1.9f;
        _base = WorldSprite.Create("base", Sprites.Ball, Color.white, 1, _body);
        _core = WorldSprite.Create("core", Sprites.Circle, Color.white, 2, _body);
        _ring = WorldSprite.Create("ring", Sprites.Ring, Palette.Gold, 4, _body);
        _ring.transform.localScale = Vector3.one * 1.08f;
        var shine = WorldSprite.Create("shine", Sprites.Shine, new Color(1, 1, 1, 0.55f), 5, _body);
        shine.transform.localPosition = new Vector3(-0.2f, 0.24f, 0);
        shine.transform.localScale = new Vector3(0.32f, 0.22f, 1);
        shine.transform.localRotation = Quaternion.Euler(0, 0, 35);

        _snowflakes = new SpriteRenderer[ice ? 3 : 0];
        for (int i = 0; i < _snowflakes.Length; i++) _snowflakes[i] = WorldSprite.Create("spark", Sprites.Star, Color.white, 6, _body);

        var lg = new GameObject("label");
        lg.transform.SetParent(_go.transform, false);
        lg.transform.localScale = Vector3.one * 0.5f;
        _label = lg.AddComponent<TextMeshPro>();
        _label.alignment = TextAlignmentOptions.Center;
        _label.fontStyle = FontStyles.Bold;
        _label.textWrappingMode = TextWrappingModes.NoWrap;
        _label.color = Color.white;
        _label.rectTransform.sizeDelta = new Vector2(4, 2);
        if (Fonts.Outlined) _label.fontSharedMaterial = Fonts.Outlined;
        _label.GetComponent<MeshRenderer>().sortingOrder = 8;
    }

    public void SetValue(int v, float radius)
    {
        _label.text = v.ToString();
        _label.fontSize = v >= 1000 ? 4.2f : v >= 100 ? 5.2f : 6.4f;
        _go.transform.localScale = Vector3.one * (radius * 2f);
    }

    public void SetRing(bool super, bool ice)
    {
        _ring.enabled = super || ice;
        _ring.color = ice ? Palette.Ice : Palette.Gold;
    }

    public void Flash() { _flash = 0.07f; _punch = 1f; }
    public void Squash() { _squash = 1f; }
    public void Destroy() { if (_go) Object.Destroy(_go); }

    public void Sync(Ball b, float dt)
    {
        _t += dt;
        if (_flash > 0) _flash -= dt;
        _squash = Mathf.MoveTowards(_squash, 0, dt * 5f);
        _punch = Mathf.MoveTowards(_punch, 0, dt * 9f);

        _go.transform.position = b.Pos;
        float sq = Mathf.Sin(_squash * Mathf.PI) * 0.18f * _squash, pu = _punch * 0.08f;
        _body.localScale = new Vector3(1f + sq + pu, 1f - sq + pu, 1f);
        _body.localPosition = new Vector3(0, -sq * 0.5f, 0);

        float hp = Mathf.Clamp01(b.Hp / b.MaxHp);
        _core.transform.localScale = Vector3.one * Mathf.Lerp(0.35f, 0.86f, Mathf.Sqrt(hp));
        Color core = b.IsIce ? Palette.Ice : Palette.ForValue(b.Value);
        Color body = b.IsIce ? Palette.IceBase : Color.Lerp(core, Palette.Navy, 0.45f);
        bool flash = _flash > 0;
        _core.color = flash ? Color.white : core;
        _base.color = flash ? Color.white : body;
        if (b.Slowed && !b.IsIce && !flash) // frosted while slowed
        {
            _base.color = Color.Lerp(_base.color, Palette.Ice, 0.7f);
            _core.color = Color.Lerp(_core.color, Palette.Ice, 0.4f);
        }

        _glow.color = GlowColor(b);
        if (b.IsIce) OrbitSnowflakes();
        if (_ring.enabled) _ring.transform.localRotation = Quaternion.Euler(0, 0, _t * (b.IsIce ? -120f : 60f));
    }

    Color GlowColor(Ball b)
    {
        if (b.IsIce) return new Color(0.65f, 0.9f, 1f, 0.35f + 0.2f * (0.5f + 0.5f * Mathf.Sin(_t * 3f)));
        if (b.Slowed) return new Color(0.65f, 0.9f, 1f, 0.45f + 0.1f * Mathf.Sin(_t * 4f));
        if (b.Super) return new Color(1f, 0.8f, 0.25f, 0.28f + 0.1f * Mathf.Sin(_t * 5f));
        return Color.clear;
    }

    void OrbitSnowflakes()
    {
        float pulse = 0.5f + 0.5f * Mathf.Sin(_t * 3f);
        for (int i = 0; i < _snowflakes.Length; i++)
        {
            float a = (_t * 90f + i * 120f) * Mathf.Deg2Rad;
            var st = _snowflakes[i].transform;
            st.localPosition = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0) * 0.52f;
            st.localScale = Vector3.one * (0.2f + 0.1f * pulse);
            st.localRotation = Quaternion.Euler(0, 0, _t * 120f);
        }
    }
}

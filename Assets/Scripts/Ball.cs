using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class Ball
{
    public int Value;          // 2,4,8... (or 0 for bomb)
    public int Mult = 1;       // coin multiplier gained through merges
    public float Hp, MaxHp;
    public float R;
    public Vector2 Pos, Vel;
    public float MergeCd;      // can't merge while > 0
    public float Hot;          // freshly merged: ignites bombs
    public bool IsBomb;
    public bool Alive = true;
    public bool Decor;
    public bool Entering;     // sliding in from off-screen: walls ignored         // attract-mode ball on start screen

    public GameObject Go;
    Transform _body;
    SpriteRenderer _base, _core, _shine, _ring, _glow, _fuse, _spark;
    TextMeshPro _label, _multLabel;
    float _flash, _squash, _punch, _t;
    static int _order;

    public static float RadiusFor(int v) => 0.42f + 0.16f * Art.Log2(v);

    public Ball(int value, bool bomb, Transform parent)
    {
        IsBomb = bomb;
        Go = new GameObject(bomb ? "Bomb" : "Ball");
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

        if (bomb)
        {
            _fuse = Art.SR("fuse", Art.Capsule, Art.Hex("8A6A4A"), 0, _body);
            _fuse.transform.localPosition = new Vector3(0.18f, 0.5f, 0);
            _fuse.transform.localScale = new Vector3(0.35f, 0.3f, 1);
            _fuse.transform.localRotation = Quaternion.Euler(0, 0, -30);
            _spark = Art.SR("spark", Art.Star, Art.Hex("FFB627"), 6, _body);
            _spark.transform.localPosition = new Vector3(0.28f, 0.66f, 0);
            _core.enabled = false;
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

        var mg = new GameObject("mult");
        mg.transform.SetParent(Go.transform, false);
        _multLabel = mg.AddComponent<TextMeshPro>();
        _multLabel.alignment = TextAlignmentOptions.Center;
        _multLabel.fontStyle = FontStyles.Bold;
        _multLabel.textWrappingMode = TextWrappingModes.NoWrap;
        _multLabel.color = Art.Gold;
        if (Fx.TextMat) _multLabel.fontSharedMaterial = Fx.TextMat;
        _multLabel.GetComponent<MeshRenderer>().sortingOrder = 9;

        SetValue(bomb ? 0 : value, 1f);
    }

    public void SetValue(int v, float hpScale)
    {
        Value = v;
        if (IsBomb)
        {
            R = 0.75f;
            _base.color = Art.Hex("34324A");
            _label.text = "";
            MaxHp = Hp = 1;
        }
        else
        {
            R = RadiusFor(v);
            MaxHp = Hp = HpFor(v, hpScale);
            var c = Art.ForValue(v);
            _base.color = Color.Lerp(c, Art.Navy, 0.45f);
            _core.color = c;
            _label.text = v.ToString();
            _label.fontSize = v >= 1000 ? 4.2f : v >= 100 ? 5.2f : 6.4f;
        }
        Go.transform.localScale = Vector3.one * (R * 2f);
        _label.transform.localScale = Vector3.one / 1f * 0.5f;
        _label.rectTransform.sizeDelta = new Vector2(4, 2);
        _multLabel.fontSize = 6f;
        _multLabel.transform.localPosition = new Vector3(0, -0.24f, 0);
        _multLabel.transform.localScale = Vector3.one * 0.32f;
        _multLabel.rectTransform.sizeDelta = new Vector2(4, 2);
        RefreshMult();
    }

    public static float HpFor(int v, float hpScale) => Mathf.Max(1f, Mathf.Round(v * 0.35f * hpScale));

    public void RefreshMult()
    {
        bool m = Mult > 1 && !IsBomb;
        _ring.enabled = m;
        _multLabel.text = m ? "x" + Mult : "";
        _label.transform.localPosition = new Vector3(0, m ? 0.08f : 0f, 0);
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

        if (IsBomb)
        {
            float flick = 0.7f + 0.3f * Mathf.Sin(_t * 40f) * Mathf.Sin(_t * 13f);
            _spark.transform.localScale = Vector3.one * (0.35f + 0.15f * flick);
            _spark.transform.localRotation = Quaternion.Euler(0, 0, _t * 400f);
            float pulse = 0.5f + 0.5f * Mathf.Sin(_t * 6f);
            _glow.color = new Color(1f, 0.35f, 0.2f, 0.25f + 0.2f * pulse);
            _base.color = _flash > 0 ? Color.white : Art.Hex("34324A");
            return;
        }

        float frac = Mathf.Clamp01(Hp / MaxHp);
        _core.transform.localScale = Vector3.one * Mathf.Lerp(0.35f, 0.86f, Mathf.Sqrt(frac));
        var c = Art.ForValue(Value);
        _core.color = _flash > 0 ? Color.white : c;
        _base.color = _flash > 0 ? Color.white : Color.Lerp(c, Art.Navy, 0.45f);

        // hot (freshly merged) or multiplied balls glow
        if (Hot > 0)
        {
            float p = 0.5f + 0.5f * Mathf.Sin(_t * 30f);
            _glow.color = new Color(1f, 0.85f, 0.3f, 0.35f + 0.35f * p * Mathf.Clamp01(Hot));
        }
        else if (Mult > 1)
        {
            _glow.color = new Color(1f, 0.8f, 0.25f, 0.18f + 0.06f * Mathf.Sin(_t * 4f));
        }
        else _glow.color = new Color(1, 1, 1, 0);
        if (_ring.enabled) _ring.transform.localRotation = Quaternion.Euler(0, 0, _t * 60f);
    }

    public void Destroy()
    {
        Alive = false;
        if (Go) Object.Destroy(Go);
    }
}

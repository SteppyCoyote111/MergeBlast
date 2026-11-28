using UnityEngine;

// One falling drop (heart or shield): bounces on the ground, pulses with an expanding ring, blinks before vanishing.
public class Pickup
{
    public enum Kind { Heart, Shield }

    const float Life = 7f, Scale = 1.4f;

    public readonly Kind Type;
    public Vector2 Pos;
    Vector2 _vel;
    float _life = Life;
    readonly Transform _t;
    readonly SpriteRenderer _ring;

    public Pickup(Kind kind, Vector2 pos, Transform parent)
    {
        Type = kind;
        Pos = pos;
        _vel = new Vector2(Random.Range(-1.5f, 1.5f), 6f);
        var c = Tint;
        var sr = WorldSprite.WithGlow(kind == Kind.Heart ? "heartDrop" : "shieldDrop", kind == Kind.Heart ? Sprites.Heart : Sprites.ShieldDrop,
            Color.white, Palette.WithAlpha(c, 0.75f), 2.6f, 47, parent);
        _ring = WorldSprite.Create("ring", Sprites.Ring, c, 46, sr.transform);
        _t = sr.transform;
        _t.position = pos;
    }

    public static readonly Color HeartTint = new Color(1f, 0.3f, 0.45f);
    public Color Tint => Type == Kind.Heart ? HeartTint : Palette.Shield;
    public bool Expired => _life <= 0f;

    public void Step(float dt, Field field)
    {
        _vel.y -= BallPhysics.Gravity * 0.45f * dt;
        Pos += _vel * dt;
        float floor = field.Ground + 0.7f;
        if (Pos.y < floor)
        {
            Pos.y = floor;
            _vel.y = _vel.y < -1.5f ? -_vel.y * 0.45f : 0f;
            _vel.x *= 0.6f;
        }
        float wall = field.HalfWidth - 0.75f;
        if (Mathf.Abs(Pos.x) > wall) { Pos.x = Mathf.Sign(Pos.x) * wall; _vel.x = -_vel.x; }
        _life -= dt;
        Animate();
    }

    void Animate()
    {
        bool visible = _life > 1.5f || Mathf.Repeat(_life, 0.2f) > 0.1f;
        float pulse = 1f + 0.12f * Mathf.Sin(Time.time * 9f);
        _t.position = Pos;
        _t.localScale = Vector3.one * (visible ? Scale * pulse : 0f);
        float rp = Mathf.Repeat(Time.time * 1.4f, 1f);
        _ring.transform.localScale = Vector3.one * Mathf.Lerp(1.05f, 2.1f, rp);
        _ring.color = Palette.WithAlpha(_ring.color, 0.9f * (1f - rp));
    }

    public void Destroy() { if (_t) Object.Destroy(_t.gameObject); }
}

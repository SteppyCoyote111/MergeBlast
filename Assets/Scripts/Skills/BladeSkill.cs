using System.Collections.Generic;
using UnityEngine;

// BLADES skill: every few seconds three spinning saws fly out and split up to 3 balls each.
public class BladeSkill
{
    public const float Interval = 7f;
    const float FirstDelay = 3f, Speed = 12f, Radius = 0.42f, SpreadDeg = 22f;
    const int Pierce = 3;

    class Blade { public Transform T; public Vector2 Pos, Vel; public int Left; public readonly HashSet<Ball> Hit = new HashSet<Ball>(); }

    readonly BallRegistry _balls;
    readonly BallBreaker _breaker;
    readonly Cannon _cannon;
    readonly Field _field;
    readonly Transform _parent;
    readonly List<Blade> _blades = new List<Blade>();
    float _timer = FirstDelay;

    public BladeSkill(BallRegistry balls, BallBreaker breaker, Cannon cannon, Field field, Transform parent)
    {
        _balls = balls;
        _breaker = breaker;
        _cannon = cannon;
        _field = field;
        _parent = parent;
    }

    public bool Owned => SkillCatalog.Owns(SkillId.Blades);
    public float Charge => 1f - Mathf.Clamp01(_timer / Interval);

    public void Stop()
    {
        _timer = FirstDelay;
        foreach (var b in _blades) if (b.T) Object.Destroy(b.T.gameObject);
        _blades.Clear();
    }

    public void Step(float dt)
    {
        if (Owned && (_timer -= dt) <= 0f) { _timer = Interval; Launch(); }
        for (int i = _blades.Count - 1; i >= 0; i--)
            if (!Move(_blades[i], dt)) { Object.Destroy(_blades[i].T.gameObject); _blades.RemoveAt(i); }
    }

    void Launch()
    {
        var m = _cannon.Muzzle;
        for (int k = -1; k <= 1; k++)
        {
            float a = k * SpreadDeg * Mathf.Deg2Rad;
            var sr = WorldSprite.WithGlow("blade", Sprites.Blade, Color.white, new Color(0.25f, 0.6f, 1f, 0.45f), 1.6f, 58, _parent);
            sr.transform.localScale = Vector3.one * 1.15f;
            sr.transform.position = m;
            _blades.Add(new Blade { T = sr.transform, Pos = m, Vel = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * Speed, Left = Pierce });
        }
        Fx.Flash(m, Palette.Blade, 2.5f, 0.2f);
        Fx.Burst(m, Palette.Blade, 10, 6f, 0.16f, 0.35f, null, 0f);
        Sfx.I.Play(Sounds.Whoosh, 0.9f, 1.5f);
        _cannon.Kick(1f);
    }

    // returns false when the blade is used up or has left the screen
    bool Move(Blade bl, float dt)
    {
        bl.Pos += bl.Vel * dt;
        float wall = _field.HalfWidth - Radius;
        if (Mathf.Abs(bl.Pos.x) > wall) { bl.Pos.x = Mathf.Sign(bl.Pos.x) * wall; bl.Vel.x = -bl.Vel.x; }
        bl.T.position = bl.Pos;
        bl.T.Rotate(0, 0, -1300f * dt);
        Fx.Burst(bl.Pos, Palette.Blade, 1, 0.6f, 0.16f, 0.22f, null, 0f); // trail

        if (bl.Pos.y > _field.Top + 1.5f) return false;
        for (int j = 0; j < _balls.Count; j++)
        {
            var b = _balls[j];
            if (!b.InPlay || bl.Hit.Contains(b) || b.Pos.y - b.R > _field.Top) continue;
            float rr = b.R + Radius;
            if ((b.Pos - bl.Pos).sqrMagnitude > rr * rr) continue;
            Cut(bl, b);
            for (int q = j + 1; q < _balls.Count; q++) bl.Hit.Add(_balls[q]); // fresh halves are not cut by the same saw
            if (--bl.Left <= 0) { Fx.Burst(bl.Pos, Palette.Blade, 8, 5f, 0.14f, 0.3f, null, 6f); return false; }
        }
        return true;
    }

    void Cut(Blade bl, Ball b)
    {
        bl.Hit.Add(b);
        Fx.Flash(b.Pos, Color.white, b.R * 3f, 0.12f);
        Fx.Burst(b.Pos, Palette.Blade, 10, 9f, 0.16f, 0.35f, Sprites.Star, 0f);
        Fx.Shake(0.15f);
        Sfx.I.Play(Sounds.Whoosh, 0.6f, 1.9f);
        Haptics.Buzz(12);
        _breaker.Break(b); // the saw shreds the ball's armour: it splits at once
    }
}

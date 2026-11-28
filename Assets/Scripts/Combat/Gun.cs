using System;
using System.Collections.Generic;
using UnityEngine;

// Fires pooled bullets at the current fire rate and resolves their hits on balls.
public class Gun
{
    const float BulletSpeed = 26f;

    readonly BallRegistry _balls;
    readonly BallBreaker _breaker;
    readonly Cannon _cannon;
    readonly Field _field;
    readonly Transform _parent;
    readonly List<Transform> _bullets = new List<Transform>();
    readonly Stack<Transform> _pool = new Stack<Transform>();
    float _timer;
    bool _alternate;

    public event Action BulletHit;

    public Gun(BallRegistry balls, BallBreaker breaker, Cannon cannon, Field field, Transform parent)
    {
        _balls = balls;
        _breaker = breaker;
        _cannon = cannon;
        _field = field;
        _parent = parent;
    }

    // holdFire: trigger is down but another weapon (laser) replaces the bullets
    public void Tick(float dt, bool trigger, float rate, bool holdFire)
    {
        float interval = 1f / rate;
        if (!trigger) { _timer = Mathf.Min(_timer, interval); return; }
        _timer += dt;
        for (int guard = 0; _timer >= interval && guard < 4; guard++)
        {
            _timer -= interval;
            if (!holdFire) Fire();
        }
    }

    public void Step(float dt)
    {
        float damage = Upgrades.DamageValue;
        for (int i = _bullets.Count - 1; i >= 0; i--)
        {
            var t = _bullets[i];
            Vector3 p = t.position + Vector3.up * BulletSpeed * dt;
            t.position = p;
            if (p.y > _field.Top + 1f || HitSomething(p, damage)) Recycle(i);
        }
    }

    public void Clear()
    {
        for (int i = _bullets.Count - 1; i >= 0; i--) Recycle(i);
    }

    bool HitSomething(Vector2 p, float damage)
    {
        for (int j = 0; j < _balls.Count; j++)
        {
            var b = _balls[j];
            if (!b.InPlay) continue;
            float rr = b.R + 0.12f;
            if ((p - b.Pos).sqrMagnitude >= rr * rr) continue;
            _breaker.Hit(b, damage, p);
            BulletHit?.Invoke();
            return true;
        }
        return false;
    }

    void Fire()
    {
        var t = _pool.Count > 0 ? _pool.Pop() : CreateBullet();
        t.gameObject.SetActive(true);
        _alternate = !_alternate;
        t.position = _cannon.Muzzle + new Vector2(_alternate ? -0.1f : 0.1f, 0f);
        float scale = Mathf.Lerp(0.55f, 0.8f, Mathf.Clamp01((Upgrades.DamageValue - 1f) / 3f)); // bigger bullets show damage
        t.localScale = new Vector3(scale, scale, 1);
        _bullets.Add(t);
        _cannon.Kick(1f);
        Sfx.I.PlayShot();
    }

    Transform CreateBullet()
    {
        var sr = WorldSprite.Create("bullet", Sprites.Capsule, CannonBlueprint.Bullet, 40, _parent);
        var glow = WorldSprite.Create("glow", Sprites.Glow, CannonBlueprint.BulletGlow, 39, sr.transform);
        glow.transform.localScale = new Vector3(2.2f, 1.2f, 1);
        return sr.transform;
    }

    void Recycle(int i)
    {
        var t = _bullets[i];
        t.gameObject.SetActive(false);
        _bullets.RemoveAt(i);
        _pool.Push(t);
    }
}

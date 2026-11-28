using UnityEngine;

// LASER skill: 100 bullet hits charge it, then it fires by itself and burns every on-screen ball in its column.
public class LaserSkill
{
    public const int HitsToCharge = 100;
    const float Duration = 2.5f;
    const float DamagePerSecond = 45f; // x upgrade damage (bullets deal ~10/s)
    const float HalfWidth = 0.28f;

    readonly BallRegistry _balls;
    readonly BallBreaker _breaker;
    readonly Cannon _cannon;
    readonly Field _field;
    readonly LaserBeamView _view;
    int _hits;
    float _left, _sparkTimer, _humTimer;

    public LaserSkill(BallRegistry balls, BallBreaker breaker, Cannon cannon, Field field, Transform parent)
    {
        _balls = balls;
        _breaker = breaker;
        _cannon = cannon;
        _field = field;
        _view = new LaserBeamView(parent);
    }

    public bool Owned => SkillCatalog.Owns(SkillId.Laser);
    public bool On => _left > 0f;
    public bool Ready => _hits >= HitsToCharge && !On;
    public float Charge => On ? _left / Duration : Mathf.Clamp01(_hits / (float)HitsToCharge);

    public void OnBulletHit()
    {
        if (Owned && !On) _hits = Mathf.Min(HitsToCharge, _hits + 1);
    }

    public void Stop()
    {
        _hits = 0;
        _left = 0f;
        _view.Show(false);
    }

    public void Step(float dt)
    {
        if (Owned && Ready) Fire();
        if (!On) return;
        _left -= dt;
        if (_left <= 0f) { Finish(); return; }

        float bottom = _cannon.Muzzle.y, x = _cannon.X;
        _view.Layout(x, bottom, _field.Top + 1f, Mathf.Clamp01(Mathf.Min((Duration - _left) / 0.08f, _left / 0.25f)));
        _cannon.Kick(0.7f);

        _sparkTimer -= dt;
        bool sparks = _sparkTimer <= 0f;
        if (sparks) { _sparkTimer = 0.05f; BeamSparks(x, bottom); }
        _humTimer -= dt;
        if (_humTimer <= 0f) { _humTimer = 0.22f; Sfx.I.Play(Sounds.Zap, 0.35f, Random.Range(1.1f, 1.3f)); }

        Burn(x, bottom, DamagePerSecond * Upgrades.DamageValue * dt, sparks);
    }

    void Burn(float x, float bottom, float damage, bool sparks)
    {
        for (int i = 0; i < _balls.Count; i++)
        {
            var b = _balls[i];
            if (!b.InPlay) continue;
            float dx = b.Pos.x - x;
            if (Mathf.Abs(dx) > b.R + HalfWidth || b.Pos.y + b.R < bottom || b.Pos.y - b.R > _field.Top) continue; // on screen only
            if (sparks)
            {
                b.Flash();
                var cut = new Vector2(x, b.Pos.y - Mathf.Sqrt(Mathf.Max(0f, b.R * b.R - dx * dx)));
                Fx.Burst(cut, Palette.Laser, 3, 7f, 0.15f, 0.3f, null, 2f);
                Fx.Flash(cut, Color.white, 0.9f, 0.08f);
                Sfx.I.PlayHit();
            }
            _breaker.Damage(b, damage);
        }
    }

    void Fire()
    {
        _hits = 0;
        _left = Duration;
        _view.Show(true);
        var m = _cannon.Muzzle;
        Fx.Flash(m, Palette.Laser, 4f, 0.3f);
        Fx.Ring(m, Palette.Laser, 3f, 0.4f);
        Fx.Ring(m, Color.white, 1.6f, 0.3f);
        Fx.Burst(m, Palette.Laser, 18, 9f, 0.22f, 0.5f, Sprites.Star, 0f);
        Fx.Text(m + new Vector2(0, 1.2f), Loc.T("fx_laser"), Palette.Laser, 1.2f, 0.9f);
        Fx.Shake(0.35f);
        Sfx.I.Play(Sounds.Zap, 1f, 0.8f);
        Sfx.I.Play(Sounds.Whoosh, 0.7f, 1.3f);
        Haptics.Buzz(50);
    }

    void Finish()
    {
        _view.Show(false);
        Fx.Burst(_cannon.Muzzle, Palette.Laser, 10, 5f, 0.18f, 0.4f, null, 0f);
    }

    void BeamSparks(float x, float bottom)
    {
        Fx.Burst(new Vector2(x + Random.Range(-0.15f, 0.15f), Random.Range(bottom, _field.Top)), Color.white, 1, 2.5f, 0.12f, 0.3f, null, 0f);
        Fx.Burst(new Vector2(x, bottom + 0.1f), Palette.Laser, 2, 4f, 0.14f, 0.25f, null, 4f);
        Fx.Shake(0.07f);
    }
}

using UnityEngine;

// The player's cannon: smoothed horizontal movement, recoil and post-hit invulnerability.
public class Cannon
{
    readonly Field _field;
    readonly CannonView _view;
    float _target, _recoil, _invulnerable;

    public float X { get; private set; }
    public Vector2 Base => new Vector2(X, _field.Ground);
    public Vector2 Muzzle => new Vector2(X, _field.Ground + CannonBlueprint.MuzzleY);
    public bool Invulnerable => _invulnerable > 0f;
    public float Edge => _field.HalfWidth - 0.7f;

    public Cannon(Field field, Transform parent)
    {
        _field = field;
        _view = new CannonView(parent, 30);
        _view.Root.position = Base;
    }

    public void Reset()
    {
        X = _target = 0f;
        _recoil = _invulnerable = 0f;
        _view.SetVisible(true);
    }

    public void SetTarget(float x) => _target = Mathf.Clamp(x, -Edge, Edge);
    public void Kick(float recoil) => _recoil = Mathf.Max(_recoil, recoil);
    public void MakeInvulnerable(float seconds) => _invulnerable = seconds;

    public void Step(float dt, bool steer, bool turbo)
    {
        float prev = X;
        if (steer) X = Mathf.Lerp(X, _target, 1f - Mathf.Exp(-22f * dt));
        float vx = (X - prev) / Mathf.Max(dt, 1e-4f);
        _recoil = Mathf.MoveTowards(_recoil, 0f, dt * 14f);

        bool blink = false;
        if (_invulnerable > 0f)
        {
            _invulnerable -= dt;
            blink = Mathf.Repeat(_invulnerable, 0.16f) > 0.08f;
        }
        _view.Pose(Base, vx, dt, _recoil, turbo, blink);
    }
}

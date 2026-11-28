using UnityEngine;

// State of one bouncing numbered ball. The visuals live in BallView.
public class Ball
{
    public int Value { get; private set; } // 2, 4, 8...
    public float Hp, MaxHp;
    public float R { get; private set; }
    public Vector2 Pos, Vel;
    public float MergeCooldown;     // can't merge while > 0
    public float SlowLeft;          // > 0 while slowed by an ice ball
    public bool Super;              // born from a merge: breaking it gives turbo fire
    public bool Alive = true;
    public bool Decor;              // start-screen ball: no gameplay
    public readonly bool IsIce;     // breaking it slows every ball on screen

    readonly BallView _view;

    public Ball(int value, float hpScale, Transform parent, bool ice)
    {
        IsIce = ice;
        _view = new BallView(parent, ice);
        SetValue(value, hpScale);
    }

    public bool Slowed => SlowLeft > 0f;
    public bool InPlay => Alive && !Decor;

    public void SetValue(int v, float hpScale)
    {
        Value = v;
        R = BallValues.Radius(v);
        MaxHp = Hp = BallValues.Hp(v, hpScale);
        _view.SetValue(v, R);
        _view.SetRing(Super, IsIce);
    }

    public void MakeSuper()
    {
        Super = true;
        _view.SetRing(true, IsIce);
    }

    public void Flash() => _view.Flash();
    public void Squash() => _view.Squash();

    public void Sync(float dt) => _view.Sync(this, dt);

    public void Destroy()
    {
        Alive = false;
        _view.Destroy();
    }
}

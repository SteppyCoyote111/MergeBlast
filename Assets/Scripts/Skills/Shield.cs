using UnityEngine;

// SHIELD (picked up from a drop): a dome around the cannon; balls bounce off and cost no hearts.
public class Shield
{
    public const float Duration = 6f;
    const float Radius = 1.45f;

    readonly BallRegistry _balls;
    readonly Cannon _cannon;
    readonly ShieldView _view;
    float _left, _impact;

    public Shield(BallRegistry balls, Cannon cannon, Transform parent)
    {
        _balls = balls;
        _cannon = cannon;
        _view = new ShieldView(parent);
    }

    public bool On => _left > 0f;
    Vector2 Centre => _cannon.Base + new Vector2(0, 0.75f);

    public void Activate()
    {
        _left = Duration;
        _view.Show(true);
        var c = Centre;
        Fx.Ring(c, Palette.Shield, Radius * 2.6f, 0.45f);
        Fx.Flash(c, Palette.Shield, 4f, 0.3f);
        Fx.Burst(c, Palette.Shield, 16, 7f, 0.2f, 0.5f, Sprites.Star, 0f);
        Fx.Text(c + new Vector2(0, 2.1f), Loc.T("fx_shield"), Palette.Shield, 1.2f, 0.9f);
        Sfx.I.Play(Sounds.Whoosh, 0.9f, 0.8f);
        Sfx.I.Play(Sounds.Merge, 0.6f, 1.4f);
        Haptics.Buzz(35);
    }

    public void Stop()
    {
        _left = 0f;
        _view.Show(false);
    }

    public void Step(float dt)
    {
        if (!On) return;
        _left -= dt;
        var c = Centre;
        if (_left <= 0f) { Expire(c); return; }

        _impact = Mathf.Max(0f, _impact - dt);
        bool visible = _left > 1.2f || Mathf.Repeat(_left, 0.2f) > 0.08f; // blink before it ends
        float pulse = 1f + 0.04f * Mathf.Sin(Time.time * 8f) + _impact * 0.5f;
        _view.Layout(c, Radius * 2f * pulse, visible, _impact);
        Repel(c, Radius * pulse);
    }

    // push balls out of the dome and bounce them up, away from the cannon
    void Repel(Vector2 c, float radius)
    {
        for (int i = 0; i < _balls.Count; i++)
        {
            var b = _balls[i];
            if (!b.InPlay) continue;
            Vector2 d = b.Pos - c;
            float limit = radius + b.R * 0.9f;
            if (d.sqrMagnitude > limit * limit) continue;
            Vector2 dir = d.sqrMagnitude > 1e-4f ? d.normalized : Vector2.up;
            b.Pos = c + dir * (limit + 0.02f);
            float sx = Mathf.Abs(dir.x) < 0.3f ? (dir.x < 0 ? -0.3f : 0.3f) : dir.x;
            b.Vel = new Vector2(sx * 6f, Mathf.Max(BallPhysics.BounceSpeed(b.Value) * 0.85f, b.Vel.y));
            b.Flash();
            Impact(c + dir * radius);
        }
    }

    void Impact(Vector2 at)
    {
        Fx.Ring(at, Palette.Shield, 1.4f, 0.3f);
        Fx.Flash(at, Color.white, 1.4f, 0.12f);
        Fx.Burst(at, Palette.Shield, 6, 5f, 0.14f, 0.3f, null, 0f);
        Sfx.I.Play(Sounds.Hit, 0.9f, 0.6f);
        Haptics.Buzz(15);
        _impact = 0.15f;
    }

    void Expire(Vector2 c)
    {
        _view.Show(false);
        Fx.Ring(c, Palette.Shield, Radius * 2.2f, 0.3f);
        Fx.Burst(c, Palette.Shield, 14, 6f, 0.18f, 0.4f, null, 0f);
        Sfx.I.Play(Sounds.Pop, 0.6f, 0.7f);
    }
}

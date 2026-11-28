using System;
using UnityEngine;

// A ball touching the cannon costs a heart and knocks the ball away.
public class CannonContact
{
    const float InvulnerableTime = 1.6f;

    readonly BallRegistry _balls;
    readonly Cannon _cannon;
    readonly Field _field;
    readonly Lives _lives;

    public event Action Hurt;

    public CannonContact(BallRegistry balls, Cannon cannon, Field field, Lives lives)
    {
        _balls = balls;
        _cannon = cannon;
        _field = field;
        _lives = lives;
    }

    public void Step(bool immune)
    {
        if (immune || _cannon.Invulnerable) return;
        float x = _cannon.X, ground = _field.Ground;
        for (int i = 0; i < _balls.Count; i++)
        {
            var b = _balls[i];
            if (!b.Alive) continue;
            var closest = new Vector2(Mathf.Clamp(b.Pos.x, x - 0.65f, x + 0.65f), Mathf.Clamp(b.Pos.y, ground, ground + 1.3f));
            if ((closest - b.Pos).sqrMagnitude >= b.R * b.R * 0.8f) continue;

            _cannon.MakeInvulnerable(InvulnerableTime);
            b.Vel = new Vector2(Mathf.Sign(b.Pos.x - x) * 3f, BallPhysics.BounceSpeed(b.Value));
            Hurt?.Invoke();
            _lives.Lose();
            return;
        }
    }
}

using UnityEngine;

// Moves balls: gravity, fixed-height ground bounces per value, side walls, steady horizontal drift.
public class BallPhysics
{
    public const float Gravity = 14f;

    readonly BallRegistry _balls;
    readonly Field _field;

    public BallPhysics(BallRegistry balls, Field field)
    {
        _balls = balls;
        _field = field;
    }

    // bigger balls bounce higher
    public static float BounceSpeed(int value) => Mathf.Sqrt(2f * Gravity * (6.2f + 0.7f * BallValues.Tier(value)));

    public void Step(float dt)
    {
        _balls.RemoveDead();
        float w = _field.HalfWidth, ground = _field.Ground;
        for (int i = 0; i < _balls.Count; i++)
        {
            var b = _balls[i];
            b.MergeCooldown -= dt;
            if (b.SlowLeft > 0) b.SlowLeft -= dt;
            float bdt = b.Slowed ? dt * IceSlow.Factor : dt; // same arcs, just slower
            b.Vel.y -= Gravity * bdt;
            b.Pos += b.Vel * bdt;

            if (b.Pos.y - b.R < ground)
            {
                b.Pos.y = ground + b.R;
                b.Vel.y = BounceSpeed(b.Value);
                b.Squash();
            }
            if (b.Pos.x - b.R < -w) { b.Pos.x = -w + b.R; b.Vel.x = Mathf.Abs(b.Vel.x); }
            if (b.Pos.x + b.R > w) { b.Pos.x = w - b.R; b.Vel.x = -Mathf.Abs(b.Vel.x); }
            KeepDrift(b, dt);
            b.Sync(dt);
        }
    }

    static void KeepDrift(Ball b, float dt)
    {
        float speed = Mathf.Abs(b.Vel.x);
        float sign = b.Vel.x == 0 ? 1f : Mathf.Sign(b.Vel.x);
        if (speed < 1.2f) b.Vel.x = sign * Mathf.MoveTowards(speed, 1.2f, dt * 2f);
        if (speed > 3f) b.Vel.x = Mathf.MoveTowards(b.Vel.x, sign * 3f, dt * 3f);
    }
}

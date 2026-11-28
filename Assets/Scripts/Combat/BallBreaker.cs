using System;
using UnityEngine;

// Damage rules: hits drain HP; at 0 a ball splits into two halves (a "2" just pops).
public class BallBreaker
{
    readonly BallRegistry _balls;

    public event Action<Vector2> Damaged;   // hit position
    public event Action<Ball> Broken;       // after the halves are spawned

    public BallBreaker(BallRegistry balls) { _balls = balls; }

    // bullet hit: flash, small upward nudge, damage
    public void Hit(Ball b, float damage, Vector2 at)
    {
        b.Flash();
        b.Vel.y = Mathf.Min(b.Vel.y + 0.12f, BallPhysics.BounceSpeed(b.Value));
        Damaged?.Invoke(at);
        Damage(b, damage);
    }

    public void Damage(Ball b, float damage)
    {
        b.Hp -= damage;
        if (b.Hp <= 0) Break(b);
    }

    public void Break(Ball b)
    {
        if (!b.Alive) return;
        b.Alive = false;
        if (b.Value > 2) Split(b);
        b.Destroy();
        Broken?.Invoke(b);
    }

    void Split(Ball b)
    {
        int half = b.Value / 2;
        for (int s = -1; s <= 1; s += 2)
        {
            var vel = new Vector2(s * UnityEngine.Random.Range(2.0f, 2.6f), 7f);
            var k = _balls.Spawn(half, b.Pos + new Vector2(s * b.R * 0.5f, 0), vel);
            k.MergeCooldown = 0.9f;  // siblings fly apart before they can merge back
            k.SlowLeft = b.SlowLeft; // halves of a slowed ball stay slow
        }
    }
}

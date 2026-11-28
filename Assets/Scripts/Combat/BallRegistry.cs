using System.Collections.Generic;
using UnityEngine;

// Owns the live balls: spawning, lookup and cleanup.
public class BallRegistry
{
    readonly List<Ball> _balls = new List<Ball>();
    readonly Transform _parent;

    public BallRegistry(Transform parent) { _parent = parent; }

    // index access: systems may spawn balls while iterating, so they loop by index
    public int Count => _balls.Count;
    public Ball this[int i] => _balls[i];

    public Ball Spawn(int value, Vector2 pos, Vector2 vel, bool ice = false)
    {
        var b = new Ball(value, Progress.HpScale, _parent, ice) { Pos = pos, Vel = vel, MergeCooldown = 0.6f };
        _balls.Add(b);
        b.Sync(0f);
        return b;
    }

    public void RemoveDead() => _balls.RemoveAll(b => !b.Alive);

    public void Clear()
    {
        foreach (var b in _balls) b.Destroy();
        _balls.Clear();
    }

    public bool AnyAlive()
    {
        foreach (var b in _balls) if (b.Alive) return true;
        return false;
    }

    // HP still to chew through, including every future split
    public float RemainingWork()
    {
        float w = 0f;
        foreach (var b in _balls) if (b.Alive) w += b.Hp + 2f * BallValues.FullWork(b.Value / 2, Progress.HpScale);
        return w;
    }

    // the most dangerous ball (closest to the ground) that is already on screen
    public Ball Lowest(float belowY)
    {
        Ball best = null;
        foreach (var b in _balls)
            if (b.Alive && b.Pos.y < belowY && (best == null || b.Pos.y < best.Pos.y)) best = b;
        return best;
    }
}

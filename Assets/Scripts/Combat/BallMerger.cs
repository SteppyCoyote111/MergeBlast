using System;
using UnityEngine;

// Equal numbers touching merge into a doubled "super" ball. Ice balls never merge.
public class BallMerger
{
    readonly BallRegistry _balls;

    public event Action<Ball> Merged; // the grown ball

    public BallMerger(BallRegistry balls) { _balls = balls; }

    public void Step()
    {
        for (int i = 0; i < _balls.Count; i++)
        {
            var a = _balls[i];
            if (!CanMerge(a)) continue;
            for (int j = i + 1; j < _balls.Count; j++)
            {
                var b = _balls[j];
                if (!CanMerge(b) || b.Value != a.Value) continue;
                float rr = (a.R + b.R) * 0.85f;
                if ((a.Pos - b.Pos).sqrMagnitude > rr * rr) continue;
                Merge(a, b);
                break;
            }
        }
    }

    static bool CanMerge(Ball b) => b.Alive && !b.IsIce && b.MergeCooldown <= 0 && b.Value < BallValues.MaxMergeValue;

    void Merge(Ball a, Ball b)
    {
        Vector2 pos = (a.Pos + b.Pos) * 0.5f, vel = (a.Vel + b.Vel) * 0.5f;
        b.Destroy();
        a.SetValue(a.Value * 2, Progress.HpScale);
        a.MakeSuper();
        a.Pos = pos;
        a.Vel = new Vector2(vel.x, Mathf.Max(vel.y, 5f));
        a.MergeCooldown = 0.5f;
        a.Flash();
        Merged?.Invoke(a);
    }
}

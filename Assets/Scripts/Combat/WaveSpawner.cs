using System;
using UnityEngine;

// The battle's wave: a fixed schedule of balls dropped in from above the screen.
public class WaveSpawner
{
    struct Entry { public float Time; public int Value; public bool Ice; public Entry(float t, int v, bool ice = false) { Time = t; Value = v; Ice = ice; } }

    static readonly Entry[] Wave =
    {
        new Entry(0.5f, 8), new Entry(3.5f, 16), new Entry(8f, 8), new Entry(10f, 8, true), new Entry(12f, 32),
        new Entry(17f, 16), new Entry(21f, 16), new Entry(26f, 64), new Entry(31f, 16, true), new Entry(33f, 8),
        new Entry(37f, 32), new Entry(42f, 16), new Entry(46f, 32), new Entry(50f, 32, true), new Entry(52f, 64),
    };

    readonly BallRegistry _balls;
    readonly Field _field;
    int _next;
    bool _iceSeen;

    public event Action FirstIce;

    public WaveSpawner(BallRegistry balls, Field field)
    {
        _balls = balls;
        _field = field;
    }

    public bool Done => _next >= Wave.Length;

    public void Reset() { _next = 0; _iceSeen = false; }

    public float TotalWork() => WorkFrom(0);
    public float RemainingWork() => WorkFrom(_next);

    public void Tick(float time)
    {
        while (!Done && time >= Wave[_next].Time)
        {
            var e = Wave[_next++];
            SpawnFromTop(e.Value, e.Ice);
            if (e.Ice && !_iceSeen) { _iceSeen = true; FirstIce?.Invoke(); }
        }
    }

    // every 3rd ball falls from the middle, the rest arc in from the left/right corners
    void SpawnFromTop(int value, bool ice)
    {
        float r = BallValues.Radius(value), edge = _field.HalfWidth - r - 0.2f, x, vx;
        if (_next % 3 == 0)
        {
            x = UnityEngine.Random.Range(-1.8f, 1.8f);
            vx = (x < 0 ? 1f : -1f) * UnityEngine.Random.Range(0.8f, 1.4f);
        }
        else
        {
            float side = _next % 2 == 0 ? -1f : 1f;
            x = side * UnityEngine.Random.Range(edge - 1.2f, edge);
            vx = -side * UnityEngine.Random.Range(1.8f, 2.6f);
        }
        _balls.Spawn(value, new Vector2(x, _field.Top + r + 0.3f), new Vector2(vx, -1f), ice);
    }

    float WorkFrom(int index)
    {
        float w = 0f;
        for (int i = index; i < Wave.Length; i++) w += BallValues.FullWork(Wave[i].Value, Progress.HpScale);
        return w;
    }
}

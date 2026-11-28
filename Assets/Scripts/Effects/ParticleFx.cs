using System.Collections.Generic;
using UnityEngine;

// Pooled sprite particles: bursts, expanding shockwave rings and soft flashes.
public class ParticleFx : MonoBehaviour
{
    enum Kind { Shrink, Ring, Flash }

    class Particle
    {
        public SpriteRenderer Sr; public Kind Kind;
        public Vector2 Vel; public Color Color;
        public float Life, MaxLife, Size, Gravity, Spin;
    }

    readonly List<Particle> _live = new List<Particle>();
    readonly Stack<Particle> _pool = new Stack<Particle>();

    public void Burst(Vector2 pos, Color c, int n, float speed, float size, float life, Sprite sprite, float gravity)
    {
        for (int i = 0; i < n; i++)
        {
            float a = Random.value * Mathf.PI * 2f;
            var p = Spawn(sprite ? sprite : Sprites.Circle, Kind.Shrink, pos, c, life * Random.Range(0.6f, 1.2f), 50);
            p.Vel = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * speed * Random.Range(0.35f, 1f);
            p.Sr.transform.position = pos + p.Vel.normalized * Random.Range(0f, 0.2f);
            p.Size = size * Random.Range(0.6f, 1.3f);
            p.Gravity = gravity;
            p.Spin = Random.Range(-360f, 360f);
        }
    }

    public void Ring(Vector2 pos, Color c, float radius, float dur) => Spawn(Sprites.Ring, Kind.Ring, pos, c, dur, 49).Size = radius * 2f;

    public void Flash(Vector2 pos, Color c, float size, float dur) => Spawn(Sprites.Glow, Kind.Flash, pos, c, dur, 48).Size = size;

    public void Clear()
    {
        foreach (var p in _live) Recycle(p);
        _live.Clear();
    }

    Particle Spawn(Sprite sprite, Kind kind, Vector2 pos, Color c, float life, int order)
    {
        Particle p;
        if (_pool.Count > 0) { p = _pool.Pop(); p.Sr.gameObject.SetActive(true); }
        else p = new Particle { Sr = WorldSprite.Create("p", Sprites.Circle, Color.white, order, transform) };
        p.Sr.sprite = sprite;
        p.Sr.sortingOrder = order;
        p.Sr.transform.position = pos;
        p.Kind = kind; p.Color = c;
        p.Life = p.MaxLife = life;
        p.Vel = Vector2.zero; p.Gravity = 0f; p.Spin = 0f;
        _live.Add(p);
        return p;
    }

    void Recycle(Particle p)
    {
        p.Sr.gameObject.SetActive(false);
        _pool.Push(p);
    }

    void Update()
    {
        if (GameTime.Paused) return;
        float dt = Time.deltaTime;
        for (int i = _live.Count - 1; i >= 0; i--)
        {
            var p = _live[i];
            p.Life -= dt;
            if (p.Life <= 0f) { Recycle(p); _live.RemoveAt(i); continue; }

            float k = 1f - p.Life / p.MaxLife;
            p.Vel.y -= p.Gravity * dt;
            p.Vel *= 1f - 2f * dt;
            var tr = p.Sr.transform;
            tr.position += (Vector3)(p.Vel * dt);
            tr.Rotate(0, 0, p.Spin * dt);

            Color c = p.Color;
            float s;
            switch (p.Kind)
            {
                case Kind.Ring: s = p.Size * Ease.OutCubic(k); c.a *= 1f - k; break;
                case Kind.Flash: s = p.Size * (0.6f + 0.4f * k); c.a *= 1f - k; break;
                default: s = p.Size * (1f - k * k); break;
            }
            tr.localScale = Vector3.one * s;
            p.Sr.color = c;
        }
    }
}

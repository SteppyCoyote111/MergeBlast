using System.Collections.Generic;
using UnityEngine;

// Drops from broken balls that the cannon catches by driving under them:
//  heart  - +1 life (only while hurt)
//  shield - blue dome around the cannon for Battle.ShieldTime seconds (balls bounce off, no lives lost)
public partial class Battle
{
    public static float HeartChance = 0.03f;    // per broken ball, only while the player is hurt
    public static float ShieldChance = 0.008f;  // per broken ball (~2-3 per battle with the cooldown below)
    const float ShieldDropCooldown = 8f;        // extra seconds after a shield ends before another can drop
    const float PickupLife = 7f;

    class Pickup { public int Kind; public Transform T; public SpriteRenderer Ring; public Vector2 Pos, Vel; public float Life; }
    readonly List<Pickup> _pickups = new List<Pickup>();
    float _shieldDropCd;
    Sprite _shieldArt;

    static readonly Color HeartGlow = new Color(1f, 0.3f, 0.45f);

    bool HasPickup(int kind) { foreach (var p in _pickups) if (p.Kind == kind) return true; return false; }

    void TryDrop(Vector2 pos)
    {
        if (Hearts < 3 && !HasPickup(0) && Random.value < HeartChance) { Drop(0, pos); return; }
        if (!ShieldOn && _shieldDropCd <= 0f && !HasPickup(1) && _time > 4f && Random.value < ShieldChance) Drop(1, pos);
    }

    void Drop(int kind, Vector2 pos)
    {
        if (kind == 1 && _shieldArt == null) _shieldArt = Resources.Load<Sprite>("Art/skill_shield_c");
        var c = kind == 0 ? HeartGlow : ShieldColor;
        var sr = Art.SR(kind == 0 ? "heartDrop" : "shieldDrop", kind == 0 ? Art.Heart : (_shieldArt ? _shieldArt : Art.Circle), Color.white, 47, transform);
        var g = Art.SR("glow", Art.Glow, new Color(c.r, c.g, c.b, 0.75f), 45, sr.transform);
        g.transform.localScale = Vector3.one * 2.6f;
        var ring = Art.SR("ring", Art.Ring, c, 46, sr.transform);
        var p = new Pickup { Kind = kind, T = sr.transform, Ring = ring, Pos = pos, Vel = new Vector2(Random.Range(-1.5f, 1.5f), 6f), Life = PickupLife };
        sr.transform.position = pos;
        _pickups.Add(p);
        Fx.I.Flash(pos, c, 3f, 0.25f);
        Fx.I.Ring(pos, c, 2.4f, 0.4f);
        Fx.I.Burst(pos, c, 10, 6f, 0.18f, 0.4f, Art.Star, 0f);
        Sfx.I.Play(Sfx.I.Merge, 0.7f, kind == 0 ? 1.5f : 1.2f);
    }

    void ClearPickups()
    {
        foreach (var p in _pickups) if (p.T) Destroy(p.T.gameObject);
        _pickups.Clear();
        _shieldDropCd = 0f;
    }

    void UpdatePickups(float dt)
    {
        if (_shieldDropCd > 0f && !ShieldOn) _shieldDropCd -= dt;
        for (int i = _pickups.Count - 1; i >= 0; i--)
        {
            var p = _pickups[i];
            p.Vel.y -= G * 0.45f * dt;
            p.Pos += p.Vel * dt;
            float floor = _ground + 0.7f;
            if (p.Pos.y < floor)
            {
                p.Pos.y = floor;
                p.Vel.y = p.Vel.y < -1.5f ? -p.Vel.y * 0.45f : 0f;
                p.Vel.x *= 0.6f;
            }
            float wall = _halfW - 0.75f;
            if (Mathf.Abs(p.Pos.x) > wall) { p.Pos.x = Mathf.Sign(p.Pos.x) * wall; p.Vel.x = -p.Vel.x; }
            p.Life -= dt;

            // big, pulsing and with an expanding ring so it is easy to spot while balls fly around
            bool visible = p.Life > 1.5f || Mathf.Repeat(p.Life, 0.2f) > 0.1f; // blink before vanishing
            float pulse = 1f + 0.12f * Mathf.Sin(Time.time * 9f);
            p.T.position = p.Pos;
            p.T.localScale = Vector3.one * (visible ? 1.4f * pulse : 0f);
            float rp = Mathf.Repeat(Time.time * 1.4f, 1f);
            p.Ring.transform.localScale = Vector3.one * Mathf.Lerp(1.05f, 2.1f, rp);
            var rc = p.Ring.color; rc.a = 0.9f * (1f - rp); p.Ring.color = rc;

            if (Running && Mathf.Abs(p.Pos.x - _cannonX) < 1.25f && p.Pos.y < _ground + 2.1f)
            {
                Catch(p);
                Destroy(p.T.gameObject);
                _pickups.RemoveAt(i);
            }
            else if (p.Life <= 0f)
            {
                Fx.I.Burst(p.Pos, p.Kind == 0 ? Art.Red : ShieldColor, 8, 3f, 0.15f);
                Destroy(p.T.gameObject);
                _pickups.RemoveAt(i);
            }
        }
    }

    void Catch(Pickup p)
    {
        if (p.Kind == 0)
        {
            Hearts = Mathf.Min(3, Hearts + 1);
            OnHearts?.Invoke(Hearts);
            Fx.I.Burst(p.Pos, Art.Red, 16, 7f, 0.25f);
            Fx.I.Ring(p.Pos, Art.Red, 1.8f);
            Fx.I.Text(p.Pos + Vector2.up * 1.3f, L.T("fx_heart"), Art.Red, 1.2f);
            Sfx.I.Play(Sfx.I.Buy, 0.9f, 1.25f);
            Haptics.Buzz(30);
        }
        else
        {
            ActivateShield();
            _shieldDropCd = ShieldDropCooldown;
        }
    }

    // debug: drop a pickup right now (0 heart, 1 shield)
    public void DebugDrop(int kind) => Drop(kind, new Vector2(_cannonX + 1.5f, _ground + 5f));
}

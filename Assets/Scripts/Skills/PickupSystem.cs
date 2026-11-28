using System.Collections.Generic;
using UnityEngine;

// Drop rules for hearts (+1 life, only while hurt) and shields; the cannon catches them by driving under them.
public class PickupSystem
{
    const float HeartChance = 0.03f;   // per broken ball, only while hurt
    const float ShieldChance = 0.008f; // per broken ball (~2-3 per battle with the cooldown)
    const float ShieldCooldown = 8f;   // extra seconds after a shield ends before another can drop
    const float ShieldAfter = 4f;      // no shields in the first seconds of a battle

    readonly Field _field;
    readonly Cannon _cannon;
    readonly Lives _lives;
    readonly Shield _shield;
    readonly Transform _parent;
    readonly List<Pickup> _items = new List<Pickup>();
    float _shieldCooldown;

    public PickupSystem(Field field, Cannon cannon, Lives lives, Shield shield, Transform parent)
    {
        _field = field;
        _cannon = cannon;
        _lives = lives;
        _shield = shield;
        _parent = parent;
    }

    public void TryDrop(Vector2 pos, float battleTime)
    {
        if (_lives.Hurt && !Has(Pickup.Kind.Heart) && Random.value < HeartChance) { Drop(Pickup.Kind.Heart, pos); return; }
        if (!_shield.On && _shieldCooldown <= 0f && !Has(Pickup.Kind.Shield) && battleTime > ShieldAfter && Random.value < ShieldChance)
            Drop(Pickup.Kind.Shield, pos);
    }

    public void Drop(Pickup.Kind kind, Vector2 pos)
    {
        var p = new Pickup(kind, pos, _parent);
        _items.Add(p);
        var c = p.Tint;
        Fx.Flash(pos, c, 3f, 0.25f);
        Fx.Ring(pos, c, 2.4f, 0.4f);
        Fx.Burst(pos, c, 10, 6f, 0.18f, 0.4f, Sprites.Star, 0f);
        Sfx.I.Play(Sounds.Merge, 0.7f, kind == Pickup.Kind.Heart ? 1.5f : 1.2f);
    }

    public void Clear()
    {
        foreach (var p in _items) p.Destroy();
        _items.Clear();
        _shieldCooldown = 0f;
    }

    public void Step(float dt, bool canCatch)
    {
        if (_shieldCooldown > 0f && !_shield.On) _shieldCooldown -= dt;
        for (int i = _items.Count - 1; i >= 0; i--)
        {
            var p = _items[i];
            p.Step(dt, _field);
            bool caught = canCatch && Mathf.Abs(p.Pos.x - _cannon.X) < 1.25f && p.Pos.y < _field.Ground + 2.1f;
            if (caught) Catch(p);
            else if (p.Expired) Fx.Burst(p.Pos, p.Type == Pickup.Kind.Heart ? Palette.Red : Palette.Shield, 8, 3f, 0.15f);
            else continue;
            p.Destroy();
            _items.RemoveAt(i);
        }
    }

    bool Has(Pickup.Kind kind)
    {
        foreach (var p in _items) if (p.Type == kind) return true;
        return false;
    }

    void Catch(Pickup p)
    {
        if (p.Type == Pickup.Kind.Shield)
        {
            _shield.Activate();
            _shieldCooldown = ShieldCooldown;
            return;
        }
        _lives.Gain();
        Fx.Burst(p.Pos, Palette.Red, 16, 7f, 0.25f);
        Fx.Ring(p.Pos, Palette.Red, 1.8f);
        Fx.Text(p.Pos + Vector2.up * 1.3f, Loc.T("fx_heart"), Palette.Red, 1.2f);
        Sfx.I.Play(Sounds.Buy, 0.9f, 1.25f);
        Haptics.Buzz(30);
    }
}

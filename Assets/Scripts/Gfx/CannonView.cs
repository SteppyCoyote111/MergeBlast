using System.Collections.Generic;
using UnityEngine;

// Draws the cannon from the blueprint and animates it: tilt, wheels, recoil, turbo glow, damage blink.
public class CannonView
{
    public readonly Transform Root;
    readonly Transform _barrel, _wheelL, _wheelR;
    readonly SpriteRenderer _hull, _tube, _muzzle;

    public CannonView(Transform parent, int order)
    {
        Root = new GameObject("Cannon").transform;
        Root.SetParent(parent, false);
        var groups = new Dictionary<CannonBlueprint.Group, Transform>();
        foreach (CannonBlueprint.Group g in System.Enum.GetValues(typeof(CannonBlueprint.Group)))
        {
            var t = new GameObject(g.ToString()).transform;
            t.SetParent(Root, false);
            t.localPosition = CannonBlueprint.Pivot(g);
            groups[g] = t;
        }
        _barrel = groups[CannonBlueprint.Group.Barrel];
        _wheelL = groups[CannonBlueprint.Group.WheelL];
        _wheelR = groups[CannonBlueprint.Group.WheelR];

        var parts = CannonBlueprint.Parts();
        for (int i = 0; i < parts.Count; i++)
        {
            var sr = Draw(parts[i], groups[parts[i].Group], order + i);
            if (parts[i].Tag == "hull") _hull = sr;
            else if (parts[i].Tag == "tube") _tube = sr;
        }
        _muzzle = WorldSprite.Create("muzzle", Sprites.Glow, new Color(1f, 0.9f, 0.5f, 0f), 70, _barrel);
        _muzzle.transform.localPosition = new Vector3(0, CannonBlueprint.MuzzleY - CannonBlueprint.BarrelPivot.y + 0.08f, 0);
    }

    public void SetVisible(bool on) => Root.gameObject.SetActive(on);

    public void Pose(Vector2 pos, float vx, float dt, float recoil, bool turbo, bool blinkWhite)
    {
        Root.position = pos;
        Root.localRotation = Quaternion.Euler(0, 0, Mathf.Clamp(-vx * 0.6f, -8f, 8f));
        _wheelL.Rotate(0, 0, -vx * dt * 220f);
        _wheelR.Rotate(0, 0, -vx * dt * 220f);
        _barrel.localPosition = new Vector3(0, CannonBlueprint.BarrelPivot.y - recoil * 0.12f, 0);

        _tube.color = turbo
            ? Color.Lerp(CannonBlueprint.Barrel, Palette.Gold, 0.5f + 0.5f * Mathf.Sin(Time.time * 30f))
            : CannonBlueprint.Barrel;
        _muzzle.color = new Color(1f, 0.9f, 0.5f, Mathf.Max(recoil * 0.8f, turbo ? 0.7f : 0f));
        _muzzle.transform.localScale = Vector3.one * (turbo ? 1.4f : 0.9f);
        _hull.color = blinkWhite ? Color.white : CannonBlueprint.Body;
    }

    static SpriteRenderer Draw(CannonBlueprint.Part q, Transform group, int order)
    {
        var sr = WorldSprite.Create("part", q.Sprite, q.Color, order, group);
        sr.transform.localPosition = q.Pos - CannonBlueprint.Pivot(q.Group);
        sr.transform.localRotation = Quaternion.Euler(0, 0, q.Rot);
        if (q.Sliced) { sr.drawMode = SpriteDrawMode.Sliced; sr.size = q.Size; }
        else
        {
            var b = q.Sprite.bounds.size;
            sr.transform.localScale = new Vector3(q.Size.x / b.x, q.Size.y / b.y, 1);
        }
        return sr;
    }
}

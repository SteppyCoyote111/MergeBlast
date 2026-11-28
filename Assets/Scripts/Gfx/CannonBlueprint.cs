using System.Collections.Generic;
using UnityEngine;

// Tank-style cannon (front view) described as a list of coloured parts.
// Units: world units, origin = ground under the cannon centre.
public static class CannonBlueprint
{
    public enum Group { Body, Barrel, WheelL, WheelR }

    public struct Part
    {
        public Group Group; public Sprite Sprite; public Color Color; public bool Sliced;
        public Vector2 Pos, Size; public float Rot; public string Tag;
    }

    public static readonly Vector2 BarrelPivot = new Vector2(0, 0.95f);
    public const float WheelX = 0.5f, WheelY = 0.33f;
    public const float MuzzleY = 1.55f; // bullets leave here

    public static readonly Color Body = Palette.Hex("2F63F0");
    public static readonly Color Barrel = Palette.Hex("4F8DFF");
    public static readonly Color Bullet = Palette.Hex("FFF1B8");
    public static readonly Color BulletGlow = new Color(1f, 0.8f, 0.3f, 0.5f);
    static readonly Color Accent = Palette.Hex("5B8CFF");
    static readonly Color Gloss = new Color(1, 1, 1, 0.45f);

    public static Vector2 Pivot(Group g)
    {
        switch (g)
        {
            case Group.Barrel: return BarrelPivot;
            case Group.WheelL: return new Vector2(-WheelX, WheelY);
            case Group.WheelR: return new Vector2(WheelX, WheelY);
            default: return Vector2.zero;
        }
    }

    public static List<Part> Parts()
    {
        var p = new List<Part>();
        Sprite C = Sprites.Circle, RS = Sprites.RoundedSmall;
        Color ink = Palette.Ink;

        for (int k = 0; k < 2; k++) // wheels (behind the hull)
        {
            var g = k == 0 ? Group.WheelL : Group.WheelR;
            var c = Pivot(g);
            Add(p, g, C, ink, c, Vector2.one * 0.76f);
            Add(p, g, C, Palette.Hex("3B2C7E"), c, Vector2.one * 0.62f);
            Add(p, g, C, Palette.Hex("5442A8"), c, Vector2.one * 0.4f);
            Add(p, g, C, Palette.Hex("241A5C"), c, new Vector2(0.44f, 0.09f));
            Add(p, g, C, Palette.Hex("241A5C"), c, new Vector2(0.44f, 0.09f), 90f);
            Add(p, g, C, Palette.Hex("9C8CFF"), c, Vector2.one * 0.15f);
        }

        var B = Group.Barrel; // barrel (behind the hull top so the neck tucks in)
        Add(p, B, C, ink, new Vector2(0, 1.06f), new Vector2(0.5f, 0.34f));
        Add(p, B, C, Color.Lerp(Barrel, ink, 0.45f), new Vector2(0, 1.06f), new Vector2(0.4f, 0.24f));
        Add(p, B, RS, ink, new Vector2(0, 1.28f), new Vector2(0.66f, 0.56f), 0, null, true);
        Add(p, B, RS, Barrel, new Vector2(0, 1.28f), new Vector2(0.56f, 0.46f), 0, "tube", true);
        Add(p, B, C, Gloss, new Vector2(-0.15f, 1.27f), new Vector2(0.09f, 0.3f));
        Add(p, B, C, ink, new Vector2(0, 1.5f), new Vector2(0.8f, 0.32f));
        Add(p, B, C, Color.Lerp(Barrel, Color.white, 0.35f), new Vector2(0, 1.5f), new Vector2(0.7f, 0.22f));
        Add(p, B, C, Palette.Hex("120A2E"), new Vector2(0, 1.51f), new Vector2(0.44f, 0.11f));

        var H = Group.Body; // shoulders, hull and the star emblem
        for (int k = -1; k <= 1; k += 2)
        {
            Add(p, H, C, ink, new Vector2(k * 0.56f, 0.8f), new Vector2(0.42f, 0.46f));
            Add(p, H, C, Accent, new Vector2(k * 0.56f, 0.8f), new Vector2(0.32f, 0.36f));
        }
        Add(p, H, RS, ink, new Vector2(0, 0.66f), new Vector2(1.1f, 0.84f), 0, null, true);
        Add(p, H, RS, Body, new Vector2(0, 0.66f), new Vector2(1.0f, 0.74f), 0, "hull", true);
        Add(p, H, RS, Color.Lerp(Body, ink, 0.28f), new Vector2(0, 0.45f), new Vector2(1.0f, 0.32f), 0, null, true);
        Add(p, H, C, Gloss, new Vector2(-0.26f, 0.9f), new Vector2(0.34f, 0.12f));
        Add(p, H, Sprites.Star5, ink, new Vector2(0, 0.63f), Vector2.one * 0.54f);
        Add(p, H, Sprites.Star5, Palette.Hex("FFD84A"), new Vector2(0, 0.63f), Vector2.one * 0.42f);
        return p;
    }

    static void Add(List<Part> list, Group g, Sprite s, Color c, Vector2 pos, Vector2 size, float rot = 0f, string tag = null, bool sliced = false)
    {
        list.Add(new Part { Group = g, Sprite = s, Color = c, Pos = pos, Size = size, Rot = rot, Tag = tag, Sliced = sliced });
    }
}

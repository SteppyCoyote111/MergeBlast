using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Tank-style cannon (front view) described once as a list of parts, so the battle cannon (SpriteRenderers)
// and the skins-screen preview (UI Images) are drawn from the same blueprint.
// Units: world units, origin = ground under the cannon centre.
public static class CannonArt
{
    public enum Grp { Body, Barrel, WheelL, WheelR }
    public enum Role { Outline, Body, BodyHi, BodyShade, Accent, Barrel, BarrelDark, BarrelLip, Hole, Wheel, WheelHi, Hub, HubDot, Gloss, Emblem, EmblemIn, Slime }

    public struct Part
    {
        public Grp G; public Role R; public Sprite S; public bool Sliced;
        public Vector2 Pos, Size; public float Rot; public string Tag;
        public Part(Grp g, Role r, Sprite s, bool sliced, Vector2 pos, Vector2 size, float rot = 0f, string tag = null)
        { G = g; R = r; S = s; Sliced = sliced; Pos = pos; Size = size; Rot = rot; Tag = tag; }
    }

    public static readonly Vector2 BarrelPivot = new Vector2(0, 0.95f);
    public const float WheelX = 0.5f, WheelY = 0.33f;
    public const float MuzzleY = 1.55f; // bullets leave here
    static readonly Color Ink = Art.Hex("160F38");

    public static Vector2 Pivot(Grp g)
    {
        switch (g)
        {
            case Grp.Barrel: return BarrelPivot;
            case Grp.WheelL: return new Vector2(-WheelX, WheelY);
            case Grp.WheelR: return new Vector2(WheelX, WheelY);
            default: return Vector2.zero;
        }
    }

    public static List<Part> Parts(Meta.SkinDef s)
    {
        var p = new List<Part>();
        Sprite C = Art.Circle, RS = Art.RoundedSmall;

        // wheels (behind the hull)
        for (int k = 0; k < 2; k++)
        {
            var g = k == 0 ? Grp.WheelL : Grp.WheelR;
            var c = new Vector2(k == 0 ? -WheelX : WheelX, WheelY);
            p.Add(new Part(g, Role.Outline, C, false, c, Vector2.one * 0.76f));
            p.Add(new Part(g, Role.Wheel, C, false, c, Vector2.one * 0.62f));
            p.Add(new Part(g, Role.WheelHi, C, false, c, Vector2.one * 0.4f));
            p.Add(new Part(g, Role.Hub, C, false, c, new Vector2(0.44f, 0.09f)));
            p.Add(new Part(g, Role.Hub, C, false, c, new Vector2(0.44f, 0.09f), 90f));
            p.Add(new Part(g, Role.HubDot, C, false, c, Vector2.one * 0.15f));
        }

        // barrel (behind the hull top so the neck tucks in)
        var B = Grp.Barrel;
        p.Add(new Part(B, Role.Outline, C, false, new Vector2(0, 1.06f), new Vector2(0.5f, 0.34f)));
        p.Add(new Part(B, Role.BarrelDark, C, false, new Vector2(0, 1.06f), new Vector2(0.4f, 0.24f)));
        p.Add(new Part(B, Role.Outline, RS, true, new Vector2(0, 1.28f), new Vector2(0.66f, 0.56f)));
        p.Add(new Part(B, Role.Barrel, RS, true, new Vector2(0, 1.28f), new Vector2(0.56f, 0.46f), 0, "tube"));
        p.Add(new Part(B, Role.Gloss, C, false, new Vector2(-0.15f, 1.27f), new Vector2(0.09f, 0.3f)));
        p.Add(new Part(B, Role.Outline, C, false, new Vector2(0, 1.5f), new Vector2(0.8f, 0.32f)));
        p.Add(new Part(B, Role.BarrelLip, C, false, new Vector2(0, 1.5f), new Vector2(0.7f, 0.22f), 0, "lip"));
        p.Add(new Part(B, Role.Hole, C, false, new Vector2(0, 1.51f), new Vector2(0.44f, 0.11f)));

        // shoulders + hull
        var H = Grp.Body;
        for (int k = -1; k <= 1; k += 2)
        {
            p.Add(new Part(H, Role.Outline, C, false, new Vector2(k * 0.56f, 0.8f), new Vector2(0.42f, 0.46f)));
            p.Add(new Part(H, Role.Accent, C, false, new Vector2(k * 0.56f, 0.8f), new Vector2(0.32f, 0.36f)));
        }
        p.Add(new Part(H, Role.Outline, RS, true, new Vector2(0, 0.66f), new Vector2(1.1f, 0.84f)));
        p.Add(new Part(H, Role.Body, RS, true, new Vector2(0, 0.66f), new Vector2(1.0f, 0.74f), 0, "hull"));
        p.Add(new Part(H, Role.BodyShade, RS, true, new Vector2(0, 0.45f), new Vector2(1.0f, 0.32f)));
        p.Add(new Part(H, Role.Gloss, C, false, new Vector2(-0.26f, 0.9f), new Vector2(0.34f, 0.12f)));

        // emblem
        var e = new Vector2(0, 0.63f);
        switch (s.Emblem)
        {
            case 1: // flame
                p.Add(new Part(H, Role.Outline, Art.Flame, false, e + new Vector2(0, 0.02f), Vector2.one * 0.56f));
                p.Add(new Part(H, Role.Emblem, Art.Flame, false, e + new Vector2(0, 0.02f), Vector2.one * 0.44f));
                p.Add(new Part(H, Role.EmblemIn, Art.Flame, false, e + new Vector2(0, -0.04f), Vector2.one * 0.24f));
                break;
            case 2: // slime cap dripping over the hull + bubbles
                p.Add(new Part(H, Role.Outline, Art.Drips, false, new Vector2(0, 0.82f), new Vector2(1.1f, 0.5f)));
                p.Add(new Part(H, Role.Slime, Art.Drips, false, new Vector2(0, 0.84f), new Vector2(1.0f, 0.42f)));
                p.Add(new Part(H, Role.Gloss, C, false, new Vector2(-0.3f, 0.96f), new Vector2(0.22f, 0.07f)));
                p.Add(new Part(H, Role.Slime, C, false, new Vector2(0.22f, 0.5f), Vector2.one * 0.13f));
                p.Add(new Part(H, Role.Slime, C, false, new Vector2(-0.12f, 0.43f), Vector2.one * 0.08f));
                break;
            case 3: // crown
                p.Add(new Part(H, Role.Outline, Art.Crown, false, e, Vector2.one * 0.6f));
                p.Add(new Part(H, Role.Emblem, Art.Crown, false, e, Vector2.one * 0.48f));
                break;
            default: // star
                p.Add(new Part(H, Role.Outline, Art.Star5, false, e, Vector2.one * 0.54f));
                p.Add(new Part(H, Role.Emblem, Art.Star5, false, e, Vector2.one * 0.42f));
                break;
        }
        return p;
    }

    public static Color ColorOf(Role r, Meta.SkinDef s)
    {
        switch (r)
        {
            case Role.Outline: return Ink;
            case Role.Body: return s.Body;
            case Role.BodyHi: return Color.Lerp(s.Body, Color.white, 0.3f);
            case Role.BodyShade: return Color.Lerp(s.Body, Ink, 0.28f);
            case Role.Accent: return s.Accent;
            case Role.Barrel: return s.Barrel;
            case Role.BarrelDark: return Color.Lerp(s.Barrel, Ink, 0.45f);
            case Role.BarrelLip: return Color.Lerp(s.Barrel, Color.white, 0.35f);
            case Role.Hole: return Art.Hex("120A2E");
            case Role.Wheel: return Art.Hex("3B2C7E");
            case Role.WheelHi: return Art.Hex("5442A8");
            case Role.Hub: return Art.Hex("241A5C");
            case Role.HubDot: return Art.Hex("9C8CFF");
            case Role.Gloss: return new Color(1, 1, 1, 0.45f);
            case Role.Slime: return s.Accent;
            case Role.Emblem:
                switch (s.Emblem) { case 1: return Art.Hex("FFB02E"); case 3: return Art.Hex("FFF3C4"); default: return Art.Hex("FFD84A"); }
            case Role.EmblemIn: return Art.Hex("FFF07A");
        }
        return Color.white;
    }

    public class World
    {
        public Transform Barrel, WheelL, WheelR;
        public SpriteRenderer Hull, Tube, Lip;
        public readonly List<GameObject> Roots = new List<GameObject>();
    }

    // builds the world cannon under `root`; order = base sorting order
    public static World BuildWorld(Transform root, Meta.SkinDef s, int order)
    {
        var w = new World();
        var groups = new Dictionary<Grp, Transform>();
        foreach (Grp g in System.Enum.GetValues(typeof(Grp)))
        {
            var t = new GameObject(g.ToString()).transform;
            t.SetParent(root, false);
            t.localPosition = Pivot(g);
            groups[g] = t;
            w.Roots.Add(t.gameObject);
        }
        w.Barrel = groups[Grp.Barrel]; w.WheelL = groups[Grp.WheelL]; w.WheelR = groups[Grp.WheelR];
        var parts = Parts(s);
        for (int i = 0; i < parts.Count; i++)
        {
            var q = parts[i];
            var sr = Art.SR(q.R.ToString(), q.S, ColorOf(q.R, s), order + i, groups[q.G]);
            sr.transform.localPosition = q.Pos - Pivot(q.G);
            sr.transform.localRotation = Quaternion.Euler(0, 0, q.Rot);
            if (q.Sliced) { sr.drawMode = SpriteDrawMode.Sliced; sr.size = q.Size; }
            else
            {
                var b = q.S.bounds.size;
                sr.transform.localScale = new Vector3(q.Size.x / b.x, q.Size.y / b.y, 1);
            }
            if (q.Tag == "hull") w.Hull = sr;
            else if (q.Tag == "tube") w.Tube = sr;
            else if (q.Tag == "lip") w.Lip = sr;
        }
        return w;
    }

    // builds a UI preview inside `root` (centre = middle of the cannon), `scale` = UI px per world unit
    public static void BuildUI(RectTransform root, Meta.SkinDef s, float scale)
    {
        for (int i = root.childCount - 1; i >= 0; i--) Object.Destroy(root.GetChild(i).gameObject);
        var parts = Parts(s);
        var centre = new Vector2(0, 0.85f); // vertical middle of the drawing
        foreach (var q in parts)
        {
            var go = new GameObject(q.R.ToString(), typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(root, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = (q.Pos - centre) * scale;
            rt.sizeDelta = q.Size * scale;
            rt.localRotation = Quaternion.Euler(0, 0, q.Rot);
            var img = go.AddComponent<Image>();
            img.sprite = q.S;
            img.color = ColorOf(q.R, s);
            img.raycastTarget = false;
            if (q.Sliced) { img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 100f / scale; }
        }
    }
}

using UnityEngine;

// All visuals are generated procedurally at startup: no external art.
public static class Art
{
    public static Sprite Circle, Ball, Ring, Glow, Rounded, RoundedSmall, Pixel, Coin, Heart, Capsule, Bg, Shine, Star;
    public static Sprite Star5, Flame, Crown, Drips; // cannon emblems
    public static Sprite Blade; // spinning saw for the blades skill

    public static readonly Color Navy = Hex("1B1640");
    public static readonly Color Ink = Hex("2A2160");
    public static readonly Color Gold = Hex("FFC93C");
    public static readonly Color Green = Hex("2ED47A");
    public static readonly Color Red = Hex("FF4D6D");
    public static readonly Color Blue = Hex("3D8BFF");
    public static readonly Color Purple = Hex("8E5CFF");

    static readonly Color[] ValueColors =
    {
        Hex("4FC3F7"), // 2
        Hex("37D6A0"), // 4
        Hex("FFD54F"), // 8
        Hex("FF9F43"), // 16
        Hex("FF5E62"), // 32
        Hex("F368E0"), // 64
        Hex("9B6BFF"), // 128
        Hex("5F7CFF"), // 256
        Hex("00D2D3"), // 512
        Hex("FFC312"), // 1024
    };

    public static Color ForValue(int v)
    {
        int i = Mathf.Clamp(Log2(v) - 1, 0, ValueColors.Length - 1);
        return ValueColors[i];
    }

    public static int Log2(int v) { int n = 0; while (v > 1) { v >>= 1; n++; } return n; }

    public static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }

    public static void Init()
    {
        if (Circle != null) return;
        Circle = Make(128, (x, y) => new Color(1, 1, 1, Disc(x, y, 1f)), 128);
        Ball = Make(256, (x, y) =>
        {
            float a = Disc(x, y, 1f);
            // soft shading: lighter top-left, darker bottom-right
            float shade = Mathf.Clamp01(0.82f + 0.25f * (-x * 0.5f + y * 0.7f));
            float rim = Mathf.SmoothStep(0.80f, 1f, Mathf.Sqrt(x * x + y * y)) * 0.25f;
            float s = shade - rim;
            return new Color(s, s, s, a);
        }, 256);
        Ring = Make(256, (x, y) =>
        {
            float d = Mathf.Sqrt(x * x + y * y);
            float a = Mathf.Clamp01((1f - d) * 40f) * Mathf.Clamp01((d - 0.82f) * 40f);
            return new Color(1, 1, 1, a);
        }, 256);
        Glow = Make(128, (x, y) =>
        {
            float d = Mathf.Sqrt(x * x + y * y);
            float a = Mathf.Pow(Mathf.Clamp01(1f - d), 2f);
            return new Color(1, 1, 1, a);
        }, 128);
        Shine = Make(64, (x, y) =>
        {
            float d = Mathf.Sqrt(x * x * 1.0f + y * y * 2.2f);
            return new Color(1, 1, 1, Mathf.Clamp01((1f - d) * 3f) * 0.9f);
        }, 64);
        Star = Make(64, (x, y) =>
        {
            float ax = Mathf.Abs(x), ay = Mathf.Abs(y);
            float a = Mathf.Clamp01(1f - (ax * ay * 18f + Mathf.Sqrt(x * x + y * y) * 0.9f));
            return new Color(1, 1, 1, a);
        }, 64);
        Pixel = Make(4, (x, y) => Color.white, 4);
        Capsule = Make(32, 96, (x, y) =>
        {
            // x in [-1,1], y in [-1,1] across a 32x96 texture
            float px = x * 16f, py = y * 48f;
            float cy = Mathf.Clamp(py, -32f, 32f);
            float d = Mathf.Sqrt(px * px + (py - cy) * (py - cy));
            float a = Mathf.Clamp01(16f - d);
            return new Color(1, 1, 1, a);
        }, 96);
        Coin = Make(128, (x, y) =>
        {
            float d = Mathf.Sqrt(x * x + y * y);
            float a = Mathf.Clamp01((1f - d) * 64f);
            Color outer = Hex("E89A12"), inner = Hex("FFD84A"), hi = Hex("FFF3B0");
            Color c = d > 0.78f ? outer : (d > 0.66f ? Hex("FFB627") : inner);
            if (d < 0.66f && (x * 0.6f - y) < -0.35f) c = Color.Lerp(c, hi, 0.0f);
            // engraved bar in the middle
            if (d < 0.66f && Mathf.Abs(x) < 0.12f && Mathf.Abs(y) < 0.38f) c = Hex("F0A21A");
            if (d < 0.6f && x < -0.15f && y > 0.15f) c = Color.Lerp(c, hi, 0.45f);
            c.a = a;
            return c;
        }, 128);
        Heart = Make(128, (x, y) =>
        {
            // two discs + a 45-degree square
            float d1 = Mathf.Sqrt((x + 0.45f) * (x + 0.45f) + (y - 0.3f) * (y - 0.3f)) - 0.47f;
            float d2 = Mathf.Sqrt((x - 0.45f) * (x - 0.45f) + (y - 0.3f) * (y - 0.3f)) - 0.47f;
            float d3 = (Mathf.Abs(x) + Mathf.Abs(y + 0.12f)) * 0.7071f - 0.62f;
            if (y > 0.3f) d3 = 1f;
            float d = Mathf.Min(d1, Mathf.Min(d2, d3));
            float a = Mathf.Clamp01(-d * 64f);
            return new Color(1, 1, 1, a);
        }, 128);
        // glossy heart cut out of the reference art (Resources/Art/heart.png); procedural one is the fallback
        var heartArt = Resources.Load<Sprite>("Art/heart");
        if (heartArt) Heart = heartArt;
        Star5 = MakeSS(128, (x, y) => SdStar5(x, y + 0.05f, 0.84f, 0.45f) - 0.07f < 0f);
        Flame = MakeSS(128, (x, y) =>
        {
            if (y < -0.35f) return x * x + (y + 0.35f) * (y + 0.35f) < 0.55f * 0.55f;
            float t = (y + 0.35f) / 1.25f;
            if (t > 1f) return false;
            float xs = x - 0.2f * t * t;                       // tip leans right
            float w = 0.55f * Mathf.Pow(1f - t, 0.9f) * (1f + 0.12f * Mathf.Sin(t * 10f));
            return Mathf.Abs(xs) < w;
        });
        Crown = MakeSS(128, (x, y) =>
        {
            if (y > -0.6f && y < -0.12f && Mathf.Abs(x) < 0.78f) return true; // band
            float[] cx = { -0.58f, 0f, 0.58f }, top = { 0.42f, 0.62f, 0.42f };
            for (int i = 0; i < 3; i++)
            {
                float t = (y + 0.15f) / (top[i] + 0.15f);
                if (t >= 0f && t <= 1f && Mathf.Abs(x - cx[i]) < 0.3f * (1f - t)) return true;
                if ((x - cx[i]) * (x - cx[i]) + (y - top[i]) * (y - top[i]) < 0.12f * 0.12f) return true; // tip balls
            }
            return false;
        });
        Drips = MakeSS(128, (x, y) =>
        {
            // slime cap with three drips; drawn stretched (wide and flat)
            if (Mathf.Abs(x) < 0.97f && y < 0.95f && y > 0.1f + 0.08f * Mathf.Sin(x * 9f)) return true;
            float[] cx = { -0.55f, 0.05f, 0.55f }, end = { -0.45f, -0.75f, -0.3f };
            const float hw = 0.12f;
            for (int i = 0; i < 3; i++)
            {
                if (Mathf.Abs(x - cx[i]) < hw && y > end[i] && y < 0.3f) return true;
                float dx = (x - cx[i]) / hw, dy = (y - end[i]) / (hw * 2.3f);
                if (dx * dx + dy * dy < 1f) return true;
            }
            return false;
        });
        Blade = MakeSS(128, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r < 0.14f) return false;                                 // hub hole
            float a = Mathf.Atan2(y, x) / (2f * Mathf.PI) + 0.5f;        // 0..1
            float t = Mathf.Repeat(a * 4f, 1f);                          // 4 hooked teeth
            float edge = 0.38f + 0.58f * Mathf.Pow(1f - t, 1.6f);
            return r < edge;
        });
        var bladeArt = Resources.Load<Sprite>("Art/blade_world"); // painted saw from the user's image
        if (bladeArt) Blade = bladeArt;
        Bg = MakeBg();
        Rounded = MakeRounded(96, 36);
        RoundedSmall = MakeRounded(48, 16);
    }

    // anti-aliased mask from an inside/outside test (4x4 supersampling)
    static Sprite MakeSS(int size, System.Func<float, float, bool> inside)
    {
        float px = 2f / size;
        return Make(size, (x, y) =>
        {
            int c = 0;
            for (int sy = 0; sy < 4; sy++)
                for (int sx = 0; sx < 4; sx++)
                    if (inside(x + (sx - 1.5f) * px * 0.25f, y + (sy - 1.5f) * px * 0.25f)) c++;
            return new Color(1, 1, 1, c / 16f);
        }, size);
    }

    // signed distance to a 5-point star (Inigo Quilez)
    static float SdStar5(float x, float y, float r, float rf)
    {
        const float k1x = 0.809016994f, k1y = -0.587785252f;
        const float k2x = -k1x, k2y = k1y;
        x = Mathf.Abs(x);
        float d1 = Mathf.Max(k1x * x + k1y * y, 0f); x -= 2f * d1 * k1x; y -= 2f * d1 * k1y;
        float d2 = Mathf.Max(k2x * x + k2y * y, 0f); x -= 2f * d2 * k2x; y -= 2f * d2 * k2y;
        x = Mathf.Abs(x);
        y -= r;
        float bax = rf * -k1y, bay = rf * k1x - 1f;
        float h = Mathf.Clamp((x * bax + y * bay) / (bax * bax + bay * bay), 0f, r);
        float dx = x - bax * h, dy = y - bay * h;
        return Mathf.Sqrt(dx * dx + dy * dy) * Mathf.Sign(y * bax - x * bay);
    }

    static float Disc(float x, float y, float r)
    {
        float d = Mathf.Sqrt(x * x + y * y);
        return Mathf.Clamp01((r - d) * 64f);
    }

    delegate Color Px(float x, float y);

    static Sprite Make(int size, Px f, float ppu) => Make(size, size, f, ppu);

    static Sprite Make(int w, int h, Px f, float ppu)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        t.wrapMode = TextureWrapMode.Clamp;
        t.filterMode = FilterMode.Bilinear;
        var px = new Color[w * h];
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                float x = (i + 0.5f) / w * 2f - 1f;
                float y = (j + 0.5f) / h * 2f - 1f;
                px[j * w + i] = f(x, y);
            }
        t.SetPixels(px);
        t.Apply(false, true);
        // ppu chosen so sprite height = 1 world unit (diameter 1)
        return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
    }

    static Sprite MakeRounded(int size, int radius)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        t.wrapMode = TextureWrapMode.Clamp;
        var px = new Color[size * size];
        for (int j = 0; j < size; j++)
            for (int i = 0; i < size; i++)
            {
                float cx = Mathf.Clamp(i + 0.5f, radius, size - radius);
                float cy = Mathf.Clamp(j + 0.5f, radius, size - radius);
                float dx = i + 0.5f - cx, dy = j + 0.5f - cy;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                px[j * size + i] = new Color(1, 1, 1, Mathf.Clamp01(radius - d));
            }
        t.SetPixels(px);
        t.Apply(false, true);
        return Sprite.Create(t, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
            SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
    }

    static Sprite MakeBg()
    {
        int w = 8, h = 256;
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        t.wrapMode = TextureWrapMode.Clamp;
        Color top = Hex("2B1E6B"), mid = Hex("3A2A8C"), bot = Hex("1A1440");
        for (int j = 0; j < h; j++)
        {
            float k = j / (float)(h - 1);
            Color c = k > 0.5f ? Color.Lerp(mid, top, (k - 0.5f) * 2f) : Color.Lerp(bot, mid, k * 2f);
            for (int i = 0; i < w; i++) t.SetPixel(i, j, c);
        }
        t.Apply(false, true);
        return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), h);
    }

    public static SpriteRenderer SR(string name, Sprite s, Color c, int order, Transform parent = null)
    {
        var go = new GameObject(name);
        if (parent) go.transform.SetParent(parent, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.color = c;
        sr.sortingOrder = order;
        return sr;
    }
}

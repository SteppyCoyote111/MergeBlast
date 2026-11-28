using UnityEngine;

// All visuals are generated procedurally at startup: no external art.
public static class Art
{
    public static Sprite Circle, Ball, Ring, Glow, Rounded, RoundedSmall, Pixel, Coin, Heart, Capsule, Bg, Shine, Star;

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
        Bg = MakeBg();
        Rounded = MakeRounded(96, 36);
        RoundedSmall = MakeRounded(48, 16);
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

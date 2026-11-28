using System;
using UnityEngine;

// Low-level procedural texture -> sprite generation.
public static class SpriteFactory
{
    // f(x, y) with x, y in [-1, 1]; ppu chosen so the sprite is 1 world unit tall
    public static Sprite Make(int size, Func<float, float, Color> f) => Make(size, size, f, size);

    public static Sprite Make(int w, int h, Func<float, float, Color> f, float ppu)
    {
        var t = NewTexture(w, h);
        var px = new Color[w * h];
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
                px[j * w + i] = f((i + 0.5f) / w * 2f - 1f, (j + 0.5f) / h * 2f - 1f);
        t.SetPixels(px);
        t.Apply(false, true);
        return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
    }

    // anti-aliased mask from an inside/outside test (4x4 supersampling)
    public static Sprite Mask(int size, Func<float, float, bool> inside)
    {
        float step = 2f / size * 0.25f;
        return Make(size, (x, y) =>
        {
            int c = 0;
            for (int sy = 0; sy < 4; sy++)
                for (int sx = 0; sx < 4; sx++)
                    if (inside(x + (sx - 1.5f) * step, y + (sy - 1.5f) * step)) c++;
            return new Color(1, 1, 1, c / 16f);
        });
    }

    // 9-sliced rounded rectangle for UI panels and buttons
    public static Sprite Rounded(int size, int radius)
    {
        var t = NewTexture(size, size);
        var px = new Color[size * size];
        for (int j = 0; j < size; j++)
            for (int i = 0; i < size; i++)
            {
                float dx = i + 0.5f - Mathf.Clamp(i + 0.5f, radius, size - radius);
                float dy = j + 0.5f - Mathf.Clamp(j + 0.5f, radius, size - radius);
                px[j * size + i] = new Color(1, 1, 1, Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy)));
            }
        t.SetPixels(px);
        t.Apply(false, true);
        return Sprite.Create(t, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
            SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
    }

    public static Sprite VerticalGradient(Color bottom, Color middle, Color top)
    {
        const int w = 8, h = 256;
        var t = NewTexture(w, h);
        for (int j = 0; j < h; j++)
        {
            float k = j / (float)(h - 1);
            var c = k > 0.5f ? Color.Lerp(middle, top, (k - 0.5f) * 2f) : Color.Lerp(bottom, middle, k * 2f);
            for (int i = 0; i < w; i++) t.SetPixel(i, j, c);
        }
        t.Apply(false, true);
        return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), h);
    }

    public static float Disc(float x, float y) => Mathf.Clamp01((1f - Mathf.Sqrt(x * x + y * y)) * 64f);

    // signed distance to a 5-point star (Inigo Quilez)
    public static float Star5Distance(float x, float y, float r, float rf)
    {
        const float k1x = 0.809016994f, k1y = -0.587785252f, k2x = -k1x, k2y = k1y;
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

    static Texture2D NewTexture(int w, int h)
    {
        return new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
    }
}

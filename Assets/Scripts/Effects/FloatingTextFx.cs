using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Pooled world-space labels that pop, rise and fade ("MERGE!", "+1 LIFE"...).
public class FloatingTextFx : MonoBehaviour
{
    class Label { public TextMeshPro Text; public float Life, MaxLife, Scale; public Vector3 Start; }

    readonly List<Label> _live = new List<Label>();
    readonly Stack<TextMeshPro> _pool = new Stack<TextMeshPro>();

    public void Show(Vector2 pos, string text, Color c, float scale, float life)
    {
        var t = _pool.Count > 0 ? _pool.Pop() : Create();
        t.gameObject.SetActive(true);
        t.text = text;
        t.color = c;
        t.transform.position = pos;
        _live.Add(new Label { Text = t, Life = life, MaxLife = life, Start = pos, Scale = scale });
    }

    public void Clear()
    {
        foreach (var l in _live) Recycle(l.Text);
        _live.Clear();
    }

    TextMeshPro Create()
    {
        var go = new GameObject("ft");
        go.transform.SetParent(transform, false);
        var t = go.AddComponent<TextMeshPro>();
        t.alignment = TextAlignmentOptions.Center;
        t.fontStyle = FontStyles.Bold;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.fontSize = 6f;
        if (Fonts.Outlined) t.fontSharedMaterial = Fonts.Outlined;
        t.GetComponent<MeshRenderer>().sortingOrder = 80;
        return t;
    }

    void Recycle(TextMeshPro t)
    {
        t.gameObject.SetActive(false);
        _pool.Push(t);
    }

    void Update()
    {
        if (GameTime.Paused) return;
        for (int i = _live.Count - 1; i >= 0; i--)
        {
            var l = _live[i];
            l.Life -= Time.unscaledDeltaTime;
            if (l.Life <= 0f) { Recycle(l.Text); _live.RemoveAt(i); continue; }

            float k = 1f - l.Life / l.MaxLife;
            l.Text.transform.position = l.Start + Vector3.up * (Ease.OutCubic(Mathf.Min(1f, k * 1.5f)) * 1.2f);
            float pop = k < 0.2f ? Ease.OutBack(k / 0.2f) : 1f;
            l.Text.transform.localScale = Vector3.one * l.Scale * pop;
            var c = l.Text.color;
            c.a = k > 0.7f ? 1f - (k - 0.7f) / 0.3f : 1f;
            l.Text.color = c;
        }
    }
}

using TMPro;
using UnityEngine;

// Small reusable UI animations.
public static class UiAnim
{
    // horizontal "no" shake
    public static void ShakeNo(RectTransform rt)
    {
        var p0 = rt.anchoredPosition;
        Tween.Run(0.3f, k => rt.anchoredPosition = p0 + Vector2.right * Mathf.Sin(k * 40f) * 14f * (1 - k), null, () => rt.anchoredPosition = p0);
    }

    public static void CountUp(TextMeshProUGUI text, int target, float dur, float delay, string zeroText = null)
    {
        Tween.Run(dur, k =>
        {
            if (text) text.text = target == 0 && zeroText != null ? zeroText : Mathf.RoundToInt(target * k).ToString();
        }, Ease.OutCubic, () => Tween.Punch(text.transform, 0.3f, 0.2f), delay);
    }

    // "MERGE" with every letter in a ball colour
    public static string Rainbow(string s)
    {
        int[] values = { 2, 8, 16, 32, 64 };
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < s.Length; i++)
            sb.Append("<color=#").Append(ColorUtility.ToHtmlStringRGB(Palette.ForValue(values[i % values.Length]))).Append('>').Append(s[i]).Append("</color>");
        return sb.ToString();
    }
}

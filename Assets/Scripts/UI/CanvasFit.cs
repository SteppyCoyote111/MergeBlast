using UnityEngine;
using UnityEngine.UI;

// Keeps the 1080x1920 layout on screen for any aspect: phones taller than 9:16 fit the width,
// wider screens (tablets, 3:4) fit the height. Also tracks the safe area (notches) when the screen changes.
[RequireComponent(typeof(CanvasScaler))]
public class CanvasFit : MonoBehaviour
{
    public static readonly Vector2 Reference = new Vector2(1080, 1920);

    public RectTransform SafeArea;

    CanvasScaler _scaler;
    Vector2Int _screen;
    Rect _safe;

    void Awake()
    {
        _scaler = GetComponent<CanvasScaler>();
        Apply();
    }

    void Update()
    {
        if (_screen.x != Screen.width || _screen.y != Screen.height || _safe != Screen.safeArea) Apply();
    }

    void Apply()
    {
        _screen = new Vector2Int(Screen.width, Screen.height);
        _safe = Screen.safeArea;
        float aspect = Screen.width / (float)Mathf.Max(1, Screen.height);
        _scaler.matchWidthOrHeight = aspect > Reference.x / Reference.y ? 1f : 0f;
        if (!SafeArea || Screen.width <= 0 || Screen.height <= 0) return;
        SafeArea.anchorMin = new Vector2(_safe.xMin / Screen.width, _safe.yMin / Screen.height);
        SafeArea.anchorMax = new Vector2(_safe.xMax / Screen.width, _safe.yMax / Screen.height);
    }
}

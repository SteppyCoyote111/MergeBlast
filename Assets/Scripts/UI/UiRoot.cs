using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Creates the canvas (camera space so screenshots include UI), event system and safe-area root.
public static class UiRoot
{
    public static RectTransform Create(Camera cam)
    {
        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }

        var go = new GameObject("Canvas");
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 5f;
        canvas.sortingOrder = 1000;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = CanvasFit.Reference;
        go.AddComponent<GraphicRaycaster>();

        var safe = Ui.Stretch(go.transform, "SafeArea");
        go.AddComponent<CanvasFit>().SafeArea = safe; // width/height match + safe area, re-applied on resize
        return safe;
    }
}

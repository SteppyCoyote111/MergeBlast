using UnityEngine;

// Orthographic camera that always shows at least 20 units of height and 10 units of width:
// tall phones (20:9 and up) zoom out a little so the play field never gets cramped.
[RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    const float MinHalfHeight = 10f, MinHalfWidth = 5f;

    Camera _cam;
    float _aspect = -1f;

    void Awake()
    {
        _cam = GetComponent<Camera>();
        _cam.orthographic = true;
        Apply();
    }

    void Update()
    {
        if (!Mathf.Approximately(_aspect, _cam.aspect)) Apply();
    }

    void Apply()
    {
        _aspect = _cam.aspect;
        _cam.orthographicSize = Mathf.Max(MinHalfHeight, MinHalfWidth / Mathf.Max(0.01f, _aspect));
    }
}

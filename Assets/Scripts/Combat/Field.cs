using UnityEngine;

// Playfield bounds in world units, derived from the camera (portrait, any aspect).
public class Field
{
    readonly Camera _cam;

    public float HalfWidth { get; private set; }
    public float Top { get; private set; }
    public float Ground { get; private set; }

    public Field(Camera cam)
    {
        _cam = cam;
        Refresh();
    }

    public void Refresh()
    {
        HalfWidth = _cam.orthographicSize * _cam.aspect;
        Top = _cam.orthographicSize;
        Ground = -_cam.orthographicSize + 1.7f;
    }

    public float ScreenToWorldX(Vector2 screen) => _cam.ScreenToWorldPoint(screen).x;
}

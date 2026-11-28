using UnityEngine;
using UnityEngine.InputSystem;

// Hold & drag anywhere to steer the cannon (relative drag) and shoot. Debug autopilot aims by itself.
public class CannonInput
{
    const float DragGain = 1.25f;
    const float TopStrip = 0.86f; // presses starting on the top HUD strip (pause button) are ignored

    readonly Field _field;
    readonly Cannon _cannon;
    readonly BallRegistry _balls;
    bool _pressed, _blocked;
    float _grabPointer, _grabCannon;

    public bool Firing { get; private set; }
    public bool Touched { get; private set; }

    public CannonInput(Field field, Cannon cannon, BallRegistry balls)
    {
        _field = field;
        _cannon = cannon;
        _balls = balls;
    }

    public void Reset() { Release(); Touched = false; }
    public void Release() { _pressed = false; Firing = false; }

    // after un-pausing, the finger that pressed "resume" must lift before steering again
    public void BlockUntilRelease() { Release(); _blocked = true; }

    public void Read()
    {
        if (BattleDebug.AutoPlay) { AutoAim(); return; }

        var p = Pointer.current;
        bool raw = p != null && p.press.isPressed;
        if (!raw) _blocked = false;
        else if (!_pressed && p.position.ReadValue().y > Screen.height * TopStrip) _blocked = true;

        Firing = raw && !_blocked;
        if (Firing) Drag(_field.ScreenToWorldX(p.position.ReadValue()));
        _pressed = Firing;
    }

    void Drag(float pointerX)
    {
        if (!_pressed) { _grabPointer = pointerX; _grabCannon = _cannon.X; Touched = true; }
        float target = _grabCannon + (pointerX - _grabPointer) * DragGain;
        _cannon.SetTarget(target);
        // re-anchor at the edges so reversing direction responds instantly
        if (Mathf.Abs(target) >= _cannon.Edge) { _grabPointer = pointerX; _grabCannon = Mathf.Clamp(target, -_cannon.Edge, _cannon.Edge); }
    }

    void AutoAim()
    {
        var best = _balls.Lowest(_field.Top - 1f);
        _cannon.SetTarget(best != null ? best.Pos.x + best.Vel.x * 0.3f : 0f);
        Firing = Touched = _pressed = true;
    }
}

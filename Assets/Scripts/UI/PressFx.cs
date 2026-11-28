using UnityEngine;
using UnityEngine.EventSystems;

// Squash on press, bounce on release; optional idle pulse to invite a tap.
public class PressFx : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public RectTransform Body;
    public bool Pulse;

    float _target = 1f, _scale = 1f, _t;

    public void OnPointerDown(PointerEventData e) => _target = 0.9f;
    public void OnPointerUp(PointerEventData e) { _target = 1f; _scale = 0.85f; }
    public void OnPointerExit(PointerEventData e) => _target = 1f;

    void Update()
    {
        _t += Time.unscaledDeltaTime;
        _scale = Mathf.Lerp(_scale, _target, 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime));
        float pulse = Pulse && _target >= 1f ? 1f + 0.04f * Mathf.Sin(_t * 5f) : 1f;
        if (Body) Body.localScale = new Vector3(_scale * pulse, _scale * pulse, 1f);
    }
}

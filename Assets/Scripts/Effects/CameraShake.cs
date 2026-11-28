using UnityEngine;

// Decaying random camera offset.
public class CameraShake : MonoBehaviour
{
    Transform _cam;
    Vector3 _base;
    float _amount, _peak;

    void Awake()
    {
        _cam = Camera.main.transform;
        _base = _cam.position;
    }

    public void Add(float amount)
    {
        _amount = Mathf.Max(_amount, amount);
        _peak = Mathf.Max(_peak, amount);
    }

    void Update()
    {
        if (GameTime.Paused) return;
        if (_amount > 0.001f)
        {
            _amount = Mathf.MoveTowards(_amount, 0f, Time.unscaledDeltaTime * Mathf.Max(1.5f, _peak * 3f));
            _cam.position = _base + (Vector3)(Random.insideUnitCircle * _amount);
        }
        else
        {
            _peak = 0f;
            _cam.position = _base;
        }
    }
}

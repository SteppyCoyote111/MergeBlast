using UnityEngine;

// Gentle idle sway + breathing for the logo.
public class Bob : MonoBehaviour
{
    float _t;

    void Update()
    {
        _t += Time.unscaledDeltaTime;
        transform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(_t * 1.6f) * 2.5f);
        float s = transform.localScale.x;
        if (s > 0.99f) transform.localScale = Vector3.one * (1f + 0.025f * Mathf.Sin(_t * 3f)); // don't fight the pop-in tween
    }
}

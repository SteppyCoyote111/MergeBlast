using UnityEngine;

// Constantly rotates a UI element (the saw icon).
public class Spin : MonoBehaviour
{
    public float Speed = -240f;

    void Update() => transform.Rotate(0, 0, Speed * Time.unscaledDeltaTime);
}

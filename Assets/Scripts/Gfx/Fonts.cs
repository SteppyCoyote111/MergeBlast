using UnityEngine;

// Shared TextMeshPro materials.
public static class Fonts
{
    static Material _outlined;
    public static Material Outlined => _outlined ? _outlined : (_outlined = Resources.Load<Material>("TextOutlined"));
}

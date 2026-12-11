using UnityEngine;

[ExecuteAlways]
public class CameraFit : MonoBehaviour
{
    public float halfWidth = 5.45f, halfHeight = 5.35f;
    // Fit both the full frame and the world-space HUD on narrow screens.
    void LateUpdate()
    {
        Camera cam = GetComponent<Camera>();
        cam.orthographicSize = Mathf.Max(halfHeight, halfWidth / cam.aspect);
    }
}



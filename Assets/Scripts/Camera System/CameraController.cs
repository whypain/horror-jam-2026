using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField, Range(0.01f, 0.15f)] private float edgeZone = 0.15f;
    [SerializeField] private Vector2 maxOffset = new Vector2(0.5f, 0.3f);
    [SerializeField] private float smoothTime = 0.15f;

    private Vector3 centerPos;
    private Vector2 leanDir;
    private Vector3 velocity;

    private void Awake()
    {
        centerPos = cam.transform.position;
    }

    private void LateUpdate()
    {
        OnEdge();
    }

    private void OnEdge()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
        {
            leanDir = Vector2.zero;
        }
        else
        {
            Vector2 pos = mouse.position.ReadValue();
            float nx = Mathf.Clamp01(pos.x / Screen.width);
            float ny = Mathf.Clamp01(pos.y / Screen.height);
            leanDir = new Vector2(EdgeAxis(nx, edgeZone), EdgeAxis(ny, edgeZone));
        }
        CamTilt();
    }

    private void CamTilt()
    {
        Vector3 target = centerPos + new Vector3(leanDir.x * maxOffset.x, leanDir.y * maxOffset.y, 0f);
        cam.transform.position = Vector3.SmoothDamp(cam.transform.position, target, ref velocity, smoothTime);
    }

    private static float EdgeAxis(float n, float zone)
    {
        if (n < zone) return -(zone - n) / zone;
        if (n > 1f - zone) return (n - (1f - zone)) / zone;

        return 0f;
    }
}

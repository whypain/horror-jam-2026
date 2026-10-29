using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField, Range(0.01f, 0.5f)] private float edgeZone = 0.15f;
    [SerializeField] private Vector2 leanStrength = new Vector2(0.5f, 0.3f);
    [SerializeField] private Vector2 maxOffsetPos;
    [SerializeField] private Vector2 maxOffsetNeg;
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
        leanDir.x = Mathf.Clamp(leanDir.x * leanStrength.x, maxOffsetNeg.x, maxOffsetPos.x);
        leanDir.y = Mathf.Clamp(leanDir.y * leanStrength.y, maxOffsetNeg.y, maxOffsetPos.y);

        Vector3 target = centerPos + new Vector3(leanDir.x, leanDir.y, 0f);
        cam.transform.position = Vector3.SmoothDamp(cam.transform.position, target, ref velocity, smoothTime);
    }

    private static float EdgeAxis(float n, float zone)
    {
        if (n < zone) return -(zone - n) / zone;
        if (n > 1f - zone) return (n - (1f - zone)) / zone;

        return 0f;
    }
}

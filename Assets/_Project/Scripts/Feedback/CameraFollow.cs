using UnityEngine;

// "CameraRig" objesindedir; oyuncuyu yumuşakça izler ve nişan yönüne doğru hafifçe kayar (ileriyi görebilmek için).
// Harita sınırlarının dışını göstermez. Sarsıntı ayrı scriptte ve child kamerada -> ikisi birbirini bozmaz.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private PlayerAim aim;
    [SerializeField] private Camera cam;
    [SerializeField] private float smoothTime = 0.18f;
    [SerializeField] private float lookAhead = 1.5f;
    [SerializeField] private float edgePadding = 0.6f;

    private Vector3 velocity;
    private Vector2 lookOffset;
    private Rect bounds;
    private bool hasBounds;

    public void SetBounds(Rect levelBounds)
    {
        bounds = levelBounds;
        hasBounds = true;
    }

    private void Start()
    {
        if (target != null) transform.position = Clamp(target.position); // ilk karede oyuncunun üstünde başla
    }

    private void LateUpdate()
    {
        if (target == null) return;
        Vector2 wantedOffset = Vector2.zero;
        if (aim != null && GameStateManager.IsPlaying)
            wantedOffset = Vector2.ClampMagnitude((aim.AimPoint - (Vector2)target.position) * 0.25f, lookAhead);
        lookOffset = Vector2.Lerp(lookOffset, wantedOffset, 1f - Mathf.Exp(-5f * Time.deltaTime)); // kare hızından bağımsız
        transform.position = Vector3.SmoothDamp(transform.position, Clamp((Vector2)target.position + lookOffset), ref velocity, smoothTime);
    }

    private Vector3 Clamp(Vector2 p)
    {
        if (hasBounds && cam != null)
        {
            float h = cam.orthographicSize - edgePadding, w = cam.orthographicSize * cam.aspect - edgePadding;
            p.x = bounds.width > w * 2f ? Mathf.Clamp(p.x, bounds.xMin + w, bounds.xMax - w) : bounds.center.x;
            p.y = bounds.height > h * 2f ? Mathf.Clamp(p.y, bounds.yMin + h, bounds.yMax - h) : bounds.center.y;
        }
        return new Vector3(p.x, p.y, transform.position.z);
    }
}

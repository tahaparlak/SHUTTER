using UnityEngine;

// Mouse pozisyonuna göre nişan yönünü hesaplar ve "AimPivot" child'ını döndürür.
// Flaş yönü buradan okunur.
public class PlayerAim : MonoBehaviour
{
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private Transform aimPivot;     // +X ekseni bakış yönü
    [SerializeField] private Transform flashOrigin;  // flaşın çıktığı nokta (lens)

    private Camera cam;

    public Vector2 AimDirection { get; private set; } = Vector2.right;
    public Vector2 FlashOriginPosition => flashOrigin != null ? (Vector2)flashOrigin.position : (Vector2)transform.position;

    private void Awake()
    {
        cam = Camera.main;
    }

    private void Update()
    {
        if (!GameStateManager.IsPlaying || cam == null) return;

        Vector2 mouseWorld = cam.ScreenToWorldPoint(input.PointerScreenPosition);
        Vector2 dir = mouseWorld - (Vector2)transform.position;
        if (dir.sqrMagnitude < 0.01f) return;

        AimDirection = dir.normalized;
        float angle = Mathf.Atan2(AimDirection.y, AimDirection.x) * Mathf.Rad2Deg;
        aimPivot.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}

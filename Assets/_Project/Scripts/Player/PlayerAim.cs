using UnityEngine;

// Nişan yönünü hesaplar (fare imleci veya sağ çubuk); "AimPivot" child'ını ve eldeki makineyi döndürür.
public class PlayerAim : MonoBehaviour
{
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private Transform aimPivot;            // +X ekseni bakış yönü (ışıklar ve flaş huzmesi)
    [SerializeField] private SpriteRenderer cameraSprite;   // oyuncunun elindeki fotoğraf makinesi
    [SerializeField] private Vector2 handCenter = new Vector2(0f, 0.74f);
    [SerializeField] private Vector2 handReach = new Vector2(0.3f, 0.15f); // üstten bakışta daire, basık bir elips görünür
    [SerializeField] private float gamepadAimDistance = 4f;

    private Camera cam;
    private Vector2 aimPoint;

    public Vector2 AimDirection { get; private set; } = Vector2.right;
    public Vector2 AimPoint => aimPoint; // dünyada nişan alınan nokta (para atışı ve imleç için)

    private void Awake() => cam = Camera.main;

    private void Update()
    {
        if (!GameStateManager.IsPlaying || cam == null) return;

        Vector2 position = transform.position;
        if (input.UsingGamepad)
        {
            Vector2 stick = input.AimStick;
            if (stick.sqrMagnitude < 0.09f) stick = input.Move;  // sağ çubuk boşsa yürüdüğün yöne bak
            if (stick.sqrMagnitude > 0.09f) SetDirection(stick);
            aimPoint = position + AimDirection * gamepadAimDistance;
        }
        else
        {
            aimPoint = cam.ScreenToWorldPoint(input.PointerScreenPosition);
            SetDirection(aimPoint - position);
        }
    }

    public void SetDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.01f) return;
        AimDirection = direction.normalized;
        Quaternion rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(AimDirection.y, AimDirection.x) * Mathf.Rad2Deg);
        aimPivot.rotation = rotation;
        if (cameraSprite == null) return;
        cameraSprite.transform.localPosition = handCenter + AimDirection * handReach;
        cameraSprite.transform.localRotation = rotation;
        cameraSprite.flipY = AimDirection.x < 0f;                      // sola bakarken makine ters durmasın
        cameraSprite.sortingOrder = AimDirection.y > 0.5f ? -1 : 1;    // yukarı bakarken gövdenin arkasında
    }
}

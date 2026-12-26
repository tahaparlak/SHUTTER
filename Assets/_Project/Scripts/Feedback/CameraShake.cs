using UnityEngine;

// Kamera sarsıntısı ("travma" yöntemi): olaylar travma ekler, sarsıntı travmanın karesiyle büyür ve zamanla söner.
// Rastgele zıplama yerine Perlin gürültüsü kullanır -> sert ama göz yormayan titreşim. Ayarlardan kapatılabilir.
public class CameraShake : MonoBehaviour
{
    [SerializeField] private FlashCamera flashCamera;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerAim aim;
    [SerializeField] private Camera cam;
    [SerializeField] private float maxOffset = 0.45f;
    [SerializeField] private float maxAngle = 2.2f;
    [SerializeField] private float decay = 1.9f;

    private float trauma, zoomPunch, baseSize;
    private Vector2 recoil;

    private void Awake() => baseSize = cam.orthographicSize;

    private void OnEnable()
    {
        flashCamera.OnFlashFired += OnFlash;
        playerHealth.OnDamaged += OnDamage;
    }

    private void OnDisable()
    {
        flashCamera.OnFlashFired -= OnFlash;
        playerHealth.OnDamaged -= OnDamage;
    }

    private void OnFlash()
    {
        AddTrauma(0.3f);
        recoil = -aim.AimDirection * 0.28f; // makine geri teper
        zoomPunch = 0.35f;
    }

    private void OnDamage()
    {
        AddTrauma(0.75f);
        HitStop.Do(playerHealth.IsDead ? 0.22f : 0.07f);
    }

    public void AddTrauma(float amount) => trauma = Mathf.Clamp01(trauma + amount);

    private void LateUpdate()
    {
        float dt = Time.unscaledDeltaTime;
        trauma = Mathf.MoveTowards(trauma, 0f, decay * dt);
        recoil = Vector2.Lerp(recoil, Vector2.zero, 1f - Mathf.Exp(-14f * dt));
        zoomPunch = Mathf.Lerp(zoomPunch, 0f, 1f - Mathf.Exp(-9f * dt));

        float power = GameSettings.ScreenShake ? trauma * trauma : 0f;
        float t = Time.unscaledTime * 22f;
        Vector2 offset = new Vector2(Mathf.PerlinNoise(t, 0f) - 0.5f, Mathf.PerlinNoise(0f, t) - 0.5f) * (2f * maxOffset * power);
        if (GameSettings.ScreenShake) offset += recoil;
        transform.localPosition = offset;
        transform.localRotation = Quaternion.Euler(0f, 0f, (Mathf.PerlinNoise(t, t) - 0.5f) * 2f * maxAngle * power);
        cam.orthographicSize = baseSize - zoomPunch;
    }
}

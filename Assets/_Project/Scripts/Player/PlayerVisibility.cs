using UnityEngine;

// Oyuncunun ne kadar "göze battığını" hesaplar: ışık + sessiz yürüyüş + az önce patlayan flaş.
// Düşmanların fark etme hızı ve HUD'daki göz simgesi bu değeri okur.
public class PlayerVisibility : MonoBehaviour
{
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private FlashCamera flashCamera;
    [SerializeField] private LayerMask wallMask;
    [SerializeField] private float sneakMultiplier = 0.6f;
    [SerializeField] private float flashRevealTime = 0.7f;

    private const float RefreshInterval = 0.1f; // her karede hesaplamaya gerek yok
    private float refreshTimer, flashTimer, exposure = LightExposure.Ambient;

    public float Visibility { get; private set; }

    private void OnEnable() => flashCamera.OnFlashFired += HandleFlash;
    private void OnDisable() => flashCamera.OnFlashFired -= HandleFlash;
    private void HandleFlash() => flashTimer = flashRevealTime;

    private void Update()
    {
        flashTimer -= Time.deltaTime;
        refreshTimer -= Time.deltaTime;
        if (refreshTimer <= 0f)
        {
            refreshTimer = RefreshInterval;
            exposure = LightExposure.Evaluate(transform.position, wallMask);
        }
        float target = flashTimer > 0f ? 1f : exposure * (movement.IsSneaking ? sneakMultiplier : 1f);
        Visibility = Mathf.MoveTowards(Visibility, target, Time.deltaTime * 4f);
    }
}

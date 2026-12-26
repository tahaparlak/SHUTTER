using System;
using UnityEngine;

// Ana mekanik: flaş. Şarj harcar, cooldown'u vardır.
// Koni içindeki ve görüş hattında olan IFlashable hedefleri tetikler.
public class FlashCamera : MonoBehaviour
{
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private PlayerAim aim;
    [SerializeField] private FlashVisual flashVisual;

    [Header("Charge")]
    [SerializeField] private float maxCharge = 100f;
    [SerializeField] private float flashCost = 25f;
    [SerializeField] private float passiveRechargePerSecond = 2f; // pil yoksa bile kilitlenmemek için
    [SerializeField] private float cooldown = 0.8f;

    [Header("Cone")]
    [SerializeField] private float range = 6f;
    [SerializeField, Range(10f, 180f)] private float coneAngle = 60f;
    [SerializeField] private LayerMask targetMask;   // Enemy + Wall (kapılar Wall layer'ında)
    [SerializeField] private LayerMask obstacleMask; // Wall

    public event Action<float, float> OnChargeChanged; // (current, max)
    public event Action OnFlashFired;
    public event Action OnFlashFailed;                 // şarj yetmedi

    public bool IsFull => charge >= maxCharge;

    private float charge;
    private float cooldownTimer;

    private void Awake()
    {
        charge = maxCharge;
    }

    private void OnEnable() => input.OnFlashPressed += TryFlash;
    private void OnDisable() => input.OnFlashPressed -= TryFlash;

    private void Start()
    {
        OnChargeChanged?.Invoke(charge, maxCharge);
    }

    private void Update()
    {
        if (!GameStateManager.IsPlaying) return;

        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        if (passiveRechargePerSecond > 0f && charge < maxCharge)
            SetCharge(charge + passiveRechargePerSecond * Time.deltaTime);
    }

    public void AddCharge(float amount) => SetCharge(charge + amount);

    private void TryFlash()
    {
        if (!GameStateManager.IsPlaying || cooldownTimer > 0f) return;

        if (charge < flashCost)
        {
            OnFlashFailed?.Invoke();
            Sfx.Play(SfxId.FlashEmpty);
            return;
        }

        SetCharge(charge - flashCost);
        cooldownTimer = cooldown;

        // Mantık oyuncunun merkezinden hesaplanır (lens duvara değiyorsa raycast duvarın içinden başlamasın),
        // görsel koni ise lensten çıkar.
        HitTargetsInCone(transform.position, aim.AimDirection);
        if (flashVisual != null) flashVisual.Play(range, coneAngle);
        OnFlashFired?.Invoke();
        Sfx.Play(SfxId.Flash);
    }

    private void HitTargetsInCone(Vector2 origin, Vector2 direction)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, range, targetMask);
        foreach (Collider2D col in hits)
        {
            if (!col.TryGetComponent(out IFlashable flashable)) continue;

            Vector2 toTarget = (Vector2)col.bounds.center - origin;

            // 1) Açı kontrolü: koninin içinde mi? (çok yakındaysa açıya bakma)
            if (toTarget.magnitude > 0.75f && Vector2.Angle(direction, toTarget) > coneAngle * 0.5f) continue;

            // 2) Görüş hattı: arada duvar var mı? (hedefin kendi collider'ı engel sayılmaz -> kapılar)
            RaycastHit2D block = Physics2D.Raycast(origin, toTarget.normalized, toTarget.magnitude, obstacleMask);
            if (block.collider != null && block.collider != col) continue;

            flashable.OnFlashed(origin);
        }
    }

    private void SetCharge(float value)
    {
        float clamped = Mathf.Clamp(value, 0f, maxCharge);
        if (Mathf.Approximately(clamped, charge)) return;
        charge = clamped;
        OnChargeChanged?.Invoke(charge, maxCharge);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}

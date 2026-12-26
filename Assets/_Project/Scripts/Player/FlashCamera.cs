using System;
using UnityEngine;

// Ana mekanik: flaş. Şarj harcar, bekleme süresi vardır, sesi düşmanları çeker.
// Koni içindeki ve görüş hattında olan IFlashable hedefleri tetikler.
public class FlashCamera : MonoBehaviour
{
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private PlayerAim aim;
    [SerializeField] private FlashVisual flashVisual;

    [Header("Şarj")]
    [SerializeField] private float maxCharge = 100f;
    [SerializeField] private float flashCost = 25f;
    [SerializeField] private float cooldown = 0.8f;
    [Tooltip("Bekleme bitmeden hemen önce basılırsa flaş hazır olunca kendiliğinden patlar (akıcı kontrol).")]
    [SerializeField] private float inputBuffer = 0.18f;

    [Header("Koni")]
    [SerializeField] private float range = 6f;
    [SerializeField, Range(10f, 180f)] private float coneAngle = 60f;
    [SerializeField] private LayerMask targetMask;   // Enemy + Wall (kapılar) + Projectile
    [SerializeField] private LayerMask obstacleMask; // Wall
    [SerializeField] private float noiseRadius = 7f; // deklanşör sesi

    public event Action<float, float> OnChargeChanged; // (şimdiki, en çok)
    public event Action OnFlashFired;
    public event Action OnFlashFailed;                 // şarj yetmedi

    public bool IsFull => charge >= maxCharge;
    public float FlashCost => flashCost;
    public float MaxCharge => maxCharge;

    private static readonly Collider2D[] Hits = new Collider2D[48]; // her flaşta yeni dizi ayırmamak için
    private float charge, cooldownTimer, bufferTimer;

    private void Awake() => charge = maxCharge;
    private void OnEnable() => input.OnFlashPressed += TryFlash;
    private void OnDisable() => input.OnFlashPressed -= TryFlash;
    private void Start() => OnChargeChanged?.Invoke(charge, maxCharge);

    private void Update()
    {
        if (!GameStateManager.IsPlaying) return;
        cooldownTimer -= Time.deltaTime;
        bufferTimer -= Time.deltaTime;
        if (bufferTimer > 0f && cooldownTimer <= 0f) TryFlash();
        if (charge < maxCharge) SetCharge(charge + GameSession.Difficulty.flashRecharge * Time.deltaTime);
    }

    public void AddCharge(float amount) => SetCharge(charge + amount);

    public void TryFlash()
    {
        if (!GameStateManager.IsPlaying) return;
        if (cooldownTimer > 0f) { bufferTimer = inputBuffer; return; }
        bufferTimer = 0f;
        if (charge < flashCost)
        {
            OnFlashFailed?.Invoke();
            Sfx.Play(SfxId.FlashEmpty);
            return;
        }

        SetCharge(charge - flashCost);
        cooldownTimer = cooldown;
        Sfx.Play(SfxId.Flash);
        if (flashVisual != null) flashVisual.Play(range, coneAngle);
        OnFlashFired?.Invoke();
        // Önce ses: flaştan etkilenen düşman sesi araştırmaya değil, sersemlemeye geçsin.
        NoiseSystem.Emit(transform.position, noiseRadius, NoiseKind.Flash);
        GameEvents.RaiseFlashResolved(HitTargetsInCone(transform.position, aim.AimDirection));
    }

    private int HitTargetsInCone(Vector2 origin, Vector2 direction)
    {
        var filter = new ContactFilter2D { useLayerMask = true, layerMask = targetMask, useTriggers = true };
        int count = Physics2D.OverlapCircle(origin, range, filter, Hits);
        int enemies = 0;
        for (int i = 0; i < count; i++)
        {
            Collider2D col = Hits[i];
            if (!col.TryGetComponent(out IFlashable flashable)) continue;

            Vector2 toTarget = (Vector2)col.bounds.center - origin;
            if (!IsInCone(direction, toTarget, coneAngle)) continue;
            // Görüş hattı: arada duvar var mı? (hedefin kendi collider'ı engel sayılmaz -> kapılar)
            RaycastHit2D block = Physics2D.Raycast(origin, toTarget.normalized, toTarget.magnitude, obstacleMask);
            if (block.collider != null && block.collider != col) continue;

            flashable.OnFlashed(origin);
            if (flashable is EnemyBase) enemies++;
        }
        return enemies;
    }

    // Açı kuralı: hedef koninin içinde mi? Dip dibeyse açıya bakılmaz. (birim testli)
    public static bool IsInCone(Vector2 direction, Vector2 toTarget, float fullAngle) =>
        toTarget.magnitude <= 0.75f || Vector2.Angle(direction, toTarget) <= fullAngle * 0.5f;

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

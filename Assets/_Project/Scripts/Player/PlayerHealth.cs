using System;
using UnityEngine;

// Oyuncunun canı. HUD, kamera sarsıntısı ve GameStateManager bu sınıfın event'lerini dinler.
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private float invulnerabilityTime = 0.8f;
    [SerializeField] private float knockbackForce = 6f;

    [Header("Feedback")]
    [SerializeField] private DamageFlash damageFlash;
    [SerializeField] private Color hitColor = new Color(1f, 0.25f, 0.25f);
    [SerializeField] private ParticleSystem hitParticlesPrefab;

    public event Action<int, int> OnHealthChanged; // (current, max)
    public event Action OnDamaged;
    public event Action OnDied;

    public bool IsDead => currentHealth <= 0;

    private int currentHealth;
    private float invulnerableTimer;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
    }

    private void Start()
    {
        // İlk değeri yayınla ki HUD doğru başlasın.
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Update()
    {
        if (invulnerableTimer > 0f) invulnerableTimer -= Time.deltaTime;
    }

    public void TakeDamage(int amount, Vector2 sourcePosition)
    {
        if (IsDead || invulnerableTimer > 0f) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        invulnerableTimer = invulnerabilityTime;

        // Geri bildirim: renk, parçacık, geri itilme
        if (damageFlash != null) damageFlash.Flash(hitColor, 0.15f);
        EffectSpawner.Spawn(hitParticlesPrefab, transform.position);
        if (rb != null)
        {
            Vector2 pushDir = ((Vector2)transform.position - sourcePosition).normalized;
            rb.AddForce(pushDir * knockbackForce, ForceMode2D.Impulse);
        }

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        Sfx.Play(IsDead ? SfxId.PlayerDeath : SfxId.PlayerHurt);
        OnDamaged?.Invoke();
        if (IsDead) OnDied?.Invoke();
    }
}

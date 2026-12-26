using System;
using UnityEngine;

// Oyuncunun canı. HUD, kamera sarsıntısı, animasyon ve GameStateManager bu sınıfın event'lerini dinler.
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float invulnerabilityTime = 1f;
    [SerializeField] private float knockbackForce = 7f;
    [Header("Geri bildirim")]
    [SerializeField] private DamageFlash damageFlash;
    [SerializeField] private ParticleSystem hitParticlesPrefab;

    public event Action<int, int> OnHealthChanged; // (şimdiki, en çok)
    public event Action OnDamaged;
    public event Action OnDied;

    public int Current { get; private set; }
    public int Max { get; private set; }
    public bool IsDead => Current <= 0;

    private float invulnerableTimer;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Max = Mathf.Max(1, GameSession.Difficulty.playerHealth);
        Current = Max;
    }

    private void Start() => OnHealthChanged?.Invoke(Current, Max); // HUD doğru başlasın

    private void Update()
    {
        if (invulnerableTimer > 0f) invulnerableTimer -= Time.deltaTime;
    }

    public void TakeDamage(int amount, Vector2 sourcePosition)
    {
        if (IsDead || invulnerableTimer > 0f || !GameStateManager.IsPlaying) return;

        Current = Mathf.Max(0, Current - amount);
        invulnerableTimer = invulnerabilityTime;

        // Geri bildirim: beyaz parlama + yanıp sönme, parçacık, geri itilme
        if (damageFlash != null) damageFlash.Hit(IsDead ? 0f : invulnerabilityTime);
        EffectSpawner.Spawn(hitParticlesPrefab, transform.position);
        Vector2 push = ((Vector2)transform.position - sourcePosition).normalized;
        rb.AddForce(push * knockbackForce, ForceMode2D.Impulse);

        Sfx.Play(IsDead ? SfxId.PlayerDeath : SfxId.PlayerHurt);
        OnHealthChanged?.Invoke(Current, Max);
        OnDamaged?.Invoke();
        if (IsDead) OnDied?.Invoke();
    }

    public bool Heal(int amount)
    {
        if (IsDead || Current >= Max) return false;
        Current = Mathf.Min(Max, Current + amount);
        OnHealthChanged?.Invoke(Current, Max);
        return true;
    }
}

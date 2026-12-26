using UnityEngine;

// Hayaletin enerji mermisi. Dynamic Rigidbody2D (yerçekimi 0) + Trigger collider; havuzdan gelir.
// Oyuncuya çarparsa hasar verir, duvara çarparsa dağılır. Flaş ışığı da mermiyi yok eder (savunma).
[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour, IFlashable
{
    [SerializeField] private float lifetime = 4f;
    [SerializeField] private LayerMask wallMask;
    [SerializeField] private ParticleSystem impactEffectPrefab;
    [SerializeField] private TrailRenderer trail;

    private Rigidbody2D rb;
    private int damage;
    private float timer;

    private void Awake() => rb = GetComponent<Rigidbody2D>();

    public void Launch(Vector2 direction, float speed, int damageAmount)
    {
        damage = damageAmount;
        timer = lifetime;
        transform.right = direction;
        rb.linearVelocity = direction * speed;
        if (trail != null) trail.Clear(); // havuzdan gelince eski iz görünmesin
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f) PrefabPool.Release(this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent(out IDamageable target)) target.TakeDamage(damage, transform.position);
            Impact();
        }
        else if ((wallMask.value & (1 << other.gameObject.layer)) != 0) Impact();
    }

    public void OnFlashed(Vector2 flashOrigin) => Impact();

    private void Impact()
    {
        if (!gameObject.activeSelf) return;
        Sfx.Play(SfxId.ProjectileImpact, transform.position);
        EffectSpawner.Spawn(impactEffectPrefab, transform.position);
        PrefabPool.Release(this);
    }
}

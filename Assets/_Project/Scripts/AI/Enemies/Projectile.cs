using UnityEngine;

// Wisp'in enerji mermisi. Dynamic Rigidbody2D (gravity 0) + Trigger collider.
// Oyuncuya çarparsa hasar verir, duvara çarparsa yok olur.
[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float lifetime = 4f;
    [SerializeField] private LayerMask wallMask;
    [SerializeField] private ParticleSystem impactEffectPrefab;

    private Rigidbody2D rb;
    private int damage;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction, float speed, int damageAmount)
    {
        damage = damageAmount;
        rb.linearVelocity = direction * speed;
        transform.right = direction;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent(out IDamageable target)) target.TakeDamage(damage, transform.position);
            Impact();
        }
        else if ((wallMask.value & (1 << other.gameObject.layer)) != 0)
        {
            Impact();
        }
    }

    private void Impact()
    {
        Sfx.Play(SfxId.ProjectileImpact, transform.position);
        EffectSpawner.Spawn(impactEffectPrefab, transform.position);
        Destroy(gameObject);
    }
}

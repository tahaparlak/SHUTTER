using UnityEngine;

// Toplanabilir objelerin ortak temeli: oyuncu trigger'a girince TryCollect() çağrılır.
// Başarılıysa efekt oynar ve obje yok olur. (Template Method deseni)
[RequireComponent(typeof(Collider2D))]
public abstract class Pickup : MonoBehaviour
{
    [SerializeField] private ParticleSystem collectEffectPrefab;
    [SerializeField] private float pulseSpeed = 3f;
    [SerializeField] private float pulseAmount = 0.08f;

    private Vector3 baseScale;

    protected virtual void Awake()
    {
        baseScale = transform.localScale;
    }

    // Hafif "nefes alma" animasyonu -> obje canlı ve dikkat çekici durur
    private void Update()
    {
        float s = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = baseScale * s;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (!TryCollect(other.gameObject)) return;

        EffectSpawner.Spawn(collectEffectPrefab, transform.position);
        Destroy(gameObject);
    }

    // Alt sınıf ne olacağını belirler. false dönerse obje yerinde kalır (ör. pil doluyken).
    protected abstract bool TryCollect(GameObject player);
}

using UnityEngine;

// Toplanabilir objelerin ortak temeli: oyuncu trigger'a girince TryCollect() çağrılır.
// Başarılıysa efekt oynar ve obje yok olur. (Template Method deseni)
[RequireComponent(typeof(Collider2D))]
public abstract class Pickup : MonoBehaviour
{
    [SerializeField] private ParticleSystem collectEffectPrefab;
    [SerializeField] private Transform visual;          // gölge yerde kalırken yalnızca görsel süzülür
    [SerializeField] private float bobHeight = 0.09f;
    [SerializeField] private float bobSpeed = 2.4f;

    private Vector3 basePosition;
    private float phase;

    protected virtual void Awake()
    {
        if (visual != null) basePosition = visual.localPosition;
        phase = transform.position.x * 1.7f + transform.position.y; // hepsi aynı anda inip kalkmasın
    }

    private void Update()
    {
        if (visual == null) return;
        float t = Time.time * bobSpeed + phase;
        visual.localPosition = basePosition + new Vector3(0f, Mathf.Sin(t) * bobHeight, 0f);
        visual.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 0.6f) * 4f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!GameStateManager.IsPlaying || !other.CompareTag("Player")) return;
        if (!TryCollect(other.gameObject)) return;
        EffectSpawner.Spawn(collectEffectPrefab, transform.position);
        Destroy(gameObject);
    }

    // Alt sınıf ne olacağını belirler. false dönerse obje yerinde kalır (ör. şarj doluyken).
    protected abstract bool TryCollect(GameObject player);
}

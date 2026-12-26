using UnityEngine;

// Yer tuzağı: belirli aralıklarla dikenler fırlar. Fırlamadan önce uçları görünür (uyarı).
// Açıkken üstünde duran oyuncuya hasar verir (oyuncunun dokunulmazlık süresi art arda hasarı engeller).
[RequireComponent(typeof(Collider2D))]
public class SpikeTrap : MonoBehaviour
{
    [SerializeField] private float activeTime = 1f;
    [SerializeField] private float inactiveTime = 2f;
    [SerializeField] private float warningTime = 0.55f;
    [SerializeField] private int damage = 1;
    [SerializeField] private SpriteRenderer spikes;
    [SerializeField] private Sprite[] frames; // 0: gizli, 1-2: uçlar görünür, 3-5: fırlamış

    private bool isActive;
    private float timer;

    private void Start()
    {
        // Yan yana tuzaklar aynı anda değil, dalga hâlinde açılsın (konuma göre, her oynayışta aynı).
        timer = inactiveTime + Mathf.Repeat(transform.position.x * 0.37f + transform.position.y * 0.61f, 1f) * inactiveTime;
    }

    private void Update()
    {
        if (!GameStateManager.IsPlaying) return;
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            isActive = !isActive;
            timer = isActive ? activeTime : inactiveTime;
            if (isActive) Sfx.Play(SfxId.Spikes, transform.position);
        }
        spikes.sprite = frames[FrameIndex()];
    }

    private int FrameIndex()
    {
        if (!isActive) return timer > warningTime ? 0 : 1 + (int)(timer * 10f) % 2;     // titreyen uçlar
        float t = activeTime - timer;
        return t < 0.05f ? 3 : t < 0.12f ? 4 : 5;                                       // hızla fırla
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!isActive || !other.CompareTag("Player")) return;
        if (other.TryGetComponent(out IDamageable target)) target.TakeDamage(damage, transform.position);
    }
}

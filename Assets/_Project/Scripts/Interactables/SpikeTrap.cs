using UnityEngine;

// Yer tuzağı: belirli aralıklarla açılıp kapanır. Açılmadan hemen önce yanıp söner (uyarı).
// Açıkken üstünde duran oyuncuya hasar verir (oyuncunun dokunulmazlık süresi spam'i engeller).
[RequireComponent(typeof(Collider2D))]
public class SpikeTrap : MonoBehaviour
{
    [SerializeField] private float activeTime = 1f;
    [SerializeField] private float inactiveTime = 2f;
    [SerializeField] private float warningTime = 0.5f;
    [SerializeField] private float startDelay = 0f;
    [SerializeField] private int damage = 1;

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color inactiveColor = new Color(0.25f, 0.25f, 0.25f);
    [SerializeField] private Color warningColor = new Color(1f, 0.6f, 0.1f);
    [SerializeField] private Color activeColor = new Color(0.9f, 0.1f, 0.1f);

    private bool isActive;
    private float timer;

    private void Start()
    {
        timer = inactiveTime + startDelay;
        UpdateVisual();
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
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (spriteRenderer == null) return;

        if (isActive) spriteRenderer.color = activeColor;
        else if (timer <= warningTime && Mathf.Repeat(timer * 10f, 1f) > 0.5f) spriteRenderer.color = warningColor;
        else spriteRenderer.color = inactiveColor;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!isActive || !other.CompareTag("Player")) return;
        if (other.TryGetComponent(out IDamageable target)) target.TakeDamage(damage, transform.position);
    }
}

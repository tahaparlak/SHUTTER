using UnityEngine;

// Havada yay çizen para. Yere düşünce ses yayar (NoiseSystem), birkaç kez seker ve bir süre sonra kaybolur.
public class ThrownCoin : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private SpriteRenderer coinRenderer;
    [SerializeField] private float speed = 11f;
    [SerializeField] private float arcHeight = 1.1f;
    [SerializeField] private float noiseRadius = 6.5f;
    [SerializeField] private float lifetime = 5f;

    private Vector2 from, to;
    private float progress, duration, restTimer;
    private bool landed;

    public void Launch(Vector2 start, Vector2 target)
    {
        from = start;
        to = target;
        duration = Mathf.Max(0.12f, Vector2.Distance(start, target) / speed);
        progress = 0f;
        landed = false;
        coinRenderer.color = Color.white;
        transform.position = start;
    }

    private void Update()
    {
        if (landed) { Rest(); return; }
        progress += Time.deltaTime / duration;
        float t = Mathf.Clamp01(progress);
        transform.position = Vector2.Lerp(from, to, t);
        visual.localPosition = new Vector3(0f, 4f * arcHeight * t * (1f - t), 0f); // parabol
        visual.Rotate(0f, 0f, 900f * Time.deltaTime);
        if (t >= 1f) Land();
    }

    private void Land()
    {
        landed = true;
        restTimer = lifetime;
        visual.localPosition = Vector3.zero;
        Sfx.Play(SfxId.CoinLand, transform.position);
        NoiseSystem.Emit(transform.position, noiseRadius, NoiseKind.Coin);
    }

    private void Rest()
    {
        restTimer -= Time.deltaTime;
        float bounce = lifetime - restTimer; // ilk yarım saniyede küçük sekmeler
        if (bounce < 0.5f) visual.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(bounce * 18f)) * 0.22f * (1f - bounce * 2f), 0f);
        if (restTimer < 1f) coinRenderer.color = new Color(1f, 1f, 1f, Mathf.Clamp01(restTimer));
        if (restTimer <= 0f) PrefabPool.Release(this);
    }
}

using UnityEngine;

// Düşmanın kafasının üstündeki simge: "?" şüphe (doldukça belirginleşir), "!" fark etti, göz kapalı: sersem.
public class AlertIndicator : MonoBehaviour
{
    [SerializeField] private EnemyBase enemy;
    [SerializeField] private SpriteRenderer icon;
    [SerializeField] private Sprite suspectSprite;
    [SerializeField] private Sprite spottedSprite;
    [SerializeField] private Sprite stunnedSprite;
    [SerializeField] private float baseScale = 0.62f;

    private float pop, spottedTimer;

    private void OnEnable() => enemy.OnThreatChanged += HandleThreat;
    private void OnDisable() => enemy.OnThreatChanged -= HandleThreat;

    private void HandleThreat(ThreatLevel level)
    {
        pop = 1f; // simge her değişimde zıplar
        if (level == ThreatLevel.Hostile) spottedTimer = 1.2f;
    }

    private void LateUpdate()
    {
        pop = Mathf.MoveTowards(pop, 0f, Time.deltaTime * 4f);
        spottedTimer -= Time.deltaTime;

        float alpha = 0f;
        switch (enemy.Threat)
        {
            case ThreatLevel.Hostile:
                icon.sprite = spottedSprite;
                alpha = Mathf.Clamp01(spottedTimer * 4f);
                break;
            case ThreatLevel.Disabled:
                icon.sprite = stunnedSprite;
                alpha = 1f;
                break;
            case ThreatLevel.Suspicious:
                icon.sprite = suspectSprite;
                alpha = 1f;
                break;
            default:
                icon.sprite = suspectSprite;
                alpha = Mathf.Clamp01(enemy.Senses.Awareness / EnemySenses.SuspicionThreshold) * 0.85f;
                break;
        }
        icon.enabled = alpha > 0.02f;
        icon.color = new Color(1f, 1f, 1f, alpha);
        float wobble = 1f + Mathf.Sin(Time.time * 6f) * 0.04f;
        transform.localScale = Vector3.one * (baseScale * wobble * (1f + pop * 0.7f));
    }
}

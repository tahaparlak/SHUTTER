using System;
using UnityEngine;

// Işık sensörlü kapı: flaşla vurulunca açılır. Wall layer'ındadır (kapalıyken duvar gibi davranır).
// Açılınca collider kapanır ve A* ızgarası yenilenir, düşmanlar da artık buradan geçebilir.
public class FlashDoor : MonoBehaviour, IFlashable
{
    [SerializeField] private Collider2D solidCollider;
    [SerializeField] private SpriteRenderer doorRenderer;
    [SerializeField] private SpriteRenderer sensorLight;
    [SerializeField] private int flashesRequired = 1;
    [SerializeField] private Color sensorIdleColor = new Color(0.5f, 0.1f, 0.1f);
    [SerializeField] private Color sensorActiveColor = new Color(1f, 0.95f, 0.5f);
    [SerializeField] private ParticleSystem openEffectPrefab;

    public event Action OnOpened;

    private int flashCount;
    private bool isOpen;

    private void Awake()
    {
        if (solidCollider == null) solidCollider = GetComponent<Collider2D>();
        if (sensorLight != null) sensorLight.color = sensorIdleColor;
    }

    public void OnFlashed(Vector2 flashOrigin)
    {
        if (isOpen) return;

        flashCount++;
        if (sensorLight != null)
            sensorLight.color = Color.Lerp(sensorIdleColor, sensorActiveColor, (float)flashCount / flashesRequired);

        if (flashCount >= flashesRequired) Open();
    }

    private void Open()
    {
        isOpen = true;
        solidCollider.enabled = false;

        if (doorRenderer != null)
        {
            Color c = doorRenderer.color;
            c.a = 0.2f;
            doorRenderer.color = c;
        }

        EffectSpawner.Spawn(openEffectPrefab, transform.position);
        Sfx.Play(SfxId.DoorOpen, transform.position);
        if (PathGrid.Instance != null) PathGrid.Instance.Rebuild();
        OnOpened?.Invoke();
    }
}

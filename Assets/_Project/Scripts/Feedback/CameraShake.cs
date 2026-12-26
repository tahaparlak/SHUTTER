using UnityEngine;

// Kameranın localPosition'ını kısa süre rastgele kaydırır. Flaş ve hasar event'lerini dinler.
public class CameraShake : MonoBehaviour
{
    [SerializeField] private FlashCamera flashCamera;
    [SerializeField] private PlayerHealth playerHealth;

    [SerializeField] private float flashShakeDuration = 0.12f;
    [SerializeField] private float flashShakeMagnitude = 0.12f;
    [SerializeField] private float damageShakeDuration = 0.25f;
    [SerializeField] private float damageShakeMagnitude = 0.3f;

    private float duration;
    private float magnitude;
    private float timer;

    private void OnEnable()
    {
        if (flashCamera != null) flashCamera.OnFlashFired += OnFlash;
        if (playerHealth != null) playerHealth.OnDamaged += OnDamage;
    }

    private void OnDisable()
    {
        if (flashCamera != null) flashCamera.OnFlashFired -= OnFlash;
        if (playerHealth != null) playerHealth.OnDamaged -= OnDamage;
    }

    private void OnFlash() => Shake(flashShakeDuration, flashShakeMagnitude);
    private void OnDamage() => Shake(damageShakeDuration, damageShakeMagnitude);

    public void Shake(float shakeDuration, float shakeMagnitude)
    {
        // Daha güçlü bir sarsıntı zayıf olanı ezer
        if (timer > 0f && shakeMagnitude < magnitude) return;
        duration = shakeDuration;
        magnitude = shakeMagnitude;
        timer = shakeDuration;
    }

    private void LateUpdate()
    {
        if (timer <= 0f)
        {
            transform.localPosition = Vector3.zero;
            return;
        }

        timer -= Time.deltaTime;
        float strength = magnitude * (timer / duration); // zamanla azalır
        Vector2 offset = Random.insideUnitCircle * strength;
        transform.localPosition = new Vector3(offset.x, offset.y, 0f);
    }
}

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Görüntü efektleri (URP Volume): flaşta kısa parlama, hasarda renk kayması, can azken nabız gibi kararan kenarlar.
[RequireComponent(typeof(Volume))]
public class PostFxController : MonoBehaviour
{
    [SerializeField] private FlashCamera flashCamera;
    [SerializeField] private PlayerHealth playerHealth;

    private Vignette vignette;
    private ChromaticAberration chromatic;
    private ColorAdjustments colors;
    private float baseVignette, baseExposure, hurt, flash;
    private Color baseVignetteColor;

    private void Awake()
    {
        VolumeProfile profile = GetComponent<Volume>().profile; // bu sahneye özel kopya; asset değişmez
        profile.TryGet(out vignette);
        profile.TryGet(out chromatic);
        profile.TryGet(out colors);
        baseVignette = vignette.intensity.value;
        baseVignetteColor = vignette.color.value;
        baseExposure = colors.postExposure.value;
    }

    private void OnEnable()
    {
        if (flashCamera != null) flashCamera.OnFlashFired += OnFlash;
        if (playerHealth != null) playerHealth.OnDamaged += OnHurt;
    }

    private void OnDisable()
    {
        if (flashCamera != null) flashCamera.OnFlashFired -= OnFlash;
        if (playerHealth != null) playerHealth.OnDamaged -= OnHurt;
    }

    private void OnFlash() => flash = 1f;
    private void OnHurt() => hurt = 1f;

    private void Update()
    {
        hurt = Mathf.MoveTowards(hurt, 0f, Time.unscaledDeltaTime * 1.8f);
        flash = Mathf.MoveTowards(flash, 0f, Time.unscaledDeltaTime * 4f);

        bool critical = playerHealth != null && playerHealth.Current == 1;
        float pulse = critical ? 0.09f + 0.06f * Mathf.Sin(Time.time * 5.2f) : 0f;
        vignette.intensity.value = baseVignette + hurt * 0.16f + pulse;
        vignette.color.value = Color.Lerp(baseVignetteColor, new Color(0.45f, 0f, 0f), Mathf.Max(hurt, critical ? 0.75f : 0f));
        chromatic.intensity.value = Mathf.Max(hurt * 0.8f, flash * 0.35f);
        colors.postExposure.value = baseExposure + flash * flash * 0.55f;
    }
}

using UnityEngine;
using UnityEngine.Rendering.Universal;

// Flaş patlayınca bu ışık bir anlığına parlar ve hızla söner (koni ışığı + oyuncunun çevresi).
[RequireComponent(typeof(Light2D))]
public class FlashLight : MonoBehaviour
{
    [SerializeField] private FlashCamera flashCamera;
    [SerializeField] private float peakIntensity = 3.5f;
    [SerializeField] private float fadeTime = 0.45f;

    private Light2D light2D;
    private float progress = 1f;

    private void Awake()
    {
        light2D = GetComponent<Light2D>();
        light2D.enabled = false;
    }

    private void OnEnable() => flashCamera.OnFlashFired += Fire;
    private void OnDisable() => flashCamera.OnFlashFired -= Fire;

    private void Fire()
    {
        progress = 0f;
        light2D.enabled = true;
        light2D.intensity = Peak;
    }

    // Aydınlık modda zaten her yer görünür; flaş yine parlasın ama ekranı beyaza boğmasın.
    private float Peak => MuseumLighting.DarkMode ? peakIntensity : peakIntensity * 0.35f;

    private void Update()
    {
        if (progress >= 1f) return;
        progress += Time.deltaTime / fadeTime;
        float k = 1f - Mathf.Clamp01(progress);
        light2D.intensity = Peak * k * k;      // hızlı parlama, yumuşak sönüş
        if (progress >= 1f) light2D.enabled = false; // sönükken gölge hesabı yapılmasın
    }
}

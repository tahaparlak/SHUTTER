using UnityEngine;
using UnityEngine.Rendering.Universal;

// Bu ışık yalnızca karanlık müze modunda yanar. İsteğe bağlı titreme (mangal, kandil alevi).
[RequireComponent(typeof(Light2D))]
public class DarkModeLight : MonoBehaviour
{
    [SerializeField] private bool flicker;
    [SerializeField] private float flickerAmount = 0.15f;
    [SerializeField] private float flickerSpeed = 6f;

    private Light2D light2D;
    private float baseIntensity;
    private float seed;

    private void Awake()
    {
        light2D = GetComponent<Light2D>();
        baseIntensity = light2D.intensity;
        seed = Random.value * 100f;
    }

    private void OnEnable()
    {
        MuseumLighting.OnChanged += Apply;
        Apply(MuseumLighting.DarkMode);
    }

    private void OnDisable() => MuseumLighting.OnChanged -= Apply;

    private void Apply(bool dark) => light2D.enabled = dark;

    private void Update()
    {
        if (!flicker || !light2D.enabled) return;
        float n = Mathf.PerlinNoise(seed, Time.time * flickerSpeed) - 0.5f;
        light2D.intensity = baseIntensity * (1f + n * 2f * flickerAmount);
    }
}

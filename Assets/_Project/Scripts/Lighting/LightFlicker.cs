using UnityEngine;
using UnityEngine.Rendering.Universal;

// Alev titremesi: Perlin gürültüsü ile ışık şiddeti yumuşakça oynar. İstenirse yalnızca karanlık modda yanar.
[RequireComponent(typeof(Light2D))]
public class LightFlicker : MonoBehaviour
{
    [SerializeField] private bool darkModeOnly = true;
    [SerializeField, Range(0f, 1f)] private float amount = 0.2f;
    [SerializeField] private float speed = 5f;

    private Light2D light2D;
    private float baseIntensity, seed;

    private void Awake()
    {
        light2D = GetComponent<Light2D>();
        baseIntensity = light2D.intensity;
        seed = transform.position.x * 13.7f + transform.position.y * 7.3f; // her alev farklı titrer
    }

    private void OnEnable()
    {
        MuseumLighting.OnChanged += Apply;
        Apply(MuseumLighting.DarkMode);
    }

    private void OnDisable() => MuseumLighting.OnChanged -= Apply;
    private void Apply(bool dark) => light2D.enabled = dark || !darkModeOnly;

    private void Update()
    {
        if (amount <= 0f || !light2D.enabled) return;
        float n = Mathf.PerlinNoise(seed, Time.time * speed) - 0.5f;
        light2D.intensity = baseIntensity * (1f + n * 2f * amount);
    }
}

using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// "Karanlık müze" modu: genel ışık kısılır; mangal, fener ve ay ışığı gibi nokta ışıklar öne çıkar.
// Kapalıyken müze aydınlıktır (erişilebilirlik için). Tercih PlayerPrefs'te saklanır.
// Genel ışık çalışma anında oluşturulur (editörde iki sahne birden açıkken "çift global ışık" hatası olmasın).
public class MuseumLighting : MonoBehaviour
{
    private const string PrefKey = "shutter.darkMuseum";
    public static event Action<bool> OnChanged;

    public static bool DarkMode
    {
        get => PlayerPrefs.GetInt(PrefKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(PrefKey, value ? 1 : 0);
            PlayerPrefs.Save();
            OnChanged?.Invoke(value);
        }
    }

    [SerializeField] private float darkIntensity = 0.27f;
    [SerializeField] private Color darkColor = new Color(0.36f, 0.5f, 0.95f); // soğuk ay ışığı tonu
    [SerializeField] private float brightIntensity = 0.85f;
    [SerializeField] private Color brightColor = new Color(1f, 0.95f, 0.86f);

    private Light2D globalLight;

    private void Awake()
    {
        globalLight = gameObject.AddComponent<Light2D>();
        globalLight.lightType = Light2D.LightType.Global;
    }

    private void OnEnable()
    {
        OnChanged += Apply;
        Apply(DarkMode);
    }

    private void OnDisable() => OnChanged -= Apply;

    private void Apply(bool dark)
    {
        globalLight.intensity = dark ? darkIntensity : brightIntensity;
        globalLight.color = dark ? darkColor : brightColor;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => OnChanged = null;
}

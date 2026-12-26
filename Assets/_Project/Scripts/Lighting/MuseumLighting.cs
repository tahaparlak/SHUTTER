using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// "Karanlık müze" modu: global 2D ışığı kısar; DarkModeLight'lı nokta ışıklar (oyuncu, mangal, göz parıltısı...)
// yalnızca bu modda yanar. Ayarlar menüsünden açılıp kapanır, tercih PlayerPrefs'te saklanır.
// Mod kapalıyken global ışık tam beyaz olur -> görünüm eski (aydınlık) hâline döner.
// Global ışık çalışma anında oluşturulur (editörde iki bölüm sahnesi aynı anda açıkken "çift global ışık" hatası olmasın).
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

    [SerializeField] private float darkIntensity = 0.11f;
    [SerializeField] private Color darkColor = new Color(0.55f, 0.6f, 0.85f); // soğuk ay ışığı tonu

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
        if (globalLight == null) return;
        globalLight.intensity = dark ? darkIntensity : 1f;
        globalLight.color = dark ? darkColor : Color.white;
    }
}

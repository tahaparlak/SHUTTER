using TMPro;
using UnityEngine;

// Ayarlar paneli: ses seviyesi (-/+), tam ekran ve karanlık müze anahtarları.
// Ana menüden ve duraklatma menüsünden açılır; GERİ ile kapanır.
public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private TMP_Text volumeValue;
    [SerializeField] private TMP_Text fullscreenLabel;
    [SerializeField] private TMP_Text darkModeLabel;
    [SerializeField] private float volumeStep = 0.1f;

    private void OnEnable() => Refresh();

    public void VolumeDown() { GameSettings.Volume -= volumeStep; Refresh(); }
    public void VolumeUp() { GameSettings.Volume += volumeStep; Refresh(); }

    public void ToggleFullscreen()
    {
        GameSettings.Fullscreen = !GameSettings.Fullscreen;
        Refresh(!GameSettings.Fullscreen); // Screen.fullScreen bir sonraki karede değişir
    }

    public void ToggleDarkMode()
    {
        MuseumLighting.DarkMode = !MuseumLighting.DarkMode;
        Refresh();
    }

    public void Close() => gameObject.SetActive(false);

    private void Refresh() => Refresh(GameSettings.Fullscreen);

    private void Refresh(bool fullscreen)
    {
        if (volumeValue != null) volumeValue.text = $"%{Mathf.RoundToInt(GameSettings.Volume * 100f)}";
        if (fullscreenLabel != null) fullscreenLabel.text = "TAM EKRAN: " + (fullscreen ? "AÇIK" : "KAPALI");
        if (darkModeLabel != null) darkModeLabel.text = "KARANLIK MÜZE: " + (MuseumLighting.DarkMode ? "AÇIK" : "KAPALI");
    }
}

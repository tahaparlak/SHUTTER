using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Ayarlar: ses kaydırıcıları ve anahtarlar. Ana menü ve duraklatma menüsü aynı prefab'ı kullanır.
public class SettingsPanel : MonoBehaviour
{
    [SerializeField] private Slider master, music, sfx;
    [SerializeField] private TMP_Text masterValue, musicValue, sfxValue;
    [SerializeField] private TMP_Text fullscreenLabel, darkLabel, shakeLabel;

    private void Awake()
    {
        master.onValueChanged.AddListener(v => { GameSettings.MasterVolume = v; RefreshTexts(); });
        music.onValueChanged.AddListener(v => { GameSettings.MusicVolume = v; RefreshTexts(); });
        sfx.onValueChanged.AddListener(v => { GameSettings.SfxVolume = v; RefreshTexts(); Sfx.Play(SfxId.Tick); });
    }

    private void OnEnable()
    {
        master.SetValueWithoutNotify(GameSettings.MasterVolume);
        music.SetValueWithoutNotify(GameSettings.MusicVolume);
        sfx.SetValueWithoutNotify(GameSettings.SfxVolume);
        fullscreenLabel.text = OnOff(GameSettings.Fullscreen);
        RefreshTexts();
    }

    public void ToggleFullscreen()
    {
        bool next = !GameSettings.Fullscreen;
        GameSettings.Fullscreen = next;
        fullscreenLabel.text = OnOff(next); // Screen.fullScreen bir sonraki karede değişir
    }

    public void ToggleDark() { MuseumLighting.DarkMode = !MuseumLighting.DarkMode; RefreshTexts(); }
    public void ToggleShake() { GameSettings.ScreenShake = !GameSettings.ScreenShake; RefreshTexts(); }

    private void RefreshTexts()
    {
        masterValue.text = Percent(GameSettings.MasterVolume);
        musicValue.text = Percent(GameSettings.MusicVolume);
        sfxValue.text = Percent(GameSettings.SfxVolume);
        darkLabel.text = OnOff(MuseumLighting.DarkMode);
        shakeLabel.text = OnOff(GameSettings.ScreenShake);
    }

    private static string Percent(float v) => "%" + Mathf.RoundToInt(v * 100f);
    private static string OnOff(bool on) => on ? "AÇIK" : "KAPALI";
}

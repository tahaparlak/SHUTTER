using UnityEngine;

// Oyuncu tercihleri (ses seviyesi, tam ekran). PlayerPrefs'te saklanır, oyun açılırken uygulanır.
// Karanlık müze tercihi MuseumLighting.DarkMode'dadır.
public static class GameSettings
{
    private const string VolumeKey = "shutter.volume";

    public static float Volume
    {
        get => PlayerPrefs.GetFloat(VolumeKey, 1f);
        set
        {
            float v = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolumeKey, v);
            PlayerPrefs.Save();
            AudioListener.volume = v;
        }
    }

    public static bool Fullscreen
    {
        get => Screen.fullScreen;
        set => Screen.fullScreen = value;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySaved() => AudioListener.volume = Volume;
}

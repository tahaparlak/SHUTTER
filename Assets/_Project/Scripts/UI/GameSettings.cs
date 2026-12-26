using UnityEngine;

// Oyuncu tercihleri. PlayerPrefs'te saklanır, oyun açılırken uygulanır.
// (Karanlık müze tercihi MuseumLighting.DarkMode'dadır.)
public static class GameSettings
{
    private const string MasterKey = "shutter.volume", MusicKey = "shutter.music", SfxKey = "shutter.sfx", ShakeKey = "shutter.shake";

    // Her karede PlayerPrefs okumamak için bellekte tutulur.
    private static float master, music, sfx;
    private static bool shake;

    public static float MasterVolume { get => master; set { master = Store(MasterKey, value); AudioListener.volume = master; } }
    public static float MusicVolume { get => music; set => music = Store(MusicKey, value); }
    public static float SfxVolume { get => sfx; set => sfx = Store(SfxKey, value); }
    public static bool ScreenShake { get => shake; set { shake = value; PlayerPrefs.SetInt(ShakeKey, value ? 1 : 0); } }

    public static bool Fullscreen
    {
        get => Screen.fullScreen;
        set
        {
            if (value) Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
            else Screen.SetResolution(Display.main.systemWidth * 2 / 3, Display.main.systemHeight * 2 / 3, FullScreenMode.Windowed);
        }
    }

    private static float Store(string key, float value)
    {
        value = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(key, value);
        return value;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Load()
    {
        master = PlayerPrefs.GetFloat(MasterKey, 1f);
        music = PlayerPrefs.GetFloat(MusicKey, 0.8f);
        sfx = PlayerPrefs.GetFloat(SfxKey, 1f);
        shake = PlayerPrefs.GetInt(ShakeKey, 1) == 1;
        AudioListener.volume = master;
    }
}

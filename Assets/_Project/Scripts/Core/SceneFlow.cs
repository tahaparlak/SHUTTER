using UnityEngine;
using UnityEngine.SceneManagement;

// Sahne geçişlerinin tek kapısı. Her geçiş diyafram (kamera objektifi) efektiyle kapanıp açılır.
public static class SceneFlow
{
    public const string MenuScene = "MainMenu";

    // Şu anki sahnenin bölüm listesindeki sırası (listede yoksa -1: menü veya Sonsuz Gece)
    public static int CurrentLevelIndex
    {
        get
        {
            GameConfig config = GameConfig.Instance;
            if (config == null || config.levels == null) return -1;
            string scene = SceneManager.GetActiveScene().name;
            for (int i = 0; i < config.levels.Length; i++)
                if (config.levels[i].sceneName == scene) return i;
            return -1;
        }
    }

    public static bool IsEndless =>
        GameConfig.Instance != null && GameConfig.Instance.endless != null &&
        SceneManager.GetActiveScene().name == GameConfig.Instance.endless.sceneName;

    public static GameConfig.LevelInfo CurrentLevel
    {
        get
        {
            if (IsEndless) return GameConfig.Instance.endless;
            int i = CurrentLevelIndex;
            return i >= 0 ? GameConfig.Instance.levels[i] : null;
        }
    }

    public static bool HasNextLevel => IsEndless || CurrentLevelIndex >= 0 && CurrentLevelIndex + 1 < GameConfig.Instance.levels.Length;

    public static void GoToMenu() => Load(MenuScene);
    // Sonsuz Gece'de yeniden başlamak yeni bir gece demektir; aynı salonu tekrarlayıp puan biriktirilemez.
    public static void Restart()
    {
        if (IsEndless) PlayEndless();
        else Load(SceneManager.GetActiveScene().name);
    }

    public static void PlayLevel(int index) => Load(GameConfig.Instance.levels[index].sceneName);

    public static void PlayEndless()
    {
        GameSession.StartEndless();
        Load(GameConfig.Instance.endless.sceneName);
    }

    public static void NextLevel()
    {
        if (IsEndless)
        {
            GameSession.AdvanceEndless();
            Load(GameConfig.Instance.endless.sceneName);
        }
        else if (HasNextLevel) PlayLevel(CurrentLevelIndex + 1);
        else PlayEndless(); // hikâye bitti: gece rastgele salonlarda sürer
    }

    private static void Load(string sceneName)
    {
        ScreenTransition.Run(() =>
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        });
    }

    public static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

using UnityEngine;

// Sahneler arasında taşınan oturum bilgisi: seçilen zorluk, oynanan bölüm, Sonsuz Gece derinliği.
public static class GameSession
{
    private const string DifficultyKey = "shutter.difficulty";
    private static DifficultyProfile fallback;

    public static int EndlessDepth { get; private set; } = 1; // kaçıncı rastgele salon
    public static int EndlessSeed { get; private set; }
    public static int EndlessScore { get; set; }

    public static int DifficultyIndex
    {
        get => PlayerPrefs.GetInt(DifficultyKey, 1);
        set { PlayerPrefs.SetInt(DifficultyKey, value); PlayerPrefs.Save(); }
    }

    public static DifficultyProfile Difficulty
    {
        get
        {
            GameConfig config = GameConfig.Instance;
            if (config != null && config.difficulties != null && config.difficulties.Length > 0)
                return config.difficulties[Mathf.Clamp(DifficultyIndex, 0, config.difficulties.Length - 1)];
            if (fallback == null) fallback = ScriptableObject.CreateInstance<DifficultyProfile>();
            return fallback;
        }
    }

    public static void StartEndless()
    {
        EndlessDepth = 1;
        EndlessScore = 0;
        EndlessSeed = Random.Range(1, int.MaxValue);
    }

    public static void AdvanceEndless()
    {
        EndlessDepth++;
        EndlessSeed = unchecked(EndlessSeed * 486187739 + EndlessDepth) & 0x7fffffff;
    }

    // Testlerde aynı haritayı tekrar üretebilmek için
    public static void SetEndless(int seed, int depth)
    {
        EndlessSeed = seed;
        EndlessDepth = depth;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        EndlessDepth = 1;
        EndlessSeed = 12345;
        EndlessScore = 0;
        fallback = null;
    }
}

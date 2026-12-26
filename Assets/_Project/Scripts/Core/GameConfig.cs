using System;
using UnityEngine;

// Oyunun genel ayarları: bölüm listesi, zorluk profilleri ve sahneler arası yaşayan sistemlerin prefab'ı.
// Resources klasöründe tek bir asset olarak durur; sahneler birbirine bağımlı olmadan aynı veriyi kullanır.
[CreateAssetMenu(fileName = "GameConfig", menuName = "SHUTTER/Game Config")]
public class GameConfig : ScriptableObject
{
    [Serializable]
    public class LevelInfo
    {
        public string sceneName;
        public string title;
        [TextArea] public string story;
        [Tooltip("Bu sürenin altında bitirilirse tam zaman puanı alınır (saniye).")]
        public float parTime = 120f;
    }

    public LevelInfo[] levels;
    [Tooltip("Rastgele üretilen müze (Sonsuz Gece modu) sahnesi")]
    public LevelInfo endless;
    public DifficultyProfile[] difficulties;
    public GameObject persistentSystems; // ses, müzik, sahne geçişi, başarım bildirimi

    private static GameConfig instance;
    public static GameConfig Instance
    {
        get
        {
            if (instance == null) instance = Resources.Load<GameConfig>("GameConfig");
            return instance;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void SpawnPersistentSystems()
    {
        if (Instance == null || Instance.persistentSystems == null) return;
        GameObject systems = Instantiate(Instance.persistentSystems);
        systems.name = "PersistentSystems";
        DontDestroyOnLoad(systems);
    }
}

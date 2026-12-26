using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class LevelRecord
{
    public int bestScore;
    public float bestTime;
    public int bestRank = -1; // -1: hiç bitirilmedi
}

[Serializable]
public class SaveData
{
    public int version = 1;
    public int unlockedLevels = 1;
    public List<LevelRecord> records = new List<LevelRecord>();
    public int bestEndlessDepth;
    public int bestEndlessScore;
    public List<string> achievements = new List<string>();
    // Ömür boyu istatistikler
    public int relics, flashes, enemiesFlashed, deaths, levelsCompleted, coinsThrown, distractions, timesSpotted;
    public float playTime;

    public LevelRecord RecordFor(int level)
    {
        while (records.Count <= level) records.Add(new LevelRecord());
        return records[level];
    }
}

// İlerleme kaydı: JSON dosyası olarak saklanır. Dosya yoksa veya bozuksa oyun temiz bir kayıtla açılır (çökmez).
public static class SaveSystem
{
    private static SaveData data;
    public static string PathOverride; // testler oyuncunun gerçek kaydına dokunmasın diye
    private static string FilePath => PathOverride ?? Path.Combine(Application.persistentDataPath, "shutter_save.json");

    public static SaveData Data => data ??= Load();

    private static SaveData Load()
    {
        try
        {
            if (File.Exists(FilePath)) return Sanitize(JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath)));
        }
        catch (Exception e)
        {
            Debug.LogWarning("Kayıt okunamadı, yeni kayıt açılıyor: " + e.Message);
        }
        return new SaveData();
    }

    private static SaveData Sanitize(SaveData d)
    {
        if (d == null) return new SaveData();
        d.records ??= new List<LevelRecord>();
        d.achievements ??= new List<string>();
        d.unlockedLevels = Mathf.Max(1, d.unlockedLevels);
        return d;
    }

    public static void Save()
    {
        try
        {
            // Önce geçici dosyaya yaz: kayıt sırasında oyun kapanırsa eski kayıt bozulmaz.
            string temp = FilePath + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(Data, true));
            if (File.Exists(FilePath)) File.Delete(FilePath);
            File.Move(temp, FilePath);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Kayıt yazılamadı: " + e.Message);
        }
    }

    // Bölüm sonucunu işler; yeni rekor kırıldıysa true döner.
    public static bool RecordLevel(int level, ScoreBreakdown score, float time)
    {
        LevelRecord r = Data.RecordFor(level);
        bool isRecord = score.total > r.bestScore;
        r.bestScore = Mathf.Max(r.bestScore, score.total);
        r.bestTime = r.bestRank < 0 ? time : Mathf.Min(r.bestTime, time);
        r.bestRank = Mathf.Max(r.bestRank, (int)score.rank);
        Data.unlockedLevels = Mathf.Max(Data.unlockedLevels, level + 2);
        Save();
        return isRecord;
    }

    public static void ResetAll()
    {
        data = new SaveData();
        Save();
    }

    public static void ReloadFromDisk() => data = null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => data = null;
}

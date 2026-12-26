using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// Puan, kayıt ve başarım kuralları. Kayıt testleri geçici dosya kullanır, oyuncunun kaydına dokunmaz.
public class ProgressTests
{
    private string previousPath, file;

    [SetUp]
    public void UseTemporarySave()
    {
        previousPath = SaveSystem.PathOverride;
        file = Path.Combine(Application.temporaryCachePath, "shutter_test_save.json");
        File.Delete(file);
        SaveSystem.PathOverride = file;
        SaveSystem.ReloadFromDisk();
    }

    [TearDown]
    public void RestoreSave()
    {
        File.Delete(file);
        SaveSystem.PathOverride = previousPath;
        SaveSystem.ReloadFromDisk();
    }

    private static LevelResult Perfect => new LevelResult { relics = 3, time = 50f, parTime = 90f, multiplier = 1f };

    [Test]
    public void Kusursuz_Oyun_S_Alir()
    {
        ScoreBreakdown s = ScoreCalculator.Calculate(Perfect);
        Assert.AreEqual(Rank.S, s.rank);
        Assert.AreEqual(3 * 500 + 1500 + 2000 + 1000, s.total);
    }

    [Test]
    public void Puan_SifirinAltinaInmez_ZorlukNotuSisirmez()
    {
        var bad = new LevelResult { relics = 0, time = 9999f, parTime = 90f, detections = 50, damageTaken = 20, multiplier = 1.5f };
        ScoreBreakdown s = ScoreCalculator.Calculate(bad);
        Assert.AreEqual(0, s.total);
        Assert.AreEqual(Rank.D, s.rank);
        LevelResult hard = Perfect;
        hard.detections = 3;
        Rank normal = ScoreCalculator.Calculate(hard).rank;
        hard.multiplier = 1.5f;
        Assert.AreEqual(normal, ScoreCalculator.Calculate(hard).rank);
    }

    [Test]
    public void SurePuani_DogrusalAzalir()
    {
        LevelResult r = Perfect;
        r.time = r.parTime * 1.75f; // hedef ile 2,5 katının tam ortası
        Assert.AreEqual(ScoreCalculator.MaxTime / 2, ScoreCalculator.Calculate(r).timePoints, 1);
    }

    [Test]
    public void Kayit_DisktenGeriOkunur_EnIyilerSaklanir()
    {
        ScoreBreakdown good = ScoreCalculator.Calculate(Perfect);
        Assert.IsTrue(SaveSystem.RecordLevel(0, good, 50f));
        LevelResult worse = Perfect;
        worse.detections = 4;
        Assert.IsFalse(SaveSystem.RecordLevel(0, ScoreCalculator.Calculate(worse), 80f));

        SaveSystem.ReloadFromDisk();
        LevelRecord record = SaveSystem.Data.RecordFor(0);
        Assert.AreEqual(good.total, record.bestScore);
        Assert.AreEqual(50f, record.bestTime, 0.001f);
        Assert.AreEqual((int)Rank.S, record.bestRank);
        Assert.AreEqual(2, SaveSystem.Data.unlockedLevels);
    }

    [Test]
    public void BozukKayit_OyunuCokertmez()
    {
        File.WriteAllText(file, "{ bozuk ");
        SaveSystem.ReloadFromDisk();
        LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("Kayıt okunamadı"));
        Assert.AreEqual(1, SaveSystem.Data.unlockedLevels);
    }

    [Test]
    public void Basarim_BirKezAcilir()
    {
        int raised = 0;
        void Count(Achievement a, int i) => raised++;
        Achievements.OnUnlocked += Count;
        Achievements.Unlock("ghost");
        Achievements.Unlock("ghost");
        Achievements.OnUnlocked -= Count;
        Assert.AreEqual(1, raised);
        Assert.IsTrue(Achievements.IsUnlocked("ghost"));
    }

    [Test]
    public void TurkceMetin_BuyukIVeSure()
    {
        Assert.AreEqual("İKİ IŞIK", TurkishText.Upper("iki ışık"));
        Assert.AreEqual("02:05", TurkishText.Time(125.9f));
        Assert.AreEqual("12.500", TurkishText.Score(12500));
    }
}

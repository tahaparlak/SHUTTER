using UnityEngine;

public enum Rank { D, C, B, A, S }

// Bir bölümün ham sonucu
public struct LevelResult
{
    public int relics;
    public float time;
    public float parTime;
    public int detections;   // kaç kez fark edildin
    public int damageTaken;
    public int enemiesFlashed;
    public float multiplier; // zorluk çarpanı
}

public struct ScoreBreakdown
{
    public int relicPoints, timePoints, stealthPoints, healthPoints, photoPoints, total;
    public Rank rank;
}

// Puan kuralları tek yerde ve saf fonksiyon olarak durur -> birim testle doğrulanır.
//   Emanet : 500 x adet
//   Süre   : hedef süre ve altı 1500 puan; hedefin 2,5 katında 0'a doğrusal iner
//   Gizlilik: 2000 - 400 x fark edilme
//   Can    : 1000 - 250 x alınan hasar
//   Fotoğraf: flaşlanan düşman başına 50 (en çok 500)
// Not (S-D) yalnızca süre + gizlilik + can puanına bakar; zorluk çarpanı notu şişirmez.
public static class ScoreCalculator
{
    public const int MaxTime = 1500, MaxStealth = 2000, MaxHealth = 1000, MaxPhoto = 500;

    public static ScoreBreakdown Calculate(LevelResult r)
    {
        var s = new ScoreBreakdown
        {
            relicPoints = r.relics * 500,
            timePoints = Mathf.RoundToInt(MaxTime * Mathf.Clamp01(1f - (r.time - r.parTime) / Mathf.Max(1f, r.parTime * 1.5f))),
            stealthPoints = Mathf.Max(0, MaxStealth - 400 * r.detections),
            healthPoints = Mathf.Max(0, MaxHealth - 250 * r.damageTaken),
            photoPoints = Mathf.Min(MaxPhoto, 50 * r.enemiesFlashed),
        };
        int skill = s.timePoints + s.stealthPoints + s.healthPoints;
        s.total = Mathf.RoundToInt((s.relicPoints + skill + s.photoPoints) * Mathf.Max(0f, r.multiplier));
        s.rank = RankFor((float)skill / (MaxTime + MaxStealth + MaxHealth));
        return s;
    }

    public static Rank RankFor(float ratio) =>
        ratio >= 0.9f ? Rank.S : ratio >= 0.72f ? Rank.A : ratio >= 0.5f ? Rank.B : ratio >= 0.3f ? Rank.C : Rank.D;
}

using System;
using UnityEngine;

public class Achievement
{
    public readonly string Id, Title, Description;
    public Achievement(string id, string title, string description) { Id = id; Title = title; Description = description; }
}

// Başarım listesi ve kilit açma. Koşulları AchievementTracker denetler.
// Listedeki sıra, arayüzdeki madalya görsellerinin sırasıyla aynıdır.
public static class Achievements
{
    public static readonly Achievement[] All =
    {
        new Achievement("first_photo",  "İlk Kare",            "Bir düşmanı flaşla yakala."),
        new Achievement("ghost",        "Gölge Gibi",          "Bir bölümü hiç fark edilmeden bitir."),
        new Achievement("untouched",    "Dokunulmaz",          "Bir bölümü hasar almadan bitir."),
        new Achievement("double",       "Tek Karede İki",      "Tek flaşla iki düşmanı birden yakala."),
        new Achievement("coin_master",  "Bozuk Para Ustası",   "Para atarak düşmanları 10 kez oyala."),
        new Achievement("archaeologist","Baş Arkeolog",        "Üç bölümün hepsini tamamla."),
        new Achievement("speed",        "Hızlı Çekim",         "Bir bölümü hedef sürenin altında bitir."),
        new Achievement("nightmare",    "Kâbus Avcısı",        "Bir bölümü ZOR seviyede bitir."),
        new Achievement("rank_s",       "Kusursuz Poz",        "Bir bölümden S notu al."),
        new Achievement("staredown",    "Göz Göze",            "Horus Nöbetçisi'ni bakışlarınla toplam 10 saniye dondur."),
        new Achievement("darkness",     "Zifiri Karanlık",     "Bir bölümü feneri hiç yakmadan bitir."),
        new Achievement("endless",      "Sonsuz Gece",         "Sonsuz Gece'de 3. salona ulaş."),
    };

    public static event Action<Achievement, int> OnUnlocked; // (başarım, sırası)

    public static bool IsUnlocked(string id) => SaveSystem.Data.achievements.Contains(id);

    public static void Unlock(string id)
    {
        if (IsUnlocked(id)) return;
        int index = Array.FindIndex(All, a => a.Id == id);
        if (index < 0) { Debug.LogWarning("Bilinmeyen başarım: " + id); return; }
        SaveSystem.Data.achievements.Add(id);
        SaveSystem.Save();
        OnUnlocked?.Invoke(All[index], index);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => OnUnlocked = null;
}

using System.Globalization;
using UnityEngine;

// Türkçe metin yardımcıları: "i" harfinin büyüğü "İ" olmalı; süre ve puan biçimleri tek yerde.
public static class TurkishText
{
    public static readonly CultureInfo Culture = CreateCulture();

    public static string Upper(string s) => s.ToUpper(Culture);
    public static string Time(float seconds)
    {
        int s = Mathf.Max(0, Mathf.FloorToInt(seconds));
        return $"{s / 60:00}:{s % 60:00}";
    }
    public static string Score(int value) => value.ToString("#,0", Culture);
    public static string RankName(int rank) => rank < 0 ? "-" : ((Rank)rank).ToString();

    private static CultureInfo CreateCulture()
    {
        try { return new CultureInfo("tr-TR"); }
        catch (CultureNotFoundException) { return CultureInfo.InvariantCulture; }
    }
}

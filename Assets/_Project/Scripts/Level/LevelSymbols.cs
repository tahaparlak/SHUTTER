// Metin haritasındaki işaretlerin sözlüğü. Harita dosyası, üretici ve denetleyici aynı kuralları kullanır.
//   #  duvar      .  zemin      (boşluk) harita dışı      P  oyuncu      E  çıkış
//   R  emanet     B  kandil yağı    H  yaşam iksiri    C  para kesesi    D  ışık mühürlü kapı    T  diken tuzağı
//   G/g  Anubis Muhafızı (normal/seçkin)    W/w  Firavun Hayaleti (normal/seçkin)    S  Horus Nöbetçisi
//   I  sütun   A  Anubis sandığı (2 hücre)   K  lahit   V  vitrin   F  mangal   J  kanopik çömlek   v  vazo
//   o  ip bariyer (2 hücre)   X  moloz   _  büyük dekorun kapladığı ikinci hücre   1/2  zemin madalyonu   M  ay ışığı
public static class LevelSymbols
{
    public const char Wall = '#', Floor = '.', Empty = ' ', Player = 'P', Exit = 'E', Relic = 'R', Door = 'D';
    public const string Solid = "#IAKVFJvoX_"; // üzerinden yürünemeyen işaretler
    public const string Tall = "IKA_"; // gövdesi bir üstteki hücreyi de kaplayan yüksek dekorlar

    public static bool IsWall(char c) => c == Wall;
    public static bool IsFloor(char c) => c != Wall && c != Empty;
    public static bool IsWalkable(char c) => c != Empty && Solid.IndexOf(c) < 0;
    public static bool IsTall(char c) => Tall.IndexOf(c) >= 0;

    // Haritadaki bir hücreden geçilebilir mi? (satır 0 = üst) Sütun gövdesinin durduğu hücre boş görünse de kapalıdır.
    public static bool IsWalkable(string[] rows, int x, int y)
    {
        if (y < 0 || y >= rows.Length || x < 0 || x >= rows[y].Length || !IsWalkable(rows[y][x])) return false;
        return y + 1 >= rows.Length || x >= rows[y + 1].Length || !IsTall(rows[y + 1][x]);
    }
}

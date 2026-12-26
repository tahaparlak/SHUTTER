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

    public static bool IsWall(char c) => c == Wall;
    public static bool IsFloor(char c) => c != Wall && c != Empty;
    public static bool IsWalkable(char c) => c != Empty && Solid.IndexOf(c) < 0;
}

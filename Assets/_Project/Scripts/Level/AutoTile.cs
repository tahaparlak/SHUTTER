using System;
using System.Collections.Generic;

// Otomatik karo seçimi (47'lik "blob" tekniği): hücrenin 8 komşusu bir bit maskesine çevrilir,
// maske de kenar/köşe görselinin sırasını verir. Haritayı çizen kişi köşe seçmekle uğraşmaz.
//   Bitler: K=1 KD=2 D=4 GD=8 G=16 GB=32 B=64 KB=128   (bit açık = komşu aynı türden)
public static class AutoTile
{
    public const int Count = 47;
    private static readonly int[] IndexOfMask = BuildTable();

    // Köşe bitinin görsel etkisi yalnızca iki yanındaki kenar da doluysa vardır; yoksa yok sayılır.
    // Bu sadeleştirme 256 olasılığı 47 farklı görsele indirir.
    public static int Normalize(int mask)
    {
        const int N = 1, NE = 2, E = 4, SE = 8, S = 16, SW = 32, W = 64, NW = 128;
        if ((mask & (N | E)) != (N | E)) mask &= ~NE;
        if ((mask & (S | E)) != (S | E)) mask &= ~SE;
        if ((mask & (S | W)) != (S | W)) mask &= ~SW;
        if ((mask & (N | W)) != (N | W)) mask &= ~NW;
        return mask;
    }

    // same(dx, dy): (dx sağa, dy yukarı) komşusu aynı türden mi?
    public static int IndexFor(Func<int, int, bool> same)
    {
        int mask = 0;
        if (same(0, 1)) mask |= 1;
        if (same(1, 1)) mask |= 2;
        if (same(1, 0)) mask |= 4;
        if (same(1, -1)) mask |= 8;
        if (same(0, -1)) mask |= 16;
        if (same(-1, -1)) mask |= 32;
        if (same(-1, 0)) mask |= 64;
        if (same(-1, 1)) mask |= 128;
        return IndexOfMask[Normalize(mask)];
    }

    private static int[] BuildTable()
    {
        var unique = new SortedSet<int>();
        for (int m = 0; m < 256; m++) unique.Add(Normalize(m));
        var table = new int[256];
        int i = 0;
        foreach (int m in unique) table[m] = i++;
        return table;
    }
}

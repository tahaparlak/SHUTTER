using System.Collections.Generic;
using UnityEngine;

// Haritanın oynanabilir olduğunu denetler: sınırlar kapalı mı, oyuncu her emanete ve çıkışa ulaşabiliyor mu?
// Hem birim testler hem de rastgele harita üreticisi kullanır (kapılar flaşla açıldığı için geçilebilir sayılır).
public static class LevelValidator
{
    public static List<string> Validate(string[] rows)
    {
        var errors = new List<string>();
        if (rows == null || rows.Length < 3) { errors.Add("Harita boş."); return errors; }

        int width = rows[0].Length;
        Vector2Int? player = null, exit = null;
        var relics = new List<Vector2Int>();
        var others = new List<Vector2Int>(); // düşman, tuzak ve toplananlar
        for (int y = 0; y < rows.Length; y++)
        {
            if (rows[y].Length != width) errors.Add($"Satır {y + 1} uzunluğu {rows[y].Length}, beklenen {width}.");
            for (int x = 0; x < rows[y].Length; x++)
            {
                char c = rows[y][x];
                bool border = y == 0 || y == rows.Length - 1 || x == 0 || x == rows[y].Length - 1;
                if (border && LevelSymbols.IsFloor(c)) errors.Add($"Sınır açık: satır {y + 1}, sütun {x + 1}.");
                if (c == LevelSymbols.Door && LeadsNowhere(rows, x, y)) errors.Add($"Kapı duvara açılıyor: satır {y + 1}, sütun {x + 1}.");
                if (c == LevelSymbols.Relic) relics.Add(new Vector2Int(x, y));
                if ("GgWwSBHCT".IndexOf(c) >= 0) others.Add(new Vector2Int(x, y));
                if (c == LevelSymbols.Player) { if (player != null) errors.Add("Birden fazla P var."); player = new Vector2Int(x, y); }
                if (c == LevelSymbols.Exit) { if (exit != null) errors.Add("Birden fazla E var."); exit = new Vector2Int(x, y); }
            }
        }
        if (player == null) errors.Add("Oyuncu başlangıcı (P) yok.");
        if (exit == null) errors.Add("Çıkış (E) yok.");
        if (relics.Count == 0) errors.Add("Hiç emanet (R) yok.");
        if (errors.Count > 0) return errors;

        Dictionary<Vector2Int, int> reachable = FloodFill(rows, player.Value);
        if (!reachable.ContainsKey(exit.Value)) errors.Add("Çıkışa ulaşılamıyor.");
        foreach (Vector2Int r in relics)
            if (!reachable.ContainsKey(r)) errors.Add($"Emanete ulaşılamıyor: satır {r.y + 1}, sütun {r.x + 1}.");
        foreach (Vector2Int o in others)
            if (!reachable.ContainsKey(o)) errors.Add($"Kapalı yerde kalan işaret '{rows[o.y][o.x]}': satır {o.y + 1}, sütun {o.x + 1}.");
        return errors;
    }

    // Kapı bir yere açılmalı: karşılıklı iki yanı (üst-alt ya da sol-sağ) yürünebilir olmalıdır.
    private static bool LeadsNowhere(string[] rows, int x, int y)
    {
        bool Open(int cx, int cy) => LevelSymbols.IsWalkable(rows, cx, cy);
        return !(Open(x, y - 1) && Open(x, y + 1)) && !(Open(x - 1, y) && Open(x + 1, y));
    }

    // Genişlik öncelikli arama (BFS): başlangıçtan ulaşılan her hücre ve adım uzaklığı.
    public static Dictionary<Vector2Int, int> FloodFill(string[] rows, Vector2Int start)
    {
        var distance = new Dictionary<Vector2Int, int> { [start] = 0 };
        var queue = new Queue<Vector2Int>();
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            Vector2Int c = queue.Dequeue();
            foreach (Vector2Int d in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
            {
                Vector2Int n = c + d;
                if (distance.ContainsKey(n) || !LevelSymbols.IsWalkable(rows, n.x, n.y)) continue;
                distance[n] = distance[c] + 1;
                queue.Enqueue(n);
            }
        }
        return distance;
    }
}

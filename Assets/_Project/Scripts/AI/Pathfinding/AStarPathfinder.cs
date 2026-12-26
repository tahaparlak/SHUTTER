using System;
using System.Collections.Generic;
using UnityEngine;

// A* yol bulma (8 yön). Saf C#: sahneyi bilmez, yalnızca "bu hücre yürünebilir mi?" diye sorar -> test edilebilir.
//   f = g (başlangıçtan buraya gerçek maliyet) + h (buradan hedefe tahmini maliyet, octile mesafe)
public static class AStarPathfinder
{
    private const float StraightCost = 1f;
    private const float DiagonalCost = 1.4142f;
    private const int MaxIterations = 8000; // güvenlik sınırı

    private static readonly Vector2Int[] Directions =
    {
        new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1),
        new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
    };

    // Her aramada yeni koleksiyon ayırmamak için tekrar kullanılır (Unity ana iş parçacığında çalışır).
    private static readonly BinaryHeap<Vector2Int> Open = new BinaryHeap<Vector2Int>();
    private static readonly HashSet<Vector2Int> Closed = new HashSet<Vector2Int>();
    private static readonly Dictionary<Vector2Int, Vector2Int> CameFrom = new Dictionary<Vector2Int, Vector2Int>();
    private static readonly Dictionary<Vector2Int, float> G = new Dictionary<Vector2Int, float>();

    public static int LastExpanded { get; private set; } // F1 ekranı için: son aramada açılan hücre sayısı

    public static List<Vector2Int> FindPath(Func<Vector2Int, bool> isWalkable, Vector2Int start, Vector2Int goal)
    {
        Open.Clear(); Closed.Clear(); CameFrom.Clear(); G.Clear();
        G[start] = 0f;
        Open.Push(start, Heuristic(start, goal));

        int iterations = 0;
        while (Open.Count > 0 && iterations++ < MaxIterations)
        {
            Vector2Int current = Open.Pop();             // f değeri en düşük hücre
            if (current == goal) { LastExpanded = Closed.Count; return Reconstruct(current); }
            if (!Closed.Add(current)) continue;          // eski (daha pahalı) kopya: atla

            foreach (Vector2Int dir in Directions)
            {
                Vector2Int next = current + dir;
                if (Closed.Contains(next) || !isWalkable(next)) continue;

                bool diagonal = dir.x != 0 && dir.y != 0;
                // Köşe kesmeyi engelle: çapraz giderken iki yan hücre de boş olmalı
                if (diagonal && (!isWalkable(new Vector2Int(next.x, current.y)) || !isWalkable(new Vector2Int(current.x, next.y))))
                    continue;

                float cost = G[current] + (diagonal ? DiagonalCost : StraightCost);
                if (G.TryGetValue(next, out float known) && cost >= known) continue;
                CameFrom[next] = current;
                G[next] = cost;
                Open.Push(next, cost + Heuristic(next, goal));
            }
        }
        LastExpanded = Closed.Count;
        return null; // yol yok
    }

    // Octile mesafe: 8 yönlü ızgarada gerçeği asla aşmayan tahmin -> bulunan yol en kısadır.
    public static float Heuristic(Vector2Int a, Vector2Int b)
    {
        int dx = Mathf.Abs(a.x - b.x), dy = Mathf.Abs(a.y - b.y);
        return StraightCost * (dx + dy) + (DiagonalCost - 2f * StraightCost) * Mathf.Min(dx, dy);
    }

    private static List<Vector2Int> Reconstruct(Vector2Int current)
    {
        var path = new List<Vector2Int> { current };
        while (CameFrom.TryGetValue(current, out Vector2Int previous)) path.Add(current = previous);
        path.Reverse();
        return path;
    }
}

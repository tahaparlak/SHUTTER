using System.Collections.Generic;
using UnityEngine;

// Klasik A* algoritması (8 yön). Saf C#, sahneye bağımlı değil; sadece PathGrid'e sorar.
// f = g (başlangıçtan maliyet) + h (hedefe tahmini maliyet, octile mesafe).
public static class AStarPathfinder
{
    private const float StraightCost = 1f;
    private const float DiagonalCost = 1.4142f;
    private const int MaxIterations = 5000; // güvenlik sınırı

    private static readonly Vector2Int[] Directions =
    {
        new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1),
        new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
    };

    public static List<Vector2Int> FindPath(PathGrid grid, Vector2Int start, Vector2Int goal)
    {
        var openList = new List<Vector2Int> { start };
        var closedSet = new HashSet<Vector2Int>();
        var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        var gScore = new Dictionary<Vector2Int, float> { [start] = 0f };
        var fScore = new Dictionary<Vector2Int, float> { [start] = Heuristic(start, goal) };

        int iterations = 0;
        while (openList.Count > 0 && iterations++ < MaxIterations)
        {
            // En düşük f skorlu hücreyi seç (küçük haritada liste yeterli; büyürse PriorityQueue/heap kullanılır)
            int bestIndex = 0;
            for (int i = 1; i < openList.Count; i++)
                if (fScore[openList[i]] < fScore[openList[bestIndex]]) bestIndex = i;

            Vector2Int current = openList[bestIndex];
            if (current == goal) return Reconstruct(cameFrom, current);

            openList.RemoveAt(bestIndex);
            closedSet.Add(current);

            foreach (Vector2Int dir in Directions)
            {
                Vector2Int next = current + dir;
                if (closedSet.Contains(next) || !grid.IsWalkable(next)) continue;

                bool diagonal = dir.x != 0 && dir.y != 0;
                // Köşe kesmeyi engelle: çapraz giderken iki yan hücre de boş olmalı
                if (diagonal && (!grid.IsWalkable(new Vector2Int(current.x + dir.x, current.y)) ||
                                 !grid.IsWalkable(new Vector2Int(current.x, current.y + dir.y))))
                    continue;

                float tentativeG = gScore[current] + (diagonal ? DiagonalCost : StraightCost);
                if (gScore.TryGetValue(next, out float oldG) && tentativeG >= oldG) continue;

                cameFrom[next] = current;
                gScore[next] = tentativeG;
                fScore[next] = tentativeG + Heuristic(next, goal);
                if (!openList.Contains(next)) openList.Add(next);
            }
        }

        return null; // yol yok
    }

    // Octile mesafe: 8 yönlü ızgara için doğru (ve aşırı tahmin etmeyen) sezgisel.
    private static float Heuristic(Vector2Int a, Vector2Int b)
    {
        int dx = Mathf.Abs(a.x - b.x);
        int dy = Mathf.Abs(a.y - b.y);
        return StraightCost * (dx + dy) + (DiagonalCost - 2f * StraightCost) * Mathf.Min(dx, dy);
    }

    private static List<Vector2Int> Reconstruct(Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int current)
    {
        var path = new List<Vector2Int> { current };
        while (cameFrom.TryGetValue(current, out Vector2Int previous))
        {
            current = previous;
            path.Add(current);
        }
        path.Reverse();
        return path;
    }
}

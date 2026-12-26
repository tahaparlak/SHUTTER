using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A* yol bulma ve kullandığı ikili yığın
public class PathfindingTests
{
    // '#' duvar; satır 0 haritanın üstüdür, y bu testlerde aşağı doğru artar.
    private static List<Vector2Int> Find(string[] map, Vector2Int start, Vector2Int goal) =>
        AStarPathfinder.FindPath(c => c.y >= 0 && c.y < map.Length && c.x >= 0 && c.x < map[c.y].Length && map[c.y][c.x] != '#', start, goal);

    private static float Cost(List<Vector2Int> path)
    {
        float total = 0f;
        for (int i = 1; i < path.Count; i++) total += Vector2Int.Distance(path[i - 1], path[i]);
        return total;
    }

    [Test]
    public void BinaryHeap_HerZamanEnKucuguVerir()
    {
        var random = new System.Random(7);
        var heap = new BinaryHeap<int>();
        var expected = new List<int>();
        for (int i = 0; i < 500; i++) { int v = random.Next(1000); expected.Add(v); heap.Push(v, v); }
        expected.Sort();
        foreach (int e in expected) Assert.AreEqual(e, heap.Pop());
        Assert.AreEqual(0, heap.Count);
    }

    [Test]
    public void BosAlanda_CaprazGider()
    {
        var path = Find(new[] { "....", "....", "....", "...." }, Vector2Int.zero, new Vector2Int(3, 3));
        Assert.AreEqual(4, path.Count);
        Assert.AreEqual(3f * Mathf.Sqrt(2f), Cost(path), 0.001f);
    }

    [Test]
    public void Duvarin_Etrafindan_EnKisaYoluBulur()
    {
        string[] map = { ".....", ".###.", ".#...", ".#.#.", "....." };
        var path = Find(map, new Vector2Int(0, 0), new Vector2Int(2, 2));
        Assert.AreEqual(new Vector2Int(2, 2), path[path.Count - 1]);
        foreach (Vector2Int c in path) Assert.AreNotEqual('#', map[c.y][c.x]);
        Assert.AreEqual(8f, Cost(path), 0.001f); // köşe kesemediği için 8 düz adım
    }

    [Test]
    public void IkiDuvarinArasindan_KoseKesmez()
    {
        Assert.IsNull(Find(new[] { ".#", "#." }, Vector2Int.zero, Vector2Int.one));
    }

    [Test]
    public void KapaliHedefte_NullDoner()
    {
        Assert.IsNull(Find(new[] { "..#.", "..##", "...." }, Vector2Int.zero, new Vector2Int(3, 0)));
    }

    [Test]
    public void Sezgisel_GercekMaliyetiAsmaz()
    {
        var random = new System.Random(3);
        for (int i = 0; i < 40; i++)
        {
            var map = new string[14];
            for (int y = 0; y < 14; y++) { var row = new char[14]; for (int x = 0; x < 14; x++) row[x] = random.NextDouble() < 0.25 ? '#' : '.'; map[y] = new string(row); }
            Vector2Int start = Vector2Int.zero, goal = new Vector2Int(13, 13);
            var path = Find(map, start, goal);
            if (path != null) Assert.LessOrEqual(AStarPathfinder.Heuristic(start, goal), Cost(path) + 0.01f);
        }
    }

    // Eski yolun sonuna gelindiği anda hedef değişmişse düşman "vardım" sanıp donmamalı.
    [Test]
    public void YolTakibi_HedefDegisinceDonmaz()
    {
        const System.Reflection.BindingFlags hidden = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        var go = new GameObject("Takipci", typeof(Rigidbody2D), typeof(EnemyPathFollower));
        try
        {
            var body = go.GetComponent<Rigidbody2D>();
            var mover = go.GetComponent<EnemyPathFollower>();
            typeof(EnemyPathFollower).GetMethod("Awake", hidden).Invoke(mover, null);
            var follow = typeof(EnemyPathFollower).GetMethod("FollowPath", hidden);

            mover.MoveTo(new Vector2(1f, 0f), 3f);
            mover.MoveTo(new Vector2(3f, 0f), 3f); // yeniden hesaplama süresi dolmadan hedef değişti
            body.position = new Vector2(1f, 0f);   // eski yolun sonu
            follow.Invoke(mover, null);

            Assert.IsFalse(mover.HasArrived);
            Assert.IsTrue(mover.IsMoving);
            Assert.AreEqual(3f, mover.CurrentPath[mover.CurrentPath.Count - 1].x, 0.001f);
        }
        finally { Object.DestroyImmediate(go); }
    }
}

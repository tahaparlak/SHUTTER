using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Sonsuz Gece modu için rastgele müze üretir. Yöntem: İkili Uzay Bölme (BSP).
//  1) Alan art arda ikiye bölünür, her parçaya bir salon kazılır.
//  2) Bölme ağacında kardeş parçalar koridorla birleştirilir -> tüm salonların bağlı olduğu garanti edilir.
//  3) Birkaç ek koridor döngü yaratır (kaçış yolu kalsın diye).
//  4) Çıkış, oyuncudan BFS ile en uzak salona; emanetler diğer salonlara konur.
//  5) LevelValidator sonucu denetler; hatalıysa yeni tohumla tekrar denenir.
// Aynı tohum (seed) her zaman aynı haritayı verir.
public class LevelGenerator
{
    private class Node
    {
        public RectInt Area, Room;
        public Node Left, Right;
        public bool IsLeaf => Left == null;
    }

    private const int MinLeaf = 10;
    private readonly System.Random random;
    private readonly char[,] grid;
    private readonly int width, height, depth;
    private readonly List<RectInt> rooms = new List<RectInt>();

    private LevelGenerator(int seed, int depth)
    {
        random = new System.Random(seed);
        this.depth = Mathf.Max(1, depth);
        width = Mathf.Min(58, 36 + this.depth * 4);
        height = Mathf.Min(38, 24 + this.depth * 2);
        grid = new char[width, height];
        for (int x = 0; x < width; x++) for (int y = 0; y < height; y++) grid[x, y] = LevelSymbols.Wall;
    }

    public static string[] Generate(int seed, int depth)
    {
        string[] rows = null;
        for (int attempt = 0; attempt < 40; attempt++)
        {
            rows = new LevelGenerator(unchecked(seed + attempt * 7919), depth).Build();
            if (rows != null && LevelValidator.Validate(rows).Count == 0) return rows;
        }
        Debug.LogError("LevelGenerator: 40 denemede geçerli harita üretilemedi.");
        return rows;
    }

    private string[] Build()
    {
        var root = new Node { Area = new RectInt(1, 1, width - 2, height - 2) };
        Split(root, 0);
        CarveRooms(root);
        Connect(root);
        AddLoops();
        if (rooms.Count < 4) return null;
        return Populate() ? ToRows() : null;
    }

    // ---- 1) Bölme ve salonlar ----
    private void Split(Node node, int level)
    {
        bool canSplitX = node.Area.width >= MinLeaf * 2, canSplitY = node.Area.height >= MinLeaf * 2 - 2;
        if (level >= 5 || !canSplitX && !canSplitY) return;
        bool vertical = canSplitX && (!canSplitY || node.Area.width > node.Area.height * 1.2f || random.NextDouble() < 0.4);
        RectInt a = node.Area;
        if (vertical)
        {
            int cut = random.Next(MinLeaf, a.width - MinLeaf + 1);
            node.Left = new Node { Area = new RectInt(a.x, a.y, cut, a.height) };
            node.Right = new Node { Area = new RectInt(a.x + cut, a.y, a.width - cut, a.height) };
        }
        else
        {
            int min = MinLeaf - 1, cut = random.Next(min, a.height - min + 1);
            node.Left = new Node { Area = new RectInt(a.x, a.y, a.width, cut) };
            node.Right = new Node { Area = new RectInt(a.x, a.y + cut, a.width, a.height - cut) };
        }
        Split(node.Left, level + 1);
        Split(node.Right, level + 1);
    }

    private void CarveRooms(Node node)
    {
        if (!node.IsLeaf)
        {
            CarveRooms(node.Left);
            CarveRooms(node.Right);
            node.Room = random.Next(2) == 0 ? node.Left.Room : node.Right.Room;
            return;
        }
        RectInt a = node.Area;
        int w = random.Next(Mathf.Min(6, a.width - 2), Mathf.Min(13, a.width - 1)), h = random.Next(Mathf.Min(5, a.height - 2), Mathf.Min(10, a.height - 1));
        node.Room = new RectInt(a.x + random.Next(0, a.width - w), a.y + 1 + random.Next(0, Mathf.Max(1, a.height - h - 1)), w, h);
        rooms.Add(node.Room);
        Fill(node.Room);
    }

    private void Fill(RectInt r)
    {
        for (int x = r.xMin; x < r.xMax; x++) for (int y = r.yMin; y < r.yMax; y++)
            if (x > 0 && y > 0 && x < width - 1 && y < height - 1) grid[x, y] = LevelSymbols.Floor;
    }

    // ---- 2-3) Koridorlar ----
    private void Connect(Node node)
    {
        if (node.IsLeaf) return;
        Connect(node.Left);
        Connect(node.Right);
        Corridor(Center(node.Left.Room), Center(node.Right.Room), random.NextDouble() < 0.35);
    }

    private void AddLoops()
    {
        int extra = Mathf.Max(1, rooms.Count / 4);
        for (int i = 0; i < extra; i++)
            Corridor(Center(rooms[random.Next(rooms.Count)]), Center(rooms[random.Next(rooms.Count)]), false);
    }

    private void Corridor(Vector2Int a, Vector2Int b, bool narrowWithDoor)
    {
        int size = narrowWithDoor ? 1 : 2;
        bool xFirst = random.Next(2) == 0;
        var corner = xFirst ? new Vector2Int(b.x, a.y) : new Vector2Int(a.x, b.y);
        var before = narrowWithDoor ? (char[,])grid.Clone() : null;
        Line(a, corner, size);
        Line(corner, b, size);
        if (narrowWithDoor) PlaceDoor(before);
    }

    private void Line(Vector2Int a, Vector2Int b, int size) =>
        Fill(new RectInt(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Abs(a.x - b.x) + size, Mathf.Abs(a.y - b.y) + size));

    // Kapı yalnızca yeni kazılmış, iki yanı duvar olan tek hücrelik geçide konur.
    private void PlaceDoor(char[,] before)
    {
        var candidates = new List<Vector2Int>();
        for (int x = 2; x < width - 2; x++) for (int y = 2; y < height - 2; y++)
        {
            if (before[x, y] != LevelSymbols.Wall || grid[x, y] != LevelSymbols.Floor) continue;
            bool wallLR = grid[x - 1, y] == '#' && grid[x + 1, y] == '#' && grid[x, y - 1] == '.' && grid[x, y + 1] == '.';
            bool wallUD = grid[x, y - 1] == '#' && grid[x, y + 1] == '#' && grid[x - 1, y] == '.' && grid[x + 1, y] == '.';
            if (wallLR || wallUD) candidates.Add(new Vector2Int(x, y));
        }
        if (candidates.Count == 0) return;
        Vector2Int c = candidates[random.Next(candidates.Count)];
        grid[c.x, c.y] = LevelSymbols.Door;
    }

    // ---- 4) Yerleştirme ----
    private bool Populate()
    {
        RectInt start = rooms.OrderBy(r => r.x + r.y).First();
        Vector2Int player = Center(start);
        grid[player.x, player.y] = LevelSymbols.Player;

        Dictionary<Vector2Int, int> distance = LevelValidator.FloodFill(ToRows(), player);
        List<RectInt> byDistance = rooms.Where(r => !r.Equals(start))
            .OrderByDescending(r => distance.TryGetValue(Center(r), out int d) ? d : -1).ToList();

        if (!PlaceExit(byDistance)) return false;

        // Emanetler: çıkış salonu hariç uzak salonlardan
        int relics = Mathf.Min(6, 3 + depth / 2);
        for (int i = 0; i < relics; i++) PlaceIn(byDistance[1 + i % (byDistance.Count - 1)], LevelSymbols.Relic, 1);

        for (int i = 0; i < byDistance.Count; i++) Decorate(byDistance[i], i);
        PlaceEnemies(byDistance);

        for (int i = 0; i < 2 + depth / 2; i++) PlaceIn(Pick(byDistance), 'B', 0);
        for (int i = 0; i < 1 + depth / 3; i++) PlaceIn(Pick(byDistance), 'H', 0);
        for (int i = 0; i < 2; i++) PlaceIn(Pick(byDistance), 'C', 0);
        for (int i = 0; i < 2 + depth; i++) PlaceIn(Pick(byDistance), 'T', 0);
        return true;
    }

    // Çıkış kapısı büyük olduğu için üstü duvar olan, iki yanı boş bir hücre ister.
    private bool PlaceExit(List<RectInt> byDistance)
    {
        foreach (RectInt r in byDistance)
            for (int x = r.xMin + 1; x < r.xMax - 1; x++)
            {
                int y = r.yMax - 1;
                bool wallAbove = grid[x - 1, y + 1] == '#' && grid[x, y + 1] == '#' && grid[x + 1, y + 1] == '#';
                bool free = grid[x - 1, y] == '.' && grid[x, y] == '.' && grid[x + 1, y] == '.' && grid[x, y - 1] == '.';
                if (!wallAbove || !free) continue;
                grid[x, y] = LevelSymbols.Exit;
                byDistance.Remove(r);
                byDistance.Insert(0, r);
                return true;
            }
        return false;
    }

    private void Decorate(RectInt r, int index)
    {
        Vector2Int c = Center(r);
        if (r.width >= 7 && r.height >= 6)
        {
            // Büyük salon: köşelerde sütunlar, ortada madalyon
            foreach (int sx in new[] { r.xMin + 1, r.xMax - 2 })
                foreach (int sy in new[] { r.yMin + 1, r.yMax - 2 })
                    if (IsOpen(sx, sy, 1)) grid[sx, sy] = 'I';
            if (grid[c.x, c.y] == '.') grid[c.x, c.y] = index % 2 == 0 ? '1' : '2';
        }
        if (random.NextDouble() < 0.75) PlaceIn(r, 'F', 1);
        if (random.NextDouble() < 0.5) PlaceIn(r, 'M', 1);
        string props = "KVJvX";
        for (int i = 0; i < 2; i++) PlaceAgainstWall(r, props[random.Next(props.Length)]);
    }

    private void PlaceEnemies(List<RectInt> targets)
    {
        int count = Mathf.Min(12, 3 + depth);
        for (int i = 0; i < count; i++)
        {
            double roll = random.NextDouble();
            char symbol = depth >= 2 && roll < 0.18 ? 'S' : roll < 0.45 ? (depth >= 3 ? 'w' : 'W') : random.NextDouble() < depth * 0.15 ? 'g' : 'G';
            PlaceIn(targets[i % targets.Count], symbol, 1);
        }
    }

    private RectInt Pick(List<RectInt> list) => list[random.Next(list.Count)];
    private static Vector2Int Center(RectInt r) => new Vector2Int(r.x + r.width / 2, r.y + r.height / 2);

    private bool IsOpen(int x, int y, int margin)
    {
        if (y > 0 && LevelSymbols.IsTall(grid[x, y - 1])) return false; // altındaki sütunun gövdesi burada duruyor
        for (int dx = -margin; dx <= margin; dx++) for (int dy = -margin; dy <= margin; dy++)
        {
            int nx = x + dx, ny = y + dy;
            if (nx < 0 || ny < 0 || nx >= width || ny >= height || grid[nx, ny] != LevelSymbols.Floor) return false;
        }
        return true;
    }

    private void PlaceIn(RectInt r, char symbol, int margin)
    {
        for (int attempt = 0; attempt < 30; attempt++)
        {
            int x = random.Next(r.xMin, r.xMax), y = random.Next(r.yMin, r.yMax);
            if (!IsOpen(x, y, attempt < 20 ? margin : 0)) continue;
            grid[x, y] = symbol;
            return;
        }
    }

    // Lahit, vitrin gibi parçalar üst duvara yaslanır; geçitleri kapatmasın diye kapı yanına konmaz.
    private void PlaceAgainstWall(RectInt r, char symbol)
    {
        for (int attempt = 0; attempt < 12; attempt++)
        {
            int x = random.Next(r.xMin, r.xMax), y = r.yMax - 1;
            if (grid[x, y] != '.' || grid[x, y + 1] != '#' || grid[x, y - 1] != '.' || grid[x - 1, y] == 'E' || grid[x + 1, y] == 'E') continue;
            grid[x, y] = symbol;
            return;
        }
    }

    private string[] ToRows() // satır 0 = haritanın üstü
    {
        var rows = new string[height];
        var line = new char[width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++) line[x] = grid[x, height - 1 - y];
            rows[y] = new string(line);
        }
        return rows;
    }
}

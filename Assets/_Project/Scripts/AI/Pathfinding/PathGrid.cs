using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// A* için yürünebilirlik ızgarası. Zemin Tilemap'inin hücrelerini kullanır.
// Hücre yürünebilir = zeminde tile var VE o hücrede Wall layer'ında collider yok.
// Kapı açılınca Rebuild() çağrılır, yollar yeniden hesaplanır.
public class PathGrid : MonoBehaviour
{
    public static PathGrid Instance { get; private set; }

    [SerializeField] private Tilemap floorTilemap;
    [SerializeField] private LayerMask obstacleMask;            // Wall
    [SerializeField, Range(0.1f, 1f)] private float obstacleCheckSize = 0.8f;
    [SerializeField] private bool drawGizmos = true;

    private bool[,] walkable;
    private BoundsInt bounds;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        Rebuild();
    }

    public void Rebuild()
    {
        Physics2D.SyncTransforms();
        floorTilemap.CompressBounds();
        bounds = floorTilemap.cellBounds;
        walkable = new bool[bounds.size.x, bounds.size.y];

        Vector2 checkSize = (Vector2)floorTilemap.layoutGrid.cellSize * obstacleCheckSize;

        for (int x = 0; x < bounds.size.x; x++)
        {
            for (int y = 0; y < bounds.size.y; y++)
            {
                var cell = new Vector3Int(bounds.xMin + x, bounds.yMin + y, 0);
                bool hasFloor = floorTilemap.HasTile(cell);
                bool blocked = Physics2D.OverlapBox(floorTilemap.GetCellCenterWorld(cell), checkSize, 0f, obstacleMask);
                walkable[x, y] = hasFloor && !blocked;
            }
        }
    }

    public bool IsWalkable(Vector2Int cell)
    {
        if (walkable == null) Rebuild();

        int x = cell.x - bounds.xMin;
        int y = cell.y - bounds.yMin;
        if (x < 0 || y < 0 || x >= bounds.size.x || y >= bounds.size.y) return false;
        return walkable[x, y];
    }

    public Vector2Int WorldToCell(Vector2 worldPos)
    {
        Vector3Int c = floorTilemap.WorldToCell(worldPos);
        return new Vector2Int(c.x, c.y);
    }

    public Vector2 CellToWorld(Vector2Int cell) =>
        floorTilemap.GetCellCenterWorld(new Vector3Int(cell.x, cell.y, 0));

    // Verilen hücre duvar ise etrafındaki en yakın yürünebilir hücreyi bulur (halka halka arar).
    public bool TryGetNearestWalkable(Vector2Int origin, int maxRadius, out Vector2Int result)
    {
        for (int r = 0; r <= maxRadius; r++)
        {
            for (int dx = -r; dx <= r; dx++)
            {
                for (int dy = -r; dy <= r; dy++)
                {
                    if (Mathf.Abs(dx) != r && Mathf.Abs(dy) != r) continue; // sadece halkanın kenarı
                    var c = new Vector2Int(origin.x + dx, origin.y + dy);
                    if (IsWalkable(c)) { result = c; return true; }
                }
            }
        }
        result = origin;
        return false;
    }

    public Vector2 GetNearestWalkablePoint(Vector2 worldPos)
    {
        return TryGetNearestWalkable(WorldToCell(worldPos), 6, out Vector2Int c) ? CellToWorld(c) : worldPos;
    }

    public Vector2 GetRandomWalkablePoint(Vector2 center, float radius)
    {
        for (int i = 0; i < 20; i++)
        {
            Vector2 candidate = center + Random.insideUnitCircle * radius;
            Vector2Int cell = WorldToCell(candidate);
            if (IsWalkable(cell)) return CellToWorld(cell);
        }
        return center;
    }

    public List<Vector2> FindPath(Vector2 fromWorld, Vector2 toWorld)
    {
        if (!TryGetNearestWalkable(WorldToCell(fromWorld), 2, out Vector2Int start)) return null;
        if (!TryGetNearestWalkable(WorldToCell(toWorld), 3, out Vector2Int goal)) return null;

        List<Vector2Int> cells = AStarPathfinder.FindPath(IsWalkable, start, goal);
        if (cells == null) return null;

        var points = new List<Vector2>(cells.Count);
        foreach (Vector2Int c in cells) points.Add(CellToWorld(c));
        return points;
    }

    public BoundsInt Bounds => bounds;

    private void OnDrawGizmosSelected()
    {
        if (!drawGizmos || walkable == null) return;
        for (int x = 0; x < bounds.size.x; x++)
        {
            for (int y = 0; y < bounds.size.y; y++)
            {
                var cell = new Vector2Int(bounds.xMin + x, bounds.yMin + y);
                Gizmos.color = walkable[x, y] ? new Color(0f, 1f, 0f, 0.15f) : new Color(1f, 0f, 0f, 0.25f);
                Gizmos.DrawCube(CellToWorld(cell), Vector3.one * 0.9f);
            }
        }
    }
}

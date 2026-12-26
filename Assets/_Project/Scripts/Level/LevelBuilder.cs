using UnityEngine;
using UnityEngine.Tilemaps;

// Metin haritasını oynanabilir bölüme çevirir: karolar, çarpışma, gölge blokları ve prefab'lar.
// Editörde: bileşene sağ tık -> "Bölümü Kur" (bölüm sahneleri böyle hazırlanır).
// Oyunda: "Sonsuz Gece" sahnesinde LevelGenerator'ın ürettiği haritayı açılışta kurar.
[DefaultExecutionOrder(-100)] // düşmanlar ve ızgara başlamadan önce harita hazır olsun
public class LevelBuilder : MonoBehaviour
{
    [SerializeField] private TextAsset layout;
    [SerializeField] private LevelTheme theme;
    [SerializeField] private bool generateAtRuntime; // Sonsuz Gece
    [Header("Katmanlar")]
    [SerializeField] private Tilemap floorMap;
    [SerializeField] private Tilemap floorShadeMap;
    [SerializeField] private Tilemap wallTopMap;
    [SerializeField] private Tilemap wallTrimMap;
    [SerializeField] private Tilemap wallFaceMap;
    [SerializeField] private Tilemap collisionMap;
    [Header("Sahne")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform spawnedParent;
    [SerializeField] private Transform shadowParent;
    [SerializeField] private CameraFollow cameraFollow;

    private string[] rows;

    private void Awake()
    {
        if (generateAtRuntime) Build(LevelGenerator.Generate(GameSession.EndlessSeed, GameSession.EndlessDepth));
        else rows = Parse(layout);
        // Kenarda pay bırakılır: köşedeki oyuncu üstteki can ve emanet panellerinin altında kalmasın.
        cameraFollow.SetBounds(new Rect(-1.5f, -1.5f, rows[0].Length + 3f, rows.Length + 3.6f));
    }

    public static string[] Parse(TextAsset asset) => asset.text.Replace("\r", "").TrimEnd('\n').Split('\n');

    [ContextMenu("Bölümü Kur")]
    public void BuildFromLayout() => Build(Parse(layout));

    public void Build(string[] map)
    {
        rows = map;
        foreach (string error in LevelValidator.Validate(rows)) Debug.LogError($"Harita hatası: {error}", this);
        foreach (Tilemap t in new[] { floorMap, floorShadeMap, wallTopMap, wallTrimMap, wallFaceMap, collisionMap }) t.ClearAllTiles();
        Clear(spawnedParent);
        Clear(shadowParent);

        for (int row = 0; row < rows.Length; row++)
            for (int col = 0; col < rows[row].Length; col++)
                PaintCell(row, col);

        BuildShadows();
        if (collisionMap.TryGetComponent(out TilemapCollider2D wallCollider)) wallCollider.ProcessTilemapChanges();
        MarkDirty();
    }

    private void PaintCell(int row, int col)
    {
        char symbol = At(row, col);
        if (symbol == LevelSymbols.Empty) return;
        int x = col, y = rows.Length - 1 - row; // metnin üst satırı = haritanın üstü
        var cell = new Vector3Int(x, y, 0);

        if (LevelSymbols.IsWall(symbol)) { PaintWall(row, col, cell); return; }

        floorMap.SetTile(cell, theme.floor[(7 - y % 8) * 8 + x % 8]);
        floorShadeMap.SetTile(cell, theme.floorShade[AutoTile.IndexFor((dx, dy) => LevelSymbols.IsFloor(At(row - dy, col + dx)))]);
        if (symbol == LevelSymbols.Floor) return;
        Vector3 center = floorMap.GetCellCenterWorld(cell);
        if (symbol == LevelSymbols.Player) player.position = center;
        else Spawn(theme.PrefabFor(symbol), center, spawnedParent);
    }

    private void PaintWall(int row, int col, Vector3Int cell)
    {
        collisionMap.SetTile(cell, theme.collision);
        if (IsFace(row, col)) // önü zemin: hiyeroglifli yüz görünür
        {
            bool cartouche = Hash(row, col / 8) % 3 == 0; // 8 karoluk friz parçaları bölünmeden değişir
            wallFaceMap.SetTile(cell, (cartouche ? theme.wallFaceB : theme.wallFaceA)[cell.x % 8]);
            bool straight = IsFace(row, col - 1) && IsFace(row, col + 1);
            char below = At(row + 1, col);
            if (straight && below == LevelSymbols.Floor && Hash(row, col) % 11 == 0)
                Spawn(theme.banner, wallFaceMap.GetCellCenterWorld(cell), spawnedParent);
            return;
        }
        wallTopMap.SetTile(cell, theme.wallTop[(3 - cell.y % 4) * 4 + cell.x % 4]);
        wallTrimMap.SetTile(cell, theme.wallTrim[AutoTile.IndexFor((dx, dy) => !LevelSymbols.IsFloor(At(row - dy, col + dx)))]);
    }

    private bool IsFace(int row, int col) => LevelSymbols.IsWall(At(row, col)) && LevelSymbols.IsFloor(At(row + 1, col));

    private char At(int row, int col) =>
        row < 0 || row >= rows.Length || col < 0 || col >= rows[row].Length ? LevelSymbols.Empty : rows[row][col];

    // Konuma göre sabit "rastgele" sayı: harita her kurulumda aynı görünür.
    private static int Hash(int row, int col)
    {
        unchecked
        {
            int h = row * 73856093 ^ col * 19349663;
            h ^= h >> 13;
            h *= 1540483477;
            return (h ^ h >> 15) & 0x7fffffff;
        }
    }

    // Işıkların gölgesi için duvar hücrelerini büyük dikdörtgenlere birleştirir (açgözlü yöntem):
    // yüzlerce küçük gölge yerine birkaç düzine dikdörtgen -> çizim maliyeti çok düşer.
    private void BuildShadows()
    {
        int height = rows.Length, width = rows[0].Length;
        var used = new bool[height, width];
        for (int row = 0; row < height; row++)
            for (int col = 0; col < width; col++)
            {
                if (used[row, col] || !LevelSymbols.IsWall(At(row, col))) continue;
                int w = 1, h = 1;
                while (col + w < width && !used[row, col + w] && LevelSymbols.IsWall(At(row, col + w))) w++;
                while (row + h < height && RowIsFree(row + h, col, w, used)) h++;
                for (int r = 0; r < h; r++) for (int c = 0; c < w; c++) used[row + r, col + c] = true;

                GameObject block = Spawn(theme.shadowBlock, new Vector3(col + w * 0.5f, height - row - h * 0.5f, 0f), shadowParent);
                block.transform.localScale = new Vector3(w, h, 1f);
            }
    }

    private bool RowIsFree(int row, int col, int width, bool[,] used)
    {
        for (int c = 0; c < width; c++)
            if (used[row, col + c] || !LevelSymbols.IsWall(At(row, col + c))) return false;
        return true;
    }

    private GameObject Spawn(GameObject prefab, Vector3 position, Transform parent)
    {
        if (prefab == null) return null;
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            var linked = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(prefab, parent);
            linked.transform.position = position;
            return linked;
        }
#endif
        return Instantiate(prefab, position, Quaternion.identity, parent);
    }

    private static void Clear(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--) DestroyImmediate(parent.GetChild(i).gameObject);
    }

    private void MarkDirty()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying) UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
    }
}

using System;
using UnityEngine;
using UnityEngine.Tilemaps;

// EDİTÖR ARACI (opsiyonel): Metin dosyasındaki ASCII haritayı Tilemap'e boyar ve işaretlere prefab koyar.
// Inspector'da bileşene sağ tık -> "Paint Level". Sonra Tile Palette ile elle düzenlemeye devam edebilirsin.
// Yeni bölüm = yeni .txt + yeni sahne -> kod değişmez.
//   '#' duvar   '.' zemin   ' ' boş   'P' oyuncu başlangıcı   diğer harfler -> markers listesinden prefab
// Tema (opsiyonel): zemin varyasyonları serpiştirilir, altı zemin olan duvarlara "yüz" tile'ı (hiyeroglif) konur,
// köşelere ve duvar diplerine çarpışmasız dekor (heykel, lahit, mangal...) yerleştirilir. Seçimler konuma göre
// deterministiktir: aynı harita her boyamada aynı görünür.
public class LevelPainter : MonoBehaviour
{
    [Serializable]
    public struct Marker
    {
        public string symbol;     // tek karakter, örn. "G"
        public GameObject prefab;
    }

    [SerializeField] private TextAsset layout;
    [SerializeField] private Tilemap floorTilemap;
    [SerializeField] private Tilemap wallTilemap;
    [SerializeField] private TileBase floorTile;
    [SerializeField] private TileBase wallTile;
    [SerializeField] private Transform player;
    [SerializeField] private Transform spawnedParent;
    [SerializeField] private Marker[] markers;

    [Header("Tema (opsiyonel)")]
    [SerializeField] private TileBase[] floorVariants;
    [SerializeField, Range(0f, 1f)] private float floorVariantChance = 0.12f;
    [SerializeField] private TileBase[] wallFaceTiles;          // altı zemin olan duvarlar
    [SerializeField] private Tilemap decorTilemap;              // çarpışmasız dekor katmanı
    [SerializeField] private TileBase[] cornerDecor;            // iki dik duvarın birleştiği zemin hücreleri
    [SerializeField] private TileBase[] wallDecor;              // tek duvara yaslı zemin hücreleri
    [SerializeField, Range(0f, 1f)] private float cornerDecorChance = 0.6f;
    [SerializeField, Range(0f, 1f)] private float wallDecorChance = 0.08f;

    private string[] rows;

    [ContextMenu("Paint Level")]
    public void Paint()
    {
        if (layout == null) { Debug.LogWarning("LevelPainter: layout atanmamış."); return; }

        floorTilemap.ClearAllTiles();
        wallTilemap.ClearAllTiles();
        if (decorTilemap != null) decorTilemap.ClearAllTiles();
        ClearSpawned();

        rows = layout.text.Replace("\r", "").TrimEnd('\n').Split('\n');
        int height = rows.Length;

        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < rows[row].Length; col++)
            {
                char symbol = rows[row][col];
                var cell = new Vector3Int(col, height - 1 - row, 0); // metnin üst satırı = haritanın üstü

                if (symbol == ' ') continue;
                if (symbol == '#') { wallTilemap.SetTile(cell, PickWall(row, col)); continue; }

                floorTilemap.SetTile(cell, PickFloor(row, col, symbol));
                if (symbol == '.') { PlaceDecor(cell, row, col); continue; }

                Vector3 worldPos = floorTilemap.GetCellCenterWorld(cell);
                if (symbol == 'P' && player != null) player.position = worldPos;
                else SpawnMarker(symbol, worldPos);
            }
        }

        MarkDirty();
        Debug.Log($"LevelPainter: '{layout.name}' boyandı ({height} satır).");
    }

    // ---- Tema seçimleri

    private TileBase PickWall(int row, int col)
    {
        if (wallFaceTiles != null && wallFaceTiles.Length > 0 && IsFloor(At(row + 1, col)))
            return wallFaceTiles[Hash(row, col, 1) % wallFaceTiles.Length];
        return wallTile;
    }

    private TileBase PickFloor(int row, int col, char symbol)
    {
        if (symbol != '.' || floorVariants == null || floorVariants.Length == 0) return floorTile;
        if (Chance(row, col, 2) >= floorVariantChance) return floorTile;
        return floorVariants[Hash(row, col, 3) % floorVariants.Length];
    }

    private void PlaceDecor(Vector3Int cell, int row, int col)
    {
        if (decorTilemap == null) return;

        // Kapı ve oyuncu başlangıcının yanını boş bırak (geçitler kapalı görünmesin)
        for (int dr = -1; dr <= 1; dr++)
            for (int dc = -1; dc <= 1; dc++)
            {
                char n = At(row + dr, col + dc);
                if (n == 'D' || n == 'P') return;
            }

        bool up = At(row - 1, col) == '#', down = At(row + 1, col) == '#';
        bool left = At(row, col - 1) == '#', right = At(row, col + 1) == '#';
        bool corner = (up || down) && (left || right);
        int wallCount = (up ? 1 : 0) + (down ? 1 : 0) + (left ? 1 : 0) + (right ? 1 : 0);

        if (corner && cornerDecor != null && cornerDecor.Length > 0)
        {
            if (Chance(row, col, 4) < cornerDecorChance)
                decorTilemap.SetTile(cell, cornerDecor[Hash(row, col, 5) % cornerDecor.Length]);
        }
        else if (wallCount == 1 && wallDecor != null && wallDecor.Length > 0)
        {
            if (Chance(row, col, 6) < wallDecorChance)
                decorTilemap.SetTile(cell, wallDecor[Hash(row, col, 7) % wallDecor.Length]);
        }
    }

    private char At(int row, int col)
    {
        if (rows == null || row < 0 || row >= rows.Length || col < 0 || col >= rows[row].Length) return ' ';
        return rows[row][col];
    }

    private static bool IsFloor(char c) => c != '#' && c != ' ';

    private static int Hash(int row, int col, int salt)
    {
        unchecked
        {
            int h = row * 73856093 ^ col * 19349663 ^ salt * 83492791;
            h ^= h >> 13;
            h *= 1540483477;
            h ^= h >> 15;
            return h & 0x7fffffff;
        }
    }

    private static float Chance(int row, int col, int salt) => (Hash(row, col, salt) % 1000) / 1000f;

    // ---- Prefab işaretleri

    private void SpawnMarker(char symbol, Vector3 position)
    {
        foreach (Marker m in markers)
        {
            if (string.IsNullOrEmpty(m.symbol) || m.symbol[0] != symbol || m.prefab == null) continue;

            GameObject go;
#if UNITY_EDITOR
            go = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(m.prefab, spawnedParent);
#else
            go = Instantiate(m.prefab, spawnedParent);
#endif
            go.transform.position = position;
            return;
        }
    }

    private void ClearSpawned()
    {
        if (spawnedParent == null) return;
        for (int i = spawnedParent.childCount - 1; i >= 0; i--)
            DestroyImmediate(spawnedParent.GetChild(i).gameObject);
    }

    private void MarkDirty()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
    }
}

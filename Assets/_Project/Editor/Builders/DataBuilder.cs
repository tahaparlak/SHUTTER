using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

// ScriptableObject verileri: düşman değerleri, zorluk seviyeleri, karolar, bölüm teması ve genel ayarlar.
public static class DataBuilder
{
    // ---------------------------------------------------------------- Düşmanlar
    public static ShadowGuardData Guard(bool elite)
    {
        var d = Kit.Asset<ShadowGuardData>(elite ? "Data/SG_Elite" : "Data/SG_Default");
        d.patrolSpeed = elite ? 1.9f : 1.5f;
        d.viewDistance = elite ? 7.5f : 6f;
        d.viewAngle = elite ? 105f : 85f;
        d.detectionTime = elite ? 0.6f : 0.85f;
        d.loseSightTime = elite ? 3.5f : 2.5f;
        d.hearing = elite ? 1.25f : 1f;
        d.investigateSpeed = elite ? 2.7f : 2.3f;
        d.searchTime = elite ? 9f : 6.5f;
        d.chaseSpeed = elite ? 4f : 3.5f;
        d.attackRange = 1.05f;
        d.attackWindup = elite ? 0.3f : 0.38f;
        d.attackCooldown = elite ? 0.65f : 0.8f;
        d.stunDuration = elite ? 2f : 2.8f;
        return Dirty(d);
    }

    public static PhantomWispData Wisp(bool elite)
    {
        var d = Kit.Asset<PhantomWispData>(elite ? "Data/PW_Elite" : "Data/PW_Default");
        d.viewDistance = elite ? 8f : 6.5f;
        d.viewAngle = elite ? 115f : 95f;
        d.detectionTime = elite ? 0.7f : 0.95f;
        d.loseSightTime = elite ? 3.5f : 2.5f;
        d.hearing = 0.7f;
        d.combatMoveSpeed = elite ? 2.6f : 2.2f;
        d.fireCooldown = elite ? 1.5f : 1.7f;
        d.projectileSpeed = elite ? 7f : 6f;
        d.projectilesPerShot = elite ? 3 : 1;
        d.spreadAngle = 16f;
        d.aimPrediction = elite ? 0.55f : 0.3f;
        d.fleeDuration = elite ? 1.5f : 2f;
        return Dirty(d);
    }

    public static SentinelData Sentinel()
    {
        var d = Kit.Asset<SentinelData>("Data/HS_Default");
        d.viewDistance = 7f;
        d.viewAngle = 360f;
        d.hearing = 0f;
        d.alertRadius = 0f;
        return Dirty(d);
    }

    // ---------------------------------------------------------------- Zorluk
    public static DifficultyProfile[] Difficulties() => new[]
    {
        Difficulty("Kolay", "KOLAY", "Oyunu öğrenmek için. Fazladan can, dalgın muhafızlar, hızlı dolan flaş.", "7FD6A0", 7, 5, 4f, 0.65f, 0.85f, 1.4f, 0.7f),
        Difficulty("Normal", "NORMAL", "Tasarlanan deneyim. Dikkatli ol, gölgeyi kullan.", "FFD36B", 5, 3, 2f, 1f, 1f, 1f, 1f),
        Difficulty("Zor", "ZOR", "Keskin gözlü, hızlı ve çabuk ayılan düşmanlar. Üç can.", "FF6A4A", 3, 2, 1.2f, 1.45f, 1.12f, 0.75f, 1.6f)
    };

    private static DifficultyProfile Difficulty(string file, string name, string description, string color, int health, int coins,
        float recharge, float detection, float speed, float stun, float score)
    {
        var d = Kit.Asset<DifficultyProfile>("Data/Difficulty_" + file);
        d.displayName = name;
        d.description = description;
        d.color = Kit.Hex(color);
        d.playerHealth = health;
        d.startCoins = coins;
        d.flashRecharge = recharge;
        d.detection = detection;
        d.enemySpeed = speed;
        d.stunTime = stun;
        d.scoreMultiplier = score;
        return Dirty(d);
    }

    // ---------------------------------------------------------------- Karolar ve tema
    public static LevelTheme Theme(LevelTheme.Marker[] markers, GameObject banner, GameObject shadowBlock)
    {
        var theme = Kit.Asset<LevelTheme>("Data/Theme_EgyptMuseum");
        theme.floor = Tiles("Floor");
        theme.floorShade = Tiles("FloorShade");
        theme.wallTop = Tiles("WallTop");
        theme.wallTrim = Tiles("WallTrim");
        theme.wallFaceA = Tiles("WallFaceA");
        theme.wallFaceB = Tiles("WallFaceB");
        theme.collision = Tile("Collision", null, UnityEngine.Tilemaps.Tile.ColliderType.Grid);
        theme.markers = markers;
        theme.banner = banner;
        theme.shadowBlock = shadowBlock;
        return Dirty(theme);
    }

    private static TileBase[] Tiles(string sheet) =>
        ArtImporter.All("Env/" + sheet).Select((s, i) => Tile($"{sheet}_{i:00}", s, UnityEngine.Tilemaps.Tile.ColliderType.None)).ToArray();

    private static TileBase Tile(string name, Sprite sprite, Tile.ColliderType collider)
    {
        var tile = Kit.Asset<Tile>("Tiles/" + name);
        tile.sprite = sprite;
        tile.colliderType = collider;
        return Dirty(tile);
    }

    // ---------------------------------------------------------------- Genel ayarlar
    public static GameConfig Config(DifficultyProfile[] difficulties, GameObject persistentSystems)
    {
        var c = Kit.Asset<GameConfig>("Resources/GameConfig");
        c.levels = new[]
        {
            Level("Level01", "Firavunun Salonu", "Kayıp emanetler gece yarısı uyandı. Muhafızlar taş değil artık; ışığın tek silahın.", 150f),
            Level("Level02", "Lanetli Kanat", "Kapılar ışıkla mühürlü, koridorlar dikenli. Burada kimse eskisi kadar yavaş değil.", 210f),
            Level("Level03", "Horus'un Gözü", "En dipteki salonda heykeller bekliyor. Onlara baktığın sürece güvendesin.", 270f)
        };
        c.endless = Level("Endless", "Sonsuz Gece", "Müze her gece kendini yeniden kuruyor. Ne kadar derine inebilirsin?", 180f);
        c.difficulties = difficulties;
        c.persistentSystems = persistentSystems;
        return Dirty(c);
    }

    private static GameConfig.LevelInfo Level(string scene, string title, string story, float parTime) =>
        new GameConfig.LevelInfo { sceneName = scene, title = title, story = story, parTime = parTime };

    private static T Dirty<T>(T o) where T : Object
    {
        EditorUtility.SetDirty(o);
        return o;
    }
}

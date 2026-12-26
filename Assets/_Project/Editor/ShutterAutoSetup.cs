using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

// EDİTÖR OTOMASYONU (oyunun parçası değil): KURULUM_REHBERI.md'deki tüm adımları tek seferde yapar.
// Menü: SHUTTER > 1 - Import TMP Essentials, sonra SHUTTER > 2 - Build Everything.
// İstersen sonradan silebilirsin; oyun kodu buna bağlı değil.
public static class ShutterAutoSetup
{
    private const string Root = "Assets/_Project";
    private const string ScenePath = Root + "/Scenes/Level01.unity";
    private const string Level2ScenePath = Root + "/Scenes/Level02.unity";

    private struct LevelPrefabs
    {
        public GameObject guard, wisp, guardElite, wispElite, relic, battery, door, trap, exit;
    }

    private const int LayerPlayer = 6;
    private const int LayerEnemy = 7;
    private const int LayerWall = 8;
    private const int LayerInteractable = 9;
    private const int LayerProjectile = 10;

    private static Material unlit;
    private static Material lit;          // 2D ışıklardan etkilenen dünya sprite'ları
    private static int rendererIndex;     // kameranın kullandığı 2D Renderer
    private static Sprite square, circle, triangle;

    // ------------------------------------------------------------------ MENÜLER

    [MenuItem("SHUTTER/1 - Import TMP Essentials")]
    public static void ImportTmpEssentials()
    {
        string[] candidates =
        {
            "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage",
            "Packages/com.unity.textmeshpro/Package Resources/TMP Essential Resources.unitypackage"
        };
        foreach (string c in candidates)
        {
            if (File.Exists(Path.GetFullPath(c)))
            {
                AssetDatabase.ImportPackage(c, false);
                Debug.Log("SHUTTER: TMP Essentials imported from " + c);
                return;
            }
        }
        Debug.LogWarning("SHUTTER: TMP Essentials package not found.");
    }

    [MenuItem("SHUTTER/2 - Build Everything")]
    public static void BuildEverything()
    {
        SetupLayers();
        SetupPhysics();
        CreateFolders();
        CreateSprites();
        CreateMaterial();
        Tile floorTile = CreateTile("Tile_Floor", new Color32(22, 22, 22, 255));
        Tile wallTile = CreateTile("Tile_Wall", new Color32(232, 232, 232, 255));
        var guardData = CreateAsset<ShadowGuardData>(Root + "/Data/SG_Default.asset");
        var wispData = CreateAsset<PhantomWispData>(Root + "/Data/PW_Default.asset");

        // Level 2 elitleri: daha hızlı, daha uzağı ve geniş görür, daha kısa sersemler, daha sık ateş eder
        CreateAsset<ShadowGuardData>(Root + "/Data/SG_Elite.asset", d =>
        {
            d.patrolSpeed = 1.9f; d.chaseSpeed = 3.8f;
            d.viewDistance = 7.5f; d.viewAngle = 110f; d.loseSightTime = 3.5f;
            d.attackWindup = 0.28f; d.attackCooldown = 0.65f; d.stunDuration = 1.6f;
        });
        CreateAsset<PhantomWispData>(Root + "/Data/PW_Elite.asset", d =>
        {
            d.viewDistance = 8f; d.viewAngle = 110f; d.loseSightTime = 3.5f;
            d.combatMoveSpeed = 2.6f; d.fireCooldown = 1.0f; d.projectileSpeed = 7.5f; d.fleeDuration = 1.4f;
        });

        // Efekt prefab'ları
        ParticleSystem fxHit = CreateFx("FX_Hit", new Color(1f, 0.25f, 0.25f), 20);
        ParticleSystem fxCollect = CreateFx("FX_Collect", new Color(0.91f, 0.77f, 0.28f), 25);
        ParticleSystem fxStun = CreateFx("FX_Stun", new Color(0.55f, 0.8f, 1f), 20);
        ParticleSystem fxDoor = CreateFx("FX_Door", Color.white, 30);
        ParticleSystem fxImpact = CreateFx("FX_Impact", new Color(0.37f, 0.95f, 0.91f), 10);

        // Sahne (prefab'lar da bu sahnede kurulup kaydedilir)
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // NewScene kullanılmayan asset'leri bellekten boşaltır; eski referanslar "ölü" kalmasın diye diskten yeniden yükle.
        AssetDatabase.SaveAssets();
        floorTile = AssetDatabase.LoadAssetAtPath<Tile>(Root + "/Tiles/Tile_Floor.asset");
        wallTile = AssetDatabase.LoadAssetAtPath<Tile>(Root + "/Tiles/Tile_Wall.asset");
        guardData = AssetDatabase.LoadAssetAtPath<ShadowGuardData>(Root + "/Data/SG_Default.asset");
        wispData = AssetDatabase.LoadAssetAtPath<PhantomWispData>(Root + "/Data/PW_Default.asset");
        var guardElite = AssetDatabase.LoadAssetAtPath<ShadowGuardData>(Root + "/Data/SG_Elite.asset");
        var wispElite = AssetDatabase.LoadAssetAtPath<PhantomWispData>(Root + "/Data/PW_Elite.asset");

        // Zırhlı karakter sprite'ları (diskten yüklenen asset'ler olduğu için NewScene'den etkilenmez)
        ShutterCharacterArt.CreateAll();

        // Mısır müzesi teması: kumtaşı zemin/duvar, hiyeroglifler ve dekorlar
        ShutterMuseumArt.CreateAll();
        floorTile = ShutterMuseumArt.Floor;
        wallTile = ShutterMuseumArt.Wall;

        // Mısır temalı eşyalar (emanetler, kandil, mezar kapısı, firavun kapısı, tuzak plakası)
        ShutterItemArt.CreateAll();

        // Karanlık müze: 2D Renderer + ışıklardan etkilenen materyal
        unlit = AssetDatabase.LoadAssetAtPath<Material>(Root + "/Materials/M_Unlit.mat");
        lit = AssetDatabase.LoadAssetAtPath<Material>(Root + "/Materials/M_Lit.mat");
        rendererIndex = Ensure2DRenderer();

        // Ses efektleri + ambiyans (sentezlenir)
        SfxLibrary sfx = ShutterSoundArt.CreateAll();

        GameObject bolt = CreateProjectilePrefab(fxImpact);
        var prefabs = new LevelPrefabs
        {
            guard = CreateEnemyPrefab("ShadowGuard", false, false, guardData, wispData, bolt, fxStun),
            wisp = CreateEnemyPrefab("PhantomWisp", true, false, guardData, wispData, bolt, fxStun),
            guardElite = CreateEnemyPrefab("ShadowGuard_Elite", false, true, guardElite, wispElite, bolt, fxStun),
            wispElite = CreateEnemyPrefab("PhantomWisp_Elite", true, true, guardElite, wispElite, bolt, fxStun),
            relic = CreateRelicPrefab(fxCollect),
            battery = CreateBatteryPrefab(fxCollect),
            door = CreateDoorPrefab(fxDoor),
            trap = CreateTrapPrefab(),
            exit = CreateExitPrefab(),
        };

        // Level 1: aktif (boş) sahnede kurulur
        BuildScene(Root + "/Levels/Level01_Layout.txt", ScenePath, "Level02", sfx, floorTile, wallTile, fxHit, prefabs);

        // Level 2: ek sahne olarak açılır (Single NewScene asset referanslarını boşaltırdı), kurulur, kaydedilip kapatılır
        Scene level2 = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        SceneManager.SetActiveScene(level2);
        BuildScene(Root + "/Levels/Level02_Layout.txt", Level2ScenePath, "", sfx, floorTile, wallTile, fxHit, prefabs);
        SceneManager.SetActiveScene(SceneManager.GetSceneByPath(ScenePath));
        EditorSceneManager.CloseScene(level2, true);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true),
            new EditorBuildSettingsScene(Level2ScenePath, true),
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("SHUTTER: Build Everything finished.");
    }

    // Batchmode için tek giriş noktası
    public static void BatchBuild()
    {
        BuildEverything();
    }

    // ------------------------------------------------------------------ PROJE AYARLARI

    private static void SetupLayers()
    {
        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tagManager.FindProperty("layers");
        string[] names = { "Player", "Enemy", "Wall", "Interactable", "Projectile" };
        for (int i = 0; i < names.Length; i++) layers.GetArrayElementAtIndex(LayerPlayer + i).stringValue = names[i];
        tagManager.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetupPhysics()
    {
        Physics2D.gravity = Vector2.zero;
        for (int i = 0; i < 32; i++)
        {
            Physics2D.IgnoreLayerCollision(LayerProjectile, i, !(i == LayerPlayer || i == LayerWall));
            Physics2D.IgnoreLayerCollision(LayerInteractable, i, i != LayerPlayer);
        }
        Object settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/Physics2DSettings.asset")[0];
        EditorUtility.SetDirty(settings);
    }

    private static void CreateFolders()
    {
        foreach (string f in new[] { "Art", "Tiles", "Materials", "Data", "Prefabs", "Prefabs/FX", "Scenes" })
        {
            string full = Root + "/" + f;
            if (!AssetDatabase.IsValidFolder(full))
            {
                string parent = Path.GetDirectoryName(full).Replace('\\', '/');
                AssetDatabase.CreateFolder(parent, Path.GetFileName(full));
            }
        }
    }

    // ------------------------------------------------------------------ SPRITE / MATERYAL / TILE / DATA

    private static void CreateSprites()
    {
        square = MakeSprite("Square", (x, y, s) => true);
        circle = MakeSprite("Circle", (x, y, s) =>
        {
            float c = (s - 1) * 0.5f;
            return (x - c) * (x - c) + (y - c) * (y - c) <= c * c;
        });
        // +X yönüne bakan üçgen
        triangle = MakeSprite("Triangle", (x, y, s) => Mathf.Abs(y - (s - 1) * 0.5f) <= (s - x) * 0.5f);
    }

    private static Sprite MakeSprite(string name, System.Func<int, int, int, bool> inside)
    {
        const int size = 64;
        string path = $"{Root}/Art/{name}.png";
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                tex.SetPixel(x, y, inside(x, y, size) ? Color.white : Color.clear);
        File.WriteAllBytes(Path.GetFullPath(path), tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = size;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.filterMode = FilterMode.Bilinear;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void CreateMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        string path = Root + "/Materials/M_Unlit.mat";
        AssetDatabase.DeleteAsset(path);
        unlit = new Material(shader);
        AssetDatabase.CreateAsset(unlit, path);

        Shader litShader = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default");
        if (litShader == null) litShader = shader;
        string litPath = Root + "/Materials/M_Lit.mat";
        AssetDatabase.DeleteAsset(litPath);
        lit = new Material(litShader);
        AssetDatabase.CreateAsset(lit, litPath);
    }

    private static Tile CreateTile(string name, Color color)
    {
        var tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = square;
        tile.color = color;
        tile.colliderType = Tile.ColliderType.Grid;
        string path = $"{Root}/Tiles/{name}.asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(tile, path);
        return tile;
    }

    private static T CreateAsset<T>(string path, System.Action<T> init = null) where T : ScriptableObject
    {
        var existing = AssetDatabase.LoadAssetAtPath<T>(path);
        if (existing != null) return existing; // ayarlanmış değerleri ezme
        var asset = ScriptableObject.CreateInstance<T>();
        init?.Invoke(asset);
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    private static ParticleSystem CreateFx(string name, Color color, int count)
    {
        var go = new GameObject(name);
        ParticleSystem ps = ConfigureBurst(go, color, count, 0.4f, 2f, 4f, 0.12f);
        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.1f;
        return SavePrefab(go, $"{Root}/Prefabs/FX/{name}.prefab").GetComponent<ParticleSystem>();
    }

    private static ParticleSystem ConfigureBurst(GameObject go, Color color, int count, float lifetime,
        float speedMin, float speedMax, float size)
    {
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = ps.main;
        main.duration = 0.3f;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = lifetime;
        main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax);
        main.startSize = size;
        main.startColor = color;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

        ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
        col.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        col.color = gradient;

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = unlit;
        renderer.sortingOrder = 30;
        return ps;
    }

    // ------------------------------------------------------------------ PREFAB'LAR

    private static GameObject CreateProjectilePrefab(ParticleSystem impact)
    {
        GameObject go = NewObject("EnergyBolt", LayerProjectile, null);
        go.transform.localScale = Vector3.one * 0.25f;
        AddGlowSprite(go, circle, new Color32(95, 243, 232, 255), 15);
        AddPointLight(go, "Glow", Vector3.zero, new Color(0.37f, 0.95f, 0.91f), 1.2f, 1.6f, true);
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.5f;
        var p = go.AddComponent<Projectile>();
        SetMask(p, "wallMask", 1 << LayerWall);
        Set(p, "impactEffectPrefab", impact);
        return SavePrefab(go, Root + "/Prefabs/EnergyBolt.prefab");
    }

    private static GameObject CreateEnemyPrefab(string name, bool isWisp, bool elite, ShadowGuardData guardData,
        PhantomWispData wispData, GameObject bolt, ParticleSystem stunFx)
    {
        GameObject go = NewObject(name, LayerEnemy, null);
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.mass = 5f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        go.AddComponent<CircleCollider2D>().radius = 0.35f;

        // Zırhlı figür: Guard iri kara şövalye, Wisp süzülen hayalet zırh
        float bodyScale = (isWisp ? 1f : 1.15f) * (elite ? 1.12f : 1f);
        GameObject body = Child(go, "Body", new Vector3(0f, 0.12f, 0f), Vector3.one * bodyScale);
        Sprite[] art = isWisp ? ShutterCharacterArt.Wisp : ShutterCharacterArt.Guard;
        // Elit: altın işlemeli kraliyet muhafızı / turkuaz hayalet
        Color tint = isWisp ? (elite ? new Color(0.65f, 1f, 0.92f, 0.9f) : new Color(1f, 1f, 1f, 0.9f))
                            : (elite ? new Color(1f, 0.84f, 0.5f) : Color.white);
        SpriteRenderer bodySr = isWisp ? AddGlowSprite(body, art[0], tint, 9) : AddSprite(body, art[0], tint, 9);
        AddCharacterVisual(body, bodySr, art, isWisp);

        // Karanlıkta parlayan gözler: muhafız kırmızı (elit turuncu), hayalet turkuaz aura
        Color eyeColor = isWisp ? new Color(0.4f, 1f, 0.9f) : (elite ? new Color(1f, 0.6f, 0.15f) : new Color(1f, 0.22f, 0.18f));
        AddPointLight(go, "EyeGlow", new Vector3(0f, 0.4f, 0f), eyeColor, isWisp ? 1.1f : 1.4f, isWisp ? 1.8f : 1.3f, true);

        GameObject cone = Child(go, "VisionCone", Vector3.zero, Vector3.one);
        var lr = cone.AddComponent<LineRenderer>();
        lr.widthMultiplier = 0.04f;
        lr.sharedMaterial = unlit;
        lr.sortingOrder = 4;
        lr.numCapVertices = 0;
        VisionConeRenderer vision = cone.AddComponent<VisionConeRenderer>();

        GameObject label = Child(go, "StateLabel", new Vector3(0f, 0.95f, 0f), Vector3.one);
        var tmp = label.AddComponent<TextMeshPro>();
        tmp.text = "Devriye";
        tmp.fontSize = 3f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 1f, 1f, 0.8f);
        tmp.sortingOrder = 40;
        tmp.rectTransform.sizeDelta = new Vector2(3f, 1f);

        var follower = go.AddComponent<EnemyPathFollower>();
        SetMask(follower, "obstacleMask", 1 << LayerWall);
        SetFloat(follower, "bodyRadius", 0.35f);

        var senses = go.AddComponent<EnemySenses>();
        SetMask(senses, "obstacleMask", 1 << LayerWall);

        var flash = go.AddComponent<DamageFlash>();
        SetArray(flash, "renderers", new Object[] { bodySr });

        EnemyBase enemy;
        if (isWisp)
        {
            var w = go.AddComponent<PhantomWisp>();
            Set(w, "data", wispData);
            Set(w, "projectilePrefab", bolt.GetComponent<Projectile>());
            enemy = w;
        }
        else
        {
            var g = go.AddComponent<ShadowGuard>();
            Set(g, "data", guardData);
            enemy = g;
        }
        Set(enemy, "visionCone", vision);
        Set(enemy, "damageFlash", flash);
        Set(enemy, "flashedParticlesPrefab", stunFx);
        Set(enemy, "stateLabel", tmp);

        return SavePrefab(go, $"{Root}/Prefabs/{name}.prefab");
    }

    private static GameObject CreateRelicPrefab(ParticleSystem collectFx)
    {
        // Emanet: altın maske / ankh / scarab (konuma göre seçilir), hafif altın parıltı
        GameObject go = NewObject("Relic", LayerInteractable, null);
        go.transform.localScale = Vector3.one * 0.85f;
        SpriteRenderer sr = AddSprite(go, ShutterItemArt.Relics[0], Color.white, 6);
        var variant = go.AddComponent<SpriteVariant>();
        Set(variant, "spriteRenderer", sr);
        SetArray(variant, "variants", ShutterItemArt.Relics);
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.4f;
        AddPointLight(go, "RelicGlow", Vector3.zero, new Color(1f, 0.8f, 0.35f), 0.9f, 1.5f, true);
        var relic = go.AddComponent<Relic>();
        Set(relic, "collectEffectPrefab", collectFx);
        return SavePrefab(go, Root + "/Prefabs/Relic.prefab");
    }

    private static GameObject CreateBatteryPrefab(ParticleSystem collectFx)
    {
        // Pil yerine yağ kandili: flaş şarjını doldurur, alevi titreşir
        GameObject go = NewObject("OilLamp", LayerInteractable, null);
        go.transform.localScale = Vector3.one * 0.8f;
        AddSprite(go, ShutterItemArt.OilLamp, Color.white, 6);
        var box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(0.9f, 0.8f);
        AddPointLight(go, "LampFlame", new Vector3(0.22f, 0.28f, 0f), new Color(1f, 0.62f, 0.25f), 1.1f, 1.9f, true, true);
        var battery = go.AddComponent<BatteryPickup>();
        Set(battery, "collectEffectPrefab", collectFx);
        return SavePrefab(go, Root + "/Prefabs/Battery.prefab");
    }

    private static GameObject CreateDoorPrefab(ParticleSystem openFx)
    {
        // Mezar kapısı: altın çerçeveli taş levha, ortasında flaşa duyarlı "göz" sensörü
        GameObject go = NewObject("FlashDoor", LayerWall, null);
        SpriteRenderer doorSr = AddSprite(go, ShutterItemArt.TombDoor, Color.white, 1);
        var box = go.AddComponent<BoxCollider2D>();
        box.size = Vector2.one;
        GameObject sensor = Child(go, "Sensor", new Vector3(0f, 0.19f, 0f), Vector3.one * 0.25f);
        SpriteRenderer sensorSr = AddGlowSprite(sensor, circle, new Color(0.5f, 0.1f, 0.1f), 2);
        var door = go.AddComponent<FlashDoor>();
        Set(door, "solidCollider", box);
        Set(door, "doorRenderer", doorSr);
        Set(door, "sensorLight", sensorSr);
        Set(door, "openEffectPrefab", openFx);
        return SavePrefab(go, Root + "/Prefabs/FlashDoor.prefab");
    }

    private static GameObject CreateTrapPrefab()
    {
        // Dikenli taş plaka: kendi ışığıyla görünür (karanlıkta da uyarısı fark edilsin)
        GameObject go = NewObject("SpikeTrap", LayerInteractable, null);
        go.transform.localScale = Vector3.one * 0.9f;
        SpriteRenderer sr = AddGlowSprite(go, ShutterItemArt.SpikePlate, new Color(0.5f, 0.5f, 0.5f), -5);
        go.AddComponent<BoxCollider2D>().isTrigger = true;
        var trap = go.AddComponent<SpikeTrap>();
        Set(trap, "spriteRenderer", sr);
        SetColor(trap, "inactiveColor", new Color(0.5f, 0.5f, 0.5f));
        SetColor(trap, "warningColor", new Color(1f, 0.62f, 0.2f));
        SetColor(trap, "activeColor", new Color(1f, 0.3f, 0.25f));
        return SavePrefab(go, Root + "/Prefabs/SpikeTrap.prefab");
    }

    private static GameObject CreateExitPrefab()
    {
        // Firavun kapısı: kumtaşı sütunlar + altın lento; ortadaki portal kilitliyken kırmızı, açılınca yeşil
        GameObject go = NewObject("Exit", LayerInteractable, null);
        AddSprite(go, ShutterItemArt.PharaohGate, Color.white, -3);
        GameObject portal = Child(go, "Portal", new Vector3(0f, -0.156f, 0f), new Vector3(0.5f, 0.69f, 1f));
        SpriteRenderer sr = AddGlowSprite(portal, square, new Color(0.55f, 0.12f, 0.1f), -4);
        go.AddComponent<BoxCollider2D>().isTrigger = true;
        var exit = go.AddComponent<LevelExit>();
        Set(exit, "spriteRenderer", sr);
        Light2D exitLight = AddPointLight(go, "ExitGlow", Vector3.zero, new Color(0.55f, 0.12f, 0.1f), 0.6f, 2.4f, true);
        Set(exit, "exitLight", exitLight);
        SetColor(exit, "lockedColor", new Color(0.55f, 0.12f, 0.1f));
        SetColor(exit, "unlockedColor", new Color(0.3f, 1f, 0.5f));
        return SavePrefab(go, Root + "/Prefabs/Exit.prefab");
    }

    private static void SetColor(Object target, string field, Color value)
    {
        var so = new SerializedObject(target);
        SerializedProperty p = Find(so, target, field);
        if (p == null) return;
        p.colorValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ------------------------------------------------------------------ SAHNE

    // layoutPath: ASCII harita, nextScene: çıkıştan sonra yüklenecek sahne (boşsa Win ekranı)
    private static void BuildScene(string layoutPath, string scenePath, string nextScene, SfxLibrary sfx,
        Tile floorTile, Tile wallTile, ParticleSystem fxHit, LevelPrefabs prefabs)
    {
        // --- Grid + Tilemap'ler
        var gridGo = new GameObject("Grid");
        gridGo.AddComponent<Grid>();

        GameObject floorGo = Child(gridGo, "Floor", Vector3.zero, Vector3.one);
        Tilemap floor = floorGo.AddComponent<Tilemap>();
        var floorRenderer = floorGo.AddComponent<TilemapRenderer>();
        floorRenderer.sortingOrder = -10;
        floorRenderer.sharedMaterial = lit;

        GameObject wallsGo = Child(gridGo, "Walls", Vector3.zero, Vector3.one);
        wallsGo.layer = LayerWall;
        Tilemap walls = wallsGo.AddComponent<Tilemap>();
        var wallRenderer = wallsGo.AddComponent<TilemapRenderer>();
        wallRenderer.sortingOrder = 0;
        wallRenderer.sharedMaterial = lit;
        wallsGo.AddComponent<TilemapCollider2D>();
        // Duvarlar ışığı keser: flaş ve fener duvarın arkasındaki odayı aydınlatmaz (şekil collider'dan alınır)
        var wallShadow = wallsGo.AddComponent<ShadowCaster2D>();
        wallShadow.castingOption = ShadowCaster2D.ShadowCastingOptions.CastShadow;

        // Dekor: çarpışmasız, zeminin üstünde, karakterlerin altında
        GameObject decorGo = Child(gridGo, "Decor", Vector3.zero, Vector3.one);
        Tilemap decor = decorGo.AddComponent<Tilemap>();
        var decorRenderer = decorGo.AddComponent<TilemapRenderer>();
        decorRenderer.sortingOrder = -9;
        decorRenderer.sharedMaterial = lit;

        var pathGrid = gridGo.AddComponent<PathGrid>();
        Set(pathGrid, "floorTilemap", floor);
        SetMask(pathGrid, "obstacleMask", 1 << LayerWall);

        // --- Player
        GameObject player = BuildPlayer(fxHit);

        // --- Bölümü boya
        var spawned = new GameObject("Spawned");
        var painter = gridGo.AddComponent<LevelPainter>();
        Set(painter, "layout", AssetDatabase.LoadAssetAtPath<TextAsset>(layoutPath));
        Set(painter, "floorTilemap", floor);
        Set(painter, "wallTilemap", walls);
        Set(painter, "floorTile", floorTile);
        Set(painter, "wallTile", wallTile);
        SetArray(painter, "floorVariants", ShutterMuseumArt.FloorVariants);
        SetArray(painter, "wallFaceTiles", ShutterMuseumArt.WallFaces);
        Set(painter, "decorTilemap", decor);
        SetArray(painter, "cornerDecor", ShutterMuseumArt.CornerDecor);
        SetArray(painter, "wallDecor", ShutterMuseumArt.WallDecor);
        Set(painter, "player", player.transform);
        Set(painter, "spawnedParent", spawned.transform);
        // Büyük harf = normal düşman, küçük harf = elit (Level 2)
        SetMarkers(painter, new[] { "G", "W", "g", "w", "R", "B", "D", "T", "E" },
            new[] { prefabs.guard, prefabs.wisp, prefabs.guardElite, prefabs.wispElite,
                    prefabs.relic, prefabs.battery, prefabs.door, prefabs.trap, prefabs.exit });
        painter.Paint();

        // Işıklar: global ışık (çalışma anında) + her mangalın titreyen alevi
        var lightingGo = new GameObject("Lighting");
        lightingGo.AddComponent<MuseumLighting>();
        Tile brazier = ShutterMuseumArt.CornerDecor[2];
        BoundsInt bounds = decor.cellBounds;
        foreach (Vector3Int cell in bounds.allPositionsWithin)
        {
            if (decor.GetTile(cell) != brazier) continue;
            Vector3 pos = decor.GetCellCenterWorld(cell) + new Vector3(0f, 0.3f, 0f);
            Light2D fire = AddPointLight(lightingGo, "BrazierLight", pos, new Color(1f, 0.55f, 0.2f), 1.0f, 3.6f, true, true, true);
            fire.shadowIntensity = 0.7f;
        }

        // Çıkış kapısı bir sonraki bölümü bilsin
        LevelExit levelExit = spawned.GetComponentInChildren<LevelExit>();
        if (levelExit != null)
        {
            var exitSo = new SerializedObject(levelExit);
            exitSo.FindProperty("nextSceneName").stringValue = nextScene;
            exitSo.ApplyModifiedPropertiesWithoutUndo();
        }

        // Ses çalar (ilk bölümdeki örnek sahneler arası yaşar)
        var audioGo = new GameObject("Audio");
        Set(audioGo.AddComponent<SfxPlayer>(), "library", sfx);

        // --- Kamera
        var rig = new GameObject("CameraRig");
        rig.transform.position = new Vector3(player.transform.position.x, player.transform.position.y, -10f);
        var follow = rig.AddComponent<CameraFollow>();
        Set(follow, "target", player.transform);

        GameObject camGo = Child(rig, "Main Camera", Vector3.zero, Vector3.one);
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.GetUniversalAdditionalCameraData().SetRenderer(rendererIndex);
        cam.orthographic = true;
        cam.orthographicSize = 7f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(13, 9, 5, 255); // koyu, sıcak "kapalı müze" karanlığı
        camGo.AddComponent<AudioListener>();
        var shake = camGo.AddComponent<CameraShake>();
        Set(shake, "flashCamera", player.GetComponent<FlashCamera>());
        Set(shake, "playerHealth", player.GetComponent<PlayerHealth>());

        // --- GameManager
        var managerGo = new GameObject("GameManager");
        var gsm = managerGo.AddComponent<GameStateManager>();
        Set(gsm, "input", player.GetComponent<PlayerInputReader>());
        Set(gsm, "playerHealth", player.GetComponent<PlayerHealth>());

        // --- UI
        BuildUI(gsm, player);

        // --- Kaydet
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), scenePath);
    }

    private static GameObject BuildPlayer(ParticleSystem fxHit)
    {
        GameObject player = NewObject("Player", LayerPlayer, null);
        player.tag = "Player";

        var rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        player.AddComponent<CircleCollider2D>().radius = 0.35f;

        GameObject body = Child(player, "Body", new Vector3(0f, 0.12f, 0f), Vector3.one);
        SpriteRenderer bodySr = AddSprite(body, ShutterCharacterArt.Player[0], Color.white, 10);
        AddCharacterVisual(body, bodySr, ShutterCharacterArt.Player, false);

        GameObject pivot = Child(player, "AimPivot", Vector3.zero, Vector3.one);
        GameObject lens = Child(pivot, "Lens", new Vector3(0.35f, 0f, 0f), new Vector3(0.25f, 0.2f, 1f));
        SpriteRenderer lensSr = AddSprite(lens, square, new Color(0.45f, 0.45f, 0.45f), 11);
        GameObject origin = Child(pivot, "FlashOrigin", new Vector3(0.45f, 0f, 0f), Vector3.one);

        GameObject visualGo = Child(origin, "FlashVisual", Vector3.zero, Vector3.one);
        visualGo.AddComponent<MeshFilter>();
        visualGo.AddComponent<MeshRenderer>().sharedMaterial = unlit;
        var visual = visualGo.AddComponent<FlashVisual>();

        GameObject particlesGo = Child(origin, "FlashParticles", Vector3.zero, Vector3.one);
        ParticleSystem flashPs = ConfigureBurst(particlesGo, new Color(1f, 1f, 0.8f), 25, 0.3f, 5f, 7f, 0.08f);
        ParticleSystem.ShapeModule shape = flashPs.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 30f;
        shape.radius = 0.05f;
        shape.rotation = new Vector3(0f, 90f, 0f); // koni +X'e baksın
        particlesGo.GetComponent<ParticleSystemRenderer>().sortingOrder = 21;
        Set(visual, "flashParticles", flashPs);

        // Bileşenler
        var input = player.AddComponent<PlayerInputReader>();
        Set(input, "actions", AssetDatabase.LoadAssetAtPath<InputActionAsset>(Root + "/Input/ShutterControls.inputactions"));

        var movement = player.AddComponent<PlayerMovement>();
        Set(movement, "input", input);

        var aim = player.AddComponent<PlayerAim>();
        Set(aim, "input", input);
        Set(aim, "aimPivot", pivot.transform);
        Set(aim, "flashOrigin", origin.transform);

        var damageFlash = player.AddComponent<DamageFlash>();
        SetArray(damageFlash, "renderers", new Object[] { bodySr, lensSr });

        var health = player.AddComponent<PlayerHealth>();
        Set(health, "damageFlash", damageFlash);
        Set(health, "hitParticlesPrefab", fxHit);

        player.AddComponent<PlayerInventory>();

        var flash = player.AddComponent<FlashCamera>();
        Set(flash, "input", input);
        Set(flash, "aim", aim);
        Set(flash, "flashVisual", visual);
        SetMask(flash, "targetMask", (1 << LayerEnemy) | (1 << LayerWall));
        SetMask(flash, "obstacleMask", 1 << LayerWall);

        // Karanlık müze: oyuncunun çevresindeki küçük fener halkası + flaş patlayınca parlayan koni ışığı
        AddPointLight(player, "PlayerLight", Vector3.zero, new Color(1f, 0.92f, 0.75f), 0.9f, 3.6f, true, false, true);
        Light2D flashLight = AddPointLight(origin, "FlashLight", Vector3.zero, new Color(1f, 0.98f, 0.88f), 0f, 6.5f,
            false, false, true, 75f);
        flashLight.transform.localRotation = Quaternion.Euler(0f, 0f, -90f); // koni +X (nişan yönü)
        Set(flashLight.gameObject.AddComponent<FlashLight>(), "flashCamera", flash);
        Light2D flashBurst = AddPointLight(player, "FlashBurst", Vector3.zero, new Color(1f, 0.98f, 0.88f), 0f, 2.5f, false);
        Set(flashBurst.gameObject.AddComponent<FlashLight>(), "flashCamera", flash);
        SetFloat(flashBurst.GetComponent<FlashLight>(), "peakIntensity", 1.5f);

        return player;
    }

    // ------------------------------------------------------------------ UI

    private static void BuildUI(GameStateManager gsm, GameObject player)
    {
        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        esGo.AddComponent<InputSystemUIInputModule>();

        var canvasGo = new GameObject("Canvas");
        canvasGo.layer = LayerMask.NameToLayer("UI");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        const string controls = "WASD  Hareket     Fare  Nişan     Sol Tık / Space  Flaş     ESC  Duraklat";

        // HUD
        GameObject hud = UIObject("HUDPanel", canvasGo.transform);
        Stretch(hud);
        TMP_Text healthText = UIText("HealthText", hud.transform, "CAN", 30, TextAlignmentOptions.Left,
            new Vector2(0f, 1f), new Vector2(40f, -40f), new Vector2(300f, 40f));
        Slider healthBar = UISlider("HealthBar", hud.transform, new Vector2(0f, 1f), new Vector2(40f, -85f),
            new Vector2(320f, 22f), new Color(0.85f, 0.2f, 0.2f), out _);
        UIText("FlashLabel", hud.transform, "FLAŞ", 24, TextAlignmentOptions.Left,
            new Vector2(0f, 1f), new Vector2(40f, -120f), new Vector2(300f, 34f));
        Slider chargeBar = UISlider("ChargeBar", hud.transform, new Vector2(0f, 1f), new Vector2(40f, -160f),
            new Vector2(320f, 22f), new Color(1f, 0.95f, 0.6f), out Image chargeFill);
        TMP_Text relicText = UIText("RelicText", hud.transform, "EMANET 0/3", 36, TextAlignmentOptions.Right,
            new Vector2(1f, 1f), new Vector2(-40f, -40f), new Vector2(400f, 50f));
        UIText("ControlsHint", hud.transform, controls, 22, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(1600f, 40f)).color = new Color(1f, 1f, 1f, 0.6f);

        // Ekran flaşı
        GameObject screenFlash = UIObject("ScreenFlash", canvasGo.transform);
        Stretch(screenFlash);
        screenFlash.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
        var overlay = screenFlash.AddComponent<ScreenFlashOverlay>();
        Set(overlay, "flashCamera", player.GetComponent<FlashCamera>());

        // Ekran yöneticisi önce eklenir: bilgi paneli butonları ona bağlanır
        var screens = canvasGo.AddComponent<UIScreenManager>();

        // Paneller
        GameObject menu = UIPanel("MainMenuPanel", canvasGo.transform, 0.92f);
        UIText("Title", menu.transform, "SHUTTER", 140, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 260f), new Vector2(1200f, 180f));
        UIText("Goal", menu.transform, "Lanetli bir müze. Eski, flaşlı bir fotoğraf makinesi.\nTüm emanetleri topla ve çıkışa ulaş.",
            34, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0f, 110f), new Vector2(1400f, 110f));
        UIText("Controls", menu.transform, controls, 28, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(1600f, 50f)).color = new Color(1f, 1f, 1f, 0.7f);
        UIButton("StartButton", menu.transform, "BAŞLA", new Vector2(0f, -90f), gsm.StartGame);
        UIButton("InfoButton", menu.transform, "NASIL OYNANIR", new Vector2(0f, -180f), screens.ShowInfo);
        UIButton("SettingsButton", menu.transform, "AYARLAR", new Vector2(0f, -270f), screens.ShowSettings);
        UIButton("QuitButton", menu.transform, "ÇIKIŞ", new Vector2(0f, -360f), gsm.QuitGame);

        GameObject info = BuildInfoPanel(canvasGo.transform, screens);

        GameObject pause = UIPanel("PausePanel", canvasGo.transform, 0.75f);
        UIText("Title", pause.transform, "DURAKLATILDI", 100, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 220f), new Vector2(1000f, 140f));
        UIText("Controls", pause.transform, controls, 28, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 110f), new Vector2(1600f, 50f));
        UIButton("ResumeButton", pause.transform, "DEVAM ET", new Vector2(0f, 0f), gsm.TogglePause);
        UIButton("SettingsButton", pause.transform, "AYARLAR", new Vector2(0f, -90f), screens.ShowSettings);
        UIButton("RestartButton", pause.transform, "YENİDEN BAŞLA", new Vector2(0f, -180f), gsm.Restart);
        UIButton("MenuButton", pause.transform, "ANA MENÜ", new Vector2(0f, -270f), gsm.ReturnToMainMenu);

        GameObject over = UIPanel("GameOverPanel", canvasGo.transform, 0.85f);
        UIText("Title", over.transform, "YAKALANDIN!", 100, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 180f), new Vector2(1400f, 140f)).color = new Color(1f, 0.3f, 0.3f);
        UIButton("RestartButton", over.transform, "YENİDEN BAŞLA", new Vector2(0f, 0f), gsm.Restart);
        UIButton("MenuButton", over.transform, "ANA MENÜ", new Vector2(0f, -100f), gsm.ReturnToMainMenu);

        GameObject win = UIPanel("WinPanel", canvasGo.transform, 0.85f);
        UIText("Title", win.transform, "EMANETLERLE KAÇTIN!", 90, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 180f), new Vector2(1600f, 140f)).color = new Color(0.4f, 1f, 0.55f);
        UIButton("RestartButton", win.transform, "TEKRAR OYNA", new Vector2(0f, 0f), gsm.Restart);
        UIButton("MenuButton", win.transform, "ANA MENÜ", new Vector2(0f, -100f), gsm.ReturnToMainMenu);

        // Ayarlar: menü ve duraklatma panellerinin üstünde açılan katman (en son eklenir -> en üstte çizilir)
        GameObject settings = BuildSettingsPanel(canvasGo.transform);

        // Canvas üzerindeki yöneticiler (paneller kapansa da event kaçırmasınlar)
        Set(screens, "gameState", gsm);
        Set(screens, "mainMenuPanel", menu);
        Set(screens, "infoPanel", info);
        Set(screens, "settingsPanel", settings);
        Set(screens, "hudPanel", hud);
        Set(screens, "pausePanel", pause);
        Set(screens, "gameOverPanel", over);
        Set(screens, "winPanel", win);

        var hudController = canvasGo.AddComponent<HUDController>();
        Set(hudController, "playerHealth", player.GetComponent<PlayerHealth>());
        Set(hudController, "flashCamera", player.GetComponent<FlashCamera>());
        Set(hudController, "inventory", player.GetComponent<PlayerInventory>());
        Set(hudController, "healthBar", healthBar);
        Set(hudController, "healthText", healthText);
        Set(hudController, "chargeBar", chargeBar);
        Set(hudController, "chargeFill", chargeFill);
        Set(hudController, "relicText", relicText);

        // Başlangıçta sadece menü açık görünsün (GameStateManager zaten ayarlar)
        pause.SetActive(false);
        over.SetActive(false);
        win.SetActive(false);
        info.SetActive(false); // UIScreenManager ilk açılışta gösterir
        settings.SetActive(false);
    }

    // Ayarlar paneli: ses (-/+), tam ekran, karanlık müze
    private static GameObject BuildSettingsPanel(Transform canvas)
    {
        GameObject panel = UIPanel("SettingsPanel", canvas, 1f);
        panel.GetComponent<Image>().color = new Color(0.07f, 0.05f, 0.03f, 0.97f);
        var menu = panel.AddComponent<SettingsMenu>();

        UIText("Title", panel.transform, "AYARLAR", 100, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 260f), new Vector2(1000f, 140f)).color = new Color(0.89f, 0.72f, 0.26f);

        UIText("VolumeLabel", panel.transform, "SES SEVİYESİ", 36, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 140f), new Vector2(600f, 50f));
        TMP_Text minus = UIButton("VolumeDown", panel.transform, "-", new Vector2(-170f, 70f), menu.VolumeDown);
        TMP_Text plus = UIButton("VolumeUp", panel.transform, "+", new Vector2(170f, 70f), menu.VolumeUp);
        foreach (TMP_Text t in new[] { minus, plus })
        {
            ((RectTransform)t.transform.parent).sizeDelta = new Vector2(90f, 72f);
            ((RectTransform)t.transform).sizeDelta = new Vector2(90f, 72f);
            t.fontSize = 48;
        }
        TMP_Text volumeValue = UIText("VolumeValue", panel.transform, "%100", 40, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 70f), new Vector2(220f, 72f));

        TMP_Text fullscreen = UIButton("FullscreenButton", panel.transform, "TAM EKRAN", new Vector2(0f, -40f), menu.ToggleFullscreen);
        TMP_Text dark = UIButton("DarkModeButton", panel.transform, "KARANLIK MÜZE", new Vector2(0f, -130f), menu.ToggleDarkMode);
        foreach (TMP_Text t in new[] { fullscreen, dark })
        {
            ((RectTransform)t.transform.parent).sizeDelta = new Vector2(520f, 72f);
            ((RectTransform)t.transform).sizeDelta = new Vector2(520f, 72f);
        }
        UIButton("BackButton", panel.transform, "GERİ", new Vector2(0f, -260f), menu.Close);

        Set(menu, "volumeValue", volumeValue);
        Set(menu, "fullscreenLabel", fullscreen);
        Set(menu, "darkModeLabel", dark);
        return panel;
    }

    // ------------------------------------------------------------------ IŞIK

    // URP 2D Renderer'ı oluşturur ve pipeline'ın renderer listesine ekler (yalnızca SHUTTER kameraları kullanır).
    private static int Ensure2DRenderer()
    {
        const string path = Root + "/Settings/Shutter2DRenderer.asset";
        const string urpPath = "Packages/com.unity.render-pipelines.universal";

        var data = AssetDatabase.LoadAssetAtPath<Renderer2DData>(path);
        if (data == null)
        {
            Directory.CreateDirectory(Path.GetFullPath(Root + "/Settings"));
            data = ScriptableObject.CreateInstance<Renderer2DData>();
            AssetDatabase.CreateAsset(data, path);
            ResourceReloader.ReloadAllNullIn(data, urpPath);
            var dataSo = new SerializedObject(data);
            SerializedProperty post = dataSo.FindProperty("m_PostProcessData");
            if (post != null && post.objectReferenceValue == null)
                post.objectReferenceValue = AssetDatabase.LoadAssetAtPath<Object>(urpPath + "/Runtime/Data/PostProcessData.asset");
            dataSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
        }

        var pipeline = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
        if (pipeline == null)
        {
            Debug.LogError("SHUTTER: URP asset bulunamadı, 2D ışıklar çalışmayacak.");
            return 0;
        }

        var so = new SerializedObject(pipeline);
        SerializedProperty list = so.FindProperty("m_RendererDataList");
        for (int i = 0; i < list.arraySize; i++)
            if (list.GetArrayElementAtIndex(i).objectReferenceValue == data) return i;

        list.arraySize++;
        list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = data;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(pipeline);
        AssetDatabase.SaveAssets();
        return list.arraySize - 1;
    }

    // Nokta ışık. darkOnly: yalnızca karanlık müze modunda yanar. angle < 360: koni (yerel +Y yönüne bakar).
    private static Light2D AddPointLight(GameObject parent, string name, Vector3 localPos, Color color, float intensity,
        float radius, bool darkOnly, bool flicker = false, bool shadows = false, float angle = 360f)
    {
        GameObject go = Child(parent, name, localPos, Vector3.one);
        var light = go.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.pointLightInnerRadius = 0f;
        light.pointLightOuterRadius = radius;
        light.pointLightOuterAngle = angle;
        light.pointLightInnerAngle = angle >= 360f ? 360f : Mathf.Max(0f, angle - 25f); // tam daire: açısal sönüm kaması olmasın
        light.falloffIntensity = 0.6f;
        light.shadowsEnabled = shadows;
        light.shadowIntensity = 0.85f;
        if (darkOnly)
        {
            var dm = go.AddComponent<DarkModeLight>();
            if (flicker)
            {
                var so = new SerializedObject(dm);
                so.FindProperty("flicker").boolValue = true;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
        return light;
    }

    // Oyunun başında çıkan Türkçe "Nasıl Oynanır" sayfası
    private static GameObject BuildInfoPanel(Transform canvas, UIScreenManager screens)
    {
        GameObject info = UIPanel("InfoPanel", canvas, 0.97f);
        info.GetComponent<Image>().color = new Color(0.07f, 0.05f, 0.03f, 1f); // koyu mezar kahvesi

        Color gold = new Color(0.89f, 0.72f, 0.26f);
        TMP_Text title = UIText("Title", info.transform, "SHUTTER'A HOŞ GELDİN", 84, TextAlignmentOptions.Center,
            new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(1600f, 110f));
        title.color = gold;

        UIText("Story", info.transform,
            "Gece yarısı lanetli bir Mısır müzesinde mahsur kaldın. Elinde yalnızca eski, flaşlı bir fotoğraf makinesi var.\n" +
            "Firavunun muhafızları ve huzursuz ruhlar uyandı... Kutsal emanetleri kurtar ve buradan kaç!",
            28, TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(1650f, 90f))
            .color = new Color(1f, 1f, 1f, 0.85f);

        const string h = "<color=#E2B743><b>";
        const string he = "</b></color>";

        string left =
            h + "AMAÇ" + he + "\n" +
            "• Bölümdeki tüm kutsal emanetleri (altın maske, ankh, scarab) topla.\n" +
            "• Hepsini toplayınca firavun kapısı yeşile döner, oraya ulaş.\n" +
            "• Oyunda 2 bölüm var; 2. bölüm daha büyük ve daha zor.\n" +
            "• 5 canın var, düşerse yakalanırsın.\n\n" +
            h + "KONTROLLER" + he + "\n" +
            "<b>WASD</b>  —  Hareket\n" +
            "<b>Fare</b>  —  Nişan al\n" +
            "<b>Sol Tık / Space</b>  —  Flaş patlat\n" +
            "<b>ESC</b>  —  Duraklat\n\n" +
            h + "FLAŞ" + he + "\n" +
            "• Her flaş, şarjın dörtte birini harcar; şarj zamanla yavaşça dolar.\n" +
            "• Yağ kandilleri şarjı hızla doldurur (şarjın doluyken alınmaz).\n" +
            "• Müze karanlık: flaş patladığında önündeki alanı bir anlığına aydınlatır.\n" +
            "• Karanlık modu Ayarlar'dan kapatabilirsin.";

        string right =
            h + "DÜŞMANLAR" + he + "\n" +
            "<color=#E05050><b>Gölge Muhafız</b></color> — Seni görünce kovalar, yakına gelince mızrakla vurur. " +
            "Turuncu parlarsa saldırmak üzeredir, kaç! Flaş onu bir süre sersemletir.\n" +
            "<color=#B9A6FF><b>Hayalet Ruh</b></color> — Uzaktan enerji topu atar, çok yaklaşırsan kaçar. " +
            "Flaş onu korkutup kaçırır.\n" +
            "<color=#7FFFE0><b>Elit düşmanlar</b></color> (2. bölüm, altın / turkuaz renkli) — daha hızlıdır, " +
            "daha uzağı görür ve daha kısa süre sersemler.\n\n" +
            h + "KAPILAR VE TUZAKLAR" + he + "\n" +
            "• Kırmızı ışıklı taş kapılar flaşla açılır.\n" +
            "• Diken tuzakları önce turuncu yanıp söner, sonra açılır. Zamanlamana dikkat et!\n\n" +
            h + "İPUÇLARI" + he + "\n" +
            "• Düşmanların görüş konisine girme; arkalarından çok yaklaşırsan da fark ederler.\n" +
            "• Karanlıkta parlayan gözlere dikkat et: muhafızlar kırmızı, ruhlar turkuaz parlar.\n" +
            "• Flaşı boşa harcama; şarjın biterse savunmasız kalırsın.\n" +
            "• Sesleri dinle: düşman seni fark ettiğinde uyarı sesi çalar.";

        InfoColumn("LeftColumn", info.transform, left, new Vector2(-430f, -30f));
        InfoColumn("RightColumn", info.transform, right, new Vector2(430f, -30f));

        UIButton("ContinueButton", info.transform, "DEVAM ET", new Vector2(0f, -440f), screens.HideInfo);
        return info;
    }

    private static void InfoColumn(string name, Transform parent, string text, Vector2 position)
    {
        TMP_Text t = UIText(name, parent, text, 27, TextAlignmentOptions.TopLeft,
            new Vector2(0.5f, 0.5f), position, new Vector2(800f, 640f));
        t.enableAutoSizing = true;   // uzun metin kutuya sığsın
        t.fontSizeMin = 16f;
        t.fontSizeMax = 27f;
        t.lineSpacing = 6f;
    }

    private static GameObject UIObject(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void Stretch(GameObject go)
    {
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static void Place(GameObject go, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var rt = (RectTransform)go.transform;
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
    }

    private static GameObject UIPanel(string name, Transform parent, float alpha)
    {
        GameObject panel = UIObject(name, parent);
        Stretch(panel);
        panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, alpha);
        return panel;
    }

    private static TMP_Text UIText(string name, Transform parent, string text, float size,
        TextAlignmentOptions align, Vector2 anchor, Vector2 position, Vector2 rectSize)
    {
        GameObject go = UIObject(name, parent);
        Place(go, anchor, position, rectSize);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.alignment = align;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static TMP_Text UIButton(string name, Transform parent, string label, Vector2 position, UnityAction onClick)
    {
        GameObject go = UIObject(name, parent);
        Place(go, new Vector2(0.5f, 0.5f), position, new Vector2(360f, 72f));
        var image = go.AddComponent<Image>();
        image.color = new Color(0.12f, 0.12f, 0.12f, 1f);
        var button = go.AddComponent<Button>();
        go.AddComponent<UIClickSound>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(0.85f, 0.85f, 0.85f);
        colors.pressedColor = new Color(0.6f, 0.6f, 0.6f);
        button.colors = colors;
        UnityEventTools.AddPersistentListener(button.onClick, onClick);

        TMP_Text text = UIText("Label", go.transform, label, 34, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(360f, 72f));
        text.color = Color.white;
        return text;
    }

    private static Slider UISlider(string name, Transform parent, Vector2 anchor, Vector2 position,
        Vector2 size, Color fillColor, out Image fill)
    {
        GameObject go = UIObject(name, parent);
        Place(go, anchor, position, size);

        GameObject bg = UIObject("Background", go.transform);
        Stretch(bg);
        bg.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.12f);

        GameObject fillArea = UIObject("Fill Area", go.transform);
        Stretch(fillArea);
        GameObject fillGo = UIObject("Fill", fillArea.transform);
        Stretch(fillGo);
        fill = fillGo.AddComponent<Image>();
        fill.color = fillColor;

        var slider = go.AddComponent<Slider>();
        slider.fillRect = (RectTransform)fillGo.transform;
        slider.interactable = false;
        slider.transition = Selectable.Transition.None;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
        return slider;
    }

    // ------------------------------------------------------------------ YARDIMCILAR

    private static GameObject NewObject(string name, int layer, Transform parent)
    {
        var go = new GameObject(name) { layer = layer };
        if (parent != null) go.transform.SetParent(parent, false);
        return go;
    }

    private static GameObject Child(GameObject parent, string name, Vector3 localPos, Vector3 localScale)
    {
        var go = new GameObject(name) { layer = parent.layer };
        go.transform.SetParent(parent.transform, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        return go;
    }

    private static SpriteRenderer AddSprite(GameObject go, Sprite sprite, Color color, int order)
    {
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = order;
        sr.sharedMaterial = lit;
        return sr;
    }

    // Kendi ışığını yayan sprite (karanlıkta da görünür): enerji topu, kapı sensörü, hayalet, portal...
    private static SpriteRenderer AddGlowSprite(GameObject go, Sprite sprite, Color color, int order)
    {
        SpriteRenderer sr = AddSprite(go, sprite, color, order);
        sr.sharedMaterial = unlit;
        return sr;
    }

    private static GameObject SavePrefab(GameObject go, string path)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static SerializedProperty Find(SerializedObject so, Object target, string field)
    {
        SerializedProperty p = so.FindProperty(field);
        if (p == null) Debug.LogError($"SHUTTER: '{field}' not found on {target.GetType().Name}");
        return p;
    }

    private static void Set(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        SerializedProperty p = Find(so, target, field);
        if (p == null) return;
        p.objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetMask(Object target, string field, int mask)
    {
        var so = new SerializedObject(target);
        SerializedProperty p = Find(so, target, field);
        if (p == null) return;
        p.intValue = mask;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AddCharacterVisual(GameObject body, SpriteRenderer sr, Sprite[] art, bool floating)
    {
        var visual = body.AddComponent<CharacterVisual>();
        Set(visual, "spriteRenderer", sr);
        Set(visual, "idleSprite", art[0]);
        Set(visual, "stepSprite", art[1]);
        var so = new SerializedObject(visual);
        so.FindProperty("floating").boolValue = floating;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetFloat(Object target, string field, float value)
    {
        var so = new SerializedObject(target);
        SerializedProperty p = Find(so, target, field);
        if (p == null) return;
        p.floatValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetArray(Object target, string field, Object[] values)
    {
        var so = new SerializedObject(target);
        SerializedProperty p = Find(so, target, field);
        if (p == null) return;
        p.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetMarkers(LevelPainter painter, string[] symbols, GameObject[] prefabs)
    {
        var so = new SerializedObject(painter);
        SerializedProperty p = Find(so, painter, "markers");
        if (p == null) return;
        p.arraySize = symbols.Length;
        for (int i = 0; i < symbols.Length; i++)
        {
            SerializedProperty e = p.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("symbol").stringValue = symbols[i];
            e.FindPropertyRelative("prefab").objectReferenceValue = prefabs[i];
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}

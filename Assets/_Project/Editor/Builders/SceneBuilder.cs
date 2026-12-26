using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

// Sahneleri kurar. Bölümler arası ortak her şey (oyuncu, kamera, arayüz, sistemler) tek "GameRig" prefab'ındadır;
// bölüm sahneleri yalnızca haritayı ekler. Böylece bir değişiklik bütün bölümlere aynı anda yansır.
public static class SceneBuilder
{
    private const string SceneFolder = Kit.Root + "/Scenes/";
    private const float CameraSize = 5.8f;

    public static int RendererIndex; // 2D Renderer'ın URP asset'indeki sırası

    // ================================================================ Ortak oyun prefab'ı
    public static GameObject BuildGameRig()
    {
        GameObject rig = Kit.New("GameRig");
        var player = (GameObject)PrefabUtility.InstantiatePrefab(PrefabBuilder.Player, rig.transform);
        var health = player.GetComponent<PlayerHealth>();
        var flash = player.GetComponent<FlashCamera>();
        SetRenderer(player.GetComponentInChildren<Camera>(true), false);

        GameObject systems = Kit.New("Systems", rig.transform);
        GameStateManager state = systems.AddComponent<GameStateManager>().Set("playerHealth", health);
        RunStats stats = systems.AddComponent<RunStats>().Set("gameState", state).Set("playerHealth", health).Set("flashCamera", flash)
            .Set("lantern", player.GetComponent<Lantern>());
        systems.AddComponent<HitStop>();
        systems.AddComponent<MuseumLighting>();
        systems.AddComponent<NoiseVisualizer>().Set("ringPrefab", EffectBuilder.NoiseRing);
        systems.AddComponent<AIDebugOverlay>().Set("lineMaterial", EffectBuilder.ConeAlpha).Set("playerVisibility", player.GetComponent<PlayerVisibility>());

        GameObject cameraRig = Kit.New("CameraRig", rig.transform, new Vector3(0f, 0f, -10f));
        Camera cam = MainCamera(cameraRig.transform, CameraSize);
        cameraRig.AddComponent<CameraFollow>().Set("target", player.transform).Set("aim", player.GetComponent<PlayerAim>()).Set("cam", cam);
        cam.gameObject.AddComponent<CameraShake>().Set("flashCamera", flash).Set("playerHealth", health).Set("aim", player.GetComponent<PlayerAim>()).Set("cam", cam);
        Atmosphere(cameraRig.transform);
        PostProcessing(rig.transform).gameObject.AddComponent<PostFxController>().Set("flashCamera", flash).Set("playerHealth", health);

        GameUiBuilder.Build(rig.transform, player, state, stats);
        EventSystemObject(rig.transform);
        return Kit.SavePrefab(rig, "");
    }

    private static Camera MainCamera(Transform parent, float size)
    {
        GameObject go = Kit.New("Main Camera", parent);
        go.tag = "MainCamera";
        var cam = go.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = size;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Kit.Hex("07090D");
        go.AddComponent<AudioListener>();
        SetRenderer(cam, true);
        return cam;
    }

    private static void SetRenderer(Camera cam, bool postProcessing)
    {
        UniversalAdditionalCameraData data = cam.GetUniversalAdditionalCameraData();
        data.SetRenderer(RendererIndex);
        data.renderPostProcessing = postProcessing;
    }

    private static void EventSystemObject(Transform parent)
    {
        GameObject go = Kit.New("EventSystem", parent);
        go.AddComponent<EventSystem>();
        go.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
    }

    // Kamerayla birlikte gezen yer sisi ve havada uçuşan tozlar
    private static void Atmosphere(Transform cameraRig)
    {
        Fog("FogFar", cameraRig, new Vector2(0.16f, 0.05f), 13f, new Color(0.72f, 0.8f, 0.95f, 0.055f));
        Fog("FogNear", cameraRig, new Vector2(-0.24f, 0.08f), 8f, new Color(0.85f, 0.78f, 0.66f, 0.04f));
        EffectBuilder.Loop("DustMotes", cameraRig, new Vector3(0f, 0f, 10f), new Vector3(24f, 14f, 0f), Kit.Hex("FFE2B0"), 14f, new Vector2(4f, 8f),
            new Vector2(0.03f, 0.08f), new Vector2(-0.1f, 0.12f), 0.12f, 31, 0.5f, true);
    }

    private static void Fog(string name, Transform parent, Vector2 wind, float tile, Color color)
    {
        GameObject go = Kit.New(name, parent, new Vector3(0f, 0f, 10f));
        go.transform.localScale = new Vector3(30f, 16f, 1f);
        go.AddComponent<MeshFilter>().sharedMesh = TintedQuad(name, color);
        go.AddComponent<MeshRenderer>().sharedMaterial = EffectBuilder.FogMaterial;
        go.AddComponent<FogDrift>().Set("wind", wind).Set("tileSize", tile);
    }

    private static Mesh TintedQuad(string name, Color color)
    {
        string path = $"{Kit.Root}/Materials/{name}.asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh == null) AssetDatabase.CreateAsset(mesh = new Mesh(), path);
        mesh.Clear();
        mesh.vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f), new Vector3(-0.5f, 0.5f) };
        mesh.uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up };
        Color linear = color.linear; // köşe renkleri doğrusal uzayda beklenir
        mesh.colors = new[] { linear, linear, linear, linear };
        mesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
        mesh.RecalculateBounds();
        EditorUtility.SetDirty(mesh);
        return mesh;
    }

    // ================================================================ Görüntü efektleri
    private static Volume PostProcessing(Transform parent)
    {
        var volume = Kit.New("PostProcessing", parent).AddComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = Profile();
        return volume;
    }

    private static VolumeProfile Profile()
    {
        var profile = Kit.Asset<VolumeProfile>("Settings/ShutterPostFx");
        T Effect<T>() where T : VolumeComponent
        {
            if (!profile.TryGet(out T c))
            {
                c = profile.Add<T>(true);
                c.name = typeof(T).Name;
                AssetDatabase.AddObjectToAsset(c, profile);
            }
            c.SetAllOverridesTo(true);
            EditorUtility.SetDirty(c);
            return c;
        }

        var bloom = Effect<Bloom>();
        bloom.threshold.value = 0.92f;
        bloom.intensity.value = 0.85f;
        bloom.scatter.value = 0.62f;
        bloom.tint.value = Kit.Hex("FFE9C8");
        bloom.highQualityFiltering.value = true;
        var tone = Effect<Tonemapping>();
        tone.mode.value = TonemappingMode.Neutral;
        var vignette = Effect<Vignette>();
        vignette.intensity.value = 0.3f;
        vignette.smoothness.value = 0.55f;
        vignette.color.value = Kit.Hex("020409");
        var color = Effect<ColorAdjustments>();
        color.postExposure.value = 0.28f;
        color.contrast.value = 10f;
        color.saturation.value = 8f;
        color.colorFilter.value = Color.white;
        color.hueShift.value = 0f;
        var grain = Effect<FilmGrain>();
        grain.type.value = FilmGrainLookup.Thin2;
        grain.intensity.value = 0.16f;
        grain.response.value = 0.8f;
        var chromatic = Effect<ChromaticAberration>();
        chromatic.intensity.value = 0f;
        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();
        return profile;
    }

    // ================================================================ Bölüm sahneleri
    public static void BuildLevel(string sceneName, string layoutFile)
    {
        NewScene();
        var rigPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Kit.Root + "/Prefabs/GameRig.prefab");
        var theme = AssetDatabase.LoadAssetAtPath<LevelTheme>(Kit.Root + "/Data/Theme_EgyptMuseum.asset");
        var rig = (GameObject)PrefabUtility.InstantiatePrefab(rigPrefab);

        GameObject level = Kit.New("Level");
        var grid = Kit.New("Grid", level.transform);
        grid.AddComponent<Grid>();
        Tilemap floor = Map(grid.transform, "Floor", -20);
        Tilemap shade = Map(grid.transform, "FloorShade", -18, EffectBuilder.Unlit);
        Tilemap top = Map(grid.transform, "WallTop", 5);
        Tilemap trim = Map(grid.transform, "WallTrim", 6);
        Tilemap face = Map(grid.transform, "WallFace", 10);
        face.tileAnchor = new Vector3(0.5f, 0f, 0f);
        face.GetComponent<TilemapRenderer>().mode = TilemapRenderer.Mode.Individual; // karakterlerle Y sırasına girer
        Tilemap walls = Map(grid.transform, "WallCollision", 0);
        walls.gameObject.layer = Kit.LayerWall;
        Object.DestroyImmediate(walls.GetComponent<TilemapRenderer>());
        walls.gameObject.AddComponent<TilemapCollider2D>(); // Not: CompositeCollider2D kullanma; boş kaydedilip duvarları geçirgen yapıyordu.

        Transform spawned = Kit.New("Spawned", level.transform).transform;
        Transform shadows = Kit.New("WallShadows", level.transform).transform;
        shadows.gameObject.AddComponent<CompositeShadowCaster2D>(); // bitişik bloklar birbirine gölge düşürmesin

        level.AddComponent<PathGrid>().Set("floorTilemap", floor).Set("obstacleMask", Kit.Mask(Kit.LayerWall, Kit.LayerLowProp));
        var layout = layoutFile != null ? AssetDatabase.LoadAssetAtPath<TextAsset>($"{Kit.Root}/Levels/{layoutFile}.txt") : null;
        LevelBuilder builder = level.AddComponent<LevelBuilder>().Set("layout", layout).Set("theme", theme).Set("generateAtRuntime", layout == null)
            .Set("floorMap", floor).Set("floorShadeMap", shade).Set("wallTopMap", top).Set("wallTrimMap", trim).Set("wallFaceMap", face).Set("collisionMap", walls)
            .Set("player", rig.GetComponentInChildren<PlayerMovement>().transform).Set("spawnedParent", spawned).Set("shadowParent", shadows)
            .Set("cameraFollow", rig.GetComponentInChildren<CameraFollow>());
        if (layout != null) builder.BuildFromLayout();

        Save(sceneName);
    }

    // Yeni sahne açılınca Unity kullanılmayan asset'leri bellekten atar; malzeme ve fontlar bu yüzden yeniden yüklenir.
    private static void NewScene()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EffectBuilder.CreateMaterials();
        FontBuilder.LoadAll();
    }

    private static Tilemap Map(Transform grid, string name, int order, Material material = null)
    {
        var map = Kit.New(name, grid).AddComponent<Tilemap>();
        var renderer = map.gameObject.AddComponent<TilemapRenderer>();
        renderer.sortingOrder = order;
        renderer.sharedMaterial = material != null ? material : EffectBuilder.Lit;
        return map;
    }

    private static void Save(string sceneName)
    {
        Kit.EnsureFolder(Kit.Root + "/Scenes");
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), SceneFolder + sceneName + ".unity");
    }

    // ================================================================ Ana menü sahnesi
    public static void BuildMenu()
    {
        NewScene();
        GameObject systems = Kit.New("Systems");
        systems.AddComponent<GameStateManager>().Set("initialState", GameState.MainMenu);
        Camera cam = MainCamera(Kit.New("CameraRig", null, new Vector3(0f, 0f, -10f)).transform, 5f);
        PostProcessing(null);
        MenuBackdrop backdrop = MenuUiBuilder.BuildBackdrop(cam);
        MenuUiBuilder.Build(backdrop);
        EventSystemObject(null);
        Save("MainMenu");
    }

    public static void RegisterScenes(params string[] names)
    {
        var list = new List<EditorBuildSettingsScene>();
        foreach (string n in names) list.Add(new EditorBuildSettingsScene(SceneFolder + n + ".unity", true));
        EditorBuildSettings.scenes = list.ToArray();
    }
}

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Menü: SHUTTER > 1 - Her Şeyi Kur. Görsellerden başlayıp prefab, veri, arayüz ve sahneleri sırayla üretir.
// Mevcut asset'leri günceller (silip baştan yapmaz), bu yüzden defalarca çalıştırılabilir.
public static class ProjectBuilder
{
    [MenuItem("SHUTTER/1 - Her Şeyi Kur")]
    public static void BuildEverything()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogWarning("SHUTTER: Önce Play modundan çık."); return; }
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        BuildAssets();
        BuildScenes();
        Debug.Log("SHUTTER: Kurulum tamamlandı.");
    }

    // 1. adım: sahne dışındaki her şey
    public static void BuildAssets()
    {
        SetupLayers();
        SetupPhysics();
        SetupRendering();
        ArtImporter.ImportAll();
        EffectBuilder.CreateMaterials();
        EffectBuilder.CreateBursts();
        PrefabBuilder.BuildAll();
        LevelTheme theme = DataBuilder.Theme(PrefabBuilder.Markers, PrefabBuilder.Banner, PrefabBuilder.ShadowBlock);
        FontBuilder.CreateAll();
        DataBuilder.Config(DataBuilder.Difficulties(), PersistentBuilder.Build());
        SceneBuilder.BuildGameRig();
        AssetDatabase.SaveAssets();
    }

    // 2. adım: sahneler (yalnızca harita değiştiyse tek başına çalıştırılabilir)
    [MenuItem("SHUTTER/2 - Yalnızca Sahneleri Kur")]
    public static void BuildScenes()
    {
        SetupRendering();
        SceneBuilder.BuildLevel("Level01", "Level01_Layout");
        SceneBuilder.BuildLevel("Level02", "Level02_Layout");
        SceneBuilder.BuildLevel("Level03", "Level03_Layout");
        SceneBuilder.BuildLevel("Endless", null);
        SceneBuilder.BuildMenu();
        SceneBuilder.RegisterScenes("MainMenu", "Level01", "Level02", "Level03", "Endless");
        AssetDatabase.SaveAssets();
    }

    // ---------------------------------------------------------------- Proje ayarları
    private static void SetupLayers()
    {
        var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tags.FindProperty("layers");
        string[] names = { "Player", "Enemy", "Wall", "Interactable", "Projectile", "LowProp" };
        for (int i = 0; i < names.Length; i++) layers.GetArrayElementAtIndex(Kit.LayerPlayer + i).stringValue = names[i];
        tags.ApplyModifiedPropertiesWithoutUndo();
    }

    // Çarpışma matrisi: gereksiz çiftler kapalı -> hem doğru davranış hem daha az fizik işi
    private static void SetupPhysics()
    {
        Physics2D.gravity = Vector2.zero; // üstten bakış
        for (int i = 0; i < 32; i++)
        {
            Physics2D.IgnoreLayerCollision(Kit.LayerProjectile, i, !(i == Kit.LayerPlayer || i == Kit.LayerWall));
            Physics2D.IgnoreLayerCollision(Kit.LayerInteractable, i, i != Kit.LayerPlayer);
        }
        Physics2D.IgnoreLayerCollision(Kit.LayerEnemy, Kit.LayerEnemy, true); // düşmanlar birbirini "separation" ile iter
        EditorUtility.SetDirty(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/Physics2DSettings.asset")[0]);
    }

    private static void SetupRendering()
    {
        const string path = Kit.Root + "/Settings/Shutter2DRenderer.asset";
        const string urp = "Packages/com.unity.render-pipelines.universal";
        var data = AssetDatabase.LoadAssetAtPath<Renderer2DData>(path);
        if (data == null)
        {
            Kit.EnsureFolder(Kit.Root + "/Settings");
            data = ScriptableObject.CreateInstance<Renderer2DData>();
            AssetDatabase.CreateAsset(data, path);
            ResourceReloader.ReloadAllNullIn(data, urp);
        }
        var so = new SerializedObject(data);
        SerializedProperty post = so.FindProperty("m_PostProcessData");
        if (post != null && post.objectReferenceValue == null) post.objectReferenceValue = AssetDatabase.LoadAssetAtPath<Object>(urp + "/Runtime/Data/PostProcessData.asset");
        so.FindProperty("m_TransparencySortMode").intValue = (int)TransparencySortMode.CustomAxis; // aşağıda duran öndedir
        so.FindProperty("m_TransparencySortAxis").vector3Value = Vector3.up;
        so.FindProperty("m_LightRenderTextureScale").floatValue = 0.5f;
        so.FindProperty("m_MaxShadowRenderTextureCount").intValue = 4;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(data);

        var pipeline = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
        if (pipeline == null) { Debug.LogError("SHUTTER: URP asset'i atanmamış."); return; }
        pipeline.supportsHDR = true;  // bloom ve parlak flaş için
        pipeline.msaaSampleCount = 1; // sprite kenarları zaten yumuşak; MSAA karolar arasında çizgi yapıyor
        var pso = new SerializedObject(pipeline);
        SerializedProperty list = pso.FindProperty("m_RendererDataList");
        SceneBuilder.RendererIndex = -1;
        for (int i = 0; i < list.arraySize; i++)
            if (list.GetArrayElementAtIndex(i).objectReferenceValue == data) SceneBuilder.RendererIndex = i;
        if (SceneBuilder.RendererIndex < 0)
        {
            SceneBuilder.RendererIndex = list.arraySize++;
            list.GetArrayElementAtIndex(SceneBuilder.RendererIndex).objectReferenceValue = data;
            pso.ApplyModifiedPropertiesWithoutUndo();
        }
        EditorUtility.SetDirty(pipeline);
    }
}

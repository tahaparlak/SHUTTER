using System.IO;
using UnityEditor;
using UnityEngine;

// Kurucuların ortak yardımcıları: obje/prefab oluşturma ve [SerializeField] alanlarını isimle doldurma.
public static class Kit
{
    public const string Root = "Assets/_Project";
    public const int LayerPlayer = 6, LayerEnemy = 7, LayerWall = 8, LayerInteractable = 9, LayerProjectile = 10, LayerLowProp = 11;
    public static int Mask(params int[] layers)
    {
        int m = 0;
        foreach (int l in layers) m |= 1 << l;
        return m;
    }

    // ---- Objeler ----
    public static GameObject New(string name, Transform parent = null, Vector3 localPosition = default, int layer = 0)
    {
        var go = new GameObject(name) { layer = layer };
        if (parent != null) go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;
        return go;
    }

    public static SpriteRenderer Sprite(string name, Transform parent, Sprite sprite, Material material, int order,
        Vector3 localPosition = default, float scale = 1f, Color? color = null)
    {
        var r = New(name, parent, localPosition, parent != null ? parent.gameObject.layer : 0).AddComponent<SpriteRenderer>();
        r.sprite = sprite;
        r.sharedMaterial = material;
        r.sortingOrder = order;
        r.color = color ?? Color.white;
        r.spriteSortPoint = SpriteSortPoint.Pivot; // derinlik sırası ayak hizasına göre
        r.transform.localScale = Vector3.one * scale;
        return r;
    }

    public static GameObject SavePrefab(GameObject go, string folder)
    {
        string dir = $"{Root}/Prefabs/{folder}";
        EnsureFolder(dir);
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{dir}/{go.name}.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    public static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    // Asset varsa günceller, yoksa oluşturur -> GUID değişmez, sahnelerdeki referanslar kopmaz.
    public static T Asset<T>(string path) where T : ScriptableObject
    {
        path = $"{Root}/{path}.asset";
        var existing = AssetDatabase.LoadAssetAtPath<T>(path);
        if (existing != null) return existing;
        EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
        var created = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(created, path);
        return created;
    }

    // ---- [SerializeField] alanları ----
    public static T Set<T>(this T target, string field, object value) where T : Object
    {
        var so = new SerializedObject(target);
        SerializedProperty p = so.FindProperty(field);
        if (p == null) { Debug.LogError($"SHUTTER kurulum: {target.GetType().Name} içinde '{field}' alanı yok."); return target; }
        Assign(p, value);
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(target);
        return target;
    }

    public static void Assign(SerializedProperty p, object value)
    {
        if (p.isArray && p.propertyType != SerializedPropertyType.String)
        {
            var items = (System.Array)value;
            p.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) Assign(p.GetArrayElementAtIndex(i), items.GetValue(i));
            return;
        }
        switch (p.propertyType)
        {
            case SerializedPropertyType.ObjectReference: p.objectReferenceValue = (Object)value; break;
            case SerializedPropertyType.Integer:
            case SerializedPropertyType.LayerMask: p.intValue = System.Convert.ToInt32(value); break;
            case SerializedPropertyType.Enum: p.intValue = System.Convert.ToInt32(value); break;
            case SerializedPropertyType.Float: p.floatValue = System.Convert.ToSingle(value); break;
            case SerializedPropertyType.Boolean: p.boolValue = (bool)value; break;
            case SerializedPropertyType.String: p.stringValue = (string)value; break;
            case SerializedPropertyType.Color: p.colorValue = (Color)value; break;
            case SerializedPropertyType.Vector2: p.vector2Value = (Vector2)value; break;
            case SerializedPropertyType.Vector3: p.vector3Value = (Vector3)value; break;
            default: Debug.LogError($"SHUTTER kurulum: {p.propertyPath} türü desteklenmiyor ({p.propertyType})."); break;
        }
    }

    public static Color Hex(string hex, float alpha = 1f)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        c.a = alpha;
        return c;
    }
}

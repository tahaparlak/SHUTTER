using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

// Fontlardan TextMeshPro SDF atlasları üretir (Türkçe harfler dahil). SDF: yazı her boyutta keskin kalır.
public static class FontBuilder
{
    public static TMP_FontAsset Title, Body, BodyBold;

    public static void CreateAll()
    {
        Title = Create("Oswald-Bold", 84);
        Body = Create("Inter-Regular", 72);
        BodyBold = Create("Inter-SemiBold", 72);
        Title.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset> { BodyBold }; // Oswald'da olmayan simgeler Inter'den gelir
        EditorUtility.SetDirty(Title);
    }

    public static void LoadAll()
    {
        Title = Load("Oswald-Bold");
        Body = Load("Inter-Regular");
        BodyBold = Load("Inter-SemiBold");
    }

    private static string PathOf(string name) => $"{Kit.Root}/Fonts/{name} SDF.asset";
    private static TMP_FontAsset Load(string name) => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(PathOf(name));

    private static TMP_FontAsset Create(string name, int size)
    {
        TMP_FontAsset existing = Load(name);
        if (existing != null) return existing;

        var source = AssetDatabase.LoadAssetAtPath<Font>($"{Kit.Root}/Fonts/{name}.ttf");
        TMP_FontAsset font = TMP_FontAsset.CreateFontAsset(source, size, 9, GlyphRenderMode.SDFAA, 2048, 2048, AtlasPopulationMode.Dynamic, false);
        font.name = name + " SDF";
        var characters = new StringBuilder();
        for (char c = ' '; c <= '~'; c++) characters.Append(c);
        for (char c = '\u00A1'; c <= '\u017F'; c++) characters.Append(c); // Latin-1 ve Latin Ek-A: Türkçe harfler burada
        characters.Append("–—‘’“”•…×→←↑↓✓★");
        font.TryAddCharacters(characters.ToString(), out string missing);
        if (missing != null && (missing.Contains("ğ") || missing.Contains("İ") || missing.Contains("ş"))) Debug.LogError($"SHUTTER: {name} Türkçe harf içermiyor: {missing}");

        AssetDatabase.CreateAsset(font, PathOf(name));
        font.atlasTexture.name = name + " Atlas";
        AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
        font.material.name = name + " Material";
        AssetDatabase.AddObjectToAsset(font.material, font);
        font.atlasPopulationMode = AtlasPopulationMode.Static; // oyun sırasında atlas değişmesin
        EditorUtility.SetDirty(font);
        AssetDatabase.SaveAssets();
        return font;
    }
}

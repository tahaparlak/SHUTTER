using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

// Art klasöründeki PNG'lerin içe aktarma ayarlarını yapar: dilimleme, pivot, 9 dilim kenarı, normal map eşleme.
// Ayarı değişmeyen dosya yeniden işlenmez (userData'da ayar özeti saklanır).
public static class ArtImporter
{
    private const string Art = Kit.Root + "/Art/";
    public const float PropPpu = 160f, TilePpu = 128f;

    private static readonly Dictionary<string, Sprite[]> Cache = new Dictionary<string, Sprite[]>();

    private class Spec
    {
        public string Path;
        public float Ppu = 100f;
        public Vector2 Pivot = new Vector2(0.5f, 0.5f);
        public int CellW, CellH;             // 0: tek sprite
        public string[] Names;               // dilim adları (boşsa sıra numarası)
        public Vector4 Border;
        public bool Mipmaps;
        public bool Repeat;
    }

    public static void ImportAll()
    {
        Cache.Clear();
        var specs = new List<Spec>();
        specs.AddRange(Environment());
        specs.AddRange(Characters());
        specs.AddRange(Props());
        specs.AddRange(Effects());
        specs.AddRange(Interface());

        // Normal map'ler önce: sprite'lar onlara ikincil doku olarak bağlanır.
        foreach (Spec s in specs) if (File.Exists(Art + s.Path + "_N.png")) ImportNormal(s.Path + "_N", s.Mipmaps);
        foreach (Spec s in specs) ImportSprite(s);
    }

    // ---- Dosya listesi ----
    private static IEnumerable<Spec> Environment()
    {
        yield return new Spec { Path = "Env/Floor", Ppu = TilePpu, CellW = 128, CellH = 128 };
        yield return new Spec { Path = "Env/FloorShade", Ppu = TilePpu, CellW = 128, CellH = 128 };
        yield return new Spec { Path = "Env/WallTop", Ppu = TilePpu, CellW = 128, CellH = 128 };
        yield return new Spec { Path = "Env/WallTrim", Ppu = TilePpu, CellW = 128, CellH = 128 };
        yield return new Spec { Path = "Env/WallFaceA", Ppu = TilePpu, CellW = 128, CellH = 176, Pivot = new Vector2(0.5f, 0f) };
        yield return new Spec { Path = "Env/WallFaceB", Ppu = TilePpu, CellW = 128, CellH = 176, Pivot = new Vector2(0.5f, 0f) };
    }

    private static IEnumerable<Spec> Characters()
    {
        foreach (string name in new[] { "Player", "Guard", "GuardElite", "Sentinel", "Wisp", "WispElite" })
            yield return new Spec
            {
                // Mipmap kapalı: boyutu 2'nin kuvveti olmayan atlas mipmap ile sıkıştırılamaz (35 MB yerine 9 MB)
                Path = "Characters/" + name, Ppu = PropPpu, CellW = 320, CellH = 320,
                Pivot = new Vector2(0.5f, 0.1625f), // ayakların bastığı nokta
                Names = File.ReadAllText($"{Art}Characters/{name}_names.txt").Split(new[] { '\n', '\r', ' ' }, StringSplitOptions.RemoveEmptyEntries)
            };
    }

    private static IEnumerable<Spec> Props()
    {
        // pivot y: görselin yere değdiği çizgi (yüksekliğe oranı)
        var grounded = new Dictionary<string, float>
        {
            ["Column"] = 0.05f, ["AnubisShrine"] = 0.06f, ["Sarcophagus"] = 0.08f, ["DisplayCase0"] = 0.05f, ["DisplayCase1"] = 0.05f,
            ["DisplayCase2"] = 0.05f, ["Brazier"] = 0.07f, ["CanopicJars"] = 0.07f, ["Vase"] = 0.09f, ["RopeStand"] = 0.08f, ["Rubble"] = 0.09f,
            ["Gate"] = 0.045f, ["DoorFront"] = 0f, ["DoorSide"] = 0f, ["Banner"] = 1f
        };
        foreach (KeyValuePair<string, float> p in grounded)
            yield return new Spec { Path = "Props/" + p.Key, Ppu = PropPpu, Pivot = new Vector2(0.5f, p.Value), Mipmaps = true };
        foreach (string name in new[] { "MedallionSun", "MedallionScarab", "RelicMask", "RelicAnkh", "RelicScarab", "RelicEye",
                     "OilLamp", "Elixir", "Coin", "CoinPouch", "DoorEye", "TrapPlate" })
            yield return new Spec { Path = "Props/" + name, Ppu = PropPpu, Mipmaps = true };
        yield return new Spec { Path = "Props/Camera", Ppu = PropPpu, Pivot = new Vector2(0.2f, 0.4f), Mipmaps = true };
        yield return new Spec { Path = "Props/Spikes", Ppu = PropPpu, CellW = 160, CellH = 220, Pivot = new Vector2(0.5f, 80f / 220f), Mipmaps = true };
    }

    private static IEnumerable<Spec> Effects()
    {
        foreach (string name in new[] { "Glow", "Dot", "Ring", "Smoke", "Spark", "Star", "Shadow", "Dust", "MoonPatch" })
            yield return new Spec { Path = "FX/" + name, Ppu = 128f, Mipmaps = true };
        yield return new Spec { Path = "FX/Portal", Ppu = PropPpu, Pivot = new Vector2(0.5f, 0f), Mipmaps = true };
        yield return new Spec { Path = "FX/Beam", Ppu = 128f, Pivot = new Vector2(0.5f, 0f), Mipmaps = true };
        yield return new Spec { Path = "FX/Fog", Ppu = 64f, Repeat = true };
        yield return new Spec { Path = "FX/Flame", Ppu = PropPpu, CellW = 128, CellH = 192, Pivot = new Vector2(0.5f, 0.06f) };
        yield return new Spec { Path = "FX/Bolt", Ppu = PropPpu, CellW = 192, CellH = 96, Pivot = new Vector2(142f / 192f, 0.5f) };
        yield return new Spec { Path = "KeyArt/HallDark", Ppu = 128f };
        yield return new Spec { Path = "KeyArt/HallLit", Ppu = 128f };
        yield return new Spec { Path = "KeyArt/Hero", Ppu = 128f };
        yield return new Spec { Path = "KeyArt/Pillar", Ppu = 128f };
    }

    private static IEnumerable<Spec> Interface()
    {
        var borders = new Dictionary<string, Vector4>
        {
            ["Panel"] = Vector4.one * 56f, ["Plate"] = Vector4.one * 32f, ["Fill"] = Vector4.one * 9f, ["Button"] = new Vector4(40f, 40f, 40f, 40f),
            ["ButtonHover"] = new Vector4(40f, 40f, 40f, 40f), ["Track"] = new Vector4(14f, 0f, 14f, 0f), ["Key"] = Vector4.one * 26f
        };
        foreach (string file in Directory.GetFiles(Art + "UI", "*.png"))
        {
            string name = Path.GetFileNameWithoutExtension(file);
            yield return new Spec { Path = "UI/" + name, Mipmaps = true, Border = borders.TryGetValue(name, out Vector4 b) ? b : Vector4.zero };
        }
    }

    // ---- İçe aktarma ----
    private static void ImportNormal(string name, bool mipmaps)
    {
        string path = Art + name + ".png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        string key = "normal3|" + mipmaps;
        if (importer.userData == key) return;
        importer.textureType = TextureImporterType.NormalMap;
        importer.mipmapEnabled = mipmaps;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.maxTextureSize = 4096;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.textureCompression = TextureImporterCompression.CompressedHQ;
        importer.userData = key;
        importer.SaveAndReimport();
    }

    private static void ImportSprite(Spec s)
    {
        string path = Art + s.Path + ".png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer == null) { Debug.LogError("SHUTTER: görsel bulunamadı: " + path); return; }
        bool sliced = s.CellW > 0;
        importer.GetSourceTextureWidthAndHeight(out int width, out int height);
        string key = $"sprite4|{s.Ppu}|{s.Pivot.x:0.####},{s.Pivot.y:0.####}|{s.CellW}x{s.CellH}|{width}x{height}|{s.Border}|{s.Mipmaps}|{s.Repeat}|{(s.Names != null ? s.Names.Length : 0)}";
        if (importer.userData == key) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = sliced ? SpriteImportMode.Multiple : SpriteImportMode.Single;
        importer.spritePixelsPerUnit = s.Ppu;
        importer.mipmapEnabled = s.Mipmaps;
        importer.filterMode = s.Mipmaps ? FilterMode.Trilinear : FilterMode.Bilinear;
        importer.wrapMode = s.Repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        importer.alphaIsTransparency = true;
        importer.maxTextureSize = 4096;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.textureCompression = TextureImporterCompression.CompressedHQ;

        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect; // karolar arasında çizgi oluşmasın
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        settings.spritePivot = s.Pivot;
        settings.spriteBorder = s.Border;
        settings.spriteGenerateFallbackPhysicsShape = false;
        importer.SetTextureSettings(settings);

        var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(Art + s.Path + "_N.png");
        importer.secondarySpriteTextures = normal != null
            ? new[] { new SecondarySpriteTexture { name = "_NormalMap", texture = normal } }
            : Array.Empty<SecondarySpriteTexture>();

        if (sliced) Slice(importer, s, width, height);
        importer.userData = key;
        importer.SaveAndReimport();
    }

    private static void Slice(TextureImporter importer, Spec s, int width, int height)
    {
        int columns = width / s.CellW, rows = height / s.CellH;
        int count = s.Names != null ? s.Names.Length : columns * rows;
        string prefix = Path.GetFileName(s.Path);
        var rects = new SpriteRect[count];
        for (int i = 0; i < count; i++)
        {
            string name = prefix + "_" + (s.Names != null ? s.Names[i] : i.ToString("00"));
            rects[i] = new SpriteRect
            {
                name = name, spriteID = StableId(name), alignment = SpriteAlignment.Custom, pivot = s.Pivot,
                rect = new Rect(i % columns * s.CellW, height - (i / columns + 1) * s.CellH, s.CellW, s.CellH)
            };
        }
        var factory = new SpriteDataProviderFactories();
        factory.Init();
        ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(importer);
        provider.InitSpriteEditorDataProvider();
        provider.SetSpriteRects(rects);
        provider.GetDataProvider<ISpriteNameFileIdDataProvider>()?.SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
        provider.Apply();
    }

    // Aynı ad -> aynı kimlik: görsel yeniden aktarılsa da animasyon ve karo referansları kopmaz.
    private static GUID StableId(string name)
    {
        using (MD5 md5 = MD5.Create())
        {
            var hex = new StringBuilder();
            foreach (byte b in md5.ComputeHash(Encoding.UTF8.GetBytes(name))) hex.Append(b.ToString("x2"));
            return new GUID(hex.ToString());
        }
    }

    // ---- Erişim ----
    public static Sprite One(string path) => All(path)[0];

    public static Sprite[] All(string path)
    {
        if (Cache.TryGetValue(path, out Sprite[] cached) && cached.Length > 0 && cached[0] != null) return cached;
        Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(Art + path + ".png").OfType<Sprite>().OrderBy(s => s.name, StringComparer.Ordinal).ToArray();
        if (sprites.Length == 0) throw new FileNotFoundException("Sprite yok: " + path);
        return Cache[path] = sprites;
    }

    // "Player_Walk_down_3" gibi adlarda ön ek ile başlayan kareleri sırayla verir.
    public static Sprite[] Frames(string sheet, string animation)
    {
        string prefix = $"{Path.GetFileName(sheet)}_{animation}_";
        return All(sheet).Where(s => s.name.StartsWith(prefix)).OrderBy(s => int.Parse(s.name.Substring(prefix.Length))).ToArray();
    }

}

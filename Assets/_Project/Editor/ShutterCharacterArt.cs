using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// EDİTÖR OTOMASYONU: Karakterler için zırhlı insan figürü piksel-art sprite'ları üretir (16x16, PPU 16 = 1 birim).
// Her karakterin 2 karesi var: [0] duruş, [1] adım. Hepsi sağa bakar; CharacterVisual sola dönerken flipX yapar.
// Harfler renk kodudur: K kontur, W parlak zırh, S zırh, D gölge zırh, V vizör, L göz parıltısı,
// B tabard (kumaş), b koyu tabard, G süs/metal, N kemer/sap, t yarı saydam hayalet kuyruğu, '.' boş.
public static class ShutterCharacterArt
{
    private const string Folder = "Assets/_Project/Art/Characters";
    private const int Size = 16;

    public static Sprite[] Player { get; private set; }
    public static Sprite[] Guard { get; private set; }
    public static Sprite[] Wisp { get; private set; }

    // ---------------------------------------------------------------- OYUNCU: mavi tabardlı, tüylü miğferli kaşif şövalye
    private static readonly string[] PlayerIdle =
    {
        "......KBBK......",
        ".....KKKKKK.....",
        "....KWSSSSSK....",
        "....KSSSKLVK....",
        "....KSSSKVVK....",
        "....KDSSSSDK....",
        ".....KKDDKK.....",
        "...KKWSBBSWKK...",
        "..KWSKBGGBKSWK..",
        "..KSDKBBBBKDSK..",
        "..KDKKNGNNKKDK..",
        "...KKbBBBBbKK...",
        "....KbBBBBbK....",
        "....KSDKKSDK....",
        "....KSDKKSDK....",
        "....KKKKKKKK....",
    };

    private static readonly string[] PlayerStep = WithLegs(PlayerIdle,
        "....KSDKKSDK....",
        "...KSDK..KSDK...",
        "...KKKK..KKKK...");

    // ---------------------------------------------------------------- SHADOW GUARD: boynuzlu kara zırh, kızıl vizör, mızrak
    private static readonly string[] GuardIdle =
    {
        "...G......G..G..",
        "...GKKKKKKG.KGK.",
        "...KSSSSSSK..N..",
        "...KSSKVVVK..N..",
        "...KSSKLVVK..N..",
        "...KDSSSSDK..N..",
        "....KKDDKK...N..",
        "..KKWSBBSWKK.N..",
        ".KWSKBGGBKSWKS..",
        ".KSDKBBBBKDSKS..",
        ".KDKKNGNNKKDKN..",
        "...KbBBBBbK..N..",
        "...KbBBBBbK..N..",
        "...KSDKKSDK..N..",
        "...KSDKKSDK..N..",
        "...KKKKKKKK..N..",
    };

    private static readonly string[] GuardStep = WithLegs(GuardIdle,
        "...KSDKKSDK..N..",
        "..KSDK..KSDK.N..",
        "..KKKK..KKKK.N..");

    // ---------------------------------------------------------------- PHANTOM WISP: bacaksız, süzülen hayalet zırh
    private static readonly string[] WispIdle =
    {
        "......KKKK......",
        ".....KWWSSK.....",
        "....KWSSSSSK....",
        "....KSSKVLVK....",
        "....KSSKVVVK....",
        "....KDSSSSDK....",
        ".....KKDDKK.....",
        "...KKWSBBSWKK...",
        "..KWSKBBBBKSWK..",
        "..KSDKBGGBKDSK..",
        "..KK.KBBBBK.KK..",
        ".....tBBBBt.....",
        ".....ttBBtt.....",
        "......tBBt......",
        "......t..t......",
        "................",
    };

    private static readonly string[] WispStep = WithRows(WispIdle, 11,
        "......tBBBBt....",
        "......ttBBtt....",
        ".......tBBt.....",
        ".......t..t.....");

    // ---------------------------------------------------------------- PALETLER
    private static Dictionary<char, Color32> PlayerPalette() => new Dictionary<char, Color32>
    {
        ['K'] = Hex("101418"), ['W'] = Hex("EEF3F7"), ['S'] = Hex("AEB8C2"), ['D'] = Hex("66717D"),
        ['V'] = Hex("1B2633"), ['L'] = Hex("7FE8FF"), ['B'] = Hex("2F6FD0"), ['b'] = Hex("1D4686"),
        ['G'] = Hex("E8C547"), ['N'] = Hex("6B4423"),
    };

    private static Dictionary<char, Color32> GuardPalette() => new Dictionary<char, Color32>
    {
        ['K'] = Hex("000000"), ['W'] = Hex("7A7A8C"), ['S'] = Hex("4A4A58"), ['D'] = Hex("2A2A33"),
        ['V'] = Hex("FF3B30"), ['L'] = Hex("FFC2B0"), ['B'] = Hex("A51E1E"), ['b'] = Hex("5E0F0F"),
        ['G'] = Hex("9A9AA8"), ['N'] = Hex("5A3A1E"),
    };

    private static Dictionary<char, Color32> WispPalette() => new Dictionary<char, Color32>
    {
        ['K'] = Hex("2A1F4D"), ['W'] = Hex("F3EEFF"), ['S'] = Hex("C9B6FF"), ['D'] = Hex("7E6BC4"),
        ['V'] = Hex("10102A"), ['L'] = Hex("7FFFF4"), ['B'] = Hex("8F78E0"), ['b'] = Hex("5B48A8"),
        ['G'] = Hex("EDE6FF"), ['N'] = Hex("5B48A8"), ['t'] = Hex("8F78E0", 110),
    };

    // ---------------------------------------------------------------- ÜRETİM

    public static void CreateAll()
    {
        Directory.CreateDirectory(Path.GetFullPath(Folder));
        AssetDatabase.Refresh();

        Player = new[] { Make("Player_Idle", PlayerIdle, PlayerPalette()), Make("Player_Step", PlayerStep, PlayerPalette()) };
        Guard = new[] { Make("Guard_Idle", GuardIdle, GuardPalette()), Make("Guard_Step", GuardStep, GuardPalette()) };
        Wisp = new[] { Make("Wisp_Idle", WispIdle, WispPalette()), Make("Wisp_Step", WispStep, WispPalette()) };
    }

    private static Sprite Make(string name, string[] rows, Dictionary<char, Color32> palette)
    {
        string path = $"{Folder}/{name}.png";
        var pixels = new Color32[Size * Size];
        for (int row = 0; row < Size; row++)
        {
            string line = row < rows.Length ? rows[row] : "";
            if (line.Length != Size) Debug.LogWarning($"SHUTTER: {name} satır {row} uzunluğu {line.Length} (16 olmalı)");
            for (int x = 0; x < Size; x++)
            {
                char c = x < line.Length ? line[x] : '.';
                int y = Size - 1 - row; // dokuda y=0 alttadır
                pixels[y * Size + x] = palette.TryGetValue(c, out Color32 col) ? col : new Color32(0, 0, 0, 0);
            }
        }

        return WriteSprite(path, pixels);
    }

    // 16x16 piksel dizisini (y=0 altta) PNG olarak yazar, keskin piksel sprite olarak içe aktarır.
    public static Sprite WriteSprite(string path, Color32[] pixels)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
        var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
        tex.SetPixels32(pixels);
        File.WriteAllBytes(Path.GetFullPath(path), tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = Size;
        importer.filterMode = FilterMode.Point;          // keskin piksel
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    // Son 3 satırı (bacaklar) değiştirerek adım karesi üretir.
    private static string[] WithLegs(string[] source, params string[] lastRows) =>
        WithRows(source, source.Length - lastRows.Length, lastRows);

    private static string[] WithRows(string[] source, int startRow, params string[] rows)
    {
        var copy = (string[])source.Clone();
        for (int i = 0; i < rows.Length; i++) copy[startRow + i] = rows[i];
        return copy;
    }

    public static Color32 Hex(string hex, byte alpha = 255)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        Color32 c32 = c;
        c32.a = alpha;
        return c32;
    }
}

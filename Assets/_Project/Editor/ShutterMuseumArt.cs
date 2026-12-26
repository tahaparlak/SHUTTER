using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

// EDİTÖR OTOMASYONU: Mısır müzesi teması için tile'lar üretir (16x16 piksel, 1 hücre = 1 birim).
//   Zemin: koyu kumtaşı levhalar (+ çatlak, altın ankh ve turkuaz scarab kakmalı varyasyonlar)
//   Duvar: kumtaşı bloklar; altı zemine bakan duvarlarda turkuaz-altın friz + hiyeroglif paneli
//   Dekor: Anubis heykeli, lahit, mangal, kanopik kavanoz (çarpışmasız, sadece görsel)
public static class ShutterMuseumArt
{
    private const string ArtFolder = "Assets/_Project/Art/Museum";
    private const string TileFolder = "Assets/_Project/Tiles/Museum";
    private const int Size = 16;

    public static Tile Floor { get; private set; }
    public static Tile[] FloorVariants { get; private set; }
    public static Tile Wall { get; private set; }
    public static Tile[] WallFaces { get; private set; }
    public static Tile[] CornerDecor { get; private set; }
    public static Tile[] WallDecor { get; private set; }

    // ---------------------------------------------------------------- RENKLER
    private static readonly Color32 FloorBase = ShutterCharacterArt.Hex("4A3622");
    private static readonly Color32 FloorGrout = ShutterCharacterArt.Hex("2A1D12");
    private static readonly Color32 FloorEdge = ShutterCharacterArt.Hex("5C4630");
    private static readonly Color32 StoneBase = ShutterCharacterArt.Hex("C8A165");
    private static readonly Color32 StoneLight = ShutterCharacterArt.Hex("DDBA80");
    private static readonly Color32 StoneMortar = ShutterCharacterArt.Hex("8A6A3C");
    private static readonly Color32 StoneShadow = ShutterCharacterArt.Hex("6E5230");

    private static readonly Dictionary<char, Color32> GlyphPalette = new Dictionary<char, Color32>
    {
        ['g'] = ShutterCharacterArt.Hex("5A3F1F"), // oyma
        ['q'] = ShutterCharacterArt.Hex("2FA5A0"), // turkuaz
        ['y'] = ShutterCharacterArt.Hex("E2B743"), // altın
        ['r'] = ShutterCharacterArt.Hex("B5442A"), // kırmızı okra
    };

    private static readonly Dictionary<char, Color32> InlayPalette = new Dictionary<char, Color32>
    {
        ['g'] = ShutterCharacterArt.Hex("9C7A32"), // sönük altın kakma
        ['q'] = ShutterCharacterArt.Hex("2A7F7A"), // sönük turkuaz
        ['y'] = ShutterCharacterArt.Hex("B8923A"),
        ['c'] = ShutterCharacterArt.Hex("23180F"), // çatlak
    };

    private static readonly Dictionary<char, Color32> DecorPalette = new Dictionary<char, Color32>
    {
        ['K'] = ShutterCharacterArt.Hex("141210"),
        ['y'] = ShutterCharacterArt.Hex("E2B743"),
        ['q'] = ShutterCharacterArt.Hex("2FA5A0"),
        ['r'] = ShutterCharacterArt.Hex("B5442A"),
        ['O'] = ShutterCharacterArt.Hex("C98A4B"), // ten / yüz
        ['S'] = ShutterCharacterArt.Hex("D8BC86"), // kaide taşı
        ['D'] = ShutterCharacterArt.Hex("8A6A3C"),
        ['f'] = ShutterCharacterArt.Hex("E8501E"), // alev
        ['o'] = ShutterCharacterArt.Hex("FFA620"),
        ['F'] = ShutterCharacterArt.Hex("FFE08A"),
    };

    // ---------------------------------------------------------------- HİYEROGLİFLER (satır 0 = üst; ilk 3 satır frizdir)
    private static readonly string[] GlyphAnkh =
    {
        "", "", "", "",
        "......gggg......",
        ".....g....g.....",
        ".....g....g.....",
        "......g..g......",
        "...gggggggggg...",
        ".......gg.......",
        ".......gg.......",
        ".......gg.......",
        ".......gg.......",
        ".......gg.......",
    };

    private static readonly string[] GlyphEye =
    {
        "", "", "", "",
        "....gggggggg....",
        "................",
        "...gggggggggg...",
        "..g...qqq....g..",
        "..g..qqgqq...g..",
        "...gggggggggg...",
        ".......g...g....",
        "......g.....g...",
        ".....g.......gg.",
    };

    private static readonly string[] GlyphFalcon =
    {
        "", "", "", "",
        "........gg......",
        ".......gggy.....",
        ".......gg.......",
        "......gggg......",
        ".....gqqqqg.....",
        "....gqqqqqgg....",
        "....gggggggg....",
        ".....g...ggg....",
        ".....g....gg....",
        "....gg....g.....",
    };

    private static readonly string[] GlyphScarab =
    {
        "", "", "", "",
        "................",
        "......g..g......",
        ".......gg.......",
        "...g.gqqqqg.g...",
        "....gqqqqqqg....",
        "...ggqqyyqqgg...",
        "....gqqqqqqg....",
        "...g.gqqqqg.g...",
        ".......gg.......",
    };

    private static readonly string[] GlyphWater =
    {
        "", "", "", "",
        "................",
        "..r..........r..",
        ".rgr........rgr.",
        "..r..........r..",
        "................",
        "..g.g.g.g.g.g.g.",
        ".g.g.g.g.g.g.g..",
        "................",
        "..g.g.g.g.g.g.g.",
        ".g.g.g.g.g.g.g..",
    };

    // ---------------------------------------------------------------- ZEMİN KAKMALARI
    private static readonly string[] FloorCrack =
    {
        "................",
        "................",
        "...c............",
        "....c...........",
        "....cc..........",
        "......c.........",
        "......c.........",
        ".......cc.......",
        ".........c......",
        ".........c..c...",
        "..........cc....",
        "................",
    };

    private static readonly string[] FloorAnkh =
    {
        "................",
        "................",
        "................",
        "......gggg......",
        ".....g....g.....",
        "......g..g......",
        "....gggggggg....",
        ".......gg.......",
        ".......gg.......",
        ".......gg.......",
        ".......gg.......",
    };

    private static readonly string[] FloorLotus =
    {
        "................",
        "................",
        "................",
        ".......qq.......",
        "......qyyq......",
        ".....qyqqyq.....",
        "....qyq..qyq....",
        ".....qyqqyq.....",
        "......qyyq......",
        ".......qq.......",
    };

    // ---------------------------------------------------------------- DEKORLAR
    private static readonly string[] DecorAnubis =
    {
        "................",
        ".....K....K.....",
        ".....KK..KK.....",
        ".....KKKKKK.....",
        ".....KyKKyK.....",
        "......KKKK......",
        "......KKKK......",
        "....yyyyyyyy....",
        "....yqyqyqyq....",
        ".....KKKKKK.....",
        ".....KKKKKK.....",
        ".....KyyyyK.....",
        "....SSSSSSSS....",
        "....SDDDDDDS....",
        "....SSSSSSSS....",
        "................",
    };

    private static readonly string[] DecorSarcophagus =
    {
        "................",
        ".....KKKKKK.....",
        "....KyyyyyyK....",
        "....KyqyyqyK....",
        "....KqyOOyqK....",
        "....KyqOOqyK....",
        "....KqyyyyqK....",
        "....KyqqqqyK....",
        "....KqyyyyqK....",
        "....KyrrrryK....",
        "....KyyyyyyK....",
        "....KyqyyqyK....",
        "....KyyyyyyK....",
        ".....KyyyyK.....",
        "......KKKK......",
        "................",
    };

    private static readonly string[] DecorBrazier =
    {
        "................",
        ".......f........",
        "......fof.......",
        ".....foFof......",
        ".....fFFFf......",
        "....KyyyyyyK....",
        "....KyDDDDyK....",
        ".....KyyyyK.....",
        "......KyyK......",
        ".......KK.......",
        ".......yy.......",
        ".......yy.......",
        "......yyyy......",
        ".....KyyyyK.....",
        "................",
        "................",
    };

    private static readonly string[] DecorJar =
    {
        "................",
        "......KKKK......",
        ".....KyyyyK.....",
        "......KKKK......",
        ".....KqqqqK.....",
        "....KqyyyyqK....",
        "...KqqqqqqqqK...",
        "...KqrrqqrrqK...",
        "...KqqqqqqqqK...",
        "...KqyyyyyyqK...",
        "....KqqqqqqK....",
        ".....KqqqqK.....",
        "......KyyK......",
        ".....KyyyyK.....",
        "................",
        "................",
    };

    // ---------------------------------------------------------------- ÜRETİM

    public static void CreateAll()
    {
        if (!AssetDatabase.IsValidFolder(ArtFolder)) AssetDatabase.CreateFolder("Assets/_Project/Art", "Museum");
        if (!AssetDatabase.IsValidFolder(TileFolder)) AssetDatabase.CreateFolder("Assets/_Project/Tiles", "Museum");

        Floor = MakeTile("Floor_Slab", FloorPixels(null, null), Tile.ColliderType.None);
        FloorVariants = new[]
        {
            MakeTile("Floor_Cracked", FloorPixels(FloorCrack, InlayPalette), Tile.ColliderType.None),
            MakeTile("Floor_AnkhInlay", FloorPixels(FloorAnkh, InlayPalette), Tile.ColliderType.None),
            MakeTile("Floor_LotusInlay", FloorPixels(FloorLotus, InlayPalette), Tile.ColliderType.None),
        };

        Wall = MakeTile("Wall_Sandstone", WallPixels(), Tile.ColliderType.Grid);
        WallFaces = new[]
        {
            MakeTile("Wall_Ankh", WallFacePixels(GlyphAnkh), Tile.ColliderType.Grid),
            MakeTile("Wall_Eye", WallFacePixels(GlyphEye), Tile.ColliderType.Grid),
            MakeTile("Wall_Falcon", WallFacePixels(GlyphFalcon), Tile.ColliderType.Grid),
            MakeTile("Wall_Scarab", WallFacePixels(GlyphScarab), Tile.ColliderType.Grid),
            MakeTile("Wall_Water", WallFacePixels(GlyphWater), Tile.ColliderType.Grid),
        };

        CornerDecor = new[]
        {
            MakeTile("Decor_Anubis", Overlay(Empty(), DecorAnubis, DecorPalette), Tile.ColliderType.None),
            MakeTile("Decor_Sarcophagus", Overlay(Empty(), DecorSarcophagus, DecorPalette), Tile.ColliderType.None),
            MakeTile("Decor_Brazier", Overlay(Empty(), DecorBrazier, DecorPalette), Tile.ColliderType.None),
        };
        WallDecor = new[]
        {
            MakeTile("Decor_CanopicJar", Overlay(Empty(), DecorJar, DecorPalette), Tile.ColliderType.None),
            CornerDecor[2], // mangal
        };
    }

    // ---- Piksel üreticileri (dizi satır 0 = üst)

    private static Color32[,] FloorPixels(string[] inlay, Dictionary<char, Color32> palette)
    {
        var px = new Color32[Size, Size];
        for (int r = 0; r < Size; r++)
            for (int x = 0; x < Size; x++)
            {
                Color32 c = Vary(FloorBase, x, r, 6);
                if (r == 0 || x == 0) c = FloorGrout;               // derz
                else if (r == 1 || x == 1) c = FloorEdge;          // levha kenarı parlaklığı
                px[r, x] = c;
            }
        return inlay != null ? Overlay(px, inlay, palette) : px;
    }

    private static Color32[,] WallPixels()
    {
        var px = new Color32[Size, Size];
        for (int r = 0; r < Size; r++)
            for (int x = 0; x < Size; x++)
            {
                Color32 c = Vary(StoneBase, x, r, 8);
                bool mortarRow = r == 7 || r == 15;
                bool mortarCol = r < 7 ? x == 0 : x == 8;          // şaşırtmalı tuğla dizilimi
                if (mortarRow || mortarCol) c = StoneMortar;
                else if (r == 0 || r == 8) c = StoneLight;
                px[r, x] = c;
            }
        return px;
    }

    private static Color32[,] WallFacePixels(string[] glyph)
    {
        var px = new Color32[Size, Size];
        Color32 gold = GlyphPalette['y'], teal = GlyphPalette['q'];
        for (int r = 0; r < Size; r++)
            for (int x = 0; x < Size; x++)
            {
                Color32 c = Vary(StoneBase, x, r, 6);
                if (r == 0 || r == 2) c = gold;                                  // friz
                else if (r == 1) c = x % 4 == 1 ? gold : teal;
                else if (r == 3) c = StoneLight;
                else if (r == Size - 1) c = StoneShadow;                         // zemine değen gölge
                px[r, x] = c;
            }
        return Overlay(px, glyph, GlyphPalette);
    }

    private static Color32[,] Empty() => new Color32[Size, Size];

    private static Color32[,] Overlay(Color32[,] px, string[] rows, Dictionary<char, Color32> palette)
    {
        for (int r = 0; r < rows.Length && r < Size; r++)
            for (int x = 0; x < rows[r].Length && x < Size; x++)
                if (palette.TryGetValue(rows[r][x], out Color32 c)) px[r, x] = c;
        return px;
    }

    // Deterministik küçük renk oynaması: taş dokusu hissi
    private static Color32 Vary(Color32 c, int x, int y, int amount)
    {
        int h = (x * 73856093) ^ (y * 19349663);
        int d = (h & 0xFF) % (amount * 2 + 1) - amount;
        return new Color32((byte)Mathf.Clamp(c.r + d, 0, 255), (byte)Mathf.Clamp(c.g + d, 0, 255),
                           (byte)Mathf.Clamp(c.b + d, 0, 255), c.a);
    }

    private static Tile MakeTile(string name, Color32[,] topDown, Tile.ColliderType collider)
    {
        var pixels = new Color32[Size * Size];
        for (int r = 0; r < Size; r++)
            for (int x = 0; x < Size; x++)
                pixels[(Size - 1 - r) * Size + x] = topDown[r, x];   // dokuda y=0 alttadır

        Sprite sprite = ShutterCharacterArt.WriteSprite($"{ArtFolder}/{name}.png", pixels);

        string path = $"{TileFolder}/{name}.asset";
        AssetDatabase.DeleteAsset(path);
        var tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = sprite;
        tile.color = Color.white;
        tile.colliderType = collider;
        AssetDatabase.CreateAsset(tile, path);
        return tile;
    }
}

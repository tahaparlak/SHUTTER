using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// EDİTÖR: Mısır temalı eşya sprite'ları (16x16, PPU16). Emanetler (altın maske / ankh / scarab), yağ kandili (pil),
// mezar kapısı (flaş kapısı), firavun kapısı (çıkış) ve dikenli taş plaka (tuzak).
public static class ShutterItemArt
{
    private const string Folder = "Assets/_Project/Art/Items";
    private const int Size = 16;

    public static Sprite[] Relics { get; private set; }
    public static Sprite OilLamp { get; private set; }
    public static Sprite TombDoor { get; private set; }
    public static Sprite PharaohGate { get; private set; }
    public static Sprite SpikePlate { get; private set; }

    private static readonly Dictionary<char, Color32> Palette = new Dictionary<char, Color32>
    {
        ['K'] = ShutterCharacterArt.Hex("141210"),
        ['y'] = ShutterCharacterArt.Hex("E2B743"), // altın
        ['Y'] = ShutterCharacterArt.Hex("FFE08A"), // parlak altın
        ['d'] = ShutterCharacterArt.Hex("9C7420"), // koyu altın
        ['b'] = ShutterCharacterArt.Hex("2B4C9B"), // lapis
        ['q'] = ShutterCharacterArt.Hex("2FA5A0"), // turkuaz
        ['Q'] = ShutterCharacterArt.Hex("7FE0D6"),
        ['c'] = ShutterCharacterArt.Hex("B0683A"), // pişmiş toprak
        ['C'] = ShutterCharacterArt.Hex("6E3A1E"),
        ['w'] = ShutterCharacterArt.Hex("D99A5E"),
        ['f'] = ShutterCharacterArt.Hex("E8501E"), // alev
        ['o'] = ShutterCharacterArt.Hex("FFA620"),
        ['F'] = ShutterCharacterArt.Hex("FFF1B0"),
        ['S'] = ShutterCharacterArt.Hex("948270"), // kapı taşı
        ['s'] = ShutterCharacterArt.Hex("7A6A58"),
        ['D'] = ShutterCharacterArt.Hex("3A3028"),
        ['G'] = ShutterCharacterArt.Hex("D8BC86"), // kumtaşı sütun
        ['g'] = ShutterCharacterArt.Hex("B08E58"),
    };

    // Tuzak plakası: renk tonu SpikeTrap tarafından verildiği için nötr griler
    private static readonly Dictionary<char, Color32> TrapPalette = new Dictionary<char, Color32>
    {
        ['K'] = ShutterCharacterArt.Hex("2A231C"),
        ['S'] = ShutterCharacterArt.Hex("8C8478"),
        ['s'] = ShutterCharacterArt.Hex("706A60"),
        ['w'] = ShutterCharacterArt.Hex("F0F0F0"),
        ['g'] = ShutterCharacterArt.Hex("A8A8A8"),
        ['d'] = ShutterCharacterArt.Hex("1A1612"),
    };

    private static readonly string[] GoldMask =
    {
        "......KKKK......",
        "....KKyyyyKK....",
        "...KyyyyyyyyK...",
        "..KbybYYYYbybK..",
        "..KbyYYYYYYybK..",
        ".KybyYKKYKKYybyK",
        ".KbybYYYYYYYbybK",
        ".KybyYYYdYYYybyK",
        ".KbybYYYYYYYbybK",
        ".KybyYYdddYYybyK",
        ".KbybKYYYYYKbybK",
        "..KybyKYYYKybyK.",
        "..KqbqbqKyKqbqbK",
        "...KKqbqKyKqbKK.",
        ".......KyK......",
        ".......KKK......",
    };

    private static readonly string[] Ankh =
    {
        "................",
        "......KKKK......",
        ".....KyyyyK.....",
        "....KyKKKKyK....",
        "....KyK..KyK....",
        "....KyK..KyK....",
        ".....KyKKyK.....",
        "..KKKKyyyyKKKK..",
        "..KyyyyqqyyyyK..",
        "..KKKKyyyyKKKK..",
        "......KyyK......",
        "......KyqK......",
        "......KyyK......",
        "......KyqK......",
        "......KyyK......",
        "......KKKK......",
    };

    private static readonly string[] Scarab =
    {
        "................",
        "......K..K......",
        ".......KK.......",
        "....KKKyyKKK....",
        "...KyyyyyyyyK...",
        "..KqqqqKKqqqqK..",
        ".KqQqqqKKqqqQqK.",
        "KKqqqqqKKqqqqqKK",
        ".KqqqqqKKqqqqqK.",
        "KKbqqqqKKqqqqbKK",
        ".KbbqqqKKqqqbbK.",
        "..KbbbqKKqbbbK..",
        "...KbbbKKbbbK...",
        "..K.KKKyyKKK.K..",
        "......K..K......",
        "................",
    };

    private static readonly string[] Lamp =
    {
        "................",
        "...........f....",
        "..........fof...",
        "..........oFo...",
        "..........fFf...",
        "...........K....",
        "....KKKKKKKcK...",
        "..KKcccccccccK..",
        ".KcCccwccccccCK.",
        ".KcccccccccccccK",
        ".KCcccccccccccCK",
        "..KCCcccccccCCK.",
        "...KKCCCCCCCKK..",
        ".....KKKKKKK....",
        "................",
        "................",
    };

    private static readonly string[] Door =
    {
        "KKKKKKKKKKKKKKKK",
        "KyyyyyyyyyyyyyyK",
        "KyssssyyyyssssyK",
        "KysssyKKKKysssyK",
        "KyssyKDDDDKyssyK",
        "KyssyKDDDDKyssyK",
        "KysssyKKKKysssyK",
        "KyssssyyyyssssyK",
        "KysssssKKsssssyK",
        "KysqssKyyKssqsyK",
        "KysssssKKsssssyK",
        "KysbbssKKssbbsyK",
        "KysssssKKsssssyK",
        "KyssssSKKSssssyK",
        "KyyyyyyyyyyyyyyK",
        "KKKKKKKKKKKKKKKK",
    };

    // Ortası boş: arkasındaki "portal" kilitliyken kırmızı, açılınca yeşil parlar.
    private static readonly string[] Gate =
    {
        "...KKKKKKKKKK...",
        "..KyyyyyyyyyyK..",
        ".KyqyqyyyyqyqyK.",
        "KyyyyyyffyyyyyyK",
        "KGGKKKKKKKKKKGGK",
        "KGGK........KGGK",
        "KGgK........KgGK",
        "KGGK........KGGK",
        "KGgK........KgGK",
        "KGGK........KGGK",
        "KGgK........KgGK",
        "KGGK........KGGK",
        "KGgK........KgGK",
        "KGGK........KGGK",
        "KGGK........KGGK",
        "KKKK........KKKK",
    };

    private static readonly string[] Spikes =
    {
        "KKKKKKKKKKKKKKKK",
        "KsSSSSSSSSSSSSsK",
        "KSSwSSSSwSSSSwSK",
        "KSwgwSSwgwSSwgwK",
        "KSdddSSdddSSdddK",
        "KSSSSSSSSSSSSSSK",
        "KsSSSSSSSSSSSSsK",
        "KSSwSSSSwSSSSwSK",
        "KSwgwSSwgwSSwgwK",
        "KSdddSSdddSSdddK",
        "KSSSSSSSSSSSSSSK",
        "KsSSSSSSSSSSSSsK",
        "KSSwSSSSwSSSSwSK",
        "KSwgwSSwgwSSwgwK",
        "KSdddSSdddSSdddK",
        "KKKKKKKKKKKKKKKK",
    };

    public static void CreateAll()
    {
        Relics = new[]
        {
            Make("Relic_GoldMask", GoldMask, Palette),
            Make("Relic_Ankh", Ankh, Palette),
            Make("Relic_Scarab", Scarab, Palette),
        };
        OilLamp = Make("OilLamp", Lamp, Palette);
        TombDoor = Make("TombDoor", Door, Palette);
        PharaohGate = Make("PharaohGate", Gate, Palette);
        SpikePlate = Make("SpikePlate", Spikes, TrapPalette);
    }

    private static Sprite Make(string name, string[] rows, Dictionary<char, Color32> palette)
    {
        var pixels = new Color32[Size * Size];
        for (int r = 0; r < Size; r++)
            for (int x = 0; x < Size; x++)
            {
                char ch = x < rows[r].Length ? rows[r][x] : '.';
                if (rows[r].Length != Size) Debug.LogWarning($"ShutterItemArt: {name} satır {r} uzunluğu {rows[r].Length}");
                pixels[(Size - 1 - r) * Size + x] = palette.TryGetValue(ch, out Color32 c) ? c : new Color32(0, 0, 0, 0);
            }
        return ShutterCharacterArt.WriteSprite($"{Folder}/{name}.png", pixels);
    }
}

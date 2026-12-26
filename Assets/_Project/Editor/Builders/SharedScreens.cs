using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Hem ana menüde hem oyunda kullanılan ekranlar: ayarlar ve "nasıl oynanır".
public static class SharedScreens
{
    private static readonly Color Dim = new Color(0.01f, 0.015f, 0.03f, 0.72f);

    public static UIScreen Settings(Transform canvas, UnityAction back)
    {
        UIScreen screen = UiKit.Screen("Settings", canvas, Dim);
        RectTransform w = UiKit.Panel(screen.transform, new Vector2(900f, 760f));
        UiKit.Heading(w, "AYARLAR", 58f, new Vector2(0f, -40f));

        Slider master = VolumeRow(w, "Ana ses", -170f, out TMP_Text masterValue);
        Slider music = VolumeRow(w, "Müzik ve ortam", -250f, out TMP_Text musicValue);
        Slider sfx = VolumeRow(w, "Efektler", -330f, out TMP_Text sfxValue);

        SettingsPanel panel = screen.gameObject.AddComponent<SettingsPanel>();
        TMP_Text fullscreen = ToggleRow(w, "Tam ekran", null, -420f, panel.ToggleFullscreen);
        TMP_Text dark = ToggleRow(w, "Karanlık müze", "Kapalıyken salonlar aydınlık olur, gölgede saklanılamaz", -500f, panel.ToggleDark);
        TMP_Text shake = ToggleRow(w, "Ekran sarsıntısı", null, -580f, panel.ToggleShake);
        panel.Set("master", master).Set("music", music).Set("sfx", sfx).Set("masterValue", masterValue).Set("musicValue", musicValue)
            .Set("sfxValue", sfxValue).Set("fullscreenLabel", fullscreen).Set("darkLabel", dark).Set("shakeLabel", shake);

        Button b = UiKit.Button("GERİ", w, UiKit.Bottom, new Vector2(0f, 38f), new Vector2(260f, 70f), back);
        screen.SetWindow(w, b);
        return screen;
    }

    private static void RowLabel(Transform w, string label, string note, float y)
    {
        UiKit.Text("Label", w, label, FontBuilder.BodyBold, 28f, UiKit.Cream, UiKit.TopLeft, new Vector2(80f, y + (note != null ? 8f : 0f)), new Vector2(420f, 40f), TextAlignmentOptions.Left);
        if (note != null)
            UiKit.Text("Note", w, note, FontBuilder.Body, 17f, UiKit.Muted, UiKit.TopLeft, new Vector2(80f, y - 30f), new Vector2(520f, 26f), TextAlignmentOptions.Left);
    }

    private static Slider VolumeRow(Transform w, string label, float y, out TMP_Text value)
    {
        RowLabel(w, label, null, y);
        value = UiKit.Text("Value", w, "%100", FontBuilder.BodyBold, 24f, UiKit.Gold, UiKit.TopRight, new Vector2(-70f, y), new Vector2(90f, 40f), TextAlignmentOptions.Right);
        return UiKit.Slider(w, UiKit.TopRight, new Vector2(-180f, y + 4f), new Vector2(330f, 48f));
    }

    private static TMP_Text ToggleRow(Transform w, string label, string note, float y, UnityAction toggle)
    {
        RowLabel(w, label, note, y);
        Button b = UiKit.Button("AÇIK", w, UiKit.TopRight, new Vector2(-70f, y + 12f), new Vector2(190f, 64f), toggle, 26f);
        return b.GetComponentInChildren<TMP_Text>();
    }

    // ================================================================ Nasıl oynanır
    public static UIScreen Help(Transform canvas, UnityAction back)
    {
        UIScreen screen = UiKit.Screen("Help", canvas, Dim);
        RectTransform w = UiKit.Panel(screen.transform, new Vector2(1520f, 900f));
        UiKit.Heading(w, "NASIL OYNANIR", 58f, new Vector2(0f, -36f));
        UiKit.Text("Goal", w, "Müzedeki bütün <color=#F0C667>emanetleri</color> topla, sonra <color=#6BFFE0>Firavun Kapısı</color>'ndan çık. Yakalanmamak, savaşmaktan iyidir.",
            FontBuilder.Body, 25f, UiKit.Cream, UiKit.Top, new Vector2(0f, -122f), new Vector2(1300f, 40f));

        RectTransform left = UiKit.Box("Controls", w, UiKit.TopLeft, new Vector2(70f, -185f), new Vector2(660f, 560f));
        Column(left, "KONTROLLER");
        float y = -62f;
        Control(left, ref y, "Yürü", null, "W", "A", "S", "D");
        Control(left, ref y, "Makineyi çevir", "MouseMove");
        Control(left, ref y, "Flaş: sersemletir, mühürlü kapıyı açar, mermiyi yok eder", "MouseLeft");
        Control(left, ref y, "Para at: sesi duyan düşman oraya bakmaya gider", "MouseRight");
        Control(left, ref y, "Sessiz yürü: adımların duyulmaz, daha zor görülürsün", null, "SHIFT");
        Control(left, ref y, "Feneri aç / söndür", null, "F");
        Control(left, ref y, "Duraklat", null, "ESC");
        UiKit.Text("Gamepad", left, "Oyun kolu: sol çubuk yürü, sağ çubuk nişan, RT flaş, LT para, LB sessiz, Y fener", FontBuilder.Body, 18f, UiKit.Muted,
            UiKit.BottomLeft, new Vector2(0f, -22f), new Vector2(680f, 28f), TextAlignmentOptions.Left);

        RectTransform right = UiKit.Box("Enemies", w, UiKit.TopRight, new Vector2(-60f, -185f), new Vector2(690f, 560f));
        Column(right, "GECE BEKÇİLERİ");
        Enemy(right, -58f, "Characters/Guard", "Anubis Muhafızı", "Görür ve duyar. Yakaladığında mızrağıyla vurur. Flaş onu birkaç saniye sersemletir.");
        Enemy(right, -196f, "Characters/Wisp", "Firavun Hayaleti", "Uzaktan enerji fırlatır. Flaşla mermisini havada yok edebilir, kendisini kaçırabilirsin.");
        Enemy(right, -334f, "Characters/Sentinel", "Horus Nöbetçisi", "Ona baktığın sürece taştır. Arkanı döndüğün an koşar. Flaş onu dört saniye dondurur.");
        UiKit.Text("Light", right, "<color=#F0C667>Işık ve gölge:</color> Mangal ve ay ışığında çabuk fark edilirsin. Sol alttaki göz, ne kadar görünür olduğunu gösterir.",
            FontBuilder.Body, 21f, UiKit.Cream, UiKit.TopLeft, new Vector2(0f, -484f), new Vector2(680f, 70f), TextAlignmentOptions.TopLeft);

        Button b = UiKit.Button("GERİ", w, UiKit.Bottom, new Vector2(0f, 36f), new Vector2(260f, 70f), back);
        screen.SetWindow(w, b);
        return screen;
    }

    private static void Column(Transform parent, string title)
    {
        TextMeshProUGUI t = UiKit.Text("Title", parent, title, FontBuilder.Title, 32f, UiKit.Gold, UiKit.TopLeft, Vector2.zero, new Vector2(600f, 44f), TextAlignmentOptions.Left);
        t.characterSpacing = 3f;
        UiKit.Divider(parent, UiKit.TopLeft, new Vector2(0f, -46f), 640f);
    }

    private static void Control(Transform parent, ref float y, string text, string mouseIcon, params string[] keys)
    {
        float x = 0f;
        if (mouseIcon != null)
        {
            UiKit.Icon("Mouse", parent, UiKit.Art(mouseIcon), UiKit.TopLeft, new Vector2(66f, y), 58f);
        }
        else
        {
            float total = 0f;
            foreach (string k in keys) total += KeyWidth(k);
            x = Mathf.Max(0f, 95f - total * 0.5f);
            foreach (string k in keys)
            {
                RectTransform key = UiKit.Box("Key " + k, parent, UiKit.TopLeft, new Vector2(x, y - 4f), new Vector2(KeyWidth(k) - 4f, 50f));
                key.Paint(UiKit.Art("Key"), null, true).pixelsPerUnitMultiplier = 1.7f;
                UiKit.Text("Text", key, k, FontBuilder.Title, 22f, Kit.Hex("2A2018"), UiKit.Center, new Vector2(0f, 3f), new Vector2(KeyWidth(k), 40f));
                x += KeyWidth(k);
            }
        }
        UiKit.Text("Text", parent, text, FontBuilder.Body, 21f, UiKit.Cream, UiKit.TopLeft, new Vector2(216f, y), new Vector2(450f, 58f), TextAlignmentOptions.Left);
        y -= 69f;
    }

    private static float KeyWidth(string key) => key.Length > 1 ? 34f + key.Length * 15f : 49f;

    private static void Enemy(Transform parent, float y, string sheet, string name, string text)
    {
        RectTransform frame = UiKit.Plate("Frame", parent, UiKit.TopLeft, new Vector2(0f, y), new Vector2(124f, 124f));
        UiKit.Icon("Portrait", frame, ArtImporter.Frames(sheet, "Idle_down")[0], UiKit.Center, new Vector2(0f, 0f), 150f);
        UiKit.Text("Name", parent, name, FontBuilder.Title, 28f, UiKit.Gold, UiKit.TopLeft, new Vector2(146f, y - 2f), new Vector2(500f, 38f), TextAlignmentOptions.Left);
        UiKit.Text("Text", parent, text, FontBuilder.Body, 21f, UiKit.Cream, UiKit.TopLeft, new Vector2(146f, y - 42f), new Vector2(535f, 84f), TextAlignmentOptions.TopLeft);
    }
}

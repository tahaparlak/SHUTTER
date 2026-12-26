using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Ana menü: canlı arka plan (dünya objeleri) + menü, bölüm seçimi, başarımlar ve künye ekranları.
public static class MenuUiBuilder
{
    // ================================================================ Arka plan
    public static MenuBackdrop BuildBackdrop(Camera cam)
    {
        Transform root = Kit.New("Backdrop").transform;
        Transform hall = Kit.New("Hall", root).transform;
        Kit.Sprite("Dark", hall, ArtImporter.One("KeyArt/HallDark"), EffectBuilder.Unlit, -50);
        SpriteRenderer lit = Kit.Sprite("Lit", hall, ArtImporter.One("KeyArt/HallLit"), EffectBuilder.Unlit, -49, default, 1f, new Color(1f, 1f, 1f, 0f));
        foreach (float x in new[] { -0.97f, 6.65f }) // iki mangalın üstü
        {
            SpriteRenderer flame = Kit.Sprite("Flame", hall, ArtImporter.One("FX/Flame"), EffectBuilder.SpriteGlow, -45, new Vector3(x, -1.42f, 0f), 1.15f);
            flame.gameObject.AddComponent<SpriteLoop>().Set("frames", ArtImporter.All("FX/Flame"));
            Kit.Sprite("Glow", hall, ArtImporter.One("FX/Glow"), EffectBuilder.SpriteGlow, -44, new Vector3(x, -0.9f, 0f), 3.4f, new Color(1f, 0.5f, 0.18f, 0.3f));
            EffectBuilder.Loop("Embers", hall, new Vector3(x, -1.2f, 0f), new Vector3(0.6f, 0.1f, 0f), Kit.Hex("FFB45A"), 9f, new Vector2(1.2f, 2.8f), new Vector2(0.03f, 0.08f), new Vector2(0.6f, 1.6f), 0.3f, -40);
        }

        Transform hero = Kit.New("Hero", root, new Vector3(3.5f, -0.42f, 0f)).transform;
        Kit.Sprite("Sprite", hero, ArtImporter.One("KeyArt/Hero"), EffectBuilder.Unlit, -30, default, 1.12f);
        SpriteRenderer burst = Kit.Sprite("Burst", hero, ArtImporter.One("FX/Star"), EffectBuilder.SpriteGlow, -20, new Vector3(1.75f, 1.55f, 0f), 6f, new Color(1f, 1f, 1f, 0f));

        Transform pillar = Kit.New("Pillar", root, new Vector3(-8.35f, 0f, 0f)).transform;
        Kit.Sprite("Sprite", pillar, ArtImporter.One("KeyArt/Pillar"), EffectBuilder.Unlit, -10);
        EffectBuilder.Loop("Dust", root, Vector3.zero, new Vector3(19f, 11f, 0f), Kit.Hex("FFE2B0"), 16f, new Vector2(5f, 9f), new Vector2(0.03f, 0.09f), new Vector2(-0.1f, 0.15f), 0.15f, -15, 0.6f, true);

        MenuBackdrop backdrop = root.gameObject.AddComponent<MenuBackdrop>().Set("litHall", lit).Set("burst", burst).Set("cam", cam);
        var so = new SerializedObject(backdrop);
        SerializedProperty layers = so.FindProperty("layers");
        layers.arraySize = 3;
        (Transform t, float shift)[] values = { (hall, 0.1f), (hero, 0.22f), (pillar, 0.42f) };
        for (int i = 0; i < values.Length; i++)
        {
            layers.GetArrayElementAtIndex(i).FindPropertyRelative("transform").objectReferenceValue = values[i].t;
            layers.GetArrayElementAtIndex(i).FindPropertyRelative("shift").floatValue = values[i].shift;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        return backdrop;
    }

    // ================================================================ Ekranlar
    public static void Build(MenuBackdrop backdrop)
    {
        Canvas canvas = UiKit.Canvas("MenuUI", null, 10);
        MainMenu menu = canvas.gameObject.AddComponent<UINavigator>().gameObject.AddComponent<MainMenu>();
        UIScreen main = Main(canvas.transform, menu);
        UIScreen levels = Levels(canvas.transform, menu);
        UIScreen achievements = AchievementScreen(canvas.transform, menu);
        UIScreen help = SharedScreens.Help(canvas.transform, menu.Back);
        UIScreen settings = SharedScreens.Settings(canvas.transform, menu.Back);
        UIScreen credits = Credits(canvas.transform, menu);
        menu.Set("mainScreen", main).Set("levelScreen", levels).Set("achievementScreen", achievements).Set("helpScreen", help)
            .Set("settingsScreen", settings).Set("creditsScreen", credits).Set("backdrop", backdrop);
    }

    private static UIScreen Main(Transform canvas, MainMenu menu)
    {
        UIScreen s = UiKit.Screen("Main", canvas, Color.clear);
        s.GetComponent<Image>().raycastTarget = false;
        RectTransform shade = UiKit.Box("Shade", s.transform, UiKit.Left, Vector2.zero, new Vector2(1000f, 0f));
        shade.anchorMin = Vector2.zero;
        shade.anchorMax = new Vector2(0f, 1f);
        Image shadeImage = shade.Paint(UiKit.Art("GradSide"), new Color(0.01f, 0.015f, 0.03f, 0.92f), true);
        shadeImage.type = Image.Type.Simple;

        UiKit.Box("Logo", s.transform, UiKit.TopLeft, new Vector2(90f, -30f), new Vector2(620f, 320f)).Paint(UiKit.Art("Logo"));
        TMP_Text tagline = UiKit.Text("Tagline", s.transform, "Tek silahın ışık. Tek düşmanın da o.", FontBuilder.Body, 27f, UiKit.Cream, UiKit.TopLeft, new Vector2(122f, -352f), new Vector2(600f, 40f), TextAlignmentOptions.Left);
        tagline.fontStyle = FontStyles.Italic;

        var size = new Vector2(400f, 84f);
        float y = -430f;
        Button Add(string label, UnityEngine.Events.UnityAction action)
        {
            Button b = UiKit.Button(label, s.transform, UiKit.TopLeft, new Vector2(120f, y), size, action);
            ((RectTransform)b.transform).pivot = new Vector2(0f, 1f);
            y -= 94f;
            return b;
        }
        Button play = Add("OYNA", menu.OpenLevels);
        Add("NASIL OYNANIR", menu.OpenHelp);
        Add("BAŞARIMLAR", menu.OpenAchievements);
        Add("AYARLAR", menu.OpenSettings);
        Add("KÜNYE", menu.OpenCredits);
        Add("ÇIKIŞ", menu.Quit);
        UiKit.Text("Version", s.transform, "CSE 4213 Oyun Programlama  •  2D", FontBuilder.Body, 18f, UiKit.Muted, UiKit.BottomRight, new Vector2(-30f, 20f), new Vector2(500f, 28f), TextAlignmentOptions.Right);
        s.SetWindow(null, play);
        return s;
    }

    private static UIScreen Levels(Transform canvas, MainMenu menu)
    {
        UIScreen s = UiKit.Screen("Levels", canvas, new Color(0.01f, 0.015f, 0.03f, 0.8f));
        RectTransform w = UiKit.Panel(s.transform, new Vector2(1640f, 900f));
        UiKit.Heading(w, "BU GECE NEREYE?", 60f, new Vector2(0f, -36f));

        // Zorluk
        var difficultyButtons = new Button[3];
        var marks = new Image[3];
        string[] names = { "KOLAY", "NORMAL", "ZOR" };
        for (int i = 0; i < names.Length; i++)
        {
            difficultyButtons[i] = UiKit.Button(names[i], w, UiKit.Top, new Vector2((i - 1) * 270f, -136f), new Vector2(250f, 72f), null, 30f);
            marks[i] = UiKit.Box("Selected", difficultyButtons[i].transform, UiKit.Bottom, new Vector2(0f, -12f), new Vector2(150f, 6f)).Paint(UiKit.Art("Fill"), UiKit.Gold, true);
        }
        TMP_Text description = UiKit.Text("Description", w, "", FontBuilder.Body, 23f, UiKit.Cream, UiKit.Top, new Vector2(0f, -232f), new Vector2(1200f, 34f));

        // Kartlar
        LevelSelectPanel panel = s.gameObject.AddComponent<LevelSelectPanel>();
        var so = new SerializedObject(panel);
        SerializedProperty cards = so.FindProperty("cards");
        cards.arraySize = 4;
        Button first = null;
        for (int i = 0; i < 4; i++)
        {
            RectTransform card = UiKit.Box("Card" + (i + 1), w, UiKit.Top, new Vector2((i - 1.5f) * 376f, -290f), new Vector2(350f, 450f));
            Image frame = card.Paint(UiKit.Art("Plate"), null, true, true);
            RectTransform mask = UiKit.Box("Picture", card, UiKit.Top, new Vector2(0f, -14f), new Vector2(322f, 232f));
            Image picture = mask.Paint(Thumbnail(i), null, true);
            picture.type = Image.Type.Simple;
            TextMeshProUGUI chapter = UiKit.Text("Chapter", card, i < 3 ? $"{i + 1}. BÖLÜM" : "RASTGELE MÜZE", FontBuilder.BodyBold, 18f, UiKit.Muted, UiKit.Top, new Vector2(0f, -262f), new Vector2(320f, 26f));
            chapter.characterSpacing = 8f;
            TMP_Text title = UiKit.Text("Title", card, "", FontBuilder.Title, 36f, UiKit.Gold, UiKit.Top, new Vector2(0f, -290f), new Vector2(330f, 50f));
            TMP_Text record = UiKit.Text("Record", card, "", FontBuilder.Body, 21f, UiKit.Cream, UiKit.Bottom, new Vector2(0f, 36f), new Vector2(330f, 34f));
            TMP_Text rank = UiKit.Text("Rank", card, "", FontBuilder.Title, 84f, UiKit.Gold, UiKit.TopRight, new Vector2(-24f, -10f), new Vector2(90f, 100f), TextAlignmentOptions.Right);
            Outline(rank);
            Image padlock = UiKit.Icon("Lock", card, UiKit.Art("IconLock"), UiKit.Top, new Vector2(0f, -80f), 96f, UiKit.Cream);
            Button button = UiKit.Clickable(card, frame, 1.04f);
            first = first != null ? first : button;

            SerializedProperty c = cards.GetArrayElementAtIndex(i);
            c.FindPropertyRelative("button").objectReferenceValue = button;
            c.FindPropertyRelative("title").objectReferenceValue = title;
            c.FindPropertyRelative("record").objectReferenceValue = record;
            c.FindPropertyRelative("rank").objectReferenceValue = rank;
            c.FindPropertyRelative("lockIcon").objectReferenceValue = padlock.gameObject;
            c.FindPropertyRelative("picture").objectReferenceValue = picture;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        panel.Set("difficultyButtons", difficultyButtons).Set("difficultyMarks", marks).Set("difficultyDescription", description).Set("rankColors", GameUiBuilder.Ranks);

        UiKit.Button("GERİ", w, UiKit.Bottom, new Vector2(0f, 38f), new Vector2(260f, 70f), menu.Back);
        s.SetWindow(w, first);
        return s;
    }

    private static Sprite Thumbnail(int index)
    {
        string name = "UI/Card" + (index + 1);
        return File.Exists($"{Kit.Root}/Art/{name}.png") ? ArtImporter.One(name) : ArtImporter.One("KeyArt/HallLit");
    }

    private static void Outline(TMP_Text t)
    {
        var shadow = t.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.9f);
        shadow.effectDistance = new Vector2(3f, -3f);
    }

    private static UIScreen AchievementScreen(Transform canvas, MainMenu menu)
    {
        UIScreen s = UiKit.Screen("Achievements", canvas, new Color(0.01f, 0.015f, 0.03f, 0.8f));
        RectTransform w = UiKit.Panel(s.transform, new Vector2(1640f, 900f));
        TMP_Text header = UiKit.Heading(w, "BAŞARIMLAR", 60f, new Vector2(0f, -36f));
        int count = Achievements.All.Length;
        var medals = new Image[count];
        var titles = new TMP_Text[count];
        var descriptions = new TMP_Text[count];
        for (int i = 0; i < count; i++)
        {
            RectTransform cell = UiKit.Plate("Achievement" + i, w, UiKit.Top, new Vector2((i % 3 - 1) * 510f, -146f - i / 3 * 138f), new Vector2(494f, 126f), 0.6f);
            medals[i] = UiKit.Icon("Medal", cell, UiKit.Art("Medal" + i.ToString("00")), UiKit.Left, new Vector2(16f, 0f), 96f);
            titles[i] = UiKit.Text("Title", cell, "", FontBuilder.Title, 28f, UiKit.Gold, UiKit.TopLeft, new Vector2(128f, -16f), new Vector2(350f, 38f), TextAlignmentOptions.Left);
            descriptions[i] = UiKit.Text("Description", cell, "", FontBuilder.Body, 19f, UiKit.Cream, UiKit.TopLeft, new Vector2(128f, -56f), new Vector2(350f, 56f), TextAlignmentOptions.TopLeft);
        }
        UiKit.Divider(w, UiKit.Top, new Vector2(0f, -712f), 1400f);
        TMP_Text statistics = UiKit.Text("Statistics", w, "", FontBuilder.Body, 21f, UiKit.Muted, UiKit.Top, new Vector2(0f, -730f), new Vector2(1540f, 34f));
        s.gameObject.AddComponent<AchievementsPanel>().Set("medals", medals).Set("titles", titles).Set("descriptions", descriptions).Set("header", header).Set("statistics", statistics);
        Button b = UiKit.Button("GERİ", w, UiKit.Bottom, new Vector2(0f, 38f), new Vector2(260f, 70f), menu.Back);
        s.SetWindow(w, b);
        return s;
    }

    private static UIScreen Credits(Transform canvas, MainMenu menu)
    {
        UIScreen s = UiKit.Screen("Credits", canvas, new Color(0.01f, 0.015f, 0.03f, 0.8f));
        RectTransform w = UiKit.Panel(s.transform, new Vector2(1060f, 820f));
        UiKit.Heading(w, "KÜNYE", 58f, new Vector2(0f, -38f));
        UiKit.Box("Emblem", w, UiKit.Top, new Vector2(0f, -120f), new Vector2(220f, 170f)).Paint(UiKit.Art("Emblem"));
        UiKit.Text("Text", w,
            "<color=#F0C667><b>Tasarım ve programlama</b></color>\nCSE 4213 Oyun Programlama dönem projesi\n\n" +
            "<color=#F0C667><b>Görseller, ses efektleri ve müzik</b></color>\nBu oyun için kodla üretildi (yapay zekâ destekli çizim ve sentez).\nHazır asset paketi kullanılmadı.\n\n" +
            "<color=#F0C667><b>Yazı tipleri</b></color>\nOswald ve Inter, SIL Open Font License 1.1\n\n" +
            "<color=#F0C667><b>Teknoloji</b></color>\nUnity 6.3, Universal Render Pipeline 2D, Input System, TextMeshPro",
            FontBuilder.Body, 24f, UiKit.Cream, UiKit.Top, new Vector2(0f, -306f), new Vector2(920f, 380f), TextAlignmentOptions.Top);
        Button b = UiKit.Button("GERİ", w, UiKit.Bottom, new Vector2(0f, 38f), new Vector2(260f, 70f), menu.Back);
        s.SetWindow(w, b);
        return s;
    }
}

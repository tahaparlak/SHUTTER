using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Oyun içi arayüz: HUD, ipuçları, duraklatma, kaybetme ve kazanma ekranları.
public static class GameUiBuilder
{
    private static readonly Color[] RankColors = { Kit.Hex("A8A29A"), Kit.Hex("9CC7E8"), Kit.Hex("8FE0A6"), Kit.Hex("FFC75A"), Kit.Hex("FFF0A8") };
    private static GameObject player;
    private static T P<T>() where T : Component => player.GetComponent<T>();

    public static void Build(Transform rig, GameObject playerObject, GameStateManager state, RunStats stats)
    {
        player = playerObject;
        Canvas canvas = UiKit.Canvas("GameUI", rig, 10);
        RectTransform hud = UiKit.Stretch("HUD", canvas.transform);
        CanvasGroup hudGroup = hud.Group();

        Image danger = UiKit.Stretch("DangerEdge", hud).Paint(UiKit.Art("EdgeGlow"), Color.clear, true);
        danger.pixelsPerUnitMultiplier = 1.7f; // ışıma ekranın ortasına taşmasın
        Vitals(hud, stats);
        Relics(hud);
        Stealth(hud, danger);
        Polaroid(hud);
        HintPanel hints = Hints(hud);
        hud.gameObject.AddComponent<TutorialDirector>().Set("hints", hints).Set("movement", P<PlayerMovement>()).Set("flashCamera", P<FlashCamera>()).Set("lantern", P<Lantern>());
        Intro(hud);
        Compass(hud);
        Crosshair(canvas.transform);

        GameScreens screens = canvas.gameObject.AddComponent<UINavigator>().gameObject.AddComponent<GameScreens>();
        UIScreen pause = Pause(canvas.transform, screens);
        UIScreen gameOver = GameOver(canvas.transform, screens, stats);
        UIScreen win = Win(canvas.transform, screens, stats);
        UIScreen settings = SharedScreens.Settings(canvas.transform, screens.Back);
        UIScreen help = SharedScreens.Help(canvas.transform, screens.Back);
        screens.Set("gameState", state).Set("input", P<PlayerInputReader>()).Set("hud", hudGroup).Set("pauseScreen", pause).Set("settingsScreen", settings)
            .Set("helpScreen", help).Set("gameOverScreen", gameOver).Set("winScreen", win);
    }

    // ================================================================ HUD
    private static void Vitals(RectTransform hud, RunStats stats)
    {
        // Sol üst: can (ankh) ve flaş şarjı
        RectTransform plate = UiKit.Plate("Vitals", hud, UiKit.TopLeft, new Vector2(28f, -24f), new Vector2(396f, 132f));
        var lives = new Image[7];
        for (int i = 0; i < lives.Length; i++)
            lives[i] = UiKit.Icon("Life" + i, plate, UiKit.Art("IconLife"), UiKit.Center, new Vector2(-150f + i * 50f, 28f), 50f);

        Image flashIcon = UiKit.Icon("FlashIcon", plate, UiKit.Art("IconFlash"), UiKit.Center, new Vector2(-156f, -30f), 46f);
        var segments = new Image[4];
        for (int i = 0; i < segments.Length; i++)
        {
            RectTransform track = UiKit.Box("Charge" + i, plate, UiKit.Center, new Vector2(-88f + i * 76f, -30f), new Vector2(70f, 26f));
            track.Paint(UiKit.Art("Fill"), new Color(0f, 0f, 0f, 0.65f), true);
            segments[i] = UiKit.Stretch("Fill", track, 4f, 4f, 4f, 4f).Paint(UiKit.Art("Fill"), UiKit.Gold, true);
            segments[i].type = Image.Type.Filled;
            segments[i].fillMethod = Image.FillMethod.Horizontal;
        }

        // Sağ üst: süre, para, fener
        RectTransform info = UiKit.Plate("Info", hud, UiKit.TopRight, new Vector2(-28f, -24f), new Vector2(330f, 76f));
        UiKit.Icon("Clock", info, UiKit.Art("IconClock"), UiKit.Left, new Vector2(20f, 0f), 34f, UiKit.Muted);
        TMP_Text timer = UiKit.Text("Timer", info, "00:00", FontBuilder.Title, 32f, UiKit.Cream, UiKit.Left, new Vector2(62f, 0f), new Vector2(100f, 50f), TextAlignmentOptions.Left);
        Image coin = UiKit.Icon("Coin", info, ArtImporter.One("Props/Coin"), UiKit.Left, new Vector2(170f, 0f), 42f);
        TMP_Text coins = UiKit.Text("Coins", info, "3", FontBuilder.Title, 32f, UiKit.Cream, UiKit.Left, new Vector2(218f, 0f), new Vector2(40f, 50f), TextAlignmentOptions.Left);
        Image lantern = UiKit.Icon("Lantern", info, ArtImporter.One("Props/OilLamp"), UiKit.Right, new Vector2(-16f, 0f), 54f);

        hud.gameObject.AddComponent<HUDController>().Set("playerHealth", P<PlayerHealth>()).Set("flashCamera", P<FlashCamera>()).Set("inventory", P<PlayerInventory>())
            .Set("lantern", P<Lantern>()).Set("stats", stats).Set("lives", lives).Set("lifeFull", UiKit.Art("IconLife")).Set("lifeEmpty", UiKit.Art("IconLifeEmpty"))
            .Set("chargeSegments", segments).Set("flashIcon", flashIcon).Set("coinText", coins).Set("coinIcon", coin.rectTransform).Set("lanternIcon", lantern).Set("timerText", timer);
    }

    private static void Relics(RectTransform hud)
    {
        RectTransform tray = UiKit.Plate("RelicTray", hud, UiKit.Top, new Vector2(0f, -24f), new Vector2(100f, 84f));
        var layout = tray.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(18, 18, 10, 10);
        layout.spacing = 10f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = layout.childControlHeight = layout.childForceExpandWidth = layout.childForceExpandHeight = false;
        tray.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

        var slots = new GameObject[8];
        var icons = new Image[8];
        for (int i = 0; i < slots.Length; i++)
        {
            RectTransform slot = UiKit.Box("Slot" + i, tray, UiKit.Center, Vector2.zero, new Vector2(62f, 62f));
            slot.Paint(UiKit.Art("Disc"), new Color(0f, 0f, 0f, 0.55f));
            UiKit.Stretch("Rim", slot).Paint(UiKit.Art("RingFill"), new Color(0.94f, 0.78f, 0.4f, 0.35f));
            icons[i] = UiKit.Icon("Relic", slot, ArtImporter.One("Props/RelicMask"), UiKit.Center, Vector2.zero, 58f);
            slots[i] = slot.gameObject;
        }
        Image flyer = UiKit.Icon("RelicFlyer", hud, ArtImporter.One("Props/RelicMask"), UiKit.Center, Vector2.zero, 58f);
        tray.gameObject.AddComponent<RelicTray>().Set("inventory", P<PlayerInventory>()).Set("slots", slots).Set("icons", icons).Set("flyer", flyer);
    }

    private static void Stealth(RectTransform hud, Image danger)
    {
        RectTransform plate = UiKit.Plate("Stealth", hud, UiKit.BottomLeft, new Vector2(28f, 26f), new Vector2(330f, 96f));
        UiKit.Icon("Disc", plate, UiKit.Art("Disc"), UiKit.Left, new Vector2(10f, 0f), 78f, new Color(0f, 0f, 0f, 0.6f));
        UiKit.Icon("RingBack", plate, UiKit.Art("RingFill"), UiKit.Left, new Vector2(8f, 0f), 82f, new Color(1f, 1f, 1f, 0.14f));
        Image ring = UiKit.Icon("Ring", plate, UiKit.Art("RingFill"), UiKit.Left, new Vector2(8f, 0f), 82f, UiKit.Red);
        ring.type = Image.Type.Filled;
        ring.fillMethod = Image.FillMethod.Radial360;
        ring.fillOrigin = (int)Image.Origin360.Top;
        Image eye = UiKit.Icon("Eye", plate, UiKit.Art("IconEye"), UiKit.Left, new Vector2(25f, 0f), 48f);
        TMP_Text label = UiKit.Text("Label", plate, "GÖLGEDE", FontBuilder.Title, 30f, UiKit.Cream, UiKit.Left, new Vector2(106f, 0f), new Vector2(214f, 50f), TextAlignmentOptions.Left);
        plate.gameObject.AddComponent<StealthMeter>().Set("visibility", P<PlayerVisibility>()).Set("eye", eye).Set("eyeOpen", UiKit.Art("IconEye"))
            .Set("eyeShut", UiKit.Art("IconEyeShut")).Set("ring", ring).Set("label", label).Set("dangerEdge", danger);
    }

    private static RawImage PolaroidCard(RectTransform card)
    {
        // Görselde fotoğraf penceresi 340x400 içinde 28,28,284x284
        float k = card.sizeDelta.x / 340f;
        card.Paint(UiKit.Art("Polaroid"));
        RectTransform window = UiKit.Box("Photo", card, UiKit.Top, new Vector2(0f, -28f * k), new Vector2(284f * k, 284f * k));
        var raw = window.gameObject.AddComponent<RawImage>();
        raw.raycastTarget = false;
        return raw;
    }

    private static void Polaroid(RectTransform hud)
    {
        RectTransform card = UiKit.Box("Polaroid", hud, UiKit.BottomRight, new Vector2(-46f, 40f), new Vector2(221f, 260f));
        RawImage photo = PolaroidCard(card);
        card.gameObject.AddComponent<PolaroidPopup>().Set("card", card).Set("group", card.Group()).Set("photo", photo);
    }

    private static HintPanel Hints(RectTransform hud)
    {
        RectTransform plate = UiKit.Plate("Hint", hud, UiKit.Bottom, new Vector2(0f, 40f), new Vector2(980f, 68f), 0.9f);
        TMP_Text text = UiKit.Text("Text", plate, "", FontBuilder.BodyBold, 26f, UiKit.Cream, UiKit.Center, Vector2.zero, new Vector2(950f, 50f));
        return plate.gameObject.AddComponent<HintPanel>().Set("group", plate.Group()).Set("text", text);
    }

    private static void Intro(RectTransform hud)
    {
        RectTransform root = UiKit.Box("LevelIntro", hud, UiKit.Center, new Vector2(0f, 150f), new Vector2(1500f, 360f));
        Image band = root.Paint(ArtImporter.One("FX/Shadow"), new Color(1f, 1f, 1f, 0.75f)); // yazı her zeminde okunsun
        band.preserveAspect = false;
        TMP_Text chapter = UiKit.Text("Chapter", root, "", FontBuilder.BodyBold, 26f, UiKit.Cream, UiKit.Top, new Vector2(0f, -20f), new Vector2(900f, 40f));
        chapter.characterSpacing = 18f;
        TMP_Text title = UiKit.Text("Title", root, "", FontBuilder.Title, 96f, UiKit.Gold, UiKit.Top, new Vector2(0f, -56f), new Vector2(1300f, 130f));
        title.characterSpacing = 6f;
        UiKit.Divider(root, UiKit.Top, new Vector2(0f, -192f), 520f);
        TMP_Text story = UiKit.Text("Story", root, "", FontBuilder.Body, 27f, UiKit.Cream, UiKit.Top, new Vector2(0f, -212f), new Vector2(1240f, 80f));
        foreach (TMP_Text t in new[] { chapter, title, story }) Outline(t);
        root.gameObject.AddComponent<LevelIntro>().Set("group", root.Group()).Set("chapter", chapter).Set("title", title).Set("story", story);
    }

    // Oyun görüntüsünün üstündeki yazılar her zeminde okunsun
    private static void Outline(TMP_Text t)
    {
        var shadow = t.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
        shadow.effectDistance = new Vector2(2f, -3f);
    }

    private static void Compass(RectTransform hud)
    {
        Image arrow = UiKit.Icon("ExitArrow", hud, UiKit.Art("IconArrow"), UiKit.Center, Vector2.zero, 76f, UiKit.Teal);
        hud.gameObject.AddComponent<ExitCompass>().Set("inventory", P<PlayerInventory>()).Set("arrow", arrow);
    }

    private static void Crosshair(Transform canvas)
    {
        Image image = UiKit.Icon("Crosshair", canvas, UiKit.Art("Crosshair"), UiKit.Center, Vector2.zero, 58f);
        canvas.gameObject.AddComponent<CrosshairUI>().Set("input", P<PlayerInputReader>()).Set("aim", P<PlayerAim>()).Set("flashCamera", P<FlashCamera>()).Set("image", image);
    }

    // ================================================================ Duraklatma / kaybetme
    private static UIScreen Pause(Transform canvas, GameScreens screens)
    {
        UIScreen s = UiKit.Screen("Pause", canvas, new Color(0.01f, 0.015f, 0.03f, 0.7f));
        RectTransform w = UiKit.Panel(s.transform, new Vector2(560f, 700f));
        UiKit.Heading(w, "DURAKLATILDI", 56f, new Vector2(0f, -44f), 520f);
        var size = new Vector2(400f, 80f);
        Button first = UiKit.Button("DEVAM ET", w, UiKit.Top, new Vector2(0f, -165f), size, screens.Resume);
        UiKit.Button("YENİDEN BAŞLA", w, UiKit.Top, new Vector2(0f, -260f), size, screens.Restart);
        UiKit.Button("AYARLAR", w, UiKit.Top, new Vector2(0f, -355f), size, screens.OpenSettings);
        UiKit.Button("NASIL OYNANIR", w, UiKit.Top, new Vector2(0f, -450f), size, screens.OpenHelp);
        UiKit.Button("ANA MENÜ", w, UiKit.Top, new Vector2(0f, -545f), size, screens.MainMenu);
        s.SetWindow(w, first);
        return s;
    }

    private static UIScreen GameOver(Transform canvas, GameScreens screens, RunStats stats)
    {
        UIScreen s = UiKit.Screen("GameOver", canvas, new Color(0.06f, 0.004f, 0.004f, 0.8f));
        UiKit.Stretch("RedEdge", s.transform).Paint(UiKit.Art("EdgeGlow"), new Color(0.75f, 0.05f, 0.02f, 0.28f), true);
        RectTransform w = UiKit.Box("Window", s.transform, UiKit.Center, Vector2.zero, new Vector2(1200f, 760f));
        UiKit.Icon("Skull", w, UiKit.Art("IconSkull"), UiKit.Top, new Vector2(0f, -10f), 130f, Kit.Hex("E8D8C0"));
        TMP_Text title = UiKit.Heading(w, "LANET SENİ YAKALADI", 92f, new Vector2(0f, -150f));
        title.color = UiKit.Red;
        Outline(title);
        TMP_Text summary = UiKit.Text("Summary", w, "", FontBuilder.BodyBold, 28f, UiKit.Cream, UiKit.Top, new Vector2(0f, -300f), new Vector2(1000f, 80f));
        UiKit.Divider(w, UiKit.Top, new Vector2(0f, -396f), 460f);
        TMP_Text tip = UiKit.Text("Tip", w, "", FontBuilder.Body, 25f, UiKit.Muted, UiKit.Top, new Vector2(0f, -416f), new Vector2(860f, 80f));
        Button retry = UiKit.Button("TEKRAR DENE", w, UiKit.Bottom, new Vector2(-215f, 110f), new Vector2(400f, 86f), screens.Restart);
        UiKit.Button("ANA MENÜ", w, UiKit.Bottom, new Vector2(215f, 110f), new Vector2(400f, 86f), screens.MainMenu);
        s.gameObject.AddComponent<GameOverPanel>().Set("stats", stats).Set("inventory", P<PlayerInventory>()).Set("summary", summary).Set("tip", tip);
        s.SetWindow(w, retry);
        return s;
    }

    // ================================================================ Kazanma
    private static UIScreen Win(Transform canvas, GameScreens screens, RunStats stats)
    {
        UIScreen s = UiKit.Screen("Win", canvas, new Color(0.012f, 0.02f, 0.035f, 0.78f));
        RectTransform w = UiKit.Panel(s.transform, new Vector2(1500f, 900f));
        TMP_Text title = UiKit.Heading(w, "EMANETLER GÜVENDE", 70f, new Vector2(0f, -34f));
        TMP_Text subtitle = UiKit.Text("Subtitle", w, "", FontBuilder.Body, 24f, UiKit.Cream, UiKit.Top, new Vector2(0f, -132f), new Vector2(1200f, 36f));

        // Sol: puan dökümü
        string[] names = { "Emanetler", "Süre", "Gizlilik", "Can", "Fotoğraflar" };
        string[] icons = { "IconStar", "IconClock", "IconEyeShut", "IconLife", "IconFlash" };
        var details = new TMP_Text[names.Length];
        var points = new TMP_Text[names.Length];
        for (int i = 0; i < names.Length; i++)
        {
            RectTransform row = UiKit.Plate("Row " + names[i], w, UiKit.TopLeft, new Vector2(64f, -196f - i * 78f), new Vector2(800f, 70f), 0.55f);
            UiKit.Icon("Icon", row, UiKit.Art(icons[i]), UiKit.Left, new Vector2(18f, 0f), 42f);
            UiKit.Text("Name", row, names[i], FontBuilder.BodyBold, 26f, UiKit.Cream, UiKit.Left, new Vector2(78f, 0f), new Vector2(220f, 40f), TextAlignmentOptions.Left);
            details[i] = UiKit.Text("Detail", row, "", FontBuilder.Body, 22f, UiKit.Muted, UiKit.Left, new Vector2(300f, 0f), new Vector2(300f, 40f), TextAlignmentOptions.Left);
            points[i] = UiKit.Text("Points", row, "", FontBuilder.Title, 32f, UiKit.Gold, UiKit.Right, new Vector2(-24f, 0f), new Vector2(190f, 50f), TextAlignmentOptions.Right);
        }
        TMP_Text multiplier = UiKit.Text("Multiplier", w, "", FontBuilder.BodyBold, 24f, UiKit.Muted, UiKit.TopLeft, new Vector2(84f, -604f), new Vector2(360f, 60f), TextAlignmentOptions.Left);
        UiKit.Text("TotalLabel", w, "TOPLAM", FontBuilder.Title, 32f, UiKit.Cream, UiKit.TopLeft, new Vector2(470f, -600f), new Vector2(150f, 60f), TextAlignmentOptions.Right);
        TMP_Text total = UiKit.Text("Total", w, "0", FontBuilder.Title, 60f, UiKit.Gold, UiKit.TopLeft, new Vector2(620f, -590f), new Vector2(224f, 80f), TextAlignmentOptions.Right);
        RectTransform record = UiKit.Box("Record", w, UiKit.TopLeft, new Vector2(84f, -664f), new Vector2(300f, 48f));
        UiKit.Text("Text", record, "★  YENİ REKOR", FontBuilder.Title, 30f, UiKit.Teal, UiKit.Center, Vector2.zero, new Vector2(300f, 48f), TextAlignmentOptions.Left);

        // Sağ: gecenin fotoğrafları ve not mührü
        RectTransform album = UiKit.Box("Album", w, UiKit.TopRight, new Vector2(-50f, -190f), new Vector2(540f, 520f));
        TextMeshProUGUI caption = UiKit.Text("Caption", album, "GECENİN KARELERİ", FontBuilder.BodyBold, 20f, UiKit.Muted, UiKit.Top, Vector2.zero, new Vector2(500f, 30f));
        caption.characterSpacing = 8f;
        var cards = new GameObject[4];
        var photos = new RawImage[4];
        for (int i = 0; i < cards.Length; i++)
        {
            RectTransform card = UiKit.Box("Photo" + i, album, UiKit.Top, new Vector2(i % 2 == 0 ? -124f : 124f, -44f - i / 2 * 232f), new Vector2(196f, 230f));
            photos[i] = PolaroidCard(card);
            card.localRotation = Quaternion.Euler(0f, 0f, new[] { 4f, -5f, -3f, 6f }[i]);
            cards[i] = card.gameObject;
        }
        TMP_Text empty = UiKit.Text("Empty", album, "Bu gece kimseyi fotoğraflamadın.\nGerçek bir hayalet gibi.", FontBuilder.Body, 24f, UiKit.Muted, UiKit.Center, new Vector2(0f, 20f), new Vector2(460f, 100f));

        RectTransform seal = UiKit.Box("Seal", w, UiKit.BottomRight, new Vector2(-70f, 62f), new Vector2(230f, 230f));
        seal.Paint(UiKit.Art("Seal"));
        TMP_Text rank = UiKit.Text("Rank", seal, "S", FontBuilder.Title, 118f, UiKit.Gold, UiKit.Center, new Vector2(0f, 2f), new Vector2(200f, 170f));

        Button next = UiKit.Button("SONRAKİ BÖLÜM", w, UiKit.BottomLeft, new Vector2(64f, 48f), new Vector2(400f, 84f), screens.NextLevel);
        UiKit.Button("TEKRAR", w, UiKit.BottomLeft, new Vector2(480f, 48f), new Vector2(240f, 84f), screens.Restart);
        UiKit.Button("ANA MENÜ", w, UiKit.BottomLeft, new Vector2(736f, 48f), new Vector2(280f, 84f), screens.MainMenu);

        s.gameObject.AddComponent<WinPanel>().Set("stats", stats).Set("inventory", P<PlayerInventory>()).Set("title", title).Set("subtitle", subtitle)
            .Set("rowDetails", details).Set("rowPoints", points).Set("multiplierText", multiplier).Set("totalText", total).Set("recordBadge", record.gameObject)
            .Set("seal", seal).Set("rankText", rank).Set("rankColors", RankColors).Set("photoCards", cards).Set("photos", photos).Set("emptyAlbum", empty.gameObject)
            .Set("nextLabel", next.GetComponentInChildren<TMP_Text>());
        s.SetWindow(w, next);
        return s;
    }

    public static Color[] Ranks => RankColors;
}

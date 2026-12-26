using TMPro;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Arayüz parçalarının tek üretim yeri: renkler, yazı stilleri, düğme, pencere, kaydırıcı.
// Bütün ekranlar bunları kullandığı için görünüm tutarlı kalır.
public static class UiKit
{
    public static readonly Color Gold = Kit.Hex("F0C667"), Cream = Kit.Hex("F6EBD0"), Muted = Kit.Hex("B9AE98"), Red = Kit.Hex("E8503A"), Teal = Kit.Hex("6BFFE0");
    public static readonly Vector2 Center = new Vector2(0.5f, 0.5f), Top = new Vector2(0.5f, 1f), Bottom = new Vector2(0.5f, 0f), Left = new Vector2(0f, 0.5f),
        Right = new Vector2(1f, 0.5f), TopLeft = new Vector2(0f, 1f), TopRight = new Vector2(1f, 1f), BottomLeft = Vector2.zero, BottomRight = new Vector2(1f, 0f);

    // ---- Yerleşim ----
    public static Canvas Canvas(string name, Transform parent, int order)
    {
        GameObject go = Kit.New(name, parent, default, 5); // UI katmanı
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; // dar ya da geniş ekranda hiçbir şey taşmaz
        go.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    // anchor: ekranın/ebeveynin neresine tutturulduğu; pivot aynı köşe kabul edilir.
    public static RectTransform Box(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform)) { layer = 5 };
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
        return rt;
    }

    public static RectTransform Stretch(string name, Transform parent, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
    {
        RectTransform rt = Box(name, parent, Center, Vector2.zero, Vector2.zero);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(-right, -top);
        return rt;
    }

    public static CanvasGroup Group(this Component c, bool interactive = false)
    {
        var g = c.gameObject.AddComponent<CanvasGroup>();
        g.interactable = g.blocksRaycasts = interactive;
        return g;
    }

    // ---- Görseller ----
    public static Sprite Art(string name) => ArtImporter.One("UI/" + name);

    public static Image Paint(this RectTransform rt, Sprite sprite, Color? color = null, bool sliced = false, bool raycast = false)
    {
        var image = rt.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color ?? Color.white;
        image.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        image.preserveAspect = !sliced && sprite != null;
        image.raycastTarget = raycast;
        return image;
    }

    public static Image Icon(string name, Transform parent, Sprite sprite, Vector2 anchor, Vector2 position, float size, Color? color = null) =>
        Box(name, parent, anchor, position, new Vector2(size, size)).Paint(sprite, color);

    public static RectTransform Plate(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, float alpha = 0.82f)
    {
        RectTransform rt = Box(name, parent, anchor, position, size);
        // Alçak plakalarda köşe dilimleri üst üste binmesin diye küçültülür
        rt.Paint(Art("Plate"), new Color(1f, 1f, 1f, alpha), true).pixelsPerUnitMultiplier = Mathf.Max(1f, 92f / size.y);
        return rt;
    }

    public static RectTransform Panel(Transform parent, Vector2 size, Vector2 position = default)
    {
        RectTransform rt = Box("Window", parent, Center, position, size);
        rt.Paint(Art("Panel"), null, true, true);
        return rt;
    }

    // ---- Yazı ----
    public static TextMeshProUGUI Text(string name, Transform parent, string text, TMP_FontAsset font, float size, Color color, Vector2 anchor,
        Vector2 position, Vector2 box, TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        var t = Box(name, parent, anchor, position, box).gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font;
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = align;
        t.raycastTarget = false;
        t.overflowMode = TextOverflowModes.Overflow;
        t.textWrappingMode = TextWrappingModes.Normal;
        return t;
    }

    public static TextMeshProUGUI Heading(Transform parent, string text, float size, Vector2 position, float width = 1200f)
    {
        TextMeshProUGUI t = Text("Heading", parent, text, FontBuilder.Title, size, Gold, Top, position, new Vector2(width, size * 1.5f));
        t.characterSpacing = 4f;
        return t;
    }

    public static Image Divider(Transform parent, Vector2 anchor, Vector2 position, float width) =>
        Box("Divider", parent, anchor, position, new Vector2(width, 3f)).Paint(null, new Color(Gold.r, Gold.g, Gold.b, 0.45f), true);

    // ---- Etkileşim ----
    public static Button Button(string label, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, UnityAction onClick, float fontSize = 34f)
    {
        RectTransform rt = Box("Btn " + label, parent, anchor, position, size);
        Image background = rt.Paint(Art("Button"), null, true, true);
        var button = rt.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None; // görsel geçişi UIButtonFx yapar
        button.targetGraphic = background;
        if (onClick != null) UnityEventTools.AddPersistentListener(button.onClick, onClick);

        TextMeshProUGUI t = Text("Label", rt, label, FontBuilder.Title, fontSize, Cream, Center, new Vector2(0f, 1f), size - new Vector2(70f, 0f));
        t.characterSpacing = 3f;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        rt.gameObject.AddComponent<UIButtonFx>().Set("background", background).Set("normalSprite", Art("Button")).Set("hoverSprite", Art("ButtonHover")).Set("label", t);
        return button;
    }

    // Görünümü kendisi olmayan (kart gibi) tıklanabilir alan
    public static Button Clickable(RectTransform rt, Graphic target, float hoverScale)
    {
        var button = rt.gameObject.AddComponent<Button>();
        button.targetGraphic = target;
        button.transition = Selectable.Transition.ColorTint;
        ColorBlock c = button.colors;
        c.normalColor = Kit.Hex("C9C2B4");
        c.highlightedColor = c.selectedColor = Color.white;
        c.pressedColor = Kit.Hex("E8D9B0");
        c.disabledColor = Kit.Hex("77736B");
        button.colors = c;
        rt.gameObject.AddComponent<UIButtonFx>().Set("hoverScale", hoverScale);
        return button;
    }

    public static Slider Slider(Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        RectTransform rt = Box("Slider", parent, anchor, position, size);
        var slider = rt.gameObject.AddComponent<Slider>();
        RectTransform track = Stretch("Track", rt, 0f, size.y * 0.5f - 11f, 0f, size.y * 0.5f - 11f);
        track.Paint(Art("Track"), null, true, true);
        RectTransform fillArea = Stretch("Fill Area", rt, 8f, size.y * 0.5f - 6f, 8f, size.y * 0.5f - 6f);
        RectTransform fill = Stretch("Fill", fillArea);
        fill.Paint(Art("Fill"), Gold, true);
        RectTransform handleArea = Stretch("Handle Area", rt, 14f, 0f, 14f, 0f);
        RectTransform handle = Box("Handle", handleArea, Center, Vector2.zero, new Vector2(46f, 0f));
        Image knob = Box("Knob", handle, Center, Vector2.zero, new Vector2(46f, 46f)).Paint(Art("Knob"), null, false, true);

        slider.fillRect = fill;
        slider.handleRect = handle;
        slider.targetGraphic = knob;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        ColorBlock c = slider.colors;
        c.normalColor = Kit.Hex("DDD3BE");
        c.selectedColor = c.highlightedColor = Color.white;
        slider.colors = c;
        return slider;
    }

    // ---- Ekranlar ----
    // Karartılmış tam ekran zemin + UIScreen davranışı
    public static UIScreen Screen(string name, Transform canvas, Color dim)
    {
        RectTransform rt = Stretch(name, canvas);
        rt.Paint(null, dim, true, true);
        rt.Group(true);
        return rt.gameObject.AddComponent<UIScreen>();
    }

    public static void SetWindow(this UIScreen screen, RectTransform window, Selectable first) => screen.Set("window", window).Set("firstSelected", first);
}

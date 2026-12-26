using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Sahneler arası yaşayan sistemler: ses, müzik, diyafram geçişi, başarım bildirimi.
public static class PersistentBuilder
{
    public static GameObject Build()
    {
        GameObject root = Kit.New("PersistentSystems");
        SfxLibrary library = SoundBuilder.Library();
        Kit.New("Sfx", root.transform).AddComponent<SfxPlayer>().Set("library", library);
        Kit.New("Music", root.transform).AddComponent<MusicPlayer>().Set("library", library);

        Canvas toastCanvas = UiKit.Canvas("ToastCanvas", root.transform, 900);
        RectTransform toast = UiKit.Box("Toast", toastCanvas.transform, UiKit.TopRight, new Vector2(-28f, 150f), new Vector2(620f, 124f));
        toast.Paint(UiKit.Art("Plate"), null, true);
        Image medal = UiKit.Icon("Medal", toast, UiKit.Art("Medal00"), UiKit.Left, new Vector2(18f, 0f), 96f);
        UiKit.Text("Caption", toast, "BAŞARIM AÇILDI", FontBuilder.BodyBold, 16f, UiKit.Muted, UiKit.TopLeft, new Vector2(134f, -14f), new Vector2(460f, 22f), TextAlignmentOptions.Left).characterSpacing = 6f;
        TMP_Text title = UiKit.Text("Title", toast, "", FontBuilder.Title, 32f, UiKit.Gold, UiKit.TopLeft, new Vector2(134f, -34f), new Vector2(460f, 42f), TextAlignmentOptions.Left);
        TMP_Text description = UiKit.Text("Description", toast, "", FontBuilder.Body, 20f, UiKit.Cream, UiKit.TopLeft, new Vector2(134f, -78f), new Vector2(470f, 30f), TextAlignmentOptions.Left);
        toastCanvas.gameObject.AddComponent<AchievementToast>().Set("panel", toast).Set("group", toast.Group()).Set("medal", medal)
            .Set("title", title).Set("description", description).Set("medals", Medals());

        Canvas transitionCanvas = UiKit.Canvas("TransitionCanvas", root.transform, 1000);
        RectTransform blades = UiKit.Stretch("Aperture", transitionCanvas.transform);
        blades.gameObject.AddComponent<CanvasRenderer>();
        ApertureGraphic aperture = blades.gameObject.AddComponent<ApertureGraphic>();
        aperture.raycastTarget = false;
        transitionCanvas.gameObject.AddComponent<ScreenTransition>().Set("aperture", aperture);
        return Kit.SavePrefab(root, "");
    }

    public static Sprite[] Medals()
    {
        var medals = new Sprite[Achievements.All.Length];
        for (int i = 0; i < medals.Length; i++) medals[i] = UiKit.Art("Medal" + i.ToString("00"));
        return medals;
    }
}

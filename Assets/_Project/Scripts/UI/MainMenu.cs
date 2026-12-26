using UnityEngine;
using UnityEngine.InputSystem;

// Ana menü: ekranlar arası gezinme. Bölüm seçimi, başarımlar vb. kendi panellerinde yaşar.
[RequireComponent(typeof(UINavigator))]
public class MainMenu : MonoBehaviour
{
    [SerializeField] private UIScreen mainScreen, levelScreen, achievementScreen, helpScreen, settingsScreen, creditsScreen;
    [SerializeField] private MenuBackdrop backdrop;

    private UINavigator navigator;

    private void Awake()
    {
        navigator = GetComponent<UINavigator>();
        foreach (UIScreen s in new[] { mainScreen, levelScreen, achievementScreen, helpScreen, settingsScreen, creditsScreen }) s.HideImmediate();
    }

    private void Start() => navigator.Open(mainScreen);

    private void Update()
    {
        bool back = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame ||
                    Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame;
        if (back && navigator.Depth > 1 && !ScreenTransition.IsBusy) navigator.Back();
    }

    public void OpenLevels() => Open(levelScreen);
    public void OpenAchievements() => Open(achievementScreen);
    public void OpenHelp() => Open(helpScreen);
    public void OpenSettings() => Open(settingsScreen);
    public void OpenCredits() => Open(creditsScreen);
    public void Back() => navigator.Back();
    public void Quit() => SceneFlow.Quit();

    private void Open(UIScreen screen)
    {
        navigator.Open(screen);
        if (backdrop != null) backdrop.Flash(0.55f);
    }
}

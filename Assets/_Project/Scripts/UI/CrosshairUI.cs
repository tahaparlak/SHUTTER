using UnityEngine;
using UnityEngine.UI;

// Vizör imleci: oynarken fare okunun yerini alır; flaşta genişler, şarj yoksa kızarır.
public class CrosshairUI : MonoBehaviour
{
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private PlayerAim aim;
    [SerializeField] private FlashCamera flashCamera;
    [SerializeField] private Image image;
    [SerializeField] private Color readyColor = new Color(1f, 0.93f, 0.75f, 0.95f);
    [SerializeField] private Color emptyColor = new Color(1f, 0.35f, 0.25f, 0.8f);

    private float kick;
    private Camera cam;

    private void Awake() => cam = Camera.main;

    private void OnEnable()
    {
        flashCamera.OnFlashFired += Kick;
        flashCamera.OnChargeChanged += UpdateColor;
    }

    private void OnDisable()
    {
        flashCamera.OnFlashFired -= Kick;
        flashCamera.OnChargeChanged -= UpdateColor;
        Cursor.visible = true;
    }

    private void Kick() => kick = 1f;
    private void UpdateColor(float current, float max) => image.color = current >= flashCamera.FlashCost ? readyColor : emptyColor;

    private void LateUpdate()
    {
        bool playing = GameStateManager.IsPlaying;
        image.enabled = playing;
        Cursor.visible = !playing;
        if (!playing) return;
        kick = Mathf.MoveTowards(kick, 0f, Time.unscaledDeltaTime * 3.5f);
        image.rectTransform.position = input.UsingGamepad ? (Vector2)cam.WorldToScreenPoint(aim.AimPoint) : input.PointerScreenPosition;
        image.rectTransform.localScale = Vector3.one * (1f + kick * kick * 0.7f);
        image.rectTransform.localRotation = Quaternion.Euler(0f, 0f, kick * 30f);
    }
}

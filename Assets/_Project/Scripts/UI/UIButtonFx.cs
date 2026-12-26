using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

// Düğme davranışı: üstüne gelince / seçilince büyür ve altın olur, basınca içeri çöker, ses çalar.
// Fare ve klavye aynı "seçili" durumunu paylaşır; ekranda iki düğme birden parlamaz.
[RequireComponent(typeof(Selectable))]
public class UIButtonFx : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler, IPointerUpHandler,
    ISelectHandler, IDeselectHandler, ISubmitHandler, IPointerClickHandler
{
    [SerializeField] private Image background;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite hoverSprite;
    [SerializeField] private TMP_Text label;
    [SerializeField] private Color normalText = new Color(0.95f, 0.88f, 0.72f);
    [SerializeField] private Color hoverText = new Color(0.13f, 0.08f, 0.03f);
    [SerializeField] private float hoverScale = 1.05f;

    private bool selected, pressed;
    private Selectable selectable;

    private void Awake()
    {
        selectable = GetComponent<Selectable>();
        Refresh();
    }

    private void OnDisable()
    {
        selected = pressed = false;
        transform.localScale = Vector3.one;
        Refresh();
    }

    public void OnPointerEnter(PointerEventData e) { if (selectable.IsInteractable()) selectable.Select(); }
    public void OnPointerDown(PointerEventData e) => pressed = true;
    public void OnPointerUp(PointerEventData e) => pressed = false;
    public void OnPointerClick(PointerEventData e) => PlayClick();
    public void OnSubmit(BaseEventData e) => PlayClick();

    public void OnSelect(BaseEventData e)
    {
        if (!selected && e is PointerEventData || !selected && isActiveAndEnabled) Sfx.Play(SfxId.UIHover);
        selected = true;
        Refresh();
    }

    public void OnDeselect(BaseEventData e)
    {
        selected = false;
        Refresh();
    }

    private void PlayClick() { if (selectable.IsInteractable()) Sfx.Play(SfxId.UIClick); }

    private void Refresh()
    {
        if (background != null && normalSprite != null) background.sprite = selected ? hoverSprite : normalSprite;
        if (label != null) label.color = selected ? hoverText : normalText;
    }

    private void Update()
    {
        float target = pressed ? 0.96f : selected ? hoverScale : 1f;
        float s = Mathf.Lerp(transform.localScale.x, target, 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime));
        transform.localScale = new Vector3(s, s, 1f);
    }
}

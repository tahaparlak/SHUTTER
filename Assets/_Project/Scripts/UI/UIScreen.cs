using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Bir arayüz ekranı (menü, ayarlar, duraklatma...). Yumuşak açılıp kapanır; duraklatmada da çalışsın diye
// zamanı unscaled okur. Açılınca ilk düğme seçilir -> klavye ve oyun koluyla gezilebilir.
[RequireComponent(typeof(CanvasGroup))]
public class UIScreen : MonoBehaviour
{
    [SerializeField] private Selectable firstSelected;
    [SerializeField] private RectTransform window;     // ölçeklenerek açılan kısım (boş olabilir)
    [SerializeField] private float duration = 0.22f;

    private CanvasGroup group;
    private Coroutine routine;
    private GameObject lastSelected;
    public bool IsOpen { get; private set; }
    public event Action OnShown;

    private CanvasGroup Group => group != null ? group : group = GetComponent<CanvasGroup>();

    public void Show()
    {
        gameObject.SetActive(true);
        IsOpen = true;
        SetInteractable(true);
        OnShown?.Invoke();
        Animate(1f);
    }

    public void Hide()
    {
        if (!gameObject.activeSelf) return;
        IsOpen = false;
        SetInteractable(false);
        if (gameObject.activeInHierarchy) Animate(0f);
        else gameObject.SetActive(false);
    }

    public void HideImmediate()
    {
        IsOpen = false;
        Group.alpha = 0f;
        gameObject.SetActive(false);
    }

    // Üstüne başka ekran açılınca kapanmaz, yalnızca tıklanamaz olur; dönünce son seçili düğme hatırlanır.
    public void SetInteractable(bool value)
    {
        if (!value && EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null &&
            EventSystem.current.currentSelectedGameObject.transform.IsChildOf(transform))
        {
            lastSelected = EventSystem.current.currentSelectedGameObject;
            // Seçim boşaltılmazsa ekran yeniden açılınca aynı düğme "zaten seçili" sayılır ve vurgusu görünmez.
            EventSystem.current.SetSelectedGameObject(null);
        }
        Group.interactable = Group.blocksRaycasts = value;
        if (!value || EventSystem.current == null) return;
        GameObject target = lastSelected != null && lastSelected.activeInHierarchy ? lastSelected : firstSelected != null ? firstSelected.gameObject : null;
        EventSystem.current.SetSelectedGameObject(target);
    }

    private void Animate(float target)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(AnimateRoutine(target));
    }

    private IEnumerator AnimateRoutine(float target)
    {
        float from = Group.alpha;
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / duration)
        {
            float eased = 1f - (1f - t) * (1f - t) * (1f - t);
            Group.alpha = Mathf.Lerp(from, target, eased);
            if (window != null) window.localScale = Vector3.one * Mathf.Lerp(0.94f, 1f, target > 0f ? eased : 1f - eased);
            yield return null;
        }
        Group.alpha = target;
        if (window != null) window.localScale = Vector3.one;
        if (target <= 0f) gameObject.SetActive(false);
    }
}

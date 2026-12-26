using System.Collections;
using TMPro;
using UnityEngine;

// Ekranın altındaki kısa ipucu şeridi. İki tür ileti vardır: süreli uyarı ve görev bitene dek kalan öğretici.
public class HintPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TMP_Text text;
    [SerializeField] private float duration = 3.2f;

    private string sticky;    // öğretici metni
    private float timer;
    private Coroutine swap;

    private void Awake() => group.alpha = 0f;
    private void OnEnable() => GameEvents.HintRequested += Show;
    private void OnDisable() => GameEvents.HintRequested -= Show;

    public void Show(string message)
    {
        timer = duration;
        Change(message);
    }

    public void SetSticky(string message)
    {
        sticky = message;
        if (timer <= 0f && message != null) Change(message);
    }

    private void Change(string message)
    {
        if (swap != null) StopCoroutine(swap);
        swap = StartCoroutine(ChangeRoutine(message));
    }

    private IEnumerator ChangeRoutine(string message)
    {
        while (group.alpha > 0.02f) { group.alpha = Mathf.MoveTowards(group.alpha, 0f, Time.unscaledDeltaTime * 8f); yield return null; }
        text.text = message;
        swap = null;
    }

    private void Update()
    {
        bool wasTimed = timer > 0f;
        timer -= Time.deltaTime;
        if (wasTimed && timer <= 0f && sticky != null) Change(sticky); // uyarı bitti, öğreticiye dön
        if (swap != null) return;
        bool visible = GameStateManager.IsPlaying && (timer > 0f || sticky != null);
        group.alpha = Mathf.MoveTowards(group.alpha, visible ? 1f : 0f, Time.unscaledDeltaTime * 5f);
        text.rectTransform.anchoredPosition = new Vector2(0f, (1f - group.alpha) * -10f);
    }
}

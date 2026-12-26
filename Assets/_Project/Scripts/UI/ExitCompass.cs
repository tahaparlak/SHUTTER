using UnityEngine;
using UnityEngine.UI;

// Tüm emanetler toplanınca çıkışı gösteren ok. Çıkış ekrandaysa üstünde süzülür, değilse kenardan yön gösterir.
public class ExitCompass : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Image arrow;
    [SerializeField] private float margin = 90f;

    private Transform exit;
    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
        LevelExit found = FindAnyObjectByType<LevelExit>();
        if (found != null) exit = found.transform;
        arrow.enabled = false;
    }

    private void LateUpdate()
    {
        bool show = exit != null && GameStateManager.IsPlaying && inventory.Total > 0 && inventory.HasAllRelics;
        arrow.enabled = show;
        if (!show) return;

        Vector2 center = new Vector2(Screen.width, Screen.height) * 0.5f;
        Vector2 target = cam.WorldToScreenPoint(exit.position + Vector3.up * 2.6f);
        float scale = Screen.height / 1080f, m = margin * scale;
        var inner = new Rect(m, m, Screen.width - 2f * m, Screen.height - 2f * m);
        float bob = Mathf.Sin(Time.time * 5f) * 8f * scale;

        if (inner.Contains(target))
        {
            arrow.rectTransform.SetPositionAndRotation(target + Vector2.up * bob, Quaternion.Euler(0f, 0f, -90f));
            return;
        }
        Vector2 d = (target - center).normalized;
        float k = Mathf.Min(inner.width * 0.5f / Mathf.Max(0.001f, Mathf.Abs(d.x)), inner.height * 0.5f / Mathf.Max(0.001f, Mathf.Abs(d.y)));
        arrow.rectTransform.SetPositionAndRotation(center + d * (k + bob), Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg));
    }
}

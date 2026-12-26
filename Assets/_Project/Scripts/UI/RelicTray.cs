using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Emanet rafı: her emanet için bir yuva. Toplanan emanet, bulunduğu yerden kendi yuvasına uçar.
public class RelicTray : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private GameObject[] slots;
    [SerializeField] private Image[] icons;      // yuvaların içindeki emanet görseli
    [SerializeField] private Image flyer;        // uçan kopya
    [SerializeField] private float flightTime = 0.55f;

    private Camera cam;

    private void Awake()
    {
        cam = Camera.main;
        flyer.enabled = false;
        foreach (Image icon in icons) icon.enabled = false;
    }

    private void OnEnable()
    {
        inventory.OnRelicsChanged += Refresh;
        GameEvents.RelicCollected += Fly;
    }

    private void OnDisable()
    {
        inventory.OnRelicsChanged -= Refresh;
        GameEvents.RelicCollected -= Fly;
    }

    private void Refresh(int collected, int total)
    {
        for (int i = 0; i < slots.Length; i++) slots[i].SetActive(i < total);
    }

    private void Fly(Relic relic)
    {
        int index = Mathf.Min(inventory.Collected, icons.Length) - 1;
        if (index >= 0) StartCoroutine(FlyRoutine(relic.transform.position, relic.Sprite, icons[index]));
    }

    private IEnumerator FlyRoutine(Vector3 world, Sprite sprite, Image target)
    {
        flyer.sprite = sprite;
        flyer.enabled = true;
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / flightTime)
        {
            Vector3 from = cam.WorldToScreenPoint(world);
            from.z = 0f;
            float k = Ease.Smooth(t);
            Vector3 arc = Vector3.up * (Mathf.Sin(k * Mathf.PI) * Screen.height * 0.06f);
            flyer.rectTransform.position = Vector3.Lerp(from, target.rectTransform.position, k) + arc;
            flyer.rectTransform.localScale = Vector3.one * Mathf.Lerp(2f, 1f, k);
            yield return null;
        }
        flyer.enabled = false;
        target.sprite = sprite;
        target.enabled = true;
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.35f)
        {
            target.rectTransform.localScale = Vector3.one * Mathf.LerpUnclamped(1.7f, 1f, Ease.OutBack(t));
            yield return null;
        }
        target.rectTransform.localScale = Vector3.one;
    }
}

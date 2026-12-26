using System;
using System.Collections;
using UnityEngine;

// Sahne geçişi: diyafram kapanır, sahne yüklenir, diyafram açılır. PersistentSystems içinde yaşar.
public class ScreenTransition : MonoBehaviour
{
    private static ScreenTransition instance;
    [SerializeField] private ApertureGraphic aperture;
    [SerializeField] private float closeTime = 0.38f;
    [SerializeField] private float openTime = 0.6f;

    public static bool IsBusy { get; private set; }

    private void Awake() => instance = this;
    private void Start() => StartCoroutine(Open()); // oyun ilk açılırken de diyafram açılır

    public static void Run(Action atClosed)
    {
        if (IsBusy) return; // çift tıklama iki kez yüklemesin
        if (instance == null) { atClosed(); return; }
        instance.StartCoroutine(instance.Play(atClosed));
    }

    private IEnumerator Play(Action atClosed)
    {
        IsBusy = true;
        Sfx.Play(SfxId.Aperture);
        aperture.raycastTarget = true;
        yield return Tween(1f, 0f, closeTime);
        atClosed();
        yield return null; // yeni sahnenin Awake/Start'ı kapalı ekranda bitsin
        yield return null;
        yield return Open();
    }

    private IEnumerator Open()
    {
        IsBusy = true;
        aperture.Openness = 0f;
        yield return Tween(0f, 1f, openTime);
        aperture.raycastTarget = false;
        IsBusy = false;
    }

    private IEnumerator Tween(float from, float to, float time)
    {
        for (float t = 0f; t < 1f; t += Mathf.Min(Time.unscaledDeltaTime, 0.05f) / time) // yükleme takılması animasyonu atlatmasın
        {
            aperture.Openness = Mathf.Lerp(from, to, t * t * (3f - 2f * t));
            yield return null;
        }
        aperture.Openness = to;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { instance = null; IsBusy = false; }
}

using System.Collections;
using UnityEngine;

// Vuruş durması: güçlü anlarda oyunu saniyenin çok küçük bir bölümünde yavaşlatır, darbe hissedilir.
public class HitStop : MonoBehaviour
{
    private static HitStop instance;
    private Coroutine routine;

    private void Awake() => instance = this;

    public static void Do(float seconds)
    {
        if (instance == null || !instance.isActiveAndEnabled) return;
        if (instance.routine != null) instance.StopCoroutine(instance.routine);
        instance.routine = instance.StartCoroutine(instance.Routine(seconds));
    }

    private IEnumerator Routine(float seconds)
    {
        Time.timeScale = 0.04f;
        yield return new WaitForSecondsRealtime(seconds);
        // Bu sırada oyun duraklatıldıysa zamanı biz başlatmayalım.
        bool paused = GameStateManager.Instance != null && GameStateManager.Instance.CurrentState == GameState.Paused;
        Time.timeScale = paused ? 0f : 1f;
        routine = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => instance = null;
}

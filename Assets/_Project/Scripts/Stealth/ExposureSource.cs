using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Oyuncuyu "görünür" yapan ışık kaynağı (mangal, ay ışığı, fener). LightExposure bunların toplamını hesaplar.
public class ExposureSource : MonoBehaviour
{
    public static readonly List<ExposureSource> All = new List<ExposureSource>();

    [SerializeField] private float radius = 4f;
    [SerializeField, Range(0f, 1f)] private float strength = 0.8f;
    [Tooltip("Boşsa her zaman yanık sayılır; doluysa ışık kapalıyken etkisizdir.")]
    [SerializeField] private Light2D linkedLight;

    public float Radius => radius;
    public float Strength => linkedLight != null && !linkedLight.enabled ? 0f : strength;

    private void OnEnable() => All.Add(this);
    private void OnDisable() => All.Remove(this);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => All.Clear();
}

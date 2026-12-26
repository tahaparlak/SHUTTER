using System.Collections.Generic;
using UnityEngine;

// Merkezi ses efekti çalar. PersistentSystems içinde yaşar, sahne geçişinde kesilmez.
// Kaynak havuzu kullanır; konumlu sesler uzaklığa göre kısılır ve sağ/sol kanala yerleştirilir.
// Kullanım: Sfx.Play(SfxId.Flash);  Sfx.Play(SfxId.Spikes, transform.position);
public class SfxPlayer : MonoBehaviour
{
    public static SfxPlayer Instance { get; private set; }

    [SerializeField] private SfxLibrary library;
    [SerializeField] private int voices = 16;
    [SerializeField] private float hearingDistance = 14f;
    [SerializeField] private float pitchVariation = 0.08f;

    private const float RepeatGuard = 0.04f; // aynı ses aynı anda üst üste binmesin
    private AudioSource[] pool;
    private int nextVoice;
    private Camera cam;
    private readonly Dictionary<SfxId, SfxLibrary.Entry> lookup = new Dictionary<SfxId, SfxLibrary.Entry>();
    private readonly Dictionary<SfxId, float> lastPlayed = new Dictionary<SfxId, float>();

    private void Awake()
    {
        Instance = this;
        foreach (SfxLibrary.Entry e in library.entries) lookup[e.id] = e;
        pool = new AudioSource[voices];
        for (int i = 0; i < pool.Length; i++)
        {
            pool[i] = gameObject.AddComponent<AudioSource>();
            pool[i].playOnAwake = false;
        }
    }

    private void OnDestroy() { if (Instance == this) Instance = null; }

    public void Play(SfxId id, Vector3? position, float volumeScale)
    {
        if (!lookup.TryGetValue(id, out SfxLibrary.Entry e) || e.clip == null) return;
        float volume = e.volume * volumeScale * GameSettings.SfxVolume, pan = 0f;
        if (position.HasValue)
        {
            if (cam == null) cam = Camera.main;
            if (cam != null)
            {
                Vector2 offset = position.Value - cam.transform.position;
                volume *= Mathf.Clamp01(1f - offset.magnitude / hearingDistance);
                pan = Mathf.Clamp(offset.x / hearingDistance, -0.7f, 0.7f);
            }
        }
        if (volume <= 0.01f) return;

        float now = Time.unscaledTime;
        if (lastPlayed.TryGetValue(id, out float last) && now - last < RepeatGuard) return;
        lastPlayed[id] = now;

        AudioSource source = pool[nextVoice];
        nextVoice = (nextVoice + 1) % pool.Length;
        source.clip = e.clip;
        source.volume = volume;
        source.panStereo = pan;
        source.pitch = e.randomPitch ? 1f + Random.Range(-pitchVariation, pitchVariation) : 1f;
        source.Play();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Instance = null;
}

// Kısa erişim: ses sistemi yoksa sessizce hiçbir şey yapmaz (test sahneleri bozulmaz).
public static class Sfx
{
    public static void Play(SfxId id, float volumeScale = 1f)
    {
        if (SfxPlayer.Instance != null) SfxPlayer.Instance.Play(id, null, volumeScale);
    }

    public static void Play(SfxId id, Vector3 position, float volumeScale = 1f)
    {
        if (SfxPlayer.Instance != null) SfxPlayer.Instance.Play(id, position, volumeScale);
    }
}

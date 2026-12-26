using System.Collections.Generic;
using UnityEngine;

// Merkezi ses çalar (tek örnek, sahne geçişlerinde yaşar -> "bölüm bitti" sesi kesilmez).
// Kaynak havuzu kullanır; konumlu sesler kameraya uzaklığa göre kısılır (ekran dışındaki tuzaklar bağırmasın).
// Kullanım: Sfx.Play(SfxId.Flash);  Sfx.Play(SfxId.Spikes, transform.position);
public class SfxPlayer : MonoBehaviour
{
    public static SfxPlayer Instance { get; private set; }

    [SerializeField] private SfxLibrary library;
    [SerializeField] private int voices = 12;
    [SerializeField, Range(0f, 1f)] private float masterVolume = 0.8f;
    [SerializeField] private float hearingDistance = 14f;
    [SerializeField] private float pitchVariation = 0.07f;

    private const float RepeatGuard = 0.04f; // aynı ses aynı anda üst üste binmesin

    private AudioSource[] pool;
    private AudioSource ambient;
    private int nextVoice;
    private readonly Dictionary<SfxId, SfxLibrary.Entry> lookup = new Dictionary<SfxId, SfxLibrary.Entry>();
    private readonly Dictionary<SfxId, float> lastPlayed = new Dictionary<SfxId, float>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Instance = null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // önceki bölümden gelen çalar zaten var
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (library != null && library.entries != null)
            foreach (SfxLibrary.Entry e in library.entries) lookup[e.id] = e;

        pool = new AudioSource[Mathf.Max(1, voices)];
        for (int i = 0; i < pool.Length; i++) pool[i] = CreateSource(false);

        if (library != null && library.ambientLoop != null)
        {
            ambient = CreateSource(true);
            ambient.clip = library.ambientLoop;
            ambient.volume = library.ambientVolume * masterVolume;
            ambient.Play();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Play(SfxId id, Vector3? position, float volumeScale)
    {
        if (!lookup.TryGetValue(id, out SfxLibrary.Entry e) || e.clip == null) return;

        float volume = e.volume * volumeScale * masterVolume;
        if (position.HasValue)
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                float distance = Vector2.Distance(cam.transform.position, position.Value);
                volume *= Mathf.Clamp01(1f - distance / hearingDistance);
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
        source.pitch = e.randomPitch ? 1f + Random.Range(-pitchVariation, pitchVariation) : 1f;
        source.Play();
    }

    private AudioSource CreateSource(bool loop)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 0f; // 2D; uzaklık kısmasını kendimiz yapıyoruz
        return source;
    }
}

// Kısa erişim: sahnede SfxPlayer yoksa sessizce hiçbir şey yapmaz (test sahneleri bozulmaz).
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

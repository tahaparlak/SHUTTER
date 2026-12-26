using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Fener (F): yakınken yolu aydınlatır ama oyuncuyu daha görünür yapar. Kapalıyken çok az ışık kalır.
public class Lantern : MonoBehaviour
{
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private Light2D lanternLight;   // sıcak, geniş ışık
    [SerializeField] private Light2D beamLight;      // bakış yönündeki yumuşak huzme
    [SerializeField] private Light2D eyeLight;       // fener kapalıyken göz karanlığa alışmış gibi zayıf mavi ışık

    public bool IsOn { get; private set; } = true;
    public event Action<bool> OnToggled;

    private void OnEnable() => input.OnLanternPressed += Toggle;
    private void OnDisable() => input.OnLanternPressed -= Toggle;
    private void Start() => Apply();

    public void Toggle()
    {
        if (!GameStateManager.IsPlaying) return;
        IsOn = !IsOn;
        Sfx.Play(SfxId.Lantern);
        Apply();
    }

    private void Apply()
    {
        bool dark = MuseumLighting.DarkMode;
        lanternLight.enabled = IsOn && dark;
        beamLight.enabled = IsOn && dark;
        eyeLight.enabled = dark;
        OnToggled?.Invoke(IsOn);
    }

    private void Awake() => MuseumLighting.OnChanged += HandleModeChanged;
    private void OnDestroy() => MuseumLighting.OnChanged -= HandleModeChanged;
    private void HandleModeChanged(bool dark) => Apply();
}

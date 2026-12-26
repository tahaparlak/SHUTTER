using UnityEngine;

// Ay ışığı huzmesi gibi görseller, aydınlık müze modunda anlamsız kalır; birlikte gizlenir.
public class DarkOnlyVisual : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] renderers;

    private void OnEnable()
    {
        MuseumLighting.OnChanged += Apply;
        Apply(MuseumLighting.DarkMode);
    }

    private void OnDisable() => MuseumLighting.OnChanged -= Apply;

    private void Apply(bool dark)
    {
        foreach (SpriteRenderer r in renderers) r.enabled = dark;
    }
}

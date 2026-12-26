using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Gizlilik göstergesi: göz, ne kadar aydınlıkta olduğunu; çevresindeki halka, en dikkatli düşmanın
// seni ne kadar fark ettiğini gösterir. Tehlike arttıkça ekran kenarları kızarır.
public class StealthMeter : MonoBehaviour
{
    [SerializeField] private PlayerVisibility visibility;
    [SerializeField] private Image eye;
    [SerializeField] private Sprite eyeOpen;
    [SerializeField] private Sprite eyeShut;
    [SerializeField] private Image ring;
    [SerializeField] private TMP_Text label;
    [SerializeField] private Image dangerEdge;
    [SerializeField] private Color hiddenColor = new Color(0.45f, 0.75f, 0.8f);
    [SerializeField] private Color litColor = new Color(1f, 0.86f, 0.45f);
    [SerializeField] private Color suspectColor = new Color(1f, 0.62f, 0.15f);
    [SerializeField] private Color spottedColor = new Color(1f, 0.2f, 0.12f);

    private float shownAwareness;
    private string shownLabel;

    private void Update()
    {
        float v = visibility.Visibility;
        eye.sprite = v < 0.2f ? eyeShut : eyeOpen;
        eye.color = Color.Lerp(hiddenColor, litColor, v);

        ThreatLevel worst = ThreatLevel.Calm;
        float awareness = 0f;
        foreach (EnemyBase e in EnemyBase.All)
        {
            if (e.Threat == ThreatLevel.Disabled) continue;
            if (e.Threat > worst) worst = e.Threat;
            awareness = Mathf.Max(awareness, e.Threat == ThreatLevel.Hostile ? 1f : e.Senses.Awareness);
        }
        shownAwareness = Mathf.MoveTowards(shownAwareness, awareness, Time.deltaTime * 2.5f);
        ring.fillAmount = shownAwareness;
        ring.color = Color.Lerp(suspectColor, spottedColor, shownAwareness * shownAwareness);

        string text = worst == ThreatLevel.Hostile ? "FARK EDİLDİN" : worst == ThreatLevel.Suspicious ? "ŞÜPHELENDİLER"
            : v < 0.2f ? "GÖLGEDE" : v < 0.6f ? "LOŞ" : "AYDINLIKTA";
        if (text != shownLabel) label.text = shownLabel = text;
        label.color = worst == ThreatLevel.Hostile ? spottedColor : worst == ThreatLevel.Suspicious ? suspectColor : eye.color;

        // Koyu kırmızı, ekran kenarında nabız gibi atan ışıma
        float danger = Mathf.Clamp01(MusicPlayer.Danger - 0.3f);
        dangerEdge.color = new Color(0.5f, 0.02f, 0.03f, danger * (0.2f + 0.05f * Mathf.Sin(Time.time * 5f)));
    }
}

using TMPro;
using UnityEngine;

// Kaybetme ekranı: kısa özet ve oyuncunun yaşadığı duruma uygun bir ipucu.
public class GameOverPanel : MonoBehaviour
{
    [SerializeField] private RunStats stats;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private FlashCamera flashCamera;
    [SerializeField] private TMP_Text summary;
    [SerializeField] private TMP_Text tip;

    private static readonly string[] GeneralTips =
    {
        "Görüş konileri duvarda kesilir. Köşede bekleyip konisi dönünce geç.",
        "Mangalların ve ay ışığının altında daha çabuk fark edilirsin. Gölgede kal.",
        "Para, atıldığı yere bakmaya gelen muhafızın arkasından geçmen için birebirdir.",
        "Hayaletin mermilerini flaşla havada yok edebilirsin.",
        "Horus Nöbetçisi yalnızca ona bakmadığında yürür. Gözünü ondan ayırma.",
    };

    private void OnEnable()
    {
        string endless = SceneFlow.IsEndless ? $"SALON {GameSession.EndlessDepth}   •   PUAN {TurkishText.Score(GameSession.EndlessScore)}\n" : "";
        summary.text = $"{endless}EMANET {inventory.Collected}/{inventory.Total}   •   SÜRE {TurkishText.Time(stats.Elapsed)}";
        tip.text = PickTip();
    }

    private string PickTip()
    {
        if (stats.Flashes == 0) return "Hiç flaş kullanmadın. SOL TIK muhafızları birkaç saniye sersemletir.";
        if (stats.Detections >= 4) return "Sık fark edildin. SHIFT ile sessiz yürü, F ile feneri söndür.";
        return GeneralTips[Random.Range(0, GeneralTips.Length)];
    }
}

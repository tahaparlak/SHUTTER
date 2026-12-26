using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Başarımlar ve ömür boyu istatistikler. Kilitli madalyalar soluk görünür ama koşulu okunur (hedef olsun).
public class AchievementsPanel : MonoBehaviour
{
    [SerializeField] private Image[] medals;
    [SerializeField] private TMP_Text[] titles;
    [SerializeField] private TMP_Text[] descriptions;
    [SerializeField] private TMP_Text header;
    [SerializeField] private TMP_Text statistics;
    [SerializeField] private Color lockedMedal = new Color(0.22f, 0.24f, 0.28f, 0.9f);
    [SerializeField] private Color unlockedText = new Color(1f, 0.85f, 0.5f);
    [SerializeField] private Color lockedText = new Color(0.62f, 0.6f, 0.56f);

    private void OnEnable()
    {
        int unlocked = 0;
        for (int i = 0; i < Achievements.All.Length && i < medals.Length; i++)
        {
            Achievement a = Achievements.All[i];
            bool has = Achievements.IsUnlocked(a.Id);
            if (has) unlocked++;
            medals[i].color = has ? Color.white : lockedMedal;
            titles[i].text = a.Title;
            titles[i].color = has ? unlockedText : lockedText;
            descriptions[i].text = a.Description;
        }
        header.text = $"BAŞARIMLAR  {unlocked}/{Achievements.All.Length}";

        SaveData s = SaveSystem.Data;
        statistics.text =
            $"Oynama süresi  <color=#FFD98A>{(int)(s.playTime / 60f)} dk</color>      Bitirilen bölüm  <color=#FFD98A>{s.levelsCompleted}</color>      " +
            $"Emanet  <color=#FFD98A>{s.relics}</color>      Flaş  <color=#FFD98A>{s.flashes}</color>      " +
            $"Yakalanan kare  <color=#FFD98A>{s.enemiesFlashed}</color>      Fark edilme  <color=#FFD98A>{s.timesSpotted}</color>      Ölüm  <color=#FFD98A>{s.deaths}</color>";
    }
}

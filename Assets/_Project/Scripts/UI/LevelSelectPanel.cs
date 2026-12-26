using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Bölüm ve zorluk seçimi. Kartlar kayıttaki en iyi not, puan ve süreyi gösterir; kilitli bölümler seçilemez.
public class LevelSelectPanel : MonoBehaviour
{
    [System.Serializable]
    public struct Card
    {
        public Button button;
        public TMP_Text title;
        public TMP_Text record;
        public TMP_Text rank;
        public GameObject lockIcon;
        public Image picture;
    }

    [SerializeField] private Card[] cards; // 3 bölüm + Sonsuz Gece
    [Header("Zorluk")]
    [SerializeField] private Button[] difficultyButtons;
    [SerializeField] private Image[] difficultyMarks; // seçili olanın altındaki çizgi
    [SerializeField] private TMP_Text difficultyDescription;
    [SerializeField] private Color[] rankColors;

    private void Awake()
    {
        for (int i = 0; i < cards.Length; i++)
        {
            int index = i;
            cards[i].button.onClick.AddListener(() => Play(index));
        }
        for (int i = 0; i < difficultyButtons.Length; i++)
        {
            int index = i;
            difficultyButtons[i].onClick.AddListener(() => { GameSession.DifficultyIndex = index; RefreshDifficulty(); });
        }
    }

    private void OnEnable()
    {
        RefreshDifficulty();
        SaveData save = SaveSystem.Data;
        GameConfig config = GameConfig.Instance;
        for (int i = 0; i < cards.Length; i++)
        {
            bool endless = i >= config.levels.Length;
            bool unlocked = endless || i < save.unlockedLevels;
            Card c = cards[i];
            c.title.text = endless ? config.endless.title : config.levels[i].title;
            c.button.interactable = unlocked;
            c.lockIcon.SetActive(!unlocked);
            c.picture.color = unlocked ? Color.white : new Color(0.25f, 0.25f, 0.3f);
            c.rank.text = "";
            if (endless)
                c.record.text = save.bestEndlessDepth > 0 ? $"En iyi: salon {save.bestEndlessDepth}  •  {TurkishText.Score(save.bestEndlessScore)}" : "Her gece yeni bir müze";
            else if (!unlocked) c.record.text = "Önceki bölümü bitir";
            else
            {
                LevelRecord r = save.RecordFor(i);
                bool done = r.bestRank >= 0;
                c.record.text = done ? $"{TurkishText.Score(r.bestScore)}  •  {TurkishText.Time(r.bestTime)}" : "Henüz bitirilmedi";
                if (!done) continue;
                c.rank.text = TurkishText.RankName(r.bestRank);
                c.rank.color = rankColors[r.bestRank];
            }
        }
    }

    private void RefreshDifficulty()
    {
        DifficultyProfile[] all = GameConfig.Instance.difficulties;
        int selected = Mathf.Clamp(GameSession.DifficultyIndex, 0, all.Length - 1);
        for (int i = 0; i < difficultyMarks.Length; i++)
        {
            difficultyMarks[i].enabled = i == selected;
            difficultyMarks[i].color = all[i].color;
        }
        difficultyDescription.text = all[selected].description;
    }

    private static void Play(int index)
    {
        if (index < GameConfig.Instance.levels.Length) SceneFlow.PlayLevel(index);
        else SceneFlow.PlayEndless();
    }
}

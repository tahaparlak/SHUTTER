using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Kazanma ekranı: puan kalemleri sırayla sayılır, not mührü basılır, çekilen fotoğraflar albüme dizilir.
// Tıklayınca animasyon atlanır.
public class WinPanel : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private RunStats stats;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text subtitle;
    [Header("Emanet, süre, gizlilik, can, fotoğraf")]
    [SerializeField] private TMP_Text[] rowDetails;
    [SerializeField] private TMP_Text[] rowPoints;
    [SerializeField] private TMP_Text multiplierText;
    [SerializeField] private TMP_Text totalText;
    [SerializeField] private GameObject recordBadge;
    [SerializeField] private RectTransform seal;
    [SerializeField] private TMP_Text rankText;
    [SerializeField] private Color[] rankColors; // D, C, B, A, S
    [SerializeField] private GameObject[] photoCards;
    [SerializeField] private RawImage[] photos;
    [SerializeField] private GameObject emptyAlbum;
    [SerializeField] private TMP_Text nextLabel;

    private bool skip;

    private void OnEnable()
    {
        skip = false;
        FillTexts();
        FillAlbum();
        StartCoroutine(Reveal());
    }

    public void OnPointerClick(PointerEventData e) => skip = true;

    private void FillTexts()
    {
        bool last = !SceneFlow.HasNextLevel;
        title.text = SceneFlow.IsEndless ? $"SALON {GameSession.EndlessDepth} GEÇİLDİ" : last ? "LANET KALKTI" : "EMANETLER GÜVENDE";
        subtitle.text = SceneFlow.IsEndless ? $"Toplam puan: {TurkishText.Score(GameSession.EndlessScore)}. Kapının ardında yeni bir salon var."
            : last ? "Son emanet de yerine döndü. Firavun huzura kavuştu, müze yeniden sessiz."
            : "Firavun Kapısı aralandı. Gece daha bitmedi.";
        nextLabel.text = SceneFlow.IsEndless ? "SONRAKİ SALON" : last ? "SONSUZ GECE" : "SONRAKİ BÖLÜM";

        rowDetails[0].text = $"{inventory.Collected}/{inventory.Total}";
        rowDetails[1].text = TurkishText.Time(stats.Elapsed);
        rowDetails[2].text = stats.Detections == 0 ? "hiç fark edilmedin" : $"{stats.Detections} kez fark edildin";
        rowDetails[3].text = stats.DamageTaken == 0 ? "hasar almadın" : $"{stats.DamageTaken} hasar";
        rowDetails[4].text = $"{stats.EnemiesFlashed} kare";
        multiplierText.text = $"{GameSession.Difficulty.displayName}  ×{GameSession.Difficulty.scoreMultiplier.ToString("0.0", TurkishText.Culture)}";
    }

    private void FillAlbum()
    {
        for (int i = 0; i < photoCards.Length; i++)
        {
            bool has = i < PhotoCapture.Album.Count;
            photoCards[i].SetActive(has);
            if (has) photos[i].texture = PhotoCapture.Album[i];
        }
        emptyAlbum.SetActive(PhotoCapture.Album.Count == 0);
    }

    private IEnumerator Reveal()
    {
        ScoreBreakdown s = stats.Score;
        int[] points = { s.relicPoints, s.timePoints, s.stealthPoints, s.healthPoints, s.photoPoints };
        foreach (TMP_Text t in rowPoints) t.text = "";
        totalText.text = "0";
        seal.gameObject.SetActive(false);
        recordBadge.SetActive(false);
        yield return Wait(0.35f);

        int sum = 0;
        for (int i = 0; i < points.Length; i++)
        {
            yield return CountUp(rowPoints[i], 0, points[i], 0.35f, "+");
            sum += points[i];
        }
        yield return CountUp(totalText, sum, s.total, 0.5f, "");

        rankText.text = s.rank.ToString();
        rankText.color = rankColors[(int)s.rank];
        seal.gameObject.SetActive(true);
        Sfx.Play(SfxId.Stamp);
        for (float t = 0f; t < 1f && !skip; t += Time.unscaledDeltaTime / 0.28f) // mühür yukarıdan basılır
        {
            seal.localScale = Vector3.one * Mathf.LerpUnclamped(2.6f, 1f, Ease.OutBack(t));
            seal.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-40f, -8f, Ease.OutCubic(t)));
            yield return null;
        }
        seal.localScale = Vector3.one;
        seal.localRotation = Quaternion.Euler(0f, 0f, -8f);
        recordBadge.SetActive(stats.IsNewRecord);
    }

    private IEnumerator CountUp(TMP_Text label, int from, int to, float time, string prefix)
    {
        float tick = 0f;
        for (float t = 0f; t < 1f && !skip; t += Time.unscaledDeltaTime / time)
        {
            label.text = prefix + TurkishText.Score(Mathf.RoundToInt(Mathf.Lerp(from, to, Ease.OutCubic(t))));
            tick -= Time.unscaledDeltaTime;
            if (tick <= 0f && to > from) { tick = 0.06f; Sfx.Play(SfxId.Tick, 0.5f); }
            yield return null;
        }
        label.text = prefix + TurkishText.Score(to);
    }

    private IEnumerator Wait(float seconds)
    {
        for (float t = 0f; t < seconds && !skip; t += Time.unscaledDeltaTime) yield return null;
    }
}

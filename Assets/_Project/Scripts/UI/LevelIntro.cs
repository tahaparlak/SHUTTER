using System.Collections;
using TMPro;
using UnityEngine;

// Bölüm açılışındaki başlık: numara, ad ve kısa hikâye. Oyunu durdurmaz, kendiliğinden kaybolur.
public class LevelIntro : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TMP_Text chapter;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text story;
    [SerializeField] private float holdTime = 3.4f;

    private IEnumerator Start()
    {
        GameConfig.LevelInfo info = SceneFlow.CurrentLevel;
        if (info == null) { gameObject.SetActive(false); yield break; }
        chapter.text = SceneFlow.IsEndless ? "SONSUZ GECE" : $"{SceneFlow.CurrentLevelIndex + 1}. BÖLÜM";
        title.text = SceneFlow.IsEndless ? $"SALON {GameSession.EndlessDepth}" : info.title;
        story.text = info.story;

        group.alpha = 0f;
        yield return new WaitForSeconds(0.35f);
        float spacing = title.characterSpacing;
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.8f)
        {
            group.alpha = Ease.Smooth(t);
            title.characterSpacing = Mathf.Lerp(spacing + 40f, spacing, Ease.OutCubic(t)); // harfler toplanarak gelir
            yield return null;
        }
        group.alpha = 1f;
        yield return new WaitForSeconds(holdTime);
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.7f) { group.alpha = 1f - t; yield return null; }
        gameObject.SetActive(false);
    }
}

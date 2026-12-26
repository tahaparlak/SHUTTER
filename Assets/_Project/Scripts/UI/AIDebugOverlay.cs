using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

// F1: yapay zekâyı görünür kılan sunum/hata ayıklama ekranı.
// Her düşmanın FSM durumunu, fark etme değerini ve A* yolunu canlı gösterir.
public class AIDebugOverlay : MonoBehaviour
{
    [SerializeField] private Material lineMaterial;
    [SerializeField] private PlayerVisibility playerVisibility;

    private readonly Dictionary<EnemyBase, LineRenderer> lines = new Dictionary<EnemyBase, LineRenderer>();
    private readonly StringBuilder text = new StringBuilder();
    private bool visible;
    private float fps = 60f;
    private GUIStyle style, box;
    private Camera cam;

    private void Awake() => cam = Camera.main;

    private void Update()
    {
        fps = Mathf.Lerp(fps, 1f / Mathf.Max(0.0001f, Time.unscaledDeltaTime), 0.05f);
        if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame) SetVisible(!visible);
        if (visible) DrawPaths();
    }

    public void SetVisible(bool value)
    {
        visible = value;
        foreach (LineRenderer l in lines.Values) if (l != null) l.enabled = value;
    }

    private void DrawPaths()
    {
        foreach (EnemyBase e in EnemyBase.All)
        {
            if (!lines.TryGetValue(e, out LineRenderer line)) lines[e] = line = CreateLine();
            IReadOnlyList<Vector2> path = e.Mover.CurrentPath;
            int remaining = Mathf.Max(0, path.Count - e.Mover.PathIndex);
            line.positionCount = remaining > 0 && e.Mover.IsMoving ? remaining + 1 : 0;
            if (line.positionCount == 0) continue;
            line.SetPosition(0, e.transform.position);
            for (int i = 0; i < remaining; i++) line.SetPosition(i + 1, path[e.Mover.PathIndex + i]);
        }
    }

    private LineRenderer CreateLine()
    {
        var line = new GameObject("PathLine").AddComponent<LineRenderer>();
        line.transform.SetParent(transform);
        line.sharedMaterial = lineMaterial;
        line.startWidth = line.endWidth = 0.06f;
        line.startColor = line.endColor = new Color(0.3f, 1f, 1f, 0.9f);
        line.sortingOrder = 50;
        return line;
    }

    private void OnGUI()
    {
        if (!visible || !GameStateManager.IsPlaying) return; // menü ve sonuç ekranlarını örtmesin
        float scale = Screen.height / 1080f;
        style ??= new GUIStyle(GUI.skin.label) { richText = true, wordWrap = false, alignment = TextAnchor.UpperLeft };
        box ??= new GUIStyle(GUI.skin.box);
        style.fontSize = Mathf.RoundToInt(23f * scale);

        foreach (EnemyBase e in EnemyBase.All)
        {
            Vector3 p = cam.WorldToScreenPoint(e.transform.position);
            if (p.x < 0f || p.x > Screen.width || p.y < 0f || p.y > Screen.height) continue;
            string state = e.Machine.CurrentState != null ? e.Machine.CurrentState.Name : "-";
            var r = new Rect(p.x + 26f * scale, Screen.height - p.y - 30f * scale, 400f * scale, 64f * scale);
            GUI.Box(r, GUIContent.none, box);
            GUI.Label(r, $" <b>{state}</b>\n Farkındalık {e.Senses.Awareness:0.00}  Görüyor: {(e.Senses.CanSeePlayer ? "evet" : "hayır")}", style);
        }

        text.Clear();
        text.AppendLine($" <b>YAPAY ZEKÂ GÖRÜNÜMÜ (F1)</b>   {fps:0} FPS");
        text.AppendLine($" Düşman: {EnemyBase.All.Count}    Görünürlük: {playerVisibility.Visibility:0.00}    Zorluk: {GameSession.Difficulty.displayName}");
        text.AppendLine($" Son A* aramasında açılan hücre: {AStarPathfinder.LastExpanded}");
        text.Append(" Mavi çizgi: A* yolu (ip gerdirme ile düzleştirilmiş)");
        if (SceneFlow.IsEndless) text.Append($"\n BSP tohumu: {GameSession.EndlessSeed}  derinlik: {GameSession.EndlessDepth}");
        var panel = new Rect(20f * scale, Screen.height - 355f * scale, 720f * scale, 158f * scale);
        GUI.Box(panel, GUIContent.none, box);
        GUI.Label(panel, text.ToString(), style);
    }
}

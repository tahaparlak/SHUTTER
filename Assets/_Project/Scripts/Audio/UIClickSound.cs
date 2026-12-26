using UnityEngine;
using UnityEngine.UI;

// Butona tıklama sesi ekler. (Kalıcı listener yerine bileşen: SfxPlayer bölümler arası taşınsa da çalışır.)
[RequireComponent(typeof(Button))]
public class UIClickSound : MonoBehaviour
{
    private void Awake() => GetComponent<Button>().onClick.AddListener(() => Sfx.Play(SfxId.UIClick));
}

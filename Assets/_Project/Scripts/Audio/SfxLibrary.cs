using System;
using UnityEngine;

// Ses kütüphanesi: her SfxId için bir klip ve ses seviyesi + arka plan ambiyansı.
// Değerler Inspector'dan ayarlanabilir; kod değişmeden ses değiştirilebilir.
[CreateAssetMenu(fileName = "SfxLibrary", menuName = "SHUTTER/Sfx Library")]
public class SfxLibrary : ScriptableObject
{
    [Serializable]
    public struct Entry
    {
        public SfxId id;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume;
        public bool randomPitch;   // tekrarlanan seslerde (adım, ateş) monotonluğu kırar
    }

    public Entry[] entries;
    public AudioClip ambientLoop;
    [Range(0f, 1f)] public float ambientVolume = 0.25f;
}

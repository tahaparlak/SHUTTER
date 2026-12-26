using System;
using UnityEngine;

// Ses kütüphanesi: her SfxId için bir klip ve ses seviyesi + ambiyans ve müzikler.
// Değerler Inspector'dan ayarlanır; kod değişmeden ses değiştirilebilir.
[CreateAssetMenu(fileName = "SfxLibrary", menuName = "SHUTTER/Sfx Library")]
public class SfxLibrary : ScriptableObject
{
    [Serializable]
    public struct Entry
    {
        public SfxId id;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume;
        public bool randomPitch; // tekrarlanan seslerde (adım, ateş) monotonluğu kırar
    }

    public Entry[] entries;

    [Header("Döngüler")]
    public AudioClip ambientLoop;
    public AudioClip menuMusic;
    public AudioClip exploreMusic; // keşif katmanı
    public AudioClip chaseMusic;   // aynı tempo ve uzunlukta kovalamaca katmanı; üstüne biner
}

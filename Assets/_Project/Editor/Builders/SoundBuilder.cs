using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static Synth;

// Bütün ses efektlerini sentezler ve SfxLibrary asset'ini doldurur. Menü: SHUTTER > 3 - Sesleri Yeniden Üret.
public static class SoundBuilder
{
    // Kütüphane doluysa yeniden sentezlemeden verir
    public static SfxLibrary Library()
    {
        var library = Kit.Asset<SfxLibrary>("Audio/SfxLibrary");
        bool complete = library.menuMusic != null && library.entries != null && library.entries.Length == System.Enum.GetValues(typeof(SfxId)).Length;
        return complete ? library : CreateAll();
    }

    [MenuItem("SHUTTER/3 - Sesleri Yeniden Üret")]
    public static SfxLibrary CreateAll()
    {
        var entries = new List<SfxLibrary.Entry>();
        void Add(SfxId id, float volume, float[] data, bool randomPitch = false) =>
            entries.Add(new SfxLibrary.Entry { id = id, clip = Save("sfx_" + id, false, data), volume = volume, randomPitch = randomPitch });

        // Oyuncu
        Add(SfxId.Flash, 0.8f, Flash());
        Add(SfxId.FlashEmpty, 0.5f, FlashEmpty());
        Add(SfxId.Photo, 0.35f, Photo());
        Add(SfxId.Lantern, 0.45f, Lantern());
        Add(SfxId.Footstep, 0.2f, Footstep(), true);
        Add(SfxId.PlayerHurt, 0.8f, PlayerHurt(), true);
        Add(SfxId.PlayerDeath, 0.8f, PlayerDeath());
        Add(SfxId.Heartbeat, 0.7f, Heartbeat());
        Add(SfxId.CoinThrow, 0.4f, CoinThrow(), true);
        Add(SfxId.CoinLand, 0.65f, CoinLand(), true);
        // Toplananlar
        Add(SfxId.RelicCollect, 0.75f, RelicCollect());
        Add(SfxId.OilCollect, 0.5f, OilCollect());
        Add(SfxId.HealthCollect, 0.6f, HealthCollect());
        Add(SfxId.CoinCollect, 0.55f, CoinCollect());
        // Düşmanlar
        Add(SfxId.GuardHuh, 0.5f, GuardHuh(), true);
        Add(SfxId.GuardAlert, 0.65f, GuardAlert());
        Add(SfxId.GuardSwing, 0.6f, GuardSwing(), true);
        Add(SfxId.GuardStunned, 0.5f, Stunned(), true);
        Add(SfxId.WispAlert, 0.5f, WispAlert());
        Add(SfxId.WispShoot, 0.5f, WispShoot(), true);
        Add(SfxId.WispFlee, 0.5f, WispFlee(), true);
        Add(SfxId.ProjectileImpact, 0.45f, Impact(), true);
        Add(SfxId.SentinelWake, 0.7f, SentinelWake(), true);
        Add(SfxId.SentinelFreeze, 0.55f, SentinelFreeze(), true);
        Add(SfxId.SentinelSmash, 0.8f, SentinelSmash(), true);
        // Müze
        Add(SfxId.DoorOpen, 0.75f, DoorOpen());
        Add(SfxId.Spikes, 0.4f, Spikes(), true);
        Add(SfxId.ExitUnlocked, 0.7f, ExitUnlocked());
        // Sonuç ve arayüz
        Add(SfxId.LevelComplete, 0.7f, LevelComplete());
        Add(SfxId.Win, 0.7f, Win());
        Add(SfxId.GameOver, 0.75f, GameOver());
        Add(SfxId.Achievement, 0.6f, Achievement());
        Add(SfxId.Stamp, 0.8f, Stamp());
        Add(SfxId.Tick, 0.3f, Tick());
        Add(SfxId.UIClick, 0.45f, UIClick());
        Add(SfxId.UIHover, 0.16f, UIHover());
        Add(SfxId.UIBack, 0.4f, UIBack());
        Add(SfxId.Aperture, 0.4f, Aperture());

        var library = Kit.Asset<SfxLibrary>("Audio/SfxLibrary");
        library.entries = entries.ToArray();
        library.ambientLoop = MusicBuilder.Ambient();
        library.menuMusic = MusicBuilder.Menu();
        library.exploreMusic = MusicBuilder.Explore();
        library.chaseMusic = MusicBuilder.Chase();
        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssets();
        return library;
    }

    // ================================================================ Oyuncu
    // Deklanşör tıkı + magnezyum patlaması + dolan kondansatörün tiz ıslığı
    private static float[] Flash()
    {
        float[] b = Buffer(0.9f);
        Noise(b, 0f, 0.02f, 1f, 0.0005f, 0.005f, 9000f, 900f, 1);
        Noise(b, 0.012f, 0.4f, 1.1f, 0.001f, 0.07f, 11000f, 300f, 2);
        Drum(b, 0.012f, 220f, 60f, 0.9f, 0.05f, 0f);
        Tone(b, 0.08f, 0.75f, 5200f, 9200f, Wave.Sine, 0.07f, 0.1f, 0.35f);
        return Reverb(b, 0.35f, 0.7f);
    }

    private static float[] FlashEmpty()
    {
        float[] b = Buffer(0.22f);
        foreach (float s in new[] { 0f, 0.09f })
        {
            Noise(b, s, 0.03f, 0.8f, 0.0005f, 0.006f, 5000f, 700f, 3);
            Tone(b, s, 0.05f, 240f, 190f, Wave.Triangle, 0.5f, 0.001f, 0.018f);
        }
        return b;
    }

    // Film ileri sarma: dişli tıkırtısı + kâğıdın çıkışı
    private static float[] Photo()
    {
        float[] b = Buffer(0.55f);
        for (int i = 0; i < 9; i++) Noise(b, i * 0.032f, 0.02f, 0.5f, 0.0005f, 0.004f, 7000f, 1500f, 10 + i);
        Noise(b, 0.28f, 0.24f, 0.5f, 0.05f, 0.09f, 5000f, 1200f, 30);
        return b;
    }

    private static float[] Lantern()
    {
        float[] b = Buffer(0.5f);
        Noise(b, 0f, 0.03f, 0.7f, 0.0005f, 0.008f, 8000f, 2000f, 4);
        Noise(b, 0.05f, 0.42f, 0.9f, 0.05f, 0.13f, 1600f, 120f, 5);
        Tone(b, 0.05f, 0.3f, 90f, 150f, Wave.Sine, 0.4f, 0.04f, 0.1f);
        return b;
    }

    private static float[] Footstep()
    {
        float[] b = Buffer(0.12f);
        Noise(b, 0f, 0.09f, 0.9f, 0.002f, 0.02f, 900f, 90f, 6);
        Noise(b, 0.018f, 0.05f, 0.25f, 0.002f, 0.012f, 4000f, 1200f, 7); // kum taneleri
        Tone(b, 0f, 0.07f, 105f, 70f, Wave.Sine, 0.5f, 0.001f, 0.022f);
        return Reverb(b, 0.15f, 0.25f);
    }

    private static float[] PlayerHurt()
    {
        float[] b = Buffer(0.4f);
        Drum(b, 0f, 190f, 52f, 1f, 0.07f, 0.8f, 8);
        Noise(b, 0f, 0.2f, 0.5f, 0.001f, 0.05f, 2600f, 200f, 9);
        Bell(b, 0f, 410f, 0.3f, 0.14f, 0.06f); // zırha çarpan mızrak
        return Reverb(b, 0.2f, 0.4f);
    }

    private static float[] PlayerDeath()
    {
        float[] b = Buffer(1.6f);
        Drum(b, 0f, 160f, 40f, 1f, 0.16f, 0.6f, 11);
        Tone(b, 0.05f, 1.4f, 220f, 55f, Wave.Triangle, 0.5f, 0.03f, 0.55f, 5f, 0.02f);
        Tone(b, 0.05f, 1.4f, 233f, 58f, Wave.Triangle, 0.3f, 0.03f, 0.55f, 5f, 0.02f); // yarım ses üstü: gerilim
        Drum(b, 0.55f, 110f, 45f, 0.8f, 0.09f, 0.3f, 12);
        return Reverb(b, 0.5f, 1.4f);
    }

    private static float[] Heartbeat()
    {
        float[] b = Buffer(0.55f);
        Drum(b, 0f, 78f, 40f, 1f, 0.06f, 0f);
        Drum(b, 0.2f, 66f, 36f, 0.7f, 0.07f, 0f);
        return b;
    }

    private static float[] CoinThrow()
    {
        float[] b = Buffer(0.35f);
        Noise(b, 0f, 0.22f, 0.7f, 0.05f, 0.06f, 3500f, 600f, 13);
        Bell(b, 0.01f, 2900f, 0.3f, 0.25f, 0.06f);
        return b;
    }

    // Zıplaya zıplaya duran para
    private static float[] CoinLand()
    {
        float[] b = Buffer(0.8f);
        float[] times = { 0f, 0.16f, 0.27f, 0.34f, 0.385f }, amps = { 1f, 0.6f, 0.38f, 0.22f, 0.14f };
        for (int i = 0; i < times.Length; i++) Bell(b, times[i], 2350f + i * 60f, 0.35f, amps[i], 0.07f);
        return Reverb(b, 0.45f, 1.1f);
    }

    // ================================================================ Toplananlar
    private static float[] RelicCollect()
    {
        float[] b = Buffer(1.3f);
        float[] notes = { 587.33f, 739.99f, 880f, 1174.66f }; // Re, Fa#, La, Re
        for (int i = 0; i < notes.Length; i++)
        {
            Bell(b, i * 0.085f, notes[i], 1f, 0.55f, 0.3f);
            Pluck(b, i * 0.085f, notes[i], 0.9f, 0.5f, 0.8f, 20 + i);
        }
        return Reverb(b, 0.5f, 1.5f);
    }

    private static float[] OilCollect()
    {
        float[] b = Buffer(0.5f);
        for (int i = 0; i < 4; i++) Tone(b, i * 0.07f, 0.11f, 260f + i * 70f, 520f + i * 120f, Wave.Sine, 0.6f, 0.01f, 0.035f); // lıkırtı
        Bell(b, 0.3f, 880f, 0.2f, 0.25f, 0.08f);
        return b;
    }

    private static float[] HealthCollect()
    {
        float[] b = Buffer(1f);
        float[] notes = { 293.66f, 369.99f, 440f, 587.33f };
        for (int i = 0; i < notes.Length; i++) Tone(b, i * 0.09f, 0.7f, notes[i], notes[i], Wave.Triangle, 0.4f, 0.03f, 0.25f, 5f, 0.004f);
        return Reverb(b, 0.4f, 1f);
    }

    private static float[] CoinCollect()
    {
        float[] b = Buffer(0.5f);
        float[] times = { 0f, 0.05f, 0.09f, 0.16f };
        for (int i = 0; i < times.Length; i++) Bell(b, times[i], 2100f + i % 2 * 420f + i * 90f, 0.35f, 0.5f, 0.09f);
        return b;
    }

    // ================================================================ Düşmanlar
    // Boğuk homurtu: testere dişi + iki kademeli perde
    private static float[] GuardHuh()
    {
        float[] b = Buffer(0.5f);
        Tone(b, 0f, 0.18f, 92f, 88f, Wave.Saw, 0.6f, 0.02f, 0.09f, 26f, 0.05f);
        Tone(b, 0.17f, 0.28f, 104f, 138f, Wave.Saw, 0.7f, 0.02f, 0.12f, 26f, 0.05f);
        return Reverb(LowPass(b, 750f), 0.3f, 0.5f);
    }

    // Savaş borusu: beşli aralıkta iki nota
    private static float[] GuardAlert()
    {
        float[] b = Buffer(0.95f);
        foreach (float detune in new[] { 0.995f, 1f, 1.006f })
        {
            Tone(b, 0f, 0.24f, 146.83f * detune, 146.83f * detune, Wave.Saw, 0.4f, 0.02f, 0.3f);
            Tone(b, 0.2f, 0.72f, 220f * detune, 220f * detune, Wave.Saw, 0.5f, 0.03f, 0.35f, 5.5f, 0.008f);
        }
        Drum(b, 0f, 130f, 48f, 0.9f, 0.08f, 0.3f, 14);
        return Reverb(LowPass(b, 1700f), 0.4f, 1f);
    }

    private static float[] GuardSwing()
    {
        float[] b = Buffer(0.35f);
        Noise(b, 0f, 0.26f, 1f, 0.09f, 0.05f, 2600f, 350f, 15);
        Bell(b, 0.1f, 1450f, 0.2f, 0.12f, 0.05f);
        return b;
    }

    private static float[] Stunned()
    {
        float[] b = Buffer(0.8f);
        Tone(b, 0f, 0.7f, 1050f, 620f, Wave.Sine, 0.45f, 0.01f, 0.28f, 11f, 0.06f);
        Tone(b, 0f, 0.7f, 1575f, 930f, Wave.Sine, 0.2f, 0.01f, 0.28f, 11f, 0.06f);
        Tone(b, 0f, 0.3f, 120f, 70f, Wave.Saw, 0.25f, 0.01f, 0.1f);
        return Reverb(b, 0.3f, 0.6f);
    }

    private static float[] WispAlert()
    {
        float[] b = Buffer(1f);
        foreach (float f in new[] { 440f, 466.16f, 659.25f }) Tone(b, 0f, 0.9f, f, f * 1.5f, Wave.Sine, 0.35f, 0.25f, 0.3f, 7f, 0.02f);
        Noise(b, 0f, 0.8f, 0.4f, 0.25f, 0.2f, 2600f, 900f, 16);
        return Reverb(b, 0.7f, 1.4f);
    }

    private static float[] WispShoot()
    {
        float[] b = Buffer(0.35f);
        Tone(b, 0f, 0.26f, 1500f, 260f, Wave.Sine, 0.7f, 0.003f, 0.09f);
        Tone(b, 0f, 0.26f, 1130f, 200f, Wave.Triangle, 0.35f, 0.003f, 0.09f);
        Noise(b, 0f, 0.2f, 0.35f, 0.002f, 0.05f, 6000f, 1500f, 17);
        return Reverb(b, 0.35f, 0.5f);
    }

    private static float[] WispFlee()
    {
        float[] b = Buffer(0.7f);
        Tone(b, 0f, 0.6f, 980f, 330f, Wave.Sine, 0.45f, 0.03f, 0.22f, 8f, 0.05f);
        Tone(b, 0f, 0.6f, 1040f, 350f, Wave.Sine, 0.3f, 0.03f, 0.22f, 8f, 0.05f);
        Noise(b, 0f, 0.55f, 0.6f, 0.06f, 0.16f, 1800f, 300f, 18);
        return Reverb(b, 0.6f, 1f);
    }

    private static float[] Impact()
    {
        float[] b = Buffer(0.2f);
        Noise(b, 0f, 0.12f, 0.9f, 0.0005f, 0.025f, 7000f, 500f, 19);
        Tone(b, 0f, 0.12f, 700f, 180f, Wave.Sine, 0.6f, 0.001f, 0.035f);
        return Reverb(b, 0.25f, 0.35f);
    }

    // Taş heykel canlanıyor: çatlak sesleri + derin hırıltı
    private static float[] SentinelWake()
    {
        float[] b = Buffer(1f);
        for (int i = 0; i < 6; i++) Noise(b, i * 0.055f + i % 2 * 0.02f, 0.06f, 0.8f, 0.0005f, 0.012f, 3500f - i * 300f, 250f, 21 + i);
        Noise(b, 0f, 0.8f, 0.8f, 0.1f, 0.28f, 420f, 50f, 28);
        Tone(b, 0.1f, 0.8f, 62f, 74f, Wave.Saw, 0.35f, 0.12f, 0.3f, 17f, 0.05f);
        return Reverb(LowPass(b, 3200f), 0.4f, 1f);
    }

    // Taşa dönüşme: kısa sürtünme ve kilitlenen blok
    private static float[] SentinelFreeze()
    {
        float[] b = Buffer(0.45f);
        Noise(b, 0f, 0.16f, 0.7f, 0.03f, 0.06f, 1200f, 150f, 29);
        Drum(b, 0.12f, 150f, 62f, 1f, 0.045f, 0.9f, 30);
        return Reverb(b, 0.35f, 0.7f);
    }

    private static float[] SentinelSmash()
    {
        float[] b = Buffer(0.9f);
        Drum(b, 0f, 120f, 34f, 1.2f, 0.13f, 1f, 31);
        Noise(b, 0f, 0.7f, 0.8f, 0.001f, 0.16f, 900f, 60f, 32);
        for (int i = 0; i < 5; i++) Noise(b, 0.12f + i * 0.06f, 0.05f, 0.3f, 0.001f, 0.012f, 2500f, 500f, 33 + i); // dökülen taşlar
        return Reverb(b, 0.45f, 1.2f);
    }

    // ================================================================ Müze
    private static float[] DoorOpen()
    {
        float[] b = Buffer(1.3f);
        Bell(b, 0f, 880f, 0.9f, 0.3f, 0.25f); // mühür çözülür
        Noise(b, 0.08f, 1f, 1f, 0.15f, 0.7f, 520f, 45f, 40);
        for (int i = 0; i < 14; i++) Noise(b, 0.1f + i * 0.062f, 0.04f, 0.35f, 0.002f, 0.012f, 1500f, 200f, 41 + i); // taşın takıla takıla kayması
        Drum(b, 1.02f, 105f, 40f, 1.2f, 0.09f, 0.6f, 60);
        return Reverb(b, 0.4f, 1.2f);
    }

    private static float[] Spikes()
    {
        float[] b = Buffer(0.45f);
        Noise(b, 0f, 0.07f, 0.8f, 0.0005f, 0.018f, 9000f, 1800f, 61);
        Bell(b, 0f, 1870f, 0.4f, 0.4f, 0.09f);
        Bell(b, 0.012f, 2490f, 0.35f, 0.25f, 0.07f);
        return Reverb(b, 0.25f, 0.5f);
    }

    private static float[] ExitUnlocked()
    {
        float[] b = Buffer(2f);
        Drum(b, 0f, 95f, 38f, 0.9f, 0.18f, 0.2f, 62);
        float[] chord = { 293.66f, 440f, 587.33f, 739.99f, 880f };
        for (int i = 0; i < chord.Length; i++) Bell(b, 0.06f + i * 0.07f, chord[i], 1.8f, 0.5f, 0.6f);
        return Reverb(b, 0.55f, 1.8f);
    }

    // ================================================================ Sonuç ve arayüz
    private static float[] LevelComplete()
    {
        float[] b = Buffer(1.6f);
        float[] run = { 587.33f, 739.99f, 880f };
        for (int i = 0; i < run.Length; i++) Pluck(b, i * 0.11f, run[i], 0.8f, 0.8f, 0.8f, 70 + i);
        foreach (float f in new[] { 587.33f, 880f, 1174.66f, 1479.98f }) Bell(b, 0.36f, f, 1.2f, 0.35f, 0.4f);
        return Reverb(b, 0.45f, 1.4f);
    }

    private static float[] Win()
    {
        float[] b = Buffer(3f);
        float[] melody = { 440f, 587.33f, 739.99f, 880f, 783.99f, 880f, 1174.66f };
        float[] times = { 0f, 0.16f, 0.32f, 0.48f, 0.72f, 0.88f, 1.04f };
        for (int i = 0; i < melody.Length; i++)
        {
            Pluck(b, times[i], melody[i], 1.2f, 0.7f, 0.85f, 80 + i);
            Tone(b, times[i], 0.5f, melody[i] * 0.5f, melody[i] * 0.5f, Wave.Triangle, 0.3f, 0.02f, 0.2f);
        }
        foreach (float f in new[] { 146.83f, 293.66f, 440f, 587.33f, 739.99f }) Tone(b, 1.04f, 1.8f, f, f, Wave.Triangle, 0.28f, 0.04f, 0.7f, 5f, 0.003f);
        Drum(b, 0f, 120f, 50f, 0.8f, 0.1f, 0.3f, 88);
        Drum(b, 1.04f, 120f, 45f, 1f, 0.16f, 0.4f, 89);
        return Reverb(b, 0.45f, 1.6f);
    }

    private static float[] GameOver()
    {
        float[] b = Buffer(2.6f);
        float[] notes = { 440f, 392f, 369.99f, 311.13f, 293.66f }; // inen Hicaz cümlesi
        for (int i = 0; i < notes.Length; i++) Pluck(b, i * 0.26f, notes[i], 1.6f, 0.9f, 0.55f, 90 + i);
        Drum(b, 1.04f, 90f, 34f, 1.1f, 0.25f, 0.2f, 95);
        Tone(b, 1.04f, 1.5f, 73.42f, 73.42f, Wave.Triangle, 0.5f, 0.05f, 0.6f);
        return Reverb(b, 0.6f, 1.8f);
    }

    private static float[] Achievement()
    {
        float[] b = Buffer(1.4f);
        float[] notes = { 880f, 1108.73f, 1318.51f, 1760f };
        for (int i = 0; i < notes.Length; i++) Bell(b, i * 0.075f, notes[i], 1.1f, 0.5f, 0.35f);
        return Reverb(b, 0.4f, 1.2f);
    }

    // Balmumu mührün basılması
    private static float[] Stamp()
    {
        float[] b = Buffer(0.5f);
        Drum(b, 0f, 145f, 46f, 1.2f, 0.07f, 1f, 96);
        Noise(b, 0f, 0.1f, 0.5f, 0.001f, 0.03f, 1400f, 150f, 97);
        return Reverb(b, 0.35f, 0.7f);
    }

    private static float[] Tick()
    {
        float[] b = Buffer(0.05f);
        Noise(b, 0f, 0.03f, 0.6f, 0.0005f, 0.004f, 6000f, 1500f, 98);
        Tone(b, 0f, 0.04f, 1650f, 1500f, Wave.Sine, 0.6f, 0.001f, 0.009f);
        return b;
    }

    private static float[] UIClick()
    {
        float[] b = Buffer(0.22f);
        Noise(b, 0f, 0.02f, 0.7f, 0.0005f, 0.004f, 7000f, 1200f, 99);
        Pluck(b, 0f, 440f, 0.2f, 0.9f, 0.8f, 100);
        return b;
    }

    private static float[] UIHover()
    {
        float[] b = Buffer(0.07f);
        Tone(b, 0f, 0.06f, 990f, 1050f, Wave.Sine, 0.6f, 0.004f, 0.015f);
        return b;
    }

    private static float[] UIBack()
    {
        float[] b = Buffer(0.25f);
        Noise(b, 0f, 0.02f, 0.5f, 0.0005f, 0.004f, 5000f, 900f, 101);
        Pluck(b, 0f, 293.66f, 0.22f, 0.9f, 0.7f, 102);
        return b;
    }

    // Diyafram bıçaklarının kayması
    private static float[] Aperture()
    {
        float[] b = Buffer(0.4f);
        Noise(b, 0f, 0.3f, 0.8f, 0.12f, 0.06f, 7500f, 1800f, 103);
        for (int i = 0; i < 6; i++) Noise(b, 0.03f + i * 0.035f, 0.02f, 0.4f, 0.0005f, 0.004f, 9000f, 2500f, 104 + i);
        Bell(b, 0.24f, 1900f, 0.15f, 0.15f, 0.03f);
        return b;
    }

    private static float[] LowPass(float[] b, float hz)
    {
        float a = 1f - Mathf.Exp(-2f * Mathf.PI * hz / Rate), y1 = 0f, y2 = 0f;
        for (int i = 0; i < b.Length; i++) { y1 += a * (b[i] - y1); y2 += a * (y1 - y2); b[i] = y2; }
        return b;
    }
}

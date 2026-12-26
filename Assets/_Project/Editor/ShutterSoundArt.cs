using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// EDİTÖR OTOMASYONU: Tüm ses efektlerini dalga formları + gürültüden sentezler (harici dosya gerekmez),
// 16-bit mono WAV olarak Assets/_Project/Audio'ya yazar ve bir SfxLibrary asset'i oluşturur.
public static class ShutterSoundArt
{
    private const string Folder = "Assets/_Project/Audio";
    private const int Rate = 44100;

    private enum Wave { Sine, Square, Saw, Triangle }

    public static SfxLibrary CreateAll()
    {
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/_Project", "Audio");

        var entries = new List<SfxLibrary.Entry>();
        void Add(SfxId id, float[] data, float volume, bool randomPitch = false) =>
            entries.Add(new SfxLibrary.Entry { id = id, clip = Save("sfx_" + id, data), volume = volume, randomPitch = randomPitch });

        Add(SfxId.Flash, Flash(), 0.75f);
        Add(SfxId.FlashEmpty, FlashEmpty(), 0.5f);
        Add(SfxId.RelicCollect, RelicCollect(), 0.7f);
        Add(SfxId.BatteryCollect, BatteryCollect(), 0.55f);
        Add(SfxId.PlayerHurt, PlayerHurt(), 0.8f, true);
        Add(SfxId.PlayerDeath, PlayerDeath(), 0.75f);
        Add(SfxId.Footstep, Footstep(), 0.22f, true);
        Add(SfxId.GuardAlert, GuardAlert(), 0.6f);
        Add(SfxId.GuardSwing, GuardSwing(), 0.6f, true);
        Add(SfxId.GuardStunned, Stunned(), 0.5f, true);
        Add(SfxId.WispAlert, WispAlert(), 0.5f);
        Add(SfxId.WispShoot, WispShoot(), 0.45f, true);
        Add(SfxId.WispFlee, WispFlee(), 0.45f, true);
        Add(SfxId.ProjectileImpact, Impact(), 0.45f, true);
        Add(SfxId.DoorOpen, DoorOpen(), 0.75f);
        Add(SfxId.Spikes, Spikes(), 0.35f, true);
        Add(SfxId.ExitUnlocked, ExitUnlocked(), 0.6f);
        Add(SfxId.LevelComplete, LevelComplete(), 0.7f);
        Add(SfxId.Win, Win(), 0.7f);
        Add(SfxId.GameOver, GameOver(), 0.7f);
        Add(SfxId.UIClick, UIClick(), 0.4f);

        string path = Folder + "/SfxLibrary.asset";
        AssetDatabase.DeleteAsset(path);
        var library = ScriptableObject.CreateInstance<SfxLibrary>();
        library.entries = entries.ToArray();
        library.ambientLoop = Save("amb_tomb", Ambient());
        library.ambientVolume = 0.22f;
        AssetDatabase.CreateAsset(library, path);
        AssetDatabase.SaveAssets();
        return AssetDatabase.LoadAssetAtPath<SfxLibrary>(path);
    }

    // ================================================================ SES TASARIMLARI

    // Fotoğraf makinesi: deklanşör tıkı + parlak yükselen flaş + kondansatör vızıltısı
    private static float[] Flash()
    {
        float[] b = Buffer(0.45f);
        Noise(b, 0f, 0.03f, 1f, 0.001f, 0.008f, 8000f, 0f, 1);
        Tone(b, 0.01f, 0.35f, 1800f, 4200f, Wave.Sine, 0.5f, 0.003f, 0.08f);
        Tone(b, 0f, 0.4f, 5200f, 5400f, Wave.Sine, 0.12f, 0.002f, 0.15f);
        Noise(b, 0.01f, 0.3f, 0.35f, 0.002f, 0.06f, 12000f, 3000f, 2);
        return b;
    }

    // Şarj yok: iki boğuk "tık"
    private static float[] FlashEmpty()
    {
        float[] b = Buffer(0.16f);
        Tone(b, 0f, 0.05f, 220f, 220f, Wave.Square, 0.35f, 0.002f, 0.03f);
        Tone(b, 0.08f, 0.05f, 180f, 180f, Wave.Square, 0.35f, 0.002f, 0.03f);
        return b;
    }

    // Kutsal emanet: parıltılı yükselen arpej
    private static float[] RelicCollect()
    {
        float[] b = Buffer(0.8f);
        float[] notes = { 1046.5f, 1318.5f, 1568f, 2093f };
        for (int i = 0; i < notes.Length; i++)
        {
            float s = i * 0.07f;
            Tone(b, s, 0.5f, notes[i], notes[i], Wave.Sine, 0.5f, 0.003f, 0.18f);
            Tone(b, s, 0.5f, notes[i] * 2f, notes[i] * 2f, Wave.Sine, 0.12f, 0.003f, 0.12f);
        }
        return b;
    }

    // Pil: yükselen elektrik vızıltısı
    private static float[] BatteryCollect()
    {
        float[] b = Buffer(0.3f);
        Tone(b, 0f, 0.22f, 300f, 1200f, Wave.Square, 0.2f, 0.005f, 0.12f);
        Tone(b, 0f, 0.22f, 302f, 1210f, Wave.Saw, 0.2f, 0.005f, 0.12f);
        Noise(b, 0f, 0.1f, 0.15f, 0.002f, 0.05f, 6000f, 0f, 3);
        return b;
    }

    // Hasar: tok darbe + kısa hırıltı
    private static float[] PlayerHurt()
    {
        float[] b = Buffer(0.3f);
        Tone(b, 0f, 0.25f, 200f, 70f, Wave.Sine, 0.9f, 0.002f, 0.09f);
        Noise(b, 0f, 0.12f, 0.5f, 0.001f, 0.04f, 2500f, 0f, 4);
        Tone(b, 0f, 0.12f, 420f, 300f, Wave.Square, 0.15f, 0.002f, 0.05f);
        return b;
    }

    // Ölüm: titreyen, düşen ton
    private static float[] PlayerDeath()
    {
        float[] b = Buffer(1.1f);
        Tone(b, 0f, 1f, 440f, 55f, Wave.Saw, 0.4f, 0.01f, 0.45f, 7f, 0.03f);
        Tone(b, 0f, 1f, 445f, 56f, Wave.Square, 0.12f, 0.01f, 0.45f, 7f, 0.03f);
        return b;
    }

    // Taş zeminde yumuşak adım
    private static float[] Footstep()
    {
        float[] b = Buffer(0.07f);
        Noise(b, 0f, 0.06f, 0.8f, 0.002f, 0.02f, 700f, 80f, 5);
        Tone(b, 0f, 0.05f, 110f, 80f, Wave.Sine, 0.4f, 0.001f, 0.02f);
        return b;
    }

    // Muhafız fark etti: kısa tiz uyarı + alçak boru homurtusu
    private static float[] GuardAlert()
    {
        float[] b = Buffer(0.6f);
        Tone(b, 0f, 0.2f, 880f, 880f, Wave.Square, 0.13f, 0.002f, 0.07f);
        Tone(b, 0.09f, 0.22f, 1175f, 1175f, Wave.Square, 0.13f, 0.002f, 0.08f);
        Tone(b, 0.05f, 0.5f, 98f, 98f, Wave.Saw, 0.45f, 0.03f, 0.22f, 5f, 0.02f);
        Tone(b, 0.05f, 0.5f, 147f, 147f, Wave.Saw, 0.3f, 0.03f, 0.22f, 5f, 0.02f);
        return b;
    }

    // Mızrak savurma: hava hışırtısı + tok vuruş
    private static float[] GuardSwing()
    {
        float[] b = Buffer(0.3f);
        Noise(b, 0f, 0.22f, 0.8f, 0.06f, 0.07f, 1800f, 300f, 6);
        Tone(b, 0.1f, 0.12f, 160f, 90f, Wave.Sine, 0.6f, 0.002f, 0.05f);
        return b;
    }

    // Sersemleme: titreyen, inen "baş dönmesi" tonu
    private static float[] Stunned()
    {
        float[] b = Buffer(0.65f);
        Tone(b, 0f, 0.6f, 1200f, 700f, Wave.Sine, 0.4f, 0.005f, 0.3f, 14f, 0.08f);
        Tone(b, 0f, 0.6f, 1800f, 1050f, Wave.Sine, 0.2f, 0.005f, 0.3f, 14f, 0.08f);
        return b;
    }

    // Hayalet fark etti: ürkütücü yükselen vibrato
    private static float[] WispAlert()
    {
        float[] b = Buffer(0.65f);
        Tone(b, 0f, 0.6f, 500f, 900f, Wave.Sine, 0.5f, 0.05f, 0.3f, 9f, 0.04f);
        Tone(b, 0f, 0.6f, 753f, 1352f, Wave.Sine, 0.25f, 0.05f, 0.3f, 9f, 0.04f);
        return b;
    }

    // Hayalet mermisi: "pew"
    private static float[] WispShoot()
    {
        float[] b = Buffer(0.22f);
        Tone(b, 0f, 0.2f, 1600f, 300f, Wave.Sine, 0.6f, 0.002f, 0.08f);
        Tone(b, 0f, 0.2f, 1610f, 305f, Wave.Square, 0.1f, 0.002f, 0.08f);
        return b;
    }

    // Hayalet kaçış: inen hışırtılı uğultu
    private static float[] WispFlee()
    {
        float[] b = Buffer(0.45f);
        Tone(b, 0f, 0.4f, 900f, 350f, Wave.Sine, 0.4f, 0.03f, 0.18f, 6f, 0.05f);
        Noise(b, 0f, 0.4f, 0.25f, 0.05f, 0.15f, 1200f, 200f, 7);
        return b;
    }

    // Mermi çarpması
    private static float[] Impact()
    {
        float[] b = Buffer(0.12f);
        Noise(b, 0f, 0.08f, 0.7f, 0.001f, 0.025f, 5000f, 0f, 8);
        Tone(b, 0f, 0.1f, 260f, 120f, Wave.Sine, 0.5f, 0.001f, 0.04f);
        return b;
    }

    // Taş kapı: sürtünme gürültüsü + alçak gümbürtü + son "tak" + hafif çan
    private static float[] DoorOpen()
    {
        float[] b = Buffer(1.05f);
        Noise(b, 0f, 0.9f, 0.7f, 0.08f, 0.5f, 600f, 60f, 9);
        Tone(b, 0f, 0.9f, 62f, 55f, Wave.Saw, 0.25f, 0.08f, 0.5f);
        Tone(b, 0.75f, 0.25f, 120f, 70f, Wave.Sine, 0.6f, 0.002f, 0.07f);
        Tone(b, 0.05f, 0.6f, 1568f, 1568f, Wave.Sine, 0.1f, 0.003f, 0.2f);
        return b;
    }

    // Diken tuzağı: metalik "şing"
    private static float[] Spikes()
    {
        float[] b = Buffer(0.32f);
        Noise(b, 0f, 0.06f, 0.6f, 0.001f, 0.02f, 9000f, 2000f, 10);
        Tone(b, 0f, 0.3f, 2400f, 2350f, Wave.Sine, 0.25f, 0.001f, 0.08f);
        Tone(b, 0f, 0.3f, 3700f, 3650f, Wave.Sine, 0.15f, 0.001f, 0.08f);
        return b;
    }

    // Çıkış açıldı: yavaş sönen çan akoru
    private static float[] ExitUnlocked()
    {
        float[] b = Buffer(1.4f);
        float[] chord = { 523.25f, 659.25f, 783.99f, 1046.5f };
        for (int i = 0; i < chord.Length; i++)
        {
            Tone(b, i * 0.03f, 1.3f, chord[i], chord[i], Wave.Sine, 0.3f, 0.01f, 0.5f);
            Tone(b, i * 0.03f, 1.3f, chord[i] * 2f, chord[i] * 2f, Wave.Triangle, 0.06f, 0.01f, 0.3f);
        }
        return b;
    }

    // Bölüm tamam: kısa fanfar
    private static float[] LevelComplete()
    {
        float[] b = Buffer(1.25f);
        float[] run = { 523.25f, 659.25f, 783.99f };
        for (int i = 0; i < run.Length; i++) Note(b, i * 0.11f, 0.2f, run[i], 0.35f, 0.12f);
        foreach (float f in new[] { 1046.5f, 1318.5f, 1568f }) Note(b, 0.36f, 0.85f, f, 0.25f, 0.35f);
        return b;
    }

    // Oyun kazanıldı: daha uzun fanfar
    private static float[] Win()
    {
        float[] b = Buffer(1.9f);
        float[] run = { 392f, 523.25f, 659.25f, 783.99f, 1046.5f };
        for (int i = 0; i < run.Length; i++) Note(b, i * 0.12f, 0.22f, run[i], 0.35f, 0.12f);
        foreach (float f in new[] { 523.25f, 659.25f, 783.99f, 1046.5f }) Note(b, 0.62f, 1.2f, f, 0.22f, 0.5f);
        return b;
    }

    // Oyun bitti: inen hüzünlü melodi
    private static float[] GameOver()
    {
        float[] b = Buffer(1.7f);
        float[] notes = { 392f, 349.23f, 311.13f, 261.63f };
        for (int i = 0; i < notes.Length; i++)
        {
            bool last = i == notes.Length - 1;
            Note(b, i * 0.22f, last ? 1f : 0.3f, notes[i], 0.4f, last ? 0.45f : 0.15f);
        }
        return b;
    }

    private static float[] UIClick()
    {
        float[] b = Buffer(0.04f);
        Tone(b, 0f, 0.03f, 1500f, 1400f, Wave.Square, 0.3f, 0.001f, 0.01f);
        return b;
    }

    // Mezar ambiyansı (8 sn, kesintisiz döngü): alçak drone + yavaş nefes alan rüzgâr
    private static float[] Ambient()
    {
        const float seconds = 8f;
        int length = (int)(seconds * Rate);
        int fade = Rate / 2;
        float[] b = new float[length];

        // Rüzgâr: biraz uzun üret, sonunu başına harmanla -> döngü dikişi duyulmaz
        float[] wind = new float[length + fade];
        var rng = new System.Random(42);
        float lp = 0f, a = OnePole(500f);
        for (int i = 0; i < wind.Length; i++)
        {
            lp += a * ((float)(rng.NextDouble() * 2.0 - 1.0) - lp);
            wind[i] = lp;
        }
        for (int i = 0; i < fade; i++)
        {
            float k = i / (float)fade;
            wind[i] = wind[i] * k + wind[length + i] * (1f - k);
        }

        // Frekanslar 8 sn'de tam tur atacak şekilde seçildi (55*8, 82.5*8, 0.125*8 tam sayı)
        for (int i = 0; i < length; i++)
        {
            float t = i / (float)Rate;
            float tau = Mathf.PI * 2f;
            float drone = 0.35f * Mathf.Sin(tau * 55f * t) * (0.75f + 0.25f * Mathf.Sin(tau * 0.25f * t))
                        + 0.2f * Mathf.Sin(tau * 82.5f * t) * (0.75f + 0.25f * Mathf.Sin(tau * 0.125f * t + 1f))
                        + 0.08f * Mathf.Sin(tau * 110f * t);
            float breath = 0.6f + 0.4f * Mathf.Sin(tau * 0.125f * t);
            b[i] = drone + wind[i] * 2.5f * breath;
        }
        return b;
    }

    // ================================================================ SENTEZ YARDIMCILARI

    private static float[] Buffer(float seconds) => new float[Mathf.CeilToInt(seconds * Rate)];

    // Yumuşak "çalgı" notası: üçgen + biraz kare
    private static void Note(float[] b, float start, float duration, float freq, float amp, float decay)
    {
        Tone(b, start, duration, freq, freq, Wave.Triangle, amp, 0.005f, decay);
        Tone(b, start, duration, freq, freq, Wave.Square, amp * 0.15f, 0.005f, decay);
    }

    // Frekansı f0'dan f1'e üstel kayan, atak + üstel sönümlü ton (isteğe bağlı vibrato)
    private static void Tone(float[] b, float start, float duration, float f0, float f1, Wave wave, float amp,
        float attack, float decay, float vibratoHz = 0f, float vibratoDepth = 0f)
    {
        int s0 = (int)(start * Rate), n = (int)(duration * Rate);
        double phase = 0;
        for (int i = 0; i < n; i++)
        {
            int idx = s0 + i;
            if (idx >= b.Length) break;
            float t = i / (float)Rate;
            float k = t / duration;
            float f = f0 * Mathf.Pow(f1 / f0, k);
            if (vibratoHz > 0f) f *= 1f + vibratoDepth * Mathf.Sin(2f * Mathf.PI * vibratoHz * t);
            phase += 2.0 * Mathf.PI * f / Rate;
            b[idx] += amp * Envelope(t, i, n, attack, decay) * Osc(wave, phase);
        }
    }

    // Filtreli beyaz gürültü (alçak geçiren + isteğe bağlı yüksek geçiren)
    private static void Noise(float[] b, float start, float duration, float amp, float attack, float decay,
        float lowpassHz, float highpassHz, int seed)
    {
        var rng = new System.Random(seed);
        int s0 = (int)(start * Rate), n = (int)(duration * Rate);
        float lp = 0f, hpLow = 0f;
        float aLp = OnePole(lowpassHz), aHp = highpassHz > 0f ? OnePole(highpassHz) : 0f;
        for (int i = 0; i < n; i++)
        {
            int idx = s0 + i;
            if (idx >= b.Length) break;
            float x = (float)(rng.NextDouble() * 2.0 - 1.0);
            lp += aLp * (x - lp);
            float y = lp;
            if (aHp > 0f)
            {
                hpLow += aHp * (y - hpLow);
                y -= hpLow;
            }
            float t = i / (float)Rate;
            b[idx] += amp * Envelope(t, i, n, attack, decay) * y;
        }
    }

    private static float Envelope(float t, int i, int n, float attack, float decay)
    {
        float env = attack > 0f && t < attack ? t / attack : Mathf.Exp(-(t - attack) / Mathf.Max(decay, 0.0001f));
        float tail = Mathf.Clamp01((n - i) / (0.004f * Rate)); // sonda tık sesi olmasın
        return env * tail;
    }

    private static float Osc(Wave wave, double phase)
    {
        double cycle = phase / (2.0 * Mathf.PI);
        double frac = cycle - System.Math.Floor(cycle);
        switch (wave)
        {
            case Wave.Square: return frac < 0.5 ? 1f : -1f;
            case Wave.Saw: return (float)(2.0 * frac - 1.0);
            case Wave.Triangle: return (float)(frac < 0.5 ? 4.0 * frac - 1.0 : 3.0 - 4.0 * frac);
            default: return (float)System.Math.Sin(phase);
        }
    }

    private static float OnePole(float cutoffHz) => 1f - Mathf.Exp(-2f * Mathf.PI * cutoffHz / Rate);

    // Normalize edip 16-bit mono WAV yazar ve AudioClip olarak içe aktarır.
    private static AudioClip Save(string name, float[] data)
    {
        float peak = 0f;
        foreach (float s in data) peak = Mathf.Max(peak, Mathf.Abs(s));
        float gain = peak > 0f ? 0.9f / peak : 1f;

        string path = $"{Folder}/{name}.wav";
        using (var stream = new FileStream(Path.GetFullPath(path), FileMode.Create))
        using (var w = new BinaryWriter(stream))
        {
            int bytes = data.Length * 2;
            w.Write(Encoding.ASCII.GetBytes("RIFF"));
            w.Write(36 + bytes);
            w.Write(Encoding.ASCII.GetBytes("WAVE"));
            w.Write(Encoding.ASCII.GetBytes("fmt "));
            w.Write(16);
            w.Write((short)1);      // PCM
            w.Write((short)1);      // mono
            w.Write(Rate);
            w.Write(Rate * 2);      // byte rate
            w.Write((short)2);      // block align
            w.Write((short)16);     // bit derinliği
            w.Write(Encoding.ASCII.GetBytes("data"));
            w.Write(bytes);
            foreach (float s in data)
                w.Write((short)Mathf.Clamp(Mathf.RoundToInt(s * gain * 32767f), -32768, 32767));
        }

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }
}

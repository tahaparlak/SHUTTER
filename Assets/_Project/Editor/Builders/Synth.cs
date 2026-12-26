using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Ses sentezinin temel taşları. Her "enstrüman" bir float dizisi (dalga) üretir; hiçbir hazır kayıt kullanılmaz.
//   Tone  : salınıcı + zarf          Noise : filtrelenmiş gürültü (rüzgâr, sürtünme, darbe)
//   Pluck : Karplus-Strong tel       Bell  : armonik olmayan kısmi sesler (çan, para)
//   Drum  : frekansı düşen sinüs     Reverb: Schroeder yankısı (taş salon hissi)
public static class Synth
{
    public const int Rate = 32000;
    private const string Folder = Kit.Root + "/Audio";
    public enum Wave { Sine, Square, Saw, Triangle }

    public static float[] Buffer(float seconds) => new float[Mathf.CeilToInt(seconds * Rate)];
    private static float OnePole(float hz) => 1f - Mathf.Exp(-2f * Mathf.PI * hz / Rate); // tek kutuplu alçak geçiren katsayısı

    // Frekansı f0'dan f1'e üstel kayan ton (isteğe bağlı titreşim)
    public static void Tone(float[] b, float start, float duration, float f0, float f1, Wave wave, float amp,
        float attack, float decay, float vibratoHz = 0f, float vibratoDepth = 0f)
    {
        int s0 = (int)(start * Rate), n = (int)(duration * Rate);
        double phase = 0;
        for (int i = 0; i < n && s0 + i < b.Length; i++)
        {
            float t = i / (float)Rate;
            float f = f0 * Mathf.Pow(f1 / f0, t / duration);
            if (vibratoHz > 0f) f *= 1f + vibratoDepth * Mathf.Sin(2f * Mathf.PI * vibratoHz * t);
            phase += f / Rate;
            b[s0 + i] += amp * Envelope(t, i, n, attack, decay) * Osc(wave, phase);
        }
    }

    public static void Noise(float[] b, float start, float duration, float amp, float attack, float decay, float lowpassHz, float highpassHz, int seed)
    {
        var rng = new System.Random(seed);
        int s0 = (int)(start * Rate), n = (int)(duration * Rate);
        float lp = 0f, low = 0f, aLp = OnePole(lowpassHz), aHp = highpassHz > 0f ? OnePole(highpassHz) : 0f;
        for (int i = 0; i < n && s0 + i < b.Length; i++)
        {
            lp += aLp * ((float)(rng.NextDouble() * 2.0 - 1.0) - lp);
            low += aHp * (lp - low);
            b[s0 + i] += amp * Envelope(i / (float)Rate, i, n, attack, decay) * (lp - low);
        }
    }


    // Karplus-Strong: gürültüyle doldurulan gecikme hattı her turda yumuşatılır -> çekilen tel (ud/arp) sesi.
    // Gecikme tam sayı olmadığında nota akortsuz çıkar; bu yüzden iki örnek arasında doğrusal ara değer alınır.
    public static void Pluck(float[] b, float start, float freq, float duration, float amp, float brightness, int seed = 1)
    {
        float delay = Rate / freq - 0.5f; // yumuşatma süzgeci yarım örnek geciktirir
        int whole = (int)delay, s0 = (int)(start * Rate), n = (int)(duration * Rate);
        float fraction = delay - whole, lp = 0f, mean = 0f, previous = 0f;
        var y = new float[n + whole + 2]; // ilk whole+2 örnek: telin çekildiği andaki rastgele şekli
        var rng = new System.Random(seed);
        for (int i = 0; i < whole + 2; i++)
        {
            lp += Mathf.Clamp01(brightness) * ((float)(rng.NextDouble() * 2.0 - 1.0) - lp);
            y[i] = lp;
            mean += lp / (whole + 2);
        }
        for (int i = 0; i < whole + 2; i++) y[i] -= mean;
        float damping = Mathf.Pow(0.001f, delay / (duration * Rate)); // süre sonunda -60 dB
        for (int i = 0; i < n; i++)
        {
            int k = i + whole + 2;
            float delayed = (1f - fraction) * y[k - whole] + fraction * y[k - whole - 1];
            y[k] = damping * 0.5f * (delayed + previous);
            previous = delayed;
            if (s0 + i < b.Length) b[s0 + i] += amp * y[k] * Mathf.Clamp01(i / 24f) * Mathf.Clamp01((n - i) / (0.02f * Rate));
        }
    }

    private static readonly float[] BellRatios = { 1f, 2.01f, 2.76f, 4.07f, 5.4f }, BellAmps = { 1f, 0.55f, 0.4f, 0.25f, 0.14f };
    public static void Bell(float[] b, float start, float freq, float duration, float amp, float decay)
    {
        for (int i = 0; i < BellRatios.Length; i++)
            if (freq * BellRatios[i] < Rate * 0.45f)
                Tone(b, start, duration, freq * BellRatios[i], freq * BellRatios[i], Wave.Sine, amp * BellAmps[i], 0.002f, decay / (1f + i * 0.7f));
    }

    public static void Drum(float[] b, float start, float from, float to, float amp, float decay, float click, int seed = 3)
    {
        Tone(b, start, decay * 6f, from, to, Wave.Sine, amp, 0.001f, decay);
        if (click > 0f) Noise(b, start, 0.05f, click, 0.0005f, 0.012f, 6000f, 400f, seed);
    }

    // Nefesli (ney): sinüs + zayıf armonikler + nefes gürültüsü; titreşim notanın ortasında başlar
    public static float[] Flute(float freq, float duration, int seed)
    {
        float[] b = Buffer(duration + 0.25f);
        var rng = new System.Random(seed);
        double phase = 0;
        float breath = 0f, a = OnePole(freq * 2.5f);
        for (int i = 0; i < b.Length; i++)
        {
            float t = i / (float)Rate;
            float env = Mathf.Clamp01(t / 0.12f) * Mathf.Clamp01((duration + 0.2f - t) / 0.25f);
            float vibrato = 0.006f * Mathf.Clamp01((t - 0.35f) * 2f) * Mathf.Sin(2f * Mathf.PI * 5.1f * t);
            phase += freq * (1f + vibrato - 0.018f * Mathf.Exp(-t * 18f)) / Rate; // notaya alttan girer
            breath += a * ((float)(rng.NextDouble() * 2.0 - 1.0) - breath);
            float p = (float)(phase % 1.0) * 2f * Mathf.PI;
            b[i] = env * env * (Mathf.Sin(p) + 0.22f * Mathf.Sin(2f * p) + 0.12f * Mathf.Sin(3f * p) + breath * (0.35f + 0.5f * Mathf.Exp(-t * 9f)));
        }
        return b;
    }

    // Yaylı dokusu: hafif akortsuz üç testere dişi, alçak geçiren süzgeçle yumuşatılır
    public static float[] Strings(float freq, float duration, float attack, float release, float cutoff)
    {
        float[] b = Buffer(duration + release);
        float[] detune = { 0.9965f, 1f, 1.0042f };
        double[] phase = { 0.1, 0.45, 0.8 };
        float lp1 = 0f, lp2 = 0f;
        for (int i = 0; i < b.Length; i++)
        {
            float t = i / (float)Rate, x = 0f;
            for (int k = 0; k < 3; k++) { phase[k] += freq * detune[k] / Rate; x += (float)(2.0 * (phase[k] % 1.0) - 1.0); }
            float a = OnePole(cutoff * (1f + 0.25f * Mathf.Sin(2f * Mathf.PI * 0.13f * t)));
            lp1 += a * (x / 3f - lp1);
            lp2 += a * (lp1 - lp2);
            b[i] = lp2 * Mathf.Clamp01(t / attack) * Mathf.Clamp01((duration + release - t) / release);
        }
        return b;
    }

    // Schroeder yankısı: paralel 4 tarak + seri 2 tüm-geçiren süzgeç
    public static float[] Reverb(float[] dry, float mix, float tail, int spread = 0)
    {
        var output = new float[dry.Length + Mathf.CeilToInt(tail * Rate)];
        var wet = new float[output.Length];
        int[] combs = { 951, 1033, 1093, 1153 };
        foreach (int size in combs)
        {
            int length = size + spread;
            var line = new float[length];
            float feedback = Mathf.Pow(0.001f, length / (tail * Rate)), damp = 0f;
            for (int i = 0; i < output.Length; i++)
            {
                float value = line[i % length];
                damp += 0.55f * (value - damp); // taş yüzey tizleri emer
                line[i % length] = (i < dry.Length ? dry[i] : 0f) + damp * feedback;
                wet[i] += value * 0.25f;
            }
        }
        foreach (int size in new[] { 163, 53 })
        {
            int length = size + spread / 3;
            var line = new float[length];
            for (int i = 0; i < wet.Length; i++)
            {
                float delayed = line[i % length], x = wet[i] + delayed * -0.5f;
                line[i % length] = x;
                wet[i] = delayed + x * 0.5f;
            }
        }
        for (int i = 0; i < output.Length; i++) output[i] = (i < dry.Length ? dry[i] : 0f) + wet[i] * mix;
        return output;
    }

    private static float Envelope(float t, int i, int n, float attack, float decay)
    {
        float env = t < attack ? t / attack : Mathf.Exp(-(t - attack) / Mathf.Max(decay, 0.0001f));
        return env * Mathf.Clamp01((n - i) / (0.004f * Rate)); // sonda tık sesi olmasın
    }

    private static float Osc(Wave wave, double phase)
    {
        double f = phase - Math.Floor(phase);
        switch (wave)
        {
            case Wave.Square: return f < 0.5 ? 1f : -1f;
            case Wave.Saw: return (float)(2.0 * f - 1.0);
            case Wave.Triangle: return (float)(f < 0.5 ? 4.0 * f - 1.0 : 3.0 - 4.0 * f);
            default: return (float)Math.Sin(f * 2.0 * Math.PI);
        }
    }

    // ================================================================ Dosyaya yazma
    // Tek kanal: efekt; iki kanal (sol, sağ): müzik ve ambiyans. Tepe değeri eşitlenip 16-bit WAV yazılır.
    public static AudioClip Save(string name, bool music, params float[][] channels)
    {
        float peak = 0.0001f;
        foreach (float[] c in channels) foreach (float s in c) peak = Mathf.Max(peak, Mathf.Abs(s));
        float gain = (music ? 0.82f : 0.9f) / peak;

        Kit.EnsureFolder(Folder);
        string path = $"{Folder}/{name}.wav";
        int frames = channels[0].Length, bytes = frames * channels.Length * 2;
        using (var w = new BinaryWriter(new FileStream(Path.GetFullPath(path), FileMode.Create)))
        {
            w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + bytes); w.Write(Encoding.ASCII.GetBytes("WAVEfmt ")); w.Write(16);
            w.Write((short)1); w.Write((short)channels.Length); w.Write(Rate); w.Write(Rate * channels.Length * 2);
            w.Write((short)(channels.Length * 2)); w.Write((short)16); w.Write(Encoding.ASCII.GetBytes("data")); w.Write(bytes);
            for (int i = 0; i < frames; i++)
                foreach (float[] c in channels) w.Write((short)Mathf.RoundToInt(c[i] * gain * 32767f));
        }
        AssetDatabase.ImportAsset(path);
        var importer = (AudioImporter)AssetImporter.GetAtPath(path);
        AudioImporterSampleSettings settings = importer.defaultSampleSettings;
        // Uzun parçalar sıkıştırılmış tutulur (bellek), kısa efektler açılmış (gecikmesiz)
        settings.loadType = music ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
        settings.compressionFormat = music ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM;
        settings.quality = 0.6f;
        importer.defaultSampleSettings = settings;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }
}

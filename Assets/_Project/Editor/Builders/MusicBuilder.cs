using System;
using UnityEngine;

// Oyunun özgün müziği: Re üzerinde Hicaz makamı (Re Mi♭ Fa# Sol La Si♭ Do).
// Keşif ve kovalamaca parçaları aynı tempo ve uzunluktadır; oyunda üst üste çalınır,
// tehlike arttıkça kovalamaca katmanının sesi açılır (uyarlanabilir müzik).
public static class MusicBuilder
{
    private const float LevelBpm = 96f, MenuBpm = 72f;
    private static readonly int[] Hijaz = { 0, 1, 4, 5, 7, 8, 10 };

    // derece: 0 = Re3; 7 = Re4; -7 = Re2
    private static float Pitch(int degree)
    {
        int octave = Mathf.FloorToInt(degree / 7f);
        int semitone = 50 + octave * 12 + Hijaz[degree - octave * 7];
        return 440f * Mathf.Pow(2f, (semitone - 69) / 12f);
    }

    // Döngüsel iki kanallı kayıt: sona taşan sesler başa sarılır, böylece döngü dikişi duyulmaz.
    private class Track
    {
        public readonly float[] Left, Right;
        private readonly float beat;
        public Track(float beats, float bpm)
        {
            beat = 60f / bpm;
            Left = new float[Mathf.RoundToInt(beats * beat * Synth.Rate)];
            Right = new float[Left.Length];
        }

        public void Add(float atBeat, float[] voice, float gain, float pan = 0f)
        {
            int start = (int)(atBeat * beat * Synth.Rate);
            float l = gain * Mathf.Sqrt(0.5f * (1f - pan)), r = gain * Mathf.Sqrt(0.5f * (1f + pan));
            for (int i = 0; i < voice.Length; i++)
            {
                int k = (start + i) % Left.Length;
                Left[k] += voice[i] * l;
                Right[k] += voice[i] * r;
            }
        }

        public float Seconds(float beats) => beats * beat;

        public AudioClip Save(string name, float reverb, float tail) => Synth.Save(name, true, Wet(Left, reverb, tail, 0), Wet(Right, reverb, tail, 23));

        // Yankının kuyruğu da başa sarılır; hafif doyum tepe noktalarını yumuşatır.
        private static float[] Wet(float[] dry, float mix, float tail, int spread)
        {
            float[] full = Synth.Reverb(dry, mix, tail, spread);
            var output = new float[dry.Length];
            for (int i = 0; i < full.Length; i++) output[i % dry.Length] += full[i];
            for (int i = 0; i < output.Length; i++) output[i] = (float)Math.Tanh(output[i] * 1.1f);
            return output;
        }
    }

    // ================================================================ Enstrümanlar
    private static void Oud(Track t, float at, int degree, float gain, float pan = -0.2f, float beats = 3f)
    {
        float[] b = Synth.Buffer(t.Seconds(beats) + 0.1f);
        Synth.Pluck(b, 0f, Pitch(degree), t.Seconds(beats), 1f, 0.42f, 7 + degree * 13 + (int)(at * 4f));
        Synth.Pluck(b, 0.004f, Pitch(degree) * 1.003f, t.Seconds(beats), 0.7f, 0.42f, 9 + degree); // çift tel
        t.Add(at, b, gain, pan);
    }

    private static void Ney(Track t, float at, int degree, float beats, float gain, float pan = 0.25f) =>
        t.Add(at, Synth.Flute(Pitch(degree), t.Seconds(beats), 31 + (int)at), gain, pan);

    private static void Pad(Track t, float at, float beats, float gain, float cutoff, params int[] degrees)
    {
        for (int i = 0; i < degrees.Length; i++)
            t.Add(at, Synth.Strings(Pitch(degrees[i]), t.Seconds(beats), 1.1f, 1.6f, cutoff), gain, (i % 2 == 0 ? -1f : 1f) * 0.35f * i / degrees.Length);
    }

    private static void Hit(Track t, float at, float from, float to, float decay, float click, float gain, float pan = 0f)
    {
        float[] b = Synth.Buffer(decay * 6f + 0.06f);
        Synth.Drum(b, 0f, from, to, 1f, decay, click, 50 + (int)(at * 8f));
        t.Add(at, b, gain, pan);
    }

    private static void Doum(Track t, float at, float gain) => Hit(t, at, 125f, 58f, 0.1f, 0.25f, gain);                 // darbukanın kalın vuruşu
    private static void Tek(Track t, float at, float gain, float pan = 0.3f) => Hit(t, at, 620f, 420f, 0.022f, 1f, gain, pan); // kenar vuruşu

    // ================================================================ Keşif (16 ölçü)
    public static AudioClip Explore()
    {
        var t = new Track(64f, LevelBpm);
        // Pes dem sesi ve ağır akorlar
        for (int bar = 0; bar < 16; bar += 4) Pad(t, bar * 4f, 16f, 0.25f, 260f, -7, -3);
        Pad(t, 0f, 22f, 0.12f, 700f, 0, 4);
        Pad(t, 24f, 7f, 0.13f, 700f, -1, 1, 3);
        Pad(t, 32f, 7f, 0.13f, 750f, 1, 3, 5);
        Pad(t, 40f, 7f, 0.13f, 750f, 0, 2, 4);
        Pad(t, 48f, 7f, 0.13f, 700f, 0, 3, 5);
        Pad(t, 56f, 7f, 0.13f, 700f, 0, 2, 4);

        // Seyrek ud cümleleri: (vuruş, derece)
        (float, int)[] oud =
        {
            (0f, 0), (1.5f, 4), (2f, 5), (3f, 4), (4f, 3), (5f, 2), (5.5f, 1), (6f, 0), (10f, 7), (10.5f, 6), (11f, 5), (12f, 4), (14.5f, 3), (15f, 4),
            (16f, 7), (17.5f, 8), (18f, 7), (19f, 6), (20f, 5), (21f, 4), (21.5f, 3), (22f, 2), (26f, -3), (26.5f, 0), (27f, 1), (28f, 2), (29.5f, 1), (30f, 0),
            (48f, 0), (48.5f, 2), (49f, 3), (50f, 4), (52f, 6), (52.5f, 5), (53f, 4), (54f, 3), (56f, 2), (56.5f, 3), (57f, 2), (58f, 1), (60f, 0), (62f, -3)
        };
        foreach ((float at, int degree) in oud) Oud(t, at, degree, 0.42f);

        // Orta bölümde ney sözü devralır
        (float, int, float)[] ney = { (32f, 11, 3f), (35f, 12, 1f), (36f, 11, 2f), (38f, 10, 2f), (40f, 9, 3f), (43f, 8, 1f), (44f, 7, 3.6f) };
        foreach ((float at, int degree, float beats) in ney) Ney(t, at, degree, beats, 0.13f);

        for (int bar = 0; bar < 16; bar++)
        {
            Doum(t, bar * 4f, 0.34f);
            if (bar % 2 == 1) { Tek(t, bar * 4f + 2.5f, 0.05f); Tek(t, bar * 4f + 3.5f, 0.035f, -0.3f); }
        }
        return t.Save("mus_explore", 0.42f, 2.2f);
    }

    // ================================================================ Kovalamaca katmanı (keşifle eş uzunlukta)
    public static AudioClip Chase()
    {
        var t = new Track(64f, LevelBpm);
        int[] ostinato = { 0, 0, 99, 0, 1, 0, 99, -1 }; // sekizlikler; 99 = es
        for (int bar = 0; bar < 16; bar++)
        {
            float s = bar * 4f;
            int root = bar == 6 || bar == 7 ? -1 : bar == 8 || bar == 9 ? 1 : bar == 12 || bar == 13 ? 3 : 0; // keşfin akorlarını izler
            for (int i = 0; i < 8; i++)
            {
                if (ostinato[i] == 99) continue;
                float[] b = Synth.Strings(Pitch(root + ostinato[i] - 7), t.Seconds(0.3f), 0.008f, 0.07f, 900f);
                t.Add(s + i * 0.5f, b, i == 0 ? 0.85f : 0.62f);
            }
            // Maksum usulü: düm tek . tek düm . tek .
            Doum(t, s, 0.6f); Tek(t, s + 0.5f, 0.24f); Tek(t, s + 1.5f, 0.26f); Doum(t, s + 2f, 0.5f); Tek(t, s + 3f, 0.28f);
            for (int i = 0; i < 16; i++) // on altılık zil hışırtısı
            {
                float[] b = Synth.Buffer(0.05f);
                Synth.Noise(b, 0f, 0.045f, 1f, 0.001f, i % 4 == 0 ? 0.016f : 0.008f, 9000f, 4500f, 200 + i);
                t.Add(s + i * 0.25f, b, i % 4 == 2 ? 0.12f : 0.07f, i % 2 == 0 ? 0.5f : -0.5f);
            }
            if (bar % 4 == 3) for (int i = 0; i < 6; i++) Tek(t, s + 2.5f + i * 0.25f, 0.12f + i * 0.03f, i % 2 == 0 ? 0.4f : -0.4f); // geçiş atağı
            if (bar % 2 == 0) Hit(t, s, 82f, 36f, 0.2f, 0.1f, 0.7f); // büyük davul

            // Gerilimli yaylılar: yarım ses aralıkla sürtünen kısa çekişler
            if (bar % 8 >= 4)
                foreach (float offbeat in new[] { 0.75f, 1.75f, 2.75f, 3.25f, 3.75f })
                    foreach (int d in new[] { 7, 8 }) t.Add(s + offbeat, Synth.Strings(Pitch(root + d), t.Seconds(0.16f), 0.006f, 0.05f, 2400f), 0.2f, d == 7 ? -0.4f : 0.4f);
        }
        return t.Save("mus_chase", 0.2f, 1f);
    }

    // ================================================================ Ana menü (12 ölçü)
    public static AudioClip Menu()
    {
        var t = new Track(48f, MenuBpm);
        int[][] chords = { new[] { -7, -3, 0, 2 }, new[] { -6, -2, 1, 3 }, new[] { -8, -4, -1, 1 }, new[] { -7, -3, 0, 2 }, new[] { -4, 0, 3, 5 }, new[] { -6, -2, 1, 3 } };
        for (int c = 0; c < chords.Length; c++)
        {
            Pad(t, c * 8f, 7.5f, 0.2f, 620f, chords[c]);
            // Ud arpeji: 1-3-2-4 dizilimi
            int[] order = { 0, 2, 1, 3, 2, 3, 1, 2 };
            for (int i = 0; i < 16; i++) Oud(t, c * 8f + i * 0.5f, chords[c][order[i % 8]] + (i >= 8 ? 7 : 0), i % 8 == 0 ? 0.3f : 0.19f, i % 2 == 0 ? -0.35f : 0.35f, 2f);
            Doum(t, c * 8f, 0.4f);
            Doum(t, c * 8f + 5f, 0.2f);
        }
        (float, int, float)[] ney =
        {
            (8f, 12, 3f), (11f, 11, 1f), (12f, 10, 3f), (15f, 9, 1f), (16f, 10, 2f), (18f, 8, 2f), (20f, 8, 1.5f), (21.5f, 6, 2.2f),
            (24f, 7, 3.6f), (28f, 9, 1f), (29f, 10, 1f), (30f, 11, 2f), (32f, 12, 3f), (35f, 13, 1f), (36f, 14, 3.6f),
            (40f, 13, 1f), (41f, 12, 1f), (42f, 10, 2f), (44f, 11, 2f), (46f, 9, 1f), (47f, 8, 1f)
        };
        foreach ((float at, int degree, float beats) in ney) Ney(t, at, degree, beats, 0.17f, 0.15f);
        foreach (float at in new[] { 4f, 19f, 27f, 39.5f })
        {
            float[] b = Synth.Buffer(2f);
            Synth.Bell(b, 0f, Pitch(at > 20f ? 21 : 18), 1.9f, 1f, 0.6f);
            t.Add(at, b, 0.045f, 0.6f);
        }
        return t.Save("mus_menu", 0.45f, 2.4f);
    }

    // ================================================================ Mezar ambiyansı (16 sn): rüzgâr, uğultu, uzak damlalar
    public static AudioClip Ambient()
    {
        var t = new Track(16f, 60f);
        for (int side = 0; side < 2; side++)
        {
            float[] wind = Synth.Buffer(20f);
            Synth.Noise(wind, 0f, 20f, 1f, 4f, 1000f, 380f, 40f, 300 + side);
            for (int i = 0; i < wind.Length; i++)
            {
                float s = i / (float)Synth.Rate;
                wind[i] *= Mathf.Clamp01((20f - s) / 4f) * (0.65f + 0.35f * Mathf.Sin(2f * Mathf.PI * s / 8f + side * 2f)); // uçlar üst üste biner: dikişsiz
            }
            t.Add(0f, wind, 1.5f, side == 0 ? -0.8f : 0.8f);
        }
        float[] drone = Synth.Buffer(16f);
        for (int i = 0; i < drone.Length; i++) // frekanslar 16 sn'de tam tur atar
        {
            float s = i / (float)Synth.Rate * 2f * Mathf.PI;
            drone[i] = Mathf.Sin(73.5f * s) * (0.7f + 0.3f * Mathf.Sin(0.125f * s)) + 0.5f * Mathf.Sin(110.25f * s) * (0.6f + 0.4f * Mathf.Sin(0.1875f * s));
        }
        t.Add(0f, drone, 0.09f);
        foreach ((float at, float freq, float pan) in new[] { (3.2f, 1320f, -0.6f), (3.55f, 1240f, -0.6f), (9.7f, 1510f, 0.7f), (13.4f, 1180f, 0.2f) })
        {
            float[] drop = Synth.Buffer(0.2f);
            Synth.Tone(drop, 0f, 0.15f, freq * 0.8f, freq * 1.3f, Synth.Wave.Sine, 1f, 0.004f, 0.03f);
            t.Add(at, drop, 0.17f, pan);
        }
        return t.Save("amb_tomb", 0.6f, 2.5f);
    }
}

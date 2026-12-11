using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using Zmeika.Data;


namespace Zmeika.Audio
{
    /// <summary>Простой менеджер звуков: генерирует WAV-сигналы на лету.</summary>
    public class SoundManager
    {
        private readonly SaveData _data;

        /// <summary>Создаёт менеджер звука.</summary>
        /// <param name="data">Данные сохранения с настройками.</param>
        public SoundManager(SaveData data) => _data = data;

        private bool Enabled => _data.Settings.SoundEnabled;
        private double Volume => Math.Max(0, Math.Min(1, _data.Settings.Volume));

        /// <summary>Звук поедания обычной еды.</summary>
        public void PlayEat() => PlayTones(new[] { 660, 880 }, 90);

        /// <summary>Звук подбора бонуса.</summary>
        public void PlayBonus() => PlayTones(new[] { 880, 1200 }, 140);

        /// <summary>Звук поворота.</summary>
        public void PlayTurn() => PlayTones(new[] { 440 }, 30);

        /// <summary>Звук портала.</summary>
        public void PlayPortal() => PlayTones(new[] { 1000, 1400, 1000 }, 60);

        /// <summary>Звук столкновения.</summary>
        public void PlayCrash() => PlayTones(new[] { 220, 140, 90 }, 220);

        /// <summary>Звук победы.</summary>
        public void PlayWin() => PlayTones(new[] { 660, 880, 1100, 1320 }, 150);

        /// <summary>Запускает фоновую мелодию в цикле.</summary>
        public void StartMusic()
        {
            if (!Enabled) return;
            try
            {
                var bytes = GenerateMelody();
                var player = new SoundPlayer(new MemoryStream(bytes));
                Task.Run(() => { try { player.PlayLooping(); } catch { } });
            }
            catch { }
        }

        private void PlayTones(int[] freqs, int durationMs)
        {
            if (!Enabled || Volume <= 0) return;
            try
            {
                var bytes = GenerateWav(freqs, durationMs, Volume);
                var player = new SoundPlayer(new MemoryStream(bytes));
                Task.Run(() =>
                {
                    try { player.PlaySync(); }
                    catch { }
                    finally { player.Dispose(); }
                });
            }
            catch { }
        }

        private static byte[] GenerateWav(int[] freqs, int durationMs, double volume)
        {
            const int sampleRate = 22050;
            int totalSamples = sampleRate * durationMs / 1000;
            var ms = new MemoryStream();
            var bw = new BinaryWriter(ms);
            WriteWavHeader(bw, sampleRate, totalSamples * 2);

            for (int i = 0; i < totalSamples; i++)
            {
                double t = (double)i / sampleRate;
                double v = 0;
                foreach (var f in freqs) v += Math.Sin(2 * Math.PI * f * t);
                v = v / freqs.Length * volume * 0.3;
                bw.Write((short)(v * short.MaxValue));
            }
            bw.Flush();
            return ms.ToArray();
        }

        private byte[] GenerateMelody()
        {
            const int sampleRate = 22050;
            var notes = new[] { 523, 587, 659, 698, 784, 659, 523, 587 };
            int noteMs = 250;
            int perNote = sampleRate * noteMs / 1000;
            int total = perNote * notes.Length;

            var ms = new MemoryStream();
            var bw = new BinaryWriter(ms);
            WriteWavHeader(bw, sampleRate, total * 2);

            foreach (var f in notes)
            {
                for (int i = 0; i < perNote; i++)
                {
                    double t = (double)i / sampleRate;
                    double v = Math.Sin(2 * Math.PI * f * t) * Volume * 0.15;
                    bw.Write((short)(v * short.MaxValue));
                }
            }
            bw.Flush();
            return ms.ToArray();
        }

        private static void WriteWavHeader(BinaryWriter bw, int sampleRate, int dataSize)
        {
            bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            bw.Write(36 + dataSize);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
            bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            bw.Write(16);
            bw.Write((short)1);
            bw.Write((short)1);
            bw.Write(sampleRate);
            bw.Write(sampleRate * 2);
            bw.Write((short)2);
            bw.Write((short)16);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            bw.Write(dataSize);
        }
    }
}

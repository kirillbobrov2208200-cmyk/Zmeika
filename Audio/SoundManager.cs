using System;
using System.IO;
using System.Windows.Media;
using Zmeika.Data; // Подключаем WPF для звука

namespace Zmeika.Audio
{
    /// <summary>Менеджер звука на базе WPF MediaPlayer (позволяет играть музыку и эффекты одновременно).</summary>
    public class SoundManager : IDisposable
    {
        private readonly SaveData _data;
        private readonly MediaPlayer _bgmPlayer;
        private readonly string _basePath;

        /// <summary>Создаёт менеджер звука.</summary>
        /// <param name="data">Данные сохранения с настройками.</param>
        public SoundManager(SaveData data)
        {
            _data = data;
            _basePath = AppDomain.CurrentDomain.BaseDirectory;
            _bgmPlayer = new MediaPlayer();

            // Зацикливаем фоновую музыку
            _bgmPlayer.MediaEnded += (s, e) =>
            {
                _bgmPlayer.Position = TimeSpan.Zero;
                _bgmPlayer.Play();
            };
        }

        private bool Enabled => _data.Settings.SoundEnabled;
        private double Volume => _data.Settings.Volume;

        /// <summary>Запускает фоновую музыку (зациклено).</summary>
        public void StartMusic(string relativePath)
        {
            if (!Enabled) return;
            try
            {
                string fullPath = Path.Combine(_basePath, relativePath);
                if (!File.Exists(fullPath)) return;

                _bgmPlayer.Open(new Uri(fullPath));
                _bgmPlayer.Volume = Volume;
                _bgmPlayer.Play();
            }
            catch { }
        }

        /// <summary>Останавливает фоновую музыку.</summary>
        public void StopMusic()
        {
            try
            {
                _bgmPlayer.Stop();
                _bgmPlayer.Close();
            }
            catch { }
        }

        public void PlayEat() => PlaySound("Sounds/eat.wav");
        public void PlayBonus() => PlaySound("Sounds/bonus.wav");
        public void PlayLose() => PlaySound("Sounds/lose.wav");
        public void PlayWin() => PlaySound("Sounds/win.wav");
        public void PlayTurn() => PlaySound("Sounds/turn.wav");
        public void PlayPortal() => PlaySound("Sounds/portal.wav");

        /// <summary>Проигрывает короткий звуковой эффект, не прерывая фоновую музыку.</summary>
        private void PlaySound(string relativePath)
        {
            if (!Enabled) return;
            try
            {
                string fullPath = Path.Combine(_basePath, relativePath);
                if (!File.Exists(fullPath)) return;

                // Создаём временный плеер для эффекта
                var effectPlayer = new MediaPlayer();
                effectPlayer.Open(new Uri(fullPath));
                effectPlayer.Volume = Volume;
                effectPlayer.Play();

                // Автоматически освобождаем память, когда звук доиграет
                effectPlayer.MediaEnded += (s, e) => effectPlayer.Close();
            }
            catch { }
        }

        /// <summary>Освобождает ресурсы.</summary>
        public void Dispose()
        {
            StopMusic();
        }
    }
}
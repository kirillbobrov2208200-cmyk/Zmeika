using System;
using System.IO;
using System.Media;
using Zmeika.Data;

namespace Zmeika.Audio // Убедитесь, что namespace совпадает с вашим
{
    /// <summary>Менеджер звука: разделяет фоновую музыку и эффекты.</summary>
    public class SoundManager : IDisposable
    {
        private readonly SaveData _data;
        private readonly SoundPlayer _bgmPlayer; // Плеер ТОЛЬКО для фоновой музыки
        private string _bgmPath;

        /// <summary>Создаёт менеджер звука.</summary>
        /// <param name="data">Данные сохранения с настройками.</param>
        public SoundManager(SaveData data)
        {
            _data = data;
            _bgmPlayer = new SoundPlayer();
        }

        private bool Enabled => _data.Settings.SoundEnabled;
        private int Volume => (int)(_data.Settings.Volume * 100); // Громкость от 0 до 100

        /// <summary>Запускает фоновую музыку (зациклено).</summary>
        /// <param name="filePath">Путь к WAV файлу.</param>
        public void StartMusic(string filePath)
        {
            if (!Enabled) return;
            try
            {
                _bgmPath = filePath;
                _bgmPlayer.SoundLocation = _bgmPath;
                // Используем PlayLooping для бесконечного повтора
                _bgmPlayer.PlayLooping();
            }
            catch { /* Игнорируем ошибки, если файла нет */ }
        }

        /// <summary>Останавливает фоновую музыку.</summary>
        public void StopMusic()
        {
            try { _bgmPlayer.Stop(); } catch { }
        }

        // === МЕТОДЫ ДЛЯ ЗВУКОВЫХ ЭФФЕКТОВ ===
        // Каждый вызов создаёт временный плеер, который не мешает BGM.

        /// <summary>Звук поедания обычной еды.</summary>
        public void PlayEat() => PlaySound("Sounds/eat.wav");

        /// <summary>Звук подбора бонуса.</summary>
        public void PlayBonus() => PlaySound("Sounds/bonus.wav");

        /// <summary>Звук столкновения (проигрыш).</summary>
        public void PlayLose() => PlaySound("Sounds/lose.wav");

        /// <summary>Звук победы.</summary>
        public void PlayWin() => PlaySound("Sounds/win.wav");

        /// <summary>Звук поворота (если есть).</summary>
        public void PlayTurn() => PlaySound("Sounds/turn.wav");

        /// <summary>Звук входа в портал.</summary>
        public void PlayPortal() => PlaySound("Sounds/portal.wav");

        // Вспомогательный метод для проигрывания эффектов
        private void PlaySound(string relativePath)
        {
            if (!Enabled) return;
            try
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
                if (!File.Exists(fullPath)) return; // Если файла нет, ничего не делаем

                // Создаём временный плеер. Он проиграет звук и будет удалён сборщиком мусора.
                // Это не затронет _bgmPlayer.
                using (var effectPlayer = new SoundPlayer(fullPath))
                {
                    effectPlayer.Play(); // Play() не блокирует интерфейс
                }
            }
            catch { }
        }

        /// <summary>Освобождает ресурсы (вызывать при закрытии игры).</summary>
        public void Dispose()
        {
            StopMusic();
            _bgmPlayer?.Dispose();
        }
    }
}
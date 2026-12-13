using System;
using System.Drawing;
using System.Windows.Forms;
using Zmeika.Audio;
using Zmeika.Core;
using Zmeika.Data;
using Zmeika.Properties;

namespace Zmeika
{
    /// <summary>Игровая форма: цикл игры, отрисовка и управление.</summary>
    public partial class GameForm : Form
    {
        private readonly SaveData _save;
        private readonly int _levelIndex;
        private readonly Level _level;
        private readonly SoundManager _sound;
        private GameEngine _engine = null;
        private int _accum;
        private bool _paused;

        /// <summary>Создаёт игровую форму.</summary>
        /// <param name="save">Данные сохранения.</param>
        /// <param name="levelIndex">Индекс уровня.</param>
        public GameForm(SaveData save, int levelIndex)
        {
            InitializeComponent();
            _save = save;
            _levelIndex = levelIndex;
            //var levels = LevelFactory.CreateAll();
            //int safeIndex = Math.Max(0, Math.Min(levelIndex, levels.Count - 1));
            _level = LevelFactory.GenerateLevel(levelIndex, _save.Settings.Difficulty);
            _sound = new SoundManager(save);
            SetupEngine();
            lblInfo.Text = _level.Name;
        }

        private void SetupEngine()
        {
            // Запускаем музыку заново (если она была остановлена) 
            // или продолжаем, если это первый запуск.
            _sound.StartMusic("Sounds/bgm.wav");

            _engine = new GameEngine(_level, _save.Settings);
            _engine.FoodEaten += OnFoodEaten;
            _engine.PortalUsed += () => _sound.PlayPortal();
            _engine.GameEnded += OnGameEnded;
            _accum = 0;
            _paused = false;
            lblStatus.Text = "";
            UpdateScoreLabel();
            gameTimer.Start();
        }

        private void UpdateScoreLabel()
        {
            lblScore.Text = string.Format("🍎 {0} / {1}", _engine.Score, _engine.TargetScore);
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (_paused || _engine.GameOver || _engine.Win) return;

            _accum += gameTimer.Interval;
            while (_accum >= _engine.CurrentDelayMs && !_engine.GameOver && !_engine.Win)
            {
                int dt = _engine.CurrentDelayMs;
                _accum -= dt;
                _engine.Step(dt);
                UpdateScoreLabel();
                this.Text = "Змейка | Еды на поле: " + _engine.Foods.Count;
                gamePanel.Invalidate();
            }
        }

        /// <inheritdoc/>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                if (_engine.GameOver || _engine.Win)
                {
                    this.Close(); // Закрываем форму, если игра окончена
                    return;
                }

                _paused = !_paused;
                lblStatus.Text = _paused ? "ПАУЗА" : "";
                return;
            }
            if (e.KeyCode == Keys.Q)
            {
                this.Close(); // Закроет игру и вернет в меню
                return;
            }
            if (e.KeyCode == Keys.F5 && (_engine.GameOver || _engine.Win))
            {
                SetupEngine();
                gamePanel.Invalidate();
                return;
            }
            SnakeDirection? dir = null;
            switch (e.KeyCode)
            {
                case Keys.Up:
                case Keys.W:
                    dir = SnakeDirection.Up;
                    break;
                case Keys.Down:
                case Keys.S:
                    dir = SnakeDirection.Down;
                    break;
                case Keys.Left:
                case Keys.A:
                    dir = SnakeDirection.Left;
                    break;
                case Keys.Right:
                case Keys.D:
                    dir = SnakeDirection.Right;
                    break;
            }

            if (dir.HasValue && !_paused && _engine.SetDirection(dir.Value))
            {
                _sound.PlayTurn();
            }
            if (dir.HasValue && !_paused && _engine.SetDirection(dir.Value))
                _sound.PlayTurn();
        }

        private void OnFoodEaten(FoodType type)
        {
            if (type == FoodType.Normal)
                _sound.PlayEat();
            else
                _sound.PlayBonus();
        }

        private void OnGameEnded()
        {
            // 1. Останавливаем фоновую музыку
            _sound.StopMusic();

            // 2. Проигрываем звук и разблокируем уровни
            if (_engine.Win)
            {
                _sound.PlayWin();
                if (_levelIndex == 0 && _save.UnlockedLevel < 2) _save.UnlockedLevel = 2;
                else if (_levelIndex == 1 && _save.UnlockedLevel < 3) _save.UnlockedLevel = 3;
            }
            else
            {
                _sound.PlayLose();
            }

            // 3. Сохраняем рекорд
            if (_engine.Score > _save.BestScore)
                _save.BestScore = _engine.Score;

            SaveManager.Save(_save);

            // 4. Останавливаем игру и обновляем интерфейс
            gameTimer.Stop();
            UpdateScoreLabel();
            lblStatus.Text = _engine.Win ? "ПОБЕДА! (F5 — рестарт, ESC — выход)" : "ИГРА ОКОНЧЕНА (F5 — рестарт, ESC — выход)";
            gamePanel.Invalidate();
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _sound.Dispose(); // Останавливаем BGM и освобождаем ресурсы
            base.OnFormClosing(e);
        }

        private void gamePanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; // Сглаживание (чтобы не было пикселей)

            int cw = gamePanel.ClientSize.Width / _level.GridWidth;
            int ch = gamePanel.ClientSize.Height / _level.GridHeight;
            int cs = Math.Max(1, Math.Min(cw, ch));
            int offX = (gamePanel.ClientSize.Width - cs * _level.GridWidth) / 2;
            int offY = (gamePanel.ClientSize.Height - cs * _level.GridHeight) / 2;

            // 1. Рисуем шахматный фон 
            Color color1 = Color.FromArgb(170, 215, 81);  // Светло-зеленый
            Color color2 = Color.FromArgb(162, 209, 73);  // Чуть темнее

            for (int x = 0; x < _level.GridWidth; x++)
            {
                for (int y = 0; y < _level.GridHeight; y++)
                {
                    using (var bg = new SolidBrush((x + y) % 2 == 0 ? color1 : color2))
                    {
                        g.FillRectangle(bg, offX + x * cs, offY + y * cs, cs, cs);
                    }
                }
            }

            // 2. Рисуем стены (темно-зеленые)
            using (var wallBrush = new SolidBrush(Color.FromArgb(87, 138, 52)))
            {
                foreach (var w in _level.Walls)
                {
                    g.FillRectangle(wallBrush, offX + w.X * cs, offY + w.Y * cs, cs, cs);
                }
            }

            // 3. Рисуем порталы (сиреневые)
            using (var portalBrush = new SolidBrush(Color.MediumPurple))
            {
                foreach (var p in _level.Portals)
                {
                    g.FillEllipse(portalBrush, offX + p.A.X * cs + 2, offY + p.A.Y * cs + 2, cs - 4, cs - 4);
                    g.FillEllipse(portalBrush, offX + p.B.X * cs + 2, offY + p.B.Y * cs + 2, cs - 4, cs - 4);
                }
            }

            // 4. Рисуем еду (Яблоки и бонусы)
            foreach (var f in _engine.Foods)
            {
                int fx = offX + f.Position.X * cs;
                int fy = offY + f.Position.Y * cs;

                if (f.Type == FoodType.Normal)
                {
                    // Обычное яблоко
                    DrawApple(g, fx, fy, cs);
                }
                else
                {
                    // Бонусы (просто цветные кружочки для отличия)
                    Color col = f.Type == FoodType.Golden ? Color.Gold :
                                f.Type == FoodType.Freeze ? Color.Cyan :
                                f.Type == FoodType.Ghost ? Color.Violet : Color.Silver;
                    var b = new SolidBrush(col);
                    g.FillEllipse(b, fx + 4, fy + 4, cs - 8, cs - 8);
                }
            }

            // 5. Рисуем змейку
            Color snakeColor = Color.FromArgb(70, 116, 233); // Синий цвет 

            for (int i = _engine.Snake.Body.Count - 1; i >= 0; i--)
            {
                var s = _engine.Snake.Body[i];
                int sx = offX + s.X * cs;
                int sy = offY + s.Y * cs;

                // Если включен режим призрака, делаем змейку полупрозрачной
                Color currentColor = _engine.Snake.GhostMode ? Color.FromArgb(150, snakeColor) : snakeColor;

                using (var b = new SolidBrush(currentColor))
                {
                    if (i == 0) // Голова змейки
                    {
                        // Рисуем голову с закруглениями
                        g.FillRectangle(b, sx + 1, sy + 1, cs - 2, cs - 2);
                        DrawSnakeEyes(g, sx, sy, cs); // Рисуем глазки
                    }
                    else // Тело
                    {
                        g.FillRectangle(b, sx + 1, sy + 1, cs - 2, cs - 2);
                    }
                }
            }

            // 6. Оверлей (Пауза или Конец игры)
            if (_engine.GameOver || _engine.Win || _paused)
            {
                var overlay = new SolidBrush(Color.FromArgb(150, 0, 0, 0));
                g.FillRectangle(overlay, 0, 0, gamePanel.ClientSize.Width, gamePanel.ClientSize.Height);

                string msg = _paused ? "ПАУЗА" : (_engine.Win ? "ПОБЕДА!" : "ИГРА ОКОНЧЕНА");
                var fnt = new Font("Segoe UI", 36F, FontStyle.Bold);
                var size = g.MeasureString(msg, fnt);
                g.DrawString(msg, fnt, Brushes.White,
                    (gamePanel.ClientSize.Width - size.Width) / 2,
                    (gamePanel.ClientSize.Height - size.Height) / 2);
            }
        }

        // ==========================================
        // Вспомогательные методы для красивой графики
        // ==========================================

        private void DrawApple(Graphics g, int x, int y, int size)
        {
            // Тень яблока
            using (var shadow = new SolidBrush(Color.FromArgb(50, 0, 0, 0)))
                g.FillEllipse(shadow, x + 4, y + size / 2, size - 8, size - size / 3);

            // Красное тело
            using (var red = new SolidBrush(Color.FromArgb(230, 40, 40)))
                g.FillEllipse(red, x + 4, y + 4, size - 8, size - 8);

            // Веточка (коричневая палочка)
            using (var brown = new Pen(Color.FromArgb(100, 50, 20), 2))
                g.DrawLine(brown, x + size / 2, y + size / 3, x + size / 2 + 3, y + 2);

            // Зеленый листик
            using (var green = new SolidBrush(Color.FromArgb(50, 180, 50)))
                g.FillEllipse(green, x + size / 2 + 2, y + 2, size / 3, size / 5);
        }

        private void DrawSnakeEyes(Graphics g, int x, int y, int size)
        {
            int eyeSize = size / 3;
            int pupilSize = eyeSize / 2;
            int offset = size / 5;

            int eye1X = x + offset;
            int eye1Y = y + offset;
            int eye2X = x + size - offset - eyeSize;
            int eye2Y = y + offset;

            // Смещаем глазки в зависимости от направления
            if (_engine.Snake.Direction == SnakeDirection.Left)
            {
                eye1X = x + 2; eye2X = x + size / 2 - 2;
            }
            else if (_engine.Snake.Direction == SnakeDirection.Right)
            {
                eye1X = x + size / 2; eye2X = x + size - eyeSize - 2;
            }
            else if (_engine.Snake.Direction == SnakeDirection.Down)
            {
                eye1Y = y + size / 2; eye2Y = y + size - eyeSize - 2;
            }

            var white = new SolidBrush(Color.White);
            var black = new SolidBrush(Color.Black);

            // Левый глаз
            g.FillEllipse(white, eye1X, eye1Y, eyeSize, eyeSize);
            g.FillEllipse(black, eye1X + pupilSize / 2, eye1Y + pupilSize / 2, pupilSize, pupilSize);

            // Правый глаз
            g.FillEllipse(white, eye2X, eye2Y, eyeSize, eyeSize);
            g.FillEllipse(black, eye2X + pupilSize / 2, eye2Y + pupilSize / 2, pupilSize, pupilSize);
        }
    }
}
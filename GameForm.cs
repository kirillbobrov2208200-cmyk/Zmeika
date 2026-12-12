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
            _sound.StartMusic();
        }

        private void SetupEngine()
        {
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
            lblScore.Text = $"Счёт: {_engine.Score} / {_engine.TargetScore}";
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
            if (type == FoodType.Normal) _sound.PlayEat();
            else _sound.PlayBonus();
        }

        private void OnGameEnded()
        {
            if (_engine.Win)
            {
                _sound.PlayWin();
                if (_levelIndex == 0 && _save.UnlockedLevel < 2) _save.UnlockedLevel = 2;
                else if (_levelIndex == 1 && _save.UnlockedLevel < 3) _save.UnlockedLevel = 3;
            }
            else _sound.PlayCrash();

            if (_engine.Score > _save.BestScore) _save.BestScore = _engine.Score;
            SaveManager.Save(_save);

            gameTimer.Stop();
            UpdateScoreLabel();
            lblStatus.Text = _engine.Win ? "ПОБЕДА! (ESC — выход)" : "ИГРА ОКОНЧЕНА (F5)";
            gamePanel.Invalidate();
        }

        private void gamePanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.Black);

            int cw = gamePanel.ClientSize.Width / _level.GridWidth;
            int ch = gamePanel.ClientSize.Height / _level.GridHeight;
            int cs = Math.Max(1, Math.Min(cw, ch));
            int offX = (gamePanel.ClientSize.Width - cs * _level.GridWidth) / 2;
            int offY = (gamePanel.ClientSize.Height - cs * _level.GridHeight) / 2;

            // Стены
            using (var b = new SolidBrush(Color.Gray))
                foreach (var w in _level.Walls)
                    g.FillRectangle(b, offX + w.X * cs, offY + w.Y * cs, cs, cs);

            // Портал
            using (var b = new SolidBrush(Color.Magenta))
                foreach (var p in _level.Portals)
                {
                    g.FillRectangle(b, offX + p.A.X * cs, offY + p.A.Y * cs, cs, cs);
                    g.FillRectangle(b, offX + p.B.X * cs, offY + p.B.Y * cs, cs, cs);
                }

            // Еда
            // Отрисовка еды
            foreach (var f in _engine.Foods)
            {
                Color col;
                switch (f.Type)
                {
                    case FoodType.Normal: col = Color.Lime; break;
                    case FoodType.Golden: col = Color.Gold; break;
                    case FoodType.Scissors: col = Color.Silver; break;
                    case FoodType.Freeze: col = Color.Cyan; break;
                    case FoodType.Ghost: col = Color.Violet; break;
                    default: col = Color.White; break;
                }
                var b = new SolidBrush(col);
                g.FillEllipse(b, offX + f.Position.X * cs + 2, offY + f.Position.Y * cs + 2, cs - 4, cs - 4);
            }

            // Змейка
            for (int i = 0; i < _engine.Snake.Body.Count; i++)
            {
                var s = _engine.Snake.Body[i];
                Color col = i == 0 ? Color.Yellow : Color.Green;
                if (_engine.Snake.GhostMode) col = Color.FromArgb(150, col);
                var b = new SolidBrush(col);
                g.FillRectangle(b, offX + s.X * cs + 1, offY + s.Y * cs + 1, cs - 2, cs - 2);
            }

            if (_engine.GameOver || _engine.Win)
            {
                var b = new SolidBrush(Color.FromArgb(180, 0, 0, 0));
                g.FillRectangle(b, 0, 0, gamePanel.ClientSize.Width, gamePanel.ClientSize.Height);
                string msg = _engine.Win ? "ПОБЕДА!" : "ИГРА ОКОНЧЕНА";
                var fnt = new Font("Consolas", 24F, FontStyle.Bold);
                var size = g.MeasureString(msg, fnt);
                g.DrawString(msg, fnt, Brushes.White,
                    (gamePanel.ClientSize.Width - size.Width) / 2,
                    (gamePanel.ClientSize.Height - size.Height) / 2);
            }
        }
    }
}
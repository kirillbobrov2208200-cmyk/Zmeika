using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zmeika.Data;

namespace Zmeika.Core
{
    /// <summary>Основной движок игры: состояние, шаги, столкновения и бонусы.</summary>
    public class GameEngine
    {
        private readonly Random _random = new Random();
        private double _boostMs, _freezeMs, _ghostMs;

        /// <summary>Текущий уровень.</summary>
        public Level Level { get; }

        /// <summary>Текущие настройки.</summary>
        public GameSettings Settings { get; }

        /// <summary>Змейка.</summary>
        public Snake Snake { get; }

        /// <summary>Еда на поле.</summary>
        public List<FoodItem> Foods { get; } = new List<FoodItem>();

        /// <summary>Текущий счёт.</summary>
        public int Score { get; private set; }

        /// <summary>Признак окончания игры.</summary>
        public bool GameOver { get; private set; }

        /// <summary>Признак победы.</summary>
        public bool Win { get; private set; }

        /// <summary>Целевой счёт для победы.</summary>
        public int TargetScore { get; }

        /// <summary>Текущая задержка шага (мс).</summary>
        public int CurrentDelayMs { get; private set; }

        /// <summary>Событие окончания игры.</summary>
        public event Action GameEnded;

        /// <summary>Событие поедания еды.</summary>
        public event Action<FoodType> FoodEaten;

        /// <summary>Событие использования портала.</summary>
        public event Action PortalUsed;

        /// <summary>Создаёт движок.</summary>
        /// <param name="level">Уровень.</param>
        /// <param name="settings">Настройки.</param>
        public GameEngine(Level level, GameSettings settings)
        {
            Level = level;
            Settings = settings;
            Snake = new Snake(new Cell(level.GridWidth / 2, level.GridHeight / 2), level.StartDirection);
            CurrentDelayMs = settings.BaseSpeedMs;

            // === НАСТРОЙКА ЦЕЛИ В ЗАВИСИМОСТИ ОТ СЛОЖНОСТИ ===
            if (settings.Difficulty == Difficulty.Easy)
                TargetScore = 15 + (Level.GridWidth / 2); // Мало очков
            else if (settings.Difficulty == Difficulty.Hard)
                TargetScore = 40 + Level.GridWidth; // Много очков
            else
                TargetScore = 25 + (Level.GridWidth / 2); // Средне

            SpawnFood(FoodType.Normal);
            SpawnFood(FoodType.Golden);
            SpawnFood(FoodType.Scissors);
            SpawnFood(FoodType.Freeze);
            SpawnFood(FoodType.Ghost);
        }

        /// <summary>Порождает еду заданного типа.</summary>
        /// <param name="type">Тип еды.</param>
        public void SpawnFood(FoodType type)
        {
            var pos = FindFreeCell();
            if (pos == null) return;

            int points = 1; // Значение по умолчанию
            switch (type)
            {
                case FoodType.Golden:
                    points = 5;
                    break;
                case FoodType.Scissors:
                    points = 2;
                    break;
                case FoodType.Freeze:
                    points = 2;
                    break;
                case FoodType.Ghost:
                    points = 3;
                    break;
                    // Для FoodType.Normal и всех остальных останется 1
            }
            double life = type == FoodType.Normal ? 0 : 8.0;
            Foods.Add(new FoodItem(pos.Value, type, points, life));
        }

        private Cell? FindFreeCell()
        {
            for (int attempt = 0; attempt < 200; attempt++)
            {
                int x = _random.Next(1, Level.GridWidth - 1);
                int y = _random.Next(1, Level.GridHeight - 1);
                var c = new Cell(x, y);
                if (Level.IsWall(c)) continue;
                if (Snake.Contains(c)) continue;
                if (Foods.Exists(f => f.Position.Equals(c))) continue;
                if (Level.FindPortal(c) != null) continue;
                return c;
            }
            return null;
        }

        /// <summary>Выполняет один шаг игры.</summary>
        /// <param name="deltaMs">Прошедшее время в мс.</param>
        public void Step(double deltaMs)
        {
            if (GameOver || Win) return;

            _boostMs = Math.Max(0, _boostMs - deltaMs);
            _freezeMs = Math.Max(0, _freezeMs - deltaMs);
            _ghostMs = Math.Max(0, _ghostMs - deltaMs);
            Snake.Boosted = _boostMs > 0;
            Snake.Frozen = _freezeMs > 0;
            Snake.GhostMode = _ghostMs > 0;

            double baseDelay = Settings.BaseSpeedMs *
                (1.0 - Settings.AccelerationFactor * (Score / 5.0));
            if (baseDelay < 50) baseDelay = 50;
            if (Snake.Boosted) baseDelay *= 0.6;
            if (Snake.Frozen) baseDelay *= 1.6;
            CurrentDelayMs = (int)baseDelay;

            Snake.ApplyPendingDirection();
            var newHead = NextHead(Snake.Head, Snake.Direction);

            var portal = Level.FindPortal(newHead);
            if (portal != null)
            {
                newHead = portal.GetExit(newHead);
                PortalUsed?.Invoke();
            }

            if (newHead.X < 0 || newHead.X >= Level.GridWidth ||
                newHead.Y < 0 || newHead.Y >= Level.GridHeight ||
                Level.IsWall(newHead))
            {
                EndGame(false);
                return;
            }

            if (!Snake.GhostMode && Snake.Contains(newHead))
            {
                EndGame(false);
                return;
            }

            var eaten = Foods.Find(f => f.Position.Equals(newHead));
            bool grow = false;
            if (eaten != null)
            {
                Foods.Remove(eaten);
                Score += eaten.Points;
                ApplyEffect(eaten.Type);
                if (eaten.Type == FoodType.Normal) grow = true;
                if (eaten.Type == FoodType.Normal) SpawnFood(FoodType.Normal);
                else if (_random.NextDouble() < 0.7) SpawnFood(eaten.Type);
                FoodEaten?.Invoke(eaten.Type);
            }

            Snake.Move(newHead, grow);

            foreach (var f in Foods.FindAll(x => x.IsExpired))
            {
                Foods.Remove(f);
                SpawnFood(f.Type);
            }

            if (Score >= TargetScore) EndGame(true);
        }

        /// <summary>Устанавливает направление змейки.</summary>
        /// <param name="dir">Направление.</param>
        /// <returns>true, если направление принято.</returns>
        public bool SetDirection(SnakeDirection dir) => Snake.TrySetDirection(dir);

        private void EndGame(bool win)
        {
            if (win) Win = true; else GameOver = true;
            GameEnded?.Invoke();
        }

        private void ApplyEffect(FoodType type)
        {
            switch (type)
            {
                case FoodType.Golden: _boostMs = 4000; break;
                case FoodType.Scissors: Snake.PendingShrink = 2 + _random.Next(2); break;
                case FoodType.Freeze: _freezeMs = 4000; break;
                case FoodType.Ghost: _ghostMs = 5000; break;
            }
        }

        private Cell NextHead(Cell head, SnakeDirection dir)
        {
            int x = head.X, y = head.Y;
            switch (dir)
            {
                case SnakeDirection.Up: y--; break;
                case SnakeDirection.Down: y++; break;
                case SnakeDirection.Left: x--; break;
                case SnakeDirection.Right: x++; break;
            }
            if (Level.WrapAround || Settings.WrapAround)
            {
                if (x < 0) x = Level.GridWidth - 1;
                if (x >= Level.GridWidth) x = 0;
                if (y < 0) y = Level.GridHeight - 1;
                if (y >= Level.GridHeight) y = 0;
            }
            return new Cell(x, y);
        }
    }
}

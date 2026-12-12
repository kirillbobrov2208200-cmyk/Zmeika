using System;
using System.Collections.Generic;

namespace Zmeika.Core
{
    /// <summary>Фабрика уровней с процедурной генерацией.</summary>
    public static class LevelFactory
    {
        private static readonly Random _rnd = new Random();

        /// <summary>Создает случайный уровень заданной сложности и индекса.</summary>
        public static Level GenerateLevel(int levelIndex, Difficulty difficulty)
        {
            int w = 20 + (levelIndex * 2); // Поле становится больше с каждым уровнем
            int h = 20;
            var walls = new List<Cell>();
            var portals = new List<Portal>();

            // Генерируем рамки для 2 и 3 уровней
            if (levelIndex >= 1)
            {
                for (int x = 0; x < w; x++) { walls.Add(new Cell(x, 0)); walls.Add(new Cell(x, h - 1)); }
                for (int y = 0; y < h; y++) { walls.Add(new Cell(0, y)); walls.Add(new Cell(w - 1, y)); }
            }

            // Количество внутренних стен зависит от сложности
            int wallCount = 0;
            if (difficulty == Difficulty.Easy) wallCount = 10 + levelIndex * 5;
            if (difficulty == Difficulty.Normal) wallCount = 25 + levelIndex * 10;
            if (difficulty == Difficulty.Hard) wallCount = 45 + levelIndex * 15;

            // Генерируем случайные блоки (не слишком близко к центру спавна змейки)
            int centerX = w / 2;
            int centerY = h / 2;
            for (int i = 0; i < wallCount; i++)
            {
                int rx = _rnd.Next(2, w - 2);
                int ry = _rnd.Next(2, h - 2);
                var c = new Cell(rx, ry);

                // Не спавним стены прямо перед змейкой
                if (Math.Abs(rx - centerX) < 3 && Math.Abs(ry - centerY) < 3) continue;
                if (!walls.Contains(c)) walls.Add(c);
            }

            // Портал генерируется только на сложном уровне или 3-м уровне
            if (difficulty == Difficulty.Hard || levelIndex == 2)
            {
                portals.Add(new Portal(new Cell(3, 3), new Cell(w - 4, h - 4)));
                portals.Add(new Portal(new Cell(w - 4, 3), new Cell(3, h - 4)));
            }

            return new Level
            {
                Name = string.Format("Уровень {0} ({1})", levelIndex + 1, difficulty),
                GridWidth = w,
                GridHeight = h,
                WrapAround = (levelIndex == 0), // Телепортация через края только на 1 уровне
                StartDirection = SnakeDirection.Right,
                Walls = walls,
                Portals = portals,
                BaseSpeedMs = difficulty == Difficulty.Hard ? 100 : (difficulty == Difficulty.Easy ? 180 : 140)
            };
        }
    }
}
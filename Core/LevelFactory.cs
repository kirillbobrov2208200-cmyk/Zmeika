using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zmeika.Core
{
    /// <summary>Фабрика предопределённых уровней.</summary>
    public static class LevelFactory
    {
        /// <summary>Возвращает все доступные уровни.</summary>
        /// <returns>Список уровней.</returns>
        public static List<Level> CreateAll() => new List<Level>()
        {
            CreateLevel1(),
            CreateLevel2(),
            CreateLevel3()
        };

        private static Level CreateLevel1() => new Level
        {
            Name = "1. Открытое поле",
            GridWidth = 20,
            GridHeight = 20,
            WrapAround = true,
            StartDirection = SnakeDirection.Right,
            BaseSpeedMs = 150
        };

        private static Level CreateLevel2()
        {
            int w = 22, h = 20;
            var walls = new List<Cell>();
            for (int x = 0; x < w; x++) { walls.Add(new Cell(x, 0)); walls.Add(new Cell(x, h - 1)); }
            for (int y = 0; y < h; y++) { walls.Add(new Cell(0, y)); walls.Add(new Cell(w - 1, y)); }
            for (int y = 6; y < 14; y++) walls.Add(new Cell(7, y));
            for (int y = 6; y < 14; y++) walls.Add(new Cell(14, y));

            return new Level
            {
                Name = "2. Замкнутая арена",
                GridWidth = w,
                GridHeight = h,
                WrapAround = false,
                StartDirection = SnakeDirection.Down,
                Walls = walls,
                BaseSpeedMs = 130
            };
        }

        private static Level CreateLevel3()
        {
            int w = 24, h = 20;
            var walls = new List<Cell>();
            for (int x = 0; x < w; x++) { walls.Add(new Cell(x, 0)); walls.Add(new Cell(x, h - 1)); }
            for (int y = 0; y < h; y++) { walls.Add(new Cell(0, y)); walls.Add(new Cell(w - 1, y)); }
            for (int y = 4; y < 16; y++) walls.Add(new Cell(6, y));
            for (int y = 4; y < 16; y++) walls.Add(new Cell(17, y));
            for (int x = 10; x < 14; x++) { walls.Add(new Cell(x, 4)); walls.Add(new Cell(x, 15)); }
            walls.Remove(new Cell(6, 10));
            walls.Remove(new Cell(17, 10));

            return new Level
            {
                Name = "3. Лабиринт с порталами",
                GridWidth = w,
                GridHeight = h,
                WrapAround = false,
                StartDirection = SnakeDirection.Right,
                Walls = walls,
                Portals = new List<Portal>
                {
                    new Portal(new Cell(3, 3), new Cell(w - 4, h - 4)),
                    new Portal(new Cell(w - 4, 3), new Cell(3, h - 4))
                },
                BaseSpeedMs = 120
            };
        }
    }
}

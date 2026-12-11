using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zmeika.Core
{
    /// <summary>Описывает один игровой уровень.</summary>
    public class Level
    {
        /// <summary>Название уровня.</summary>
        public string Name { get; set; } = "";

        /// <summary>Ширина сетки.</summary>
        public int GridWidth { get; set; }

        /// <summary>Высота сетки.</summary>
        public int GridHeight { get; set; }

        /// <summary>Принудительная телепортация через границы.</summary>
        public bool WrapAround { get; set; }

        /// <summary>Стартовое направление змейки.</summary>
        public SnakeDirection StartDirection { get; set; } = SnakeDirection.Right;

        /// <summary>Список внутренних стен.</summary>
        public List<Cell> Walls { get; set; } = new List<Cell>();

        /// <summary>Список порталов.</summary>
        public List<Portal> Portals { get; set; } = new List<Portal>();

        /// <summary>Базовая скорость шага (мс).</summary>
        public int BaseSpeedMs { get; set; } = 150;

        /// <summary>Проверяет, является ли ячейка стеной.</summary>
        /// <param name="c">Проверяемая ячейка.</param>
        /// <returns>true, если стена.</returns>
        public bool IsWall(Cell c) => Walls.Contains(c);

        /// <summary>Ищет портал по ячейке.</summary>
        /// <param name="c">Проверяемая ячейка.</param>
        /// <returns>Портал или null.</returns>
        public Portal FindPortal(Cell c)
        {
            foreach (var p in Portals)
                if (p.Contains(c)) return p;
            return null;
        }
    }
}

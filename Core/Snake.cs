using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zmeika.Core
{
    /// <summary>Змейка и её состояние.</summary>
    public class Snake
    {
        /// <summary>Сегменты тела (голова — первый).</summary>
        public List<Cell> Body { get; } = new List<Cell>();

        /// <summary>Текущее направление.</summary>
        public SnakeDirection Direction { get; private set; }

        /// <summary>Отложенное направление (применяется на следующем шаге).</summary>
        public SnakeDirection PendingDirection { get; set; }

        /// <summary>Режим призрака (проход сквозь хвост).</summary>
        public bool GhostMode { get; set; }

        /// <summary>Замедление.</summary>
        public bool Frozen { get; set; }

        /// <summary>Ускорение.</summary>
        public bool Boosted { get; set; }

        /// <summary>Сколько сегментов нужно удалить (ножницы).</summary>
        public int PendingShrink { get; set; }

        /// <summary>Голова змейки.</summary>
        public Cell Head => Body[0];

        /// <summary>Длина змейки.</summary>
        public int Length => Body.Count;

        /// <summary>Создаёт змейку.</summary>
        /// <param name="start">Позиция головы.</param>
        /// <param name="direction">Направление.</param>
        /// <param name="length">Длина.</param>
        public Snake(Cell start, SnakeDirection direction, int length = 3)
        {
            Direction = direction;
            PendingDirection = direction;
            for (int i = 0; i < length; i++)
            {
                int dx = 0, dy = 0;
                switch (direction)
                {
                    case SnakeDirection.Right: dx = -i; break;
                    case SnakeDirection.Left: dx = i; break;
                    case SnakeDirection.Up: dy = i; break;
                    case SnakeDirection.Down: dy = -i; break;
                }
                Body.Add(new Cell(start.X + dx, start.Y + dy));
            }
        }

        /// <summary>Пытается задать направление (без разворота на 180°).</summary>
        /// <param name="dir">Направление.</param>
        /// <returns>true, если принято.</returns>
        public bool TrySetDirection(SnakeDirection dir)
        {
            if (IsOpposite(Direction, dir)) return false;
            PendingDirection = dir;
            return true;
        }

        /// <summary>Применяет отложенное направление.</summary>
        public void ApplyPendingDirection()
        {
            if (!IsOpposite(Direction, PendingDirection))
                Direction = PendingDirection;
        }

        /// <summary>Перемещает змейку.</summary>
        /// <param name="newHead">Новая голова.</param>
        /// <param name="grow">Вырасти на 1 сегмент.</param>
        public void Move(Cell newHead, bool grow)
        {
            Body.Insert(0, newHead);
            if (!grow) Body.RemoveAt(Body.Count - 1);
            while (PendingShrink > 0 && Body.Count > 2)
            {
                Body.RemoveAt(Body.Count - 1);
                PendingShrink--;
            }
        }

        /// <summary>Содержит ли змейка ячейку.</summary>
        /// <param name="c">Ячейка.</param>
        /// <param name="skipHead">Пропустить голову.</param>
        /// <returns>true, если ячейка занята телом.</returns>
        public bool Contains(Cell c, bool skipHead = false)
        {
            int start = skipHead ? 1 : 0;
            for (int i = start; i < Body.Count; i++)
                if (Body[i].Equals(c)) return true;
            return false;
        }

        private static bool IsOpposite(SnakeDirection a, SnakeDirection b) =>
            (a == SnakeDirection.Up && b == SnakeDirection.Down) ||
            (a == SnakeDirection.Down && b == SnakeDirection.Up) ||
            (a == SnakeDirection.Left && b == SnakeDirection.Right) ||
            (a == SnakeDirection.Right && b == SnakeDirection.Left);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zmeika.Core
{
    /// <summary>Координата ячейки на игровом поле.</summary>
    public struct Cell : IEquatable<Cell>
    {
        /// <summary>Координата по столбцам.</summary>
        public int X { get; set; }

        /// <summary>Координата по строкам.</summary>
        public int Y { get; set; }

        /// <summary>Создаёт ячейку с заданными координатами.</summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        public Cell(int x, int y) { X = x; Y = y; }

        /// <summary>Сравнивает ячейку с другой.</summary>
        /// <param name="other">Другая ячейка.</param>
        /// <returns>true, если координаты совпадают.</returns>
        public bool Equals(Cell other) => X == other.X && Y == other.Y;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is Cell c && Equals(c);

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            unchecked
            {
                return (X * 397) ^ Y;
            }
        }

        /// <inheritdoc/>
        public override string ToString() => $"({X},{Y})";
    }
}

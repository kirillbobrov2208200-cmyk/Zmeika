using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zmeika.Core
{
    /// <summary>Пара связанных порталов.</summary>
    public class Portal
    {
        /// <summary>Первая точка портала.</summary>
        public Cell A { get; set; }

        /// <summary>Вторая точка портала.</summary>
        public Cell B { get; set; }

        /// <summary>Создаёт пару порталов.</summary>
        /// <param name="a">Первая точка.</param>
        /// <param name="b">Вторая точка.</param>
        public Portal(Cell a, Cell b) { A = a; B = b; }

        /// <summary>Возвращает парную точку портала.</summary>
        /// <param name="entrance">Точка входа.</param>
        /// <returns>Точка выхода.</returns>
        public Cell GetExit(Cell entrance) => entrance.Equals(A) ? B : A;

        /// <summary>Проверяет, является ли ячейка частью портала.</summary>
        /// <param name="c">Проверяемая ячейка.</param>
        /// <returns>true, если ячейка — портал.</returns>
        public bool Contains(Cell c) => c.Equals(A) || c.Equals(B);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zmeika.Core
{
    /// <summary>Тип еды на поле.</summary>
    public enum FoodType
    {
        /// <summary>Обычная еда — рост на 1 сегмент.</summary>
        Normal,
        /// <summary>Золотое яблоко — очки и временное ускорение.</summary>
        Golden,
        /// <summary>Ножницы — укорачивают хвост на 2–3 сегмента.</summary>
        Scissors,
        /// <summary>Заморозка — временное замедление.</summary>
        Freeze,
        /// <summary>Призрак — проход сквозь свой хвост.</summary>
        Ghost
    }
}

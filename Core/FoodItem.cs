using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zmeika.Core
{
    /// <summary>Еда или бонус на поле.</summary>
    public class FoodItem
    {
        /// <summary>Позиция на поле.</summary>
        public Cell Position { get; set; }

        /// <summary>Тип еды.</summary>
        public FoodType Type { get; set; }

        /// <summary>Очки за подбор.</summary>
        public int Points { get; set; }

        /// <summary>Время появления.</summary>
        public DateTime SpawnTime { get; set; }

        /// <summary>Время жизни в секундах (0 — бесконечно).</summary>
        public double LifetimeSeconds { get; set; }

        /// <summary>Символ для отрисовки.</summary>
        public string Symbol { get; set; } = "";

        /// <summary>Просрочена ли еда.</summary>
        public bool IsExpired =>
            LifetimeSeconds > 0 && (DateTime.Now - SpawnTime).TotalSeconds > LifetimeSeconds;

        /// <summary>Создаёт объект еды.</summary>
        /// <param name="position">Позиция.</param>
        /// <param name="type">Тип.</param>
        /// <param name="points">Очки.</param>
        /// <param name="lifetimeSeconds">Время жизни.</param>
        public FoodItem(Cell position, FoodType type, int points, double lifetimeSeconds)
        {
            Position = position;
            Type = type;
            Points = points;
            SpawnTime = DateTime.Now;
            LifetimeSeconds = lifetimeSeconds;
            switch (type)
            {
                case FoodType.Normal:
                    Symbol = "o";
                    break;
                case FoodType.Golden:
                    Symbol = "G";
                    break;
                case FoodType.Scissors:
                    Symbol = "X";
                    break;
                case FoodType.Freeze:
                    Symbol = "F";
                    break;
                case FoodType.Ghost:
                    Symbol = "P";
                    break;
                default:
                    Symbol = "?";
                    break;
            }
        }
    }
}

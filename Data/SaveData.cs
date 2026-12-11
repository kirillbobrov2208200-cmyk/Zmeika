using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zmeika.Data
{
    /// <summary>Данные прогресса игры (сериализуются в JSON).</summary>
    public class SaveData
    {
        /// <summary>Лучший результат.</summary>
        public int BestScore { get; set; }

        /// <summary>Максимальный доступный уровень (с 1).</summary>
        public int UnlockedLevel { get; set; } = 1;

        /// <summary>Настройки игры.</summary>
        public GameSettings Settings { get; set; } = new GameSettings();
    }
}

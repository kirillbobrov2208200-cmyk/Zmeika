using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zmeika.Data
{
    /// <summary>Пользовательские настройки игры (сериализуются в JSON).</summary>
    public class GameSettings
    {
        /// <summary>Общая громкость (0.0..1.0).</summary>
        public double Volume { get; set; } = 0.7;

        /// <summary>Включён ли звук.</summary>
        public bool SoundEnabled { get; set; } = true;

        /// <summary>Базовая скорость движения (мс).</summary>
        public int BaseSpeedMs { get; set; } = 150;

        /// <summary>Коэффициент ускорения после каждых 5 очков.</summary>
        public double AccelerationFactor { get; set; } = 0.03;

        /// <summary>Размер сетки (для открытого уровня).</summary>
        public int GridSize { get; set; } = 20;

        /// <summary>Режим прохождения сквозь стены.</summary>
        public bool WrapAround { get; set; } = true;

        /// <summary>Текущий уровень сложности.</summary>
        public Zmeika.Core.Difficulty Difficulty { get; set; } = Zmeika.Core.Difficulty.Normal;
    }
}


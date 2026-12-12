using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zmeika.Core
{
    /// <summary>Уровень сложности игры.</summary>
    public enum Difficulty
    {
        /// <summary>Легкий (мало очков для победы, мало стен).</summary>
        Easy,
        /// <summary>Обычный.</summary>
        Normal,
        /// <summary>Сложный (много очков, запутанный лабиринт).</summary>
        Hard
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zmeika.Controls
{
    /// <summary>Панель с двойной буферизацией для плавной отрисовки игрового поля.</summary>
    public class BufferedPanel : Panel
    {
        /// <summary>Создаёт буферизованную панель.</summary>
        public BufferedPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            ResizeRedraw = true;
        }
    }
}

using Zmeika.Controls;

namespace Zmeika
{
    partial class GameForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblStatus;
        private BufferedPanel gamePanel;
        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.Timer gameTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.gamePanel = new BufferedPanel();
            this.lblHelp = new System.Windows.Forms.Label();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.tableLayout.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();

            // tableLayout
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayout.ColumnCount = 1;
            this.tableLayout.RowCount = 3;
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F)); // Увеличили шапку
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F)); // Увеличили подвал
            this.tableLayout.Controls.Add(this.panelTop, 0, 0);
            this.tableLayout.Controls.Add(this.gamePanel, 0, 1);
            this.tableLayout.Controls.Add(this.lblHelp, 0, 2);

            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(87, 138, 52); // Темно-зеленый (как на фото)
            this.panelTop.Controls.Add(this.lblStatus);
            this.panelTop.Controls.Add(this.lblInfo);
            this.panelTop.Controls.Add(this.lblScore);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Fill;

            // lblScore
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold); // Красивый шрифт
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.Location = new System.Drawing.Point(20, 15);
            this.lblScore.Text = "🍎 0"; // Яблочко вместо слова "Счёт"

            // lblInfo (Показывает уровень/сложность)
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(200, 220, 180);
            this.lblInfo.Location = new System.Drawing.Point(300, 22);

            // lblStatus (Показывает Паузу или Конец игры)
            this.lblStatus.AutoSize = false; 
            this.lblStatus.Width = 450;      
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblStatus.Padding = new System.Windows.Forms.Padding(0, 0, 30, 0);

            // gamePanel
            this.gamePanel.BackColor = System.Drawing.Color.FromArgb(170, 215, 81); // Светло-зеленый фон
            this.gamePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gamePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.gamePanel_Paint);

            // lblHelp
            this.lblHelp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHelp.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblHelp.ForeColor = System.Drawing.Color.FromArgb(200, 200, 200);
            this.lblHelp.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.lblHelp.Text = "Стрелки/WASD — движение, ESC — пауза/выход, Q — в меню";
            this.lblHelp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // gameTimer
            this.gameTimer.Interval = 16;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);

            // GameForm
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.tableLayout);
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "GameForm";
            this.Text = "Змейка";
            this.tableLayout.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
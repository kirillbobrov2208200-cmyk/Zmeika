using Zmeika.Controls;

namespace SnakeGame
{
    partial class GameForm
    {
        private System.ComponentModel.IContainer components = null;
        private BufferedPanel gamePanel;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblStatus;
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
            this.gamePanel = new BufferedPanel();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblHelp = new System.Windows.Forms.Label();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // gamePanel
            this.gamePanel.Location = new System.Drawing.Point(10, 50);
            this.gamePanel.Size = new System.Drawing.Size(600, 480);
            this.gamePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gamePanel.BackColor = System.Drawing.Color.Black;
            this.gamePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.gamePanel_Paint);
            // lblScore
            this.lblScore.Location = new System.Drawing.Point(10, 10);
            this.lblScore.Size = new System.Drawing.Size(220, 30);
            this.lblScore.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.Text = "Счёт: 0";
            // lblInfo
            this.lblInfo.Location = new System.Drawing.Point(230, 15);
            this.lblInfo.Size = new System.Drawing.Size(220, 25);
            this.lblInfo.ForeColor = System.Drawing.Color.LightGray;
            this.lblInfo.Text = "";
            // lblStatus
            this.lblStatus.Location = new System.Drawing.Point(430, 15);
            this.lblStatus.Size = new System.Drawing.Size(180, 25);
            this.lblStatus.ForeColor = System.Drawing.Color.Yellow;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // lblHelp
            this.lblHelp.Location = new System.Drawing.Point(10, 540);
            this.lblHelp.Size = new System.Drawing.Size(600, 25);
            this.lblHelp.ForeColor = System.Drawing.Color.LightGray;
            this.lblHelp.Font = new System.Drawing.Font("Consolas", 8F);
            this.lblHelp.Text = "Стрелки/WASD — движение, ESC — пауза, F5 — рестарт после конца";
            // gameTimer
            this.gameTimer.Interval = 16;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            // Form
            this.ClientSize = new System.Drawing.Size(620, 575);
            this.Controls.Add(this.lblHelp);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.gamePanel);
            this.BackColor = System.Drawing.Color.DimGray;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.KeyPreview = true;
            this.Name = "GameForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Змейка";
            this.ResumeLayout(false);
        }
    }
}
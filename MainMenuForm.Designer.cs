
namespace Zmeika
{
    partial class MainMenuForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblBest;
        private System.Windows.Forms.Button btnLevel1;
        private System.Windows.Forms.Button btnLevel2;
        private System.Windows.Forms.Button btnLevel3;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblBest = new System.Windows.Forms.Label();
            this.btnLevel1 = new System.Windows.Forms.Button();
            this.btnLevel2 = new System.Windows.Forms.Button();
            this.btnLevel3 = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Consolas", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(100, 20);
            this.lblTitle.Size = new System.Drawing.Size(300, 50);
            this.lblTitle.Text = "ЗМЕЙКА";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblBest
            this.lblBest.Font = new System.Drawing.Font("Consolas", 12F);
            this.lblBest.Location = new System.Drawing.Point(100, 75);
            this.lblBest.Size = new System.Drawing.Size(300, 30);
            this.lblBest.Text = "Лучший счёт: 0";
            this.lblBest.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // btnLevel1
            this.btnLevel1.Location = new System.Drawing.Point(140, 120);
            this.btnLevel1.Size = new System.Drawing.Size(220, 40);
            this.btnLevel1.Text = "Уровень 1 — Открытое поле";
            this.btnLevel1.Click += new System.EventHandler(this.btnLevel1_Click);
            // btnLevel2
            this.btnLevel2.Location = new System.Drawing.Point(140, 170);
            this.btnLevel2.Size = new System.Drawing.Size(220, 40);
            this.btnLevel2.Text = "Уровень 2 — Арена";
            this.btnLevel2.Click += new System.EventHandler(this.btnLevel2_Click);
            // btnLevel3
            this.btnLevel3.Location = new System.Drawing.Point(140, 220);
            this.btnLevel3.Size = new System.Drawing.Size(220, 40);
            this.btnLevel3.Text = "Уровень 3 — Лабиринт";
            this.btnLevel3.Click += new System.EventHandler(this.btnLevel3_Click);
            // btnSettings
            this.btnSettings.Location = new System.Drawing.Point(140, 280);
            this.btnSettings.Size = new System.Drawing.Size(220, 40);
            this.btnSettings.Text = "Настройки";
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // btnExit
            this.btnExit.Location = new System.Drawing.Point(140, 330);
            this.btnExit.Size = new System.Drawing.Size(220, 40);
            this.btnExit.Text = "Выход";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // Form
            this.ClientSize = new System.Drawing.Size(500, 400);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.btnLevel3);
            this.Controls.Add(this.btnLevel2);
            this.Controls.Add(this.btnLevel1);
            this.Controls.Add(this.lblBest);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Consolas", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Змейка — Меню";
            this.ResumeLayout(false);
        }
    }
}
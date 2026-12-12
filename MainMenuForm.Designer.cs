namespace Zmeika
{
    partial class MainMenuForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tableLayout;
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
            this.tableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblBest = new System.Windows.Forms.Label();
            this.btnLevel1 = new System.Windows.Forms.Button();
            this.btnLevel2 = new System.Windows.Forms.Button();
            this.btnLevel3 = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.tableLayout.SuspendLayout();
            this.SuspendLayout();

            // tableLayout
            this.tableLayout.ColumnCount = 1;
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayout.Controls.Add(this.lblTitle, 0, 0);
            this.tableLayout.Controls.Add(this.lblBest, 0, 1);
            this.tableLayout.Controls.Add(this.btnLevel1, 0, 2);
            this.tableLayout.Controls.Add(this.btnLevel2, 0, 3);
            this.tableLayout.Controls.Add(this.btnLevel3, 0, 4);
            this.tableLayout.Controls.Add(this.btnSettings, 0, 5);
            this.tableLayout.Controls.Add(this.btnExit, 0, 6);
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayout.RowCount = 7;
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 21F));

            // lblTitle
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 56F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Text = "🐍 ЗМЕЙКА";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.lblTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 20);

            // lblBest
            this.lblBest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBest.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBest.ForeColor = System.Drawing.Color.Gold;
            this.lblBest.Text = "🏆 Лучший счёт: 0";
            this.lblBest.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Настройки стиля для всех кнопок
            System.Drawing.Font btnFont = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            System.Drawing.Size btnSize = new System.Drawing.Size(400, 60);
            System.Drawing.Color btnBack = System.Drawing.Color.White;
            System.Drawing.Color btnFore = System.Drawing.Color.FromArgb(87, 138, 52); // Темно-зеленый
            System.Windows.Forms.AnchorStyles anchorStyle = System.Windows.Forms.AnchorStyles.None;
            System.Windows.Forms.FlatStyle flatStyle = System.Windows.Forms.FlatStyle.Flat;

            // btnLevel1
            this.btnLevel1.Anchor = anchorStyle; this.btnLevel1.Font = btnFont; this.btnLevel1.Size = btnSize;
            this.btnLevel1.BackColor = btnBack; this.btnLevel1.ForeColor = btnFore; this.btnLevel1.FlatStyle = flatStyle;
            this.btnLevel1.FlatAppearance.BorderSize = 0;
            this.btnLevel1.Text = "Уровень 1 — Открытое поле";
            this.btnLevel1.Click += new System.EventHandler(this.btnLevel1_Click);

            // btnLevel2
            this.btnLevel2.Anchor = anchorStyle; this.btnLevel2.Font = btnFont; this.btnLevel2.Size = btnSize;
            this.btnLevel2.BackColor = btnBack; this.btnLevel2.ForeColor = btnFore; this.btnLevel2.FlatStyle = flatStyle;
            this.btnLevel2.FlatAppearance.BorderSize = 0;
            this.btnLevel2.Text = "Уровень 2 — Арена";
            this.btnLevel2.Click += new System.EventHandler(this.btnLevel2_Click);

            // btnLevel3
            this.btnLevel3.Anchor = anchorStyle; this.btnLevel3.Font = btnFont; this.btnLevel3.Size = btnSize;
            this.btnLevel3.BackColor = btnBack; this.btnLevel3.ForeColor = btnFore; this.btnLevel3.FlatStyle = flatStyle;
            this.btnLevel3.FlatAppearance.BorderSize = 0;
            this.btnLevel3.Text = "Уровень 3 — Лабиринт";
            this.btnLevel3.Click += new System.EventHandler(this.btnLevel3_Click);

            // btnSettings
            this.btnSettings.Anchor = anchorStyle; this.btnSettings.Font = btnFont; this.btnSettings.Size = btnSize;
            this.btnSettings.BackColor = btnBack; this.btnSettings.ForeColor = btnFore; this.btnSettings.FlatStyle = flatStyle;
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.Text = "⚙ Настройки";
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);

            // btnExit
            this.btnExit.Anchor = anchorStyle; this.btnExit.Font = btnFont; this.btnExit.Size = btnSize;
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(200, 50, 50); // Красная кнопка выхода
            this.btnExit.ForeColor = System.Drawing.Color.White; this.btnExit.FlatStyle = flatStyle;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.Text = "Выход";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.tableLayout);
            this.BackColor = System.Drawing.Color.FromArgb(87, 138, 52); 
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None; 
            this.KeyPreview = true; 
            this.Name = "MainMenuForm";
            this.Text = "Змейка";
            this.tableLayout.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
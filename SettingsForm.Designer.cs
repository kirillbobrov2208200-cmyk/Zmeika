namespace Zmeika
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private System.Windows.Forms.CheckBox chkSound;
        private System.Windows.Forms.Label lblVol;
        private System.Windows.Forms.TrackBar trackVolume;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.NumericUpDown numSpeed;
        private System.Windows.Forms.Label lblAccel;
        private System.Windows.Forms.NumericUpDown numAccel;
        private System.Windows.Forms.Label lblGrid;
        private System.Windows.Forms.NumericUpDown numGrid;
        private System.Windows.Forms.CheckBox chkWrap;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.chkSound = new System.Windows.Forms.CheckBox();
            this.lblVol = new System.Windows.Forms.Label();
            this.trackVolume = new System.Windows.Forms.TrackBar();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.numSpeed = new System.Windows.Forms.NumericUpDown();
            this.lblAccel = new System.Windows.Forms.Label();
            this.numAccel = new System.Windows.Forms.NumericUpDown();
            this.lblGrid = new System.Windows.Forms.Label();
            this.numGrid = new System.Windows.Forms.NumericUpDown();
            this.chkWrap = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tableLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAccel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGrid)).BeginInit();
            this.SuspendLayout();

            // tableLayout
            this.tableLayout.ColumnCount = 2;
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayout.RowCount = 9;
            for (int i = 0; i < 9; i++) this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11F));

            // Элементы (шрифт 16)
            System.Drawing.Font bigFont = new System.Drawing.Font("Consolas", 16F);

            // chkSound
            this.chkSound.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.chkSound.AutoSize = true; this.chkSound.Font = bigFont; this.chkSound.Text = "Звук включен";
            this.chkSound.CheckedChanged += new System.EventHandler(this.chkSound_CheckedChanged);
            this.tableLayout.Controls.Add(this.chkSound, 0, 0);
            this.tableLayout.SetColumnSpan(this.chkSound, 2);

            // lblVol
            this.lblVol.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblVol.AutoSize = true; this.lblVol.Font = bigFont; this.lblVol.Text = "Громкость:";
            this.tableLayout.Controls.Add(this.lblVol, 0, 1);

            // trackVolume
            this.trackVolume.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.trackVolume.Width = 300; this.trackVolume.Minimum = 0; this.trackVolume.Maximum = 100; this.trackVolume.Value = 70;
            this.trackVolume.Scroll += new System.EventHandler(this.trackVolume_Scroll);
            this.tableLayout.Controls.Add(this.trackVolume, 1, 1);

            // lblSpeed
            this.lblSpeed.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblSpeed.AutoSize = true; this.lblSpeed.Font = bigFont; this.lblSpeed.Text = "Базовая скорость (мс):";
            this.tableLayout.Controls.Add(this.lblSpeed, 0, 2);

            // numSpeed
            this.numSpeed.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numSpeed.Font = bigFont; this.numSpeed.Width = 150; this.numSpeed.Minimum = 50; this.numSpeed.Maximum = 500; this.numSpeed.Value = 150;
            this.tableLayout.Controls.Add(this.numSpeed, 1, 2);

            // lblAccel
            this.lblAccel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblAccel.AutoSize = true; this.lblAccel.Font = bigFont; this.lblAccel.Text = "Коэф. ускорения:";
            this.tableLayout.Controls.Add(this.lblAccel, 0, 3);

            // numAccel
            this.numAccel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numAccel.Font = bigFont; this.numAccel.Width = 150; this.numAccel.DecimalPlaces = 2; this.numAccel.Increment = 0.01m; this.numAccel.Maximum = 0.1m; this.numAccel.Value = 0.03m;
            this.tableLayout.Controls.Add(this.numAccel, 1, 3);

            // lblGrid
            this.lblGrid.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblGrid.AutoSize = true; this.lblGrid.Font = bigFont; this.lblGrid.Text = "Размер сетки:";
            this.tableLayout.Controls.Add(this.lblGrid, 0, 4);

            // numGrid
            this.numGrid.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numGrid.Font = bigFont; this.numGrid.Width = 150; this.numGrid.Minimum = 10; this.numGrid.Maximum = 40; this.numGrid.Value = 20;
            this.tableLayout.Controls.Add(this.numGrid, 1, 4);

            // chkWrap
            this.chkWrap.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.chkWrap.AutoSize = true; this.chkWrap.Font = bigFont; this.chkWrap.Text = "Проходить сквозь стены"; this.chkWrap.Checked = true;
            this.tableLayout.Controls.Add(this.chkWrap, 0, 5);
            this.tableLayout.SetColumnSpan(this.chkWrap, 2);

            // btnSave
            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnSave.Font = bigFont; this.btnSave.Size = new System.Drawing.Size(200, 50); this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.tableLayout.Controls.Add(this.btnSave, 0, 7);

            // btnCancel
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnCancel.Font = bigFont; this.btnCancel.Size = new System.Drawing.Size(200, 50); this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.tableLayout.Controls.Add(this.btnCancel, 1, 7);

            // Form
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.tableLayout);
            this.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.ForeColor = System.Drawing.Color.White;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Name = "SettingsForm";
            this.Text = "Настройки";
            this.tableLayout.ResumeLayout(false);
            this.tableLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAccel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGrid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
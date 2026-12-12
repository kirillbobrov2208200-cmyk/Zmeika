namespace Zmeika
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.TableLayoutPanel centerLayout;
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
        private System.Windows.Forms.Label lblDifficulty;
        private System.Windows.Forms.ComboBox cmbDifficulty;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.centerLayout = new System.Windows.Forms.TableLayoutPanel();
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
            this.lblDifficulty = new System.Windows.Forms.Label();
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.mainLayout.SuspendLayout();
            this.centerLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAccel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGrid)).BeginInit();
            this.SuspendLayout();

            // mainLayout
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Controls.Add(this.centerLayout, 0, 0);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.RowCount = 1;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // centerLayout
            this.centerLayout.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.centerLayout.AutoSize = true;
            this.centerLayout.ColumnCount = 2;
            this.centerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.centerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.centerLayout.RowCount = 9;

            System.Drawing.Font bigFont = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            System.Drawing.Font normalFont = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular);
            System.Windows.Forms.Padding cellPadding = new System.Windows.Forms.Padding(10);
            System.Drawing.Color textColor = System.Drawing.Color.White;

            // chkSound
            this.chkSound.AutoSize = true; this.chkSound.Font = bigFont; this.chkSound.ForeColor = textColor;
            this.chkSound.Text = "🔊 Звук включен"; this.chkSound.Margin = cellPadding;
            this.centerLayout.Controls.Add(this.chkSound, 0, 0);
            this.centerLayout.SetColumnSpan(this.chkSound, 2);

            // lblVol
            this.lblVol.Anchor = System.Windows.Forms.AnchorStyles.Right; this.lblVol.AutoSize = true;
            this.lblVol.Font = normalFont; this.lblVol.ForeColor = textColor; this.lblVol.Text = "Громкость:";
            this.centerLayout.Controls.Add(this.lblVol, 0, 1);

            this.trackVolume.Anchor = System.Windows.Forms.AnchorStyles.Left; this.trackVolume.Width = 300;
            this.trackVolume.Minimum = 0; this.trackVolume.Maximum = 100; this.trackVolume.Value = 70;
            this.trackVolume.Scroll += new System.EventHandler(this.trackVolume_Scroll);
            this.centerLayout.Controls.Add(this.trackVolume, 1, 1);

            // lblSpeed
            this.lblSpeed.Anchor = System.Windows.Forms.AnchorStyles.Right; this.lblSpeed.AutoSize = true;
            this.lblSpeed.Font = normalFont; this.lblSpeed.ForeColor = textColor; this.lblSpeed.Text = "Скорость (мс):";
            this.centerLayout.Controls.Add(this.lblSpeed, 0, 2);

            this.numSpeed.Anchor = System.Windows.Forms.AnchorStyles.Left; this.numSpeed.Font = normalFont;
            this.numSpeed.Width = 150; this.numSpeed.Minimum = 50; this.numSpeed.Maximum = 500; this.numSpeed.Value = 150;
            this.centerLayout.Controls.Add(this.numSpeed, 1, 2);

            // lblAccel
            this.lblAccel.Anchor = System.Windows.Forms.AnchorStyles.Right; this.lblAccel.AutoSize = true;
            this.lblAccel.Font = normalFont; this.lblAccel.ForeColor = textColor; this.lblAccel.Text = "Ускорение (0..0.1):";
            this.centerLayout.Controls.Add(this.lblAccel, 0, 3);

            this.numAccel.Anchor = System.Windows.Forms.AnchorStyles.Left; this.numAccel.Font = normalFont;
            this.numAccel.Width = 150; this.numAccel.DecimalPlaces = 2; this.numAccel.Increment = 0.01m;
            this.numAccel.Maximum = 0.1m; this.numAccel.Value = 0.03m;
            this.centerLayout.Controls.Add(this.numAccel, 1, 3);

            // lblGrid
            this.lblGrid.Anchor = System.Windows.Forms.AnchorStyles.Right; this.lblGrid.AutoSize = true;
            this.lblGrid.Font = normalFont; this.lblGrid.ForeColor = textColor; this.lblGrid.Text = "Размер сетки:";
            this.centerLayout.Controls.Add(this.lblGrid, 0, 4);

            this.numGrid.Anchor = System.Windows.Forms.AnchorStyles.Left; this.numGrid.Font = normalFont;
            this.numGrid.Width = 150; this.numGrid.Minimum = 10; this.numGrid.Maximum = 40; this.numGrid.Value = 20;
            this.centerLayout.Controls.Add(this.numGrid, 1, 4);

            // lblDifficulty
            this.lblDifficulty.Anchor = System.Windows.Forms.AnchorStyles.Right; this.lblDifficulty.AutoSize = true;
            this.lblDifficulty.Font = normalFont; this.lblDifficulty.ForeColor = textColor; this.lblDifficulty.Text = "Сложность:";
            this.centerLayout.Controls.Add(this.lblDifficulty, 0, 5);

            this.cmbDifficulty.Anchor = System.Windows.Forms.AnchorStyles.Left; this.cmbDifficulty.Font = normalFont;
            this.cmbDifficulty.Width = 200; this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.centerLayout.Controls.Add(this.cmbDifficulty, 1, 5);

            // chkWrap
            this.chkWrap.AutoSize = true; this.chkWrap.Font = normalFont; this.chkWrap.ForeColor = textColor;
            this.chkWrap.Text = "Проходить сквозь стены"; this.chkWrap.Margin = cellPadding;
            this.centerLayout.Controls.Add(this.chkWrap, 0, 6);
            this.centerLayout.SetColumnSpan(this.chkWrap, 2);

            // Кнопки
            System.Drawing.Font btnFont = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            System.Windows.Forms.FlatStyle flatStyle = System.Windows.Forms.FlatStyle.Flat;

            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Right; this.btnSave.Font = btnFont;
            this.btnSave.Size = new System.Drawing.Size(200, 50); this.btnSave.Text = "Сохранить";
            this.btnSave.BackColor = System.Drawing.Color.White; this.btnSave.ForeColor = System.Drawing.Color.FromArgb(87, 138, 52);
            this.btnSave.FlatStyle = flatStyle; this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.centerLayout.Controls.Add(this.btnSave, 0, 8);

            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Left; this.btnCancel.Font = btnFont;
            this.btnCancel.Size = new System.Drawing.Size(200, 50); this.btnCancel.Text = "Отмена";
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(200, 50, 50); this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = flatStyle; this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.centerLayout.Controls.Add(this.btnCancel, 1, 8);

            // Form
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.mainLayout);
            this.BackColor = System.Drawing.Color.FromArgb(87, 138, 52); // Темно-зеленый
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Name = "SettingsForm";
            this.Text = "Настройки";

            this.mainLayout.ResumeLayout(false);
            this.mainLayout.PerformLayout();
            this.centerLayout.ResumeLayout(false);
            this.centerLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAccel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGrid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
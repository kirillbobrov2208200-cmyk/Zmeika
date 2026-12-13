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
            this.lblDifficulty = new System.Windows.Forms.Label();
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.mainLayout.SuspendLayout();
            this.centerLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).BeginInit();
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
            this.centerLayout.RowCount = 5; // Уменьшили количество строк

            System.Drawing.Font bigFont = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            System.Drawing.Font normalFont = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular);
            System.Windows.Forms.Padding cellPadding = new System.Windows.Forms.Padding(10);
            System.Drawing.Color textColor = System.Drawing.Color.White;

            // Строка 0: Звук
            this.chkSound.AutoSize = true; this.chkSound.Font = bigFont; this.chkSound.ForeColor = textColor;
            this.chkSound.Text = "🔊 Звук включен"; this.chkSound.Margin = cellPadding;
            this.centerLayout.Controls.Add(this.chkSound, 0, 0);
            this.centerLayout.SetColumnSpan(this.chkSound, 2);

            // Строка 1: Громкость
            this.lblVol.Anchor = System.Windows.Forms.AnchorStyles.Right; this.lblVol.AutoSize = true;
            this.lblVol.Font = normalFont; this.lblVol.ForeColor = textColor; this.lblVol.Text = "Громкость:";
            this.centerLayout.Controls.Add(this.lblVol, 0, 1);

            this.trackVolume.Anchor = System.Windows.Forms.AnchorStyles.Left; this.trackVolume.Width = 300;
            this.trackVolume.Minimum = 0; this.trackVolume.Maximum = 100; this.trackVolume.Value = 70;
            this.trackVolume.Scroll += new System.EventHandler(this.trackVolume_Scroll);
            this.centerLayout.Controls.Add(this.trackVolume, 1, 1);

            // Строка 2: Сложность
            this.lblDifficulty.Anchor = System.Windows.Forms.AnchorStyles.Right; this.lblDifficulty.AutoSize = true;
            this.lblDifficulty.Font = bigFont; this.lblDifficulty.ForeColor = System.Drawing.Color.Gold;
            this.lblDifficulty.Text = "Сложность:";
            this.centerLayout.Controls.Add(this.lblDifficulty, 0, 2);

            this.cmbDifficulty.Anchor = System.Windows.Forms.AnchorStyles.Left; this.cmbDifficulty.Font = normalFont;
            this.cmbDifficulty.Width = 200; this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.centerLayout.Controls.Add(this.cmbDifficulty, 1, 2);

            // Строка 3: Кнопки
            System.Drawing.Font btnFont = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            System.Windows.Forms.FlatStyle flatStyle = System.Windows.Forms.FlatStyle.Flat;

            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Right; this.btnSave.Font = btnFont;
            this.btnSave.Size = new System.Drawing.Size(200, 50); this.btnSave.Text = "Сохранить";
            this.btnSave.BackColor = System.Drawing.Color.White; this.btnSave.ForeColor = System.Drawing.Color.FromArgb(87, 138, 52);
            this.btnSave.FlatStyle = flatStyle; this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.centerLayout.Controls.Add(this.btnSave, 0, 3);

            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Left; this.btnCancel.Font = btnFont;
            this.btnCancel.Size = new System.Drawing.Size(200, 50); this.btnCancel.Text = "Отмена";
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(200, 50, 50); this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = flatStyle; this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.centerLayout.Controls.Add(this.btnCancel, 1, 3);

            // Form
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.mainLayout);
            this.BackColor = System.Drawing.Color.FromArgb(87, 138, 52); // Темно-зеленый
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "SettingsForm";
            this.Text = "Настройки";

            this.mainLayout.ResumeLayout(false);
            this.mainLayout.PerformLayout();
            this.centerLayout.ResumeLayout(false);
            this.centerLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
namespace SnakeGame
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;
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
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAccel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGrid)).BeginInit();
            this.SuspendLayout();
            // chkSound
            this.chkSound.AutoSize = true;
            this.chkSound.Location = new System.Drawing.Point(20, 20);
            this.chkSound.Text = "Звук включён";
            this.chkSound.CheckedChanged += new System.EventHandler(this.chkSound_CheckedChanged);
            // lblVol
            this.lblVol.Location = new System.Drawing.Point(20, 50);
            this.lblVol.Size = new System.Drawing.Size(200, 20);
            this.lblVol.Text = "Громкость: 70%";
            // trackVolume
            this.trackVolume.Location = new System.Drawing.Point(20, 70);
            this.trackVolume.Size = new System.Drawing.Size(300, 45);
            this.trackVolume.Minimum = 0;
            this.trackVolume.Maximum = 100;
            this.trackVolume.Value = 70;
            this.trackVolume.TickFrequency = 10;
            this.trackVolume.Scroll += new System.EventHandler(this.trackVolume_Scroll);
            // lblSpeed
            this.lblSpeed.Location = new System.Drawing.Point(20, 130);
            this.lblSpeed.Size = new System.Drawing.Size(200, 20);
            this.lblSpeed.Text = "Базовая скорость шага (мс):";
            // numSpeed
            this.numSpeed.Location = new System.Drawing.Point(230, 128);
            this.numSpeed.Size = new System.Drawing.Size(90, 23);
            this.numSpeed.Minimum = 50;
            this.numSpeed.Maximum = 500;
            this.numSpeed.Value = 150;
            // lblAccel
            this.lblAccel.Location = new System.Drawing.Point(20, 160);
            this.lblAccel.Size = new System.Drawing.Size(200, 20);
            this.lblAccel.Text = "Коэф. ускорения (0..0.1):";
            // numAccel
            this.numAccel.Location = new System.Drawing.Point(230, 158);
            this.numAccel.Size = new System.Drawing.Size(90, 23);
            this.numAccel.DecimalPlaces = 2;
            this.numAccel.Increment = 0.01m;
            this.numAccel.Minimum = 0m;
            this.numAccel.Maximum = 0.1m;
            this.numAccel.Value = 0.03m;
            // lblGrid
            this.lblGrid.Location = new System.Drawing.Point(20, 190);
            this.lblGrid.Size = new System.Drawing.Size(200, 20);
            this.lblGrid.Text = "Размер сетки:";
            // numGrid
            this.numGrid.Location = new System.Drawing.Point(230, 188);
            this.numGrid.Size = new System.Drawing.Size(90, 23);
            this.numGrid.Minimum = 10;
            this.numGrid.Maximum = 40;
            this.numGrid.Value = 20;
            // chkWrap
            this.chkWrap.AutoSize = true;
            this.chkWrap.Location = new System.Drawing.Point(20, 220);
            this.chkWrap.Text = "Проходить сквозь стены";
            this.chkWrap.Checked = true;
            // btnSave
            this.btnSave.Location = new System.Drawing.Point(100, 260);
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(220, 260);
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // Form
            this.ClientSize = new System.Drawing.Size(360, 320);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.chkWrap);
            this.Controls.Add(this.numGrid);
            this.Controls.Add(this.lblGrid);
            this.Controls.Add(this.numAccel);
            this.Controls.Add(this.lblAccel);
            this.Controls.Add(this.numSpeed);
            this.Controls.Add(this.lblSpeed);
            this.Controls.Add(this.trackVolume);
            this.Controls.Add(this.lblVol);
            this.Controls.Add(this.chkSound);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Настройки";
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAccel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
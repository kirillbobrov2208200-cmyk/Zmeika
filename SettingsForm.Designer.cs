namespace Zmeika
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
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAccel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // chkSound
            // 
            this.chkSound.AutoSize = true;
            this.chkSound.Location = new System.Drawing.Point(20, 20);
            this.chkSound.Name = "chkSound";
            this.chkSound.Size = new System.Drawing.Size(96, 17);
            this.chkSound.TabIndex = 11;
            this.chkSound.Text = "Звук включён";
            this.chkSound.CheckedChanged += new System.EventHandler(this.chkSound_CheckedChanged);
            // 
            // lblVol
            // 
            this.lblVol.Location = new System.Drawing.Point(20, 50);
            this.lblVol.Name = "lblVol";
            this.lblVol.Size = new System.Drawing.Size(200, 20);
            this.lblVol.TabIndex = 10;
            this.lblVol.Text = "Громкость: 70%";
            // 
            // trackVolume
            // 
            this.trackVolume.Location = new System.Drawing.Point(20, 70);
            this.trackVolume.Maximum = 100;
            this.trackVolume.Name = "trackVolume";
            this.trackVolume.Size = new System.Drawing.Size(300, 45);
            this.trackVolume.TabIndex = 9;
            this.trackVolume.TickFrequency = 10;
            this.trackVolume.Value = 70;
            this.trackVolume.Scroll += new System.EventHandler(this.trackVolume_Scroll);
            // 
            // lblSpeed
            // 
            this.lblSpeed.Location = new System.Drawing.Point(20, 130);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(200, 20);
            this.lblSpeed.TabIndex = 8;
            this.lblSpeed.Text = "Базовая скорость шага (мс):";
            // 
            // numSpeed
            // 
            this.numSpeed.Location = new System.Drawing.Point(230, 128);
            this.numSpeed.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numSpeed.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numSpeed.Name = "numSpeed";
            this.numSpeed.Size = new System.Drawing.Size(90, 20);
            this.numSpeed.TabIndex = 7;
            this.numSpeed.Value = new decimal(new int[] {
            150,
            0,
            0,
            0});
            // 
            // lblAccel
            // 
            this.lblAccel.Location = new System.Drawing.Point(20, 160);
            this.lblAccel.Name = "lblAccel";
            this.lblAccel.Size = new System.Drawing.Size(200, 20);
            this.lblAccel.TabIndex = 6;
            this.lblAccel.Text = "Коэф. ускорения (0..0.1):";
            // 
            // numAccel
            // 
            this.numAccel.DecimalPlaces = 2;
            this.numAccel.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numAccel.Location = new System.Drawing.Point(230, 158);
            this.numAccel.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numAccel.Name = "numAccel";
            this.numAccel.Size = new System.Drawing.Size(90, 20);
            this.numAccel.TabIndex = 5;
            this.numAccel.Value = new decimal(new int[] {
            3,
            0,
            0,
            131072});
            // 
            // lblGrid
            // 
            this.lblGrid.Location = new System.Drawing.Point(20, 190);
            this.lblGrid.Name = "lblGrid";
            this.lblGrid.Size = new System.Drawing.Size(200, 20);
            this.lblGrid.TabIndex = 4;
            this.lblGrid.Text = "Размер сетки:";
            // 
            // numGrid
            // 
            this.numGrid.Location = new System.Drawing.Point(230, 188);
            this.numGrid.Maximum = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.numGrid.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numGrid.Name = "numGrid";
            this.numGrid.Size = new System.Drawing.Size(90, 20);
            this.numGrid.TabIndex = 3;
            this.numGrid.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // chkWrap
            // 
            this.chkWrap.AutoSize = true;
            this.chkWrap.Checked = true;
            this.chkWrap.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkWrap.Location = new System.Drawing.Point(20, 220);
            this.chkWrap.Name = "chkWrap";
            this.chkWrap.Size = new System.Drawing.Size(153, 17);
            this.chkWrap.TabIndex = 2;
            this.chkWrap.Text = "Проходить сквозь стены";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(100, 260);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(220, 260);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // cmbDifficulty
            // 
            this.cmbDifficulty.FormattingEnabled = true;
            this.cmbDifficulty.Location = new System.Drawing.Point(123, 344);
            this.cmbDifficulty.Name = "cmbDifficulty";
            this.cmbDifficulty.Size = new System.Drawing.Size(197, 21);
            this.cmbDifficulty.TabIndex = 12;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 347);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 13);
            this.label1.TabIndex = 13;
            this.label1.Text = "Сложность";
            // 
            // SettingsForm
            // 
            this.ClientSize = new System.Drawing.Size(375, 432);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbDifficulty);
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

        private System.Windows.Forms.ComboBox cmbDifficulty;
        private System.Windows.Forms.Label label1;
    }
}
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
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
            // 
            // mainLayout
            // 
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Controls.Add(this.centerLayout, 0, 0);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(0, 0);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.RowCount = 1;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Size = new System.Drawing.Size(1024, 768);
            this.mainLayout.TabIndex = 0;
            // 
            // centerLayout
            // 
            this.centerLayout.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.centerLayout.AutoSize = true;
            this.centerLayout.ColumnCount = 2;
            this.centerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.centerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.centerLayout.Controls.Add(this.chkSound, 0, 0);
            this.centerLayout.Controls.Add(this.lblVol, 0, 1);
            this.centerLayout.Controls.Add(this.trackVolume, 1, 1);
            this.centerLayout.Controls.Add(this.lblDifficulty, 0, 2);
            this.centerLayout.Controls.Add(this.cmbDifficulty, 1, 2);
            this.centerLayout.Controls.Add(this.btnSave, 0, 3);
            this.centerLayout.Controls.Add(this.btnCancel, 1, 3);
            this.centerLayout.Location = new System.Drawing.Point(206, 280);
            this.centerLayout.Name = "centerLayout";
            this.centerLayout.RowCount = 5;
            this.centerLayout.Size = new System.Drawing.Size(612, 207);
            this.centerLayout.TabIndex = 0;
            // 
            // chkSound
            // 
            this.chkSound.AutoSize = true;
            this.centerLayout.SetColumnSpan(this.chkSound, 2);
            this.chkSound.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.chkSound.ForeColor = System.Drawing.Color.White;
            this.chkSound.Location = new System.Drawing.Point(10, 10);
            this.chkSound.Margin = new System.Windows.Forms.Padding(10);
            this.chkSound.Name = "chkSound";
            this.chkSound.Size = new System.Drawing.Size(238, 36);
            this.chkSound.TabIndex = 0;
            this.chkSound.Text = "🔊 Звук включен";
            // 
            // lblVol
            // 
            this.lblVol.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblVol.AutoSize = true;
            this.lblVol.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblVol.ForeColor = System.Drawing.Color.White;
            this.lblVol.Location = new System.Drawing.Point(180, 66);
            this.lblVol.Name = "lblVol";
            this.lblVol.Size = new System.Drawing.Size(123, 30);
            this.lblVol.TabIndex = 1;
            this.lblVol.Text = "Громкость:";
            // 
            // trackVolume
            // 
            this.trackVolume.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.trackVolume.Location = new System.Drawing.Point(309, 59);
            this.trackVolume.Maximum = 100;
            this.trackVolume.Name = "trackVolume";
            this.trackVolume.Size = new System.Drawing.Size(300, 45);
            this.trackVolume.TabIndex = 2;
            this.trackVolume.Value = 70;
            this.trackVolume.Scroll += new System.EventHandler(this.trackVolume_Scroll);
            // 
            // lblDifficulty
            // 
            this.lblDifficulty.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblDifficulty.AutoSize = true;
            this.lblDifficulty.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblDifficulty.ForeColor = System.Drawing.Color.Gold;
            this.lblDifficulty.Location = new System.Drawing.Point(152, 113);
            this.lblDifficulty.Name = "lblDifficulty";
            this.lblDifficulty.Size = new System.Drawing.Size(151, 32);
            this.lblDifficulty.TabIndex = 3;
            this.lblDifficulty.Text = "Сложность:";
            // 
            // cmbDifficulty
            // 
            this.cmbDifficulty.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDifficulty.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.cmbDifficulty.Location = new System.Drawing.Point(309, 110);
            this.cmbDifficulty.Name = "cmbDifficulty";
            this.cmbDifficulty.Size = new System.Drawing.Size(200, 38);
            this.cmbDifficulty.TabIndex = 4;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(87)))), ((int)(((byte)(138)))), ((int)(((byte)(52)))));
            this.btnSave.Location = new System.Drawing.Point(103, 154);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(200, 50);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(309, 154);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(200, 50);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // SettingsForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(87)))), ((int)(((byte)(138)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.mainLayout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "SettingsForm";
            this.Text = "Настройки";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.mainLayout.ResumeLayout(false);
            this.mainLayout.PerformLayout();
            this.centerLayout.ResumeLayout(false);
            this.centerLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
using System;
using System.Windows.Forms;
using Zmeika.Core;
using Zmeika.Data;

namespace Zmeika // Ваш namespace
{
    public partial class SettingsForm : Form
    {
        private readonly SaveData _save;

        public SettingsForm(SaveData save)
        {
            InitializeComponent();
            _save = save;

            // Настройки звука и ползунков
            chkSound.Checked = save.Settings.SoundEnabled;
            trackVolume.Value = (int)(save.Settings.Volume * 100);
            numSpeed.Value = save.Settings.BaseSpeedMs;

            // Защита от старых сохранений, где ускорение могло быть больше максимума
            decimal accel = (decimal)save.Settings.AccelerationFactor;
            if (accel > numAccel.Maximum) accel = numAccel.Maximum;
            numAccel.Value = accel;

            numGrid.Value = save.Settings.GridSize;
            chkWrap.Checked = save.Settings.WrapAround;

            // Заполняем ComboBox сложности
            cmbDifficulty.Items.Clear();
            cmbDifficulty.Items.Add("Легкая");
            cmbDifficulty.Items.Add("Обычная");
            cmbDifficulty.Items.Add("Сложная");
            cmbDifficulty.SelectedIndex = (int)save.Settings.Difficulty;

            lblVol.Text = string.Format("Громкость: {0}%", trackVolume.Value);
            UpdateControlsState();
        }

        private void UpdateControlsState()
        {
            trackVolume.Enabled = chkSound.Checked;
        }

        private void chkSound_CheckedChanged(object sender, EventArgs e) => UpdateControlsState();

        private void trackVolume_Scroll(object sender, EventArgs e)
        {
            lblVol.Text = string.Format("Громкость: {0}%", trackVolume.Value);
            UpdateControlsState();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _save.Settings.SoundEnabled = chkSound.Checked;
            _save.Settings.Volume = trackVolume.Value / 100.0;
            _save.Settings.BaseSpeedMs = (int)numSpeed.Value;
            _save.Settings.AccelerationFactor = (double)numAccel.Value;
            _save.Settings.GridSize = (int)numGrid.Value;
            _save.Settings.WrapAround = chkWrap.Checked;

            // Сохраняем сложность
            _save.Settings.Difficulty = (Difficulty)cmbDifficulty.SelectedIndex;

            SaveManager.Save(_save);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
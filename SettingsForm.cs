using System;
using System.Windows.Forms;
using Zmeika.Data;

namespace SnakeGame
{
    /// <summary>Форма настроек пользователя.</summary>
    public partial class SettingsForm : Form
    {
        private readonly SaveData _save;

        /// <summary>Создаёт форму настроек.</summary>
        /// <param name="save">Данные сохранения.</param>
        public SettingsForm(SaveData save)
        {
            InitializeComponent();
            _save = save;
            chkSound.Checked = save.Settings.SoundEnabled;
            trackVolume.Value = (int)(save.Settings.Volume * 100);
            numSpeed.Value = save.Settings.BaseSpeedMs;
            numAccel.Value = (decimal)save.Settings.AccelerationFactor;
            numGrid.Value = save.Settings.GridSize;
            chkWrap.Checked = save.Settings.WrapAround;
            lblVol.Text = $"Громкость: {trackVolume.Value}%";
            UpdateControlsState();
        }

        private void UpdateControlsState()
        {
            trackVolume.Enabled = chkSound.Checked;
        }

        private void chkSound_CheckedChanged(object? sender, EventArgs e) => UpdateControlsState();

        private void trackVolume_Scroll(object? sender, EventArgs e)
        {
            lblVol.Text = $"Громкость: {trackVolume.Value}%";
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            _save.Settings.SoundEnabled = chkSound.Checked;
            _save.Settings.Volume = trackVolume.Value / 100.0;
            _save.Settings.BaseSpeedMs = (int)numSpeed.Value;
            _save.Settings.AccelerationFactor = (double)numAccel.Value;
            _save.Settings.GridSize = (int)numGrid.Value;
            _save.Settings.WrapAround = chkWrap.Checked;
            SaveManager.Save(_save);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
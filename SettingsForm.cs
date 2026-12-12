using System;
using System.Windows.Forms;
using Zmeika.Core;
using Zmeika.Data;

namespace Zmeika
{
    public partial class SettingsForm : Form
    {
        private readonly SaveData _save;

        public SettingsForm(SaveData save)
        {
            InitializeComponent();
            _save = save;

            chkSound.Checked = save.Settings.SoundEnabled;
            trackVolume.Value = (int)(save.Settings.Volume * 100);

            // Заполняем выпадающий список сложности
            cmbDifficulty.Items.Clear();
            cmbDifficulty.Items.Add("Легкая (Медленно)");
            cmbDifficulty.Items.Add("Обычная (Средне)");
            cmbDifficulty.Items.Add("Сложная (Быстро)");

            // Устанавливаем текущую сложность
            cmbDifficulty.SelectedIndex = (int)save.Settings.Difficulty;

            lblVol.Text = string.Format("Громкость: {0}%", trackVolume.Value);
            UpdateControlsState();
        }

        private void UpdateControlsState()
        {
            trackVolume.Enabled = chkSound.Checked;
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }
        private void chkSound_CheckedChanged(object sender, EventArgs e) => UpdateControlsState();

        private void trackVolume_Scroll(object sender, EventArgs e)
        {
            lblVol.Text = string.Format("Громкость: {0}%", trackVolume.Value);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _save.Settings.SoundEnabled = chkSound.Checked;
            _save.Settings.Volume = trackVolume.Value / 100.0;

            // Сохраняем выбранную сложность
            _save.Settings.Difficulty = (Difficulty)cmbDifficulty.SelectedIndex;

            // === АВТОМАТИЧЕСКАЯ НАСТРОЙКА СКОРОСТИ И УСКОРЕНИЯ ===
            switch (_save.Settings.Difficulty)
            {
                case Difficulty.Easy:
                    _save.Settings.BaseSpeedMs = 200; // Медленная змейка (больше задержка)
                    _save.Settings.AccelerationFactor = 0.01; // Медленно ускоряется
                    break;
                case Difficulty.Hard:
                    _save.Settings.BaseSpeedMs = 100; // Быстрая змейка
                    _save.Settings.AccelerationFactor = 0.06; // Очень быстро ускоряется
                    break;
                case Difficulty.Normal:
                default:
                    _save.Settings.BaseSpeedMs = 150; // Средняя
                    _save.Settings.AccelerationFactor = 0.03;
                    break;
            }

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
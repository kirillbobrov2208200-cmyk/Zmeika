using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Zmeika.Data;

namespace Zmeika
{
    /// <summary>Главное меню игры.</summary>
    public partial class MainMenuForm : Form
    {
        private SaveData _save;

        /// <summary>Создаёт главное меню.</summary>
        public MainMenuForm()
        {
            InitializeComponent();
            _save = SaveManager.Load();
            RefreshLevels();
        }
        private void MainMenuForm_Load(object sender, EventArgs e)
        {
            foreach (Control c in tableLayout.Controls)
            {
                if (c is Button btn)
                {
                    btn.MouseEnter += (s, ev) => btn.BackColor = System.Drawing.Color.FromArgb(220, 240, 220);
                    btn.MouseLeave += (s, ev) => btn.BackColor = System.Drawing.Color.White;
                }
            }
        }

        private void RefreshLevels()
        {
            btnLevel1.Enabled = _save.UnlockedLevel >= 1;
            btnLevel2.Enabled = _save.UnlockedLevel >= 2;
            btnLevel3.Enabled = _save.UnlockedLevel >= 3;

            lblBest.Text = string.Format("🏆 Лучший счёт: {0}", _save.BestScore);
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                Application.Exit(); 
            }
        }

        private void StartLevel(int index)
        {
            Hide();
            using (var gf = new GameForm(_save, index))
                gf.ShowDialog();
            _save = SaveManager.Load();
            RefreshLevels();
            Show();
        }

        private void btnLevel1_Click(object sender, EventArgs e) => StartLevel(0);
        private void btnLevel2_Click(object sender, EventArgs e) => StartLevel(1);
        private void btnLevel3_Click(object sender, EventArgs e) => StartLevel(2);

        private void btnSettings_Click(object sender, EventArgs e)
        {
            var sf = new SettingsForm(_save);
            sf.ShowDialog();
            _save = SaveManager.Load();
            RefreshLevels();
        }

        private void btnExit_Click(object sender, EventArgs e) => Close();


    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BallsSort
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
        }

        private void buttonPlay_Click(object sender, EventArgs e)
        {
            GameForm game = new GameForm();
            this.Hide();
            game.ShowDialog(); 
            this.Show();
        }

        private void buttonRules_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Правила игры:\n\n" +
                "• В игре 3 колбы, вместимость каждой — 4 шарика.\n" +
                "• Всего 8 шариков: 4 красных и 4 синих.\n" +
                "• За один ход можно переложить только верхний шарик из одной колбы в другую (если она не заполнена).\n" +
                "• Цель: собрать в одной колбе 4 красных шарика, в другой — 4 синих, а третью оставить пустой.",
                "Правила игры",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}

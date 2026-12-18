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
    public partial class GameForm : Form
    {
        private int[,] board = new int[4, 3];
        private int selectedTube = -1;
        private int moves = 0;

        private Image imgRed = Properties.Resources.red_ball;
        private Image imgBlue = Properties.Resources.blue_ball;
        private Image imgEmpty = new Bitmap(1, 1);
        public GameForm()
        {
            InitializeComponent();
            dataGridViewTubes.RowCount = 4;
            
        }

        private void pictureBall4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewTubes_CellContextMenuStripNeeded(object sender, DataGridViewCellContextMenuStripNeededEventArgs e)
        {

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridViewTubes_AutoSizeRowsModeChanged(object sender, DataGridViewAutoSizeModeEventArgs e)
        {

        }

        private void GameForm_Load(object sender, EventArgs e)
        {

        }
    }
}

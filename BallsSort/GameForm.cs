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
            NewGame();
        }

        private void NewGame()
        {
            moves = 0;
            selectedTube = -1;
            panelWin.Visible = false;
            labelSteps.Text = "количество ходов: 0";
            int[] balls = { 1, 1, 1, 1, 2, 2, 2, 2 };
            Random rnd = new Random();
            for (int i = 0; i < 8; i++)
            {
                int j = rnd.Next(8);
                int temp = balls[i];
                balls[i] = balls[j];
                balls[j] = temp;
            }
            int k = 0;
            for (int r = 0; r < 4; r++)
            {
                board[r, 0] = balls[k++];
                board[r, 1] = balls[k++];
                board[r, 2] = 0;

            }
            DrawBoard();
        }
        private void DrawBoard()
        {
            int[] cols = { TubeA.Index, TubeB.Index, TubeC.Index };

            for (int r = 0; r < 4; r++)
            {
                dataGridViewTubes.Rows[r].Cells[None1.Index].Value = imgEmpty;
                dataGridViewTubes.Rows[r].Cells[None2.Index].Value = imgEmpty;

                for (int t = 0; t < 3; t++)
                {
                    var cell = dataGridViewTubes.Rows[r].Cells[cols[t]];
                    cell.Style.BackColor = (t == selectedTube) ? Color.LightYellow : Color.LightBlue;

                    switch (board[r, t])
                    {
                        case 0: cell.Value = imgEmpty; break;
                        case 1: cell.Value = imgRed; break;
                        case 2: cell.Value = imgBlue; break;
                    }
                }
            }
            dataGridViewTubes.ClearSelection();
        }
        private void MoveBall(int fromTube, int toTube)
        {
            if (fromTube == toTube) return;

            int fromRow = -1;
            for (int r = 0; r < 4; r++)
            {
                if (board[r, fromTube] != 0)
                {
                    fromRow = r;
                    break;
                }
            }
            int toRow = -1;
            for (int r = 3; r >= 0; r--)
            {
                if (board[r, toTube] == 0)
                {
                    toRow = r;
                    break;
                }
            }

            if (fromRow != -1 && toRow != -1)
            {
                board[toRow, toTube] = board[fromRow, fromTube];
                board[fromRow, fromTube] = 0;

                moves++;
                labelSteps.Text = "количество ходов: " + moves;
                DrawBoard();
                CheckWin();

            }
        }
        private void CheckWin()
        {
            bool redOk = false;
            bool blueOk = false;
            bool emptyOk = false;

            for (int t = 0; t < 3; t++)
            {
                if (board[0, t] == 1 && board[1, t] == 1 && board[2, t] == 1 && board[3, t] == 1) redOk = true;
                if (board[0, t] == 2 && board[1, t] == 2 && board[2, t] == 2 && board[3, t] == 2) blueOk = true;
                if (board[0, t] == 0 && board[1, t] == 0 && board[2, t] == 0 && board[3, t] == 0) emptyOk = true;
            }

            if (redOk && blueOk && emptyOk)
            {

                labelResult.Text = "Победа!\n Вы прошли игру за " + moves + " ходов!";
                panelWin.Visible = true;
                panelWin.BringToFront();
            }

        }
        private void dataGridViewTubes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex < 0) return;

            int clickedTube = -1;
            if (e.ColumnIndex == TubeA.Index) clickedTube = 0;
            else if (e.ColumnIndex == TubeB.Index) clickedTube = 1;
            else if (e.ColumnIndex == TubeC.Index) clickedTube = 2;
            else return;

            if (selectedTube == -1)
            {
                selectedTube = clickedTube;
            }
            else
            {
                MoveBall(selectedTube, clickedTube);
                selectedTube = -1;
            }
            DrawBoard();
        }

        private void новаяИграToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewGame();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void правилаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Правила игры:\n\n" +
                "• В игре 3 колбы по 4 шарика (4 красных и 4 синих).\n" +
                "• За один ход можно переложить только верхний шарик в другую незаполненную колбу.\n" +
                "• Цель: собрать в одной колбе 4 красных шарика, в другой — 4 синих, а третью оставить пустой.",
                "Правила",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void сохранитьТекщийПроцессToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog savefile = new SaveFileDialog();
            savefile.Filter = "Текстовый файл (*.txt)|*.txt";
            if (savefile.ShowDialog() == DialogResult.OK)
            {
                string text = "Количество ходов: " + moves + "\n";
                for (int r = 0; r < 4; r++)
                {
                    text += board[r, 0] + " " + board[r, 1] + " " + board[r, 2] + "\n";
                }
                System.IO.File.WriteAllText(savefile.FileName, text);
                MessageBox.Show("Прогресс сохранён!");
            }
        }

        private void вернутьсяВГлавноеМенюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonMenu_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void buttonNewGame_Click(object sender, EventArgs e)
        {
            NewGame();
        }

    }
}
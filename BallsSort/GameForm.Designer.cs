namespace BallsSort
{
    partial class GameForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GameForm));
            this.menuGame = new System.Windows.Forms.MenuStrip();
            this.играToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.новаяИграToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.правилаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сохранитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сохранитьТекщийПроцессToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.назадToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.вернутьсяВГлавноеМенюToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.labelSteps = new System.Windows.Forms.Label();
            this.panelWin = new System.Windows.Forms.Panel();
            this.labelResult = new System.Windows.Forms.Label();
            this.buttonNewGame = new System.Windows.Forms.Button();
            this.buttonMenu = new System.Windows.Forms.Button();
            this.pictureBoxWin = new System.Windows.Forms.PictureBox();
            this.dataGridViewTubes = new System.Windows.Forms.DataGridView();
            this.TubeA = new System.Windows.Forms.DataGridViewImageColumn();
            this.None1 = new System.Windows.Forms.DataGridViewImageColumn();
            this.TubeB = new System.Windows.Forms.DataGridViewImageColumn();
            this.None2 = new System.Windows.Forms.DataGridViewImageColumn();
            this.TubeC = new System.Windows.Forms.DataGridViewImageColumn();
            this.menuGame.SuspendLayout();
            this.panelWin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxWin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTubes)).BeginInit();
            this.SuspendLayout();
            // 
            // menuGame
            // 
            this.menuGame.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuGame.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.играToolStripMenuItem,
            this.сохранитьToolStripMenuItem,
            this.назадToolStripMenuItem});
            this.menuGame.Location = new System.Drawing.Point(0, 0);
            this.menuGame.Name = "menuGame";
            this.menuGame.Size = new System.Drawing.Size(1115, 30);
            this.menuGame.TabIndex = 0;
            // 
            // играToolStripMenuItem
            // 
            this.играToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.новаяИграToolStripMenuItem,
            this.выходToolStripMenuItem,
            this.правилаToolStripMenuItem});
            this.играToolStripMenuItem.Name = "играToolStripMenuItem";
            this.играToolStripMenuItem.Size = new System.Drawing.Size(57, 26);
            this.играToolStripMenuItem.Text = "Игра";
            // 
            // новаяИграToolStripMenuItem
            // 
            this.новаяИграToolStripMenuItem.Name = "новаяИграToolStripMenuItem";
            this.новаяИграToolStripMenuItem.Size = new System.Drawing.Size(172, 26);
            this.новаяИграToolStripMenuItem.Text = "Новая игра";
            this.новаяИграToolStripMenuItem.Click += new System.EventHandler(this.новаяИграToolStripMenuItem_Click);
            // 
            // выходToolStripMenuItem
            // 
            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(172, 26);
            this.выходToolStripMenuItem.Text = "Выход";
            this.выходToolStripMenuItem.Click += new System.EventHandler(this.выходToolStripMenuItem_Click);
            // 
            // правилаToolStripMenuItem
            // 
            this.правилаToolStripMenuItem.Name = "правилаToolStripMenuItem";
            this.правилаToolStripMenuItem.Size = new System.Drawing.Size(172, 26);
            this.правилаToolStripMenuItem.Text = "Правила";
            this.правилаToolStripMenuItem.Click += new System.EventHandler(this.правилаToolStripMenuItem_Click);
            // 
            // сохранитьToolStripMenuItem
            // 
            this.сохранитьToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.сохранитьТекщийПроцессToolStripMenuItem});
            this.сохранитьToolStripMenuItem.Name = "сохранитьToolStripMenuItem";
            this.сохранитьToolStripMenuItem.Size = new System.Drawing.Size(97, 26);
            this.сохранитьToolStripMenuItem.Text = "Сохранить";
            // 
            // сохранитьТекщийПроцессToolStripMenuItem
            // 
            this.сохранитьТекщийПроцессToolStripMenuItem.Name = "сохранитьТекщийПроцессToolStripMenuItem";
            this.сохранитьТекщийПроцессToolStripMenuItem.Size = new System.Drawing.Size(290, 26);
            this.сохранитьТекщийПроцессToolStripMenuItem.Text = "Сохранить текущий процесс";
            this.сохранитьТекщийПроцессToolStripMenuItem.Click += new System.EventHandler(this.сохранитьТекщийПроцессToolStripMenuItem_Click);
            // 
            // назадToolStripMenuItem
            // 
            this.назадToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.вернутьсяВГлавноеМенюToolStripMenuItem});
            this.назадToolStripMenuItem.Name = "назадToolStripMenuItem";
            this.назадToolStripMenuItem.Size = new System.Drawing.Size(65, 26);
            this.назадToolStripMenuItem.Text = "Назад";
            // 
            // вернутьсяВГлавноеМенюToolStripMenuItem
            // 
            this.вернутьсяВГлавноеМенюToolStripMenuItem.Name = "вернутьсяВГлавноеМенюToolStripMenuItem";
            this.вернутьсяВГлавноеМенюToolStripMenuItem.Size = new System.Drawing.Size(279, 26);
            this.вернутьсяВГлавноеМенюToolStripMenuItem.Text = "Вернуться в главное меню";
            this.вернутьсяВГлавноеМенюToolStripMenuItem.Click += new System.EventHandler(this.вернутьсяВГлавноеМенюToolStripMenuItem_Click);
            // 
            // labelSteps
            // 
            this.labelSteps.AutoSize = true;
            this.labelSteps.Font = new System.Drawing.Font("Modern No. 20", 25.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSteps.Location = new System.Drawing.Point(659, 61);
            this.labelSteps.Name = "labelSteps";
            this.labelSteps.Size = new System.Drawing.Size(332, 45);
            this.labelSteps.TabIndex = 0;
            this.labelSteps.Text = "количество ходов:";
            // 
            // panelWin
            // 
            this.panelWin.Controls.Add(this.labelResult);
            this.panelWin.Controls.Add(this.buttonNewGame);
            this.panelWin.Controls.Add(this.buttonMenu);
            this.panelWin.Controls.Add(this.pictureBoxWin);
            this.panelWin.Location = new System.Drawing.Point(285, 127);
            this.panelWin.Name = "panelWin";
            this.panelWin.Size = new System.Drawing.Size(561, 450);
            this.panelWin.TabIndex = 4;
            this.panelWin.Visible = false;
            // 
            // labelResult
            // 
            this.labelResult.AutoSize = true;
            this.labelResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelResult.Location = new System.Drawing.Point(14, 33);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(496, 32);
            this.labelResult.TabIndex = 3;
            this.labelResult.Text = "Победа! ты прошел игру за ходов!";
            this.labelResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonNewGame
            // 
            this.buttonNewGame.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.buttonNewGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonNewGame.Location = new System.Drawing.Point(358, 307);
            this.buttonNewGame.Name = "buttonNewGame";
            this.buttonNewGame.Size = new System.Drawing.Size(157, 93);
            this.buttonNewGame.TabIndex = 2;
            this.buttonNewGame.Text = "новая игра";
            this.buttonNewGame.UseVisualStyleBackColor = false;
            this.buttonNewGame.Click += new System.EventHandler(this.buttonNewGame_Click);
            // 
            // buttonMenu
            // 
            this.buttonMenu.BackColor = System.Drawing.Color.Magenta;
            this.buttonMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonMenu.Location = new System.Drawing.Point(40, 307);
            this.buttonMenu.Name = "buttonMenu";
            this.buttonMenu.Size = new System.Drawing.Size(157, 93);
            this.buttonMenu.TabIndex = 1;
            this.buttonMenu.Text = "в меню";
            this.buttonMenu.UseVisualStyleBackColor = false;
            this.buttonMenu.Click += new System.EventHandler(this.buttonMenu_Click);
            // 
            // pictureBoxWin
            // 
            this.pictureBoxWin.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxWin.Image")));
            this.pictureBoxWin.Location = new System.Drawing.Point(-3, 30);
            this.pictureBoxWin.Name = "pictureBoxWin";
            this.pictureBoxWin.Size = new System.Drawing.Size(561, 370);
            this.pictureBoxWin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxWin.TabIndex = 0;
            this.pictureBoxWin.TabStop = false;
            // 
            // dataGridViewTubes
            // 
            this.dataGridViewTubes.AllowUserToAddRows = false;
            this.dataGridViewTubes.AllowUserToDeleteRows = false;
            this.dataGridViewTubes.AllowUserToResizeColumns = false;
            this.dataGridViewTubes.AllowUserToResizeRows = false;
            this.dataGridViewTubes.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridViewTubes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTubes.ColumnHeadersVisible = false;
            this.dataGridViewTubes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TubeA,
            this.None1,
            this.TubeB,
            this.None2,
            this.TubeC});
            this.dataGridViewTubes.Location = new System.Drawing.Point(203, 159);
            this.dataGridViewTubes.Name = "dataGridViewTubes";
            this.dataGridViewTubes.ReadOnly = true;
            this.dataGridViewTubes.RowHeadersVisible = false;
            this.dataGridViewTubes.RowHeadersWidth = 51;
            this.dataGridViewTubes.RowTemplate.Height = 80;
            this.dataGridViewTubes.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dataGridViewTubes.Size = new System.Drawing.Size(716, 405);
            this.dataGridViewTubes.TabIndex = 5;
            this.dataGridViewTubes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewTubes_CellClick);
            // 
            // TubeA
            // 
            this.TubeA.HeaderText = "Column1";
            this.TubeA.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.TubeA.MinimumWidth = 6;
            this.TubeA.Name = "TubeA";
            this.TubeA.ReadOnly = true;
            this.TubeA.Width = 150;
            // 
            // None1
            // 
            this.None1.HeaderText = "Column2";
            this.None1.MinimumWidth = 6;
            this.None1.Name = "None1";
            this.None1.ReadOnly = true;
            this.None1.Width = 50;
            // 
            // TubeB
            // 
            this.TubeB.HeaderText = "Column3";
            this.TubeB.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.TubeB.MinimumWidth = 6;
            this.TubeB.Name = "TubeB";
            this.TubeB.ReadOnly = true;
            this.TubeB.Width = 150;
            // 
            // None2
            // 
            this.None2.HeaderText = "Column4";
            this.None2.MinimumWidth = 6;
            this.None2.Name = "None2";
            this.None2.ReadOnly = true;
            this.None2.Width = 50;
            // 
            // TubeC
            // 
            this.TubeC.HeaderText = "Column5";
            this.TubeC.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.TubeC.MinimumWidth = 6;
            this.TubeC.Name = "TubeC";
            this.TubeC.ReadOnly = true;
            this.TubeC.Width = 150;
            // 
            // GameForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1115, 706);
            this.Controls.Add(this.panelWin);
            this.Controls.Add(this.dataGridViewTubes);
            this.Controls.Add(this.labelSteps);
            this.Controls.Add(this.menuGame);
            this.MainMenuStrip = this.menuGame;
            this.Name = "GameForm";
            this.Text = "игровое поле";
            this.menuGame.ResumeLayout(false);
            this.menuGame.PerformLayout();
            this.panelWin.ResumeLayout(false);
            this.panelWin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxWin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTubes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuGame;
        private System.Windows.Forms.ToolStripMenuItem играToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem новаяИграToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem выходToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сохранитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem назадToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сохранитьТекщийПроцессToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem вернутьсяВГлавноеМенюToolStripMenuItem;
        private System.Windows.Forms.Label labelSteps;
        private System.Windows.Forms.ToolStripMenuItem правилаToolStripMenuItem;
        private System.Windows.Forms.Panel panelWin;
        private System.Windows.Forms.PictureBox pictureBoxWin;
        private System.Windows.Forms.Button buttonNewGame;
        private System.Windows.Forms.Button buttonMenu;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.DataGridView dataGridViewTubes;
        private System.Windows.Forms.DataGridViewImageColumn TubeA;
        private System.Windows.Forms.DataGridViewImageColumn None1;
        private System.Windows.Forms.DataGridViewImageColumn TubeB;
        private System.Windows.Forms.DataGridViewImageColumn None2;
        private System.Windows.Forms.DataGridViewImageColumn TubeC;
    }
}
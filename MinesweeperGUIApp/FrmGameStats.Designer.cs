namespace MinesweeperGUIApp
{
    partial class FrmGameStats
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
            mnsMain = new MenuStrip();
            tsmFile = new ToolStripMenuItem();
            tsmSave = new ToolStripMenuItem();
            tsmLoad = new ToolStripMenuItem();
            tsmExit = new ToolStripMenuItem();
            tsmSort = new ToolStripMenuItem();
            tsmSortByName = new ToolStripMenuItem();
            tsmSortByScore = new ToolStripMenuItem();
            tsmSortByDate = new ToolStripMenuItem();
            lblTitle = new Label();
            dgvStats = new DataGridView();
            btnOk = new Button();
            grpSummary = new GroupBox();
            lblGamesPlayed = new Label();
            lblAverageScore = new Label();
            lblAverageTime = new Label();
            lblBestScore = new Label();
            lblFastestTime = new Label();
            lblTotalTime = new Label();
            fpScores = new ScottPlot.WinForms.FormsPlot();
            mnsMain.SuspendLayout();
            grpSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStats).BeginInit();
            SuspendLayout();
            //
            // mnsMain
            //
            mnsMain.ImageScalingSize = new Size(20, 20);
            mnsMain.Items.AddRange(new ToolStripItem[] { tsmFile, tsmSort });
            mnsMain.Location = new Point(0, 0);
            mnsMain.Name = "mnsMain";
            mnsMain.Size = new Size(760, 28);
            mnsMain.TabIndex = 0;
            //
            // tsmFile
            //
            tsmFile.DropDownItems.AddRange(new ToolStripItem[] { tsmSave, tsmLoad, tsmExit });
            tsmFile.Name = "tsmFile";
            tsmFile.Size = new Size(46, 24);
            tsmFile.Text = "File";
            //
            // tsmSave
            //
            tsmSave.Name = "tsmSave";
            tsmSave.Size = new Size(224, 26);
            tsmSave.Text = "Save";
            tsmSave.Click += TsmSaveClickEH;
            //
            // tsmLoad
            //
            tsmLoad.Name = "tsmLoad";
            tsmLoad.Size = new Size(224, 26);
            tsmLoad.Text = "Load";
            tsmLoad.Click += TsmLoadClickEH;
            //
            // tsmExit
            //
            tsmExit.Name = "tsmExit";
            tsmExit.Size = new Size(224, 26);
            tsmExit.Text = "Exit";
            tsmExit.Click += TsmExitClickEH;
            //
            // tsmSort
            //
            tsmSort.DropDownItems.AddRange(new ToolStripItem[] { tsmSortByName, tsmSortByScore, tsmSortByDate });
            tsmSort.Name = "tsmSort";
            tsmSort.Size = new Size(51, 24);
            tsmSort.Text = "Sort";
            //
            // tsmSortByName
            //
            tsmSortByName.Name = "tsmSortByName";
            tsmSortByName.Size = new Size(224, 26);
            tsmSortByName.Text = "By Name";
            tsmSortByName.Click += TsmSortByNameClickEH;
            //
            // tsmSortByScore
            //
            tsmSortByScore.Name = "tsmSortByScore";
            tsmSortByScore.Size = new Size(224, 26);
            tsmSortByScore.Text = "By Score";
            tsmSortByScore.Click += TsmSortByScoreClickEH;
            //
            // tsmSortByDate
            //
            tsmSortByDate.Name = "tsmSortByDate";
            tsmSortByDate.Size = new Size(224, 26);
            tsmSortByDate.Text = "By Date";
            tsmSortByDate.Click += TsmSortByDateClickEH;
            //
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitle.Location = new Point(12, 34);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(100, 25);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "High Scores";
            // 
            // dgvStats
            //
            dgvStats.AllowUserToAddRows = false;
            dgvStats.AllowUserToDeleteRows = false;
            dgvStats.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvStats.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStats.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStats.Location = new Point(12, 66);
            dgvStats.Name = "dgvStats";
            dgvStats.ReadOnly = true;
            dgvStats.RowHeadersVisible = false;
            dgvStats.RowHeadersWidth = 51;
            dgvStats.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStats.Size = new Size(736, 220);
            dgvStats.TabIndex = 1;
            // 
            // btnOk
            // 
            btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOk.Location = new Point(654, 714);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(94, 32);
            btnOk.TabIndex = 3;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += BtnOkClickEH;
            // 
            // grpSummary
            // 
            grpSummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpSummary.Controls.Add(lblGamesPlayed);
            grpSummary.Controls.Add(lblAverageScore);
            grpSummary.Controls.Add(lblAverageTime);
            grpSummary.Controls.Add(lblBestScore);
            grpSummary.Controls.Add(lblFastestTime);
            grpSummary.Controls.Add(lblTotalTime);
            grpSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpSummary.Location = new Point(12, 294);
            grpSummary.Name = "grpSummary";
            grpSummary.Size = new Size(736, 86);
            grpSummary.TabIndex = 4;
            grpSummary.TabStop = false;
            grpSummary.Text = "Statistics";
            // 
            // lblGamesPlayed
            // 
            lblGamesPlayed.AutoSize = true;
            lblGamesPlayed.Font = new Font("Segoe UI", 10F);
            lblGamesPlayed.Location = new Point(14, 26);
            lblGamesPlayed.Name = "lblGamesPlayed";
            lblGamesPlayed.Size = new Size(117, 23);
            lblGamesPlayed.TabIndex = 0;
            lblGamesPlayed.Text = "Games played: 0";
            // 
            // lblAverageScore
            // 
            lblAverageScore.AutoSize = true;
            lblAverageScore.Font = new Font("Segoe UI", 10F);
            lblAverageScore.Location = new Point(254, 26);
            lblAverageScore.Name = "lblAverageScore";
            lblAverageScore.Size = new Size(150, 23);
            lblAverageScore.TabIndex = 1;
            lblAverageScore.Text = "Average points: 0";
            // 
            // lblAverageTime
            // 
            lblAverageTime.AutoSize = true;
            lblAverageTime.Font = new Font("Segoe UI", 10F);
            lblAverageTime.Location = new Point(494, 26);
            lblAverageTime.Name = "lblAverageTime";
            lblAverageTime.Size = new Size(185, 23);
            lblAverageTime.TabIndex = 2;
            lblAverageTime.Text = "Average time: 00:00";
            // 
            // lblBestScore
            // 
            lblBestScore.AutoSize = true;
            lblBestScore.Font = new Font("Segoe UI", 10F);
            lblBestScore.Location = new Point(14, 54);
            lblBestScore.Name = "lblBestScore";
            lblBestScore.Size = new Size(180, 23);
            lblBestScore.TabIndex = 3;
            lblBestScore.Text = "Best / lowest score: 0 / 0";
            // 
            // lblFastestTime
            // 
            lblFastestTime.AutoSize = true;
            lblFastestTime.Font = new Font("Segoe UI", 10F);
            lblFastestTime.Location = new Point(254, 54);
            lblFastestTime.Name = "lblFastestTime";
            lblFastestTime.Size = new Size(160, 23);
            lblFastestTime.TabIndex = 4;
            lblFastestTime.Text = "Fastest win: 00:00";
            // 
            // lblTotalTime
            // 
            lblTotalTime.AutoSize = true;
            lblTotalTime.Font = new Font("Segoe UI", 10F);
            lblTotalTime.Location = new Point(494, 54);
            lblTotalTime.Name = "lblTotalTime";
            lblTotalTime.Size = new Size(180, 23);
            lblTotalTime.TabIndex = 5;
            lblTotalTime.Text = "Total time played: 00:00";
            // 
            // fpScores
            // 
            fpScores.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            fpScores.Location = new Point(12, 388);
            fpScores.Name = "fpScores";
            fpScores.Size = new Size(736, 316);
            fpScores.TabIndex = 5;
            // 
            // FrmGameStats
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 760);
            MinimumSize = new Size(700, 700);
            Controls.Add(fpScores);
            Controls.Add(grpSummary);
            Controls.Add(btnOk);
            Controls.Add(dgvStats);
            Controls.Add(lblTitle);
            Controls.Add(mnsMain);
            MainMenuStrip = mnsMain;
            Name = "FrmGameStats";
            StartPosition = FormStartPosition.CenterParent;
            Text = "High Scores";
            Load += FrmGameStatsLoadEH;
            mnsMain.ResumeLayout(false);
            mnsMain.PerformLayout();
            grpSummary.ResumeLayout(false);
            grpSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStats).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mnsMain;
        private ToolStripMenuItem tsmFile;
        private ToolStripMenuItem tsmSave;
        private ToolStripMenuItem tsmLoad;
        private ToolStripMenuItem tsmExit;
        private ToolStripMenuItem tsmSort;
        private ToolStripMenuItem tsmSortByName;
        private ToolStripMenuItem tsmSortByScore;
        private ToolStripMenuItem tsmSortByDate;
        private Label lblTitle;
        private DataGridView dgvStats;
        private Button btnOk;
        private GroupBox grpSummary;
        private Label lblGamesPlayed;
        private Label lblAverageScore;
        private Label lblAverageTime;
        private Label lblBestScore;
        private Label lblFastestTime;
        private Label lblTotalTime;
        private ScottPlot.WinForms.FormsPlot fpScores;
    }
}

namespace MinesweeperGUIApp
{
    partial class FrmGame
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
            components = new System.ComponentModel.Container();
            mnsGame = new MenuStrip();
            tsmGame = new ToolStripMenuItem();
            tsmSaveGame = new ToolStripMenuItem();
            tsmClose = new ToolStripMenuItem();
            tsmTheme = new ToolStripMenuItem();
            tsmThemeClassic = new ToolStripMenuItem();
            tsmThemeDark = new ToolStripMenuItem();
            tsmThemeWinterHoliday = new ToolStripMenuItem();
            lblTime = new Label();
            lblBombs = new Label();
            lblRewards = new Label();
            lblMessage = new Label();
            pnlBoard = new Panel();
            btnUseHint = new Button();
            btnNewGame = new Button();
            tmrGame = new System.Windows.Forms.Timer(components);
            mnsGame.SuspendLayout();
            SuspendLayout();
            //
            // mnsGame
            //
            mnsGame.ImageScalingSize = new Size(20, 20);
            mnsGame.Items.AddRange(new ToolStripItem[] { tsmGame, tsmTheme });
            mnsGame.Location = new Point(0, 0);
            mnsGame.Name = "mnsGame";
            mnsGame.Size = new Size(640, 28);
            mnsGame.TabIndex = 7;
            //
            // tsmGame
            //
            tsmGame.DropDownItems.AddRange(new ToolStripItem[] { tsmSaveGame, tsmClose });
            tsmGame.Name = "tsmGame";
            tsmGame.Size = new Size(62, 24);
            tsmGame.Text = "Game";
            //
            // tsmSaveGame
            //
            tsmSaveGame.Name = "tsmSaveGame";
            tsmSaveGame.ShortcutKeys = Keys.Control | Keys.S;
            tsmSaveGame.Size = new Size(224, 26);
            tsmSaveGame.Text = "Save Game...";
            tsmSaveGame.Click += TsmSaveGameClickEH;
            //
            // tsmClose
            //
            tsmClose.Name = "tsmClose";
            tsmClose.Size = new Size(224, 26);
            tsmClose.Text = "Close / New Game";
            tsmClose.Click += BtnNewGameClickEH;
            //
            // tsmTheme
            //
            tsmTheme.DropDownItems.AddRange(new ToolStripItem[] { tsmThemeClassic, tsmThemeDark, tsmThemeWinterHoliday });
            tsmTheme.Name = "tsmTheme";
            tsmTheme.Size = new Size(68, 24);
            tsmTheme.Text = "Theme";
            //
            // tsmThemeClassic
            //
            tsmThemeClassic.Name = "tsmThemeClassic";
            tsmThemeClassic.Size = new Size(224, 26);
            tsmThemeClassic.Text = "Classic";
            tsmThemeClassic.Click += TsmThemeClickEH;
            //
            // tsmThemeDark
            //
            tsmThemeDark.Name = "tsmThemeDark";
            tsmThemeDark.Size = new Size(224, 26);
            tsmThemeDark.Text = "Dark";
            tsmThemeDark.Click += TsmThemeClickEH;
            //
            // tsmThemeWinterHoliday
            //
            tsmThemeWinterHoliday.Name = "tsmThemeWinterHoliday";
            tsmThemeWinterHoliday.Size = new Size(224, 26);
            tsmThemeWinterHoliday.Text = "Winter Holiday";
            tsmThemeWinterHoliday.Click += TsmThemeClickEH;
            //
            // lblTime
            //
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTime.Location = new Point(20, 43);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(92, 20);
            lblTime.TabIndex = 0;
            lblTime.Text = "Time: 00:00";
            //
            // lblBombs
            //
            lblBombs.AutoSize = true;
            lblBombs.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBombs.Location = new Point(190, 43);
            lblBombs.Name = "lblBombs";
            lblBombs.Size = new Size(152, 20);
            lblBombs.TabIndex = 1;
            lblBombs.Text = "Bombs: 0   Flags: 0";
            //
            // lblRewards
            //
            lblRewards.AutoSize = true;
            lblRewards.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRewards.Location = new Point(440, 43);
            lblRewards.Name = "lblRewards";
            lblRewards.Size = new Size(63, 20);
            lblRewards.TabIndex = 2;
            lblRewards.Text = "Hints: 0";
            //
            // lblMessage
            //
            lblMessage.Font = new Font("Segoe UI", 10F);
            lblMessage.Location = new Point(20, 73);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(600, 25);
            lblMessage.TabIndex = 3;
            lblMessage.Text = "Message";
            lblMessage.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlBoard
            //
            pnlBoard.Location = new Point(20, 106);
            pnlBoard.Name = "pnlBoard";
            pnlBoard.Size = new Size(600, 600);
            pnlBoard.TabIndex = 4;
            //
            // btnUseHint
            //
            btnUseHint.Enabled = false;
            btnUseHint.Location = new Point(20, 720);
            btnUseHint.Name = "btnUseHint";
            btnUseHint.Size = new Size(180, 40);
            btnUseHint.TabIndex = 5;
            btnUseHint.Text = "Use Hint";
            btnUseHint.UseVisualStyleBackColor = true;
            btnUseHint.Click += BtnUseHintClickEH;
            //
            // btnNewGame
            //
            btnNewGame.Location = new Point(440, 720);
            btnNewGame.Name = "btnNewGame";
            btnNewGame.Size = new Size(180, 40);
            btnNewGame.TabIndex = 6;
            btnNewGame.Text = "Close / New Game";
            btnNewGame.UseVisualStyleBackColor = true;
            btnNewGame.Click += BtnNewGameClickEH;
            //
            // tmrGame
            //
            tmrGame.Interval = 1000;
            tmrGame.Tick += TmrGameTickEH;
            //
            // FrmGame
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 776);
            Controls.Add(btnNewGame);
            Controls.Add(btnUseHint);
            Controls.Add(pnlBoard);
            Controls.Add(lblMessage);
            Controls.Add(lblRewards);
            Controls.Add(lblBombs);
            Controls.Add(lblTime);
            Controls.Add(mnsGame);
            Font = new Font("Segoe UI", 10F);
            MainMenuStrip = mnsGame;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmGame";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Minesweeper";
            mnsGame.ResumeLayout(false);
            mnsGame.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mnsGame;
        private ToolStripMenuItem tsmGame;
        private ToolStripMenuItem tsmSaveGame;
        private ToolStripMenuItem tsmClose;
        private ToolStripMenuItem tsmTheme;
        private ToolStripMenuItem tsmThemeClassic;
        private ToolStripMenuItem tsmThemeDark;
        private ToolStripMenuItem tsmThemeWinterHoliday;
        private Label lblTime;
        private Label lblBombs;
        private Label lblRewards;
        private Label lblMessage;
        private Panel pnlBoard;
        private Button btnUseHint;
        private Button btnNewGame;
        private System.Windows.Forms.Timer tmrGame;
    }
}

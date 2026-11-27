/*
 * Bing Shaw Lim
 * CST-250
 * 11/07/2026 (updated 11/18/2026 for Milestone 5 and 11/27/2026 for Milestone 6)
 * Minesweeper GUI - Milestones 4, 5, and 6
 * Resources: CST-250 Project Milestone Guide (Grand Canyon University, 2025)
 */

using MinesweeperClassLibrary.Models;
using MinesweeperClassLibrary.Services.BusinessLogicLayer;
using MinesweeperClassLibrary.Services.BusinessLogicLayer.Themes;

namespace MinesweeperGUIApp
{
    /// <summary>
    /// Start form. Gets the board size (track bar) and difficulty (radio buttons) from the
    /// player, then passes them to FrmGame. Closing FrmGame brings the player back here.
    /// Milestone 5: owns one game stats service so the high score list lasts for every
    /// game played while the app is open.
    /// Milestone 6: the player picks a theme here and can resume a saved game.
    /// </summary>
    public partial class FrmStart : Form
    {
        // File types offered by the resume dialog
        private const string SaveFileFilter = "Minesweeper saved game (*.json)|*.json|All files (*.*)|*.*";

        // Class level variables: one stats list shared by every game in this session
        private readonly IGameStatService _statService = new GameStatService();
        // Milestone 6: Save and Resume, and the theme chosen by the player
        private readonly IGameSaveService _gameSaveService = new GameSaveService();
        private ThemeBase _theme = new ClassicTheme();

        /// <summary>
        /// Default constructor for FrmStart
        /// </summary>
        public FrmStart()
        {
            InitializeComponent();
            // Milestone 6: fill the theme list from the business logic layer (selects Classic)
            cmbTheme.DataSource = ThemeBase.GetThemeNames();
            ThemePainter.Apply(this, _theme);
            // Show the starting size and bomb count
            UpdateBombPreview();
        }

        /// <summary>
        /// Value changed event handler for the size track bar
        /// </summary>
        /// <param name="sender">trbSize</param>
        /// <param name="e">Event arguments</param>
        private void TrbSizeValueChangedEH(object sender, EventArgs e)
        {
            UpdateBombPreview();
        } // End of TrbSizeValueChangedEH method

        /// <summary>
        /// Checked changed event handler for the three difficulty radio buttons
        /// </summary>
        /// <param name="sender">rdoEasy, rdoMedium, or rdoHard</param>
        /// <param name="e">Event arguments</param>
        private void RdoDifficultyCheckedChangedEH(object sender, EventArgs e)
        {
            UpdateBombPreview();
        } // End of RdoDifficultyCheckedChangedEH method

        /// <summary>
        /// Milestone 6: selected index changed event handler for the theme drop-down.
        /// Turns the name into a theme object and repaints this form with it.
        /// </summary>
        /// <param name="sender">cmbTheme</param>
        /// <param name="e">Event arguments</param>
        private void CmbThemeSelectedIndexChangedEH(object sender, EventArgs e)
        {
            _theme = ThemeBase.FromName(cmbTheme.SelectedItem as string);
            ThemePainter.Apply(this, _theme);
        } // End of CmbThemeSelectedIndexChangedEH method

        /// <summary>
        /// Show the chosen size and how many bombs that size and difficulty will have.
        /// The bomb count comes from the business logic layer (DifficultyBase subclasses).
        /// </summary>
        private void UpdateBombPreview()
        {
            // Declare and initialize
            int size = trbSize.Value;
            DifficultyBase difficulty = DifficultyBase.FromLevel(GetSelectedDifficulty());

            lblSizeValue.Text = $"{size} x {size}";
            lblBombPreview.Text = $"{difficulty.Name}: {difficulty.CalculateBombCount(size)} bombs on {size * size} cells";
        } // End of UpdateBombPreview method

        /// <summary>
        /// Turn the checked radio button into a difficulty level
        /// </summary>
        /// <returns>1 = easy, 2 = medium, 3 = hard</returns>
        private int GetSelectedDifficulty()
        {
            if (rdoHard.Checked)
            {
                return 3;
            }
            if (rdoMedium.Checked)
            {
                return 2;
            }
            return 1;
        } // End of GetSelectedDifficulty method

        /// <summary>
        /// Click event handler for btnStartGame: pass the size, difficulty, and theme to FrmGame
        /// </summary>
        /// <param name="sender">btnStartGame</param>
        /// <param name="e">Event arguments</param>
        private void BtnStartGameClickEH(object sender, EventArgs e)
        {
            PlayGame(new FrmGame(trbSize.Value, GetSelectedDifficulty(), _statService, _theme));
        } // End of BtnStartGameClickEH method

        /// <summary>
        /// Milestone 6: click event handler for btnResumeGame. Loads a saved game through the
        /// business logic layer, rebuilds the board, and continues it with the saved theme.
        /// </summary>
        /// <param name="sender">btnResumeGame</param>
        /// <param name="e">Event arguments</param>
        private void BtnResumeGameClickEH(object sender, EventArgs e)
        {
            // Declare and initialize
            SavedGameModel? saved;
            BoardModel board;

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Resume a saved game";
                openFileDialog.Filter = SaveFileFilter;
                if (openFileDialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                saved = _gameSaveService.LoadGame(openFileDialog.FileName);
            }
            // The BLL returns null for a missing, broken, or finished game
            if (saved == null)
            {
                MessageBox.Show("That file is not a saved Minesweeper game that can be resumed.",
                    "Resume Game", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            board = _gameSaveService.RestoreBoard(saved);
            // Use the theme the game was saved with
            SelectTheme(saved.ThemeName);
            PlayGame(new FrmGame(board, saved.RewardsUsed, _statService, _theme));
        } // End of BtnResumeGameClickEH method

        /// <summary>
        /// Hide this form while a game is played, then come back. The theme picked during the
        /// game (Theme menu) is kept for the next game.
        /// </summary>
        /// <param name="frmGame">A new or resumed game</param>
        private void PlayGame(FrmGame frmGame)
        {
            using (frmGame)
            {
                Hide();
                frmGame.ShowDialog();
                SelectTheme(frmGame.CurrentTheme.Name);
            }
            // The game form closed, so come back to the start form
            Show();
        } // End of PlayGame method

        /// <summary>
        /// Select a theme in the drop-down (this also repaints the form)
        /// </summary>
        /// <param name="themeName">The theme name; an unknown name selects Classic</param>
        private void SelectTheme(string themeName)
        {
            cmbTheme.SelectedItem = ThemeBase.FromName(themeName).Name;
        } // End of SelectTheme method

        /// <summary>
        /// Click event handler for btnHighScores: open Form4 to view, sort, save, or load the stats
        /// </summary>
        /// <param name="sender">btnHighScores</param>
        /// <param name="e">Event arguments</param>
        private void BtnHighScoresClickEH(object sender, EventArgs e)
        {
            using (FrmGameStats frmGameStats = new FrmGameStats(_statService))
            {
                frmGameStats.ShowDialog(this);
            }
        } // End of BtnHighScoresClickEH method

        /// <summary>
        /// Click event handler for btnExit: close the application
        /// </summary>
        /// <param name="sender">btnExit</param>
        /// <param name="e">Event arguments</param>
        private void BtnExitClickEH(object sender, EventArgs e)
        {
            Close();
        } // End of BtnExitClickEH method
    }
}

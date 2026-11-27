/*
 * Bing Shaw Lim
 * CST-250
 * 11/07/2026 (updated 11/18/2026 for Milestone 5 and 11/27/2026 for Milestone 6)
 * Minesweeper GUI - Milestones 4, 5, and 6
 * Resources: CST-250 Project Milestone Guide (Grand Canyon University, 2025);
 *            CST-250 Activity 2 Guide (button grid technique from the Chessboard app)
 */

using MinesweeperClassLibrary.Models;
using MinesweeperClassLibrary.Services.BusinessLogicLayer;
using MinesweeperClassLibrary.Services.BusinessLogicLayer.Themes;

namespace MinesweeperGUIApp
{
    /// <summary>
    /// Game form. A panel holds a grid of buttons that mirrors board.Cells. The form only
    /// draws the board and passes moves to IBoardService; every game rule stays in the BLL.
    /// Left click visits a cell (a cell with no bomb neighbors opens its whole empty area
    /// through the Milestone 3 recursive FloodFill), right click places or removes a flag.
    /// Milestone 6: Game > Save Game writes the game to a JSON file, and the Theme menu
    /// repaints the form and every cell with the chosen theme.
    /// </summary>
    public partial class FrmGame : Form
    {
        // Class level variables
        private IBoardService _boardService;
        private BoardModel _board;
        private Button[,] _buttons;
        private int _rewardsUsed;
        private bool _isGameOver;
        // Milestone 5: shared high score list from FrmStart
        private readonly IGameStatService _statService;
        // Milestone 6: Save and Resume, and the current theme
        private readonly IGameSaveService _gameSaveService;
        private ThemeBase _theme;
        // File types offered by the save dialog
        private const string SaveFileFilter = "Minesweeper saved game (*.json)|*.json";

        // Milestone 6: the asset images, loaded once so the faces can be rebuilt for any theme
        private Image? _tileImage;
        private Image? _flagImage;
        private Image? _bombImage;

        // Button faces built from the game assets (null if an asset file is missing)
        private Image? _tileFace;
        private Image? _flagFace;
        private Image? _bombFace;
        private Image? _bombHitFace;

        /// <summary>
        /// Constructor for a new game
        /// </summary>
        /// <param name="size">Length and width of the board (from FrmStart)</param>
        /// <param name="difficulty">1 = easy, 2 = medium, 3 = hard (from FrmStart)</param>
        /// <param name="statService">High score list shared by every game (Milestone 5)</param>
        /// <param name="theme">Theme chosen on the start form (Milestone 6)</param>
        public FrmGame(int size, int difficulty, IGameStatService statService, ThemeBase theme)
            : this(CreateBoard(size, difficulty), 0, statService, theme,
                "Left click to visit a cell. Right click to place or remove a flag.")
        {
        }

        /// <summary>
        /// Milestone 6: constructor for a resumed game. The board was rebuilt from a save file
        /// by GameSaveService, so its clock continues from the saved time.
        /// </summary>
        /// <param name="board">The restored board</param>
        /// <param name="rewardsUsed">Hints already used before the game was saved</param>
        /// <param name="statService">High score list shared by every game</param>
        /// <param name="theme">Theme the game was saved with</param>
        public FrmGame(BoardModel board, int rewardsUsed, IGameStatService statService, ThemeBase theme)
            : this(board, rewardsUsed, statService, theme, "Game resumed. Pick up where you left off.")
        {
        }

        /// <summary>
        /// Shared constructor: sets up the services, the grid of buttons, the theme, and the clock
        /// </summary>
        /// <param name="board">A new or restored board</param>
        /// <param name="rewardsUsed">Hints already used</param>
        /// <param name="statService">High score list shared by every game</param>
        /// <param name="theme">The theme to paint the game with</param>
        /// <param name="startMessage">First message shown to the player</param>
        private FrmGame(BoardModel board, int rewardsUsed, IGameStatService statService, ThemeBase theme, string startMessage)
        {
            InitializeComponent();
            _statService = statService;

            // The form depends on the service abstractions, not the concrete classes
            _boardService = new BoardService();
            _gameSaveService = new GameSaveService();
            _board = board;
            _buttons = new Button[board.Size, board.Size];
            _rewardsUsed = rewardsUsed;
            _isGameOver = false;
            _theme = theme;

            // Build the grid of buttons, load the assets, then paint everything in the theme
            SetUpButtons();
            LoadAssets();
            ApplyTheme(theme);
            UpdateStatusLabels();
            ShowElapsedTime();
            lblMessage.Text = startMessage;

            // Start the clock (StartTime was set when the board was created or restored)
            tmrGame.Start();
        }

        /// <summary>
        /// Milestone 6: the theme in use, so the start form can keep it for the next game
        /// </summary>
        public ThemeBase CurrentTheme => _theme;

        /// <summary>
        /// Create a board and let the business logic layer place the bombs and reward
        /// and count the neighbors
        /// </summary>
        /// <param name="size">Length and width of the board</param>
        /// <param name="difficulty">1 = easy, 2 = medium, 3 = hard</param>
        /// <returns>A board that is ready to play</returns>
        private static BoardModel CreateBoard(int size, int difficulty)
        {
            // Declare and initialize
            IBoardService boardService = new BoardService();
            BoardModel board = new BoardModel(size);
            board.Difficulty = difficulty;

            // The BLL does all the setup work
            boardService.SetupBombs(board);
            boardService.SetupRewards(board, 1);
            boardService.CountBombsNearby(board);
            // Start the clock now that the board is ready
            board.StartTime = DateTime.Now;
            return board;
        } // End of CreateBoard method

        /// <summary>
        /// Fill the panel with a grid of buttons that mirrors the board (same technique as
        /// the Activity 2 Chessboard app)
        /// </summary>
        private void SetUpButtons()
        {
            // Calculate the size of each button from the panel size
            int buttonSize = pnlBoard.Width / _board.Size;
            // Numbers fill about 40% of a button. Pixels are converted to points with the
            // screen DPI so the text fits on any display scaling.
            float fontSize = Math.Max(7F, buttonSize * 0.4F * 72F / DeviceDpi);

            // Shrink the panel so the grid fits exactly
            pnlBoard.Width = buttonSize * _board.Size;
            pnlBoard.Height = pnlBoard.Width;

            // Loop through the grid
            for (int row = 0; row < _board.Size; row++)
            {
                for (int col = 0; col < _board.Size; col++)
                {
                    Button button = new Button();
                    button.Width = buttonSize;
                    button.Height = buttonSize;
                    // Columns go across, rows go down
                    button.Left = col * buttonSize;
                    button.Top = row * buttonSize;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderColor = Color.DimGray;
                    button.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
                    button.BackgroundImageLayout = ImageLayout.Stretch;
                    button.TabStop = false;
                    // Store the location of the button in its Tag
                    button.Tag = new Point(row, col);
                    // MouseUp tells us which mouse button was used
                    button.MouseUp += BtnCellMouseUpEH;

                    _buttons[row, col] = button;
                    pnlBoard.Controls.Add(button);
                }
            }

            // Line the bottom buttons up under the board so nothing overlaps at any size or scaling
            btnUseHint.Top = pnlBoard.Bottom + 14;
            btnNewGame.Top = pnlBoard.Bottom + 14;
            btnNewGame.Left = pnlBoard.Right - btnNewGame.Width;
            ClientSize = new Size(Math.Max(ClientSize.Width, pnlBoard.Right + 20), btnNewGame.Bottom + 16);
        } // End of SetUpButtons method

        /// <summary>
        /// Load the game assets once. Milestone 6: the faces are built from them in
        /// BuildFaces, because every theme needs its own faces.
        /// </summary>
        private void LoadAssets()
        {
            // Declare and initialize
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");

            try
            {
                _tileImage = LoadImage(Path.Combine(folder, "tile.png"));
                _flagImage = LoadImage(Path.Combine(folder, "flag.png"));
                _bombImage = LoadImage(Path.Combine(folder, "bomb.png"));
            }
            catch (Exception)
            {
                // If an asset is missing the game still works with the text scheme (F, B, numbers)
                _tileImage = null;
                _flagImage = null;
                _bombImage = null;
            }
        } // End of LoadAssets method

        /// <summary>
        /// Copy an image file into memory so the file is not kept locked while the game runs
        /// </summary>
        /// <param name="path">Full path of the image file</param>
        /// <returns>The image</returns>
        private static Image LoadImage(string path)
        {
            using (Image image = Image.FromFile(path))
            {
                return new Bitmap(image);
            }
        } // End of LoadImage method

        /// <summary>
        /// Milestone 6: build one face image for each kind of cell in the theme's colors.
        /// The Classic theme uses the tile.png image; the other themes draw their own tile.
        /// </summary>
        /// <param name="theme">The theme to build the faces for</param>
        private void BuildFaces(ThemeBase theme)
        {
            // Declare and initialize
            int faceSize = _buttons[0, 0].Width;
            Image? oldTileFace = _tileFace;
            Image? oldFlagFace = _flagFace;
            Image? oldBombFace = _bombFace;
            Image? oldBombHitFace = _bombHitFace;

            if (_tileImage == null || _flagImage == null || _bombImage == null)
            {
                // No assets: UpdateButtonFaces falls back to the text scheme
                _tileFace = null;
                _flagFace = null;
                _bombFace = null;
                _bombHitFace = null;
            }
            else
            {
                // A theme either uses the tile image or gets a tile drawn in its own color
                using (Image tile = theme.UsesTileImage ? new Bitmap(_tileImage) : DrawTile(faceSize, theme.HiddenCellColor))
                {
                    _tileFace = BuildFace(faceSize, tile, null, theme.HiddenCellColor);
                    _flagFace = BuildFace(faceSize, tile, _flagImage, theme.HiddenCellColor);
                }
                _bombFace = BuildFace(faceSize, null, _bombImage, theme.RevealedCellColor);
                _bombHitFace = BuildFace(faceSize, null, _bombImage, theme.BombHitColor);
            }
            // The buttons now show the new faces, so the old ones can be released
            oldTileFace?.Dispose();
            oldFlagFace?.Dispose();
            oldBombFace?.Dispose();
            oldBombHitFace?.Dispose();
        } // End of BuildFaces method

        /// <summary>
        /// Milestone 6: draw a raised tile in any color: a lighter top and left edge and a
        /// darker bottom and right edge, like the classic tile image
        /// </summary>
        /// <param name="size">Width and height of the tile in pixels</param>
        /// <param name="color">Main color of the tile</param>
        /// <returns>The tile image</returns>
        private static Image DrawTile(int size, Color color)
        {
            // Declare and initialize
            Bitmap tile = new Bitmap(size, size);
            int edge = Math.Max(2, size / 10);

            using (Graphics graphics = Graphics.FromImage(tile))
            using (SolidBrush light = new SolidBrush(ControlPaint.Light(color, 0.6F)))
            using (SolidBrush dark = new SolidBrush(ControlPaint.Dark(color, 0.2F)))
            using (SolidBrush face = new SolidBrush(color))
            {
                // Lighter top-left triangle, darker bottom-right triangle, then the flat face
                graphics.FillPolygon(light, new[] { new Point(0, 0), new Point(size, 0), new Point(0, size) });
                graphics.FillPolygon(dark, new[] { new Point(size, 0), new Point(size, size), new Point(0, size) });
                graphics.FillRectangle(face, edge, edge, size - (2 * edge), size - (2 * edge));
            }
            return tile;
        } // End of DrawTile method

        /// <summary>
        /// Draw a square face: a background color, an optional tile image, and an optional icon
        /// </summary>
        /// <param name="size">Width and height of the face in pixels</param>
        /// <param name="background">Tile image to stretch over the face, or null</param>
        /// <param name="icon">Icon to draw in the middle, or null</param>
        /// <param name="backColor">Color behind everything</param>
        /// <returns>The finished face image</returns>
        private static Image BuildFace(int size, Image? background, Image? icon, Color backColor)
        {
            Bitmap face = new Bitmap(size, size);
            using (Graphics graphics = Graphics.FromImage(face))
            {
                graphics.Clear(backColor);
                if (background != null)
                {
                    graphics.DrawImage(background, 0, 0, size, size);
                }
                if (icon != null)
                {
                    // Leave a small margin around the icon
                    int margin = size / 7;
                    graphics.DrawImage(icon, margin, margin, size - (2 * margin), size - (2 * margin));
                }
            }
            return face;
        } // End of BuildFace method

        /// <summary>
        /// Update every button face from the board.Cells properties.
        /// Unvisited = gray tile, flagged = flag (F), bomb = bomb (B),
        /// visited = blank or the number of neighboring bombs.
        /// </summary>
        /// <param name="revealAll">True when the game is over, so every bomb is shown</param>
        private void UpdateButtonFaces(bool revealAll)
        {
            for (int row = 0; row < _board.Size; row++)
            {
                for (int col = 0; col < _board.Size; col++)
                {
                    CellModel cell = _board.Cells[row, col];
                    Button button = _buttons[row, col];
                    button.Text = "";
                    button.BackgroundImage = null;

                    if (cell.IsVisited && cell.IsBomb)
                    {
                        // The bomb the player hit
                        ShowFace(button, _bombHitFace, "B", _theme.BombHitColor, _theme.TextColor);
                    }
                    else if (revealAll && cell.IsBomb && !cell.IsFlagged)
                    {
                        // Game over: show the bombs that were still hidden
                        ShowFace(button, _bombFace, "B", _theme.RevealedCellColor, _theme.TextColor);
                    }
                    else if (cell.IsFlagged)
                    {
                        // A flag placed by the player (or by the Hint reward)
                        ShowFace(button, _flagFace, "F", _theme.HiddenCellColor, Color.Red);
                    }
                    else if (!cell.IsVisited)
                    {
                        // Not visited yet: gray
                        ShowFace(button, _tileFace, "", _theme.HiddenCellColor, _theme.TextColor);
                    }
                    else
                    {
                        // A cleared cell: blank or the number of neighboring bombs
                        button.BackColor = _theme.RevealedCellColor;
                        if (cell.NumberOfBombNeighbors > 0)
                        {
                            button.Text = cell.NumberOfBombNeighbors.ToString();
                            // Milestone 6: each theme picks its own number colors (polymorphism)
                            button.ForeColor = _theme.GetNumberColor(cell.NumberOfBombNeighbors);
                        }
                    }
                }
            }
        } // End of UpdateButtonFaces method

        /// <summary>
        /// Show an image face on a button, or fall back to text when the asset is missing
        /// </summary>
        /// <param name="button">The button to draw</param>
        /// <param name="face">The face image, or null</param>
        /// <param name="fallbackText">Text to show if there is no image</param>
        /// <param name="backColor">Background color</param>
        /// <param name="foreColor">Text color</param>
        private static void ShowFace(Button button, Image? face, string fallbackText, Color backColor, Color foreColor)
        {
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            if (face != null)
            {
                button.BackgroundImage = face;
            }
            else
            {
                button.Text = fallbackText;
            }
        } // End of ShowFace method

        /// <summary>
        /// Mouse up event handler for every cell button: left click visits, right click flags
        /// </summary>
        /// <param name="sender">The cell button that was clicked</param>
        /// <param name="e">Mouse event arguments (which mouse button)</param>
        private void BtnCellMouseUpEH(object? sender, MouseEventArgs e)
        {
            // Ignore clicks after the game has ended
            if (_isGameOver || sender is not Button button || button.Tag is not Point location)
            {
                return;
            }
            int row = location.X;
            int col = location.Y;
            MoveResult result;

            // Send the move to the business logic layer
            if (e.Button == MouseButtons.Right)
            {
                result = _boardService.ToggleFlag(_board, row, col);
            }
            else if (e.Button == MouseButtons.Left)
            {
                result = _boardService.VisitCell(_board, row, col);
            }
            else
            {
                return;
            }

            // Show what happened, redraw the board, and check for a win or loss
            ShowMoveMessage(result, row, col);
            UpdateButtonFaces(false);
            UpdateStatusLabels();
            CheckGameState();
        } // End of BtnCellMouseUpEH method

        /// <summary>
        /// Turn a MoveResult from the BLL into a message for the player
        /// </summary>
        /// <param name="result">What the move did</param>
        /// <param name="row">Row of the cell</param>
        /// <param name="col">Column of the cell</param>
        private void ShowMoveMessage(MoveResult result, int row, int col)
        {
            lblMessage.Text = result switch
            {
                MoveResult.SafeCellVisited => $"Cell {row}, {col} is safe.",
                MoveResult.AreaRevealed => $"Cell {row}, {col} had no bombs nearby, so the empty area opened up.",
                MoveResult.AreaRevealedWithReward => $"The empty area around {row}, {col} opened up and held a special reward! You earned a Hint.",
                MoveResult.RewardCollected => $"Cell {row}, {col} had a special reward! You earned a Hint.",
                MoveResult.BombHit => $"Cell {row}, {col} was a bomb!",
                MoveResult.AlreadyVisited => $"Cell {row}, {col} is already cleared.",
                MoveResult.CellIsFlagged => $"Cell {row}, {col} is flagged. Right click to remove the flag first.",
                MoveResult.FlagPlaced => $"Flag placed on {row}, {col}.",
                MoveResult.FlagRemoved => $"Flag removed from {row}, {col}.",
                _ => "That cell is not on the board."
            };

            // A reward is worth a pop-up so the player notices the Hint button
            if (result == MoveResult.RewardCollected || result == MoveResult.AreaRevealedWithReward)
            {
                MessageBox.Show("You found the special reward! Click Use Hint to have one bomb flagged for you.",
                    "Reward", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        } // End of ShowMoveMessage method

        /// <summary>
        /// Ask the BLL for the game state and end the game on a win or loss
        /// </summary>
        private void CheckGameState()
        {
            GameState state = _boardService.DetermineGameState(_board);
            if (state != GameState.InProgress)
            {
                EndGame(state);
            }
        } // End of CheckGameState method

        /// <summary>
        /// Stop the game: stop the clock, show every bomb, and show the result and score
        /// </summary>
        /// <param name="state">Won or Lost</param>
        private void EndGame(GameState state)
        {
            // Declare and initialize
            _isGameOver = true;
            tmrGame.Stop();
            btnUseHint.Enabled = false;
            // Milestone 6: a finished game cannot be saved
            tsmSaveGame.Enabled = false;
            TimeSpan elapsed = _board.EndTime - _board.StartTime;
            int score = _boardService.DetermineFinalScore(_board, _rewardsUsed);

            UpdateButtonFaces(true);
            lblTime.Text = $"Time: {elapsed:mm\\:ss}";

            if (state == GameState.Won)
            {
                lblMessage.Text = $"You win! Score: {score}";
                // Milestone 5: Form3 gets the winner's name, then Form4 adds it to the high scores
                ShowWinnerForms(score, elapsed);
            }
            else
            {
                lblMessage.Text = "Game over. You hit a bomb.";
                MessageBox.Show("You hit a bomb. Better luck next time!",
                    "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        } // End of EndGame method

        /// <summary>
        /// Milestone 5: show Form3 (FrmWinnerName) to get the winner's name, then pass the
        /// name and score to Form4 (FrmGameStats), which shows the list of winners' scores
        /// </summary>
        /// <param name="score">Final score from the business logic layer</param>
        /// <param name="gameTime">How long the winning game took</param>
        private void ShowWinnerForms(int score, TimeSpan gameTime)
        {
            using (FrmWinnerName frmWinnerName = new FrmWinnerName(score, gameTime, _statService))
            {
                // The player can close Form3 without a name; then the score is not saved
                if (frmWinnerName.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                using (FrmGameStats frmGameStats = new FrmGameStats(_statService, frmWinnerName.WinnerName, score, gameTime))
                {
                    frmGameStats.ShowDialog(this);
                }
            }
        } // End of ShowWinnerForms method

        /// <summary>
        /// Update the bombs, flags, and rewards labels and the Use Hint button.
        /// The counts come from the business logic layer.
        /// </summary>
        private void UpdateStatusLabels()
        {
            lblBombs.Text = $"Bombs: {_boardService.CountBombs(_board)}   Flags: {_boardService.CountFlags(_board)}";
            lblRewards.Text = $"Hints: {_board.RewardsRemaining}";
            btnUseHint.Enabled = !_isGameOver && _board.RewardsRemaining > 0;
        } // End of UpdateStatusLabels method

        /// <summary>
        /// Click event handler for btnUseHint: spend a reward to flag one random bomb
        /// </summary>
        /// <param name="sender">btnUseHint</param>
        /// <param name="e">Event arguments</param>
        private void BtnUseHintClickEH(object sender, EventArgs e)
        {
            CellModel? revealed = _boardService.UseSpecialBonus(_board);
            if (revealed == null)
            {
                lblMessage.Text = "No hint to use. Find the reward cell first.";
                return;
            }
            _rewardsUsed++;
            lblMessage.Text = $"Hint used: cell {revealed.Row}, {revealed.Column} is a bomb. It has been flagged.";
            UpdateButtonFaces(false);
            UpdateStatusLabels();
            // Flagging the last bomb can win the game
            CheckGameState();
        } // End of BtnUseHintClickEH method

        /// <summary>
        /// Tick event handler for the game clock (every second)
        /// </summary>
        /// <param name="sender">tmrGame</param>
        /// <param name="e">Event arguments</param>
        private void TmrGameTickEH(object sender, EventArgs e)
        {
            ShowElapsedTime();
        } // End of TmrGameTickEH method

        /// <summary>
        /// Show how long the game has been played (a resumed game includes the saved time)
        /// </summary>
        private void ShowElapsedTime()
        {
            TimeSpan elapsed = DateTime.Now - _board.StartTime;
            lblTime.Text = $"Time: {elapsed:mm\\:ss}";
        } // End of ShowElapsedTime method

        /// <summary>
        /// Milestone 6: paint the form, the menu, the labels, the buttons, and every cell
        /// with a theme, and tick that theme in the Theme menu
        /// </summary>
        /// <param name="theme">The theme to use</param>
        private void ApplyTheme(ThemeBase theme)
        {
            _theme = theme;
            // The form, labels, menu, and buttons (the board paints its own cells below)
            ThemePainter.Apply(this, theme, pnlBoard);
            pnlBoard.BackColor = theme.GridLineColor;
            foreach (Button button in _buttons)
            {
                button.FlatAppearance.BorderColor = theme.GridLineColor;
            }
            // Rebuild the faces in the new colors and redraw the board
            BuildFaces(theme);
            UpdateButtonFaces(_isGameOver);
            // Tick the theme in use
            foreach (ToolStripMenuItem item in tsmTheme.DropDownItems)
            {
                item.Checked = item.Text == theme.Name;
            }
        } // End of ApplyTheme method

        /// <summary>
        /// Milestone 6: click event handler shared by the three Theme menu items
        /// </summary>
        /// <param name="sender">tsmThemeClassic, tsmThemeDark, or tsmThemeWinterHoliday</param>
        /// <param name="e">Event arguments</param>
        private void TsmThemeClickEH(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem item)
            {
                // The business logic layer turns the menu text into the right theme subclass
                ApplyTheme(ThemeBase.FromName(item.Text));
            }
        } // End of TsmThemeClickEH method

        /// <summary>
        /// Milestone 6: click event handler for Game > Save Game. The business logic layer
        /// copies the board into a snapshot and the DAO writes it as JSON to a text file.
        /// </summary>
        /// <param name="sender">tsmSaveGame</param>
        /// <param name="e">Event arguments</param>
        private void TsmSaveGameClickEH(object sender, EventArgs e)
        {
            // A won or lost game is over, so there is nothing to resume
            if (!_gameSaveService.CanSave(_board))
            {
                lblMessage.Text = "This game is over, so it cannot be saved.";
                return;
            }
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Save the game";
                saveFileDialog.Filter = SaveFileFilter;
                saveFileDialog.FileName = "MinesweeperSave.json";
                if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                if (_gameSaveService.SaveGame(_board, _rewardsUsed, _theme.Name, saveFileDialog.FileName))
                {
                    lblMessage.Text = $"Game saved to {Path.GetFileName(saveFileDialog.FileName)}. Resume it from the start form.";
                }
                else
                {
                    lblMessage.Text = "The game could not be saved to that file.";
                    MessageBox.Show("The game could not be saved. Try a different folder.",
                        "Save Game", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        } // End of TsmSaveGameClickEH method

        /// <summary>
        /// Click event handler for btnNewGame: close this form and return to the start form
        /// </summary>
        /// <param name="sender">btnNewGame</param>
        /// <param name="e">Event arguments</param>
        private void BtnNewGameClickEH(object sender, EventArgs e)
        {
            Close();
        } // End of BtnNewGameClickEH method
    }
}

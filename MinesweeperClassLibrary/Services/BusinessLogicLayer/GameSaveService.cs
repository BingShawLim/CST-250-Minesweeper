/*
 * Bing Shaw Lim
 * CST-250
 * 11/27/2026
 * Minesweeper - Milestone 6
 * Resources: CST-250 Project Milestone Guide (Grand Canyon University, 2025)
 */

using MinesweeperClassLibrary.Models;
using MinesweeperClassLibrary.Services.DataAccessLayer;

namespace MinesweeperClassLibrary.Services.BusinessLogicLayer
{
    /// <summary>
    /// Business logic for Save and Resume. Copies a BoardModel into a data-only snapshot that
    /// the DAO writes as JSON, checks a loaded snapshot, and rebuilds a real BoardModel from it.
    /// BoardModel and CellModel keep their private setters (encapsulation).
    /// </summary>
    public class GameSaveService : IGameSaveService
    {
        // Largest board the start form can make; a bigger save file is not a real game
        private const int MaxBoardSize = 50;

        // Class level variables: only this class decides when save files are touched
        private readonly IGameSaveDAO _gameSaveDAO;

        /// <summary>
        /// Default constructor that stores saves in JSON text files
        /// </summary>
        public GameSaveService() : this(new GameSaveJsonFileDAO())
        {
        }

        /// <summary>
        /// Constructor that takes any IGameSaveDAO (used by the tests)
        /// </summary>
        /// <param name="gameSaveDAO">The data access object to use</param>
        public GameSaveService(IGameSaveDAO gameSaveDAO)
        {
            _gameSaveDAO = gameSaveDAO;
        }

        /// <summary>
        /// Only a game that is still in progress can be saved (a won or lost game is over)
        /// </summary>
        /// <param name="board">The board being played</param>
        /// <returns>True when the game can be saved</returns>
        public bool CanSave(BoardModel board)
        {
            return board.GameState == GameState.InProgress;
        } // End of CanSave method

        /// <summary>
        /// Save the current game to a .json file
        /// </summary>
        /// <param name="board">The board being played</param>
        /// <param name="rewardsUsed">Hints the player has used so far (they count in the score)</param>
        /// <param name="themeName">The theme the player is using</param>
        /// <param name="filePath">Full path of the .json file</param>
        /// <returns>True when the file was written</returns>
        public bool SaveGame(BoardModel board, int rewardsUsed, string themeName, string filePath)
        {
            if (!CanSave(board))
            {
                return false;
            }
            try
            {
                _gameSaveDAO.WriteSave(CreateSnapshot(board, rewardsUsed, themeName), filePath);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // The folder is read-only or the file is in use
                return false;
            }
        } // End of SaveGame method

        /// <summary>
        /// Load a saved game and check that it describes a real board that is still being played
        /// </summary>
        /// <param name="filePath">Full path of the .json file</param>
        /// <returns>The snapshot, or null when the file is missing, unreadable, or not a valid game</returns>
        public SavedGameModel? LoadGame(string filePath)
        {
            SavedGameModel? saved = _gameSaveDAO.ReadSave(filePath);
            return saved != null && IsValidSnapshot(saved) ? saved : null;
        } // End of LoadGame method

        /// <summary>
        /// Copy the board into a data-only snapshot
        /// </summary>
        /// <param name="board">The board being played</param>
        /// <param name="rewardsUsed">Hints the player has used so far</param>
        /// <param name="themeName">The theme the player is using</param>
        /// <returns>The snapshot to save</returns>
        public SavedGameModel CreateSnapshot(BoardModel board, int rewardsUsed, string themeName)
        {
            // A finished game stopped its clock at EndTime; a game in progress is still running
            DateTime end = board.EndTime == DateTime.MinValue ? DateTime.Now : board.EndTime;
            SavedGameModel saved = new SavedGameModel
            {
                Size = board.Size,
                Difficulty = board.Difficulty,
                RewardsRemaining = board.RewardsRemaining,
                GameState = board.GameState,
                RewardsUsed = rewardsUsed,
                ElapsedSeconds = Math.Max(0, (end - board.StartTime).TotalSeconds),
                ThemeName = themeName,
                SavedAt = DateTime.Now
            };
            // Flatten the 2-D array, row by row
            foreach (CellModel cell in board.Cells)
            {
                saved.Cells.Add(new SavedCellModel
                {
                    Row = cell.Row,
                    Column = cell.Column,
                    IsVisited = cell.IsVisited,
                    IsBomb = cell.IsBomb,
                    IsFlagged = cell.IsFlagged,
                    NumberOfBombNeighbors = cell.NumberOfBombNeighbors,
                    HasSpecialReward = cell.HasSpecialReward
                });
            }
            return saved;
        } // End of CreateSnapshot method

        /// <summary>
        /// Rebuild a playable BoardModel from a snapshot
        /// </summary>
        /// <param name="saved">A snapshot from LoadGame or CreateSnapshot</param>
        /// <returns>A board in the same state, with its clock continuing from the saved time</returns>
        public BoardModel RestoreBoard(SavedGameModel saved)
        {
            // The BoardModel constructor creates every cell with its row and column
            BoardModel board = new BoardModel(saved.Size);
            board.Difficulty = saved.Difficulty;
            board.RewardsRemaining = saved.RewardsRemaining;
            board.GameState = saved.GameState;
            // Start the clock in the past so the time already played still counts
            board.StartTime = DateTime.Now - TimeSpan.FromSeconds(saved.ElapsedSeconds);
            board.EndTime = DateTime.MinValue;
            foreach (SavedCellModel savedCell in saved.Cells)
            {
                CopyCell(savedCell, board.Cells[savedCell.Row, savedCell.Column]);
            }
            return board;
        } // End of RestoreBoard method

        /// <summary>
        /// Copy the saved state of one cell onto a real cell (private helper - encapsulation)
        /// </summary>
        /// <param name="source">Saved cell</param>
        /// <param name="target">Cell on the rebuilt board</param>
        private void CopyCell(SavedCellModel source, CellModel target)
        {
            target.IsVisited = source.IsVisited;
            target.IsBomb = source.IsBomb;
            target.IsFlagged = source.IsFlagged;
            target.NumberOfBombNeighbors = source.NumberOfBombNeighbors;
            target.HasSpecialReward = source.HasSpecialReward;
        } // End of CopyCell method

        /// <summary>
        /// A snapshot is valid when the game is still in progress, the size and difficulty
        /// make sense, and there is exactly one cell for every square on the board
        /// </summary>
        /// <param name="saved">Snapshot read from a file</param>
        /// <returns>True when RestoreBoard can safely rebuild it</returns>
        private bool IsValidSnapshot(SavedGameModel saved)
        {
            if (saved.GameState != GameState.InProgress)
            {
                return false;
            }
            if (saved.Size <= 0 || saved.Size > MaxBoardSize || saved.Difficulty < 1 || saved.Difficulty > 3)
            {
                return false;
            }
            if (saved.Cells.Count != saved.Size * saved.Size)
            {
                return false;
            }
            // LINQ: every cell must be on the board, and no square may appear twice
            bool allOnBoard = saved.Cells.All(cell =>
                cell.Row >= 0 && cell.Row < saved.Size &&
                cell.Column >= 0 && cell.Column < saved.Size);
            int distinctSquares = saved.Cells.Select(cell => (cell.Row, cell.Column)).Distinct().Count();
            return allOnBoard && distinctSquares == saved.Cells.Count;
        } // End of IsValidSnapshot method
    }
}

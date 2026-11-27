/*
 * Bing Shaw Lim
 * CST-250
 * 11/27/2026
 * Minesweeper - Milestone 6
 * Resources: CST-250 Project Milestone Guide (Grand Canyon University, 2025)
 */

namespace MinesweeperClassLibrary.Models
{
    /// <summary>
    /// A snapshot of a game in progress, written to a .json file for Save and Resume.
    /// Holds data only. The board's 2-D Cells array is stored as a flat list because
    /// System.Text.Json cannot serialize a 2-D array.
    /// </summary>
    public class SavedGameModel
    {
        // Class level properties: the board settings
        public int Size { get; set; }
        public int Difficulty { get; set; }
        public int RewardsRemaining { get; set; }
        public GameState GameState { get; set; }
        // Hints already used (they lower the final score)
        public int RewardsUsed { get; set; }
        // Seconds already played, so the clock continues after the game is resumed
        public double ElapsedSeconds { get; set; }
        // The theme the player was using
        public string ThemeName { get; set; }
        public DateTime SavedAt { get; set; }
        // Every cell, row by row
        public List<SavedCellModel> Cells { get; set; }

        /// <summary>
        /// Default constructor (the JSON serializer needs one)
        /// </summary>
        public SavedGameModel()
        {
            Size = 0;
            Difficulty = 1;
            RewardsRemaining = 0;
            GameState = GameState.InProgress;
            RewardsUsed = 0;
            ElapsedSeconds = 0;
            ThemeName = string.Empty;
            SavedAt = DateTime.MinValue;
            Cells = new List<SavedCellModel>();
        }
    }
}

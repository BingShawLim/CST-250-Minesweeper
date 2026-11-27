/*
 * Bing Shaw Lim
 * CST-250
 * 11/27/2026
 * Minesweeper - Milestone 6
 * Resources: CST-250 Project Milestone Guide (Grand Canyon University, 2025)
 */

using MinesweeperClassLibrary.Models;

namespace MinesweeperClassLibrary.Services.DataAccessLayer
{
    /// <summary>
    /// Abstraction for storing a saved game. The business layer only knows this contract,
    /// so the JSON file could be swapped for another store without changing it.
    /// </summary>
    public interface IGameSaveDAO
    {
        /// <summary>Write a saved game to the given file (replaces an older save)</summary>
        void WriteSave(SavedGameModel saved, string filePath);

        /// <summary>Read a saved game from the given file, or null if it is not a saved game</summary>
        SavedGameModel? ReadSave(string filePath);
    }
}

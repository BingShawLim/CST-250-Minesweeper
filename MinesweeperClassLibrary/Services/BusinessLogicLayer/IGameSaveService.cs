/*
 * Bing Shaw Lim
 * CST-250
 * 11/27/2026
 * Minesweeper - Milestone 6
 * Resources: CST-250 Project Milestone Guide (Grand Canyon University, 2025)
 */

using MinesweeperClassLibrary.Models;

namespace MinesweeperClassLibrary.Services.BusinessLogicLayer
{
    /// <summary>
    /// Abstraction for Save and Resume. The forms know what can be done, not how the
    /// game is stored.
    /// </summary>
    public interface IGameSaveService
    {
        /// <summary>Only a game that is still being played can be saved</summary>
        bool CanSave(BoardModel board);

        /// <summary>Save the current game to a .json file; returns true when it was written</summary>
        bool SaveGame(BoardModel board, int rewardsUsed, string themeName, string filePath);

        /// <summary>Read a saved game, or null when the file is missing or not a valid game</summary>
        SavedGameModel? LoadGame(string filePath);

        /// <summary>Copy a board into a data-only snapshot</summary>
        SavedGameModel CreateSnapshot(BoardModel board, int rewardsUsed, string themeName);

        /// <summary>Rebuild a playable board from a snapshot</summary>
        BoardModel RestoreBoard(SavedGameModel saved);
    }
}

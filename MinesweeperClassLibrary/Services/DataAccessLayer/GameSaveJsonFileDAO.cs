/*
 * Bing Shaw Lim
 * CST-250
 * 11/27/2026
 * Minesweeper - Milestone 6
 * Resources: CST-250 Project Milestone Guide (Grand Canyon University, 2025);
 *            How to serialize and deserialize JSON in .NET (Microsoft, n.d.)
 */

using System.Text.Json;
using MinesweeperClassLibrary.Models;

namespace MinesweeperClassLibrary.Services.DataAccessLayer
{
    /// <summary>
    /// Save and Resume data access: turns a SavedGameModel into a JSON string with the
    /// serializer built into .NET (System.Text.Json) and stores it in a text file.
    /// </summary>
    public class GameSaveJsonFileDAO : IGameSaveDAO
    {
        // Serializer settings: indented, so a save file can be read in Notepad
        private readonly JsonSerializerOptions _options;

        /// <summary>
        /// Default constructor
        /// </summary>
        public GameSaveJsonFileDAO()
        {
            _options = new JsonSerializerOptions { WriteIndented = true };
        }

        /// <summary>
        /// Serialize the saved game to a JSON string and write it to the file
        /// </summary>
        /// <param name="saved">The game snapshot</param>
        /// <param name="filePath">Full path of the .json file</param>
        public void WriteSave(SavedGameModel saved, string filePath)
        {
            string json = JsonSerializer.Serialize(saved, _options);
            File.WriteAllText(filePath, json);
        } // End of WriteSave method

        /// <summary>
        /// Read the file and deserialize the JSON string back into a saved game
        /// </summary>
        /// <param name="filePath">Full path of the .json file</param>
        /// <returns>The snapshot, or null when the file is missing or is not valid JSON</returns>
        public SavedGameModel? ReadSave(string filePath)
        {
            // A missing file is not an error: there is just nothing to resume
            if (!File.Exists(filePath))
            {
                return null;
            }
            try
            {
                string json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<SavedGameModel>(json, _options);
            }
            catch (JsonException)
            {
                // The file exists but does not hold a saved game
                return null;
            }
        } // End of ReadSave method
    }
}

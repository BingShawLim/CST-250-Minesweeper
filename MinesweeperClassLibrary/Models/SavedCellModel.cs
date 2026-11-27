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
    /// One cell in a saved game. Holds data only, with public setters so the JSON
    /// serializer can rebuild it. It is kept separate from CellModel so CellModel's
    /// Row and Column can stay read-only (encapsulation).
    /// </summary>
    public class SavedCellModel
    {
        // Class level properties
        public int Row { get; set; }
        public int Column { get; set; }
        public bool IsVisited { get; set; }
        public bool IsBomb { get; set; }
        public bool IsFlagged { get; set; }
        public int NumberOfBombNeighbors { get; set; }
        public bool HasSpecialReward { get; set; }

        /// <summary>
        /// Default constructor (the JSON serializer needs one). Uses the same starting
        /// values as CellModel.
        /// </summary>
        public SavedCellModel()
        {
            Row = -1;
            Column = -1;
            IsVisited = false;
            IsBomb = false;
            IsFlagged = false;
            NumberOfBombNeighbors = 0;
            HasSpecialReward = false;
        }
    }
}

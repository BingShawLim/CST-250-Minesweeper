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
    /// The analysis shown under the high score grid (Enhanced Stat Screen). Holds data only;
    /// StatsSummaryService calculates the values.
    /// </summary>
    public class StatsSummaryModel
    {
        // Class level properties
        public int GamesPlayed { get; set; }
        public double AverageScore { get; set; }
        public TimeSpan AverageTime { get; set; }
        public int BestScore { get; set; }
        public int LowestScore { get; set; }
        public TimeSpan FastestTime { get; set; }
        public TimeSpan TotalTimePlayed { get; set; }

        /// <summary>
        /// Default constructor: a summary of no games is all zeros
        /// </summary>
        public StatsSummaryModel()
        {
            GamesPlayed = 0;
            AverageScore = 0;
            AverageTime = TimeSpan.Zero;
            BestScore = 0;
            LowestScore = 0;
            FastestTime = TimeSpan.Zero;
            TotalTimePlayed = TimeSpan.Zero;
        }
    }
}

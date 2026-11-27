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
    /// Business logic for the Enhanced Stat Screen and the Graphing feature. Uses LINQ to
    /// work out the numbers under the high score grid and the data for the score chart.
    /// The list itself is still owned by GameStatService (Milestone 5).
    /// </summary>
    public class StatsSummaryService : IStatsSummaryService
    {
        /// <summary>
        /// Work out the analysis shown under the high score grid
        /// </summary>
        /// <param name="stats">Every winning game on the list</param>
        /// <returns>The summary (all zeros when there are no games)</returns>
        public StatsSummaryModel Summarize(IEnumerable<GameStatModel> stats)
        {
            List<GameStatModel> games = stats.ToList();
            // No games yet: return zeros instead of dividing by zero
            if (games.Count == 0)
            {
                return new StatsSummaryModel();
            }
            // LINQ aggregates: Count, Average, Max, Min, Sum
            double totalSeconds = games.Sum(game => game.GameTime.TotalSeconds);
            // Times are cut to whole seconds, the same way the grid shows them (mm:ss)
            StatsSummaryModel summary = new StatsSummaryModel();
            summary.GamesPlayed = games.Count;
            summary.AverageScore = Math.Round(games.Average(game => game.Score), 1);
            summary.AverageTime = TimeSpan.FromSeconds(Math.Floor(totalSeconds / games.Count));
            summary.BestScore = games.Max(game => game.Score);
            summary.LowestScore = games.Min(game => game.Score);
            summary.FastestTime = TimeSpan.FromSeconds(Math.Floor(games.Min(game => game.GameTime.TotalSeconds)));
            summary.TotalTimePlayed = TimeSpan.FromSeconds(Math.Floor(totalSeconds));
            return summary;
        } // End of Summarize method

        /// <summary>
        /// Scores in the order the games appear on the list (the current sort order)
        /// </summary>
        /// <param name="stats">Games to chart</param>
        /// <returns>One score per game</returns>
        public double[] GetScores(IEnumerable<GameStatModel> stats)
        {
            // LINQ projection: each game becomes its score
            return stats.Select(game => (double)game.Score).ToArray();
        } // End of GetScores method

        /// <summary>
        /// Bar labels for the chart: the player's name and the game id
        /// </summary>
        /// <param name="stats">Games to chart</param>
        /// <returns>One label per game, in the same order as GetScores</returns>
        public string[] GetGameLabels(IEnumerable<GameStatModel> stats)
        {
            // LINQ projection: each game becomes "Name #Id"
            return stats.Select(game => $"{game.Name} #{game.Id}").ToArray();
        } // End of GetGameLabels method
    }
}

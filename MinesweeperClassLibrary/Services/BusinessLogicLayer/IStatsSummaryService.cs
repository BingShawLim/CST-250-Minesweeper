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
    /// Abstraction for the Enhanced Stat Screen and the score chart on Form4
    /// </summary>
    public interface IStatsSummaryService
    {
        /// <summary>Games played, averages, best and lowest score, fastest and total time</summary>
        StatsSummaryModel Summarize(IEnumerable<GameStatModel> stats);

        /// <summary>One score per game, in list order, for the chart bars</summary>
        double[] GetScores(IEnumerable<GameStatModel> stats);

        /// <summary>One label per game, in the same order as GetScores</summary>
        string[] GetGameLabels(IEnumerable<GameStatModel> stats);
    }
}

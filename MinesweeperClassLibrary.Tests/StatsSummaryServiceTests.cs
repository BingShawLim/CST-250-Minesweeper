/*
 * Bing Shaw Lim
 * CST-250
 * 11/27/2026
 * Minesweeper - Milestone 6 xUnit Tests
 * Resources: CST-250 Project Milestone Guide (Grand Canyon University, 2025)
 */

using MinesweeperClassLibrary.Models;
using MinesweeperClassLibrary.Services.BusinessLogicLayer;

namespace MinesweeperClassLibrary.Tests
{
    /// <summary>
    /// xUnit tests for the Enhanced Stat Screen and the chart data (StatsSummaryService)
    /// </summary>
    public class StatsSummaryServiceTests
    {
        /// <summary>
        /// Three winning games: 900 in 60 s, 1500 in 30 s, 600 in 90 s
        /// </summary>
        private static List<GameStatModel> CreateStats()
        {
            return new List<GameStatModel>
            {
                new GameStatModel(1, "Bing", 900, TimeSpan.FromSeconds(60), new DateTime(2026, 11, 1)),
                new GameStatModel(2, "Amy", 1500, TimeSpan.FromSeconds(30), new DateTime(2026, 11, 3)),
                new GameStatModel(3, "Carl", 600, TimeSpan.FromSeconds(90), new DateTime(2026, 11, 2))
            };
        }

        [Fact]
        public void Summarize_EmptyList_ReturnsZeros()
        {
            // Act
            StatsSummaryModel summary = new StatsSummaryService().Summarize(new List<GameStatModel>());

            // Assert
            Assert.Equal(0, summary.GamesPlayed);
            Assert.Equal(0, summary.AverageScore);
            Assert.Equal(TimeSpan.Zero, summary.AverageTime);
            Assert.Equal(TimeSpan.Zero, summary.TotalTimePlayed);
        }

        [Fact]
        public void Summarize_AveragesTimeAndPointsPerGame()
        {
            // Act
            StatsSummaryModel summary = new StatsSummaryService().Summarize(CreateStats());

            // Assert
            Assert.Equal(3, summary.GamesPlayed);
            Assert.Equal(1000, summary.AverageScore);
            Assert.Equal(TimeSpan.FromSeconds(60), summary.AverageTime);
        }

        [Fact]
        public void Summarize_FindsBestLowestFastestAndTotal()
        {
            // Act
            StatsSummaryModel summary = new StatsSummaryService().Summarize(CreateStats());

            // Assert
            Assert.Equal(1500, summary.BestScore);
            Assert.Equal(600, summary.LowestScore);
            Assert.Equal(TimeSpan.FromSeconds(30), summary.FastestTime);
            Assert.Equal(TimeSpan.FromSeconds(180), summary.TotalTimePlayed);
        }

        [Fact]
        public void Summarize_RoundsTheAverageScoreToOneDecimal()
        {
            // Arrange: (100 + 101 + 101) / 3 = 100.666...
            List<GameStatModel> stats = new List<GameStatModel>
            {
                new GameStatModel(1, "A", 100, TimeSpan.FromSeconds(10), DateTime.Now),
                new GameStatModel(2, "B", 101, TimeSpan.FromSeconds(10), DateTime.Now),
                new GameStatModel(3, "C", 101, TimeSpan.FromSeconds(11), DateTime.Now)
            };

            // Act
            StatsSummaryModel summary = new StatsSummaryService().Summarize(stats);

            // Assert
            Assert.Equal(100.7, summary.AverageScore);
            Assert.Equal(TimeSpan.FromSeconds(10), summary.AverageTime);
        }

        [Fact]
        public void Summarize_CutsTimesToWholeSecondsLikeTheGrid()
        {
            // Arrange: one game of 115.6 seconds is shown in the grid as 01:55
            List<GameStatModel> stats = new List<GameStatModel>
            {
                new GameStatModel(1, "Bing", 1770, TimeSpan.FromSeconds(115.6), DateTime.Now)
            };

            // Act
            StatsSummaryModel summary = new StatsSummaryService().Summarize(stats);

            // Assert: every time in the summary matches the grid
            Assert.Equal(TimeSpan.FromSeconds(115), summary.AverageTime);
            Assert.Equal(TimeSpan.FromSeconds(115), summary.FastestTime);
            Assert.Equal(TimeSpan.FromSeconds(115), summary.TotalTimePlayed);
        }

        [Fact]
        public void GetScoresAndLabels_KeepTheListOrder()
        {
            // Arrange
            StatsSummaryService service = new StatsSummaryService();
            List<GameStatModel> stats = CreateStats();

            // Act
            double[] scores = service.GetScores(stats);
            string[] labels = service.GetGameLabels(stats);

            // Assert
            Assert.Equal(new double[] { 900, 1500, 600 }, scores);
            Assert.Equal(new[] { "Bing #1", "Amy #2", "Carl #3" }, labels);
        }

        [Fact]
        public void ChartData_FollowsTheMilestone5SortOrder()
        {
            // Arrange: sort with the Milestone 5 sorter, then chart the sorted list
            StatsSummaryService service = new StatsSummaryService();
            List<GameStatModel> sorted = new SortByScore().Sort(CreateStats());

            // Act
            double[] scores = service.GetScores(sorted);

            // Assert
            Assert.Equal(new double[] { 1500, 900, 600 }, scores);
        }
    }
}

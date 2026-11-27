/*
 * Bing Shaw Lim
 * CST-250
 * 11/27/2026
 * Minesweeper - Milestone 6 xUnit Tests
 * Resources: CST-250 Project Milestone Guide (Grand Canyon University, 2025)
 */

using MinesweeperClassLibrary.Models;
using MinesweeperClassLibrary.Services.BusinessLogicLayer;
using MinesweeperClassLibrary.Services.DataAccessLayer;

namespace MinesweeperClassLibrary.Tests
{
    /// <summary>
    /// xUnit tests for Save and Resume: GameSaveService and the JSON file DAO
    /// </summary>
    public class GameSaveServiceTests : IDisposable
    {
        // Each test gets its own temporary save file
        private readonly string _filePath;

        /// <summary>
        /// Create a unique temporary file path for this test
        /// </summary>
        public GameSaveServiceTests()
        {
            _filePath = Path.Combine(Path.GetTempPath(), $"MinesweeperSave_{Guid.NewGuid():N}.json");
        }

        /// <summary>
        /// Delete the temporary file after the test
        /// </summary>
        public void Dispose()
        {
            if (File.Exists(_filePath))
            {
                File.Delete(_filePath);
            }
        }

        /// <summary>
        /// In-memory DAO used to prove the service depends only on IGameSaveDAO (abstraction)
        /// </summary>
        private class FakeGameSaveDAO : IGameSaveDAO
        {
            public SavedGameModel? Stored { get; private set; }

            public void WriteSave(SavedGameModel saved, string filePath)
            {
                Stored = saved;
            }

            public SavedGameModel? ReadSave(string filePath)
            {
                return Stored;
            }
        }

        /// <summary>
        /// A 4 x 4 medium board with two bombs, one cleared cell, one flag, one hint,
        /// one reward still hidden, and 42 seconds on the clock
        /// </summary>
        private static BoardModel CreatePlayedBoard()
        {
            BoardModel board = new BoardModel(4);
            board.Difficulty = 2;
            board.RewardsRemaining = 1;
            board.Cells[0, 0].IsBomb = true;
            board.Cells[3, 3].IsBomb = true;
            board.Cells[1, 1].IsVisited = true;
            board.Cells[1, 1].NumberOfBombNeighbors = 1;
            board.Cells[0, 0].IsFlagged = true;
            board.Cells[2, 3].HasSpecialReward = true;
            board.StartTime = DateTime.Now.AddSeconds(-42);
            return board;
        }

        [Fact]
        public void CreateSnapshot_CopiesEveryCellRowByRow()
        {
            // Arrange
            GameSaveService service = new GameSaveService();

            // Act
            SavedGameModel saved = service.CreateSnapshot(CreatePlayedBoard(), 0, "Classic");

            // Assert
            Assert.Equal(4, saved.Size);
            Assert.Equal(16, saved.Cells.Count);
            Assert.Equal(0, saved.Cells[0].Row);
            Assert.Equal(1, saved.Cells[1].Column);
        }

        [Fact]
        public void CreateSnapshot_KeepsCellBoardAndThemeState()
        {
            // Arrange
            GameSaveService service = new GameSaveService();

            // Act
            SavedGameModel saved = service.CreateSnapshot(CreatePlayedBoard(), 3, "Dark");
            SavedCellModel corner = saved.Cells.Single(cell => cell.Row == 0 && cell.Column == 0);
            SavedCellModel cleared = saved.Cells.Single(cell => cell.Row == 1 && cell.Column == 1);

            // Assert
            Assert.True(corner.IsBomb);
            Assert.True(corner.IsFlagged);
            Assert.True(cleared.IsVisited);
            Assert.Equal(1, cleared.NumberOfBombNeighbors);
            Assert.True(saved.Cells.Single(cell => cell.Row == 2 && cell.Column == 3).HasSpecialReward);
            Assert.Equal(2, saved.Difficulty);
            Assert.Equal(1, saved.RewardsRemaining);
            Assert.Equal(3, saved.RewardsUsed);
            Assert.Equal("Dark", saved.ThemeName);
            Assert.InRange(saved.ElapsedSeconds, 41, 45);
        }

        [Fact]
        public void RestoreBoard_RebuildsTheSameBoard()
        {
            // Arrange
            GameSaveService service = new GameSaveService();
            BoardModel original = CreatePlayedBoard();

            // Act
            BoardModel restored = service.RestoreBoard(service.CreateSnapshot(original, 0, "Classic"));

            // Assert
            Assert.Equal(original.Size, restored.Size);
            Assert.Equal(original.Difficulty, restored.Difficulty);
            Assert.Equal(original.RewardsRemaining, restored.RewardsRemaining);
            for (int row = 0; row < original.Size; row++)
            {
                for (int col = 0; col < original.Size; col++)
                {
                    CellModel before = original.Cells[row, col];
                    CellModel after = restored.Cells[row, col];
                    Assert.Equal(row, after.Row);
                    Assert.Equal(col, after.Column);
                    Assert.Equal(before.IsBomb, after.IsBomb);
                    Assert.Equal(before.IsVisited, after.IsVisited);
                    Assert.Equal(before.IsFlagged, after.IsFlagged);
                    Assert.Equal(before.NumberOfBombNeighbors, after.NumberOfBombNeighbors);
                    Assert.Equal(before.HasSpecialReward, after.HasSpecialReward);
                }
            }
        }

        [Fact]
        public void RestoreBoard_ContinuesTheClockFromTheSavedTime()
        {
            // Arrange
            GameSaveService service = new GameSaveService();
            SavedGameModel saved = service.CreateSnapshot(CreatePlayedBoard(), 0, "Classic");

            // Act
            BoardModel restored = service.RestoreBoard(saved);
            double elapsed = (DateTime.Now - restored.StartTime).TotalSeconds;

            // Assert
            Assert.InRange(elapsed, 41, 46);
            Assert.Equal(DateTime.MinValue, restored.EndTime);
            Assert.Equal(GameState.InProgress, restored.GameState);
        }

        [Fact]
        public void SaveGame_ThenLoadGame_RoundTripsThroughAJsonFile()
        {
            // Arrange
            GameSaveService service = new GameSaveService();

            // Act
            bool written = service.SaveGame(CreatePlayedBoard(), 2, "Winter Holiday", _filePath);
            SavedGameModel? loaded = service.LoadGame(_filePath);

            // Assert
            Assert.True(written);
            Assert.NotNull(loaded);
            Assert.Equal(16, loaded!.Cells.Count);
            Assert.Equal(2, loaded.RewardsUsed);
            Assert.Equal("Winter Holiday", loaded.ThemeName);
            Assert.True(loaded.Cells.Single(cell => cell.Row == 3 && cell.Column == 3).IsBomb);
            Assert.Contains("\"Cells\"", File.ReadAllText(_filePath));
        }

        [Theory]
        [InlineData(GameState.Won)]
        [InlineData(GameState.Lost)]
        public void SaveGame_FinishedGame_IsNotSaved(GameState state)
        {
            // Arrange
            FakeGameSaveDAO fakeDAO = new FakeGameSaveDAO();
            GameSaveService service = new GameSaveService(fakeDAO);
            BoardModel board = CreatePlayedBoard();
            board.GameState = state;

            // Act
            bool written = service.SaveGame(board, 0, "Classic", _filePath);

            // Assert
            Assert.False(service.CanSave(board));
            Assert.False(written);
            Assert.Null(fakeDAO.Stored);
        }

        [Fact]
        public void SaveGame_UsesTheInjectedDAO()
        {
            // Arrange
            FakeGameSaveDAO fakeDAO = new FakeGameSaveDAO();
            GameSaveService service = new GameSaveService(fakeDAO);

            // Act
            bool written = service.SaveGame(CreatePlayedBoard(), 1, "Dark", _filePath);
            SavedGameModel? loaded = service.LoadGame(_filePath);

            // Assert
            Assert.True(written);
            Assert.NotNull(fakeDAO.Stored);
            Assert.Same(fakeDAO.Stored, loaded);
            Assert.False(File.Exists(_filePath));
        }

        [Fact]
        public void LoadGame_MissingFile_ReturnsNull()
        {
            // Arrange
            GameSaveService service = new GameSaveService();

            // Act and Assert
            Assert.Null(service.LoadGame(_filePath));
        }

        [Theory]
        [InlineData("this is not json")]
        [InlineData("{\"Size\":3,\"Difficulty\":1,\"Cells\":[]}")]
        [InlineData("{\"Size\":1,\"Difficulty\":1,\"GameState\":1,\"Cells\":[{\"Row\":0,\"Column\":0}]}")]
        [InlineData("{\"Size\":1,\"Difficulty\":9,\"Cells\":[{\"Row\":0,\"Column\":0}]}")]
        [InlineData("{\"Size\":2,\"Difficulty\":1,\"Cells\":[{\"Row\":0,\"Column\":0},{\"Row\":0,\"Column\":0},{\"Row\":1,\"Column\":0},{\"Row\":5,\"Column\":1}]}")]
        public void LoadGame_InvalidFile_ReturnsNull(string contents)
        {
            // Arrange
            GameSaveService service = new GameSaveService();
            File.WriteAllText(_filePath, contents);

            // Act and Assert
            Assert.Null(service.LoadGame(_filePath));
        }
    }
}

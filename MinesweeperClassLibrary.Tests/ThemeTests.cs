/*
 * Bing Shaw Lim
 * CST-250
 * 11/27/2026
 * Minesweeper - Milestone 6 xUnit Tests
 * Resources: CST-250 Project Milestone Guide (Grand Canyon University, 2025)
 */

using System.Drawing;
using MinesweeperClassLibrary.Services.BusinessLogicLayer.Themes;

namespace MinesweeperClassLibrary.Tests
{
    /// <summary>
    /// xUnit tests for Custom Themes and Skins (inheritance and polymorphism)
    /// </summary>
    public class ThemeTests
    {
        [Theory]
        [InlineData("Classic", typeof(ClassicTheme))]
        [InlineData("Dark", typeof(DarkTheme))]
        [InlineData("Winter Holiday", typeof(WinterHolidayTheme))]
        public void FromName_ReturnsTheMatchingSubclass(string name, Type expected)
        {
            // Act
            ThemeBase theme = ThemeBase.FromName(name);

            // Assert
            Assert.IsType(expected, theme);
            Assert.Equal(name, theme.Name);
        }

        [Theory]
        [InlineData("Neon")]
        [InlineData("")]
        [InlineData(null)]
        public void FromName_UnknownName_FallsBackToClassic(string? name)
        {
            Assert.IsType<ClassicTheme>(ThemeBase.FromName(name));
        }

        [Fact]
        public void GetNumberColor_DependsOnTheTheme()
        {
            // Arrange
            ThemeBase classic = new ClassicTheme();
            ThemeBase dark = new DarkTheme();
            ThemeBase winter = new WinterHolidayTheme();

            // Act and Assert: the same call gives a different color for each subclass
            Assert.Equal(Color.Blue, classic.GetNumberColor(1));
            Assert.Equal(Color.LightSkyBlue, dark.GetNumberColor(1));
            Assert.Equal(Color.ForestGreen, winter.GetNumberColor(1));
        }

        [Fact]
        public void OnlyClassicUsesTheTileImage()
        {
            Assert.True(new ClassicTheme().UsesTileImage);
            Assert.False(new DarkTheme().UsesTileImage);
            Assert.False(new WinterHolidayTheme().UsesTileImage);
        }

        [Fact]
        public void EveryTheme_HasReadableNumbersAndVisibleCells()
        {
            foreach (string name in ThemeBase.GetThemeNames())
            {
                ThemeBase theme = ThemeBase.FromName(name);
                // A hidden cell must look different from a cleared cell
                Assert.NotEqual(theme.HiddenCellColor, theme.RevealedCellColor);
                // Every number must stand out from the cleared cell it is drawn on
                for (int count = 1; count <= 8; count++)
                {
                    Assert.NotEqual(theme.RevealedCellColor.ToArgb(), theme.GetNumberColor(count).ToArgb());
                }
            }
        }

        [Fact]
        public void GetThemeNames_ListsEveryThemeAndReturnsACopy()
        {
            // Act
            string[] names = ThemeBase.GetThemeNames();
            names[0] = "Changed";

            // Assert
            Assert.Equal(new[] { "Classic", "Dark", "Winter Holiday" }, ThemeBase.GetThemeNames());
        }
    }
}

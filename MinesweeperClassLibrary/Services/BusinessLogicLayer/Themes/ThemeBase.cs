/*
 * Bing Shaw Lim
 * CST-250
 * 11/27/2026
 * Minesweeper - Milestone 6
 * Resources: CST-250 Project Milestone Guide (Grand Canyon University, 2025)
 */

using System.Drawing;

namespace MinesweeperClassLibrary.Services.BusinessLogicLayer.Themes
{
    /// <summary>
    /// Abstract base for the game's themes and skins (Custom Themes and Skins).
    /// Every theme must supply its own colors (abstraction). The forms only ever hold a
    /// ThemeBase, and the subclass chosen at run time decides how the game looks (polymorphism).
    /// </summary>
    public abstract class ThemeBase
    {
        // Theme names, in the order they appear in the drop-down list and the Theme menu
        private static readonly string[] ThemeNames = { "Classic", "Dark", "Winter Holiday" };

        /// <summary>Name shown in the drop-down list and the Theme menu</summary>
        public abstract string Name { get; }

        /// <summary>Background of the forms</summary>
        public abstract Color FormBackColor { get; }

        /// <summary>Color of labels and other text on the form</summary>
        public abstract Color TextColor { get; }

        /// <summary>Background of the normal buttons (Use Hint, Start Game, ...)</summary>
        public abstract Color ButtonBackColor { get; }

        /// <summary>Text color of the normal buttons</summary>
        public abstract Color ButtonTextColor { get; }

        /// <summary>A cell that has not been visited</summary>
        public abstract Color HiddenCellColor { get; }

        /// <summary>A cell that has been cleared</summary>
        public abstract Color RevealedCellColor { get; }

        /// <summary>The bomb that ended the game</summary>
        public abstract Color BombHitColor { get; }

        /// <summary>Lines between the cells</summary>
        public abstract Color GridLineColor { get; }

        /// <summary>
        /// True when hidden cells use the original tile.png image. Only the Classic theme
        /// does; the other themes draw their own tile in their colors.
        /// </summary>
        public virtual bool UsesTileImage => false;

        /// <summary>
        /// Color for a neighbor-bomb number. Uses the classic Minesweeper colors unless a
        /// theme overrides it.
        /// </summary>
        /// <param name="count">Number of neighboring bombs (1 to 8)</param>
        /// <returns>The color to draw that number in</returns>
        public virtual Color GetNumberColor(int count)
        {
            return count switch
            {
                1 => Color.Blue,
                2 => Color.Green,
                3 => Color.Red,
                4 => Color.Navy,
                5 => Color.Maroon,
                6 => Color.Teal,
                7 => Color.Black,
                8 => Color.DimGray,
                _ => TextColor
            };
        } // End of GetNumberColor method

        /// <summary>
        /// Factory method: turn a theme name into the matching theme object
        /// </summary>
        /// <param name="name">"Classic", "Dark", or "Winter Holiday"</param>
        /// <returns>The matching subclass; Classic for an unknown or empty name</returns>
        public static ThemeBase FromName(string? name)
        {
            return name switch
            {
                "Dark" => new DarkTheme(),
                "Winter Holiday" => new WinterHolidayTheme(),
                _ => new ClassicTheme()
            };
        } // End of FromName method

        /// <summary>
        /// Names for the theme drop-down list and the Theme menu
        /// </summary>
        /// <returns>A copy of the theme names, so callers cannot change the list</returns>
        public static string[] GetThemeNames()
        {
            return (string[])ThemeNames.Clone();
        } // End of GetThemeNames method
    }
}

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
    /// Seasonal theme: an icy blue board, snow-white cleared cells, and holiday red and
    /// green numbers.
    /// </summary>
    public class WinterHolidayTheme : ThemeBase
    {
        /// <inheritdoc/>
        public override string Name => "Winter Holiday";

        /// <inheritdoc/>
        public override Color FormBackColor => Color.FromArgb(226, 240, 250);

        /// <inheritdoc/>
        public override Color TextColor => Color.MidnightBlue;

        /// <inheritdoc/>
        public override Color ButtonBackColor => Color.FromArgb(178, 34, 52);

        /// <inheritdoc/>
        public override Color ButtonTextColor => Color.White;

        /// <inheritdoc/>
        public override Color HiddenCellColor => Color.FromArgb(120, 170, 210);

        /// <inheritdoc/>
        public override Color RevealedCellColor => Color.Snow;

        /// <inheritdoc/>
        public override Color BombHitColor => Color.FromArgb(200, 30, 45);

        /// <inheritdoc/>
        public override Color GridLineColor => Color.SteelBlue;

        /// <summary>
        /// Holiday number colors: evergreen and berry red first, then deeper winter tones
        /// </summary>
        /// <param name="count">Number of neighboring bombs</param>
        /// <returns>The color for that number</returns>
        public override Color GetNumberColor(int count)
        {
            return count switch
            {
                1 => Color.ForestGreen,
                2 => Color.Firebrick,
                3 => Color.DarkGreen,
                4 => Color.DarkRed,
                5 => Color.SteelBlue,
                6 => Color.DarkSlateBlue,
                7 => Color.Black,
                8 => Color.DimGray,
                _ => TextColor
            };
        } // End of GetNumberColor method
    }
}

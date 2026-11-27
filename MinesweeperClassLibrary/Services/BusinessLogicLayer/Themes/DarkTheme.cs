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
    /// Dark mode: a charcoal board with bright numbers so they stay easy to read.
    /// </summary>
    public class DarkTheme : ThemeBase
    {
        /// <inheritdoc/>
        public override string Name => "Dark";

        /// <inheritdoc/>
        public override Color FormBackColor => Color.FromArgb(32, 33, 36);

        /// <inheritdoc/>
        public override Color TextColor => Color.Gainsboro;

        /// <inheritdoc/>
        public override Color ButtonBackColor => Color.FromArgb(60, 64, 67);

        /// <inheritdoc/>
        public override Color ButtonTextColor => Color.White;

        /// <inheritdoc/>
        public override Color HiddenCellColor => Color.FromArgb(84, 88, 96);

        /// <inheritdoc/>
        public override Color RevealedCellColor => Color.FromArgb(45, 46, 50);

        /// <inheritdoc/>
        public override Color BombHitColor => Color.FromArgb(178, 34, 34);

        /// <inheritdoc/>
        public override Color GridLineColor => Color.FromArgb(20, 20, 22);

        /// <summary>
        /// Brighter number colors for a dark background (overrides the classic colors)
        /// </summary>
        /// <param name="count">Number of neighboring bombs</param>
        /// <returns>A light color that shows up on dark cells</returns>
        public override Color GetNumberColor(int count)
        {
            return count switch
            {
                1 => Color.LightSkyBlue,
                2 => Color.LightGreen,
                3 => Color.Salmon,
                4 => Color.Plum,
                5 => Color.Orange,
                6 => Color.Aquamarine,
                7 => Color.White,
                8 => Color.Silver,
                _ => TextColor
            };
        } // End of GetNumberColor method
    }
}

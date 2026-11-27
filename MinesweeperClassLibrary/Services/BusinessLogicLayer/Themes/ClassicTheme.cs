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
    /// The Milestone 4 look: the gray tile image, light gray cleared cells, and the classic
    /// number colors from the base class.
    /// </summary>
    public class ClassicTheme : ThemeBase
    {
        /// <inheritdoc/>
        public override string Name => "Classic";

        /// <inheritdoc/>
        public override Color FormBackColor => Color.FromArgb(240, 240, 240);

        /// <inheritdoc/>
        public override Color TextColor => Color.Black;

        /// <inheritdoc/>
        public override Color ButtonBackColor => Color.FromArgb(225, 225, 225);

        /// <inheritdoc/>
        public override Color ButtonTextColor => Color.Black;

        /// <inheritdoc/>
        public override Color HiddenCellColor => Color.Gray;

        /// <inheritdoc/>
        public override Color RevealedCellColor => Color.Gainsboro;

        /// <inheritdoc/>
        public override Color BombHitColor => Color.IndianRed;

        /// <inheritdoc/>
        public override Color GridLineColor => Color.DimGray;

        /// <inheritdoc/>
        public override bool UsesTileImage => true;
    }
}

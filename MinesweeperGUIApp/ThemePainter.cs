/*
 * Bing Shaw Lim
 * CST-250
 * 11/27/2026
 * Minesweeper GUI - Milestone 6
 * Resources: CST-250 Project Milestone Guide (Grand Canyon University, 2025)
 */

using MinesweeperClassLibrary.Services.BusinessLogicLayer.Themes;

namespace MinesweeperGUIApp
{
    /// <summary>
    /// Presentation helper for Custom Themes and Skins: paints a form and its controls with
    /// the colors of any ThemeBase. It only asks the theme for colors, so it works with every
    /// theme subclass (polymorphism) and the forms do not repeat the same painting code.
    /// </summary>
    public static class ThemePainter
    {
        /// <summary>
        /// Paint a form (or any container) and every control inside it
        /// </summary>
        /// <param name="root">The form or container to paint</param>
        /// <param name="theme">The theme chosen by the player</param>
        /// <param name="skip">A container to leave alone (the game board paints its own cells), or null</param>
        public static void Apply(Control root, ThemeBase theme, Control? skip = null)
        {
            root.BackColor = theme.FormBackColor;
            root.ForeColor = theme.TextColor;
            PaintChildren(root, theme, skip);
        } // End of Apply method

        /// <summary>
        /// Paint the controls inside a container, then the controls inside those (recursion)
        /// </summary>
        /// <param name="parent">The container whose controls are painted</param>
        /// <param name="theme">The theme chosen by the player</param>
        /// <param name="skip">A container to leave alone, or null</param>
        private static void PaintChildren(Control parent, ThemeBase theme, Control? skip)
        {
            foreach (Control control in parent.Controls)
            {
                if (control == skip)
                {
                    continue;
                }
                if (control is Button button)
                {
                    // Flat buttons show the theme colors; standard buttons ignore BackColor
                    button.FlatStyle = FlatStyle.Flat;
                    button.UseVisualStyleBackColor = false;
                    button.BackColor = theme.ButtonBackColor;
                    button.ForeColor = theme.ButtonTextColor;
                    button.FlatAppearance.BorderColor = theme.GridLineColor;
                }
                else if (control is MenuStrip menuStrip)
                {
                    // Only the top menu items get the theme text color; their drop-down
                    // lists keep the standard white background, so dark text stays readable
                    menuStrip.BackColor = theme.FormBackColor;
                    foreach (ToolStripItem item in menuStrip.Items)
                    {
                        item.ForeColor = theme.TextColor;
                    }
                }
                else if (control is ComboBox || control is TextBox)
                {
                    // Input boxes keep the standard white look so typed text is easy to read
                    continue;
                }
                else
                {
                    // Labels, group boxes, radio buttons, track bars, and panels
                    control.BackColor = theme.FormBackColor;
                    control.ForeColor = theme.TextColor;
                }
                PaintChildren(control, theme, skip);
            }
        } // End of PaintChildren method
    }
}

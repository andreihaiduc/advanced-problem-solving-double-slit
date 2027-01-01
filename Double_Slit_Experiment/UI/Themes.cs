using System.Drawing;
using System.Windows.Forms;
using System;
using System.Runtime.InteropServices;

namespace Double_Slit_Experiment
{
    /// The colors and the fonts of the window, in one single place.
    public static class Theme
    {
        public static readonly Color Background = Color.FromArgb(16, 20, 31);
        public static readonly Color Card = Color.FromArgb(28, 34, 50);         // the boxes with controls and data
        public static readonly Color Line = Color.FromArgb(62, 72, 98);         // borders and grid
        public static readonly Color Text = Color.FromArgb(232, 236, 244);
        public static readonly Color SoftText = Color.FromArgb(150, 160, 182);  // less important text

        public static readonly Font Normal = new Font("Segoe UI", 10);
        public static readonly Font Small = new Font("Segoe UI", 8);
        public static readonly Font Title = new Font("Segoe UI", 15, FontStyle.Bold);

        /// Sets the colors of labels, sliders, radio buttons and check boxes.
        /// @param control the control to change
        public static void Style(Control control)
        {
            control.Font = Normal;
            control.ForeColor = Text;
            control.BackColor = Card;
        }

        /// Flat buttons with a thin border.
        /// @param button the button to change
        public static void StyleButton(Button button)
        {
            Style(button);
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = Color.FromArgb(44, 54, 80);
            button.FlatAppearance.BorderColor = Line;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 74, 110);
        }

        /// Windows function that changes the look of a window.
        /// @param window the window
        /// @param attribute what is changed
        /// @param value the new value
        /// @param size the size of the value, in bytes
        /// @return 0 if it worked
        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

        /// Colors the title bar like the rest of the window (Windows 11; older versions ignore it).
        /// @param form the window
        public static void StyleTitleBar(Form form)
        {
            int barColor = ColorTranslator.ToWin32(Background);
            int textColor = ColorTranslator.ToWin32(Text);
            DwmSetWindowAttribute(form.Handle, 35, ref barColor, 4);    // 35 = color of the bar
            DwmSetWindowAttribute(form.Handle, 36, ref textColor, 4);   // 36 = color of the title
        }
    }
}
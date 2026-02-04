using System.Drawing;

namespace JustInCase
{
    public class ThemeColors
    {
        // Form and panels
        public Color FormBackground { get; set; }
        public Color PanelBackground { get; set; }

        // Text boxes
        public Color InputBackground { get; set; }
        public Color InputBackgroundActive { get; set; }
        public Color OutputBackground { get; set; }
        public Color OutputBackgroundActive { get; set; }
        public Color TextBoxForeground { get; set; }

        // Labels
        public Color LabelForeground { get; set; }
        public Color LabelProgramming { get; set; }
        public Color LabelFormatting { get; set; }
        public Color LabelCleanup { get; set; }
        public Color LabelActions { get; set; }

        // Radio buttons
        public Color RadioInputForeground { get; set; }
        public Color RadioOutputForeground { get; set; }

        // Status bar
        public Color StatusBackground { get; set; }
        public Color StatusForeground { get; set; }

        // Buttons
        public Color ButtonDisabled { get; set; }
    }

    public static class ThemeManager
    {
        public static ThemeColors LightTheme { get; } = new ThemeColors
        {
            FormBackground = Color.FromArgb(240, 240, 240),
            PanelBackground = Color.FromArgb(240, 240, 240),

            InputBackground = Color.White,
            InputBackgroundActive = Color.FromArgb(255, 255, 240),
            OutputBackground = Color.FromArgb(250, 255, 250),
            OutputBackgroundActive = Color.FromArgb(255, 255, 220),
            TextBoxForeground = Color.Black,

            LabelForeground = Color.Black,
            LabelProgramming = Color.DarkBlue,
            LabelFormatting = Color.DarkGreen,
            LabelCleanup = Color.FromArgb(180, 100, 0),
            LabelActions = Color.DarkSlateGray,

            RadioInputForeground = Color.DarkBlue,
            RadioOutputForeground = Color.DarkGreen,

            StatusBackground = Color.FromArgb(240, 240, 240),
            StatusForeground = Color.Black,

            // LIGHTER disabled buttons for light mode
            ButtonDisabled = Color.FromArgb(210, 210, 210)
        };

        public static ThemeColors DarkTheme { get; } = new ThemeColors
        {
            FormBackground = Color.FromArgb(30, 30, 30),
            PanelBackground = Color.FromArgb(30, 30, 30),

            InputBackground = Color.FromArgb(45, 45, 45),
            InputBackgroundActive = Color.FromArgb(50, 50, 40),
            OutputBackground = Color.FromArgb(40, 45, 40),
            OutputBackgroundActive = Color.FromArgb(50, 50, 35),
            TextBoxForeground = Color.FromArgb(220, 220, 220),

            LabelForeground = Color.FromArgb(220, 220, 220),
            LabelProgramming = Color.FromArgb(100, 149, 237),
            LabelFormatting = Color.FromArgb(144, 238, 144),
            LabelCleanup = Color.FromArgb(255, 200, 100),
            LabelActions = Color.FromArgb(176, 196, 222),

            RadioInputForeground = Color.FromArgb(100, 149, 237),
            RadioOutputForeground = Color.FromArgb(144, 238, 144),

            StatusBackground = Color.FromArgb(45, 45, 45),
            StatusForeground = Color.FromArgb(220, 220, 220),

            // UNCHANGED - dark mode is fine
            ButtonDisabled = Color.FromArgb(50, 50, 50)
        };

        public static ThemeColors CurrentTheme { get; private set; } = LightTheme;
        public static bool IsDarkMode { get; private set; } = false;

        public static void SetTheme(bool darkMode)
        {
            IsDarkMode = darkMode;
            CurrentTheme = darkMode ? DarkTheme : LightTheme;
        }
    }
}

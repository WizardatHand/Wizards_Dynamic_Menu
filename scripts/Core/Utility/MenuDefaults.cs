using Godot;

namespace WizardsDynamicMenu.Utility;

/// <summary>Encapsulates padding insets for menu elements.</summary>
public sealed class MenuPadding
{
    /// <summary>Gets or sets the left padding.</summary>
    public int Left { get; set; }

    /// <summary>Gets or sets the top padding.</summary>
    public int Top { get; set; }

    /// <summary>Gets or sets the right padding.</summary>
    public int Right { get; set; }

    /// <summary>Gets or sets the bottom padding.</summary>
    public int Bottom { get; set; }

    /// <summary>Initializes a new instance of the MenuPadding class.</summary>
    public MenuPadding(int left = 0, int top = 0, int right = 0, int bottom = 0)
    {
        Left = left;
        Top = top;
        Right = right;
        Bottom = bottom;
    }
}

/// <summary>Provides default constants and preset values for menu styling and layout.</summary>
public static class MenuDefaults
{
    /// <summary>Predefined padding values.</summary>
    public static class Padding
    {
        /// <summary>No padding.</summary>
        public static readonly MenuPadding Zero = new MenuPadding();

        /// <summary>Small horizontal padding (4px left/right).</summary>
        public static readonly MenuPadding Small = new MenuPadding(4, 0, 4, 0);

        /// <summary>Medium horizontal padding (8px left/right).</summary>
        public static readonly MenuPadding Medium = new MenuPadding(8, 0, 8, 0);

        /// <summary>Large horizontal padding (16px left/right).</summary>
        public static readonly MenuPadding Large = new MenuPadding(16, 0, 16, 0);
    }

    /// <summary>Predefined spacing values.</summary>
    public static class Spacing
    {
        /// <summary>No spacing.</summary>
        public static readonly int None = 0;

        /// <summary>Small spacing (4px).</summary>
        public static readonly int Small = 4;

        /// <summary>Medium spacing (8px).</summary>
        public static readonly int Medium = 8;

        /// <summary>Large spacing (16px).</summary>
        public static readonly int Large = 16;
    }

    /// <summary>Predefined text values.</summary>
    public static class Text
    {
        /// <summary>Default menu title.</summary>
        public static readonly StringName Title = "Menu";

        /// <summary>Non-breaking space character.</summary>
        public static readonly StringName Blank = "\u00a0";
    }

    /// <summary>Title text styling defaults.</summary>
    public static class Title
    {
        /// <summary>Default title font size (28px).</summary>
        public static readonly int FontSize = 28;

        /// <summary>Title text uses bold weight.</summary>
        public static readonly bool Bold = true;

        /// <summary>Default title font weight (900).</summary>
        public static readonly int FontWeight = 900;

        /// <summary>Title horizontal alignment (center).</summary>
        public static readonly HorizontalAlignment Alignment = HorizontalAlignment.Center;
    }

    /// <summary>Button scale tween animation constants.</summary>
    public static class Tween
    {
        /// <summary>Scale when growing (1.05x).</summary>
        public static readonly Vector2 ScaleGrow = new Vector2(1.05f, 1.05f);

        /// <summary>Scale when shrinking (0.97x).</summary>
        public static readonly Vector2 ScaleShrink = new Vector2(0.97f, 0.97f);

        /// <summary>Normal scale (1.0x).</summary>
        public static readonly Vector2 ScaleNormal = Vector2.One;

        /// <summary>Duration of grow animation (0.08s).</summary>
        public static readonly float GrowDuration = 0.08f;

        /// <summary>Duration of shrink animation (0.06s).</summary>
        public static readonly float ShrinkDuration = 0.06f;

        /// <summary>Duration of normal return animation (0.06s).</summary>
        public static readonly float NormalDuration = 0.06f;
    }
}

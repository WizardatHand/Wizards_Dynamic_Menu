using Godot;

namespace WizardsDynamicMenu.Utility;

/// <summary>Defines a color scheme with low, mid, and high color values.</summary>
public class ColorSchemes
{
    /// <summary>Gets or sets the low color (dark).</summary>
    public StringName LowColor { get; set; }

    /// <summary>Gets or sets the mid color (medium).</summary>
    public StringName MidColor { get; set; }

    /// <summary>Gets or sets the high color (light).</summary>
    public StringName HighColor { get; set; }

    /// <summary>Initializes a new ColorSchemes with default grayscale values.</summary>
    public ColorSchemes()
    {
        LowColor = new StringName(Colors.DarkGray.ToHtml());
        MidColor = new StringName(Colors.LightGray.ToHtml());
        HighColor = new StringName(Colors.WhiteSmoke.ToHtml());
    }

    /// <summary>Initializes a new ColorSchemes with specified colors.</summary>
    public ColorSchemes(StringName mid, StringName high, StringName low)
    {
        LowColor = low;
        MidColor = mid;
        HighColor = high;
    }

    /// <summary>Standard professional color scheme.</summary>
    public static readonly ColorSchemes Standard = new("#362F49", "#7368A2", "#DBDFC7");

    /// <summary>Light color scheme with soft tones.</summary>
    public static readonly ColorSchemes Light = new("#AFBB9D", "#DBDFC7", "#F4F4F4");

    /// <summary>Dark color scheme with muted tones.</summary>
    public static readonly ColorSchemes Dark = new("#411D1F", "#693F43", "#70302E");

    /// <summary>Warm color scheme with orange/brown tones.</summary>
    public static readonly ColorSchemes Warm = new("#A8540A", "#E7AD54", "#925207");

    /// <summary>Cool color scheme with blue tones.</summary>
    public static readonly ColorSchemes Cool = new("#240b58", "#e3f5f8", "#5728bd");
}
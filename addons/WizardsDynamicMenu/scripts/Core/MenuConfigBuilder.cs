using Godot;
using System;
using WizardsDynamicMenu.Utility;

namespace WizardsDynamicMenu;

/// <summary>
/// Encapsulates menu configuration for padding, spacing, colors, and text defaults.
/// </summary>
public sealed class MenuConfig
{
    public MenuPadding Padding { get; set; }
    public int SpacingSmall { get; set; }
    public int SpacingMedium { get; set; }
    public int SpacingLarge { get; set; }
    public Color? TitleColor { get; set; }
    public Color? TextColor { get; set; }
    public Color? BackgroundColor { get; set; }
    public int TitleFontSize { get; set; }
    public int TitleFontWeight { get; set; }
    public bool TitleBold { get; set; }
    public HorizontalAlignment TitleAlignment { get; set; }
    public StringName Title { get; set; }
}

/// <summary>
/// Fluent builder for creating menu configurations with preset support.
/// </summary>
public sealed class MenuConfigBuilder
{
    private MenuPadding _padding;
    private int _spacingSmall;
    private int _spacingMedium;
    private int _spacingLarge;
    private Color? _titleColor;
    private Color? _textColor;
    private Color? _backgroundColor;
    private int _titleFontSize;
    private int _titleFontWeight;
    private bool _titleBold;
    private HorizontalAlignment _titleAlignment;
    private StringName _title;

    public MenuConfigBuilder()
    {
        ApplyPreset(MenuPreset.Standard);
    }

    /// <summary>
    /// Apply a preset configuration.
    /// </summary>
    public MenuConfigBuilder WithPreset(MenuPreset preset)
    {
        ApplyPreset(preset);
        return this;
    }

    private void ApplyPreset(MenuPreset preset)
    {
        switch (preset)
        {
            case MenuPreset.Compact:
                _padding = new MenuPadding(4, 2, 4, 2);
                _spacingSmall = 2;
                _spacingMedium = 4;
                _spacingLarge = 8;
                _titleFontSize = 20;
                break;
            case MenuPreset.Spacious:
                _padding = new MenuPadding(24, 16, 24, 16);
                _spacingSmall = 8;
                _spacingMedium = 16;
                _spacingLarge = 24;
                _titleFontSize = 36;
                break;
            case MenuPreset.Standard:
            default:
                _padding = new MenuPadding(16, 8, 16, 8);
                _spacingSmall = 4;
                _spacingMedium = 8;
                _spacingLarge = 16;
                _titleFontSize = 28;
                break;
        }

        _titleFontWeight = 900;
        _titleBold = true;
        _titleAlignment = HorizontalAlignment.Center;
        _titleColor = Colors.White;
        _textColor = Colors.White;
        _backgroundColor = null;
        InitializeTextDefaults();
    }

    private void InitializeTextDefaults()
    {
        _title = "Menu";
    }

    /// <summary>
    /// Set padding for all sides.
    /// </summary>
    public MenuConfigBuilder WithPadding(int left, int top, int right, int bottom)
    {
        _padding = new MenuPadding(left, top, right, bottom);
        return this;
    }

    /// <summary>
    /// Set padding using a MenuPadding object.
    /// </summary>
    public MenuConfigBuilder WithPadding(MenuPadding padding)
    {
        _padding = padding;
        return this;
    }

    /// <summary>
    /// Set all spacing values.
    /// </summary>
    public MenuConfigBuilder WithSpacing(int small, int medium, int large)
    {
        _spacingSmall = small;
        _spacingMedium = medium;
        _spacingLarge = large;
        return this;
    }

    /// <summary>
    /// Set medium spacing (small and large scale proportionally).
    /// </summary>
    public MenuConfigBuilder WithSpacing(int medium)
    {
        _spacingMedium = medium;
        _spacingSmall = Math.Max(1, medium / 2);
        _spacingLarge = medium * 2;
        return this;
    }

    /// <summary>
    /// Set title styling.
    /// </summary>
    public MenuConfigBuilder WithTitleStyle(int fontSize, int fontWeight = 900, bool bold = true)
    {
        _titleFontSize = fontSize;
        _titleFontWeight = fontWeight;
        _titleBold = bold;
        return this;
    }

    /// <summary>
    /// Set title alignment.
    /// </summary>
    public MenuConfigBuilder WithTitleAlignment(HorizontalAlignment alignment)
    {
        _titleAlignment = alignment;
        return this;
    }

    /// <summary>
    /// Set colors.
    /// </summary>
    public MenuConfigBuilder WithColors(Color? title = null, Color? text = null, Color? background = null)
    {
        if (title.HasValue)
            _titleColor = title.Value;
        if (text.HasValue)
            _textColor = text.Value;
        if (background.HasValue)
            _backgroundColor = background.Value;
        return this;
    }

    /// <summary>
    /// Set primary text color.
    /// </summary>
    public MenuConfigBuilder WithPrimaryColor(Color color)
    {
        _titleColor = color;
        _textColor = color;
        return this;
    }

    /// <summary>
    /// Set title text.
    /// </summary>
    public MenuConfigBuilder WithTitle(string title)
    {
        _title = new StringName(title);
        return this;
    }

    /// <summary>
    /// Build and return the configuration object.
    /// </summary>
    public MenuConfig Build() => new()
    {
        Padding = _padding,
        SpacingSmall = _spacingSmall,
        SpacingMedium = _spacingMedium,
        SpacingLarge = _spacingLarge,
        TitleColor = _titleColor,
        TextColor = _textColor,
        BackgroundColor = _backgroundColor,
        TitleFontSize = _titleFontSize,
        TitleFontWeight = _titleFontWeight,
        TitleBold = _titleBold,
        TitleAlignment = _titleAlignment,
        Title = _title,
    };
}

/// <summary>
/// Preset configurations for quick menu setup.
/// </summary>
public enum MenuPreset
{
    Compact,
    Standard,
    Spacious,
}

using Godot;
using WizardsDynamicMenu.Utility;

namespace WizardsDynamicMenu.Objects;

/// <summary>Horizontal box layout container with configurable sizing and styling.</summary>
public partial class HBox : HBoxContainer
{
    private StringName _name;
    private SizeFlags _hflags;
    private SizeFlags _vflags;
    private MenuPadding _padding;

    /// <summary>Initializes a new HBox with specified layout parameters.</summary>
    public HBox(StringName name, SizeFlags hflags, SizeFlags vflags, MenuPadding padding = null, MenuConfig config = null)
    {
        config ??= Resources.Menu;
        _name = name;
        _hflags = hflags;
        _vflags = vflags;
        _padding = padding ?? config.Padding;
        SizeFlagsHorizontal = hflags;
        SizeFlagsVertical = vflags;
    }

    /// <summary>Initializes layout properties when the node enters the scene tree.</summary>
    public override void _Ready()
    {
        base._Ready();
        Name = _name;
        SizeFlagsHorizontal = _hflags;
        SizeFlagsVertical = _vflags;
    }
}

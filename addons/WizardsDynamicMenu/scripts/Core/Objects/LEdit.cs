using Godot;
using WizardsDynamicMenu.Utility;

namespace WizardsDynamicMenu.Objects;

/// <summary>LineEdit control for text input with configurable sizing.</summary>
public partial class LEdit : LineEdit
{
    private StringName _name;
    private StringName _text;
    private SizeFlags _hflags;
    private SizeFlags _vflags;
    private MenuPadding _padding;

    /// <summary>Initializes a new LEdit with specified text and layout parameters.</summary>
    public LEdit(StringName name, StringName text, SizeFlags hflags, SizeFlags vflags, MenuPadding padding = null, MenuConfig config = null)
    {
        config ??= Resources.Menu;
        _name = name;
        _text = text;
        _hflags = hflags;
        _vflags = vflags;
        _padding = padding ?? config.Padding;
        SizeFlagsHorizontal = hflags;
        SizeFlagsVertical = vflags;
    }

    /// <summary>Initializes line edit properties when the node enters the scene tree.</summary>
    public override void _Ready()
    {
        base._Ready();
        Name = _name;
        Text = _text;
        SizeFlagsHorizontal = _hflags;
        SizeFlagsVertical = _vflags;
    }
}

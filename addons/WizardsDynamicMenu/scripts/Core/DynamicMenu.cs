using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using WizardsDynamicMenu.Objects;
using WizardsDynamicMenu.Utility;

namespace WizardsDynamicMenu;

/// <summary>
/// Layout orientation for menu containers.
/// </summary>
public enum MenuContainerLayout
{
    Vertical,
    Horizontal,
}

/// <summary>
/// Dynamically generates hierarchical menu UI from a list of menu entries with support for containers, inputs, buttons, and scrollable sections.
/// </summary>
public partial class DynamicMenu {
    /// <summary>Gets or sets the menu name.</summary>
    [Export]
    public StringName Name { get; set; }

    /// <summary>Gets or sets the menu entries.</summary>
    public List<MenuCore> Entries { get; set; }

    /// <summary>Gets or sets the scene tree reference.</summary>
    public SceneTree Tree { get; set; }

    /// <summary>Gets or sets the panel node path.</summary>
    public NodePath newPanelName { get; set; }

    /// <summary>Gets or sets the menu configuration.</summary>
    public MenuConfig Config { get; set; }

    /// <summary>Gets or sets the padding inset between the menu's outer panel and entries.</summary>
    public MenuPadding Padding { get; set; }
    private int _nameCounter;

    private StringName NextId() => new((_nameCounter++).ToString());

    /// <summary>Initializes a new instance of the DynamicMenu class.</summary>
    public DynamicMenu() { }

    /// <summary>Initializes a new instance of the DynamicMenu with specified parameters.</summary>
    public DynamicMenu(SceneTree sceneTree, string name, List<MenuCore> entries = null, MenuConfig config = null) {
        Tree = sceneTree;
        Name = new StringName(name);
        newPanelName = new NodePath(name);
        Entries = entries ?? [];
        Config = config ?? Resources.Menu;
    }

    /// <summary>Concatenates a list of StringNames into a single StringName.</summary>
    public StringName CreateStringName(List<StringName> strings) {
        StringName returnString = new();
        foreach (StringName name in strings)
        {
            returnString += name;
        }
        return returnString;
    }

    /// <summary>Generates the menu UI structure and adds it to the current scene.</summary>
    public void GenerateMenu() {
        if (Tree?.CurrentScene == null)
            return;

        var panel = Tree.CurrentScene.GetNodeOrNull<Panel>(newPanelName);
        if (panel == null)
            return;

        _nameCounter = 0;
        StringName newvBoxName = CreateStringName([Name, "VB"]);
        VBoxContainer vBox = new VBox(name: newvBoxName, hflags: Control.SizeFlags.Fill, vflags: Control.SizeFlags.Fill, config: Config);
        vBox.Alignment = BoxContainer.AlignmentMode.Begin;
        vBox.SetAnchorsPreset(Control.LayoutPreset.FullRect);

        Control root = vBox;
        if (Padding != null)
        {
            MarginContainer margin = new MarginContainer { Name = CreateStringName([Name, "PadMC"]) };
            margin.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            margin.AddThemeConstantOverride("margin_left", Padding.Left);
            margin.AddThemeConstantOverride("margin_top", Padding.Top);
            margin.AddThemeConstantOverride("margin_right", Padding.Right);
            margin.AddThemeConstantOverride("margin_bottom", Padding.Bottom);
            margin.AddChild(vBox);
            root = margin;
        }
        panel.AddChild(root);

        var regularEntries = Entries.Where(item => !item.ScrollSection).ToList();
        var scrollEntries = Entries.Where(item => item.ScrollSection).ToList();

        GenerateSection(vBox, regularEntries);

        if (scrollEntries.Any())
        {
            ScrollContainer scroll = new ScrollContainer();
            scroll.Name = CreateStringName([Name, "SC"]);
            scroll.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            scroll.HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled;
            scroll.VerticalScrollMode = ScrollContainer.ScrollMode.Auto;
            scroll.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
            scroll.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            vBox.AddChild(scroll);

            VBoxContainer slotBox = new VBox(name: CreateStringName([Name, "SlotsVB"]), hflags: Control.SizeFlags.ExpandFill, vflags: Control.SizeFlags.ExpandFill, config: Config);
            slotBox.Alignment = BoxContainer.AlignmentMode.Begin;
            slotBox.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            scroll.AddChild(slotBox);

            GenerateSlotSection(slotBox, scrollEntries);
        }
    }

    private void GenerateSection(VBoxContainer target, List<MenuCore> items)
    {
        foreach (MenuCore item in items)
        {
            GenerateMenuEntry(target, item);
        }
    }

    private void GenerateMenuEntry(Control parent, MenuCore item)
    {
        if (item is MenuContainer container)
        {
            bool vertical = container.Layout == MenuContainerLayout.Vertical;
            StringName prefix = vertical ? "VC-" : "HC-";
            StringName boxName = CreateStringName([parent.Name, prefix, NextId()]);
            Control.SizeFlags vflags = container.ExpandVertical ? Control.SizeFlags.ExpandFill : Control.SizeFlags.Fill;
            BoxContainer box = vertical
                ? new VBox(name: boxName, hflags: Control.SizeFlags.ExpandFill, vflags: vflags, padding: container.Padding, config: Config)
                : new HBox(name: boxName, hflags: Control.SizeFlags.ExpandFill, vflags: vflags, padding: container.Padding, config: Config);
            if (vertical)
                box.Alignment = BoxContainer.AlignmentMode.Begin;
            box.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            if (container.Spacing.HasValue)
                box.AddThemeConstantOverride("separation", container.Spacing.Value);

            if (container.Panel)
            {
                // Padding is applied inside the panel, so children get less room by that amount.
                PanelContainer panel = new PanelContainer { Name = CreateStringName([boxName, "P"]) };
                panel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                panel.SizeFlagsVertical = vflags;
                if (!container.ShowBackground)
                    panel.AddThemeStyleboxOverride("panel", new StyleBoxEmpty());
                else if (container.BackgroundColor.HasValue)
                    panel.AddThemeStyleboxOverride("panel", new StyleBoxFlat { BgColor = container.BackgroundColor.Value });
                MarginContainer inner = new MarginContainer { Name = CreateStringName([boxName, "PM"]) };
                MenuPadding pad = container.Padding ?? Config.Padding;
                inner.AddThemeConstantOverride("margin_left", pad.Left);
                inner.AddThemeConstantOverride("margin_top", pad.Top);
                inner.AddThemeConstantOverride("margin_right", pad.Right);
                inner.AddThemeConstantOverride("margin_bottom", pad.Bottom);
                panel.AddChild(inner);
                inner.AddChild(box);
                container.Control = panel;
            }
            else
            {
                container.Control = box;
            }

            parent.AddChild(container.ControlHost);
            foreach (MenuCore child in container.Children)
            {
                GenerateMenuEntry(box, child);
            }

            return;
        }

        if (item is MenuSpacer spacer)
        {
            Control gap = new Control { Name = CreateStringName([parent.Name, "S-", NextId()]) };
            gap.CustomMinimumSize = parent is VBoxContainer ? new Vector2(0, spacer.Size) : new Vector2(spacer.Size, 0);
            if (spacer.Expand)
            {
                gap.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            }
            spacer.Control = gap;
            parent.AddChild(gap);
            return;
        }

        if (item is MenuInput mi)
        {
            StringName rowName = CreateStringName([parent.Name, "IR-", NextId()]);
            HBoxContainer row = new HBox(name: rowName, hflags: Control.SizeFlags.ExpandFill, vflags: Control.SizeFlags.Fill, config: Config);
            row.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            row.SizeFlagsStretchRatio = mi.StretchRatio;
            parent.AddChild(row);
            parent = row;

            StringName newLabel = CreateStringName([parent.Name, "L-", NextId()]);
            StringName newLabelText = new(mi.Text);
            Control.SizeFlags labelFlags = mi.ExpandLabel ? Control.SizeFlags.ExpandFill : Control.SizeFlags.Fill;
            Label label = new Lbl(name: newLabel, text: newLabelText, hflags: labelFlags, vflags: Control.SizeFlags.Fill, padding: mi.Padding, config: Config);
            label.SizeFlagsHorizontal = labelFlags;
            label.SizeFlagsStretchRatio = 1;
            mi.Label = label;
            parent.AddChild(mi.LabelHost);

            StringName newLineEName = CreateStringName([parent.Name, "E-", NextId()]);
            StringName newLineEText = "";
            LineEdit lineE = new LEdit(name: newLineEName, text: newLineEText, hflags: Control.SizeFlags.ExpandFill, vflags: Control.SizeFlags.Fill, padding: mi.Padding, config: Config);
            lineE.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            lineE.SizeFlagsStretchRatio = 1;
            mi.Control = lineE;
            if (mi.Binding != null)
                mi.Control.Connect(mi.Signal, new Callable(mi.Caller, mi.Binding));

            parent.AddChild(mi.ControlHost);
        }
        else if (item is MenuText mt)
        {
            StringName newTextName = CreateStringName([parent.Name, "T-", NextId()]);
            StringName newTextText = new(mt.Text);
            Label text = new Lbl(name: newTextName, text: newTextText, hflags: Control.SizeFlags.ExpandFill, vflags: Control.SizeFlags.Fill, padding: mt.Padding, config: Config);
            text.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            text.SizeFlagsStretchRatio = 1;
            if (mt.Alignment is HorizontalAlignment alignment)
            {
                text.HorizontalAlignment = alignment;
            }

            if (mt is MenuTitle)
            {
                text.HorizontalAlignment = Config.TitleAlignment;
                text.AddThemeFontSizeOverride("font_size", Config.TitleFontSize);

                if (Config.TitleBold)
                {
                    using var titleFont = new SystemFont
                    {
                        FontWeight = Config.TitleFontWeight,
                    };
                    text.AddThemeFontOverride("font", titleFont);
                }
            }

            mt.Control = text;
            parent.AddChild(mt.ControlHost);
        }
        else if (item is MenuButton mb)
        {
            StringName newButtName = CreateStringName([parent.Name, "B-", NextId()]);
            StringName newButtText = new(mb.Text);
            Button butt = new Btn(name: newButtName, text: newButtText, hflags: Control.SizeFlags.ExpandFill, vflags: Control.SizeFlags.Fill, padding: mb.Padding, config: Config);
            butt.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            butt.SizeFlagsStretchRatio = 1;
            mb.Control = butt;
            if (mb.Binding != null)
                mb.Control.Connect(mb.Signal, new Callable(mb.Caller, mb.Binding));

            butt.MouseEntered += () => PlayMouseoverPulse(butt);
            parent.AddChild(mb.ControlHost);
        }
    }

    private void GenerateSlotSection(VBoxContainer target, List<MenuCore> items)
    {
        foreach (var item in items)
        {
            if (item is MenuContainer)
            {
                GenerateMenuEntry(target, item);
                continue;
            }

            if (item is not MenuButton mb)
            {
                continue;
            }

            StringName newButtName = CreateStringName([target.Name, "B-", NextId(), "-"]);
            StringName newButtText = new(mb.Text);
            Button butt = new Btn(name: newButtName, text: newButtText, hflags: Control.SizeFlags.ExpandFill, vflags: Control.SizeFlags.ShrinkCenter, padding: mb.Padding, config: Config);
            butt.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            butt.AnchorLeft = 0;
            butt.AnchorRight = 1;
            butt.OffsetLeft = 0;
            butt.OffsetRight = 0;
            butt.SizeFlagsStretchRatio = 1;
            mb.Control = butt;

            if (mb.Binding != null)
            {
                mb.Control.Connect(mb.Signal, new Callable(mb.Caller, mb.Binding));
            }

            butt.MouseEntered += () => PlayMouseoverPulse(butt);

            mb.Control = butt;
            target.AddChild(mb.ControlHost);
        }
    }
    
    /// <summary>Returns a flattened enumeration of all menu entries including nested children.</summary>
    public IEnumerable<MenuCore> Flatten() => Flatten(Entries);

    /// <summary>Recursively flattens a hierarchical collection of menu entries.</summary>
    private static IEnumerable<MenuCore> Flatten(IEnumerable<MenuCore> items)
    {
        foreach (MenuCore item in items)
        {
            yield return item;
            if (item is MenuContainer container)
            {
                foreach (MenuCore child in Flatten(container.Children))
                {
                    yield return child;
                }
            }
        }
    }

    /// <summary>Finds a menu entry by its unique identifier.</summary>
    public MenuCore FindById(string id) => Flatten().FirstOrDefault(m => m.Id == id);

    /// <summary>Validates all required menu inputs to ensure they are not empty.</summary>
    public bool ValidateMenu() {
        bool passValidation = true;
        foreach (MenuCore item in Flatten())
        {
            if (item.Required == true)
            {
                if (item is MenuInput)
                {
                    if (String.IsNullOrEmpty(((MenuInput)item).Control.Text))
                        passValidation = false;
                }
            }
        }
        return passValidation;
    }

    /// <summary>Returns the first required menu input that is empty, or null if validation passes.</summary>
    public MenuInput GetValidationError() {
        foreach (MenuCore item in Flatten())
        {
            if (item.Required == true)
            {
                if (item is MenuInput)
                {
                    return (MenuInput)item;
                }
            }
        }
        return null;
    }

    /// <summary>Removes the menu UI from the scene.</summary>
    public void MenuExit() {
        if (Tree?.CurrentScene == null)
            return;

        NodePath name = new(Name);
        var panel = Tree.CurrentScene.GetNodeOrNull<Panel>(name);
        panel?.QueueFree();
    }

    private static void PlayMouseoverPulse(Button button)
    {
        if (button == null)
        {
            return;
        }

        button.PivotOffset = button.Size / 2f;

        NodePath scaleProperty = "scale";
        var tween = button.CreateTween();
        tween.TweenProperty(button, scaleProperty, MenuDefaults.Tween.ScaleGrow, MenuDefaults.Tween.GrowDuration)
            .SetTrans(Tween.TransitionType.Cubic)
            .SetEase(Tween.EaseType.Out);
        tween.TweenProperty(button, scaleProperty, MenuDefaults.Tween.ScaleShrink, MenuDefaults.Tween.ShrinkDuration)
            .SetTrans(Tween.TransitionType.Cubic)
            .SetEase(Tween.EaseType.InOut);
        tween.TweenProperty(button, scaleProperty, MenuDefaults.Tween.ScaleNormal, MenuDefaults.Tween.NormalDuration)
            .SetTrans(Tween.TransitionType.Cubic)
            .SetEase(Tween.EaseType.Out);
    }
}

/// <summary>Base class for all menu entry types.</summary>
public class MenuCore {
    /// <summary>Gets or sets the unique identifier.</summary>
    public string Id { get; set; }

    /// <summary>Gets or sets the display text.</summary>
    public StringName Text { get; set; }

    /// <summary>Gets or sets whether this entry is required (for validation).</summary>
    public bool Required { get; set; }

    /// <summary>Gets or sets the signal handler binding name.</summary>
    public StringName Binding { get; set; }

    /// <summary>Gets or sets the signal name to connect to.</summary>
    public StringName Signal { get; set; }

    /// <summary>Gets or sets the signal caller object.</summary>
    public GodotObject Caller { get; set; }

    /// <summary>Gets or sets whether this entry belongs in a scroll section.</summary>
    public bool ScrollSection { get; set; }

    /// <summary>Gets or sets the padding for this entry.</summary>
    public MenuPadding Padding { get; set; }

    private Control _control;
    private Control _controlHost;
    private Label _label;
    private Control _labelHost;

    public virtual Control Control
    {
        get => _control;
        set
        {
            _control = value;
            _controlHost = WrapControl(value);
        }
    }

    public Control ControlHost => _controlHost ?? _control;

    public virtual Label Label
    {
        get => _label;
        set
        {
            _label = value;
            _labelHost = WrapControl(value);
        }
    }

    public Control LabelHost => _labelHost ?? _label;

    protected virtual Control WrapControl(Control control)
    {
        if (control == null)
        {
            return null;
        }

        var parent = control.GetParent();
        if (parent is MarginContainer alreadyWrapped)
        {
            return alreadyWrapped;
        }

        if (Padding == null ||
            (Padding.Left == 0 && Padding.Top == 0 && Padding.Right == 0 && Padding.Bottom == 0))
        {
            return control;
        }

        MarginContainer margin = new MarginContainer();
        margin.Name = new StringName($"{control.Name}MC");
        margin.AddThemeConstantOverride("margin_left", Padding.Left);
        margin.AddThemeConstantOverride("margin_top", Padding.Top);
        margin.AddThemeConstantOverride("margin_right", Padding.Right);
        margin.AddThemeConstantOverride("margin_bottom", Padding.Bottom);
        margin.SizeFlagsHorizontal = control.SizeFlagsHorizontal;
        margin.SizeFlagsVertical = control.SizeFlagsVertical;
        margin.SizeFlagsStretchRatio = control.SizeFlagsStretchRatio;
        margin.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        margin.AnchorLeft = 0;
        margin.AnchorRight = 1;
        margin.OffsetLeft = 0;
        margin.OffsetRight = 0;
        margin.AddChild(control);
        return margin;
    }
}

/// <summary>Container for grouping menu entries horizontally or vertically.</summary>
public class MenuContainer : MenuCore
{
    /// <summary>Gets or sets the layout orientation.</summary>
    public MenuContainerLayout Layout { get; set; } = MenuContainerLayout.Vertical;

    /// <summary>Gets or sets the spacing between children (optional).</summary>
    public int? Spacing { get; set; }

    /// <summary>Gets or sets whether the container expands vertically to fill available space.</summary>
    public bool ExpandVertical { get; set; } = true;

    /// <summary>Gets or sets whether to draw as a styled panel where padding becomes inner padding.</summary>
    public bool Panel { get; set; }

    /// <summary>Gets or sets whether to show the panel background.</summary>
    public bool ShowBackground { get; set; } = false;

    /// <summary>Gets or sets the override background color for the panel.</summary>
    public Color? BackgroundColor { get; set; }

    /// <summary>Gets or sets the child menu entries.</summary>
    public List<MenuCore> Children { get; set; } = [];

    /// <summary>Returns the wrapped control or the control itself if it's a panel.</summary>
    protected override Control WrapControl(Control control) => Panel ? control : base.WrapControl(control);
}

/// <summary>Gap between menu entries with optional expansion to fill available space.</summary>
public class MenuSpacer : MenuCore
{
    /// <summary>Gets or sets the fixed length of the spacer along the parent's axis.</summary>
    public int Size { get; set; } = MenuDefaults.Spacing.Medium;

    /// <summary>Gets or sets whether the spacer should expand to fill available space.</summary>
    public bool Expand { get; set; }
}

/// <summary>Display text with optional alignment control.</summary>
public class MenuText : MenuCore {
    /// <summary>Gets or sets the horizontal alignment of the text.</summary>
    public HorizontalAlignment? Alignment { get; set; }

    /// <summary>Gets or sets the Label control for this text entry.</summary>
    public new Label Control
    {
        get => (Label)base.Control;
        set => base.Control = value;
    }
}

/// <summary>Title text entry with styled formatting.</summary>
public class MenuTitle : MenuText { }

/// <summary>Informational text entry.</summary>
public class MenuInfo : MenuText { }

/// <summary>Text input field with optional label.</summary>
public class MenuInput : MenuCore {
    /// <summary>Gets or sets the stretch ratio relative to sibling expanding entries.</summary>
    public float StretchRatio { get; set; } = 1;

    /// <summary>Gets or sets whether the label expands to fill available width.</summary>
    public bool ExpandLabel { get; set; } = true;

    /// <summary>Gets or sets the LineEdit control for this input.</summary>
    public new LineEdit Control
    {
        get => (LineEdit)base.Control;
        set => base.Control = value;
    }

    /// <summary>Gets or sets the Label for this input.</summary>
    public new Label Label
    {
        get => (Label)base.Label;
        set => base.Label = value;
    }

    /// <summary>Gets or sets the text value of the input.</summary>
    public StringName TextValue
    {
        get => new StringName(Control.Text);
        set => Control.Text = value;
    }
}

/// <summary>Clickable button with optional signal binding.</summary>
public class MenuButton : MenuCore {
    /// <summary>Gets or sets the Button control.</summary>
    public new Button Control
    {
        get => (Button)base.Control;
        set => base.Control = value;
    }

    /// <summary>Gets or sets the slot index for this button.</summary>
    public int Slot { get; internal set; }
}

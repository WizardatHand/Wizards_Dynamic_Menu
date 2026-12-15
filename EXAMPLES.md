# Wizards Dynamic Menu Examples

This guide covers four example scenes and demonstrates patterns for using Wizards Dynamic Menu in Godot. The snippets illustrate the relevant APIs; they are not complete standalone scripts.

The snippets use `WizardsDynamicMenu.MenuButton` to distinguish it from `Godot.MenuButton`. Alternatively, add `using MenuButton = WizardsDynamicMenu.MenuButton;` to your script.

## Quick Start

Install the addon, including its `scenes/` and `scripts/` folders, into `addons/WizardsDynamicMenu/` in a Godot .NET project. Paths below are relative to that addon folder. Build the project, open an example scene under `addons/WizardsDynamicMenu/scenes/`, and press F6 to run it.

## Examples Overview

### Example 1: Basic Menu
**Files:** `scenes/Example1_BasicMenu.tscn` and `scripts/Examples/BasicMenuExample.cs`

**What it demonstrates:**
- Creating a simple vertical menu with buttons
- Basic DynamicMenu setup and configuration
- Connecting button signals to handlers
- Using MenuConfigBuilder for styling

**Menu Structure:**
- Title: "Main Menu"
- Three buttons: Start, Options, Quit
- Each button connected to a handler function

**Key Concepts:**
- `MenuButton` - Interactive button elements
- `MenuTitle` - Styled title text
- `MenuSpacer` - Visual spacing between elements
- Signal binding with `Binding` and `Caller`

**Code Walkthrough:**

```csharp
// 1. Create a panel to hold the menu
var panel = new Panel { Name = "MainMenu" };
panel.SetAnchorsPreset(Control.LayoutPreset.Center);
GetTree().CurrentScene.AddChild(panel);

// 2. Configure menu styling using the builder pattern
var config = new MenuConfigBuilder()
    .WithPreset(MenuPreset.Standard)
    .WithPadding(16, 12, 16, 12)
    .WithColors(title: Colors.LightBlue, text: Colors.White)
    .WithTitle("Main Menu")
    .Build();

// 3. Create menu entries (buttons, text, containers, etc.)
_menu = new DynamicMenu(GetTree(), "MainMenu", config: config)
{
    Padding = new MenuPadding(16, 12, 16, 12),
    Entries = [
        new MenuTitle { Text = "Main Menu" },
        new MenuSpacer { Size = 12 },
        new WizardsDynamicMenu.MenuButton {
            Text = "Start",
            Binding = new StringName(nameof(OnStartPressed)),
            Caller = this,
            Signal = Button.SignalName.Pressed
        },
        // ... more buttons
    ]
};

// 4. Generate the actual UI from the menu structure
_menu.GenerateMenu();

// 5. Define signal handlers
private void OnStartPressed() => GD.Print("Start pressed!");
```

**Modifications:**
- Change `WithPreset()` to use `MenuPreset.Compact` or `MenuPreset.Spacious` for different styles
- Adjust padding with `WithPadding(left, top, right, bottom)`
- Add more buttons by creating additional `MenuButton` entries
- Change colors with `WithColors(title, text, background)`

---

### Example 2: Player Form
**Files:** `scenes/Example2_PlayerForm.tscn` and `scripts/Examples/PlayerFormExample.cs`

**What it demonstrates:**
- Creating form-style input layouts with labels and text fields
- Using MenuInput for collecting user data
- Form validation with Required fields
- Extracting and processing input values

**Menu Structure:**
- Title: "Player Information"
- Three input fields with labels: Name, Email, Age
- Submit and Cancel buttons

**Key Concepts:**
- `MenuInput` - Text input fields with labels
- `ExpandLabel` - Control how labels and inputs split space
- `Required` field validation
- `TextValue` property for getting/setting input data
- `ValidateMenu()` for required-field validation

**Code Walkthrough:**

```csharp
// 1. Create MenuInput fields with labels
_nameInput = new MenuInput {
    Id = "name",
    Text = "Name:",           // Label text
    ExpandLabel = false,      // Label keeps natural width
    Required = true,          // Must be filled to validate
    Padding = new MenuPadding(0, 4, 8, 4)
};

// 2. Add fields to menu entries
_menu = new DynamicMenu(GetTree(), "PlayerForm") {
    Entries = [
        new MenuTitle { Text = "Player Information" },
        _nameInput,
        _emailInput,
        _ageInput,
        new WizardsDynamicMenu.MenuButton {
            Text = "Submit",
            Binding = new StringName(nameof(OnSubmitPressed)),
            Caller = this,
            Signal = Button.SignalName.Pressed
        },
    ]
};

// 3. Validate and extract data on form submission
private void OnSubmitPressed() {
    // Check if all required fields are filled
    if (!_menu.ValidateMenu()) {
        var errorField = _menu.Flatten().OfType<MenuInput>()
            .First(input => input.Required && string.IsNullOrEmpty(input.Control.Text));
        GD.PrintErr($"Validation failed: {errorField.Text} is required!");
        return;
    }

    // Get values from input fields
    var name = _nameInput.TextValue;
    var email = _emailInput.TextValue;
    var age = _ageInput.TextValue;
    
    // Process data...
}

// 4. Clear form after submission
private void ClearForm() {
    _nameInput.TextValue = "";
    _emailInput.TextValue = "";
    _ageInput.TextValue = "";
}
```

`GetValidationError()` currently returns the first required input, not necessarily the empty one. The example above uses LINQ to locate the empty input; add `using System.Linq;`.

**Modifications:**
- Add more input fields by creating additional `MenuInput` objects
- Change `ExpandLabel` to `true` to make labels expand (useful for wider forms)
- Set `Required = false` for optional fields
- Add validation logic before processing (e.g., email format validation)
- Use different `StretchRatio` values to adjust column widths in the form

---

### Example 3: Nested Menu
**Files:** `scenes/Example3_NestedMenu.tscn` and `scripts/Showcase/NestedMenuShowcase.cs`

**What it demonstrates:**
- Creating three levels of settings pages
- Combining vertical and horizontal `MenuContainer` layouts
- Cycling through example options in the detail page
- Replacing pages and returning to previous pages with a history stack

**Menu Structure:**
- Level 1: Settings, with Display, Audio, and Game categories, plus Reset to Defaults and Back
- Level 2: A category page leading to its detail page
- Level 3: Action buttons on the left and selectable options on the right, with a Back button

The options are demonstration values kept in memory; the example does not apply actual display, audio, or game settings.

**Key Concepts:**
- `MenuContainer` - Layout container for grouping menu items
- `MenuContainerLayout.Vertical` - Stack items vertically
- `MenuContainerLayout.Horizontal` - Arrange items horizontally
- `ExpandVertical` - Control vertical expansion
- `Spacing` - Gap between child elements
- `Children` - List of nested menu items

**Code Walkthrough:**

```csharp
// The detail page places an action column beside the options panel.
new MenuContainer
{
    Layout = MenuContainerLayout.Horizontal,
    ExpandVertical = false,
    Spacing = 20,
    Children =
    [
        new MenuContainer
        {
            Layout = MenuContainerLayout.Vertical,
            ExpandVertical = false,
            Spacing = 8,
            Children =
            [
                Button("action1", actions[0], nameof(OnActionPressed)),
                Button("action2", actions[1], nameof(OnRevertPressed)),
            ]
        },
        new MenuContainer
        {
            Layout = MenuContainerLayout.Vertical,
            ExpandVertical = false,
            Spacing = 4,
            Panel = true,
            ShowBackground = true,
            BackgroundColor = new Color(0, 0, 0, 0.35f),
            Children = list
        },
    ]
}
```

Here, `Button` is an example helper, and `actions` and `list` contain the current category's actions and option entries.

**Advanced Features:**

```csharp
// Panel containers can have backgrounds
new MenuContainer {
    Panel = true,
    ShowBackground = true,
    BackgroundColor = new Color(0.2f, 0.2f, 0.2f, 1f),
    Children = [ /* items */ ]
}

// Use padding for spacing inside containers
new MenuContainer {
    Padding = new MenuPadding(12, 8, 12, 8),
    Children = [ /* items */ ]
}
```

**Modifications:**
- Add more nested containers to create deeper hierarchies
- Combine vertical and horizontal containers for complex layouts
- Use `Panel = true` to draw visual containers around button groups
- Adjust `Spacing` for different gaps between items
- Create submenu navigation by using multiple `DynamicMenu` instances

---

### Example 4: Advanced Menu

**Files:** `scenes/Example4_AdvancedMenu.tscn` and `scripts/Showcase/AdvancedMenuShowcase.cs`

This example shows:

- Main, settings, game settings, display settings, controls, help, save, and load pages with back navigation; Escape also navigates back or hides/reopens the main menu
- Different page themes, nested horizontal and vertical layouts, and padded panels
- World and player fields, validation, and values retained while navigating
- A difficulty toggle saved with each slot and a contrast toggle that changes only the example theme
- Twelve dynamically generated, scrollable slots wired to their individual save or load actions
- Keyboard, mouse, and controller rebinding, conflict swapping, cancellation with Escape, and reset

Run the scene, change the world or player name, save to a slot, and load it again. Under **Settings > Controls**, try input capture. Saves and sample bindings are in memory only and are discarded when the scene closes. The example uses its own temporary input actions.

The addon's `InputBindingManager` instead saves its bindings in `user://bindings.cfg` and operates on the project's configured actions; see the [API reference](API.md#inputbindingmanager).

## Tips for Modifying Examples

### Styling and Colors

```csharp
// Use different presets
.WithPreset(MenuPreset.Compact)    // Tight spacing
.WithPreset(MenuPreset.Standard)   // Balanced (default)
.WithPreset(MenuPreset.Spacious)   // Loose spacing

// Customize individual aspects
.WithPadding(20, 20, 20, 20)       // Outer padding
.WithSpacing(medium: 12)            // Auto-scale small/medium/large
.WithTitleStyle(fontSize: 32, bold: true)
.WithColors(
    title: Colors.LightCyan,
    text: Colors.White,
    background: new Color(0.1f, 0.1f, 0.1f, 1f)
)
```

### Creating Reusable Menu Components

```csharp
// Create a helper method to build common button groups
private List<MenuCore> CreateSettingsButtons() => [
    new WizardsDynamicMenu.MenuButton {
        Text = "Display",
        Binding = new StringName(nameof(OnDisplayPressed)),
        Caller = this,
        Signal = Button.SignalName.Pressed
    },
    new WizardsDynamicMenu.MenuButton {
        Text = "Audio",
        Binding = new StringName(nameof(OnAudioPressed)),
        Caller = this,
        Signal = Button.SignalName.Pressed
    },
];

// Use in menu
_menu.Entries = [
    new MenuTitle { Text = "Settings" },
    new MenuContainer {
        Children = CreateSettingsButtons()
    }
];
```

### Input Validation

```csharp
// Check specific field validation
private bool ValidateEmail(string email) => email.Contains("@");

// Apply validation on submit
private void OnSubmitPressed() {
    if (!ValidateEmail(_emailInput.TextValue)) {
        GD.PrintErr("Invalid email format!");
        return;
    }
    // Process...
}

// Use MenuInput.Required for mandatory fields
_nameInput.Required = true;
_optionalField.Required = false;
```

### Signal Binding Patterns

```csharp
// Connect to instance method
new WizardsDynamicMenu.MenuButton {
    Binding = new StringName(nameof(OnButtonPressed)),
    Caller = this,
    Signal = Button.SignalName.Pressed
}

// Define the handler
private void OnButtonPressed() => GD.Print("Button clicked!");
```

---

## Common Patterns

### Modal Menu (Blocking)

```csharp
public override void _Ready() {
    // Create menu that blocks input until closed
    var modal = GetTree().CurrentScene.GetChild(0);
    modal.MouseFilter = Control.MouseFilterEnum.Pass;
    // Menu blocks interaction with scene below
}
```

### Menu Hierarchy with Back Navigation

```csharp
private Stack<MenuPage> _menuStack = new();

private void ShowSubMenu(MenuPage page) {
    _menuStack.Push(_currentPage);
    ShowPage(page);
}

private void OnBackPressed() {
    if (_menuStack.Count > 0) {
        ShowPage(_menuStack.Pop());
    }
}
```

### Dynamic Menu Reloading

```csharp
private void RefreshMenu() {
    var panel = GetTree().CurrentScene.GetNode<Panel>(_menu.newPanelName);
    foreach (var child in panel.GetChildren()) {
        panel.RemoveChild(child);
        child.QueueFree();
    }
    _menu.GenerateMenu();
}
```

This clears every child of the target panel, so use a panel dedicated to the menu. `MenuExit()` deletes the panel itself.

---

## Troubleshooting

**Menu doesn't appear:**
- Ensure panel exists: `GetTree().CurrentScene.GetNodeOrNull<Panel>(panelName)`
- Call `GenerateMenu()` after creating DynamicMenu
- Check the menu's `Config` or the default `Resources.Menu` is properly configured

**Buttons don't respond:**
- Verify `Binding` matches method name exactly
- Ensure `Caller` is correct (usually `this`)
- Check `Signal` is `Button.SignalName.Pressed`

**Input fields empty:**
- Verify `MenuInput` objects are stored (not created inline)
- Access via field reference: `_inputField.TextValue`
- Check field visibility in generated UI

**Layout issues:**
- Use `ExpandLabel = false` for fixed-width labels in forms
- Adjust `Spacing` in containers for better alignment
- Use `MenuSpacer` for explicit gaps between sections

---

## See Also

- [API reference](API.md) - Public API and configuration reference
- [Configuration Guide](CONFIGURATION.md) - Detailed styling options

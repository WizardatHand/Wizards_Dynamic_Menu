# Wizards Dynamic Menu Quickstart Guide

Welcome to **Wizards Dynamic Menu**! This guide will get you up and running with dynamic menu generation in Godot 4.x in about 60 minutes. Whether you're building a main menu, settings interface, or in-game forms, this guide covers everything you need to get started.

---

## 1. Installation (5 minutes)

### Option A: NuGet Package (Recommended for C# Projects)

If you're using a Godot C# project, install via NuGet. This project targets Godot .NET SDK 4.6.3:

```powershell
# From your project root
dotnet add package WizardsDynamicMenu
```

Then in your C# script:

```csharp
using WizardsDynamicMenu;
```

The examples use `WizardsDynamicMenu.MenuButton` to distinguish it from `Godot.MenuButton`. Alternatively, add `using MenuButton = WizardsDynamicMenu.MenuButton;` to your script.

### Option B: Godot Addon

1. Download the addon files from the [public repository](https://github.com/WizardatHand/Wizards_Dynamic_Menu).
2. Copy the repository's `plugin.cfg`, `plugin.gd`, `plugin.gd.uid`, `scripts/`, `scenes/`, `README.md`, and `LICENSE` into an addon folder in your Godot .NET project:
   ```
   your-godot-project/
   └── addons/
       └── WizardsDynamicMenu/
           ├── plugin.cfg
           ├── README.md
           ├── LICENSE
           ├── scripts/
           └── scenes/
   ```
3. Open your Godot project
4. Go to **Project → Project Settings → Plugins**
5. Find "Wizards Dynamic Menu" and click **Enable**

### Verify Installation

Add a `Panel` named `InstallTest` directly under the current scene's root, and resize it to the size of menu you want (ie: x: 400, y: 100). Attach a new C# script named `InstallTest.cs` to that Panel with this code.

The script's class name, the file name, and the node name all match (`InstallTest`), and the class derives from `Panel` because it is attached to a Panel. The menu is generated inside the panel it is attached to by passing the node's own `Name` to `DynamicMenu`.

```csharp
using Godot;
using WizardsDynamicMenu;

public partial class InstallTest : Panel
{
    public override void _Ready()
    {
        GD.Print("Wizards Dynamic Menu is installed!");
        
        // Create a simple menu to verify; Name is this panel's node name
        var testMenu = new DynamicMenu(GetTree(), Name, new()
        {
            new MenuTitle { Text = "Installation Successful!" },
            new MenuText { Text = "You're ready to build dynamic menus." }
        });
        
        testMenu.GenerateMenu();
    }
}
```

**Expected Result:** When you run this scene, you should see "Installation Successful!" in the game viewport and "Wizards Dynamic Menu is installed!" in Godot's Output panel.

---

## 2. Your First Menu (10 minutes)

### Create a Basic Menu Scene

Let's build a simple main menu with three buttons. This demonstrates the core workflow.

#### Step 1: Create the Scene

In Godot:
1. Right-click in the Scene panel → **New Scene**
2. Change to **2D** for the editor type
3. Select Change Type... from the context menu on the root node, change to **Control** type, rename it to `MainMenuPanel`
4. Add a **Panel** child node directly under the root, name it `GameMenu`, resize and move it to the size and location of your choosing (size suggestion -> x: 300, y: 200)
5. Attach a new C# script named `GameMenu.cs` to the Panel (this is where the menu code goes). Please note the naming consistency of the node name, script file name, and class name, this is to help keep your sanity intact.

#### Step 2: Write the Menu Code

```csharp
using Godot;
using WizardsDynamicMenu;
using WizardsDynamicMenu.Utility;

public partial class GameMenu : Panel
{
    private DynamicMenu _menu;

    public override void _Ready()
    {
        // Create menu with entries
        // Name is this panel's node name ("GameMenu"), the menu is built inside this panel
        _menu = new DynamicMenu(GetTree(), Name, new()
        {
            new MenuTitle { Text = "Welcome to My Game" },
            new MenuSpacer { Size = 20 },
            
            new WizardsDynamicMenu.MenuButton
            {
                Id = "start_btn",
                Text = "Start Game",
                Binding = new StringName(nameof(OnStartClicked)),
                Caller = this,
                Signal = Button.SignalName.Pressed
            },
            
            new WizardsDynamicMenu.MenuButton
            {
                Id = "settings_btn",
                Text = "Settings",
                Binding = new StringName(nameof(OnSettingsClicked)),
                Caller = this,
                Signal = Button.SignalName.Pressed
            },
            
            new WizardsDynamicMenu.MenuButton
            {
                Id = "quit_btn",
                Text = "Quit",
                Binding = new StringName(nameof(OnQuitClicked)),
                Caller = this,
                Signal = Button.SignalName.Pressed
            }
        });

        _menu.GenerateMenu();
    }

    private void OnStartClicked()
    {
        GD.Print("Game started!");
        _menu.MenuExit();
        // Load game scene here
    }

    private void OnSettingsClicked()
    {
        GD.Print("Opening settings menu...");
        // Replace menu with settings menu
    }

    private void OnQuitClicked()
    {
        GD.Print("Goodbye!");
        GetTree().Quit();
    }
}
```

The examples use `WizardsDynamicMenu.MenuButton` to distinguish it from `Godot.MenuButton`. Alternatively, you can choose to use the `using` statement `using MenuButton = WizardsDynamicMenu.MenuButton;` if you don't want the fully qualified name in your methods.

#### Step 3: Attach to Scene

1. In the Scene panel, select the **Panel** node (not the Control root)
2. In the Inspector, find the script property and confirm your GameMenu.cs script is selected
3. Confirm the script derives from `Panel` and the Panel is a direct child of the scene root; otherwise the menu is not generated and nothing is drawn

#### Expected Output

When you run the current scene (F6), you should see:

```
┌─────────────────────────────┐
│   Welcome to My Game        │
│                             │
│      [Start Game]           │
│      [Settings]             │
│      [Quit]                 │
└─────────────────────────────┘
```

**Try it:**
- Click each button to see the console messages
- Each button prints a message when clicked

---

## 3. Common Patterns (20 minutes)

> **Note:** The name passed to the `DynamicMenu` is the name of the `Panel` node (a direct child of the current scene's root) that the menu was in from the example above. In the snippets below the names such as `"VerticalMenu"` are placeholders; in your own scripts pass `Name` from a script attached to that Panel, as in Section 2.

### Pattern 1: Vertical Menu (Default)

The basic pattern—items stack top to bottom:

```csharp
_menu = new DynamicMenu(GetTree(), Name, new()
{
    new MenuTitle { Text = "Options" },
    new WizardsDynamicMenu.MenuButton { Text = "Option A" },
    new WizardsDynamicMenu.MenuButton { Text = "Option B" },
    new WizardsDynamicMenu.MenuButton { Text = "Option C" }
});
```

**When to use:** Main menus, navigation lists, most game UIs.

---

### Pattern 2: Horizontal Layout

Group buttons side-by-side using `MenuContainer`:

```csharp
_menu = new DynamicMenu(GetTree(), Name, new()
{
    new MenuTitle { Text = "Actions" },
    new MenuSpacer { Size = 20 },
    
    new MenuContainer
    {
        Layout = MenuContainerLayout.Horizontal,
        Spacing = 10,
        Children = new()
        {
            new WizardsDynamicMenu.MenuButton { Text = "Save" },
            new WizardsDynamicMenu.MenuButton { Text = "Load" },
            new WizardsDynamicMenu.MenuButton { Text = "Cancel" }
        }
    }
});
```

**When to use:** Action bars, button groups, multi-option decisions.

---

### Pattern 3: Text Labels

Display static text or information:

```csharp
var menu = new DynamicMenu(GetTree(), Name, new()
{
    new MenuTitle { Text = "Game Over" },
    new MenuSpacer { Size = 15 },
    
    new MenuText 
    { 
        Text = "Final Score: 42,500",
        Alignment = HorizontalAlignment.Center
    },
    
    new MenuText 
    { 
        Text = "Time: 5:32",
        Alignment = HorizontalAlignment.Center
    },
    
    new MenuSpacer { Size = 20 },
    new WizardsDynamicMenu.MenuButton { Text = "Return to Main Menu" }
});
```

**When to use:** Score displays, messages, descriptions, information panels.

---

### Pattern 4: Input Fields

Collect user data with labeled text inputs:

```csharp
var nameInput = new MenuInput
{
    Id = "player_name",
    Text = "Player Name:",
    Required = true,
    ExpandLabel = false,
    Padding = new MenuPadding { Bottom = 10 }
};

var emailInput = new MenuInput
{
    Id = "player_email",
    Text = "Email:",
    Required = true,
    ExpandLabel = false
};

_menu = new DynamicMenu(GetTree(), Name, new()
{
    new MenuTitle { Text = "Register Player" },
    new MenuSpacer { Size = 15 },
    nameInput,
    emailInput,
    new MenuSpacer { Size = 20 },
    new WizardsDynamicMenu.MenuButton { Text = "Register" }
});

menu.GenerateMenu();

// Access input values later
string name = nameInput.TextValue;
string email = emailInput.TextValue;
```

**When to use:** Player registration, settings forms, search bars, login screens.

---

### Pattern 5: Nested Containers

Organize menu items into logical groups:
This example will exceed the size of the menu panel from other examples, so adjust for the extra content.

```csharp
var menu = new DynamicMenu(GetTree(), Name, new()
{
    new MenuTitle { Text = "Game Settings" },
    
    new MenuContainer
    {
        Layout = MenuContainerLayout.Vertical,
        Spacing = 15,
        Padding = new MenuPadding { Left = 10, Top = 10, Right = 10, Bottom = 10 },
        Children = new()
        {
            new MenuText 
            { 
                Text = "🔊 Audio", 
                Alignment = HorizontalAlignment.Left 
            },
            new MenuInput { Text = "Master Volume:" },
            new MenuInput { Text = "Music Volume:" },
            
            new MenuSpacer { Size = 20 },
            
            new MenuText 
            { 
                Text = "🎮 Video", 
                Alignment = HorizontalAlignment.Left 
            },
            new MenuInput { Text = "Resolution:" },
            new MenuInput { Text = "Quality:" }
        }
    },
    
    new MenuSpacer { Size = 30 },
    
    new MenuContainer
    {
        Layout = MenuContainerLayout.Horizontal,
        Spacing = 10,
        Children = new()
        {
            new WizardsDynamicMenu.MenuButton { Text = "Save" },
            new WizardsDynamicMenu.MenuButton { Text = "Cancel" }
        }
    }
});

menu.GenerateMenu();
```

**When to use:** Complex dialogs, hierarchical menus, multi-section forms.

---

### Pattern 6: Scrollable Lists

Display many items without filling the screen:

```csharp
var items = new List<MenuCore>
{
    new MenuTitle { Text = "Inventory" },
    new MenuSpacer { Size = 10 }
};

// Add many items (they'll scroll if needed)
for (int i = 1; i <= 50; i++)
{
    items.Add(new WizardsDynamicMenu.MenuButton
    {
        Id = $"item_{i}",
        Text = $"Item #{i}",
        ScrollSection = true,  // ← Key: marks items as scrollable
        Binding = new StringName(nameof(OnItemSelected)),
        Caller = this,
        Signal = Button.SignalName.Pressed
    });
}

var menu = new DynamicMenu(GetTree(), Name, items);
menu.GenerateMenu();```

Add the new handler for this example

```csharp
private void OnItemSelected()
{
    GD.Print("Item selected from scrollable list");
}
```

**When to use:** Large lists (inventory, achievements, chat messages), data with unknown size.

---

## 4. Configuration (15 minutes)

### Preset Configurations

Use built-in presets for consistent styling:

#### Compact Style (Tight Spacing)

```csharp
var menu = new DynamicMenu(GetTree(), Name, new()
{
    new MenuTitle { Text = "Quick Menu" },
    new WizardsDynamicMenu.MenuButton { Text = "Option A" },
    new WizardsDynamicMenu.MenuButton { Text = "Option B" }
});

// Apply compact padding
menu.Padding = new MenuPadding { Left = 5, Top = 5, Right = 5, Bottom = 5 };
menu.GenerateMenu();
```

**Use for:** Small screens, dense interfaces, mobile games.

---

#### Standard Style (Balanced)

```csharp
// This is the default if you don't specify padding
var menu = new DynamicMenu(GetTree(), Name, new()
{
    new MenuTitle { Text = "Main Menu" },
    new WizardsDynamicMenu.MenuButton { Text = "Start" },
    new WizardsDynamicMenu.MenuButton { Text = "Options" }
});

menu.Padding = new MenuPadding { Left = 15, Top = 15, Right = 15, Bottom = 15 };
menu.GenerateMenu();
```

**Use for:** Most games, desktop applications, desktop UI.

---

#### Spacious Style (Loose Spacing)

```csharp
var menu = new DynamicMenu(GetTree(), Name, new()
{
    new MenuTitle { Text = "Welcome" },
    new WizardsDynamicMenu.MenuButton { Text = "New Game" },
    new WizardsDynamicMenu.MenuButton { Text = "Continue" }
});

menu.Padding = new MenuPadding { Left = 30, Top = 30, Right = 30, Bottom = 30 };
menu.GenerateMenu();
```

**Use for:** Console games, TV screens, accessibility/large text needs.

---

### Customize Padding and Spacing

Control whitespace around and between elements:
This example will exceed the size of the menu panel from other examples, so adjust for the extra content.

```csharp
var menu = new DynamicMenu(GetTree(), Name, new()
{
    new MenuTitle { Text = "Settings" },
    
    // Add spacing after title
    new MenuSpacer { Size = 25 },
    
    // Input with custom padding
    new MenuInput
    {
        Text = "Username:",
        Padding = new MenuPadding { Bottom = 15 }  // Space below input
    },
    
    new MenuInput
    {
        Text = "Password:",
        Padding = new MenuPadding { Bottom = 25 }
    },
    
    // Horizontal container with custom spacing between buttons
    new MenuContainer
    {
        Layout = MenuContainerLayout.Horizontal,
        Spacing = 20,  // ← Gap between buttons
        Children = new()
        {
            new WizardsDynamicMenu.MenuButton { Text = "Login" },
            new WizardsDynamicMenu.MenuButton { Text = "Register" }
        }
    }
});

// Overall menu padding
menu.Padding = new MenuPadding { Left = 20, Top = 20, Right = 20, Bottom = 20 };
menu.GenerateMenu();
```

| Property | Affects |
|----------|---------|
| `MenuPadding` | Space around entire menu |
| `Spacing` (in containers) | Space between children |
| `MenuSpacer` | Explicit gap between items |
| Element `Padding` | Individual element margins |

---

### Changing Colors

Customize the visual appearance:

```csharp
var menu = new DynamicMenu(GetTree(), Name, new()
{
    new MenuTitle { Text = "Fancy Menu" },
    new MenuSpacer { Size = 20 },
    
    // Panel container with custom background
    new MenuContainer
    {
        Layout = MenuContainerLayout.Vertical,
        Spacing = 10,
        Panel = true,                                    // Draw as panel
        ShowBackground = true,                          // Show background color
        BackgroundColor = new Color(0.1f, 0.1f, 0.3f, 1.0f),  // Dark blue
        Padding = new MenuPadding { Left = 15, Top = 15, Right = 15, Bottom = 15 },
        Children = new()
        {
            new MenuText 
            { 
                Text = "⭐ Premium Features", 
                Alignment = HorizontalAlignment.Center 
            },
            new WizardsDynamicMenu.MenuButton { Text = "Subscribe" }
        }
    }
});

menu.GenerateMenu();
```

**Basic Colors:**
- `new Color(0, 0, 0, 1)` - Black
- `new Color(1, 1, 1, 1)` - White
- `new Color(1, 0, 0, 1)` - Red
- `new Color(0, 1, 0, 1)` - Green
- `new Color(0, 0, 1, 1)` - Blue
- `new Color(0.5f, 0.5f, 0.5f, 1)` - Gray

---

### Custom Fonts and Sizes

Theme customization for text elements:

```csharp
var menu = new DynamicMenu(GetTree(), Name, new()
{
    new MenuTitle 
    { 
        Text = "Big Title",
        // Note: Theme overrides come via Godot's theme system
        // This is a simplified example
    },
    
    new MenuText
    {
        Text = "Regular text"
    }
});

// Apply theme resources through Godot's theme system
// This would typically be configured in an autoload or ResourceLoader
menu.GenerateMenu();
```

**For advanced theming:**
- Create custom `.tres` theme resources in Godot
- Apply via Godot's Inspector
- Reference in scripts via `Resources.Menu` (if available)

---

## 5. Connecting Signals (10 minutes)

### Handling Button Clicks

Connect button presses to your game logic:

```csharp
using Godot;
using WizardsDynamicMenu;
using WizardsDynamicMenu.Utility;

public partial class InteractiveMenu : Node
{
    public override void _Ready()
    {
        var menu = new DynamicMenu(GetTree(), Name, new()
        {
            new MenuTitle { Text = "What to do?" },
            
            new WizardsDynamicMenu.MenuButton
            {
                Text = "Take Item",
                Binding = new StringName(nameof(TakeItem)),
                Caller = this,
                Signal = Button.SignalName.Pressed
            },
            
            new WizardsDynamicMenu.MenuButton
            {
                Text = "Use Item",
                Binding = new StringName(nameof(UseItem)),
                Caller = this,
                Signal = Button.SignalName.Pressed
            },
            
            new WizardsDynamicMenu.MenuButton
            {
                Text = "Drop Item",
                Binding = new StringName(nameof(DropItem)),
                Caller = this,
                Signal = Button.SignalName.Pressed
            }
        });

        menu.GenerateMenu();
    }

    private void TakeItem()
    {
        GD.Print("✓ Item taken!");
        // Add to inventory, play sound, etc.
    }

    private void UseItem()
    {
        GD.Print("→ Using item...");
        // Apply effect, update stats, etc.
    }

    private void DropItem()
    {
        GD.Print("✗ Item dropped!");
        // Remove from inventory, spawn world object, etc.
    }
}
```

**Key Points:**
- `Binding` = Method name as a string
- `Caller` = Object that owns the method (usually `this`)
- `Signal` = Which signal to listen for (usually `Button.SignalName.Pressed`)
- Method must be `public` or `private` and take no parameters

---

### Reading Input Field Values

Extract data from forms:

```csharp
using Godot;
using WizardsDynamicMenu;

public partial class FormHandler : Node
{
    private MenuInput _nameInput;
    private MenuInput _emailInput;
    private DynamicMenu _form;

    public override void _Ready()
    {
        _nameInput = new MenuInput
        {
            Id = "name",
            Text = "Full Name:",
            Required = true
        };

        _emailInput = new MenuInput
        {
            Id = "email",
            Text = "Email:",
            Required = true
        };

        _form = new DynamicMenu(GetTree(), Name, new()
        {
            new MenuTitle { Text = "Sign Up" },
            new MenuSpacer { Size = 15 },
            _nameInput,
            _emailInput,
            new MenuSpacer { Size = 15 },
            
            new WizardsDynamicMenu.MenuButton
            {
                Text = "Submit",
                Binding = new StringName(nameof(OnSubmit)),
                Caller = this,
                Signal = Button.SignalName.Pressed
            }
        });

        _form.GenerateMenu();
    }

    private void OnSubmit()
    {
        // Check required fields
        if (!_form.ValidateMenu())
        {
            GD.PrintErr("Please fill all required fields!");
            return;
        }

        // Get values
        string name = _nameInput.TextValue;
        string email = _emailInput.TextValue;

        GD.Print($"✓ Signed up: {name} ({email})");

        // Process signup...
        _form.MenuExit();
    }
}
```

**Working with Input:**

```csharp
// Set value
_nameInput.TextValue = "John Doe";

// Get value
string name = _nameInput.TextValue;

// Clear value
_nameInput.TextValue = "";

// Check if filled
if (string.IsNullOrEmpty(_nameInput.TextValue))
{
    GD.Print("Field is empty!");
}
```

---

### Working with Menu Entries Programmatically

Find and modify menu items after creation:

```csharp
var menu = new DynamicMenu(GetTree(), Name, new()
{
    new WizardsDynamicMenu.MenuButton { Id = "btn_start", Text = "Start" },
    new WizardsDynamicMenu.MenuButton { Id = "btn_settings", Text = "Settings" },
    new MenuInput { Id = "input_name", Text = "Name:" }
});

menu.GenerateMenu();

// Find an entry by ID
if (menu.FindById("btn_start") is WizardsDynamicMenu.MenuButton startBtn)
{
    GD.Print($"Found button: {startBtn.Text}");
}

// Find an input
if (menu.FindById("input_name") is MenuInput nameInput)
{
    nameInput.TextValue = "Default Name";
}

// Get all entries (flattened, including nested)
var allEntries = menu.Flatten().ToList(); // using System.Linq;
GD.Print($"Total entries: {allEntries.Count}");

// Validate required fields
if (!menu.ValidateMenu())
{
    GD.PrintErr("Form validation failed!");
}
```

---

## 6. Troubleshooting

### Menu Doesn't Appear

**Problem:** You call `GenerateMenu()` but nothing shows up.

**Solutions:**
1. Ensure your script is attached to the Panel itself and the class derives from `Panel` (not `Node`), then pass `Name`:
   ```csharp
   public partial class GameMenu : Panel
   {
       public override void _Ready()
       {
           var panel = GetTree().CurrentScene.GetNodeOrNull<Panel>(Name.ToString());
           if (panel == null)
               GD.PrintErr($"Panel '{Name}' not found directly under the scene root!");
       }
   }
   ```

2. Verify the Panel is a direct child of the scene's root node.

3. Check that `GenerateMenu()` is called in `_Ready()` after the Panel exists:
   ```csharp
   public override void _Ready()
   {
       _menu.GenerateMenu();  // ✓ Correct
   }
   ```

---

### Buttons Don't Respond

**Problem:** Buttons appear but clicking them does nothing.

**Solutions:**
1. Verify method name matches exactly (case-sensitive):
   ```csharp
   new WizardsDynamicMenu.MenuButton
   {
       Text = "Click Me",
       Binding = new StringName(nameof(OnButtonClicked)),  // ✓ Use nameof()
       Caller = this,
       Signal = Button.SignalName.Pressed
   }
   
   private void OnButtonClicked()  // ✓ Exact match
   {
       GD.Print("Clicked!");
   }
   ```

2. Ensure `Caller` is set:
   ```csharp
   new WizardsDynamicMenu.MenuButton
   {
       Text = "Button",
       Binding = new StringName(nameof(Handler)),
       Caller = this,  // ✓ Required!
       Signal = Button.SignalName.Pressed
   }
   ```

3. Verify Signal is correct:
   ```csharp
   new WizardsDynamicMenu.MenuButton
   {
       Binding = new StringName(nameof(Handler)),
       Caller = this,
       Signal = Button.SignalName.Pressed  // ✓ Correct for buttons
   }
   ```

---

### Input Fields Are Empty

**Problem:** `TextValue` returns empty string even after typing.

**Solutions:**
1. Store reference to input before generating:
   ```csharp
   private MenuInput _input;  // ✓ Class field
   
   public override void _Ready()
   {
       _input = new MenuInput { Id = "name", Text = "Name:" };
       
       var menu = new DynamicMenu(GetTree(), "Form", new()
       {
           _input  // ✓ Add to menu
       });
       
       menu.GenerateMenu();
   }
   
   public void OnSubmit()
   {
       string value = _input.TextValue;  // ✓ Access via stored reference
   }
   ```

2. Don't create inline:
   ```csharp
   // ✗ Wrong - loses reference
   var menu = new DynamicMenu(GetTree(), "Form", new()
   {
       new MenuInput { Id = "name" }  // Can't access later!
   });
   ```

---

### Layout Issues

**Problem:** Items aren't aligned, spacing looks wrong.

**Solutions:**
1. For form inputs, disable label expansion:
   ```csharp
   new MenuInput
   {
       Text = "Label:",
       ExpandLabel = false  // ✓ Keeps label fixed width
   }
   ```

2. Use explicit spacers for gaps:
   ```csharp
   new MenuContainer
   {
       Children = new()
       {
           new WizardsDynamicMenu.MenuButton { Text = "Button 1" },
           new MenuSpacer { Size = 20 },  // ✓ Explicit gap
           new WizardsDynamicMenu.MenuButton { Text = "Button 2" }
       }
   }
   ```

3. Adjust container spacing:
   ```csharp
   new MenuContainer
   {
       Layout = MenuContainerLayout.Horizontal,
       Spacing = 15,  // ✓ Gap between items
       Children = { /* ... */ }
   }
   ```

---

### Performance Tips

1. **Use ScrollSection for large lists:**
   ```csharp
   new WizardsDynamicMenu.MenuButton
   {
       Text = "Item",
       ScrollSection = true  // ✓ For 50+ items
   }
   ```

2. **Reuse menus instead of recreating:**
   ```csharp
   private DynamicMenu _menu;
   
   private void OpenMenu()
   {
       if (_menu != null)
           _menu.MenuExit();
       
       _menu = new DynamicMenu(GetTree(), "NewMenu", entries);
       _menu.GenerateMenu();
   }
   ```

3. **Clear large data structures:**
   ```csharp
   var entries = new List<MenuCore> { /* 1000s of items */ };
   entries.Clear();  // ✓ Release memory
   ```

---

## 7. Next Steps

### Complete Documentation

- **[API Reference](API.md)** – Public class and method documentation
- **[Configuration Guide](CONFIGURATION.md)** – Detailed styling and theming options
- **[Examples](EXAMPLES.md)** – Real-world code samples and patterns

### Learn by Example

Open an example scene under `addons/WizardsDynamicMenu/scenes/` and press F6 to run it. See the [examples guide](EXAMPLES.md) for details and snippets.

### Common Recipes

#### Pause Menu

Add a `Panel` named `PauseMenu` directly under the scene root, and attach this `PauseMenu.cs` script. The panel and its children must process while the tree is paused. The menu is generated once and hidden between uses.

```csharp
using Godot;
using WizardsDynamicMenu;

public partial class PauseMenu : Panel
{
    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        Hide();
        var menu = new DynamicMenu(GetTree(), Name, new()
        {
            new MenuTitle { Text = "PAUSED" },
            new WizardsDynamicMenu.MenuButton { Text = "Resume", Binding = nameof(OnResume), Caller = this, Signal = Button.SignalName.Pressed },
            new WizardsDynamicMenu.MenuButton { Text = "Settings", Binding = nameof(OnSettings), Caller = this, Signal = Button.SignalName.Pressed },
            new WizardsDynamicMenu.MenuButton { Text = "Quit", Binding = nameof(OnQuit), Caller = this, Signal = Button.SignalName.Pressed }
        });
        menu.GenerateMenu();
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventKey key && key.Pressed && !key.Echo && key.Keycode == Key.Escape)
        {
            if (GetTree().Paused)
                OnResume();
            else
            {
                Show();
                GetTree().Paused = true;
            }
            GetViewport().SetInputAsHandled();
        }
    }

    private void OnResume()
    {
        Hide();
        GetTree().Paused = false;
    }

    private void OnSettings() => GD.Print("Settings are not implemented yet.");
    private void OnQuit() => GetTree().Quit();
}
```

#### Dynamic Item List

Add a `Panel` named `Inventory` directly under the scene root, and attach this `Inventory.cs` script. `_Ready()` supplies sample items and displays the menu; each button prints the selected item.

```csharp
using System.Collections.Generic;
using Godot;
using WizardsDynamicMenu;

public partial class Inventory : Panel
{
    public override void _Ready()
    {
        ShowInventory(new List<string> { "Potion", "Sword", "Shield" });
    }

    private void ShowInventory(List<string> items)
    {
        var entries = new List<MenuCore> { new MenuTitle { Text = "Inventory" } };

        foreach (var item in items)
        {
            entries.Add(new WizardsDynamicMenu.MenuButton
            {
                Text = item,
                ScrollSection = true
            });
        }

        var menu = new DynamicMenu(GetTree(), Name, entries);
        menu.GenerateMenu();

        foreach (var entry in entries)
        {
            if (entry is WizardsDynamicMenu.MenuButton button)
                button.Control.Pressed += () => OnItemSelected(button.Text.ToString());
        }
    }

    private void OnItemSelected(string item) => GD.Print($"Selected: {item}");
}
```

#### Settings with Defaults

Add a `Panel` named `Settings` directly under the scene root, and attach this `Settings.cs` script. This example applies a default volume of 50% to the input and updates the Master audio bus when you click Apply. It does not persist settings between runs;

```csharp
using System.Globalization;
using Godot;
using WizardsDynamicMenu;

public partial class Settings : Panel
{
    private MenuInput _volumeInput;

    public override void _Ready()
    {
        _volumeInput = new MenuInput { Id = "volume", Text = "Volume (0-100):" };
        var menu = new DynamicMenu(GetTree(), Name, new()
        {
            new MenuTitle { Text = "Settings" },
            _volumeInput,
            new WizardsDynamicMenu.MenuButton
            {
                Text = "Apply",
                Binding = nameof(OnApplySettings),
                Caller = this,
                Signal = Button.SignalName.Pressed
            }
        });

        menu.GenerateMenu();
        _volumeInput.TextValue = "50";
    }

    private void OnApplySettings()
    {
        if (!float.TryParse(_volumeInput.TextValue.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var volume)
            || !float.IsFinite(volume) || volume < 0 || volume > 100)
        {
            GD.PrintErr("Enter a volume between 0 and 100.");
            return;
        }

        AudioServer.SetBusVolumeLinear(0, volume / 100f);
        GD.Print($"Volume applied: {volume}%");
    }
}
```

### Community & Support

- **GitHub Issues** – Report bugs or suggest features
- **GitHub Discussions** – Ask questions and share ideas
- **Godot Forums** – Post with tag `wizards-dynamic-menu` for community help

---

## Summary

You now know how to:
- ✅ Install Wizards Dynamic Menu
- ✅ Create and display a basic menu
- ✅ Use common menu patterns (buttons, inputs, containers, lists)
- ✅ Configure styling with presets and custom values
- ✅ Connect menu actions to game logic
- ✅ Handle form input and validation
- ✅ Troubleshoot common issues

**Start building!** Pick one of the patterns above and try creating your first menu. The simplest path:

1. Create a Panel node in your scene
2. Write a script with the Button example from Section 2
3. Run the scene and click your buttons
4. Customize from there

Happy menu building!
